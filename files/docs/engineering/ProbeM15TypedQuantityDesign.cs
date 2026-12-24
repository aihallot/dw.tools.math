#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m15-rs638-design-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS638: "+reason);
}
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
string[] inputs=[
    "src/projects/dw.quantities/ExactRational.cs",
    "src/projects/dw.quantities/ExactBinaryNumber.cs",
    "src/projects/dw.quantities/DimensionVector.cs",
    "src/projects/dw.quantities/Quantity.cs"];
var paths=inputs.ToDictionary(x=>x,x=>Path.Combine(repo,x),StringComparer.Ordinal);
var hashes=paths.ToDictionary(x=>x.Key,x=>Hash(x.Value),StringComparer.Ordinal);
Write("global.json",File.ReadAllText(Path.Combine(repo,"global.json")));
Write("Directory.Build.props",File.ReadAllText(Path.Combine(repo,"Directory.Build.props")));
Write("Directory.Build.targets","<Project />\n");
Write("NuGet.config","<configuration><packageSources><clear /></packageSources></configuration>\n");
var project=new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
    new XElement("PropertyGroup",new XElement("OutputType","Exe"),new XElement("IsPackable","false"),
        new XElement("NuGetAudit","true"),new XElement("NuGetAuditMode","all"),
        new XElement("RestorePackagesWithLockFile","true"),new XElement("ManagePackageVersionsCentrally","false")),
    new XElement("ItemGroup",paths.Values.Select(x=>new XElement("Compile",new XAttribute("Include",x)))));
Write("probe.csproj",project.ToString()+"\n");
(int Exit,string Output) Run(params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet"){WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(120000)){process.Kill(entireProcessTree:true);throw new TimeoutException(string.Join(" ",arguments));}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576,"bounded process output");
    return (process.ExitCode,output);
}
string Require(params string[] arguments)
{
    var result=Run(arguments);
    Need(result.Exit==0,string.Join(" ",arguments)+"\n"+result.Output);
    return result.Output;
}
Need(Require("--version").Trim()==sdk,"exact SDK");
Write("Program.cs","Console.WriteLine(\"BOOTSTRAP\");\n");
_=Require("restore","probe.csproj","--configfile","NuGet.config","--use-lock-file","-p:NuGetAudit=true","-warnaserror");
_=Require("restore","probe.csproj","--configfile","NuGet.config","--locked-mode","-p:NuGetAudit=true","-warnaserror");
var lockPath=Path.Combine(root,"packages.lock.json");
Need(File.Exists(lockPath),"lock file");
string lockHash=Hash(lockPath);

// Disposable, deliberately finite language experiment only. No scientific API
// admission. All numerical operations delegate to the linked Math core.
const string model="""
internal readonly record struct NominalResistance(ExactRational Value)
{
    public Quantity ToDynamic()=>new(Value,new DimensionVector(2,1,-3,-2,0,0,0));
    public static NominalVoltage operator *(NominalResistance r,NominalCurrent i)
    {
        var q=r.ToDynamic().Multiply(i.ToDynamic());
        if(q.Dimension!=new DimensionVector(2,1,-3,-1,0,0,0))throw new InvalidOperationException("Dimension.");
        return new NominalVoltage(q.Value);
    }
}
internal readonly record struct NominalCurrent(ExactRational Value)
{
    public Quantity ToDynamic()=>new(Value,new DimensionVector(0,0,0,1,0,0,0));
}
internal readonly record struct NominalVoltage(ExactRational Value);
internal readonly record struct NominalEnergy(ExactRational Value)
{
    public static NominalEnergy operator +(NominalEnergy left,NominalEnergy right)=>new(left.Value+right.Value);
}
internal readonly record struct NominalTorque(ExactRational Value);
internal interface IKind
{
    static abstract DimensionVector Dimension { get; }
}
internal readonly record struct ResistanceKind : IKind
{
    public static DimensionVector Dimension=>new(2,1,-3,-2,0,0,0);
}
internal readonly record struct CurrentKind : IKind
{
    public static DimensionVector Dimension=>new(0,0,0,1,0,0,0);
}
internal readonly record struct VoltageKind : IKind
{
    public static DimensionVector Dimension=>new(2,1,-3,-1,0,0,0);
}
internal readonly record struct EnergyKind : IKind
{
    public static DimensionVector Dimension=>new(2,1,-2,0,0,0,0);
}
internal readonly record struct TorqueKind : IKind
{
    public static DimensionVector Dimension=>new(2,1,-2,0,0,0,0);
}
internal readonly record struct Tagged<TKind> where TKind : IKind
{
    private readonly ExactRational _value;
    private readonly bool _initialized;
    public Tagged(ExactRational value){_value=value;_initialized=true;}
    public ExactRational Value=>_initialized?_value:throw new InvalidOperationException("Uninitialized kind value.");
    public Quantity ToDynamic()=>new(Value,TKind.Dimension);
    public static Tagged<TKind> operator +(Tagged<TKind> left,Tagged<TKind> right)
    {
        if(!left.ToDynamic().TryAdd(right.ToDynamic(),out var sum))throw new InvalidOperationException("Dimension.");
        return new Tagged<TKind>(sum.Value);
    }
}
internal static class ExplicitLaws
{
    public static Tagged<VoltageKind> Voltage(Tagged<ResistanceKind> r,Tagged<CurrentKind> i)
    {
        var q=r.ToDynamic().Multiply(i.ToDynamic());
        if(q.Dimension!=VoltageKind.Dimension)throw new InvalidOperationException("Dimension.");
        return new Tagged<VoltageKind>(q.Value);
    }
}
""";
const string positive="""
static void Check(bool condition,string id)
{
    if(!condition)throw new InvalidOperationException(id);
    Console.WriteLine("DESIGN-POSITIVE|"+id+"|PASS");
}
var r=new NominalResistance(new ExactRational(3,2));
var i=new NominalCurrent(new ExactRational(4,3));
NominalVoltage voltage=r*i;
Check(voltage.Value==new ExactRational(2,1),"nominal-product");
var tagged=ExplicitLaws.Voltage(new Tagged<ResistanceKind>(r.Value),new Tagged<CurrentKind>(i.Value));
Check(tagged.Value==voltage.Value&&tagged.ToDynamic().Dimension==VoltageKind.Dimension,"explicit-generic-law");
var energy=new NominalEnergy(new ExactRational(2,1))+new NominalEnergy(new ExactRational(3,1));
Check(energy.Value==new ExactRational(5,1),"nominal-same-kind-add");
var taggedEnergy=new Tagged<EnergyKind>(new ExactRational(2,1))+new Tagged<EnergyKind>(new ExactRational(3,1));
Check(taggedEnergy.Value==energy.Value&&EnergyKind.Dimension==TorqueKind.Dimension,"generic-same-kind-add");
Check(default(NominalVoltage).Value==ExactRational.Zero,"nominal-default-zero");
var refused=false;
try{GC.KeepAlive(default(Tagged<VoltageKind>).Value);}
catch(InvalidOperationException){refused=true;}
Check(refused&&new Tagged<VoltageKind>(ExactRational.Zero).Value==ExactRational.Zero,"generic-default-refusal-explicit-zero");
var decimalValue=ExactRational.ParseInvariantDecimal("0.1");
var binaryValue=ExactBinaryNumber.FromDouble(0.1);
Check(decimalValue==new ExactRational(1,10)&&binaryValue==new ExactRational(3602879701896397,36028797018963968)&&
    decimalValue!=binaryValue&&new ExactRational(-1,-2)==new ExactRational(1,2),"exact-decimal-binary-sign");
""";
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("nominal-mixed-kind","CS0019","GC.KeepAlive(new NominalEnergy(ExactRational.One)+new NominalTorque(ExactRational.One));"),
    ("generic-mixed-kind","CS0019","GC.KeepAlive(new Tagged<EnergyKind>(ExactRational.One)+new Tagged<TorqueKind>(ExactRational.One));"),
    ("generic-product-not-inferred","CS0019","GC.KeepAlive(new Tagged<ResistanceKind>(ExactRational.One)*new Tagged<CurrentKind>(ExactRational.One));"),
    ("nominal-wrong-product","CS0019","GC.KeepAlive(new NominalResistance(ExactRational.One)*new NominalResistance(ExactRational.One));"),
    ("implicit-dynamic-kind","CS0029","Tagged<EnergyKind> energy=new Quantity(ExactRational.One,EnergyKind.Dimension); GC.KeepAlive(energy);")
};
string[] positiveIds=["nominal-product","explicit-generic-law","nominal-same-kind-add","generic-same-kind-add",
    "nominal-default-zero","generic-default-refusal-explicit-zero","exact-decimal-binary-sign"];
var rows=new List<object>();
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\n"+item.Body+"\n"+model+"\n");
    var build=Run("build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var diagnostics=Regex.Matches(build.Output,@"\berror (CS\d{4})\b").Select(m=>m.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToArray();
    string runtime="";
    if(item.Diagnostic is null)
    {
        Need(build.Exit==0,"positive compile\n"+build.Output);
        runtime=Require("run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
        var markers=runtime.Split('\n').Select(x=>x.Trim()).Where(x=>x.StartsWith("DESIGN-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(markers.SequenceEqual(positiveIds.Select(x=>"DESIGN-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),"positive runtime markers");
        foreach(var marker in markers)Console.WriteLine("MATH-RS638-"+marker);
    }
    else
    {
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            !Regex.IsMatch(build.Output,@"\berror (?:MSB|NETSDK|NU)\d+"),"unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add(new{item.Id,item.Diagnostic,item.Body,buildExit=build.Exit,diagnostics,buildOutput=build.Output,runtimeOutput=runtime});
    Console.WriteLine("MATH-RS638-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
}
Need(paths.All(x=>Hash(x.Value)==hashes[x.Key])&&Hash(lockPath)==lockHash,"linked source and lock unchanged");
var report=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",
    sourceHashes=hashes,lockSha256=lockHash,model,positiveIds,cases=rows,lockedRestore=true,auditEnabled=true,
    productionChanged=false,providerAdmission=false,wireAdmission=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(report.Length<=1048576,"report bound");
File.WriteAllBytes(Path.Combine(root,"design-report.json"),report);
Console.WriteLine("MATH-RS638-DESIGN|positive=7|compileNegatives=5|linkedCoreFiles=4|providerAdmission=false|wireAdmission=false|productionChanged=false|publication=false|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(report))+"|artifact="+Path.GetRelativePath(repo,Path.Combine(root,"design-report.json")).Replace('\\','/')+"|PASS");
