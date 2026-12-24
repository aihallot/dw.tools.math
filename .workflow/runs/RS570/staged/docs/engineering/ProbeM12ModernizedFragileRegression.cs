#:property PublishAot=false
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("M12 modernized fragile regression: "+message);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
var root=Path.GetFullPath(".");
var work=Path.Combine(root,"build","artifacts","m12-rs570-fragile-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(work);
int sequence=0;
string Run(int timeout,params string[] arguments)
{
    var start=new ProcessStartInfo("dotnet"){WorkingDirectory=root,UseShellExecute=false,
        RedirectStandardOutput=true,RedirectStandardError=true};
    foreach(var argument in arguments)start.ArgumentList.Add(argument);
    using var process=Process.Start(start)??throw new InvalidOperationException("Cannot start dotnet.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(timeout)){process.Kill(entireProcessTree:true);throw new TimeoutException(string.Join(" ",arguments));}
    var output=stdout.GetAwaiter().GetResult();
    var error=stderr.GetAwaiter().GetResult();
    var log=Path.Combine(work,"command-"+(++sequence).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt");
    File.WriteAllText(log,output+"\n"+error);
    if(process.ExitCode!=0)throw new InvalidOperationException(string.Join(" ",arguments)+" failed:\n"+output+"\n"+error);
    return output;
}
var sdk=Run(30000,"--version").Trim();
Need(sdk=="11.0.100","Exact SDK.");
var rid=RuntimeInformation.RuntimeIdentifier;
Need(!string.IsNullOrWhiteSpace(rid),"Runtime identifier.");
var groups=new[]
{
    (Name:"dw.quantities.tests",Classes:new[]{"M11ExactInt64ScalingTests","M11ExactInt64ScalingVerificationTests",
        "M1W01C01BudgetTests","M12Binary64DecodeIntegrationTests"},Minimum:10),
    (Name:"dw.tools.math.statistics.tests",Classes:new[]{"M11StreamingMomentsTests","M11StreamingMomentsVerificationTests",
        "M11LargerSampleQuantilesTests","M11LargerSampleQuantilesVerificationTests","M9W01C01BoundedSamplingTests",
        "M12ExactQuantileSelectionIntegrationTests","M3W02C03T1Tests","M3W02C03T1RedTests","M3W02C03T2Tests","M3W02C03T2RedTests"},Minimum:30),
    (Name:"dw.tools.math.numerics.tests",Classes:new[]{"M3W01C02Tests","M12ContiguousNumericalAccessIntegrationTests",
        "M12NumericalOutputAllocationIntegrationTests"},Minimum:25),
    (Name:"dw.tools.math.ir.tests",Classes:new[]{"M12DirectGeneratedJsonTests"},Minimum:1)
};
var protectedInputs=new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config","dw.tools.math.slnx"}
    .Concat(new[]{"src/projects","tests/projects"}.SelectMany(dir=>Directory.GetFiles(dir,"*",SearchOption.AllDirectories)
        .Where(path=>path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(path)=="packages.lock.json")))
    .Distinct(StringComparer.Ordinal).ToDictionary(path=>path,Hash,StringComparer.Ordinal);
int total=0;
foreach(var group in groups)
{
    var project="tests/projects/"+group.Name+"/"+group.Name+".csproj";
    var resultDir=Path.Combine(work,group.Name);
    Directory.CreateDirectory(resultDir);
    var filter=string.Join("|",group.Classes.Select(x=>"FullyQualifiedName~"+x+"."));
    _=Run(480000,"test",project,"-c","Release","-p:RestoreLockedMode=true","-p:NuGetAudit=true","-p:NuGetAuditMode=all",
        "--filter",filter,"--results-directory",resultDir,"--logger","trx;LogFileName=focused.trx");
    var trxPath=Path.Combine(resultDir,"focused.trx");
    Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX bound.");
    using var reader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
    var trx=XDocument.Load(reader);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
        x=>(string)x.Attribute("id")!,x=>(string)x.Elements().Single(e=>e.Name.LocalName=="TestMethod").Attribute("className")!,StringComparer.OrdinalIgnoreCase);
    var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var classes=results.Select(x=>definitions[(string)x.Attribute("testId")!].Split('.').Last()).ToHashSet(StringComparer.Ordinal);
    var count=(int?)counters.Attribute("total")??0;
    Need(count>=group.Minimum&&(int?)counters.Attribute("executed")==count&&(int?)counters.Attribute("passed")==count&&
        (int?)counters.Attribute("failed")==0&&results.Length==count&&
        results.All(x=>(string?)x.Attribute("outcome")=="Passed")&&classes.SetEquals(group.Classes),
        "Incomplete or failing fragile test roster "+group.Name);
    total=checked(total+count);
    Console.WriteLine("MATH-RS570-FRAGILE|project="+group.Name+"|classes="+classes.Count+"|passed="+count+"|failed=0|trxSha256="+Hash(trxPath)+"|PASS");
}
Need(protectedInputs.All(x=>Hash(x.Key)==x.Value),"Protected input drift.");
Console.WriteLine("MATH-RS570-FRAGILE-REGRESSION|sdk="+sdk+"|rid="+rid+"|projects=4|classes=18|passed="+total+
    "|failed=0|skipped=0|lockedRestore=true|audit=true|fullSuite=false|publication=false|workspace="+
    Path.GetRelativePath(root,work).Replace('\\','/')+"|PASS");
