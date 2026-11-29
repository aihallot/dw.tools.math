#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
var repo=Path.GetFullPath(".");
const string measurementWorkspace="build/artifacts/m12-benchmark-green-4d01857ae23f";
const string measurementHash="f8f7692b3432e8729f4a9fa6bc2b91a154c98c970a8125c876bae766d81de2c5";
var measurementRoot=Path.Combine(repo,measurementWorkspace);
var measurementPath=Path.Combine(measurementRoot,"measurement-report.json");
Need(new FileInfo(measurementPath).Length==21520 && Hash(measurementPath)==measurementHash,"Retained measurement report drift.");
using var measurementDocument=JsonDocument.Parse(File.ReadAllText(measurementPath));
var measured=measurementDocument.RootElement;
Need(Text(measured,"sdk")=="11.0.100" && Text(measured,"tfm")=="net11.0" && Text(measured,"configuration")=="Release" &&
    measured.GetProperty("auditEnabled").GetBoolean() && !measured.GetProperty("coverageQualified").GetBoolean() &&
    !measured.GetProperty("performanceImprovementClaimed").GetBoolean() &&
    measured.GetProperty("measurementElapsedMilliseconds").GetInt64()<=180000 &&
    measured.GetProperty("launches").GetArrayLength()==3 && measured.GetProperty("startupTicks").GetArrayLength()==3 &&
    measured.GetProperty("startupTicks").EnumerateArray().All(x=>x.GetInt64()>0) &&
    measured.GetProperty("startupFrequency").GetInt64()>0,"Measurement scope differs.");
var expectedWorkloads=new Dictionary<string,int>(StringComparer.Ordinal)
{
    ["exact-rational-product"]=200,["finite-type7-median"]=32,["streaming-moments"]=32
};
var samples=measured.GetProperty("samples").EnumerateArray().ToArray();
Need(samples.Length==63,"Measurement sample roster.");
var summaries=measured.GetProperty("summaries").EnumerateArray().ToArray();
Need(summaries.Length==3,"Summary roster.");
foreach(var (workload,operations) in expectedWorkloads)
{
    var rows=samples.Where(x=>Text(x,"Workload")==workload).ToArray();
    Need(rows.Length==21,"Workload sample count.");
    for(var launch=0;launch<3;launch++)
        Need(rows.Where(x=>x.GetProperty("Launch").GetInt32()==launch).Select(x=>x.GetProperty("Batch").GetInt32())
            .Order().SequenceEqual(Enumerable.Range(0,7)),"Measurement launch/batch roster.");
    Need(rows.All(x=>x.GetProperty("Operations").GetInt32()==operations &&
        x.GetProperty("ElapsedTicks").GetInt64()>0 && x.GetProperty("Frequency").GetInt64()>0 &&
        x.GetProperty("AllocatedBytes").GetInt64()>=0),"Measurement raw counter differs.");
    var times=rows.Select(x=>(double)x.GetProperty("ElapsedTicks").GetInt64()*1e9/x.GetProperty("Frequency").GetInt64()/operations).Order().ToArray();
    var allocations=rows.Select(x=>(double)x.GetProperty("AllocatedBytes").GetInt64()/operations).Order().ToArray();
    var summary=summaries.Single(x=>Text(x,"workload")==workload);
    Need(summary.GetProperty("samples").GetInt32()==21 &&
        summary.GetProperty("minNsPerOp").GetDouble()==times[0] && summary.GetProperty("medianNsPerOp").GetDouble()==times[10] &&
        summary.GetProperty("maxNsPerOp").GetDouble()==times[^1] && summary.GetProperty("rangeNsPerOp").GetDouble()==times[^1]-times[0] &&
        summary.GetProperty("minBytesPerOp").GetDouble()==allocations[0] && summary.GetProperty("medianBytesPerOp").GetDouble()==allocations[10] &&
        summary.GetProperty("maxBytesPerOp").GetDouble()==allocations[^1],"Measurement summary recomputation differs.");
}
void CheckMeasurement()
{
    Need(Hash(measurementPath)==measurementHash,"Measurement report drift.");
    foreach(var input in measured.GetProperty("inputHashes").EnumerateObject())
    {
        Need(!Path.IsPathRooted(input.Name) && !input.Name.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe measurement input path.");
        Need(Hash(Path.Combine(repo,input.Name))==input.Value.GetString() &&
            Hash(Path.Combine(measurementRoot,input.Name))==input.Value.GetString(),"Measurement input drift.");
    }
    var names=measured.GetProperty("binaryHashes").EnumerateObject().ToArray();
    Need(names.Select(x=>x.Name).ToHashSet(StringComparer.Ordinal).SetEquals(
        new[]{"dw.quantities","dw.tools.math.statistics","dw.tools.math.benchmarks"}),"Measurement binary roster.");
    foreach(var binary in names)
        Need(Hash(Path.Combine(measurementRoot,"build","artifacts","bin","dw.tools.math.benchmarks","Release","net11.0",binary.Name+".dll"))==
            binary.Value.GetString(),"Measurement binary drift.");
    Need(Hash("docs/engineering/m12-benchmark-laboratory-protocol-rs445.json")==Text(measured,"protocolSha256") &&
        Hash("docs/engineering/ProbeM12BenchmarkMeasurements.cs")==Text(measured,"driverSha256"),"Measurement protocol/driver drift.");
}
CheckMeasurement();
Console.WriteLine("MATH-RS450-MEASUREMENT-REHASH|samples=63|summaries=3|startupSamples=3|reportSha256="+measurementHash+"|recomputed=true|replayed=false|PASS");

using var pinDocument=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
var pin=pinDocument.RootElement;
Need(Text(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace")=="build/artifacts/m12-rs440-f592afe88f61","RS440 source pin.");
var retained=Path.Combine(repo,Text(pin,"workspace"));
var snapshotPath=Path.Combine(retained,"source-snapshot.json");
Need(Hash(snapshotPath)==Text(pin,"sourceSnapshotSha256") &&
    Hash(Path.Combine(retained,"assembly-identities.json"))==Text(pin,"identityReportSha256"),"RS440 witness drift.");
using var snapshot=JsonDocument.Parse(File.ReadAllText(snapshotPath));
var inputs=snapshot.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned input roster.");
var root=Path.Combine(repo,"build","artifacts","m12-coverage-green-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
foreach(var (relative,digest) in inputs)
{
    var original=Path.Combine(repo,relative);
    var copy=Path.Combine(root,relative);
    Need(Hash(original)==digest && Hash(Path.Combine(retained,relative))==digest,"Original pinned input drift: "+relative);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(original,copy,overwrite:false);
    Need(Hash(copy)==digest,"Coverage source snapshot drift: "+relative);
}
File.WriteAllText(Path.Combine(root,"Directory.Build.targets"),"<Project />\n");
var sdk=Run(root,root,30000,"--version").Output.Trim();
Need(sdk=="11.0.100","SDK pin differs.");
var help=Run(root,root,30000,"test","--help").Output;
Need(new[]{"--collect","--settings","--filter","--results-directory","--logger","--no-build","--no-restore"}.All(x=>help.Contains(x,StringComparison.Ordinal)),
    "Required VSTest options not observed.");
const string providerHash="8fa90b4ab9f6b0903ab147feb5c0c07f023d99a0d38d4e7ec5997ba9dfb9a440";
const string contentHash="tV7tCyp/t+DuwQugLkCeUN7NBFFB4fEGRPr0gkMQ2nQgAvQQjmGlZZi1dsLzbyoe/A0mbnKybmkIh8qhT9p4Zw==";
var groups=new[]
{
    (Name:"dw.quantities",Classes:new[]{"M11ExactInt64ScalingTests","M11ExactInt64ScalingVerificationTests","M1W01C01BudgetTests"},Count:9),
    (Name:"dw.tools.math.statistics",Classes:new[]{"M11StreamingMomentsTests","M11StreamingMomentsVerificationTests",
        "M11LargerSampleQuantilesTests","M11LargerSampleQuantilesVerificationTests","M9W01C01BoundedSamplingTests"},Count:26)
};
var observations=new List<CoverageWitness>();
var preserved=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var group in groups)
{
    var testName=group.Name+".tests";
    var projectRelative="tests/projects/"+testName+"/"+testName+".csproj";
    var project=Path.Combine(root,projectRelative);
    using(var testLock=JsonDocument.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(project)!,"packages.lock.json"))))
    {
        var dep=testLock.RootElement.GetProperty("dependencies").GetProperty("net11.0").GetProperty("Microsoft.CodeCoverage");
        Need(Text(dep,"resolved")=="18.10.1" && Text(dep,"contentHash")==contentHash,"Collector lock differs.");
    }
    _=Run(root,root,180000,"restore",project,"--locked-mode","--configfile",Path.Combine(root,"NuGet.config"),
        "--packages",Path.Combine(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
    var providerArchive=Path.Combine(root,"packages","microsoft.codecoverage","18.10.1","microsoft.codecoverage.18.10.1.nupkg");
    Need(Hash(providerArchive)==providerHash,"Restored collector archive bytes differ from qualified RS447 identity.");
    preserved[providerArchive]=providerHash;
    _=Run(root,root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
    var producerDir=Path.Combine(root,"build","artifacts","bin",group.Name,"Release","net11.0");
    var testDir=Path.Combine(root,"build","artifacts","bin",testName,"Release","net11.0");
    var dll=Path.Combine(producerDir,group.Name+".dll");
    var pdb=Path.Combine(producerDir,group.Name+".pdb");
    var dllHash=Hash(dll);
    var pdbHash=Hash(pdb);
    Need(Hash(Path.Combine(testDir,group.Name+".dll"))==dllHash &&
        Hash(Path.Combine(testDir,group.Name+".pdb"))==pdbHash,"Test-copy assembly/PDB identity differs.");
    foreach(var path in new[]{dll,pdb,Path.Combine(testDir,group.Name+".dll"),Path.Combine(testDir,group.Name+".pdb"),Path.Combine(testDir,testName+".dll")})
        preserved[path]=Hash(path);
    var resultDir=Path.Combine(root,"coverage-results",group.Name);
    Directory.CreateDirectory(resultDir);
    var settings=Path.Combine(resultDir,"focused.runsettings");
    var pattern=@"(^|[\\/])"+System.Text.RegularExpressions.Regex.Escape(group.Name)+@"\.dll$";
    var settingsXml=new XElement("RunSettings",
        new XElement("RunConfiguration",new XElement("MaxCpuCount","1")),
        new XElement("DataCollectionRunSettings",new XElement("DataCollectors",
            new XElement("DataCollector",new XAttribute("friendlyName","Code Coverage"),
                new XElement("Configuration",new XElement("Format","Cobertura"),
                    new XElement("IncludeTestAssembly","False"),
                    new XElement("CodeCoverage",new XElement("ModulePaths",new XElement("Include",new XElement("ModulePath",pattern)))))))));
    new XDocument(settingsXml).Save(settings);
    var filter=string.Join("|",group.Classes.Select(x=>"FullyQualifiedName~"+x+"."));
    var testOutput=Run(root,root,120000,"test",project,"-c","Release","--no-build","--no-restore","--filter",filter,
        "--results-directory",resultDir,"--logger","trx;LogFileName=focused.trx","--settings",settings,
        "--collect","Code Coverage;Format=Cobertura").Output;
    var trxPath=Path.Combine(resultDir,"focused.trx");
    var trx=ReadXml(trxPath,8_388_608);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var tests=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>(string)x.Elements().Single(e=>e.Name.LocalName=="TestMethod").Attribute("className")!,StringComparer.OrdinalIgnoreCase);
    var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var classes=results.Select(x=>tests[(string)x.Attribute("testId")!].Split('.').Last()).ToHashSet(StringComparer.Ordinal);
    Need((int?)counters.Attribute("total")==group.Count && (int?)counters.Attribute("executed")==group.Count &&
        (int?)counters.Attribute("passed")==group.Count && (int?)counters.Attribute("failed")==0 &&
        results.Length==group.Count && classes.SetEquals(group.Classes) &&
        results.All(x=>(string?)x.Attribute("outcome")=="Passed"),"Focused TRX scope differs.");
    var attachment=ResolveCoverageAttachment(testOutput,trx,resultDir,group.Name);
    var coverage=ReadXml(attachment.Path,33_554_432).Root ?? throw new InvalidDataException("Coverage root missing.");
    Need(coverage.Name.LocalName=="coverage","Unexpected coverage format.");
    var linesValid=(long?)coverage.Attribute("lines-valid") ?? -1;
    var linesCovered=(long?)coverage.Attribute("lines-covered") ?? -1;
    var branchesValid=(long?)coverage.Attribute("branches-valid") ?? -1;
    var branchesCovered=(long?)coverage.Attribute("branches-covered") ?? -1;
    Need(linesValid>0 && linesCovered>0 && linesCovered<=linesValid && branchesValid>0 &&
        branchesCovered>0 && branchesCovered<=branchesValid,"Missing, zero or invalid applicable coverage denominators.");
    var coverageClasses=coverage.Descendants("class").Where(x=>x.Descendants("line").Any()).ToArray();
    var ownedSources=inputs.Keys.Where(x=>x.StartsWith("src/projects/"+group.Name+"/",StringComparison.Ordinal) &&
        x.EndsWith(".cs",StringComparison.Ordinal)).ToArray();
    var matchedSources=new HashSet<string>(StringComparer.Ordinal);
    Need(coverageClasses.Length>0 && coverageClasses.Length<=10000,"Coverage source class roster.");
    foreach(var entry in coverageClasses)
    {
        var filename=((string?)entry.Attribute("filename") ?? "").Replace('\\','/');
        var matches=ownedSources.Where(x=>filename==x || filename.EndsWith("/"+x,StringComparison.OrdinalIgnoreCase) ||
            filename.EndsWith("/"+group.Name+"/"+Path.GetFileName(x),StringComparison.OrdinalIgnoreCase)).ToArray();
        if(matches.Length==0 && !filename.Contains('/'))
            matches=ownedSources.Where(x=>Path.GetFileName(x)==filename &&
                inputs.Keys.Count(y=>y.EndsWith("/"+filename,StringComparison.Ordinal))==1).ToArray();
        Need(matches.Length==1,"Coverage source is unowned or ambiguous: "+filename);
        matchedSources.Add(matches[0]);
    }
    Need(preserved.All(x=>Hash(x.Key)==x.Value),"Coverage execution changed pinned output bytes.");
    foreach(var path in attachment.Copies.Append(trxPath).Append(settings)) preserved[path]=Hash(path);
    string Relative(string path)=>Path.GetRelativePath(repo,path).Replace('\\','/');
    var witness=new CoverageWitness(group.Name,projectRelative,group.Classes,group.Count,dllHash,pdbHash,
        Relative(trxPath),Hash(trxPath),Relative(settings),Hash(settings),Relative(attachment.Path),Hash(attachment.Path),
        linesCovered,linesValid,branchesCovered,branchesValid,matchedSources.Order(StringComparer.Ordinal).ToArray());
    observations.Add(witness);
    Console.WriteLine("MATH-RS450-COVERAGE|"+JsonSerializer.Serialize(witness));
}
Need(observations.Count==2 && observations.Sum(x=>x.Passed)==35,"Coverage observation roster.");
Need(inputs.All(x=>Hash(Path.Combine(repo,x.Key))==x.Value && Hash(Path.Combine(retained,x.Key))==x.Value &&
    Hash(Path.Combine(root,x.Key))==x.Value) && preserved.All(x=>Hash(x.Key)==x.Value),"Coverage input/output drift.");
CheckMeasurement();
var resultReport=new { schemaVersion=1,sdk,tfm="net11.0",configuration="Release",sourceCommit=Text(pin,"sourceCommit"),
    measurementReportSha256=measurementHash,provider="Microsoft.CodeCoverage",providerVersion="18.10.1",providerArchiveSha256=providerHash,
    providerContentHash=contentHash,scope="two independently filtered assembly reports; no merged or full solution metric",
    observations,auditEnabled=true,coverageQualified=true,performanceImprovementClaimed=false,publication=false };
var reportPath=Path.Combine(root,"coverage-observation.json");
File.WriteAllText(reportPath,JsonSerializer.Serialize(resultReport,new JsonSerializerOptions { WriteIndented=true })+"\n");
Console.WriteLine("MATH-RS450-COVERAGE-OBSERVATION|workspace="+Path.GetRelativePath(repo,root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+new FileInfo(reportPath).Length+
    "|assemblies=2|passed=35|lineBranchDenominators=observed|measurementReplayed=false|audit=true|publication=false|PASS");

// VSTest reports the actual collector attachment; the TRX logger may also
// materialize a copy. Require one logical report, not necessarily one physical file.
static (string Path,string[] Copies) ResolveCoverageAttachment(string output,XDocument trx,string resultDir,string assembly)
{
    const string extension=".cobertura.xml";
    var comparer=OperatingSystem.IsWindows()?StringComparer.OrdinalIgnoreCase:StringComparer.Ordinal;
    var comparison=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
    var resultRoot=Path.GetFullPath(resultDir);
    Need((File.GetAttributes(resultRoot)&FileAttributes.ReparsePoint)==0,"Coverage result root is a reparse point.");
    bool InRoot(string path)
    {
        var relative=Path.GetRelativePath(resultRoot,path).Replace('\\','/');
        return !Path.IsPathRooted(relative) && relative!="." &&
            !relative.Split('/').Any(x=>x is "" or "." or "..");
    }
    var files=Directory.EnumerateFiles(resultRoot,"*",new EnumerationOptions
    {
        RecurseSubdirectories=true,MaxRecursionDepth=8,IgnoreInaccessible=false,
        AttributesToSkip=FileAttributes.ReparsePoint
    }).Where(x=>x.EndsWith(extension,StringComparison.OrdinalIgnoreCase))
        .Select(Path.GetFullPath).Distinct(comparer).Take(65).ToArray();
    Need(files.Length is >0 and <=64 && files.All(InRoot),
        "Cobertura physical copy roster missing, out of scope or over budget: "+assembly+"; count="+files.Length);
    var announced=output.Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.Trim()).Where(x=>x.EndsWith(extension,StringComparison.OrdinalIgnoreCase) &&
            Path.IsPathFullyQualified(x)).Select(Path.GetFullPath).Distinct(comparer).ToArray();
    Need(announced.Length==1 && announced.All(InRoot),
        "Missing, ambiguous or out-of-scope VSTest Cobertura attachment: "+assembly+"; announced="+announced.Length);
    var original=announced[0];
    var expectedName=Path.GetFileName(original);
    var links=trx.Descendants().Where(x=>x.Name.LocalName=="A" &&
        x.Ancestors().Any(a=>a.Name.LocalName=="UriAttachment"))
        .Select(x=>(string?)x.Attribute("href")).OfType<string>()
        .Where(x=>x.EndsWith(extension,StringComparison.OrdinalIgnoreCase))
        .Distinct(comparer).ToArray();
    // TRX links are normally relative to the logger's attachment directory.
    // Accept a relative link only when its whole suffix matches a physical
    // file in this group's fresh result directory. Do not follow network URIs.
    string[] ResolveLink(string link)
    {
        var value=Uri.UnescapeDataString(link);
        if(value.StartsWith("file:",StringComparison.OrdinalIgnoreCase))
        {
            Need(Uri.TryCreate(value,UriKind.Absolute,out var uri) && uri.IsFile,
                "Invalid TRX coverage file URI.");
            value=new Uri(value).LocalPath;
        }
        if(Path.IsPathFullyQualified(value))
        {
            var absolute=Path.GetFullPath(value);
            Need(InRoot(absolute),"TRX coverage link escapes result directory.");
            return files.Where(x=>comparer.Equals(x,absolute)).ToArray();
        }
        var relative=value.Replace('\\','/');
        Need(!Path.IsPathRooted(relative) && !relative.Contains(':') &&
            !relative.Split('/').Any(x=>x is "" or "." or ".."),"Unsafe TRX coverage link.");
        return files.Where(x=>
        {
            var candidate=Path.GetRelativePath(resultRoot,x).Replace('\\','/');
            return comparer.Equals(candidate,relative) || candidate.EndsWith("/"+relative,comparison);
        }).ToArray();
    }
    var linked=new HashSet<string>(comparer);
    foreach(var link in links)
    {
        var matches=ResolveLink(link);
        Need(matches.Length>0,"TRX coverage attachment is missing: "+assembly+"; href="+link);
        foreach(var match in matches) linked.Add(match);
    }
    var exact=files.Where(x=>comparer.Equals(x,original)).ToArray();
    // Prefer the actual announced attachment. If the logger moved it, only
    // a resolvable TRX link with the same attachment filename can stand in.
    var candidates=exact.Length==1?exact:linked.Where(x=>comparer.Equals(Path.GetFileName(x),expectedName)).ToArray();
    Need(candidates.Length>0 && candidates.All(InRoot),
        "Announced Cobertura attachment has no physical or TRX-bound copy: "+assembly);
    var selected=candidates.Order(comparer).First();
    foreach(var file in files)
        Need(new FileInfo(file).Length is >0 and <=33_554_432,"Coverage attachment size budget: "+assembly);
    var digest=Hash(selected);
    Need(files.All(x=>Hash(x)==digest),
        "Ambiguous Cobertura content: "+assembly+"; physicalCopies="+files.Length+
        "; distinctSha256="+files.Select(Hash).Distinct(StringComparer.Ordinal).Count());
    Need(linked.All(x=>Hash(x)==digest),"TRX attachment content differs.");
    Console.WriteLine("MATH-RS450-COVERAGE-ATTACHMENT|assembly="+assembly+
        "|physicalCopies="+files.Length+"|trxLinks="+links.Length+
        "|selected="+(exact.Length==1?"vstest-announcement":"trx-bound-copy")+
        "|sha256="+digest+"|logicalReports=1|PASS");
    return (selected,files);
}

static XDocument ReadXml(string path,long maxBytes)
{
    Need(new FileInfo(path).Length>0 && new FileInfo(path).Length<=maxBytes,"XML report size budget.");
    using var reader=XmlReader.Create(path,new XmlReaderSettings { DtdProcessing=DtdProcessing.Ignore,XmlResolver=null,
        MaxCharactersInDocument=maxBytes*2 });
    return XDocument.Load(reader);
}
static string Text(JsonElement node,string property) => node.GetProperty(property).GetString() ?? throw new InvalidDataException("Missing "+property);
static string Hash(string path)
{
    using var stream = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException("M12 benchmark measurements: "+reason);
}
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
sealed record CoverageWitness(string Assembly,string TestProject,string[] Classes,int Passed,string DllSha256,string PdbSha256,
    string TrxPath,string TrxSha256,string SettingsPath,string SettingsSha256,string CoberturaPath,string CoberturaSha256,
    long LinesCovered,long LinesValid,long BranchesCovered,long BranchesValid,string[] Sources);
