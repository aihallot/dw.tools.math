#:property PublishAot=false
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

internal static class Program
{
    private const string Frontier="build/artifacts/m13-rs624-seed-dispositions-994b16e915594b9abc38acc23493e070/declaration-classification.json";
    private const string FrontierSha="6e65bdb9516938a5cf65647b779d473272fc7ec8df1ce3e0bd4c729c93426ae8";
    private const string Projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
    private const string ProjectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
    private const string Deferred="build/artifacts/m13-rs625-deferred-identities-690f61206ac24602ab2f98551f065896/deferred-operation-identities.json";
    private const string DeferredSha="83100d6a37b4a7c351713c84a3351c9f01a77331d37d9b40fb1701a563921b9b";
    private const string Trials="build/artifacts/m13-rs626-source-backed-registry-c3b221e6220e4ce9ad00728440454add/normalization-trials.json";
    private const string TrialsSha="28cbe534d8d9b51991f8b2a23f5378bd32ea0d17f34248e54a0511a79b939c97";
    private const string Receipt=".aura/workflow/reports/RS626/attempt-001.json";
    private const string RuleVersion="math-structural-documentation-v1";
    private const string Public="PublicOnly",Wide="PublicAndProtected";
    private const string Pending="pending-classification",Documented="documented-only";
    private const string ConstructorRule="declared-instance-constructor",AccessorRule="qualified-property-accessor";

    private static void Need(bool condition,string detail)
    {
        if(!condition)throw new InvalidDataException("MATH-RS627: "+detail);
    }
    private static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
    private static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
    private static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
    private static string Sha(byte[] data)=>Convert.ToHexStringLower(SHA256.HashData(data));
    private static bool Hex(string value)=>value.Length==64&&value.All(char.IsAsciiHexDigit);
    private static byte[] Read(string inputPath,int budget,string? digest=null)
    {
        var info=new FileInfo(inputPath);
        Need(info.Exists&&info.Length>0&&info.Length<=budget,"bounded input "+inputPath);
        var bytes=File.ReadAllBytes(inputPath);
        if(digest is not null)Need(Sha(bytes)==digest,"digest "+inputPath);
        return bytes;
    }
    private static (string Assembly,string Policy,string Key) Identity(JsonElement method)=>(S(method,"Assembly"),S(method,"Policy"),S(method,"Key"));
    private static bool Has(int flags,MethodAttributes required)=>(flags&(int)required)==(int)required;
    private static string? SelectRule(StructuralFact fact)
    {
        if(!fact.Pending||fact.Protected||fact.GenericArity!=0)return null;
        bool special=Has(fact.Flags,MethodAttributes.SpecialName);
        if(fact.Name==".ctor"&&special&&Has(fact.Flags,MethodAttributes.RTSpecialName)&&
            !Has(fact.Flags,MethodAttributes.Static)&&!Has(fact.Flags,MethodAttributes.Virtual)&&fact.Relations==0)
            return ConstructorRule;
        if(special&&fact.Relations==1&&fact.QualifiedPropertyAccessor)
            return AccessorRule;
        return null;
    }
    private static void RequireControl(bool condition,string id)
    {
        Need(condition,"negative control "+id);
        Console.WriteLine("MATH-RS627-CONTROL|id="+id+"|PASS");
    }

    private static void Main(string[] args)
    {
        Need(args is ["--observe"],"Expected --observe.");
        using var report=JsonDocument.Parse(Read(Receipt,1048576));
        var rr=report.RootElement;
        Need(S(rr,"runId")=="RS626"&&S(rr,"outcome")=="succeeded"&&I(rr,"attempt")==1&&
            S(rr.GetProperty("executor"),"toolVersion")=="0.1.82"&&B(rr.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&
            rr.GetProperty("boundaryViolations").GetArrayLength()==0,"prior receipt");
        var validation=rr.GetProperty("validations").EnumerateArray().Single(x=>S(x,"Id")=="math-rs626-source-backed-registry");
        Need(I(validation,"ExitCode")==0&&S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Count(x=>
            x=="MATH-RS626-NORMALIZATION|realOperations=3|realDeclarations=4|effectivePending=3|isolatedUnresolvedTrials=3|knownFacts=21|unresolvedUnits=3|noToken=3|sourceMarkers=24|negativeControls=11|deterministic=true|sha256="+TrialsSha+"|artifact="+Trials+
            "|noNewSelection=true|fullRegistry=false|attributeExtractionQualified=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"exact previous marker");
        using var trials=JsonDocument.Parse(Read(Trials,131072,TrialsSha));
        Need(B(trials.RootElement,"noNewSelection")&&!B(trials.RootElement,"runtimeAdmission")&&
            trials.RootElement.GetProperty("effectivePending").GetArrayLength()==3&&
            trials.RootElement.GetProperty("isolatedTestTrials").GetArrayLength()==3,"separate trial authority");
        using var baseline=JsonDocument.Parse(Read(Frontier,8388608,FrontierSha));
        var front=baseline.RootElement;
        Need(S(front,"kind")=="math-bounded-seed-declaration-classification"&&S(front,"projectionSha256")==ProjectionSha&&
            new[]{"isComplete","fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(front,x)),"frontier boundary");
        var rows=front.GetProperty("rows").EnumerateArray().ToArray();
        Need(rows.Length==5103&&rows.Count(x=>S(x,"Disposition")=="historical-only")==8&&
            rows.Count(x=>S(x,"Disposition")==Documented)==12&&rows.Count(x=>S(x,"Disposition")=="excluded")==8&&
            rows.Count(x=>S(x,"Disposition")==Pending)==5075&&rows.All(x=>!B(x,"SemanticUseAuthorized")&&!B(x,"RuntimeAdmission")),"frontier roster");
        var prior=rows.ToDictionary(x=>Identity(x.GetProperty("Method")));
        using var deferred=JsonDocument.Parse(Read(Deferred,65536,DeferredSha));
        var deferredRoot=deferred.RootElement;
        Need(S(deferredRoot,"priorFrontierSha256")==FrontierSha&&S(deferredRoot,"projectionSha256")==ProjectionSha&&
            !B(deferredRoot,"frontierMutated")&&!B(deferredRoot,"runtimeAdmission"),"deferred authority");
        var deferredBindings=deferredRoot.GetProperty("bindings").EnumerateArray().ToArray();
        string deferredAssembly=S(deferredRoot,"assembly");
        int alternateToken=I(deferredRoot,"alternateMultiplyToken");
        var protectedKeys=deferredBindings.Select(x=>(Assembly:deferredAssembly,Policy:S(x,"Policy"),Key:S(x,"Key"))).ToHashSet();
        Need(deferredBindings.Length==6&&protectedKeys.Count==6&&
            deferredBindings.Select(x=>S(x,"Id")).Distinct(StringComparer.Ordinal).Count()==3,"deferred roster");
        var alternateRows=rows.Where(x=>
        {
            var method=x.GetProperty("Method");
            return S(method,"Assembly")==deferredAssembly&&I(method,"Token")==alternateToken;
        }).ToArray();
        Need(alternateRows.Length==2,"alternate roster");
        foreach(var alternate in alternateRows)Need(protectedKeys.Add(Identity(alternate.GetProperty("Method"))),"distinct alternate");
        Need(protectedKeys.Count==8&&protectedKeys.All(x=>prior.ContainsKey(x)&&S(prior[x],"Disposition")==Pending),"protected pending identities");

        using var projection=JsonDocument.Parse(Read(Projection,28023409,ProjectionSha));
        var projected=projection.RootElement;
        Need(S(projected,"kind")=="math-build-time-declaration-inventory"&&!B(projected,"isComplete")&&
            !B(projected,"semanticUseAuthorized")&&!B(projected,"runtimeAdmission"),"projection boundary");
        var entries=projected.GetProperty("entries").EnumerateArray().ToArray();
        Need(entries.Length==26&&entries.Select(x=>(S(x,"assemblyName"),S(x,"policy"))).Distinct().Count()==26&&
            entries.Select(x=>S(x,"assemblyName")).Distinct(StringComparer.Ordinal).Count()==13,"projection roster");

        var facts=new List<StructuralFact>();
        var observed=new HashSet<(string Assembly,string Policy,string Key)>();
        foreach(var entry in entries)
        {
            string assembly=S(entry,"assemblyName"),policy=S(entry,"policy");
            var inventory=entry.GetProperty("inventory");
            Need(policy is Public or Wide,"policy");
            Need(!B(inventory,"IsComplete")&&!B(entry,"semanticUseAuthorized"),"inventory boundary");
            string sha=S(inventory,"SourceSha256"),mvid=S(inventory,"ModuleVersionId");
            var methods=inventory.GetProperty("Methods").EnumerateArray().ToArray();
            var propertyMap=inventory.GetProperty("Properties").EnumerateArray().ToDictionary(x=>I(x,"MetadataToken"));
            var ownerMap=inventory.GetProperty("Types").EnumerateArray().ToDictionary(x=>I(x,"MetadataToken"));
            var ledger=inventory.GetProperty("Rows").EnumerateArray().ToArray();
            var methodLedger=ledger.Where(x=>S(x,"Table")=="MethodDef"&&I(x,"Disposition")==0).Select(x=>I(x,"MetadataToken")).ToHashSet();
            var propertyLedger=ledger.Where(x=>S(x,"Table")=="Property"&&I(x,"Disposition")==0).Select(x=>I(x,"MetadataToken")).ToHashSet();
            var relationLedger=ledger.Where(x=>S(x,"Table")=="MethodSemantics").ToDictionary(x=>I(x,"Row"));
            var relations=inventory.GetProperty("MethodSemantics").EnumerateArray().ToArray();
            Need(relations.Length==relationLedger.Count&&relations.Select(x=>I(x,"Row")).Distinct().Count()==relations.Length&&
                relations.All(x=>relationLedger.TryGetValue(I(x,"Row"),out var physical)&&I(physical,"OwnerToken")==I(x,"AssociationToken")&&
                    I(physical,"Disposition")==I(x,"Disposition")),"physical relation ledger");
            var byMethod=relations.ToLookup(x=>I(x,"MethodToken"));
            Need(methods.Length==methodLedger.Count&&methods.Select(x=>I(x,"MetadataToken")).ToHashSet().SetEquals(methodLedger),"included method ledger");
            foreach(var method in methods)
            {
                int token=I(method,"MetadataToken"),owner=I(method,"OwnerToken"),flags=I(method,"RawAttributes");
                string key=S(method,"CanonicalKey"),ownerKey=S(method,"DeclaringTypeKey"),name=S(method,"Name");
                var identity=(assembly,policy,key);
                Need(Hex(key)&&Hex(ownerKey)&&ownerMap.TryGetValue(owner,out var ownerRow)&&S(ownerRow,"CanonicalKey")==ownerKey&&
                    observed.Add(identity)&&prior.ContainsKey(identity),"unique retained identity");
                var previous=prior[identity];
                var previousMethod=previous.GetProperty("Method");
                Need(I(previousMethod,"Token")==token&&I(previousMethod,"OwnerToken")==owner&&S(previousMethod,"OwnerKey")==ownerKey&&
                    S(previousMethod,"Name")==name&&S(previousMethod,"Signature")==S(method,"SignatureHex")&&
                    S(previousMethod,"SourceSha256")==sha&&S(previousMethod,"Mvid")==mvid,"exact frontier method");
                var methodRelations=byMethod[token].ToArray();
                bool qualified=false;
                int? relationRow=null,associationToken=null;
                string? associationKey=null,role=null;
                int? signatureStatus=null;
                if(methodRelations.Length==1)
                {
                    var relation=methodRelations[0];
                    role=S(relation,"Role");
                    signatureStatus=I(relation,"SignatureStatus");
                    if((role is "getter" or "setter")&&I(relation,"Disposition")==0&&signatureStatus==1)
                    {
                        int association=I(relation,"AssociationToken");
                        // The policy only uses included property relations and matching
                        // selected accessor facts; unsupported signatures stay pending.
                        if(propertyMap.TryGetValue(association,out var property))
                        {
                            Need(propertyLedger.Contains(association)&&I(property,"OwnerToken")==owner&&
                                S(property,"DeclaringTypeKey")==ownerKey&&I(relation,"DeclaringTypeToken")==owner&&
                                S(relation,"AssociationCanonicalKey")==S(property,"CanonicalKey")&&
                                S(relation,"MethodCanonicalKey")==key&&I(relation,"RawSemantics")==(role=="getter"?2:1),"qualified property relation identity");
                            var accessors=property.GetProperty("Accessors").EnumerateArray()
                                .Where(x=>I(x,"MethodToken")==token&&S(x,"Role")==role).ToArray();
                            Need(accessors.Length==1&&B(accessors[0],"SelectedByVisibility")&&
                                S(accessors[0],"MethodCanonicalKey")==key&&I(accessors[0],"RawAttributes")==flags,"qualified property accessor parity");
                            qualified=true;
                            relationRow=I(relation,"Row");
                            associationToken=association;
                            associationKey=S(property,"CanonicalKey");
                        }
                    }
                }
                bool isPending=S(previous,"Disposition")==Pending;
                Need(!isPending||previous.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null,"pending capability identity");
                facts.Add(new(assembly,policy,key,token,owner,name,flags,I(method,"GenericArity"),methodRelations.Length,
                    qualified,relationRow,associationToken,associationKey,role,signatureStatus,isPending,protectedKeys.Contains(identity)));
            }
        }
        Need(facts.Count==5103&&observed.SetEquals(prior.Keys),"complete bounded method roster");

        Decision[] Classify(IEnumerable<StructuralFact> source)
        {
            var ordered=source.OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key,StringComparer.Ordinal).ToArray();
            Need(ordered.Length==5103&&ordered.Select(x=>(x.Assembly,x.Policy,x.Key)).ToHashSet().SetEquals(prior.Keys),"classification roster");
            var groups=ordered.GroupBy(x=>(x.Assembly,x.Key));
            var selected=new List<Decision>();
            foreach(var group in groups)
            {
                var policyRows=group.ToArray();
                Need(policyRows.Length is 1 or 2&&policyRows.Count(x=>x.Policy==Wide)==1&&
                    policyRows.Select(x=>x.Policy).Distinct(StringComparer.Ordinal).Count()==policyRows.Length,"policy identity");
                string? rule=SelectRule(policyRows[0]);
                if(rule is null||policyRows.Any(x=>SelectRule(x)!=rule))continue;
                // Do not change one visibility observation while retaining a
                // different disposition for the same declaration in the other.
                var first=policyRows[0];
                if(policyRows.Any(x=>x.Token!=first.Token||x.Owner!=first.Owner||x.Name!=first.Name||x.Flags!=first.Flags||
                    x.AssociationToken!=first.AssociationToken||x.AssociationKey!=first.AssociationKey||x.Role!=first.Role||
                    x.RelationRow!=first.RelationRow))continue;
                foreach(var fact in policyRows)selected.Add(new(fact.Assembly,fact.Policy,fact.Key,fact.Token,fact.Owner,rule,
                    fact.RelationRow,fact.AssociationToken,fact.AssociationKey,fact.Role));
            }
            return selected.OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key,StringComparer.Ordinal).ToArray();
        }
        var decisions=Classify(facts);
        Need(decisions.Length>0&&decisions.Any(x=>x.Rule==ConstructorRule)&&decisions.Any(x=>x.Rule==AccessorRule),"both rule families observed");
        Need(JsonSerializer.SerializeToUtf8Bytes(decisions).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(Classify(facts.AsEnumerable().Reverse()))),"deterministic decisions");
        var ctorFact=facts.First(x=>SelectRule(x)==ConstructorRule);
        var accessorFact=facts.First(x=>SelectRule(x)==AccessorRule);
        RequireControl(SelectRule(ctorFact with {Flags=ctorFact.Flags&~(int)MethodAttributes.RTSpecialName}) is null,"name-only-constructor");
        RequireControl(SelectRule(ctorFact with {Flags=ctorFact.Flags|(int)MethodAttributes.Static}) is null,"static-constructor");
        RequireControl(SelectRule(accessorFact with {QualifiedPropertyAccessor=false}) is null,"unqualified-accessor");
        RequireControl(SelectRule(accessorFact with {Relations=2}) is null,"ambiguous-relation");
        RequireControl(SelectRule(accessorFact with {Protected=true}) is null,"protected-operation");
        RequireControl(SelectRule(accessorFact with {Pending=false}) is null,"existing-disposition");
        var decisionMap=decisions.ToDictionary(x=>(x.Assembly,x.Policy,x.Key));
        Need(decisionMap.Keys.All(x=>!protectedKeys.Contains(x)&&S(prior[x],"Disposition")==Pending),"no protected or prior overwrite");
        var overlay=rows.Select(x=>
        {
            var method=x.GetProperty("Method");
            if(decisionMap.TryGetValue(Identity(method),out var decision))
                return new OverlayRow(method,Documented,null,RuleVersion+"/"+decision.Rule,false,false);
            return new OverlayRow(method,S(x,"Disposition"),x.GetProperty("CapabilityId").GetString(),S(x,"Reason"),
                B(x,"SemanticUseAuthorized"),B(x,"RuntimeAdmission"));
        }).OrderBy(x=>S(x.Method,"Assembly"),StringComparer.Ordinal).ThenBy(x=>S(x.Method,"Policy"),StringComparer.Ordinal)
            .ThenBy(x=>S(x.Method,"Key"),StringComparer.Ordinal).ToArray();
        int remaining=5075-decisions.Length;
        Need(remaining>=0&&overlay.Length==5103&&overlay.Count(x=>x.Disposition=="historical-only")==8&&
            overlay.Count(x=>x.Disposition==Documented)==12+decisions.Length&&overlay.Count(x=>x.Disposition=="excluded")==8&&
            overlay.Count(x=>x.Disposition==Pending)==remaining&&overlay.All(x=>!x.SemanticUseAuthorized&&!x.RuntimeAdmission)&&
            overlay.Select(x=>Identity(x.Method)).ToHashSet().SetEquals(prior.Keys),"overlay accounting");
        Need(overlay.Where(x=>!decisionMap.ContainsKey(Identity(x.Method))).All(x=>
        {
            var old=prior[Identity(x.Method)];
            return JsonElement.DeepEquals(x.Method,old.GetProperty("Method"))&&x.Disposition==S(old,"Disposition")&&
                x.CapabilityId==old.GetProperty("CapabilityId").GetString()&&x.Reason==S(old,"Reason");
        }),"unchanged other rows");
        // Apply the rule only to this pinned snapshot. An eventual explicit
        // opt-in conflict requires review; no attribute absence is inferred.
        var data=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1,kind="math-bounded-structural-declaration-dispositions",policy=RuleVersion,
            priorFrontierSha256=FrontierSha,projectionSha256=ProjectionSha,deferredIdentitySha256=DeferredSha,trialSha256=TrialsSha,
            sourceCommit="6a7b3251e3b22eee00008ff6f633daab5cca6c31",requiresOptInConflictReview=true,
            isComplete=false,fullRegistry=false,attributeExtractionQualified=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false,
            seedBindings=front.GetProperty("seedBindings"),unboundSeedDispositions=front.GetProperty("unboundSeedDispositions"),
            unboundDeferredOperations=front.GetProperty("unboundDeferredOperations"),structuralDecisions=decisions,rows=overlay
        });
        Need(data.Length<=16777216&&Sha(Read(Frontier,8388608))==FrontierSha,"bounded output and unchanged baseline");
        var outputDirectory=Path.Combine("build","artifacts","m13-rs627-structural-dispositions-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDirectory);
        var outputArtifact=Path.Combine(outputDirectory,"declaration-classification.json");
        using(var stream=new FileStream(outputArtifact,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(data);
        Need(Sha(Read(outputArtifact,16777216))==Sha(data),"output digest");
        foreach(var group in overlay.GroupBy(x=>(Assembly:S(x.Method,"Assembly"),Policy:S(x.Method,"Policy"))))
        {
            var selected=decisions.Where(x=>x.Assembly==group.Key.Assembly&&x.Policy==group.Key.Policy).ToArray();
            Console.WriteLine("MATH-RS627-ASSEMBLY|assembly="+group.Key.Assembly+"|policy="+group.Key.Policy+
                "|constructors="+selected.Count(x=>x.Rule==ConstructorRule)+"|accessors="+selected.Count(x=>x.Rule==AccessorRule)+
                "|pending="+group.Count(x=>x.Disposition==Pending)+"|PASS");
        }
        Console.WriteLine("MATH-RS627-STRUCTURAL|policy="+RuleVersion+"|methods=5103|historical=8|documentedOnly="+(12+decisions.Length)+
            "|excluded=8|pending="+remaining+"|newDocumented="+decisions.Length+"|constructors="+decisions.Count(x=>x.Rule==ConstructorRule)+
            "|accessors="+decisions.Count(x=>x.Rule==AccessorRule)+"|protected=8|controls=6|deterministic=true|sha256="+Sha(data)+
            "|artifact="+outputArtifact.Replace('\\','/')+"|requiresOptInConflictReview=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    }

    private sealed record StructuralFact(string Assembly,string Policy,string Key,int Token,int Owner,string Name,int Flags,int GenericArity,
        int Relations,bool QualifiedPropertyAccessor,int? RelationRow,int? AssociationToken,string? AssociationKey,string? Role,int? SignatureStatus,
        bool Pending,bool Protected);
    private sealed record Decision(string Assembly,string Policy,string Key,int Token,int Owner,string Rule,int? RelationRow,int? AssociationToken,string? AssociationKey,string? Role);
    private sealed record OverlayRow(JsonElement Method,string Disposition,string? CapabilityId,string Reason,bool SemanticUseAuthorized,bool RuntimeAdmission);
}
