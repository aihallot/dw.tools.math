#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
const string testRoot="tests/projects/dw.tools.math.numerics.tests";
const string testPath=testRoot+"/M12NumericalOutputAllocationIntegrationTests.cs";
const string priorTestPath=testRoot+"/M12ContiguousNumericalAccessIntegrationTests.cs";
const string tool="tools/dw.tools.math.benchmarks";
const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
const string experimentDriver="docs/engineering/ProbeM12NumericalOutputAllocation.cs";
const string ownershipFixture="docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs";
const string ledgerPath="docs/engineering/m12-output-allocation-evidence-rs518.json";
const string experimentRoot="build/artifacts/m12-output-allocation-0f0002e6ef97";
const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
const string ownership="MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS";
var ledger=Read(ledgerPath);
Need(S(ledger,"sourceResultCommit")=="b01b95d801af3e26a30162a29003fbcb881b1755" && B(ledger,"eligible") &&
    S(ledger,"workspace")==experimentRoot && S(ledger,"oracleMarker")==oracle && S(ledger,"ownershipMarker")==ownership &&
    S(ledger,"reportSha256")=="a292684d27399ba5d98aaac72e39512539179e10d15aff9fca1aac28d7346e6b","Verified candidate ledger.");
var reportPath=Under(experimentRoot,"comparison-report.json");
Need(Hash(reportPath)==S(ledger,"reportSha256"),"Retained report identity.");
var experiment=Read(reportPath);
Need(B(experiment,"eligible") && S(experiment,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
    Hash(Under(originalRoot,"measurement-report.json"))==S(experiment,"sourceReferenceSha256") &&
    Hash(experimentDriver)==S(experiment,"driverSha256") && Hash(fixture)==S(experiment,"fixtureSha256") &&
    Hash(ownershipFixture)==S(experiment,"ownershipFixtureSha256") && S(experiment["ownershipOracles"]!,"baseline")==ownership &&
    S(experiment["ownershipOracles"]!,"candidate")==ownership,"Retained experiment scope.");
const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
const string exactIntegrationRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
var integrationPath=Under(exactIntegrationRoot,"integration-report.json");
Need(Hash(integrationPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
    Hash(integrationPath)==S(experiment,"integrationReferenceSha256") &&
    S(experiment,"admittedExactSourceSha256")==exactSourceSha,"Prior exact integration identity.");
var exactIntegration=Read(integrationPath);
Need(S(exactIntegration,"currentSourceSha256")==exactSourceSha &&
    Hash(Under(exactIntegrationRoot,exactProduct))==exactSourceSha,"Prior admitted exact source.");
const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
var contiguousPath=Under(contiguousRoot,"integration-report.json");
Need(Hash(contiguousPath)=="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36" &&
    Hash(contiguousPath)==S(experiment,"contiguousReferenceSha256") &&
    S(experiment,"admittedContiguousSourceSha256")==contiguousSha,"Prior contiguous integration identity.");
var contiguous=Read(contiguousPath);
Need(S(contiguous,"currentSourceSha256")==contiguousSha && S(contiguous,"candidateSourceSha256")==contiguousSha &&
    S(contiguous,"admittedExactSourceSha256")==exactSourceSha && S(contiguous,"integrationReferenceSha256")==Hash(integrationPath) &&
    Hash(Under(contiguousRoot,product))==contiguousSha,"Prior contiguous source.");
var priorInputs=contiguous["currentInputHashes"]!.AsObject();
Need(priorInputs.Count==55,"Prior integration roster.");
var historical=Read(Under(originalRoot,"measurement-report.json"))["inputHashes"]!.AsObject();
var inputs=experiment["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==44 && historical.Count==44 && inputs.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
    inputs.ContainsKey(product) && inputs.ContainsKey(exactProduct) && inputs.ContainsKey(tool+"/Program.cs"),"Historical and reconciled graph.");
var candidateSource=Under(experimentRoot,"candidate/"+product);
Need(Hash(candidateSource)==S(experiment,"candidateSourceSha256") &&
    Hash(Under(experimentRoot,"baseline/"+product))==S(experiment,"baselineSourceSha256") &&
    Hash(product)==S(experiment,"candidateSourceSha256") &&
    S(experiment,"baselineSourceSha256")==inputs[product] &&
    S(experiment,"candidateSourceSha256")!=inputs[product],"Exact retained candidate bytes.");
var currentHashes=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var (path,digest) in inputs)
{
    string previous=S(historical,path);
    Need(Hash(Under(originalRoot,path))==previous && digest==(path==exactProduct?exactSourceSha:path==product?contiguousSha:previous) && S(priorInputs,path)==digest,"Historical graph and admitted deltas "+path);
    string actual=Hash(path);
    Need(actual==(path==product?S(experiment,"candidateSourceSha256"):digest),"Unexpected current source delta "+path);
    currentHashes.Add(path,actual);
}
var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
Need(Hash(snapshotPath)=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e","Historical test graph snapshot.");
var snapshot=Read(snapshotPath)["inputs"]!.AsObject();
var tests=snapshot.Where(x=>x.Key.StartsWith(testRoot+"/",StringComparison.Ordinal))
    .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(tests.Count==10 && !tests.ContainsKey(testPath) && !tests.ContainsKey(priorTestPath),"Historical test input roster.");
foreach(var (path,digest) in tests)
{
    Need(Hash(path)==digest && Hash(Under(snapshotRoot,path))==digest && S(priorInputs,path)==digest,"Historical test input "+path);
    currentHashes.Add(path,digest);
}
Need(Hash(priorTestPath)==S(priorInputs,priorTestPath) && Hash(Under(contiguousRoot,priorTestPath))==S(priorInputs,priorTestPath),"Previously admitted test identity.");
currentHashes.Add(priorTestPath,Hash(priorTestPath));
currentHashes.Add(testPath,Hash(testPath));
var actualTestPaths=Directory.EnumerateFiles(testRoot,"*",SearchOption.AllDirectories)
    .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
    .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
Need(actualTestPaths.SetEquals(currentHashes.Keys.Where(x=>x.StartsWith(testRoot+"/",StringComparison.Ordinal))),"Complete current test roster.");
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
var retainedHashes=new Dictionary<string,string>(StringComparer.Ordinal);
retainedHashes.Add(reportPath,S(ledger,"reportSha256"));
retainedHashes.Add(candidateSource,S(experiment,"candidateSourceSha256"));
retainedHashes.Add(contiguousPath,Hash(contiguousPath));
retainedHashes.Add(integrationPath,Hash(integrationPath));
foreach(var variant in new[]{"baseline","candidate"})
{
    var binaries=experiment["binaryHashes"]![variant]!.AsObject();
    Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Retained assembly roster.");
    foreach(var name in assemblies)
    {
        string digest=S(binaries,name);
        string producer=Under(experimentRoot,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll");
        string consumer=Under(experimentRoot,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll");
        Need(Hash(producer)==digest && Hash(consumer)==digest,"Retained assembly identity.");
        retainedHashes.TryAdd(producer,digest);
        retainedHashes.TryAdd(consumer,digest);
    }
}
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-output-allocation-integration-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
foreach(var (path,digest) in currentHashes)
{
    string copy=Under(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(path,copy,overwrite:false);
    Need(Hash(copy)==digest,"Isolated source copy "+path);
}
File.WriteAllText(Under(root,"Directory.Build.targets"),"<Project />\n");
var programPath=tool+"/Program.cs";
var retainedProgram=Under(experimentRoot,"candidate/"+programPath);
Need(Hash(retainedProgram)==S(experiment,"experimentProgramSha256"),"Verified isolated benchmark mode.");
File.Copy(retainedProgram,Under(root,programPath),overwrite:true);
File.Copy(fixture,Under(root,tool+"/M12GenericMathKernelCorpus.cs"),overwrite:false);
File.Copy(ownershipFixture,Under(root,tool+"/M12NumericalOutputOwnershipCorpus.cs"),overwrite:false);
Need(Hash(Under(root,programPath))==S(experiment,"experimentProgramSha256") &&
    Hash(Under(root,tool+"/M12GenericMathKernelCorpus.cs"))==S(experiment,"fixtureSha256") &&
    Hash(Under(root,tool+"/M12NumericalOutputOwnershipCorpus.cs"))==S(experiment,"ownershipFixtureSha256"),"Exact oracle fixtures and mode.");
var sdk=Run(root,30000,"--version").Trim();
Need(sdk=="11.0.100","SDK pin.");
var testProject=Under(root,testRoot+"/dw.tools.math.numerics.tests.csproj");
var benchProject=Under(root,tool+"/dw.tools.math.benchmarks.csproj");
foreach(var project in new[]{testProject,benchProject})
{
    _=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
        "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    _=Run(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
}
string Built(string name)=>Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll");
string[] classes=["M3W01C02Tests","M12ContiguousNumericalAccessIntegrationTests","M12NumericalOutputAllocationIntegrationTests"];
var filter=string.Join("|",classes.Select(x=>"FullyQualifiedName~"+x+"."));
var results=Under(root,"test-results");
Directory.CreateDirectory(results);
_=Run(root,180000,"test",testProject,"-c","Release","--no-build","--no-restore","--filter",filter,
    "--results-directory",results,"--logger","trx;LogFileName=focused.trx");
var trxPath=Under(root,"test-results/focused.trx");
Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX size.");
using var reader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
var trx=XDocument.Load(reader);
var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
    x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
Need((int?)counters.Attribute("total")==25 && (int?)counters.Attribute("executed")==25 &&
    (int?)counters.Attribute("passed")==25 && (int?)counters.Attribute("failed")==0 &&
    outcomes.Length==25 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal).SetEquals(classes) &&
    tested.Where(x=>((string)x.Attribute("className")!).EndsWith(".M12ContiguousNumericalAccessIntegrationTests",StringComparison.Ordinal))
        .Select(x=>(string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{
            "RectangularProductsPreserveRowAndColumnOffsets","OrderedCancellationAndSignedZeroAreUnchanged",
            "ProductAndIntermediateSumOverflowRemainRefusals","MaximumWorkAndVectorBoundsRemainExplicit"}) &&
    tested.Where(x=>((string)x.Attribute("className")!).EndsWith(".M12NumericalOutputAllocationIntegrationTests",StringComparison.Ordinal))
        .Select(x=>(string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{
            "AdditionPreservesBitsAndIndependentStorage","RectangularComputedResultsRetainOwnership",
            "LateOverflowAndShapeRefusalsPreserveInputs","PublicEnumerationAndFiniteBoundariesRemainExplicit"}),"Focused test roster.");
var benchmark=Built("dw.tools.math.benchmarks");
var observedOracles=Run(root,90000,benchmark,"--self-test-generic-math-kernel").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
Need(observedOracles.SequenceEqual(new[]{oracle,ownership}),"Fresh integrated corpus identities.");
var observedOracle=observedOracles[0];
var observedOwnership=observedOracles[1];
var legacy=Run(root,90000,benchmark,"--self-test-numerical").Trim();
Need(legacy.Contains("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS",StringComparison.Ordinal),"Existing numerical controls.");
var quantileOracle=Run(root,90000,benchmark,"--self-test-quantiles").Trim();
Need(quantileOracle.Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),
    "Existing finite and exact quantile controls.");
var fresh=assemblies.Append("dw.tools.math.numerics.tests").ToDictionary(x=>x,x=>Hash(Built(x)),StringComparer.Ordinal);
foreach(var name in assemblies)
    Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==fresh[name],"Benchmark consumer "+name);
foreach(var name in new[]{"dw.quantities","dw.tools.math.ir","dw.tools.math.numerics"})
    Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.numerics.tests/Release/net11.0/"+name+".dll"))==fresh[name],"Test consumer "+name);
foreach(var (path,digest) in retainedHashes)Need(Hash(path)==digest,"Retained artifact changed "+path);
foreach(var (path,digest) in currentHashes)
    Need(Hash(path)==digest && (path==programPath?Hash(Under(root,path))==S(experiment,"experimentProgramSha256"):Hash(Under(root,path))==digest),"Source drift "+path);
var receipt=new
{
    schemaVersion=1,sourceCommit="1f0fe53a28785c07632941438549c4144ad4a0a8",experimentReportSha256=S(ledger,"reportSha256"),
    candidateSourceSha256=S(experiment,"candidateSourceSha256"),currentSourceSha256=currentHashes[product],currentInputHashes=currentHashes,
    experimentProgramSha256=S(experiment,"experimentProgramSha256"),fixtureSha256=S(experiment,"fixtureSha256"),ownershipFixtureSha256=S(experiment,"ownershipFixtureSha256"),
    sdk,tfm="net11.0",configuration="Release",binaryHashes=fresh,focusedTests=25,trxSha256=Hash(trxPath),oracle=observedOracle,ownershipOracle=observedOwnership,
    legacyOracle=legacy,quantileOracle,oracleCases=168,oracleRefusals=39,admittedExactSourceSha256=exactSourceSha,integrationReferenceSha256=Hash(integrationPath),admittedContiguousSourceSha256=contiguousSha,contiguousReferenceSha256=Hash(contiguousPath),ownershipCases=36,ownershipRefusals=6,ownershipControls=8,lockedRestore=true,auditEnabled=true,publication=false
};
var receiptPath=Under(root,"integration-report.json");
File.WriteAllBytes(receiptPath,JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("MATH-RS520-INTEGRATED-OUTPUT-ALLOCATION|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(receiptPath)+"|reportBytes="+new FileInfo(receiptPath).Length+"|sourceSha256="+currentHashes[product]+
    "|candidateSourceSha256="+S(experiment,"candidateSourceSha256")+"|numericsSha256="+fresh["dw.tools.math.numerics"]+
    "|trxSha256="+Hash(trxPath)+"|historicalInputs=44|admittedSourceDeltas=2|historicalTestInputs=10|priorTestFiles=1|newTestFiles=1|focusedPassed=25|oracleCases=168|oracleRefusals=39|ownershipCases=36|ownershipRefusals=6|ownershipControls=8|audit=true|publication=false|PASS");

static string Under(string root,string path)
{
    Need(!Path.IsPathRooted(path) && !path.Contains('\\') && !path.Contains(':') &&
        !path.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe relative path.");
    return Path.Combine(root,path);
}
static JsonObject Read(string path)=>JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static string S(JsonNode n,string key)=>n[key]!.GetValue<string>();
static bool B(JsonNode n,string key)=>n[key]!.GetValue<bool>();
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("M12 kernel experiment: "+reason);}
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
