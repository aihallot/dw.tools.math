#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdkFloor="11.0.100";
const string scientificProject="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m16-rs762-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS762: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.tools.math.scientific"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
string[] SourceFiles()=>
    assemblies.SelectMany(name=>Directory.EnumerateFiles(
        Path.Combine(repo,"src","projects",name),"*",SearchOption.AllDirectories))
    .Concat(policyFiles.Select(name=>Path.Combine(repo,name)))
    .Order(StringComparer.Ordinal).ToArray();
var sourcePaths=SourceFiles();
var sourceHashes=sourcePaths.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
Need(assemblies.All(name=>sourceHashes.ContainsKey(Path.Combine(repo,"src","projects",name,"packages.lock.json"))),
    "two committed source project locks required");

(int Exit,string Output) Run(string cwd,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet")
    {
        WorkingDirectory=cwd,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    };
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    info.Environment["DOTNET_CLI_UI_LANGUAGE"]="en-US";
    info.Environment["VSLANG"]="1033";
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(120000))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException(string.Join(" ",arguments));
    }
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576,"bounded process output");
    return (process.ExitCode,output);
}
string Require(string cwd,params string[] arguments)
{
    var result=Run(cwd,arguments);
    Need(result.Exit==0,string.Join(" ",arguments)+"\n"+result.Output);
    return result.Output;
}

using(var sdkPolicy=JsonDocument.Parse(File.ReadAllText(Path.Combine(repo,"global.json"))))
{
    var selected=sdkPolicy.RootElement.GetProperty("sdk");
    Need(selected.GetProperty("version").GetString()==sdkFloor&&
        selected.GetProperty("rollForward").GetString()=="latestPatch"&&
        !selected.GetProperty("allowPrerelease").GetBoolean(),"stable SDK servicing policy");
}
var sdk=Require(repo,"--version").Trim();
Need(Regex.IsMatch(sdk,@"^11\.0\.1[0-9]{2}$"),"source stable SDK 11.0.1xx latestPatch");
Console.WriteLine("MATH-RS762-SDK|floor="+sdkFloor+"|resolved="+sdk+"|rollForward=latestPatch|PASS");
var sourceRestore=Require(repo,"restore",scientificProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var sourceBuild=Require(repo,"build",scientificProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
var referenceRoot=Path.Combine(root,"references");
Directory.CreateDirectory(referenceRoot);
var binaryHashes=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var name in assemblies)
{
    var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    Need(File.Exists(original),"missing actual source build assembly "+name);
    var copy=Path.Combine(referenceRoot,name+".dll");
    File.Copy(original,copy);
    var hash=Hash(original);
    Need(Hash(copy)==hash,"reference byte identity "+name);
    binaryHashes.Add(name,hash);
    Console.WriteLine("MATH-RS762-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
}

// Independent consumer: real rebuilt binary references, no linked source,
// no redeclared quantities, no external package or product project mutation.
Write("global.json",File.ReadAllText(Path.Combine(repo,"global.json")));
Write("Directory.Build.props",File.ReadAllText(Path.Combine(repo,"Directory.Build.props")));
Write("Directory.Build.targets","<Project />\n");
Write("Directory.Packages.props","<Project />\n");
Write("NuGet.config","<configuration><packageSources><clear /></packageSources></configuration>\n");
var project=new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
    new XElement("PropertyGroup",new XElement("OutputType","Exe"),new XElement("IsPackable","false"),
        new XElement("EnableDefaultCompileItems","false"),new XElement("NuGetAudit","true"),
        new XElement("NuGetAuditMode","all"),new XElement("RestorePackagesWithLockFile","true"),
        new XElement("ManagePackageVersionsCentrally","false")),
    new XElement("ItemGroup",new XElement("Compile",new XAttribute("Include","Program.cs")),
        assemblies.Select(name=>new XElement("Reference",new XAttribute("Include",name),
            new XElement("HintPath",Path.Combine(referenceRoot,name+".dll")),new XElement("Private","true")))));
Write("probe.csproj",project.ToString()+"\n");
Need(Require(root,"--version").Trim()==sdk,"consumer SDK");
Write("Program.cs","Console.WriteLine(\"BOOTSTRAP\");\n");
_=Require(root,"restore","probe.csproj","--configfile","NuGet.config","--use-lock-file",
    "-p:NuGetAudit=true","-warnaserror");
_=Require(root,"restore","probe.csproj","--configfile","NuGet.config","--locked-mode",
    "-p:NuGetAudit=true","-warnaserror");
var lockPath=Path.Combine(root,"packages.lock.json");
Need(File.Exists(lockPath),"consumer lock file");
var lockHash=Hash(lockPath);

const string positive="""
static ExactRational Q(long n,long d=1)=>new(n,d);
static void Check(bool condition,string id)
{
    if(!condition)throw new InvalidOperationException(id);
    Console.WriteLine("C02-POSITIVE|"+id+"|PASS");
}
static ChemicalSpecies Species(string id,StoichiometricSide side,int charge,params BigInteger[] counts)
    => new(new ChemicalDataProvenance(id,"compiler.synthetic","1"),side,counts.ToImmutableArray(),new BigInteger(charge));
static ChemicalEquation Admit(ImmutableArray<string> components,ImmutableArray<ChemicalSpecies> species)
{
    var status=ChemicalEquation.TryCreate(components,species,out ChemicalEquation? equation);
    if(status!=StoichiometryStatus.Success||equation is null)throw new InvalidOperationException("admission");
    return equation;
}
static StoichiometricAmount Amount(string id,ExactRational value)=>new(id,new AmountOfSubstance(value));

ChemicalSpecies a=Species("a",StoichiometricSide.Left,3,3,0);
ChemicalSpecies b=Species("b",StoichiometricSide.Left,0,0,2);
ChemicalSpecies c=Species("c",StoichiometricSide.Right,2,2,1);
ImmutableArray<string> components=["x","y"];
ImmutableArray<ChemicalSpecies> species=[a,b,c];
ChemicalEquation equation=Admit(components,species);
ChemicalDataProvenance? provenance=equation.Species[0].Provenance;
ImmutableArray<BigInteger> counts=a.ComponentCounts;
BigInteger? charge=a.Charge;
StoichiometricSide side=a.Side;
Check(equation.ComponentIds.SequenceEqual(components)&&equation.Species.SequenceEqual(species)&&
    provenance is not null&&provenance.EntityId=="a"&&provenance.SourceId=="compiler.synthetic"&&provenance.SourceVersion=="1"&&
    counts.SequenceEqual(new BigInteger[]{3,0})&&charge==3&&side==StoichiometricSide.Left&&
    typeof(ChemicalEquation).GetConstructors().Length==0&&
    typeof(StoichiometricConservationResult).GetConstructors().Length==0&&
    typeof(StoichiometricBalance).GetConstructors().Length==0&&
    typeof(LimitingReagentResult).GetConstructors().Length==0,"declaration-admission");

ImmutableArray<BigInteger> coefficients=[4,3,6];
StoichiometricConservationResult conserved=ExactStoichiometry.CheckConservation(equation,coefficients);
StoichiometricConservationResult scaled=ExactStoichiometry.CheckConservation(equation,[8,6,12]);
StoichiometricConservationResult changed=ExactStoichiometry.CheckConservation(equation,[4,3,5]);
StoichiometryStatus conservedStatus=conserved.Status;
bool? isBalanced=conserved.IsBalanced;
ImmutableArray<BigInteger> residuals=changed.Residuals;
Check(conservedStatus==StoichiometryStatus.Success&&isBalanced==true&&
    conserved.Residuals.SequenceEqual(new BigInteger[]{0,0,0})&&scaled.IsBalanced==true&&
    changed.Status==StoichiometryStatus.Success&&changed.IsBalanced==false&&
    residuals.SequenceEqual(new BigInteger[]{-2,-1,-2}),"exact-conservation");

StoichiometricBalance balance=ExactStoichiometry.Balance(equation);
ImmutableArray<BigInteger> primitive=balance.Coefficients;
int? rank=balance.Rank;
int? nullity=balance.Nullity;
Check(balance.Status==StoichiometryStatus.Success&&primitive.SequenceEqual(coefficients)&&rank==2&&nullity==1&&
    primitive.SetItem(0,new BigInteger(7))[0]==7&&balance.Coefficients[0]==4,"primitive-balance");

StoichiometricAmount first=Amount("a",Q(5,3));
StoichiometricAmount second=Amount("b",Q(7,4));
AmountOfSubstance typedAmount=first.Amount;
string? entity=first.EntityId;
LimitingReagentResult extent=ExactStoichiometry.CalculateLimitingExtent(equation,primitive,[second,first],completeConversion:true);
ExactRational? coordinate=extent.ExtentInMoles;
ImmutableArray<string> limiting=extent.LimitingInputIds;
ImmutableArray<StoichiometricAmount> remaining=extent.RemainingInputs;
ImmutableArray<StoichiometricAmount> produced=extent.ProducedOutputs;
Check(typedAmount.BaseValue==Q(5,3)&&entity=="a"&&extent.Status==StoichiometryStatus.Success&&coordinate==Q(5,12)&&
    limiting.SequenceEqual(new[]{"a"})&&remaining.Select(x=>x.EntityId).SequenceEqual(new[]{"a","b"})&&
    remaining.Select(x=>x.Amount.BaseValue).SequenceEqual(new[]{Q(0),Q(1,2)})&&
    produced.Length==1&&produced[0].EntityId=="c"&&produced[0].Amount.BaseValue==Q(5,2),"limiting-extent");

LimitingReagentResult tie=ExactStoichiometry.CalculateLimitingExtent(equation,primitive,
    [Amount("b",Q(3,2)),Amount("a",Q(2))],true);
LimitingReagentResult zero=ExactStoichiometry.CalculateLimitingExtent(equation,primitive,
    [Amount("b",Q(0)),Amount("a",Q(0))],true);
Check(tie.Status==StoichiometryStatus.Success&&tie.ExtentInMoles==Q(1,2)&&tie.LimitingInputIds.SequenceEqual(new[]{"a","b"})&&
    tie.RemainingInputs.All(x=>x.Amount.BaseValue==Q(0))&&tie.ProducedOutputs[0].Amount.BaseValue==Q(3)&&
    zero.Status==StoichiometryStatus.Success&&zero.ExtentInMoles==Q(0)&&zero.LimitingInputIds.SequenceEqual(new[]{"a","b"})&&
    zero.ProducedOutputs[0].Amount.BaseValue==Q(0),"ties-and-zero");

ChemicalEquation ambiguous=Admit(["x","y"],[
    Species("a",StoichiometricSide.Left,0,2,0),Species("b",StoichiometricSide.Left,0,0,3),
    Species("c",StoichiometricSide.Right,0,1,0),Species("d",StoichiometricSide.Right,0,0,1)]);
StoichiometricBalance ambiguousBalance=ExactStoichiometry.Balance(ambiguous);
LimitingReagentResult supplied=ExactStoichiometry.CalculateLimitingExtent(ambiguous,[1,1,2,3],
    [Amount("a",Q(2)),Amount("b",Q(3))],true);
ChemicalEquation full=Admit(["x","y"],[Species("a",StoichiometricSide.Left,0,1,1),Species("b",StoichiometricSide.Right,0,1,2)]);
ChemicalEquation zeroSlot=Admit(["x","y"],[Species("a",StoichiometricSide.Left,0,1,1),
    Species("b",StoichiometricSide.Right,0,1,1),Species("c",StoichiometricSide.Right,0,1,0)]);
StoichiometricBalance impossible=ExactStoichiometry.Balance(full);
StoichiometricBalance noPositive=ExactStoichiometry.Balance(zeroSlot);
Check(ambiguousBalance.Status==StoichiometryStatus.Underdetermined&&ambiguousBalance.Coefficients.IsEmpty&&
    ambiguousBalance.Rank is null&&ambiguousBalance.Nullity is null&&
    impossible.Status==StoichiometryStatus.NoNonzeroBalance&&impossible.Coefficients.IsEmpty&&
    noPositive.Status==StoichiometryStatus.NoStrictlyPositiveBalance&&noPositive.Rank is null&&
    supplied.Status==StoichiometryStatus.Success&&supplied.ExtentInMoles==Q(2)&&
    supplied.ProducedOutputs.Select(x=>x.Amount.BaseValue).SequenceEqual(new[]{Q(4),Q(6)}),"ambiguity-and-supplied-balance");

var missingCharge=new ChemicalSpecies(a.Provenance,StoichiometricSide.Left,a.ComponentCounts,null);
StoichiometryStatus refusedEquation=ChemicalEquation.TryCreate(components,[missingCharge,b,c],out var none);
LimitingReagentResult badBalance=ExactStoichiometry.CalculateLimitingExtent(equation,[8,6,12],[first,second],true);
LimitingReagentResult badAmount=ExactStoichiometry.CalculateLimitingExtent(equation,coefficients,[first,Amount("c",Q(1))],true);
LimitingReagentResult badModel=ExactStoichiometry.CalculateLimitingExtent(equation,coefficients,[first,second],false);
Check(refusedEquation==StoichiometryStatus.InvalidDeclaration&&none is null&&
    badBalance.Status==StoichiometryStatus.InvalidBalance&&badAmount.Status==StoichiometryStatus.InvalidAmount&&
    badModel.Status==StoichiometryStatus.UnsupportedModel&&
    new[]{badBalance,badAmount,badModel}.All(x=>x.ExtentInMoles is null&&x.LimitingInputIds.IsEmpty&&
        x.RemainingInputs.IsEmpty&&x.ProducedOutputs.IsEmpty),"explicit-refusals");

using var cancelled=new CancellationTokenSource();
cancelled.Cancel();
StoichiometricConservationResult limited=ExactStoichiometry.CheckConservation(equation,coefficients,maximumOperations:1);
StoichiometricBalance limitedBalance=ExactStoichiometry.Balance(equation,maximumOperations:1);
LimitingReagentResult limitedExtent=ExactStoichiometry.CalculateLimitingExtent(equation,coefficients,[first,second],true,maximumOperations:1);
LimitingReagentResult cancelledExtent=ExactStoichiometry.CalculateLimitingExtent(equation,coefficients,[first,second],true,cancellationToken:cancelled.Token);
Check(limited.Status==StoichiometryStatus.ResourceLimit&&limited.Residuals.IsEmpty&&limited.IsBalanced is null&&
    limitedBalance.Status==StoichiometryStatus.ResourceLimit&&limitedBalance.Coefficients.IsEmpty&&limitedBalance.Rank is null&&
    limitedExtent.Status==StoichiometryStatus.ResourceLimit&&limitedExtent.ExtentInMoles is null&&limitedExtent.ProducedOutputs.IsEmpty&&
    cancelledExtent.Status==StoichiometryStatus.Cancelled&&cancelledExtent.ExtentInMoles is null&&cancelledExtent.RemainingInputs.IsEmpty,
    "resource-and-cancellation");
""";
string[] positiveIds=["declaration-admission","exact-conservation","primitive-balance","limiting-extent","ties-and-zero","ambiguity-and-supplied-balance","explicit-refusals","resource-and-cancellation"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("missing-explicit-charge","CS7036","GC.KeepAlive(new ChemicalSpecies(default,default,default));"),
    ("raw-integer-side","CS1503","GC.KeepAlive(new ChemicalSpecies(default,1,default,default));"),
    ("wrong-count-array","CS1503","GC.KeepAlive(new ChemicalSpecies(default,default,ImmutableArray.Create(1),default));"),
    ("approximate-charge","CS1503","GC.KeepAlive(new ChemicalSpecies(default,default,default,0.5d));"),
    ("missing-equation-out","CS7036","GC.KeepAlive(ChemicalEquation.TryCreate(default,default));"),
    ("wrong-component-identity-array","CS1503","GC.KeepAlive(ChemicalEquation.TryCreate(ImmutableArray.Create(1),default,out _));"),
    ("integer-coefficient-array","CS1503","GC.KeepAlive(ExactStoichiometry.CheckConservation(default,ImmutableArray.Create(1,1)));"),
    ("balance-unadmitted-species","CS1503","GC.KeepAlive(ExactStoichiometry.Balance(default(ChemicalSpecies)));"),
    ("missing-complete-conversion","CS7036","GC.KeepAlive(ExactStoichiometry.CalculateLimitingExtent(default,default,default));"),
    ("wrong-available-amount-array","CS1503","GC.KeepAlive(ExactStoichiometry.CalculateLimitingExtent(default,default,ImmutableArray.Create(default(AmountOfSubstance)),true));"),
    ("nonboolean-model","CS1503","GC.KeepAlive(ExactStoichiometry.CalculateLimitingExtent(default,default,default,1));"),
    ("mass-as-amount","CS1503","GC.KeepAlive(new StoichiometricAmount(\"a\",default(Mass)));"),
    ("raw-rational-as-amount","CS1503","GC.KeepAlive(new StoichiometricAmount(\"a\",new ExactRational(1,1)));"),
    ("implicit-rational-amount","CS0029","AmountOfSubstance value=default(ExactRational); GC.KeepAlive(value);"),
    ("extent-as-species-amount","CS0029","AmountOfSubstance value=default(LimitingReagentResult)!.ExtentInMoles; GC.KeepAlive(value);"),
    ("conservation-as-balance","CS0029","StoichiometricBalance value=ExactStoichiometry.CheckConservation(default,default); GC.KeepAlive(value);"),
    ("balance-as-conservation","CS0029","StoichiometricConservationResult value=ExactStoichiometry.Balance(default); GC.KeepAlive(value);"),
    ("equation-components-readonly","CS0200","var value=default(ChemicalEquation)!; value.ComponentIds=default; GC.KeepAlive(value);"),
    ("equation-species-readonly","CS0200","var value=default(ChemicalEquation)!; value.Species=default; GC.KeepAlive(value);"),
    ("species-charge-readonly","CS0200","var value=default(ChemicalSpecies)!; value.Charge=0; GC.KeepAlive(value);"),
    ("species-counts-readonly","CS0200","var value=default(ChemicalSpecies)!; value.ComponentCounts=default; GC.KeepAlive(value);"),
    ("species-provenance-readonly","CS0200","var value=default(ChemicalSpecies)!; value.Provenance=null; GC.KeepAlive(value);"),
    ("residuals-readonly","CS0200","var value=default(StoichiometricConservationResult)!; value.Residuals=default; GC.KeepAlive(value);"),
    ("balance-conclusion-readonly","CS0200","var value=default(StoichiometricConservationResult)!; value.IsBalanced=true; GC.KeepAlive(value);"),
    ("primitive-coefficients-readonly","CS0200","var value=default(StoichiometricBalance)!; value.Coefficients=default; GC.KeepAlive(value);"),
    ("rank-readonly","CS0200","var value=default(StoichiometricBalance)!; value.Rank=1; GC.KeepAlive(value);"),
    ("extent-readonly","CS0200","var value=default(LimitingReagentResult)!; value.ExtentInMoles=default; GC.KeepAlive(value);"),
    ("limiting-identities-readonly","CS0200","var value=default(LimitingReagentResult)!; value.LimitingInputIds=default; GC.KeepAlive(value);"),
    ("remaining-inputs-readonly","CS0200","var value=default(LimitingReagentResult)!; value.RemainingInputs=default; GC.KeepAlive(value);"),
    ("produced-outputs-readonly","CS0200","var value=default(LimitingReagentResult)!; value.ProducedOutputs=default; GC.KeepAlive(value);"),
    ("amount-readonly","CS0200","var value=default(StoichiometricAmount)!; value.Amount=default; GC.KeepAlive(value);"),
    ("amount-identity-readonly","CS0200","var value=default(StoichiometricAmount)!; value.EntityId=\"b\"; GC.KeepAlive(value);"),
    ("internal-arithmetic-context","CS0122","GC.KeepAlive(typeof(StoichiometryArithmeticContext));"),
};
var rows=new List<object>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Scientific;\nusing System.Numerics;\nusing System.Collections.Immutable;\n"+item.Body+"\n");
    var build=Run(root,"build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var diagnostics=Regex.Matches(build.Output,@"\berror\s+([A-Z]+\d+)\b")
        .Select(match=>match.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToArray();
    var locations=Regex.Matches(build.Output,diagnosticPattern)
        .Select(match=>(Line:match.Groups[1].Value,Column:match.Groups[2].Value,Code:match.Groups[3].Value))
        .Distinct().ToArray();
    string runtime="";
    if(item.Diagnostic is null)
    {
        Need(build.Exit==0&&diagnostics.Length==0,"positive compile\n"+build.Output);
        foreach(var name in assemblies)
        {
            var loaded=Path.Combine(root,"build","artifacts","bin","probe","Release","net11.0",name+".dll");
            Need(File.Exists(loaded)&&Hash(loaded)==binaryHashes[name],"consumer copy identity "+name);
        }
        runtime=Require(root,"run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
        var observed=runtime.Split('\n').Select(x=>x.Trim())
            .Where(x=>x.StartsWith("C02-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"C02-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS762-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="5"&&locations[0].Code==item.Diagnostic&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add(new{item.Id,item.Diagnostic,item.Body,buildExit=build.Exit,diagnostics,
        locations=locations.Select(x=>new{x.Line,x.Column,x.Code}).ToArray(),
        buildOutput=build.Output,runtimeOutput=runtime});
    Console.WriteLine("MATH-RS762-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
}
Need(SourceFiles().SequenceEqual(sourcePaths,StringComparer.Ordinal)&&
    sourceHashes.All(x=>Hash(x.Key)==x.Value)&&Hash(lockPath)==lockHash,
    "source graph, policy files and locks unchanged");
foreach(var name in assemblies)
{
    var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    Need(Hash(original)==binaryHashes[name]&&Hash(Path.Combine(referenceRoot,name+".dll"))==binaryHashes[name],
        "source and consumer reference unchanged "+name);
}
var relativeHashes=sourceHashes.ToDictionary(
    x=>Path.GetRelativePath(repo,x.Key).Replace('\\','/'),x=>x.Value,StringComparer.Ordinal);
var evidence=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,sdkFloor,rollForward="latestPatch",tfm="net11.0",language="15.0",
    sourceProject=scientificProject,sourceHashes=relativeHashes,binaryHashes,consumerLockSha256=lockHash,
    sourceRestore,sourceBuild,positiveIds,cases=rows,lockedRestore=true,auditEnabled=true,
    actualBinaryReferences=true,prototypeRedeclarations=false,productionChanged=false,
    providerAdmission=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(evidence.Length<=1048576,"report bound");
var evidencePath=Path.Combine(root,"compiler-report.json");
File.WriteAllBytes(evidencePath,evidence);
Console.WriteLine("MATH-RS762-COMPILER|positive=8|compileNegatives=33|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
