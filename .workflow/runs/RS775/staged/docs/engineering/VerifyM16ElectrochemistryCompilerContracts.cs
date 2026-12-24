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
var root=Path.Combine(repo,"build","artifacts","m16-rs775-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS775: "+reason);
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
Console.WriteLine("MATH-RS775-SDK|floor="+sdkFloor+"|resolved="+sdk+"|rollForward=latestPatch|PASS");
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
    Console.WriteLine("MATH-RS775-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
    Console.WriteLine("C03-POSITIVE|"+id+"|PASS");
}
static bool ThrowsExactly<T>(Action action) where T:Exception
{
    try { action(); }
    catch(Exception error) { return error.GetType()==typeof(T); }
    return false;
}
static bool Refused(FiniteNernstResult64 result,FiniteNernstStatus64 status)=>
    result.Status==status&&!result.Succeeded&&result.PotentialVolts is null&&!result.ErrorBoundGuaranteed;

ChemicalDataProvenance reference=new("synthetic.orientation","compiler.reference","1");
ChemicalDataProvenance quotientSource=new("synthetic.orientation","compiler.quotient","2");
const string convention="supplied-dimensionless-quotient";
ElectronStoichiometry count=new(new BigInteger(2));
ReactionQuotient quotient=new(Q(2));
BigInteger integerCount=count.Count;
ExactRational quotientValue=quotient.BaseValue;
var scientific=typeof(ExactFaradayRelations).Assembly;
var core=typeof(AmountOfSubstance).Assembly;
Check(integerCount==2&&quotientValue==Q(2)&&default(ElectronStoichiometry).Count.IsZero&&
    default(ReactionQuotient).BaseValue==Q(0)&&typeof(FiniteNernstResult64).GetConstructors().Length==0&&
    scientific.GetExportedTypes().Length==120&&core.GetExportedTypes().Length==81&&
    new[]{typeof(ElectronStoichiometry),typeof(ReactionQuotient),typeof(ExactFaradayRelations),typeof(FiniteNernst64),
        typeof(FiniteNernstResult64),typeof(FiniteNernstStatus64)}.All(x=>x.Assembly==scientific&&x.IsPublic),
    "nominal-declarations");

AmountOfSubstance amount=new(Q(3,4));
ElectricCharge charge=ExactFaradayRelations.ChargeMagnitudeFromAmount(amount,count,reference);
ElectricCharge expectedCharge=new(Q(361819995462412569L,2500000000000L));
AmountOfSubstance inverse=ExactFaradayRelations.AmountFromChargeMagnitude(expectedCharge,count,reference);
Check(charge==expectedCharge&&inverse==amount&&charge.ToQuantity().Dimension==new DimensionVector(0,0,1,1,0,0,0,0)&&
    inverse.ToQuantity().Dimension==new DimensionVector(0,0,0,0,0,1,0,0)&&
    ExactFaradayRelations.ChargeMagnitudeFromAmount(default,count,reference)==default(ElectricCharge)&&
    ExactFaradayRelations.AmountFromChargeMagnitude(default,count,reference)==default(AmountOfSubstance),"exact-faraday");

var oversizedCount=new ElectronStoichiometry(BigInteger.One<<4096);
Check(ThrowsExactly<ArgumentOutOfRangeException>(()=>ExactFaradayRelations.AmountFromChargeMagnitude(new ElectricCharge(Q(-1)),count,reference))&&
    ThrowsExactly<ArgumentOutOfRangeException>(()=>ExactFaradayRelations.ChargeMagnitudeFromAmount(default,default,reference))&&
    ThrowsExactly<ArgumentNullException>(()=>ExactFaradayRelations.ChargeMagnitudeFromAmount(default,oversizedCount,null!))&&
    ThrowsExactly<ArithmeticException>(()=>ExactFaradayRelations.ChargeMagnitudeFromAmount(default,oversizedCount,reference)),
    "faraday-refusals");

AbsoluteTemperature temperature=new(Q(300));
Voltage referencePotential=new(Q(1,4));
FiniteNernstResult64 finite=FiniteNernst64.Evaluate(temperature,count,quotient,referencePotential,reference,quotientSource,convention,true);
FiniteNernstStatus64 status=finite.Status;
double? potential=finite.PotentialVolts;
ChemicalDataProvenance? retainedReference=finite.ReferenceProvenance;
ChemicalDataProvenance? retainedQuotient=finite.QuotientProvenance;
string? retainedConvention=finite.ConventionId;
Check(status==FiniteNernstStatus64.Success&&finite.Succeeded&&potential is double volts&&
    double.IsFinite(volts)&&global::System.Math.Abs(volts-0.24104037961809796d)<=1e-12&&
    ReferenceEquals(reference,retainedReference)&&ReferenceEquals(quotientSource,retainedQuotient)&&retainedConvention==convention&&
    finite.RuleId=="dw-math-finite-nernst-1"&&finite.ModelId=="supplied-dimensionless-equilibrium-quotient"&&
    finite.EquilibriumModelDeclared&&!finite.ErrorBoundGuaranteed,"finite-nernst");

FiniteNernstResult64 unity=FiniteNernst64.Evaluate(temperature,count,new ReactionQuotient(Q(1)),referencePotential,
    reference,quotientSource,convention,true);
var reverseReference=new ChemicalDataProvenance("synthetic.reverse","compiler.reference","1");
var reverseQuotient=new ChemicalDataProvenance("synthetic.reverse","compiler.quotient","2");
FiniteNernstResult64 reverse=FiniteNernst64.Evaluate(temperature,count,new ReactionQuotient(Q(1,2)),new Voltage(Q(-1,4)),
    reverseReference,reverseQuotient,convention,true);
Check(unity.Succeeded&&unity.PotentialVolts==0.25d&&reverse.Succeeded&&
    reverse.PotentialVolts is double reversed&&potential is double original&&
    global::System.Math.Abs(reversed+original)<=1e-12,"supplied-orientation-and-unity");

var mismatch=FiniteNernst64.Evaluate(temperature,count,quotient,referencePotential,reference,reverseQuotient,convention,true);
var unsupported=FiniteNernst64.Evaluate(temperature,count,quotient,referencePotential,reference,quotientSource,convention,false);
var invalid=FiniteNernst64.Evaluate(default,count,quotient,referencePotential,reference,quotientSource,convention,true);
var invalidConvention=FiniteNernst64.Evaluate(temperature,count,quotient,referencePotential,reference,quotientSource,"invalid token",true);
Check(Refused(mismatch,FiniteNernstStatus64.InvalidDeclaration)&&ReferenceEquals(mismatch.QuotientProvenance,reverseQuotient)&&
    Refused(unsupported,FiniteNernstStatus64.UnsupportedModel)&&!unsupported.EquilibriumModelDeclared&&
    Refused(invalid,FiniteNernstStatus64.InvalidInput)&&Refused(invalidConvention,FiniteNernstStatus64.InvalidDeclaration)&&
    invalidConvention.ConventionId is null,"nernst-declaration-refusals");

var primitive=FiniteNernst64.Evaluate(temperature,count,new ReactionQuotient(Q(9007199254740992L,9007199254740991L)),default,
    reference,quotientSource,convention,true);
var derived=FiniteNernst64.Evaluate(new AbsoluteTemperature(Q(1,9007199254740991L)),new ElectronStoichiometry(BigInteger.One),
    new ReactionQuotient(Q(1)),default,reference,quotientSource,convention,true);
var outside=FiniteNernst64.Evaluate(temperature,count,new ReactionQuotient(Q(1,100000000000001L)),default,
    reference,quotientSource,convention,true);
var oversized=FiniteNernst64.Evaluate(temperature,oversizedCount,default,default,reference,quotientSource,convention,false);
using var cancellation=new CancellationTokenSource();
cancellation.Cancel();
var cancelled=FiniteNernst64.Evaluate(default,oversizedCount,default,default,null,quotientSource,"invalid token",false,cancellation.Token);
Check(Refused(primitive,FiniteNernstStatus64.ConversionRefused)&&Refused(derived,FiniteNernstStatus64.ConversionRefused)&&
    Refused(outside,FiniteNernstStatus64.OutsideQualifiedRange)&&Refused(oversized,FiniteNernstStatus64.ResourceLimit)&&
    Refused(cancelled,FiniteNernstStatus64.Cancelled)&&cancelled.ConventionId is null&&
    ReferenceEquals(cancelled.QuotientProvenance,quotientSource),"nernst-resource-conversion-cancellation");
""";
string[] positiveIds=["nominal-declarations","exact-faraday","faraday-refusals","finite-nernst","supplied-orientation-and-unity","nernst-declaration-refusals","nernst-resource-conversion-cancellation"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("fractional-electron-count","CS1503","GC.KeepAlive(new ElectronStoichiometry(new ExactRational(3,2)));"),
    ("approximate-electron-count","CS1503","GC.KeepAlive(new ElectronStoichiometry(1.5d));"),
    ("implicit-integer-count","CS0029","ElectronStoichiometry value=BigInteger.One; GC.KeepAlive(value);"),
    ("implicit-count-to-integer","CS0029","BigInteger value=default(ElectronStoichiometry); GC.KeepAlive(value);"),
    ("approximate-reaction-quotient","CS1503","GC.KeepAlive(new ReactionQuotient(0.5d));"),
    ("implicit-rational-quotient","CS0029","ReactionQuotient value=default(ExactRational); GC.KeepAlive(value);"),
    ("implicit-quotient-to-rational","CS0029","ExactRational value=default(ReactionQuotient); GC.KeepAlive(value);"),
    ("scalar-quotient-constructor","CS1503","GC.KeepAlive(new ReactionQuotient(default(DimensionlessScalar)));"),
    ("count-readonly","CS0200","var value=default(ElectronStoichiometry); value.Count=BigInteger.One; GC.KeepAlive(value);"),
    ("quotient-readonly","CS0200","var value=default(ReactionQuotient); value.BaseValue=default; GC.KeepAlive(value);"),
    ("count-arithmetic","CS0019","GC.KeepAlive(default(ElectronStoichiometry)+default(ElectronStoichiometry));"),
    ("quotient-arithmetic","CS0019","GC.KeepAlive(default(ReactionQuotient)+default(ReactionQuotient));"),
    ("quotient-dynamic-bridge","CS1061","GC.KeepAlive(default(ReactionQuotient).ToQuantity());"),
    ("faraday-missing-provenance","CS7036","GC.KeepAlive(ExactFaradayRelations.ChargeMagnitudeFromAmount(default,default));"),
    ("faraday-inverse-missing-provenance","CS7036","GC.KeepAlive(ExactFaradayRelations.AmountFromChargeMagnitude(default,default));"),
    ("faraday-mass-as-amount","CS1503","GC.KeepAlive(ExactFaradayRelations.ChargeMagnitudeFromAmount(default(Mass),default,null!));"),
    ("faraday-raw-rational-amount","CS1503","GC.KeepAlive(ExactFaradayRelations.ChargeMagnitudeFromAmount(default(ExactRational),default,null!));"),
    ("faraday-raw-count","CS1503","GC.KeepAlive(ExactFaradayRelations.ChargeMagnitudeFromAmount(default,2,null!));"),
    ("faraday-voltage-as-charge","CS1503","GC.KeepAlive(ExactFaradayRelations.AmountFromChargeMagnitude(default(Voltage),default,null!));"),
    ("faraday-charge-as-voltage","CS0029","Voltage value=ExactFaradayRelations.ChargeMagnitudeFromAmount(default,default,null!); GC.KeepAlive(value);"),
    ("nernst-temperature-interval","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default(TemperatureInterval),default,default,default,null,null,null,true));"),
    ("nernst-untyped-temperature","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default(ExactRational),default,default,default,null,null,null,true));"),
    ("nernst-raw-count","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default,BigInteger.One,default,default,null,null,null,true));"),
    ("nernst-scalar-quotient","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default,default,default(DimensionlessScalar),default,null,null,null,true));"),
    ("nernst-rational-quotient","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default,default,default(ExactRational),default,null,null,null,true));"),
    ("nernst-charge-as-reference","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default,default,default,default(ElectricCharge),null,null,null,true));"),
    ("nernst-missing-model-declaration","CS7036","GC.KeepAlive(FiniteNernst64.Evaluate(default,default,default,default,null,null,null));"),
    ("nernst-nonboolean-model","CS1503","GC.KeepAlive(FiniteNernst64.Evaluate(default,default,default,default,null,null,null,1));"),
    ("nernst-approximate-as-exact","CS0029","Voltage value=default(FiniteNernstResult64)!.PotentialVolts; GC.KeepAlive(value);"),
    ("nernst-result-as-exact","CS0029","Voltage value=default(FiniteNernstResult64)!; GC.KeepAlive(value);"),
    ("nernst-status-readonly","CS0200","var value=default(FiniteNernstResult64)!; value.Status=default; GC.KeepAlive(value);"),
    ("nernst-potential-readonly","CS0200","var value=default(FiniteNernstResult64)!; value.PotentialVolts=0d; GC.KeepAlive(value);"),
    ("nernst-provenance-readonly","CS0200","var value=default(FiniteNernstResult64)!; value.ReferenceProvenance=null; GC.KeepAlive(value);"),
    ("nernst-convention-readonly","CS0200","var value=default(FiniteNernstResult64)!; value.ConventionId=null; GC.KeepAlive(value);"),
    ("nernst-model-readonly","CS0200","var value=default(FiniteNernstResult64)!; value.EquilibriumModelDeclared=false; GC.KeepAlive(value);"),
    ("internal-arithmetic","CS0122","GC.KeepAlive(typeof(ExactPhysicalLawArithmetic));"),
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
            .Where(x=>x.StartsWith("C03-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"C03-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS775-"+marker);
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
    Console.WriteLine("MATH-RS775-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
Console.WriteLine("MATH-RS775-COMPILER|positive=7|compileNegatives=36|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
