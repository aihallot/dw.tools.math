#:property PublishAot=false
using System.Text.Json;

const string receipt=".aura/workflow/reports/RS635/attempt-001.json";
static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS636: "+detail);
}
static string S(JsonElement row,string key)=>row.GetProperty(key).GetString()??throw new InvalidDataException("Missing "+key);
static JsonElement[] Rows(JsonElement row,string key)=>row.GetProperty(key).EnumerateArray().ToArray();
Need(args is ["--check"],"Expected --check.");
var file=new FileInfo(receipt);
Need(file.Exists&&file.Length>0&&file.Length<=1048576,"bounded retained receipt");
using var document=JsonDocument.Parse(File.ReadAllBytes(receipt));
var report=document.RootElement;
Need(S(report,"runId")=="RS635"&&S(report,"outcome")=="succeeded"&&report.GetProperty("attempt").GetInt32()==1&&
    S(report.GetProperty("executor"),"toolVersion")=="0.1.82"&&
    report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean()&&
    Rows(report,"boundaryViolations").Length==0,"qualified observation receipt");
var validation=Rows(report,"validations").Single();
Need(S(validation,"Id")=="math-rs635-catalog-observation"&&validation.GetProperty("ExitCode").GetInt32()==0,"exact validation");
var lines=S(validation,"StandardOutput").Split('\n').Select(x=>x.Trim()).ToArray();
Need(lines.Count(x=>x=="MATH-RS635-CATALOGUES|strict=14|inherited=58|electrochemical=6|observations=78|distinctOrdinalIds=78|linear=75|affine=3|crossCatalogueTuplePairs=13|semanticEquivalenceQualified=false|PASS")==1&&
    lines.Count(x=>x=="Total tests: 5")==1&&lines.Count(x=>x=="Passed: 5")==1,"retained five tests and catalogue marker");
const string prefix="MATH-RS635-UNIT|";
var units=lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal)).Select(x=>
{
    using var rowDocument=JsonDocument.Parse(x[prefix.Length..]);
    return rowDocument.RootElement.Clone();
}).ToArray();
Need(units.Length==78&&units.Count(x=>S(x,"catalogue")=="strict")==14&&
    units.Count(x=>S(x,"catalogue")=="inherited")==58&&units.Count(x=>S(x,"catalogue")=="electrochemical")==6,
    "retained catalogue rosters");
var byId=units.ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
Need(byId.Count==78&&units.All(x=>Rows(x,"dimensions").Length==8),"exact retained identities");
// These are bounded Math-authored comparison expectations in Math's base
// representation, not a UCUM implementation or a redistributed catalogue.
var expected=new (string Catalogue,string Id,string Symbol,int[] Dimensions,string Scale,string Offset,string Transform)[]
{
    ("electrochemical","si.ampere","A",[0,0,0,1,0,0,0,0],"1","0","Linear"),
    ("electrochemical","si.mole","mol",[0,0,0,0,0,1,0,0],"1","0","Linear"),
    ("electrochemical","si.mole-per-cubic-metre","mol/m³",[-3,0,0,0,0,1,0,0],"1","0","Linear"),
    ("electrochemical","si.ohm","Ω",[2,1,-3,-2,0,0,0,0],"1","0","Linear"),
    ("electrochemical","si.volt","V",[2,1,-3,-1,0,0,0,0],"1","0","Linear"),
    ("electrochemical","si.watt","W",[2,1,-3,0,0,0,0,0],"1","0","Linear"),
    ("inherited","si.metre","m",[1,0,0,0,0,0,0,0],"1","0","Linear"),
    ("inherited","si.kilogram","kg",[0,1,0,0,0,0,0,0],"1","0","Linear"),
    ("inherited","si.second","s",[0,0,1,0,0,0,0,0],"1","0","Linear"),
    ("inherited","si.minute","min",[0,0,1,0,0,0,0,0],"60","0","Linear"),
    ("inherited","si.hour","h",[0,0,1,0,0,0,0,0],"3600","0","Linear"),
    ("inherited","metric.litre","L",[3,0,0,0,0,0,0,0],"1/1000","0","Linear"),
    ("inherited","metric.millilitre","mL",[3,0,0,0,0,0,0,0],"1/1000000","0","Linear"),
    ("strict","inch","in",[1,0,0,0,0,0,0,0],"127/5000","0","Linear"),
    ("inherited","imperial.inch","in",[1,0,0,0,0,0,0,0],"127/5000","0","Linear"),
    ("inherited","si.kelvin","K",[0,0,0,0,1,0,0,0],"1","0","AbsoluteTemperature"),
    ("inherited","si.celsius","degC",[0,0,0,0,1,0,0,0],"1","5463/20","AbsoluteTemperature"),
    ("inherited","us.fahrenheit","degF",[0,0,0,0,1,0,0,0],"5/9","45967/180","AbsoluteTemperature"),
    ("strict","byte","B",[0,0,0,0,0,0,0,1],"1","0","Linear"),
    ("inherited","information.byte","B",[0,0,0,0,0,0,0,1],"1","0","Linear"),
    ("strict","kibibyte","KiB",[0,0,0,0,0,0,0,1],"1024","0","Linear"),
    ("inherited","iec.kibibyte","KiB",[0,0,0,0,0,0,0,1],"1024","0","Linear")
};
Need(expected.Length==22&&expected.Select(x=>x.Id).Distinct(StringComparer.Ordinal).Count()==22,"finite reference roster");
foreach(var item in expected)
{
    var actual=byId[item.Id];
    Need(S(actual,"catalogue")==item.Catalogue&&S(actual,"symbol")==item.Symbol&&
        Rows(actual,"dimensions").Select(x=>x.GetInt32()).SequenceEqual(item.Dimensions)&&
        S(actual,"scale")==item.Scale&&S(actual,"offset")==item.Offset&&S(actual,"transform")==item.Transform,
        "reference tuple "+item.Id);
    Console.WriteLine("MATH-RS636-REFERENCE|id="+item.Id+"|tupleMatches=true|kindOrCodeAdmission=false|PASS");
}
string[] absent=["cd","N","J","Hz","Bq","rad","dB"];
foreach(var symbol in absent)
{
    Need(!units.Any(x=>S(x,"symbol")==symbol),"literal symbol absence "+symbol);
    Console.WriteLine("MATH-RS636-GAP|symbol="+symbol+"|literalCatalogueSymbolAbsent=true|PASS");
}
Need(units.All(x=>Rows(x,"dimensions")[6].GetInt32()==0),"no luminous exponent in observed definitions");
Need(units.Count(x=>Rows(x,"dimensions")[7].GetInt32()!=0)==19,"separate Math information axis");
Need(lines.Count(x=>x.StartsWith("MATH-RS635-TUPLE|",StringComparison.Ordinal))==13&&
    lines.Count(x=>x.StartsWith("MATH-RS635-KIND|",StringComparison.Ordinal)&&x.EndsWith("|kindAwareAdmission=false|PASS",StringComparison.Ordinal))==3&&
    lines.Count(x=>x=="MATH-RS635-PROFILES|bareCupAndPintRefused=true|distinctPintPolicies=true|byteSystemDifference=true|PASS")==1,
    "retained ambiguity and kind observations");
Console.WriteLine("MATH-RS636-REFERENCE-COMPARISON|rows=78|selectedTuples=22|literalSymbolGaps=7|informationRows=19|externalCodeMappingQualified=false|kindAdmission=false|catalogImport=false|providerAdmission=false|publication=false|PASS");
