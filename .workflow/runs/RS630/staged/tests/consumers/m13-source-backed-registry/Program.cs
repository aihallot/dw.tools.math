using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dw.Tools.Math.SemanticRegistry;

internal static class Program
{
    private const string Receipt=".aura/workflow/reports/RS625/attempt-001.json";
    private const string Artifact="build/artifacts/m13-rs625-deferred-identities-690f61206ac24602ab2f98551f065896/deferred-operation-identities.json";
    private const string ArtifactSha="83100d6a37b4a7c351713c84a3351c9f01a77331d37d9b40fb1701a563921b9b";
    private const string Frontier="build/artifacts/m13-rs624-seed-dispositions-994b16e915594b9abc38acc23493e070/declaration-classification.json";
    private const string FrontierSha="6e65bdb9516938a5cf65647b779d473272fc7ec8df1ce3e0bd4c729c93426ae8";
    private const string Assembly="dw.tools.math.numerics",Ns="Dw.Tools.Math.Numerics.";
    private const string Matrices="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";
    private const string Linear="src/projects/dw.tools.math.numerics/BoundedLinearAlgebra64.cs";
    private const string MatrixEvidence="docs/planning/evidence/M3-W01-C02-contract-qualified.json";
    private const string SolveEvidence="docs/planning/evidence/M3-W01-C03-boundaries-qualified.json";
    private const string Multiply="math.numerics.matrix.multiply",Dot="math.numerics.vector.dot",Solve="math.numerics.matrix.solve";

    private static void Need(bool condition,string detail)
    {
        if(!condition)throw new InvalidDataException("MATH-RS626: "+detail);
    }
    private static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
    private static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
    private static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
    private static string Sha(byte[] data)=>Convert.ToHexStringLower(SHA256.HashData(data));
    private static byte[] Read(string inputPath,int budget,string? digest=null)
    {
        var info=new FileInfo(inputPath);
        Need(info.Exists&&info.Length>0&&info.Length<=budget,"bounded input "+inputPath);
        var bytes=File.ReadAllBytes(inputPath);
        if(digest is not null)Need(Sha(bytes)==digest,"digest "+inputPath);
        return bytes;
    }
    private static string[] Strings(JsonElement item,string name)=>item.GetProperty(name).EnumerateArray().Select(x=>x.GetString()!).ToArray();
    private static SemanticFact Known(string name,string value)=>new(name,FactState.Known,value,null);
    private static SemanticFact UnknownUnit()=>new("unit",FactState.Unresolved,null,"Physical unit semantics are not encoded in these raw binary64 types.");
    private static SemanticFact NoCancellation()=>new("cancellation",FactState.NotApplicable,null,"This exact declaration has no cancellation token or cooperative cancellation contract.");
    private static void NoPermission(RegistryResult result)
    {
        Need(!result.SemanticUseAuthorized&&!result.RuntimeAdmission&&
            result.Rows.All(x=>!x.IsExposed&&!x.IsRuntimeAuthorized&&!x.IsBrokerReady),"no permission");
    }
    private static DeclarationShape Shape(JsonElement witness)=>new(S(witness,"Key"),Assembly,S(witness,"Type"),S(witness,"Member"),
        Strings(witness,"Parameters").ToImmutableArray(),S(witness,"Result"),null);
    private static DescriptorRequest Pending(DeclarationShape declaration,string id)=>
        new(id,null,null,SelectionMode.None,Disposition.Pending,null,declaration.MemberReference,[],[],[]);
    private static ImmutableArray<SemanticFact> Facts(string id)=>id switch
    {
        Multiply=>[
            Known("model","Dense immutable row-major finite binary64 matrix multiplication, ordered scalar products and sums."),
            UnknownUnit(),
            Known("domain","Positive bounded dense shapes with left columns equal to right rows and admitted result shape."),
            Known("assumptions","Both operands are constructed finite matrices; no exact arithmetic or universal error bound is claimed."),
            Known("precision","Approximate IEEE 754 binary64, finite intermediates required."),
            Known("effects","Reads immutable operand storage and constructs a separate immutable result."),
            Known("budget","At most 4096 elements per admitted matrix and 65536 scalar products for the multiplication."),
            NoCancellation(),
            Known("failure","Null, incompatible shape or exceeded bounds are rejected; nonfinite intermediate throws, no partial result.")
        ],
        Dot=>[
            Known("model","Finite binary64 inner product of immutable vectors, ordered products and additions."),
            UnknownUnit(),
            Known("domain","Equal positive vector lengths with finite entries."),
            Known("assumptions","Both operands are admitted finite vectors; no exact arithmetic or universal error bound is claimed."),
            Known("precision","Approximate IEEE 754 binary64, finite intermediate arithmetic required."),
            Known("effects","Reads immutable vector storage and returns a scalar."),
            Known("budget","Vector length 1 through 4096; one multiplication and addition per entry."),
            NoCancellation(),
            Known("failure","Null or mismatched length is rejected; nonfinite intermediate throws.")
        ],
        Solve=>[
            Known("model","Bounded dense LU with partial pivoting and forward/back substitution, no explicit inverse."),
            UnknownUnit(),
            Known("domain","Square finite matrix and compatible finite right-hand vector; pivot policy may refuse the solve."),
            Known("assumptions","Relative pivot threshold default 1e-12, caller override finite in (0,1e-6]; numerical refusal is not an exact rank theorem."),
            Known("precision","Approximate finite binary64; absolute residual and optional relative residual; optional 2x2 condition estimate is not a general error bound."),
            Known("effects","Reads immutable inputs, uses local buffers and returns owned solution or explicit failure status."),
            Known("budget","Dense LU dimension at most 16; larger admitted storage shapes can return BudgetExceeded."),
            NoCancellation(),
            Known("failure","Invalid arguments throw; Singular, BudgetExceeded or NonFiniteIntermediate return no solution; successful result does not prove exactness.")
        ],
        _=>throw new InvalidDataException("Unknown deferred operation.")
    };

    private static void Main(string[] args)
    {
        if(args is ["--descriptive-proposals"])
        {
            DescriptiveProposalChecks.Run();
            return;
        }
        if(args is ["--combined-proposals"])
        {
            VerifyCombinedProposals();
            return;
        }
        Need(args is ["--verify"],"Expected --verify, --descriptive-proposals or --combined-proposals.");
        using var receiptDoc=JsonDocument.Parse(Read(Receipt,1048576));
        var receiptRoot=receiptDoc.RootElement;
        Need(S(receiptRoot,"runId")=="RS625"&&S(receiptRoot,"outcome")=="succeeded"&&I(receiptRoot,"attempt")==1&&
            S(receiptRoot.GetProperty("executor"),"toolVersion")=="0.1.82"&&
            B(receiptRoot.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&receiptRoot.GetProperty("boundaryViolations").GetArrayLength()==0,"receipt lineage");
        var validation=receiptRoot.GetProperty("validations").EnumerateArray().Single(x=>S(x,"Id")=="math-rs625-deferred-declaration-identities");
        var lines=S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
        Need(I(validation,"ExitCode")==0&&lines.Count(x=>x=="MATH-RS625-DEFERRED|operations=3|policies=2|bindings=6|instance=2|static=1|solverExists=true|optionalThreshold=true|pending=5075|frontierMutated=false|sha256="+ArtifactSha+"|artifact="+Artifact+
            "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"exact previous marker");
        const string prefix="MATH-RS625-BINDING|";
        var receiptBindings=lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>JsonSerializer.Deserialize<JsonElement>(x[prefix.Length..])).ToArray();
        using var artifactDoc=JsonDocument.Parse(Read(Artifact,65536,ArtifactSha));
        var artifactRoot=artifactDoc.RootElement;
        var bindings=artifactRoot.GetProperty("bindings").EnumerateArray().ToArray();
        Need(S(artifactRoot,"kind")=="math-deferred-operation-identity-observation"&&S(artifactRoot,"priorFrontierSha256")==FrontierSha&&
            S(artifactRoot,"assembly")==Assembly&&new[]{"frontierMutated","attributeExtractionQualified","fullRegistry","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(artifactRoot,x))&&
            B(artifactRoot,"solverHistoricalAbsenceObsolete")&&receiptBindings.Length==6&&bindings.Length==6&&
            receiptBindings.Zip(bindings).All(x=>JsonElement.DeepEquals(x.First,x.Second)),"retained binding evidence");
        var ids=new[]{Multiply,Dot,Solve};
        var publicBindings=bindings.Where(x=>S(x,"Policy")=="PublicOnly").ToDictionary(x=>S(x,"Id"),StringComparer.Ordinal);
        Need(publicBindings.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(ids),"exact operation roster");
        foreach(var capabilityId in ids)
        {
            var publicWitness=publicBindings[capabilityId];
            var widerWitness=bindings.Single(x=>S(x,"Id")==capabilityId&&S(x,"Policy")=="PublicAndProtected");
            Need(publicWitness.EnumerateObject().Where(x=>x.Name!="Policy").All(x=>JsonElement.DeepEquals(x.Value,widerWitness.GetProperty(x.Name)))&&
                !B(publicWitness,"SemanticUseAuthorized")&&!B(publicWitness,"RuntimeAdmission"),"cross-policy witness");
            Need(B(publicWitness,"Instance")==(capabilityId!=Solve)&&S(publicWitness,"Source")==(capabilityId==Solve?Linear:Matrices),"source and instance identity");
            Need(capabilityId==Solve?publicWitness.GetProperty("OptionalThreshold").GetDouble()==1e-12:
                publicWitness.GetProperty("OptionalThreshold").ValueKind==JsonValueKind.Null,"optional threshold");
        }
        var matrixSource=Encoding.UTF8.GetString(Read(Matrices,65536,S(publicBindings[Multiply],"SourceSha256")));
        Need(S(publicBindings[Multiply],"SourceSha256")==S(publicBindings[Dot],"SourceSha256"),"shared source digest");
        var solveSource=Encoding.UTF8.GetString(Read(Linear,65536,S(publicBindings[Solve],"SourceSha256")));
        string[] matrixMarkers=["public FiniteMatrix64 Multiply(FiniteMatrix64 other)","public double Dot(FiniteVector64 other)",
            "public const int MaximumElements = 4096;","public const int MaximumScalarProducts = 65536;",
            "Matrix multiplication requires compatible inner dimensions.","Dot product requires equal lengths.",
            "Only positive bounded matrices up to 4096 cells are admitted.","Vector length must be 1..4096.",
            "RequireFinite(leftRow[k] * right[k * other.Columns + column])","sum = RequireFinite(sum + term);",
            "Nonfinite binary64 input or intermediate result is not admitted.","return CreateValidated(Rows, other.Columns, result.MoveToImmutable());"];
        string[] solveMarkers=["public static LinearSolveResult64 Solve(","public const int MaximumDimension = 16;",
            "public const double DefaultRelativeThreshold = 1e-12;","Unique dense solve requires square A and matching RHS.",
            "var factors = FactorLu(matrix, relativePivotThreshold);","return new(factors.Status, null, null, null, factors.PivotThreshold);",
            "LinearAlgebraStatus64.BudgetExceeded","LinearAlgebraStatus64.Singular","LinearAlgebraStatus64.NonFiniteIntermediate",
            "relative <= 0d || relative > 1e-6","TwoByTwoSpectralConditionEstimate = conditionEstimate","var normalizer = matrixMax * xMax + rightMax;"];
        Need(matrixMarkers.All(x=>matrixSource.Contains(x,StringComparison.Ordinal))&&solveMarkers.All(x=>solveSource.Contains(x,StringComparison.Ordinal)),"reviewed source markers");
        using var frontierDoc=JsonDocument.Parse(Read(Frontier,8388608,FrontierSha));
        var frontierRoot=frontierDoc.RootElement;
        Need(S(frontierRoot,"kind")=="math-bounded-seed-declaration-classification"&&
            new[]{"isComplete","fullRegistry","semanticUseAuthorized","runtimeAdmission"}.All(x=>!B(frontierRoot,x)),"frontier boundary");
        var frontierRows=frontierRoot.GetProperty("rows").EnumerateArray().ToArray();
        Need(frontierRows.Length==5103&&frontierRows.Count(x=>S(x,"Disposition")=="pending-classification")==5075&&
            frontierRows.All(x=>!B(x,"SemanticUseAuthorized")&&!B(x,"RuntimeAdmission")),"frontier roster");
        var previousDeferred=frontierRoot.GetProperty("unboundDeferredOperations").EnumerateArray().ToArray();
        Need(previousDeferred.Select(x=>S(x,"id")).ToHashSet(StringComparer.Ordinal).SetEquals(ids)&&previousDeferred.Length==3&&
            previousDeferred.All(x=>!B(x,"exposed")),"pending seed authority");
        foreach(var exactWitness in bindings)
        {
            var oldRow=frontierRows.Single(x=>
            {
                var oldMethod=x.GetProperty("Method");
                return S(oldMethod,"Assembly")==Assembly&&S(oldMethod,"Policy")==S(exactWitness,"Policy")&&S(oldMethod,"Key")==S(exactWitness,"Key");
            });
            var oldFact=oldRow.GetProperty("Method");
            Need(S(oldRow,"Disposition")=="pending-classification"&&oldRow.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null&&
                I(oldFact,"Token")==I(exactWitness,"Token")&&I(oldFact,"OwnerToken")==I(exactWitness,"OwnerToken")&&
                S(oldFact,"Name")==S(exactWitness,"Member")&&string.Equals(S(oldFact,"Signature"),S(exactWitness,"Signature"),StringComparison.OrdinalIgnoreCase)&&
                S(oldFact,"SourceSha256")==S(artifactRoot,"assemblySha256")&&Guid.Parse(S(oldFact,"Mvid"))==Guid.Parse(S(artifactRoot,"moduleVersionId")),"exact pending frontier witness");
        }
        int alternateToken=I(artifactRoot,"alternateMultiplyToken");
        var alternateRows=frontierRows.Where(x=>
        {
            var alternateMethod=x.GetProperty("Method");
            return S(alternateMethod,"Assembly")==Assembly&&I(alternateMethod,"Token")==alternateToken;
        }).ToArray();
        Need(alternateRows.Length==2&&alternateRows.All(x=>S(x,"Disposition")=="pending-classification"&&x.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null),"alternate remains pending");
        var alternatePublic=alternateRows.Single(x=>S(x.GetProperty("Method"),"Policy")=="PublicOnly").GetProperty("Method");
        var alternateWide=alternateRows.Single(x=>S(x.GetProperty("Method"),"Policy")=="PublicAndProtected").GetProperty("Method");
        var multiplyShape=Shape(publicBindings[Multiply]);
        Need(S(alternatePublic,"Name")=="Multiply"&&I(alternatePublic,"OwnerToken")==I(publicBindings[Multiply],"OwnerToken")&&
            S(alternatePublic,"Key")==S(alternateWide,"Key")&&S(alternatePublic,"Key")!=multiplyShape.CanonicalKey&&
            S(alternatePublic,"Signature")==S(alternateWide,"Signature")&&S(alternatePublic,"SourceSha256")==S(artifactRoot,"assemblySha256"),"real alternate identity");
        // RS625 independently decoded the retained alternate as matrix-vector, not matrix-matrix.
        var alternateShape=multiplyShape with {CanonicalKey=S(alternatePublic,"Key"),ParameterTypes=[Ns+"FiniteVector64"],ResultType=Ns+"FiniteVector64"};
        var shapes=ids.ToDictionary(id=>id,id=>Shape(publicBindings[id]),StringComparer.Ordinal);
        var declarations=shapes.Values.Select(x=>new DeclarationEvidence(x,null)).Append(new DeclarationEvidence(alternateShape,null)).ToImmutableArray();
        Need(declarations.Select(x=>x.Shape.CanonicalKey).Distinct(StringComparer.Ordinal).Count()==4,"real declaration roster");
        var pending=ids.Select(id=>Pending(shapes[id],id)).ToImmutableArray();
        var trials=ids.Select(id=>new DescriptorRequest(id,"numerics","0.0.0-test",SelectionMode.ExactDeclaration,Disposition.ExplicitCandidate,
            shapes[id],shapes[id].MemberReference,Facts(id),[Receipt,id==Solve?SolveEvidence:MatrixEvidence],
            [id==Solve?Linear:Matrices])).ToImmutableArray();
        var root=Directory.GetCurrentDirectory();
        var pendingResult=RegistryNormalizer.Normalize(root,declarations,pending);
        NoPermission(pendingResult);
        Need(pendingResult.Accepted&&pendingResult.Rows.Length==3&&pendingResult.Rows.All(x=>x.Disposition==Disposition.Pending&&
            x.Status==RowStatus.RetainedUnexposed&&x.Declaration is null&&x.Facts.IsEmpty),"effective pending registry");
        var trialResult=RegistryNormalizer.Normalize(root,declarations,trials);
        NoPermission(trialResult);
        Need(trialResult.Accepted&&trialResult.Rows.Length==3&&trialResult.Rows.All(x=>x.Status==RowStatus.UnresolvedCandidate&&
            !x.IsCompleteInternalCandidate&&x.Facts.Length==9&&x.Facts.Count(f=>f.State==FactState.Known)==7&&
            x.Facts.Single(f=>f.Name=="unit").State==FactState.Unresolved&&x.Facts.Single(f=>f.Name=="cancellation").State==FactState.NotApplicable)&&
            ids.All(id=>trialResult.Rows.Single(x=>x.CapabilityId==id).Declaration?.CanonicalKey==shapes[id].CanonicalKey),"source-backed trial normalization");
        var reversed=RegistryNormalizer.Normalize(root,declarations.Reverse().ToImmutableArray(),trials.Reverse().Select(x=>x with
        {Facts=x.Facts.Reverse().ToImmutableArray(),Evidence=x.Evidence.Reverse().ToImmutableArray()}).ToImmutableArray());
        NoPermission(reversed);
        Need(reversed.Accepted&&JsonSerializer.SerializeToUtf8Bytes(trialResult.Rows).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reversed.Rows)),"deterministic trials");
        var multiplyTrial=trials.Single(x=>x.CapabilityId==Multiply);
        var multiplyPending=pending.Single(x=>x.CapabilityId==Multiply);
        int controlCount=0;
        void Refused(string testId,ImmutableArray<DescriptorRequest> requests,string code)
        {
            var rejected=RegistryNormalizer.Normalize(root,declarations,requests);
            NoPermission(rejected);
            Need(!rejected.Accepted&&rejected.Rows.IsEmpty&&rejected.Diagnostic?.Code==code,testId+" expected "+code+" observed "+rejected.Diagnostic?.Code);
            controlCount++;
            Console.WriteLine("MATH-RS626-CONTROL|id="+testId+"|reason="+code+"|PASS");
        }
        Refused("name-only-real-overload",[multiplyTrial with {Selection=SelectionMode.NameOnly,Declaration=null}],"ambiguous-overload");
        Refused("wrong-real-overload-shape",[multiplyTrial with {Declaration=multiplyShape with {ParameterTypes=alternateShape.ParameterTypes}}],"binding-shape-mismatch");
        Refused("pending-with-declaration",[multiplyPending with {Selection=SelectionMode.ExactDeclaration,Declaration=multiplyShape}],"disposition-conflict");
        Refused("pending-with-facts",[multiplyPending with {Facts=multiplyTrial.Facts}],"nonselected-descriptor-facts");
        Refused("pending-plus-trial",[multiplyPending,multiplyTrial],"disposition-conflict");
        Refused("duplicate-id",[multiplyTrial,multiplyTrial],"duplicate-id");
        Refused("host-permission",[multiplyTrial with {RequestsAuthorization=true}],"permission-escalation");
        Refused("broker-ready",[multiplyTrial with {RequestsBrokerReady=true}],"permission-escalation");
        Refused("missing-evidence",[multiplyTrial with {Evidence=[]}],"unresolved-evidence-reference");
        Refused("omitted-unit",[multiplyTrial with {Facts=multiplyTrial.Facts.Where(x=>x.Name!="unit").ToImmutableArray()}],"missing-required-fact");
        Refused("invented-unresolved-unit",[multiplyTrial with {Facts=multiplyTrial.Facts.Select(x=>x.Name=="unit"?x with {Value="dimensionless"}:x).ToImmutableArray()}],"invalid-fact-state");
        Need(controlCount==11&&Sha(Read(Frontier,8388608))==FrontierSha,"controls and immutable frontier");
        foreach(var trialRow in trialResult.Rows)
        {
            Console.WriteLine("MATH-RS626-TRIAL|"+JsonSerializer.Serialize(new{trialRow.CapabilityId,key=trialRow.Declaration!.CanonicalKey,
                status=trialRow.Status.ToString(),facts=trialRow.Facts.Select(f=>new{f.Name,state=f.State.ToString(),f.Value,f.Reason}),effectiveDisposition="Pending",
                semanticUseAuthorized=false,runtimeAdmission=false}));
        }
        var evidenceBytes=JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion=1,kind="math-source-backed-numerics-normalization-trials",priorIdentitySha256=ArtifactSha,priorFrontierSha256=FrontierSha,
            effectivePending=pendingResult.Rows,isolatedTestTrials=trialResult.Rows,sourceMarkers=matrixMarkers.Length+solveMarkers.Length,
            noNewSelection=true,fullRegistry=false,attributeExtractionQualified=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false
        });
        Need(evidenceBytes.Length<=131072,"output budget");
        var outputDirectory=Path.Combine("build","artifacts","m13-rs626-source-backed-registry-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDirectory);
        var outputArtifact=Path.Combine(outputDirectory,"normalization-trials.json");
        using(var stream=new FileStream(outputArtifact,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(evidenceBytes);
        Need(Sha(Read(outputArtifact,131072))==Sha(evidenceBytes),"output digest");
        Console.WriteLine("MATH-RS626-NORMALIZATION|realOperations=3|realDeclarations=4|effectivePending=3|isolatedUnresolvedTrials=3|knownFacts=21|unresolvedUnits=3|noToken=3|sourceMarkers="+(matrixMarkers.Length+solveMarkers.Length)+
            "|negativeControls=11|deterministic=true|sha256="+Sha(evidenceBytes)+"|artifact="+outputArtifact.Replace('\\','/')+
            "|noNewSelection=true|fullRegistry=false|attributeExtractionQualified=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    }

    private static void VerifyCombinedProposals()
    {
        const string numericArtifact="build/artifacts/m13-rs626-source-backed-registry-c3b221e6220e4ce9ad00728440454add/normalization-trials.json";
        const string numericDigest="28cbe534d8d9b51991f8b2a23f5378bd32ea0d17f34248e54a0511a79b939c97";
        const string statisticsArtifact="build/artifacts/m13-rs629-descriptive-proposals-4a9b632b9e9448e2bccd63f083559020/descriptor-proposals.json";
        const string statisticsDigest="7c8db3df8bf5bc506122b07c82a8f7ed37d2924d9fb662c37708964e25773a7c";
        const string currentFrontier="build/artifacts/m13-rs627-structural-dispositions-e24f3aa56a244942b6529608e7320aba/declaration-classification.json";
        const string currentFrontierDigest="efbea4eae075dfedd250a5ec5b2b86d2b2624b33e060a20c668b217aece40d81";
        const string historicalPath="docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
        static JsonElement[] Rows(JsonElement root,string name)=>root.GetProperty(name).EnumerateArray().ToArray();
        JsonElement Retained(string run,string validationId,string marker,string path,string digest,string kind)
        {
            using var report=JsonDocument.Parse(Read(".aura/workflow/reports/"+run+"/attempt-001.json",1048576));
            var receipt=report.RootElement;
            Need(S(receipt,"runId")==run&&S(receipt,"outcome")=="succeeded"&&I(receipt,"attempt")==1&&
                S(receipt.GetProperty("executor"),"toolVersion")=="0.1.82"&&
                B(receipt.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&
                Rows(receipt,"boundaryViolations").Length==0,"combined prior lineage "+run);
            var validation=Rows(receipt,"validations").Single(x=>S(x,"Id")==validationId);
            var markerLines=S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith(marker,StringComparison.Ordinal)).ToArray();
            Need(I(validation,"ExitCode")==0&&markerLines.Length==1&&
                markerLines[0].Contains("|sha256="+digest+"|artifact="+path+"|",StringComparison.Ordinal)&&
                markerLines[0].EndsWith("|PASS",StringComparison.Ordinal),"combined artifact receipt "+run);
            using var document=JsonDocument.Parse(Read(path,131072,digest));
            var artifact=document.RootElement;
            Need(I(artifact,"schemaVersion")==1&&S(artifact,"kind")==kind&&B(artifact,"noNewSelection")&&
                new[]{"fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(artifact,x)),
                "combined artifact boundary "+run);
            return artifact.Clone();
        }
        var numeric=Retained("RS626","math-rs626-source-backed-registry","MATH-RS626-NORMALIZATION|",
            numericArtifact,numericDigest,"math-source-backed-numerics-normalization-trials");
        var statistics=Retained("RS629","math-rs629-descriptive-proposals","MATH-RS629-PROPOSALS|",
            statisticsArtifact,statisticsDigest,"math-descriptive-statistics-proposal-trials");
        Need(Rows(numeric,"effectivePending").Length==3&&S(statistics,"effectiveDisposition")=="pending-classification",
            "retained effective boundary");
        var numericRows=Rows(numeric,"isolatedTestTrials");
        var statisticRows=Rows(statistics,"isolatedTestTrials");
        Need(numericRows.Length==3&&statisticRows.Length==3,"retained trial counts");
        var trialRows=numericRows.Concat(statisticRows).ToArray();

        static DeclarationShape ReadShape(JsonElement shape)=>new(S(shape,"CanonicalKey"),S(shape,"Assembly"),
            S(shape,"DeclaringType"),S(shape,"Member"),Strings(shape,"ParameterTypes").ToImmutableArray(),
            S(shape,"ResultType"),shape.GetProperty("LegacyFingerprint").GetString());
        var trials=trialRows.Select(row=>
        {
            Need(I(row,"Disposition")== (int)Disposition.ExplicitCandidate&&I(row,"Status")== (int)RowStatus.UnresolvedCandidate&&
                S(row,"ContractVersion")=="0.0.0-test"&&row.GetProperty("HistoricalProvenance").ValueKind==JsonValueKind.Null,
                "retained trial state");
            var shape=ReadShape(row.GetProperty("Declaration"));
            var facts=Rows(row,"Facts").Select(f=>new SemanticFact(S(f,"Name"),(FactState)I(f,"State"),
                f.GetProperty("Value").GetString(),f.GetProperty("Reason").GetString())).ToImmutableArray();
            Need(shape.LegacyFingerprint is null&&facts.Length==9&&facts.Count(f=>f.State==FactState.Known)==7&&
                facts.Single(f=>f.Name=="unit").State==FactState.Unresolved&&facts.Single(f=>f.Name=="cancellation").State==FactState.NotApplicable,
                "retained fact boundaries");
            return new DescriptorRequest(S(row,"CapabilityId"),S(row,"Family"),S(row,"ContractVersion"),
                SelectionMode.ExactDeclaration,Disposition.ExplicitCandidate,shape,S(row,"MemberReference"),facts,
                Strings(row,"Evidence").ToImmutableArray(),Strings(row,"Resources").ToImmutableArray());
        }).ToImmutableArray();
        Need(trials.Select(x=>x.CapabilityId).Distinct(StringComparer.Ordinal).Count()==6&&
            trials.Take(3).All(x=>x.Family=="numerics")&&trials.Skip(3).All(x=>x.Family=="statistics.descriptive"),
            "distinct retained families and IDs");

        using var historical=JsonDocument.Parse(Read(historicalPath,1048576));
        var reserved=Rows(historical.RootElement,"historical").Select(row=>
            new DeclarationEvidence(new DeclarationShape(S(row,"canonicalKey"),S(row,"assembly"),S(row,"type"),
                S(row,"member"),Strings(row,"parameterTypes").ToImmutableArray(),S(row,"resultType"),S(row,"legacyFingerprint")),
                S(row,"id"))).ToImmutableArray();
        Need(reserved.Length==4&&reserved.Select(x=>x.HistoricalCapabilityId).Distinct(StringComparer.Ordinal).Count()==4,
            "historical reservation roster");
        var declarations=trials.Select(t=>new DeclarationEvidence(t.Declaration??throw new InvalidDataException("Missing trial shape."),null))
            .Concat(reserved).ToImmutableArray();
        Need(declarations.Select(x=>x.Shape.CanonicalKey).Distinct(StringComparer.Ordinal).Count()==10,
            "distinct declaration keys including historical reservations");

        using var frontierDoc=JsonDocument.Parse(Read(currentFrontier,16777216,currentFrontierDigest));
        var frontierRows=Rows(frontierDoc.RootElement,"rows");
        Need(frontierRows.Length==5103&&frontierRows.Count(x=>S(x,"Disposition")=="pending-classification")==3346,
            "current frontier roster");
        foreach(var declaration in declarations)
        {
            var matches=frontierRows.Where(x=>
            {
                var physical=x.GetProperty("Method");
                return S(physical,"Assembly")==declaration.Shape.Assembly&&S(physical,"Key")==declaration.Shape.CanonicalKey;
            }).ToArray();
            Need(matches.Length==2&&matches.Select(x=>S(x.GetProperty("Method"),"Policy")).ToHashSet(StringComparer.Ordinal)
                .SetEquals(["PublicOnly","PublicAndProtected"]),"exact policy roster "+declaration.Shape.CanonicalKey);
            Need(matches.All(x=>!B(x,"SemanticUseAuthorized")&&!B(x,"RuntimeAdmission")&&
                (declaration.HistoricalCapabilityId is null
                    ? S(x,"Disposition")=="pending-classification"&&x.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null
                    : S(x,"Disposition")=="historical-only"&&S(x,"CapabilityId")==declaration.HistoricalCapabilityId)),
                "unchanged effective disposition "+declaration.Shape.CanonicalKey);
        }
        var root=Directory.GetCurrentDirectory();
        var result=RegistryNormalizer.Normalize(root,declarations,trials);
        NoPermission(result);
        Need(result.Accepted&&result.Rows.Length==6&&result.Rows.All(x=>x.Status==RowStatus.UnresolvedCandidate&&!x.IsCompleteInternalCandidate)&&
            trialRows.All(retained=>JsonElement.DeepEquals(retained,JsonSerializer.SerializeToElement(
                result.Rows.Single(row=>row.CapabilityId==S(retained,"CapabilityId"))))),
            "joint normalization preserves every independently qualified trial row");
        var reverse=RegistryNormalizer.Normalize(root,declarations.Reverse().ToImmutableArray(),trials.Reverse().Select(x=>x with
            {Facts=x.Facts.Reverse().ToImmutableArray(),Evidence=x.Evidence.Reverse().ToImmutableArray(),
                Resources=x.Resources.Reverse().ToImmutableArray()}).ToImmutableArray());
        NoPermission(reverse);
        var bytes=JsonSerializer.SerializeToUtf8Bytes(result.Rows);
        Need(reverse.Accepted&&bytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(reverse.Rows)),"combined deterministic ordering");

        var numericTrial=trials[0];
        var statisticTrial=trials[3];
        var numericShape=numericTrial.Declaration??throw new InvalidDataException("Missing numeric shape.");
        var statisticShape=statisticTrial.Declaration??throw new InvalidDataException("Missing statistics shape.");
        var historicalReservation=reserved[0];
        int controls=0;
        void Refuse(string label,ImmutableArray<DescriptorRequest> candidates,string reason)
        {
            var refusal=RegistryNormalizer.Normalize(root,declarations,candidates);
            NoPermission(refusal);
            Need(!refusal.Accepted&&refusal.Rows.IsEmpty&&refusal.Diagnostic?.Code==reason,
                label+" expected "+reason+" observed "+refusal.Diagnostic?.Code);
            controls++;
            Console.WriteLine("MATH-RS630-CONTROL|id="+label+"|reason="+reason+"|PASS");
        }
        Refuse("cross-family-id",[numericTrial,statisticTrial with{CapabilityId=numericTrial.CapabilityId}],"duplicate-id");
        Refuse("cross-family-key",[numericTrial,statisticTrial with{Declaration=numericShape,MemberReference=numericShape.MemberReference}],
            "duplicate-declaration-selection");
        Refuse("reserved-historical-id",[statisticTrial with{CapabilityId=historicalReservation.HistoricalCapabilityId}],"disposition-conflict");
        Refuse("reserved-historical-key",[statisticTrial with{Declaration=historicalReservation.Shape,
            MemberReference=historicalReservation.Shape.MemberReference}],"disposition-conflict");
        Refuse("mixed-effective-and-trial",[Pending(numericShape,numericTrial.CapabilityId??throw new InvalidDataException("Missing ID.")),
            numericTrial,statisticTrial],"disposition-conflict");
        Refuse("cross-family-shape",[statisticTrial with{Declaration=statisticShape with
            {ParameterTypes=numericShape.ParameterTypes,ResultType=numericShape.ResultType}}],"binding-shape-mismatch");
        Refuse("joint-permission-escalation",[numericTrial,statisticTrial with{RequestsBrokerReady=true}],"permission-escalation");
        Need(controls==7&&Sha(Read(currentFrontier,16777216))==currentFrontierDigest&&
            Sha(Read(numericArtifact,131072))==numericDigest&&Sha(Read(statisticsArtifact,131072))==statisticsDigest,
            "retained artifacts unchanged");
        Console.WriteLine("MATH-RS630-COMBINED|proposals=6|families=2|historicalReservations=4|effectivePendingObservations=12|historicalObservations=8|"+
            "unresolvedTrials=6|knownFacts=42|unresolvedUnits=6|controls=7|deterministic=true|sha256="+Sha(bytes)+
            "|noNewSelection=true|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");
    }
}
