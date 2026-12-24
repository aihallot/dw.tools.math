using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dw.Tools.Math.SemanticRegistry;

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS614: " + message);
}
static string S(JsonNode node, string key) => node[key]?.GetValue<string>() ?? throw new InvalidDataException("Missing " + key);
static JsonNode[] Rows(JsonNode node, string key) => node[key]!.AsArray().Select(x => x!).ToArray();
static ImmutableArray<string> Strings(JsonNode node, string key) =>
    Rows(node,key).Select(x=>x.GetValue<string>()).ToImmutableArray();
static string Key(char c) => new(c,64);
static ImmutableArray<SemanticFact> CompleteFacts() =>
[
    new("model",FactState.Known,"synthetic exact integer",null),
    new("unit",FactState.NotApplicable,null,"synthetic non-quantity operation"),
    new("domain",FactState.Known,"bounded fixture domain",null),
    new("assumptions",FactState.Known,"explicit fixture inputs",null),
    new("precision",FactState.Known,"exact",null),
    new("effects",FactState.Known,"none",null),
    new("budget",FactState.Known,"one bounded synthetic input",null),
    new("cancellation",FactState.NotApplicable,null,"no token in fixture signature"),
    new("failure",FactState.Known,"explicit refusal",null)
];
static DescriptorRequest Nonselected(string member, Disposition? disposition, string? id = null) =>
    new(id,null,null,SelectionMode.None,disposition,null,member,[],[],[]);
static void NoPermission(RegistryResult result)
{
    Need(!result.SemanticUseAuthorized && !result.RuntimeAdmission &&
        result.Rows.All(x=>!x.IsExposed&&!x.IsRuntimeAuthorized&&!x.IsBrokerReady),"Metadata must grant no permission.");
}

if (args is ["--legacy"])
{
    LegacyFixtureChecks.Run(Directory.GetCurrentDirectory());
    return;
}

if (args is ["--provenance"])
{
    LegacyFixtureChecks.RunProvenance(Directory.GetCurrentDirectory());
    return;
}

Need(args is ["--verify"],"Expected --verify.");
var repo = Directory.GetCurrentDirectory();
var workspace = Path.Combine(repo,"build","artifacts","m13-rs614-registry-"+Guid.NewGuid().ToString("N"));
var root = Path.Combine(workspace,"root");
var outside = Path.Combine(workspace,"outside");
Directory.CreateDirectory(Path.Combine(root,"docs"));
Directory.CreateDirectory(outside);
File.WriteAllText(Path.Combine(root,"docs","evidence.json"),"{}");
File.WriteAllText(Path.Combine(root,"docs","evidence2.json"),"{}");
File.WriteAllText(Path.Combine(root,"docs","resource.md"),"fixture");
File.WriteAllText(Path.Combine(outside,"external.md"),"outside");

var first = new DeclarationShape(Key('a'),"fixture.math","Fixture.Provider","Compute",["System.Int32"],"System.Int32",null);
var overload = first with { CanonicalKey = Key('b'), ParameterTypes = ["System.Int32","System.Int32"] };
var historic = first with { CanonicalKey = Key('c'), Member = "Historic", LegacyFingerprint = Key('d') };
var known = ImmutableArray.Create(new DeclarationEvidence(first,null),new DeclarationEvidence(overload,null),
    new DeclarationEvidence(historic,"math.fixture.historic"));
var positive = new DescriptorRequest("math.fixture.compute","fixture","1.0.0",SelectionMode.ExactDeclaration,
    Disposition.ExplicitCandidate,first,first.MemberReference,CompleteFacts(),
    ["docs/evidence.json","docs/evidence2.json"],["docs/resource.md"]);
var historicRequest = positive with { CapabilityId = "math.fixture.historic", Disposition = Disposition.HistoricalOnly,
    Declaration = historic, MemberReference = historic.MemberReference };

var count = 0;
RegistryResult Check(string id, ImmutableArray<DescriptorRequest> requests, string? refusal = null,
    ImmutableArray<DeclarationEvidence>? declarations = null)
{
    var result = RegistryNormalizer.Normalize(root,declarations ?? known,requests);
    NoPermission(result);
    if(refusal is null) Need(result.Accepted&&result.Diagnostic is null,id+" unexpectedly refused: "+result.Diagnostic?.Code);
    else Need(!result.Accepted&&result.Rows.Length==0&&result.Diagnostic?.Code==refusal,id+" expected "+refusal+" observed "+result.Diagnostic?.Code);
    count++;
    Console.WriteLine("MATH-RS614-CORE-CASE|id="+id+"|result="+(refusal??"accepted")+"|PASS");
    return result;
}
var result = Check("positive-internal-candidate",[positive]);
Need(result.Rows.Length==1&&result.Rows[0].Status==RowStatus.CompleteInternalCandidate&&
    result.Rows[0].Declaration?.CanonicalKey==first.CanonicalKey&&result.Rows[0].IsCompleteInternalCandidate,"Positive exact candidate.");
result=Check("historical-only",[historicRequest]);
Need(result.Rows[0].Status==RowStatus.HistoricalOnly&&!result.Rows[0].IsCompleteInternalCandidate&&
    result.Rows[0].Declaration?.LegacyFingerprint==historic.LegacyFingerprint,"Historical retention.");
Check("ambiguous-overload",[positive with{Selection=SelectionMode.NameOnly,Declaration=null}],"ambiguous-overload");
Check("single-name-only",[historicRequest with{Selection=SelectionMode.NameOnly,Declaration=null}],"exact-declaration-required");
Check("wrong-overload-shape",[positive with{Declaration=first with{ParameterTypes=overload.ParameterTypes}}],"binding-shape-mismatch");
Check("wrong-member",[positive with{Declaration=first with{Member="Other"}}],"binding-identity-mismatch");
Check("unknown-key",[positive with{Declaration=first with{CanonicalKey=Key('e')}}],"selection-not-declared");
Check("wrong-historical-fingerprint",[historicRequest with{Declaration=historic with{LegacyFingerprint=Key('e')}}],"fingerprint-mismatch");
Check("unknown-historical-id",[historicRequest with{CapabilityId="math.fixture.unknown"}],"selection-not-declared");
Check("duplicate-id",[positive,historicRequest with{CapabilityId=positive.CapabilityId}],"duplicate-id");
Check("duplicate-declaration-selection",[positive,positive with{CapabilityId="math.fixture.another"}],"duplicate-declaration-selection");
Check("duplicate-declaration-evidence",[positive],"duplicate-declaration-evidence",[new(first,null),new(first,null)]);
Check("missing-fact",[positive with{Facts=positive.Facts.RemoveAt(0)}],"missing-required-fact");
Check("empty-numeric-model",[positive with{Facts=positive.Facts.SetItem(0,new("model",FactState.Known,"",null))}],"missing-required-fact");
Check("invalid-unresolved-value",[positive with{Facts=positive.Facts.SetItem(1,new("unit",FactState.Unresolved,"km/h","unknown"))}],"invalid-fact-state");
result=Check("unresolved-unit-domain",[positive with{Facts=positive.Facts
    .SetItem(1,new("unit",FactState.Unresolved,null,"not established"))
    .SetItem(2,new("domain",FactState.Unresolved,null,"not established"))}]);
Need(result.Rows[0].Status==RowStatus.UnresolvedCandidate&&!result.Rows[0].IsCompleteInternalCandidate,"Unresolved must block completeness.");
Check("permission-claim",[positive with{RequestsAuthorization=true}],"permission-escalation");
Check("broker-claim",[positive with{RequestsBrokerReady=true}],"permission-escalation");
Check("historical-reclassification",[historicRequest with{Disposition=Disposition.ExplicitCandidate}],"disposition-conflict");
Check("pending-id-conflict",[positive,Nonselected("Fixture.Pending",Disposition.Pending,positive.CapabilityId)],"disposition-conflict");
Check("excluded-member-conflict",[positive,Nonselected(first.MemberReference,Disposition.Excluded)],"disposition-conflict");
result=Check("documented-excluded-pending-unselected",[
    Nonselected("Fixture.Documented",Disposition.DocumentedOnly),Nonselected("Fixture.Excluded",Disposition.Excluded),
    Nonselected("Fixture.Pending",Disposition.Pending,"math.fixture.pending"),Nonselected("Fixture.Public",null)]);
Need(result.Rows.Length==4&&result.Rows.All(x=>x.Status==RowStatus.RetainedUnexposed)&&
    result.Rows.Single(x=>x.MemberReference=="Fixture.Documented").Reason=="documented-only"&&
    result.Rows.Single(x=>x.MemberReference=="Fixture.Excluded").Reason=="excluded"&&
    result.Rows.Single(x=>x.MemberReference=="Fixture.Pending").Reason=="pending"&&
    result.Rows.Single(x=>x.MemberReference=="Fixture.Public").Reason=="no-opt-in","Explicit nonselected dispositions.");
Check("missing-evidence",[positive with{Evidence=["docs/missing.json"]}],"unresolved-evidence-reference");
Check("missing-resource",[positive with{Resources=["docs/missing.md"]}],"unresolved-resource-reference");
Check("resource-traversal",[positive with{Resources=["../outside/external.md"]}],"resource-outside-repository");
Check("absolute-resource",[positive with{Resources=[Path.Combine(outside,"external.md")]}],"resource-outside-repository");
Check("duplicate-resource",[positive with{Resources=["docs/evidence.json"]}],"duplicate-reference");
Check("resource-directory",[positive with{Resources=["docs"]}],"unresolved-resource-reference");
var linkObserved=false;
try
{
    Directory.CreateSymbolicLink(Path.Combine(root,"link"),outside);
    linkObserved=true;
}
catch(Exception e) when(e is IOException or UnauthorizedAccessException or NotSupportedException)
{
    Console.WriteLine("MATH-RS614-LINK-FIXTURE|available=false|qualification=pending|reason="+e.GetType().Name);
}
if(linkObserved)
{
    Check("resource-link-escape",[positive with{Resources=["link/external.md"]}],"resource-link-refused");
    Console.WriteLine("MATH-RS614-LINK-FIXTURE|available=true|escape=refused|PASS");
}

var reordered = positive with { Facts=positive.Facts.Reverse().ToImmutableArray(), Evidence=positive.Evidence.Reverse().ToImmutableArray() };
var forward = Check("ordering-forward",[positive,historicRequest,Nonselected("Fixture.Helper",Disposition.DocumentedOnly)]);
var reverse = Check("ordering-reverse",[Nonselected("Fixture.Helper",Disposition.DocumentedOnly),historicRequest,reordered],null,known.Reverse().ToImmutableArray());
Need(JsonSerializer.SerializeToUtf8Bytes(forward.Rows).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reverse.Rows)),
    "Input permutation changed normalized result.");

var red=JsonNode.Parse(File.ReadAllText("docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json"))!.AsObject();
var sourceCandidates=JsonNode.Parse(File.ReadAllText("docs/discovery/agent-surface-candidates.json"))!.AsObject();
var historical=Rows(red,"historical");
Need(historical.Length==4,"Independent historical fixture roster.");
var historicalEvidence=historical.Select(h=>new DeclarationEvidence(new DeclarationShape(S(h,"canonicalKey"),
    S(h,"assembly"),S(h,"type"),S(h,"member"),Strings(h,"parameterTypes"),S(h,"resultType"),S(h,"legacyFingerprint")),S(h,"id")))
    .ToImmutableArray();
var historicalRequests=historical.Select(h=>
{
    var id=S(h,"id");var d=historicalEvidence.Single(x=>x.HistoricalCapabilityId==id).Shape;
    var candidate=Rows(sourceCandidates,"proposed_agent_callable_seed").Single(x=>S(x,"capabilityId")==id);
    var f=h["semanticFacts"]!;
    // This consumer deliberately supplies unresolved categories instead of inferring
    // a scientific fact from source labels or the legacy text. The core must retain
    // the historical row without upgrading it to a new normalized candidate.
    ImmutableArray<SemanticFact> facts=[
        new("model",FactState.Known,S(f,"model"),null),
        new("unit",FactState.Known,S(f,"unit"),null),
        new("domain",FactState.Known,S(f,"domain"),null),
        new("assumptions",FactState.Unresolved,null,"independent full normalization pending"),
        new("precision",FactState.Unresolved,null,"independent full normalization pending"),
        new("effects",FactState.Unresolved,null,"independent full normalization pending"),
        new("budget",FactState.Unresolved,null,"independent full normalization pending"),
        new("cancellation",FactState.Unresolved,null,"independent full normalization pending"),
        new("failure",FactState.Unresolved,null,"independent full normalization pending")
    ];
    return new DescriptorRequest(id,S(candidate,"family"),S(h,"contractVersion"),SelectionMode.ExactDeclaration,
        Disposition.HistoricalOnly,d,d.MemberReference,facts,Strings(h,"evidence"),[S(h,"example")]);
}).ToImmutableArray();
var retained = RegistryNormalizer.Normalize(repo,historicalEvidence,historicalRequests);
NoPermission(retained);
Need(retained.Accepted&&retained.Rows.Length==4&&retained.Rows.All(x=>x.Status==RowStatus.HistoricalOnly&&!x.IsCompleteInternalCandidate)&&
    historical.All(h=>retained.Rows.Count(r=>r.CapabilityId==S(h,"id")&&r.Declaration is { } declaration&&declaration.CanonicalKey==S(h,"canonicalKey")&&
        declaration.LegacyFingerprint==S(h,"legacyFingerprint"))==1),"Exact historical identities.");
Console.WriteLine("MATH-RS614-HISTORICAL|rows=4|normalizedAdmission=false|PASS");
Need(count==(linkObserved?31:30),"Exact core case count.");
Console.WriteLine("MATH-RS614-GREEN-CORE|cases="+count+"|historical=4|internalCandidate=1|ordering=deterministic|linkObserved="+
    (linkObserved?"true":"false")+"|legacyAdapterQualified=false|runtimeAdmission=false|publication=false|PASS");
