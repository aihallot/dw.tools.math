#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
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
