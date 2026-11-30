#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string tool="tools/dw.tools.math.benchmarks";
const string programPath=tool+"/Program.cs";
const string statistics="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
const string numerics="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
const string statTests="tests/projects/dw.tools.math.statistics.tests";
const string numTests="tests/projects/dw.tools.math.numerics.tests";
const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
const string exactRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
const string outputRoot="build/artifacts/m12-output-allocation-integration-61c4a964a534";
const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
const string exactSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
const string outputSha="e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe";
const string exactReportSha="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e";
const string contiguousReportSha="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36";
const string outputReportSha="6fef49c9189894b082cc8d59bb02cc3a66bb4b8c3b3799bd9843d5cb59aa83a0";
var retainedReports=new Dictionary<string,string>(StringComparer.Ordinal)
{
    [Under(originalRoot,"measurement-report.json")]="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf",
    [Under(snapshotRoot,"source-snapshot.json")]="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e",
    [Under(exactRoot,"integration-report.json")]=exactReportSha,
    [Under(contiguousRoot,"integration-report.json")]=contiguousReportSha,
    [Under(outputRoot,"integration-report.json")]=outputReportSha,
    ["build/artifacts/m12-quantile-selection-21bb62f5e999/comparison-report.json"]="7d48c0add2c86448369440ae9566a1598294945f46df516aa51c6a99beacffb1"
};
foreach(var (path,digest) in retainedReports)Need(Hash(path)==digest,"Retained report "+path);
var historical=Read(Under(originalRoot,"measurement-report.json"))["inputHashes"]!.AsObject();
var snapshot=Read(Under(snapshotRoot,"source-snapshot.json"))["inputs"]!.AsObject();
var exact=Read(Under(exactRoot,"integration-report.json"));
var contiguous=Read(Under(contiguousRoot,"integration-report.json"));
var output=Read(Under(outputRoot,"integration-report.json"));
foreach(var integration in new[]{exact,contiguous,output})
    Need(B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication") &&
        S(integration,"sdk")=="11.0.100" && S(integration,"tfm")=="net11.0" && S(integration,"configuration")=="Release" &&
        S(integration,"currentSourceSha256")==S(integration,"candidateSourceSha256"),"Retained integration scope.");
Need(S(exact,"currentSourceSha256")==exactSha && S(contiguous,"currentSourceSha256")==contiguousSha &&
    S(output,"currentSourceSha256")==outputSha && S(output,"admittedExactSourceSha256")==exactSha &&
    S(output,"admittedContiguousSourceSha256")==contiguousSha && S(output,"integrationReferenceSha256")==exactReportSha &&
    S(output,"contiguousReferenceSha256")==contiguousReportSha &&
    S(contiguous,"integrationReferenceSha256")==exactReportSha,"Admitted source lineage.");
var exactInputs=exact["currentInputHashes"]!.AsObject();
var contiguousInputs=contiguous["currentInputHashes"]!.AsObject();
var outputInputs=output["currentInputHashes"]!.AsObject();
Need(historical.Count==44 && exactInputs.Count==64 && contiguousInputs.Count==55 && outputInputs.Count==56 &&
    historical.ContainsKey(statistics) && historical.ContainsKey(numerics) && historical.ContainsKey(programPath) &&
    S(historical,statistics)!=exactSha && S(historical,numerics)!=contiguousSha && contiguousSha!=outputSha,"Historical graph roster.");
var inputs=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var (path,digest) in historical)
{
    string previous=digest!.GetValue<string>();
    string first=path==statistics?exactSha:previous;
    string second=path==numerics?contiguousSha:first;
    string final=path==numerics?outputSha:first;
    Need(Hash(Under(originalRoot,path))==previous && S(exactInputs,path)==first &&
        S(contiguousInputs,path)==second && S(outputInputs,path)==final && Hash(path)==final,"Reconciled graph input "+path);
    inputs.Add(path,final);
}
const string exactTest=statTests+"/M12ExactQuantileSelectionIntegrationTests.cs";
const string contiguousTest=numTests+"/M12ContiguousNumericalAccessIntegrationTests.cs";
const string outputTest=numTests+"/M12NumericalOutputAllocationIntegrationTests.cs";
var originalStat=snapshot.Where(x=>x.Key.StartsWith(statTests+"/",StringComparison.Ordinal)).ToArray();
var originalNum=snapshot.Where(x=>x.Key.StartsWith(numTests+"/",StringComparison.Ordinal)).ToArray();
Need(originalStat.Length==19 && originalNum.Length==10,"Historical test input counts.");
foreach(var (path,digest) in originalStat.Concat(originalNum))
{
    string expected=digest!.GetValue<string>();
    var prior=path.StartsWith(statTests+"/",StringComparison.Ordinal)?exactInputs:outputInputs;
    Need(S(prior,path)==expected && Hash(path)==expected && Hash(Under(snapshotRoot,path))==expected,"Historical test identity "+path);
    if(path.StartsWith(numTests+"/",StringComparison.Ordinal))Need(S(contiguousInputs,path)==expected,"Prior numerical tests.");
    inputs.Add(path,expected);
}
foreach(var (path,root,prior) in new[]{(exactTest,exactRoot,exactInputs),(contiguousTest,contiguousRoot,contiguousInputs),(outputTest,outputRoot,outputInputs)})
{
    string expected=S(prior,path);
    Need(Hash(path)==expected && Hash(Under(root,path))==expected,"Admitted test identity "+path);
    inputs.Add(path,expected);
}
Need(S(outputInputs,contiguousTest)==inputs[contiguousTest] && inputs.Count==76,"Combined graph count.");
foreach(var testRoot in new[]{statTests,numTests})
{
    var roster=Directory.EnumerateFiles(testRoot,"*",SearchOption.AllDirectories)
        .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
        .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
    Need(roster.SetEquals(inputs.Keys.Where(x=>x.StartsWith(testRoot+"/",StringComparison.Ordinal))),"Complete test source roster "+testRoot);
}
var rootPath=Path.GetFullPath(Path.Combine("build","artifacts","m12-integrated-kernels-verification-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(rootPath);
foreach(var (path,digest) in inputs)
{
    string copy=Under(rootPath,path);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(path,copy,overwrite:false);
    Need(Hash(copy)==digest,"Isolated input copy "+path);
}
File.WriteAllText(Under(rootPath,"Directory.Build.targets"),"<Project />\n");
const string fixtureRoot="docs/engineering/fixtures/";
var finiteReport=Read("build/artifacts/m12-quantile-selection-21bb62f5e999/comparison-report.json");
var fixtures=new Dictionary<string,string>(StringComparer.Ordinal)
{
    ["M12QuantileSelectionCorpus.cs"]=S(finiteReport,"fixtureSha256"),
    ["M12ExactQuantileCorpus.cs"]=S(exact,"fixtureSha256"),
    ["M12GenericMathKernelCorpus.cs"]=S(output,"fixtureSha256"),
    ["M12NumericalOutputOwnershipCorpus.cs"]=S(output,"ownershipFixtureSha256")
};
foreach(var (file,digest) in fixtures)
{
    Need(Hash(fixtureRoot+file)==digest,"Fixture identity "+file);
    File.Copy(fixtureRoot+file,Under(rootPath,tool+"/"+file),overwrite:false);
    Need(Hash(Under(rootPath,tool+"/"+file))==digest,"Fixture copy "+file);
}
const string startup="if (args is [\"--startup\"])";
const string corpusMode= """
if (args is ["--self-test-integrated-kernels"])
{
    M12QuantileSelectionCorpus.Check();
    M12ExactQuantileCorpus.Check();
    M12GenericMathKernelCorpus.Check();
    M12NumericalOutputOwnershipCorpus.Check();
    return;
}
""";
var originalProgram=File.ReadAllText(programPath);
Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark mode anchor.");
var experimentProgram=originalProgram.Replace(startup,corpusMode+"\n"+startup,StringComparison.Ordinal);
File.WriteAllText(Under(rootPath,programPath),experimentProgram);
var programSha=Hash(Under(rootPath,programPath));
var sdk=Run(rootPath,30000,"--version").Trim();
Need(sdk=="11.0.100","SDK pin.");
var statProject=Under(rootPath,statTests+"/dw.tools.math.statistics.tests.csproj");
var numProject=Under(rootPath,numTests+"/dw.tools.math.numerics.tests.csproj");
var benchProject=Under(rootPath,tool+"/dw.tools.math.benchmarks.csproj");
foreach(var project in new[]{statProject,numProject,benchProject})
{
    _=Run(rootPath,180000,"restore",project,"--locked-mode","--configfile",Under(rootPath,"NuGet.config"),
        "--packages",Under(rootPath,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    _=Run(rootPath,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
}
var statMethods=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M11LargerSampleQuantilesTests"]=["FiniteLargeSampleAndLegacyBoundaryUseTheSameConventions","ExactSeparateCeilingAndRationalInterpolationRemainExact",
            "InvalidBudgetsDoNotEnumerateAndExcessConsumesOnlyOneExtra","TiesEndpointsAndExtremeRefusalsPreserveHistoricalSemantics"],
        ["M11LargerSampleQuantilesVerificationTests"]=["RepeatedNonuniformSampleAgreesWithHandDerivedQuartiles","ExactNonDyadicProbabilitiesRetainRationalResults",
            "ExactInterpolationRefusesOversizedDeltaButEndpointsAndRankRemainUsable","EnumerationDisposesAfterSuccessAndBudgetRefusal"],
        ["M12ExactQuantileSelectionIntegrationTests"]=["ThresholdAndAdjacentRanksMatchExactClosedForm","WideOperandsAndRepeatedRanksRemainCanonical",
            "LargeSelectionKeepsEndpointAndIntermediateRefusalSemantics","SelectionConsumesAndDisposesOnlyTheDeclaredSample"]
    };
var numMethods=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M3W01C02Tests"]=["TwoByTwoDenseAdditionMatchesIndependentHandOracle","TwoByTwoDenseProductMatchesIndependentHandOracle","MatrixVectorProductMatchesHandOracle","VectorDotProductKeepsApproximatePrecisionExplicit","AdditionRejectsIncompatibleShapesBeforeArithmetic","MultiplicationRejectsIncompatibleInnerDimensions","MatrixShapeBudgetIsCheckedBeforeMaterialization","MultiplicationWorkBudgetIsIndependentOfCellQuota","NonfiniteBinary64InputsAreRejected","NonfiniteArithmeticDoesNotBecomeAValidResult","SparseCoordinatesAreSortedAndConvertExplicitlyToDense","SparseDuplicateAndZeroCoordinatesAreRefused","ApproximateIrRoundTripPreservesValuesAndSignedZero","ExactRationalIrIsNeverSilentlyConvertedToDouble","ProviderArrayConversionsCopyRatherThanAlias","MissingAndExtraMatrixEntriesAreRefused","SparseEmptyMatrixHasOnlyZeroValues"],
        ["M12ContiguousNumericalAccessIntegrationTests"]=["RectangularProductsPreserveRowAndColumnOffsets","OrderedCancellationAndSignedZeroAreUnchanged","ProductAndIntermediateSumOverflowRemainRefusals","MaximumWorkAndVectorBoundsRemainExplicit"],
        ["M12NumericalOutputAllocationIntegrationTests"]=["AdditionPreservesBitsAndIndependentStorage","RectangularComputedResultsRetainOwnership","LateOverflowAndShapeRefusalsPreserveInputs","PublicEnumerationAndFiniteBoundariesRemainExplicit"]
    };
var trxHashes=new Dictionary<string,string>(StringComparer.Ordinal);
var testRosters=new Dictionary<string,string[]>(StringComparer.Ordinal);
void CheckTests(string project,string label,Dictionary<string,string[]> expected)
{
    var filter=string.Join("|",expected.Keys.Select(x=>"FullyQualifiedName~"+x+"."));
    var results=Under(rootPath,"test-results/"+label);
    Directory.CreateDirectory(results);
    _=Run(rootPath,180000,"test",project,"-c","Release","--no-build","--no-restore","--filter",filter,
        "--results-directory",results,"--logger","trx;LogFileName=focused.trx");
    var trxPath=Under(rootPath,"test-results/"+label+"/focused.trx");
    Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX bound.");
    using var reader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
    var trx=XDocument.Load(reader);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
        ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
    var names=expected.SelectMany(x=>x.Value.Select(n=>x.Key+"."+n)).Order(StringComparer.Ordinal).ToArray();
    Need((int?)counters.Attribute("total")==names.Length && (int?)counters.Attribute("executed")==names.Length &&
        (int?)counters.Attribute("passed")==names.Length && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==names.Length && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        tested.SequenceEqual(names,StringComparer.Ordinal),"Exact focused test roster "+label);
    trxHashes.Add(label,Hash(trxPath));testRosters.Add(label,tested);
}
Need(statMethods.Values.Sum(x=>x.Length)==12 && numMethods.Values.Sum(x=>x.Length)==25,"Expected focused test counts.");
CheckTests(statProject,"statistics",statMethods);
CheckTests(numProject,"numerics",numMethods);
string Built(string assembly,string file)=>Under(rootPath,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
var benchmark=Built("dw.tools.math.benchmarks","dw.tools.math.benchmarks");
var observed=Run(rootPath,180000,benchmark,"--self-test-integrated-kernels").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
string[] expectedOracles=[
    "MATH-RS502-QUANTILE-CORPUS|cases=1540|refusals=10|sha256=9606f7b61e6ced853a3339286a778c9d7c6689323044d794c50ebbee3acdb2c6|PASS",
    "MATH-RS506-EXACT-CORPUS|cases=672|controls=11|sha256=1af9a60fda4a99a77bf079ed265ce9a66d2a178784a85d5f0e132305a9878a56|PASS",
    "MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS",
    "MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS"];
Need(observed.SequenceEqual(expectedOracles,StringComparer.Ordinal),"Fresh four-corpus identities.");
var selfTests=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var (mode,marker) in new[]{
    ("--self-test-quantiles","MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS"),
    ("--self-test-moments","MATH-MOMENTS-SELFTEST|workloads=6|checkpointBoundaries=6|refusalControls=9|negativeControls=2|PASS"),
    ("--self-test-numerical","MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS")})
{
    var result=Run(rootPath,90000,benchmark,mode).Trim();
    Need(result.Split('\n').Count(x=>x.TrimEnd('\r')==marker)==1,"Legacy control "+mode);
    selfTests.Add(mode,result);
}
string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks","dw.tools.math.statistics.tests","dw.tools.math.numerics.tests"];
var binaries=assemblies.ToDictionary(x=>x,x=>Hash(Built(x,x)),StringComparer.Ordinal);
foreach(var name in assemblies.Take(5))Need(Hash(Built("dw.tools.math.benchmarks",name))==binaries[name],"Benchmark consumer "+name);
foreach(var name in new[]{"dw.quantities","dw.tools.math.statistics"})Need(Hash(Built("dw.tools.math.statistics.tests",name))==binaries[name],"Statistics consumer "+name);
foreach(var name in new[]{"dw.quantities","dw.tools.math.ir","dw.tools.math.numerics"})Need(Hash(Built("dw.tools.math.numerics.tests",name))==binaries[name],"Numerics consumer "+name);
foreach(var (path,digest) in retainedReports)Need(Hash(path)==digest,"Retained artifact drift "+path);
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(rootPath,path))==(path==programPath?programSha:digest),"Current or isolated input drift "+path);
foreach(var (file,digest) in fixtures)Need(Hash(fixtureRoot+file)==digest && Hash(Under(rootPath,tool+"/"+file))==digest,"Fixture drift.");
Need(File.ReadAllText(Under(rootPath,programPath))==experimentProgram &&
    File.ReadAllText(Under(rootPath,"Directory.Build.targets"))=="<Project />\n","Isolated mode drift.");
var receipt=new
{
    schemaVersion=1,sourceCommit="29c08e1edec98e2d791bd06a94a92ff6842dce4c",sdk,tfm="net11.0",configuration="Release",currentInputHashes=inputs,
    retainedReports,fixtureHashes=fixtures,experimentProgramSha256=programSha,driverSha256=Hash("docs/engineering/ProbeM12IntegratedKernelsVerification.cs"),
    protocolSha256=Hash("docs/planning/decisions/m12-integrated-kernels-verification-rs525.md"),binaryHashes=binaries,trxHashes,testRosters,oracles=observed,selfTests,
    exactSourceSha256=exactSha,contiguousSourceSha256=contiguousSha,outputSourceSha256=outputSha,
    focusedStatistics=12,focusedNumerics=25,lockedRestore=true,auditEnabled=true,newMeasurements=false,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Receipt bound.");
var receiptPath=Under(rootPath,"verification-report.json");
File.WriteAllBytes(receiptPath,bytes);
Console.WriteLine("MATH-RS525-INTEGRATED-KERNELS|workspace="+Path.GetRelativePath(".",rootPath).Replace('\\','/')+
    "|reportSha256="+Hash(receiptPath)+"|reportBytes="+bytes.Length+"|historicalInputs=44|historicalTestInputs=29|newTestFiles=3|currentInputs=76|admittedSourceDeltas=3|freshBinaryIdentities=7|statisticsPassed=12|numericsPassed=25|finiteCases=1540|exactCases=672|orderedCases=168|ownershipCases=36|legacySelfTests=3|audit=true|measurements=false|productionChanged=false|publication=false|PASS");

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
