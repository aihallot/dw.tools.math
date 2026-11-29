#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check-quantile-selection"])throw new ArgumentException("Expected --check-quantile-selection.");
const string tool="tools/dw.tools.math.benchmarks";
const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
const string fixturePath="docs/engineering/fixtures/M12QuantileSelectionCorpus.cs";
const string driverPath="docs/engineering/ProbeM12KernelExperiment.cs";
const string originalReportSha="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf";
const string retained="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string originalMethod="""
    public static double Evaluate(
        IEnumerable<double> observations, double probability, QuantileConvention64 convention,
        int maxObservations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (!double.IsFinite(probability) || probability < 0d || probability > 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        RequireConvention(convention);
        RequireObservationBudget(maxObservations, MaximumFiniteObservations);
        var sorted = observations.Take(maxObservations + 1).ToArray();
        RequireCount(sorted.Length, maxObservations);
        foreach (var value in sorted)
            DescriptiveStatistics64.RequireFinite(value);
        Array.Sort(sorted);

        if (convention == QuantileConvention64.NearestRank)
        {
            var rank = probability == 0d ? 0 :
                (int)global::System.Math.Ceiling(probability * sorted.Length) - 1;
            return sorted[global::System.Math.Clamp(rank, 0, sorted.Length - 1)];
        }

        var position = (sorted.Length - 1) * probability;
        var lower = (int)global::System.Math.Floor(position);
        if (lower == sorted.Length - 1)
            return sorted[lower];
        var fraction = position - lower;
        // Exact knots need no subtraction; adjacent finite samples may span
        // an unrepresentable binary64 difference despite an exact answer.
        if (fraction == 0d || sorted[lower] == sorted[lower + 1])
            return sorted[lower];
        var span = DescriptiveStatistics64.RequireFinite(sorted[lower + 1] - sorted[lower]);
        return DescriptiveStatistics64.RequireFinite(sorted[lower] +
            DescriptiveStatistics64.RequireFinite(fraction * span));
    }
""";
const string candidateMethod="""
    public static double Evaluate(
        IEnumerable<double> observations, double probability, QuantileConvention64 convention,
        int maxObservations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (!double.IsFinite(probability) || probability < 0d || probability > 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        RequireConvention(convention);
        RequireObservationBudget(maxObservations, MaximumFiniteObservations);
        var sorted = observations.Take(maxObservations + 1).ToArray();
        RequireCount(sorted.Length, maxObservations);
        foreach (var value in sorted)
            DescriptiveStatistics64.RequireFinite(value);

        bool fullSort = sorted.Length < 256 || HasMixedZeros(sorted);
        if (fullSort) Array.Sort(sorted);
        double AtRank(int rank) => fullSort ? sorted[rank] : Select(sorted, rank);

        if (convention == QuantileConvention64.NearestRank)
        {
            var rank = probability == 0d ? 0 :
                (int)global::System.Math.Ceiling(probability * sorted.Length) - 1;
            return AtRank(global::System.Math.Clamp(rank, 0, sorted.Length - 1));
        }

        var position = (sorted.Length - 1) * probability;
        var lower = (int)global::System.Math.Floor(position);
        var left = AtRank(lower);
        if (lower == sorted.Length - 1)
            return left;
        var fraction = position - lower;
        if (fraction == 0d) return left;
        var right = AtRank(lower + 1);
        if (left == right) return left;
        var span = DescriptiveStatistics64.RequireFinite(right - left);
        return DescriptiveStatistics64.RequireFinite(left +
            DescriptiveStatistics64.RequireFinite(fraction * span));

        static bool HasMixedZeros(double[] values)
        {
            bool positive = false, negative = false;
            foreach (var value in values)
            {
                if (value != 0d) continue;
                if (BitConverter.DoubleToInt64Bits(value) < 0) negative = true;
                else positive = true;
                if (positive && negative) return true;
            }
            return false;
        }

        static double Select(double[] values, int rank)
        {
            int lo = 0, hi = values.Length - 1;
            long remaining = 8L * values.Length;
            while (lo < hi)
            {
                int length = hi - lo + 1;
                if (length > remaining)
                {
                    Array.Sort(values, lo, length);
                    return values[rank];
                }
                remaining -= length;
                double pivot = values[lo + ((hi - lo) >> 1)];
                int lt = lo, i = lo, gt = hi;
                while (i <= gt)
                {
                    double value = values[i];
                    if (value < pivot)
                    {
                        (values[lt], values[i]) = (values[i], values[lt]);
                        lt++;
                        i++;
                    }
                    else if (value > pivot)
                    {
                        (values[i], values[gt]) = (values[gt], values[i]);
                        gt--;
                    }
                    else i++;
                }
                if (rank < lt) hi = lt - 1;
                else if (rank > gt) lo = gt + 1;
                else return values[rank];
            }
            return values[rank];
        }
    }
""";
var referencePath=Under(retained,"measurement-report.json");
Need(Hash(referencePath)==originalReportSha,"Retained RS499 report identity.");
var reference=Read(referencePath);
Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
    S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0" && S(reference,"configuration")=="Release" &&
    B(reference,"auditEnabled") && !B(reference,"publication") && !B(reference,"performanceImprovementClaimed"),"Reference scope.");
var inputs=reference["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==44 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Input roster.");
foreach(var (path,digest) in inputs)
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Reference input "+path);
const string protocolPath="docs/engineering/m12-quantile-protocol-rs495.json";
var protocol=Read(protocolPath);
var workloads=Arr(protocol,"workloads").ToDictionary(x=>S(x,"id"),x=>I(x,"operationsPerBatch"),StringComparer.Ordinal);
var expectedWorkloads=new Dictionary<string,int>(StringComparer.Ordinal){["quantile-finite-small-type7"]=128,["quantile-finite-small-rank"]=128,["quantile-finite-sorted"]=16,["quantile-finite-reverse"]=16,["quantile-finite-shuffled"]=2,["quantile-finite-repeated"]=2,["quantile-finite-multiple"]=4,["quantile-exact-small"]=16,["quantile-exact-long"]=2};
Need(workloads.Count==expectedWorkloads.Count && expectedWorkloads.All(x=>workloads.TryGetValue(x.Key,out var count)&&count==x.Value),"Quantile workload roster.");
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-quantile-selection-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
var baseline=Path.Combine(root,"baseline");
var candidate=Path.Combine(root,"candidate");
var originalSource=File.ReadAllText(product);
var newline=originalSource.Contains("\r\n",StringComparison.Ordinal)?"\r\n":"\n";
string NativeLineEndings(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal).Replace("\n",newline,StringComparison.Ordinal);
var oldMethod=NativeLineEndings(originalMethod);
var newMethod=NativeLineEndings(candidateMethod);
Need(originalSource.Split(oldMethod,StringSplitOptions.None).Length==2,"Exact finite quantile method anchor.");
var candidateSource=originalSource.Replace(oldMethod,newMethod,StringComparison.Ordinal);
Need(candidateSource.Replace(newMethod,oldMethod,StringComparison.Ordinal)==originalSource,"Only finite quantile candidate delta.");
var program=File.ReadAllText(tool+"/Program.cs");
const string modeAnchor="if (args is [\"--startup\"])";
Need(program.Split(modeAnchor,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
var corpusMode="if (args is [\"--self-test-quantile-selection-corpus\"]){M12QuantileSelectionCorpus.Check();return;}\n";
var experimentProgram=program.Replace(modeAnchor,corpusMode+modeAnchor,StringComparison.Ordinal);
var fixtureHash=Hash(fixturePath);
var identities=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
var built=new Dictionary<string,string>(StringComparer.Ordinal);
var sdks=new Dictionary<string,string>(StringComparer.Ordinal);
var oracles=new Dictionary<string,string>(StringComparer.Ordinal);
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
foreach(var (name,workspace) in new[]{("baseline",baseline),("candidate",candidate)})
{
    foreach(var (path,digest) in inputs)
    {
        var destination=Under(workspace,path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Under(retained,path),destination,overwrite:false);
        Need(Hash(destination)==digest,"Isolated copy "+path);
    }
    File.WriteAllText(Under(workspace,"Directory.Build.targets"),"<Project />\n");
    if(name=="candidate")File.WriteAllText(Under(workspace,product),candidateSource);
    File.WriteAllText(Under(workspace,tool+"/Program.cs"),experimentProgram);
    File.Copy(fixturePath,Under(workspace,tool+"/M12QuantileSelectionCorpus.cs"),overwrite:false);
    Need(Hash(Under(workspace,tool+"/M12QuantileSelectionCorpus.cs"))==fixtureHash,"Corpus copy.");
    var project=Under(workspace,tool+"/dw.tools.math.benchmarks.csproj");
    var sdk=Run(workspace,30000,"--version").Trim();
    Need(sdk=="11.0.100","Exact SDK.");sdks.Add(name,sdk);
    _=Run(workspace,180000,"restore",project,"--locked-mode","--configfile",Under(workspace,"NuGet.config"),
        "--packages",Under(workspace,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    _=Run(workspace,180000,"build",project,"-c","Release","--no-restore","--no-incremental","-warnaserror");
    var binaries=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var assembly in assemblies)
    {
        var producer=Under(workspace,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll");
        var consumer=Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll");
        var digest=Hash(producer);
        Need(Hash(consumer)==digest,"Producer/consumer binary identity.");
        binaries.Add(assembly,digest);
    }
    identities.Add(name,binaries);
    var executable=Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/dw.tools.math.benchmarks.dll");
    built.Add(name,executable);
    var oracle=Run(workspace,90000,executable,"--self-test-quantile-selection-corpus").Trim();
    Need(System.Text.RegularExpressions.Regex.IsMatch(oracle,@"\AMATH-RS502-QUANTILE-CORPUS\|cases=1540\|refusals=[1-9][0-9]*\|sha256=[0-9a-f]{64}\|PASS\z"),"Independent quantile corpus "+name);
    oracles.Add(name,oracle);
    Console.WriteLine("MATH-RS502-ORACLE|variant="+name+"|"+oracle);
    Need(Run(workspace,90000,executable,"--self-test-quantiles").Contains(
        "MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),"Existing quantile controls "+name);
}
Need(oracles["baseline"]==oracles["candidate"],"Exact independent corpus parity.");
Need(Hash(Under(baseline,product))==inputs[product] &&
    Hash(Under(candidate,product))!=inputs[product] &&
    File.ReadAllText(Under(candidate,product))==candidateSource &&
    identities["baseline"]["dw.tools.math.statistics"]!=identities["candidate"]["dw.tools.math.statistics"],"Candidate source/binary delta.");
var measurementClock=Stopwatch.StartNew();
var samples=new List<Observation>();
var launches=new List<Launch>();
for(int pair=0;pair<3;pair++)
{
    var order=pair%2==0?new[]{"baseline","candidate"}:new[]{"candidate","baseline"};
    foreach(var variant in order)
    {
        var workspace=variant=="baseline"?baseline:candidate;
        int remaining=(int)(180000-measurementClock.ElapsedMilliseconds);
        Need(remaining>0,"Aggregate measurement budget.");
        var output=Run(workspace,Math.Min(90000,remaining),built[variant],"--measure-quantiles");
        Need(output.Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal) &&
            output.Contains("MATH-QUANTILE-MEASURE|workloads=9|warmupBatches=3|measuredBatches=7|samples=63|PASS",StringComparison.Ordinal),"Measured oracle "+variant);
        var host=Rows(output,"MATH-BENCH-HOST|").Single();
        var memory=Rows(output,"MATH-BENCH-MEMORY|").Single();
        Need(L(host,"stopwatchFrequency")>0 && I(host,"logicalProcessors")>0 && !string.IsNullOrWhiteSpace(S(host,"cpu")) &&
            L(memory,"workingSetBytes")>0 && L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Host/memory observation.");
        if(launches.Count!=0)
            foreach(var key in new[]{"framework","runtimeVersion","rid","os","architecture","cpu","logicalProcessors","stopwatchFrequency","gcServer","gcLatency","tieredCompilation","tieredPgo"})
                Need(JsonNode.DeepEquals(host[key],launches[0].Host[key]),"Paired host policy drift "+key);
        launches.Add(new(pair,variant,host,memory));
        var rows=Rows(output,"MATH-BENCH-SAMPLE|");
        Need(rows.Length==63,"Measurement sample roster.");
        foreach(var (workload,operations) in workloads)
        {
            var group=rows.Where(x=>S(x,"workload")==workload).ToArray();
            Need(group.Length==7 && group.Select(x=>I(x,"batch")).Order().SequenceEqual(Enumerable.Range(0,7)),"Batch roster "+workload);
            foreach(var row in group)
            {
                Need(I(row,"operations")==operations && L(row,"elapsedTicks")>0 && L(row,"allocatedBytes")>=0 &&
                    L(row,"frequency")==L(host,"stopwatchFrequency"),"Sample bounds.");
                samples.Add(new(pair,variant,workload,I(row,"batch"),operations,L(row,"elapsedTicks"),L(row,"frequency"),L(row,"allocatedBytes")));
            }
        }
    }
}
Need(measurementClock.ElapsedMilliseconds<=180000 && launches.Count==6 && samples.Count==378,"Paired measurement total.");
foreach(var (path,digest) in inputs)
{
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Original input drift.");
    if(path!=tool+"/Program.cs")Need(Hash(Under(baseline,path))==digest,"Baseline drift.");
    if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(candidate,path))==digest,"Candidate unrelated drift.");
}
Need(File.ReadAllText(Under(candidate,product))==candidateSource &&
    File.ReadAllText(Under(baseline,tool+"/Program.cs"))==experimentProgram &&
    File.ReadAllText(Under(candidate,tool+"/Program.cs"))==experimentProgram &&
    Hash(Under(baseline,tool+"/M12QuantileSelectionCorpus.cs"))==fixtureHash &&
    Hash(Under(candidate,tool+"/M12QuantileSelectionCorpus.cs"))==fixtureHash,"Experiment source integrity.");
foreach(var (variant,workspace) in new[]{("baseline",baseline),("candidate",candidate)})
    foreach(var (assembly,digest) in identities[variant])
        Need(Hash(Under(workspace,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll"))==digest &&
            Hash(Under(workspace,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll"))==digest,"Measured binary drift.");
var comparisons=workloads.Keys.Select(workload=>
{
    var baselineRows=samples.Where(x=>x.Variant=="baseline" && x.Workload==workload).ToArray();
    var candidateRows=samples.Where(x=>x.Variant=="candidate" && x.Workload==workload).ToArray();
    Need(baselineRows.Length==21 && candidateRows.Length==21,"Paired workload roster.");
    var paired=Enumerable.Range(0,3).Select(pair=>
        Median(candidateRows.Where(x=>x.Pair==pair).Select(Ns))/Median(baselineRows.Where(x=>x.Pair==pair).Select(Ns))).ToArray();
    var baseAlloc=Median(baselineRows.Select(Bytes));var candAlloc=Median(candidateRows.Select(Bytes));
    Need(paired.All(x=>double.IsFinite(x)&&x>0) && double.IsFinite(baseAlloc) && double.IsFinite(candAlloc),"Finite comparison.");
    return new Comparison(workload,paired,Median(paired),Median(baselineRows.Select(Ns)),Median(candidateRows.Select(Ns)),baseAlloc,candAlloc);
}).ToArray();
var target=comparisons.Single(x=>x.Workload=="quantile-finite-shuffled");
static bool NonRegression(Comparison c)=>c.MedianPairedRatio<=1.15 && c.CandidateBytes<=c.BaselineBytes;
bool material=(target.BaselineBytes>0 && target.CandidateBytes<=target.BaselineBytes*0.75) || target.MedianPairedRatio<=0.80;
bool targetSafe=NonRegression(target);
bool ordinarySafe=comparisons.Where(x=>x.Workload.StartsWith("quantile-finite-",StringComparison.Ordinal) && x.Workload!=target.Workload).All(NonRegression);
bool eligible=material && targetSafe && ordinarySafe;
var report=new
{
    schemaVersion=1,sourceReferenceSha256=originalReportSha,sourceCommit="9ef84031c5aa2696888c27563ea0d8d490179b2a",
    sdk=sdks,tfm="net11.0",configuration="Release",inputHashes=inputs,fixtureSha256=fixtureHash,driverSha256=Hash(driverPath),
    protocolSha256=Hash(protocolPath),baselineSourceSha256=Hash(Under(baseline,product)),candidateSourceSha256=Hash(Under(candidate,product)),
    experimentProgramSha256=Hash(Under(baseline,tool+"/Program.cs")),binaryHashes=identities,launches,samples,comparisons,
    workloadPlan=workloads,oracles,oracleCasesPerBuild=1540,material,targetSafe,ordinarySafe,eligible,measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Report size.");
var reportPath=Under(root,"comparison-report.json");
File.WriteAllBytes(reportPath,bytes);
foreach(var comparison in comparisons)Console.WriteLine("MATH-RS502-WORKLOAD|"+JsonSerializer.Serialize(comparison));
Console.WriteLine("MATH-RS502-SELECTION|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|pairs=3|samples=378|oracleCasesPerBuild=1540"+
    "|material="+material.ToString().ToLowerInvariant()+"|targetSafe="+targetSafe.ToString().ToLowerInvariant()+
    "|ordinarySafe="+ordinarySafe.ToString().ToLowerInvariant()+"|eligible="+eligible.ToString().ToLowerInvariant()+
    "|productionChanged=false|audit=true|publication=false|PASS");

static string Under(string root,string path)
{
    Need(!Path.IsPathRooted(path) && !path.Contains('\\') && !path.Contains(':') &&
        !path.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe relative path.");
    return Path.Combine(root,path);
}
static JsonObject Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static JsonNode[] Arr(JsonNode n,string key)=>n[key]!.AsArray().Select(x=>x!).ToArray();
static string S(JsonNode n,string key)=>n[key]!.GetValue<string>();
static int I(JsonNode n,string key)=>n[key]!.GetValue<int>();
static long L(JsonNode n,string key)=>n[key]!.GetValue<long>();
static bool B(JsonNode n,string key)=>n[key]!.GetValue<bool>();
static JsonObject[] Rows(string output,string prefix)=>output.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
    .Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonNode.Parse(x[prefix.Length..])!.AsObject()).ToArray();
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("M12 kernel experiment: "+reason);}
static double Median(IEnumerable<double> values)
{
    var sorted=values.Order().ToArray();
    Need(sorted.Length>0 && sorted.Length%2==1 && sorted.All(double.IsFinite),"Median roster.");
    return sorted[sorted.Length/2];
}
static double Ns(Observation row)=>(double)row.ElapsedTicks*1e9/row.Frequency/row.Operations;
static double Bytes(Observation row)=>(double)row.AllocatedBytes/row.Operations;
static string Run(string directory,int timeout,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=directory,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Under(directory,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Under(directory,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Under(directory,"plugins-cache");
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(timeout)){process.Kill(entireProcessTree:true);throw new TimeoutException("dotnet "+arguments[0]);}
    var output=stdout.GetAwaiter().GetResult();var errors=stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576 && errors.Length<=1048576,"Process output bound.");
    if(process.ExitCode!=0)throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if(!arguments[0].EndsWith(".dll",StringComparison.Ordinal) && arguments[0]!="--version")Console.WriteLine(output);
    if(!string.IsNullOrWhiteSpace(errors))Console.WriteLine(errors);
    return output;
}
sealed record Observation(int Pair,string Variant,string Workload,int Batch,int Operations,long ElapsedTicks,long Frequency,long AllocatedBytes);
sealed record Launch(int Pair,string Variant,JsonObject Host,JsonObject Memory);
sealed record Comparison(string Workload,double[] PairedRatios,double MedianPairedRatio,double BaselineMedianNs,double CandidateMedianNs,double BaselineBytes,double CandidateBytes);

