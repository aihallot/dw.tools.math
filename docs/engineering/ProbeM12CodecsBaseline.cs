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
const string protocolPath="docs/engineering/m12-codecs-protocol-rs532.json";
const string quantities="src/projects/dw.quantities/";
const string ir="src/projects/dw.tools.math.ir/";
const string codecs="src/projects/dw.tools.math.codecs/";
const string tests="tests/projects/dw.tools.math.codecs.tests/";
const string sourceRoot="build/artifacts/m12-ir-canonical-red-6fdf158f6990";
const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
const string sourceHash="e6dee6e4ad5b7b995df16a0903f576dbbbc95137199436c57bb8003f936b6d6e";
const string snapshotHash="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e";
var protocol=Read(protocolPath);
Need(S(protocol,"sourceCommit")=="9fbe1f334022ec5198c65a4b071e34647722f09c" && S(protocol,"sdk")=="11.0.100" &&
    S(protocol,"tfm")=="net11.0" && S(protocol,"configuration")=="Release" &&
    protocol["inputCount"]!.GetValue<int>()==52 && protocol["focusedTests"]!.GetValue<int>()==350,
    "Bounded protocol.");
var referencePath=Under(sourceRoot,"baseline-report.json");
var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
Need(Hash(referencePath)==sourceHash && Hash(snapshotPath)==snapshotHash,"Pinned graph authorities.");
var reference=Read(referencePath);
Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication") &&
    S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0","Verified combined graph scope.");
var current=reference["inputHashes"]!.AsObject();
var snapshot=Read(snapshotPath)["inputs"]!.AsObject();
string[] rootFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
var inputs=current.Where(x=>x.Key.StartsWith(quantities,StringComparison.Ordinal) ||
    x.Key.StartsWith(ir,StringComparison.Ordinal) || rootFiles.Contains(x.Key,StringComparer.Ordinal))
    .ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>(),StringComparer.Ordinal);
Need(inputs.Count==23 && inputs.Keys.Count(x=>x.StartsWith(quantities,StringComparison.Ordinal))==11 &&
    inputs.Keys.Count(x=>x.StartsWith(ir,StringComparison.Ordinal))==8 &&
    rootFiles.All(inputs.ContainsKey),"Current product and build input roster.");
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(sourceRoot,path))==digest,"Current source lineage "+path);
var codecInputs=snapshot.Where(x=>x.Key.StartsWith(codecs,StringComparison.Ordinal)).ToArray();
Need(codecInputs.Length==11,"Historical codec source roster.");
foreach(var (path,node) in codecInputs)
{
    var digest=node!.GetValue<string>();
    Need(Hash(path)==digest && Hash(Under(snapshotRoot,path))==digest,"Historical codec input "+path);
    inputs.Add(path,digest);
}
var testInputs=snapshot.Where(x=>x.Key.StartsWith(tests,StringComparison.Ordinal)).ToArray();
Need(testInputs.Length==18,"Historical codec test roster.");
foreach(var (path,node) in testInputs)
{
    var digest=node!.GetValue<string>();
    Need(Hash(path)==digest && Hash(Under(snapshotRoot,path))==digest,"Historical test input "+path);
    inputs.Add(path,digest);
}
Need(inputs.Count==52,"Complete isolated graph count.");
foreach(var prefix in new[]{quantities,ir,codecs,tests})
{
    var paths=Directory.EnumerateFiles(prefix,"*",SearchOption.AllDirectories)
        .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
        .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
    Need(paths.SetEquals(inputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete input roster "+prefix);
}
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-codecs-red-"+Guid.NewGuid().ToString("N")[..12]));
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
var project=Under(root,tests+"dw.tools.math.codecs.tests.csproj");
_=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
    "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
var expectedClasses=protocol["classes"]!.AsObject();
Need(expectedClasses.Count==16 && expectedClasses.Sum(x=>x.Value!.GetValue<int>())==350,"Protocol class roster.");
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
    var pinned=File.ReadAllText(Under(snapshotRoot,tests+name+".cs"));
    var matches=System.Text.RegularExpressions.Regex.Matches(pinned,@"\[TestMethod\]\s*public void (\w+)\(")
        .Select(x=>x.Groups[1].Value).ToArray();
    Need(matches.Length==expectedClasses[name]!.GetValue<int>() &&
        matches.Distinct(StringComparer.Ordinal).Count()==matches.Length,"Pinned test-method declarations "+name);
    expectedTests.AddRange(matches.Select(x=>name+"."+x));
}
Need((int?)counters.Attribute("total")==350 && (int?)counters.Attribute("executed")==350 &&
    (int?)counters.Attribute("passed")==350 && (int?)counters.Attribute("failed")==0 &&
    outcomes.Length==350 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    roster.SequenceEqual(expectedTests.Order(StringComparer.Ordinal),StringComparer.Ordinal),
    "Exact focused codec test roster.");
string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
string[] assemblyNames=["dw.quantities","dw.tools.math.ir","dw.tools.math.codecs","dw.tools.math.codecs.tests"];
var binaries=assemblyNames.ToDictionary(x=>x,x=>Hash(Built(x,x)),StringComparer.Ordinal);
foreach(var name in assemblyNames.Take(3))
    Need(Hash(Built("dw.tools.math.codecs.tests",name))==binaries[name],"Test consumer identity "+name);
var context=new AssemblyLoadContext("rs532-current-codecs",isCollectible:true);
var representations=new Dictionary<string,string>(StringComparer.Ordinal);
var observedRefusals=new Dictionary<string,string>(StringComparer.Ordinal);
string Digest(string text)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
void Reject(Action action,string label)
{
    try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS532-NEGATIVE|"+label+"|PASS");return;}
    throw new InvalidDataException("Negative control accepted: "+label);
}
try
{
    var loaded=new Dictionary<string,Assembly>(StringComparer.Ordinal);
    foreach(var name in assemblyNames.Take(3))
    {
        var assembly=context.LoadFromAssemblyPath(Built(name,name));
        Need(AssemblyLoadContext.GetLoadContext(assembly)==context && assembly.GetName().Name==name &&
            Hash(assembly.Location)==binaries[name],"Loaded isolated identity "+name);
        loaded.Add(name,assembly);
    }
    Type Ir(string name)=>loaded["dw.tools.math.ir"].GetType("Dw.Tools.Math.Ir."+name,throwOnError:true)!;
    Type Codec(string name)=>loaded["dw.tools.math.codecs"].GetType("Dw.Tools.Math.Codecs."+name,throwOnError:true)!;
    static MethodInfo Method(Type type,string name,params Type[] args)=>type.GetMethod(name,args)??throw new InvalidDataException("Missing "+name);
    static object Invoke(MethodInfo method,params object?[] args)=>method.Invoke(null,args)??throw new InvalidDataException("Null "+method.Name);
    static object? Property(object value,string name)
    {
        var property=value.GetType().GetProperty(name)??throw new InvalidDataException("Missing result property "+name);
        return property.GetValue(value);
    }
    static string Text(object value,string name)=>Property(value,name) as string??throw new InvalidDataException("Missing result text "+name);
    var nodeType=Ir("IrNode");
    var decode=Method(Ir("IrCanonicalJsonCodec"),"Decode",typeof(string));
    var encode=Method(Ir("IrCanonicalJsonCodec"),"Encode",nodeType);
    string halfJson=S(protocol,"halfJson");
    Need(halfJson=="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"}}","Pinned exact half literal.");
    var half=Invoke(decode,halfJson);
    string semantic=Digest("math-ir/1-sha256\nsemantic-structural\n"+halfJson);
    void Admit(object result)
    {
        Need(Property(result,"IsAdmitted") is true && Property(result,"Status")?.ToString()=="Admitted" &&
            Text(result,"CanonicalText")=="1/2" && Text(result,"SemanticStructuralSha256")==semantic &&
            Property(result,"Expression") is {} expression && (string)Invoke(encode,expression)==halfJson,
            "Original exact IR and digest.");
    }
    var expected=protocol["goldens"]!.AsObject();
    Need(expected.Count==8,"Eight literal representation roster.");
    void CheckRepresentation(string key,string actual)
    {
        string literal=S(expected,key);
        bool match=key is "contentMathMl" or "presentationMathMl" or "annotatedMathMl" or "omml"
            ?XNode.DeepEquals(XElement.Parse(literal),XElement.Parse(actual)):actual==literal;
        Need(match,"Independent representation "+key);
    }
    void Record(string key,string actual)
    {
        CheckRepresentation(key,actual);
        representations.Add(key,actual);
        Console.WriteLine("MATH-RS532-CODEC-GOLDEN|case="+key+"|sha256="+Digest(actual)+"|PASS");
    }
    var parse=Method(Codec("CanonicalMathNotation"),"Parse",typeof(string));
    var render=Method(Codec("CanonicalMathNotation"),"Render",nodeType);
    var notation=Invoke(parse,"1/2");Admit(notation);
    var rendered=Invoke(render,half);Admit(rendered);
    Record("canonicalText",Text(rendered,"CanonicalText"));
    Record("latex",Text(rendered,"Latex"));
    Need(Text(notation,"Latex")==representations["latex"],"Parse/render LaTeX parity.");
    var convention=Codec("LatexJuxtapositionConvention");
    var explicitOperator=Enum.Parse(convention,"RequireExplicitOperator");
    var import=Method(Codec("BoundedLatexImporter"),"Import",typeof(string),convention);
    Admit(Invoke(import,representations["latex"],explicitOperator));
    var mathRender=Method(Codec("ExactMathMlInterop"),"Render",nodeType);
    var mathImport=Method(Codec("ExactMathMlInterop"),"ImportAnnotated",typeof(string));
    var math=Invoke(mathRender,half);Admit(math);
    Record("contentMathMl",Text(math,"ContentMathMl"));
    Record("presentationMathMl",Text(math,"PresentationMathMl"));
    Record("annotatedMathMl",Text(math,"AnnotatedMathMl"));
    Admit(Invoke(mathImport,representations["annotatedMathMl"]));
    var officeRender=Method(Codec("ExactOfficeOmmlCodec"),"Render",nodeType);
    var officeImport=Method(Codec("ExactOfficeOmmlCodec"),"ImportCanonical",typeof(string),nodeType);
    var office=Invoke(officeRender,half);Admit(office);
    Record("omml",Text(office,"Omml"));
    Admit(Invoke(officeImport,representations["omml"],half));
    var placement=Codec("MarkdownMathPlacement");
    var markdown=Method(Codec("MarkdownUnicodeMathCodec"),"Render",nodeType,placement);
    foreach(var (key,mode) in new[]{("markdownInline","Inline"),("markdownBlock","Block")})
    {
        var result=Invoke(markdown,half,Enum.Parse(placement,mode));Admit(result);
        Need(Text(result,"UnicodeText")=="1\u20442","Independent fraction glyph.");
        Record(key,Text(result,"Markdown"));
    }
    var expectedRefusals=protocol["refusals"]!.AsObject();
    Need(expectedRefusals.Count==5,"Five refusal roster.");
    void CheckRefusal(object result,string status)
    {
        Need(Property(result,"IsAdmitted") is false && Property(result,"Status")?.ToString()==status &&
            Property(result,"Expression") is null && Property(result,"SemanticStructuralSha256") is null &&
            (result.GetType().GetProperty("RuleId") is not {} rule || rule.GetValue(result) is null),
            "Typed refusal without mathematical proof.");
    }
    void Refuse(string key,object result)
    {
        string status=S(expectedRefusals,key);
        CheckRefusal(result,status);
        observedRefusals.Add(key,status);
        Console.WriteLine("MATH-RS532-CODEC-REFUSAL|case="+key+"|status="+status+"|PASS");
    }
    Refuse("noncanonicalFraction",Invoke(parse,"2/4"));
    Refuse("ambiguousLatex",Invoke(import,"x(y)",explicitOperator));
    Refuse("presentationOnly",Invoke(mathImport,representations["presentationMathMl"]));
    var changedOmml=representations["omml"].Replace(">2</m:t>",">9</m:t>",StringComparison.Ordinal);
    Need(changedOmml!=representations["omml"],"OMML alteration anchor.");
    Refuse("alteredOmml",Invoke(officeImport,changedOmml,half));
    Refuse("invalidMarkdownPlacement",Invoke(markdown,half,Enum.ToObject(placement,42)));
    Reject(()=>CheckRepresentation("latex","\\frac{1}{3}"),"altered-latex");
    Reject(()=>CheckRepresentation("omml",changedOmml),"altered-xml");
    Reject(()=>CheckRefusal(Invoke(parse,"2/4"),"Admitted"),"altered-refusal-status");
}
finally{context.Unload();}
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(root,path))==digest,"Current/isolated input drift "+path);
foreach(var (name,digest) in binaries)Need(Hash(Built(name,name))==digest,"Producer drift "+name);
foreach(var name in assemblyNames.Take(3))Need(Hash(Built("dw.tools.math.codecs.tests",name))==binaries[name],"Consumer drift.");
Need(Hash(referencePath)==sourceHash && Hash(snapshotPath)==snapshotHash,"Reference drift.");
Need(representations.Count==8 && observedRefusals.Count==5,"Observation roster.");
var receipt=new
{
    schemaVersion=1,sourceCommit="9fbe1f334022ec5198c65a4b071e34647722f09c",sdk,tfm="net11.0",configuration="Release",inputHashes=inputs,
    sourceReferenceSha256=sourceHash,testSnapshotSha256=snapshotHash,protocolSha256=Hash(protocolPath),driverSha256=Hash("docs/engineering/ProbeM12CodecsBaseline.cs"),
    binaryHashes=binaries,trxSha256=Hash(trxPath),testRoster=roster,representations,refusals=observedRefusals,
    focusedTests=350,classes=16,canonicalRepresentations=8,typedRefusals=5,negativeControls=3,
    lockedRestore=true,auditEnabled=true,newMeasurements=false,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Receipt bound.");
var reportPath=Under(root,"baseline-report.json");
File.WriteAllBytes(reportPath,bytes);
Console.WriteLine("MATH-RS532-CODECS-BASELINE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|inputs=52|binaryIdentities=4|focusedPassed=350|classes=16|canonicalRepresentations=8|typedRefusals=5|negativeControls=3|audit=true|measurements=false|productionChanged=false|publication=false|PASS");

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
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("M12 codecs baseline: "+reason);}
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
