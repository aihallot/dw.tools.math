#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check-output-allocation"])throw new ArgumentException("Expected --check-output-allocation.");
const string tool="tools/dw.tools.math.benchmarks";
const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
const string fixturePath="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
const string ownershipFixturePath="docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs";
const string driverPath="docs/engineering/ProbeM12NumericalOutputAllocation.cs";
const string originalReportSha="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf";
const string retained="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string originalMatrixCreate="""
        var entries = values.Take(count + 1).ToImmutableArray();
        if (entries.Length != count)
            throw new ArgumentException("The number of matrix entries must match its shape.", nameof(values));
        foreach (var number in entries)
            RequireFinite(number);
        return new(rows, columns, entries);
    }
""";
const string candidateMatrixCreate="""
        var entries = values.Take(count + 1).ToImmutableArray();
        return CreateValidated(rows, columns, entries);
    }

    private static FiniteMatrix64 CreateValidated(int rows, int columns, ImmutableArray<double> values)
    {
        if (values.Length != checked(rows * columns))
            throw new ArgumentException("The number of matrix entries must match its shape.", nameof(values));
        foreach (var number in values)
            RequireFinite(number);
        return new(rows, columns, values);
    }
""";
const string originalMatrixAdd="""
        var sum = new double[_values.Length];
        for (var i = 0; i < sum.Length; i++)
            sum[i] = RequireFinite(_values[i] + other._values[i]);
        return Create(Rows, Columns, sum);
""";
const string candidateMatrixAdd="""
        var sum = ImmutableArray.CreateBuilder<double>(_values.Length);
        for (var i = 0; i < _values.Length; i++)
            sum.Add(RequireFinite(_values[i] + other._values[i]));
        return CreateValidated(Rows, Columns, sum.MoveToImmutable());
""";
const string originalMatrixProduct="""
        var result = new double[checked(Rows * other.Columns)];
""";
const string candidateMatrixProduct="""
        var result = ImmutableArray.CreateBuilder<double>(checked(Rows * other.Columns));
""";
const string originalMatrixResult="""
                result[row * other.Columns + column] = sum;
            }
        }
        return Create(Rows, other.Columns, result);
""";
const string candidateMatrixResult="""
                result.Add(sum);
            }
        }
        return CreateValidated(Rows, other.Columns, result.MoveToImmutable());
""";
const string originalVectorProduct="""
        var result = new double[Rows];
""";
const string candidateVectorProduct="""
        var result = ImmutableArray.CreateBuilder<double>(Rows);
""";
const string originalVectorResult="""
            result[row] = sum;
        }
        return FiniteVector64.Create(result);
""";
const string candidateVectorResult="""
            result.Add(sum);
        }
        return FiniteVector64.CreateValidated(result.MoveToImmutable());
""";
const string originalVectorCreate="""
        var copy = values.Take(FiniteMatrix64.MaximumElements + 1).ToImmutableArray();
        if (copy.Length is < 1 or > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(values), "Vector length must be 1..4096.");
        foreach (var value in copy)
            FiniteMatrix64.RequireFinite(value);
        return new(copy);
    }
""";
const string candidateVectorCreate="""
        var copy = values.Take(FiniteMatrix64.MaximumElements + 1).ToImmutableArray();
        return CreateValidated(copy);
    }

    internal static FiniteVector64 CreateValidated(ImmutableArray<double> values)
    {
        if (values.IsDefaultOrEmpty || values.Length > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(values), "Vector length must be 1..4096.");
        foreach (var value in values)
            FiniteMatrix64.RequireFinite(value);
        return new(values);
    }
""";
var referencePath=Under(retained,"measurement-report.json");
Need(Hash(referencePath)==originalReportSha,"Retained RS499 report identity.");
var reference=Read(referencePath);
Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
    S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0" && S(reference,"configuration")=="Release" &&
    B(reference,"auditEnabled") && !B(reference,"publication") && !B(reference,"performanceImprovementClaimed"),"Reference scope.");
const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
const string integrationReportSha="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e";
const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
var integrationPath=Under(integratedRoot,"integration-report.json");
Need(Hash(integrationPath)==integrationReportSha,"Independently verified integration report identity.");
var integration=Read(integrationPath);
Need(S(integration,"sourceCommit")=="8a5eadb55a0786bfa65b4ac8256fa9896b0f4adb" &&
    S(integration,"currentSourceSha256")==exactSourceSha && S(integration,"candidateSourceSha256")==exactSourceSha &&
    B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication"),"Admitted exact delta.");
const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
const string contiguousReportSha="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36";
const string contiguousSourceSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
var contiguousPath=Under(contiguousRoot,"integration-report.json");
Need(Hash(contiguousPath)==contiguousReportSha,"Independently verified contiguous integration report identity.");
var contiguous=Read(contiguousPath);
Need(S(contiguous,"currentSourceSha256")==contiguousSourceSha &&
    S(contiguous,"candidateSourceSha256")==contiguousSourceSha &&
    S(contiguous,"admittedExactSourceSha256")==exactSourceSha &&
    S(contiguous,"integrationReferenceSha256")==integrationReportSha &&
    Hash(Under(contiguousRoot,product))==contiguousSourceSha &&
    B(contiguous,"lockedRestore") && B(contiguous,"auditEnabled") && !B(contiguous,"publication"),"Admitted contiguous delta.");
var historicalInputs=reference["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(historicalInputs.Count==44 && historicalInputs.ContainsKey(product) && historicalInputs.ContainsKey(exactProduct) &&
    historicalInputs.ContainsKey(tool+"/Program.cs"),"Historical graph roster.");
var integratedInputs=integration["currentInputHashes"]!.AsObject();
var contiguousInputs=contiguous["currentInputHashes"]!.AsObject();
Need(integratedInputs.Count==64 && contiguousInputs.Count==55 &&
    S(integratedInputs,exactProduct)==exactSourceSha && S(contiguousInputs,product)==contiguousSourceSha &&
    historicalInputs[exactProduct]!=exactSourceSha && historicalInputs[product]!=contiguousSourceSha,"Admitted graph identity.");
var inputs=historicalInputs.ToDictionary(x=>x.Key,x=>x.Key==exactProduct?exactSourceSha:x.Key==product?contiguousSourceSha:x.Value,StringComparer.Ordinal);
foreach(var (path,digest) in historicalInputs)
{
    Need(Hash(Under(retained,path))==digest && S(integratedInputs,path)==(path==exactProduct?exactSourceSha:digest),"Historical and prior exact input "+path);
    Need(Hash(Under(".",path))==inputs[path] && S(contiguousInputs,path)==inputs[path],"Current admitted input "+path);
}
Need(Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Retained integrated exact source.");
const string protocolPath="docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md";
var workloads=new Dictionary<string,int>(StringComparer.Ordinal){["numerical-dot-small"]=256,["numerical-dot-long"]=32,
    ["numerical-matrix-add"]=16,["numerical-matrix-vector"]=16,["numerical-matrix-product-small"]=32,["numerical-matrix-product-budget"]=2};
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-output-allocation-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
var baseline=Path.Combine(root,"baseline");
var candidate=Path.Combine(root,"candidate");
var originalSource=File.ReadAllText(product);
var newline=originalSource.Contains("\r\n",StringComparison.Ordinal)?"\r\n":"\n";
string NativeLineEndings(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal).Replace("\n",newline,StringComparison.Ordinal);
var patches=new (string Before,string After)[]
{
    (originalMatrixCreate,candidateMatrixCreate),
    (originalMatrixAdd,candidateMatrixAdd),
    (originalMatrixProduct,candidateMatrixProduct),
    (originalMatrixResult,candidateMatrixResult),
    (originalVectorProduct,candidateVectorProduct),
    (originalVectorResult,candidateVectorResult),
    (originalVectorCreate,candidateVectorCreate)
};
string Patch(string source,string before,string after)
{
    before=NativeLineEndings(before);
    after=NativeLineEndings(after);
    Need(source.Split(before,StringSplitOptions.None).Length==2,"Exact isolated source anchor.");
    return source.Replace(before,after,StringComparison.Ordinal);
}
var candidateSource=originalSource;
foreach(var (before,after) in patches)candidateSource=Patch(candidateSource,before,after);
var restoredSource=candidateSource;
foreach(var (before,after) in patches.Reverse())restoredSource=Patch(restoredSource,after,before);
Need(restoredSource==originalSource,"Only declared output allocation delta.");
var program=File.ReadAllText(tool+"/Program.cs");
const string modeAnchor="if (args is [\"--startup\"])";
Need(program.Split(modeAnchor,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
const string corpusMode= """
if (args is ["--self-test-generic-math-kernel"])
{
    M12GenericMathKernelCorpus.Check();
    M12NumericalOutputOwnershipCorpus.Check();
    return;
}
""";
var experimentProgram=program.Replace(modeAnchor,corpusMode+"\n"+modeAnchor,StringComparison.Ordinal);
var fixtureHash=Hash(fixturePath);
var ownershipFixtureHash=Hash(ownershipFixturePath);
var identities=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
var built=new Dictionary<string,string>(StringComparer.Ordinal);
var sdks=new Dictionary<string,string>(StringComparer.Ordinal);
var oracles=new Dictionary<string,string>(StringComparer.Ordinal);
var ownershipOracles=new Dictionary<string,string>(StringComparer.Ordinal);
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
foreach(var (name,workspace) in new[]{("baseline",baseline),("candidate",candidate)})
{
    foreach(var (path,digest) in inputs)
    {
        var destination=Under(workspace,path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Under(".",path),destination,overwrite:false);
        Need(Hash(destination)==digest,"Isolated copy "+path);
    }
    File.WriteAllText(Under(workspace,"Directory.Build.targets"),"<Project />\n");
    if(name=="candidate")File.WriteAllText(Under(workspace,product),candidateSource);
    File.WriteAllText(Under(workspace,tool+"/Program.cs"),experimentProgram);
    File.Copy(fixturePath,Under(workspace,tool+"/M12GenericMathKernelCorpus.cs"),overwrite:false);
    File.Copy(ownershipFixturePath,Under(workspace,tool+"/M12NumericalOutputOwnershipCorpus.cs"),overwrite:false);
    Need(Hash(Under(workspace,tool+"/M12GenericMathKernelCorpus.cs"))==fixtureHash &&
        Hash(Under(workspace,tool+"/M12NumericalOutputOwnershipCorpus.cs"))==ownershipFixtureHash,"Corpus copies.");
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
    var oracleOutput=Run(workspace,90000,executable,"--self-test-generic-math-kernel").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
    Need(oracleOutput.Length==2,"Exact two-corpus roster.");
    var oracle=oracleOutput.Single(x=>x.StartsWith("MATH-RS510-GENERIC-CORPUS|",StringComparison.Ordinal));
    var ownership=oracleOutput.Single(x=>x.StartsWith("MATH-RS518-OWNERSHIP-CORPUS|",StringComparison.Ordinal));
    Need(System.Text.RegularExpressions.Regex.IsMatch(ownership,@"\AMATH-RS518-OWNERSHIP-CORPUS\|cases=36\|refusals=6\|controls=8\|sha256=[0-9a-f]{64}\|PASS\z"),"Independent output ownership and addition corpus.");
    ownershipOracles.Add(name,ownership);
    Console.WriteLine("MATH-RS518-OWNERSHIP-ORACLE|variant="+name+"|"+ownership);
    Need(oracle=="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS","Reused independently verified ordered corpus "+name);
    oracles.Add(name,oracle);
    Console.WriteLine("MATH-RS518-ORACLE|variant="+name+"|"+oracle);
    Need(Run(workspace,90000,executable,"--self-test-quantiles").Contains(
        "MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),"Existing quantile controls "+name);
    Need(Run(workspace,90000,executable,"--self-test-numerical").Contains("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS",StringComparison.Ordinal),"Existing numerical controls "+name);
}
Need(oracles["baseline"]==oracles["candidate"] && ownershipOracles["baseline"]==ownershipOracles["candidate"],"Exact independent corpus parity.");
Need(Hash(Under(baseline,product))==inputs[product] &&
    Hash(Under(candidate,product))!=inputs[product] &&
    File.ReadAllText(Under(candidate,product))==candidateSource &&
    identities["baseline"]["dw.tools.math.numerics"]!=identities["candidate"]["dw.tools.math.numerics"],"Candidate source/binary delta.");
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
        var output=Run(workspace,Math.Min(90000,remaining),built[variant],"--measure-numerical");
        Need(output.Contains("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS",StringComparison.Ordinal) &&
            output.Contains("MATH-NUMERICAL-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS",StringComparison.Ordinal),"Measured workload oracle "+variant);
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
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==historicalInputs[path],"Original/current input drift.");
    if(path!=tool+"/Program.cs")Need(Hash(Under(baseline,path))==digest,"Baseline drift.");
    if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(candidate,path))==digest,"Candidate unrelated drift.");
}
Need(File.ReadAllText(Under(candidate,product))==candidateSource &&
    File.ReadAllText(Under(baseline,tool+"/Program.cs"))==experimentProgram &&
    File.ReadAllText(Under(candidate,tool+"/Program.cs"))==experimentProgram &&
    Hash(Under(baseline,tool+"/M12GenericMathKernelCorpus.cs"))==fixtureHash &&
    Hash(Under(candidate,tool+"/M12GenericMathKernelCorpus.cs"))==fixtureHash &&
    Hash(Under(baseline,tool+"/M12NumericalOutputOwnershipCorpus.cs"))==ownershipFixtureHash &&
    Hash(Under(candidate,tool+"/M12NumericalOutputOwnershipCorpus.cs"))==ownershipFixtureHash,"Experiment source integrity.");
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
var target=comparisons.Single(x=>x.Workload=="numerical-matrix-add");
static bool NonRegression(Comparison c)=>c.MedianPairedRatio<=1.15 && c.CandidateBytes<=c.BaselineBytes;
bool material=(target.BaselineBytes>0 && target.CandidateBytes<=target.BaselineBytes*0.75) || target.MedianPairedRatio<=0.80;
bool targetSafe=NonRegression(target);
bool ordinarySafe=comparisons.Where(x=>x.Workload!=target.Workload && !x.Workload.StartsWith("numerical-dot-",StringComparison.Ordinal)).All(NonRegression);
bool eligible=material && targetSafe && ordinarySafe;
var report=new
{
    schemaVersion=1,sourceReferenceSha256=originalReportSha,integrationReferenceSha256=integrationReportSha,admittedExactSourceSha256=exactSourceSha,contiguousReferenceSha256=contiguousReportSha,admittedContiguousSourceSha256=contiguousSourceSha,sourceCommit="569a5a5d9c22c3e640bf99bb60226653b741be9f",
    sdk=sdks,tfm="net11.0",configuration="Release",inputHashes=inputs,fixtureSha256=fixtureHash,ownershipFixtureSha256=ownershipFixtureHash,driverSha256=Hash(driverPath),
    protocolSha256=Hash(protocolPath),baselineSourceSha256=Hash(Under(baseline,product)),candidateSourceSha256=Hash(Under(candidate,product)),
    experimentProgramSha256=Hash(Under(baseline,tool+"/Program.cs")),binaryHashes=identities,launches,samples,comparisons,
    workloadPlan=workloads,oracles,ownershipOracles,oracleCasesPerBuild=168,ownershipCasesPerBuild=36,ownershipRefusalsPerBuild=6,ownershipControlsPerBuild=8,material,targetSafe,ordinarySafe,eligible,measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Report size.");
var reportPath=Under(root,"comparison-report.json");
File.WriteAllBytes(reportPath,bytes);
foreach(var comparison in comparisons)Console.WriteLine("MATH-RS518-WORKLOAD|"+JsonSerializer.Serialize(comparison));
Console.WriteLine("MATH-RS518-OUTPUT-ALLOCATION|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|pairs=3|samples=252|oracleCasesPerBuild=168|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8"+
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
