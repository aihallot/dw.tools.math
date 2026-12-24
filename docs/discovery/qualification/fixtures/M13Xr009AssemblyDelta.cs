using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;
if(args.Length!=3)throw new ArgumentException("Expected repository, provider hash, observation directory.");
string Hash(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
void Need(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
Need(Hash(File.ReadAllBytes(typeof(DotNetAssemblyMetadataReader).Assembly.Location))==args[1],"Provider identity.");
var old=new Dictionary<string,string>(StringComparer.Ordinal)
{
    ["dw.quantities.expression"]="19fffef8ca8dc3bad0c4b332c75e4c09e15b7fe62636ab1e61793ba84a4a6587",
    ["dw.quantities.standard"]="295d13c4cb129e01468fbd311d1117ec16f3c039131a335ae92b145a3edc9c02",
    ["dw.quantities"]="31ddb2fcc8dc8b77111db139485e344631bab8513cf094b6b77d422759859e9d",
    ["dw.tools.math.analysis"]="e054edd536edff32bc724932703a6f35cffbcb5f95fbcf3d2cab84efa0ee03c3",
    ["dw.tools.math.codecs"]="998872737f022c4f4ac43f3a3658b38fdbc1ce310fa3df02a4404d2c930516a0",
    ["dw.tools.math.composition"]="df063685af4543ddfda8ae4aec44f719988c79b21782cfa651db13b5e89d1742",
    ["dw.tools.math.distribution"]="7cb0e14a78541e0efa84dae297a0897adefef954cb1a8d8147ca148850aceb49",
    ["dw.tools.math.foundation"]="c2dd54c216f920741e29798e879c8967d061a884e32be90fb4c058be07619c58",
    ["dw.tools.math.ir"]="a2d94490e51004c78e66f371b14caad09801548e1c8d14d96bfd3f047ad48739",
    ["dw.tools.math.numerics"]="1939ec851b40da5d61ffc3ff72adaa630c95e9a1f5762f21343cbd5c24af21c5",
    ["dw.tools.math.scientific"]="d34a39f5c62b20e24ad908dd73673c4e269d35a0e1391500d63e2de3f152fcfe",
    ["dw.tools.math.statistics"]="5315faf3455a0d0a416e6f3170663f4db6eb1939f782a8a2930565cff8063639",
    ["dw.tools.math.symbolics"]="effe03dfa5a0422afacb35f56a5ce3ebb94c0c28bce31d225956eb9f194b170d",
};
string[] names=["dw.quantities","dw.quantities.expression","dw.quantities.standard","dw.tools.math.analysis","dw.tools.math.codecs","dw.tools.math.composition","dw.tools.math.distribution","dw.tools.math.foundation","dw.tools.math.ir","dw.tools.math.numerics","dw.tools.math.scientific","dw.tools.math.statistics","dw.tools.math.symbolics","dw.tools.math.temporal","dw.tools.math.temporal.statistics","dw.tools.math.temporal.zones"];
var repo=args[0];var output=args[2];Directory.CreateDirectory(output);
var projectNames=Directory.GetFiles(Path.Combine(repo,"src","projects"),"*.csproj",SearchOption.AllDirectories).Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal).ToArray();
Need(projectNames.SequenceEqual(names,StringComparer.Ordinal),"Current project roster.");
var loaded=AppDomain.CurrentDomain.GetAssemblies().Select(x=>x.GetName().Name).ToHashSet(StringComparer.Ordinal);
int compared=0,added=0,refused=0;
foreach(var name in names)
{
    string Relative(string n)=>Path.Combine("build","artifacts","bin",n,"Release","net11.0",n+".dll");
    var current=File.ReadAllBytes(Path.Combine(repo,Relative(name)));
    byte[]? former=null;
    if(old.TryGetValue(name,out var expected))
    {
        former=File.ReadAllBytes(Path.Combine(repo,"build","artifacts","m13-rs604-da06fffc9636",Relative(name)));
        Need(Hash(former)==expected,"Historical binary drift: "+name);
    }
    else added++;
    foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
    {
        DotNetApiAccountingOutcome Read(byte[] bytes)
        {
            var outcome=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,DotNetApiAccountingPolicy.Ceiling with {Visibility=visibility},CancellationToken.None);
            if(outcome is DotNetApiAccountingOutcome.Failure failure)
            {
                Need(failure.Kind==DotNetApiAccountingFailureKind.OutputLimitExceeded,"Unexpected accounting refusal: "+name+" / "+visibility+" / "+failure);
                return outcome;
            }
            var result=(DotNetApiAccountingOutcome.Success)outcome;
            var inv=result.Inventory;
            Need(inv.SourceSha256==Hash(bytes)&&inv.Assembly.Name==name&&!inv.IsComplete,"Inventory identity.");
            return outcome;
        }
        string[] Keys(DotNetApiAccountingInventory inv)=>inv.Types.Select(x=>x.CanonicalKey).Concat(inv.Methods.Select(x=>x.CanonicalKey)).Concat(inv.Fields.Select(x=>x.CanonicalKey)).Concat(inv.Properties.Select(x=>x.CanonicalKey)).Concat(inv.Events.Select(x=>x.CanonicalKey)).Order(StringComparer.Ordinal).ToArray();
        var currentOutcome=Read(current);var historicalOutcome=former is null?null:Read(former);
        var now=(currentOutcome as DotNetApiAccountingOutcome.Success)?.Inventory;
        var before=(historicalOutcome as DotNetApiAccountingOutcome.Success)?.Inventory;
        if(now is null || (former is not null && before is null))
        {
            var refusal=new {name,visibility=visibility.ToString(),oldSha=former is null?null:Hash(former),currentSha=Hash(current),historicalStatus=former is null?"absent":before is null?"OutputLimitExceeded":"bounded-success",currentStatus=now is null?"OutputLimitExceeded":"bounded-success",deltaAvailable=false,complete=false};
            File.WriteAllText(Path.Combine(output,name+"."+visibility+".json"),JsonSerializer.Serialize(new{delta=refusal,historical=before,current=now}));
            Console.WriteLine("MATH-RS1043-REFUSAL|"+JsonSerializer.Serialize(refusal));
            refused++;compared++;continue;
        }
        var nowKeys=Keys(now);var oldKeys=before is null?Array.Empty<string>():Keys(before);
        Need(nowKeys.Distinct(StringComparer.Ordinal).Count()==nowKeys.Length&&oldKeys.Distinct(StringComparer.Ordinal).Count()==oldKeys.Length,"Canonical collision.");
        var row=new {name,visibility=visibility.ToString(),oldSha=former is null?null:Hash(former),currentSha=Hash(current),oldMvid=before?.ModuleVersionId,currentMvid=now.ModuleVersionId,added=nowKeys.Except(oldKeys,StringComparer.Ordinal).ToArray(),removed=oldKeys.Except(nowKeys,StringComparer.Ordinal).ToArray(),retained=nowKeys.Intersect(oldKeys,StringComparer.Ordinal).Count(),complete=false};
        File.WriteAllText(Path.Combine(output,name+"."+visibility+".json"),JsonSerializer.Serialize(new{delta=row,historical=before,current=now}));
        var reportPath=Path.Combine(output,name+"."+visibility+".json");
        Console.WriteLine("MATH-RS1043-DELTA|"+JsonSerializer.Serialize(new{name,visibility=visibility.ToString(),row.oldSha,row.currentSha,row.oldMvid,row.currentMvid,added=row.added.Length,removed=row.removed.Length,row.retained,reportSha256=Hash(File.ReadAllBytes(reportPath)),complete=false}));
        compared++;
    }
}
Need(compared==32&&added==3&&refused>0,"Observation roster and retained refusal witness.");
Console.WriteLine("MATH-RS1043-DISPOSITION|boundedPairs="+(compared-refused)+"|refusedPairs="+refused+"|compatibility=false|HOLD=true");
Need(AppDomain.CurrentDomain.GetAssemblies().All(x=>!names.Contains(x.GetName().Name,StringComparer.Ordinal)||loaded.Contains(x.GetName().Name)),"Inspected assembly loaded.");
Console.WriteLine("MATH-RS1043-ASSEMBLY-DELTA|historical=13|current=16|policies=2|observations=32|new=3|complete=false|admission=false|PASS");
