#:property PublishAot=false
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var irMode = args is ["--check-ir-replay"];
if (!irMode && args is not ["--check"]) throw new ArgumentException("Expected --check or --check-ir-replay.");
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
string PinnedDependency(string name)
{
    var row=pin.GetProperty("assemblies").EnumerateArray().Single(x=>Text(x,"assemblyName")==name);
    var path=Path.Combine(oldRoot,Text(row,"targetPath"));
    Pin(path,Text(row,"sha256"));
    return path;
}
var irPath=irMode?PinnedDependency("dw.tools.math.ir"):null;
var compositionPath=irMode?PinnedDependency("dw.tools.math.composition"):null;
Need(artifacts.Count==(irMode?10:8) && Hash(oldDll)!=Hash(newDll),"Distinct qualified DLLs.");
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
if(irMode)
{
    string[] Observe(AssemblyLoadContext context,Assembly quantities)
    {
        var ir=context.LoadFromAssemblyPath(irPath!);
        var composition=context.LoadFromAssemblyPath(compositionPath!);
        Need(AssemblyLoadContext.GetLoadContext(ir)==context && AssemblyLoadContext.GetLoadContext(composition)==context &&
            Hash(ir.Location)==artifacts[irPath!] && Hash(composition.Location)==artifacts[compositionPath!],"Pinned dependency identity.");
        var scalar=ir.GetType("Dw.Tools.Math.Ir.IrExactScalar",throwOnError:true)!;
        Need(scalar.GetProperty("Value")!.PropertyType.Assembly==quantities,"IR dependency binding.");
        var step=composition.GetType("Dw.Tools.Math.Composition.ExactPipelineStep",throwOnError:true)!;
        Need(step.GetProperty("Amount")!.PropertyType.Assembly==quantities,"Composition dependency binding.");
        return IrReplay(ir,composition,quantities);
    }
    var oldGoldens=Observe(oldContext,oldAssembly);
    var newGoldens=Observe(newContext,newAssembly);
    Need(oldGoldens.SequenceEqual(newGoldens,StringComparer.Ordinal),"Cross-context golden differences.");
    foreach(var marker in oldGoldens) Console.WriteLine(marker);
    CheckInputs();
    oldContext.Unload();
    newContext.Unload();
    Console.WriteLine("MATH-RS460-IR-REPLAY|contexts=2|irFixtures=5|irRefusals=3|replayKeys=3|cacheHit=true|inputs=294|deltas=2|artifacts=10|differences=0|rebuild=false|publication=false|PASS");
    return;
}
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
static string[] IrReplay(Assembly ir,Assembly composition,Assembly quantities)
{
    var results=new List<string>();
    Type Ir(string name)=>ir.GetType("Dw.Tools.Math.Ir."+name,throwOnError:true)!;
    Type Co(string name)=>composition.GetType("Dw.Tools.Math.Composition."+name,throwOnError:true)!;
    Type Qu(string name)=>quantities.GetType("dw.quantities."+name,throwOnError:true)!;
    static object Invoke(MethodInfo method,params object?[] args)=>method.Invoke(null,args) ?? throw new InvalidDataException("Null invocation: "+method.Name);
    static MethodInfo Method(Type type,string name,params Type[] parameters)=>type.GetMethod(name,parameters) ?? throw new InvalidDataException("Missing "+type.Name+"."+name);
    static object Property(object instance,string name)=>instance.GetType().GetProperty(name)?.GetValue(instance) ?? throw new InvalidDataException("Missing "+name);
    var nodeType=Ir("IrNode");
    var decode=Method(Ir("IrCanonicalJsonCodec"),"Decode",typeof(string));
    var encode=Method(Ir("IrCanonicalJsonCodec"),"Encode",nodeType);
    var semantic=Method(Ir("IrCanonicalHashes"),"SemanticStructuralSha256",nodeType);
    var presentation=Method(Ir("IrCanonicalHashes"),"PresentationSha256",nodeType);
    (string Name,string Json,string Semantic,string Presentation)[] goldens=[
        ("rational","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}}","be764c435511c0a2acc8e842949982564e03442e9dc18ece2e2510d5243c3d08","5724c990b31d9622f771dece45ee7064d15a14489f7d5b270085395096045917"),
        ("negative-zero","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}}","ff88a8b69c39288759253118335ec3f1fb9f79676f0b363cd8ae8c5fa3d4dcce","22d0b8997de0da80e0ee177057c05f2e3bce39e43d9d82a2e097aef74a81d8f4"),
        ("temperature","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"quantity\",\"value\":{\"kind\":\"exact\",\"numerator\":\"5463\",\"denominator\":\"20\"},\"unit\":\"si.kelvin\",\"system\":\"Si\",\"dimensions\":[0,0,0,0,1,0,0,0],\"temperature\":\"Absolute\"}}","a3ef1a9c8f44e6db44ba21126b1c30e5c32ef23b4cfc15c8a6c1909081f34514","5afa0a200632a702e2a5e9a2cc8cde390da122840f23f01d231cd56c0b304480"),
        ("scope","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"symbol\",\"identity\":\"bound:scope-a:0\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":\"scope-a\",\"slot\":0}]}}","a030a795d66af555882fec3308e3f374765dd7cc349e5d09aad52f45d1265664","d025ae2a450b20fcbe0785e75095138143bf539b80c8a3f7258430672042a8b6"),
        ("restriction","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"restricted\",\"expression\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}]},\"assumptions\":[{\"symbol\":{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},\"relation\":\"NotEqual\",\"right\":{\"kind\":\"exact\",\"numerator\":\"0\",\"denominator\":\"1\"}}]}}","fe8403160420193b82899d70d02533e5f226c013709fbe9c474fe10de2f39197","cc2767a756c2fc3e04558658d11af13d8cabb09723a0447c51bb2224d5bd4041")
    ];
    foreach(var fixture in goldens)
    {
        var node=Invoke(decode,fixture.Json);
        Need((string)Invoke(encode,node)==fixture.Json &&
            (string)Invoke(semantic,node)==fixture.Semantic &&
            (string)Invoke(presentation,node)==fixture.Presentation,"IR golden "+fixture.Name);
        results.Add("MATH-RS460-IR-GOLDEN|case="+fixture.Name+"|semantic="+fixture.Semantic+"|presentation="+fixture.Presentation+"|PASS");
    }
    void Refuse<T>(string json) where T:Exception
    {
        try { _=Invoke(decode,json); }
        catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(T)) { return; }
        throw new InvalidDataException("Expected "+typeof(T).Name);
    }
    var rationalJson=goldens[0].Json;
    Refuse<FormatException>(rationalJson.Replace("\"numerator\":\"-3\",\"denominator\":\"4\"","\"numerator\":\"-6\",\"denominator\":\"8\"",StringComparison.Ordinal));
    Refuse<FormatException>(rationalJson.Replace("\"numerator\":\"-3\"","\"numerator\":\"-3\",\"numerator\":\"-3\"",StringComparison.Ordinal));
    Refuse<NotSupportedException>(rationalJson.Replace("math-ir/1","math-ir/2",StringComparison.Ordinal));
    var rational=Qu("ExactRational");
    var dimension=Qu("DimensionVector");
    var unit=Qu("UnitDefinition");
    var step=Co("ExactPipelineStep");
    var contextType=Co("ExactReplayContext");
    var cacheType=Co("ExactReplayCache");
    var system=Qu("UnitSystem");
    var transform=Qu("UnitTransformKind");
    object Q(int n,int d)=>Activator.CreateInstance(rational,new object[]{new BigInteger(n),new BigInteger(d)})!;
    object D(int length,int time)=>Activator.CreateInstance(dimension,new object[]{length,0,time,0,0,0,0,0})!;
    object Unit(string id,int l,int t,int n,int d)=>Activator.CreateInstance(unit,new object[]{id,id,id,
        Enum.Parse(system,"Si"),D(l,t),Q(n,d),Q(0,1),Enum.Parse(transform,"Linear"),Array.Empty<string>()})!;
    var km=Unit("km",1,0,1000,1);
    var metre=Unit("m",1,0,1,1);
    var minute=Unit("min",0,1,60,1);
    var kmh=Unit("km/h",1,-1,5,18);
    var start=Method(step,"Start",rational,unit);
    var convert=Method(step,"Convert",unit);
    var divide=Method(step,"Divide",rational,unit);
    var create=Method(contextType,"Create",typeof(string),typeof(string),typeof(string),typeof(string),typeof(string));
    var run=Method(Co("ExactReplayRunner"),"Run",typeof(IEnumerable<>).MakeGenericType(step),contextType,cacheType,typeof(CancellationToken));
    var cache=Activator.CreateInstance(cacheType,new object[]{4})!;
    string Case(int amount,string catalog,string expectedKey,int expectedValue,bool hit)
    {
        var steps=Array.CreateInstance(step,4);
        steps.SetValue(Invoke(start,Q(amount,1),km),0);
        steps.SetValue(Invoke(convert,metre),1);
        steps.SetValue(Invoke(divide,Q(2,1),minute),2);
        steps.SetValue(Invoke(convert,kmh),3);
        var context=Invoke(create,"assumptions/a","policy/1",catalog,"exact","none/1");
        var receipt=Invoke(run,steps,context,cache,CancellationToken.None);
        var key=(string)Property(Property(receipt,"Key"),"Digest");
        var value=Property(Property(receipt,"Result"),"DisplayValue");
        Need(key==expectedKey && (bool)Property(receipt,"CacheHit")==hit &&
            (BigInteger)Property(value,"Numerator")==new BigInteger(expectedValue) &&
            (BigInteger)Property(value,"Denominator")==BigInteger.One,"Exact replay golden.");
        return key;
    }
    const string originalKey="7c8a076253eaf5190f04f0cefba7689130f0d400d28c446cda1434f3a56fce59";
    const string catalogKey="33d330ebf468276d34f06ae73a2afcbadf96374301985d1fdb5b58b45ad2f5a0";
    const string amountKey="45e95af03a1ede948b607f0487500d2c06e877f66f057e27dfb5573af338b216";
    var first=Case(5,"catalog/1",originalKey,150,false);
    var hit=Case(5,"catalog/1",originalKey,150,true);
    var catalog=Case(5,"catalog/2",catalogKey,150,false);
    var amount=Case(6,"catalog/1",amountKey,180,false);
    Need(first==hit && new[]{first,catalog,amount}.Distinct(StringComparer.Ordinal).Count()==3 &&
        (int)Property(cache,"Count")==3,"Replay cache and key separation.");
    results.Add("MATH-RS460-REPLAY-GOLDEN|base="+first+"|catalog="+catalog+"|amount="+amount+"|values=150,150,180|cacheHit=true|PASS");
    return results.ToArray();
}
static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var stream=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(stream));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 Quantities compatibility: "+message);}
