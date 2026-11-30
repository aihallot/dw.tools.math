#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture=CultureInfo.InvariantCulture;
const string protocolPath="docs/engineering/m12-splitmix64-protocol-rs534.json";
const string quantities="src/projects/dw.quantities/";
const string statistics="src/projects/dw.tools.math.statistics/";
const string tests="tests/projects/dw.tools.math.statistics.tests/";
const string sourceRoot="build/artifacts/m12-integrated-kernels-verification-b4075c45489d";
const string sourceHash="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5";
var protocol=Read(protocolPath);
Need(S(protocol,"sourceCommit")=="7cfb60a139bdd1de7f884584126c113107a42bf2" && S(protocol,"sdk")=="11.0.100" &&
    S(protocol,"tfm")=="net11.0" && S(protocol,"configuration")=="Release" &&
    protocol["inputCount"]!.GetValue<int>()==46 && protocol["focusedTests"]!.GetValue<int>()==73,
    "Bounded protocol.");
var referencePath=Under(sourceRoot,"verification-report.json");
Need(Hash(referencePath)==sourceHash,"Pinned combined graph authority.");
var reference=Read(referencePath);
Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication") &&
    S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0","Verified combined graph scope.");
var current=reference["currentInputHashes"]!.AsObject();
string[] rootFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
var inputs=current.Where(x=>x.Key.StartsWith(quantities,StringComparison.Ordinal) ||
    x.Key.StartsWith(statistics,StringComparison.Ordinal) || x.Key.StartsWith(tests,StringComparison.Ordinal) ||
    rootFiles.Contains(x.Key,StringComparer.Ordinal)).ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==46 && inputs.Keys.Count(x=>x.StartsWith(quantities,StringComparison.Ordinal))==11 &&
    inputs.Keys.Count(x=>x.StartsWith(statistics,StringComparison.Ordinal))==11 &&
    inputs.Keys.Count(x=>x.StartsWith(tests,StringComparison.Ordinal))==20 &&
    rootFiles.All(inputs.ContainsKey),"Complete current Statistics graph.");
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(sourceRoot,path))==digest,"Current source lineage "+path);
foreach(var prefix in new[]{quantities,statistics,tests})
{
    var paths=Directory.EnumerateFiles(prefix,"*",SearchOption.AllDirectories)
        .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
        .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
    Need(paths.SetEquals(inputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete input roster "+prefix);
}
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-splitmix64-red-"+Guid.NewGuid().ToString("N")[..12]));
Directory.CreateDirectory(root);
foreach(var (path,digest) in inputs)
{
    var copy=Under(root,path);
    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
    File.Copy(path,copy,overwrite:false);
    Need(Hash(copy)==digest,"Isolated input copy "+path);
}
File.WriteAllText(Under(root,"Directory.Build.targets"),"<Project />\n");
var sdk=Run(root,30000,"--version").Trim();
Need(sdk=="11.0.100","SDK pin.");
var project=Under(root,tests+"dw.tools.math.statistics.tests.csproj");
_=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
    "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
var expectedClasses=protocol["classes"]!.AsObject();
Need(expectedClasses.Count==5 && expectedClasses.Sum(x=>x.Value!.GetValue<int>())==73,"Protocol class roster.");
var classes=expectedClasses.Select(x=>x.Key).Order(StringComparer.Ordinal).ToArray();
var filter=string.Join("|",classes.Select(x=>"FullyQualifiedName~"+x+"."));
var results=Under(root,"test-results");
Directory.CreateDirectory(results);
_=Run(root,180000,"test",project,"-c","Release","--no-build","--no-restore","--filter",filter,
    "--results-directory",results,"--logger","trx;LogFileName=focused.trx");
var trxPath=Under(root,"test-results/focused.trx");
Need(new FileInfo(trxPath).Length is >0 and <=8388608,"TRX bound.");
using var reader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=16777216});
var trx=XDocument.Load(reader);
var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
var definitions=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTest").ToDictionary(
    x=>(string)x.Attribute("id")!,x=>x.Elements().Single(e=>e.Name.LocalName=="TestMethod"),StringComparer.OrdinalIgnoreCase);
var outcomes=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
var roster=outcomes.Select(x=>definitions[(string)x.Attribute("testId")!]).Select(x=>
    ((string)x.Attribute("className")!).Split('.').Last()+"."+((string)x.Attribute("name")!)).Order(StringComparer.Ordinal).ToArray();
var expectedTests=new List<string>();
foreach(var name in classes)
{
    var pinned=File.ReadAllText(Under(sourceRoot,tests+name+".cs"));
    var matches=System.Text.RegularExpressions.Regex.Matches(pinned,@"\[TestMethod\]\s*public void (\w+)\(")
        .Select(x=>x.Groups[1].Value).ToArray();
    Need(matches.Length==expectedClasses[name]!.GetValue<int>() &&
        matches.Distinct(StringComparer.Ordinal).Count()==matches.Length,"Pinned test-method declarations "+name);
    expectedTests.AddRange(matches.Select(x=>name+"."+x));
}
Need((int?)counters.Attribute("total")==73 && (int?)counters.Attribute("executed")==73 &&
    (int?)counters.Attribute("passed")==73 && (int?)counters.Attribute("failed")==0 &&
    outcomes.Length==73 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    roster.SequenceEqual(expectedTests.Order(StringComparer.Ordinal),StringComparer.Ordinal),
    "Exact focused generator test roster.");
string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
string[] assemblyNames=["dw.quantities","dw.tools.math.statistics","dw.tools.math.statistics.tests"];
var binaries=assemblyNames.ToDictionary(x=>x,x=>Hash(Built(x,x)),StringComparer.Ordinal);
foreach(var name in assemblyNames.Take(2))
    Need(Hash(Built("dw.tools.math.statistics.tests",name))==binaries[name],"Test consumer identity "+name);
var context=new AssemblyLoadContext("rs534-splitmix64",isCollectible:true);
var vectors=new List<object>();
var boundedCases=new List<object>();
var signedCases=new List<object>();
var refusalCases=new List<object>();
string Digest(string text)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
static string Hex(ulong value)=>value.ToString("x16",CultureInfo.InvariantCulture);
static ulong Word(string text)=>ulong.Parse(text,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture);
var modulus=BigInteger.One<<64;
BigInteger Wrap(BigInteger value)=>value%modulus;
ulong ReferenceWord(ulong seed,ulong consumed)
{
    var state=Wrap(new BigInteger(seed)+(new BigInteger(consumed)+1)*0x9e3779b97f4a7c15UL);
    var first=Wrap((state^(state>>30))*0xbf58476d1ce4e5b9UL);
    var second=Wrap((first^(first>>27))*0x94d049bb133111ebUL);
    return (ulong)(second^(second>>31));
}
(ulong? Value,ulong Consumed) ReferenceBound(ulong seed,ulong start,BigInteger width,int budget)
{
    Need(width>0 && width<=modulus && budget>0,"Reference range.");
    BigInteger threshold=modulus%width;
    for(int i=0;i<budget;i++)
    {
        BigInteger raw=ReferenceWord(seed,checked(start+(ulong)i));
        if(raw>=threshold)return ((ulong)(raw%width),(ulong)(i+1));
    }
    return (null,(ulong)budget);
}
string Checkpoint(ulong seed,ulong counter)=>"splitmix64/v1|"+Hex(seed)+"|"+Hex(counter);
void Reject(Action action,string label)
{
    try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS534-NEGATIVE|"+label+"|PASS");return;}
    throw new InvalidDataException("Negative control accepted: "+label);
}
try
{
    var quantitiesAssembly=context.LoadFromAssemblyPath(Built("dw.quantities","dw.quantities"));
    var product=context.LoadFromAssemblyPath(Built("dw.tools.math.statistics","dw.tools.math.statistics"));
    Need(AssemblyLoadContext.GetLoadContext(quantitiesAssembly)==context && AssemblyLoadContext.GetLoadContext(product)==context &&
        Hash(quantitiesAssembly.Location)==binaries["dw.quantities"] && Hash(product.Location)==binaries["dw.tools.math.statistics"],
        "Loaded isolated identities.");
    Type Statistics(string name)=>product.GetType("Dw.Tools.Math.Statistics."+name,throwOnError:true)!;
    var generatorType=Statistics("SplitMix64Random");
    var positionType=Statistics("SplitMix64Position");
    var codecType=Statistics("SplitMix64PositionCodec");
    static MethodInfo Method(Type type,string name,params Type[] args)=>type.GetMethod(name,args)??throw new InvalidDataException("Missing "+name);
    static object? Invoke(MethodInfo method,object? instance,params object?[] args)=>method.Invoke(instance,args);
    static object Value(MethodInfo method,object? instance,params object?[] args)=>Invoke(method,instance,args)??throw new InvalidDataException("Null "+method.Name);
    object Create(ulong seed,ulong counter)=>Activator.CreateInstance(generatorType,new object[]{seed,counter})!;
    var raw=Method(generatorType,"NextUInt64");
    var unit=Method(generatorType,"NextUnitInterval");
    var bounded=Method(generatorType,"NextBoundedUInt64",typeof(ulong),typeof(int));
    var signed=Method(generatorType,"NextInt64Inclusive",typeof(long),typeof(long),typeof(int));
    var snapshot=Method(generatorType,"Snapshot");
    var resume=Method(generatorType,"FromSnapshot",positionType);
    var format=Method(codecType,"Format",positionType);
    var parse=Method(codecType,"Parse",typeof(string));
    ulong Counter(object generator)=>(ulong)generatorType.GetProperty("Counter")!.GetValue(generator)!;
    string Position(object generator)=>(string)Value(format,null,Value(snapshot,generator));
    void CheckPosition(object generator,ulong seed,ulong counter)
        =>Need(Counter(generator)==counter && Position(generator)==Checkpoint(seed,counter),"Exact checkpoint.");
    object Restore(ulong seed,ulong counter)
    {
        var checkpoint=Checkpoint(seed,counter);
        var position=Value(parse,null,checkpoint);
        Need((string)Value(format,null,position)==checkpoint,"Checkpoint literal parse/format.");
        var generator=Value(resume,null,position);
        CheckPosition(generator,seed,counter);
        return generator;
    }
    Need((string)generatorType.GetField("AlgorithmId")!.GetRawConstantValue()! =="splitmix64/v1" &&
        (string)generatorType.GetField("BoundedTransformId")!.GetRawConstantValue()! =="splitmix64-bounded-rejection/v1",
        "Versioned algorithms.");
    Need(S(protocol,"algorithm")=="splitmix64/v1" && S(protocol,"boundedTransform")=="splitmix64-bounded-rejection/v1","Protocol algorithms.");
    var seeds=protocol["seeds"]!.AsArray().Select(x=>Word(x!.GetValue<string>())).ToArray();
    var starts=protocol["counters"]!.AsArray().Select(x=>Word(x!.GetValue<string>())).ToArray();
    Need(seeds.SequenceEqual(new[]{0UL,1UL,42UL,ulong.MaxValue}) &&
        starts.SequenceEqual(new[]{0UL,100UL,1UL<<63,ulong.MaxValue-5}) &&
        protocol["drawsPerVector"]!.GetValue<int>()==5,"Exact vector roster.");
    var historic=protocol["historicalVectors"]!.AsObject();
    Need(historic.Count==3,"Historical vector roster.");
    void CheckWord(ulong actual,ulong expected)=>Need(actual==expected,"Exact raw word.");
    void CheckCheckpoint(string actual,string expected)=>Need(actual==expected,"Exact checkpoint text.");
    foreach(var seed in seeds)
    foreach(var start in starts)
    {
        var direct=Create(seed,start);
        var restored=Restore(seed,start);
        var unitStream=Create(seed,start);
        var words=new List<string>();
        var units=new List<string>();
        CheckPosition(direct,seed,start);
        CheckPosition(unitStream,seed,start);
        for(ulong i=0;i<5;i++)
        {
            ulong counter=checked(start+i),expected=ReferenceWord(seed,counter);
            ulong observed=(ulong)Value(raw,direct),replayed=(ulong)Value(raw,restored);
            CheckWord(observed,expected);CheckWord(replayed,expected);
            var expectedUnit=global::System.Math.ScaleB((double)(expected>>11),-53);
            var observedUnit=(double)Value(unit,unitStream);
            Need(BitConverter.DoubleToInt64Bits(observedUnit)==BitConverter.DoubleToInt64Bits(expectedUnit) &&
                observedUnit>=0d && observedUnit<1d,"High-53 exact unit interval.");
            words.Add(Hex(observed));
            units.Add(Hex(unchecked((ulong)BitConverter.DoubleToInt64Bits(observedUnit))));
            CheckPosition(direct,seed,counter+1);CheckPosition(restored,seed,counter+1);CheckPosition(unitStream,seed,counter+1);
        }
        if(start==0 && historic.TryGetPropertyValue(Hex(seed),out var prior))
            Need(words.SequenceEqual(prior!.AsArray().Select(x=>x!.GetValue<string>()),StringComparer.Ordinal),"Historical five-word literal.");
        vectors.Add(new{seed=Hex(seed),startCounter=Hex(start),words,unitBits=units,startCheckpoint=Checkpoint(seed,start),
            endCheckpoint=Position(direct)});
    }
    var bounds=protocol["bounds"]!.AsArray().Select(x=>Word(x!.GetValue<string>())).ToArray();
    var budgets=protocol["budgets"]!.AsArray().Select(x=>x!.GetValue<int>()).ToArray();
    ulong boundedStart=Word(S(protocol,"boundedStartCounter"));
    Need(bounds.SequenceEqual(new[]{1UL,10UL,(1UL<<63)+1,ulong.MaxValue}) &&
        budgets.SequenceEqual(new[]{1,4}) && boundedStart==1,"Exact bounded roster.");
    int budgetRefusals=0;
    (object? Result,bool Exhausted) ObserveRange(MethodInfo method,object generator,params object?[] arguments)
    {
        try{return (Invoke(method,generator,arguments),false);}
        catch(TargetInvocationException ex) when(ex.InnerException?.GetType()==typeof(InvalidOperationException)){return (null,true);}
    }
    foreach(var seed in seeds)
    foreach(var bound in bounds)
    foreach(var budget in budgets)
    {
        var expected=ReferenceBound(seed,boundedStart,bound,budget);
        var generator=Restore(seed,boundedStart);
        var actual=ObserveRange(bounded,generator,bound,budget);
        Need(actual.Exhausted==!expected.Value.HasValue && (actual.Exhausted || (ulong)actual.Result! == expected.Value!.Value),
            "Independent bounded transformation.");
        if(actual.Exhausted)budgetRefusals++;
        CheckPosition(generator,seed,boundedStart+expected.Consumed);
        boundedCases.Add(new{seed=Hex(seed),startCounter=Hex(boundedStart),bound=Hex(bound),budget,
            consumed=expected.Consumed,result=actual.Exhausted?null:Hex((ulong)actual.Result!),endCheckpoint=Position(generator)});
    }
    Need(budgetRefusals>0,"Observed bounded rejection exhaustion.");
    var signedRanges=protocol["signedRanges"]!.AsArray().Select(x=>x!.AsArray().Select(y=>long.Parse(y!.GetValue<string>(),CultureInfo.InvariantCulture)).ToArray()).ToArray();
    Need(signedRanges.Length==4 && signedRanges.All(x=>x.Length==2) && protocol["signedBudget"]!.GetValue<int>()==4,"Signed ranges.");
    foreach(var seed in seeds)
    foreach(var range in signedRanges)
    {
        long lower=range[0],upper=range[1];
        var width=new BigInteger(upper)-lower+1;
        var expected=ReferenceBound(seed,boundedStart,width,4);
        var generator=Restore(seed,boundedStart);
        var actual=ObserveRange(signed,generator,lower,upper,4);
        Need(actual.Exhausted==!expected.Value.HasValue &&
            (actual.Exhausted || (long)actual.Result! == (long)(new BigInteger(lower)+expected.Value!.Value)),
            "Independent inclusive signed transformation.");
        CheckPosition(generator,seed,boundedStart+expected.Consumed);
        signedCases.Add(new{seed=Hex(seed),startCounter=Hex(boundedStart),lower=lower.ToString(CultureInfo.InvariantCulture),
            upper=upper.ToString(CultureInfo.InvariantCulture),budget=4,consumed=expected.Consumed,
            result=actual.Exhausted?null:((long)actual.Result!).ToString(CultureInfo.InvariantCulture),endCheckpoint=Position(generator)});
    }
    void CheckRefusal(Action action,string type,string? parameter)
    {
        try{action();}
        catch(TargetInvocationException ex)
        {
            var error=ex.InnerException;
            Need(error?.GetType().Name==type && (parameter is null || error is ArgumentException ae && ae.ParamName==parameter),
                "Exact refusal contract.");return;
        }
        throw new InvalidDataException("Expected refusal "+type);
    }
    void Refuse(string name,Action action,string type,string? parameter,object? generator=null,ulong? counter=null)
    {
        string? before=generator is null?null:Position(generator);
        CheckRefusal(action,type,parameter);
        if(generator is not null)Need(Counter(generator)==counter && Position(generator)==before,"Refusal is atomic.");
        refusalCases.Add(new{name,type,parameter,checkpoint=before});
        Console.WriteLine("MATH-RS534-RNG-REFUSAL|case="+name+"|type="+type+"|parameter="+(parameter??"none")+"|PASS");
    }
    var valid=Create(42,0);
    Refuse("zero-bound",()=>Invoke(bounded,valid,0UL,1),"ArgumentOutOfRangeException","exclusiveUpperBound",valid,0);
    Refuse("zero-budget",()=>Invoke(bounded,valid,10UL,0),"ArgumentOutOfRangeException","maxRawDraws",valid,0);
    Refuse("reversed-range",()=>Invoke(signed,valid,2L,1L,1),"ArgumentOutOfRangeException","upperInclusive",valid,0);
    Refuse("signed-zero-budget",()=>Invoke(signed,valid,-1L,1L,0),"ArgumentOutOfRangeException","maxRawDraws",valid,0);
    var exhausted=Restore(42,ulong.MaxValue);
    Refuse("exhausted-word",()=>Invoke(raw,exhausted),"InvalidOperationException",null,exhausted,ulong.MaxValue);
    Refuse("exhausted-unit",()=>Invoke(unit,exhausted),"InvalidOperationException",null,exhausted,ulong.MaxValue);
    Refuse("uppercase-checkpoint",()=>Invoke(parse,null,"splitmix64/v1|000000000000002A|0000000000000000"),"FormatException",null);
    Refuse("unknown-checkpoint-version",()=>Invoke(parse,null,"splitmix64/v2|000000000000002a|0000000000000000"),"FormatException",null);
    Refuse("null-checkpoint",()=>Invoke(parse,null,new object?[]{null}),"ArgumentNullException","value");
    var wrongPosition=Activator.CreateInstance(positionType,new object[]{"splitmix64/v2",42UL,0UL})!;
    Refuse("unknown-snapshot-version",()=>Invoke(resume,null,wrongPosition),"ArgumentException","snapshot");
    Reject(()=>CheckWord(ReferenceWord(0,0)^1UL,ReferenceWord(0,0)),"altered-raw-word");
    Reject(()=>CheckCheckpoint(Checkpoint(42,1),Checkpoint(42,0)),"altered-checkpoint");
    Reject(()=>Need(ReferenceBound(0,1,10,1).Value==ulong.MaxValue,"Altered bounded result."),"altered-bounded-result");
    Reject(()=>CheckRefusal(()=>Invoke(bounded,valid,0UL,1),"InvalidOperationException",null),"altered-refusal-type");
}
finally{context.Unload();}
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(root,path))==digest,"Current/isolated input drift "+path);
foreach(var (name,digest) in binaries)Need(Hash(Built(name,name))==digest,"Producer drift "+name);
foreach(var name in assemblyNames.Take(2))Need(Hash(Built("dw.tools.math.statistics.tests",name))==binaries[name],"Consumer drift.");
Need(Hash(referencePath)==sourceHash,"Reference drift.");
Need(vectors.Count==16 && boundedCases.Count==32 && signedCases.Count==16 && refusalCases.Count==10,"Observation roster.");
string RowsDigest(IEnumerable<object> values)=>Digest(JsonSerializer.Serialize(values));
Console.WriteLine("MATH-RS534-RNG-VECTORS|vectors=16|rawWords=80|unitWords=80|historicalVectors=3|sha256="+RowsDigest(vectors)+"|PASS");
Console.WriteLine("MATH-RS534-RNG-RANGES|boundedCases=32|signedCases=16|boundedSha256="+RowsDigest(boundedCases)+
    "|signedSha256="+RowsDigest(signedCases)+"|PASS");
var receipt=new
{
    schemaVersion=1,sourceCommit="7cfb60a139bdd1de7f884584126c113107a42bf2",sdk,tfm="net11.0",configuration="Release",inputHashes=inputs,
    sourceReferenceSha256=sourceHash,protocolSha256=Hash(protocolPath),driverSha256=Hash("docs/engineering/ProbeM12SplitMix64Baseline.cs"),
    binaryHashes=binaries,trxSha256=Hash(trxPath),testRoster=roster,vectors,boundedCases,signedCases,refusals=refusalCases,
    focusedTests=73,classes=5,vectorCount=16,rawWords=80,unitWords=80,historicalVectors=3,
    boundedCount=32,signedCount=16,typedRefusals=10,negativeControls=4,
    lockedRestore=true,auditEnabled=true,newMeasurements=false,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Receipt bound.");
var reportPath=Under(root,"baseline-report.json");
File.WriteAllBytes(reportPath,bytes);
Console.WriteLine("MATH-RS534-SPLITMIX64-BASELINE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|inputs=46|binaryIdentities=3|focusedPassed=73|classes=5|vectors=16|rawWords=80|unitWords=80|boundedCases=32|signedCases=16|typedRefusals=10|negativeControls=4|audit=true|measurements=false|productionChanged=false|publication=false|PASS");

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
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("M12 SplitMix64 baseline: "+reason);}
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
