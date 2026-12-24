using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;

const string Stats="dw.tools.math.statistics";
const string TemporalStats="dw.tools.math.temporal.statistics";
const string Numerics="dw.tools.math.numerics";
const string Ir="dw.tools.math.ir";
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidOperationException(message);
}
using var git=new Process{StartInfo=new ProcessStartInfo{FileName="git",WorkingDirectory=Directory.GetCurrentDirectory(),UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
foreach(var arg in new[]{"ls-files","-z","--","*.csproj","*.props","*.targets","*packages.lock.json"})git.StartInfo.ArgumentList.Add(arg);
Need(git.Start(),"Cannot enumerate tracked projects.");
var stdout=git.StandardOutput.ReadToEndAsync();var stderr=git.StandardError.ReadToEndAsync();
if(!git.WaitForExit(30000)){git.Kill(entireProcessTree:true);throw new TimeoutException("Tracked project enumeration timed out.");}
Need(git.ExitCode==0,stderr.GetAwaiter().GetResult());
var paths=stdout.GetAwaiter().GetResult().Split('\0',StringSplitOptions.RemoveEmptyEntries)
    .Where(x=>!x.StartsWith(".workflow/",StringComparison.Ordinal)&&!x.StartsWith(".aura/",StringComparison.Ordinal))
    .Distinct(StringComparer.Ordinal).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
var expected=new HashSet<string>(StringComparer.Ordinal){
    "src/projects/dw.tools.math.statistics/packages.lock.json",
    "tests/projects/dw.tools.math.statistics.tests/packages.lock.json",
    "src/projects/dw.tools.math.temporal.statistics/packages.lock.json",
    "tests/projects/dw.tools.math.temporal.statistics.tests/packages.lock.json",
    "tools/dw.tools.math.benchmarks/packages.lock.json"
};
var observed=new HashSet<string>(StringComparer.Ordinal);
var reverse=new HashSet<string>(StringComparer.Ordinal);
foreach(var path in paths.Where(p=>p.EndsWith(".csproj",StringComparison.Ordinal)||p.EndsWith(".props",StringComparison.Ordinal)||p.EndsWith(".targets",StringComparison.Ordinal)))
{
    var xml=XDocument.Load(path);
    foreach(var item in xml.Descendants().Where(x=>x.Name.LocalName is "ProjectReference" or "PackageReference" or "PackageVersion"))
    {
        var include=(string?)item.Attribute("Include")??(string?)item.Attribute("Update")??"";
        if(item.Name.LocalName=="ProjectReference")
        {
            var name=Path.GetFileNameWithoutExtension(include.Replace('\\','/'));
            if(name==Stats||name==TemporalStats)
            {
                reverse.Add(path);
                Console.WriteLine($"SOURCE REVERSE: {path} -> {include}");
            }
            if(include.Contains("$(",StringComparison.Ordinal)||include.Contains('*'))Console.WriteLine($"UNRESOLVED PROJECT EXPRESSION: {path} -> {include}");
        }
        else if(include==Stats||include==TemporalStats)Console.WriteLine($"PACKAGE IDENTITY (retained): {path} -> {item}");
    }
}
foreach(var path in paths.Where(p=>p.EndsWith("packages.lock.json",StringComparison.Ordinal)))
{
    using var json=JsonDocument.Parse(File.ReadAllText(path));
    if(!json.RootElement.TryGetProperty("dependencies",out var frameworks))continue;
    foreach(var framework in frameworks.EnumerateObject())
    {
        var d=framework.Value;
        if(!d.TryGetProperty(Stats,out var stats))continue;
        if(!stats.TryGetProperty("type",out var type)||type.GetString()!="Project")
        {
            Console.WriteLine($"PACKAGE LOCK (retained): {path} [{framework.Name}] {stats}");
            continue;
        }
        Need(expected.Contains(path),"Unexpected source lock reverse consumer: "+path);
        Need(framework.Name=="net11.0","Unexpected source lock framework: "+path);
        observed.Add(path);
        Need(stats.GetProperty("dependencies").GetProperty(Numerics).GetString()=="[0.4.0-preview.4, )","Missing Statistics -> Numerics edge: "+path);
        Need(d.GetProperty(Numerics).GetProperty("type").GetString()=="Project","Numerics is not a project: "+path);
        Need(d.GetProperty(Numerics).GetProperty("dependencies").GetProperty(Ir).GetString()=="[0.3.0-preview.1, )","Missing Numerics -> IR edge: "+path);
        Need(d.GetProperty(Ir).GetProperty("type").GetString()=="Project","IR is not a project: "+path);
    }
}
var statsLock="src/projects/dw.tools.math.statistics/packages.lock.json";
using(var json=JsonDocument.Parse(File.ReadAllText(statsLock)))
{
    var d=json.RootElement.GetProperty("dependencies").GetProperty("net11.0");
    Need(d.GetProperty(Numerics).GetProperty("type").GetString()=="Project","Statistics lock missing Numerics.");
    Need(d.GetProperty(Ir).GetProperty("type").GetString()=="Project","Statistics lock missing IR.");
    observed.Add(statsLock);
}
Need(expected.SetEquals(observed),"Source lock inventory mismatch.");
Need(reverse.SetEquals(new[]{
    "tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj",
    "src/projects/dw.tools.math.temporal.statistics/dw.tools.math.temporal.statistics.csproj",
    "tests/projects/dw.tools.math.temporal.statistics.tests/dw.tools.math.temporal.statistics.tests.csproj",
    "tools/dw.tools.math.benchmarks/dw.tools.math.benchmarks.csproj",
    "tests/providers/m3-w02-c01/ManagedStatisticsSmoke.csproj"
}),"Source reverse-reference inventory mismatch; inspect reported declarations.");
var historical=XDocument.Load("tests/providers/m3-w02-c01/ManagedStatisticsSmoke.csproj");
Need(historical.Descendants().Any(x=>x.Name.LocalName=="TargetFramework"&&x.Value=="net10.0"),"Historical provider target drifted.");
Need(historical.Descendants().Any(x=>x.Name.LocalName=="RestorePackagesWithLockFile"&&x.Value=="false"),"Historical provider lock policy drifted.");
Need(historical.Descendants().Any(x=>x.Name.LocalName=="PackageReference"&&(string?)x.Attribute("Include")=="MathNet.Numerics"&&(string?)x.Attribute("Version")=="[5.0.0]"),"Historical provider pin drifted.");
Console.WriteLine("Historical net10 Math.NET source fixture retained; not executed.");
var statistics=XDocument.Load("src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj");
var refs=statistics.Descendants().Where(x=>x.Name.LocalName=="ProjectReference").Select(x=>(string?)x.Attribute("Include")??"").OrderBy(x=>x,StringComparer.Ordinal).ToArray();
Need(refs.SequenceEqual(new[]{"../dw.quantities/dw.quantities.csproj","../dw.tools.math.numerics/dw.tools.math.numerics.csproj"}),"Statistics direct references mismatch.");
Console.WriteLine($"RS972: tracked manifests={paths.Length}; source locks={observed.Count}; reverse declarations={reverse.Count}; source edge verified.");
