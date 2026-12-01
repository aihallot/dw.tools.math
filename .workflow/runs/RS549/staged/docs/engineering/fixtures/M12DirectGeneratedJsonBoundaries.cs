using System.Globalization;
using System.Numerics;
using dw.quantities;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Nodes;
using Dw.Tools.Math.Ir;

var protocol=JsonNode.Parse(File.ReadAllText("corpus.json"))!;
var goldens=new List<object>();
foreach(var row in protocol["goldens"]!.AsArray())
    CheckGolden(row!["name"]!.GetValue<string>(),row["json"]!.GetValue<string>());
CheckGolden("matrix-exact","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}]}}");
CheckGolden("matrix-binary64","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}");
if(goldens.Count!=15)throw new InvalidDataException("Golden roster.");
var refusals=new List<object>();
foreach(var row in protocol["refusals"]!.AsArray())
{
    string name=row!["name"]!.GetValue<string>();
    string json=name switch
    {
        "oversized-numeral"=>"{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\""+new string('9',1025)+"\",\"denominator\":\"1\"}}",
        "oversized-json"=>new string('x',262145),
        _=>row["json"]!.GetValue<string>()
    };
    string type=row["exception"]!.GetValue<string>();
    string? parameter=(string?)row["parameter"];
    CheckRefusal(()=>IrCanonicalJsonCodec.Decode(json),type,parameter);
    CheckRefusal(()=>DecodeCandidate(json),type,parameter);
    refusals.Add(new{name,type,parameter});
}
const string mixedMatrix="{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"matrix\",\"rows\":1,\"columns\":2,\"elements\":[{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"2\"},{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}]}}";
CheckRefusal(()=>IrCanonicalJsonCodec.Decode(mixedMatrix),"ArgumentException","elements");
CheckRefusal(()=>DecodeCandidate(mixedMatrix),"ArgumentException","elements");
refusals.Add(new{name="mixed-matrix",type="ArgumentException",parameter="elements"});
if(refusals.Count!=14)throw new InvalidDataException("Refusal roster.");
Reject(()=>NeedEqual("{}",goldens.Count.ToString(CultureInfo.InvariantCulture)));
Reject(()=>NeedEqual(EncodeCandidate(IrCanonicalJsonCodec.Decode("{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}}")),
    "{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"0000000000000000\"}}"));
Reject(()=>NeedEqual(Digest("presentation","x"),Digest("presentation","y")));
var boundaries=new List<object>();
void Compare(string name,IrNode node)
{
    string? baseline=null,candidate=null;
    Exception? baselineError=null,candidateError=null;
    try{baseline=IrCanonicalJsonCodec.Encode(node);}catch(Exception e){baselineError=e;}
    try{candidate=EncodeCandidate(node);}catch(Exception e){candidateError=e;}
    bool equivalent=baselineError is null && candidateError is null
        ? string.Equals(baseline,candidate,StringComparison.Ordinal)
        : baselineError is not null && candidateError is not null && baselineError.GetType()==candidateError.GetType() &&
          (baselineError as ArgumentException)?.ParamName==(candidateError as ArgumentException)?.ParamName;
    boundaries.Add(new{name,equivalent,baselineLength=baseline?.Length,candidateLength=candidate?.Length,
        baselineHash=baseline is null?null:Digest("presentation",baseline),candidateHash=candidate is null?null:Digest("presentation",candidate),
        baselineError=baselineError?.GetType().Name,candidateError=candidateError?.GetType().Name,
        baselineParameter=(baselineError as ArgumentException)?.ParamName,candidateParameter=(candidateError as ArgumentException)?.ParamName});
}
var one=new IrExactScalar(new ExactRational(BigInteger.One,BigInteger.One));
IrNode depth=one;
for(int n=2;n<=IrGraphLimits.MaximumDepth;n++)
{
    depth=IrApply.Create(IrOperation.Abs,[depth]);
    if(n is 16 or 24 or 30 or 31 or 32)Compare("depth-"+n.ToString(CultureInfo.InvariantCulture),depth);
}
var branch=IrApply.Create(IrOperation.Add,Enumerable.Repeat<IrNode>(one,32));
Compare("expanded-1024",IrApply.Create(IrOperation.Add,
    Enumerable.Repeat<IrNode>(branch,30).Append(IrApply.Create(IrOperation.Add,Enumerable.Repeat<IrNode>(one,31))).Append(one)));
Compare("escaped-free",IrSymbol.Free("id<&\"é", "x<&\"\\\n\t漢😀"));
Compare("escaped-bound",IrSymbol.Bound("scope<&\"é",int.MaxValue,"label\u0001\u2028\u2029"));
Compare("max-label",IrSymbol.Free(new string('é',128),new string('漢',128),IrScalarDomain.Integer));
Compare("unpaired-surrogate",IrSymbol.Free("id","x\ud800y"));
Compare("unsupported-node",new UnknownNode());
Compare("null-root",null!);
int overhead=IrCanonicalJsonCodec.Encode(one).Length-1;
int digits=IrCanonicalJsonCodec.MaximumJsonCharacters-overhead;
foreach(int delta in new[]{-1,0,1})
{
    var model=new IrExactScalar(new ExactRational(BigInteger.Pow(10,digits+delta-1),BigInteger.One));
    Compare("output-limit-"+delta.ToString(CultureInfo.InvariantCulture),model);
}
if(boundaries.Count!=15)throw new InvalidDataException("Boundary roster.");
var observation=JsonSerializer.SerializeToNode(new{goldens,refusals,negativeControls=3,boundaries})!;
observation["boundaryEquivalent"]=boundaries.Count==15 && observation["boundaries"]!.AsArray().All(x=>x!["equivalent"]!.GetValue<bool>());
Console.WriteLine("MATH-RS549-OBSERVATION|"+observation.ToJsonString());
void CheckGolden(string name,string expected)
{
    var model=IrCanonicalJsonCodec.Decode(expected);
    string candidate=EncodeCandidate(model);
    NeedEqual(IrCanonicalJsonCodec.Encode(model),expected);
    NeedEqual(candidate,expected);
    NeedEqual(IrCanonicalJsonCodec.Encode(DecodeCandidate(candidate)),expected);
    string presentation=Digest("presentation",candidate);
    string semantic=Digest("semantic-structural",candidate.Replace(",\"label\":\"x\"","",StringComparison.Ordinal));
    NeedEqual(presentation,IrCanonicalHashes.PresentationSha256(model));
    NeedEqual(semantic,IrCanonicalHashes.SemanticStructuralSha256(model));
    goldens.Add(new{name,json=candidate,semantic,presentation});
}
static string EncodeCandidate(IrNode root)
{
    ArgumentNullException.ThrowIfNull(root);
    IrGraphLimits.Validate(root);
    string result=JsonSerializer.Serialize(new DirectEnvelope("math-ir/1",Project(root)),DirectContext.Default.DirectEnvelope);
    if(result.Length>IrCanonicalJsonCodec.MaximumJsonCharacters)throw new ArgumentOutOfRangeException(nameof(root));
    return result;
}
static object Project(IrNode node)=>node switch
{
    IrExactScalar n=>new ExactWire("exact",n.Value.Numerator.ToString(CultureInfo.InvariantCulture),n.Value.Denominator.ToString(CultureInfo.InvariantCulture)),
    IrFiniteBinary64Scalar n=>new BinaryWire("binary64",unchecked((ulong)n.Ieee754Bits).ToString("x16",CultureInfo.InvariantCulture)),
    IrSymbol n=>new SymbolWire("symbol",n.Identity,n.DisplayName,n.Domain.ToString(),n.ScopeId,n.Slot),
    IrQuantityLiteral n=>new QuantityWire("quantity",Project(n.Value),n.CanonicalUnitId,n.System.ToString(),
        [n.Dimension.Length,n.Dimension.Mass,n.Dimension.Time,n.Dimension.ElectricCurrent,n.Dimension.Temperature,n.Dimension.AmountOfSubstance,n.Dimension.LuminousIntensity,n.Dimension.Information],n.Temperature.ToString()),
    IrApply n=>new ApplyWire("apply",n.Operation.ToString(),n.Arguments.Select(x=>Project(x)).ToArray()),
    IrMatrix n=>new MatrixWire("matrix",n.Rows,n.Columns,n.Elements.Select(x=>Project(x)).ToArray()),
    IrRestrictedExpression n=>new RestrictedWire("restricted",Project(n.Expression),n.Assumptions.Conditions.Select(x=>new RelationWire(Project(x.Symbol),x.Kind.ToString(),Project(x.Right))).ToArray()),
    _=>throw new NotSupportedException("Unknown or unsupported IR node.")
};
static IrNode DecodeCandidate(string json)=>IrCanonicalJsonCodec.Decode(json);
static string Digest(string domain,string json)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json)));
static void NeedEqual(string actual,string expected)
{
    if(!string.Equals(actual,expected,StringComparison.Ordinal))throw new InvalidDataException("Canonical mismatch.");
}
static void CheckRefusal(Action action,string expected,string? parameter)
{
    try{action();}catch(Exception error)
    {
        bool typeMatches=expected=="JsonException"?error is JsonException:error.GetType().Name==expected;
        if(typeMatches && (parameter is null || error is ArgumentException a && a.ParamName==parameter))return;
        throw new InvalidDataException("Wrong refusal: "+error.GetType().Name,error);
    }
    throw new InvalidDataException("Missing refusal.");
}
static void Reject(Action action)
{
    try{action();}catch(InvalidDataException){return;}
    throw new InvalidDataException("Negative control accepted.");
}
internal sealed record DirectEnvelope(string Version,object Root);
internal sealed record ExactWire(string Kind,string Numerator,string Denominator);
internal sealed record BinaryWire(string Kind,string Bits);
internal sealed record SymbolWire(string Kind,string Identity,string Label,string Domain,string? Scope,int Slot);
internal sealed record QuantityWire(string Kind,object Value,string Unit,string System,int[] Dimensions,string Temperature);
internal sealed record ApplyWire(string Kind,string Operator,object[] Arguments);
internal sealed record MatrixWire(string Kind,int Rows,int Columns,object[] Elements);
internal sealed record RelationWire(object Symbol,string Relation,object Right);
internal sealed record RestrictedWire(string Kind,object Expression,RelationWire[] Assumptions);
[JsonSourceGenerationOptions(PropertyNamingPolicy=JsonKnownNamingPolicy.CamelCase,DefaultIgnoreCondition=JsonIgnoreCondition.Never)]
[JsonSerializable(typeof(DirectEnvelope))]
[JsonSerializable(typeof(ExactWire))]
[JsonSerializable(typeof(BinaryWire))]
[JsonSerializable(typeof(SymbolWire))]
[JsonSerializable(typeof(QuantityWire))]
[JsonSerializable(typeof(ApplyWire))]
[JsonSerializable(typeof(MatrixWire))]
[JsonSerializable(typeof(RelationWire))]
[JsonSerializable(typeof(RestrictedWire))]
[JsonSerializable(typeof(object))]
internal partial class DirectContext:JsonSerializerContext {}

internal sealed record UnknownNode:IrNode;
