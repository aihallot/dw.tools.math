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
