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
        Need(args is ["--verify"],"Expected --verify or --descriptive-proposals.");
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
}
