#:property PublishAot=false
using System.Numerics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
var repo=Path.GetFullPath(".");
using var pinDocument=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-pinned-assembly-evidence-rs440.json"));
using var ledgerDocument=JsonDocument.Parse(File.ReadAllText("docs/engineering/m12-multiply-budget-evidence-rs456.json"));
var pin=pinDocument.RootElement;
var ledger=ledgerDocument.RootElement;
Need(Text(ledger,"sourceResultCommit")=="c5841bc8e10b1f90ec99ff7bef48c172cffd2220" && Text(ledger,"workspace")=="build/artifacts/m12-multiply-green-543be22fc457","RS456 identity.");
Need(Text(pin,"sourceCommit")=="155d0d9aa2c3b2237c5a2b30e44a504a710cc366" &&
    Text(pin,"workspace")=="build/artifacts/m12-rs440-f592afe88f61","RS440 identity.");
var historicalRoot=Path.Combine(repo,Text(pin,"workspace"));
var currentRoot=Path.Combine(repo,Text(ledger,"workspace"));
var historical=new Dictionary<string,string>(StringComparer.Ordinal);
void Preserve(string path,string expected)
{
    Need(Hash(path)==expected,"Retained artifact drift: "+path);
    historical.Add(path,expected);
}
var snapshot=Path.Combine(historicalRoot,"source-snapshot.json");
Preserve(snapshot,Text(pin,"sourceSnapshotSha256"));
Preserve(Path.Combine(historicalRoot,"assembly-identities.json"),Text(pin,"identityReportSha256"));
using var snapshotDocument=JsonDocument.Parse(File.ReadAllText(snapshot));
var inputs=snapshotDocument.RootElement.GetProperty("inputs").EnumerateObject()
    .ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
Need(inputs.Count==294 && inputs.Keys.All(x=>!Path.IsPathRooted(x) &&
    !x.Contains('\\') && !x.Contains(':') && !x.Split('/').Any(p=>p is "" or "." or "..")),"Source roster.");
var delta=ledger.GetProperty("sourceDeltas").EnumerateArray().ToDictionary(x=>Text(x,"path"),StringComparer.Ordinal);
Need(delta.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(new[]{"src/projects/dw.quantities/ExactRationalBudget.cs",
    "tests/projects/dw.quantities.tests/M1W01C01BudgetTests.cs"}),"Exact delta roster.");
void CheckInputs()
{
    foreach(var (path,oldHash) in inputs)
    {
        var currentHash=oldHash;
        if(delta.TryGetValue(path,out var row))
        {
            Need(Text(row,"oldSha256")==oldHash,"Delta origin: "+path);
            currentHash=Text(row,"currentSha256");
            Need(currentHash!=oldHash,"Delta unchanged.");
        }
        Need(Hash(Path.Combine(historicalRoot,path))==oldHash &&
            Hash(Path.Combine(repo,path))==currentHash &&
            Hash(Path.Combine(currentRoot,path))==currentHash,"Pinned input drift: "+path);
    }
    Need(historical.All(x=>Hash(x.Key)==x.Value),"Retained artifact changed.");
}
foreach(var row in pin.GetProperty("assemblies").EnumerateArray().Where(x=>Text(x,"assemblyName") is "dw.quantities" or "dw.tools.math.statistics"))
{
    Preserve(Path.Combine(historicalRoot,Text(row,"targetPath")),Text(row,"sha256"));
    Preserve(Path.Combine(historicalRoot,"build","artifacts","obj",Text(row,"assemblyName"),"project.assets.json"),Text(row,"assetsSha256"));
}
foreach(var (path,name) in new[]{("docs/engineering/m12-benchmark-measurement-evidence-rs449.json","measurement-report.json"),
    ("docs/engineering/m12-benchmark-coverage-evidence-rs450.json","coverage-observation.json")})
{
    using var doc=JsonDocument.Parse(File.ReadAllText(path));
    Preserve(Path.Combine(repo,Text(doc.RootElement,"workspace"),name),Text(doc.RootElement,"reportSha256"));
}
var dll=Path.Combine(currentRoot,"build","artifacts","bin","dw.quantities","Release","net11.0","dw.quantities.dll");
var testDir=Path.Combine(currentRoot,"build","artifacts","bin","dw.quantities.tests","Release","net11.0");
Preserve(dll,Text(ledger,"dllSha256"));
Preserve(Path.Combine(testDir,"dw.quantities.dll"),Text(ledger,"dllSha256"));
Preserve(Path.Combine(testDir,"dw.quantities.tests.dll"),Text(ledger,"testDllSha256"));
Preserve(Path.Combine(currentRoot,"test-results","focused.trx"),Text(ledger,"trxSha256"));
Need(historical.Count==12,"Artifact roster.");
CheckInputs();

// Load the exact already qualified BCL-only Quantities assembly. No restore,
// rebuild, test replay or write to the retained workspace is necessary.
var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(dll));
Need(Hash(assembly.Location)==Text(ledger,"dllSha256"),"Loaded binary identity.");
var rational=assembly.GetType("dw.quantities.ExactRational",throwOnError:true)!;
var policy=assembly.GetType("dw.quantities.ExactRationalBudget",throwOnError:true)!;
var constructor=rational.GetConstructor(new[]{typeof(BigInteger),typeof(BigInteger)}) ??
    throw new InvalidDataException("ExactRational constructor missing.");
var numerator=rational.GetProperty("Numerator") ?? throw new InvalidDataException("Numerator missing.");
var denominator=rational.GetProperty("Denominator") ?? throw new InvalidDataException("Denominator missing.");
var add=policy.GetMethod("Add",new[]{rational,rational,typeof(int)}) ??
    throw new InvalidDataException("Add signature missing.");
var multiply=policy.GetMethod("Multiply",new[]{rational,rational,typeof(int)}) ??
    throw new InvalidDataException("Multiply signature missing.");
Need(add.ReturnType==rational && multiply.ReturnType==rational,"Public result signature.");
object Q(int n,int d)=>constructor.Invoke(new object[]{new BigInteger(n),new BigInteger(d)});
(BigInteger N,BigInteger D) Evaluate(MethodInfo method,object a,object b,int bits)
{
    var result=method.Invoke(null,new object[]{a,b,bits}) ?? throw new InvalidDataException("Null exact result.");
    return ((BigInteger)numerator.GetValue(result)!,(BigInteger)denominator.GetValue(result)!);
}
void Refusal<T>(Action action) where T:Exception
{
    try { action(); }
    catch(TargetInvocationException error) when(error.InnerException?.GetType()==typeof(T)) { return; }
    throw new InvalidDataException("Expected exact refusal: "+typeof(T).Name);
}
void Expect(MethodInfo method,object a,object b,int bits,int n,int d)
{
    var result=Evaluate(method,a,b,bits);
    Need(result.N==n && result.D==d,"Independent exact expectation differs.");
}
void Gap(int leftDenominator,int rightDenominator,int n,int d)
{
    const int bits=5;
    BigInteger bound=(BigInteger.One<<bits)-1;
    BigInteger rawDenominator=new BigInteger(leftDenominator)*rightDenominator;
    BigInteger rawNumerator=leftDenominator+rightDenominator;
    Need(rawDenominator>bound && rawDenominator<=2*bound+1 &&
        leftDenominator<(BigInteger.One<<(bits-1)) && rightDenominator<(BigInteger.One<<(bits-1)) &&
        rawNumerator<=bound,"Independent raw boundary.");
    var gcd=BigInteger.GreatestCommonDivisor(rawNumerator,rawDenominator);
    Need(rawNumerator/gcd==n && rawDenominator/gcd==d,"Independent reduced oracle.");
    Expect(add,Q(1,leftDenominator),Q(1,rightDenominator),bits,n,d);
    Console.WriteLine($"MATH-RS457-ADD-GAP|left=1/{leftDenominator}|right=1/{rightDenominator}|budget=5|rawDenominator={rawDenominator}|result={n}/{d}|expected=refusal|observed=accepted|PASS");
}
Gap(7,5,12,35);
Gap(7,7,2,7);
Expect(add,Q(1,5),Q(1,5),5,2,5);
Expect(add,Q(1,7),Q(1,5),6,12,35);
Expect(add,Q(1,31),Q(0,1),5,1,31);
Refusal<ArithmeticException>(()=>Evaluate(add,Q(1,7),Q(1,7),4));
Refusal<ArithmeticException>(()=>Evaluate(add,Q(1,32),Q(0,1),5));
// Existing conservative sum preflight refuses a 5-bit cross term even
// when signed cancellation would produce zero; this is not the defect.
Refusal<ArithmeticException>(()=>Evaluate(add,Q(17,1),Q(-17,1),5));
Refusal<ArgumentOutOfRangeException>(()=>Evaluate(add,Q(1,1),Q(1,1),1));
// Keep a small direct control for the already qualified Multiply repair.
Refusal<ArithmeticException>(()=>Evaluate(multiply,Q(7,1),Q(7,1),5));
Expect(multiply,Q(5,1),Q(5,1),5,25,1);
CheckInputs();
Console.WriteLine("MATH-RS457-ADD-OBSERVATION|gaps=2|addPositive=3|addRefusals=4|multiplyControls=2|historicalInputs=294|currentChanges=2|artifactHashes=12|dllSha256="+Hash(dll)+"|rebuild=false|sourceMutation=false|publication=false|PASS");

static string Text(JsonElement node,string key)=>node.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing "+key);
static string Hash(string path){using var input=File.OpenRead(path);return Convert.ToHexStringLower(SHA256.HashData(input));}
static void Need(bool condition,string message){if(!condition)throw new InvalidDataException("M12 Add observation: "+message);}
