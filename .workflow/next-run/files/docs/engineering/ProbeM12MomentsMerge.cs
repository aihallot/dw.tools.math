#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

if(args is not ["--check-moments-merge"])throw new ArgumentException("Expected --check-moments-merge.");
const string tool="tools/dw.tools.math.benchmarks";
const string fixturePath="docs/engineering/fixtures/M12MomentsMergeCorpus.cs";
const string driverPath="docs/engineering/ProbeM12MomentsMerge.cs";
const string protocolPath="docs/planning/decisions/m12-streaming-moments-merge-experiment-rs512.md";
const string retained="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string referenceSha="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf";
var referencePath=Under(retained,"measurement-report.json");
Need(Hash(referencePath)==referenceSha,"Retained RS499 report identity.");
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
var historicalInputs=reference["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(historicalInputs.Count==44 && historicalInputs.ContainsKey("src/projects/dw.tools.math.statistics/StreamingMoments64.cs") && historicalInputs.ContainsKey(exactProduct) &&
    historicalInputs.ContainsKey(tool+"/Program.cs"),"Historical graph roster.");
var integratedInputs=integration["currentInputHashes"]!.AsObject();
Need(integratedInputs.Count==64 && S(integratedInputs,exactProduct)==exactSourceSha &&
    historicalInputs[exactProduct]!=exactSourceSha,"Admitted graph identity.");
var inputs=historicalInputs.ToDictionary(x=>x.Key,x=>x.Key==exactProduct?exactSourceSha:x.Value,StringComparer.Ordinal);
foreach(var (path,digest) in historicalInputs)
{
    Need(Hash(Under(retained,path))==digest,"Historical input "+path);
    Need(Hash(Under(".",path))==inputs[path] && S(integratedInputs,path)==inputs[path],"Current admitted input "+path);
}
Need(Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Retained integrated source.");
var workloads=new Dictionary<string,int>(StringComparer.Ordinal){["merge-small-four"]=128,["merge-pattern-four"]=16,
    ["merge-long-eight"]=2,["merge-shifted-four"]=16,["merge-shifted-reverse-four"]=16,["merge-uneven-four"]=32};
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-moments-merge-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
foreach(var (path,digest) in inputs)
{
    var destination=Under(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
    File.Copy(Under(".",path),destination,overwrite:false);
    Need(Hash(destination)==digest,"Isolated copy "+path);
}
File.WriteAllText(Under(root,"Directory.Build.targets"),"<Project />\n");
var programPath=tool+"/Program.cs";
var program=File.ReadAllText(programPath);
const string modeAnchor="if (args is [\"--startup\"])";
Need(program.Split(modeAnchor,StringSplitOptions.None).Length==2,"Benchmark mode anchor.");
const string mode= """
if (args is ["--measure-moments-merge", "baseline" or "candidate"])
{
    M12MomentsMergeCorpus.Check();
    ReportHost();
    foreach(var workload in M12MomentsMergeCorpus.Workloads(args[1]=="candidate"))
        Measure(workload.Name,workload.Operations,workload.Compute,workload.Verify);
    ReportMemory();
    Console.WriteLine("MATH-RS512-MERGE-MEASURE|variant="+args[1]+"|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS");
    return;
}
if (args is ["--self-test-moments-merge"])
{
    M12MomentsMergeCorpus.Check();
    return;
}
""";
var experimentProgram=program.Replace(modeAnchor,mode+"\n"+modeAnchor,StringComparison.Ordinal);
File.WriteAllText(Under(root,programPath),experimentProgram);
var fixtureHash=Hash(fixturePath);
File.Copy(fixturePath,Under(root,tool+"/M12MomentsMergeCorpus.cs"),overwrite:false);
Need(Hash(Under(root,tool+"/M12MomentsMergeCorpus.cs"))==fixtureHash,"Fixture copy.");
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
var oracleOutput=Run(root,90000,executable,"--self-test-moments-merge");
var oracle=oracleOutput.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
    .Single(x=>x.StartsWith("MATH-RS512-MERGE-CORPUS|",StringComparison.Ordinal));
Need(System.Text.RegularExpressions.Regex.IsMatch(oracle,@"\AMATH-RS512-MERGE-CORPUS\|cases=84\|outcomes=252\|controls=8\|orderDifferences=[0-9]+\|orderedDifferences=[0-9]+\|sha256=[0-9a-f]{64}\|PASS\z"),"Independent merge corpus.");
var corpusRows=Rows(oracleOutput,"MATH-RS512-MERGE-CASE|");
var rawCorpus=oracleOutput.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
    .Where(x=>x.StartsWith("MATH-RS512-MERGE-CASE|",StringComparison.Ordinal)).ToArray();
Need(corpusRows.Length==84 && rawCorpus.Length==84 &&
    oracle.Contains("|sha256="+Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",rawCorpus))))+"|",StringComparison.Ordinal),"Corpus raw identity.");
Console.WriteLine(oracle);
Need(Run(root,90000,executable,"--self-test-moments").Contains("MATH-MOMENTS-SELFTEST|workloads=6|checkpointBoundaries=6|refusalControls=9|negativeControls=2|PASS",StringComparison.Ordinal),"Existing checkpoint and streaming controls.");
Need(Run(root,90000,executable,"--self-test-quantiles").Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),"Existing quantile controls.");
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
        var output=Run(workspace,Math.Min(90000,remaining),executable,"--measure-moments-merge",variant);
        Need(output.Contains(oracle,StringComparison.Ordinal) &&
            output.Contains("MATH-RS512-MERGE-MEASURE|variant="+variant+"|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS",StringComparison.Ordinal),"Measured oracle "+variant);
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
    Need(Hash(Under(".",path))==digest && Hash(Under(retained,path))==historicalInputs[path],"Current/historical input drift.");
    if(path!=programPath)Need(Hash(Under(root,path))==digest,"Isolated input drift.");
}
Need(File.ReadAllText(Under(root,programPath))==experimentProgram && Hash(Under(root,tool+"/M12MomentsMergeCorpus.cs"))==fixtureHash &&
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
var target=comparisons.Single(x=>x.Workload=="merge-long-eight");
static bool NonRegression(Comparison c)=>c.MedianPairedRatio<=1.15 && c.CandidateBytes<=c.BaselineBytes;
bool material=(target.BaselineBytes>0 && target.CandidateBytes<=target.BaselineBytes*0.75) || target.MedianPairedRatio<=0.80;
bool targetSafe=NonRegression(target);
bool ordinarySafe=comparisons.Where(x=>x.Workload!=target.Workload).All(NonRegression);
bool eligible=material && targetSafe && ordinarySafe;

var report=new
{
    schemaVersion=1,sourceCommit="88c014adac62eac7082a66a7b8c9b33dcd1b1386",sourceReferenceSha256=referenceSha,integrationReferenceSha256=integrationReportSha,admittedExactSourceSha256=exactSourceSha,
    sdk,tfm="net11.0",configuration="Release",inputHashes=inputs,fixtureSha256=fixtureHash,driverSha256=Hash(driverPath),
    protocolSha256=Hash(protocolPath),experimentProgramSha256=Hash(Under(root,programPath)),binaryHashes=identities,launches,samples,comparisons,
    workloadPlan=workloads,oracle,rawCorpus,corpusRows,oracleCases=84,oracleOutcomes=252,oracleControls=8,material,targetSafe,ordinarySafe,eligible,measurementElapsedMilliseconds=measurementClock.ElapsedMilliseconds,
    sameBinary=true,lockedRestore=true,auditEnabled=true,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(report,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Report size.");
var reportPath=Under(root,"comparison-report.json");
File.WriteAllBytes(reportPath,bytes);
foreach(var item in comparisons)Console.WriteLine("MATH-RS512-WORKLOAD|"+JsonSerializer.Serialize(item));
Console.WriteLine("MATH-RS512-MERGE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|pairs=3|samples=252|oracleCases=84|oracleOutcomes=252|oracleControls=8|sameBinary=true"+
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
