using System.Globalization;
using System.Diagnostics;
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
var qualifiedModels=new List<IrNode>();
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
// Measure identical preconstructed models and complete string encoding, with both guards enabled.
var models=qualifiedModels.ToArray();
var scalar=new IrExactScalar(new ExactRational(BigInteger.One,BigInteger.One));
var oversized=new IrExactScalar(new ExactRational(BigInteger.Pow(10,IrCanonicalJsonCodec.MaximumJsonCharacters),BigInteger.One));
foreach(var encode in new Func<IrNode,string>[]{IrCanonicalJsonCodec.Encode,EncodeCandidate})
{
    CheckRefusal(()=>encode(null!),"ArgumentNullException","root");
    CheckRefusal(()=>encode(oversized),"ArgumentOutOfRangeException","root");
}
var groups=new[]{(Name:"scalar",Models:new IrNode[]{scalar}),(Name:"historical-corpus",Models:models)};
var samples=new List<object>();
const int batches=9,rounds=128;
long sink=0;
foreach(var group in groups)
{
    foreach(var model in group.Models)NeedEqual(IrCanonicalJsonCodec.Encode(model),EncodeCandidate(model));
    var baseline=(Func<IrNode,string>)IrCanonicalJsonCodec.Encode;
    var candidate=(Func<IrNode,string>)EncodeCandidate;
    for(int warm=0;warm<256;warm++)
        foreach(var model in group.Models){sink+=baseline(model).Length;sink+=candidate(model).Length;}
    for(int batch=0;batch<batches;batch++)
    {
        (long Ticks,long Bytes) Measure(Func<IrNode,string> encode)
        {
            long before=GC.GetAllocatedBytesForCurrentThread(),start=Stopwatch.GetTimestamp();
            for(int r=0;r<rounds;r++)foreach(var model in group.Models)sink+=encode(model).Length;
            long elapsed=Stopwatch.GetTimestamp()-start,bytes=GC.GetAllocatedBytesForCurrentThread()-before;
            if(elapsed<=0||bytes<0)throw new InvalidDataException("Invalid measurement.");
            return(elapsed,bytes);
        }
        bool baselineFirst=batch%2==0;
        var a=baselineFirst?Measure(baseline):Measure(candidate);
        var b=baselineFirst?Measure(candidate):Measure(baseline);
        var control=baselineFirst?a:b;var trial=baselineFirst?b:a;
        samples.Add(new{workload=group.Name,batch,baselineFirst,operations=rounds*group.Models.Length,baselineTicks=control.Ticks,candidateTicks=trial.Ticks,baselineBytes=control.Bytes,candidateBytes=trial.Bytes});
    }
}
if(sink<=0)throw new InvalidDataException("Measurement sink.");
Console.WriteLine("MATH-RS547-OBSERVATION|"+JsonSerializer.Serialize(new{goldens,refusals,negativeControls=3,encodeRefusals=2,frequency=Stopwatch.Frequency,samples,sink}));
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
    qualifiedModels.Add(model);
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
