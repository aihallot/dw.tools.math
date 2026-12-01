using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dw.Tools.Math.Ir;
using dw.quantities;

if(args.Length!=1)throw new ArgumentException("Expected launch ordinal.");
int launch=int.Parse(args[0],CultureInfo.InvariantCulture);
var cases=new List<(string Name,string Json,IrScalar Record,Scalar Union)>();
var protocol=JsonNode.Parse(File.ReadAllText("corpus.json"))!;
foreach(var row in protocol["goldens"]!.AsArray())
{
    string json=row!["json"]!.GetValue<string>();
    var scalar=JsonNode.Parse(json)!["root"]!;
    string kind=scalar["kind"]!.GetValue<string>();
    if(kind is not ("exact" or "binary64"))continue;
    var record=(IrScalar)IrCanonicalJsonCodec.Decode(json);
    Scalar candidate=record switch
    {
        IrExactScalar e=>new Exact(e.Value),
        IrFiniteBinary64Scalar b=>Binary.Create(b.Value),
        _=>throw new InvalidDataException("Unexpected record.")
    };
    string name=row["name"]!.GetValue<string>();
    string actual=Encode(candidate);
    if(actual!=json || IrCanonicalJsonCodec.Encode(record)!=json ||
        Digest("semantic-structural",actual)!=IrCanonicalHashes.SemanticStructuralSha256(record) ||
        Digest("presentation",actual)!=IrCanonicalHashes.PresentationSha256(record))
        throw new InvalidDataException("Scalar compatibility "+name);
    cases.Add((name,json,record,candidate));
}
if(cases.Count!=10)throw new InvalidDataException("Scalar roster.");
Reject<ArgumentOutOfRangeException>(()=>Binary.Create(double.NaN));
Reject<ArgumentOutOfRangeException>(()=>Binary.Create(double.PositiveInfinity));
Reject<ArgumentOutOfRangeException>(()=>Binary.Create(double.NegativeInfinity));
Reject<InvalidDataException>(()=>Encode(default));
var samples=new List<object>();
const int operations=2000;
foreach(var workload in new[]{"construct","dispatch","encode"})
{
    long Batch(bool candidate,int count)
    {
        long checksum=0;
        for(int i=0;i<count;i++)
        {
            var item=cases[i%cases.Count];
            if(workload=="construct")
            {
                if(candidate)
                {
                    Scalar value=item.Record switch
                    {
                        IrExactScalar e=>new Exact(e.Value),
                        IrFiniteBinary64Scalar b=>Binary.Create(b.Value),
                        _=>throw new InvalidDataException()
                    };
                    checksum=unchecked(checksum+UnionWord(value));
                }
                else
                {
                    IrScalar value=item.Record switch
                    {
                        IrExactScalar e=>new IrExactScalar(e.Value),
                        IrFiniteBinary64Scalar b=>IrFiniteBinary64Scalar.FromDouble(b.Value),
                        _=>throw new InvalidDataException()
                    };
                    checksum=unchecked(checksum+RecordWord(value));
                }
            }
            else if(workload=="dispatch")checksum=unchecked(checksum+(candidate?UnionWord(item.Union):RecordWord(item.Record)));
            else checksum=unchecked(checksum+(candidate?Encode(item.Union):IrCanonicalJsonCodec.Encode(item.Record)).Length);
        }
        return checksum;
    }
    long expected=Batch(false,operations);
    if(Batch(true,operations)!=expected)throw new InvalidDataException("Workload parity.");
    for(int warm=0;warm<3;warm++){_=Batch(false,operations);_=Batch(true,operations);}
    for(int batch=0;batch<7;batch++)
    {
        foreach(bool candidate in (launch+batch)%2==0?new[]{false,true}:new[]{true,false})
        {
            long before=GC.GetAllocatedBytesForCurrentThread();
            long start=Stopwatch.GetTimestamp();
            long checksum=Batch(candidate,operations);
            long ticks=Stopwatch.GetTimestamp()-start;
            long allocated=GC.GetAllocatedBytesForCurrentThread()-before;
            if(checksum!=expected || ticks<=0 || allocated<0)throw new InvalidDataException("Measurement integrity.");
            samples.Add(new{workload,batch,variant=candidate?"union":"record",operations,ticks,allocated,checksum});
        }
    }
}
Console.WriteLine("MATH-RS541-OBSERVATION|"+JsonSerializer.Serialize(new{launch,scalarCases=10,refusals=4,frequency=Stopwatch.Frequency,
    cases=cases.Select(x=>new{name=x.Name,json=x.Json,semantic=Digest("semantic-structural",x.Json),presentation=Digest("presentation",x.Json)}),samples}));
static string Digest(string domain,string json)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("math-ir/1-sha256\n"+domain+"\n"+json)));
static long RecordWord(IrScalar value)=>value switch
{
    IrExactScalar e=>e.Value.Numerator.Sign,
    IrFiniteBinary64Scalar b=>b.Ieee754Bits,
    _=>throw new InvalidDataException()
};
static long UnionWord(Scalar value)=>value switch
{
    Exact e=>e.Value.Numerator.Sign,
    Binary b=>b.Bits,
    _=>throw new InvalidDataException()
};
static string Encode(Scalar value)
{
    JsonObject node=value switch
    {
        Exact e=>new JsonObject{["kind"]="exact",["numerator"]=e.Value.Numerator.ToString(CultureInfo.InvariantCulture),
            ["denominator"]=e.Value.Denominator.ToString(CultureInfo.InvariantCulture)},
        Binary b=>new JsonObject{["kind"]="binary64",["bits"]=unchecked((ulong)b.Bits).ToString("x16",CultureInfo.InvariantCulture)},
        _=>throw new InvalidDataException("Uninitialized scalar.")
    };
    return new JsonObject{["version"]="math-ir/1",["root"]=node}.ToJsonString();
}
static void Reject<T>(Action action) where T:Exception
{
    try{action();}catch(T){return;}
    throw new InvalidDataException("Expected refusal "+typeof(T).Name);
}
internal union Scalar(Exact,Binary);
internal sealed record Exact(ExactRational Value);
internal sealed record Binary
{
    private Binary(long bits)=>Bits=bits;
    public long Bits{get;}
    public static Binary Create(double value)
    {
        if(!double.IsFinite(value))throw new ArgumentOutOfRangeException(nameof(value));
        return new(BitConverter.DoubleToInt64Bits(value));
    }
}
