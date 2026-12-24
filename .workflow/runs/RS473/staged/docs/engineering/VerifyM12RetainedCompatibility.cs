#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

static void Need(bool condition, string message)
{
    if (!condition) throw new InvalidDataException("MATH-RS471: " + message);
}
static string S(JsonNode n,string key) => n[key]?.GetValue<string>() ?? throw new InvalidDataException("Missing " + key);
static int I(JsonNode n,string key) => n[key]?.GetValue<int>() ?? throw new InvalidDataException("Missing " + key);
static JsonObject Pinned(string path)
{
    using var p = new Process { StartInfo = new ProcessStartInfo
    {
        FileName = "git", UseShellExecute = false, RedirectStandardOutput = true,
        RedirectStandardError = true, StandardOutputEncoding = System.Text.Encoding.UTF8
    }};
    p.StartInfo.ArgumentList.Add("show");
    p.StartInfo.ArgumentList.Add("9002ac4f61b343aab8c05f4517fcae2c083b2daf:" + path);
    Need(p.Start(),"Cannot read pinned Git object.");
    var stdout=p.StandardOutput.ReadToEndAsync();
    var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(30000)){p.Kill(entireProcessTree:true);throw new TimeoutException("Git read.");}
    Need(p.ExitCode==0,stderr.GetAwaiter().GetResult());
    var result=JsonNode.Parse(stdout.GetAwaiter().GetResult())!.AsObject();
    Need(JsonNode.DeepEquals(result,JsonNode.Parse(File.ReadAllText(path))),"Pinned evidence drift: "+path);
    return result;
}
static void Hash(string path,string expected)
{
    Need(expected.Length==64 && expected.All(Uri.IsHexDigit),"Invalid digest: "+path);
    using var stream=File.OpenRead(path);
    Need(string.Equals(Convert.ToHexString(SHA256.HashData(stream)),expected,StringComparison.OrdinalIgnoreCase),"Artifact digest mismatch: "+path);
}
if(args is ["--check-exact-replay"]){VerifyExactReplay();return;}
if(args is ["--check-numerical-budgets"]){VerifyNumericalBudgets();return;}
Need(args is ["--check"],"Expected --check.");
var cases=new[]
{
    (Run:"RS456",Attempt:2,Ledger:"m12-multiply-budget-evidence-rs456.json",Workspace:"build/artifacts/m12-multiply-green-543be22fc457",Assembly:"dw.quantities",Passed:12,Prefix:"MATH-RS456-MULTIPLY-GREEN|"),
    (Run:"RS458",Attempt:1,Ledger:"m12-add-budget-evidence-rs458.json",Workspace:"build/artifacts/m12-add-green-35cd48034ff9",Assembly:"dw.quantities",Passed:15,Prefix:"MATH-RS458-ADD-GREEN|"),
    (Run:"RS466",Attempt:1,Ledger:"m12-financial-alias-evidence-rs466.json",Workspace:"build/artifacts/m12-financial-aliases-846f5f87f95b",Assembly:"dw.tools.math.scientific",Passed:160,Prefix:"MATH-RS466-FINANCIAL-ALIASES|"),
    (Run:"RS467",Attempt:1,Ledger:"m12-scientific-aggregate-alias-evidence-rs467.json",Workspace:"build/artifacts/m12-scientific-aggregate-aliases-8ebac69fbbf2",Assembly:"dw.tools.math.scientific",Passed:142,Prefix:"MATH-RS467-SCIENTIFIC-AGGREGATE-ALIASES|")
};
int identities=0,resultsTotal=0;
foreach(var item in cases)
{
    var ledger=Pinned("docs/engineering/"+item.Ledger);
    string receiptPath=".aura/workflow/reports/"+item.Run+"/attempt-"+item.Attempt.ToString("D3",System.Globalization.CultureInfo.InvariantCulture)+".json";
    var receipt=Pinned(receiptPath);
    Need(S(ledger,"reportPath")==receiptPath && S(ledger,"workspace")==item.Workspace &&
        I(ledger,"attempt")==item.Attempt && I(ledger,"passed")==item.Passed &&
        S(receipt,"runId")==item.Run && I(receipt,"attempt")==item.Attempt && S(receipt,"outcome")=="succeeded" &&
        S(receipt["executor"]!,"toolVersion")=="0.1.82" && receipt["boundaryViolations"]!.AsArray().Count==0 &&
        I(receipt["priorInvocationFailures"]!,"count")==item.Attempt-1 &&
        receipt["priorInvocationFailures"]!["firstPassSucceeded"]!.GetValue<bool>()==(item.Attempt==1),"Receipt lineage: "+item.Run);
    var result=receipt["validations"]!.AsArray().Select(x=>x!).Single(x=>S(x,"Id")==S(ledger,"validationId"));
    Need(I(result,"ExitCode")==0 && !result["TimedOut"]!.GetValue<bool>() && !result["Cancelled"]!.GetValue<bool>(),"Focused result: "+item.Run);
    var marker=S(result,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries)
        .Select(x=>x.TrimEnd('\r')).Single(x=>x.StartsWith(item.Prefix,StringComparison.Ordinal));
    Need(ledger["markers"]!.AsArray().Any(x=>x!.GetValue<string>()==marker) &&
        marker.EndsWith("|lockedRestore=true|audit=true|publication=false|PASS",StringComparison.Ordinal),"Receipt marker: "+item.Run);
    var fields=marker.Split('|').Skip(1).Where(x=>x.Contains('=')).Select(x=>x.Split('=',2))
        .ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
    foreach(var key in new[]{"workspace","dllSha256","testDllSha256","trxSha256"})
        Need(fields[key]==S(ledger,key),"Ledger/receipt mismatch: "+key);
    Need(fields["passed"]==item.Passed.ToString(System.Globalization.CultureInfo.InvariantCulture),"Receipt test count.");
    var build=Path.Combine(item.Workspace,"build","artifacts","bin");
    var testName=item.Assembly+".tests";
    var productDir=Path.Combine(build,item.Assembly,"Release","net11.0");
    var testDir=Path.Combine(build,testName,"Release","net11.0");
    var trxPath=Path.Combine(item.Workspace,"test-results","focused.trx");
    Hash(Path.Combine(productDir,item.Assembly+".dll"),S(ledger,"dllSha256"));
    Hash(Path.Combine(testDir,item.Assembly+".dll"),S(ledger,"dllSha256"));
    Hash(Path.Combine(testDir,testName+".dll"),S(ledger,"testDllSha256"));
    Hash(trxPath,S(ledger,"trxSha256"));
    using var reader=XmlReader.Create(trxPath,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null});
    var trx=XDocument.Load(reader);
    var counters=trx.Descendants().Single(x=>x.Name.LocalName=="Counters");
    var results=trx.Descendants().Where(x=>x.Name.LocalName=="UnitTestResult").ToArray();
    var ids=results.Select(x=>(string?)x.Attribute("testId")).ToArray();
    Need(new[]{"total","executed","passed"}.All(key=>(int?)counters.Attribute(key)==item.Passed) &&
        (int?)counters.Attribute("failed")==0 && results.Length==item.Passed &&
        ids.All(id=>!string.IsNullOrWhiteSpace(id)) && ids.Distinct(StringComparer.OrdinalIgnoreCase).Count()==item.Passed &&
        results.All(x=>(string?)x.Attribute("outcome")=="Passed"),"TRX roster: "+item.Run);
    identities+=4;resultsTotal+=results.Length;
    Console.WriteLine($"MATH-RS471-RETAINED|run={item.Run}|attempt={item.Attempt}|identities=4|recordedPassed={results.Length}|PASS");
}
Need(identities==16 && resultsTotal==329,"Retained totals.");
Console.WriteLine($"MATH-RS471-ARTIFACTS|workspaces={cases.Length}|identities={identities}|recordedPassed={resultsTotal}|rebuild=false|publication=false|PASS");

static void VerifyExactReplay()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    static string Digest(string value)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    static string Ratio(BigInteger n,BigInteger d)
    {
        if(d.Sign<0){n=-n;d=-d;}
        var gcd=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d);
        return (n/gcd).ToString(CultureInfo.InvariantCulture)+"/"+(d/gcd).ToString(CultureInfo.InvariantCulture);
    }
    var exact=Markers("RS459","m12-quantities-compatibility-evidence-rs459.json","math-rs459-quantities-compatibility-focused",2);
    var rationalCases=new[]{"normalize="+Ratio(6,-8),"zero="+Ratio(0,1),"add="+Ratio(5+7,7*5),
        "cancel="+Ratio(1-1,7),"multiply="+Ratio(1*1,7*7),"subtract="+Ratio(5*4-1*6,6*4),
        "divide="+Ratio(-2*5,3*4),"divide-zero=DivideByZeroException"};
    var surface=Fields(exact[0]);var replay=Fields(exact[1]);
    Need(surface["types"]=="19" && surface["entries"]=="225" && surface["differences"]=="0" && surface["completeApi"]=="false" &&
        surface["sha256"]==S(Pinned("docs/engineering/m12-quantities-compatibility-evidence-rs459.json"),"surfaceSha256"),"Recorded surface identity.");
    Need(replay["cases"]=="8" && replay["sha256"]==Digest(string.Join("\n",rationalCases)) && replay["oracle"]=="true","Independent rational reference fingerprint.");
    var ir=Markers("RS460","m12-ir-replay-evidence-rs460.json","math-rs460-ir-replay-compatibility-focused",7);
    (string Name,string Json)[] fixtures=[
        ("rational","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"exact\",\"numerator\":\"-3\",\"denominator\":\"4\"}}"),
        ("negative-zero","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"binary64\",\"bits\":\"8000000000000000\"}}"),
        ("temperature","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"quantity\",\"value\":{\"kind\":\"exact\",\"numerator\":\"5463\",\"denominator\":\"20\"},\"unit\":\"si.kelvin\",\"system\":\"Si\",\"dimensions\":[0,0,0,0,1,0,0,0],\"temperature\":\"Absolute\"}}"),
        ("scope","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"symbol\",\"identity\":\"bound:scope-a:0\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":\"scope-a\",\"slot\":0}]}}"),
        ("restriction","{\"version\":\"math-ir/1\",\"root\":{\"kind\":\"restricted\",\"expression\":{\"kind\":\"apply\",\"operator\":\"Add\",\"arguments\":[{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},{\"kind\":\"exact\",\"numerator\":\"1\",\"denominator\":\"1\"}]},\"assumptions\":[{\"symbol\":{\"kind\":\"symbol\",\"identity\":\"free:x\",\"label\":\"x\",\"domain\":\"Real\",\"scope\":null,\"slot\":-1},\"relation\":\"NotEqual\",\"right\":{\"kind\":\"exact\",\"numerator\":\"0\",\"denominator\":\"1\"}}]}}")
    ];
    static void WriteSemantic(Utf8JsonWriter writer,JsonElement element)
    {
        if(element.ValueKind==JsonValueKind.Object)
        {
            writer.WriteStartObject();
            bool symbol=element.TryGetProperty("kind",out var kind) && kind.GetString()=="symbol";
            foreach(var property in element.EnumerateObject())
            {
                if(symbol && property.Name=="label")continue;
                writer.WritePropertyName(property.Name);WriteSemantic(writer,property.Value);
            }
            writer.WriteEndObject();
        }
        else if(element.ValueKind==JsonValueKind.Array)
        {
            writer.WriteStartArray();
            foreach(var child in element.EnumerateArray())WriteSemantic(writer,child);
            writer.WriteEndArray();
        }
        else element.WriteTo(writer);
    }
    static string SemanticJson(string json)
    {
        using var parsed=JsonDocument.Parse(json);
        using var stream=new MemoryStream();
        using(var writer=new Utf8JsonWriter(stream)){WriteSemantic(writer,parsed.RootElement);writer.Flush();}
        return Encoding.UTF8.GetString(stream.ToArray());
    }
    static string IrHash(string domain,string json)=>Digest("math-ir/1-sha256\n"+domain+"\n"+json);
    foreach(var fixture in fixtures)
    {
        var entry=Fields(ir.Single(x=>x.StartsWith("MATH-RS460-IR-GOLDEN|case="+fixture.Name+"|",StringComparison.Ordinal)));
        Need(entry["semantic"]==IrHash("semantic-structural",SemanticJson(fixture.Json)) &&
            entry["presentation"]==IrHash("presentation",fixture.Json),"Independent IR digest: "+fixture.Name);
    }
    var scope=fixtures.Single(x=>x.Name=="scope").Json;
    var relabelled=scope.Replace("\"label\":\"x\"","\"label\":\"renamed\"",StringComparison.Ordinal);
    Need(relabelled!=scope && IrHash("semantic-structural",SemanticJson(relabelled))==IrHash("semantic-structural",SemanticJson(scope)) &&
        IrHash("presentation",relabelled)!=IrHash("presentation",scope),"Passive label control.");
    var keys=Fields(ir.Single(x=>x.StartsWith("MATH-RS460-REPLAY-GOLDEN|",StringComparison.Ordinal)));
    string[] digests=[keys["base"],keys["catalog"],keys["amount"]];
    Need(digests.All(x=>x.Length==64 && x.All(Uri.IsHexDigit)) && digests.Distinct(StringComparer.Ordinal).Count()==3 &&
        keys["values"]==string.Join(",",new[]{5*60/2,5*60/2,6*60/2}) && keys["cacheHit"]=="true","Recorded replay keys and independent values.");
    var summary=Fields(ir.Single(x=>x.StartsWith("MATH-RS460-IR-REPLAY|",StringComparison.Ordinal)));
    Need(summary["contexts"]=="2" && summary["irFixtures"]=="5" && summary["irRefusals"]=="3" &&
        summary["replayKeys"]=="3" && summary["cacheHit"]=="true" && summary["differences"]=="0","Recorded replay boundary.");
    Console.WriteLine("MATH-RS472-EXACT-REPLAY|rationalCases=8|irDigests=10|recordedReplayKeys=3|independentReplayValues=3|labelControls=1|surfaceEntriesRecorded=225|keyReconstruction=false|productReplay=false|publication=false|PASS");
}

static Dictionary<string,string> Fields(string marker)=>marker.Split('|').Skip(1).Where(x=>x.Contains('='))
    .Select(x=>x.Split('=',2)).ToDictionary(x=>x[0],x=>x[1],StringComparer.Ordinal);
static string[] Markers(string run,string ledgerName,string validation,int count)
{
    string path=".aura/workflow/reports/"+run+"/attempt-001.json";
    var ledger=Pinned("docs/engineering/"+ledgerName);
    var report=Pinned(path);
    Need(S(ledger,"reportPath")==path && S(ledger,"validationId")==validation &&
        S(report,"runId")==run && I(report,"attempt")==1 && S(report,"outcome")=="succeeded" &&
        S(report["executor"]!,"toolVersion")=="0.1.82" &&
        I(report["priorInvocationFailures"]!,"count")==0 &&
        report["priorInvocationFailures"]!["firstPassSucceeded"]!.GetValue<bool>() &&
        report["boundaryViolations"]!.AsArray().Count==0,"Receipt lineage: "+run);
    var result=report["validations"]!.AsArray().Select(x=>x!).Single(x=>S(x,"Id")==validation);
    Need(I(result,"ExitCode")==0 && !result["TimedOut"]!.GetValue<bool>() && !result["Cancelled"]!.GetValue<bool>(),"Focused result: "+run);
    var actual=S(result,"StandardOutput").Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r'))
        .Where(x=>x.StartsWith("MATH-"+run+"-",StringComparison.Ordinal)).ToArray();
    Need(actual.Length==count && actual.SequenceEqual(ledger["markers"]!.AsArray().Select(x=>x!.GetValue<string>()),StringComparer.Ordinal) &&
        actual.All(x=>x.EndsWith("|PASS",StringComparison.Ordinal)),"Marker roster: "+run);
    return actual;
}

static void VerifyNumericalBudgets()
{
    CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
    static (BigInteger N,BigInteger D) ParseRatio(string value)
    {
        var parts=value.Split('/');
        Need(parts.Length==2,"Ratio syntax.");
        var n=BigInteger.Parse(parts[0],CultureInfo.InvariantCulture);
        var d=BigInteger.Parse(parts[1],CultureInfo.InvariantCulture);
        Need(n>=0 && d>0,"Nonnegative error ratio.");
        return (n,d);
    }
    static bool Within((BigInteger N,BigInteger D) error,int power)=>
        power>=0?error.N<=(error.D<<power):(error.N<<-power)<=error.D;
    static int Int(Dictionary<string,string> fields,string name)=>int.Parse(fields[name],CultureInfo.InvariantCulture);
    static int Compare((BigInteger N,BigInteger D) a,(BigInteger N,BigInteger D) b)=>(a.N*b.D).CompareTo(b.N*a.D);
    static (BigInteger N,BigInteger D) Decode(ulong bits)
    {
        int exponent=(int)((bits>>52)&2047);
        Need(exponent!=2047,"Nonfinite recorded bits.");
        BigInteger mantissa=bits&0x000fffffffffffffUL;
        if(exponent!=0)mantissa+=BigInteger.One<<52;
        if((bits>>63)!=0)mantissa=-mantissa;
        int power=exponent==0?-1074:exponent-1075;
        return power>=0?(mantissa<<power,BigInteger.One):(mantissa,BigInteger.One<<-power);
    }
    static (BigInteger N,BigInteger D) Distance(BigInteger n,BigInteger d,(BigInteger N,BigInteger D) value)=>
        (BigInteger.Abs(n*value.D-value.N*d),d*value.D);
    Need(Within((1,8),-3) && !Within((2,8),-3),"Inclusive/error rejection controls.");
    var streaming=Markers("RS461","m12-streaming-budget-evidence-rs461.json","math-rs461-streaming-budget-focused",10);
    var streamKeys=new HashSet<(long,int)>();
    int streamingChecks=0;
    foreach(var line in streaming.Where(x=>x.StartsWith("MATH-RS461-STREAMING-ERROR|",StringComparison.Ordinal)))
    {
        var f=Fields(line);
        long origin=long.Parse(f["origin"],CultureInfo.InvariantCulture);
        int scale=Int(f,"scalePower");
        Need((origin==0 || origin==1L<<40 || origin==-(1L<<40)) && scale is -10 or 0 or 10 &&
            streamKeys.Add((origin,scale)),"Streaming fixture roster.");
        int meanPower=origin==0?scale-40:Math.Max(-12,scale-40);
        int variancePower=2*scale-38;
        Need(Int(f,"meanBoundPower")==meanPower && Int(f,"varianceBoundPower")==variancePower &&
            Within(ParseRatio(f["meanError"]),meanPower) && Within(ParseRatio(f["populationError"]),variancePower) &&
            Within(ParseRatio(f["sampleError"]),variancePower),"Streaming exact bound.");
        streamingChecks+=3;
    }
    var streamSummary=Fields(streaming.Single(x=>x.StartsWith("MATH-RS461-STREAMING-BUDGET|",StringComparison.Ordinal)));
    Need(streamKeys.Count==9 && streamingChecks==27 && Int(streamSummary,"sequences")==9 &&
        Int(streamSummary,"observations")==2313 && Int(streamSummary,"errorChecks")==27 &&
        Int(streamSummary,"checkpointComparisons")==9 && Int(streamSummary,"addRefusals")==6 &&
        Int(streamSummary,"constructorRefusals")==2,"Streaming recorded controls.");
    var conversion=Markers("RS462","m12-binary64-conversion-evidence-rs462.json","math-rs462-binary64-conversion-budget-focused",31);
    var one=BigInteger.One;
    var max=((one<<53)-one)<<971;
    (string Name,BigInteger N,BigInteger D)[] inputs=[
        ("zero",0,1),
        ("half",1,2),
        ("negative-half",-1,2),
        ("tenth",1,10),
        ("third",1,3),
        ("negative-third",-1,3),
        ("tie-lower",(one<<53)+1,1),
        ("tie-upper",(one<<53)+3,1),
        ("negative-tie",-((one<<53)+1),1),
        ("min-subnormal",1,one<<1074),
        ("negative-min-subnormal",-1,one<<1074),
        ("subnormal-tie-upper",3,one<<1075),
        ("subnormal-tie-lower",5,one<<1075),
        ("normal-transition",(one<<53)-1,one<<1075),
        ("max-finite",max,1),
        ("below-overflow-tie",max+(one<<969),1),
        ("min-normal",1,one<<1022),
        ("below-one-midpoint",(one<<54)+1,one<<54),
        ("above-one-midpoint",(one<<54)+3,one<<54),
        ("operand-4096-bit-ratio",(one<<4095)+1,one<<4095)
    ];
    var scalarRows=conversion.Where(x=>x.StartsWith("MATH-RS462-SCALAR|",StringComparison.Ordinal)).Select(Fields).ToArray();
    Need(scalarRows.Length==inputs.Length,"Scalar roster.");
    foreach(var input in inputs)
    {
        var f=scalarRows.Single(x=>x["case"]==input.Name);
        ulong bits=ulong.Parse(f["bits"],NumberStyles.HexNumber,CultureInfo.InvariantCulture);
        var actual=Decode(bits);
        var distance=Distance(input.N,input.D,actual);
        var observed=ParseRatio(f["error"]);
        Need(Compare(distance,observed)==0 && f["status"]==(distance.N.IsZero?"Exact":"Rounded"),"Scalar absolute error: "+input.Name);
        ulong magnitude=bits&0x7fffffffffffffffUL;
        if(magnitude==0){Need(input.N.IsZero && bits==0,"Exact zero.");continue;}
        Need((bits>>63)==(input.N.Sign<0?1UL:0UL),"Scalar sign.");
        var lower=Decode(magnitude-1);
        var upper=magnitude==0x7fefffffffffffffUL?(one<<1024,one):Decode(magnitude+1);
        int lo=Compare(distance,Distance(BigInteger.Abs(input.N),input.D,lower));
        int hi=Compare(distance,Distance(BigInteger.Abs(input.N),input.D,upper));
        Need(lo<=0 && hi<=0 && ((lo<0 && hi<0)||(magnitude&1UL)==0),"Nearest-even: "+input.Name);
    }
    (string Name,string Status)[] refused=[
        ("positive-half-subnormal","Underflow"),("negative-half-subnormal","Underflow"),
        ("below-half-subnormal","Underflow"),("overflow","Overflow"),("overflow-tie","Overflow"),
        ("numerator-budget","BudgetExceeded"),("denominator-budget","BudgetExceeded"),
        ("admitted-large-numerator","Overflow"),("admitted-large-denominator","Underflow")];
    var refusalRows=conversion.Where(x=>x.StartsWith("MATH-RS462-REFUSAL|",StringComparison.Ordinal)).Select(Fields).ToArray();
    Need(refusalRows.Length==refused.Length,"Conversion refusal roster.");
    foreach(var refusal in refused)
    {
        var f=refusalRows.Single(x=>x["case"]==refusal.Name);
        Need(f["status"]==refusal.Status && f["value"]=="false" && f["error"]=="false","Recorded conversion refusal: "+refusal.Name);
    }
    var matrix=Fields(conversion.Single(x=>x.StartsWith("MATH-RS462-MATRIX|",StringComparison.Ordinal)));
    var conversionSummary=Fields(conversion.Single(x=>x.StartsWith("MATH-RS462-BINARY64-BUDGET|",StringComparison.Ordinal)));
    var thirdError=Distance(1,3,Decode(0x3fd5555555555555UL));
    Need(Int(matrix,"exactSuccess")==1 && Int(matrix,"roundedSuccess")==1 && Int(matrix,"atomicRefusals")==2 &&
        Int(matrix,"roundedElements")==2 && Compare(ParseRatio(matrix["maxError"]),thirdError)==0 &&
        Int(conversionSummary,"finiteCases")==20 && Int(conversionSummary,"typedRefusals")==9 && Int(conversionSummary,"matrixCases")==4,"Matrix controls.");
    var linear=Markers("RS463","m12-linear-algebra-budget-evidence-rs463.json","math-rs463-linear-algebra-budget-focused",17);
    var linearKeys=new HashSet<(string,string,int)>();
    int linearChecks=0,solveCount=0,qrCount=0,spectrumCount=0;
    foreach(var line in linear)
    {
        var kind=line.Split('|')[0];
        string[] names=kind switch
        {
            "MATH-RS463-SOLVE-LU"=>["forward","residual","reportedAbsolute","reportedRelative","reconstruction"],
            "MATH-RS463-QR"=>["reconstruction","orthogonality"],
            "MATH-RS463-SPECTRUM"=>["largest","smallest","ratio"],
            _=>[]
        };
        if(names.Length==0)continue;
        var f=Fields(line);
        int scale=Int(f,"scalePower");
        Need(scale is -100 or 0 or 100 && linearKeys.Add((kind,f.GetValueOrDefault("case","spectrum"),scale)) &&
            Int(f,"boundPower")==-40 && names.All(name=>Within(ParseRatio(f[name]),-40)),"Linear exact error bound.");
        linearChecks+=names.Length;
        if(kind=="MATH-RS463-SOLVE-LU")solveCount++;
        else if(kind=="MATH-RS463-QR")qrCount++;
        else spectrumCount++;
    }
    var linearRefusals=Fields(linear.Single(x=>x.StartsWith("MATH-RS463-REFUSALS|",StringComparison.Ordinal)));
    var linearSummary=Fields(linear.Single(x=>x.StartsWith("MATH-RS463-LINEAR-BUDGET|",StringComparison.Ordinal)));
    Need(solveCount==6 && qrCount==6 && spectrumCount==3 && linearChecks==51 &&
        Int(linearRefusals,"typed")==8 && Int(linearRefusals,"exceptions")==3 && Int(linearRefusals,"thresholdControls")==2 &&
        linearRefusals["noPartial"]=="true" && Int(linearSummary,"solveCases")==6 && Int(linearSummary,"luCases")==6 &&
        Int(linearSummary,"qrCases")==6 && Int(linearSummary,"spectrumCases")==3 &&
        Int(linearSummary,"typedRefusals")==8 && Int(linearSummary,"exceptionRefusals")==3 &&
        Int(linearSummary,"thresholdControls")==2,"Linear recorded controls.");
    Console.WriteLine("MATH-RS473-NUMERICAL-BUDGETS|streamingErrors=27|linearErrors=51|scalarErrors=20|recordedConversionRefusals=9|recordedMatrixControls=4|recordedStreamingRefusals=8|recordedLinearRefusals=11|recordedThresholdControls=2|boundaryControls=2|productReplay=false|publication=false|PASS");
}
