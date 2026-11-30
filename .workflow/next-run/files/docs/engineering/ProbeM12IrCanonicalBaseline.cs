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
const string protocolPath="docs/engineering/m12-ir-canonical-protocol-rs530.json";
const string quantities="src/projects/dw.quantities/";
const string ir="src/projects/dw.tools.math.ir/";
const string tests="tests/projects/dw.tools.math.ir.tests/";
const string sourceRoot="build/artifacts/m12-integrated-kernels-verification-b4075c45489d";
const string snapshotRoot="build/artifacts/m12-rs440-f592afe88f61";
const string sourceHash="fe31b941567b78b8ba1214d845ba82e71a55dcb3be7315e6be5e0d6752e1c3f5";
const string snapshotHash="6b12fb91c37494d9185ed2074e85ad0b6cf5ab19343de4870b277284d202f40e";
var protocol=Read(protocolPath);
Need(S(protocol,"sourceCommit")=="db2085b26fcca8f466c9160f89c439c928e18449" && S(protocol,"sdk")=="11.0.100" &&
    S(protocol,"tfm")=="net11.0" && S(protocol,"configuration")=="Release" &&
    protocol["inputCount"]!.GetValue<int>()==32 && protocol["focusedTests"]!.GetValue<int>()==26,
    "Bounded protocol.");
var referencePath=Under(sourceRoot,"verification-report.json");
var snapshotPath=Under(snapshotRoot,"source-snapshot.json");
Need(Hash(referencePath)==sourceHash && Hash(snapshotPath)==snapshotHash,"Pinned graph authorities.");
var reference=Read(referencePath);
Need(B(reference,"lockedRestore") && B(reference,"auditEnabled") && !B(reference,"publication") &&
    S(reference,"sdk")=="11.0.100" && S(reference,"tfm")=="net11.0","Verified combined graph scope.");
var current=reference["currentInputHashes"]!.AsObject();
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
var testInputs=snapshot.Where(x=>x.Key.StartsWith(tests,StringComparison.Ordinal)).ToArray();
Need(testInputs.Length==9,"Historical IR test roster.");
foreach(var (path,node) in testInputs)
{
    var digest=node!.GetValue<string>();
    Need(Hash(path)==digest && Hash(Under(snapshotRoot,path))==digest,"Historical test input "+path);
    inputs.Add(path,digest);
}
Need(inputs.Count==32,"Complete isolated graph count.");
foreach(var prefix in new[]{quantities,ir,tests})
{
    var paths=Directory.EnumerateFiles(prefix,"*",SearchOption.AllDirectories)
        .Where(x=>x.EndsWith(".cs",StringComparison.Ordinal)||x.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(x)=="packages.lock.json")
        .Select(x=>x.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
    Need(paths.SetEquals(inputs.Keys.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))),"Complete input roster "+prefix);
}
var root=Path.GetFullPath(Path.Combine("build","artifacts","m12-ir-canonical-red-"+Guid.NewGuid().ToString("N")[..12]));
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
var project=Under(root,tests+"dw.tools.math.ir.tests.csproj");
_=Run(root,180000,"restore",project,"--locked-mode","--configfile",Under(root,"NuGet.config"),
    "--packages",Under(root,"packages"),"--no-http-cache","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
_=Run(root,180000,"build",project,"-c","Release","--no-restore","-warnaserror");
string[] classes=["M2W01C03Tests","M2W01C03BoundaryTests","M2W01C03BoundaryRedTests","M2W01C03RedTests"];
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
var expectedTests=new Dictionary<string,string[]>(StringComparer.Ordinal)
{
    ["M2W01C03Tests"]=["HugeCanonicalRationalRoundTripsWithoutDoubleOrDecimalLoss","ApproximateIeeeBitsPreserveNegativeZeroExactly","QuantitiesRoundTripCanonicalUnitEightDimensionsAndTemperature","InformationDimensionUsesEighthExponentAfterRoundTrip","BoundAndFreeSameLabelKeepDifferentStableIdentities","RationalExclusionAndExpressionRemainStructurallyIdentical","RectangularMatrixPreservesExactCellOrderAndValues","RepeatedCanonicalEncodingIsByteIdenticalUnderSamePolicy","UnsupportedVersionAndNonCanonicalRationalsAreNotAccepted","UnknownBindingIdentityDoesNotSilentlyChangeScope"],
    ["M2W01C03BoundaryTests"]=["UnrecognizedNodePropertyMustFailInsteadOfBeingIgnored","DuplicateKeysMustFailBothInEnvelopeAndNode","DuplicateOrUnknownAssumptionKeysMustFail","UnreferencedAssumptionSymbolMustBeRejected","ReferencedSymbolAssumptionsSurviveTheirIdentityAndDomain","SemanticStructuralHashExcludesPresentationOnlyLabels","SymbolDomainAndExactValuesAffectStructuralHash","HashesAreStableAcrossQualifiedCanonicalRoundTrip","OversizedExactNumeralAndJsonPayloadMustFailEarly","UnknownKindVersionAndNonfiniteBitsMustFail","MalformedJsonAndInvalidBoundSymbolAreNotAccepted"],
    ["M2W01C03BoundaryRedTests"]=["UnknownNodeFieldMustBeRefusedBeforeMaterialization","UnreferencedRestrictedSymbolMustNotBeAdmitted","DistinctVersionedHashContractsMustExist"],
    ["M2W01C03RedTests"]=["CanonicalExactIrJsonPublicCodecMustExist","PublicEncodeAndDecodeContractsMustBeInstalled"]
};
Need((int?)counters.Attribute("total")==26 && (int?)counters.Attribute("executed")==26 &&
    (int?)counters.Attribute("passed")==26 && (int?)counters.Attribute("failed")==0 &&
    outcomes.Length==26 && outcomes.All(x=>(string?)x.Attribute("outcome")=="Passed") &&
    roster.SequenceEqual(expectedTests.SelectMany(x=>x.Value.Select(y=>x.Key+"."+y)).Order(StringComparer.Ordinal),StringComparer.Ordinal),
    "Exact focused IR test roster.");
string Built(string assembly,string file)=>Under(root,"build/artifacts/bin/"+assembly+"/Release/net11.0/"+file+".dll");
string[] assemblyNames=["dw.quantities","dw.tools.math.ir","dw.tools.math.ir.tests"];
var binaries=assemblyNames.ToDictionary(x=>x,x=>Hash(Built(x,x)),StringComparer.Ordinal);
foreach(var name in assemblyNames.Take(2))
    Need(Hash(Built("dw.tools.math.ir.tests",name))==binaries[name],"Test consumer identity "+name);
const string priorPath="docs/engineering/m12-ir-replay-evidence-rs460.json";
var prior=Read(priorPath);
Need(S(prior,"sourceResultCommit")=="e0e061327652b5ac457bdcbf9a8f0a414b23fbc0" &&
    S(prior,"reportPath")==".aura/workflow/reports/RS460/attempt-001.json" &&
    S(prior,"validationId")=="math-rs460-ir-replay-compatibility-focused" &&
    prior["irFixtures"]!.GetValue<int>()==5 && prior["irDigests"]!.GetValue<int>()==10,"Historical IR oracle receipt.");
var priorReport=Read(S(prior,"reportPath"));
var priorValidation=priorReport["validations"]!.AsArray().Select(x=>x!).Single(x=>S(x,"Id")==S(prior,"validationId"));
var priorMarkers=S(priorValidation,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
    .Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-RS460-IR-GOLDEN|",StringComparison.Ordinal)).ToArray();
Need(S(priorReport,"outcome")=="succeeded" && priorValidation["ExitCode"]!.GetValue<int>()==0 &&
    priorMarkers.Length==5 && priorMarkers.Distinct(StringComparer.Ordinal).Count()==5,"Historical golden parity.");
var ledgerGoldens=prior["markers"]!.AsArray().Select(x=>x!.GetValue<string>())
    .Where(x=>x.StartsWith("MATH-RS460-IR-GOLDEN|",StringComparison.Ordinal)).ToArray();
Need(ledgerGoldens.SequenceEqual(priorMarkers,StringComparer.Ordinal),"Historical receipt projection.");

var context=new AssemblyLoadContext("rs530-current-ir",isCollectible:true);
var actualGoldens=new List<object>();
var actualRefusals=new List<object>();
string Digest(string text)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
void Reject(Action action,string label)
{
    try{action();}catch(InvalidDataException){Console.WriteLine("MATH-RS530-NEGATIVE|"+label+"|PASS");return;}
    throw new InvalidDataException("Negative control accepted: "+label);
}
try
{
    var q=context.LoadFromAssemblyPath(Built("dw.quantities","dw.quantities"));
    var product=context.LoadFromAssemblyPath(Built("dw.tools.math.ir","dw.tools.math.ir"));
    Need(AssemblyLoadContext.GetLoadContext(q)==context && AssemblyLoadContext.GetLoadContext(product)==context &&
        Hash(q.Location)==binaries["dw.quantities"] && Hash(product.Location)==binaries["dw.tools.math.ir"],"Loaded isolated identities.");
    Type Ir(string name)=>product.GetType("Dw.Tools.Math.Ir."+name,throwOnError:true)!;
    static MethodInfo Method(Type type,string name,params Type[] args)=>type.GetMethod(name,args)??throw new InvalidDataException("Missing "+name);
    static object Invoke(MethodInfo method,params object?[] args)=>method.Invoke(null,args)??throw new InvalidDataException("Null "+method.Name);
    var nodeType=Ir("IrNode");
    var decode=Method(Ir("IrCanonicalJsonCodec"),"Decode",typeof(string));
    var encode=Method(Ir("IrCanonicalJsonCodec"),"Encode",nodeType);
    var semantic=Method(Ir("IrCanonicalHashes"),"SemanticStructuralSha256",nodeType);
    var presentation=Method(Ir("IrCanonicalHashes"),"PresentationSha256",nodeType);
    var fromDouble=Method(Ir("IrFiniteBinary64Scalar"),"FromDouble",typeof(double));
    var goldens=protocol["goldens"]!.AsArray().Select(x=>x!).ToArray();
    Need(goldens.Length==13 && goldens.Count(x=>B(x,"historical"))==5 &&
        goldens.Select(x=>S(x,"name")).Distinct(StringComparer.Ordinal).Count()==13,"Golden roster.");
    void CheckGolden(string expectedJson,string expectedSemantic,string expectedPresentation,object node,string label)
    {
        Need((string)Invoke(encode,node)==expectedJson && (string)Invoke(semantic,node)==expectedSemantic &&
            (string)Invoke(presentation,node)==expectedPresentation,"Canonical bytes and domain hashes "+label);
    }
    foreach(var item in goldens)
    {
        string name=S(item,"name"),json=S(item,"json");
        string semanticJson=B(item,"historical")?json.Replace(",\"label\":\"x\"","",StringComparison.Ordinal):json;
        string expectedSemantic=Digest("math-ir/1-sha256\nsemantic-structural\n"+semanticJson);
        string expectedPresentation=Digest("math-ir/1-sha256\npresentation\n"+json);
        if(B(item,"historical"))
        {
            Need(S(item,"semanticSha256")==expectedSemantic && S(item,"presentationSha256")==expectedPresentation &&
                priorMarkers.Count(x=>x=="MATH-RS460-IR-GOLDEN|case="+name+"|semantic="+expectedSemantic+"|presentation="+expectedPresentation+"|PASS")==1,
                "Historical independent literal hashes "+name);
        }
        var node=Invoke(decode,json);
        CheckGolden(json,expectedSemantic,expectedPresentation,node,name);
        using var literal=JsonDocument.Parse(json);
        var literalNode=literal.RootElement.GetProperty("root");
        if(literalNode.GetProperty("kind").GetString()=="binary64")
        {
            ulong bits=ulong.Parse(literalNode.GetProperty("bits").GetString()!,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture);
            var direct=Invoke(fromDouble,BitConverter.Int64BitsToDouble(unchecked((long)bits)));
            CheckGolden(json,expectedSemantic,expectedPresentation,direct,name+"/direct");
        }
        else if(literalNode.GetProperty("kind").GetString()=="exact")
        {
            var rationalType=q.GetType("dw.quantities.ExactRational",throwOnError:true)!;
            var rational=Activator.CreateInstance(rationalType,new object[]{
                BigInteger.Parse(literalNode.GetProperty("numerator").GetString()!,CultureInfo.InvariantCulture),
                BigInteger.Parse(literalNode.GetProperty("denominator").GetString()!,CultureInfo.InvariantCulture)})!;
            var direct=Activator.CreateInstance(Ir("IrExactScalar"),new[]{rational})!;
            CheckGolden(json,expectedSemantic,expectedPresentation,direct,name+"/direct");
        }
        actualGoldens.Add(new{name,json,semanticSha256=expectedSemantic,presentationSha256=expectedPresentation,historical=B(item,"historical")});
        Console.WriteLine("MATH-RS530-IR-GOLDEN|case="+name+"|semantic="+expectedSemantic+"|presentation="+expectedPresentation+"|PASS");
    }
    var refusalCases=protocol["refusals"]!.AsArray().Select(x=>x!).ToArray();
    Need(refusalCases.Length==13 && refusalCases.Select(x=>S(x,"name")).Distinct(StringComparer.Ordinal).Count()==13,"Refusal roster.");
    void CheckRefusal(string json,string expected,string? parameter,string label)
    {
        try{_=Invoke(decode,json);}
        catch(TargetInvocationException ex)
        {
            var error=ex.InnerException;
            bool type=expected=="JsonException"?error is JsonException:error?.GetType().Name==expected;
            Need(type && (parameter is null || error is ArgumentException ae && ae.ParamName==parameter),"Typed refusal "+label);
            return;
        }
        throw new InvalidDataException("Expected refusal "+label);
    }
    string Input(JsonNode item)=>S(item,"name") switch
    {
        "oversized-numeral"=>"{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\""+new string('9',1025)+"\",\"denominator\":\"1\"}}",
        "oversized-json"=>new string('x',262145),
        _=>S(item,"json")
    };
    foreach(var item in refusalCases)
    {
        string name=S(item,"name"),exception=S(item,"exception");
        string? parameter=item["parameter"]?.GetValue<string>();
        var json=Input(item);
        CheckRefusal(json,exception,parameter,name);
        actualRefusals.Add(new{name,exception,parameter,inputSha256=Digest(json)});
        Console.WriteLine("MATH-RS530-IR-REFUSAL|case="+name+"|type="+exception+"|parameter="+(parameter??"none")+"|PASS");
    }
    var first=S(goldens[0],"json");
    var firstNode=Invoke(decode,first);
    Reject(()=>CheckGolden(first+" ",S(goldens[0],"semanticSha256"),S(goldens[0],"presentationSha256"),firstNode,"altered bytes"),"altered-canonical-bytes");
    Reject(()=>CheckGolden(first,new string('0',64),S(goldens[0],"presentationSha256"),firstNode,"altered digest"),"altered-semantic-hash");
    Reject(()=>CheckRefusal(Input(refusalCases[0]),"NotSupportedException",null,"altered refusal"),"altered-refusal-type");
}
finally{context.Unload();}
foreach(var (path,digest) in inputs)
    Need(Hash(path)==digest && Hash(Under(root,path))==digest,"Current/isolated input drift "+path);
foreach(var (name,digest) in binaries)Need(Hash(Built(name,name))==digest,"Producer drift "+name);
foreach(var name in assemblyNames.Take(2))Need(Hash(Built("dw.tools.math.ir.tests",name))==binaries[name],"Consumer drift.");
Need(Hash(referencePath)==sourceHash && Hash(snapshotPath)==snapshotHash,"Reference drift.");
var receipt=new
{
    schemaVersion=1,sourceCommit="db2085b26fcca8f466c9160f89c439c928e18449",sdk,tfm="net11.0",configuration="Release",inputHashes=inputs,
    sourceReferenceSha256=sourceHash,testSnapshotSha256=snapshotHash,protocolSha256=Hash(protocolPath),
    driverSha256=Hash("docs/engineering/ProbeM12IrCanonicalBaseline.cs"),historicalLedgerSha256=Hash(priorPath),
    binaryHashes=binaries,trxSha256=Hash(trxPath),testRoster=roster,goldens=actualGoldens,refusals=actualRefusals,
    focusedTests=26,historicalFixtures=5,canonicalCases=13,typedRefusals=13,negativeControls=3,
    lockedRestore=true,auditEnabled=true,newMeasurements=false,productionChanged=false,publication=false
};
var bytes=JsonSerializer.SerializeToUtf8Bytes(receipt,new JsonSerializerOptions{WriteIndented=true});
Need(bytes.Length<=1048576,"Receipt bound.");
var reportPath=Under(root,"baseline-report.json");
File.WriteAllBytes(reportPath,bytes);
Console.WriteLine("MATH-RS530-IR-CANONICAL-BASELINE|workspace="+Path.GetRelativePath(".",root).Replace('\\','/')+
    "|reportSha256="+Hash(reportPath)+"|reportBytes="+bytes.Length+"|inputs=32|binaryIdentities=3|focusedPassed=26|historicalFixtures=5|canonicalCases=13|typedRefusals=13|negativeControls=3|audit=true|measurements=false|productionChanged=false|publication=false|PASS");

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
static void Need(bool condition,string reason){if(!condition)throw new InvalidDataException("M12 IR baseline: "+reason);}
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
