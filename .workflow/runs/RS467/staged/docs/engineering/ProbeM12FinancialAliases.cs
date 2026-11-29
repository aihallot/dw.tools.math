#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

var aggregateMode=args is ["--check-scientific-aggregate"];
if (!aggregateMode && args is not ["--check"]) throw new ArgumentException("Expected --check or --check-scientific-aggregate.");
const string sourcePath="src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs";
const string testPath="tests/projects/dw.tools.math.scientific.tests/BoundedFinancialMath64AliasTests.cs";
var repo=Path.GetFullPath(".");
using var pinDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
using var addDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-add-budget-evidence-rs458.json"));
var pin=pinDoc.RootElement;
var add=addDoc.RootElement;
Need(Text(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(add,"sourceResultCommit")=="8eca0341521bdffc34f694eb7b8c5b22b4960f10","Pinned lineage.");
var retained=Path.Combine(repo,Text(pin,"workspace"));
var repaired=Path.Combine(repo,Text(add,"workspace"));
var snapshot=Path.Combine(retained,"source-snapshot.json");
var identities=Path.Combine(retained,"assembly-identities.json");
using var inputDoc=JsonDocument.Parse(File.ReadAllText(snapshot));
var inputs=inputDoc.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Contains(':') &&
    !x.Contains('\\') && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned roster.");
var deltas=add.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
Need(deltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{
    "src/projects/dw.quantities/ExactRationalBudget.cs","tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}),"Existing delta roster.");
var hashes=inputs.ToDictionary(x=>x.Key,x=>deltas.TryGetValue(x.Key,out var row)?Text(row,"currentSha256"):x.Value,StringComparer.Ordinal);
Need(deltas.All(x=>Text(x.Value,"oldSha256")==inputs[x.Key]) && !inputs.ContainsKey(sourcePath) && !inputs.ContainsKey(testPath),"Delta provenance.");
hashes.Add(sourcePath,Hash(sourcePath));
hashes.Add(testPath,Hash(testPath));
const string aggregateSource="src/projects/dw.tools.math.scientific/BoundedScientificAggregate64.cs";
const string aggregateTest="tests/projects/dw.tools.math.scientific.tests/BoundedScientificAggregate64AliasTests.cs";
if(aggregateMode)
{
    Need(!hashes.ContainsKey(aggregateSource) && !hashes.ContainsKey(aggregateTest),"Aggregate inputs must be additive.");
    hashes.Add(aggregateSource,Hash(aggregateSource));
    hashes.Add(aggregateTest,Hash(aggregateTest));
}
const string assemblyName="dw.tools.math.scientific";
var witness=pin.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")==assemblyName);
var oldDll=Path.Combine(retained,Text(witness,"targetPath"));
var oldAssets=Path.Combine(retained,"build","artifacts","obj",assemblyName,"project.assets.json");
var manifestHash=Hash(".agents/skills/dw-tools-math/references/manifest.json");
var comparisonDll=oldDll;
var priorArtifacts=new Dictionary<string,string>(StringComparer.Ordinal);
string? priorRoot=null;
if(aggregateMode)
{
    using var priorDoc=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-financial-alias-evidence-rs466.json"));
    var prior=priorDoc.RootElement;
    Need(Text(prior,"sourceResultCommit")=="212be84c2e6dc80073bcf256715c2026d345e284" &&
        Text(prior,"workspace")=="build/artifacts/m12-financial-aliases-846f5f87f95b","RS466 lineage.");
    priorRoot=Path.Combine(repo,Text(prior,"workspace"));
    comparisonDll=Path.Combine(priorRoot,Text(witness,"targetPath"));
    priorArtifacts.Add(comparisonDll,Text(prior,"dllSha256"));
    var priorTestDir=Path.Combine(priorRoot,"build","artifacts","bin","dw.tools.math.scientific.tests","Release","net11.0");
    priorArtifacts.Add(Path.Combine(priorTestDir,"dw.tools.math.scientific.dll"),Text(prior,"dllSha256"));
    priorArtifacts.Add(Path.Combine(priorTestDir,"dw.tools.math.scientific.tests.dll"),Text(prior,"testDllSha256"));
    priorArtifacts.Add(Path.Combine(priorRoot,"test-results","focused.trx"),Text(prior,"trxSha256"));
    Need(hashes[sourcePath]==Text(prior,"sourceSha256") && hashes[testPath]==Text(prior,"testSourceSha256"),"RS466 source identity.");
}
void CheckOriginals()
{
    Need(Hash(snapshot)==Text(pin,"sourceSnapshotSha256") && Hash(identities)==Text(pin,"identityReportSha256") &&
        Hash(oldDll)==Text(witness,"sha256") && Hash(oldAssets)==Text(witness,"assetsSha256"),"Retained artifact drift.");
    Need(inputs.All(x=>Hash(Path.Combine(retained,x.Key))==x.Value && Hash(Path.Combine(repaired,x.Key))==hashes[x.Key]) &&
        hashes.All(x=>Hash(Path.Combine(repo,x.Key))==x.Value),"Input drift.");
    Need(Hash(".agents/skills/dw-tools-math/references/manifest.json")==manifestHash,"Discovery drift.");
    if(priorRoot is string prior)
        Need(inputs.Keys.Append(sourcePath).Append(testPath).All(path=>Hash(Path.Combine(prior,path))==hashes[path]) &&
            priorArtifacts.All(x=>Hash(x.Key)==x.Value),"RS466 retained inputs or artifact drift.");
}
CheckOriginals();
var root=Path.Combine(repo,"build","artifacts",(aggregateMode?"m12-scientific-aggregate-aliases-":"m12-financial-aliases-")+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
foreach(var (path,digest) in hashes)
{
    var copy=Path.Combine(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(Path.Combine(repo,path),copy,overwrite:false);
    Need(Hash(copy)==digest,"Isolated input copy drift.");
}
File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
var sdk=Run(root,root,30000,"--version").Output.Trim();
Need(sdk=="11.0.100","SDK pin.");
const string testName="dw.tools.math.scientific.tests";
var project=Path.Combine(root,"tests","projects",testName,testName+".csproj");
_=Run(root,root,180000,"restore",project,"--locked-mode","--configfile",Path.Combine(root,"NuGet.config"),
    "--packages",Path.Combine(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
var dll=Path.Combine(root,"build","artifacts","bin",assemblyName,"Release","net11.0",assemblyName+".dll");
var testDll=Path.Combine(root,"build","artifacts","bin",testName,"Release","net11.0",testName+".dll");
var dllHash=Hash(dll);
var testHash=Hash(testDll);
Need(dllHash!=Hash(comparisonDll) && Hash(Path.Combine(Path.GetDirectoryName(testDll)!,assemblyName+".dll"))==dllHash,"Current binary identity.");
var oldContext=new AssemblyLoadContext("historical-scientific",isCollectible:true);
var newContext=new AssemblyLoadContext("current-scientific",isCollectible:true);
var oldAssembly=oldContext.LoadFromAssemblyPath(comparisonDll);
var newAssembly=newContext.LoadFromAssemblyPath(dll);
Need(oldAssembly.FullName==newAssembly.FullName &&
    AssemblyLoadContext.GetLoadContext(oldAssembly)==oldContext &&
    AssemblyLoadContext.GetLoadContext(newAssembly)==newContext,"Assembly identity.");
const string ns="Dw.Tools.Math.Scientific.";
const BindingFlags memberFlags=BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly;
string Parameter(ParameterInfo p)=>p.ParameterType.ToString()+"|"+p.Name+"|"+p.Attributes+"|"+(p.HasDefaultValue?p.RawDefaultValue?.ToString()??"<null>":"<none>");
string Method(MethodBase m)=>m.ToString()+"|"+m.Attributes+"|"+string.Join(";",m.GetParameters().Select(Parameter));
string[] Surface(Type type)=>type.GetMembers(memberFlags).Select(m=>m switch
{
    MethodBase method=>"method|"+Method(method),
    FieldInfo field=>"field|"+field+"|"+field.Attributes+"|"+(field.IsLiteral?field.GetRawConstantValue()?.ToString():""),
    PropertyInfo property=>"property|"+property+"|"+property.Attributes,
    _=>m.MemberType+"|"+m
}).Order(StringComparer.Ordinal).ToArray();
var oldTypes=oldAssembly.GetExportedTypes().ToDictionary(x=>x.FullName!,StringComparer.Ordinal);
var newTypes=newAssembly.GetExportedTypes().ToDictionary(x=>x.FullName!,StringComparer.Ordinal);
string[] aliases=aggregateMode
    ? [ns+"BoundedScientificAggregate64",ns+"BoundedScientificBoundaryAggregate64"]
    : [ns+"BoundedFinancialMath64",ns+"BoundedDatedFinancialMath64"];
Need(oldTypes.Count==(aggregateMode?61:59),"Comparison public type count.");
Need(newTypes.Keys.Except(oldTypes.Keys,StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal).SetEquals(aliases) &&
    oldTypes.Keys.All(newTypes.ContainsKey),"Only selected public type additions.");
foreach(var (name,type) in oldTypes)
{
    var current=newTypes[name];
    Need(type.Attributes==current.Attributes && Surface(type).SequenceEqual(Surface(current),StringComparer.Ordinal),"Legacy declared public member drift: "+name);
}
foreach(var (alias,legacy) in aggregateMode ? new[]{(aliases[0],ns+"M6W02C03Contract"),(aliases[1],ns+"M6W02C03BoundaryAggregate64")} : new[]{(aliases[0],ns+"M6W02C04Contract"),(aliases[1],ns+"M6W02C04Boundary64")})
{
    var current=newTypes[alias];
    Need(current.IsAbstract && current.IsSealed && current.GetMembers(memberFlags).Length==(aggregateMode?1:2) &&
        current.GetMethods(memberFlags).Select(Method).Order(StringComparer.Ordinal)
            .SequenceEqual(oldTypes[legacy].GetMethods(memberFlags).Select(Method).Order(StringComparer.Ordinal),StringComparer.Ordinal),"Alias signature roster: "+alias);
}
oldContext.Unload();
newContext.Unload();
var expected=aggregateMode ? new Dictionary<string,string[]>(StringComparer.Ordinal)
{
    ["M6W02C03T1Tests"]=["CanonicalAllSevenOracles","RuntimeAggregateIdentity","NoCertifiedAggregateErrorBound","NormThreeFourFive","DistanceThreeFourFive","ProjectionXAxis","ImpulseSpectrumFour","LinearConvolutionOneTwo","UniformFirstDifferences","UniformTwoPointMeans","AllSevenResultsHaveIndependentRuleIds","SevenProviderOutcomesAllSuccessful","UsesDirectDftForwardFlag","UsesNoncircularConvolutionLength","UsesSeriesWindowTwoMetadata","NoHiddenTimeDivision","ModifiedCartesianFrameThreeDimensions","ModifiedOriginDistance","ModifiedComplexSignal","ModifiedRealConvolution","ModifiedUniformSeries","SingleSeriesWindowIdentity","NegativeSeriesValues","ValidZeroGeometryNorm","ValidZeroDiscreteSignal","NullAggregateRequestRefused","PreCancelledRequestRefused","PreCancelledNullRequestPriority","NullGeometryEndRefused","NullGeometryStartRefused","NullProjectionAxisRefused","MismatchedGeometryDimensionsRefused","ZeroProjectionAxisRefused","NonfiniteGeometryCoordinateRefused","OverBudgetGeometryRefused","NullDiscreteSamplesRefused","EmptyDiscreteSamplesRefused","InvalidComplexSampleRefused","OverBudgetComplexSampleRefused","NullConvolutionOperandRefused","EmptyConvolutionOperandRefused","InvalidConvolutionSampleRefused","NullUniformSeriesRefused","SingleUniformSampleRefused","MissingUniformValueRefused","ZeroSampleIntervalRefused","NegativeSampleIntervalRefused","NonfiniteIntervalRefused","ZeroMovingWindowRefused","OversizedMovingWindowRefused","OverBudgetUniformValueRefused","GeometryRefusalReturnsNoPartialSignalData","SignalRefusalReturnsNoPartialGeometryData","SeriesRefusalReturnsNoPartialPriorFamilies","GeometryRefusalPriorityOverInvalidSignals","SignalRefusalPriorityOverInvalidSeries"],
    ["M6W02C03T2Tests"]=["CanonicalSevenRiskAudits","RuntimeAggregateRuleId","NoClaimOfErrorBound","AllSuccessReasonsAreAbsent","SevenDirectBackendResultsRemainQualified","EuclideanNormThreeFourFive","EuclideanDistanceThreeFourFive","CartesianXProjection","DirectDftImpulseSpectrum","LinearConvolutionZeroExtended","RawSeriesFirstDifferences","CompleteSeriesMovingAverages","AdmitsIndependentThreeDimensionalCartesian","AdmitsCartesianZeroPosition","AdmitsChangedDistanceStart","AdmitsShiftedImpulseNegativeDftSign","AdmitsComplexImpulse","AdmitsZeroDiscreteSignal","AdmitsSingleDiscreteSample","AdmitsDifferentLinearConvolution","AdmitsNegativeNonCancellingConvolution","AdmitsDifferentUniformSamples","AdmitsNegativeUniformValues","AdmitsAllZeroUniformSeries","AdmitsCompleteWindowOne","AdmitsHalfIntervalWithMatchingGrid","AdmitsFractionalGridWithinTolerance","AdmitsNegativeTimeOrigin","AdmitsModerateTimeOffset","AdmitsMax32UniformPoints","NullBoundaryRequestRefused","NullScientificInputRefused","UnitPolicyRequired","UnknownUnitPolicyRefused","PreCancelledOverridesNull","PreCancelledOverridesMissingUnits","GeometryInvalidEndRefused","GeometryInvalidStartRefused","GeometryProjectionAxisMissing","GeometryZeroAxisRefused","GeometryDimensionMismatchRefused","GeometryNonfiniteRefused","GeometryOverBudgetRefused","GeometryRelativeResolutionRisk","GeometryProjectionCancellationRisk","SignalSamplingPolicyMissing","SignalUnknownSamplingPolicy","SignalTopologyMissing","SignalCircularConvolutionRefused","SignalDftSpectralCancellationRisk","SignalDftAlternatingSpectralRisk","SignalConvolutionCancellationRisk","SignalNearConvolutionCancellationRisk","SignalInvalidLengthRefused","SignalNonfiniteDftRefused","SignalOutOfBudgetDftRefused","SignalMissingConvolutionOperandRefused","SignalNonfiniteConvolutionRefused","UniformMissingTimesRefused","UniformMismatchedTimesRefused","UniformDuplicateTimesRefused","UniformDecreasingTimesRefused","UniformIrregularTimeRefused","UniformTimestampResolutionRisk","UniformRelativeDifferenceRisk","UniformMeanCancellationRisk","UniformNullSamplesRefused","UniformMissingDataRefused","UniformInvalidIntervalRefused","UniformInvalidWindowRefused","GeometryRefusalPrecedesSignalRefusal","SignalRefusalPrecedesSeriesRefusal","UnitPolicyPrecedesGeometryError","NoGeometryPartialDataAfterSignalRefusal","NoSignalPartialDataAfterSeriesRefusal","RawDftDirectFacadeStillCallable","RawGeometryDirectFacadeStillCallable","RawUniformDirectFacadeStillCallable"],
    ["BoundedFinancialMath64AliasTests"]=["DiscountPreservesLegacySuccessRefusalAndCancellation","SolveIrrPreservesLegacySuccessRefusalAndCancellation","DiscountDatedPreservesLegacySuccessRefusalAndCancellation","SolveDatedIrrPreservesLegacySuccessRefusalAndCancellation"],
    ["BoundedScientificAggregate64AliasTests"]=["AggregatePreservesAllSevenResults","AggregatePreservesRefusalsAndCancellation","BoundaryAggregatePreservesAllSevenAudits","BoundaryAggregatePreservesRefusalsAndCancellation"],
} : new Dictionary<string,string[]>(StringComparer.Ordinal)
{
    ["M6W02C04T1Tests"]=["DiscountOnePeriodCanonical","DiscountFromFuture110","DiscountTwoPeriods121","DiscountNegativeAmount","DiscountZeroAmount","DiscountAtZeroRate","DiscountAtZeroPeriods","DiscountUpperRateBoundary","DiscountLowerRateBoundary","DiscountNegativeRate","DiscountAtMaxInput","DiscountThirtyTwoPeriods","DiscountAtAdmittedGrowth","DiscountAtAdmittedFractionalRate","DiscountRuleId","DiscountNoErrorTheorem","DiscountNaNAmountRefused","DiscountInfiniteAmountRefused","DiscountNaNRateRefused","DiscountPositiveInfiniteRateRefused","DiscountRateBelowFloorRefused","DiscountRateAboveCeilingRefused","DiscountNegativePeriodRefused","DiscountExcessPeriodRefused","DiscountOversizedAmountRefused","DiscountPreCancelled","DiscountCancelPriorToRateValidation","IrrCanonicalTenPercent","IrrCanonicalWideBracket","IrrReversedSignFlows","IrrTwentyOnePercent","IrrZeroPercent","IrrZeroWithinWideBracket","IrrNegativeRate","IrrUpperBoundaryExact","IrrThreePeriodZeroMiddle","IrrLeadingZeroAccepted","IrrTrailingZeroAccepted","IrrThreeCashflows","IrrThreePeriods","IrrSingleSignChangeRule","IrrNoNumericErrorTheorem","IrrNoCalendarInResult","IrrNullArrayRefused","IrrEmptyArrayRefused","IrrSingleCashflowRefused","IrrSeventeenCashflowsRefused","IrrNaNCashflowRefused","IrrInfiniteCashflowRefused","IrrOutOfBudgetCashflowRefused","IrrNaNLowerBoundRefused","IrrInfiniteUpperBoundRefused","IrrInvertedBracketRefused","IrrZeroWidthBracketRefused","IrrLowerBoundBelowRateFloorRefused","IrrUpperBoundAboveCeilingRefused","IrrAllPositiveNoSignChange","IrrAllNegativeNoSignChange","IrrAllZeroNoSignChange","IrrMixedSignsAmbiguousRefused","IrrAlternatingSignsAmbiguousRefused","IrrRootOutsideSuppliedBracket","IrrRootAboveMaxSupportedRate","IrrRootBelowSuppliedBracket","IrrPreCancelled","IrrPreCancelledBeforeNullInput"],
    ["M6W02C04T2Tests"]=["Discount365Canonical","Discount360Canonical","DiscountLeapActual365Fixed","DiscountLeapActual360","DiscountSame365DaysActual360","DiscountConventionsAreDifferent","DiscountTwoYears365","DiscountNegativeAmount","DiscountZeroAmount","DiscountSameDay","DiscountZeroRate","DiscountNegativeRate","DiscountMaximumRate","DiscountMinimumRate","DiscountMaximumCashflow","DiscountFractionalDayCount","DiscountActualDaysAreReturned","DiscountReturnsRuntimeRuleId","DiscountDoesNotCertifyErrorBound","DiscountUnspecifiedDayCountRefused","DiscountUnknownDayCountRefused","DiscountNaNAmountRefused","DiscountInfinityAmountRefused","DiscountNaNRateRefused","DiscountInfiniteRateRefused","DiscountRateBelowLimitRefused","DiscountRateAboveLimitRefused","DiscountOversizedCashflowRefused","DiscountBackwardDatesRefused","DiscountBeyondHundredYearsRefused","DiscountLargePresentValueRefused","DiscountPrecancelled","DiscountPrecancelOverridesPolicy","Irr365Canonical","Irr360Canonical","IrrReversedSigns","IrrWideBracket","IrrNegativeRate","IrrZeroRate","IrrZeroRateAtLowerBound","IrrUpperBoundFour","IrrZeroMiddleCashflow","IrrLeadingZeroAccepted","IrrTrailingZeroAccepted","IrrTwoYearSpan","IrrThreePeriods","IrrThreeCashflows","IrrAct360Vs365OfSameDates","IrrAct360With365Days","IrrLeapYearActualDays","IrrNonUniformDatesExplicitlyAllowed","IrrReturnsActualSpan","IrrRuntimeRuleId","IrrNoErrorTheorem","IrrUnspecifiedDayCount","IrrUnknownDayCount","IrrNullCashflows","IrrEmptyCashflows","IrrOneCashflow","IrrSeventeenCashflows","IrrMissingDates","IrrMismatchedDates","IrrDuplicateDates","IrrDecreasingDates","IrrDatesBeyondCentury","IrrNaNFlow","IrrInfinityFlow","IrrCashflowBudget","IrrNaNLowerRate","IrrInfiniteUpperRate","IrrEqualRateBounds","IrrReversedRateBounds","IrrRateBelowFloor","IrrRateAboveCeiling","IrrAllPositiveNoSignChange","IrrAllNegativeNoSignChange","IrrAllZeroIndeterminate","IrrSingleNonzeroFlowNoSignChange","IrrTwoSignChangesPotentialMultiple","IrrOppositeTwoSignChangesPotentialMultiple","IrrFourFlowsMultipleTransitions","IrrMultiplePatternHasTwoIndependentZeroOracles","IrrRootNotInSuppliedBracket","IrrNegativeRootOutsidePositiveBracket","IrrRootBeyondRateCeiling","IrrRootBelowRateFloor","IrrPrecancelled","IrrPrecancelOverridesInvalidInputs","LegacyT1DiscountUnchanged","LegacyT1IrrUnchanged"],
    ["BoundedFinancialMath64AliasTests"]=["DiscountPreservesLegacySuccessRefusalAndCancellation","SolveIrrPreservesLegacySuccessRefusalAndCancellation","DiscountDatedPreservesLegacySuccessRefusalAndCancellation","SolveDatedIrrPreservesLegacySuccessRefusalAndCancellation"],
};
var filter=string.Join("|",expected.Keys.Select(x=>"FullyQualifiedName~"+x+"."));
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
var tested=results.Select(x=>definitions[(string)x.Attribute("testId")!])
    .Select(x=>((string)x.Attribute("className")!).Split('.').Last()+"."+(string)x.Attribute("name")!).ToArray();
var expectedNames=expected.SelectMany(x=>x.Value.Select(n=>x.Key+"."+n)).ToHashSet(StringComparer.Ordinal);
var expectedCount=aggregateMode?142:160;
Need((int?)counters.Attribute("total")==expectedCount && (int?)counters.Attribute("executed")==expectedCount &&
    (int?)counters.Attribute("passed")==expectedCount && (int?)counters.Attribute("failed")==0 &&
    results.Length==expectedCount && tested.ToHashSet(StringComparer.Ordinal).SetEquals(expectedNames) &&
    results.All(x=>(string?)x.Attribute("outcome")=="Passed"),"Exact focused test roster.");
CheckOriginals();
Need(hashes.All(x=>Hash(Path.Combine(root,x.Key))==x.Value) && Hash(dll)==dllHash && Hash(testDll)==testHash,"Current isolated input or binary drift.");
if(aggregateMode)
    Console.WriteLine("MATH-RS467-SCIENTIFIC-AGGREGATE-ALIASES|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
        "|sdk="+sdk+"|oldPublicTypes="+oldTypes.Count+"|addedTypes=2|addedMethods=2|legacyAggregateTests=134|retainedFinancialAliasTests=4|aggregateAliasTests=4|passed=142|inputs=294|priorDeltas=2|priorNewInputs=2|newInputs=2|dllSha256="+dllHash+
        "|testDllSha256="+testHash+"|trxSha256="+Hash(trxPath)+"|lockedRestore=true|audit=true|publication=false|PASS");
else Console.WriteLine("MATH-RS466-FINANCIAL-ALIASES|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|sdk="+sdk+"|oldPublicTypes="+oldTypes.Count+"|addedTypes=2|addedMethods=4|legacyTests=156|aliasTests=4|passed=160|inputs=294|priorDeltas=2|newInputs=2|dllSha256="+dllHash+
    "|testDllSha256="+testHash+"|trxSha256="+Hash(trxPath)+"|lockedRestore=true|audit=true|publication=false|PASS");

static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var input=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(input));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 financial aliases: "+message);}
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
