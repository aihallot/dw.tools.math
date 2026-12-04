#:property PublishAot=false
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

internal static class Program
{
    private const string Frontier="build/artifacts/m13-rs627-structural-dispositions-e24f3aa56a244942b6529608e7320aba/declaration-classification.json";
    private const string FrontierSha="efbea4eae075dfedd250a5ec5b2b86d2b2624b33e060a20c668b217aece40d81";
    private const string Projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
    private const string ProjectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
    private const string Deferred="build/artifacts/m13-rs625-deferred-identities-690f61206ac24602ab2f98551f065896/deferred-operation-identities.json";
    private const string DeferredSha="83100d6a37b4a7c351713c84a3351c9f01a77331d37d9b40fb1701a563921b9b";
    private const string Receipt=".aura/workflow/reports/RS627/attempt-001.json";
    private const string InventoryReceipt=".aura/workflow/reports/RS605/attempt-001.json";
    private const string Public="PublicOnly",Wide="PublicAndProtected";
    private const string Pending="pending-classification",Documented="documented-only";
    private const string RuleVersion="math-bounded-declaration-coverage-v1";
    private static readonly (string Collection,string Table,string Count)[] Kinds=
    [
        ("Types","TypeDef","Types"),("Methods","MethodDef","Methods"),("Fields","Field","Fields"),
        ("Properties","Property","Properties"),("Events","Event","Events")
    ];

    private static void Need(bool condition,string detail)
    {
        if(!condition)throw new InvalidDataException("MATH-RS628: "+detail);
    }
    private static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
    private static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
    private static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
    private static int? OptionalInt(JsonElement item,string name)=>item.GetProperty(name).ValueKind==JsonValueKind.Null?null:I(item,name);
    private static string? OptionalString(JsonElement item,string name)=>item.GetProperty(name).GetString();
    private static bool Hex(string value)=>value.Length==64&&value.All(char.IsAsciiHexDigit);
    private static string Sha(byte[] data)=>Convert.ToHexStringLower(SHA256.HashData(data));
    private static byte[] Read(string inputPath,int budget,string? digest=null)
    {
        var info=new FileInfo(inputPath);
        Need(info.Exists&&info.Length>0&&info.Length<=budget,"bounded input "+inputPath);
        var bytes=File.ReadAllBytes(inputPath);
        if(digest is not null)Need(Sha(bytes)==digest,"digest "+inputPath);
        return bytes;
    }
    private static (string Assembly,string Policy,string Key) Identity(JsonElement method)=>(S(method,"Assembly"),S(method,"Policy"),S(method,"Key"));
    private static string[] Lines(JsonElement report,string id,string run)
    {
        Need(S(report,"runId")==run&&S(report,"outcome")=="succeeded"&&I(report,"attempt")==1&&
            S(report.GetProperty("executor"),"toolVersion")=="0.1.82"&&
            report.GetProperty("boundaryViolations").GetArrayLength()==0,"receipt "+run);
        var validation=report.GetProperty("validations").EnumerateArray().Single(x=>S(x,"Id")==id);
        Need(I(validation,"ExitCode")==0,"validation "+id);
        return S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
    }
    private static string ReviewCategory(bool protectedIdentity,int relationCount,bool unsupportedAccessor,int flags,int arity)
    {
        if(protectedIdentity)return "protected-deferred-or-alternate";
        if(relationCount>0)return unsupportedAccessor?"accessor-compatibility-unsupported":"accessor-other-unresolved";
        if((flags&(int)MethodAttributes.SpecialName)!=0)return "special-name-review";
        if(arity>0)return "generic-method-review";
        return (flags&(int)MethodAttributes.Static)!=0?"ordinary-static-review":"ordinary-instance-review";
    }
    private static string? DocumentaryRule(string kind,int selectedAccessors,int qualifiedAccessors)
    {
        return kind switch
        {
            "TypeDef"=>"type-declaration-documentation",
            "Field"=>"field-declaration-documentation",
            "Property" when selectedAccessors>0&&selectedAccessors==qualifiedAccessors=>"qualified-property-documentation",
            _=>null
        };
    }
    private static void Control(bool condition,string name)
    {
        Need(condition,"control "+name);
        Console.WriteLine("MATH-RS628-CONTROL|id="+name+"|PASS");
    }

    private static void Main(string[] args)
    {
        Need(args is ["--observe"],"Expected --observe.");
        using var priorReport=JsonDocument.Parse(Read(Receipt,1048576));
        var priorLines=Lines(priorReport.RootElement,"math-rs627-structural-declaration-dispositions","RS627");
        Need(B(priorReport.RootElement.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&priorLines.Count(x=>
            x=="MATH-RS627-STRUCTURAL|policy=math-structural-documentation-v1|methods=5103|historical=8|documentedOnly=1741|excluded=8|pending=3346|newDocumented=1729|constructors=219|accessors=1510|protected=8|controls=6|deterministic=true|sha256="+FrontierSha+
            "|artifact="+Frontier+"|requiresOptInConflictReview=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"exact structural receipt");
        using var frontierDoc=JsonDocument.Parse(Read(Frontier,16777216,FrontierSha));
        var frontierRoot=frontierDoc.RootElement;
        Need(S(frontierRoot,"kind")=="math-bounded-structural-declaration-dispositions"&&S(frontierRoot,"projectionSha256")==ProjectionSha&&
            S(frontierRoot,"deferredIdentitySha256")==DeferredSha&&B(frontierRoot,"requiresOptInConflictReview")&&
            new[]{"isComplete","fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(frontierRoot,x)),"frontier boundary");
        var priorRows=frontierRoot.GetProperty("rows").EnumerateArray().ToArray();
        Need(priorRows.Length==5103&&priorRows.Count(x=>S(x,"Disposition")=="historical-only")==8&&
            priorRows.Count(x=>S(x,"Disposition")==Documented)==1741&&priorRows.Count(x=>S(x,"Disposition")=="excluded")==8&&
            priorRows.Count(x=>S(x,"Disposition")==Pending)==3346&&priorRows.All(x=>!B(x,"SemanticUseAuthorized")&&!B(x,"RuntimeAdmission")),"method dispositions");
        var previousByKey=priorRows.ToDictionary(x=>Identity(x.GetProperty("Method")));
        var structural=frontierRoot.GetProperty("structuralDecisions").EnumerateArray().ToArray();
        var structuralByKey=structural.ToDictionary(x=>(S(x,"Assembly"),S(x,"Policy"),S(x,"Key")));
        Need(structural.Length==1729&&structural.Count(x=>S(x,"Rule")=="declared-instance-constructor")==219&&
            structural.Count(x=>S(x,"Rule")=="qualified-property-accessor")==1510&&
            structuralByKey.Keys.All(x=>S(previousByKey[x],"Disposition")==Documented),"retained structural decisions");
        using var deferredDoc=JsonDocument.Parse(Read(Deferred,65536,DeferredSha));
        var deferredRoot=deferredDoc.RootElement;
        var deferredBindings=deferredRoot.GetProperty("bindings").EnumerateArray().ToArray();
        var protectedKeys=deferredBindings.Select(x=>(Assembly:S(deferredRoot,"assembly"),Policy:S(x,"Policy"),Key:S(x,"Key"))).ToHashSet();
        foreach(var alternate in priorRows.Where(x=>
        {
            var method=x.GetProperty("Method");
            return S(method,"Assembly")==S(deferredRoot,"assembly")&&I(method,"Token")==I(deferredRoot,"alternateMultiplyToken");
        }))Need(protectedKeys.Add(Identity(alternate.GetProperty("Method"))),"distinct alternate");
        Need(deferredBindings.Length==6&&protectedKeys.Count==8&&protectedKeys.All(x=>S(previousByKey[x],"Disposition")==Pending),"protected pending roster");

        using var inventoryReport=JsonDocument.Parse(Read(InventoryReceipt,1048576));
        const string prefix="MATH-RS605-ASSEMBLY|";
        var receiptRows=Lines(inventoryReport.RootElement,"math-rs605-current-bounded-inventory-projection","RS605")
            .Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonSerializer.Deserialize<JsonElement>(x[prefix.Length..])).ToArray();
        var receiptByPolicy=receiptRows.ToDictionary(x=>(S(x,"assemblyName"),S(x,"policy")));
        Need(receiptRows.Length==26,"inventory receipt roster");
        using var projectionDoc=JsonDocument.Parse(Read(Projection,28023409,ProjectionSha));
        var projectionRoot=projectionDoc.RootElement;
        Need(S(projectionRoot,"kind")=="math-build-time-declaration-inventory"&&!B(projectionRoot,"isComplete")&&
            !B(projectionRoot,"semanticUseAuthorized")&&!B(projectionRoot,"runtimeAdmission"),"projection boundary");
        var entries=projectionRoot.GetProperty("entries").EnumerateArray().ToArray();
        Need(entries.Length==26&&entries.Select(x=>(S(x,"assemblyName"),S(x,"policy"))).ToHashSet().SetEquals(receiptByPolicy.Keys)&&
            entries.Select(x=>S(x,"assemblyName")).Distinct(StringComparer.Ordinal).Count()==13,"projection roster");

        var nonMethods=new List<NonMethodFact>();
        var pendingReviews=new List<PendingReview>();
        var allKeys=new HashSet<(string Assembly,string Policy,string Key)>();
        var methodKeys=new HashSet<(string Assembly,string Policy,string Key)>();
        var aggregate=new Dictionary<(string Policy,string Kind),int>();
        foreach(var entry in entries)
        {
            string assembly=S(entry,"assemblyName"),policy=S(entry,"policy");
            var inv=entry.GetProperty("inventory");
            Need(policy is Public or Wide,"visibility policy");
            Need(!B(inv,"IsComplete")&&!B(entry,"semanticUseAuthorized"),"inventory limits");
            string sha=S(inv,"SourceSha256"),mvid=S(inv,"ModuleVersionId");
            var receiptEntry=receiptByPolicy[(assembly,policy)];
            Need(S(receiptEntry,"assemblySha256")==sha,"assembly receipt");
            var declaredCounts=receiptEntry.GetProperty("details").GetProperty("declarationCounts");
            var ledger=inv.GetProperty("Rows").EnumerateArray().ToArray();
            var owners=inv.GetProperty("Types").EnumerateArray().ToDictionary(x=>I(x,"MetadataToken"));
            var relations=inv.GetProperty("MethodSemantics").EnumerateArray().ToArray();
            var physicalRelations=ledger.Where(x=>S(x,"Table")=="MethodSemantics").ToDictionary(x=>I(x,"Row"));
            Need(relations.Length==physicalRelations.Count&&relations.Select(x=>I(x,"Row")).Distinct().Count()==relations.Length&&
                relations.All(x=>physicalRelations.TryGetValue(I(x,"Row"),out var physical)&&I(physical,"OwnerToken")==I(x,"AssociationToken")&&
                    I(physical,"Disposition")==I(x,"Disposition")),"relation ledger");
            var relationByMethod=relations.ToLookup(x=>I(x,"MethodToken"));
            var relationByProperty=relations.ToLookup(x=>I(x,"AssociationToken"));
            foreach(var kind in Kinds)
            {
                var declarations=inv.GetProperty(kind.Collection).EnumerateArray().ToArray();
                var tokens=ledger.Where(x=>S(x,"Table")==kind.Table&&I(x,"Disposition")==0).Select(x=>I(x,"MetadataToken")).ToArray();
                Need(tokens.Length==declarations.Length&&tokens.Distinct().Count()==tokens.Length&&
                    tokens.ToHashSet().SetEquals(declarations.Select(x=>I(x,"MetadataToken")))&&
                    declarations.Length==I(declaredCounts,"included"+kind.Count)&&
                    declarations.Length==I(declaredCounts,"selected"+kind.Count),"selected declaration ledger "+kind.Table);
                aggregate[(policy,kind.Table)]=aggregate.GetValueOrDefault((policy,kind.Table))+declarations.Length;
                foreach(var declaration in declarations)
                {
                    int token=I(declaration,"MetadataToken");
                    string key=S(declaration,"CanonicalKey"),name=S(declaration,"Name");
                    int? ownerToken=OptionalInt(declaration,"OwnerToken");
                    string? ownerKey=OptionalString(declaration,"DeclaringTypeKey");
                    var identity=(assembly,policy,key);
                    Need(Hex(key)&&allKeys.Add(identity),"unique included key");
                    if(kind.Table!="TypeDef")
                    {
                        Need(ownerToken.HasValue&&owners.ContainsKey(ownerToken.Value)&&
                            S(owners[ownerToken.Value],"CanonicalKey")==ownerKey,"included owner");
                    }
                    if(kind.Table=="MethodDef")
                    {
                        Need(methodKeys.Add(identity)&&previousByKey.ContainsKey(identity),"retained method key");
                        var prior=previousByKey[identity];
                        var priorMethod=prior.GetProperty("Method");
                        Need(I(priorMethod,"Token")==token&&I(priorMethod,"OwnerToken")==ownerToken&&S(priorMethod,"OwnerKey")==ownerKey&&
                            S(priorMethod,"Name")==name&&S(priorMethod,"Signature")==S(declaration,"SignatureHex")&&
                            S(priorMethod,"SourceSha256")==sha&&S(priorMethod,"Mvid")==mvid,"exact retained method");
                        if(S(prior,"Disposition")==Pending)
                        {
                            Need(prior.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null&&ownerToken.HasValue,"pending unbound method");
                            var methodRelations=relationByMethod[token].ToArray();
                            var ownerType=owners[ownerToken.GetValueOrDefault()];
                            int flags=I(declaration,"RawAttributes"),arity=I(declaration,"GenericArity");
                            var category=ReviewCategory(protectedKeys.Contains(identity),methodRelations.Length,
                                methodRelations.Any(x=>I(x,"SignatureStatus")==2),flags,arity);
                            pendingReviews.Add(new(assembly,policy,key,token,ownerToken.GetValueOrDefault(),ownerKey!,
                                S(ownerType,"Namespace"),S(ownerType,"Name"),name,S(declaration,"SignatureHex"),flags,arity,
                                methodRelations.Select(x=>I(x,"Row")).Order().ToArray(),category));
                        }
                        continue;
                    }
                    int selectedAccessors=0,qualifiedAccessors=0,otherAccessors=0;
                    var accessorRows=new List<int>();
                    if(kind.Table=="Property")
                    {
                        var accessors=declaration.GetProperty("Accessors").EnumerateArray().ToArray();
                        foreach(var accessor in accessors)
                        {
                            if(!B(accessor,"SelectedByVisibility")){otherAccessors++;continue;}
                            selectedAccessors++;
                            var accessorKey=OptionalString(accessor,"MethodCanonicalKey");
                            string role=S(accessor,"Role");
                            int methodToken=I(accessor,"MethodToken");
                            var actualRelations=relationByProperty[token].Where(x=>I(x,"MethodToken")==methodToken&&S(x,"Role")==role).ToArray();
                            Need(actualRelations.Length==1,"physical property accessor relation");
                            var relation=actualRelations[0];
                            accessorRows.Add(I(relation,"Row"));
                            if(accessorKey is null||role is not ("getter" or "setter")||
                                I(relation,"Disposition")!=0||I(relation,"SignatureStatus")!=1)continue;
                            if(!structuralByKey.TryGetValue((assembly,policy,accessorKey),out var decision)||
                                S(decision,"Rule")!="qualified-property-accessor")continue;
                            Need(I(decision,"Token")==methodToken&&I(decision,"Owner")==ownerToken&&I(decision,"AssociationToken")==token&&
                                S(decision,"AssociationKey")==key&&S(decision,"Role")==role&&I(decision,"RelationRow")==I(relation,"Row")&&
                                S(relation,"MethodCanonicalKey")==accessorKey&&S(relation,"AssociationCanonicalKey")==key&&
                                I(relation,"DeclaringTypeToken")==ownerToken,"retained property relation witness");
                            qualifiedAccessors++;
                        }
                    }
                    string? rule=DocumentaryRule(kind.Table,selectedAccessors,qualifiedAccessors);
                    string? signature=kind.Table is "Field" or "Property"?S(declaration,"SignatureHex"):null;
                    nonMethods.Add(new(assembly,policy,key,kind.Table,token,ownerToken,ownerKey,name,signature,I(declaration,"RawAttributes"),
                        sha,mvid,selectedAccessors,qualifiedAccessors,otherAccessors,accessorRows.Order().ToArray(),rule));
                }
            }
        }
        Need(methodKeys.SetEquals(previousByKey.Keys)&&pendingReviews.Count==3346&&
            pendingReviews.Select(x=>(x.Assembly,x.Policy,x.Key)).ToHashSet().SetEquals(previousByKey.Where(x=>S(x.Value,"Disposition")==Pending).Select(x=>x.Key)),
            "complete residual method review roster");
        Need(pendingReviews.Count(x=>x.Category=="protected-deferred-or-alternate")==8,"protected review count");
        Need(allKeys.Count==8771&&nonMethods.Count==3668&&aggregate[(Public,"TypeDef")]==302&&aggregate[(Wide,"TypeDef")]==302&&
            aggregate[(Public,"Field")]==777&&aggregate[(Wide,"Field")]==777&&aggregate[(Public,"Property")]==749&&aggregate[(Wide,"Property")]==761&&
            aggregate[(Public,"MethodDef")]==2537&&aggregate[(Wide,"MethodDef")]==2566&&aggregate[(Public,"Event")]==0&&aggregate[(Wide,"Event")]==0,
            "exact bounded declaration counts");

        NonMethodDecision[] Classify(IEnumerable<NonMethodFact> input)
        {
            var ordered=input.OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key,StringComparer.Ordinal).ToArray();
            var result=new List<NonMethodDecision>();
            foreach(var group in ordered.GroupBy(x=>(x.Assembly,x.Key)))
            {
                var groupRows=group.ToArray();
                var first=groupRows[0];
                Need(groupRows.Length is 1 or 2&&groupRows.Count(x=>x.Policy==Wide)==1&&
                    groupRows.Select(x=>x.Policy).Distinct(StringComparer.Ordinal).Count()==groupRows.Length&&
                    groupRows.All(x=>x.Kind==first.Kind&&x.Token==first.Token&&x.OwnerToken==first.OwnerToken&&x.OwnerKey==first.OwnerKey&&
                        x.Name==first.Name&&x.Signature==first.Signature&&x.Flags==first.Flags&&x.SourceSha256==first.SourceSha256&&x.Mvid==first.Mvid),
                    "cross-policy nonmethod identity");
                string? rule=groupRows.All(x=>x.Rule==first.Rule)?first.Rule:null;
                foreach(var item in groupRows)result.Add(new(item,rule is null?Pending:Documented,
                    rule??"unresolved-structural-association-or-policy-disagreement",null,false,false));
            }
            return result.OrderBy(x=>x.Fact.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Fact.Policy,StringComparer.Ordinal).ThenBy(x=>x.Fact.Key,StringComparer.Ordinal).ToArray();
        }
        var nonMethodDecisions=Classify(nonMethods);
        Need(nonMethodDecisions.Length==3668&&nonMethodDecisions.All(x=>x.CapabilityId is null&&!x.SemanticUseAuthorized&&!x.RuntimeAdmission)&&
            nonMethodDecisions.Count(x=>x.Disposition==Documented&&x.Fact.Kind=="TypeDef")==604&&
            nonMethodDecisions.Count(x=>x.Disposition==Documented&&x.Fact.Kind=="Field")==1554,"documentary boundary");
        var methodReviewRows=pendingReviews.OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key,StringComparer.Ordinal).ToArray();
        var reviewGroups=methodReviewRows.GroupBy(x=>(x.Assembly,x.Policy,x.OwnerKey,x.Namespace,x.OwnerName,x.Category))
            .Select(g=>new{g.Key.Assembly,g.Key.Policy,g.Key.OwnerKey,g.Key.Namespace,g.Key.OwnerName,g.Key.Category,count=g.Count()})
            .OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.OwnerKey,StringComparer.Ordinal)
            .ThenBy(x=>x.Category,StringComparer.Ordinal).ToArray();
        Need(reviewGroups.Sum(x=>x.count)==3346,"review group coverage");
        Control(DocumentaryRule("Property",0,0) is null,"no-selected-accessor");
        Control(DocumentaryRule("Property",2,1) is null,"partially-qualified-property");
        Control(DocumentaryRule("Event",1,1) is null,"unapproved-event-rule");
        Control(ReviewCategory(true,1,true,(int)MethodAttributes.Static,1)=="protected-deferred-or-alternate","protected-review-precedence");
        Control(ReviewCategory(false,1,true,0,0)=="accessor-compatibility-unsupported","unsupported-relation-review");
        var propertyPair=nonMethods.GroupBy(x=>(x.Assembly,x.Key)).First(g=>g.Count()==2&&g.All(x=>x.Kind=="Property"&&x.Rule is not null)).ToArray();
        var changedPair=propertyPair.Select(x=>x.Policy==Public?x with{Rule=null}:x);
        Control(Classify(changedPair).All(x=>x.Disposition==Pending),"policy-disagreement");
        Control(JsonSerializer.SerializeToUtf8Bytes(nonMethodDecisions).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(Classify(nonMethods.AsEnumerable().Reverse()))),"deterministic-nonmethod-order");

        int documentedNonMethods=nonMethodDecisions.Count(x=>x.Disposition==Documented);
        int pendingNonMethods=nonMethodDecisions.Count(x=>x.Disposition==Pending);
        Need(documentedNonMethods+pendingNonMethods==3668&&documentedNonMethods>=2158&&
            nonMethodDecisions.Select(x=>(x.Fact.Assembly,x.Fact.Policy,x.Fact.Key)).ToHashSet().SetEquals(allKeys.Except(methodKeys)),"complete disjoint coverage");
        var data=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1,kind="math-bounded-declaration-coverage",policy=RuleVersion,
            methodFrontierSha256=FrontierSha,projectionSha256=ProjectionSha,deferredIdentitySha256=DeferredSha,
            sourceCommit="6a7b3251e3b22eee00008ff6f633daab5cca6c31",includedDeclarationObservations=8771,
            methodObservations=5103,nonMethodObservations=3668,methodPending=3346,nonMethodPending=pendingNonMethods,
            requiresOptInConflictReview=true,isComplete=false,fullRegistry=false,attributeExtractionQualified=false,
            semanticUseAuthorized=false,runtimeAdmission=false,publication=false,
            nonMethodDispositions=nonMethodDecisions,pendingMethodReview=methodReviewRows,reviewGroups
        });
        Need(data.Length<=16777216&&Sha(Read(Frontier,16777216))==FrontierSha,"bounded output and unchanged method frontier");
        var outputDirectory=Path.Combine("build","artifacts","m13-rs628-declaration-coverage-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDirectory);
        var outputArtifact=Path.Combine(outputDirectory,"declaration-coverage.json");
        using(var stream=new FileStream(outputArtifact,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(data);
        Need(Sha(Read(outputArtifact,16777216))==Sha(data),"output digest");
        foreach(var group in methodReviewRows.GroupBy(x=>(x.Policy,x.Category)).OrderBy(x=>x.Key.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key.Category,StringComparer.Ordinal))
            Console.WriteLine("MATH-RS628-REVIEW|policy="+group.Key.Policy+"|category="+group.Key.Category+"|count="+group.Count()+"|PASS");
        Console.WriteLine("MATH-RS628-COVERAGE|included=8771|methods=5103|types=604|fields=1554|properties=1510|events=0|methodPending=3346|nonMethodDocumented="+documentedNonMethods+
            "|nonMethodPending="+pendingNonMethods+"|reviewGroups="+reviewGroups.Length+"|protected=8|controls=7|sha256="+Sha(data)+"|artifact="+outputArtifact.Replace('\\','/')+
            "|methodFrontierUnchanged=true|requiresOptInConflictReview=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    }

    private sealed record NonMethodFact(string Assembly,string Policy,string Key,string Kind,int Token,int? OwnerToken,string? OwnerKey,string Name,
        string? Signature,int Flags,string SourceSha256,string Mvid,int SelectedAccessors,int QualifiedAccessors,int OtherAccessors,int[] AccessorRows,string? Rule);
    private sealed record NonMethodDecision(NonMethodFact Fact,string Disposition,string Reason,string? CapabilityId,bool SemanticUseAuthorized,bool RuntimeAdmission);
    private sealed record PendingReview(string Assembly,string Policy,string Key,int Token,int OwnerToken,string OwnerKey,string Namespace,string OwnerName,
        string Member,string Signature,int Flags,int GenericArity,int[] RelationRows,string Category);
}
