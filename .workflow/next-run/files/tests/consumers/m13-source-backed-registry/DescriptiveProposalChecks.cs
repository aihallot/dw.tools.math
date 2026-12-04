using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Reflection;
using Dw.Tools.Math.SemanticRegistry;

internal static class DescriptiveProposalChecks
{
    private const string Proposal="docs/discovery/qualification/m13-descriptive-statistics-proposals-rs629.json";
    private const string Coverage="build/artifacts/m13-rs628-declaration-coverage-c8ef2fa24775466cb6ab99ea44683d9f/declaration-coverage.json";
    private const string CoverageSha="b21393192da8afddc99d6fa47706253fbf21078078c4422608acc2775ad7de13";
    private const string Frontier="build/artifacts/m13-rs627-structural-dispositions-e24f3aa56a244942b6529608e7320aba/declaration-classification.json";
    private const string FrontierSha="efbea4eae075dfedd250a5ec5b2b86d2b2624b33e060a20c668b217aece40d81";
    private const string Projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
    private const string ProjectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
    private const string Snapshot="build/artifacts/m13-rs604-da06fffc9636/source-snapshot.json";
    private const string SnapshotSha="feee4600024b6340f8eef973ebc8d8265c596e75d720007226980e002408405c";
    private const string Receipt=".aura/workflow/reports/RS628/attempt-001.json";
    private const string Assembly="dw.tools.math.statistics";
    private const string SourcePin="6a7b3251e3b22eee00008ff6f633daab5cca6c31";
    private const string Public="PublicOnly",Wide="PublicAndProtected";
    private static void Need(bool condition,string detail)
    {
        if(!condition)throw new InvalidDataException("MATH-RS629: "+detail);
    }
    private static string S(JsonElement node,string key)=>node.GetProperty(key).GetString()??throw new InvalidDataException("Missing "+key);
    private static int I(JsonElement node,string key)=>node.GetProperty(key).GetInt32();
    private static bool B(JsonElement node,string key)=>node.GetProperty(key).GetBoolean();
    private static string Sha(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
    private static byte[] Read(string inputPath,int budget,string? digest=null)
    {
        var info=new FileInfo(inputPath);
        Need(info.Exists&&info.Length>0&&info.Length<=budget,"bounded input "+inputPath);
        var bytes=File.ReadAllBytes(inputPath);
        if(digest is not null)Need(Sha(bytes)==digest,"digest "+inputPath);
        return bytes;
    }
    private static JsonElement[] Rows(JsonElement node,string key)=>node.GetProperty(key).EnumerateArray().ToArray();
    private static ImmutableArray<string> Strings(JsonElement node,string key)=>Rows(node,key).Select(x=>x.GetString()!).ToImmutableArray();
    private static string NormalizeWhitespace(string value)=>string.Join(" ",value.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
    private static void NoPermission(RegistryResult result)=>Need(!result.SemanticUseAuthorized&&!result.RuntimeAdmission&&
        result.Rows.All(x=>!x.IsExposed&&!x.IsRuntimeAuthorized&&!x.IsBrokerReady),"non-admission");

    internal static void Run()
    {
        using var reportDoc=JsonDocument.Parse(Read(Receipt,1048576));
        var report=reportDoc.RootElement;
        Need(S(report,"runId")=="RS628"&&S(report,"outcome")=="succeeded"&&I(report,"attempt")==1&&
            S(report.GetProperty("executor"),"toolVersion")=="0.1.82"&&B(report.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&
            Rows(report,"boundaryViolations").Length==0,"receipt");
        var validation=Rows(report,"validations").Single(x=>S(x,"Id")=="math-rs628-bounded-declaration-coverage");
        Need(I(validation,"ExitCode")==0&&S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Count(x=>
            x=="MATH-RS628-COVERAGE|included=8771|methods=5103|types=604|fields=1554|properties=1510|events=0|methodPending=3346|nonMethodDocumented=2594|nonMethodPending=1074|reviewGroups=866|protected=8|controls=7|sha256="+CoverageSha+"|artifact="+Coverage+
            "|methodFrontierUnchanged=true|requiresOptInConflictReview=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"exact previous marker");
        using var coverageDoc=JsonDocument.Parse(Read(Coverage,16777216,CoverageSha));
        var coverage=coverageDoc.RootElement;
        Need(S(coverage,"methodFrontierSha256")==FrontierSha&&S(coverage,"projectionSha256")==ProjectionSha&&
            I(coverage,"includedDeclarationObservations")==8771&&I(coverage,"methodPending")==3346&&
            B(coverage,"requiresOptInConflictReview")&&!B(coverage,"semanticUseAuthorized")&&!B(coverage,"runtimeAdmission"),"coverage boundary");
        var reviews=Rows(coverage,"pendingMethodReview");
        Need(reviews.Length==3346,"review roster");
        var reviewIndex=reviews.ToDictionary(x=>(S(x,"Assembly"),S(x,"Policy"),S(x,"Key")));
        using var frontierDoc=JsonDocument.Parse(Read(Frontier,16777216,FrontierSha));
        var oldRows=Rows(frontierDoc.RootElement,"rows");
        Need(oldRows.Length==5103&&oldRows.Count(x=>S(x,"Disposition")=="pending-classification")==3346,"method frontier");
        var frontierIndex=oldRows.ToDictionary(x=>
        {
            var method=x.GetProperty("Method");
            return(S(method,"Assembly"),S(method,"Policy"),S(method,"Key"));
        });
        using var projectionDoc=JsonDocument.Parse(Read(Projection,28023409,ProjectionSha));
        var projection=projectionDoc.RootElement;
        Need(!B(projection,"isComplete")&&!B(projection,"semanticUseAuthorized")&&!B(projection,"runtimeAdmission"),"projection boundary");
        var inventoryByPolicy=Rows(projection,"entries").Where(x=>S(x,"assemblyName")==Assembly)
            .ToDictionary(x=>S(x,"policy"),StringComparer.Ordinal);
        Need(inventoryByPolicy.Count==2&&inventoryByPolicy.ContainsKey(Public)&&inventoryByPolicy.ContainsKey(Wide),"inventory policies");
        using var snapshotDoc=JsonDocument.Parse(Read(Snapshot,262144,SnapshotSha));
        Need(S(snapshotDoc.RootElement,"sourceCommit")==SourcePin,"source snapshot");
        var inputs=snapshotDoc.RootElement.GetProperty("inputs");
        var proposalBytes=Read(Proposal,131072);
        using var proposalDoc=JsonDocument.Parse(proposalBytes);
        var proposalRoot=proposalDoc.RootElement;
        Need(I(proposalRoot,"schemaVersion")==1&&S(proposalRoot,"kind")=="math-source-backed-descriptor-proposals"&&
            S(proposalRoot,"status")=="test-only-proposed-not-selected"&&S(proposalRoot,"sourceCommit")==SourcePin&&
            S(proposalRoot,"assembly")==Assembly&&S(proposalRoot,"taxonomy")=="statistics.descriptive"&&
            S(proposalRoot,"contractVersion")=="0.0.0-test"&&!B(proposalRoot,"semanticUseAuthorized")&&!B(proposalRoot,"runtimeAdmission")&&!B(proposalRoot,"publication"),"proposal authority");
        var proposals=Rows(proposalRoot,"proposals");
        string[] ids=["math.statistics.descriptive.finite64","math.statistics.descriptive.exact-rational","math.statistics.descriptive.frequency-weighted64"];
        Need(proposals.Length==3&&proposals.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids),"proposal roster");
        using var legacyDoc=JsonDocument.Parse(Read("docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json",1048576));
        var reserved=Rows(legacyDoc.RootElement,"historical").Concat(Rows(legacyDoc.RootElement,"pending")).Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal);
        Need(ids.All(id=>!reserved.Contains(id)),"no historical identity collision");
        var requests=ImmutableArray.CreateBuilder<DescriptorRequest>();
        var declarations=ImmutableArray.CreateBuilder<DeclarationEvidence>();
        var bindings=new List<ProposalWitness>();
        foreach(var proposal in proposals)
        {
            string id=S(proposal,"id"),owner=S(proposal,"owner"),member=S(proposal,"member"),source=S(proposal,"source");
            string digest=S(inputs,source);
            var sourceBytes=Read(source,65536,digest);
            _=Read(Path.Combine("build/artifacts/m13-rs604-da06fffc9636",source),65536,digest);
            string sourceText=Encoding.UTF8.GetString(sourceBytes);
            Need(NormalizeWhitespace(sourceText).Split(S(proposal,"sourceSignature"),StringSplitOptions.None).Length==2&&
                Strings(proposal,"markers").All(x=>sourceText.Contains(x,StringComparison.Ordinal)),"reviewed source "+id);
            var evidence=Strings(proposal,"evidence");
            var oracle=S(proposal,"oracle");
            bool oracleFound=false;
            foreach(string reference in evidence)
            {
                using var historicalEvidence=JsonDocument.Parse(Read(reference,1048576));
                oracleFound|=historicalEvidence.RootElement.EnumerateObject().Any(x=>x.Value.ValueKind==JsonValueKind.String&&
                    x.Value.GetString()!.Contains(oracle,StringComparison.Ordinal));
            }
            Need(oracleFound,"retained mathematical oracle "+id);
            ProposalWitness? first=null;
            foreach(string policy in new[]{Public,Wide})
            {
                var inv=inventoryByPolicy[policy].GetProperty("inventory");
                Need(!B(inv,"IsComplete"),"bounded inventory");
                var declaring=Rows(inv,"Types").Single(x=>x.GetProperty("OwnerToken").ValueKind==JsonValueKind.Null&&
                    S(x,"Namespace")+"."+S(x,"Name")==owner);
                int ownerToken=I(declaring,"MetadataToken");
                var method=Rows(inv,"Methods").Single(x=>I(x,"OwnerToken")==ownerToken&&S(x,"Name")==member);
                int token=I(method,"MetadataToken"),flags=I(method,"RawAttributes");
                string key=S(method,"CanonicalKey"),signature=S(method,"SignatureHex");
                Need((flags&7)==6&&(flags&(int)MethodAttributes.Static)!=0&&I(method,"GenericArity")==0&&
                    S(method,"DeclaringTypeKey")==S(declaring,"CanonicalKey")&&key.Length==64&&key.All(char.IsAsciiHexDigit)&&
                    Rows(inv,"Rows").Count(x=>S(x,"Table")=="MethodDef"&&I(x,"Disposition")==0&&I(x,"MetadataToken")==token)==1,"exact included declaration");
                var names=Strings(proposal,"parameterNames");
                var slots=Rows(inv,"ParameterSlots").Where(x=>I(x,"OwnerToken")==token&&I(x,"Sequence")>0)
                    .OrderBy(x=>I(x,"Sequence")).ToArray();
                Need(slots.Select(x=>I(x,"Sequence")).SequenceEqual(Enumerable.Range(1,names.Length))&&
                    slots.Select(x=>S(x,"Name")).SequenceEqual(names,StringComparer.Ordinal)&&
                    slots.Select(x=>B(x,"HasOptionalFlag")).SequenceEqual(Enumerable.Range(0,names.Length).Select(i=>B(proposal,"optionalReject")&&i==1)),"parameter roster");
                if(B(proposal,"optionalReject"))
                {
                    var optional=slots[1];
                    var constant=Rows(inv,"Constants").Single(x=>I(x,"Row")==I(optional,"DefaultConstantRow"));
                    Need(I(optional.GetProperty("DeclaredDefault"),"Status")==3&&I(constant,"OwnerToken")==I(optional,"MetadataToken")&&
                        S(constant,"TypeCode")=="Int32"&&S(constant,"ValueHex")=="00000000","declared default Reject zero");
                }
                var review=reviewIndex[(Assembly,policy,key)];
                var row=frontierIndex[(Assembly,policy,key)];
                var oldMethod=row.GetProperty("Method");
                Need(S(review,"Category")=="ordinary-static-review"&&I(review,"Token")==token&&I(review,"OwnerToken")==ownerToken&&
                    S(review,"Signature")==signature&&S(review,"Member")==member&&S(row,"Disposition")=="pending-classification"&&
                    row.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null&&I(oldMethod,"Token")==token&&
                    S(oldMethod,"Signature")==signature&&S(oldMethod,"SourceSha256")==S(inv,"SourceSha256")&&S(oldMethod,"Mvid")==S(inv,"ModuleVersionId"),"retained pending declaration");
                var witness=new ProposalWitness(id,policy,owner,member,key,token,ownerToken,signature,source,digest,S(inv,"SourceSha256"),S(inv,"ModuleVersionId"));
                if(first is null)first=witness;
                else Need(witness==(first with {Policy=policy}),"cross-policy declaration");
                bindings.Add(witness);
            }
            Need(first is not null,"proposal identity");
            var shape=new DeclarationShape(first!.Key,Assembly,owner,member,Strings(proposal,"parameters"),S(proposal,"result"),null);
            declarations.Add(new(shape,null));
            var facts=Rows(proposal,"facts").Select(x=>new SemanticFact(S(x,"name"),Enum.Parse<FactState>(S(x,"state")),
                x.GetProperty("value").GetString(),x.GetProperty("reason").GetString())).ToImmutableArray();
            Need(facts.Length==9&&facts.Count(f=>f.State==FactState.Known)==7&&facts.Single(f=>f.Name=="unit").State==FactState.Unresolved&&
                facts.Single(f=>f.Name=="cancellation").State==FactState.NotApplicable,"fact profile");
            requests.Add(new(id,S(proposalRoot,"taxonomy"),S(proposalRoot,"contractVersion"),SelectionMode.ExactDeclaration,Disposition.ExplicitCandidate,
                shape,shape.MemberReference,facts,evidence,[source,"docs/distribution/descriptive-statistics.md"]));
        }
        var actualDeclarations=declarations.ToImmutable();
        var actualRequests=requests.ToImmutable();
        Need(bindings.Count==6&&actualDeclarations.Select(x=>x.Shape.CanonicalKey).Distinct(StringComparer.Ordinal).Count()==3,"bounded identities");
        string root=Directory.GetCurrentDirectory();
        var normalized=RegistryNormalizer.Normalize(root,actualDeclarations,actualRequests);
        NoPermission(normalized);
        Need(normalized.Accepted&&normalized.Rows.Length==3&&normalized.Rows.All(x=>x.Status==RowStatus.UnresolvedCandidate&&!x.IsCompleteInternalCandidate)&&
            actualRequests.All(x=>normalized.Rows.Single(y=>y.CapabilityId==x.CapabilityId).Declaration?.CanonicalKey==x.Declaration!.CanonicalKey),"isolated unresolved proposals");
        var reversed=RegistryNormalizer.Normalize(root,actualDeclarations.Reverse().ToImmutableArray(),actualRequests.Reverse().Select(x=>x with
            {Facts=x.Facts.Reverse().ToImmutableArray(),Evidence=x.Evidence.Reverse().ToImmutableArray()}).ToImmutableArray());
        NoPermission(reversed);
        Need(reversed.Accepted&&JsonSerializer.SerializeToUtf8Bytes(normalized.Rows).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reversed.Rows)),"deterministic proposals");
        var finite=actualRequests.Single(x=>x.CapabilityId==ids[0]);
        var exact=actualRequests.Single(x=>x.CapabilityId==ids[1]);
        var weighted=actualRequests.Single(x=>x.CapabilityId==ids[2]);
        var finiteShape=finite.Declaration??throw new InvalidDataException("Missing finite declaration.");
        var exactShape=exact.Declaration??throw new InvalidDataException("Missing exact declaration.");
        var weightedShape=weighted.Declaration??throw new InvalidDataException("Missing weighted declaration.");
        Need(finiteShape.ResultType!=exactShape.ResultType&&finiteShape.ParameterTypes[0]!=exactShape.ParameterTypes[0]&&
            weightedShape.ParameterTypes.Length==2,"no exact-approximate conflation");
        int controls=0;
        void Refuse(string label,ImmutableArray<DescriptorRequest> candidates,string reason)
        {
            var result=RegistryNormalizer.Normalize(root,actualDeclarations,candidates);
            NoPermission(result);
            Need(!result.Accepted&&result.Rows.IsEmpty&&result.Diagnostic?.Code==reason,label+" expected "+reason+" observed "+result.Diagnostic?.Code);
            controls++;
            Console.WriteLine("MATH-RS629-CONTROL|id="+label+"|reason="+reason+"|PASS");
        }
        Refuse("exact-as-finite",[finite with{Declaration=finiteShape with{ParameterTypes=exactShape.ParameterTypes,ResultType=exactShape.ResultType}}],"binding-shape-mismatch");
        Refuse("missing-weight-policy-slot",[weighted with{Declaration=weightedShape with{ParameterTypes=[weightedShape.ParameterTypes[0]]}}],"binding-shape-mismatch");
        Refuse("unresolved-unit-invented",[exact with{Facts=exact.Facts.Select(x=>x.Name=="unit"?x with{Value="dimensionless"}:x).ToImmutableArray()}],"invalid-fact-state");
        Refuse("duplicate-id",[finite,finite],"duplicate-id");
        Refuse("permission-escalation",[finite with{RequestsAuthorization=true}],"permission-escalation");
        Refuse("missing-evidence",[weighted with{Evidence=[]}],"unresolved-evidence-reference");
        Need(controls==6&&Sha(Read(Frontier,16777216))==FrontierSha&&Sha(Read(Coverage,16777216))==CoverageSha,"unchanged frontiers");
        var data=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1,kind="math-descriptive-statistics-proposal-trials",proposalSha256=Sha(proposalBytes),coverageSha256=CoverageSha,
            methodFrontierSha256=FrontierSha,bindings,isolatedTestTrials=normalized.Rows,
            effectiveDisposition="pending-classification",sourceAuthoredSignatureTypes=true,typedRuntimeBindingQualified=false,
            noNewSelection=true,fullRegistry=false,attributeExtractionQualified=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false
        });
        Need(data.Length<=131072,"output budget");
        var outputDirectory=Path.Combine("build","artifacts","m13-rs629-descriptive-proposals-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDirectory);
        var outputArtifact=Path.Combine(outputDirectory,"descriptor-proposals.json");
        using(var stream=new FileStream(outputArtifact,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(data);
        Need(Sha(Read(outputArtifact,131072))==Sha(data),"output digest");
        foreach(var binding in bindings)Console.WriteLine("MATH-RS629-BINDING|"+JsonSerializer.Serialize(binding));
        Console.WriteLine("MATH-RS629-PROPOSALS|proposals=3|bindings=6|unresolvedTrials=3|knownFacts=21|unresolvedUnits=3|optionalReject=true|controls=6|deterministic=true|sha256="+Sha(data)+
            "|artifact="+outputArtifact.Replace('\\','/')+"|effectivePending=true|noNewSelection=true|typedRuntimeBindingQualified=false|attributeExtractionQualified=false|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
    }
    private sealed record ProposalWitness(string Id,string Policy,string Owner,string Member,string Key,int Token,int OwnerToken,string Signature,
        string Source,string SourceSha256,string AssemblySha256,string Mvid);
}
