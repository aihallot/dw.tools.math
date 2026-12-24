#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string sourcePath="src/projects/dw.quantities/ExactRationalBudget.cs";
const string testPath="tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs";
var repo=Path.GetFullPath(".");
using var pinDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
var pin=pinDoc.RootElement;
Need(Text(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace")=="build/artifacts/m12-rs440-f592afe88f61","RS440 identity.");
var retained=Path.Combine(repo,Text(pin,"workspace"));
var snapshot=Path.Combine(retained,"source-snapshot.json");
var identities=Path.Combine(retained,"assembly-identities.json");
Need(Hash(snapshot)==Text(pin,"sourceSnapshotSha256") && Hash(identities)==Text(pin,"identityReportSha256"),"Historical snapshot identity.");
using var inputDoc=JsonDocument.Parse(File.ReadAllText(snapshot));
var inputs=inputDoc.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned roster.");
var expectedChanges=new HashSet<string>(StringComparer.Ordinal){sourcePath,testPath};
Need(expectedChanges.All(inputs.ContainsKey),"Repair paths not pinned.");
var hashes=inputs.Keys.ToDictionary(x=>x,x=>Hash(Path.Combine(repo,x)),StringComparer.Ordinal);
Need(hashes.Where(x=>x.Value!=inputs[x.Key]).Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedChanges),"Unexpected current build input delta.");
using var previousDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-multiply-budget-evidence-rs456.json"));
var previous=previousDoc.RootElement;
Need(Text(previous,"sourceResultCommit")=="c5841bc8e10b1f90ec99ff7bef48c172cffd2220" &&
    Text(previous,"workspace")=="build/artifacts/m12-multiply-green-543be22fc457","RS456 identity.");
var previousRoot=Path.Combine(repo,Text(previous,"workspace"));
var previousDeltas=previous.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
Need(previousDeltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(expectedChanges),"Prior source delta roster.");
var previousHashes=inputs.ToDictionary(x=>x.Key,x=>previousDeltas.TryGetValue(x.Key,out var row)?Text(row,"currentSha256"):x.Value,StringComparer.Ordinal);
Need(previousDeltas.All(x=>Text(x.Value,"oldSha256")==inputs[x.Key]),"Prior source delta origin.");
Need(hashes.Where(x=>x.Value!=previousHashes[x.Key]).Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedChanges),"Unexpected RS456-to-current delta.");
var oldSource=Normalize(File.ReadAllText(Path.Combine(previousRoot,sourcePath)));
const string oldAdd="""
        var denominator = left.Denominator * right.Denominator;
        return new ExactRational(numerator, denominator);
""";
const string newAdd="""
        var denominator = left.Denominator * right.Denominator;
        RequireWithin(denominator, maxBits);
        return new ExactRational(numerator, denominator);
""";
Need(oldSource.IndexOf(oldAdd,StringComparison.Ordinal)>=0 &&
    oldSource.IndexOf(oldAdd,StringComparison.Ordinal)==oldSource.LastIndexOf(oldAdd,StringComparison.Ordinal),"RS456 Add body.");
Need(Normalize(File.ReadAllText(sourcePath))==oldSource.Replace(oldAdd,newAdd,StringComparison.Ordinal),"Only the exact Add denominator check is admitted.");
var oldTests=Normalize(File.ReadAllText(Path.Combine(previousRoot,testPath))).TrimEnd();
Need(oldTests.EndsWith('}') && Normalize(File.ReadAllText(testPath)).StartsWith(oldTests[..^1],StringComparison.Ordinal),"Existing tests changed.");
var historical=new Dictionary<string,string>(StringComparer.Ordinal)
{
    [snapshot]=Text(pin,"sourceSnapshotSha256"),[identities]=Text(pin,"identityReportSha256")
};
foreach(var witness in pin.GetProperty("assemblies").EnumerateArray().Where(x=>Text(x,"assemblyName") is "dw.quantities" or "dw.tools.math.statistics"))
{
    var name=Text(witness,"assemblyName");
    historical.Add(Path.Combine(retained,Text(witness,"targetPath")),Text(witness,"sha256"));
    historical.Add(Path.Combine(retained,"build","artifacts","obj",name,"project.assets.json"),Text(witness,"assetsSha256"));
}
Need(historical.Count==6,"Historical selected binary roster.");
foreach(var (ledgerPath,fileName) in new[]{
    ("docs/engineering/m12-benchmark-measurement-evidence-rs449.json","measurement-report.json"),
    ("docs/engineering/m12-benchmark-coverage-evidence-rs450.json","coverage-observation.json")})
{
    using var ledger=JsonDocument.Parse(File.ReadAllText(ledgerPath));
    historical.Add(Path.Combine(repo,Text(ledger.RootElement,"workspace"),fileName),Text(ledger.RootElement,"reportSha256"));
}
var previousTestDir=Path.Combine(previousRoot,"build","artifacts","bin","dw.quantities.tests","Release","net11.0");
historical.Add(Path.Combine(previousRoot,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll"),Text(previous,"dllSha256"));
historical.Add(Path.Combine(previousTestDir,"dw.quantities.dll"),Text(previous,"dllSha256"));
historical.Add(Path.Combine(previousTestDir,"dw.quantities.tests.dll"),Text(previous,"testDllSha256"));
historical.Add(Path.Combine(previousRoot,"test-results","focused.trx"),Text(previous,"trxSha256"));
Need(historical.Count==12,"Historical and RS456 artifact roster.");
void CheckOriginals()
{
    Need(inputs.All(x=>Hash(Path.Combine(retained,x.Key))==x.Value) &&
        hashes.All(x=>Hash(Path.Combine(repo,x.Key))==x.Value) &&
        previousHashes.All(x=>Hash(Path.Combine(previousRoot,x.Key))==x.Value) &&
        historical.All(x=>Hash(x.Key)==x.Value),"Historical or current input drift.");
}
CheckOriginals();
foreach(var path in expectedChanges.Order(StringComparer.Ordinal))
    Console.WriteLine("MATH-RS458-SOURCE-DELTA|path="+path+"|originalSha256="+inputs[path]+"|previousSha256="+previousHashes[path]+"|currentSha256="+hashes[path]+"|PASS");
var callerPaths=inputs.Keys.Where(x=>x.StartsWith("src/projects/",StringComparison.Ordinal) && x.EndsWith(".cs",StringComparison.Ordinal) &&
    x!=sourcePath && File.ReadAllText(x).Contains("ExactRationalBudget",StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToArray();
foreach(var path in callerPaths)
    Console.WriteLine("MATH-RS458-LEXICAL-CALLER|path="+path+"|review=type-name-reference");
Console.WriteLine("MATH-RS458-HISTORICAL|retainedInputs=294|changedCurrentInputs=2|unchangedCurrentInputs=292|historicalArtifacts=12|priorSnapshotInputs=294|historicalReplay=false|lexicalCallerPaths="+callerPaths.Length+"|PASS");

var root=Path.Combine(repo,"build","artifacts","m12-add-green-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
foreach(var (relative,digest) in hashes)
{
    var copy=Path.Combine(root,relative);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(Path.Combine(repo,relative),copy,overwrite:false);
    Need(Hash(copy)==digest,"Current source copy drift: "+relative);
}
File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
var sdk=Run(root,root,30000,"--version").Output.Trim();
Need(sdk=="11.0.100","SDK pin.");
const string testName="dw.quantities.tests";
var project=Path.Combine(root,"tests","projects",testName,testName+".csproj");
_=Run(root,root,180000,"restore",project,"--locked-mode","--configfile",Path.Combine(root,"NuGet.config"),
    "--packages",Path.Combine(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
var dll=Path.Combine(root,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll");
var testDll=Path.Combine(root,"build","artifacts","bin",testName,"Release","net11.0",testName+".dll");
var dllHash=Hash(dll);
var testHash=Hash(testDll);
// Use the exact pinned assembly identity already verified by CheckOriginals.
// Reconstructing a dictionary path from separate segments can change slash
// spelling on Windows without changing the underlying file.
var originalQuantities=pin.GetProperty("assemblies").EnumerateArray()
    .Single(x=>Text(x,"assemblyName")=="dw.quantities");
var originalQuantitiesHash=Text(originalQuantities,"sha256");
Need(Hash(Path.Combine(Path.GetDirectoryName(testDll)!,"dw.quantities.dll"))==dllHash &&
    dllHash!=originalQuantitiesHash && dllHash!=Text(previous,"dllSha256"),"Current binary identity.");
string[] classes=["M1W01C01BudgetTests","M11ExactInt64ScalingTests","M11ExactInt64ScalingVerificationTests"];
var filter=string.Join("|",classes.Select(x=>"FullyQualifiedName~"+x+"."));
var resultDir=Path.Combine(root,"test-results");
Directory.CreateDirectory(resultDir);
_=Run(root,root,120000,"test",project,"-c","Release","--no-build","--no-restore","--filter",filter,
    "--results-directory",resultDir,"--logger","trx;LogFileName=focused.trx");
var trxPath=Path.Combine(resultDir,"focused.trx");
Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX size.");
using var xmlReader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
var trx=XDocument.Load(xmlReader);
var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
    x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
var tested=results.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
var testedClasses=tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal);
var testedNames=tested.Select(x=>(string)x.Attribute("name")!).ToHashSet(StringComparer.Ordinal);
Need((int?)counters.Attribute("total")==15 && (int?)counters.Attribute("executed")==15 &&
    (int?)counters.Attribute("passed")==15 && (int?)counters.Attribute("failed")==0 &&
    results.Length==15 && testedClasses.SetEquals(classes) && results.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    testedNames.IsSupersetOf(new[]{"MultiplyChecksBothProductsAtTheAmbiguousBitBoundary",
        "MultiplyMatchesIndependentRawIntegerBudgetAndReduction","MultiplyPreservesRawIntermediatePolicyAndUnbudgetedExactness",
        "AddChecksRawDenominatorBeforeReduction","AddMatchesIndependentRawIntegerBudgetAndConservativeSumPolicy",
        "AddPreservesConservativeRefusalAndUnbudgetedExactness"}),"Focused test roster or outcome.");
CheckOriginals();
Need(hashes.All(x=>Hash(Path.Combine(root,x.Key))==x.Value) && Hash(dll)==dllHash && Hash(testDll)==testHash,"Current snapshot drift.");
Console.WriteLine("MATH-RS458-ADD-GREEN|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|sdk="+sdk+"|classes=3|passed=15|addCases=7776|multiplyCases=7776|newTests=3|priorTests=12|dllSha256="+dllHash+
    "|testDllSha256="+testHash+"|trxSha256="+Hash(trxPath)+"|lockedRestore=true|audit=true|publication=false|PASS");

static string Normalize(string text)=>text.Replace("\r\n","\n",StringComparison.Ordinal);
static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var input=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(input));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 Add GREEN: "+message);}
static (string Output,long ElapsedTicks) Run(string directory,string isolated,int timeout,params string[] arguments)
{
    var info = new ProcessStartInfo("dotnet") { WorkingDirectory=directory, UseShellExecute=false,
        RedirectStandardOutput=true, RedirectStandardError=true };
    info.Environment["NUGET_PACKAGES"]=Path.Combine(isolated,"packages");
    info.Environment["NUGET_HTTP_CACHE_PATH"]=Path.Combine(isolated,"http-cache");
    info.Environment["NUGET_PLUGINS_CACHE_PATH"]=Path.Combine(isolated,"plugins-cache");
    foreach(var argument in arguments) info.ArgumentList.Add(argument);
    var start = Stopwatch.GetTimestamp();
    using var process = Process.Start(info) ?? throw new InvalidOperationException("dotnet unavailable.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(timeout))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException("dotnet "+arguments[0]);
    }
    var elapsed = Stopwatch.GetTimestamp()-start;
    var output = stdout.GetAwaiter().GetResult();
    var errors = stderr.GetAwaiter().GetResult();
    Need(output.Length <= 1_048_576 && errors.Length <= 1_048_576,"Process output budget.");
    if (process.ExitCode != 0) throw new InvalidDataException("dotnet failed: "+arguments[0]+"\n"+output+"\n"+errors);
    if (arguments[0] != "--version" && !arguments[0].EndsWith(".dll",StringComparison.Ordinal)) Console.WriteLine(output);
    if (!string.IsNullOrWhiteSpace(errors)) Console.WriteLine(errors);
    return (output,elapsed);
}
