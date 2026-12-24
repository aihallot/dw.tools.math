#:property PublishAot=false
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
var repo = Path.GetFullPath(".");
using var pinDoc = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
using var currentDoc = JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-add-budget-evidence-rs458.json"));
var pin = pinDoc.RootElement;
var current = currentDoc.RootElement;
Need(Text(pin,"sourceCommit") == "155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace") == "build/artifacts/m12-rs440-f592afe88f61" &&
    Text(current,"sourceResultCommit") == "8eca0341521bdffc34f694eb7b8c5b22b4960f10" &&
    Text(current,"workspace") == "build/artifacts/m12-add-green-35cd48034ff9", "Evidence identity.");
var oldRoot = Path.Combine(repo,Text(pin,"workspace"));
var newRoot = Path.Combine(repo,Text(current,"workspace"));
var snapshot = Path.Combine(oldRoot,"source-snapshot.json");
var artifacts = new Dictionary<string,string>(StringComparer.Ordinal);
void Pin(string path,string hash)
{
    Need(Hash(path) == hash,"Artifact drift: "+path);
    artifacts.Add(path,hash);
}
Pin(snapshot,Text(pin,"sourceSnapshotSha256"));
Pin(Path.Combine(oldRoot,"assembly-identities.json"),Text(pin,"identityReportSha256"));
using var inputsDoc = JsonDocument.Parse(File.ReadAllText(snapshot));
var inputs = inputsDoc.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) && !x.Contains(':') &&
    !x.Contains('\\') && !x.Split('/').Any(p=>p is "" or "." or "..")),"Pinned input roster.");
var deltas = current.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
Need(deltas.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"src/projects/dw.quantities/ExactRationalBudget.cs",
    "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}),"Admitted delta roster.");
var oldRow = pin.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")=="dw.quantities");
var oldDll = Path.Combine(oldRoot,Text(oldRow,"targetPath"));
var newDll = Path.Combine(newRoot,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll");
var testDir = Path.Combine(newRoot,"build","artifacts","bin","dw.quantities.tests","Release","net11.0");
Pin(oldDll,Text(oldRow,"sha256"));
Pin(Path.Combine(oldRoot,"build","artifacts","obj","dw.quantities","project.assets.json"),Text(oldRow,"assetsSha256"));
Pin(newDll,Text(current,"dllSha256"));
Pin(Path.Combine(testDir,"dw.quantities.dll"),Text(current,"dllSha256"));
Pin(Path.Combine(testDir,"dw.quantities.tests.dll"),Text(current,"testDllSha256"));
Pin(Path.Combine(newRoot,"test-results","focused.trx"),Text(current,"trxSha256"));
Need(artifacts.Count==8 && Hash(oldDll)!=Hash(newDll),"Distinct qualified DLLs.");
void CheckInputs()
{
    foreach(var (path,oldHash) in inputs)
    {
        var newHash=oldHash;
        if(deltas.TryGetValue(path,out var delta))
        {
            Need(Text(delta,"oldSha256")==oldHash,"Delta baseline.");
            newHash=Text(delta,"currentSha256");
            Need(newHash!=oldHash,"Delta missing.");
        }
        Need(Hash(Path.Combine(oldRoot,path))==oldHash &&
            Hash(Path.Combine(repo,path))==newHash && Hash(Path.Combine(newRoot,path))==newHash,"Source drift: "+path);
    }
    Need(artifacts.All(x=>Hash(x.Key)==x.Value),"Artifact drift.");
}
CheckInputs();
var oldContext = new AssemblyLoadContext("rs440",isCollectible:true);
var newContext = new AssemblyLoadContext("rs458",isCollectible:true);
var oldAssembly = oldContext.LoadFromAssemblyPath(oldDll);
var newAssembly = newContext.LoadFromAssemblyPath(newDll);
Need(oldAssembly.FullName==newAssembly.FullName && oldAssembly.GetName().Name=="dw.quantities" &&
    AssemblyLoadContext.GetLoadContext(oldAssembly)==oldContext &&
    AssemblyLoadContext.GetLoadContext(newAssembly)==newContext &&
    Hash(oldAssembly.Location)==Text(oldRow,"sha256") && Hash(newAssembly.Location)==Text(current,"dllSha256"),"Loaded identities.");
var oldSurface = Surface(oldAssembly);
var newSurface = Surface(newAssembly);
Need(oldSurface.Length>0 && newSurface.Length>0,"Empty exported surface.");
if (!oldSurface.SequenceEqual(newSurface,StringComparer.Ordinal))
{
    foreach(var entry in oldSurface.Except(newSurface,StringComparer.Ordinal)) Console.WriteLine("REMOVED "+entry);
    foreach(var entry in newSurface.Except(oldSurface,StringComparer.Ordinal)) Console.WriteLine("ADDED "+entry);
    throw new InvalidDataException("Bounded public/protected signature mismatch.");
}
var surfaceHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",oldSurface))));
Console.WriteLine("MATH-RS459-QUANTITIES-SURFACE|types="+oldAssembly.GetExportedTypes().Length+"|entries="+oldSurface.Length+"|sha256="+surfaceHash+"|differences=0|completeApi=false|PASS");
var oldReplay = Replay(oldAssembly);
var newReplay = Replay(newAssembly);
Need(oldReplay.SequenceEqual(newReplay,StringComparer.Ordinal),"Exact replay mismatch.");
var replayHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",oldReplay))));
CheckInputs();
oldContext.Unload();
newContext.Unload();
Console.WriteLine("MATH-RS459-EXACT-REPLAY|cases="+oldReplay.Length+"|sha256="+replayHash+"|oracle=true|inputs=294|deltas=2|artifacts=8|rebuild=false|publication=false|PASS");

static bool Visible(MethodBase method)=>method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;
static bool VisibleField(FieldInfo field)=>field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;
static string[] Surface(Assembly assembly)
{
    const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.DeclaredOnly;
    var result=new List<string>();
    foreach(var type in assembly.GetExportedTypes())
    {
        var prefix=type.FullName ?? throw new InvalidDataException("Unnamed exported type.");
        result.Add(prefix+"|type|"+type.Attributes+"|"+type.BaseType+"|"+string.Join(",",type.GetInterfaces().Select(x=>x.ToString()).Order(StringComparer.Ordinal)));
        foreach(var method in type.GetMethods(flags).Where(Visible))
            result.Add(prefix+"|method|"+method.Attributes+"|"+method+"|"+Parameters(method.GetParameters()));
        foreach(var ctor in type.GetConstructors(flags).Where(Visible))
            result.Add(prefix+"|constructor|"+ctor.Attributes+"|"+ctor+"|"+Parameters(ctor.GetParameters()));
        foreach(var field in type.GetFields(flags).Where(VisibleField))
            result.Add(prefix+"|field|"+field.Attributes+"|"+field+(field.IsLiteral?"|"+Convert.ToString(field.GetRawConstantValue(),CultureInfo.InvariantCulture):""));
        foreach(var property in type.GetProperties(flags).Where(x=>x.GetAccessors(true).Any(Visible)))
            result.Add(prefix+"|property|"+property.Attributes+"|"+property+"|"+Parameters(property.GetIndexParameters()));
        foreach(var evt in type.GetEvents(flags).Where(x=>(x.AddMethod is { } a && Visible(a)) || (x.RemoveMethod is { } d && Visible(d))))
            result.Add(prefix+"|event|"+evt.Attributes+"|"+evt);
    }
    return result.Order(StringComparer.Ordinal).ToArray();
}
static string Parameters(ParameterInfo[] parameters)=>string.Join(";",parameters.Select(x=>x.Position+":"+x.Name+":"+x.ParameterType+":"+x.Attributes+
    (x.HasDefaultValue?":"+Convert.ToString(x.RawDefaultValue,CultureInfo.InvariantCulture):"")));
static string[] Replay(Assembly assembly)
{
    var type=assembly.GetType("dw.quantities.ExactRational",throwOnError:true)!;
    var ctor=type.GetConstructor(new[]{typeof(BigInteger),typeof(BigInteger)}) ?? throw new InvalidDataException("Constructor missing.");
    var numerator=type.GetProperty("Numerator") ?? throw new InvalidDataException("Numerator missing.");
    var denominator=type.GetProperty("Denominator") ?? throw new InvalidDataException("Denominator missing.");
    var result=new List<string>();
    object Q(int n,int d)=>ctor.Invoke(new object[]{new BigInteger(n),new BigInteger(d)});
    void Case(string name,object value,int n,int d)
    {
        Need((BigInteger)numerator.GetValue(value)! ==new BigInteger(n) &&
            (BigInteger)denominator.GetValue(value)! ==new BigInteger(d),"Exact oracle: "+name);
        result.Add(name+"="+n+"/"+d);
    }
    object Op(string name,object a,object b)=>(type.GetMethod(name,new[]{type,type}) ??
        throw new InvalidDataException("Missing operator "+name)).Invoke(null,new[]{a,b})!;
    Case("normalize",Q(6,-8),-3,4);
    Case("zero",Activator.CreateInstance(type)!,0,1);
    Case("add",Op("op_Addition",Q(1,7),Q(1,5)),12,35);
    Case("cancel",Op("op_Addition",Q(1,7),Q(-1,7)),0,1);
    Case("multiply",Op("op_Multiply",Q(1,7),Q(1,7)),1,49);
    Case("subtract",Op("op_Subtraction",Q(5,6),Q(1,4)),7,12);
    Case("divide",Op("op_Division",Q(-2,3),Q(4,5)),-5,6);
    try { _=Op("op_Division",Q(1,1),Q(0,1)); }
    catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(DivideByZeroException))
    { result.Add("divide-zero=DivideByZeroException"); return result.ToArray(); }
    throw new InvalidDataException("Division by zero did not refuse.");
}
static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 Quantities compatibility: "+message);}
