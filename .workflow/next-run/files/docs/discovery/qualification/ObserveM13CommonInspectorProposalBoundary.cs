#:property PublishAot=false
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

const string numericPath="build/artifacts/m13-rs626-source-backed-registry-c3b221e6220e4ce9ad00728440454add/normalization-trials.json";
const string numericSha="28cbe534d8d9b51991f8b2a23f5378bd32ea0d17f34248e54a0511a79b939c97";
const string statisticsPath="build/artifacts/m13-rs629-descriptive-proposals-4a9b632b9e9448e2bccd63f083559020/descriptor-proposals.json";
const string statisticsSha="7c8db3df8bf5bc506122b07c82a8f7ed37d2924d9fb662c37708964e25773a7c";
const string projectionPath="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
const string projectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
const string inspectorBlob="0f23486de85fa53c91e8dcdef5e103993524a27d";
static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS631: "+detail);
}
static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
static JsonElement[] Rows(JsonElement item,string name)=>item.GetProperty(name).EnumerateArray().ToArray();
static string Sha(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
static byte[] Read(string path,int limit,string? digest=null)
{
    var info=new FileInfo(path);
    Need(info.Exists&&info.Length>0&&info.Length<=limit,"bounded input "+path);
    var bytes=File.ReadAllBytes(path);
    if(digest is not null)Need(Sha(bytes)==digest,"digest "+path);
    return bytes;
}
static string[] Receipt(string run,string validationId)
{
    using var document=JsonDocument.Parse(Read(".aura/workflow/reports/"+run+"/attempt-001.json",1048576));
    var report=document.RootElement;
    Need(S(report,"runId")==run&&S(report,"outcome")=="succeeded"&&I(report,"attempt")==1&&
        S(report.GetProperty("executor"),"toolVersion")=="0.1.82"&&
        B(report.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&Rows(report,"boundaryViolations").Length==0,"receipt "+run);
    var validation=Rows(report,"validations").Single(x=>S(x,"Id")==validationId);
    Need(I(validation,"ExitCode")==0,"validation "+run);
    return S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
}
static void Marker(string[] lines,string exact)
{
    Need(lines.Count(x=>x==exact)==1,"exact retained marker "+exact);
}
Need(args is ["--observe"],"Expected --observe.");
Marker(Receipt("RS630","math-rs630-combined-proposals"),
    "MATH-RS630-COMBINED|proposals=6|families=2|historicalReservations=4|effectivePendingObservations=12|historicalObservations=8|unresolvedTrials=6|knownFacts=42|unresolvedUnits=6|controls=7|deterministic=true|sha256=41b80e3a3e58ffb552dda17870aefc89c383c0c0a208a2273cc7e275a7ec5a10|noNewSelection=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
Marker(Receipt("RS626","math-rs626-source-backed-registry"),
    "MATH-RS626-NORMALIZATION|realOperations=3|realDeclarations=4|effectivePending=3|isolatedUnresolvedTrials=3|knownFacts=21|unresolvedUnits=3|noToken=3|sourceMarkers=24|negativeControls=11|deterministic=true|sha256="+numericSha+"|artifact="+numericPath+
    "|noNewSelection=true|fullRegistry=false|attributeExtractionQualified=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
Marker(Receipt("RS629","math-rs629-descriptive-proposals"),
    "MATH-RS629-PROPOSALS|proposals=3|bindings=6|unresolvedTrials=3|knownFacts=21|unresolvedUnits=3|optionalReject=true|controls=6|deterministic=true|sha256="+statisticsSha+"|artifact="+statisticsPath+
    "|effectivePending=true|noNewSelection=true|typedRuntimeBindingQualified=false|attributeExtractionQualified=false|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
Marker(Receipt("RS605","math-rs605-current-bounded-inventory-projection"),
    "MATH-RS605-CURRENT-PROJECTION|sourceCommit=6a7b3251e3b22eee00008ff6f633daab5cca6c31|assemblies=13|observations=26|sha256="+projectionSha+"|isComplete=false|semanticUseAuthorized=false|runtimeAdmission=false|PASS");
Marker(Receipt("RS620","math-rs620-exact-common-discovery-package"),
    "MATH-RS620-SYNTHETIC|controls=12|annotated=2|providerInvocations=0|agentCallable=false|brokerReady=false|runtimeAdmission=false|metadataOnlyExtractionQualified=false|PASS");

// Reuse the retained owner source, not a local replacement for the neutral inspector.
using var authority=JsonDocument.Parse(Read("docs/discovery/qualification/m13-discovery-authority-observation-rs586.json",2097152));
var inspector=Rows(authority.RootElement.GetProperty("upstream").GetProperty("neutral"),"sources").Single(x=>
    S(x,"path")=="dw.discovery/src/dw.discovery/DiscoveryCandidateInspector.cs");
var inspectorBytes=Convert.FromBase64String(S(inspector,"contentBase64"));
var prefix=Encoding.ASCII.GetBytes("blob "+inspectorBytes.Length.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\0");
Need(S(inspector,"gitBlobSha")==inspectorBlob&&Convert.ToHexStringLower(SHA1.HashData(prefix.Concat(inspectorBytes).ToArray()))==inspectorBlob,
    "exact retained inspector source");
var source=Encoding.UTF8.GetString(inspectorBytes).Replace("\r\n","\n",StringComparison.Ordinal);
const string supportedSource="private static bool Supported(Type type) =>\n        type == typeof(void) || type == typeof(bool) ||\n        type == typeof(int) || type == typeof(long) ||\n        type == typeof(float) || type == typeof(double) ||\n        type == typeof(decimal) || type == typeof(string) ||\n        type == typeof(int[]) || type == typeof(double[]);";
Need(source.Contains(supportedSource,StringComparison.Ordinal)&&
    source.Contains("!method.IsPublic || !method.IsStatic || method.IsSpecialName ||",StringComparison.Ordinal)&&
    source.Contains("x.IsOptional || x.HasDefaultValue || !Supported(x.ParameterType)",StringComparison.Ordinal)&&
    source.Contains("!Supported(method.ReturnType)",StringComparison.Ordinal)&&source.Contains("if (matches.Length != 1)",StringComparison.Ordinal),
    "owner policy source evidence");
// A finite comparison oracle for these six retained source-authored shapes only.
var supported=new HashSet<string>(["System.Void","System.Boolean","System.Int32","System.Int64","System.Single","System.Double",
    "System.Decimal","System.String","System.Int32[]","System.Double[]"],StringComparer.Ordinal);
using var numeric=JsonDocument.Parse(Read(numericPath,131072,numericSha));
using var statistics=JsonDocument.Parse(Read(statisticsPath,131072,statisticsSha));
foreach(var artifact in new[]{numeric.RootElement,statistics.RootElement})
    Need(B(artifact,"noNewSelection")&&new[]{"fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(artifact,x)),
        "unchanged trial boundary");
var trials=Rows(numeric.RootElement,"isolatedTestTrials").Concat(Rows(statistics.RootElement,"isolatedTestTrials")).ToArray();
Need(trials.Length==6&&trials.Select(x=>S(x,"CapabilityId")).Distinct(StringComparer.Ordinal).Count()==6,"six retained trial IDs");
using var projection=JsonDocument.Parse(Read(projectionPath,28023409,projectionSha));
var inventory=projection.RootElement;
Need(!B(inventory,"isComplete")&&!B(inventory,"semanticUseAuthorized")&&!B(inventory,"runtimeAdmission"),"bounded projection");
var entries=Rows(inventory,"entries");
var reviewed=new List<ProposalLimit>();
foreach(var trial in trials.OrderBy(x=>S(x,"CapabilityId"),StringComparer.Ordinal))
{
    var declaration=trial.GetProperty("Declaration");
    string id=S(trial,"CapabilityId"),assembly=S(declaration,"Assembly"),key=S(declaration,"CanonicalKey");
    string member=S(declaration,"Member"),owner=S(declaration,"DeclaringType");
    var parameterTypes=Rows(declaration,"ParameterTypes").Select(x=>x.GetString()??throw new InvalidDataException("Missing type")).ToArray();
    string resultType=S(declaration,"ResultType");
    var unsupportedParameters=parameterTypes.Where(t=>!supported.Contains(t)).ToArray();
    bool unsupportedResult=!supported.Contains(resultType);
    ProposalLimit? first=null;
    foreach(var policy in new[]{"PublicOnly","PublicAndProtected"})
    {
        var entry=entries.Single(x=>S(x,"assemblyName")==assembly&&S(x,"policy")==policy).GetProperty("inventory");
        var methods=Rows(entry,"Methods");
        var method=methods.Single(x=>S(x,"CanonicalKey")==key);
        int token=I(method,"MetadataToken"),ownerToken=I(method,"OwnerToken"),flags=I(method,"RawAttributes");
        var type=Rows(entry,"Types").Single(x=>I(x,"MetadataToken")==ownerToken);
        Need(S(type,"Namespace")+"."+S(type,"Name")==owner&&S(method,"Name")==member&&
            (flags&7)==6&&I(method,"GenericArity")==0&&
            Rows(entry,"Rows").Count(x=>S(x,"Table")=="MethodDef"&&I(x,"MetadataToken")==token&&I(x,"Disposition")==0)==1,
            "exact included physical declaration "+id);
        var slots=Rows(entry,"ParameterSlots").Where(x=>I(x,"OwnerToken")==token&&I(x,"Sequence")>0).ToArray();
        Need(slots.Length==parameterTypes.Length&&slots.Select(x=>I(x,"Sequence")).Order().SequenceEqual(Enumerable.Range(1,parameterTypes.Length)),
            "parameter slots "+id);
        bool instance=(flags&(int)MethodAttributes.Static)==0;
        int optional=slots.Count(x=>B(x,"HasOptionalFlag"));
        int selectedNameCount=methods.Count(x=>I(x,"OwnerToken")==ownerToken&&S(x,"Name")==member);
        var observation=new ProposalLimit(id,key,instance,optional,unsupportedParameters.Length,unsupportedResult,selectedNameCount>1);
        if(first is null)first=observation;
        else Need(first==observation,"cross-policy limits "+id);
    }
    reviewed.Add(first??throw new InvalidDataException("Missing visibility observation"));
}
var expected=new (string Id,bool Instance,int Optional,int UnsupportedParameters,bool UnsupportedResult,bool ObservedNameAmbiguity)[]
{
    ("math.numerics.matrix.multiply",true,0,1,true,true),
    ("math.numerics.matrix.solve",false,1,2,true,false),
    ("math.numerics.vector.dot",true,0,1,false,false),
    ("math.statistics.descriptive.exact-rational",false,0,1,true,false),
    ("math.statistics.descriptive.finite64",false,0,1,true,false),
    ("math.statistics.descriptive.frequency-weighted64",false,1,2,true,false)
};
// A name count of one in the bounded public inventory does not establish
// uniqueness in the loaded inspector's public + nonpublic declared roster.
Need(reviewed.Count==expected.Length,"reviewed roster");
foreach(var expectation in expected)
{
    var actual=reviewed.Single(x=>x.Id==expectation.Id);
    Need(actual.Instance==expectation.Instance&&actual.OptionalSlots==expectation.Optional&&
        actual.UnsupportedParameterSlots==expectation.UnsupportedParameters&&actual.UnsupportedResult==expectation.UnsupportedResult&&
        (!expectation.ObservedNameAmbiguity||actual.ObservedNameAmbiguity),"expected shape limit "+actual.Id);
    Console.WriteLine("MATH-RS631-LIMIT|"+JsonSerializer.Serialize(actual));
}
Need(reviewed.All(x=>x.UnsupportedParameterSlots>0)&&reviewed.Sum(x=>x.UnsupportedParameterSlots)==8&&
    reviewed.Count(x=>x.UnsupportedResult)==5&&reviewed.Count(x=>x.Instance)==2&&reviewed.Count(x=>x.OptionalSlots>0)==2,
    "all six incompatible with bounded loaded-type signature policy");
Need(Sha(Read(numericPath,131072))==numericSha&&Sha(Read(statisticsPath,131072))==statisticsSha&&
    Sha(Read(projectionPath,28023409))==projectionSha,"retained artifacts unchanged");
Console.WriteLine("MATH-RS631-INSPECTOR-BOUNDARY|proposals=6|policyObservations=12|instance=2|optional=2|unsupportedParameterProposals=6|unsupportedParameterSlots=8|unsupportedResults=5|compatible=0|sourceComparisonOnly=true|loadedInspectorInvoked=false|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");

internal sealed record ProposalLimit(string Id,string Key,bool Instance,int OptionalSlots,int UnsupportedParameterSlots,bool UnsupportedResult,bool ObservedNameAmbiguity);
