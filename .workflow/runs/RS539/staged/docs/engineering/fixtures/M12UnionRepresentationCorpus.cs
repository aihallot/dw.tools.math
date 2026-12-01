using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;

var protocol=JsonNode.Parse(File.ReadAllText("corpus.json"))!;
int count=0;
foreach(var row in protocol["goldens"]!.AsArray())
{
    var json=row!["json"]!.GetValue<string>();
    var scalar=JsonNode.Parse(json)!["root"]!;
    string kind=scalar["kind"]!.GetValue<string>();
    if(kind is not ("exact" or "binary64"))continue;
    Scalar candidate=kind=="exact"
        ?new Exact(BigInteger.Parse(scalar["numerator"]!.GetValue<string>(),CultureInfo.InvariantCulture),
            BigInteger.Parse(scalar["denominator"]!.GetValue<string>(),CultureInfo.InvariantCulture))
        :Binary.Create(unchecked((long)ulong.Parse(scalar["bits"]!.GetValue<string>(),NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture)));
    var encoded=new JsonObject{["version"]="math-ir/1",["root"]=Encode(candidate)}.ToJsonString();
    if(encoded!=json)throw new InvalidDataException("Canonical scalar mismatch.");
    count++;
}
if(count!=10)throw new InvalidDataException("Scalar roster.");
Reject(()=>Encode(default));
Reject(()=>Binary.Create(BitConverter.DoubleToInt64Bits(double.NaN)));
Reject(()=>Binary.Create(BitConverter.DoubleToInt64Bits(double.PositiveInfinity)));
Console.WriteLine("MATH-RS539-UNION-CORPUS|scalarCases=10|negativeControls=3|PASS");
static JsonObject Encode(Scalar value)=>value switch
{
    Exact e=>new JsonObject{["kind"]="exact",["numerator"]=e.Numerator.ToString(CultureInfo.InvariantCulture),
        ["denominator"]=e.Denominator.ToString(CultureInfo.InvariantCulture)},
    Binary b=>new JsonObject{["kind"]="binary64",["bits"]=unchecked((ulong)b.Bits).ToString("x16",CultureInfo.InvariantCulture)},
    _=>throw new InvalidDataException("Uninitialized scalar.")
};
static void Reject(Action action)
{
    try{action();}catch(ArgumentOutOfRangeException){return;}catch(InvalidDataException){return;}
    throw new InvalidDataException("Expected refusal.");
}
internal union Scalar(Exact, Binary);
internal sealed record Exact(BigInteger Numerator,BigInteger Denominator);
internal sealed record Binary
{
    private Binary(long bits)=>Bits=bits;
    public long Bits{get;}
    public static Binary Create(long bits)
    {
        if(!double.IsFinite(BitConverter.Int64BitsToDouble(bits)))throw new ArgumentOutOfRangeException(nameof(bits));
        return new(bits);
    }
}
