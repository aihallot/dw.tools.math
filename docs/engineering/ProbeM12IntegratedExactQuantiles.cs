#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
const string testRoot="tests/projects/dw.tools.math.statistics.tests";
const string testPath=testRoot+"/M12ExactQuantileSelectionIntegrationTests.cs";
const string tool="tools/dw.tools.math.benchmarks";
const string fixture="docs/engineering/fixtures/M12ExactQuantileCorpus.cs";
const string experimentDriver="docs/engineering/ProbeM12ExactQuantileSelection.cs";
const string ledgerPath="docs/engineering/m12-exact-quantile-selection-evidence-rs506.json";
const string experimentRoot="build/artifacts/m12-exact-quantile-selection-cf6625a509cf";
const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
const string oracle="MATH-RS506-EXACT-CORPUS|cases=672|controls=11|sha256=1af9a60fda4a99a77bf079ed265ce9a66d2a178784a85d5f0e132305a9878a56|PASS";
var ledger=Read(ledgerPath);
Need(S(ledger,"sourceResultCommit")=="629afd31b887acc23bc4110c53c1074ed0e1133d" && B(ledger,"eligible") &&
    S(ledger,"workspace")==experimentRoot && S(ledger,"oracleMarker")==oracle &&
    S(ledger,"reportSha256")=="91da02a87d7309eb72f3437d342ccabfd8bdc2b2d9030d4f2567d7f69562de46","Verified candidate ledger.");
var reportPath=Under(experimentRoot,"comparison-report.json");
Need(Hash(reportPath)==S(ledger,"reportSha256"),"Retained report identity.");
var experiment=Read(reportPath);
Need(B(experiment,"eligible") && S(experiment,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
    Hash(Under(originalRoot,"measurement-report.json"))==S(experiment,"sourceReferenceSha256") &&
    Hash(experimentDriver)==S(experiment,"driverSha256") && Hash(fixture)==S(experiment,"fixtureSha256"),"Retained experiment scope.");
var historical=Read(Under(originalRoot,"measurement-report.json"));
Need(JsonNode.DeepEquals(historical["inputHashes"],experiment["inputHashes"]),"Exact reference roster.");
var inputs=experiment["inputHashes"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==44 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Historical graph.");
static string Normalize(string s)=>s.Replace("\r\n","\n",StringComparison.Ordinal);
var candidateSource=Under(experimentRoot,"candidate/"+product);
Need(Hash(candidateSource)==S(experiment,"candidateSourceSha256") &&
    Hash(Under(experimentRoot,"baseline/"+product))==S(experiment,"baselineSourceSha256") &&
    Normalize(File.ReadAllText(product))==Normalize(File.ReadAllText(candidateSource)),"Exact integrated method identity.");
var currentHashes=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var (path,digest) in inputs)
{
    Need(Hash(Under(originalRoot,path))==digest,"Original graph drift "+path);
    string actual=Hash(path);
    Need(path==product?actual!=digest:actual==digest,"Unexpected source delta "+path);
    currentHashes.Add(path,actual);
}
var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
Need(Hash(snapshotPath)=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e","Historical test graph snapshot.");
var snapshot=Read(snapshotPath)["inputs"]!.AsObject();
var tests=snapshot.Where(x=>x.Key.StartsWith(testRoot+"/",StringComparison.Ordinal))
    .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(tests.Count==19 && !tests.ContainsKey(testPath),"Historical test input roster.");
foreach(var (path,digest) in tests)
{
    Need(Hash(path)==digest && Hash(Under(snapshotRoot,path))==digest,"Historical test input "+path);
    currentHashes.Add(path,digest);
}
currentHashes.Add(testPath,Hash(testPath));
var actualTestPaths=Directory.EnumerateFiles(testRoot,"*",SearchOption.AllDirectories)
    .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
    .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
Need(actualTestPaths.SetEquals(currentHashes.Keys.Where(x=>x.StartsWith(testRoot+"/",StringComparison.Ordinal))),"Complete current test roster.");
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
var retainedHashes=new Dictionary<string,string>(StringComparer.Ordinal);
retainedHashes.Add(reportPath,S(ledger,"reportSha256"));
retainedHashes.Add(candidateSource,S(experiment,"candidateSourceSha256"));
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
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-exact-quantile-integration-"+Guid.NewGuid().ToString("N")[..12]));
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
File.Copy(fixture,Under(root,tool+"/M12ExactQuantileCorpus.cs"),overwrite:false);
Need(Hash(Under(root,programPath))==S(experiment,"experimentProgramSha256") &&
    Hash(Under(root,tool+"/M12ExactQuantileCorpus.cs"))==S(experiment,"fixtureSha256"),"Exact oracle fixture and mode.");
var sdk=Run(root,30000,"--version").Trim();
Need(sdk=="11.0.100","SDK pin.");
var testProject=Under(root,testRoot+"/dw.tools.math.statistics.tests.csproj");
var benchProject=Under(root,tool+"/dw.tools.math.benchmarks.csproj");
foreach(var project in new[]{testProject,benchProject})
{
    _=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
        "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    _=Run(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
}
string Built(string name)=>Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll");
string[] classes=["M11LargerSampleQuantilesTests","M11LargerSampleQuantilesVerificationTests","M12ExactQuantileSelectionIntegrationTests"];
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
Need((int?)counters.Attribute("total")==12 && (int?)counters.Attribute("executed")==12 &&
    (int?)counters.Attribute("passed")==12 && (int?)counters.Attribute("failed")==0 &&
    outcomes.Length==12 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal).SetEquals(classes) &&
    tested.Where(x=>((string)x.Attribute("className")!).EndsWith(".M12ExactQuantileSelectionIntegrationTests",StringComparison.Ordinal))
        .Select(x=>(string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{
            "ThresholdAndAdjacentRanksMatchExactClosedForm","WideOperandsAndRepeatedRanksRemainCanonical",
            "LargeSelectionKeepsEndpointAndIntermediateRefusalSemantics","SelectionConsumesAndDisposesOnlyTheDeclaredSample"}),"Focused test roster.");
var benchmark=Built("dw.tools.math.benchmarks");
var observedOracle=Run(root,90000,benchmark,"--self-test-exact-quantile-selection").Trim();
Need(observedOracle==oracle,"Fresh integrated corpus identity.");
var legacy=Run(root,90000,benchmark,"--self-test-quantiles").Trim();
Need(legacy.Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),
    "Existing finite and exact quantile controls.");
var fresh=assemblies.Append("dw.tools.math.statistics.tests").ToDictionary(x=>x,x=>Hash(Built(x)),StringComparer.Ordinal);
foreach(var name in assemblies)
    Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==fresh[name],"Benchmark consumer "+name);
foreach(var name in new[]{"dw.quantities","dw.tools.math.statistics"})
    Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.statistics.tests/Release/net11.0/"+name+".dll"))==fresh[name],"Test consumer "+name);
foreach(var (path,digest) in retainedHashes)Need(Hash(path)==digest,"Retained artifact changed "+path);
foreach(var (path,digest) in currentHashes)
    Need(Hash(path)==digest && (path==programPath?Hash(Under(root,path))==S(experiment,"experimentProgramSha256"):Hash(Under(root,path))==digest),"Source drift "+path);
var receipt=new
{
    schemaVersion=1,sourceCommit="8a5eadb55a0786bfa65b4ac8256fa9896b0f4adb",experimentReportSha256=S(ledger,"reportSha256"),
    candidateSourceSha256=S(experiment,"candidateSourceSha256"),currentSourceSha256=currentHashes[product],currentInputHashes=currentHashes,
    experimentProgramSha256=S(experiment,"experimentProgramSha256"),fixtureSha256=S(experiment,"fixtureSha256"),
    sdk,tfm="net11.0",configuration="Release",binaryHashes=fresh,focusedTests=12,trxSha256=Hash(trxPath),oracle=observedOracle,
    legacyOracle=legacy,oracleCases=672,oracleControls=11,lockedRestore=true,auditEnabled=true,publication=false
};
var receiptPath=Under(root,"integration-report.json");
File.WriteAllBytes(receiptPath,JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("MATH-RS508-INTEGRATED-EXACT-QUANTILES|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(receiptPath)+"|reportBytes="+new FileInfo(receiptPath).Length+"|sourceSha256="+currentHashes[product]+
    "|candidateSourceSha256="+S(experiment,"candidateSourceSha256")+"|statisticsSha256="+fresh["dw.tools.math.statistics"]+
    "|trxSha256="+Hash(trxPath)+"|historicalInputs=44|historicalTestInputs=19|newTestFiles=1|focusedPassed=12|oracleCases=672|oracleControls=11|audit=true|publication=false|PASS");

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
