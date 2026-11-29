#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check-grouped-quantiles"])throw new ArgumentException("Expected --check-grouped-quantiles.");
const string tool="tools/dw.tools.math.benchmarks";
const string fixturePath="docs/engineering/fixtures/M12GroupedQuantileCorpus.cs";
const string driverPath="docs/engineering/ProbeM12GroupedQuantiles.cs";
const string protocolPath="docs/planning/decisions/m12-grouped-quantile-experiment-rs504.md";
const string retained="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string referenceSha="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf";
const string selectionRoot="build/artifacts/m12-quantile-selection-21bb62f5e999";
const string selectionSha="7d48c0add2c86448369440ae9566a1598294945f46df516aa51c6a99beacffb1";
var referencePath=Under(retained,"measurement-report.json");
Need(Hash(referencePath)==referenceSha && Hash(Under(selectionRoot,"comparison-report.json"))==selectionSha,"Retained reference identities.");
var reference=Read(referencePath);
Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" && S(reference,"sdk")=="11.0.100" &&
    S(reference,"tfm")=="net11.0" && S(reference,"configuration")=="Release" && B(reference,"auditEnabled") && !B(reference,"publication"),"Reference scope.");
var selection=Read(Under(selectionRoot,"comparison-report.json"));
Need(!B(selection,"eligible") && JsonNode.DeepEquals(reference["inputHashes"],selection["inputHashes"]),"Retained rejected selection and input graph.");
var inputs=reference["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==44 && inputs.ContainsKey(tool+"/Program.cs"),"Input roster.");
foreach(var (path,digest) in inputs)Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Reference input "+path);
var workloads=new Dictionary<string,int>(StringComparer.Ordinal){["grouped-small-single"]=128,["grouped-small-eight"]=64,
    ["grouped-medium-four"]=16,["grouped-sorted-eight"]=4,["grouped-shuffled-eight"]=1,["grouped-repeated-sixteen"]=1};
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-grouped-quantiles-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
foreach(var (path,digest) in inputs)
{
    var destination=Under(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(Under(retained,path),destination,overwrite:false);
    Need(Hash(destination)==digest,"Isolated copy "+path);
}
File.WriteAllText(Under(root,"Directory.Build.targets"),"<Project />\n");
var programPath=tool+"/Program.cs";
var program=File.ReadAllText(programPath);
const string modeAnchor="if (args is [\"--startup\"])";
Need(program.Split(modeAnchor,StringSplitOptions.None).Length==2,"Benchmark mode anchor.");
const string mode= """
if (args is ["--measure-grouped-quantiles", "baseline" or "candidate"])
{
    M12GroupedQuantileCorpus.Check();
    ReportHost();
    foreach(var workload in M12GroupedQuantileCorpus.Workloads(args[1]=="candidate"))
        Measure(workload.Name,workload.Operations,workload.Compute,workload.Verify);
    ReportMemory();
    Console.WriteLine("MATH-RS504-GROUPED-MEASURE|variant="+args[1]+"|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS");
    return;
}
if (args is ["--self-test-grouped-quantiles"])
{
    M12GroupedQuantileCorpus.Check();
    return;
}
""";
var experimentProgram=program.Replace(modeAnchor,mode+"\n"+modeAnchor,StringComparison.Ordinal);
File.WriteAllText(Under(root,programPath),experimentProgram);
var fixtureHash=Hash(fixturePath);
File.Copy(fixturePath,Under(root,tool+"/M12GroupedQuantileCorpus.cs"),overwrite:false);
Need(Hash(Under(root,tool+"/M12GroupedQuantileCorpus.cs"))==fixtureHash,"Fixture copy.");
var sdk=Run(root,30000,"--version").Trim();
Need(sdk=="11.0.100","Exact SDK.");
var project=Under(root,tool+"/dw.tools.math.benchmarks.csproj");
_=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
    "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,180000,"build",project,"-c","Release","--no-restore","--no-incremental","-warnaserror");
var identities=new Dictionary<string,string>(StringComparer.Ordinal);
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
foreach(var assembly in assemblies)
{
    var producer=Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll");
    var consumer=Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll");
    var digest=Hash(producer);
    Need(Hash(consumer)==digest,"Producer/consumer binary identity.");
    identities.Add(assembly,digest);
}
var executable=Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/dw.tools.math.benchmarks.dll");
var oracle=Run(root,90000,executable,"--self-test-grouped-quantiles").Trim();
Need(System.Text.RegularExpressions.Regex.IsMatch(oracle,@"\AMATH-RS504-GROUPED-CORPUS\|cases=1540\|refusals=10\|groups=77\|groupRefusals=[1-9][0-9]*\|sha256=9606f7b61e6ced853a3339286a778c9d7c6689323044d794c50ebbee3acdb2c6\|PASS\z"),"Corpus parity with verified RS502.");
Console.WriteLine(oracle);
Need(Run(root,90000,executable,"--self-test-quantiles").Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),"Production quantile self-test.");
var measurementClock=Stopwatch.StartNew();
var samples=new List<Observation>();
var launches=new List<Launch>();
for(int pair=0;pair<3;pair++)
{
    var order=pair%2==0?new[]{"baseline","candidate"}:new[]{"candidate","baseline"};
    foreach(var variant in order)
    {
        var workspace=root;
        int remaining=(int)(180000-measurementClock.ElapsedMilliseconds);
        Need(remaining>0,"Aggregate measurement budget.");
        var output=Run(workspace,Math.Min(90000,remaining),executable,"--measure-grouped-quantiles",variant);
        Need(output.Contains(oracle,StringComparison.Ordinal) &&
            output.Contains("MATH-RS504-GROUPED-MEASURE|variant="+variant+"|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS",StringComparison.Ordinal),"Measured oracle "+variant);
        var host=Rows(output,"MATH-BENCH-HOST|").Single();
        var memory=Rows(output,"MATH-BENCH-MEMORY|").Single();
        Need(L(host,"stopwatchFrequency")>0 && I(host,"logicalProcessors")>0 && !string.IsNullOrWhiteSpace(S(host,"cpu")) &&
            L(memory,"workingSetBytes")>0 && L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Host/memory observation.");
        if(launches.Count!=0)
            foreach(var key in new[]{"framework","runtimeVersion","rid","os","architecture","cpu","logicalProcessors","stopwatchFrequency","gcServer","gcLatency","tieredCompilation","tieredPgo"})
                Need(JsonNode.DeepEquals(host[key],launches[0].Host[key]),"Paired host policy drift "+key);
        launches.Add(new(pair,variant,host,memory));
        var rows=Rows(output,"MATH-BENCH-SAMPLE|");
        Need(rows.Length==42,"Measurement sample roster.");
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
Need(measurementClock.ElapsedMilliseconds<=180000 && launches.Count==6 && samples.Count==252,"Paired measurement total.");

foreach(var (path,digest) in inputs)
{
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==digest,"Original input drift.");
    if(path!=programPath)Need(Hash(Under(root,path))==digest,"Isolated input drift.");
}
Need(File.ReadAllText(Under(root,programPath))==experimentProgram && Hash(Under(root,tool+"/M12GroupedQuantileCorpus.cs"))==fixtureHash &&
    File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Experiment source integrity.");
foreach(var (assembly,digest) in identities)
    Need(Hash(Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+assembly+".dll"))==digest &&
        Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+assembly+".dll"))==digest,"Shared binary drift.");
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
var target=comparisons.Single(x=>x.Workload=="grouped-shuffled-eight");
static bool NonRegression(Comparison c)=>c.MedianPairedRatio<=1.15 && c.CandidateBytes<=c.BaselineBytes;
bool material=(target.BaselineBytes>0 && target.CandidateBytes<=target.BaselineBytes*0.75) || target.MedianPairedRatio<=0.80;
bool targetSafe=NonRegression(target);
bool ordinarySafe=comparisons.Where(x=>x.Workload!="grouped-small-single" && x.Workload!=target.Workload).All(NonRegression);
bool eligible=material && targetSafe && ordinarySafe;

var report=new
{
    schemaVersion=1,sourceCommit="f4d71e37a0fda66c3e0da503678fe4cdda6aa3d0",sourceReferenceSha256=referenceSha,selectionReferenceSha256=selectionSha,
    sdk,tfm="net11.0",configuration="Release",inputHashes=inputs,fixtureSha256=fixtureHash,driverSha256=Hash(driverPath),
    protocolSha256=Hash(protocolPath),experimentProgramSha256=Hash(Under(root,programPath)),binaryHashes=identities,launches,samples,comparisons,
    workloadPlan=workloads,oracle,oracleCases=1540,groupCases=77,material,targetSafe,ordinarySafe,eligible,measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    sameBinary=true,lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Report size.");
var reportPath=Under(root,"comparison-report.json");
File.WriteAllBytes(reportPath,bytes);
foreach(var item in comparisons)Console.WriteLine("MATH-RS504-WORKLOAD|"+JsonSerializer.Serialize(item));
Console.WriteLine("MATH-RS504-GROUPED|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|pairs=3|samples=252|oracleCases=1540|groups=77|sameBinary=true"+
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
