using System.Globalization;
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
    string json=(string?)row["json"]??(name switch
    {
        "oversized-numeral"=>"{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\""+new string('1',1025)+"\",\"denominator\":\"1\"}}",
        "oversized-json"=>new string(' ',IrCanonicalJsonCodec.MaximumJsonCharacters+1),
        _=>throw new InvalidDataException("Unknown refusal.")
    });
    if(name=="oversized-json")json="x"+json;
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
Console.WriteLine("MATH-RS543-OBSERVATION|"+JsonSerializer.Serialize(new{goldens,refusals,negativeControls=3}));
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
static string EncodeCandidate(IrNode node)
{
    ArgumentNullException.ThrowIfNull(node);
    IrGraphLimits.Validate(node);
    // Keep the existing canonical projection and guard. This probe changes only the
    // envelope serialization mechanism, not the mathematical model or decoder.
    var canonical=IrCanonicalJsonCodec.Encode(node);
    using var document=JsonDocument.Parse(canonical);
    var envelope=new WireEnvelope("math-ir/1",document.RootElement.GetProperty("root").Clone());
    string result=JsonSerializer.Serialize(envelope,ProbeContext.Default.WireEnvelope);
    if(result.Length>IrCanonicalJsonCodec.MaximumJsonCharacters)throw new ArgumentOutOfRangeException(nameof(node));
    return result;
}
static IrNode DecodeCandidate(string json)
{
    // Do not let generated deserialization bypass the existing shape/restriction checks.
    var admitted=IrCanonicalJsonCodec.Decode(json);
    var envelope=JsonSerializer.Deserialize(json,ProbeContext.Default.WireEnvelope)
        ??throw new FormatException("Missing envelope.");
    if(envelope.Version!="math-ir/1")throw new NotSupportedException();
    return admitted;
}
static string Digest(string domain,string json)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json)));
static void NeedEqual(string actual,string expected)
{
    if(!string.Equals(actual,expected,StringComparison.Ordinal))throw new InvalidDataException("Canonical mismatch.");
}
static void CheckRefusal(Action action,string expected,string? parameter)
{
    try{action();}catch(Exception error)
    {
        if(error.GetType().Name==expected && (parameter is null || error is ArgumentException a && a.ParamName==parameter))return;
        throw new InvalidDataException("Wrong refusal: "+error.GetType().Name,error);
    }
    throw new InvalidDataException("Missing refusal.");
}
static void Reject(Action action)
{
    try{action();}catch(InvalidDataException){return;}
    throw new InvalidDataException("Negative control accepted.");
}
internal sealed record WireEnvelope(
    [property:JsonPropertyName("version"),JsonPropertyOrder(0)] string Version,
    [property:JsonPropertyName("root"),JsonPropertyOrder(1)] JsonElement Root);
[JsonSerializable(typeof(WireEnvelope))]
internal partial class ProbeContext:JsonSerializerContext {}
