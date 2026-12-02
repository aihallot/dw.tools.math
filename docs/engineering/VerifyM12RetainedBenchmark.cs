#:property PublishAot=false
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

if (args is ["--check-modernized-final-regression"]){CheckModernizedFinalRegression();return;}
if (args is ["--check-modernized-package-candidates"]){CheckModernizedPackageCandidates();return;}
if (args is ["--check-modernized-performance-comparison"]){CheckModernizedPerformanceComparison();return;}
if (args is ["--check-aot-support-disposition"]){CheckAotSupportDisposition();return;}
if (args is ["--check-aot-analyzer-observation"]){CheckAotAnalyzerObservation();return;}
if (args is ["--check-aot-codecs-random-observation"]){CheckAotCodecsRandomObservation();return;}
if (args is ["--check-aot-ir-observation"]){CheckAotIrObservation();return;}
if (args is ["--check-source-generated-json"]){CheckSourceGeneratedJson();return;}
if (args is ["--check-direct-generated-json"]){CheckDirectGeneratedJson();return;}
if (args is ["--check-direct-generated-json-measurement"]){CheckDirectGeneratedJsonMeasurement();return;}
if (args is ["--check-direct-generated-json-boundaries"]){CheckDirectGeneratedJsonBoundaries();return;}
if (args is ["--check-integrated-generated-json"]){CheckIntegratedGeneratedJson();return;}
if (args is ["--check-integrated-generated-json-measurement"]){CheckIntegratedGeneratedJsonMeasurement();return;}
if (args is ["--check-union-comparison"]){CheckUnionComparison();return;}
if (args is ["--check-union-representation"]){CheckUnionRepresentation();return;}
if (args is ["--check-stable-sdk-features"]){CheckStableSdkFeatures();return;}
if (args is ["--check-splitmix64-baseline"]){CheckSplitMix64Baseline();return;}
if (args is ["--check-codecs-baseline"]){CheckCodecsBaseline();return;}
if (args is ["--check-ir-canonical-baseline"]){CheckIrCanonicalBaseline();return;}
if (args is ["--check-integrated-kernels"]){CheckIntegratedKernels();return;}
if (args is ["--check-elementwise-simd-experiment"]){CheckElementwiseSimdExperiment();return;}
if (args is ["--check-integrated-output-allocation"]){CheckIntegratedOutputAllocation();return;}
if (args is ["--check-output-allocation-experiment"]){CheckOutputAllocationExperiment();return;}
if (args is ["--check-integrated-contiguous-access"]){CheckIntegratedContiguousAccess();return;}
if (args is ["--check-contiguous-access-experiment"]){CheckContiguousAccessExperiment();return;}
if (args is ["--check-moments-merge-experiment"]){CheckMomentsMergeExperiment();return;}
if (args is ["--check-generic-math-kernel-experiment"]){CheckGenericMathKernelExperiment();return;}
if (args is ["--check-integrated-exact-quantiles"]){CheckIntegratedExactQuantiles();return;}
if (args is ["--check-exact-quantile-selection-experiment"]){CheckExactQuantileSelectionExperiment();return;}
if (args is ["--check-grouped-quantile-experiment"]){CheckGroupedQuantileExperiment();return;}
if (args is ["--check-quantile-selection-experiment"]){CheckQuantileSelectionExperiment();return;}
if (args is ["--check-numerical-baseline"]){CheckNumericalBaseline();return;}
if (args is ["--check-moments-baseline"]){CheckMomentsBaseline();return;}
if (args is ["--check-quantile-baseline"]){CheckQuantileBaseline();return;}
if (args is ["--check-decode-receipt"]){CheckDecodeReceipt();Console.WriteLine("MATH-RS487-DECODE-RECEIPT|PASS");return;}
if (args is ["--check-decode-experiment"]){CheckDecodeExperiment();return;}
if (args is ["--check-comparison-receipt"]){CheckComparisonReceipt();Console.WriteLine("MATH-RS485-COMPARISON-RECEIPT|PASS");return;}
if (args is ["--check-comparison-experiment"]){CheckComparisonExperiment();return;}
if (args is ["--check-span-parsing"]){CheckSpanParsing();return;}
if (args is ["--check-cross-cancellation"]){CheckCrossCancellation();return;}
if (args is ["--check-rational-hot-paths"]){CheckRationalHotPaths();return;}
if (args is not ["--check"]) throw new ArgumentException("Expected --check, --check-rational-hot-paths, --check-cross-cancellation, --check-span-parsing, --check-comparison-receipt, --check-comparison-experiment, --check-decode-receipt or --check-decode-experiment.");
var measurement = Read("docs/engineering/m12-benchmark-measurement-evidence-rs449.json");
var coverage = Read("docs/engineering/m12-benchmark-coverage-evidence-rs450.json");
var pin = Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
CheckReceipt(measurement, "RS449", "MATH-RS449-", 1, 1, 0);
CheckReceipt(coverage, "RS450", "MATH-RS450-", 2, 0, 1);
Need(S(measurement,"reportSha256")==S(coverage,"measurementReportSha256"),"Measurement/coverage linkage.");
Need(S(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" && !B(pin,"apiComplete") && !B(pin,"publication"),"Source/qualification boundary.");
var originalRoot = S(pin,"workspace");
var measurementRoot = S(measurement,"workspace");
var coverageRoot = S(coverage,"workspace");
var observed = new Dictionary<string,string>(StringComparer.Ordinal);
void Witness(string path,string expected)
{
    Need(Hash(path)==expected,"Artifact identity: "+path);
    if(observed.TryGetValue(path,out var previous)) Need(previous==expected,"Conflicting identity.");
    else observed.Add(path,expected);
}
string Measure(string p) => Under(measurementRoot,p);
string Cover(string p) => Under(coverageRoot,p);
string Original(string p) => Under(originalRoot,p);
Witness(Original("source-snapshot.json"),S(pin,"sourceSnapshotSha256"));
Witness(Original("assembly-identities.json"),S(pin,"identityReportSha256"));
var inputs = Read(Original("source-snapshot.json"))["inputs"]!.AsObject();
Need(inputs.Count==294,"Pinned source roster.");
foreach(var (relative,digest) in inputs)
{
    Witness(Under(".",relative),digest!.GetValue<string>());
    Witness(Original(relative),digest.GetValue<string>());
    Witness(Cover(relative),digest.GetValue<string>());
}
var measurementPath=Measure("measurement-report.json");
var coveragePath=Cover("coverage-observation.json");
Witness(measurementPath,S(measurement,"reportSha256"));
Witness(coveragePath,S(coverage,"reportSha256"));
Need(new FileInfo(measurementPath).Length==I(measurement,"reportBytes") &&
    new FileInfo(coveragePath).Length==I(coverage,"reportBytes"),"Report length.");
var m=Read(measurementPath);
var c=Read(coveragePath);
foreach(var report in new[]{m,c})
    Need(S(report,"sourceCommit")==S(pin,"sourceCommit") && S(report,"sdk")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" && B(report,"auditEnabled") &&
        !B(report,"performanceImprovementClaimed") && !B(report,"publication"),"Report scope.");
Need(!B(m,"coverageQualified") && B(c,"coverageQualified") &&
    S(c,"measurementReportSha256")==S(measurement,"reportSha256") &&
    S(c,"scope")==S(coverage,"coverageScope"),"Coverage scope.");
Witness("docs/engineering/m12-benchmark-laboratory-protocol-rs445.json",S(m,"protocolSha256"));
Witness("docs/engineering/ProbeM12BenchmarkMeasurements.cs",S(m,"driverSha256"));
var expectedMeasurementInputs=inputs.Select(x=>x.Key).Where(x=>x.StartsWith("src/projects/dw.quantities/",StringComparison.Ordinal) ||
    x.StartsWith("src/projects/dw.tools.math.statistics/",StringComparison.Ordinal) ||
    x is "global.json" or "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" ||
    x.StartsWith("docs/distribution/m5-package-",StringComparison.Ordinal)).Concat(new[]{
        "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/Program.cs",
        "tools/dw.tools.math.benchmarks/packages.lock.json"}).ToHashSet(StringComparer.Ordinal);
var measureInputs=m["inputHashes"]!.AsObject();
Need(expectedMeasurementInputs.SetEquals(measureInputs.Select(x=>x.Key)),"Measurement input roster.");
foreach(var (relative,digest) in measureInputs)
{
    Witness(Under(".",relative),digest!.GetValue<string>());
    Witness(Measure(relative),digest.GetValue<string>());
}
var binary=m["binaryHashes"]!.AsObject();
Need(binary.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measured binaries.");
foreach(var (name,digest) in binary)
{
    Witness(Measure("build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"),digest!.GetValue<string>());
    Witness(Measure("build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"),digest.GetValue<string>());
}
CheckMeasurements(m,measurement);
var tampered=m.DeepClone().AsObject();
tampered["samples"]!.AsArray()[0]!["ElapsedTicks"]=long.MaxValue/4;
Reject(()=>CheckMeasurements(tampered,measurement),"altered sample");
var bytes=File.ReadAllBytes(measurementPath);
bytes[0]^=1;
Reject(()=>Need(Digest(bytes)==S(measurement,"reportSha256"),"Altered report digest."),"altered digest");
const string contentHash="tV7tCyp/t+DuwQugLkCeUN7NBFFB4fEGRPr0gkMQ2nQgAvQQjmGlZZi1dsLzbyoe/A0mbnKybmkIh8qhT9p4Zw==";
Need(S(c,"provider")=="Microsoft.CodeCoverage" && S(c,"providerVersion")=="18.10.1" &&
    S(c,"providerArchiveSha256")==S(coverage,"providerArchiveSha256") && S(c,"providerContentHash")==contentHash,"Collector identity.");
Witness(Cover("packages/microsoft.codecoverage/18.10.1/microsoft.codecoverage.18.10.1.nupkg"),S(c,"providerArchiveSha256"));
Need(JsonNode.DeepEquals(c["observations"],coverage["witnesses"]),"Coverage observations differ from durable ledger.");
var groups=Arr(c,"observations");
Need(groups.Length==2 && groups.Select(x=>S(x,"Assembly")).ToHashSet(StringComparer.Ordinal)
    .SetEquals(new[]{"dw.quantities","dw.tools.math.statistics"}) && groups.Sum(x=>I(x,"Passed"))==35,"Assembly roster.");
int fullLineDetails=0,fullBranchDetails=0;
foreach(var w in groups)
{
    var assembly=S(w,"Assembly");
    var test=assembly+".tests";
    var testProject=S(w,"TestProject");
    Need(testProject=="tests/projects/"+test+"/"+test+".csproj","Test project scope.");
    var dep=Read(Cover("tests/projects/"+test+"/packages.lock.json"))["dependencies"]!["net11.0"]!["Microsoft.CodeCoverage"]!;
    Need(S(dep,"resolved")=="18.10.1" && S(dep,"contentHash")==contentHash,"Locked collector.");
    foreach(var name in new[]{assembly,test})
    {
        var dir="build/artifacts/bin/"+name+"/Release/net11.0/";
        Witness(Cover(dir+assembly+".dll"),S(w,"DllSha256"));
        Witness(Cover(dir+assembly+".pdb"),S(w,"PdbSha256"));
    }
    var trxPath=S(w,"TrxPath");
    var settingsPath=S(w,"SettingsPath");
    var reportPath=S(w,"CoberturaPath");
    var resultRoot=Cover("coverage-results/"+assembly);
    Need(trxPath==resultRoot+"/focused.trx" && settingsPath==resultRoot+"/focused.runsettings" &&
        reportPath.StartsWith(resultRoot+"/",StringComparison.Ordinal),"Coverage path scope.");
    Witness(trxPath,S(w,"TrxSha256"));
    Witness(settingsPath,S(w,"SettingsSha256"));
    Witness(reportPath,S(w,"CoberturaSha256"));
    var settings=Xml(settingsPath);
    Need(settings.Descendants("Format").Single().Value=="Cobertura" &&
        settings.Descendants("IncludeTestAssembly").Single().Value=="False" &&
        settings.Descendants("ModulePath").Single().Value==@"(^|[\\/])"+Regex.Escape(assembly)+@"\.dll$","Collector scope settings.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var ids=results.Select(x=>(string)x.Attribute("testId")!).ToArray();
    var classes=ids.Select(id=>((string)definitions[id].Attribute("className")!).Split('.').Last()).ToHashSet(StringComparer.Ordinal);
    Need(new[]{"total","executed","passed"}.All(n=>(int?)counters.Attribute(n)==I(w,"Passed")) &&
        (int?)counters.Attribute("failed")==0 && results.Length==I(w,"Passed") &&
        ids.Distinct(StringComparer.OrdinalIgnoreCase).Count()==ids.Length &&
        classes.SetEquals(Arr(w,"Classes").Select(x=>x.GetValue<string>())) &&
        results.All(x=>(string?)x.Attribute("outcome")=="Passed"),"TRX result roster.");
    var copies=Directory.EnumerateFiles(resultRoot,"*",new EnumerationOptions{RecurseSubdirectories=true,MaxRecursionDepth=8,
        IgnoreInaccessible=false,AttributesToSkip=FileAttributes.ReparsePoint})
        .Where(x=>x.EndsWith(".cobertura.xml",StringComparison.OrdinalIgnoreCase))
        .Select(x=>Path.GetRelativePath(Directory.GetCurrentDirectory(),Path.GetFullPath(x)).Replace('\\','/')).Order(StringComparer.Ordinal).Take(3).ToArray();
    void Roster(string[] paths)
    {
        Need(paths.Length==2 && paths.Distinct(StringComparer.OrdinalIgnoreCase).Count()==2 &&
            paths.Contains(reportPath,StringComparer.OrdinalIgnoreCase),"Physical/logical copy roster.");
    }
    Roster(copies);
    Reject(()=>Roster(copies.Take(1).ToArray()),"missing attachment "+assembly);
    Reject(()=>Roster(copies.Append(copies[0]).ToArray()),"duplicate attachment "+assembly);
    foreach(var path in copies) Witness(path,S(w,"CoberturaSha256"));
    var links=trx.Descendants().Where(x=>x.Name.LocalName=="A" && x.Ancestors().Any(a=>a.Name.LocalName=="UriAttachment"))
        .Select(x=>(string?)x.Attribute("href")).OfType<string>().Where(x=>x.EndsWith(".cobertura.xml",StringComparison.OrdinalIgnoreCase))
        .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    Need(links.Length==1,"TRX attachment link roster.");
    var link=Uri.UnescapeDataString(links[0]);
    if(link.StartsWith("file:",StringComparison.OrdinalIgnoreCase)) { var uri=new Uri(link); Need(uri.IsFile,"Attachment URI.");link=uri.LocalPath; }
    link=link.Replace('\\','/');
    if(Path.IsPathFullyQualified(link))
        Need(copies.Any(p=>string.Equals(Path.GetFullPath(p),Path.GetFullPath(link),StringComparison.OrdinalIgnoreCase)),"Absolute attachment link.");
    else
        Need(!link.Contains(':') && !link.Split('/').Any(x=>x is "" or "." or "..") &&
            copies.Any(p=>p.EndsWith("/"+link,StringComparison.OrdinalIgnoreCase)),"Relative attachment link.");
    var root=Xml(reportPath).Root!;
    void RootCounts(XElement element)
    {
        Need(element.Name.LocalName=="coverage","Coverage root.");
        foreach(var (attribute,property) in new[]{("lines-covered","LinesCovered"),("lines-valid","LinesValid"),
            ("branches-covered","BranchesCovered"),("branches-valid","BranchesValid")})
            Need((long?)element.Attribute(attribute)==I(w,property),"Coverage count differs: "+attribute);
        Need(I(w,"LinesCovered")>0 && I(w,"LinesCovered")<=I(w,"LinesValid") &&
            I(w,"BranchesCovered")>0 && I(w,"BranchesCovered")<=I(w,"BranchesValid"),"Coverage bounds.");
    }
    RootCounts(root);
    var wrong=new XElement(root);
    wrong.SetAttributeValue("lines-covered",I(w,"LinesCovered")+1);
    Reject(()=>RootCounts(wrong),"altered root count "+assembly);
    var owned=inputs.Select(x=>x.Key).Where(x=>x.StartsWith("src/projects/"+assembly+"/",StringComparison.Ordinal) &&
        x.EndsWith(".cs",StringComparison.Ordinal)).ToArray();
    string Resolve(string filename)
    {
        filename=filename.Replace('\\','/');
        var matches=owned.Where(x=>filename==x || filename.EndsWith("/"+x,StringComparison.OrdinalIgnoreCase) ||
            filename.EndsWith("/"+assembly+"/"+Path.GetFileName(x),StringComparison.OrdinalIgnoreCase)).ToArray();
        if(matches.Length==0 && !filename.Contains('/'))
            matches=owned.Where(x=>Path.GetFileName(x)==filename && inputs.Count(y=>y.Key.EndsWith("/"+filename,StringComparison.Ordinal))==1).ToArray();
        Need(matches.Length==1,"Unowned or ambiguous coverage source: "+filename);
        return matches[0];
    }
    Reject(()=>Resolve("not-a-qualified-source.cs"),"altered source association "+assembly);
    var sourceSet=new HashSet<string>(StringComparer.Ordinal);
    var records=new List<(string Source,int Number,long Hits,bool Branch,int? Covered,int? Total)>();
    bool methodOnly=false,missingBranch=false;
    foreach(var cls in root.Descendants("class").Where(x=>x.Descendants("line").Any()))
    {
        var source=Resolve((string?)cls.Attribute("filename") ?? "");
        sourceSet.Add(source);
        var classLines=cls.Element("lines")?.Elements("line").ToArray() ?? [];
        if(classLines.Length==0){methodOnly=true;continue;}
        foreach(var line in classLines)
        {
            int number=(int?)line.Attribute("number") ?? 0;
            long hits=(long?)line.Attribute("hits") ?? -1;
            Need(number>0 && hits>=0,"Invalid line record.");
            bool branch=(string?)line.Attribute("branch")=="true";
            int? covered=null,total=null;
            if(branch)
            {
                var match=Regex.Match((string?)line.Attribute("condition-coverage") ?? "",@"\((\d+)/(\d+)\)");
                if(match.Success){covered=int.Parse(match.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture);
                    total=int.Parse(match.Groups[2].Value,System.Globalization.CultureInfo.InvariantCulture);
                    Need(total>0 && covered>=0 && covered<=total,"Invalid branch detail.");}
                else missingBranch=true;
            }
            records.Add((source,number,hits,branch,covered,total));
        }
    }
    Need(sourceSet.SetEquals(Arr(w,"Sources").Select(x=>x.GetValue<string>())) && sourceSet.Count>0,"Coverage source roster.");
    Need(records.Count>0 || methodOnly,"Unsupported coverage detail shape.");
    var unique=records.GroupBy(x=>(x.Source,x.Number)).ToArray();
    bool overlap=unique.Any(x=>x.Count()>1);
    int coveredLines=unique.Count(g=>g.Any(x=>x.Hits>0));
    bool linesMatch=unique.Length==I(w,"LinesValid") && coveredLines==I(w,"LinesCovered");
    if(!methodOnly && !overlap) Need(linesMatch,"Unambiguous class line totals differ from root.");
    if(linesMatch && !methodOnly) fullLineDetails++;
    var branchRows=records.Where(x=>x.Branch).ToArray();
    bool branchOverlap=branchRows.GroupBy(x=>(x.Source,x.Number)).Any(g=>g.Count()>1);
    int coveredBranches=branchRows.Sum(x=>x.Covered??0), totalBranches=branchRows.Sum(x=>x.Total??0);
    bool branchMatch=coveredBranches==I(w,"BranchesCovered") && totalBranches==I(w,"BranchesValid");
    bool branchDetail=!methodOnly && !missingBranch && !branchOverlap && branchRows.Length>0;
    if(branchDetail) Need(branchMatch,"Unambiguous branch totals differ from root.");
    if(branchDetail && branchMatch) fullBranchDetails++;
    Console.WriteLine($"MATH-RS452-COVERAGE|assembly={assembly}|passed={I(w,"Passed")}|physicalCopies=2|trxLinks=1|rootCounts=verified|uniqueClassLines={unique.Length}|coveredClassLines={coveredLines}|lineDetail={(linesMatch&&!methodOnly?"reconciled":"limited-overlap-or-method-only")}|classBranchCovered={coveredBranches}|classBranchTotal={totalBranches}|branchDetail={(branchDetail&&branchMatch?"reconciled":"limited-branch-mapping")}|PASS");
}
Need(observed.All(x=>Hash(x.Key)==x.Value),"Read-only artifact identity drift.");
Console.WriteLine($"MATH-RS452-RETAINED-VERIFICATION|samples=63|startupSamples=3|passed=35|coverageReports=2|lineDetailReconciled={fullLineDetails}|branchDetailReconciled={fullBranchDetails}|negativeControls=10|artifactHashes={observed.Count}|replay=false|publication=false|PASS");

static void CheckReceipt(JsonNode ledger,string run,string prefix,int attempt,int prep,int allocated)
{
    var r=Read(S(ledger,"reportPath"));
    Need(S(r,"runId")==run && S(r,"outcome")=="succeeded" && I(r,"attempt")==attempt &&
        S(r["executor"]!,"toolVersion")==S(ledger,"executor") && Arr(r,"boundaryViolations").Length==0 &&
        I(r["priorInvocationFailures"]!,"preparationFailureCount")==prep &&
        I(r["priorInvocationFailures"]!,"allocatedAttemptFailureCount")==allocated &&
        B(r["priorInvocationFailures"]!,"firstPassSucceeded")== (prep==0 && allocated==0),"Durable failure lineage "+run);
    var v=Arr(r,"validations").Single(x=>S(x,"Id")==S(ledger,"validationId"));
    Need(I(v,"ExitCode")==0 && !B(v,"TimedOut") && !B(v,"Cancelled"),"Validation outcome "+run);
    var markers=S(v,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith(prefix,StringComparison.Ordinal));
    Need(markers.SequenceEqual(Arr(ledger,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"Durable marker projection "+run);
}
static void CheckMeasurements(JsonNode m,JsonNode ledger,(string Workload,int Operations)[]? workloadPlan=null,string prefix="MATH-RS449")
{
    var workloads=workloadPlan??[("exact-rational-product",200),("finite-type7-median",32),("streaming-moments",32)];
    var launches=Arr(m,"launches");
    var startup=Arr(m,"startupTicks").Select(x=>x.GetValue<long>()).ToArray();
    Need(launches.Length==3 && launches.Select(x=>I(x,"launch")).Order().SequenceEqual(Enumerable.Range(0,3)) &&
        startup.Length==3 && startup.All(x=>x>0) && L(m,"startupFrequency")>0 && L(m,"measurementElapsedMilliseconds")<=180000,
        "Launch/startup roster.");
    var marker=prefix+"-STARTUP|ticks="+string.Join(",",startup)+"|frequency="+L(m,"startupFrequency")+"|scope=host-inclusive|PASS";
    Need(Arr(ledger,"markers").Any(x=>x.GetValue<string>()==marker),"Startup durable projection.");
    foreach(var launch in launches)
    {
        var host=launch["host"]!; var memory=launch["memory"]!;
        Need(L(host,"stopwatchFrequency")>0 && I(host,"logicalProcessors")>0 && !string.IsNullOrWhiteSpace(S(host,"cpu")) &&
            L(memory,"workingSetBytes")>0 && L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Host/memory observation.");
    }
    var samples=Arr(m,"samples");
    Need(samples.Length==workloads.Length*21 && Arr(m,"summaries").Length==workloads.Length && JsonNode.DeepEquals(m["summaries"],ledger["summaries"]),"Sample/summary projection.");
    foreach(var (workload,ops) in workloads)
    {
        var rows=samples.Where(x=>S(x,"Workload")==workload).ToArray();
        Need(rows.Length==21,"Workload sample roster.");
        foreach(var launch in launches)
        {
            var group=rows.Where(x=>I(x,"Launch")==I(launch,"launch")).ToArray();
            Need(group.Select(x=>I(x,"Batch")).Order().SequenceEqual(Enumerable.Range(0,7)) &&
                group.All(x=>I(x,"Operations")==ops && L(x,"ElapsedTicks")>0 && L(x,"AllocatedBytes")>=0 &&
                    L(x,"Frequency")==L(launch["host"]!,"stopwatchFrequency")),"Raw measurement roster.");
        }
        var t=rows.Select(x=>(double)L(x,"ElapsedTicks")*1e9/L(x,"Frequency")/ops).Order().ToArray();
        var a=rows.Select(x=>(double)L(x,"AllocatedBytes")/ops).Order().ToArray();
        var s=Arr(m,"summaries").Single(x=>S(x,"workload")==workload);
        Need(I(s,"samples")==21 && t.All(double.IsFinite) && a.All(double.IsFinite),"Summary roster.");
        foreach(var (key,value) in new[]{("minNsPerOp",t[0]),("medianNsPerOp",t[10]),("maxNsPerOp",t[^1]),
            ("rangeNsPerOp",t[^1]-t[0]),("minBytesPerOp",a[0]),("medianBytesPerOp",a[10]),("maxBytesPerOp",a[^1])})
            Need(s[key]!.GetValue<double>()==value,"Independent summary differs: "+workload+"/"+key);
    }
}
static string Under(string root,string relative)
{
    Need(!Path.IsPathRooted(relative) && !relative.Contains('\\') && !relative.Contains(':') &&
        !relative.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe retained path.");
    return root=="."?relative:root.TrimEnd('/')+"/"+relative;
}
static XDocument Xml(string path)
{
    Need(new FileInfo(path).Length is >0 and <=33554432,"XML size.");
    using var reader=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=67108864});
    return XDocument.Load(reader);
}
static JsonObject Read(string path) => JsonNode.Parse(File.ReadAllText(path))!.AsObject();
static JsonNode[] Arr(JsonNode n,string key) => n[key]!.AsArray().Select(x=>x!).ToArray();
static string S(JsonNode n,string key) => n[key]!.GetValue<string>();
static int I(JsonNode n,string key) => n[key]!.GetValue<int>();
static long L(JsonNode n,string key) => n[key]!.GetValue<long>();
static bool B(JsonNode n,string key) => n[key]!.GetValue<bool>();
static string Digest(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string label){if(!condition)throw new InvalidDataException("M12 retained verification: "+label);}
static void Reject(Action action,string label,string prefix="MATH-RS452")
{
    try{action();}catch(InvalidDataException){Console.WriteLine(prefix+"-NEGATIVE|"+label+"|PASS");return;}
    throw new InvalidDataException("Negative control accepted: "+label);
}

static void CheckQuantileBaseline() => CheckKernelBaseline(
    "docs/engineering/m12-quantile-evidence-rs495.json",
    "457bf7d45e8d260b7edfc977e6bfadb6f4ef708b",
    "5667623c128d64217ebf459eed3f7fedeb944dc8",
    "RS495","RS496","math-rs495-quantile-measurements",
    "docs/engineering/m12-quantile-protocol-rs495.json",
    "build/artifacts/m12-quantile-red-e82b095dda39",
    "9c52a4549f634e08347bc5cab61f2d0997360bd3ec021a41d695a33a63fb78ac",50977,
    [("quantile-finite-small-type7",128),("quantile-finite-small-rank",128),("quantile-finite-sorted",16),
     ("quantile-finite-reverse",16),("quantile-finite-shuffled",2),("quantile-finite-repeated",2),
     ("quantile-finite-multiple",4),("quantile-exact-small",16),("quantile-exact-long",2)],
    "quantile","RETAINED-QUANTILES");

static void CheckMomentsBaseline() => CheckKernelBaseline(
    "docs/engineering/m12-streaming-moments-evidence-rs497.json","2e1dcd7dcc23d5fbf159934beab764fd091c5e6b","ab3cac1326c747cb846b14c3bc7bb6f2f0621623",
    "RS497","RS498","math-rs497-streaming-moments-measurements","docs/engineering/m12-streaming-moments-protocol-rs497.json",
    "build/artifacts/m12-moments-red-dc291e402113","72c989db49ba3b6c47d8c495ff1158dd794e8fbbdb5e27346812a62b631c5ce8",35162,
    [("moments-small",128),("moments-pattern",16),("moments-long",2),
     ("moments-shifted",16),("moments-shifted-reverse",16),("moments-checkpoint",32)],
    "moments","RETAINED-MOMENTS");

static void CheckNumericalBaseline() => CheckKernelBaseline(
    "docs/engineering/m12-numerical-kernels-evidence-rs499.json","7ed1fa2bbbde44603d03c65bdbc5f8c1906f8cc3","f75812220598c9ec98377414c0e6926ef59bcc44",
    "RS499","RS500","math-rs499-numerical-kernels-measurements","docs/engineering/m12-numerical-kernels-protocol-rs499.json",
    "build/artifacts/m12-numerical-red-1deae41b2dfb","ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf",37939,
    [("numerical-dot-small",256),("numerical-dot-long",32),("numerical-matrix-add",16),
     ("numerical-matrix-vector",16),("numerical-matrix-product-small",32),("numerical-matrix-product-budget",2)],
    "numerical","RETAINED-NUMERICAL",numericalGraph:true);

static void CheckKernelBaseline(string ledgerPath,string resultCommit,string sourceCommit,
    string measuredRun,string verificationRun,string validationId,string protocolPath,
    string workspace,string reportDigest,int reportBytes,(string Workload,int Operations)[] expectedPlan,
    string controlLabel,string resultLabel,bool numericalGraph=false)
{
    var ledger=Read(ledgerPath);
    var prefix="MATH-"+measuredRun;
    var verificationPrefix="MATH-"+verificationRun;
    var sampleCount=expectedPlan.Length*21;
    Need(S(ledger,"sourceResultCommit")==resultCommit &&
        S(ledger,"reportPath")==".aura/workflow/reports/"+measuredRun+"/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"validationId")==validationId &&
        S(ledger,"workspace")==workspace &&
        S(ledger,"reportSha256")==reportDigest && I(ledger,"reportBytes")==reportBytes &&
        I(ledger,"workloads")==expectedPlan.Length && I(ledger,"launches")==3 && I(ledger,"samples")==sampleCount &&
        I(ledger,"startupSamples")==3 && !B(ledger,"coverageQualified") &&
        !B(ledger,"performanceImprovementClaimed") && !B(ledger,"publication"),"Pinned statistical receipt projection "+measuredRun);
    CheckReceipt(ledger,measuredRun,prefix+"-",1,0,0);
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"measurement-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained report identity.");
    var report=Read(reportPath);
    var protocol=Read(protocolPath);
    Need(S(protocol,"sourceCommit")==sourceCommit &&
        S(report,"sourceCommit")==S(protocol,"sourceCommit") && S(report,"sdk")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" && B(report,"auditEnabled") &&
        !B(report,"coverageQualified") && !B(report,"performanceImprovementClaimed") && !B(report,"publication"),"Current baseline scope.");
    Need(Hash(protocolPath)==S(report,"protocolSha256") &&
        Hash("docs/engineering/ProbeM12BenchmarkMeasurements.cs")==S(report,"driverSha256"),"Protocol and driver identity.");
    var pin=Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
    var snapshotPath=Under(S(pin,"workspace"),"source-snapshot.json");
    Need(Hash(snapshotPath)==S(pin,"sourceSnapshotSha256"),"Pinned original snapshot.");
    var originalInputs=Read(snapshotPath)["inputs"]!.AsObject();
    Need(originalInputs.Count==294,"Original input count.");
    var expected=originalInputs.Select(x=>x.Key).Where(x=>x.StartsWith("src/projects/dw.quantities/",StringComparison.Ordinal) ||
        x.StartsWith("src/projects/dw.tools.math.statistics/",StringComparison.Ordinal) ||
        (numericalGraph && (x.StartsWith("src/projects/dw.tools.math.ir/",StringComparison.Ordinal) ||
            x.StartsWith("src/projects/dw.tools.math.numerics/",StringComparison.Ordinal))) ||
        x is "global.json" or "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" ||
        x.StartsWith("docs/distribution/m5-package-",StringComparison.Ordinal)).Concat(new[]{
            "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/Program.cs",
            "tools/dw.tools.math.benchmarks/packages.lock.json"}).ToHashSet(StringComparer.Ordinal);
    var inputs=report["inputHashes"]!.AsObject();
    Need(expected.SetEquals(inputs.Select(x=>x.Key)) && inputs.Count==(numericalGraph?44:31),"Retained measured input roster.");
    var budget=Read("docs/engineering/m12-add-budget-evidence-rs458.json");
    var changes=Arr(budget,"sourceDeltas").ToDictionary(x=>S(x,"path"),x=>x,StringComparer.Ordinal);
    Need(changes.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"src/projects/dw.quantities/ExactRationalBudget.cs",
        "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}),"Prior budget delta roster.");
    foreach(var (path,digest) in inputs)
    {
        var hash=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==hash && Hash(Under(root,path))==hash,"Retained measured input "+path);
        if(!originalInputs.TryGetPropertyValue(path,out var original))continue;
        var baseline=original!.GetValue<string>();
        Need(Hash(Under(S(pin,"workspace"),path))==baseline,"Historical input "+path);
        if(path=="src/projects/dw.quantities/ExactBinaryNumber.cs")
            Need(hash=="3833347cd7d2f246a122e1c764ebeb758ec00ce8a0743c4a6a5da343fb0281fe" && hash!=baseline,"Integrated decoder delta.");
        else if(changes.TryGetValue(path,out var delta))
            Need(S(delta,"oldSha256")==baseline && S(delta,"currentSha256")==hash,"Admitted budget delta.");
        else Need(hash==baseline,"Unadmitted measured input delta "+path);
    }
    var binaries=report["binaryHashes"]!.AsObject();
    string[] expectedBinaries=numericalGraph?
        ["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"]:
        ["dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"];
    Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedBinaries),"Binary roster.");
    if(numericalGraph)
    {
        var locked=Read(Under(root,"tools/dw.tools.math.benchmarks/packages.lock.json"))["dependencies"]!.AsObject();
        Need(locked.Count==1 && locked.ContainsKey("net11.0"),"Tool lock target.");
        var dependencies=locked["net11.0"]!.AsObject();
        Need(dependencies.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal)
            .SetEquals(expectedBinaries.Where(x=>x!="dw.tools.math.benchmarks")) &&
            dependencies.All(x=>S(x.Value!,"type")=="Project"),"Measured project-only lock graph.");
    }
    foreach(var (name,digest) in binaries)
    {
        Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
            Hash(Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+name);
    }
    var plan=Arr(protocol,"workloads").Select(x=>(S(x,"id"),I(x,"operationsPerBatch"))).ToArray();
    Need(plan.SequenceEqual(expectedPlan),"Statistical protocol workload roster.");
    CheckMeasurements(report,ledger,plan,prefix);
    var tampered=report.DeepClone().AsObject();
    tampered["samples"]!.AsArray()[0]!["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckMeasurements(tampered,ledger,plan,prefix),controlLabel+"-altered-sample",verificationPrefix);
    bytes[0]^=1;
    Reject(()=>Need(Digest(bytes)==S(ledger,"reportSha256"),"Altered report digest."),controlLabel+"-altered-digest",verificationPrefix);
    Console.WriteLine(verificationPrefix+"-"+resultLabel+"|workloads="+expectedPlan.Length+"|samples="+sampleCount+"|startupSamples=3|negativeControls=2|inputIdentities="+inputs.Count+
        "|binaryIdentities="+binaries.Count+"|replay=false|optimization=false|publication=false|PASS");
}

static void CheckRationalHotPaths()
{
    var ledger=Read("docs/engineering/m12-rational-hot-path-evidence-rs478.json");
    Need(S(ledger,"sourceResultCommit")=="d40470daa9df75a15d857ea0864e95d2971aab06" && S(ledger,"reportPath")==".aura/workflow/reports/RS478/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs478-rational-hot-path-measurements" &&
        B(ledger,"firstPass") && S(ledger,"workspace")=="build/artifacts/m12-rational-red-3bc848aee565" &&
        S(ledger,"reportSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc","Pinned RS478 receipt projection.");
    CheckReceipt(ledger,"RS478","MATH-RS478-",1,0,0);
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"measurement-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained report identity.");
    var report=Read(reportPath);
    const string protocolPath="docs/engineering/m12-rational-hot-paths-protocol-rs478.json";
    var protocol=Read(protocolPath);
    Need(S(report,"sourceCommit")==S(protocol,"sourceCommit") && S(report,"sdk")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" && B(report,"auditEnabled") &&
        !B(report,"coverageQualified") && !B(report,"performanceImprovementClaimed") && !B(report,"publication"),"Current baseline scope.");
    Need(Hash(protocolPath)==S(report,"protocolSha256") &&
        Hash("docs/engineering/ProbeM12BenchmarkMeasurements.cs")==S(report,"driverSha256"),"Protocol and driver identity.");
    var pin=Read("docs/engineering/m12-pinned-assembly-evidence-rs440.json");
    var snapshotPath=Under(S(pin,"workspace"),"source-snapshot.json");
    Need(Hash(snapshotPath)==S(pin,"sourceSnapshotSha256"),"Pinned original snapshot.");
    var originalInputs=Read(snapshotPath)["inputs"]!.AsObject();
    Need(originalInputs.Count==294,"Original input count.");
    var expected=originalInputs.Select(x=>x.Key).Where(x=>x.StartsWith("src/projects/dw.quantities/",StringComparison.Ordinal) ||
        x.StartsWith("src/projects/dw.tools.math.statistics/",StringComparison.Ordinal) ||
        x is "global.json" or "Directory.Build.props" or "Directory.Packages.props" or "NuGet.config" ||
        x.StartsWith("docs/distribution/m5-package-",StringComparison.Ordinal)).Concat(new[]{
            "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj","tools/dw.tools.math.benchmarks/Program.cs",
            "tools/dw.tools.math.benchmarks/packages.lock.json"}).ToHashSet(StringComparer.Ordinal);
    var inputs=report["inputHashes"]!.AsObject();
    Need(expected.SetEquals(inputs.Select(x=>x.Key)),"Retained measured input roster.");
    foreach(var (path,digest) in inputs)
        Need(Hash(Under(".",path))==digest!.GetValue<string>() && Hash(Under(root,path))==digest.GetValue<string>(),"Retained measured input "+path);
    var binaries=report["binaryHashes"]!.AsObject();
    Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Binary roster.");
    foreach(var (name,digest) in binaries)
    {
        Need(Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
            Hash(Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+name);
    }
    var plan=Arr(protocol,"workloads").Select(x=>(S(x,"id"),I(x,"operationsPerBatch"))).ToArray();
    Need(plan.Length==8 && plan.Select(x=>x.Item1).Distinct(StringComparer.Ordinal).Count()==8,"Rational protocol workload roster.");
    CheckMeasurements(report,ledger,plan,"MATH-RS478");
    var tampered=report.DeepClone().AsObject();
    tampered["samples"]!.AsArray()[0]!["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckMeasurements(tampered,ledger,plan,"MATH-RS478"),"rational-altered-sample","MATH-RS479");
    bytes[0]^=1;
    Reject(()=>Need(Digest(bytes)==S(ledger,"reportSha256"),"Altered report digest."),"rational-altered-digest","MATH-RS479");
    Console.WriteLine("MATH-RS479-RETAINED-RED|workloads=8|samples=168|startupSamples=3|negativeControls=2|inputIdentities="+inputs.Count+
        "|binaryIdentities=3|replay=false|optimization=false|publication=false|PASS");
}

static void CheckCrossCancellation()
{
    var ledger=Read("docs/engineering/m12-cross-cancellation-evidence-rs480.json");
    Need(S(ledger,"sourceResultCommit")=="2b8a9e99ea091b33455107f7b755582caf341ebe" && S(ledger,"reportPath")==".aura/workflow/reports/RS480/attempt-001.json" &&
        S(ledger,"reportSha256")=="b4c6d96db617fae682460254bd0b852173f4f24c8606b301d12ad1c7b1198efa" && S(ledger,"workspace")=="build/artifacts/m12-rational-cross-cancel-92336979ceba" &&
        S(ledger,"validationId")=="math-rs480-cross-cancellation-paired" && B(ledger,"firstPass"),"Pinned experiment ledger.");
    CheckReceipt(ledger,"RS480","MATH-RS480-",1,0,0);
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    Need(Hash(reportPath)==S(ledger,"reportSha256") && new FileInfo(reportPath).Length==I(ledger,"reportBytes"),"Retained experiment report.");
    var report=Read(reportPath);
    const string product="src/projects/dw.quantities/ExactRational.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12RationalCrossCancellationCorpus.cs";
    const string driver="docs/engineering/ProbeM12RationalCrossCancellation.cs";
    const string referenceRoot="build/artifacts/m12-rational-red-3bc848aee565";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc" &&
        S(report,"sourceCommit")=="b8faeefa286ad3081f067cd2d07e2477b1f17cba","Measured source reference.");
    var reference=Read(referencePath);
    Need(JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256"),"Experiment scope and identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==31,"Measured input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input identity "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal)==candidateSource,"Only candidate multiplication delta.");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12RationalCrossCancellationCorpus.cs"))==S(report,"fixtureSha256"),"Experiment fixture "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measured binary roster.");
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+variant+"/"+name);
    }
    var protocol=Read("docs/engineering/m12-rational-hot-paths-protocol-rs478.json");
    Need(Hash("docs/engineering/m12-rational-hot-paths-protocol-rs478.json")==S(reference,"protocolSha256"),"Protocol identity.");
    var plan=Arr(protocol,"workloads").Select(x=>(S(x,"id"),I(x,"operationsPerBatch"))).ToArray();
    CheckPairs(report,ledger,plan);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="rational-product-cross-cancel"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan),"altered-paired-allocations","MATH-RS481");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan),"altered-eligibility","MATH-RS481");
    Console.WriteLine("MATH-RS481-RETAINED-CROSS-CANCEL|workloads=8|pairs=3|samples=336|inputIdentities=31|binaryIdentities=6|negativeControls=2|material=true|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS");
}
static void CheckPairs(JsonNode report,JsonNode ledger,(string Name,int Operations)[] plan,bool comparisonExperiment=false,bool decodeExperiment=false,bool quantileSelectionExperiment=false,bool groupedQuantileExperiment=false,bool exactQuantileExperiment=false,bool genericMathExperiment=false,bool momentsMergeExperiment=false,bool contiguousAccessExperiment=false,bool outputAllocationExperiment=false,bool elementwiseSimdExperiment=false)
{
    var samples=Arr(report,"samples");
    var launches=Arr(report,"launches");
    Need((comparisonExperiment?1:0)+(decodeExperiment?1:0)+(quantileSelectionExperiment?1:0)+(groupedQuantileExperiment?1:0)+(exactQuantileExperiment?1:0)+(genericMathExperiment?1:0)+(momentsMergeExperiment?1:0)+(contiguousAccessExperiment?1:0)+(outputAllocationExperiment?1:0)+(elementwiseSimdExperiment?1:0)<=1,"One experiment scope.");
    int expectedWorkloads=elementwiseSimdExperiment?8:(groupedQuantileExperiment||exactQuantileExperiment||genericMathExperiment||momentsMergeExperiment||contiguousAccessExperiment||outputAllocationExperiment)?6:quantileSelectionExperiment?9:decodeExperiment?12:comparisonExperiment?10:8;
    Need(plan.Length==expectedWorkloads && samples.Length==expectedWorkloads*42 && launches.Length==6 &&
        L(report,"measurementElapsedMilliseconds") is >0 and <=180000,"Paired report roster.");
    for(int pair=0;pair<3;pair++)
    {
        string first=pair%2==0?"baseline":"candidate";
        string second=pair%2==0?"candidate":"baseline";
        Need(I(launches[pair*2],"Pair")==pair && I(launches[pair*2+1],"Pair")==pair &&
            S(launches[pair*2],"Variant")==first && S(launches[pair*2+1],"Variant")==second,"Alternating launch order.");
    }
    foreach(var launch in launches)
    {
        var host=launch["Host"]!;
        var memory=launch["Memory"]!;
        Need(JsonNode.DeepEquals(host,launches[0]["Host"]) &&
            L(host,"stopwatchFrequency")>0 && L(memory,"workingSetBytes")>0 &&
            L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Paired host and memory.");
    }
    Need(JsonNode.DeepEquals(report["comparisons"],ledger["comparisons"]),"Recorded comparison projection.");
    static double Median(IEnumerable<double> values)
    {
        var sorted=values.Order().ToArray();
        Need(sorted.Length>0 && sorted.Length%2==1 && sorted.All(double.IsFinite),"Median roster.");
        return sorted[sorted.Length/2];
    }
    static double Ns(JsonNode row)=>(double)L(row,"ElapsedTicks")*1e9/L(row,"Frequency")/I(row,"Operations");
    static double Alloc(JsonNode row)=>(double)L(row,"AllocatedBytes")/I(row,"Operations");
    foreach(var (workload,operations) in plan)
    {
        foreach(var launch in launches)
        {
            var group=samples.Where(x=>S(x,"Workload")==workload && I(x,"Pair")==I(launch,"Pair") && S(x,"Variant")==S(launch,"Variant")).ToArray();
            Need(group.Select(x=>I(x,"Batch")).Order().SequenceEqual(Enumerable.Range(0,7)) &&
                group.All(x=>I(x,"Operations")==operations && L(x,"ElapsedTicks")>0 && L(x,"AllocatedBytes")>=0 &&
                    L(x,"Frequency")==L(launch["Host"]!,"stopwatchFrequency")),"Raw paired sample roster "+workload);
        }
        var baseline=samples.Where(x=>S(x,"Workload")==workload && S(x,"Variant")=="baseline").ToArray();
        var candidate=samples.Where(x=>S(x,"Workload")==workload && S(x,"Variant")=="candidate").ToArray();
        Need(baseline.Length==21 && candidate.Length==21,"Workload size.");
        var ratios=Enumerable.Range(0,3).Select(pair=>Median(candidate.Where(x=>I(x,"Pair")==pair).Select(Ns))/
            Median(baseline.Where(x=>I(x,"Pair")==pair).Select(Ns))).ToArray();
        var comparison=Arr(report,"comparisons").Single(x=>S(x,"Workload")==workload);
        Need(Arr(comparison,"PairedRatios").Select(x=>x.GetValue<double>()).SequenceEqual(ratios),"Paired ratios "+workload);
        foreach(var (key,value) in new[]{("MedianPairedRatio",Median(ratios)),("BaselineMedianNs",Median(baseline.Select(Ns))),
            ("CandidateMedianNs",Median(candidate.Select(Ns))),("BaselineBytes",Median(baseline.Select(Alloc))),
            ("CandidateBytes",Median(candidate.Select(Alloc)))})
            Need(comparison[key]!.GetValue<double>()==value,"Independent comparison "+workload+"/"+key);
    }
    if(momentsMergeExperiment)
    {
        var mergeTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="merge-long-eight");
        bool mergeMaterial=(D(mergeTarget,"BaselineBytes")>0 && D(mergeTarget,"CandidateBytes")<=D(mergeTarget,"BaselineBytes")*0.75) ||
            D(mergeTarget,"MedianPairedRatio")<=0.80;
        bool mergeTargetSafe=Safe(mergeTarget);
        var mergeOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")!="merge-long-eight").ToArray();
        Need(mergeOrdinary.Length==5,"Merge ordinary workload roster.");
        bool mergeOrdinarySafe=mergeOrdinary.All(Safe);
        bool mergeEligible=mergeMaterial && mergeTargetSafe && mergeOrdinarySafe;
        foreach(var (key,value) in new[]{("material",mergeMaterial),( "targetSafe",mergeTargetSafe),("ordinarySafe",mergeOrdinarySafe),("eligible",mergeEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent merge design decision "+key);
        Need(!mergeMaterial && !mergeTargetSafe && !mergeOrdinarySafe && !mergeEligible,"Observed merge ineligibility.");
        return;
    }
    if(elementwiseSimdExperiment)
    {
        var simdTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="numerical-matrix-add");
        var simdOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")=="numerical-matrix-add-small" ||
            S(x,"Workload")=="numerical-matrix-add-tail").ToArray();
        Need(simdOrdinary.Length==2,"Changed ordinary SIMD workload roster.");
        bool simdHardware=Arr(ledger,"markers").Any(x=>x.GetValue<string>()=="MATH-RS522-HARDWARE|variant=baseline|MATH-RS522-SIMD-HARDWARE|accelerated=true|width=4|PASS") &&
            S(report["hardware"]!,"baseline")=="MATH-RS522-SIMD-HARDWARE|accelerated=true|width=4|PASS" &&
            S(report["hardware"]!,"candidate")=="MATH-RS522-SIMD-HARDWARE|accelerated=true|width=4|PASS";
        bool simdMaterial=D(simdTarget,"MedianPairedRatio")<=0.80;
        bool simdTargetSafe=Safe(simdTarget),simdOrdinarySafe=simdOrdinary.All(Safe);
        bool simdEligible=simdHardware && simdMaterial && simdTargetSafe && simdOrdinarySafe;
        foreach(var (key,value) in new[]{("hardwareAccelerated",simdHardware),("material",simdMaterial),("targetSafe",simdTargetSafe),("ordinarySafe",simdOrdinarySafe),("eligible",simdEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent SIMD decision "+key);
        Need(simdHardware && !simdMaterial && simdTargetSafe && simdOrdinarySafe && !simdEligible,"Observed SIMD ineligibility.");
        return;
    }
    if(outputAllocationExperiment)
    {
        var allocationTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="numerical-matrix-add");
        var allocationOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")!="numerical-matrix-add" &&
            !S(x,"Workload").StartsWith("numerical-dot-",StringComparison.Ordinal)).ToArray();
        Need(allocationOrdinary.Length==3,"Changed ordinary allocation workload roster.");
        bool allocationMaterial=(D(allocationTarget,"BaselineBytes")>0 && D(allocationTarget,"CandidateBytes")<=D(allocationTarget,"BaselineBytes")*0.75) ||
            D(allocationTarget,"MedianPairedRatio")<=0.80;
        bool allocationTargetSafe=Safe(allocationTarget),allocationOrdinarySafe=allocationOrdinary.All(Safe);
        bool allocationEligible=allocationMaterial && allocationTargetSafe && allocationOrdinarySafe;
        foreach(var (key,value) in new[]{("material",allocationMaterial),("targetSafe",allocationTargetSafe),("ordinarySafe",allocationOrdinarySafe),("eligible",allocationEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent allocation decision "+key);
        Need(allocationEligible,"Observed allocation candidate eligibility.");
        return;
    }
    if(genericMathExperiment || contiguousAccessExperiment)
    {
        var genericTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="numerical-matrix-product-budget");
        bool genericMaterial=(D(genericTarget,"BaselineBytes")>0 && D(genericTarget,"CandidateBytes")<=D(genericTarget,"BaselineBytes")*0.75) ||
            D(genericTarget,"MedianPairedRatio")<=0.80;
        bool genericTargetSafe=Safe(genericTarget);
        var genericOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")!="numerical-matrix-product-budget" &&
            S(x,"Workload")!="numerical-matrix-add").ToArray();
        Need(genericOrdinary.Length==4,"Changed ordinary workload roster.");
        bool genericOrdinarySafe=genericOrdinary.All(Safe);
        bool genericEligible=genericMaterial && genericTargetSafe && genericOrdinarySafe;
        foreach(var (key,value) in new[]{("material",genericMaterial),("targetSafe",genericTargetSafe),("ordinarySafe",genericOrdinarySafe),("eligible",genericEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent Generic Math decision "+key);
        Need(genericMaterial==contiguousAccessExperiment && genericTargetSafe && genericOrdinarySafe && genericEligible==contiguousAccessExperiment,"Observed ordered numerical candidate disposition.");
        return;
    }
    if(exactQuantileExperiment)
    {
        var exactTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="exact-long-bits-rank");
        bool exactMaterial=(D(exactTarget,"BaselineBytes")>0 && D(exactTarget,"CandidateBytes")<=D(exactTarget,"BaselineBytes")*0.75) ||
            D(exactTarget,"MedianPairedRatio")<=0.80;
        bool exactTargetSafe=Safe(exactTarget);
        var exactOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")!="exact-long-bits-rank").ToArray();
        Need(exactOrdinary.Length==5,"Exact ordinary workload roster.");
        bool exactOrdinarySafe=exactOrdinary.All(Safe);
        bool exactEligible=exactMaterial && exactTargetSafe && exactOrdinarySafe;
        foreach(var (key,value) in new[]{("material",exactMaterial),("targetSafe",exactTargetSafe),("ordinarySafe",exactOrdinarySafe),("eligible",exactEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent exact selection decision "+key);
        Need(exactEligible,"Observed exact candidate eligibility.");
        return;
    }
    if(groupedQuantileExperiment)
    {
        var groupedTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="grouped-shuffled-eight");
        bool groupedMaterial=(D(groupedTarget,"BaselineBytes")>0 && D(groupedTarget,"CandidateBytes")<=D(groupedTarget,"BaselineBytes")*0.75) ||
            D(groupedTarget,"MedianPairedRatio")<=0.80;
        bool groupedTargetSafe=Safe(groupedTarget);
        var groupedOrdinary=Arr(report,"comparisons").Where(x=>S(x,"Workload")!="grouped-small-single" &&
            S(x,"Workload")!="grouped-shuffled-eight").ToArray();
        Need(groupedOrdinary.Length==4,"Multi-query ordinary workload roster.");
        bool groupedOrdinarySafe=groupedOrdinary.All(Safe);
        bool groupedEligible=groupedMaterial && groupedTargetSafe && groupedOrdinarySafe;
        foreach(var (key,value) in new[]{("material",groupedMaterial),("targetSafe",groupedTargetSafe),("ordinarySafe",groupedOrdinarySafe),("eligible",groupedEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent group-specific decision "+key);
        Need(groupedEligible,"Observed group-specific design interest.");
        return;
    }
    if(quantileSelectionExperiment)
    {
        var quantileTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="quantile-finite-shuffled");
        bool quantileMaterial=(D(quantileTarget,"BaselineBytes")>0 && D(quantileTarget,"CandidateBytes")<=D(quantileTarget,"BaselineBytes")*0.75) ||
            D(quantileTarget,"MedianPairedRatio")<=0.80;
        bool quantileTargetSafe=Safe(quantileTarget);
        var ordinaryCases=Arr(report,"comparisons").Where(x=>S(x,"Workload").StartsWith("quantile-finite-",StringComparison.Ordinal) &&
            S(x,"Workload")!="quantile-finite-shuffled").ToArray();
        Need(ordinaryCases.Length==6,"Finite ordinary workload roster.");
        bool quantileOrdinarySafe=ordinaryCases.All(Safe);
        bool quantileEligible=quantileMaterial && quantileTargetSafe && quantileOrdinarySafe;
        foreach(var (key,value) in new[]{("material",quantileMaterial),("targetSafe",quantileTargetSafe),("ordinarySafe",quantileOrdinarySafe),("eligible",quantileEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent quantile decision "+key);
        Need(quantileMaterial && quantileTargetSafe && !quantileOrdinarySafe && !quantileEligible &&
            ordinaryCases.Where(x=>!Safe(x)).Select(x=>S(x,"Workload")).SequenceEqual(new[]{"quantile-finite-small-rank"}),
            "Observed finite candidate rejection.");
        return;
    }
    if(decodeExperiment)
    {
        var decodeTarget=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="binary64-decode-dyadic-long");
        var decodeSmall=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="binary64-decode-small-ordinary");
        var decodeSubnormal=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="binary64-decode-subnormal-ordinary");
        var decodeInteger=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="binary64-decode-integer-ordinary");
        bool decodeMaterial=(D(decodeTarget,"BaselineBytes")>0 && D(decodeTarget,"CandidateBytes")<=D(decodeTarget,"BaselineBytes")*0.75) ||
            D(decodeTarget,"MedianPairedRatio")<=0.80;
        bool decodeTargetSafe=Safe(decodeTarget),decodeSmallSafe=Safe(decodeSmall),decodeSubnormalSafe=Safe(decodeSubnormal),decodeIntegerSafe=Safe(decodeInteger);
        bool decodeEligible=decodeMaterial&&decodeTargetSafe&&decodeSmallSafe&&decodeSubnormalSafe&&decodeIntegerSafe;
        foreach(var (key,value) in new[]{("material",decodeMaterial),("targetSafe",decodeTargetSafe),("smallSafe",decodeSmallSafe),
            ("subnormalSafe",decodeSubnormalSafe),("integerSafe",decodeIntegerSafe),("eligible",decodeEligible)})
            Need(B(report,key)==value && B(ledger,key)==value,"Independent decoder decision "+key);
        Need(decodeEligible,"Observed decoder eligibility.");
        return;
    }
    var target=Arr(report,"comparisons").Single(x=>S(x,"Workload")== (comparisonExperiment?"rational-compare-long":"rational-product-cross-cancel"));
    var small=Arr(report,"comparisons").Single(x=>S(x,"Workload")== (comparisonExperiment?"rational-compare-small-ordinary":"rational-product-small"));
    var ordinary=Arr(report,"comparisons").Single(x=>S(x,"Workload")== (comparisonExperiment?"rational-compare-long-ordinary":"rational-product-long"));
    static double D(JsonNode node,string key)=>node[key]!.GetValue<double>();
    static bool Safe(JsonNode node)=>D(node,"MedianPairedRatio")<=1.15 && D(node,"CandidateBytes")<=D(node,"BaselineBytes");
    bool material=(D(target,"BaselineBytes")>0 && D(target,"CandidateBytes")<=D(target,"BaselineBytes")*0.75) || D(target,"MedianPairedRatio")<=0.80;
    bool targetSafe=Safe(target),smallSafe=Safe(small)&&D(small,"BaselineBytes")==0&&D(small,"CandidateBytes")==0,ordinarySafe=Safe(ordinary);
    bool eligible=material&&targetSafe&&smallSafe&&ordinarySafe;
    foreach(var (key,value) in new[]{("material",material),("targetSafe",targetSafe),("smallSafe",smallSafe),("ordinarySafe",ordinarySafe),("eligible",eligible)})
        Need(B(report,key)==value && B(ledger,key)==value,"Independent decision "+key);
    Need(material && targetSafe && !smallSafe && !ordinarySafe && !eligible,"Observed candidate rejection.");
}

static void CheckSpanParsing()
{
    var ledger=Read("docs/engineering/m12-span-parsing-evidence-rs482.json");
    Need(S(ledger,"sourceResultCommit")=="25181944464e03288dc5e5bed916acae907c25ce" && S(ledger,"reportPath")==".aura/workflow/reports/RS482/attempt-001.json" &&
        S(ledger,"reportSha256")=="7e5c434f7fdf5b8f6e0e1e4e87fb724ccb696ce97352d56cf728a8061934af78" && S(ledger,"workspace")=="build/artifacts/m12-rational-span-parse-877bcfed0c4c" &&
        S(ledger,"validationId")=="math-rs482-span-parsing-paired" && B(ledger,"firstPass") && I(ledger,"oracleCasesPerBuild")==1578,"Pinned experiment ledger.");
    CheckReceipt(ledger,"RS482","MATH-RS482-",1,0,0);
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    Need(Hash(reportPath)==S(ledger,"reportSha256") && new FileInfo(reportPath).Length==I(ledger,"reportBytes"),"Retained experiment report.");
    var report=Read(reportPath);
    const string product="src/projects/dw.quantities/ExactRational.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12RationalSpanParsingCorpus.cs";
    const string driver="docs/engineering/ProbeM12RationalSpanParsing.cs";
    const string referenceRoot="build/artifacts/m12-rational-red-3bc848aee565";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc" &&
        S(report,"sourceCommit")=="b8faeefa286ad3081f067cd2d07e2477b1f17cba","Measured source reference.");
    var reference=Read(referencePath);
    Need(JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") &&
        S(report,"experimentBaselineCommit")=="5fe5eed25820a11c82869324c2bc9c1f6a83d1b4" &&
        S(report,"oracleMarker")==S(ledger,"oracleMarker") &&
        S(ledger,"oracleMarker")=="MATH-RS482-PARSE-CORPUS|cases=1578|accepted=235|refused=1343|PASS" &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256"),"Experiment scope and identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==31,"Measured input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input identity "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    var oldHelpers=MethodText(experimentDriver,"originalHelpers");
    var newHelpers=MethodText(experimentDriver,"candidateHelpers");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Split(oldHelpers,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal).Replace(oldHelpers,newHelpers,StringComparison.Ordinal)==candidateSource,"Only candidate parsing delta.");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12RationalSpanParsingCorpus.cs"))==S(report,"fixtureSha256"),"Experiment fixture "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measured binary roster.");
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+variant+"/"+name);
    }
    var protocol=Read("docs/engineering/m12-rational-hot-paths-protocol-rs478.json");
    Need(Hash("docs/engineering/m12-rational-hot-paths-protocol-rs478.json")==S(reference,"protocolSha256"),"Protocol identity.");
    var plan=Arr(protocol,"workloads").Select(x=>(S(x,"id"),I(x,"operationsPerBatch"))).ToArray();
    CheckSpanPairs(report,ledger,plan);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="rational-parse-fraction-long"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckSpanPairs(altered,ledger,plan),"altered-paired-allocations","MATH-RS483");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckSpanPairs(flipped,ledger,plan),"altered-eligibility","MATH-RS483");
    Console.WriteLine("MATH-RS483-RETAINED-SPAN-PARSE|workloads=8|pairs=3|samples=336|inputIdentities=31|binaryIdentities=6|oracleCasesPerBuild=1578|negativeControls=2|fractionMaterial=true|mixedMaterial=true|fractionSafe=true|mixedSafe=true|decimalSafe=false|eligible=false|productionChanged=false|publication=false|PASS");
}
static void CheckSpanPairs(JsonNode report,JsonNode ledger,(string Name,int Operations)[] plan)
{
    var samples=Arr(report,"samples");
    var launches=Arr(report,"launches");
    Need(plan.Length==8 && samples.Length==336 && launches.Length==6 &&
        L(report,"measurementElapsedMilliseconds") is >0 and <=180000,"Paired report roster.");
    for(int pair=0;pair<3;pair++)
    {
        string first=pair%2==0?"baseline":"candidate";
        string second=pair%2==0?"candidate":"baseline";
        Need(I(launches[pair*2],"Pair")==pair && I(launches[pair*2+1],"Pair")==pair &&
            S(launches[pair*2],"Variant")==first && S(launches[pair*2+1],"Variant")==second,"Alternating launch order.");
    }
    foreach(var launch in launches)
    {
        var host=launch["Host"]!;
        var memory=launch["Memory"]!;
        Need(JsonNode.DeepEquals(host,launches[0]["Host"]) &&
            L(host,"stopwatchFrequency")>0 && L(memory,"workingSetBytes")>0 &&
            L(memory,"peakWorkingSetBytes")>=L(memory,"workingSetBytes"),"Paired host and memory.");
    }
    Need(JsonNode.DeepEquals(report["comparisons"],ledger["comparisons"]),"Recorded comparison projection.");
    static double Median(IEnumerable<double> values)
    {
        var sorted=values.Order().ToArray();
        Need(sorted.Length>0 && sorted.Length%2==1 && sorted.All(double.IsFinite),"Median roster.");
        return sorted[sorted.Length/2];
    }
    static double Ns(JsonNode row)=>(double)L(row,"ElapsedTicks")*1e9/L(row,"Frequency")/I(row,"Operations");
    static double Alloc(JsonNode row)=>(double)L(row,"AllocatedBytes")/I(row,"Operations");
    foreach(var (workload,operations) in plan)
    {
        foreach(var launch in launches)
        {
            var group=samples.Where(x=>S(x,"Workload")==workload && I(x,"Pair")==I(launch,"Pair") && S(x,"Variant")==S(launch,"Variant")).ToArray();
            Need(group.Select(x=>I(x,"Batch")).Order().SequenceEqual(Enumerable.Range(0,7)) &&
                group.All(x=>I(x,"Operations")==operations && L(x,"ElapsedTicks")>0 && L(x,"AllocatedBytes")>=0 &&
                    L(x,"Frequency")==L(launch["Host"]!,"stopwatchFrequency")),"Raw paired sample roster "+workload);
        }
        var baseline=samples.Where(x=>S(x,"Workload")==workload && S(x,"Variant")=="baseline").ToArray();
        var candidate=samples.Where(x=>S(x,"Workload")==workload && S(x,"Variant")=="candidate").ToArray();
        Need(baseline.Length==21 && candidate.Length==21,"Workload size.");
        var ratios=Enumerable.Range(0,3).Select(pair=>Median(candidate.Where(x=>I(x,"Pair")==pair).Select(Ns))/
            Median(baseline.Where(x=>I(x,"Pair")==pair).Select(Ns))).ToArray();
        var comparison=Arr(report,"comparisons").Single(x=>S(x,"Workload")==workload);
        Need(Arr(comparison,"PairedRatios").Select(x=>x.GetValue<double>()).SequenceEqual(ratios),"Paired ratios "+workload);
        foreach(var (key,value) in new[]{("MedianPairedRatio",Median(ratios)),("BaselineMedianNs",Median(baseline.Select(Ns))),
            ("CandidateMedianNs",Median(candidate.Select(Ns))),("BaselineBytes",Median(baseline.Select(Alloc))),
            ("CandidateBytes",Median(candidate.Select(Alloc)))})
            Need(comparison[key]!.GetValue<double>()==value,"Independent comparison "+workload+"/"+key);
    }
    var fraction=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="rational-parse-fraction-long");
    var mixed=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="rational-parse-mixed-long");
    var small=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="rational-parse-small");
    var decimalLong=Arr(report,"comparisons").Single(x=>S(x,"Workload")=="rational-parse-decimal-long");
    static double D(JsonNode node,string key)=>node[key]!.GetValue<double>();
    static bool Safe(JsonNode node)=>D(node,"MedianPairedRatio")<=1.15 && D(node,"CandidateBytes")<=D(node,"BaselineBytes");
    static bool Material(JsonNode node)=>D(node,"BaselineBytes")>0 && D(node,"CandidateBytes")<=D(node,"BaselineBytes")*0.75;
    bool fractionMaterial=Material(fraction),mixedMaterial=Material(mixed);
    bool fractionSafe=Safe(fraction),mixedSafe=Safe(mixed),decimalSafe=Safe(small)&&Safe(decimalLong);
    bool eligible=fractionMaterial&&mixedMaterial&&fractionSafe&&mixedSafe&&decimalSafe;
    foreach(var (key,value) in new[]{("fractionMaterial",fractionMaterial),("mixedMaterial",mixedMaterial),("fractionSafe",fractionSafe),("mixedSafe",mixedSafe),("decimalSafe",decimalSafe),("eligible",eligible)})
        Need(B(report,key)==value && B(ledger,key)==value,"Independent decision "+key);
    Need(fractionMaterial && mixedMaterial && fractionSafe && mixedSafe && !decimalSafe && !eligible,"Observed candidate rejection.");
}

static JsonObject CheckComparisonReceipt()
{
    var ledger=Read("docs/engineering/m12-comparison-evidence-rs484.json");
    Need(S(ledger,"sourceResultCommit")=="c892a1b2369a41864afbb63ad76a10b0f632b190" && S(ledger,"reportPath")==".aura/workflow/reports/RS484/attempt-001.json" &&
        S(ledger,"reportSha256")=="49642668e03566efe2796992b4e350e7c4fab98d22d0d9eec0d1aebd78b8dfcc" && S(ledger,"workspace")=="build/artifacts/m12-rational-compare-b63a73c113f6" &&
        S(ledger,"validationId")=="math-rs484-comparison-paired" && B(ledger,"firstPass") && I(ledger,"oracleCasesPerBuild")==1089 && I(ledger,"samples")==420 &&
        I(ledger,"pairs")==3 && Arr(ledger,"comparisons").Length==10 && !B(ledger,"eligible"),"Pinned experiment ledger.");
    CheckReceipt(ledger,"RS484","MATH-RS484-",1,0,0);
    Need(S(ledger,"oracleMarker")=="MATH-RS484-COMPARE-CORPUS|cases=1089|PASS" &&
        new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>x.GetValue<string>()==
            "MATH-RS484-ORACLE|variant="+variant+"|"+S(ledger,"oracleMarker"))),"Both exact comparison oracle markers.");
    return ledger;
}

static void CheckComparisonExperiment()
{
    var ledger=CheckComparisonReceipt();
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    Need(Hash(reportPath)==S(ledger,"reportSha256") && new FileInfo(reportPath).Length==I(ledger,"reportBytes"),"Retained experiment report.");
    var report=Read(reportPath);
    const string product="src/projects/dw.quantities/ExactRational.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12RationalComparisonCorpus.cs";
    const string driver="docs/engineering/ProbeM12RationalComparison.cs";
    const string referenceRoot="build/artifacts/m12-rational-red-3bc848aee565";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc" &&
        S(report,"sourceCommit")=="b8faeefa286ad3081f067cd2d07e2477b1f17cba","Measured source reference.");
    var reference=Read(referencePath);
    Need(JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") &&
        S(report,"experimentBaselineCommit")=="2449fb4edda1fdb032ca99690c93700065160359" &&
        I(report,"oracleCasesPerBuild")==I(ledger,"oracleCasesPerBuild") &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256"),"Experiment scope and identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==31,"Measured input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input identity "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal)==candidateSource,"Only candidate comparison delta.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string oracleMode="if (args is [\"--self-test-comparison-corpus\"]){M12RationalComparisonCorpus.Check();return;}\n";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Original benchmark mode anchor.");
    var expectedProgram=originalProgram.Replace(startup,oracleMode+startup,StringComparison.Ordinal);
    const string patchStart="experimentProgram=PatchProgram(experimentProgram,\"\"\"\n";
    const string patchSeparator="\n\"\"\",\"\"\"\n";
    const string patchEnd="\n\"\"\");";
    var patches=experimentDriver.Split(patchStart,StringSplitOptions.None);
    Need(patches.Length==8,"Seven identical benchmark workload edits.");
    foreach(var patch in patches.Skip(1))
    {
        int separator=patch.IndexOf(patchSeparator,StringComparison.Ordinal);
        Need(separator>=0,"Benchmark patch separator.");
        int end=patch.IndexOf(patchEnd,separator+patchSeparator.Length,StringComparison.Ordinal);
        Need(end>=0,"Benchmark patch terminator.");
        string before=patch[..separator];
        string after=patch[(separator+patchSeparator.Length)..end];
        Need(expectedProgram.Split(before,StringSplitOptions.None).Length==2,"Pinned benchmark patch anchor.");
        expectedProgram=expectedProgram.Replace(before,after,StringComparison.Ordinal);
    }
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram,"Only declared benchmark delta "+variant);
        Need(Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12RationalComparisonCorpus.cs"))==S(report,"fixtureSha256"),"Experiment fixture "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measured binary roster.");
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+variant+"/"+name);
    }
    var protocol=Read("docs/engineering/m12-rational-hot-paths-protocol-rs478.json");
    Need(Hash("docs/engineering/m12-rational-hot-paths-protocol-rs478.json")==S(reference,"protocolSha256"),"Protocol identity.");
    var plan=Arr(protocol,"workloads").Select(x=>(Name:S(x,"id"),Operations:I(x,"operationsPerBatch")))
        .Append((Name:"rational-compare-small-ordinary",Operations:2000))
        .Append((Name:"rational-compare-long-ordinary",Operations:256)).ToArray();
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Pinned ten-workload plan.");
    CheckPairs(report,ledger,plan,comparisonExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="rational-compare-long"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,comparisonExperiment:true),"altered-paired-allocations","MATH-RS485");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan,comparisonExperiment:true),"altered-eligibility","MATH-RS485");
    Console.WriteLine("MATH-RS485-RETAINED-COMPARE|workloads=10|pairs=3|samples=420|inputIdentities=31|binaryIdentities=6|oracleCasesPerBuild=1089|negativeControls=2|material=true|smallSafe=false|ordinarySafe=false|eligible=false|productionChanged=false|publication=false|PASS");
}

static JsonObject CheckDecodeReceipt()
{
    var ledger=Read("docs/engineering/m12-binary64-decode-evidence-rs486.json");
    Need(S(ledger,"sourceResultCommit")=="e5955f882094763542189765d32269a0b5fe0021" && S(ledger,"reportPath")==".aura/workflow/reports/RS486/attempt-001.json" &&
        S(ledger,"reportSha256")=="22cedfef52c1329489f459592141955cfac760ef7de3a9aa07981e9b2e38b643" && S(ledger,"workspace")=="build/artifacts/m12-binary64-decode-c3ea7bff5563" &&
        S(ledger,"validationId")=="math-rs486-binary64-decode-paired" && B(ledger,"firstPass") && I(ledger,"oracleFinitePerBuild")==24564 && I(ledger,"oracleRefusedPerBuild")==6 && I(ledger,"samples")==504 &&
        I(ledger,"pairs")==3 && Arr(ledger,"comparisons").Length==12 && B(ledger,"eligible"),"Pinned experiment ledger.");
    CheckReceipt(ledger,"RS486","MATH-RS486-",1,0,0);
    Need(S(ledger,"oracleMarker")=="MATH-RS486-DECODE-CORPUS|finite=24564|refused=6|PASS" &&
        new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>x.GetValue<string>()==
            "MATH-RS486-ORACLE|variant="+variant+"|"+S(ledger,"oracleMarker"))),"Both exact decoder oracle markers.");
    return ledger;
}

static void CheckDecodeExperiment()
{
    var ledger=CheckDecodeReceipt();
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    Need(Hash(reportPath)==S(ledger,"reportSha256") && new FileInfo(reportPath).Length==I(ledger,"reportBytes"),"Retained experiment report.");
    var report=Read(reportPath);
    const string product="src/projects/dw.quantities/ExactBinaryNumber.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12Binary64DecodeCorpus.cs";
    const string driver="docs/engineering/ProbeM12Binary64Decode.cs";
    const string referenceRoot="build/artifacts/m12-rational-red-3bc848aee565";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="2d9ba912d9720a3049a2cee1782802f7be7161e31ed7661a9da7dceaa7675fdc" &&
        S(report,"sourceCommit")=="b8faeefa286ad3081f067cd2d07e2477b1f17cba","Measured source reference.");
    var reference=Read(referencePath);
    Need(JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") &&
        S(report,"experimentBaselineCommit")=="4de3381c91c393be74d2b7bea0f2d8ccf0ef2ac1" &&
        I(report,"oracleFinitePerBuild")==I(ledger,"oracleFinitePerBuild") &&
        I(report,"oracleRefusedPerBuild")==I(ledger,"oracleRefusedPerBuild") &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256"),"Experiment scope and identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==31,"Measured input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input identity "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal)==candidateSource,"Only candidate binary64 decoding delta.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string oracleMode="if (args is [\"--self-test-binary64-decode-corpus\"]){M12Binary64DecodeCorpus.Check();return;}\n";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Original benchmark mode anchor.");
    var expectedProgram=originalProgram.Replace(startup,oracleMode+startup,StringComparison.Ordinal);
    const string patchStart="experimentProgram=PatchProgram(experimentProgram,\"\"\"\n";
    const string patchSeparator="\n\"\"\",\"\"\"\n";
    const string patchEnd="\n\"\"\");";
    var patches=experimentDriver.Split(patchStart,StringSplitOptions.None);
    Need(patches.Length==7,"Six identical benchmark workload edits.");
    foreach(var patch in patches.Skip(1))
    {
        int separator=patch.IndexOf(patchSeparator,StringComparison.Ordinal);
        Need(separator>=0,"Benchmark patch separator.");
        int end=patch.IndexOf(patchEnd,separator+patchSeparator.Length,StringComparison.Ordinal);
        Need(end>=0,"Benchmark patch terminator.");
        string before=patch[..separator];
        string after=patch[(separator+patchSeparator.Length)..end];
        Need(expectedProgram.Split(before,StringSplitOptions.None).Length==2,"Pinned benchmark patch anchor.");
        expectedProgram=expectedProgram.Replace(before,after,StringComparison.Ordinal);
    }
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram,"Only declared benchmark delta "+variant);
        Need(Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12Binary64DecodeCorpus.cs"))==S(report,"fixtureSha256"),"Experiment fixture "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measured binary roster.");
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),"Measured binary "+variant+"/"+name);
    }
    var protocol=Read("docs/engineering/m12-rational-hot-paths-protocol-rs478.json");
    Need(Hash("docs/engineering/m12-rational-hot-paths-protocol-rs478.json")==S(reference,"protocolSha256"),"Protocol identity.");
    var plan=Arr(protocol,"workloads").Select(x=>(Name:S(x,"id"),Operations:I(x,"operationsPerBatch")))
        .Append((Name:"binary64-decode-small-ordinary",Operations:2000))
        .Append((Name:"binary64-decode-subnormal-ordinary",Operations:256))
        .Append((Name:"binary64-decode-integer-ordinary",Operations:256))
        .Append((Name:"binary64-decode-dyadic-long",Operations:256)).ToArray();
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Pinned twelve-workload plan.");
    CheckPairs(report,ledger,plan,decodeExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="binary64-decode-dyadic-long"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,decodeExperiment:true),"altered-paired-allocations","MATH-RS487");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=false;
    Reject(()=>CheckPairs(flipped,ledger,plan,decodeExperiment:true),"altered-eligibility","MATH-RS487");
    Console.WriteLine("MATH-RS487-RETAINED-DECODE|workloads=12|pairs=3|samples=504|inputIdentities=31|binaryIdentities=6|oracleFinitePerBuild=24564|oracleRefusedPerBuild=6|negativeControls=2|material=true|targetSafe=true|smallSafe=true|subnormalSafe=true|integerSafe=true|eligible=true|productionChanged=false|publication=false|PASS");
}

static void CheckQuantileSelectionExperiment()
{
    var ledger=Read("docs/engineering/m12-quantile-selection-evidence-rs502.json");
    Need(S(ledger,"sourceResultCommit")=="cac32a7a390a425c0a21af1567f31b6c044ac307" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS502/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs502-quantile-selection-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-quantile-selection-21bb62f5e999" &&
        S(ledger,"reportSha256")=="7d48c0add2c86448369440ae9566a1598294945f46df516aa51c6a99beacffb1" &&
        I(ledger,"reportBytes")==109082 && I(ledger,"pairs")==3 && I(ledger,"samples")==378 &&
        I(ledger,"oracleCasesPerBuild")==1540 && Arr(ledger,"comparisons").Length==9 &&
        B(ledger,"material") && B(ledger,"targetSafe") && !B(ledger,"ordinarySafe") && !B(ledger,"eligible") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned quantile selection receipt.");
    CheckReceipt(ledger,"RS502","MATH-RS502-",1,0,0);
    const string oracle="MATH-RS502-QUANTILE-CORPUS|cases=1540|refusals=10|sha256=9606f7b61e6ced853a3339286a778c9d7c6689323044d794c50ebbee3acdb2c6|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS502-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12QuantileSelectionCorpus.cs";
    const string driver="docs/engineering/ProbeM12KernelExperiment.cs";
    const string protocolPath="docs/engineering/m12-quantile-protocol-rs495.json";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="9ef84031c5aa2696888c27563ea0d8d490179b2a","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==1540 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal)==candidateSource,"Only isolated finite quantile method delta.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string oracleMode="if (args is [\"--self-test-quantile-selection-corpus\"]){M12QuantileSelectionCorpus.Check();return;}\n";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark mode anchor.");
    var expectedProgram=originalProgram.Replace(startup,oracleMode+startup,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12QuantileSelectionCorpus.cs"))==S(report,"fixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.statistics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.statistics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("quantile-finite-small-type7",128),("quantile-finite-small-rank",128),
        ("quantile-finite-sorted",16),("quantile-finite-reverse",16),("quantile-finite-shuffled",2),("quantile-finite-repeated",2),
        ("quantile-finite-multiple",4),("quantile-exact-small",16),("quantile-exact-long",2)];
    var protocol=Read(protocolPath);
    Need(Arr(protocol,"workloads").Select(x=>(S(x,"id"),I(x,"operationsPerBatch"))).SequenceEqual(plan),"Pinned nine-workload protocol.");
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,quantileSelectionExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="quantile-finite-shuffled"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,quantileSelectionExperiment:true),"altered-paired-ticks","MATH-RS503");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan,quantileSelectionExperiment:true),"altered-eligibility","MATH-RS503");
    Console.WriteLine("MATH-RS503-RETAINED-QUANTILE-SELECTION|workloads=9|pairs=3|samples=378|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=1540|negativeControls=2|material=true|targetSafe=true|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckGroupedQuantileExperiment()
{
    var ledger=Read("docs/engineering/m12-grouped-quantile-evidence-rs504.json");
    Need(S(ledger,"sourceResultCommit")=="ea98ca4161bca01a4fb9edc154b156007e9fb21c" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS504/attempt-002.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs504-grouped-quantile-paired" && I(ledger,"attempt")==2 && !B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-grouped-quantiles-c9ff1b466f3e" &&
        S(ledger,"reportSha256")=="404598a8871ceea800e6aad3b18715ca90eca24749d25d30f782b94e573081fc" &&
        I(ledger,"reportBytes")==75480 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCases")==1540 && I(ledger,"groupCases")==77 && I(ledger,"groupRefusals")==6 &&
        Arr(ledger,"comparisons").Length==6 && B(ledger,"material") && B(ledger,"targetSafe") &&
        B(ledger,"ordinarySafe") && B(ledger,"eligible") && B(ledger,"sameBinary") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned grouped receipt.");
    CheckReceipt(ledger,"RS504","MATH-RS504-",2,0,1);
    var receipt=Read(S(ledger,"reportPath"));
    var prior=receipt["priorInvocationFailures"]!;
    Need(B(receipt,"correctionMode") && I(receipt,"correctionSourceAttempt")==1 && I(prior,"count")==1 &&
        I(prior,"mutationBoundaryFailureCount")==0 && I(prior,"internalErrorCount")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0,"Preserved correction lineage.");
    var failure=Arr(prior,"failures").Single();
    Need(I(failure,"attempt")==1 && S(failure,"failureClassification")=="attempt-failed" &&
        S(failure,"failureStage")=="validation math-rs504-grouped-quantile-paired" &&
        S(failure,"evidencePublicationReference")=="refs/heads/workflow/evidence/rs504/run-next-20261129T235427Z-92ca7c36fb08b5a4",
        "Exact failure receipt.");
    const string oracle="MATH-RS504-GROUPED-CORPUS|cases=1540|refusals=10|groups=77|groupRefusals=6|sha256=9606f7b61e6ced853a3339286a778c9d7c6689323044d794c50ebbee3acdb2c6|PASS";
    Need(S(ledger,"oracleMarker")==oracle && Arr(ledger,"markers").Any(x=>x.GetValue<string>()==oracle),"Corpus receipt.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12GroupedQuantileCorpus.cs";
    const string driver="docs/engineering/ProbeM12GroupedQuantiles.cs";
    const string protocol="docs/planning/decisions/m12-grouped-quantile-experiment-rs504.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string selectionRoot="build/artifacts/m12-quantile-selection-21bb62f5e999";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    var selectionPath=Under(selectionRoot,"comparison-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        Hash(selectionPath)==S(report,"selectionReferenceSha256") &&
        S(report,"selectionReferenceSha256")=="7d48c0add2c86448369440ae9566a1598294945f46df516aa51c6a99beacffb1" &&
        S(report,"sourceCommit")=="f4d71e37a0fda66c3e0da503678fe4cdda6aa3d0","Reference report identities.");
    var reference=Read(referencePath);
    var selection=Read(selectionPath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        !B(selection,"eligible") && JsonNode.DeepEquals(reference["inputHashes"],selection["inputHashes"]) &&
        JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report,"sdk")=="11.0.100" && S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"sameBinary") && B(report,"lockedRestore") && B(report,"auditEnabled") &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") &&
        Hash(protocol)==S(report,"protocolSha256") &&
        I(report,"oracleCases")==1540 && I(report,"groupCases")==77 && S(report,"oracle")==oracle,
        "Shared build scope and corpus.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Pinned input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Reference input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,path))==expected,"Unchanged isolated input "+path);
    }
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var driverText=Normalize(File.ReadAllText(driver));
    const string modeStart="const string mode= \"\"\"\n";
    var modeParts=driverText.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    Need(Normalize(File.ReadAllText(Under(root,tool+"/Program.cs")))==expectedProgram &&
        Hash(Under(root,tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
        Hash(Under(root,tool+"/M12GroupedQuantileCorpus.cs"))==S(report,"fixtureSha256") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Only declared isolated benchmark additions.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    var binaries=report["binaryHashes"]!.AsObject();
    Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Shared binary roster.");
    foreach(var (name,digest) in binaries)
        Need(Hash(Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
            Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
            "Shared producer/consumer binary "+name);
    (string Name,int Operations)[] plan=[("grouped-small-single",128),("grouped-small-eight",64),
        ("grouped-medium-four",16),("grouped-sorted-eight",4),("grouped-shuffled-eight",1),("grouped-repeated-sixteen",1)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,groupedQuantileExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="grouped-shuffled-eight"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,groupedQuantileExperiment:true),"altered-paired-allocation","MATH-RS505");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=false;
    Reject(()=>CheckPairs(flipped,ledger,plan,groupedQuantileExperiment:true),"altered-eligibility","MATH-RS505");
    Console.WriteLine("MATH-RS505-RETAINED-GROUPED-QUANTILES|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=1540|groups=77|groupRefusals=6|negativeControls=2|sameBinary=true|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckExactQuantileSelectionExperiment()
{
    var ledger=Read("docs/engineering/m12-exact-quantile-selection-evidence-rs506.json");
    Need(S(ledger,"sourceResultCommit")=="629afd31b887acc23bc4110c53c1074ed0e1133d" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS506/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs506-exact-quantile-selection-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-exact-quantile-selection-cf6625a509cf" &&
        S(ledger,"reportSha256")=="91da02a87d7309eb72f3437d342ccabfd8bdc2b2d9030d4f2567d7f69562de46" &&
        I(ledger,"reportBytes")==75697 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCasesPerBuild")==672 && I(ledger,"oracleControlsPerBuild")==11 && Arr(ledger,"comparisons").Length==6 &&
        B(ledger,"material") && B(ledger,"targetSafe") && B(ledger,"ordinarySafe") && B(ledger,"eligible") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned quantile selection receipt.");
    CheckReceipt(ledger,"RS506","MATH-RS506-",1,0,0);
    const string oracle="MATH-RS506-EXACT-CORPUS|cases=672|controls=11|sha256=1af9a60fda4a99a77bf079ed265ce9a66d2a178784a85d5f0e132305a9878a56|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS506-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12ExactQuantileCorpus.cs";
    const string driver="docs/engineering/ProbeM12ExactQuantileSelection.cs";
    const string protocolPath="docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="24c3b9783aab2d845c1bca3dfff75a85d626e43c","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        JsonNode.DeepEquals(reference["inputHashes"],report["inputHashes"]) &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==672 && I(report,"oracleControlsPerBuild")==11 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs"),"Input roster.");
    foreach(var (path,digest) in inputs)
    {
        string expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==expected,"Original input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    var oldMethod=MethodText(experimentDriver,"originalMethod");
    var newMethod=MethodText(experimentDriver,"candidateMethod");
    Need(baseSource.Split(oldMethod,StringSplitOptions.None).Length==2 &&
        baseSource.Replace(oldMethod,newMethod,StringComparison.Ordinal)==candidateSource,"Only isolated exact rational quantile method delta.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string modeStart="const string corpusMode= \"\"\"\n";
    var modeParts=experimentDriver.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12ExactQuantileCorpus.cs"))==S(report,"fixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.statistics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.statistics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("exact-small-type7",32),("exact-small-rank",32),("exact-shuffled-rank",2),("exact-shuffled-type7",2),("exact-repeated-type7",2),("exact-long-bits-rank",1)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,exactQuantileExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="exact-long-bits-rank"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,exactQuantileExperiment:true),"altered-paired-ticks","MATH-RS507");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=false;
    Reject(()=>CheckPairs(flipped,ledger,plan,exactQuantileExperiment:true),"altered-eligibility","MATH-RS507");
    Console.WriteLine("MATH-RS507-RETAINED-EXACT-QUANTILE-SELECTION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=672|oracleControlsPerBuild=11|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIntegratedExactQuantiles()
{
    var ledger=Read("docs/engineering/m12-integrated-exact-quantile-evidence-rs508.json");
    Need(S(ledger,"sourceResultCommit")=="9a2c9089bfd283a300b08e8227dfe1768e55fed5" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS508/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs508-integrated-exact-quantiles" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4" &&
        S(ledger,"reportSha256")=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        I(ledger,"reportBytes")==10342 && I(ledger,"historicalInputs")==44 && I(ledger,"historicalTestInputs")==19 &&
        I(ledger,"newTestFiles")==1 && I(ledger,"focusedPassed")==12 && I(ledger,"oracleCases")==672 && I(ledger,"oracleControls")==11 &&
        S(ledger,"sourceSha256")=="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e" &&
        S(ledger,"sourceSha256")==S(ledger,"candidateSourceSha256") &&
        S(ledger,"statisticsSha256")=="d868ce2128415801d25269bf2d0948e112902f0abfa19a5d248e66cb17b2437c" &&
        S(ledger,"trxSha256")=="1ead50207b52c770f01257517157dfb5ab28ad6ede9400cdfe33caf4de8ec141" &&
        !B(ledger,"publication"),"Pinned integration receipt.");
    CheckReceipt(ledger,"RS508","MATH-RS508-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0,"First-pass integration lineage.");
    const string product="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string program=tool+"/Program.cs";
    const string fixture="docs/engineering/fixtures/M12ExactQuantileCorpus.cs";
    const string testRoot="tests/projects/dw.tools.math.statistics.tests";
    const string testPath=testRoot+"/M12ExactQuantileSelectionIntegrationTests.cs";
    const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string experimentRoot="build/artifacts/m12-exact-quantile-selection-cf6625a509cf";
    const string oracle="MATH-RS506-EXACT-CORPUS|cases=672|controls=11|sha256=1af9a60fda4a99a77bf079ed265ce9a66d2a178784a85d5f0e132305a9878a56|PASS";
    var root=S(ledger,"workspace");
    var integrationPath=Under(root,"integration-report.json");
    var bytes=File.ReadAllBytes(integrationPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained integration report identity.");
    var integration=Read(integrationPath);
    var experimentPath=Under(experimentRoot,"comparison-report.json");
    Need(Hash(experimentPath)=="91da02a87d7309eb72f3437d342ccabfd8bdc2b2d9030d4f2567d7f69562de46" &&
        Hash(experimentPath)==S(integration,"experimentReportSha256"),"Verified comparison report.");
    var experiment=Read(experimentPath);
    var historicalPath=Under(originalRoot,"measurement-report.json");
    Need(Hash(historicalPath)=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        Hash(historicalPath)==S(experiment,"sourceReferenceSha256"),"Historical graph report.");
    Need(S(integration,"sourceCommit")=="8a5eadb55a0786bfa65b4ac8256fa9896b0f4adb" &&
        S(integration,"sdk")=="11.0.100" && S(integration,"tfm")=="net11.0" && S(integration,"configuration")=="Release" &&
        B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication") &&
        B(experiment,"eligible") && !B(experiment,"productionChanged") && !B(experiment,"publication") &&
        S(integration,"currentSourceSha256")==S(ledger,"sourceSha256") &&
        S(integration,"candidateSourceSha256")==S(experiment,"candidateSourceSha256") &&
        S(integration,"currentSourceSha256")==S(integration,"candidateSourceSha256") &&
        S(integration,"experimentProgramSha256")==S(experiment,"experimentProgramSha256") &&
        S(integration,"fixtureSha256")==S(experiment,"fixtureSha256") &&
        Hash(fixture)==S(integration,"fixtureSha256") &&
        Hash("docs/engineering/ProbeM12ExactQuantileSelection.cs")==S(experiment,"driverSha256") &&
        Hash("docs/planning/decisions/m12-exact-quantile-selection-experiment-rs506.md")==S(experiment,"protocolSha256") &&
        I(integration,"focusedTests")==12 && I(integration,"oracleCases")==672 && I(integration,"oracleControls")==11 &&
        S(integration,"oracle")==oracle && S(experiment["oracles"]!,"baseline")==oracle && S(experiment["oracles"]!,"candidate")==oracle &&
        S(integration,"legacyOracle").Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),
        "Integrated scope and qualified oracle identity.");
    var historical=Read(historicalPath)["inputHashes"]!.AsObject();
    Need(JsonNode.DeepEquals(historical,experiment["inputHashes"]) && historical.Count==44 &&
        historical.ContainsKey(product) && historical.ContainsKey(program),"Exact historical source roster.");
    var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
    Need(Hash(snapshotPath)=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e","Historical test snapshot.");
    var tests=Read(snapshotPath)["inputs"]!.AsObject().Where(x=>x.Key.StartsWith(testRoot+"/",StringComparison.Ordinal))
        .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
    Need(tests.Count==19 && !tests.ContainsKey(testPath),"Pinned test roster.");
    var current=integration["currentInputHashes"]!.AsObject();
    void CheckRoster(JsonObject candidate)
    {
        Need(candidate.Count==64 && candidate.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal)
            .SetEquals(historical.Select(x=>x.Key).Concat(tests.Keys).Append(testPath)),"Current 64-input roster.");
        foreach(var (path,digest) in historical)
            Need(S(candidate,path)==(path==product?S(ledger,"sourceSha256"):digest!.GetValue<string>()),"Exact admitted source delta "+path);
        foreach(var (path,digest) in tests)
            Need(S(candidate,path)==digest,"Unchanged historical test input "+path);
    }
    CheckRoster(current);
    foreach(var (path,digest) in historical)
        Need(Hash(Under(originalRoot,path))==digest!.GetValue<string>(),"Retained original input "+path);
    foreach(var (path,digest) in tests)
        Need(Hash(Under(snapshotRoot,path))==digest,"Retained historical test input "+path);
    foreach(var (path,digest) in current)
    {
        var expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected,"Current repository input "+path);
        Need(Hash(Under(root,path))==(path==program?S(integration,"experimentProgramSha256"):expected),"Integrated isolated input "+path);
    }
    Need(Hash(Under(experimentRoot,"baseline/"+product))==S(experiment,"baselineSourceSha256") &&
        Hash(Under(experimentRoot,"candidate/"+product))==S(ledger,"candidateSourceSha256") &&
        S(experiment,"baselineSourceSha256")==S(historical,product) &&
        S(experiment,"baselineSourceSha256")!=S(ledger,"sourceSha256"),"Exact qualified method source lineage.");
    foreach(var workspace in new[]{".",root})
    {
        var roster=Directory.EnumerateFiles(Under(workspace,testRoot),"*",SearchOption.AllDirectories)
            .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
            .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
        Need(roster.SetEquals(tests.Keys.Append(testPath)),"Complete test file roster "+workspace);
    }
    Need(Hash(Under(root,tool+"/M12ExactQuantileCorpus.cs"))==S(integration,"fixtureSha256") &&
        Hash(Under(experimentRoot,"candidate/"+program))==S(integration,"experimentProgramSha256") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated benchmark inputs.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    string Built(string workspace,string name,string file)=>Under(workspace,"build/artifacts/bin/"+name+"/Release/net11.0/"+file+".dll");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        var binary=experiment["binaryHashes"]![variant]!.AsObject();
        Need(binary.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Retained variant assembly roster.");
        foreach(var name in assemblies)
            Need(Hash(Built(Under(experimentRoot,variant),name,name))==S(binary,name) &&
                Hash(Built(Under(experimentRoot,variant),"dw.tools.math.benchmarks",name))==S(binary,name),"Retained variant assembly "+variant+"/"+name);
    }
    var fresh=integration["binaryHashes"]!.AsObject();
    Need(fresh.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies.Append("dw.tools.math.statistics.tests")) &&
        S(fresh,"dw.tools.math.statistics")==S(ledger,"statisticsSha256"),"Fresh assembly identity roster.");
    foreach(var name in assemblies.Append("dw.tools.math.statistics.tests"))
        Need(Hash(Built(root,name,name))==S(fresh,name),"Fresh producer "+name);
    foreach(var name in assemblies)
        Need(Hash(Built(root,"dw.tools.math.benchmarks",name))==S(fresh,name),"Fresh benchmark consumer "+name);
    foreach(var name in new[]{"dw.quantities","dw.tools.math.statistics"})
        Need(Hash(Built(root,"dw.tools.math.statistics.tests",name))==S(fresh,name),"Fresh test consumer "+name);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(ledger,"trxSha256") && S(integration,"trxSha256")==S(ledger,"trxSha256"),"TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
    var expectedMethods=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M11LargerSampleQuantilesTests"]=["FiniteLargeSampleAndLegacyBoundaryUseTheSameConventions","ExactSeparateCeilingAndRationalInterpolationRemainExact",
            "InvalidBudgetsDoNotEnumerateAndExcessConsumesOnlyOneExtra","TiesEndpointsAndExtremeRefusalsPreserveHistoricalSemantics"],
        ["M11LargerSampleQuantilesVerificationTests"]=["RepeatedNonuniformSampleAgreesWithHandDerivedQuartiles","ExactNonDyadicProbabilitiesRetainRationalResults",
            "ExactInterpolationRefusesOversizedDeltaButEndpointsAndRankRemainUsable","EnumerationDisposesAfterSuccessAndBudgetRefusal"],
        ["M12ExactQuantileSelectionIntegrationTests"]=["ThresholdAndAdjacentRanksMatchExactClosedForm","WideOperandsAndRepeatedRanksRemainCanonical",
            "LargeSelectionKeepsEndpointAndIntermediateRefusalSemantics","SelectionConsumesAndDisposesOnlyTheDeclaredSample"]
    };
    Need((int?)counters.Attribute("total")==12 && (int?)counters.Attribute("executed")==12 &&
        (int?)counters.Attribute("passed")==12 && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==12 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!))
            .ToHashSet(StringComparer.Ordinal).SetEquals(expectedMethods.SelectMany(x=>x.Value.Select(name=>x.Key+"."+name))),
        "Independent exact twelve-test roster.");
    var altered=current.DeepClone().AsObject();
    altered[product]=S(experiment,"baselineSourceSha256");
    Reject(()=>CheckRoster(altered),"altered-source-delta","MATH-RS509");
    var changed=bytes.ToArray();
    changed[0]^=1;
    Reject(()=>Need(Digest(changed)==S(ledger,"reportSha256"),"Altered integration report digest."),"altered-report-digest","MATH-RS509");
    Console.WriteLine("MATH-RS509-RETAINED-EXACT-QUANTILE-INTEGRATION|historicalInputs=44|historicalTestInputs=19|currentInputs=64|exactSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=12|oracleCases=672|oracleControls=11|negativeControls=2|rebuild=false|productionChanged=false|publication=false|PASS");
}

static void CheckGenericMathKernelExperiment()
{
    var ledger=Read("docs/engineering/m12-generic-math-kernel-evidence-rs510.json");
    Need(S(ledger,"sourceResultCommit")=="85d7f52e3f67e3f5a8dbe4da80558b0b6fe95d06" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS510/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs510-generic-math-kernel-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-generic-math-kernel-443ad96435e6" &&
        S(ledger,"reportSha256")=="a4503f46d020f0669d4b796edb39d428290b782832806b86b4db7d21db25a043" &&
        I(ledger,"reportBytes")==76704 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCasesPerBuild")==168 && I(ledger,"oracleRefusalsPerBuild")==39 && Arr(ledger,"comparisons").Length==6 &&
        !B(ledger,"material") && B(ledger,"targetSafe") && B(ledger,"ordinarySafe") && !B(ledger,"eligible") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned Generic Math experiment receipt.");
    CheckReceipt(ledger,"RS510","MATH-RS510-",1,0,0);
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS510-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string driver="docs/engineering/ProbeM12GenericMathKernel.cs";
    const string protocolPath="docs/planning/decisions/m12-generic-math-kernel-experiment-rs510.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="d6c839ae5e3758bf43e61ab2c67ed0f75d9b5e2c","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==168 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var integratedPath=Under(integratedRoot,"integration-report.json");
    Need(Hash(integratedPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(integratedPath)==S(report,"integrationReferenceSha256") &&
        S(report,"admittedExactSourceSha256")==exactSourceSha,"Verified integration reference.");
    var integrated=Read(integratedPath);
    Need(S(integrated,"currentSourceSha256")==exactSourceSha && S(integrated,"candidateSourceSha256")==exactSourceSha &&
        Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Admitted exact source delta.");
    var historical=reference["inputHashes"]!.AsObject();
    var admitted=integrated["currentInputHashes"]!.AsObject();
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && historical.Count==44 && admitted.Count==64 &&
        inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs") &&
        S(historical,exactProduct)!=exactSourceSha,"Reconciled graph roster.");
    foreach(var (path,digest) in historical)
    {
        string previous=digest!.GetValue<string>();
        string expected=path==exactProduct?exactSourceSha:previous;
        Need(S(inputs,path)==expected && S(admitted,path)==expected &&
            Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==previous,"Exact current and historical input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    static string SingleText(string text,string name)
    {
        string start="const string "+name+"=\"";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Single-line patch declaration "+name);
        int end=parts[1].IndexOf("\";",StringComparison.Ordinal);
        Need(end>=0,"Single-line patch terminator "+name);
        return parts[1][..end];
    }
    var helperAnchor=SingleText(experimentDriver,"helperAnchor");
    var patches=new (string Before,string After)[]
    {
        (MethodText(experimentDriver,"originalMatrixLoop"),MethodText(experimentDriver,"candidateMatrixLoop")),
        (SingleText(experimentDriver,"originalVectorLoop"),SingleText(experimentDriver,"candidateVectorLoop")),
        (MethodText(experimentDriver,"originalDotLoop"),SingleText(experimentDriver,"candidateDotLoop")),
        (helperAnchor,MethodText(experimentDriver,"genericHelper")+"\n"+helperAnchor)
    };
    var patched=baseSource;
    foreach(var (before,after) in patches)
    {
        Need(patched.Split(before,StringSplitOptions.None).Length==2,"Exact Generic Math source patch anchor.");
        patched=patched.Replace(before,after,StringComparison.Ordinal);
    }
    Need(patched==candidateSource,"Only declared generic helper and three ordered loop patches.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string modeStart="const string corpusMode= \"\"\"\n";
    var modeParts=experimentDriver.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12GenericMathKernelCorpus.cs"))==S(report,"fixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.numerics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.numerics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("numerical-dot-small",256),("numerical-dot-long",32),("numerical-matrix-add",16),("numerical-matrix-vector",16),("numerical-matrix-product-small",32),("numerical-matrix-product-budget",2)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,genericMathExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="numerical-matrix-product-budget"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,genericMathExperiment:true),"altered-paired-ticks","MATH-RS511");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan,genericMathExperiment:true),"altered-eligibility","MATH-RS511");
    Console.WriteLine("MATH-RS511-RETAINED-GENERIC-MATH-KERNEL|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=false|targetSafe=true|ordinarySafe=true|eligible=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckMomentsMergeExperiment()
{
    var ledger=Read("docs/engineering/m12-moments-merge-evidence-rs512.json");
    Need(S(ledger,"sourceResultCommit")=="f240aee66b215ccef98f74335f970d6f36e4b232" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS512/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs512-moments-merge-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-moments-merge-891f6548a0dd" &&
        S(ledger,"reportSha256")=="172de0f125419b147864d6c4d706bfe4454861a269176b511fdb3d8aecad5c3e" &&
        I(ledger,"reportBytes")==200693 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCases")==84 && I(ledger,"oracleOutcomes")==252 && I(ledger,"oracleControls")==8 &&
        I(ledger,"orderDifferences")==18 && I(ledger,"orderedDifferences")==29 &&
        Arr(ledger,"comparisons").Length==6 && !B(ledger,"material") && !B(ledger,"targetSafe") &&
        !B(ledger,"ordinarySafe") && !B(ledger,"eligible") && B(ledger,"sameBinary") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned moments merge receipt.");
    CheckReceipt(ledger,"RS512","MATH-RS512-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0,"First-pass merge lineage.");
    const string oracle="MATH-RS512-MERGE-CORPUS|cases=84|outcomes=252|controls=8|orderDifferences=18|orderedDifferences=29|sha256=bb3af837373e84fd0d7c7d14482cd62533181f9e065148763f5f61a1d1bfe575|PASS";
    Need(S(ledger,"oracleMarker")==oracle && Arr(ledger,"markers").Any(x=>x.GetValue<string>()==oracle),"Corpus receipt.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.statistics/StreamingMoments64.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12MomentsMergeCorpus.cs";
    const string driver="docs/engineering/ProbeM12MomentsMerge.cs";
    const string protocol="docs/planning/decisions/m12-streaming-moments-merge-experiment-rs512.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    var integratedPath=Under(integratedRoot,"integration-report.json");
    Need(Hash(referencePath)=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        Hash(integratedPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(integratedPath)==S(report,"integrationReferenceSha256") &&
        S(report,"admittedExactSourceSha256")==exactSourceSha &&
        S(report,"sourceCommit")=="88c014adac62eac7082a66a7b8c9b33dcd1b1386","Reference and admitted delta identities.");
    var reference=Read(referencePath);
    var integrated=Read(integratedPath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        S(integrated,"currentSourceSha256")==exactSourceSha && S(integrated,"candidateSourceSha256")==exactSourceSha &&
        Hash(Under(integratedRoot,exactProduct))==exactSourceSha &&
        S(report,"sdk")=="11.0.100" && S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"sameBinary") && B(report,"lockedRestore") && B(report,"auditEnabled") &&
        !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") &&
        Hash(protocol)==S(report,"protocolSha256") &&
        I(report,"oracleCases")==84 && I(report,"oracleOutcomes")==252 && I(report,"oracleControls")==8 && S(report,"oracle")==oracle,
        "Shared build scope and corpus.");
    var historical=reference["inputHashes"]!.AsObject();
    var admitted=integrated["currentInputHashes"]!.AsObject();
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && historical.Count==44 && admitted.Count==64 &&
        inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs") &&
        S(historical,exactProduct)!=exactSourceSha,"Reconciled graph roster.");
    foreach(var (path,digest) in historical)
    {
        string previous=digest!.GetValue<string>();
        string expected=path==exactProduct?exactSourceSha:previous;
        Need(S(inputs,path)==expected && S(admitted,path)==expected &&
            Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==previous,"Current/historical source "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,path))==expected,"Unchanged isolated input "+path);
    }
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    var driverText=Normalize(File.ReadAllText(driver));
    const string modeStart="const string mode= \"\"\"\n";
    var modeParts=driverText.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    Need(Normalize(File.ReadAllText(Under(root,tool+"/Program.cs")))==expectedProgram &&
        Hash(Under(root,tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
        Hash(Under(root,tool+"/M12MomentsMergeCorpus.cs"))==S(report,"fixtureSha256") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Only declared isolated benchmark additions.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    var binaries=report["binaryHashes"]!.AsObject();
    Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Shared binary roster.");
    foreach(var (name,digest) in binaries)
        Need(Hash(Under(root,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
            Hash(Under(root,"build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
            "Shared producer/consumer binary "+name);
    (string Name,int Operations)[] plan=[("merge-small-four",128),("merge-pattern-four",16),("merge-long-eight",2),("merge-shifted-four",16),("merge-shifted-reverse-four",16),("merge-uneven-four",32)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    var raw=Arr(report,"rawCorpus").Select(x=>x.GetValue<string>()).ToArray();
    var corpus=Arr(report,"corpusRows");
    const string casePrefix="MATH-RS512-MERGE-CASE|";
    Need(raw.Length==84 && corpus.Length==84 &&
        raw.All(x=>x.StartsWith(casePrefix,StringComparison.Ordinal)) &&
        Digest(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",raw)))=="bb3af837373e84fd0d7c7d14482cd62533181f9e065148763f5f61a1d1bfe575" &&
        raw.Select(x=>JsonNode.Parse(x[casePrefix.Length..])).Zip(corpus).All(x=>JsonNode.DeepEquals(x.First,x.Second)),
        "Raw corpus projection and digest.");
    CheckCorpus(corpus);
    void CheckCorpus(JsonNode[] rows)
    {
        Need(rows.Length==84,"Merge corpus case count.");
        static (long? Mean,long? Population,long? Sample) Bits(JsonNode outcome)
        {
            static long? Bit(JsonNode? value)=>value is null?null:BitConverter.DoubleToInt64Bits(value.GetValue<double>());
            return (Bit(outcome["Mean"]),Bit(outcome["PopulationVariance"]),Bit(outcome["SampleVariance"]));
        }
        static void Close(JsonNode? actual,double? expected,double absolute,double relative,string label)
        {
            if(expected is null){Need(actual is null,label);return;}
            Need(actual is not null,label);
            double value=actual!.GetValue<double>();
            Need(double.IsFinite(value) && global::System.Math.Abs(value-expected.Value)<=absolute+relative*global::System.Math.Abs(expected.Value),label);
        }
        int index=0,orderDifferences=0,orderedDifferences=0;
        foreach(int size in new[]{1,2,7,32,257,4096,65536})
        for(int pattern=0;pattern<4;pattern++)
        {
            long sum=0,squares=0;
            for(int i=0;i<size;i++)
            {
                long offset=pattern==3?3:((long)i*37)%19-9;
                sum+=offset;squares+=offset*offset;
            }
            double origin=pattern is 1 or 2?1099511627776d:0d;
            double scale=pattern is 1 or 2?1d/1024d:1d;
            long n=size,numerator=checked(n*squares-sum*sum);
            double mean=origin+(double)sum/n*scale;
            double population=(double)numerator/(n*n)*scale*scale;
            double? sample=size==1?null:(double)numerator/(n*(n-1))*scale*scale;
            foreach(int partitions in new[]{1,4,8})
            {
                var row=rows[index++];
                Need(I(row,"size")==size && I(row,"pattern")==pattern && I(row,"partitions")==partitions &&
                    L(row,"sum")==sum && L(row,"squares")==squares &&
                    row["origin"]!.GetValue<double>()==origin && row["scale"]!.GetValue<double>()==scale,
                    "Independent integer sufficient-statistics roster.");
                foreach(var name in new[]{"ordered","forward","reverse"})
                {
                    var outcome=row[name]!;
                    Need(I(outcome,"Count")==size && I(outcome,"Precision")==0 &&
                        outcome["PopulationVariance"]!.GetValue<double>()>=0d &&
                        (outcome["SampleVariance"] is null || outcome["SampleVariance"]!.GetValue<double>()>=0d),"Result shape and nonnegative variance.");
                    Close(outcome["Mean"],mean,origin==0d?1e-10d:0.00025d,0d,"Independent mean reference.");
                    Close(outcome["PopulationVariance"],population,1e-15d,1e-11d,"Independent population variance.");
                    Close(outcome["SampleVariance"],sample,1e-15d,1e-11d,"Independent sample variance.");
                }
                var ordered=Bits(row["ordered"]!);var forward=Bits(row["forward"]!);var reverse=Bits(row["reverse"]!);
                if(forward!=reverse)orderDifferences++;
                if(ordered!=forward)orderedDifferences++;
                if(partitions==1)Need(ordered==forward && forward==reverse,"Single-partition bit identity.");
            }
        }
        Need(index==84 && orderDifferences==I(ledger,"orderDifferences") &&
            orderedDifferences==I(ledger,"orderedDifferences"),"Independent order sensitivity.");
    }
    CheckPairs(report,ledger,plan,momentsMergeExperiment:true);
    var alteredCorpus=corpus.Select(x=>x.DeepClone()).ToArray();
    alteredCorpus[0]["forward"]!["Mean"]=123456d;
    Reject(()=>CheckCorpus(alteredCorpus),"altered-merge-mean","MATH-RS513");
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="merge-long-eight"))
        sample["AllocatedBytes"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,momentsMergeExperiment:true),"altered-paired-allocation","MATH-RS513");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan,momentsMergeExperiment:true),"altered-eligibility","MATH-RS513");
    Console.WriteLine("MATH-RS513-RETAINED-MOMENTS-MERGE|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=5|oracleCases=84|oracleOutcomes=252|oracleControls=8|orderDifferences=18|orderedDifferences=29|admittedExactSourceDelta=1|negativeControls=3|sameBinary=true|material=false|targetSafe=false|ordinarySafe=false|eligible=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckContiguousAccessExperiment()
{
    var ledger=Read("docs/engineering/m12-contiguous-access-evidence-rs514.json");
    Need(S(ledger,"sourceResultCommit")=="9c1207dd57b8b933f1311ac43f777181f42adf87" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS514/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs514-contiguous-access-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-contiguous-access-741ddc8e2446" &&
        S(ledger,"reportSha256")=="f65744e65152dbc3698f7c555e59e58be3784fc1aca735dc9988be90c6507f88" &&
        I(ledger,"reportBytes")==76691 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCasesPerBuild")==168 && I(ledger,"oracleRefusalsPerBuild")==39 && Arr(ledger,"comparisons").Length==6 &&
        B(ledger,"material") && B(ledger,"targetSafe") && B(ledger,"ordinarySafe") && B(ledger,"eligible") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned contiguous access experiment receipt.");
    CheckReceipt(ledger,"RS514","MATH-RS514-",1,0,0);
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS514-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string driver="docs/engineering/ProbeM12ContiguousNumericalAccess.cs";
    const string protocolPath="docs/planning/decisions/m12-contiguous-numerical-access-experiment-rs514.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="8f34e3dbff2eba71a9f98a15db8fdcc562db2888","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==168 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var integratedPath=Under(integratedRoot,"integration-report.json");
    Need(Hash(integratedPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(integratedPath)==S(report,"integrationReferenceSha256") &&
        S(report,"admittedExactSourceSha256")==exactSourceSha,"Verified integration reference.");
    var integrated=Read(integratedPath);
    Need(S(integrated,"currentSourceSha256")==exactSourceSha && S(integrated,"candidateSourceSha256")==exactSourceSha &&
        Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Admitted exact source delta.");
    var historical=reference["inputHashes"]!.AsObject();
    var admitted=integrated["currentInputHashes"]!.AsObject();
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && historical.Count==44 && admitted.Count==64 &&
        inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs") &&
        S(historical,exactProduct)!=exactSourceSha,"Reconciled graph roster.");
    foreach(var (path,digest) in historical)
    {
        string previous=digest!.GetValue<string>();
        string expected=path==exactProduct?exactSourceSha:previous;
        Need(S(inputs,path)==expected && S(admitted,path)==expected &&
            Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==previous,"Exact current and historical input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    var patches=new (string Before,string After)[]
    {
        (MethodText(experimentDriver,"originalMatrixLoop"),MethodText(experimentDriver,"candidateMatrixLoop")),
        (MethodText(experimentDriver,"originalVectorLoop"),MethodText(experimentDriver,"candidateVectorLoop")),
        (MethodText(experimentDriver,"originalDotLoop"),MethodText(experimentDriver,"candidateDotLoop")),
        (MethodText(experimentDriver,"originalVectorAnchor"),MethodText(experimentDriver,"candidateVectorAnchor"))
    };
    var patched=baseSource;
    foreach(var (before,after) in patches)
    {
        Need(patched.Split(before,StringSplitOptions.None).Length==2,"Exact contiguous access source patch anchor.");
        patched=patched.Replace(before,after,StringComparison.Ordinal);
    }
    Need(patched==candidateSource,"Only declared span accessor and three ordered loop patches.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string modeStart="const string corpusMode= \"\"\"\n";
    var modeParts=experimentDriver.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12GenericMathKernelCorpus.cs"))==S(report,"fixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.numerics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.numerics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("numerical-dot-small",256),("numerical-dot-long",32),("numerical-matrix-add",16),("numerical-matrix-vector",16),("numerical-matrix-product-small",32),("numerical-matrix-product-budget",2)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,contiguousAccessExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="numerical-matrix-product-budget"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,contiguousAccessExperiment:true),"altered-paired-ticks","MATH-RS515");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=false;
    Reject(()=>CheckPairs(flipped,ledger,plan,contiguousAccessExperiment:true),"altered-eligibility","MATH-RS515");
    Console.WriteLine("MATH-RS515-RETAINED-CONTIGUOUS-ACCESS|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|admittedExactSourceDelta=1|negativeControls=2|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIntegratedContiguousAccess()
{
    var ledger=Read("docs/engineering/m12-integrated-contiguous-access-evidence-rs516.json");
    Need(S(ledger,"sourceResultCommit")=="c77eb257224a3afab633f01668e1fc8862c5fb6a" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS516/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs516-integrated-contiguous-access" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-contiguous-access-integration-ae13b5d81062" &&
        S(ledger,"reportSha256")=="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36" &&
        I(ledger,"reportBytes")==9300 && I(ledger,"historicalInputs")==44 && I(ledger,"admittedExactSourceDelta")==1 && I(ledger,"historicalTestInputs")==10 &&
        I(ledger,"newTestFiles")==1 && I(ledger,"focusedPassed")==21 && I(ledger,"oracleCases")==168 && I(ledger,"oracleRefusals")==39 &&
        S(ledger,"sourceSha256")=="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3" &&
        S(ledger,"sourceSha256")==S(ledger,"candidateSourceSha256") &&
        S(ledger,"numericsSha256")=="72add23f7553f9890fe349bbcb904456c4f9e9549607c0609e1791764670d3e0" &&
        S(ledger,"trxSha256")=="20d31c540c9723b548c0da5bcdab3f34cc70ced962f1cfda54eae8a57e01f653" &&
        !B(ledger,"publication"),"Pinned integration receipt.");
    CheckReceipt(ledger,"RS516","MATH-RS516-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0,"First-pass integration lineage.");
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string program=tool+"/Program.cs";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string testRoot="tests/projects/dw.tools.math.numerics.tests";
    const string testPath=testRoot+"/M12ContiguousNumericalAccessIntegrationTests.cs";
    const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string experimentRoot="build/artifacts/m12-contiguous-access-741ddc8e2446";
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    var root=S(ledger,"workspace");
    var integrationPath=Under(root,"integration-report.json");
    var bytes=File.ReadAllBytes(integrationPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained integration report identity.");
    var integration=Read(integrationPath);
    var experimentPath=Under(experimentRoot,"comparison-report.json");
    Need(Hash(experimentPath)=="f65744e65152dbc3698f7c555e59e58be3784fc1aca735dc9988be90c6507f88" &&
        Hash(experimentPath)==S(integration,"experimentReportSha256"),"Verified comparison report.");
    var experiment=Read(experimentPath);
    var historicalPath=Under(originalRoot,"measurement-report.json");
    Need(Hash(historicalPath)=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        Hash(historicalPath)==S(experiment,"sourceReferenceSha256"),"Historical graph report.");
    Need(S(integration,"sourceCommit")=="03be85f4c3146dbefa943b7ad83c08ef88e34eef" &&
        S(integration,"sdk")=="11.0.100" && S(integration,"tfm")=="net11.0" && S(integration,"configuration")=="Release" &&
        B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication") &&
        B(experiment,"eligible") && !B(experiment,"productionChanged") && !B(experiment,"publication") &&
        S(integration,"currentSourceSha256")==S(ledger,"sourceSha256") &&
        S(integration,"candidateSourceSha256")==S(experiment,"candidateSourceSha256") &&
        S(integration,"currentSourceSha256")==S(integration,"candidateSourceSha256") &&
        S(integration,"experimentProgramSha256")==S(experiment,"experimentProgramSha256") &&
        S(integration,"fixtureSha256")==S(experiment,"fixtureSha256") &&
        Hash(fixture)==S(integration,"fixtureSha256") &&
        Hash("docs/engineering/ProbeM12ContiguousNumericalAccess.cs")==S(experiment,"driverSha256") &&
        Hash("docs/planning/decisions/m12-contiguous-numerical-access-experiment-rs514.md")==S(experiment,"protocolSha256") &&
        I(integration,"focusedTests")==21 && I(integration,"oracleCases")==168 && I(integration,"oracleRefusals")==39 &&
        S(integration,"oracle")==oracle && S(experiment["oracles"]!,"baseline")==oracle && S(experiment["oracles"]!,"candidate")==oracle &&
        S(integration,"legacyOracle").Contains("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS",StringComparison.Ordinal) &&
        S(integration,"quantileOracle").Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),
        "Integrated scope and qualified oracle identity.");
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string exactIntegrationRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var priorPath=Under(exactIntegrationRoot,"integration-report.json");
    Need(Hash(priorPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(priorPath)==S(experiment,"integrationReferenceSha256") && Hash(priorPath)==S(integration,"integrationReferenceSha256") &&
        S(experiment,"admittedExactSourceSha256")==exactSourceSha && S(integration,"admittedExactSourceSha256")==exactSourceSha &&
        Hash(Under(exactIntegrationRoot,exactProduct))==exactSourceSha,"Prior exact integration identity.");
    var prior=Read(priorPath);
    Need(S(prior,"currentSourceSha256")==exactSourceSha && S(prior,"candidateSourceSha256")==exactSourceSha &&
        B(prior,"lockedRestore") && B(prior,"auditEnabled") && !B(prior,"publication"),"Prior exact integration scope.");
    var historical=Read(historicalPath)["inputHashes"]!.AsObject();
    var measured=experiment["inputHashes"]!.AsObject();
    var admitted=prior["currentInputHashes"]!.AsObject();
    Need(historical.Count==44 && measured.Count==44 && admitted.Count==64 &&
        measured.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        historical.ContainsKey(product) && historical.ContainsKey(program) && historical.ContainsKey(exactProduct) &&
        S(historical,exactProduct)!=exactSourceSha,"Historical and admitted graph roster.");
    foreach(var (path,digest) in historical)
    {
        string expected=path==exactProduct?exactSourceSha:digest!.GetValue<string>();
        Need(S(measured,path)==expected && S(admitted,path)==expected,"Previously admitted exact delta "+path);
    }
    var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
    Need(Hash(snapshotPath)=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e","Historical test snapshot.");
    var tests=Read(snapshotPath)["inputs"]!.AsObject().Where(x=>x.Key.StartsWith(testRoot+"/",StringComparison.Ordinal))
        .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
    Need(tests.Count==10 && !tests.ContainsKey(testPath),"Pinned test roster.");
    var current=integration["currentInputHashes"]!.AsObject();
    void CheckRoster(JsonObject candidate)
    {
        Need(candidate.Count==55 && candidate.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal)
            .SetEquals(historical.Select(x=>x.Key).Concat(tests.Keys).Append(testPath)),"Current 55-input roster.");
        foreach(var (path,digest) in historical)
            Need(S(candidate,path)==(path==product?S(ledger,"sourceSha256"):path==exactProduct?exactSourceSha:digest!.GetValue<string>()),"Exact admitted source deltas "+path);
        foreach(var (path,digest) in tests)
            Need(S(candidate,path)==digest,"Unchanged historical test input "+path);
    }
    CheckRoster(current);
    foreach(var (path,digest) in historical)
        Need(Hash(Under(originalRoot,path))==digest!.GetValue<string>(),"Retained original input "+path);
    foreach(var (path,digest) in tests)
        Need(Hash(Under(snapshotRoot,path))==digest,"Retained historical test input "+path);
    foreach(var (path,digest) in current)
    {
        var expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected,"Current repository input "+path);
        Need(Hash(Under(root,path))==(path==program?S(integration,"experimentProgramSha256"):expected),"Integrated isolated input "+path);
    }
    Need(Hash(Under(experimentRoot,"baseline/"+product))==S(experiment,"baselineSourceSha256") &&
        Hash(Under(experimentRoot,"candidate/"+product))==S(ledger,"candidateSourceSha256") &&
        S(experiment,"baselineSourceSha256")==S(historical,product) &&
        S(experiment,"baselineSourceSha256")!=S(ledger,"sourceSha256"),"Exact qualified method source lineage.");
    foreach(var workspace in new[]{".",root})
    {
        var roster=Directory.EnumerateFiles(Under(workspace,testRoot),"*",SearchOption.AllDirectories)
            .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
            .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
        Need(roster.SetEquals(tests.Keys.Append(testPath)),"Complete test file roster "+workspace);
    }
    Need(Hash(Under(root,tool+"/M12GenericMathKernelCorpus.cs"))==S(integration,"fixtureSha256") &&
        Hash(Under(experimentRoot,"candidate/"+program))==S(integration,"experimentProgramSha256") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated benchmark inputs.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    string Built(string workspace,string name,string file)=>Under(workspace,"build/artifacts/bin/"+name+"/Release/net11.0/"+file+".dll");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        var binary=experiment["binaryHashes"]![variant]!.AsObject();
        Need(binary.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Retained variant assembly roster.");
        foreach(var name in assemblies)
            Need(Hash(Built(Under(experimentRoot,variant),name,name))==S(binary,name) &&
                Hash(Built(Under(experimentRoot,variant),"dw.tools.math.benchmarks",name))==S(binary,name),"Retained variant assembly "+variant+"/"+name);
    }
    var fresh=integration["binaryHashes"]!.AsObject();
    Need(fresh.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies.Append("dw.tools.math.numerics.tests")) &&
        S(fresh,"dw.tools.math.numerics")==S(ledger,"numericsSha256"),"Fresh assembly identity roster.");
    foreach(var name in assemblies.Append("dw.tools.math.numerics.tests"))
        Need(Hash(Built(root,name,name))==S(fresh,name),"Fresh producer "+name);
    foreach(var name in assemblies)
        Need(Hash(Built(root,"dw.tools.math.benchmarks",name))==S(fresh,name),"Fresh benchmark consumer "+name);
    foreach(var name in new[]{"dw.quantities","dw.tools.math.ir","dw.tools.math.numerics"})
        Need(Hash(Built(root,"dw.tools.math.numerics.tests",name))==S(fresh,name),"Fresh test consumer "+name);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(ledger,"trxSha256") && S(integration,"trxSha256")==S(ledger,"trxSha256"),"TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
    var expectedMethods=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M3W01C02Tests"]=["TwoByTwoDenseAdditionMatchesIndependentHandOracle","TwoByTwoDenseProductMatchesIndependentHandOracle","MatrixVectorProductMatchesHandOracle","VectorDotProductKeepsApproximatePrecisionExplicit","AdditionRejectsIncompatibleShapesBeforeArithmetic","MultiplicationRejectsIncompatibleInnerDimensions","MatrixShapeBudgetIsCheckedBeforeMaterialization","MultiplicationWorkBudgetIsIndependentOfCellQuota","NonfiniteBinary64InputsAreRejected","NonfiniteArithmeticDoesNotBecomeAValidResult","SparseCoordinatesAreSortedAndConvertExplicitlyToDense","SparseDuplicateAndZeroCoordinatesAreRefused","ApproximateIrRoundTripPreservesValuesAndSignedZero","ExactRationalIrIsNeverSilentlyConvertedToDouble","ProviderArrayConversionsCopyRatherThanAlias","MissingAndExtraMatrixEntriesAreRefused","SparseEmptyMatrixHasOnlyZeroValues"],
        ["M12ContiguousNumericalAccessIntegrationTests"]=["RectangularProductsPreserveRowAndColumnOffsets","OrderedCancellationAndSignedZeroAreUnchanged","ProductAndIntermediateSumOverflowRemainRefusals","MaximumWorkAndVectorBoundsRemainExplicit"]
    };
    Need((int?)counters.Attribute("total")==21 && (int?)counters.Attribute("executed")==21 &&
        (int?)counters.Attribute("passed")==21 && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==21 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!))
            .ToHashSet(StringComparer.Ordinal).SetEquals(expectedMethods.SelectMany(x=>x.Value.Select(name=>x.Key+"."+name))),
        "Independent exact twenty-one-test roster.");
    var altered=current.DeepClone().AsObject();
    altered[product]=S(experiment,"baselineSourceSha256");
    Reject(()=>CheckRoster(altered),"altered-contiguous-source-delta","MATH-RS517");
    var alteredPrior=current.DeepClone().AsObject();
    alteredPrior[exactProduct]=S(historical,exactProduct);
    Reject(()=>CheckRoster(alteredPrior),"altered-prior-exact-delta","MATH-RS517");
    var changed=bytes.ToArray();
    changed[0]^=1;
    Reject(()=>Need(Digest(changed)==S(ledger,"reportSha256"),"Altered integration report digest."),"altered-report-digest","MATH-RS517");
    Console.WriteLine("MATH-RS517-RETAINED-CONTIGUOUS-ACCESS-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=55|admittedExactSourceDelta=1|contiguousSourceDelta=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=21|oracleCases=168|oracleRefusals=39|negativeControls=3|rebuild=false|productionChanged=false|publication=false|PASS");
}

static void CheckOutputAllocationExperiment()
{
    var ledger=Read("docs/engineering/m12-output-allocation-evidence-rs518.json");
    Need(S(ledger,"sourceResultCommit")=="b01b95d801af3e26a30162a29003fbcb881b1755" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS518/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs518-output-allocation-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-output-allocation-0f0002e6ef97" &&
        S(ledger,"reportSha256")=="a292684d27399ba5d98aaac72e39512539179e10d15aff9fca1aac28d7346e6b" &&
        I(ledger,"reportBytes")==77357 && I(ledger,"pairs")==3 && I(ledger,"samples")==252 &&
        I(ledger,"oracleCasesPerBuild")==168 && I(ledger,"oracleRefusalsPerBuild")==39 && I(ledger,"ownershipCasesPerBuild")==36 &&
        I(ledger,"ownershipRefusalsPerBuild")==6 && I(ledger,"ownershipControlsPerBuild")==8 && Arr(ledger,"comparisons").Length==6 &&
        B(ledger,"material") && B(ledger,"targetSafe") && B(ledger,"ordinarySafe") && B(ledger,"eligible") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned output allocation experiment receipt.");
    CheckReceipt(ledger,"RS518","MATH-RS518-",1,0,0);
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS518-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    const string ownership="MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS";
    Need(S(ledger,"ownershipMarker")==ownership && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS518-OWNERSHIP-ORACLE|variant="+variant+"|"+ownership)),"Ownership receipt parity.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string driver="docs/engineering/ProbeM12NumericalOutputAllocation.cs";
    const string ownershipFixture="docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs";
    const string protocolPath="docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="569a5a5d9c22c3e640bf99bb60226653b741be9f","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==168 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    void CheckOwnership(JsonNode observed)
    {
        Need(Hash(ownershipFixture)==S(observed,"ownershipFixtureSha256") &&
            I(observed,"ownershipCasesPerBuild")==36 && I(observed,"ownershipRefusalsPerBuild")==6 &&
            I(observed,"ownershipControlsPerBuild")==8 && S(observed["ownershipOracles"]!,"baseline")==ownership &&
            S(observed["ownershipOracles"]!,"candidate")==ownership,"Ownership corpus identity.");
    }
    CheckOwnership(report);
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var integratedPath=Under(integratedRoot,"integration-report.json");
    Need(Hash(integratedPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(integratedPath)==S(report,"integrationReferenceSha256") &&
        S(report,"admittedExactSourceSha256")==exactSourceSha,"Verified integration reference.");
    var integrated=Read(integratedPath);
    Need(S(integrated,"currentSourceSha256")==exactSourceSha && S(integrated,"candidateSourceSha256")==exactSourceSha &&
        Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Admitted exact source delta.");
    const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
    const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
    const string contiguousReportSha="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36";
    var contiguousPath=Under(contiguousRoot,"integration-report.json");
    Need(Hash(contiguousPath)==contiguousReportSha && S(report,"contiguousReferenceSha256")==contiguousReportSha &&
        S(report,"admittedContiguousSourceSha256")==contiguousSha,"Verified contiguous integration reference.");
    var contiguous=Read(contiguousPath);
    Need(S(contiguous,"currentSourceSha256")==contiguousSha && S(contiguous,"candidateSourceSha256")==contiguousSha &&
        S(contiguous,"admittedExactSourceSha256")==exactSourceSha && S(contiguous,"integrationReferenceSha256")==S(report,"integrationReferenceSha256") &&
        Hash(Under(contiguousRoot,product))==contiguousSha && B(contiguous,"lockedRestore") && B(contiguous,"auditEnabled") &&
        !B(contiguous,"publication"),"Admitted contiguous source delta.");
    var current=contiguous["currentInputHashes"]!.AsObject();
    var historical=reference["inputHashes"]!.AsObject();
    var admitted=integrated["currentInputHashes"]!.AsObject();
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && historical.Count==44 && admitted.Count==64 && current.Count==55 &&
        inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs") &&
        S(historical,exactProduct)!=exactSourceSha && S(historical,product)!=contiguousSha,"Reconciled graph roster.");
    foreach(var (path,digest) in historical)
    {
        string previous=digest!.GetValue<string>();
        string prior=path==exactProduct?exactSourceSha:previous;
        string expected=path==product?contiguousSha:prior;
        Need(S(inputs,path)==expected && S(admitted,path)==prior && S(current,path)==expected &&
            Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==previous,"Exact current and historical input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")==contiguousSha && S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    var patches=new (string Before,string After)[]
    {
        (MethodText(experimentDriver,"originalMatrixCreate"),MethodText(experimentDriver,"candidateMatrixCreate")),
        (MethodText(experimentDriver,"originalMatrixAdd"),MethodText(experimentDriver,"candidateMatrixAdd")),
        (MethodText(experimentDriver,"originalMatrixProduct"),MethodText(experimentDriver,"candidateMatrixProduct")),
        (MethodText(experimentDriver,"originalMatrixResult"),MethodText(experimentDriver,"candidateMatrixResult")),
        (MethodText(experimentDriver,"originalVectorProduct"),MethodText(experimentDriver,"candidateVectorProduct")),
        (MethodText(experimentDriver,"originalVectorResult"),MethodText(experimentDriver,"candidateVectorResult")),
        (MethodText(experimentDriver,"originalVectorCreate"),MethodText(experimentDriver,"candidateVectorCreate"))
    };
    var patched=baseSource;
    foreach(var (before,after) in patches)
    {
        Need(patched.Split(before,StringSplitOptions.None).Length==2,"Exact output allocation source patch anchor.");
        patched=patched.Replace(before,after,StringComparison.Ordinal);
    }
    Need(patched==candidateSource,"Only seven declared immutable output patches.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string modeStart="const string corpusMode= \"\"\"\n";
    var modeParts=experimentDriver.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12GenericMathKernelCorpus.cs"))==S(report,"fixtureSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12NumericalOutputOwnershipCorpus.cs"))==S(report,"ownershipFixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.numerics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.numerics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("numerical-dot-small",256),("numerical-dot-long",32),("numerical-matrix-add",16),("numerical-matrix-vector",16),("numerical-matrix-product-small",32),("numerical-matrix-product-budget",2)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,outputAllocationExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="numerical-matrix-product-budget"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,outputAllocationExperiment:true),"altered-paired-ticks","MATH-RS519");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=false;
    Reject(()=>CheckPairs(flipped,ledger,plan,outputAllocationExperiment:true),"altered-eligibility","MATH-RS519");
    var wrongOwnership=report.DeepClone().AsObject();
    wrongOwnership["ownershipOracles"]!["candidate"]="substituted";
    Reject(()=>CheckOwnership(wrongOwnership),"altered-ownership-corpus","MATH-RS519");
    var alteredBytes=(byte[])bytes.Clone();
    alteredBytes[0]^=1;
    Reject(()=>Need(Digest(alteredBytes)==S(ledger,"reportSha256"),"Altered digest."),"altered-report-digest","MATH-RS519");
    Console.WriteLine("MATH-RS519-RETAINED-OUTPUT-ALLOCATION|workloads=6|pairs=3|samples=252|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8|admittedSourceDeltas=2|negativeControls=4|material=true|targetSafe=true|ordinarySafe=true|eligible=true|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIntegratedOutputAllocation()
{
    var ledger=Read("docs/engineering/m12-integrated-output-allocation-evidence-rs520.json");
    Need(S(ledger,"sourceResultCommit")=="c821dac71d8e8bb8c947bbbc9a9a8afb6a6fdc8a" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS520/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs520-integrated-output-allocation" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-output-allocation-integration-61c4a964a534" &&
        S(ledger,"reportSha256")=="6fef49c9189894b082cc8d59bb02cc3a66bb4b8c3b3799bd9843d5cb59aa83a0" &&
        I(ledger,"reportBytes")==10010 && I(ledger,"historicalInputs")==44 && I(ledger,"admittedSourceDeltas")==2 && I(ledger,"historicalTestInputs")==10 &&
        I(ledger,"priorTestFiles")==1 && I(ledger,"newTestFiles")==1 && I(ledger,"focusedPassed")==25 && I(ledger,"oracleCases")==168 && I(ledger,"oracleRefusals")==39 && I(ledger,"ownershipCases")==36 && I(ledger,"ownershipRefusals")==6 && I(ledger,"ownershipControls")==8 &&
        S(ledger,"sourceSha256")=="e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe" &&
        S(ledger,"sourceSha256")==S(ledger,"candidateSourceSha256") &&
        S(ledger,"numericsSha256")=="cbd88ad399929d7f6a303f7b23f29a146994a07ccef29cb25f33833246acd4bb" &&
        S(ledger,"trxSha256")=="7d7a1809b77ac36fc3e0c884d1d5e5b1a259efc8b67ca69932bf0d245792e588" &&
        !B(ledger,"publication"),"Pinned integration receipt.");
    CheckReceipt(ledger,"RS520","MATH-RS520-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0,"First-pass integration lineage.");
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string program=tool+"/Program.cs";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string testRoot="tests/projects/dw.tools.math.numerics.tests";
    const string testPath=testRoot+"/M12NumericalOutputAllocationIntegrationTests.cs";
    const string priorTestPath=testRoot+"/M12ContiguousNumericalAccessIntegrationTests.cs";
    const string ownershipFixture="docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs";
    const string originalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string experimentRoot="build/artifacts/m12-output-allocation-0f0002e6ef97";
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    const string ownership="MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS";
    var root=S(ledger,"workspace");
    var integrationPath=Under(root,"integration-report.json");
    var bytes=File.ReadAllBytes(integrationPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained integration report identity.");
    var integration=Read(integrationPath);
    var experimentPath=Under(experimentRoot,"comparison-report.json");
    Need(Hash(experimentPath)=="a292684d27399ba5d98aaac72e39512539179e10d15aff9fca1aac28d7346e6b" &&
        Hash(experimentPath)==S(integration,"experimentReportSha256"),"Verified comparison report.");
    var experiment=Read(experimentPath);
    var historicalPath=Under(originalRoot,"measurement-report.json");
    Need(Hash(historicalPath)=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        Hash(historicalPath)==S(experiment,"sourceReferenceSha256"),"Historical graph report.");
    Need(S(integration,"sourceCommit")=="1f0fe53a28785c07632941438549c4144ad4a0a8" &&
        S(integration,"sdk")=="11.0.100" && S(integration,"tfm")=="net11.0" && S(integration,"configuration")=="Release" &&
        B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication") &&
        B(experiment,"eligible") && !B(experiment,"productionChanged") && !B(experiment,"publication") &&
        S(integration,"currentSourceSha256")==S(ledger,"sourceSha256") &&
        S(integration,"candidateSourceSha256")==S(experiment,"candidateSourceSha256") &&
        S(integration,"currentSourceSha256")==S(integration,"candidateSourceSha256") &&
        S(integration,"experimentProgramSha256")==S(experiment,"experimentProgramSha256") &&
        S(integration,"fixtureSha256")==S(experiment,"fixtureSha256") &&
        Hash(fixture)==S(integration,"fixtureSha256") &&
        Hash("docs/engineering/ProbeM12NumericalOutputAllocation.cs")==S(experiment,"driverSha256") &&
        Hash("docs/planning/decisions/m12-numerical-output-allocation-experiment-rs518.md")==S(experiment,"protocolSha256") &&
        I(integration,"focusedTests")==25 && I(integration,"oracleCases")==168 && I(integration,"oracleRefusals")==39 &&
        S(integration,"oracle")==oracle && S(experiment["oracles"]!,"baseline")==oracle && S(experiment["oracles"]!,"candidate")==oracle &&
        I(integration,"ownershipCases")==36 && I(integration,"ownershipRefusals")==6 && I(integration,"ownershipControls")==8 &&
        S(integration,"ownershipOracle")==ownership && S(experiment["ownershipOracles"]!,"baseline")==ownership &&
        S(experiment["ownershipOracles"]!,"candidate")==ownership && Hash(ownershipFixture)==S(integration,"ownershipFixtureSha256") &&
        S(integration,"ownershipFixtureSha256")==S(experiment,"ownershipFixtureSha256") &&
        S(integration,"legacyOracle").Contains("MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS",StringComparison.Ordinal) &&
        S(integration,"quantileOracle").Contains("MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS",StringComparison.Ordinal),
        "Integrated scope and qualified oracle identity.");
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string exactIntegrationRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var priorPath=Under(exactIntegrationRoot,"integration-report.json");
    Need(Hash(priorPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(priorPath)==S(experiment,"integrationReferenceSha256") && Hash(priorPath)==S(integration,"integrationReferenceSha256") &&
        S(experiment,"admittedExactSourceSha256")==exactSourceSha && S(integration,"admittedExactSourceSha256")==exactSourceSha &&
        Hash(Under(exactIntegrationRoot,exactProduct))==exactSourceSha,"Prior exact integration identity.");
    var prior=Read(priorPath);
    Need(S(prior,"currentSourceSha256")==exactSourceSha && S(prior,"candidateSourceSha256")==exactSourceSha &&
        B(prior,"lockedRestore") && B(prior,"auditEnabled") && !B(prior,"publication"),"Prior exact integration scope.");
    const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
    const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
    var contiguousPath=Under(contiguousRoot,"integration-report.json");
    Need(Hash(contiguousPath)=="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36" &&
        Hash(contiguousPath)==S(experiment,"contiguousReferenceSha256") && Hash(contiguousPath)==S(integration,"contiguousReferenceSha256") &&
        S(experiment,"admittedContiguousSourceSha256")==contiguousSha && S(integration,"admittedContiguousSourceSha256")==contiguousSha &&
        Hash(Under(contiguousRoot,product))==contiguousSha,"Prior contiguous integration identity.");
    var contiguous=Read(contiguousPath);
    Need(S(contiguous,"currentSourceSha256")==contiguousSha && S(contiguous,"candidateSourceSha256")==contiguousSha &&
        S(contiguous,"admittedExactSourceSha256")==exactSourceSha && S(contiguous,"integrationReferenceSha256")==Hash(priorPath) &&
        B(contiguous,"lockedRestore") && B(contiguous,"auditEnabled") && !B(contiguous,"publication"),"Prior contiguous integration scope.");
    var contiguousInputs=contiguous["currentInputHashes"]!.AsObject();
    Need(contiguousInputs.Count==55,"Prior integration roster.");
    var historical=Read(historicalPath)["inputHashes"]!.AsObject();
    var measured=experiment["inputHashes"]!.AsObject();
    var admitted=prior["currentInputHashes"]!.AsObject();
    Need(historical.Count==44 && measured.Count==44 && admitted.Count==64 &&
        measured.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        historical.ContainsKey(product) && historical.ContainsKey(program) && historical.ContainsKey(exactProduct) &&
        S(historical,exactProduct)!=exactSourceSha,"Historical and admitted graph roster.");
    foreach(var (path,digest) in historical)
    {
        string expected=path==exactProduct?exactSourceSha:digest!.GetValue<string>();
        string reconciled=path==product?contiguousSha:expected;
        Need(S(measured,path)==reconciled && S(admitted,path)==expected && S(contiguousInputs,path)==reconciled,"Previously admitted source deltas "+path);
    }
    var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
    Need(Hash(snapshotPath)=="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e","Historical test snapshot.");
    var tests=Read(snapshotPath)["inputs"]!.AsObject().Where(x=>x.Key.StartsWith(testRoot+"/",StringComparison.Ordinal))
        .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
    Need(tests.Count==10 && !tests.ContainsKey(testPath) && !tests.ContainsKey(priorTestPath),"Pinned test roster.");
    var current=integration["currentInputHashes"]!.AsObject();
    void CheckRoster(JsonObject candidate)
    {
        Need(candidate.Count==56 && candidate.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal)
            .SetEquals(historical.Select(x=>x.Key).Concat(tests.Keys).Append(priorTestPath).Append(testPath)),"Current 56-input roster.");
        foreach(var (path,digest) in historical)
            Need(S(candidate,path)==(path==product?S(ledger,"sourceSha256"):path==exactProduct?exactSourceSha:digest!.GetValue<string>()),"Exact admitted source deltas "+path);
        foreach(var (path,digest) in tests)
            Need(S(candidate,path)==digest && S(contiguousInputs,path)==digest,"Unchanged historical test input "+path);
        Need(S(candidate,priorTestPath)==S(contiguousInputs,priorTestPath),"Previously admitted test input.");
    }
    CheckRoster(current);
    Need(Hash(Under(contiguousRoot,priorTestPath))==S(contiguousInputs,priorTestPath),"Retained prior test input.");
    foreach(var (path,digest) in historical)
        Need(Hash(Under(originalRoot,path))==digest!.GetValue<string>(),"Retained original input "+path);
    foreach(var (path,digest) in tests)
        Need(Hash(Under(snapshotRoot,path))==digest,"Retained historical test input "+path);
    foreach(var (path,digest) in current)
    {
        var expected=digest!.GetValue<string>();
        Need(Hash(Under(".",path))==expected,"Current repository input "+path);
        Need(Hash(Under(root,path))==(path==program?S(integration,"experimentProgramSha256"):expected),"Integrated isolated input "+path);
    }
    Need(Hash(Under(experimentRoot,"baseline/"+product))==S(experiment,"baselineSourceSha256") &&
        Hash(Under(experimentRoot,"candidate/"+product))==S(ledger,"candidateSourceSha256") &&
        S(experiment,"baselineSourceSha256")==contiguousSha &&
        S(experiment,"baselineSourceSha256")!=S(ledger,"sourceSha256"),"Exact qualified method source lineage.");
    foreach(var workspace in new[]{".",root})
    {
        var roster=Directory.EnumerateFiles(Under(workspace,testRoot),"*",SearchOption.AllDirectories)
            .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
            .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
        Need(roster.SetEquals(tests.Keys.Append(priorTestPath).Append(testPath)),"Complete test file roster "+workspace);
    }
    Need(Hash(Under(root,tool+"/M12GenericMathKernelCorpus.cs"))==S(integration,"fixtureSha256") &&
        Hash(Under(root,tool+"/M12NumericalOutputOwnershipCorpus.cs"))==S(integration,"ownershipFixtureSha256") &&
        Hash(Under(experimentRoot,"candidate/"+tool+"/M12NumericalOutputOwnershipCorpus.cs"))==S(integration,"ownershipFixtureSha256") &&
        Hash(Under(experimentRoot,"candidate/"+program))==S(integration,"experimentProgramSha256") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated benchmark inputs.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    string Built(string workspace,string name,string file)=>Under(workspace,"build/artifacts/bin/"+name+"/Release/net11.0/"+file+".dll");
    foreach(var variant in new[]{"baseline","candidate"})
    {
        var binary=experiment["binaryHashes"]![variant]!.AsObject();
        Need(binary.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Retained variant assembly roster.");
        foreach(var name in assemblies)
            Need(Hash(Built(Under(experimentRoot,variant),name,name))==S(binary,name) &&
                Hash(Built(Under(experimentRoot,variant),"dw.tools.math.benchmarks",name))==S(binary,name),"Retained variant assembly "+variant+"/"+name);
    }
    var fresh=integration["binaryHashes"]!.AsObject();
    Need(fresh.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies.Append("dw.tools.math.numerics.tests")) &&
        S(fresh,"dw.tools.math.numerics")==S(ledger,"numericsSha256"),"Fresh assembly identity roster.");
    foreach(var name in assemblies.Append("dw.tools.math.numerics.tests"))
        Need(Hash(Built(root,name,name))==S(fresh,name),"Fresh producer "+name);
    foreach(var name in assemblies)
        Need(Hash(Built(root,"dw.tools.math.benchmarks",name))==S(fresh,name),"Fresh benchmark consumer "+name);
    foreach(var name in new[]{"dw.quantities","dw.tools.math.ir","dw.tools.math.numerics"})
        Need(Hash(Built(root,"dw.tools.math.numerics.tests",name))==S(fresh,name),"Fresh test consumer "+name);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(ledger,"trxSha256") && S(integration,"trxSha256")==S(ledger,"trxSha256"),"TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var tested=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).ToArray();
    var expectedMethods=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M3W01C02Tests"]=["TwoByTwoDenseAdditionMatchesIndependentHandOracle","TwoByTwoDenseProductMatchesIndependentHandOracle","MatrixVectorProductMatchesHandOracle","VectorDotProductKeepsApproximatePrecisionExplicit","AdditionRejectsIncompatibleShapesBeforeArithmetic","MultiplicationRejectsIncompatibleInnerDimensions","MatrixShapeBudgetIsCheckedBeforeMaterialization","MultiplicationWorkBudgetIsIndependentOfCellQuota","NonfiniteBinary64InputsAreRejected","NonfiniteArithmeticDoesNotBecomeAValidResult","SparseCoordinatesAreSortedAndConvertExplicitlyToDense","SparseDuplicateAndZeroCoordinatesAreRefused","ApproximateIrRoundTripPreservesValuesAndSignedZero","ExactRationalIrIsNeverSilentlyConvertedToDouble","ProviderArrayConversionsCopyRatherThanAlias","MissingAndExtraMatrixEntriesAreRefused","SparseEmptyMatrixHasOnlyZeroValues"],
        ["M12ContiguousNumericalAccessIntegrationTests"]=["RectangularProductsPreserveRowAndColumnOffsets","OrderedCancellationAndSignedZeroAreUnchanged","ProductAndIntermediateSumOverflowRemainRefusals","MaximumWorkAndVectorBoundsRemainExplicit"],
        ["M12NumericalOutputAllocationIntegrationTests"]=["AdditionPreservesBitsAndIndependentStorage","RectangularComputedResultsRetainOwnership","LateOverflowAndShapeRefusalsPreserveInputs","PublicEnumerationAndFiniteBoundariesRemainExplicit"]
    };
    Need((int?)counters.Attribute("total")==25 && (int?)counters.Attribute("executed")==25 &&
        (int?)counters.Attribute("passed")==25 && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==25 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        tested.Select(x=>((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!))
            .ToHashSet(StringComparer.Ordinal).SetEquals(expectedMethods.SelectMany(x=>x.Value.Select(name=>x.Key+"."+name))),
        "Independent exact twenty-five-test roster.");
    var altered=current.DeepClone().AsObject();
    altered[product]=S(experiment,"baselineSourceSha256");
    Reject(()=>CheckRoster(altered),"altered-allocation-source-delta","MATH-RS521");
    var alteredPrior=current.DeepClone().AsObject();
    alteredPrior[exactProduct]=S(historical,exactProduct);
    Reject(()=>CheckRoster(alteredPrior),"altered-prior-exact-delta","MATH-RS521");
    var alteredTest=current.DeepClone().AsObject();
    alteredTest[priorTestPath]=S(current,testPath);
    Reject(()=>CheckRoster(alteredTest),"altered-prior-test-identity","MATH-RS521");
    var changed=bytes.ToArray();
    changed[0]^=1;
    Reject(()=>Need(Digest(changed)==S(ledger,"reportSha256"),"Altered integration report digest."),"altered-report-digest","MATH-RS521");
    Console.WriteLine("MATH-RS521-RETAINED-OUTPUT-ALLOCATION-INTEGRATION|historicalInputs=44|historicalTestInputs=10|currentInputs=56|admittedSourceDeltas=3|priorTestFiles=1|newTestFiles=1|variantBinaryIdentities=10|freshBinaryIdentities=6|focusedPassed=25|oracleCases=168|oracleRefusals=39|ownershipCases=36|ownershipRefusals=6|ownershipControls=8|negativeControls=4|rebuild=false|productionChanged=false|publication=false|PASS");
}

static void CheckElementwiseSimdExperiment()
{
    var ledger=Read("docs/engineering/m12-elementwise-simd-evidence-rs522.json");
    Need(S(ledger,"sourceResultCommit")=="b44bdf3f91d1cbafe9085b401affcdce1ae16d0f" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS522/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs522-elementwise-simd-paired" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-elementwise-simd-e323d5ef4c85" &&
        S(ledger,"reportSha256")=="50cfda405f1cccac863061aa873369461321151eb0c591ef3888c2c65323717a" &&
        I(ledger,"reportBytes")==100162 && I(ledger,"pairs")==3 && I(ledger,"samples")==336 &&
        I(ledger,"oracleCasesPerBuild")==168 && I(ledger,"oracleRefusalsPerBuild")==39 && I(ledger,"ownershipCasesPerBuild")==36 &&
        I(ledger,"ownershipRefusalsPerBuild")==6 && I(ledger,"ownershipControlsPerBuild")==8 && I(ledger,"simdCasesPerBuild")==105 && I(ledger,"simdRefusalsPerBuild")==45 && Arr(ledger,"comparisons").Length==8 &&
        !B(ledger,"material") && B(ledger,"targetSafe") && B(ledger,"ordinarySafe") && !B(ledger,"eligible") && B(ledger,"hardwareAccelerated") && B(ledger,"forcedScalar") && B(ledger,"audit") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned elementwise SIMD experiment receipt.");
    CheckReceipt(ledger,"RS522","MATH-RS",1,0,0);
    const string oracle="MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS";
    Need(S(ledger,"oracleMarker")==oracle && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS522-ORACLE|variant="+variant+"|"+oracle)),"Independent corpus receipt parity.");
    const string ownership="MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS";
    Need(S(ledger,"ownershipMarker")==ownership && new[]{"baseline","candidate"}.All(variant=>Arr(ledger,"markers").Any(x=>
        x.GetValue<string>()=="MATH-RS522-OWNERSHIP-ORACLE|variant="+variant+"|"+ownership)),"Ownership receipt parity.");
    const string simd="MATH-RS522-SIMD-CORPUS|cases=105|refusals=45|sha256=679737ea96312d9f6eeb131c53a2b99f967ca6c33424a0201c0941b6b48c51e2|PASS";
    const string hardware="MATH-RS522-SIMD-HARDWARE|accelerated=true|width=4|PASS";
    const string scalar="MATH-RS522-SIMD-HARDWARE|accelerated=false|width=2|PASS";
    Need(S(ledger,"simdMarker")==simd && S(ledger,"hardwareMarker")==hardware && S(ledger,"scalarHardwareMarker")==scalar &&
        new[]{"baseline","candidate"}.All(variant=>new[]{
            "MATH-RS522-SIMD-ORACLE|variant="+variant+"|"+simd,
            "MATH-RS522-HARDWARE|variant="+variant+"|"+hardware,
            "MATH-RS522-FORCED-SCALAR|variant="+variant+"|"+scalar+"|"+simd}.All(marker=>
                Arr(ledger,"markers").Any(x=>x.GetValue<string>()==marker))),"SIMD and forced scalar receipt parity.");
    var projected=Arr(ledger,"markers").Select(x=>x.GetValue<string>()).Where(x=>x.StartsWith("MATH-RS518-WORKLOAD|",StringComparison.Ordinal))
        .Select(x=>JsonNode.Parse(x["MATH-RS518-WORKLOAD|".Length..])).ToArray();
    Need(projected.Length==8 && projected.Zip(Arr(ledger,"comparisons")).All(x=>JsonNode.DeepEquals(x.First,x.Second)),
        "Durable mixed-prefix workload projection.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"comparison-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained comparison identity.");
    var report=Read(reportPath);
    const string product="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string tool="tools/dw.tools.math.benchmarks";
    const string fixture="docs/engineering/fixtures/M12GenericMathKernelCorpus.cs";
    const string driver="docs/engineering/ProbeM12ElementwiseSimd.cs";
    const string simdFixture="docs/engineering/fixtures/M12ElementwiseSimdCorpus.cs";
    const string ownershipFixture="docs/engineering/fixtures/M12NumericalOutputOwnershipCorpus.cs";
    const string protocolPath="docs/planning/decisions/m12-elementwise-simd-experiment-rs522.md";
    const string referenceRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    var referencePath=Under(referenceRoot,"measurement-report.json");
    Need(Hash(referencePath)==S(report,"sourceReferenceSha256") &&
        S(report,"sourceReferenceSha256")=="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf" &&
        S(report,"sourceCommit")=="b5a33079b4ad88900203ded56543a25f54829076","Pinned experiment source.");
    var reference=Read(referencePath);
    Need(S(reference,"sourceCommit")=="f75812220598c9ec98377414c0e6926ef59bcc44" &&
        S(report["sdk"]!,"baseline")=="11.0.100" && S(report["sdk"]!,"candidate")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" &&
        B(report,"lockedRestore") && B(report,"auditEnabled") && !B(report,"productionChanged") && !B(report,"publication") &&
        Hash(driver)==S(report,"driverSha256") && Hash(fixture)==S(report,"fixtureSha256") && Hash(protocolPath)==S(report,"protocolSha256") &&
        I(report,"oracleCasesPerBuild")==168 && S(report["oracles"]!,"baseline")==oracle && S(report["oracles"]!,"candidate")==oracle,
        "Experiment scope and corpus identity.");
    void CheckOwnership(JsonNode observed)
    {
        Need(Hash(ownershipFixture)==S(observed,"ownershipFixtureSha256") &&
            I(observed,"ownershipCasesPerBuild")==36 && I(observed,"ownershipRefusalsPerBuild")==6 &&
            I(observed,"ownershipControlsPerBuild")==8 && S(observed["ownershipOracles"]!,"baseline")==ownership &&
            S(observed["ownershipOracles"]!,"candidate")==ownership,"Ownership corpus identity.");
    }
    CheckOwnership(report);
    void CheckSimd(JsonNode observed)
    {
        Need(Hash(simdFixture)==S(observed,"simdFixtureSha256") &&
            I(observed,"simdCasesPerBuild")==105 && I(observed,"simdRefusalsPerBuild")==45 &&
            B(observed,"hardwareAccelerated") && new[]{"baseline","candidate"}.All(variant=>
                S(observed["simdOracles"]!,variant)==simd && S(observed["scalarOracles"]!,variant)==simd &&
                S(observed["hardware"]!,variant)==hardware && S(observed["scalarHardware"]!,variant)==scalar),
            "SIMD oracle and scalar fallback identity.");
    }
    CheckSimd(report);
    const string exactProduct="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string exactSourceSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string integratedRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    var integratedPath=Under(integratedRoot,"integration-report.json");
    Need(Hash(integratedPath)=="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e" &&
        Hash(integratedPath)==S(report,"integrationReferenceSha256") &&
        S(report,"admittedExactSourceSha256")==exactSourceSha,"Verified integration reference.");
    var integrated=Read(integratedPath);
    Need(S(integrated,"currentSourceSha256")==exactSourceSha && S(integrated,"candidateSourceSha256")==exactSourceSha &&
        Hash(Under(integratedRoot,exactProduct))==exactSourceSha,"Admitted exact source delta.");
    const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
    const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
    const string contiguousReportSha="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36";
    var contiguousPath=Under(contiguousRoot,"integration-report.json");
    Need(Hash(contiguousPath)==contiguousReportSha && S(report,"contiguousReferenceSha256")==contiguousReportSha &&
        S(report,"admittedContiguousSourceSha256")==contiguousSha,"Verified contiguous integration reference.");
    var contiguous=Read(contiguousPath);
    Need(S(contiguous,"currentSourceSha256")==contiguousSha && S(contiguous,"candidateSourceSha256")==contiguousSha &&
        S(contiguous,"admittedExactSourceSha256")==exactSourceSha && S(contiguous,"integrationReferenceSha256")==S(report,"integrationReferenceSha256") &&
        Hash(Under(contiguousRoot,product))==contiguousSha && B(contiguous,"lockedRestore") && B(contiguous,"auditEnabled") &&
        !B(contiguous,"publication"),"Admitted contiguous source delta.");
    const string allocationRoot="build/artifacts/m12-output-allocation-integration-61c4a964a534";
    const string allocationReportSha="6fef49c9189894b082cc8d59bb02cc3a66bb4b8c3b3799bd9843d5cb59aa83a0";
    const string allocationSourceSha="e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe";
    var allocationPath=Under(allocationRoot,"integration-report.json");
    Need(Hash(allocationPath)==allocationReportSha && S(report,"allocationReferenceSha256")==allocationReportSha &&
        S(report,"admittedAllocationSourceSha256")==allocationSourceSha,"Verified allocation integration reference.");
    var allocation=Read(allocationPath);
    Need(S(allocation,"currentSourceSha256")==allocationSourceSha && S(allocation,"candidateSourceSha256")==allocationSourceSha &&
        S(allocation,"admittedExactSourceSha256")==exactSourceSha && S(allocation,"admittedContiguousSourceSha256")==contiguousSha &&
        S(allocation,"integrationReferenceSha256")==S(report,"integrationReferenceSha256") &&
        S(allocation,"contiguousReferenceSha256")==contiguousReportSha &&
        Hash(Under(allocationRoot,product))==allocationSourceSha && B(allocation,"lockedRestore") && B(allocation,"auditEnabled") &&
        !B(allocation,"publication"),"Admitted allocation source delta.");
    var allocationInputs=allocation["currentInputHashes"]!.AsObject();
    Need(allocationInputs.Count==56 && S(allocationInputs,product)==allocationSourceSha && allocationSourceSha!=contiguousSha,"Allocation graph identity.");
    var current=contiguous["currentInputHashes"]!.AsObject();
    var historical=reference["inputHashes"]!.AsObject();
    var admitted=integrated["currentInputHashes"]!.AsObject();
    var inputs=report["inputHashes"]!.AsObject();
    Need(inputs.Count==44 && historical.Count==44 && admitted.Count==64 && current.Count==55 &&
        inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(historical.Select(x=>x.Key)) &&
        inputs.ContainsKey(product) && inputs.ContainsKey(tool+"/Program.cs") &&
        S(historical,exactProduct)!=exactSourceSha && S(historical,product)!=contiguousSha,"Reconciled graph roster.");
    foreach(var (path,digest) in historical)
    {
        string previous=digest!.GetValue<string>();
        string prior=path==exactProduct?exactSourceSha:previous;
        string contiguousExpected=path==product?contiguousSha:prior;
        string expected=path==product?allocationSourceSha:prior;
        Need(S(inputs,path)==expected && S(admitted,path)==prior && S(current,path)==contiguousExpected && S(allocationInputs,path)==expected &&
            Hash(Under(".",path))==expected && Hash(Under(referenceRoot,path))==previous,"Exact current and historical input "+path);
        if(path!=tool+"/Program.cs")Need(Hash(Under(root,"baseline/"+path))==expected,"Baseline input "+path);
        if(path!=tool+"/Program.cs" && path!=product)Need(Hash(Under(root,"candidate/"+path))==expected,"Candidate unrelated input "+path);
    }
    Need(Hash(Under(root,"baseline/"+product))==S(report,"baselineSourceSha256") &&
        Hash(Under(root,"candidate/"+product))==S(report,"candidateSourceSha256") &&
        S(report,"baselineSourceSha256")==allocationSourceSha && S(report,"baselineSourceSha256")!=S(report,"candidateSourceSha256"),"Product delta identity.");
    static string Normalize(string value)=>value.Replace("\r\n","\n",StringComparison.Ordinal);
    static string MethodText(string text,string name)
    {
        string start="const string "+name+"=\"\"\"\n";
        var parts=text.Split(start,StringSplitOptions.None);
        Need(parts.Length==2,"Method declaration "+name);
        int end=parts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
        Need(end>=0,"Method terminator "+name);
        return parts[1][..end];
    }
    var baseSource=Normalize(File.ReadAllText(Under(root,"baseline/"+product)));
    var candidateSource=Normalize(File.ReadAllText(Under(root,"candidate/"+product)));
    var experimentDriver=Normalize(File.ReadAllText(driver));
    var patches=new (string Before,string After)[]
    {
        (MethodText(experimentDriver,"originalMatrixAdd"),MethodText(experimentDriver,"candidateMatrixAdd"))
    };
    var patched=baseSource;
    foreach(var (before,after) in patches)
    {
        Need(patched.Split(before,StringSplitOptions.None).Length==2,"Exact elementwise SIMD source patch anchor.");
        patched=patched.Replace(before,after,StringComparison.Ordinal);
    }
    Need(patched==candidateSource,"Only the declared elementwise addition patch.");
    var originalProgram=Normalize(File.ReadAllText(Under(".",tool+"/Program.cs")));
    const string startup="if (args is [\"--startup\"])";
    const string modeStart="const string corpusMode= \"\"\"\n";
    var modeParts=experimentDriver.Split(modeStart,StringSplitOptions.None);
    Need(modeParts.Length==2,"Benchmark mode anchor.");
    int modeEnd=modeParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(modeEnd>=0,"Benchmark mode terminator.");
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2,"Benchmark startup anchor.");
    const string measureAnchor="    Measure(\"numerical-matrix-add\",16,Add,AddCheck);";
    const string measureStart="const string extraMeasures=\"\"\"\n";
    var measureParts=experimentDriver.Split(measureStart,StringSplitOptions.None);
    Need(measureParts.Length==2,"Benchmark measurement extension anchor.");
    int measureEnd=measureParts[1].IndexOf("\n\"\"\";",StringComparison.Ordinal);
    Need(measureEnd>=0,"Benchmark measurement extension terminator.");
    const string originalMeasureMarker="MATH-NUMERICAL-MEASURE|workloads=6|warmupBatches=3|measuredBatches=7|samples=42|PASS";
    const string simdMeasureMarker="MATH-NUMERICAL-MEASURE|workloads=8|warmupBatches=3|measuredBatches=7|samples=56|PASS";
    Need(originalProgram.Split(measureAnchor,StringSplitOptions.None).Length==2 &&
        originalProgram.Split(originalMeasureMarker,StringSplitOptions.None).Length==2,"Exact measurement extension anchors.");
    var expectedProgram=originalProgram.Replace(startup,modeParts[1][..modeEnd]+"\n"+startup,StringComparison.Ordinal)
        .Replace(measureAnchor,measureAnchor+"\n"+measureParts[1][..measureEnd],StringComparison.Ordinal)
        .Replace(originalMeasureMarker,simdMeasureMarker,StringComparison.Ordinal);
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.benchmarks"];
    foreach(var variant in new[]{"baseline","candidate"})
    {
        Need(Normalize(File.ReadAllText(Under(root,variant+"/"+tool+"/Program.cs")))==expectedProgram &&
            Hash(Under(root,variant+"/"+tool+"/Program.cs"))==S(report,"experimentProgramSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12GenericMathKernelCorpus.cs"))==S(report,"fixtureSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12NumericalOutputOwnershipCorpus.cs"))==S(report,"ownershipFixtureSha256") &&
            Hash(Under(root,variant+"/"+tool+"/M12ElementwiseSimdCorpus.cs"))==S(report,"simdFixtureSha256") &&
            File.ReadAllText(Under(root,variant+"/Directory.Build.targets"))=="<Project />\n","Declared experiment sources "+variant);
        var binaries=report["binaryHashes"]![variant]!.AsObject();
        Need(binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster "+variant);
        foreach(var (name,digest) in binaries)
            Need(Hash(Under(root,variant+"/build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==digest!.GetValue<string>() &&
                Hash(Under(root,variant+"/build/artifacts/bin/dw.tools.math.benchmarks/Release/net11.0/"+name+".dll"))==digest.GetValue<string>(),
                "Producer/consumer binary "+variant+"/"+name);
    }
    Need(S(report["binaryHashes"]!["baseline"]!,"dw.tools.math.numerics")!=S(report["binaryHashes"]!["candidate"]!,"dw.tools.math.numerics"),
        "Candidate binary delta.");
    (string Name,int Operations)[] plan=[("numerical-dot-small",256),("numerical-dot-long",32),("numerical-matrix-add",16),("numerical-matrix-add-small",256),("numerical-matrix-add-tail",128),("numerical-matrix-vector",16),("numerical-matrix-product-small",32),("numerical-matrix-product-budget",2)];
    var workloadPlan=report["workloadPlan"]!.AsObject();
    Need(workloadPlan.Count==plan.Length && plan.All(x=>I(workloadPlan,x.Name)==x.Operations),"Measured workload roster.");
    CheckPairs(report,ledger,plan,elementwiseSimdExperiment:true);
    var altered=report.DeepClone().AsObject();
    foreach(var sample in Arr(altered,"samples").Where(x=>S(x,"Variant")=="candidate" && S(x,"Workload")=="numerical-matrix-product-budget"))
        sample["ElapsedTicks"]=long.MaxValue/4;
    Reject(()=>CheckPairs(altered,ledger,plan,elementwiseSimdExperiment:true),"altered-paired-ticks","MATH-RS523");
    var flipped=report.DeepClone().AsObject();
    flipped["eligible"]=true;
    Reject(()=>CheckPairs(flipped,ledger,plan,elementwiseSimdExperiment:true),"altered-eligibility","MATH-RS523");
    var wrongOwnership=report.DeepClone().AsObject();
    wrongOwnership["ownershipOracles"]!["candidate"]="substituted";
    Reject(()=>CheckOwnership(wrongOwnership),"altered-ownership-corpus","MATH-RS523");
    var wrongScalar=report.DeepClone().AsObject();
    wrongScalar["scalarHardware"]!["candidate"]=hardware;
    Reject(()=>CheckSimd(wrongScalar),"altered-scalar-fallback","MATH-RS523");
    var wrongSimd=report.DeepClone().AsObject();
    wrongSimd["simdOracles"]!["candidate"]="substituted";
    Reject(()=>CheckSimd(wrongSimd),"altered-simd-corpus","MATH-RS523");
    var alteredBytes=(byte[])bytes.Clone();
    alteredBytes[0]^=1;
    Reject(()=>Need(Digest(alteredBytes)==S(ledger,"reportSha256"),"Altered digest."),"altered-report-digest","MATH-RS523");
    Console.WriteLine("MATH-RS523-RETAINED-ELEMENTWISE-SIMD|workloads=8|pairs=3|samples=336|inputIdentities=44|binaryIdentities=10|oracleCasesPerBuild=168|oracleRefusalsPerBuild=39|ownershipCasesPerBuild=36|ownershipRefusalsPerBuild=6|ownershipControlsPerBuild=8|simdCasesPerBuild=105|simdRefusalsPerBuild=45|admittedSourceDeltas=3|negativeControls=6|forcedScalar=true|hardwareAccelerated=true|material=false|targetSafe=true|ordinarySafe=true|eligible=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIntegratedKernels()
{
    var ledger=Read("docs/engineering/m12-integrated-kernels-evidence-rs525.json");
    Need(S(ledger,"sourceResultCommit")=="1578efeb94a161699ba50bfb7767a2255ce6d5cf" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS525/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs525-integrated-kernels" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-integrated-kernels-verification-b4075c45489d" &&
        S(ledger,"reportSha256")=="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5" && I(ledger,"reportBytes")==17868 &&
        I(ledger,"historicalInputs")==44 && I(ledger,"historicalTestInputs")==29 && I(ledger,"newTestFiles")==3 &&
        I(ledger,"currentInputs")==76 && I(ledger,"admittedSourceDeltas")==3 && I(ledger,"freshBinaryIdentities")==7 &&
        I(ledger,"statisticsPassed")==12 && I(ledger,"numericsPassed")==25 && I(ledger,"finiteCases")==1540 &&
        I(ledger,"exactCases")==672 && I(ledger,"orderedCases")==168 && I(ledger,"ownershipCases")==36 &&
        I(ledger,"legacySelfTests")==3 && B(ledger,"audit") && !B(ledger,"measurements") &&
        !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned combined verification receipt.");
    CheckReceipt(ledger,"RS525","MATH-RS525-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    var transitions=Arr(receipt["progress"]!,"transitions");
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        transitions.Length==1 && S(transitions[0],"id")=="M12-W02-C02-T1-V" &&
        S(transitions[0],"beforeState")=="ready" && S(transitions[0],"afterState")=="in-progress" &&
        !B(transitions[0],"completed"),"Verification activation lineage.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"verification-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Combined report identity.");
    var report=Read(reportPath);
    const string tool="tools/dw.tools.math.benchmarks";
    const string program=tool+"/Program.cs";
    const string statistics="src/projects/dw.tools.math.statistics/QuantileStatistics64.cs";
    const string numerics="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    const string statTests="tests/projects/dw.tools.math.statistics.tests";
    const string numTests="tests/projects/dw.tools.math.numerics.tests";
    const string historicalRoot="build/artifacts/m12-numerical-red-1deae41b2dfb";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string exactRoot="build/artifacts/m12-exact-quantile-integration-94c2ea5456c4";
    const string contiguousRoot="build/artifacts/m12-contiguous-access-integration-ae13b5d81062";
    const string outputRoot="build/artifacts/m12-output-allocation-integration-61c4a964a534";
    const string finitePath="build/artifacts/m12-quantile-selection-21bb62f5e999/comparison-report.json";
    const string exactSha="d1a728cdcdb874c99f2220af658fa4fe50b0752944bd7223fea8f2bf0016073e";
    const string contiguousSha="51ae884bc08b82682cc1d278e9f4b473b46b53fbada41184708b01494ab9c3f3";
    const string outputSha="e11b5d200880e7e2796011e47b140da3e21cc1e1dc938e9600d772c1e0e41bfe";
    const string exactReportSha="29ae64aa0f8f84f714a35c496b19d4565caec32e6a2dd37bb936f1f4606cb04e";
    const string contiguousReportSha="bae219f9ce98943693c107c61135d3518e6105cb9315c9532d46102328519a36";
    const string outputReportSha="6fef49c9189894b082cc8d59bb02cc3a66bb4b8c3b3799bd9843d5cb59aa83a0";
    const string driver="docs/engineering/ProbeM12IntegratedKernelsVerification.cs";
    const string protocol="docs/planning/decisions/m12-integrated-kernels-verification-rs525.md";
    Need(S(report,"sourceCommit")=="29c08e1edec98e2d791bd06a94a92ff6842dce4c" &&
        I(report,"schemaVersion")==1 && S(report,"sdk")=="11.0.100" && S(report,"tfm")=="net11.0" &&
        S(report,"configuration")=="Release" && B(report,"lockedRestore") && B(report,"auditEnabled") &&
        !B(report,"newMeasurements") && !B(report,"productionChanged") && !B(report,"publication") &&
        I(report,"focusedStatistics")==12 && I(report,"focusedNumerics")==25 &&
        S(report,"exactSourceSha256")==exactSha && S(report,"contiguousSourceSha256")==contiguousSha &&
        S(report,"outputSourceSha256")==outputSha && Hash(driver)==S(report,"driverSha256") &&
        Hash(protocol)==S(report,"protocolSha256"),"Combined report scope.");
    var references=new Dictionary<string,string>(StringComparer.Ordinal)
    {
        [Under(historicalRoot,"measurement-report.json")]="ba8d13bee162c19d82ce018fe0bcc0478df61ee33b827370c33dfdd81916cbaf",
        [Under(snapshotRoot,"source-snapshot.json")]="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e",
        [Under(exactRoot,"integration-report.json")]=exactReportSha,
        [Under(contiguousRoot,"integration-report.json")]=contiguousReportSha,
        [Under(outputRoot,"integration-report.json")]=outputReportSha,
        [finitePath]="7d48c0add2c86448369440ae9566a1598294945f46df516aa51c6a99beacffb1"
    };
    var projectedReferences=report["retainedReports"]!.AsObject().ToDictionary(
        x=>x.Key.Replace('\\','/'),x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
    Need(projectedReferences.Count==references.Count && references.All(x=>
        projectedReferences.TryGetValue(x.Key,out var value) && value==x.Value && Hash(x.Key)==value),"Pinned reference roster.");
    var historical=Read(Under(historicalRoot,"measurement-report.json"))["inputHashes"]!.AsObject();
    var snapshot=Read(Under(snapshotRoot,"source-snapshot.json"))["inputs"]!.AsObject();
    var exact=Read(Under(exactRoot,"integration-report.json"));
    var contiguous=Read(Under(contiguousRoot,"integration-report.json"));
    var output=Read(Under(outputRoot,"integration-report.json"));
    foreach(var integration in new[]{exact,contiguous,output})
        Need(B(integration,"lockedRestore") && B(integration,"auditEnabled") && !B(integration,"publication") &&
            S(integration,"sdk")=="11.0.100" && S(integration,"tfm")=="net11.0" && S(integration,"configuration")=="Release" &&
            S(integration,"candidateSourceSha256")==S(integration,"currentSourceSha256"),"Historical integration scope.");
    Need(S(exact,"currentSourceSha256")==exactSha && S(contiguous,"currentSourceSha256")==contiguousSha &&
        S(output,"currentSourceSha256")==outputSha && S(contiguous,"admittedExactSourceSha256")==exactSha &&
        S(contiguous,"integrationReferenceSha256")==exactReportSha && S(output,"admittedExactSourceSha256")==exactSha &&
        S(output,"admittedContiguousSourceSha256")==contiguousSha && S(output,"integrationReferenceSha256")==exactReportSha &&
        S(output,"contiguousReferenceSha256")==contiguousReportSha &&
        Hash(Under(exactRoot,statistics))==exactSha && Hash(Under(contiguousRoot,numerics))==contiguousSha &&
        Hash(Under(outputRoot,numerics))==outputSha,"Three admitted source deltas.");
    var exactInputs=exact["currentInputHashes"]!.AsObject();
    var contiguousInputs=contiguous["currentInputHashes"]!.AsObject();
    var outputInputs=output["currentInputHashes"]!.AsObject();
    Need(historical.Count==44 && exactInputs.Count==64 && contiguousInputs.Count==55 && outputInputs.Count==56 &&
        historical.ContainsKey(statistics) && historical.ContainsKey(numerics) && historical.ContainsKey(program) &&
        S(historical,statistics)!=exactSha && S(historical,numerics)!=contiguousSha && contiguousSha!=outputSha,
        "Historical graph sizes.");
    var expectedInputs=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var (path,node) in historical)
    {
        string previous=node!.GetValue<string>();
        string first=path==statistics?exactSha:previous;
        string second=path==numerics?contiguousSha:first;
        string final=path==numerics?outputSha:first;
        Need(Hash(Under(historicalRoot,path))==previous && S(exactInputs,path)==first &&
            S(contiguousInputs,path)==second && S(outputInputs,path)==final,"Historical source reconciliation "+path);
        expectedInputs.Add(path,final);
    }
    var statHistorical=snapshot.Where(x=>x.Key.StartsWith(statTests+"/",StringComparison.Ordinal)).ToArray();
    var numHistorical=snapshot.Where(x=>x.Key.StartsWith(numTests+"/",StringComparison.Ordinal)).ToArray();
    Need(statHistorical.Length==19 && numHistorical.Length==10,"Historical test input counts.");
    foreach(var (path,node) in statHistorical.Concat(numHistorical))
    {
        string expected=node!.GetValue<string>();
        var isStat=path.StartsWith(statTests+"/",StringComparison.Ordinal);
        Need(Hash(Under(snapshotRoot,path))==expected && S(isStat?exactInputs:outputInputs,path)==expected &&
            (isStat || S(contiguousInputs,path)==expected),"Historical test reconciliation "+path);
        expectedInputs.Add(path,expected);
    }
    const string exactTest=statTests+"/M12ExactQuantileSelectionIntegrationTests.cs";
    const string contiguousTest=numTests+"/M12ContiguousNumericalAccessIntegrationTests.cs";
    const string outputTest=numTests+"/M12NumericalOutputAllocationIntegrationTests.cs";
    foreach(var (path,workspace,prior) in new[]{(exactTest,exactRoot,exactInputs),(contiguousTest,contiguousRoot,contiguousInputs),(outputTest,outputRoot,outputInputs)})
    {
        string expected=S(prior,path);
        Need(Hash(Under(workspace,path))==expected,"Admitted test identity "+path);
        expectedInputs.Add(path,expected);
    }
    Need(expectedInputs.Count==76 && S(outputInputs,contiguousTest)==expectedInputs[contiguousTest],"Combined source roster size.");
    void CheckInputs(JsonObject candidate)
    {
        var roster=candidate["currentInputHashes"]!.AsObject();
        Need(roster.Count==expectedInputs.Count && roster.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs.Keys),
            "Combined input roster.");
        foreach(var (path,digest) in expectedInputs)
            Need(S(roster,path)==digest && Hash(path)==digest &&
                Hash(Under(root,path))==(path==program?S(candidate,"experimentProgramSha256"):digest),"Combined input "+path);
    }
    CheckInputs(report);
    foreach(var testRoot in new[]{statTests,numTests})
        foreach(var workspace in new[]{".",root})
        {
            var roster=Directory.EnumerateFiles(Under(workspace,testRoot),"*",SearchOption.AllDirectories)
                .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
                .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
            Need(roster.SetEquals(expectedInputs.Keys.Where(x=>x.StartsWith(testRoot+"/",StringComparison.Ordinal))),"Test input roster "+workspace+"/"+testRoot);
        }
    var finite=Read(finitePath);
    var expectedFixtures=new Dictionary<string,string>(StringComparer.Ordinal)
    {
        ["M12QuantileSelectionCorpus.cs"]=S(finite,"fixtureSha256"),
        ["M12ExactQuantileCorpus.cs"]=S(exact,"fixtureSha256"),
        ["M12GenericMathKernelCorpus.cs"]=S(output,"fixtureSha256"),
        ["M12NumericalOutputOwnershipCorpus.cs"]=S(output,"ownershipFixtureSha256")
    };
    var fixtures=report["fixtureHashes"]!.AsObject();
    Need(fixtures.Count==4 && fixtures.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedFixtures.Keys),"Four fixture roster.");
    foreach(var (file,digest) in expectedFixtures)
        Need(S(fixtures,file)==digest && Hash("docs/engineering/fixtures/"+file)==digest &&
            Hash(Under(root,tool+"/"+file))==digest,"Fixture identity "+file);
    var originalProgram=File.ReadAllText(program).Replace("\r\n","\n",StringComparison.Ordinal);
    const string startup="if (args is [\"--startup\"])";
    const string mode="""
if (args is ["--self-test-integrated-kernels"])
{
    M12QuantileSelectionCorpus.Check();
    M12ExactQuantileCorpus.Check();
    M12GenericMathKernelCorpus.Check();
    M12NumericalOutputOwnershipCorpus.Check();
    return;
}
""";
    Need(originalProgram.Split(startup,StringSplitOptions.None).Length==2 &&
        File.ReadAllText(Under(root,program)).Replace("\r\n","\n",StringComparison.Ordinal)==
            originalProgram.Replace(startup,mode+"\n"+startup,StringComparison.Ordinal) &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Exact isolated benchmark mode.");
    string[] assemblyNames=["dw.quantities","dw.tools.math.statistics","dw.tools.math.ir","dw.tools.math.numerics",
        "dw.tools.math.benchmarks","dw.tools.math.statistics.tests","dw.tools.math.numerics.tests"];
    string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
    void CheckBinaries(JsonObject candidate)
    {
        var binaries=candidate["binaryHashes"]!.AsObject();
        Need(binaries.Count==7 && binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblyNames),"Seven binary roster.");
        foreach(var name in assemblyNames)Need(Hash(Built(name,name))==S(binaries,name),"Producer "+name);
        foreach(var name in assemblyNames.Take(5))Need(Hash(Built("dw.tools.math.benchmarks",name))==S(binaries,name),"Benchmark consumer "+name);
        foreach(var name in new[]{"dw.quantities","dw.tools.math.statistics"})
            Need(Hash(Built("dw.tools.math.statistics.tests",name))==S(binaries,name),"Statistics consumer "+name);
        foreach(var name in new[]{"dw.quantities","dw.tools.math.ir","dw.tools.math.numerics"})
            Need(Hash(Built("dw.tools.math.numerics.tests",name))==S(binaries,name),"Numerics consumer "+name);
    }
    CheckBinaries(report);
    string[] ReadTests(string path,int count)
    {
        var trx=Xml(path);
        var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
        var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
            x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
        var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
        var names=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
            ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
        Need((int?)counters.Attribute("total")==count && (int?)counters.Attribute("executed")==count &&
            (int?)counters.Attribute("passed")==count && (int?)counters.Attribute("failed")==0 &&
            outcomes.Length==count && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
            names.Distinct(StringComparer.Ordinal).Count()==count,"Successful distinct TRX roster "+path);
        return names;
    }
    const string exactTrxSha="1ead50207b52c770f01257517157dfb5ab28ad6ede9400cdfe33caf4de8ec141";
    const string outputTrxSha="7d7a1809b77ac36fc3e0c884d1d5e5b1a259efc8b67ca69932bf0d245792e588";
    void CheckTests(JsonObject candidate)
    {
        var hashes=candidate["trxHashes"]!.AsObject();
        var rosters=candidate["testRosters"]!.AsObject();
        Need(hashes.Count==2 && rosters.Count==2,"TRX projection roster.");
        foreach(var (label,workspace,prior,hash,count) in new[]{
            ("statistics",exactRoot,exact,exactTrxSha,12),("numerics",outputRoot,output,outputTrxSha,25)})
        {
            string previous=Under(workspace,"test-results/focused.trx");
            string current=Under(root,"test-results/"+label+"/focused.trx");
            Need(Hash(previous)==hash && S(prior,"trxSha256")==hash && Hash(current)==S(hashes,label),"TRX identity "+label);
            var expected=ReadTests(previous,count);
            var actual=ReadTests(current,count);
            Need(expected.SequenceEqual(actual,StringComparer.Ordinal) &&
                actual.SequenceEqual(Arr(rosters,label).Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"Exact TRX parity "+label);
        }
    }
    CheckTests(report);
    string[] expectedOracles=[
        "MATH-RS502-QUANTILE-CORPUS|cases=1540|refusals=10|sha256=9606f7b61e6ced853a3339286a778c9d7c6689323044d794c50ebbee3acdb2c6|PASS",
        "MATH-RS506-EXACT-CORPUS|cases=672|controls=11|sha256=1af9a60fda4a99a77bf079ed265ce9a66d2a178784a85d5f0e132305a9878a56|PASS",
        "MATH-RS510-GENERIC-CORPUS|cases=168|refusals=39|sha256=37ae4ddd5c358cb2fa3882cf81302f64f7e007b12cfa4bbf510db8369eee864e|PASS",
        "MATH-RS518-OWNERSHIP-CORPUS|cases=36|refusals=6|controls=8|sha256=cb9a04d3e828f0c36a0693365de9871c0e9c2d51219a8684613f6130f649cc19|PASS"];
    Need(S(finite["oracles"]!,"baseline")==expectedOracles[0] &&
        S(exact,"oracle")==expectedOracles[1] && S(output,"oracle")==expectedOracles[2] &&
        S(output,"ownershipOracle")==expectedOracles[3],"Prior oracle identities.");
    void CheckOracles(JsonObject candidate)
    {
        Need(Arr(candidate,"oracles").Select(x=>x.GetValue<string>()).SequenceEqual(expectedOracles,StringComparer.Ordinal),
            "Four recorded corpus identities.");
        var selfTests=candidate["selfTests"]!.AsObject();
        Need(selfTests.Count==3,"Legacy self-test roster.");
        foreach(var (mode,marker) in new[]{
            ("--self-test-quantiles","MATH-QUANTILE-SELFTEST|workloads=9|signedZeroFixtures=4|refusalControls=11|enumerationControls=3|negativeControls=2|PASS"),
            ("--self-test-moments","MATH-MOMENTS-SELFTEST|workloads=6|checkpointBoundaries=6|refusalControls=9|negativeControls=2|PASS"),
            ("--self-test-numerical","MATH-NUMERICAL-SELFTEST|workloads=6|orderControls=4|signedZeroControls=3|refusalControls=10|negativeControls=2|PASS")})
            Need(S(selfTests,mode).Split('\n').Count(x=>x.TrimEnd('\r')==marker)==1,"Recorded legacy control "+mode);
    }
    CheckOracles(report);
    var wrongSource=report.DeepClone().AsObject();
    wrongSource["currentInputHashes"]![numerics]=contiguousSha;
    Reject(()=>CheckInputs(wrongSource),"altered-admitted-source","MATH-RS526");
    var wrongBinary=report.DeepClone().AsObject();
    wrongBinary["binaryHashes"]!["dw.tools.math.numerics"]=S(report["binaryHashes"]!,"dw.tools.math.statistics");
    Reject(()=>CheckBinaries(wrongBinary),"altered-binary-identity","MATH-RS526");
    var wrongTest=report.DeepClone().AsObject();
    wrongTest["testRosters"]!["statistics"]![0]="substituted";
    Reject(()=>CheckTests(wrongTest),"altered-test-roster","MATH-RS526");
    var wrongOracle=report.DeepClone().AsObject();
    wrongOracle["oracles"]![0]="substituted";
    Reject(()=>CheckOracles(wrongOracle),"altered-corpus-marker","MATH-RS526");
    var wrongDigest=(byte[])bytes.Clone();
    wrongDigest[0]^=1;
    Reject(()=>Need(Digest(wrongDigest)==S(ledger,"reportSha256"),"Altered report digest."),"altered-report-digest","MATH-RS526");
    Console.WriteLine("MATH-RS526-RETAINED-INTEGRATED-KERNELS|historicalInputs=44|historicalTestInputs=29|newTestFiles=3|currentInputs=76|admittedSourceDeltas=3|freshBinaryIdentities=7|statisticsPassed=12|numericsPassed=25|finiteCases=1540|exactCases=672|orderedCases=168|ownershipCases=36|legacySelfTests=3|negativeControls=5|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIrCanonicalBaseline()
{
    var ledger=Read("docs/engineering/m12-ir-canonical-evidence-rs530.json");
    Need(S(ledger,"sourceResultCommit")=="d6e9977115e2f00b25b34ff89421a965a7a36724" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS530/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs530-ir-canonical-baseline" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-ir-canonical-red-6fdf158f6990" && S(ledger,"reportSha256")=="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e" &&
        I(ledger,"reportBytes")==17206 && I(ledger,"inputs")==32 && I(ledger,"binaryIdentities")==3 &&
        I(ledger,"focusedPassed")==26 && I(ledger,"historicalFixtures")==5 && I(ledger,"canonicalCases")==13 &&
        I(ledger,"typedRefusals")==13 && I(ledger,"negativeControls")==3 && B(ledger,"audit") &&
        !B(ledger,"measurements") && !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned IR baseline receipt.");
    CheckReceipt(ledger,"RS530","MATH-RS530-",1,0,0);
    var markers=Arr(ledger,"markers").Select(x=>x.GetValue<string>()).ToArray();
    Need(markers.Length==30 && markers.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)) &&
        markers.Where(x=>x.StartsWith("MATH-RS530-NEGATIVE|",StringComparison.Ordinal)).SequenceEqual(new[]{
            "MATH-RS530-NEGATIVE|altered-canonical-bytes|PASS",
            "MATH-RS530-NEGATIVE|altered-semantic-hash|PASS",
            "MATH-RS530-NEGATIVE|altered-refusal-type|PASS"},StringComparer.Ordinal),"Delivered negative controls.");
    var receipt=Read(S(ledger,"reportPath"));
    var transitions=Arr(receipt["progress"]!,"transitions");
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        transitions.Length==3 && transitions.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal)
        .SetEquals(new[]{"M12-W02-C03","M12-W02-C03-T1","M12-W02-C03-T1-R"}) &&
        transitions.All(x=>S(x,"beforeState")=="ready" && S(x,"afterState")=="in-progress" && !B(x,"completed")),
        "C03 RED activation lineage.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"baseline-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained report identity.");
    var report=Read(reportPath);
    const string sourceCommit="db2085b26fcca8f466c9160f89c439c928e18449";
    const string sourceRoot="build/artifacts/m12-integrated-kernels-verification-b4075c45489d";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string sourceSha="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5";
    const string snapshotSha="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e";
    const string protocolPath="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string driverPath="docs/engineering/ProbeM12IrCanonicalBaseline.cs";
    const string priorPath="docs/engineering/m12-ir-replay-evidence-rs460.json";
    Need(I(report,"schemaVersion")==1 && S(report,"sourceCommit")==sourceCommit && S(report,"sdk")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" && B(report,"lockedRestore") &&
        B(report,"auditEnabled") && !B(report,"newMeasurements") && !B(report,"productionChanged") && !B(report,"publication") &&
        I(report,"focusedTests")==26 && I(report,"historicalFixtures")==5 && I(report,"canonicalCases")==13 &&
        I(report,"typedRefusals")==13 && I(report,"negativeControls")==3 && S(report,"sourceReferenceSha256")==sourceSha &&
        S(report,"testSnapshotSha256")==snapshotSha && Hash(protocolPath)==S(report,"protocolSha256") &&
        Hash(driverPath)==S(report,"driverSha256") && Hash(priorPath)==S(report,"historicalLedgerSha256"),"Retained scope.");
    var protocol=Read(protocolPath);
    Need(S(protocol,"sourceCommit")==sourceCommit && S(protocol,"sdk")=="11.0.100" && S(protocol,"tfm")=="net11.0" &&
        S(protocol,"configuration")=="Release" && I(protocol,"inputCount")==32 && I(protocol,"focusedTests")==26 &&
        I(protocol,"historicalFixtures")==5 && I(protocol,"literalFixtures")==13 && I(protocol,"typedRefusals")==13 &&
        I(protocol,"negativeControls")==3 && S(protocol["sourceReference"]!,"workspace")==sourceRoot &&
        S(protocol["sourceReference"]!,"sha256")==sourceSha && S(protocol["testSnapshot"]!,"workspace")==snapshotRoot &&
        S(protocol["testSnapshot"]!,"sha256")==snapshotSha,"Protocol scope.");
    var referencePath=Under(sourceRoot,"verification-report.json");
    var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
    Need(Hash(referencePath)==sourceSha && Hash(snapshotPath)==snapshotSha,"Pinned input references.");
    var reference=Read(referencePath);
    Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication") &&
        S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0","Verified combined graph scope.");
    const string quantities="src/projects/dw.quantities/";
    const string ir="src/projects/dw.tools.math.ir/";
    const string tests="tests/projects/dw.tools.math.ir.tests/";
    string[] roots=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
    var current=reference["currentInputHashes"]!.AsObject();
    var snapshot=Read(snapshotPath)["inputs"]!.AsObject();
    var expectedInputs=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var (path,node) in current)
        if(path.StartsWith(quantities,StringComparison.Ordinal) || path.StartsWith(ir,StringComparison.Ordinal) ||
            roots.Contains(path,StringComparer.Ordinal))
        {
            string digest=node!.GetValue<string>();
            Need(Hash(Under(sourceRoot,path))==digest,"Prior combined source "+path);
            expectedInputs.Add(path,digest);
        }
    Need(expectedInputs.Count==23 && expectedInputs.Keys.Count(x=>x.StartsWith(quantities,StringComparison.Ordinal))==11 &&
        expectedInputs.Keys.Count(x=>x.StartsWith(ir,StringComparison.Ordinal))==8 && roots.All(expectedInputs.ContainsKey),
        "Current product graph roster.");
    foreach(var (path,node) in snapshot.Where(x=>x.Key.StartsWith(tests,StringComparison.Ordinal)))
    {
        string digest=node!.GetValue<string>();
        Need(Hash(Under(snapshotRoot,path))==digest,"Historical test input "+path);
        expectedInputs.Add(path,digest);
    }
    Need(expectedInputs.Count==32 && expectedInputs.Keys.Count(x=>x.StartsWith(tests,StringComparison.Ordinal))==9,"32-input graph.");
    void CheckInputs(JsonNode candidate)
    {
        var roster=candidate["inputHashes"]!.AsObject();
        Need(roster.Count==32 && roster.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs.Keys),"Exact input roster.");
        foreach(var (path,digest) in expectedInputs)
            Need(S(roster,path)==digest && Hash(path)==digest && Hash(Under(root,path))==digest,"Current and isolated input "+path);
    }
    CheckInputs(report);
    foreach(var prefix in new[]{quantities,ir,tests})
        foreach(var workspace in new[]{".",root})
        {
            var files=Directory.EnumerateFiles(Under(workspace,prefix.TrimEnd('/')),"*",SearchOption.AllDirectories)
                .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
                .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
            Need(files.SetEquals(expectedInputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete input roster "+workspace+"/"+prefix);
        }
    Need(File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated build override.");
    string[] assemblyNames=["dw.quantities","dw.tools.math.ir","dw.tools.math.ir.tests"];
    string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
    void CheckBinaries(JsonNode candidate)
    {
        var binaries=candidate["binaryHashes"]!.AsObject();
        Need(binaries.Count==3 && binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblyNames),"Three binary roster.");
        foreach(var name in assemblyNames)Need(Hash(Built(name,name))==S(binaries,name),"Producer "+name);
        foreach(var name in assemblyNames.Take(2))Need(Hash(Built("dw.tools.math.ir.tests",name))==S(binaries,name),"Consumer "+name);
    }
    CheckBinaries(report);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(report,"trxSha256"),"Retained TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var names=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
        ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
    var expectedTests=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["M2W01C03Tests"]=["HugeCanonicalRationalRoundTripsWithoutDoubleOrDecimalLoss","ApproximateIeeeBitsPreserveNegativeZeroExactly","QuantitiesRoundTripCanonicalUnitEightDimensionsAndTemperature","InformationDimensionUsesEighthExponentAfterRoundTrip","BoundAndFreeSameLabelKeepDifferentStableIdentities","RationalExclusionAndExpressionRemainStructurallyIdentical","RectangularMatrixPreservesExactCellOrderAndValues","RepeatedCanonicalEncodingIsByteIdenticalUnderSamePolicy","UnsupportedVersionAndNonCanonicalRationalsAreNotAccepted","UnknownBindingIdentityDoesNotSilentlyChangeScope"],
        ["M2W01C03BoundaryTests"]=["UnrecognizedNodePropertyMustFailInsteadOfBeingIgnored","DuplicateKeysMustFailBothInEnvelopeAndNode","DuplicateOrUnknownAssumptionKeysMustFail","UnreferencedAssumptionSymbolMustBeRejected","ReferencedSymbolAssumptionsSurviveTheirIdentityAndDomain","SemanticStructuralHashExcludesPresentationOnlyLabels","SymbolDomainAndExactValuesAffectStructuralHash","HashesAreStableAcrossQualifiedCanonicalRoundTrip","OversizedExactNumeralAndJsonPayloadMustFailEarly","UnknownKindVersionAndNonfiniteBitsMustFail","MalformedJsonAndInvalidBoundSymbolAreNotAccepted"],
        ["M2W01C03BoundaryRedTests"]=["UnknownNodeFieldMustBeRefusedBeforeMaterialization","UnreferencedRestrictedSymbolMustNotBeAdmitted","DistinctVersionedHashContractsMustExist"],
        ["M2W01C03RedTests"]=["CanonicalExactIrJsonPublicCodecMustExist","PublicEncodeAndDecodeContractsMustBeInstalled"]
    };
    Need((int?)counters.Attribute("total")==26 && (int?)counters.Attribute("executed")==26 &&
        (int?)counters.Attribute("passed")==26 && (int?)counters.Attribute("failed")==0 && outcomes.Length==26 &&
        outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        names.SequenceEqual(expectedTests.SelectMany(x=>x.Value.Select(y=>x.Key+"."+y)).Order(StringComparer.Ordinal),StringComparer.Ordinal),
        "Independent exact 26-test roster.");
    void CheckTests(JsonNode candidate)=>Need(names.SequenceEqual(Arr(candidate,"testRoster").Select(x=>x.GetValue<string>()),
        StringComparer.Ordinal),"Recorded TRX roster.");
    CheckTests(report);
    var prior=Read(priorPath);
    Need(S(prior,"sourceResultCommit")=="e0e061327652b5ac457bdcbf9a8f0a414b23fbc0" &&
        S(prior,"reportPath")==".aura/workflow/reports/RS460/attempt-001.json" &&
        S(prior,"validationId")=="math-rs460-ir-replay-compatibility-focused" &&
        I(prior,"irFixtures")==5 && I(prior,"irDigests")==10 &&
        S(protocol["historicalReceipt"]!,"sourceResultCommit")==S(prior,"sourceResultCommit") &&
        S(protocol["historicalReceipt"]!,"path")==S(prior,"reportPath") &&
        S(protocol["historicalReceipt"]!,"validationId")==S(prior,"validationId"),"Historical oracle lineage.");
    var priorReport=Read(S(prior,"reportPath"));
    var priorValidation=Arr(priorReport,"validations").Single(x=>S(x,"Id")==S(prior,"validationId"));
    var oldMarkers=S(priorValidation,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS460-IR-GOLDEN|",StringComparison.Ordinal)).ToArray();
    Need(S(priorReport,"outcome")=="succeeded" && I(priorValidation,"ExitCode")==0 && oldMarkers.Length==5 &&
        oldMarkers.SequenceEqual(Arr(prior,"markers").Select(x=>x.GetValue<string>())
        .Where(x=>x.StartsWith("MATH-RS460-IR-GOLDEN|",StringComparison.Ordinal)),StringComparer.Ordinal),"Historical receipt projection.");
    string TextDigest(string value)=>Digest(System.Text.Encoding.UTF8.GetBytes(value));
    var literalGoldens=Arr(protocol,"goldens");
    string[] goldenNames=["rational","negative-zero","temperature","scope","restriction","positive-zero","min-subnormal",
        "negative-min-subnormal","max-finite","negative-max-finite","one","exact-zero","large-exact"];
    Need(literalGoldens.Select(x=>S(x,"name")).SequenceEqual(goldenNames,StringComparer.Ordinal) &&
        literalGoldens.Count(x=>B(x,"historical"))==5,"Exact literal roster.");
    void CheckGoldens(JsonNode candidate)
    {
        var rows=Arr(candidate,"goldens");
        Need(rows.Length==13,"Recorded golden roster.");
        for(int i=0;i<rows.Length;i++)
        {
            var literal=literalGoldens[i];
            var row=rows[i];
            string name=S(literal,"name"),json=S(literal,"json");
            Need(S(row,"name")==name && S(row,"json")==json && B(row,"historical")==B(literal,"historical"),
                "Literal canonical bytes "+name);
            // The pinned fixtures use only ASCII; independently omit the known passive label tokens.
            Need(json.All(c=>c<=127),"ASCII literal domain.");
            string semanticJson=json.Replace(",\"label\":\"x\"","",StringComparison.Ordinal);
            string semantic=TextDigest("math-ir/1-sha256\nsemantic-structural\n"+semanticJson);
            string presentation=TextDigest("math-ir/1-sha256\npresentation\n"+json);
            Need(S(row,"semanticSha256")==semantic && S(row,"presentationSha256")==presentation &&
                markers.Count(x=>x=="MATH-RS530-IR-GOLDEN|case="+name+"|semantic="+semantic+"|presentation="+presentation+"|PASS")==1,
                "Recomputed domain-separated digest "+name);
            if(B(literal,"historical"))
                Need(S(literal,"semanticSha256")==semantic && S(literal,"presentationSha256")==presentation &&
                    oldMarkers.Count(x=>x=="MATH-RS460-IR-GOLDEN|case="+name+"|semantic="+semantic+"|presentation="+presentation+"|PASS")==1,
                    "Historical exact hash parity "+name);
        }
    }
    CheckGoldens(report);
    var literalRefusals=Arr(protocol,"refusals");
    string[] refusalNames=["noncanonical-rational","duplicate-numerator","unsupported-version","unknown-field","unknown-kind","uppercase-bits",
        "short-bits","positive-infinity","quiet-nan","oversized-numeral","oversized-json","malformed-json","unreferenced-restriction"];
    Need(literalRefusals.Select(x=>S(x,"name")).SequenceEqual(refusalNames,StringComparer.Ordinal),"Exact refusal roster.");
    void CheckRefusals(JsonNode candidate)
    {
        var rows=Arr(candidate,"refusals");
        Need(rows.Length==13,"Recorded refusal roster.");
        for(int i=0;i<rows.Length;i++)
        {
            var literal=literalRefusals[i];
            var row=rows[i];
            string name=S(literal,"name"),exception=S(literal,"exception");
            string? parameter=literal["parameter"]?.GetValue<string>();
            string input=name switch
            {
                "oversized-numeral"=>"{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\""+new string('9',1025)+"\",\"denominator\":\"1\"}}",
                "oversized-json"=>new string('x',262145),
                _=>S(literal,"json")
            };
            Need(S(row,"name")==name && S(row,"exception")==exception && row["parameter"]?.GetValue<string>()==parameter &&
                S(row,"inputSha256")==TextDigest(input) && markers.Count(x=>x=="MATH-RS530-IR-REFUSAL|case="+name+
                    "|type="+exception+"|parameter="+(parameter??"none")+"|PASS")==1,"Authenticated refusal receipt "+name);
        }
    }
    CheckRefusals(report);
    var wrongInput=report.DeepClone().AsObject();
    wrongInput["inputHashes"]![expectedInputs.Keys.First()]=new string('0',64);
    Reject(()=>CheckInputs(wrongInput),"altered-source-identity","MATH-RS531");
    var wrongBinary=report.DeepClone().AsObject();
    wrongBinary["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);
    Reject(()=>CheckBinaries(wrongBinary),"altered-binary-identity","MATH-RS531");
    var wrongTests=report.DeepClone().AsObject();
    wrongTests["testRoster"]![0]="substituted";
    Reject(()=>CheckTests(wrongTests),"altered-test-roster","MATH-RS531");
    var wrongGolden=report.DeepClone().AsObject();
    wrongGolden["goldens"]![0]!["semanticSha256"]=new string('0',64);
    Reject(()=>CheckGoldens(wrongGolden),"altered-canonical-digest","MATH-RS531");
    var wrongRefusal=report.DeepClone().AsObject();
    wrongRefusal["refusals"]![0]!["exception"]="NotSupportedException";
    Reject(()=>CheckRefusals(wrongRefusal),"altered-refusal-type","MATH-RS531");
    var wrongBytes=(byte[])bytes.Clone();
    wrongBytes[0]^=1;
    Reject(()=>Need(Digest(wrongBytes)==S(ledger,"reportSha256"),"Altered report digest."),"altered-report-digest","MATH-RS531");
    Console.WriteLine("MATH-RS531-RETAINED-IR-CANONICAL-BASELINE|inputs=32|binaryIdentities=3|focusedPassed=26|historicalFixtures=5|canonicalCases=13|recomputedDigests=26|typedRefusals=13|historicalNegativeControls=3|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckCodecsBaseline()
{
    var ledger=Read("docs/engineering/m12-codecs-evidence-rs532.json");
    Need(S(ledger,"sourceResultCommit")=="1f7b743ea477a05395ec7c67d783fac74ee3c2c7" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS532/attempt-001.json" && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")=="math-rs532-codecs-baseline" && I(ledger,"attempt")==1 && B(ledger,"firstPass") &&
        S(ledger,"workspace")=="build/artifacts/m12-codecs-red-585714a508a3" && S(ledger,"reportSha256")=="20f868e96e3b1bd9b90767e4646cff478d4f18af34c8704ab230a6a495419025" &&
        I(ledger,"reportBytes")==34119 && I(ledger,"inputs")==52 && I(ledger,"binaryIdentities")==4 &&
        I(ledger,"focusedPassed")==350 && I(ledger,"classes")==16 && I(ledger,"canonicalRepresentations")==8 &&
        I(ledger,"typedRefusals")==5 && I(ledger,"negativeControls")==3 && B(ledger,"audit") &&
        !B(ledger,"measurements") && !B(ledger,"productionChanged") && !B(ledger,"publication"),"Pinned codec baseline receipt.");
    CheckReceipt(ledger,"RS532","MATH-RS532-",1,0,0);
    var markers=Arr(ledger,"markers").Select(x=>x.GetValue<string>()).ToArray();
    Need(markers.Length==17 && markers.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)) &&
        markers.Where(x=>x.StartsWith("MATH-RS532-NEGATIVE|",StringComparison.Ordinal)).SequenceEqual(new[]{
            "MATH-RS532-NEGATIVE|altered-latex|PASS","MATH-RS532-NEGATIVE|altered-xml|PASS",
            "MATH-RS532-NEGATIVE|altered-refusal-status|PASS"},StringComparer.Ordinal),"Delivered negative controls.");
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode") && I(receipt["priorInvocationFailures"]!,"count")==0 &&
        Arr(receipt["progress"]!,"transitions").Length==0 && B(receipt["contribution"]!["observed"]!,"mutationBoundaryClean"),
        "Unchanged C03 RED scope.");
    var root=S(ledger,"workspace");
    var reportPath=Under(root,"baseline-report.json");
    var bytes=File.ReadAllBytes(reportPath);
    Need(bytes.Length==I(ledger,"reportBytes") && Digest(bytes)==S(ledger,"reportSha256"),"Retained report identity.");
    var report=Read(reportPath);
    const string sourceCommit="9fbe1f334022ec5198c65a4b071e34647722f09c";
    const string sourceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
    const string sourceSha="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    const string snapshotSha="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e";
    const string protocolPath="docs/engineering/m12-codecs-protocol-rs532.json";
    const string driverPath="docs/engineering/ProbeM12CodecsBaseline.cs";
    Need(I(report,"schemaVersion")==1 && S(report,"sourceCommit")==sourceCommit && S(report,"sdk")=="11.0.100" &&
        S(report,"tfm")=="net11.0" && S(report,"configuration")=="Release" && B(report,"lockedRestore") &&
        B(report,"auditEnabled") && !B(report,"newMeasurements") && !B(report,"productionChanged") && !B(report,"publication") &&
        I(report,"focusedTests")==350 && I(report,"classes")==16 && I(report,"canonicalRepresentations")==8 &&
        I(report,"typedRefusals")==5 && I(report,"negativeControls")==3 && S(report,"sourceReferenceSha256")==sourceSha &&
        S(report,"testSnapshotSha256")==snapshotSha && Hash(protocolPath)==S(report,"protocolSha256") &&
        Hash(driverPath)==S(report,"driverSha256"),"Retained scope.");
    var protocol=Read(protocolPath);
    Need(S(protocol,"sourceCommit")==sourceCommit && S(protocol,"sdk")=="11.0.100" && S(protocol,"tfm")=="net11.0" &&
        S(protocol,"configuration")=="Release" && I(protocol,"inputCount")==52 && I(protocol,"focusedTests")==350 &&
        I(protocol,"negativeControls")==3 && S(protocol["sourceReference"]!,"workspace")==sourceRoot &&
        S(protocol["sourceReference"]!,"sha256")==sourceSha && S(protocol["testSnapshot"]!,"workspace")==snapshotRoot &&
        S(protocol["testSnapshot"]!,"sha256")==snapshotSha,"Protocol scope.");
    var referencePath=Under(sourceRoot,"baseline-report.json");
    var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
    Need(Hash(referencePath)==sourceSha && Hash(snapshotPath)==snapshotSha,"Pinned input references.");
    var reference=Read(referencePath);
    Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication") &&
        S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0","Verified IR graph scope.");
    const string quantities="src/projects/dw.quantities/";
    const string ir="src/projects/dw.tools.math.ir/";
    const string codecs="src/projects/dw.tools.math.codecs/";
    const string tests="tests/projects/dw.tools.math.codecs.tests/";
    string[] roots=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
    var current=reference["inputHashes"]!.AsObject();
    var snapshot=Read(snapshotPath)["inputs"]!.AsObject();
    var expectedInputs=new Dictionary<string,string>(StringComparer.Ordinal);
    foreach(var (path,node) in current)
        if(path.StartsWith(quantities,StringComparison.Ordinal) || path.StartsWith(ir,StringComparison.Ordinal) ||
            roots.Contains(path,StringComparer.Ordinal))
        {
            string digest=node!.GetValue<string>();
            Need(Hash(Under(sourceRoot,path))==digest,"Prior IR source "+path);
            expectedInputs.Add(path,digest);
        }
    Need(expectedInputs.Count==23 && expectedInputs.Keys.Count(x=>x.StartsWith(quantities,StringComparison.Ordinal))==11 &&
        expectedInputs.Keys.Count(x=>x.StartsWith(ir,StringComparison.Ordinal))==8 && roots.All(expectedInputs.ContainsKey),
        "Current IR/Quantities/build graph roster.");
    foreach(var (path,node) in snapshot.Where(x=>x.Key.StartsWith(codecs,StringComparison.Ordinal) || x.Key.StartsWith(tests,StringComparison.Ordinal)))
    {
        string digest=node!.GetValue<string>();
        Need(Hash(Under(snapshotRoot,path))==digest,"Historical codec input "+path);
        expectedInputs.Add(path,digest);
    }
    Need(expectedInputs.Count==52 && expectedInputs.Keys.Count(x=>x.StartsWith(codecs,StringComparison.Ordinal))==11 &&
        expectedInputs.Keys.Count(x=>x.StartsWith(tests,StringComparison.Ordinal))==18,"52-input graph.");
    void CheckInputs(JsonNode candidate)
    {
        var roster=candidate["inputHashes"]!.AsObject();
        Need(roster.Count==52 && roster.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs.Keys),"Exact input roster.");
        foreach(var (path,digest) in expectedInputs)
            Need(S(roster,path)==digest && Hash(path)==digest && Hash(Under(root,path))==digest,"Current and isolated input "+path);
    }
    CheckInputs(report);
    foreach(var prefix in new[]{quantities,ir,codecs,tests})
        foreach(var workspace in new[]{".",root})
        {
            var files=Directory.EnumerateFiles(Under(workspace,prefix.TrimEnd('/')),"*",SearchOption.AllDirectories)
                .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
                .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
            Need(files.SetEquals(expectedInputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete input roster "+workspace+"/"+prefix);
        }
    Need(File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated build override.");
    string[] assemblyNames=["dw.quantities","dw.tools.math.ir","dw.tools.math.codecs","dw.tools.math.codecs.tests"];
    string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
    void CheckBinaries(JsonNode candidate)
    {
        var binaries=candidate["binaryHashes"]!.AsObject();
        Need(binaries.Count==4 && binaries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblyNames),"Four binary roster.");
        foreach(var name in assemblyNames)Need(Hash(Built(name,name))==S(binaries,name),"Producer "+name);
        foreach(var name in assemblyNames.Take(3))Need(Hash(Built("dw.tools.math.codecs.tests",name))==S(binaries,name),"Consumer "+name);
    }
    CheckBinaries(report);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(report,"trxSha256"),"Retained TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var names=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
        ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
    var expectedClasses=new Dictionary<string,int>(StringComparer.Ordinal)
    {
        ["M5W01C01T1Tests"]=50,
        ["M5W01C01T2Tests"]=51,
        ["M5W01C02T1Tests"]=50,
        ["M5W01C02T2Tests"]=46,
        ["M5W01C03T1Tests"]=41,
        ["M5W01C03T2Tests"]=42,
        ["M5W01C04T1Tests"]=24,
        ["M5W01C04T2Tests"]=38,
        ["M5W01C01T1RedTests"]=1,
        ["M5W01C01T2RedTests"]=1,
        ["M5W01C02T1RedTests"]=1,
        ["M5W01C02T2RedTests"]=1,
        ["M5W01C03T1RedTests"]=1,
        ["M5W01C03T2RedTests"]=1,
        ["M5W01C04T1RedTests"]=1,
        ["M5W01C04T2RedTests"]=1
    };
    var classes=protocol["classes"]!.AsObject();
    Need(classes.Count==16 && expectedClasses.Count==16 && expectedClasses.Values.Sum()==350 &&
        expectedClasses.All(x=>I(classes,x.Key)==x.Value),"Pinned class counts.");
    var expectedTests=new List<string>();
    foreach(var (className,count) in expectedClasses)
    {
        string pinned=File.ReadAllText(Under(snapshotRoot,tests+className+".cs"));
        // Pinned M5 methods use non-parameterized TestMethod declarations.
        var methods=Regex.Matches(pinned,@"\[TestMethod\]\s*public void (\w+)\(").Select(x=>x.Groups[1].Value).ToArray();
        Need(methods.Length==count && methods.Distinct(StringComparer.Ordinal).Count()==count &&
            !pinned.Contains("[DataRow",StringComparison.Ordinal) && !pinned.Contains("[DynamicData",StringComparison.Ordinal),
            "Historical test declarations "+className);
        expectedTests.AddRange(methods.Select(x=>className+"."+x));
    }
    Need((int?)counters.Attribute("total")==350 && (int?)counters.Attribute("executed")==350 &&
        (int?)counters.Attribute("passed")==350 && (int?)counters.Attribute("failed")==0 && outcomes.Length==350 &&
        outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        names.Distinct(StringComparer.Ordinal).Count()==350 &&
        names.SequenceEqual(expectedTests.Order(StringComparer.Ordinal),StringComparer.Ordinal),"Independent exact 350-test roster.");
    void CheckTests(JsonNode candidate)=>Need(names.SequenceEqual(Arr(candidate,"testRoster").Select(x=>x.GetValue<string>()),
        StringComparer.Ordinal),"Recorded TRX roster.");
    CheckTests(report);
    Need(S(protocol,"halfJson")=="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"}}",
        "Independent exact half literal.");
    var goldens=protocol["goldens"]!.AsObject();
    string[] keys=["canonicalText","latex","contentMathMl","presentationMathMl","annotatedMathMl","omml","markdownInline","markdownBlock"];
    Need(goldens.Count==8 && goldens.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(keys),"Eight representation literal roster.");
    XElement ParseBounded(string text)
    {
        Need(text.Length is >0 and <=4096,"XML literal size.");
        using var source=new StringReader(text);
        using var xmlReader=XmlReader.Create(source,new XmlReaderSettings{
            DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=8192});
        return XElement.Load(xmlReader);
    }
    string TextDigest(string value)=>Digest(System.Text.Encoding.UTF8.GetBytes(value));
    void CheckRepresentations(JsonNode candidate)
    {
        var rows=candidate["representations"]!.AsObject();
        Need(rows.Count==8 && rows.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(keys),"Recorded representation roster.");
        foreach(var key in keys)
        {
            string expected=S(goldens,key),actual=S(rows,key);
            bool match=key is "contentMathMl" or "presentationMathMl" or "annotatedMathMl" or "omml"
                ?XNode.DeepEquals(ParseBounded(expected),ParseBounded(actual)):expected==actual;
            Need(match,"Independent representation "+key);
            Need(markers.Count(x=>x=="MATH-RS532-CODEC-GOLDEN|case="+key+"|sha256="+TextDigest(actual)+"|PASS")==1,
                "Recomputed raw serialization digest "+key);
        }
    }
    CheckRepresentations(report);
    var expectedRefusals=new Dictionary<string,string>(StringComparer.Ordinal)
    {
        ["noncanonicalFraction"]="NonCanonical",["ambiguousLatex"]="Ambiguous",["presentationOnly"]="PresentationAmbiguous",
        ["alteredOmml"]="IntegrityMismatch",["invalidMarkdownPlacement"]="Unsupported"
    };
    var refusals=protocol["refusals"]!.AsObject();
    Need(refusals.Count==5 && expectedRefusals.All(x=>S(refusals,x.Key)==x.Value),"Pinned refusal statuses.");
    void CheckRefusals(JsonNode candidate)
    {
        var rows=candidate["refusals"]!.AsObject();
        Need(rows.Count==5 && rows.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedRefusals.Keys),"Recorded refusal roster.");
        foreach(var (key,status) in expectedRefusals)
            Need(S(rows,key)==status && markers.Count(x=>x=="MATH-RS532-CODEC-REFUSAL|case="+key+"|status="+status+"|PASS")==1,
                "Authenticated refusal "+key);
    }
    CheckRefusals(report);
    var wrongInput=report.DeepClone().AsObject();
    wrongInput["inputHashes"]![expectedInputs.Keys.First()]=new string('0',64);
    Reject(()=>CheckInputs(wrongInput),"altered-source-identity","MATH-RS533");
    var wrongBinary=report.DeepClone().AsObject();
    wrongBinary["binaryHashes"]!["dw.tools.math.codecs"]=new string('0',64);
    Reject(()=>CheckBinaries(wrongBinary),"altered-binary-identity","MATH-RS533");
    var wrongTests=report.DeepClone().AsObject();
    wrongTests["testRoster"]![0]="substituted";
    Reject(()=>CheckTests(wrongTests),"altered-test-roster","MATH-RS533");
    var wrongText=report.DeepClone().AsObject();
    wrongText["representations"]!["latex"]="\\frac{1}{3}";
    Reject(()=>CheckRepresentations(wrongText),"altered-text-representation","MATH-RS533");
    var wrongXml=report.DeepClone().AsObject();
    wrongXml["representations"]!["omml"]=S(report["representations"]!,"omml").Replace(">2</m:t>",">9</m:t>",StringComparison.Ordinal);
    Reject(()=>CheckRepresentations(wrongXml),"altered-xml-representation","MATH-RS533");
    var wrongRefusal=report.DeepClone().AsObject();
    wrongRefusal["refusals"]!["ambiguousLatex"]="Admitted";
    Reject(()=>CheckRefusals(wrongRefusal),"altered-refusal-status","MATH-RS533");
    var wrongBytes=(byte[])bytes.Clone();
    wrongBytes[0]^=1;
    Reject(()=>Need(Digest(wrongBytes)==S(ledger,"reportSha256"),"Altered report digest."),"altered-report-digest","MATH-RS533");
    Console.WriteLine("MATH-RS533-RETAINED-CODECS-BASELINE|inputs=52|binaryIdentities=4|focusedPassed=350|classes=16|canonicalRepresentations=8|recomputedDigests=8|typedRefusals=5|historicalNegativeControls=3|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}


static void CheckSplitMix64Baseline()
{
    var ledger=Read("docs/engineering/m12-splitmix64-evidence-rs534.json");
    Need(S(ledger,"sourceResultCommit")=="bfc380731d42c881d1714777ae860fdbbbf2158e" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS534/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs534-splitmix64-baseline" &&
        S(ledger,"workspace")=="build/artifacts/m12-splitmix64-red-5040a22ac243" &&
        S(ledger,"reportSha256")=="7bfbb8e9c48553babc9d0d244316f6e3232faf3add930f0d0e9745ca9aa5a63c" &&
        I(ledger,"reportBytes")==38061,"Pinned RS534 authority.");
    CheckReceipt(ledger,"RS534","MATH-RS534-",1,0,0);
    var markers=Arr(ledger,"markers").Select(x=>x.GetValue<string>()).ToArray();
    Need(markers.Length==17 && markers.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)),"Delivered marker roster.");
    var root=S(ledger,"workspace");
    var path=Under(root,"baseline-report.json");
    var bytes=File.ReadAllBytes(path);
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==38061 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var r=Read(path);
    const string sourceRoot="build/artifacts/m12-integrated-kernels-verification-b4075c45489d";
    const string sourceHash="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5";
    const string protocolPath="docs/engineering/m12-splitmix64-protocol-rs534.json";
    const string driverPath="docs/engineering/ProbeM12SplitMix64Baseline.cs";
    Need(S(r,"sourceCommit")=="7cfb60a139bdd1de7f884584126c113107a42bf2" &&
        S(r,"sdk")=="11.0.100" && S(r,"tfm")=="net11.0" && S(r,"configuration")=="Release" &&
        B(r,"lockedRestore") && B(r,"auditEnabled") && !B(r,"newMeasurements") && !B(r,"productionChanged") &&
        !B(r,"publication") && S(r,"sourceReferenceSha256")==sourceHash &&
        Hash(protocolPath)==S(r,"protocolSha256") && Hash(driverPath)==S(r,"driverSha256"),"Retained scope.");
    var referencePath=Under(sourceRoot,"verification-report.json");
    Need(Hash(referencePath)==sourceHash,"Pinned graph.");
    var reference=Read(referencePath);
    Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication"),"Graph scope.");
    const string quantities="src/projects/dw.quantities/";
    const string statistics="src/projects/dw.tools.math.statistics/";
    const string tests="tests/projects/dw.tools.math.statistics.tests/";
    string[] roots=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
    var inputs=reference["currentInputHashes"]!.AsObject().Where(x=>x.Key.StartsWith(quantities,StringComparison.Ordinal) ||
        x.Key.StartsWith(statistics,StringComparison.Ordinal) || x.Key.StartsWith(tests,StringComparison.Ordinal) ||
        roots.Contains(x.Key,StringComparer.Ordinal)).ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
    Need(inputs.Count==46 && inputs.Keys.Count(x=>x.StartsWith(quantities,StringComparison.Ordinal))==11 &&
        inputs.Keys.Count(x=>x.StartsWith(statistics,StringComparison.Ordinal))==11 &&
        inputs.Keys.Count(x=>x.StartsWith(tests,StringComparison.Ordinal))==20 && roots.All(inputs.ContainsKey),"Input roster.");
    void CheckInputs(JsonNode candidate)
    {
        var recorded=candidate["inputHashes"]!.AsObject();
        Need(recorded.Count==46 && recorded.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(inputs.Keys),"Recorded inputs.");
        foreach(var (file,digest) in inputs)
            Need(S(recorded,file)==digest && Hash(file)==digest && Hash(Under(root,file))==digest &&
                Hash(Under(sourceRoot,file))==digest,"Source identity "+file);
    }
    CheckInputs(r);
    foreach(var prefix in new[]{quantities,statistics,tests})
        foreach(var workspace in new[]{".",root})
        {
            var files=Directory.EnumerateFiles(Under(workspace,prefix.TrimEnd('/')),"*",SearchOption.AllDirectories)
                .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
                .Select(x=>Path.GetRelativePath(workspace,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
            Need(files.SetEquals(inputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete source roster.");
        }
    Need(File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated override.");
    string[] assemblies=["dw.quantities","dw.tools.math.statistics","dw.tools.math.statistics.tests"];
    string Built(string a,string f)=>Under(root,"build/artifacts/bin/"+a+"/Release/net11.0/"+f+".dll");
    void CheckBinaries(JsonNode candidate)
    {
        var recorded=candidate["binaryHashes"]!.AsObject();
        Need(recorded.Count==3 && recorded.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(assemblies),"Binary roster.");
        foreach(var name in assemblies)Need(Hash(Built(name,name))==S(recorded,name),"Producer "+name);
        foreach(var name in assemblies.Take(2))Need(Hash(Built(assemblies[2],name))==S(recorded,name),"Consumer "+name);
    }
    CheckBinaries(r);
    var protocol=Read(protocolPath);
    var trxPath=Under(root,"test-results/focused.trx");
    Need(Hash(trxPath)==S(r,"trxSha256"),"TRX identity.");
    var trx=Xml(trxPath);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
    var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var names=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
        ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
    var expectedTests=new List<string>();
    var classes=protocol["classes"]!.AsObject();
    Need(classes.Count==5 && classes.Sum(x=>x.Value!.GetValue<int>())==73,"Class roster.");
    foreach(var (name,count) in classes)
    {
        var source=File.ReadAllText(Under(sourceRoot,tests+name+".cs"));
        var methods=Regex.Matches(source,@"\[TestMethod\]\s*public void (\w+)\(").Select(x=>x.Groups[1].Value).ToArray();
        Need(methods.Length==count!.GetValue<int>() && methods.Distinct(StringComparer.Ordinal).Count()==methods.Length,"Pinned tests.");
        expectedTests.AddRange(methods.Select(x=>name+"."+x));
    }
    Need((int?)counters.Attribute("total")==73 && (int?)counters.Attribute("executed")==73 &&
        (int?)counters.Attribute("passed")==73 && (int?)counters.Attribute("failed")==0 &&
        outcomes.Length==73 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
        names.SequenceEqual(expectedTests.Order(StringComparer.Ordinal),StringComparer.Ordinal),"Exact TRX roster.");
    void CheckTests(JsonNode candidate)=>Need(names.SequenceEqual(Arr(candidate,"testRoster").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),"Recorded tests.");
    CheckTests(r);
    static string Hex(ulong value)=>value.ToString("x16",System.Globalization.CultureInfo.InvariantCulture);
    static string Checkpoint(ulong seed,ulong counter)=>"splitmix64/v1|"+Hex(seed)+"|"+Hex(counter);
    // Independent unsigned modular arithmetic, not the baseline's BigInteger stream implementation.
    static ulong Raw(ulong seed,ulong counter)
    {
        unchecked
        {
            ulong z=seed+(counter+1)*0x9e3779b97f4a7c15UL;
            z=(z^(z>>30))*0xbf58476d1ce4e5b9UL;
            z=(z^(z>>27))*0x94d049bb133111ebUL;
            return z^(z>>31);
        }
    }
    ulong[] seeds=[0,1,42,ulong.MaxValue], starts=[0,100,1UL<<63,ulong.MaxValue-5];
    ulong[] bounds=[1,10,(1UL<<63)+1,ulong.MaxValue];
    int[] budgets=[1,4];
    var modulus=(UInt128)1<<64;
    (ulong? Value,ulong Consumed) Range(ulong seed,UInt128 width,int budget)
    {
        var threshold=modulus%width;
        for(int i=0;i<budget;i++)
        {
            UInt128 raw=Raw(seed,1UL+(ulong)i);
            if(raw>=threshold)return ((ulong)(raw%width),(ulong)(i+1));
        }
        return (null,(ulong)budget);
    }
    string RowsDigest(JsonNode candidate,string key)=>Digest(System.Text.Encoding.UTF8.GetBytes(candidate[key]!.ToJsonString()));
    void CheckVectors(JsonNode candidate)
    {
        var rows=Arr(candidate,"vectors");
        Need(rows.Length==16,"Vector roster.");
        int index=0;
        foreach(var seed in seeds)
        foreach(var start in starts)
        {
            var row=rows[index++];
            Need(S(row,"seed")==Hex(seed) && S(row,"startCounter")==Hex(start) &&
                S(row,"startCheckpoint")==Checkpoint(seed,start) && S(row,"endCheckpoint")==Checkpoint(seed,start+5),"Checkpoint identity.");
            var words=Arr(row,"words");var units=Arr(row,"unitBits");
            Need(words.Length==5 && units.Length==5,"Vector length.");
            for(ulong i=0;i<5;i++)
            {
                ulong raw=Raw(seed,start+i);
                double unit=(raw>>11)/9007199254740992d;
                Need(words[(int)i].GetValue<string>()==Hex(raw) &&
                    units[(int)i].GetValue<string>()==Hex(unchecked((ulong)BitConverter.DoubleToInt64Bits(unit))),"Independent stream and unit bits.");
            }
            if(start==0 && protocol["historicalVectors"]!.AsObject().TryGetPropertyValue(Hex(seed),out var prior))
                Need(JsonNode.DeepEquals(row["words"],prior),"Historical vector.");
        }
        Need(markers.Contains("MATH-RS534-RNG-VECTORS|vectors=16|rawWords=80|unitWords=80|historicalVectors=3|sha256="+RowsDigest(candidate,"vectors")+"|PASS",StringComparer.Ordinal),"Vector digest.");
    }
    CheckVectors(r);
    void CheckRanges(JsonNode candidate)
    {
        var bounded=Arr(candidate,"boundedCases");var signed=Arr(candidate,"signedCases");
        Need(bounded.Length==32 && signed.Length==16,"Range roster.");
        int index=0;
        foreach(var seed in seeds)
        foreach(var bound in bounds)
        foreach(var budget in budgets)
        {
            var row=bounded[index++];var expected=Range(seed,bound,budget);
            Need(S(row,"seed")==Hex(seed) && S(row,"startCounter")==Hex(1) && S(row,"bound")==Hex(bound) &&
                I(row,"budget")==budget && row["consumed"]!.GetValue<ulong>()==expected.Consumed &&
                (string?)row["result"]==(expected.Value is ulong value?Hex(value):null) &&
                S(row,"endCheckpoint")==Checkpoint(seed,1+expected.Consumed),"Independent bounded result.");
        }
        index=0;
        var signedRanges=protocol["signedRanges"]!.AsArray();
        Need(signedRanges.Count==4,"Signed range protocol.");
        foreach(var seed in seeds)
        foreach(var pair in signedRanges)
        {
            var lower=long.Parse(pair![0]!.GetValue<string>(),System.Globalization.CultureInfo.InvariantCulture);
            var upper=long.Parse(pair[1]!.GetValue<string>(),System.Globalization.CultureInfo.InvariantCulture);
            var row=signed[index++];var expected=Range(seed,(UInt128)((Int128)upper-lower+1),4);
            var result=expected.Value is ulong value?((long)((Int128)lower+value)).ToString(System.Globalization.CultureInfo.InvariantCulture):null;
            Need(S(row,"seed")==Hex(seed) && S(row,"startCounter")==Hex(1) &&
                S(row,"lower")==pair[0]!.GetValue<string>() && S(row,"upper")==pair[1]!.GetValue<string>() &&
                I(row,"budget")==4 && row["consumed"]!.GetValue<ulong>()==expected.Consumed &&
                (string?)row["result"]==result && S(row,"endCheckpoint")==Checkpoint(seed,1+expected.Consumed),"Independent signed result.");
        }
        Need(markers.Contains("MATH-RS534-RNG-RANGES|boundedCases=32|signedCases=16|boundedSha256="+RowsDigest(candidate,"boundedCases")+
            "|signedSha256="+RowsDigest(candidate,"signedCases")+"|PASS",StringComparer.Ordinal),"Range digests.");
    }
    CheckRanges(r);
    void CheckRefusals(JsonNode candidate)
    {
        var rows=Arr(candidate,"refusals");
        Need(rows.Length==10 && rows.Select(x=>S(x,"name")).Distinct(StringComparer.Ordinal).Count()==10,"Refusal roster.");
        foreach(var row in rows)
        {
            var name=S(row,"name");
            Need(markers.Contains("MATH-RS534-RNG-REFUSAL|case="+name+"|type="+S(row,"type")+"|parameter="+((string?)row["parameter"]??"none")+"|PASS",StringComparer.Ordinal),"Refusal marker.");
            string? expected=name switch
            {
                "zero-bound" or "zero-budget" or "reversed-range" or "signed-zero-budget"=>Checkpoint(42,0),
                "exhausted-word" or "exhausted-unit"=>Checkpoint(42,ulong.MaxValue),
                _=>null
            };
            Need((string?)row["checkpoint"]==expected,"Refusal checkpoint.");
        }
        Need(markers.Count(x=>x.StartsWith("MATH-RS534-NEGATIVE|",StringComparison.Ordinal))==4,"Historical corruption controls.");
    }
    CheckRefusals(r);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS535 negative control accepted.");
    }
    var wrong=r.DeepClone();wrong["inputHashes"]!["global.json"]=new string('0',64);Reject(()=>CheckInputs(wrong));
    wrong=r.DeepClone();wrong["binaryHashes"]![assemblies[0]]=new string('0',64);Reject(()=>CheckBinaries(wrong));
    wrong=r.DeepClone();wrong["testRoster"]![0]="substituted";Reject(()=>CheckTests(wrong));
    wrong=r.DeepClone();wrong["vectors"]![0]!["words"]![0]="0000000000000000";Reject(()=>CheckVectors(wrong));
    wrong=r.DeepClone();wrong["vectors"]![0]!["endCheckpoint"]="substituted";Reject(()=>CheckVectors(wrong));
    wrong=r.DeepClone();wrong["boundedCases"]![0]!["result"]="ffffffffffffffff";Reject(()=>CheckRanges(wrong));
    wrong=r.DeepClone();wrong["refusals"]![0]!["type"]="FormatException";Reject(()=>CheckRefusals(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS535-RETAINED-SPLITMIX64-BASELINE|inputs=46|binaryIdentities=3|focusedPassed=73|classes=5|vectors=16|rawWords=80|unitWords=80|boundedCases=32|signedCases=16|typedRefusals=10|historicalNegativeControls=4|negativeControls=8|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}


static void CheckStableSdkFeatures()
{
    var ledger=Read("docs/engineering/m12-sdk-feature-evidence-rs536.json");
    Need(S(ledger,"sourceResultCommit")=="078f375ddab548b48b0504637959543e01b92c56" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS536/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs536-stable-sdk-features" &&
        S(ledger,"workspace")=="build/artifacts/m12-sdk-feature-red-25dfff2b2736" &&
        S(ledger,"reportSha256")=="cc84a51657847dd2b60f980ea5385f0c60756603b413baf015df0d75d6a9a4b8" &&
        I(ledger,"reportBytes")==7869,"Pinned SDK evidence.");
    CheckReceipt(ledger,"RS536","MATH-RS536-",1,0,0);
    var markers=Arr(ledger,"markers").Select(x=>x.GetValue<string>()).ToArray();
    Need(markers.Length==9,"Delivered marker roster.");
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"feature-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==7869 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report identity.");
    CheckDigest(bytes);
    var report=Read(Under(root,"feature-report.json"));
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && B(candidate,"lockedRestore") && B(candidate,"auditEnabled") &&
            S(candidate,"packageSources")=="empty-no-external-dependencies" &&
            !B(candidate,"productionChanged") && !B(candidate,"publication"),"Stable SDK scope.");
    }
    CheckScope(report);
    Need(Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated toolchain identity.");
    var global=Read(Under(root,"global.json"))["sdk"]!;
    Need(S(global,"version")=="11.0.100" && S(global,"rollForward")=="disable" && !B(global,"allowPrerelease"),"Stable SDK pin.");
    var lockFile=Read(Under(root,"packages.lock.json"));
    Need(lockFile["dependencies"]!["net11.0"]!.AsObject().Count==0,"No external packages.");
    string[] ids=["control","union-syntax-candidate","closed-hierarchy-candidate","decimal-complex","source-generated-json","ieee-representation","random-api-inventory","negative-control"];
    string[] statuses=["compiled-and-ran","compiled-and-ran","candidate-syntax-rejected","compiled-and-ran","compiled-and-ran","compiled-and-ran","compiled-and-ran","negative-rejected"];
    string[] expectedCodes=["","","CS9384","","","","","CS1029"];
    bool[] required=[true,false,false,true,true,true,true,false];
    var source=File.ReadAllText("docs/engineering/ProbeM12StableSdkFeatures.cs");
    // Match the exact single-line C# literals in the admitted driver, decoding their JSON-compatible escapes.
    var declarations=Regex.Matches(source,@"(?m)^\s*\(""([^""]+)"",(true|false),(""(?:\\.|[^""\\])*"")\)[,]?\s*$");
    Need(declarations.Count==8,"Pinned candidate source roster.");
    void CheckCases(JsonNode candidate)
    {
        var rows=Arr(candidate,"cases");
        Need(rows.Length==8,"Case roster.");
        for(int i=0;i<ids.Length;i++)
        {
            var row=rows[i];var declaration=declarations[i];
            Need(S(row,"Id")==ids[i] && declaration.Groups[1].Value==ids[i] &&
                B(row,"Required")==required[i] && declaration.Groups[2].Value==(required[i]?"true":"false") &&
                S(row,"Source")==System.Text.Json.JsonSerializer.Deserialize<string>(declaration.Groups[3].Value) &&
                S(row,"status")==statuses[i],"Case identity "+ids[i]);
            var codes=Arr(row,"codes").Select(x=>x.GetValue<string>()).ToArray();
            var build=S(row,"buildOutput");var runtime=S(row,"runtimeOutput");
            var observed=Regex.Matches(build,@"\berror (CS\d{4})\b").Select(m=>m.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToArray();
            Need(codes.SequenceEqual(observed,StringComparer.Ordinal) && string.Join(",",codes)==expectedCodes[i] &&
                markers.Contains("MATH-RS536-SDK-FEATURE|case="+ids[i]+"|status="+statuses[i]+"|diagnostics="+expectedCodes[i]+"|PASS",StringComparer.Ordinal),
                "Compiler observation "+ids[i]);
            if(statuses[i]=="compiled-and-ran")
                Need(runtime.Split('\n').Count(x=>x.Trim()=="FEATURE-PASS")==1,"Runtime marker "+ids[i]);
            else
                Need(runtime.Length==0,"Rejected candidate was not run.");
            if(ids[i]=="random-api-inventory")
            {
                var api=runtime.Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("RANDOM-API|",StringComparison.Ordinal)).ToArray();
                Need(api.Length>0 && api.SequenceEqual(api.Order(StringComparer.Ordinal),StringComparer.Ordinal) &&
                    api.Any(x=>x.Contains("Next(",StringComparison.Ordinal)) &&
                    api.Any(x=>x.Contains("Shuffle",StringComparison.Ordinal)),"Random API inventory.");
            }
        }
    }
    CheckCases(report);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS537 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["sdk"]="11.0.101";Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["cases"]![1]!["Source"]="substituted";Reject(()=>CheckCases(wrong));
    wrong=report.DeepClone();wrong["cases"]![2]!["status"]="compiled-and-ran";Reject(()=>CheckCases(wrong));
    wrong=report.DeepClone();wrong["cases"]![7]!["codes"]![0]="CS0000";Reject(()=>CheckCases(wrong));
    wrong=report.DeepClone();wrong["cases"]![0]!["runtimeOutput"]="";Reject(()=>CheckCases(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS537-RETAINED-SDK-FEATURES|cases=8|compiledAndRan=6|candidateRejected=1|historicalNegativeControls=1|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}


static void CheckUnionRepresentation()
{
    var ledger=Read("docs/engineering/m12-union-evidence-rs539.json");
    Need(S(ledger,"sourceResultCommit")=="edba4fef331d5c1a002adaf469d871b8cd8e3b23" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS539/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs539-union-scalar-feasibility" &&
        S(ledger,"workspace")=="build/artifacts/m12-union-green-4b4018a8fd0f" &&
        S(ledger,"reportSha256")=="0027148f27a3d7af528ef0354623fa3e62db3355f861f24a8c09b983f3566c26","Pinned union ledger.");
    CheckReceipt(ledger,"RS539","MATH-RS539-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"union-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length>0 && candidate.Length<=1048576 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"union-report.json"));
    const string fixture="docs/engineering/fixtures/M12UnionRepresentationCorpus.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    void CheckReport(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"disposition")=="feasible-subset" &&
            I(candidate,"buildExit")==0 && !B(candidate,"productionChanged") && !B(candidate,"measurements") &&
            !B(candidate,"publication"),"Union report scope.");
        Need(S(candidate,"runtimeOutput").Split('\n').Count(x=>x.Trim()=="MATH-RS539-UNION-CORPUS|scalarCases=10|negativeControls=3|PASS")==1,
            "Retained runtime observation.");
        Need(!Regex.IsMatch(S(candidate,"buildOutput"),@"\berror (?:CS|MSB|NETSDK|NU)\d+"),"Unexpected build error.");
    }
    CheckReport(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty dependency lock.");
    var source=File.ReadAllText(fixture);
    Need(source.Contains("internal union Scalar(Exact, Binary);",StringComparison.Ordinal) &&
        source.Contains("Exact e=>",StringComparison.Ordinal) && source.Contains("Binary b=>",StringComparison.Ordinal) &&
        source.Contains("Reject(()=>Encode(default));",StringComparison.Ordinal) &&
        source.Contains("double.NaN",StringComparison.Ordinal) && source.Contains("double.PositiveInfinity",StringComparison.Ordinal),
        "Bounded union fixture shape.");
    var rows=Arr(Read(corpus),"goldens").Select(x=>ReadScalar(S(x,"json"))).Where(x=>S(x,"kind") is "exact" or "binary64").ToArray();
    static JsonNode ReadScalar(string json)=>JsonNode.Parse(json)!["root"]!;
    Need(rows.Length==10 && rows.Count(x=>S(x,"kind")=="exact")==3 &&
        rows.Count(x=>S(x,"kind")=="binary64")==7,"Exact scalar roster.");
    foreach(var row in rows)
    {
        if(S(row,"kind")=="exact")
        {
            var n=System.Numerics.BigInteger.Parse(S(row,"numerator"),System.Globalization.CultureInfo.InvariantCulture);
            var d=System.Numerics.BigInteger.Parse(S(row,"denominator"),System.Globalization.CultureInfo.InvariantCulture);
            Need(d>0 && System.Numerics.BigInteger.GreatestCommonDivisor(System.Numerics.BigInteger.Abs(n),d)==1,"Canonical rational.");
        }
        else
        {
            string bits=S(row,"bits");
            Need(bits.Length==16 && Regex.IsMatch(bits,@"\A[0-9a-f]{16}\z") &&
                double.IsFinite(BitConverter.Int64BitsToDouble(unchecked((long)ulong.Parse(bits,System.Globalization.NumberStyles.AllowHexSpecifier,System.Globalization.CultureInfo.InvariantCulture)))),"Finite binary64 fixture.");
        }
    }
    Need(rows.Any(x=>(string?)x["bits"]=="8000000000000000") &&
        rows.Any(x=>(string?)x["bits"]=="0000000000000001"),"Signed zero and subnormal.");
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS540 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["fixtureSha256"]=new string('0',64);Reject(()=>CheckReport(wrong));
    wrong=report.DeepClone();wrong["disposition"]="candidate-compile-rejected";Reject(()=>CheckReport(wrong));
    wrong=report.DeepClone();wrong["runtimeOutput"]="";Reject(()=>CheckReport(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS540-RETAINED-UNION|scalarCases=10|historicalNegativeControls=3|negativeControls=4|disposition=feasible-subset|rebuild=false|replay=false|measurements=false|productionChanged=false|publication=false|PASS");
}


static void CheckUnionComparison()
{
    var ledger=Read("docs/engineering/m12-union-comparison-evidence-rs541.json");
    Need(S(ledger,"sourceResultCommit")=="56be66b17d99fa57c52aab11737cf044c75f2196" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS541/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs541-union-comparison" &&
        S(ledger,"workspace")=="build/artifacts/m12-union-comparison-b7e20f2abae7" &&
        S(ledger,"reportSha256")=="cf1356245a22d519451434c02c08a4123f5fd5f327b2625e95c19290fe5f7461" &&
        I(ledger,"reportBytes")==44154,"Pinned comparison ledger.");
    CheckReceipt(ledger,"RS541","MATH-RS541-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"comparison-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==44154 && Digest(candidate)==S(ledger,"reportSha256"),"Comparison report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"comparison-report.json"));
    const string fixture="docs/engineering/fixtures/M12UnionComparisonCorpus.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && !B(candidate,"productionChanged") &&
            !B(candidate,"publication"),"Comparison scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Binary roster.");
        foreach(var name in binaries)
        {
            string expected=S(reference["binaryHashes"]!,name);
            Need(S(identities,name)==expected &&
                Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==expected &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Binary identity "+name);
        }
    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated inputs.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var goldens=Arr(Read(corpus),"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"),Node:JsonNode.Parse(S(x,"json"))!["root"]!))
        .Where(x=>S(x.Node,"kind") is "exact" or "binary64").ToArray();
    Need(goldens.Length==10 && goldens.Count(x=>S(x.Node,"kind")=="exact")==3,"Canonical roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    long expectedWord=0,expectedLength=0;
    foreach(var item in goldens)
    {
        long word=S(item.Node,"kind")=="exact"
            ?System.Numerics.BigInteger.Parse(S(item.Node,"numerator"),System.Globalization.CultureInfo.InvariantCulture).Sign
            :unchecked((long)ulong.Parse(S(item.Node,"bits"),System.Globalization.NumberStyles.AllowHexSpecifier,System.Globalization.CultureInfo.InvariantCulture));
        expectedWord=unchecked(expectedWord+word*200);
        expectedLength+=item.Json.Length*200L;
    }
    string[] workloads=["construct","dispatch","encode"];
    var measures=new List<(int Launch,string Workload,int Batch,string Variant,double Ns,double Bytes)>();
    void CheckObservations(JsonNode candidate,bool retain)
    {
        var launches=Arr(candidate,"launches");
        Need(launches.Length==3,"Launch roster.");
        for(int launch=0;launch<3;launch++)
        {
            var row=launches[launch];long frequency=row["frequency"]!.GetValue<long>();
            Need(I(row,"launch")==launch && I(row,"scalarCases")==10 && I(row,"refusals")==4 && frequency>0,"Launch identity.");
            var cases=Arr(row,"cases");
            Need(cases.Length==10,"Case roster.");
            for(int i=0;i<10;i++)
            {
                var item=goldens[i];var observed=cases[i];
                Need(S(observed,"name")==item.Name && S(observed,"json")==item.Json &&
                    S(observed,"semantic")==DomainDigest("semantic-structural",item.Json) &&
                    S(observed,"presentation")==DomainDigest("presentation",item.Json),"Scalar bytes and hashes.");
            }
            var samples=Arr(row,"samples");
            Need(samples.Length==42,"Sample roster.");
            int index=0;
            foreach(var workload in workloads)
            for(int batch=0;batch<7;batch++)
            foreach(var variant in (launch+batch)%2==0?new[]{"record","union"}:new[]{"union","record"})
            {
                var sample=samples[index++];
                long ticks=sample["ticks"]!.GetValue<long>(),allocated=sample["allocated"]!.GetValue<long>();
                long checksum=sample["checksum"]!.GetValue<long>();
                Need(S(sample,"workload")==workload && I(sample,"batch")==batch && S(sample,"variant")==variant &&
                    I(sample,"operations")==2000 && ticks>0 && allocated>=0 &&
                    checksum==(workload=="encode"?expectedLength:expectedWord),"Exact sample identity and independent checksum.");
                if(retain)measures.Add((launch,workload,batch,variant,ticks*1e9/frequency/2000,allocated/2000d));
            }
        }
    }
    CheckObservations(report,true);
    Need(measures.Count==126,"Complete measurement roster.");
    static double Median(IEnumerable<double> values)
    {
        var sorted=values.Order().ToArray();
        if(sorted.Length==0)throw new InvalidDataException("Empty median.");
        return sorted.Length%2==1?sorted[sorted.Length/2]:(sorted[sorted.Length/2-1]+sorted[sorted.Length/2])/2;
    }
    bool gain=false,nonRegression=true;
    foreach(var workload in workloads)
    {
        var record=measures.Where(x=>x.Workload==workload && x.Variant=="record").ToArray();
        var union=measures.Where(x=>x.Workload==workload && x.Variant=="union").ToArray();
        Need(record.Length==21 && union.Length==21,"Paired roster.");
        double recordBytes=Median(record.Select(x=>x.Bytes)),unionBytes=Median(union.Select(x=>x.Bytes));
        double recordNs=Median(record.Select(x=>x.Ns)),unionNs=Median(union.Select(x=>x.Ns));
        double ratio=Median(record.Select(x=>union.Single(y=>y.Launch==x.Launch && y.Batch==x.Batch).Ns/x.Ns));
        Need(double.IsFinite(ratio) && ratio>0,"Finite paired ratio.");
        if(workload!="encode")
        {
            gain|=(recordBytes>0 && unionBytes<=recordBytes*0.75) || ratio<=0.8;
            nonRegression&=unionBytes<=recordBytes && ratio<=1.15;
        }
        Console.WriteLine(FormattableString.Invariant($"MATH-RS542-UNION-MEASURE|workload={workload}|recordMedianNs={recordNs:R}|unionMedianNs={unionNs:R}|recordMedianBytes={recordBytes:R}|unionMedianBytes={unionBytes:R}|pairedMedianRatio={ratio:R}|diagnosticOnly={(workload=="encode"?"true":"false")}|PASS"));
    }
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS542 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["launches"]![0]!["cases"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong,false));
    wrong=report.DeepClone();wrong["launches"]![0]!["samples"]![0]!["checksum"]=123L;Reject(()=>CheckObservations(wrong,false));
    wrong=report.DeepClone();wrong["launches"]![0]!["samples"]![0]!["ticks"]=0L;Reject(()=>CheckObservations(wrong,false));
    wrong=report.DeepClone();wrong["launches"]![0]!["samples"]![0]!["variant"]="invalid";Reject(()=>CheckObservations(wrong,false));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS542-RETAINED-UNION-COMPARISON|launches=3|scalarCasesPerLaunch=10|samples=126|negativeControls=6|diagnosticEligibility="+(gain&&nonRegression?"eligible":"ineligible")+"|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}


static void CheckSourceGeneratedJson()
{
    var ledger=Read("docs/engineering/m12-source-generated-json-evidence-rs543.json");
    Need(S(ledger,"sourceResultCommit")=="409f73c41c98c314aaa4f86523c870174ffcab05" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS543/attempt-003.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs543-source-generated-json" &&
        S(ledger,"workspace")=="build/artifacts/m12-source-generated-json-4ae68e1b59e0" &&
        S(ledger,"reportSha256")=="c68c8d809739a9a71c1a905dcf80416eebe969f8f1eadd6325ec7933efe76e5e" &&
        I(ledger,"reportBytes")==10571,"Pinned generated JSON ledger.");
    CheckReceipt(ledger,"RS543","MATH-RS543-",3,0,2);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"json-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==10571 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"json-report.json"));
    const string fixture="docs/engineering/fixtures/M12SourceGeneratedJsonCorpus.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && !B(candidate,"productionChanged") &&
            !B(candidate,"measurements") && !B(candidate,"publication"),"Generated JSON scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Binary roster.");
        foreach(var name in binaries)
        {
            string expected=S(reference["binaryHashes"]!,name);
            Need(S(identities,name)==expected &&
                Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==expected &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Binary identity "+name);
        }
    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var protocol=Read(corpus);
    var expectedGoldens=Arr(protocol,"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"))).ToList();
    expectedGoldens.Add(("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}"));
    expectedGoldens.Add(("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}"));
    var expectedRefusals=Arr(protocol,"refusals").Select(x=>(Name:S(x,"name"),Type:S(x,"exception"),Parameter:(string?)x["parameter"])).ToList();
    expectedRefusals.Add(("mixed-matrix","ArgumentException","elements"));
    Need(expectedGoldens.Count==15 && expectedRefusals.Count==14,"Independent corpus roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    static void RemoveLabels(JsonNode? node)
    {
        if(node is JsonObject obj)
        {
            if((string?)obj["kind"]=="symbol")obj.Remove("label");
            foreach(var pair in obj.ToArray())RemoveLabels(pair.Value);
        }
        else if(node is JsonArray array)foreach(var child in array)RemoveLabels(child);
    }
    void CheckObservations(JsonNode candidate)
    {
        var observation=candidate["observation"]!;
        var goldens=Arr(observation,"goldens");var refusals=Arr(observation,"refusals");
        Need(goldens.Length==15 && refusals.Length==14 && I(observation,"negativeControls")==3,"Observation roster.");
        for(int i=0;i<15;i++)
        {
            var expected=expectedGoldens[i];var observed=goldens[i];
            var semantic=JsonNode.Parse(expected.Json)!;RemoveLabels(semantic);
            Need(S(observed,"name")==expected.Name && S(observed,"json")==expected.Json &&
                S(observed,"semantic")==DomainDigest("semantic-structural",semantic.ToJsonString()) &&
                S(observed,"presentation")==DomainDigest("presentation",expected.Json),"Canonical bytes and domain hashes "+expected.Name);
        }
        for(int i=0;i<14;i++)
        {
            var expected=expectedRefusals[i];var observed=refusals[i];
            Need(S(observed,"name")==expected.Name && S(observed,"type")==expected.Type &&
                observed.AsObject().ContainsKey("parameter") && (string?)observed["parameter"]==expected.Parameter,"Typed refusal "+expected.Name);
        }
    }
    CheckObservations(report);
    var source=File.ReadAllText(fixture);
    Need(source.Contains("[JsonSerializable(typeof(WireEnvelope))]",StringComparison.Ordinal) &&
        source.Contains("JsonSerializer.Serialize(envelope,ProbeContext.Default.WireEnvelope)",StringComparison.Ordinal) &&
        source.Contains("JsonSerializer.Deserialize(json,ProbeContext.Default.WireEnvelope)",StringComparison.Ordinal) &&
        source.Contains("var admitted=IrCanonicalJsonCodec.Decode(json);",StringComparison.Ordinal) &&
        source.Contains("expected==\"JsonException\"?error is JsonException",StringComparison.Ordinal),"Generated envelope and historical guard scope.");
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS544 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["json"]="{}";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["presentation"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["refusals"]![13]!["type"]="JsonException";Reject(()=>CheckObservations(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS544-RETAINED-SOURCE-GENERATED-JSON|goldens=15|recomputedDigests=30|refusals=14|historicalNegativeControls=3|negativeControls=6|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckDirectGeneratedJson()
{
    var ledger=Read("docs/engineering/m12-direct-generated-json-evidence-rs545.json");
    Need(S(ledger,"sourceResultCommit")=="30f108635b0e1a9b37668d6cda914d8b3b7c87db" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS545/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs545-direct-generated-json" &&
        S(ledger,"workspace")=="build/artifacts/m12-direct-generated-json-62485f3cc8e6" &&
        S(ledger,"reportSha256")=="09816139b8be4a4a787c91739da23c31f8dd618606988c5099499fe1ceed82c9" &&
        I(ledger,"reportBytes")==10600,"Pinned generated JSON ledger.");
    CheckReceipt(ledger,"RS545","MATH-RS545-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"json-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==10600 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"json-report.json"));
    const string fixture="docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && !B(candidate,"productionChanged") &&
            !B(candidate,"measurements") && !B(candidate,"publication") && B(candidate,"directProjection"),"Generated JSON scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Binary roster.");
        foreach(var name in binaries)
        {
            string expected=S(reference["binaryHashes"]!,name);
            Need(S(identities,name)==expected &&
                Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==expected &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Binary identity "+name);
        }
    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var protocol=Read(corpus);
    var expectedGoldens=Arr(protocol,"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"))).ToList();
    expectedGoldens.Add(("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}"));
    expectedGoldens.Add(("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}"));
    var expectedRefusals=Arr(protocol,"refusals").Select(x=>(Name:S(x,"name"),Type:S(x,"exception"),Parameter:(string?)x["parameter"])).ToList();
    expectedRefusals.Add(("mixed-matrix","ArgumentException","elements"));
    Need(expectedGoldens.Count==15 && expectedRefusals.Count==14,"Independent corpus roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    static void RemoveLabels(JsonNode? node)
    {
        if(node is JsonObject obj)
        {
            if((string?)obj["kind"]=="symbol")obj.Remove("label");
            foreach(var pair in obj.ToArray())RemoveLabels(pair.Value);
        }
        else if(node is JsonArray array)foreach(var child in array)RemoveLabels(child);
    }
    void CheckObservations(JsonNode candidate)
    {
        var observation=candidate["observation"]!;
        var goldens=Arr(observation,"goldens");var refusals=Arr(observation,"refusals");
        Need(goldens.Length==15 && refusals.Length==14 && I(observation,"negativeControls")==3,"Observation roster.");
        for(int i=0;i<15;i++)
        {
            var expected=expectedGoldens[i];var observed=goldens[i];
            var semantic=JsonNode.Parse(expected.Json)!;RemoveLabels(semantic);
            Need(S(observed,"name")==expected.Name && S(observed,"json")==expected.Json &&
                S(observed,"semantic")==DomainDigest("semantic-structural",semantic.ToJsonString()) &&
                S(observed,"presentation")==DomainDigest("presentation",expected.Json),"Canonical bytes and domain hashes "+expected.Name);
        }
        for(int i=0;i<14;i++)
        {
            var expected=expectedRefusals[i];var observed=refusals[i];
            Need(S(observed,"name")==expected.Name && S(observed,"type")==expected.Type &&
                observed.AsObject().ContainsKey("parameter") && (string?)observed["parameter"]==expected.Parameter,"Typed refusal "+expected.Name);
        }
    }
    CheckObservations(report);
    var source=File.ReadAllText(fixture);
    var encodeStart=source.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var encodeEnd=source.IndexOf("static IrNode DecodeCandidate(",StringComparison.Ordinal);
    Need(encodeStart>=0 && encodeEnd>encodeStart,"Direct candidate source boundaries.");
    var encode=source[encodeStart..encodeEnd];
    Need(encode.Contains("IrGraphLimits.Validate(root)",StringComparison.Ordinal) &&
        encode.Contains("DirectContext.Default.DirectEnvelope",StringComparison.Ordinal) &&
        encode.Contains("Project(root)",StringComparison.Ordinal) &&
        !encode.Contains("IrCanonicalJsonCodec.Encode(",StringComparison.Ordinal) &&
        !encode.Contains("JsonDocument",StringComparison.Ordinal) &&
        !encode.Contains("JsonNode",StringComparison.Ordinal) &&
        source.Contains("static IrNode DecodeCandidate(string json)=>IrCanonicalJsonCodec.Decode(json);",StringComparison.Ordinal),
        "Direct generated encode; qualified decoder retained.");
    foreach(var wire in new[]{"DirectEnvelope","ExactWire","BinaryWire","SymbolWire","QuantityWire","ApplyWire","MatrixWire","RelationWire","RestrictedWire"})
        Need(source.Contains("[JsonSerializable(typeof("+wire+"))]",StringComparison.Ordinal),"Generated wire metadata "+wire);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS546 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["json"]="{}";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["presentation"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["refusals"]![13]!["type"]="JsonException";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["directProjection"]=false;Reject(()=>CheckScope(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS546-RETAINED-DIRECT-GENERATED-JSON|goldens=15|recomputedDigests=30|refusals=14|historicalNegativeControls=3|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckDirectGeneratedJsonMeasurement()
{
    var ledger=Read("docs/engineering/m12-direct-generated-json-measurement-evidence-rs547.json");
    Need(S(ledger,"sourceResultCommit")=="79972f11606d2d20de3bc6eb3621282b415c9f08" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS547/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs547-direct-generated-json-measurement" &&
        S(ledger,"workspace")=="build/artifacts/m12-direct-generated-json-measurement-28c8ce2b4374" &&
        S(ledger,"reportSha256")=="e383075a8490392a3f6c5015893f496c685dd82491b0f1b87924b24550c84a0b" &&
        I(ledger,"reportBytes")==15599,"Pinned generated JSON ledger.");
    CheckReceipt(ledger,"RS547","MATH-RS547-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"json-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==15599 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"json-report.json"));
    const string fixture="docs/engineering/fixtures/M12DirectGeneratedJsonMeasurement.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && !B(candidate,"productionChanged") &&
            B(candidate,"measurements") && !B(candidate,"publication") && B(candidate,"directProjection"),"Generated JSON scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Binary roster.");
        foreach(var name in binaries)
        {
            string expected=S(reference["binaryHashes"]!,name);
            Need(S(identities,name)==expected &&
                Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==expected &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Binary identity "+name);
        }
    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var protocol=Read(corpus);
    var expectedGoldens=Arr(protocol,"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"))).ToList();
    expectedGoldens.Add(("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}"));
    expectedGoldens.Add(("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}"));
    var expectedRefusals=Arr(protocol,"refusals").Select(x=>(Name:S(x,"name"),Type:S(x,"exception"),Parameter:(string?)x["parameter"])).ToList();
    expectedRefusals.Add(("mixed-matrix","ArgumentException","elements"));
    Need(expectedGoldens.Count==15 && expectedRefusals.Count==14,"Independent corpus roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    static void RemoveLabels(JsonNode? node)
    {
        if(node is JsonObject obj)
        {
            if((string?)obj["kind"]=="symbol")obj.Remove("label");
            foreach(var pair in obj.ToArray())RemoveLabels(pair.Value);
        }
        else if(node is JsonArray array)foreach(var child in array)RemoveLabels(child);
    }
    void CheckObservations(JsonNode candidate)
    {
        var observation=candidate["observation"]!;
        var goldens=Arr(observation,"goldens");var refusals=Arr(observation,"refusals");
        Need(goldens.Length==15 && refusals.Length==14 && I(observation,"negativeControls")==3,"Observation roster.");
        for(int i=0;i<15;i++)
        {
            var expected=expectedGoldens[i];var observed=goldens[i];
            var semantic=JsonNode.Parse(expected.Json)!;RemoveLabels(semantic);
            Need(S(observed,"name")==expected.Name && S(observed,"json")==expected.Json &&
                S(observed,"semantic")==DomainDigest("semantic-structural",semantic.ToJsonString()) &&
                S(observed,"presentation")==DomainDigest("presentation",expected.Json),"Canonical bytes and domain hashes "+expected.Name);
        }
        for(int i=0;i<14;i++)
        {
            var expected=expectedRefusals[i];var observed=refusals[i];
            Need(S(observed,"name")==expected.Name && S(observed,"type")==expected.Type &&
                observed.AsObject().ContainsKey("parameter") && (string?)observed["parameter"]==expected.Parameter,"Typed refusal "+expected.Name);
        }
    }
    CheckObservations(report);
    var source=File.ReadAllText(fixture);
    var encodeStart=source.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var encodeEnd=source.IndexOf("static IrNode DecodeCandidate(",StringComparison.Ordinal);
    Need(encodeStart>=0 && encodeEnd>encodeStart,"Direct candidate source boundaries.");
    var encode=source[encodeStart..encodeEnd];
    Need(encode.Contains("IrGraphLimits.Validate(root)",StringComparison.Ordinal) &&
        encode.Contains("DirectContext.Default.DirectEnvelope",StringComparison.Ordinal) &&
        encode.Contains("Project(root)",StringComparison.Ordinal) &&
        !encode.Contains("IrCanonicalJsonCodec.Encode(",StringComparison.Ordinal) &&
        !encode.Contains("JsonDocument",StringComparison.Ordinal) &&
        !encode.Contains("JsonNode",StringComparison.Ordinal) &&
        source.Contains("static IrNode DecodeCandidate(string json)=>IrCanonicalJsonCodec.Decode(json);",StringComparison.Ordinal),
        "Direct generated encode; qualified decoder retained.");
    foreach(var wire in new[]{"DirectEnvelope","ExactWire","BinaryWire","SymbolWire","QuantityWire","ApplyWire","MatrixWire","RelationWire","RestrictedWire"})
        Need(source.Contains("[JsonSerializable(typeof("+wire+"))]",StringComparison.Ordinal),"Generated wire metadata "+wire);
    var qualifiedSource=File.ReadAllText("docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs");
    var qualifiedStart=qualifiedSource.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    Need(qualifiedStart>=0 && source[encodeStart..]==qualifiedSource[qualifiedStart..],"Exact qualified candidate and generated metadata source.");
    var retained=Under("build/artifacts/m12-direct-generated-json-62485f3cc8e6","json-report.json");
    Need(Hash(retained)=="09816139b8be4a4a787c91739da23c31f8dd618606988c5099499fe1ceed82c9","Qualified RS545 report identity.");
    var previous=Read(retained)["observation"]!;
    foreach(var key in new[]{"goldens","refusals"})
        Need(JsonNode.DeepEquals(report["observation"]![key],previous[key]),"Historical observation equality "+key);
    (string Name,double Timing,double Allocation,double BaselineNs,double CandidateNs,double BaselineBytes,double CandidateBytes)[] CheckPairs(JsonNode candidate)
    {
        var o=candidate["observation"]!;
        long frequency=L(o,"frequency");
        var pairs=Arr(o,"samples");
        Need(frequency>0 && L(o,"sink")>0 && I(o,"encodeRefusals")==2 && pairs.Length==18,"Measurement roster.");
        var summaries=new List<(string,double,double,double,double,double,double)>();
        double Median(IEnumerable<double> values)=>values.Order().ElementAt(4);
        foreach(var (name,operations) in new[]{("scalar",128),("historical-corpus",1920)})
        {
            var rows=pairs.Where(x=>S(x,"workload")==name).OrderBy(x=>I(x,"batch")).ToArray();
            Need(rows.Length==9 && rows.Select(x=>I(x,"batch")).SequenceEqual(Enumerable.Range(0,9)),"Pair roster "+name);
            foreach(var row in rows)
                Need(I(row,"operations")==operations && B(row,"baselineFirst")== (I(row,"batch")%2==0) &&
                    L(row,"baselineTicks")>0 && L(row,"candidateTicks")>0 && L(row,"baselineBytes")>0 && L(row,"candidateBytes")>=0,"Pair scope "+name);
            double t=Median(rows.Select(x=>(double)L(x,"candidateTicks")/L(x,"baselineTicks")));
            double a=Median(rows.Select(x=>(double)L(x,"candidateBytes")/L(x,"baselineBytes")));
            summaries.Add((name,t,a,Median(rows.Select(x=>(double)L(x,"baselineTicks")*1e9/frequency/operations)),Median(rows.Select(x=>(double)L(x,"candidateTicks")*1e9/frequency/operations)),Median(rows.Select(x=>(double)L(x,"baselineBytes")/operations)),Median(rows.Select(x=>(double)L(x,"candidateBytes")/operations))));
        }
        return summaries.ToArray();
    }
    var summaries=CheckPairs(report);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS548 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["json"]="{}";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["presentation"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["refusals"]![13]!["type"]="JsonException";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["directProjection"]=false;Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["samples"]![0]!["operations"]=1;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["observation"]!["samples"]![0]!["candidateTicks"]=0L;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["observation"]!["samples"]![0]!["baselineFirst"]=false;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["observation"]!["encodeRefusals"]=0;Reject(()=>CheckPairs(wrong));
    foreach(var summary in summaries)
        Console.WriteLine(FormattableString.Invariant($"MATH-RS548-PAIR-SUMMARY|workload={summary.Name}|timingRatio={summary.Timing:R}|allocationRatio={summary.Allocation:R}|baselineNs={summary.BaselineNs:R}|candidateNs={summary.CandidateNs:R}|baselineBytes={summary.BaselineBytes:R}|candidateBytes={summary.CandidateBytes:R}|PASS"));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS548-RETAINED-DIRECT-GENERATED-JSON-MEASUREMENT|goldens=15|recomputedDigests=30|refusals=14|historicalNegativeControls=3|negativeControls=11|pairs=18|encodeRefusals=2|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckDirectGeneratedJsonBoundaries()
{
    var ledger=Read("docs/engineering/m12-direct-generated-json-boundaries-evidence-rs549.json");
    Need(S(ledger,"sourceResultCommit")=="29346869da8986f54e314985b4c698b029ed2c40" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS549/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs549-direct-generated-json-boundaries" &&
        S(ledger,"workspace")=="build/artifacts/m12-direct-generated-json-boundaries-178c0a17490c" &&
        S(ledger,"reportSha256")=="3c253649bcc1abbac35d3beb3ec06b579c602f7108617166182883a8dc02ec00" &&
        I(ledger,"reportBytes")==17498,"Pinned generated JSON ledger.");
    CheckReceipt(ledger,"RS549","MATH-RS549-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"json-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==17498 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"json-report.json"));
    const string fixture="docs/engineering/fixtures/M12DirectGeneratedJsonBoundaries.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && !B(candidate,"productionChanged") &&
            !B(candidate,"measurements") && !B(candidate,"publication") && B(candidate,"directProjection"),"Generated JSON scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Binary roster.");
        foreach(var name in binaries)
        {
            string expected=S(reference["binaryHashes"]!,name);
            Need(S(identities,name)==expected &&
                Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==expected &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Binary identity "+name);
        }
    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var protocol=Read(corpus);
    var expectedGoldens=Arr(protocol,"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"))).ToList();
    expectedGoldens.Add(("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}"));
    expectedGoldens.Add(("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}"));
    var expectedRefusals=Arr(protocol,"refusals").Select(x=>(Name:S(x,"name"),Type:S(x,"exception"),Parameter:(string?)x["parameter"])).ToList();
    expectedRefusals.Add(("mixed-matrix","ArgumentException","elements"));
    Need(expectedGoldens.Count==15 && expectedRefusals.Count==14,"Independent corpus roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    static void RemoveLabels(JsonNode? node)
    {
        if(node is JsonObject obj)
        {
            if((string?)obj["kind"]=="symbol")obj.Remove("label");
            foreach(var pair in obj.ToArray())RemoveLabels(pair.Value);
        }
        else if(node is JsonArray array)foreach(var child in array)RemoveLabels(child);
    }
    void CheckObservations(JsonNode candidate)
    {
        var observation=candidate["observation"]!;
        var goldens=Arr(observation,"goldens");var refusals=Arr(observation,"refusals");
        Need(goldens.Length==15 && refusals.Length==14 && I(observation,"negativeControls")==3,"Observation roster.");
        for(int i=0;i<15;i++)
        {
            var expected=expectedGoldens[i];var observed=goldens[i];
            var semantic=JsonNode.Parse(expected.Json)!;RemoveLabels(semantic);
            Need(S(observed,"name")==expected.Name && S(observed,"json")==expected.Json &&
                S(observed,"semantic")==DomainDigest("semantic-structural",semantic.ToJsonString()) &&
                S(observed,"presentation")==DomainDigest("presentation",expected.Json),"Canonical bytes and domain hashes "+expected.Name);
        }
        for(int i=0;i<14;i++)
        {
            var expected=expectedRefusals[i];var observed=refusals[i];
            Need(S(observed,"name")==expected.Name && S(observed,"type")==expected.Type &&
                observed.AsObject().ContainsKey("parameter") && (string?)observed["parameter"]==expected.Parameter,"Typed refusal "+expected.Name);
        }
    }
    CheckObservations(report);
    var source=File.ReadAllText(fixture);
    var encodeStart=source.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var encodeEnd=source.IndexOf("static IrNode DecodeCandidate(",StringComparison.Ordinal);
    Need(encodeStart>=0 && encodeEnd>encodeStart,"Direct candidate source boundaries.");
    var encode=source[encodeStart..encodeEnd];
    Need(encode.Contains("IrGraphLimits.Validate(root)",StringComparison.Ordinal) &&
        encode.Contains("DirectContext.Default.DirectEnvelope",StringComparison.Ordinal) &&
        encode.Contains("Project(root)",StringComparison.Ordinal) &&
        !encode.Contains("IrCanonicalJsonCodec.Encode(",StringComparison.Ordinal) &&
        !encode.Contains("JsonDocument",StringComparison.Ordinal) &&
        !encode.Contains("JsonNode",StringComparison.Ordinal) &&
        source.Contains("static IrNode DecodeCandidate(string json)=>IrCanonicalJsonCodec.Decode(json);",StringComparison.Ordinal),
        "Direct generated encode; qualified decoder retained.");
    foreach(var wire in new[]{"DirectEnvelope","ExactWire","BinaryWire","SymbolWire","QuantityWire","ApplyWire","MatrixWire","RelationWire","RestrictedWire"})
        Need(source.Contains("[JsonSerializable(typeof("+wire+"))]",StringComparison.Ordinal),"Generated wire metadata "+wire);
    var qualifiedSource=File.ReadAllText("docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs").TrimEnd();
    var qualifiedStart=qualifiedSource.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var boundaryEnd=source.IndexOf("internal sealed record UnknownNode:IrNode;",StringComparison.Ordinal);
    Need(qualifiedStart>=0 && boundaryEnd>encodeStart && source[encodeStart..boundaryEnd].TrimEnd()==qualifiedSource[qualifiedStart..],"Exact qualified candidate source.");
    var retained=Under("build/artifacts/m12-direct-generated-json-62485f3cc8e6","json-report.json");
    Need(Hash(retained)=="09816139b8be4a4a787c91739da23c31f8dd618606988c5099499fe1ceed82c9","Qualified projection report identity.");
    var previous=Read(retained)["observation"]!;
    foreach(var key in new[]{"goldens","refusals"})
        Need(JsonNode.DeepEquals(report["observation"]![key],previous[key]),"Historical observation equality "+key);
    (int Accepted,int Refused) CheckBoundaries(JsonNode candidate)
    {
        var o=candidate["observation"]!;
        var rows=Arr(o,"boundaries");
        string[] names=["depth-16","depth-24","depth-30","depth-31","depth-32","expanded-1024","escaped-free","escaped-bound","max-label","unpaired-surrogate","unsupported-node","null-root","output-limit--1","output-limit-0","output-limit-1"];
        Need(rows.Length==names.Length && rows.Select(x=>S(x,"name")).SequenceEqual(names),"Boundary roster.");
        int accepted=0,refused=0;
        foreach(var row in rows)
        {
            string name=S(row,"name");
            string? e=(string?)row["baselineError"],c=(string?)row["candidateError"];
            string? p=(string?)row["baselineParameter"],q=(string?)row["candidateParameter"];
            bool equal;
            if(e is null && c is null)
            {
                int length=I(row,"baselineLength");
                string hash=S(row,"baselineHash");
                equal=length>0 && length<=262144 && length==I(row,"candidateLength") &&
                    hash.Length==64 && hash.All(x=>x is >= '0' and <= '9' or >= 'a' and <= 'f') &&
                    hash==S(row,"candidateHash") && p is null && q is null;
                if(name=="output-limit--1")Need(length==262143,"Below output limit.");
                if(name=="output-limit-0")Need(length==262144,"Exact output limit.");
                accepted++;
            }
            else
            {
                equal=e is not null && e==c && p==q && row["baselineLength"] is null && row["candidateLength"] is null &&
                    row["baselineHash"] is null && row["candidateHash"] is null;
                refused++;
            }
            if(name=="unsupported-node")Need(e=="NotSupportedException" && p is null,"Unsupported node refusal.");
            if(name=="null-root")Need(e=="ArgumentNullException" && p=="root","Null root refusal.");
            if(name=="output-limit-1")Need(e=="ArgumentOutOfRangeException" && p=="root","Oversized output refusal.");
            if(name is "output-limit--1" or "output-limit-0" or "expanded-1024" or "depth-16" or "escaped-free" or "escaped-bound" or "max-label")Need(e is null,"Expected accepted boundary "+name);
            Need(equal && B(row,"equivalent"),"Boundary equivalence "+name);
        }
        Need(B(o,"boundaryEquivalent") && accepted+refused==15,"Aggregate boundary verdict.");
        return(accepted,refused);
    }
    var counts=CheckBoundaries(report);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS550 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["json"]="{}";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["presentation"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["refusals"]![13]!["type"]="JsonException";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["directProjection"]=false;Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![0]!["candidateHash"]=new string('0',64);Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![11]!["candidateParameter"]="other";Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![13]!["baselineLength"]=262143;Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaryEquivalent"]=false;Reject(()=>CheckBoundaries(wrong));
    Console.WriteLine($"MATH-RS550-BOUNDARY-SUMMARY|accepted={counts.Accepted}|refused={counts.Refused}|equivalent=15|PASS");
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS550-RETAINED-DIRECT-GENERATED-JSON-BOUNDARIES|goldens=15|recomputedDigests=30|refusals=14|historicalNegativeControls=3|negativeControls=11|boundaryCases=15|boundaryEquivalent=true|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckIntegratedGeneratedJson()
{
    var ledger=Read("docs/engineering/m12-integrated-generated-json-evidence-rs552.json");
    Need(S(ledger,"sourceResultCommit")=="6c4c2fc18865481961e2adef85712082207695bf" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS552/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs552-integrated-generated-json" &&
        S(ledger,"workspace")=="build/artifacts/m12-integrated-generated-json-9c2734522601" &&
        S(ledger,"reportSha256")=="a2a29e8dbb06c025d0cf0d86480354127b0416903c9ca0f004535ccfa0dea0f0" &&
        I(ledger,"reportBytes")==18343,"Pinned generated JSON ledger.");
    CheckReceipt(ledger,"RS552","MATH-RS552-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"json-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==18343 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"json-report.json"));
    const string fixture="docs/engineering/fixtures/M12DirectGeneratedJsonBoundaries.cs";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    const string referenceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string referenceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    var referencePath=Under(referenceRoot,"baseline-report.json");
    Need(Hash(referencePath)==referenceHash,"Qualified IR report.");
    var reference=Read(referencePath);
    string[] binaries=["dw.quantities","dw.tools.math.ir"];
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"language")=="15.0" && S(candidate,"fixtureSha256")==Hash(fixture) &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(candidate,"sourceReferenceSha256")==referenceHash &&
            B(candidate,"lockedRestore") && B(candidate,"auditEnabled") && B(candidate,"productionChanged") &&
            !B(candidate,"measurements") && !B(candidate,"publication") && B(candidate,"directProjection"),"Generated JSON scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        var historicalIdentities=candidate["historicalBinaryHashes"]!.AsObject();
        Need(identities.Count==2 && historicalIdentities.Count==reference["binaryHashes"]!.AsObject().Count,"Binary roster.");
        Need(JsonNode.DeepEquals(historicalIdentities,reference["binaryHashes"]),"Historical binary projection.");
        foreach(var name in binaries)
        {
            string expected=S(identities,name);
            string historicalDigest=S(reference["binaryHashes"]!,name);
            Need(Hash(Under(referenceRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"))==historicalDigest &&
                Hash(Under(root,"qualified/"+name+".dll"))==expected &&
                Hash(Under(root,"build/artifacts/bin/probe/Release/net11.0/"+name+".dll"))==expected,"Historical and integrated binary identities "+name);
            if(name=="dw.tools.math.ir")Need(expected!=historicalDigest,"Integrated IR identity differs.");
        }
        string[] sourcePaths=["src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs","src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs","tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs"];
        var sourceHashes=candidate["sourceHashes"]!.AsObject();
        Need(sourceHashes.Count==sourcePaths.Length && sourcePaths.All(path=>S(sourceHashes,path)==Hash(path)),"Integrated source identities.");
        Need(S(candidate,"boundaryReferenceSha256")=="3c253649bcc1abbac35d3beb3ec06b579c602f7108617166182883a8dc02ec00","Boundary report reference.");

    }
    CheckScope(report);
    Need(Hash(Under(root,"Program.cs"))==Hash(fixture) && Hash(Under(root,"corpus.json"))==Hash(corpus) &&
        Hash(Under(root,"global.json"))==Hash("global.json") &&
        Hash(Under(root,"Directory.Build.props"))==Hash("Directory.Build.props") &&
        File.ReadAllText(Under(root,"Directory.Build.targets"))=="<Project />\n","Isolated input identities.");
    Need(Read(Under(root,"packages.lock.json"))["dependencies"]!["net11.0"]!.AsObject().Count==0,"Empty external dependency lock.");
    var protocol=Read(corpus);
    var expectedGoldens=Arr(protocol,"goldens").Select(x=>(Name:S(x,"name"),Json:S(x,"json"))).ToList();
    expectedGoldens.Add(("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}"));
    expectedGoldens.Add(("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}"));
    var expectedRefusals=Arr(protocol,"refusals").Select(x=>(Name:S(x,"name"),Type:S(x,"exception"),Parameter:(string?)x["parameter"])).ToList();
    expectedRefusals.Add(("mixed-matrix","ArgumentException","elements"));
    Need(expectedGoldens.Count==15 && expectedRefusals.Count==14,"Independent corpus roster.");
    string DomainDigest(string domain,string json)=>Digest(System.Text.Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json));
    static void RemoveLabels(JsonNode? node)
    {
        if(node is JsonObject obj)
        {
            if((string?)obj["kind"]=="symbol")obj.Remove("label");
            foreach(var pair in obj.ToArray())RemoveLabels(pair.Value);
        }
        else if(node is JsonArray array)foreach(var child in array)RemoveLabels(child);
    }
    void CheckObservations(JsonNode candidate)
    {
        var observation=candidate["observation"]!;
        var goldens=Arr(observation,"goldens");var refusals=Arr(observation,"refusals");
        Need(goldens.Length==15 && refusals.Length==14 && I(observation,"negativeControls")==3,"Observation roster.");
        for(int i=0;i<15;i++)
        {
            var expected=expectedGoldens[i];var observed=goldens[i];
            var semantic=JsonNode.Parse(expected.Json)!;RemoveLabels(semantic);
            Need(S(observed,"name")==expected.Name && S(observed,"json")==expected.Json &&
                S(observed,"semantic")==DomainDigest("semantic-structural",semantic.ToJsonString()) &&
                S(observed,"presentation")==DomainDigest("presentation",expected.Json),"Canonical bytes and domain hashes "+expected.Name);
        }
        for(int i=0;i<14;i++)
        {
            var expected=expectedRefusals[i];var observed=refusals[i];
            Need(S(observed,"name")==expected.Name && S(observed,"type")==expected.Type &&
                observed.AsObject().ContainsKey("parameter") && (string?)observed["parameter"]==expected.Parameter,"Typed refusal "+expected.Name);
        }
    }
    CheckObservations(report);
    var source=File.ReadAllText(fixture);
    var encodeStart=source.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var encodeEnd=source.IndexOf("static IrNode DecodeCandidate(",StringComparison.Ordinal);
    Need(encodeStart>=0 && encodeEnd>encodeStart,"Direct candidate source boundaries.");
    var encode=source[encodeStart..encodeEnd];
    Need(encode.Contains("IrGraphLimits.Validate(root)",StringComparison.Ordinal) &&
        encode.Contains("DirectContext.Default.DirectEnvelope",StringComparison.Ordinal) &&
        encode.Contains("Project(root)",StringComparison.Ordinal) &&
        !encode.Contains("IrCanonicalJsonCodec.Encode(",StringComparison.Ordinal) &&
        !encode.Contains("JsonDocument",StringComparison.Ordinal) &&
        !encode.Contains("JsonNode",StringComparison.Ordinal) &&
        source.Contains("static IrNode DecodeCandidate(string json)=>IrCanonicalJsonCodec.Decode(json);",StringComparison.Ordinal),
        "Direct generated encode; qualified decoder retained.");
    foreach(var wire in new[]{"DirectEnvelope","ExactWire","BinaryWire","SymbolWire","QuantityWire","ApplyWire","MatrixWire","RelationWire","RestrictedWire"})
        Need(source.Contains("[JsonSerializable(typeof("+wire+"))]",StringComparison.Ordinal),"Generated wire metadata "+wire);
    var qualifiedSource=File.ReadAllText("docs/engineering/fixtures/M12DirectGeneratedJsonCorpus.cs").TrimEnd();
    var qualifiedStart=qualifiedSource.IndexOf("static string EncodeCandidate(",StringComparison.Ordinal);
    var boundaryEnd=source.IndexOf("internal sealed record UnknownNode:IrNode;",StringComparison.Ordinal);
    Need(qualifiedStart>=0 && boundaryEnd>encodeStart && source[encodeStart..boundaryEnd].TrimEnd()==qualifiedSource[qualifiedStart..],"Exact qualified candidate source.");
    var retained=Under("build/artifacts/m12-direct-generated-json-62485f3cc8e6","json-report.json");
    Need(Hash(retained)=="09816139b8be4a4a787c91739da23c31f8dd618606988c5099499fe1ceed82c9","Qualified projection report identity.");
    var previous=Read(retained)["observation"]!;
    foreach(var key in new[]{"goldens","refusals"})
        Need(JsonNode.DeepEquals(report["observation"]![key],previous[key]),"Historical observation equality "+key);
    (int Accepted,int Refused) CheckBoundaries(JsonNode candidate)
    {
        var o=candidate["observation"]!;
        var rows=Arr(o,"boundaries");
        string[] names=["depth-16","depth-24","depth-30","depth-31","depth-32","expanded-1024","escaped-free","escaped-bound","max-label","unpaired-surrogate","unsupported-node","null-root","output-limit--1","output-limit-0","output-limit-1"];
        Need(rows.Length==names.Length && rows.Select(x=>S(x,"name")).SequenceEqual(names),"Boundary roster.");
        int accepted=0,refused=0;
        foreach(var row in rows)
        {
            string name=S(row,"name");
            string? e=(string?)row["baselineError"],c=(string?)row["candidateError"];
            string? p=(string?)row["baselineParameter"],q=(string?)row["candidateParameter"];
            bool equal;
            if(e is null && c is null)
            {
                int length=I(row,"baselineLength");
                string hash=S(row,"baselineHash");
                equal=length>0 && length<=262144 && length==I(row,"candidateLength") &&
                    hash.Length==64 && hash.All(x=>x is >= '0' and <= '9' or >= 'a' and <= 'f') &&
                    hash==S(row,"candidateHash") && p is null && q is null;
                if(name=="output-limit--1")Need(length==262143,"Below output limit.");
                if(name=="output-limit-0")Need(length==262144,"Exact output limit.");
                accepted++;
            }
            else
            {
                equal=e is not null && e==c && p==q && row["baselineLength"] is null && row["candidateLength"] is null &&
                    row["baselineHash"] is null && row["candidateHash"] is null;
                refused++;
            }
            if(name=="unsupported-node")Need(e=="NotSupportedException" && p is null,"Unsupported node refusal.");
            if(name=="null-root")Need(e=="ArgumentNullException" && p=="root","Null root refusal.");
            if(name=="output-limit-1")Need(e=="ArgumentOutOfRangeException" && p=="root","Oversized output refusal.");
            if(name is "output-limit--1" or "output-limit-0" or "expanded-1024" or "depth-16" or "escaped-free" or "escaped-bound" or "max-label")Need(e is null,"Expected accepted boundary "+name);
            Need(equal && B(row,"equivalent"),"Boundary equivalence "+name);
        }
        Need(B(o,"boundaryEquivalent") && accepted+refused==15,"Aggregate boundary verdict.");
        return(accepted,refused);
    }
    var counts=CheckBoundaries(report);
    var historicalBoundary=Under("build/artifacts/m12-direct-generated-json-boundaries-178c0a17490c","json-report.json");
    Need(Hash(historicalBoundary)==S(report,"boundaryReferenceSha256"),"Historical boundary report identity.");
    var historicalObservation=Read(historicalBoundary)["observation"]!;
    void CheckHistoricalParity(JsonNode candidate)=>Need(JsonNode.DeepEquals(candidate["observation"],historicalObservation),"Exact historical boundary observation parity.");
    CheckHistoricalParity(report);
    var productionCodec=File.ReadAllText("src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs");
    var productionWire=File.ReadAllText("src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs");
    Need(productionCodec.Contains("new DirectEnvelope(Version, IrCanonicalJsonWire.Project(root)), DirectContext.Default.DirectEnvelope)",StringComparison.Ordinal) &&
        productionCodec.Contains("IrGraphLimits.Validate(root)",StringComparison.Ordinal) &&
        !productionCodec.Contains("private static JsonObject WriteNode(",StringComparison.Ordinal),"Integrated encoder scope.");
    string NormalizeLines(string text)=>string.Join("\n",text.Replace("\r\n","\n").Split('\n').Select(x=>x.Trim()).Where(x=>x.Length!=0));
    int qStart=qualifiedSource.IndexOf("static object Project(",StringComparison.Ordinal),qEnd=qualifiedSource.IndexOf("static IrNode DecodeCandidate(",StringComparison.Ordinal);
    int pStart=productionWire.IndexOf("internal static object Project(",StringComparison.Ordinal),pEnd=productionWire.IndexOf("internal sealed record DirectEnvelope(",StringComparison.Ordinal);
    Need(qStart>=0 && qEnd>qStart && pStart>=0 && pEnd>pStart,"Integrated projection boundaries.");
    var pProjection=productionWire[pStart..pEnd].TrimEnd();
    Need(pProjection.EndsWith("}",StringComparison.Ordinal),"Integrated projection class boundary.");
    pProjection=pProjection[..^1].TrimEnd().Replace("internal static object Project(","static object Project(",StringComparison.Ordinal);
    Need(NormalizeLines(pProjection)==NormalizeLines(qualifiedSource[qStart..qEnd]) &&
        NormalizeLines(productionWire[pEnd..])==NormalizeLines(qualifiedSource[qualifiedSource.IndexOf("internal sealed record DirectEnvelope(",StringComparison.Ordinal)..]),"Integrated projection and generated metadata match qualified candidate.");
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS553 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["json"]="{}";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["semantic"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["goldens"]![0]!["presentation"]=new string('0',64);Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["observation"]!["refusals"]![13]!["type"]="JsonException";Reject(()=>CheckObservations(wrong));
    wrong=report.DeepClone();wrong["directProjection"]=false;Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![0]!["candidateHash"]=new string('0',64);Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![11]!["candidateParameter"]="other";Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![13]!["baselineLength"]=262143;Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaryEquivalent"]=false;Reject(()=>CheckBoundaries(wrong));
    wrong=report.DeepClone();wrong["sourceHashes"]!["src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["historicalBinaryHashes"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["observation"]!["boundaries"]![0]!["baselineHash"]=new string('0',64);Reject(()=>CheckHistoricalParity(wrong));
    Console.WriteLine($"MATH-RS553-BOUNDARY-SUMMARY|accepted={counts.Accepted}|refused={counts.Refused}|equivalent=15|PASS");
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    Console.WriteLine("MATH-RS553-RETAINED-INTEGRATED-GENERATED-JSON|goldens=15|recomputedDigests=30|refusals=14|historicalNegativeControls=3|negativeControls=14|boundaryCases=15|boundaryEquivalent=true|rebuild=false|replay=false|productionChanged=true|publication=false|PASS");
}

static void CheckIntegratedGeneratedJsonMeasurement()
{
    var ledger=Read("docs/engineering/m12-integrated-generated-json-measurement-evidence-rs554.json");
    Need(S(ledger,"sourceResultCommit")=="351a6e947a16329651994201ae02a2e621822d23" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS554/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs554-integrated-generated-json-measurement" &&
        S(ledger,"workspace")=="build/artifacts/m12-integrated-generated-json-measurement-c5ad86ada267" &&
        S(ledger,"reportSha256")=="70cc24c0358b0f80fe350ab37b939c47df3f6ad9a900389ce7c2732cb6e35952" && I(ledger,"reportBytes")==5489,"Pinned measurement ledger.");
    CheckReceipt(ledger,"RS554","MATH-RS554-",1,0,0);
    var root=S(ledger,"workspace");
    var bytes=File.ReadAllBytes(Under(root,"measurement-report.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==5489 && Digest(candidate)==S(ledger,"reportSha256"),"Retained report digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"measurement-report.json"));
    const string baselineRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
    const string integratedRoot="build/artifacts/m12-integrated-generated-json-9c2734522601";
    const string baselineHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
    const string integratedHash="a2a29e8dbb06c025d0cf0d86480354127b0416903c9ca0f004535ccfa0dea0f0";
    const string corpus="docs/engineering/m12-ir-canonical-protocol-rs530.json";
    var baselinePath=Under(baselineRoot,"baseline-report.json");
    var integratedPath=Under(integratedRoot,"json-report.json");
    Need(Hash(baselinePath)==baselineHash && Hash(integratedPath)==integratedHash,"Reference report identities.");
    var baselineReport=Read(baselinePath);
    var integratedReport=Read(integratedPath);
    var literals=Arr(integratedReport["observation"]!,"goldens").Select(x=>S(x,"json")).ToArray();
    const string scalar="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}}";
    Need(literals.Length==15,"Historical corpus roster.");
    long expectedSink=2L*(256+9*128)*(scalar.Length+literals.Sum(x=>x.Length));
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"tfm")=="net11.0" &&
            S(candidate,"baselineHash")==baselineHash && S(candidate,"integratedHash")==integratedHash &&
            S(candidate,"corpusSha256")==Hash(corpus) && S(integratedReport,"corpusSha256")==Hash(corpus) &&
            I(candidate,"goldens")==15 && !B(candidate,"productionChanged") && !B(candidate,"publication") &&
            B(candidate,"diagnosticOnly"),"Measurement scope.");
        var identities=candidate["binaryHashes"]!.AsObject();
        Need(identities.Count==2,"Role roster.");
        foreach(var (role,reference) in new[]{("baseline",baselineReport),("integrated",integratedReport)})
        {
            var hashes=identities[role]!.AsObject();
            Need(hashes.Count==2,"Binary roster "+role);
            foreach(var name in new[]{"dw.quantities","dw.tools.math.ir"})
            {
                string expected=S(reference["binaryHashes"]!,name);
                string original=role=="baseline"?Under(baselineRoot,"build/artifacts/bin/"+name+"/Release/net11.0/"+name+".dll"):
                    Under(integratedRoot,"qualified/"+name+".dll");
                Need(S(hashes,name)==expected && Hash(original)==expected && Hash(Under(root,role+"/"+name+".dll"))==expected,"Binary identity "+role+"/"+name);
            }
        }
        Need(S(identities["baseline"]!,"dw.tools.math.ir")!=S(identities["integrated"]!,"dw.tools.math.ir"),"Distinct IR implementations.");
    }
    (string Name,double Timing,double Allocation,double BaselineNs,double CandidateNs,double BaselineBytes,double CandidateBytes)[] CheckPairs(JsonNode candidate)
    {
        long frequency=L(candidate,"frequency");
        var pairs=Arr(candidate,"samples");
        Need(frequency>0 && L(candidate,"sink")==expectedSink && pairs.Length==18,"Measurement roster and complete encode sink.");
        var summaries=new List<(string,double,double,double,double,double,double)>();
        double Median(IEnumerable<double> values)=>values.Order().ElementAt(4);
        foreach(var (name,operations) in new[]{("scalar",128),("historical-corpus",1920)})
        {
            var rows=pairs.Where(x=>S(x,"workload")==name).OrderBy(x=>I(x,"batch")).ToArray();
            Need(rows.Length==9 && rows.Select(x=>I(x,"batch")).SequenceEqual(Enumerable.Range(0,9)),"Pair roster "+name);
            foreach(var row in rows)
                Need(I(row,"operations")==operations && B(row,"baselineFirst")== (I(row,"batch")%2==0) &&
                    L(row,"baselineTicks")>0 && L(row,"candidateTicks")>0 && L(row,"baselineBytes")>0 && L(row,"candidateBytes")>=0,"Pair scope "+name);
            summaries.Add((name,
                Median(rows.Select(x=>(double)L(x,"candidateTicks")/L(x,"baselineTicks"))),
                Median(rows.Select(x=>(double)L(x,"candidateBytes")/L(x,"baselineBytes"))),
                Median(rows.Select(x=>(double)L(x,"baselineTicks")*1e9/frequency/operations)),
                Median(rows.Select(x=>(double)L(x,"candidateTicks")*1e9/frequency/operations)),
                Median(rows.Select(x=>(double)L(x,"baselineBytes")/operations)),
                Median(rows.Select(x=>(double)L(x,"candidateBytes")/operations))));
        }
        return summaries.ToArray();
    }
    CheckScope(report);
    var summaries=CheckPairs(report);
    void Reject(Action action)
    {
        try{action();}catch(InvalidDataException){return;}
        throw new InvalidDataException("RS555 negative control accepted.");
    }
    var wrong=report.DeepClone();wrong["binaryHashes"]!["integrated"]!["dw.tools.math.ir"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["baselineHash"]=new string('0',64);Reject(()=>CheckScope(wrong));
    wrong=report.DeepClone();wrong["samples"]![0]!["operations"]=1;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["samples"]![0]!["candidateTicks"]=0L;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["samples"]![0]!["baselineFirst"]=false;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["sink"]=expectedSink+1L;Reject(()=>CheckPairs(wrong));
    wrong=report.DeepClone();wrong["samples"]![0]!["candidateBytes"]=-1L;Reject(()=>CheckPairs(wrong));
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered));
    foreach(var summary in summaries)
        Console.WriteLine(FormattableString.Invariant($"MATH-RS555-PAIR-SUMMARY|workload={summary.Name}|timingRatio={summary.Timing:R}|allocationRatio={summary.Allocation:R}|baselineNs={summary.BaselineNs:R}|candidateNs={summary.CandidateNs:R}|baselineBytes={summary.BaselineBytes:R}|candidateBytes={summary.CandidateBytes:R}|PASS"));
    Console.WriteLine("MATH-RS555-RETAINED-INTEGRATED-JSON-MEASUREMENT|pairs=18|goldens=15|negativeControls=8|sinkVerified=true|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckAotIrObservation()
{
    const string fixture="docs/engineering/fixtures/M12AotIrConsumer.cs";
    const string root="build/artifacts/m12-aot-ir-red-b7e4de25fba1";
    const string reportHash="31c3cdb8175ebc8f36fd7e4c69aa6e16f85ae6c6d1844dfcaa8c91b44db7186a";
    var ledger=Read("docs/engineering/m12-aot-ir-evidence-rs562.json");
    Need(S(ledger,"sourceResultCommit")=="296a508f532952eb412c7b9de85c49ee776c26b9" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS562/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs562-aot-ir-observation" &&
        S(ledger,"workspace")==root && S(ledger,"reportSha256")==reportHash && I(ledger,"reportBytes")==15326,"Pinned observation ledger.");
    CheckReceipt(ledger,"RS562","MATH-RS562-",1,0,0);
    var bytes=File.ReadAllBytes(Under(root,"observation.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==15326 && Digest(candidate)==reportHash,"Observation digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"observation.json"));
    var expectedInputs=new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"}
        .Concat(new[]{"src/projects/dw.quantities","src/projects/dw.tools.math.ir"}.SelectMany(dir=>
            Directory.GetFiles(dir,"*",SearchOption.TopDirectoryOnly).Where(path=>
            path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(path)=="packages.lock.json")
            .Select(path=>path.Replace('\\','/')))).ToHashSet(StringComparer.Ordinal);
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"rid")=="win-x64" &&
            S(candidate,"architecture")=="X64" && !string.IsNullOrWhiteSpace(S(candidate,"os")) &&
            !B(candidate,"productionChanged") && !B(candidate,"publication"),"Host and observation scope.");
        var inputs=candidate["inputs"]!.AsObject();
        Need(inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs),"Complete source input roster.");
        foreach(var (path,digest) in inputs)
        {
            Need(Hash(Under(".",path))==digest!.GetValue<string>(),"Current source identity "+path);
            var copy=Under(root,path);
            Need(File.Exists(copy),"Retained source input "+path);
            if(!path.EndsWith("/packages.lock.json",StringComparison.Ordinal))
                Need(Hash(copy)==digest.GetValue<string>(),"Retained source identity "+path);
        }
        Need(Hash(fixture)==S(candidate,"fixtureSha256"),"Fixture identity.");
        foreach(var mode in new[]{"managed","trimmed","aot"})
            Need(Hash(Under(root,"consumers/"+mode+"/Program.cs"))==S(candidate,"fixtureSha256"),"Consumer fixture "+mode);
    }
    CheckScope(report);
    var modes=new[]{"managed","trimmed","aot"};
    string[] Args(JsonNode command)=>Arr(command,"arguments").Select(x=>x.GetValue<string>()).ToArray();
    string Full(string path)=>Path.GetFullPath(path);
    bool SamePath(string a,string b)=>string.Equals(Full(a),Full(b),StringComparison.OrdinalIgnoreCase);
    (string Mode,string Stage,string Outcome,string Codes)[] CheckResults(JsonNode candidate)
    {
        var commands=Arr(candidate,"commands");
        Need(commands.Length is >=8 and <=14,"Bounded command roster.");
        for(int index=0;index<commands.Length;index++)
        {
            var command=commands[index];
            var logName="command-"+(index+1).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt";
            Need(S(command,"log")==logName && Hash(Under(root,logName))==S(command,"sha256"),"Command log identity "+logName);
        }
        string Log(JsonNode command)=>File.ReadAllText(Under(root,S(command,"log")));
        Need(S(commands[0],"executable")=="dotnet" && Args(commands[0]).SequenceEqual(new[]{"--version"}) &&
            I(commands[0],"exit")==0 && Log(commands[0]).Trim()=="11.0.100","SDK observation.");
        Need(S(commands[1],"executable")=="dotnet" && Args(commands[1]).SequenceEqual(new[]{"--info"}) &&
            I(commands[1],"exit")==0 && Log(commands[1]).Contains("win-x64",StringComparison.OrdinalIgnoreCase),"Host RID observation.");
        var results=Arr(candidate,"results");
        Need(results.Select(x=>S(x,"mode")).SequenceEqual(modes,StringComparer.Ordinal),"Mode roster.");
        var summaries=new List<(string Mode,string Stage,string Outcome,string Codes)>();
        int cursor=2;
        foreach(var mode in modes)
        {
            var result=results.Single(x=>S(x,"mode")==mode);
            var project="consumers/"+mode+"/"+mode+".csproj";
            var output=Under(root,"published/"+mode);
            var entry=Under(output,mode+(mode=="managed"?".dll":".exe"));
            var projectXml=XDocument.Load(Under(root,project));
            string Property(string key)=>projectXml.Descendants(key).Single().Value;
            Need(Property("OutputType")=="Exe" && Property("RestorePackagesWithLockFile")=="true" &&
                Property("NuGetAudit")=="true" && Property("NuGetAuditMode")=="all" &&
                Property("SelfContained")== (mode=="managed"?"false":"true") &&
                (mode!="trimmed"||Property("PublishTrimmed")=="true") &&
                (mode!="aot"||Property("PublishAot")=="true") &&
                projectXml.Descendants("ProjectReference").Single().Attribute("Include")?.Value=="../../src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj","Consumer project scope "+mode);
            var stage=S(result,"stage");
            Need(new[]{"restore","locked-restore","publish","execution"}.Contains(stage,StringComparer.Ordinal),"Terminal stage "+mode);
            string[] common=["-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
            string[] ridArgs=mode=="managed"?[]:["-r","win-x64"];
            JsonNode Take(string expectedExecutable,string[] expectedArgs,bool absoluteExecutable=false)
            {
                Need(cursor<commands.Length,"Missing command "+mode);
                var command=commands[cursor++];
                Need((absoluteExecutable?SamePath(S(command,"executable"),expectedExecutable):S(command,"executable")==expectedExecutable) &&
                    Args(command).SequenceEqual(expectedArgs,StringComparer.Ordinal),"Command identity "+mode);
                return command;
            }
            JsonNode terminal=Take("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--use-lock-file"}.Concat(ridArgs).Concat(common).ToArray());
            if(stage!="restore")
            {
                Need(I(terminal,"exit")==0,"Initial restore "+mode);
                terminal=Take("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--locked-mode"}.Concat(ridArgs).Concat(common).ToArray());
                if(stage!="locked-restore")
                {
                    Need(I(terminal,"exit")==0,"Locked restore "+mode);
                    Need(File.Exists(Under(root,"consumers/"+mode+"/packages.lock.json")),"Retained consumer lock "+mode);
                    Need(cursor<commands.Length,"Missing publish "+mode);
                    var publishArgs=Args(commands[cursor]);
                    Need(publishArgs.Length>=8 && SamePath(publishArgs[6],output),"Publish output path "+mode);
                    terminal=Take("dotnet",new[]{"publish",project,"-c","Release","--no-restore","-o",publishArgs[6]}.Concat(ridArgs).Concat(common).ToArray());
                    if(stage=="execution")
                    {
                        Need(I(terminal,"exit")==0,"Publish success "+mode);
                        if(mode=="managed")
                        {
                            Need(cursor<commands.Length,"Managed execution command.");
                            var executionArgs=Args(commands[cursor]);
                            Need(executionArgs.Length==1 && SamePath(executionArgs[0],entry),"Managed entry path.");
                            terminal=Take("dotnet",executionArgs);
                        }
                        else terminal=Take(entry,Array.Empty<string>(),true);
                        var outputHashes=result["outputHashes"]!.AsObject();
                        Need(outputHashes.Count>0 && Directory.GetFiles(output,"*",SearchOption.AllDirectories)
                            .Select(x=>Path.GetRelativePath(output,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal)
                            .SetEquals(outputHashes.Select(x=>x.Key)),"Published output roster "+mode);
                        foreach(var (path,digest) in outputHashes)
                            Need(Hash(Under(output,path))==digest!.GetValue<string>(),"Output identity "+mode+"/"+path);
                        Need(Hash(entry)==S(result,"entrySha256"),"Published entry identity "+mode);
                    }
                }
            }
            var log=Log(terminal);
            var passed=stage=="execution" && I(terminal,"exit")==0 &&
                log.Split('\n').Any(x=>x.TrimEnd('\r')=="MATH-RS562-CONSUMER|goldens=5|refusals=1|rational=1/2|PASS") &&
                log.Split('\n').Any(x=>x.TrimEnd('\r')=="MATH-RS562-RUNTIME|dynamicCode="+(mode=="aot"?"false":"true"));
            Need(I(result,"exit")==I(terminal,"exit") &&
                S(result,"outcome")==(passed?"qualified-observation":"not-qualified") &&
                (stage=="execution"||I(terminal,"exit")!=0) && (mode!="managed"||passed),"Independent terminal disposition "+mode);
            string codes=string.Join(",",Regex.Matches(log,@"\b(?:IL|NU|MSB|NETSDK|CS|LNK)\d{4,5}\b").Select(x=>x.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
            summaries.Add((mode,stage,S(result,"outcome"),codes.Length==0?"none":codes));
        }
        Need(cursor==commands.Length,"Unexpected command evidence.");
        return summaries.ToArray();
    }
    var summaries=CheckResults(report);
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered),"altered-report-digest","MATH-RS563");
    var wrong=report.DeepClone();wrong["rid"]="linux-x64";Reject(()=>CheckScope(wrong),"substituted-rid","MATH-RS563");
    wrong=report.DeepClone();wrong["commands"]![0]!["sha256"]=new string('0',64);Reject(()=>CheckResults(wrong),"altered-log-digest","MATH-RS563");
    wrong=report.DeepClone();wrong["results"]![0]!["outcome"]="not-qualified";Reject(()=>CheckResults(wrong),"altered-managed-disposition","MATH-RS563");
    wrong=report.DeepClone();wrong["results"]![0]!["entrySha256"]=new string('0',64);Reject(()=>CheckResults(wrong),"altered-entry-digest","MATH-RS563");
    foreach(var item in summaries)
        Console.WriteLine("MATH-RS563-MODE|mode="+item.Mode+"|stage="+item.Stage+"|outcome="+item.Outcome+"|diagnostics="+item.Codes+"|PASS");
    Console.WriteLine("MATH-RS563-RETAINED-AOT-IR|rid=win-x64|modes=3|managedOracle=true|negativeControls=5|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckAotCodecsRandomObservation()
{
    const string fixture="docs/engineering/fixtures/M12AotCodecsRandomConsumer.cs";
    const string root="build/artifacts/m12-aot-codecs-random-red-cc39fd90906c";
    const string reportHash="8bda6fc50f92f73888fe6c16b426ac8373550ea2e677fe00f7567d9ff1b0d097";
    var ledger=Read("docs/engineering/m12-aot-codecs-random-evidence-rs564.json");
    Need(S(ledger,"sourceResultCommit")=="86b5ac75ad1ef158279ed6ae089e09a72c0dc57b" &&
        S(ledger,"reportPath")==".aura/workflow/reports/RS564/attempt-001.json" &&
        S(ledger,"executor")=="0.1.82" && S(ledger,"validationId")=="math-rs564-aot-codecs-random-observation" &&
        S(ledger,"workspace")==root && S(ledger,"reportSha256")==reportHash && I(ledger,"reportBytes")==23997,"Pinned observation ledger.");
    CheckReceipt(ledger,"RS564","MATH-RS564-",1,0,0);
    var bytes=File.ReadAllBytes(Under(root,"observation.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==23997 && Digest(candidate)==reportHash,"Observation digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"observation.json"));
    var expectedInputs=new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"}
        .Concat(new[]{"src/projects/dw.quantities","src/projects/dw.tools.math.ir","src/projects/dw.tools.math.codecs","src/projects/dw.tools.math.statistics"}.SelectMany(dir=>
            Directory.GetFiles(dir,"*",SearchOption.TopDirectoryOnly).Where(path=>
            path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(path)=="packages.lock.json")
            .Select(path=>path.Replace('\\','/')))).ToHashSet(StringComparer.Ordinal);
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"rid")=="win-x64" &&
            S(candidate,"architecture")=="X64" && !string.IsNullOrWhiteSpace(S(candidate,"os")) &&
            !B(candidate,"productionChanged") && !B(candidate,"publication"),"Host and observation scope.");
        var inputs=candidate["inputs"]!.AsObject();
        Need(inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs),"Complete source input roster.");
        foreach(var (path,digest) in inputs)
        {
            Need(Hash(Under(".",path))==digest!.GetValue<string>(),"Current source identity "+path);
            var copy=Under(root,path);
            Need(File.Exists(copy),"Retained source input "+path);
            if(!path.EndsWith("/packages.lock.json",StringComparison.Ordinal))
                Need(Hash(copy)==digest.GetValue<string>(),"Retained source identity "+path);
        }
        Need(Hash(fixture)==S(candidate,"fixtureSha256"),"Fixture identity.");
        foreach(var mode in new[]{"managed","trimmed","aot"})
            Need(Hash(Under(root,"consumers/"+mode+"/Program.cs"))==S(candidate,"fixtureSha256"),"Consumer fixture "+mode);
    }
    CheckScope(report);
    var modes=new[]{"managed","trimmed","aot"};
    string[] Args(JsonNode command)=>Arr(command,"arguments").Select(x=>x.GetValue<string>()).ToArray();
    string Full(string path)=>Path.GetFullPath(path);
    bool SamePath(string a,string b)=>string.Equals(Full(a),Full(b),StringComparison.OrdinalIgnoreCase);
    (string Mode,string Stage,string Outcome,string Codes)[] CheckResults(JsonNode candidate)
    {
        var commands=Arr(candidate,"commands");
        Need(commands.Length is >=8 and <=14,"Bounded command roster.");
        for(int index=0;index<commands.Length;index++)
        {
            var command=commands[index];
            var logName="command-"+(index+1).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt";
            Need(S(command,"log")==logName && Hash(Under(root,logName))==S(command,"sha256"),"Command log identity "+logName);
        }
        string Log(JsonNode command)=>File.ReadAllText(Under(root,S(command,"log")));
        Need(S(commands[0],"executable")=="dotnet" && Args(commands[0]).SequenceEqual(new[]{"--version"}) &&
            I(commands[0],"exit")==0 && Log(commands[0]).Trim()=="11.0.100","SDK observation.");
        Need(S(commands[1],"executable")=="dotnet" && Args(commands[1]).SequenceEqual(new[]{"--info"}) &&
            I(commands[1],"exit")==0 && Log(commands[1]).Contains("win-x64",StringComparison.OrdinalIgnoreCase),"Host RID observation.");
        var results=Arr(candidate,"results");
        Need(results.Select(x=>S(x,"mode")).SequenceEqual(modes,StringComparer.Ordinal),"Mode roster.");
        var summaries=new List<(string Mode,string Stage,string Outcome,string Codes)>();
        int cursor=2;
        foreach(var mode in modes)
        {
            var result=results.Single(x=>S(x,"mode")==mode);
            var project="consumers/"+mode+"/"+mode+".csproj";
            var output=Under(root,"published/"+mode);
            var entry=Under(output,mode+(mode=="managed"?".dll":".exe"));
            var projectXml=XDocument.Load(Under(root,project));
            string Property(string key)=>projectXml.Descendants(key).Single().Value;
            Need(Property("OutputType")=="Exe" && Property("RestorePackagesWithLockFile")=="true" &&
                Property("NuGetAudit")=="true" && Property("NuGetAuditMode")=="all" &&
                Property("SelfContained")== (mode=="managed"?"false":"true") &&
                (mode!="trimmed"||Property("PublishTrimmed")=="true") &&
                (mode!="aot"||Property("PublishAot")=="true") &&
                projectXml.Descendants("ProjectReference").Select(x=>x.Attribute("Include")?.Value).SequenceEqual(new[]{"../../src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj","../../src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj"},StringComparer.Ordinal),"Consumer project scope "+mode);
            var stage=S(result,"stage");
            Need(new[]{"restore","locked-restore","publish","execution"}.Contains(stage,StringComparer.Ordinal),"Terminal stage "+mode);
            string[] common=["-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
            string[] ridArgs=mode=="managed"?[]:["-r","win-x64"];
            JsonNode Take(string expectedExecutable,string[] expectedArgs,bool absoluteExecutable=false)
            {
                Need(cursor<commands.Length,"Missing command "+mode);
                var command=commands[cursor++];
                Need((absoluteExecutable?SamePath(S(command,"executable"),expectedExecutable):S(command,"executable")==expectedExecutable) &&
                    Args(command).SequenceEqual(expectedArgs,StringComparer.Ordinal),"Command identity "+mode);
                return command;
            }
            JsonNode terminal=Take("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--use-lock-file"}.Concat(ridArgs).Concat(common).ToArray());
            if(stage!="restore")
            {
                Need(I(terminal,"exit")==0,"Initial restore "+mode);
                terminal=Take("dotnet",new[]{"restore",project,"--configfile","NuGet.config","--locked-mode"}.Concat(ridArgs).Concat(common).ToArray());
                if(stage!="locked-restore")
                {
                    Need(I(terminal,"exit")==0,"Locked restore "+mode);
                    Need(File.Exists(Under(root,"consumers/"+mode+"/packages.lock.json")),"Retained consumer lock "+mode);
                    Need(cursor<commands.Length,"Missing publish "+mode);
                    var publishArgs=Args(commands[cursor]);
                    Need(publishArgs.Length>=8 && SamePath(publishArgs[6],output),"Publish output path "+mode);
                    terminal=Take("dotnet",new[]{"publish",project,"-c","Release","--no-restore","-o",publishArgs[6]}.Concat(ridArgs).Concat(common).ToArray());
                    if(stage=="execution")
                    {
                        Need(I(terminal,"exit")==0,"Publish success "+mode);
                        if(mode=="managed")
                        {
                            Need(cursor<commands.Length,"Managed execution command.");
                            var executionArgs=Args(commands[cursor]);
                            Need(executionArgs.Length==1 && SamePath(executionArgs[0],entry),"Managed entry path.");
                            terminal=Take("dotnet",executionArgs);
                        }
                        else terminal=Take(entry,Array.Empty<string>(),true);
                        var outputHashes=result["outputHashes"]!.AsObject();
                        Need(outputHashes.Count>0 && Directory.GetFiles(output,"*",SearchOption.AllDirectories)
                            .Select(x=>Path.GetRelativePath(output,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal)
                            .SetEquals(outputHashes.Select(x=>x.Key)),"Published output roster "+mode);
                        foreach(var (path,digest) in outputHashes)
                            Need(Hash(Under(output,path))==digest!.GetValue<string>(),"Output identity "+mode+"/"+path);
                        Need(Hash(entry)==S(result,"entrySha256"),"Published entry identity "+mode);
                    }
                }
            }
            var log=Log(terminal);
            var passed=stage=="execution" && I(terminal,"exit")==0 &&
                log.Split('\n').Any(x=>x.TrimEnd('\r')=="MATH-RS564-CONSUMER|codecGoldens=8|codecRefusals=5|rawWords=15|checkpoints=3|boundedResidues=5|rejectionBudget=true|signedRange=true|PASS") &&
                log.Split('\n').Any(x=>x.TrimEnd('\r')=="MATH-RS564-RUNTIME|dynamicCode="+(mode=="aot"?"false":"true"));
            Need(I(result,"exit")==I(terminal,"exit") &&
                S(result,"outcome")==(passed?"qualified-observation":"not-qualified") &&
                (stage=="execution"||I(terminal,"exit")!=0) && (mode!="managed"||passed),"Independent terminal disposition "+mode);
            string codes=string.Join(",",Regex.Matches(log,@"\b(?:IL|NU|MSB|NETSDK|CS|LNK)\d{4,5}\b").Select(x=>x.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
            summaries.Add((mode,stage,S(result,"outcome"),codes.Length==0?"none":codes));
        }
        Need(cursor==commands.Length,"Unexpected command evidence.");
        return summaries.ToArray();
    }
    int CheckLocks(JsonNode candidate)
    {
        var lockModes=candidate["lockHashesAfterLockedRestore"]!.AsObject();
        var expectedModes=Arr(candidate,"results").Where(x=>S(x,"stage") is "publish" or "execution").Select(x=>S(x,"mode")).ToHashSet(StringComparer.Ordinal);
        Need(lockModes.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedModes),"Locked restore mode roster.");
        int count=0;
        foreach(var (mode,node) in lockModes)
        {
            var hashes=node!.AsObject();
            var expected=expectedInputs.Where(x=>x.EndsWith("/packages.lock.json",StringComparison.Ordinal)).Append("consumers/"+mode+"/packages.lock.json").ToHashSet(StringComparer.Ordinal);
            Need(expected.Count==5 && hashes.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expected),"Exact lock roster "+mode);
            var retained=Under(root,"retained-locks/"+mode);
            Need(Directory.GetFiles(retained,"*",SearchOption.AllDirectories).Select(x=>Path.GetRelativePath(retained,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal).SetEquals(expected),"Retained lock file roster "+mode);
            foreach(var (path,digest) in hashes)
            {
                var file=Under(retained,path);
                Need(Hash(file)==digest!.GetValue<string>(),"Retained lock identity "+mode+"/"+path);
                var lockfile=Read(file);
                Need(lockfile["version"] is not null && lockfile["dependencies"] is JsonObject,"Lock structure "+mode+"/"+path);
                count++;
            }
        }
        return count;
    }
    var lockCount=CheckLocks(report);
    var summaries=CheckResults(report);
    var altered=(byte[])bytes.Clone();altered[0]^=1;Reject(()=>CheckDigest(altered),"altered-report-digest","MATH-RS565");
    var wrong=report.DeepClone();wrong["rid"]="linux-x64";Reject(()=>CheckScope(wrong),"substituted-rid","MATH-RS565");
    wrong=report.DeepClone();wrong["commands"]![0]!["sha256"]=new string('0',64);Reject(()=>CheckResults(wrong),"altered-log-digest","MATH-RS565");
    wrong=report.DeepClone();wrong["results"]![0]!["outcome"]="not-qualified";Reject(()=>CheckResults(wrong),"altered-managed-disposition","MATH-RS565");
    wrong=report.DeepClone();wrong["results"]![0]!["entrySha256"]=new string('0',64);Reject(()=>CheckResults(wrong),"altered-entry-digest","MATH-RS565");
    wrong=report.DeepClone();wrong["lockHashesAfterLockedRestore"]!["managed"]!["consumers/managed/packages.lock.json"]=new string('0',64);Reject(()=>CheckLocks(wrong),"altered-lock-digest","MATH-RS565");
    wrong=report.DeepClone();wrong["lockHashesAfterLockedRestore"]!["managed"]!.AsObject().Remove("consumers/managed/packages.lock.json");Reject(()=>CheckLocks(wrong),"missing-lock-entry","MATH-RS565");
    Console.WriteLine("MATH-RS565-LOCKS|files="+lockCount+"|perMode=true|PASS");
    foreach(var item in summaries)
        Console.WriteLine("MATH-RS565-MODE|mode="+item.Mode+"|stage="+item.Stage+"|outcome="+item.Outcome+"|diagnostics="+item.Codes+"|PASS");
    Console.WriteLine("MATH-RS565-RETAINED-AOT-CODECS-RANDOM|rid=win-x64|modes=3|managedOracle=true|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckAotAnalyzerObservation()
{
    const string root="build/artifacts/m12-aot-analyzers-b32b18f1d2a6";
    const string reportHash="6b49079b1b7f27f6a125952c597762bda9bed37993d3530c82d5c8069e5947a1";
    const string receiptPath=".aura/workflow/reports/RS567/attempt-001.json";
    const string validationId="math-rs567-aot-analyzers";
    var ledger=Read("docs/engineering/m12-aot-analyzer-evidence-rs567.json");
    Need(I(ledger,"schemaVersion")==1 &&
        S(ledger,"sourceResultCommit")=="26c2a7c6f36a72190b384e1ba680a5f9e38dc7a4" &&
        S(ledger,"reportPath")==receiptPath && S(ledger,"executor")=="0.1.82" &&
        S(ledger,"validationId")==validationId && S(ledger,"workspace")==root &&
        S(ledger,"reportSha256")==reportHash && I(ledger,"reportBytes")==16403,"Pinned observation ledger.");
    CheckReceipt(ledger,"RS567","MATH-RS567-",1,0,0);
    var receipt=Read(receiptPath);
    Need(!B(receipt,"correctionMode") && receipt["correctionSourceAttempt"] is null &&
        I(receipt["priorInvocationFailures"]!,"count")==0 &&
        S(receipt["git"]!,"commitMessage")=="test: observe isolated AOT trimming analyzer diagnostics",
        "Exact receipt disposition.");
    var validation=Arr(receipt,"validations").Single(x=>S(x,"Id")==validationId);
    Need(S(validation,"FileName")=="dotnet" &&
        Arr(validation,"Arguments").Select(x=>x.GetValue<string>()).SequenceEqual(
            new[]{"run","--file","docs/engineering/ProbeM12AotAnalyzers.cs","--","--check"},StringComparer.Ordinal),
        "Durable probe command.");
    var proof=Read(".workflow/runs/RS567/preparation-proof.json");
    Need(S(proof,"runId")=="RS567" && B(proof,"payloadCompiled") &&
        I(proof,"rehearsedValidationCount")==10,"Preparation proof.");
    var bytes=File.ReadAllBytes(Under(root,"observation.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==16403 && Digest(candidate)==reportHash,"Observation digest.");
    CheckDigest(bytes);
    var report=Read(Under(root,"observation.json"));
    string[] names=["dw.quantities","dw.tools.math.ir","dw.tools.math.codecs","dw.tools.math.statistics"];
    var expectedInputs=new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"}
        .Concat(names.SelectMany(name=>Directory.GetFiles("src/projects/"+name,"*",SearchOption.TopDirectoryOnly)
            .Where(path=>path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||
                Path.GetFileName(path)=="packages.lock.json").Select(path=>path.Replace('\\','/'))))
        .ToHashSet(StringComparer.Ordinal);
    var expectedLocks=names.Select(name=>"src/projects/"+name+"/packages.lock.json").ToHashSet(StringComparer.Ordinal);
    Need(expectedInputs.Count==46 && expectedInputs.Where(x=>x.EndsWith("/packages.lock.json",StringComparison.Ordinal))
        .ToHashSet(StringComparer.Ordinal).SetEquals(expectedLocks),"Pinned input count and lock roster.");
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1 && S(candidate,"sdk")=="11.0.100" && S(candidate,"rid")=="win-x64" &&
            !B(candidate,"productionChanged") && !B(candidate,"publication"),"SDK, host and observation scope.");
        var inputs=candidate["inputs"]!.AsObject();
        Need(inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs),"Complete source input roster.");
        foreach(var (path,digest) in inputs)
        {
            Need(Hash(Under(".",path))==digest!.GetValue<string>(),"Current source identity "+path);
            var copy=Under(root,path);
            Need(File.Exists(copy),"Retained source input "+path);
            if(!expectedLocks.Contains(path))
                Need(Hash(copy)==digest.GetValue<string>(),"Retained source identity "+path);
        }
    }
    CheckScope(report);
    string[] flags=["-p:EnableTrimAnalyzer=true","-p:EnableAotAnalyzer=true","-p:EnableSingleFileAnalyzer=true",
        "-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror"];
    string[] Expected(string name,string stage)
    {
        var path="src/projects/"+name+"/"+name+".csproj";
        string[] command=stage switch
        {
            "restore"=>["restore",path,"--configfile","NuGet.config","--use-lock-file"],
            "locked"=>["restore",path,"--configfile","NuGet.config","--locked-mode"],
            "build"=>["build",path,"-c","Release","--no-restore","--no-incremental"],
            _=>throw new InvalidDataException("Unknown analyzer stage.")
        };
        return command.Concat(flags).ToArray();
    }
    string[] CheckResults(JsonNode candidate)
    {
        var commands=Arr(candidate,"commands");
        Need(commands.Length==14,"Exact command count.");
        string CheckCommand(int index,string[] expected)
        {
            var command=commands[index];
            var logName="command-"+(index+1).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt";
            Need(S(command,"executable")=="dotnet" &&
                Arr(command,"arguments").Select(x=>x.GetValue<string>()).SequenceEqual(expected,StringComparer.Ordinal) &&
                I(command,"exit")==0 && S(command,"log")==logName,"Exact command and successful exit "+index);
            var log=Under(root,logName);
            Need(new FileInfo(log).Length is >0 and <=8388608 && Hash(log)==S(command,"sha256"),"Command log identity "+logName);
            return File.ReadAllText(log);
        }
        Need(CheckCommand(0,["--version"]).Trim()=="11.0.100","SDK log.");
        Need(!string.IsNullOrWhiteSpace(CheckCommand(1,["--info"])),"Host log.");
        var results=Arr(candidate,"results");
        Need(results.Length==names.Length,"Exact result roster.");
        var projected=new List<string>();
        for(int i=0;i<names.Length;i++)
        {
            var name=names[i];
            var result=results[i];
            Need(S(result,"name")==name && S(result,"stage")=="build" && I(result,"exit")==0,"Completed build "+name);
            CheckCommand(2+3*i,Expected(name,"restore"));
            CheckCommand(3+3*i,Expected(name,"locked"));
            var output=CheckCommand(4+3*i,Expected(name,"build"));
            var codes=Regex.Matches(output,@"\b(?:IL|NU|MSB|NETSDK|CS)\d{4,5}\b")
                .Select(x=>x.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            Need(codes.SequenceEqual(Arr(result,"diagnostics").Select(x=>x.GetValue<string>()),StringComparer.Ordinal) &&
                codes.Length==0,"Independently reconstructed diagnostic codes "+name);
            projected.Add("MATH-RS567-ANALYZER|assembly="+name+"|exit=0|codes=none|OBSERVED");
        }
        projected.Add("MATH-RS567-AOT-ANALYZER-OBSERVATION|workspace="+root+"|reportSha256="+reportHash+
            "|reportBytes=16403|rid=win-x64|projects=4|productionChanged=false|publication=false|PASS");
        Need(projected.SequenceEqual(Arr(ledger,"markers").Select(x=>x.GetValue<string>()),StringComparer.Ordinal),
            "Reconstructed durable marker projection.");
        return projected.ToArray();
    }
    int CheckLocks(JsonNode candidate)
    {
        var results=Arr(candidate,"results");
        Need(results.Length==names.Length,"Lock result roster.");
        int count=0;
        for(int i=0;i<names.Length;i++)
        {
            var result=results[i];
            Need(S(result,"name")==names[i],"Lock result identity.");
            var locks=result["lockHashes"]!.AsObject();
            Need(locks.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedLocks),"Exact lock digest roster.");
            var retained=Under(root,"retained-locks/"+names[i]);
            Need(Directory.GetFiles(retained,"*",SearchOption.AllDirectories)
                .Select(x=>Path.GetRelativePath(retained,x).Replace('\\','/')).ToHashSet(StringComparer.Ordinal)
                .SetEquals(expectedLocks),"Exact retained lock file roster "+names[i]);
            foreach(var (path,digest) in locks)
            {
                Need(Hash(Under(retained,path))==digest!.GetValue<string>(),"Retained lock identity "+names[i]+"/"+path);
                count++;
            }
        }
        Need(count==16,"Retained lock count.");
        return count;
    }
    var projected=CheckResults(report);
    int lockCount=CheckLocks(report);
    var altered=(byte[])bytes.Clone();altered[0]^=1;
    Reject(()=>CheckDigest(altered),"altered-report-digest","MATH-RS568");
    var wrong=report.DeepClone();wrong["rid"]="linux-x64";
    Reject(()=>CheckScope(wrong),"substituted-rid","MATH-RS568");
    wrong=report.DeepClone();wrong["inputs"]!.AsObject().Remove("global.json");
    Reject(()=>CheckScope(wrong),"missing-source-input","MATH-RS568");
    wrong=report.DeepClone();wrong["commands"]![4]!["arguments"]!.AsArray().RemoveAt(6);
    Reject(()=>CheckResults(wrong),"missing-analyzer-flag","MATH-RS568");
    wrong=report.DeepClone();wrong["commands"]![3]!["arguments"]![4]="--use-lock-file";
    Reject(()=>CheckResults(wrong),"unlocked-restore","MATH-RS568");
    wrong=report.DeepClone();wrong["commands"]![4]!["sha256"]=new string('0',64);
    Reject(()=>CheckResults(wrong),"altered-log-digest","MATH-RS568");
    wrong=report.DeepClone();wrong["results"]![0]!["diagnostics"]!.AsArray().Add("IL2026");
    Reject(()=>CheckResults(wrong),"altered-diagnostic-projection","MATH-RS568");
    wrong=report.DeepClone();wrong["results"]![0]!["exit"]=1;
    Reject(()=>CheckResults(wrong),"altered-build-disposition","MATH-RS568");
    wrong=report.DeepClone();wrong["results"]![0]!["lockHashes"]![expectedLocks.Order(StringComparer.Ordinal).First()]=new string('0',64);
    Reject(()=>CheckLocks(wrong),"altered-lock-digest","MATH-RS568");
    wrong=report.DeepClone();wrong["results"]![0]!["lockHashes"]!.AsObject().Remove(expectedLocks.Order(StringComparer.Ordinal).First());
    Reject(()=>CheckLocks(wrong),"missing-lock-entry","MATH-RS568");
    foreach(var marker in projected.Take(names.Length))
        Console.WriteLine(marker.Replace("MATH-RS567-","MATH-RS568-",StringComparison.Ordinal).Replace("|OBSERVED","|PASS",StringComparison.Ordinal));
    Console.WriteLine("MATH-RS568-LOCKS|files="+lockCount+"|perProject=true|PASS");
    Console.WriteLine("MATH-RS568-RETAINED-AOT-ANALYZERS|rid=win-x64|projects=4|inputs=46|commands=14|negativeControls=10|rebuild=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckAotSupportDisposition()
{
    string[] names=["dw.quantities","dw.tools.math.ir","dw.tools.math.codecs","dw.tools.math.statistics"];
    string[][] direct=[[],["dw.quantities"],["dw.tools.math.ir"],["dw.quantities"]];
    string[][] transitive=[[],["dw.quantities"],["dw.quantities","dw.tools.math.ir"],["dw.quantities"]];
    void NoCompatibilityClaim(XDocument project)
    {
        Need(!project.Descendants().Any(x=>x.Name.LocalName is "IsAotCompatible" or "IsTrimmable" or
            "IsAotCompatibleAttribute" or "IsTrimmableAttribute"),"No blanket compatibility metadata.");
    }
    NoCompatibilityClaim(Xml("Directory.Build.props"));
    NoCompatibilityClaim(Xml("Directory.Packages.props"));
    var props=Xml("Directory.Build.props");
    Need(props.Descendants("TargetFramework").Single().Value=="net11.0" &&
        props.Descendants("LangVersion").Single().Value=="15.0","Stable framework and language.");
    for(int i=0;i<names.Length;i++)
    {
        var name=names[i];
        var dir="src/projects/"+name;
        var project=Xml(dir+"/"+name+".csproj");
        NoCompatibilityClaim(project);
        Need(project.Descendants("PackageId").Single().Value==name &&
            project.Descendants("IsPackable").Single().Value=="true" &&
            project.Descendants("RestorePackagesWithLockFile").Single().Value=="true" &&
            !project.Descendants("PackageReference").Any(),"Packable project identity "+name);
        var refs=project.Descendants("ProjectReference").Select(x=>(string?)x.Attribute("Include")).ToArray();
        Need(refs.SequenceEqual(direct[i].Select(n=>"../"+n+"/"+n+".csproj"),StringComparer.Ordinal),
            "Direct project dependency "+name);
        var dependencies=Read(dir+"/packages.lock.json")["dependencies"]!.AsObject();
        Need(dependencies.Count==1 && dependencies.ContainsKey("net11.0"),"Locked target "+name);
        var entries=dependencies["net11.0"]!.AsObject();
        Need(entries.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(transitive[i]) &&
            entries.All(x=>S(x.Value!,"type")=="Project"),"Locked project graph "+name);
        Console.WriteLine("MATH-RS569-PACKAGE|id="+name+"|sourceGraph=qualified-scope|packageConsumer=unqualified|annotations=false|PASS");
    }
    string[] ReceiptMarkers(string run,string subject,string validationId)
    {
        var r=Read(".aura/workflow/reports/"+run+"/attempt-001.json");
        Need(S(r,"runId")==run && S(r,"outcome")=="succeeded" && I(r,"attempt")==1 &&
            S(r["executor"]!,"toolVersion")=="0.1.82" && S(r["git"]!,"commitMessage")==subject &&
            !B(r,"correctionMode") && I(r["priorInvocationFailures"]!,"count")==0 &&
            B(r["priorInvocationFailures"]!,"firstPassSucceeded") && Arr(r,"boundaryViolations").Length==0,
            "Delivered receipt "+run);
        var v=Arr(r,"validations").Single(x=>S(x,"Id")==validationId);
        Need(I(v,"ExitCode")==0 && !B(v,"TimedOut") && !B(v,"Cancelled"),"Validation receipt "+run);
        return S(v,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r'))
            .Where(x=>x.StartsWith("MATH-"+run+"-",StringComparison.Ordinal)).ToArray();
    }
    var ir=ReceiptMarkers("RS563","test: verify retained Native AOT and trimming IR evidence","math-rs563-retained-aot-ir");
    var codecs=ReceiptMarkers("RS565","test: verify retained Native AOT and trimming codecs random evidence","math-rs565-retained-aot-codecs-random");
    var analyzers=ReceiptMarkers("RS568","test: verify retained AOT trimming analyzer evidence","math-rs568-retained-aot-analyzers");
    foreach(var (run,markers,negativeCount) in new[]{("RS563",ir,5),("RS565",codecs,7)})
    {
        Need(markers.Count(x=>x.StartsWith("MATH-"+run+"-NEGATIVE|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal))==negativeCount,
            "Deployment negative controls "+run);
        foreach(var mode in new[]{"managed","trimmed","aot"})
            Need(markers.Contains("MATH-"+run+"-MODE|mode="+mode+"|stage=execution|outcome=qualified-observation|diagnostics=none|PASS",StringComparer.Ordinal),
                "Deployment scope "+run+"/"+mode);
    }
    Need(ir.Contains("MATH-RS563-RETAINED-AOT-IR|rid=win-x64|modes=3|managedOracle=true|negativeControls=5|rebuild=false|replay=false|productionChanged=false|publication=false|PASS") &&
        codecs.Contains("MATH-RS565-LOCKS|files=15|perMode=true|PASS") &&
        codecs.Contains("MATH-RS565-RETAINED-AOT-CODECS-RANDOM|rid=win-x64|modes=3|managedOracle=true|negativeControls=7|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"),
        "Deployment observation boundary.");
    Need(analyzers.Count(x=>x.StartsWith("MATH-RS568-NEGATIVE|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal))==10 &&
        analyzers.Contains("MATH-RS568-LOCKS|files=16|perProject=true|PASS") &&
        analyzers.Contains("MATH-RS568-RETAINED-AOT-ANALYZERS|rid=win-x64|projects=4|inputs=46|commands=14|negativeControls=10|rebuild=false|replay=false|productionChanged=false|publication=false|PASS"),
        "Analyzer observation boundary.");
    foreach(var name in names)
        Need(analyzers.Contains("MATH-RS568-ANALYZER|assembly="+name+"|exit=0|codes=none|PASS"),"Analyzer scope "+name);
    var decision=File.ReadAllText("docs/planning/decisions/m12-aot-trimming-support-disposition-rs569.md");
    foreach(var token in new[]{"RS562 final lock hashes remain unrecorded","not a single-file deployment qualification",
        "package-consumer trimming/AOT remain unqualified","not a trace of evaluated MSBuild properties","GREEN remains in progress"})
        Need(decision.Contains(token,StringComparison.Ordinal),"Decision limitation "+token);
    Console.WriteLine("MATH-RS569-AOT-SUPPORT-DISPOSITION|rid=win-x64|sourceConsumers=2|deployments=6|analyzerProjects=4|packageConsumers=unqualified|annotations=false|replay=false|productionChanged=false|publication=false|PASS");
}

static void CheckModernizedPerformanceComparison()
{
    var expected=new (int Measurement,int Verification,int Integration,string Workload,double Timing,double Baseline,double Candidate)[]
    {
        (486,487,490,"binary64-decode-dyadic-long",0.6821728691476591,528,456),
        (506,507,509,"exact-shuffled-rank",0.12736027190332327,131168,131168),
        (506,507,509,"exact-shuffled-type7",0.11139342285116989,131168,131168),
        (506,507,509,"exact-repeated-type7",0.098515672947969,131168,131168),
        (506,507,509,"exact-long-bits-rank",0.26969864528614873,12250864,1993440),
        (514,515,517,"numerical-dot-long",0.4266174554928354,0,0),
        (514,515,517,"numerical-matrix-vector",0.5468364831552999,1144,1144),
        (514,515,517,"numerical-matrix-product-budget",0.5583103764921947,16512,16512),
        (518,519,521,"numerical-matrix-add",0.3807935545352161,65664,32856),
        (518,519,521,"numerical-matrix-vector",0.875801282051282,1144,592),
        (518,519,521,"numerical-matrix-product-budget",0.6704096485755875,16512,8280),
        (554,555,553,"scalar",0.6449051610057345,1072,688),
        (554,555,553,"historical-corpus",0.6555902537539503,1890.1333333333334,1060.8)
    };
    var cache=new Dictionary<int,string[]>();
    string[] ReadMarkers(int id)
    {
        if(cache.TryGetValue(id,out var cached))return cached;
        var run="RS"+id;
        var receipt=Read(".aura/workflow/reports/"+run+"/attempt-001.json");
        Need(S(receipt,"runId")==run&&S(receipt,"outcome")=="succeeded"&&I(receipt,"attempt")==1&&
            S(receipt["executor"]!,"toolVersion")=="0.1.82"&&Arr(receipt,"boundaryViolations").Length==0,
            "Delivered comparison receipt "+run);
        var validations=Arr(receipt,"validations");
        Need(validations.Length>0&&validations.All(v=>I(v,"ExitCode")==0&&!B(v,"TimedOut")&&!B(v,"Cancelled")),
            "Successful comparison validations "+run);
        var markers=validations.SelectMany(v=>S(v,"StandardOutput").Split('\n'))
            .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-"+run+"-",StringComparison.Ordinal)).ToArray();
        cache.Add(id,markers);
        return markers;
    }
    var document=File.ReadAllText("docs/planning/decisions/m12-modernized-performance-comparison-rs572.md");
    var culture=System.Globalization.CultureInfo.InvariantCulture;
    foreach(var row in expected)
    {
        double timing,baseline,candidate;
        if(row.Measurement==554)
        {
            var marker=ReadMarkers(555).Single(x=>x.StartsWith("MATH-RS555-PAIR-SUMMARY|workload="+row.Workload+"|",StringComparison.Ordinal));
            var fields=marker.Split('|').Skip(1).SkipLast(1).Select(x=>x.Split('=',2)).ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
            double Number(string key)=>double.Parse(fields[key],culture);
            timing=Number("timingRatio");baseline=Number("baselineBytes");candidate=Number("candidateBytes");
            Need(ReadMarkers(555).Any(x=>x.StartsWith("MATH-RS555-RETAINED-INTEGRATED-JSON-MEASUREMENT|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal)),
                "Independent integrated measurement evidence.");
            _=ReadMarkers(553);
        }
        else
        {
            var prefix="MATH-RS"+row.Measurement+"-WORKLOAD|";
            var observation=ReadMarkers(row.Measurement).Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))
                .Select(x=>JsonNode.Parse(x[prefix.Length..])!).Single(x=>S(x,"Workload")==row.Workload);
            var ratios=Arr(observation,"PairedRatios").Select(x=>x.GetValue<double>()).Order().ToArray();
            Need(ratios.Length==3&&ratios.All(x=>double.IsFinite(x)&&x>0),"Paired ratio roster.");
            timing=ratios[1];baseline=observation["BaselineBytes"]!.GetValue<double>();candidate=observation["CandidateBytes"]!.GetValue<double>();
            Need(timing==observation["MedianPairedRatio"]!.GetValue<double>()&&
                ReadMarkers(row.Verification).Any(x=>x.Contains("|eligible=true|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal)),
                "Independent eligibility evidence.");
            _=ReadMarkers(row.Integration);
        }
        Need(timing==row.Timing&&baseline==row.Baseline&&candidate==row.Candidate,
            "Exact comparison projection "+row.Workload);
        var line="| "+row.Workload+" | RS"+row.Measurement+" / RS"+row.Verification+" | "+
            timing.ToString("F6",culture)+" | "+baseline.ToString("R",culture)+" | "+candidate.ToString("R",culture)+" |";
        Need(document.Contains(line,StringComparison.Ordinal),"Document projection "+row.Workload);
    }
    Need(ReadMarkers(571).Any(x=>x.Contains("|fullPassed=2755|failed=0|skipped=0|",StringComparison.Ordinal)&&x.EndsWith("|PASS",StringComparison.Ordinal)),
        "Modernized full baseline prerequisite.");
    Console.WriteLine("MATH-RS572-PERFORMANCE-COMPARISON|rows=13|admittedImprovements=5|fullPassed=2755|historicalFullPassed=2722|pooled=false|newMeasurements=false|productionChanged=false|publication=false|PASS");
}

static void CheckModernizedPackageCandidates()
{
    const string root="build/artifacts/m12-rs573-f5991b07b064";
    const string version="20260.20261202.1001-rs573";
    const string reportHash="e28eb1d536056a75450715b02d18ec298f709bd8fb8c7845731298a06b5bbb10";
    var ledger=Read("docs/engineering/m12-modernized-package-evidence-rs573.json");
    Need(I(ledger,"schemaVersion")==1&&S(ledger,"sourceResultCommit")=="3d2879fd7233dfe1af46df75b6e6dfc5e61de121"&&
        S(ledger,"reportPath")==".aura/workflow/reports/RS573/attempt-001.json"&&S(ledger,"executor")=="0.1.82"&&
        S(ledger,"validationId")=="math-rs573-package-candidates"&&S(ledger,"workspace")==root&&
        S(ledger,"reportSha256")==reportHash&&I(ledger,"reportBytes")==23533,"Pinned package evidence.");
    CheckReceipt(ledger,"RS573","MATH-RS573-",1,0,0);
    var receipt=Read(S(ledger,"reportPath"));
    Need(!B(receipt,"correctionMode")&&I(receipt["priorInvocationFailures"]!,"count")==0&&
        S(receipt["git"]!,"commitMessage")=="test: qualify isolated modernized package candidates","Receipt lineage.");
    var bytes=File.ReadAllBytes(Under(root,"candidate-identities.json"));
    void CheckDigest(byte[] candidate)=>Need(candidate.Length==23533&&Digest(candidate)==reportHash,"Candidate report identity.");
    CheckDigest(bytes);
    var report=Read(Under(root,"candidate-identities.json"));
    string[] expectedInputs=[
        "Directory.Build.props",
        "Directory.Packages.props",
        "NuGet.config",
        "docs/distribution/m5-package-notices.md",
        "docs/distribution/m5-package-readme.md",
        "global.json",
        "src/projects/dw.quantities.expression/ExactSelection.cs",
        "src/projects/dw.quantities.expression/ExpressionDiagnostics.cs",
        "src/projects/dw.quantities.expression/ExpressionParser.cs",
        "src/projects/dw.quantities.expression/dw.quantities.expression.csproj",
        "src/projects/dw.quantities.expression/packages.lock.json",
        "src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs",
        "src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs",
        "src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs",
        "src/projects/dw.quantities.standard/PureUnitConverter.cs",
        "src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs",
        "src/projects/dw.quantities.standard/StandardUnitCatalog.cs",
        "src/projects/dw.quantities.standard/dw.quantities.standard.csproj",
        "src/projects/dw.quantities.standard/packages.lock.json",
        "src/projects/dw.quantities/ApproximateEquivalence.cs",
        "src/projects/dw.quantities/DimensionVector.cs",
        "src/projects/dw.quantities/ExactBinaryNumber.cs",
        "src/projects/dw.quantities/ExactComparisonPolicy.cs",
        "src/projects/dw.quantities/ExactDecimalFormatter.cs",
        "src/projects/dw.quantities/ExactRational.cs",
        "src/projects/dw.quantities/ExactRationalBudget.cs",
        "src/projects/dw.quantities/Quantity.cs",
        "src/projects/dw.quantities/UnitDefinition.cs",
        "src/projects/dw.quantities/dw.quantities.csproj",
        "src/projects/dw.quantities/packages.lock.json",
        "src/projects/dw.tools.math.analysis/BoundedDifferentialAnalysis64.cs",
        "src/projects/dw.tools.math.analysis/BoundedUnivariateAnalysis64.cs",
        "src/projects/dw.tools.math.analysis/CurveBoundaryAudit64.cs",
        "src/projects/dw.tools.math.analysis/CurvePoint64.cs",
        "src/projects/dw.tools.math.analysis/DifferentialBoundaryAudit64.cs",
        "src/projects/dw.tools.math.analysis/M6W01C01Contract.cs",
        "src/projects/dw.tools.math.analysis/UnivariateBoundaryAudit64.cs",
        "src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj",
        "src/projects/dw.tools.math.analysis/packages.lock.json",
        "src/projects/dw.tools.math.codecs/BoundedLatexImporter.cs",
        "src/projects/dw.tools.math.codecs/CanonicalDisplayBoundaryAudit.cs",
        "src/projects/dw.tools.math.codecs/CanonicalMathNotation.cs",
        "src/projects/dw.tools.math.codecs/ExactMathMlInterop.cs",
        "src/projects/dw.tools.math.codecs/ExactOfficeOmmlCodec.cs",
        "src/projects/dw.tools.math.codecs/LatexImportBoundaryAudit.cs",
        "src/projects/dw.tools.math.codecs/MarkdownUnicodeMathCodec.cs",
        "src/projects/dw.tools.math.codecs/MathDisplayBoundaryAudit.cs",
        "src/projects/dw.tools.math.codecs/MathMlBoundaryAudit.cs",
        "src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj",
        "src/projects/dw.tools.math.codecs/packages.lock.json",
        "src/projects/dw.tools.math.composition/ExactQuantityPipeline.cs",
        "src/projects/dw.tools.math.composition/ExactReplayContracts.cs",
        "src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs",
        "src/projects/dw.tools.math.composition/OperationContracts.cs",
        "src/projects/dw.tools.math.composition/dw.tools.math.composition.csproj",
        "src/projects/dw.tools.math.composition/packages.lock.json",
        "src/projects/dw.tools.math.distribution/ExactMathVerticalRunner.cs",
        "src/projects/dw.tools.math.distribution/ExactVerticalBoundaryAudit.cs",
        "src/projects/dw.tools.math.distribution/ExactVerticalContracts.cs",
        "src/projects/dw.tools.math.distribution/MathLocalReleaseQualification.cs",
        "src/projects/dw.tools.math.distribution/MathPackageRuntimeSurfaceAudit.cs",
        "src/projects/dw.tools.math.distribution/dw.tools.math.distribution.csproj",
        "src/projects/dw.tools.math.distribution/packages.lock.json",
        "src/projects/dw.tools.math.foundation/FoundationContract.cs",
        "src/projects/dw.tools.math.foundation/dw.tools.math.foundation.csproj",
        "src/projects/dw.tools.math.foundation/packages.lock.json",
        "src/projects/dw.tools.math.ir/IrCanonicalHashes.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonGuard.cs",
        "src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs",
        "src/projects/dw.tools.math.ir/IrGraphLimits.cs",
        "src/projects/dw.tools.math.ir/IrMatrix.cs",
        "src/projects/dw.tools.math.ir/IrModel.cs",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj",
        "src/projects/dw.tools.math.ir/packages.lock.json",
        "src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs",
        "src/projects/dw.tools.math.numerics/NumericalMatrices.cs",
        "src/projects/dw.tools.math.numerics/RationalBinary64Conversion.cs",
        "src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj",
        "src/projects/dw.tools.math.numerics/packages.lock.json",
        "src/projects/dw.tools.math.scientific/BoundedExactScientific.cs",
        "src/projects/dw.tools.math.scientific/BoundedFinancialMath64.cs",
        "src/projects/dw.tools.math.scientific/BoundedScientificAggregate64.cs",
        "src/projects/dw.tools.math.scientific/ExactScientificBoundaryAudit.cs",
        "src/projects/dw.tools.math.scientific/ExactScientificContracts.cs",
        "src/projects/dw.tools.math.scientific/FiniteGeometry64.cs",
        "src/projects/dw.tools.math.scientific/FiniteGeometryBoundaryAudit64.cs",
        "src/projects/dw.tools.math.scientific/FiniteSignal64.cs",
        "src/projects/dw.tools.math.scientific/FiniteSignalBoundaryAudit64.cs",
        "src/projects/dw.tools.math.scientific/FiniteUniformSeries64.cs",
        "src/projects/dw.tools.math.scientific/FiniteUniformSeriesBoundaryAudit64.cs",
        "src/projects/dw.tools.math.scientific/M6W02C03BoundaryAggregate64.cs",
        "src/projects/dw.tools.math.scientific/M6W02C03Contract.cs",
        "src/projects/dw.tools.math.scientific/M6W02C04Boundary64.cs",
        "src/projects/dw.tools.math.scientific/M6W02C04Contract.cs",
        "src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs",
        "src/projects/dw.tools.math.scientific/SpecialFunctionBoundaryAudit64.cs",
        "src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs",
        "src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj",
        "src/projects/dw.tools.math.scientific/packages.lock.json",
        "src/projects/dw.tools.math.statistics/BernoulliDistribution64.cs",
        "src/projects/dw.tools.math.statistics/ContinuousUniformDistribution64.cs",
        "src/projects/dw.tools.math.statistics/CorrelationStatistics64.cs",
        "src/projects/dw.tools.math.statistics/DescriptiveStatistics64.cs",
        "src/projects/dw.tools.math.statistics/FrequencyWeightedStatistics64.cs",
        "src/projects/dw.tools.math.statistics/QuantileStatistics64.cs",
        "src/projects/dw.tools.math.statistics/SplitMix64PositionCodec.cs",
        "src/projects/dw.tools.math.statistics/SplitMix64Random.cs",
        "src/projects/dw.tools.math.statistics/StreamingMoments64.cs",
        "src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj",
        "src/projects/dw.tools.math.statistics/packages.lock.json",
        "src/projects/dw.tools.math.symbolics/SymbolicBoundedExecution.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicDerivativePointAnalysis.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicExactDifferentiation.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicExactPolynomialCalculus.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicExactRealSolving.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicExactTransformations.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicProviderResultAdmission.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicRationalCancellationBridge.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicRealCalculusBoundaries.cs",
        "src/projects/dw.tools.math.symbolics/SymbolicRootAudit.cs",
        "src/projects/dw.tools.math.symbolics/dw.tools.math.symbolics.csproj",
        "src/projects/dw.tools.math.symbolics/packages.lock.json"
    ];
    var projects=expectedInputs.Where(x=>x.EndsWith(".csproj",StringComparison.Ordinal)).ToDictionary(
        x=>Path.GetFileNameWithoutExtension(x),x=>x,StringComparer.Ordinal);
    Need(projects.Count==13,"Exact producer roster.");
    string[] Names(JsonNode candidate,string key)=>candidate[key]!.AsObject().Select(x=>x.Key).ToArray();
    void CheckScope(JsonNode candidate)
    {
        Need(I(candidate,"schemaVersion")==1&&S(candidate,"sdk")=="11.0.100"&&S(candidate,"tfm")=="net11.0"&&
            S(candidate,"version")==version&&B(candidate,"audit")&&!B(candidate,"publication")&&!B(candidate,"reservation"),
            "Candidate scope.");
        var inputs=candidate["sourceIdentities"]!.AsObject();
        Need(inputs.Count==123&&inputs.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(expectedInputs),
            "Exact source roster.");
        foreach(var (path,digest) in inputs)
        {
            Need(Hash(Under(".",path))==digest!.GetValue<string>(),"Current source identity "+path);
            if(!path.EndsWith(".csproj",StringComparison.Ordinal)&&!path.EndsWith("/packages.lock.json",StringComparison.Ordinal)&&
                path!="Directory.Packages.props"&&path!="NuGet.config")
                Need(Hash(Under(root,"producer/"+path))==digest.GetValue<string>(),"Copied source identity "+path);
        }
    }
    CheckScope(report);
    var graph=new Dictionary<string,string[]>(StringComparer.Ordinal);
    foreach(var (id,path) in projects)
    {
        var original=Xml(path);
        Need(original.Descendants("PackageId").Single().Value==id&&original.Descendants("AssemblyName").Single().Value==id,
            "Source project identity "+id);
        graph.Add(id,original.Descendants("ProjectReference").Select(x=>Path.GetFileNameWithoutExtension((string)x.Attribute("Include")!))
            .Order(StringComparer.Ordinal).ToArray());
    }
    Need(graph.Values.Sum(x=>x.Length)==16&&graph.Values.SelectMany(x=>x).All(projects.ContainsKey),"Source package graph.");
    var ordered=new List<string>();
    var visiting=new HashSet<string>(StringComparer.Ordinal);
    void Visit(string id)
    {
        if(ordered.Contains(id,StringComparer.Ordinal))return;
        Need(visiting.Add(id),"Cyclic graph.");
        foreach(var dependency in graph[id])Visit(dependency);
        visiting.Remove(id);ordered.Add(id);
    }
    foreach(var id in graph.Keys.Order(StringComparer.Ordinal))Visit(id);
    var config=Xml(Under(root,"producer/NuGet.config"));
    Need(config.Descendants("packageSources").Single().Elements().Select(x=>x.Name.LocalName).SequenceEqual(new[]{"clear"})&&
        config.Descendants("auditSources").Single().Elements("add").Single().Attribute("value")?.Value=="https://api.nuget.org/v3/index.json",
        "Isolated resolution and audit source.");
    Need(Xml(Under(root,"producer/Directory.Packages.props")).Descendants("ManagePackageVersionsCentrally").Single().Value=="false"&&
        !Xml(Under(root,"producer/Directory.Build.targets")).Root!.Elements().Any(),"Isolated producer settings.");
    void CheckGraph(JsonNode candidate)
    {
        foreach(var key in new[]{"graph","archiveHashes","dllHashes","lockHashes","projectHashes"})
            Need(Names(candidate,key).ToHashSet(StringComparer.Ordinal).SetEquals(projects.Keys),"Package identity roster "+key);
        Need(Arr(candidate,"ordered").Select(x=>x.GetValue<string>()).SequenceEqual(ordered,StringComparer.Ordinal),"Topological order.");
        foreach(var id in ordered)
            Need(candidate["graph"]![id]!.AsArray().Select(x=>x!.GetValue<string>()).SequenceEqual(graph[id],StringComparer.Ordinal),
                "Exact dependency graph "+id);
    }
    CheckGraph(report);
    string Value(JsonNode candidate,string key,string id)=>S(candidate[key]!,id);
    string ProjectDir(string id)=>projects[id][..projects[id].LastIndexOf('/')];
    void CheckProjectsAndLocks(JsonNode candidate)
    {
        foreach(var id in ordered)
        {
            var path=projects[id];
            var transformed=Under(root,"producer/"+path);
            Need(Hash(transformed)==Value(candidate,"projectHashes",id),"Transformed project hash "+id);
            // Use the producer's XML load semantics and compare after its save/read round trip.
            // Ignore formatting whitespace, not property values, attributes, or element order.
            var expected=XDocument.Load(path);
            expected.Descendants("Version").Single().AddAfterSelf(new XElement("PackageVersion",version));
            foreach(var reference in expected.Descendants("ProjectReference").ToArray())
                reference.ReplaceWith(new XElement("PackageReference",new XAttribute("Include",
                    Path.GetFileNameWithoutExtension((string)reference.Attribute("Include")!)),new XAttribute("Version","["+version+"]")));
            using var expectedStream=new MemoryStream();
            expected.Save(expectedStream);
            expectedStream.Position=0;
            using var expectedReader=XmlReader.Create(expectedStream,new XmlReaderSettings
                {DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,IgnoreWhitespace=true,MaxCharactersInDocument=1048576});
            using var actualReader=XmlReader.Create(transformed,new XmlReaderSettings
                {DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,IgnoreWhitespace=true,MaxCharactersInDocument=1048576});
            var expectedTree=XDocument.Load(expectedReader);
            var actualTree=XDocument.Load(actualReader);
            Need(XNode.DeepEquals(expectedTree.Root,actualTree.Root),"Exact isolated project transformation "+id);
            var lockPath=Under(root,"producer/"+ProjectDir(id)+"/packages.lock.json");
            Need(Hash(lockPath)==Value(candidate,"lockHashes",id),"Lock identity "+id);
            var dependencies=Read(lockPath)["dependencies"]!.AsObject();
            Need(dependencies.Count==1&&dependencies.ContainsKey("net11.0"),"Locked target "+id);
            var locked=dependencies["net11.0"]!.AsObject();
            var closure=new HashSet<string>(StringComparer.Ordinal);
            void Add(string node){foreach(var dependency in graph[node])if(closure.Add(dependency))Add(dependency);}
            Add(id);
            Need(locked.Select(x=>x.Key).ToHashSet(StringComparer.Ordinal).SetEquals(closure),"Locked closure "+id);
            foreach(var (dependency,entry) in locked)
            {
                Need(S(entry!,"resolved")==version&&S(entry!,"type")==
                    (graph[id].Contains(dependency,StringComparer.Ordinal)?"Direct":"Transitive"),"Exact dependency resolution "+id+"/"+dependency);
                Need(Hash(Under(root,"cache/"+id+"/"+dependency+"/"+version+"/lib/net11.0/"+dependency+".dll"))==
                    Value(candidate,"dllHashes",dependency),"Restored dependency DLL "+id+"/"+dependency);
            }
        }
    }
    CheckProjectsAndLocks(report);
    void CheckArchives(JsonNode candidate)
    {
        var feed=Under(root,"feed");
        Need(Directory.GetFiles(feed,"*.nupkg").Select(x=>Path.GetFileName(x)).ToHashSet(StringComparer.Ordinal)
            .SetEquals(ordered.Select(id=>id+"."+version+".nupkg")),"Exact candidate archive roster.");
        var projected=new List<string>();
        foreach(var id in ordered)
        {
            var archive=Under(feed,id+"."+version+".nupkg");
            var archiveHash=Value(candidate,"archiveHashes",id);
            var dllHash=Value(candidate,"dllHashes",id);
            Need(Hash(archive)==archiveHash,"Archive identity "+id);
            using var zip=System.IO.Compression.ZipFile.OpenRead(archive);
            using var manifest=zip.Entries.Single(x=>x.FullName==id+".nuspec").Open();
            using var reader=XmlReader.Create(manifest,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=1048576});
            var xml=XDocument.Load(reader).Root!;
            var ns=xml.Name.Namespace;
            var metadata=xml.Element(ns+"metadata")!;
            Need(metadata.Element(ns+"id")?.Value==id&&metadata.Element(ns+"version")?.Value==version,"Archive identity metadata "+id);
            var dependencies=metadata.Descendants(ns+"dependency").ToArray();
            Need(dependencies.Select(x=>(string)x.Attribute("id")!).Order(StringComparer.Ordinal).SequenceEqual(graph[id],StringComparer.Ordinal)&&
                dependencies.All(x=>(string?)x.Attribute("version")=="["+version+"]"),"Archive exact dependency metadata "+id);
            var binaries=zip.Entries.Where(x=>x.FullName.StartsWith("lib/",StringComparison.Ordinal)&&x.FullName.EndsWith(".dll",StringComparison.Ordinal)).ToArray();
            Need(binaries.Length==1&&binaries[0].FullName=="lib/net11.0/"+id+".dll","Archive TFM "+id);
            using var dll=binaries[0].Open();
            Need(Convert.ToHexStringLower(SHA256.HashData(dll))==dllHash&&
                Hash(Under(root,"producer/build/artifacts/bin/"+id+"/Release/net11.0/"+id+".dll"))==dllHash,
                "Packed and producer DLL identity "+id);
            projected.Add("MATH-RS573-ARCHIVE|id="+id+"|version="+version+"|tfm=net11.0|archiveSha256="+archiveHash+
                "|dllSha256="+dllHash+"|lockSha256="+Value(candidate,"lockHashes",id)+"|deps="+string.Join(",",graph[id])+"|PASS");
        }
        Need(projected.SequenceEqual(Arr(ledger,"markers").Select(x=>x.GetValue<string>()).Where(x=>x.StartsWith("MATH-RS573-ARCHIVE|",StringComparison.Ordinal)),StringComparer.Ordinal),
            "Reconstructed archive marker projection.");
    }
    CheckArchives(report);
    var altered=(byte[])bytes.Clone();altered[0]^=1;
    Reject(()=>CheckDigest(altered),"altered-report-digest","MATH-RS574");
    var wrong=report.DeepClone();wrong["version"]="0.0.1";
    Reject(()=>CheckScope(wrong),"substituted-version","MATH-RS574");
    wrong=report.DeepClone();wrong["sourceIdentities"]!.AsObject().Remove("global.json");
    Reject(()=>CheckScope(wrong),"missing-source-input","MATH-RS574");
    wrong=report.DeepClone();wrong["graph"]!["dw.tools.math.ir"]!.AsArray().Clear();
    Reject(()=>CheckGraph(wrong),"altered-dependency-graph","MATH-RS574");
    wrong=report.DeepClone();wrong["projectHashes"]!["dw.quantities"]=new string('0',64);
    Reject(()=>CheckProjectsAndLocks(wrong),"altered-project-digest","MATH-RS574");
    wrong=report.DeepClone();wrong["lockHashes"]!["dw.quantities"]=new string('0',64);
    Reject(()=>CheckProjectsAndLocks(wrong),"altered-lock-digest","MATH-RS574");
    wrong=report.DeepClone();wrong["archiveHashes"]!["dw.quantities"]=new string('0',64);
    Reject(()=>CheckArchives(wrong),"altered-archive-digest","MATH-RS574");
    wrong=report.DeepClone();wrong["dllHashes"]!["dw.quantities"]=new string('0',64);
    Reject(()=>CheckArchives(wrong),"altered-dll-digest","MATH-RS574");
    Console.WriteLine("MATH-RS574-RETAINED-PACKAGES|packages=13|edges=16|sourceInputs=123|negativeControls=8|rebuild=false|restore=false|publication=false|reservation=false|PASS");
}

static void CheckModernizedFinalRegression()
{
    var ledger=Read("docs/engineering/m12-modernized-regression-evidence-rs571.json");
    Need(I(ledger,"schemaVersion")==1&&S(ledger,"sourceResultCommit")=="ca9a48afeda60877b5a64462e0df246f99a50198","Pinned full regression result.");
    var full=ledger["full"]!;var fragile=ledger["fragile"]!;
    Need(S(full,"reportPath")==".aura/workflow/reports/RS571/attempt-001.json"&&S(full,"executor")=="0.1.82"&&
        S(full,"validationId")=="math-rs571-full-regression"&&
        S(full,"workspace")=="build/artifacts/m12-rs571-regression/36f215c448a54dd1999637971ba663f0","Full evidence identity.");
    Need(S(fragile,"reportPath")==".aura/workflow/reports/RS570/attempt-001.json"&&S(fragile,"executor")=="0.1.82"&&
        S(fragile,"validationId")=="math-rs570-fragile-regressions"&&
        S(fragile,"workspace")=="build/artifacts/m12-rs570-fragile-d6510419be14","Fragile evidence identity.");
    CheckReceipt(full,"RS571","MATH-RS571-",1,0,0);
    CheckReceipt(fragile,"RS570","MATH-RS570-",1,0,0);
    var fullReceipt=Read(S(full,"reportPath"));var fragileReceipt=Read(S(fragile,"reportPath"));
    Need(S(fragileReceipt,"completedAtUtc").Length>0&&DateTimeOffset.Parse(S(fragileReceipt,"completedAtUtc"),System.Globalization.CultureInfo.InvariantCulture)<=
        DateTimeOffset.Parse(S(fullReceipt,"startedAtUtc"),System.Globalization.CultureInfo.InvariantCulture),"Focused regression preceded broad regression.");
    string[] Marks(JsonNode node,string prefix)=>Arr(node,"markers").Select(x=>x.GetValue<string>())
        .Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).ToArray();
    Dictionary<string,string> Fields(string line)=>line.Split('|').Skip(1).SkipLast(1)
        .Select(x=>x.Split('=',2)).ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
    int Number(string value)=>int.Parse(value,System.Globalization.CultureInfo.InvariantCulture);
    var expectedProjects=new string[]{
        "src/projects/dw.quantities.expression/dw.quantities.expression.csproj",
        "src/projects/dw.quantities.standard/dw.quantities.standard.csproj",
        "src/projects/dw.quantities/dw.quantities.csproj",
        "src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj",
        "src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj",
        "src/projects/dw.tools.math.composition/dw.tools.math.composition.csproj",
        "src/projects/dw.tools.math.distribution/dw.tools.math.distribution.csproj",
        "src/projects/dw.tools.math.foundation/dw.tools.math.foundation.csproj",
        "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj",
        "src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj",
        "src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj",
        "src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj",
        "src/projects/dw.tools.math.symbolics/dw.tools.math.symbolics.csproj",
        "tests/projects/dw.quantities.tests/dw.quantities.tests.csproj",
        "tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj",
        "tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj",
        "tests/projects/dw.tools.math.composition.tests/dw.tools.math.composition.tests.csproj",
        "tests/projects/dw.tools.math.distribution.tests/dw.tools.math.distribution.tests.csproj",
        "tests/projects/dw.tools.math.foundation.tests/dw.tools.math.foundation.tests.csproj",
        "tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj",
        "tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj",
        "tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj",
        "tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj",
        "tests/projects/dw.tools.math.symbolics.tests/dw.tools.math.symbolics.tests.csproj"
    };
    var solution=Xml("dw.tools.math.slnx").Descendants("Project").Select(x=>((string)x.Attribute("Path")!).Replace('\\','/'))
        .Order(StringComparer.Ordinal).ToArray();
    Need(solution.SequenceEqual(expectedProjects,StringComparer.Ordinal),"Exact solution roster.");
    var projectRows=Marks(full,"MATH-RS571-PROJECT|").Select(Fields).ToArray();
    void CheckProjects(Dictionary<string,string>[] rows)
    {
        Need(rows.Length==24&&rows.Select(x=>x["path"]).SequenceEqual(expectedProjects,StringComparer.Ordinal),"Exact assembly roster.");
        foreach(var row in rows)
        {
            var id=Path.GetFileNameWithoutExtension(row["path"]);
            Need(row["tfm"]=="net11.0"&&Hash("build/artifacts/bin/"+id+"/Release/net11.0/"+id+".dll")==row["dllSha256"],
                "Retained solution assembly "+id);
        }
    }
    CheckProjects(projectRows);
    var expectedFloors=new Dictionary<string,int>(StringComparer.Ordinal)
    {
        ["tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"]=127,
        ["tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj"]=328,
        ["tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj"]=350,
        ["tests/projects/dw.tools.math.composition.tests/dw.tools.math.composition.tests.csproj"]=74,
        ["tests/projects/dw.tools.math.distribution.tests/dw.tools.math.distribution.tests.csproj"]=155,
        ["tests/projects/dw.tools.math.foundation.tests/dw.tools.math.foundation.tests.csproj"]=1,
        ["tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj"]=49,
        ["tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj"]=81,
        ["tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj"]=995,
        ["tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj"]=192,
        ["tests/projects/dw.tools.math.symbolics.tests/dw.tools.math.symbolics.tests.csproj"]=370
    };
    var old=Read(".aura/workflow/reports/RS419/attempt-001.json");
    Need(S(old,"runId")=="RS419"&&I(old,"attempt")==1&&S(old,"outcome")=="succeeded"&&
        S(old["executor"]!,"toolVersion")=="0.1.81"&&S(old["git"]!,"commitMessage")=="test: qualify M10 post-cutover solution regression"&&
        Arr(old,"validations").Count(x=>S(x,"Id")=="math-rs419-full-regression-after-fragile"&&I(x,"ExitCode")==0)==1,
        "Historical regression receipt.");
    var oldRows=Arr(old,"validations").SelectMany(x=>S(x,"StandardOutput").Split('\n'))
        .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS419-FULL-PROJECT|",StringComparison.Ordinal)).Select(Fields).ToArray();
    Need(oldRows.Length==11&&oldRows.All(x=>expectedFloors.TryGetValue(x["project"],out var n)&&
        n==Number(x["total"])&&x["total"]==x["passed"]&&x["failed"]=="0")&&expectedFloors.Values.Sum()==2722,"Historical floors.");
    (int Count,string[] Classes) CheckTrx(string path,string digest,int expected)
    {
        Need(Hash(path)==digest,"TRX identity "+path);
        var trx=Xml(path);
        var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
        var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
        Need((int?)counters.Attribute("total")==expected&&(int?)counters.Attribute("executed")==expected&&
            (int?)counters.Attribute("passed")==expected&&(int?)counters.Attribute("failed")==0&&results.Length==expected&&
            results.All(x=>(string?)x.Attribute("outcome")=="Passed"),"Exact TRX outcomes "+path);
        var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
            x=>(string)x.Attribute("id")!,x=>(string)x.Elements().Single(e=>e.Name.LocalName=="TestMethod").Attribute("className")!,StringComparer.OrdinalIgnoreCase);
        var classes=results.Select(x=>definitions[(string)x.Attribute("testId")!].Split('.').Last()).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        return(expected,classes);
    }
    var fullRows=Marks(full,"MATH-RS571-FULL-PROJECT|").Select(Fields).ToArray();
    void CheckFull(Dictionary<string,string>[] rows)
    {
        Need(rows.Length==11&&rows.Select(x=>x["project"]).SequenceEqual(expectedProjects.Where(x=>x.StartsWith("tests/projects/",StringComparison.Ordinal)),StringComparer.Ordinal),
            "Exact full test project roster.");
        int total=0;
        foreach(var row in rows)
        {
            var count=Number(row["total"]);
            Need(count>=expectedFloors[row["project"]]&&row["total"]==row["passed"]&&row["failed"]=="0","Full marker outcome.");
            var id=Path.GetFileNameWithoutExtension(row["project"]);
            var result=CheckTrx(Under(S(full,"workspace"),"full-tests/"+id+"/full.trx"),row["trxSha256"],count);
            total+=result.Count;
        }
        Need(total==2755,"Full test total.");
    }
    CheckFull(fullRows);
    var expectedClasses=new Dictionary<string,string[]>(StringComparer.Ordinal)
    {
        ["dw.quantities.tests"]=["M11ExactInt64ScalingTests","M11ExactInt64ScalingVerificationTests","M1W01C01BudgetTests","M12Binary64DecodeIntegrationTests"],
        ["dw.tools.math.statistics.tests"]=["M11StreamingMomentsTests","M11StreamingMomentsVerificationTests","M11LargerSampleQuantilesTests","M11LargerSampleQuantilesVerificationTests",
            "M9W01C01BoundedSamplingTests","M12ExactQuantileSelectionIntegrationTests","M3W02C03T1Tests","M3W02C03T1RedTests","M3W02C03T2Tests","M3W02C03T2RedTests"],
        ["dw.tools.math.numerics.tests"]=["M3W01C02Tests","M12ContiguousNumericalAccessIntegrationTests","M12NumericalOutputAllocationIntegrationTests"],
        ["dw.tools.math.ir.tests"]=["M12DirectGeneratedJsonTests"]
    };
    var fragileRows=Marks(fragile,"MATH-RS570-FRAGILE|").Select(Fields).ToArray();
    Need(fragileRows.Length==4&&fragileRows.Select(x=>x["project"]).ToHashSet(StringComparer.Ordinal).SetEquals(expectedClasses.Keys),"Fragile project roster.");
    int focused=0;
    foreach(var row in fragileRows)
    {
        var id=row["project"];
        var result=CheckTrx(Under(S(fragile,"workspace"),id+"/focused.trx"),row["trxSha256"],Number(row["passed"]));
        Need(result.Classes.SequenceEqual(expectedClasses[id].Order(StringComparer.Ordinal),StringComparer.Ordinal)&&
            result.Classes.Length==Number(row["classes"])&&row["failed"]=="0","Fragile class roster "+id);
        focused+=result.Count;
    }
    Need(focused==140&&expectedClasses.Values.Sum(x=>x.Length)==18,"Focused totals.");
    Need(Marks(full,"MATH-RS571-REGRESSION|").Single().Contains("|fullPassed=2755|failed=0|skipped=0|lockedRestore=PASS|audit=true|build=PASS|publication=false|",StringComparison.Ordinal)&&
        Marks(fragile,"MATH-RS570-FRAGILE-REGRESSION|").Single().Contains("|passed=140|failed=0|skipped=0|lockedRestore=true|audit=true|fullSuite=false|publication=false|",StringComparison.Ordinal),
        "Regression disposition.");
    // Command logs were retained but not hashed by RS571; check their roster only.
    Need(Directory.GetFiles(S(full,"workspace"),"command-*.txt").Select(Path.GetFileName).ToHashSet(StringComparer.Ordinal)
        .SetEquals(Enumerable.Range(1,13).Select(i=>"command-"+i.ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt")),
        "Retained command log roster.");
    var alteredProjects=projectRows.Select(x=>new Dictionary<string,string>(x,StringComparer.Ordinal)).ToArray();
    alteredProjects[0]["dllSha256"]=new string('0',64);
    Reject(()=>CheckProjects(alteredProjects),"altered-assembly-digest","MATH-RS578");
    Reject(()=>CheckProjects(projectRows[..^1]),"missing-project","MATH-RS578");
    var alteredFull=fullRows.Select(x=>new Dictionary<string,string>(x,StringComparer.Ordinal)).ToArray();
    alteredFull[0]["trxSha256"]=new string('0',64);
    Reject(()=>CheckFull(alteredFull),"altered-trx-digest","MATH-RS578");
    alteredFull=fullRows.Select(x=>new Dictionary<string,string>(x,StringComparer.Ordinal)).ToArray();
    alteredFull[0]["failed"]="1";
    Reject(()=>CheckFull(alteredFull),"altered-test-outcome","MATH-RS578");
    Reject(()=>CheckFull(fullRows[..^1]),"missing-test-project","MATH-RS578");
    Console.WriteLine("MATH-RS578-RETAINED-REGRESSION|projects=24|testProjects=11|focusedProjects=4|focusedClasses=18|focusedPassed=140|fullPassed=2755|historicalPassed=2722|trxFiles=15|negativeControls=5|rebuild=false|replay=false|publication=false|PASS");
}
