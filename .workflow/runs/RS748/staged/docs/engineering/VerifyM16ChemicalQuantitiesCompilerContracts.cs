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
var root=Path.Combine(repo,"build","artifacts","m16-rs748-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS748: "+reason);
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
Console.WriteLine("MATH-RS748-SDK|floor="+sdkFloor+"|resolved="+sdk+"|rollForward=latestPatch|PASS");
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
    Console.WriteLine("MATH-RS748-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
    Console.WriteLine("C01-POSITIVE|"+id+"|PASS");
}
static bool Near(double? actual,double expected,double tolerance=1e-12d)
    => actual is double value && double.IsFinite(value) &&
       global::System.Math.Abs(value-expected)<=tolerance;

var p=new ChemicalDataProvenance("synthetic.species.alpha","independent.compiler","v1");
var p2=new ChemicalDataProvenance(p.EntityId,"independent.final","v2");
AmountOfSubstance n=new(Q(3,2));
MolarMass m0=new(Q(7,200));
MolarMassReference mr=new(m0,p);
Mass m=ExactMolarRelations.MassFromAmount(n,mr,p.EntityId);
AmountOfSubstance nInverse=ExactMolarRelations.AmountFromMass(m,mr,p.EntityId);
MolarMassReference mInverse=ExactMolarRelations.MolarMassFromMass(m,n,p2);
Check(m.BaseValue==Q(21,400)&&nInverse==n&&mInverse.Value==m0&&
    mr.Provenance==p&&mInverse.Provenance==p2,"molar-relations");

AmountConcentration c=new(Q(350));
Volume v=new(Q(1,700));
AmountOfSubstance n2=ExactSolutionRelations.AmountFromConcentration(c,v,p);
AmountConcentration cInverse=ExactSolutionRelations.ConcentrationFromAmount(n2,v,p);
Volume vInverse=ExactSolutionRelations.VolumeFromAmount(n2,c,p);
Check(n2.BaseValue==Q(1,2)&&cInverse==c&&vInverse==v,"concentration-relations");

AmountConcentration initial=new(Q(750));
Volume initialVolume=new(Q(1,4000));
Volume finalVolume=new(Q(1,1000));
AmountConcentration diluted=ExactSolutionRelations.Dilute(initial,initialVolume,finalVolume,p,p2,soluteConserved:true);
AmountOfSubstance initialAmount=ExactSolutionRelations.AmountFromConcentration(initial,initialVolume,p);
AmountOfSubstance finalAmount=ExactSolutionRelations.AmountFromConcentration(diluted,finalVolume,p2);
Check(diluted.BaseValue==Q(375,2)&&initialAmount.BaseValue==Q(3,16)&&finalAmount==initialAmount,"dilution");

HydrogenIonActivity activity=new(Q(1,4));
FinitePhResult64 direct=FinitePh64.FromActivity(activity,p,"fixture.activity-convention");
FinitePhStatus64 directStatus=direct.Status;
double? directPh=direct.Ph;
FinitePhResult64 negative=FinitePh64.FromActivity(new HydrogenIonActivity(Q(5,2)),p,"fixture.activity-convention");
Check(direct.Succeeded&&directStatus==FinitePhStatus64.Success&&Near(directPh,0.6020599913279624d)&&
    direct.RuleId=="dw-math-finite-ph-activity-1"&&direct.ModelId=="supplied-hydrogen-ion-activity"&&
    direct.ReferenceConcentration is null&&direct.Provenance==p&&
    direct.ActivityConventionId=="fixture.activity-convention"&&!direct.ErrorBoundGuaranteed&&
    negative.Succeeded&&Near(negative.Ph,-0.3979400086720376d),"ph-activity");

AmountConcentration reference=new(Q(1000));
FinitePhResult64 proxy=FinitePh64.FromIdealDiluteConcentration(new AmountConcentration(Q(3,10000)),
    reference,p2,"fixture.activity-convention",idealDiluteAqueous:true);
AmountConcentration? retainedReference=proxy.ReferenceConcentration;
Check(proxy.Succeeded&&Near(proxy.Ph,6.522878745280338d)&&retainedReference==reference&&
    proxy.RuleId=="dw-math-finite-ph-ideal-concentration-1"&&
    proxy.ModelId=="ideal-dilute-aqueous-concentration-proxy"&&proxy.Provenance==p2&&
    proxy.ActivityConventionId=="fixture.activity-convention"&&!proxy.ErrorBoundGuaranteed,"ph-ideal-proxy");

Quantity dynamicAmount=n.ToQuantity();
Quantity dynamicMass=mr.Value.ToQuantity();
Quantity dynamicConcentration=c.ToQuantity();
Quantity dynamicActivity=activity.ToQuantity();
Quantity dynamicOrdinaryMass=m.ToQuantity();
Quantity dynamicVolume=v.ToQuantity();
AmountOfSubstance amountBridge=AmountOfSubstance.FromQuantity(dynamicAmount,"amount-of-substance","compiler");
MolarMass molarBridge=MolarMass.FromQuantity(dynamicMass,"molar-mass","compiler");
AmountConcentration concentrationBridge=AmountConcentration.FromQuantity(dynamicConcentration,"amount-concentration","compiler");
HydrogenIonActivity activityBridge=HydrogenIonActivity.FromQuantity(dynamicActivity,"hydrogen-ion-activity","compiler");
Mass massBridge=Mass.FromQuantity(dynamicOrdinaryMass,"mass","compiler");
Volume volumeBridge=Volume.FromQuantity(dynamicVolume,"volume","compiler");
Check(amountBridge==n&&molarBridge==mr.Value&&concentrationBridge==c&&activityBridge==activity&&
    massBridge==m&&volumeBridge==v&&dynamicActivity==new RefractiveIndex(Q(1,4)).ToQuantity()&&
    default(HydrogenIonActivity).BaseValue==Q(0),"nominal-bridges");

using var cancelled=new CancellationTokenSource();
cancelled.Cancel();
FinitePhResult64 refused=FinitePh64.FromActivity(default,p,"fixture.activity-convention");
FinitePhResult64 nonideal=FinitePh64.FromIdealDiluteConcentration(c,reference,p,"fixture.activity-convention",false);
FinitePhResult64 cancellation=FinitePh64.FromActivity(default,p,"bad/convention",cancelled.Token);
Check(p.EntityId==p2.EntityId&&p.SourceId!=p2.SourceId&&p.SourceVersion!=p2.SourceVersion&&
    refused.Status==FinitePhStatus64.InvalidInput&&refused.Ph is null&&!refused.Succeeded&&
    nonideal.Status==FinitePhStatus64.InvalidInput&&nonideal.Ph is null&&nonideal.ReferenceConcentration==reference&&
    cancellation.Status==FinitePhStatus64.Cancelled&&cancellation.Ph is null&&
    cancellation.Provenance==p&&cancellation.ActivityConventionId is null,"provenance-and-refusals");
""";
string[] positiveIds=["molar-relations","concentration-relations","dilution","ph-activity","ph-ideal-proxy","nominal-bridges","provenance-and-refusals"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("amount-from-mass","CS0029","AmountOfSubstance value=default(Mass); GC.KeepAlive(value);"),
    ("mass-from-amount","CS0029","Mass value=default(AmountOfSubstance); GC.KeepAlive(value);"),
    ("molar-mass-from-mass","CS0029","MolarMass value=default(Mass); GC.KeepAlive(value);"),
    ("concentration-from-amount","CS0029","AmountConcentration value=default(AmountOfSubstance); GC.KeepAlive(value);"),
    ("activity-from-concentration","CS0029","HydrogenIonActivity value=default(AmountConcentration); GC.KeepAlive(value);"),
    ("concentration-from-activity","CS0029","AmountConcentration value=default(HydrogenIonActivity); GC.KeepAlive(value);"),
    ("activity-from-scalar","CS0029","HydrogenIonActivity value=default(DimensionlessScalar); GC.KeepAlive(value);"),
    ("activity-from-index","CS0029","HydrogenIonActivity value=default(RefractiveIndex); GC.KeepAlive(value);"),
    ("index-from-activity","CS0029","RefractiveIndex value=default(HydrogenIonActivity); GC.KeepAlive(value);"),
    ("implicit-dynamic-concentration","CS0029","AmountConcentration value=default(Quantity); GC.KeepAlive(value);"),
    ("implicit-activity-dynamic","CS0029","Quantity value=default(HydrogenIonActivity); GC.KeepAlive(value);"),
    ("implicit-double-activity","CS0029","HydrogenIonActivity value=0.1d; GC.KeepAlive(value);"),
    ("molar-reference-as-value","CS0029","MolarMass value=default(MolarMassReference)!; GC.KeepAlive(value);"),
    ("ph-result-as-exact-activity","CS0029","HydrogenIonActivity value=FinitePh64.FromActivity(default,default!,\"fixture\"); GC.KeepAlive(value);"),
    ("ph-component-as-rational","CS0029","ExactRational value=FinitePh64.FromActivity(default,default!,\"fixture\").Ph; GC.KeepAlive(value);"),
    ("amount-molar-mass-product","CS0019","GC.KeepAlive(default(AmountOfSubstance)*default(MolarMass));"),
    ("concentration-volume-product","CS0019","GC.KeepAlive(default(AmountConcentration)*default(Volume));"),
    ("activity-plus-activity","CS0019","GC.KeepAlive(default(HydrogenIonActivity)+default(HydrogenIonActivity));"),
    ("molar-law-mass-as-amount","CS1503","GC.KeepAlive(ExactMolarRelations.MassFromAmount(default(Mass),default!,\"entity\"));"),
    ("molar-law-unbound-molar-mass","CS1503","GC.KeepAlive(ExactMolarRelations.MassFromAmount(default,default(MolarMass),\"entity\"));"),
    ("solution-law-amount-as-concentration","CS1503","GC.KeepAlive(ExactSolutionRelations.AmountFromConcentration(default(AmountOfSubstance),default,default!));"),
    ("solution-law-amount-as-volume","CS1503","GC.KeepAlive(ExactSolutionRelations.ConcentrationFromAmount(default,default(AmountOfSubstance),default!));"),
    ("activity-law-concentration-as-activity","CS1503","GC.KeepAlive(FinitePh64.FromActivity(default(AmountConcentration),default!,\"fixture\"));"),
    ("proxy-law-activity-as-concentration","CS1503","GC.KeepAlive(FinitePh64.FromIdealDiluteConcentration(default(HydrogenIonActivity),default,default!,\"fixture\",true));"),
    ("missing-molar-entity","CS7036","GC.KeepAlive(ExactMolarRelations.MassFromAmount(default,default!));"),
    ("missing-derived-provenance","CS7036","GC.KeepAlive(ExactMolarRelations.MolarMassFromMass(default,default));"),
    ("missing-solution-provenance","CS7036","GC.KeepAlive(ExactSolutionRelations.AmountFromConcentration(default,default));"),
    ("missing-dilution-conservation","CS7036","GC.KeepAlive(ExactSolutionRelations.Dilute(default,default,default,default!,default!));"),
    ("missing-activity-convention","CS7036","GC.KeepAlive(FinitePh64.FromActivity(default,default!));"),
    ("missing-ideal-declaration","CS7036","GC.KeepAlive(FinitePh64.FromIdealDiluteConcentration(default,default,default!,\"fixture\"));"),
    ("missing-source-version","CS7036","GC.KeepAlive(new ChemicalDataProvenance(\"entity\",\"source\"));"),
    ("ph-no-exact-base-value","CS1061","GC.KeepAlive(FinitePh64.FromActivity(default,default!,\"fixture\").BaseValue);"),
    ("ph-no-exact-quantity-bridge","CS1061","GC.KeepAlive(FinitePh64.FromActivity(default,default!,\"fixture\").ToQuantity());"),
    ("ph-result-readonly","CS0200","var value=FinitePh64.FromActivity(default,default!,\"fixture\"); value.Ph=1d; GC.KeepAlive(value);"),
    ("provenance-readonly","CS0200","var value=new ChemicalDataProvenance(\"entity\",\"source\",\"1\"); value.EntityId=\"other\"; GC.KeepAlive(value);"),
};
var rows=new List<object>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Scientific;\n"+item.Body+"\n");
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
            .Where(x=>x.StartsWith("C01-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"C01-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS748-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="3"&&locations[0].Code==item.Diagnostic&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add(new{item.Id,item.Diagnostic,item.Body,buildExit=build.Exit,diagnostics,
        locations=locations.Select(x=>new{x.Line,x.Column,x.Code}).ToArray(),
        buildOutput=build.Output,runtimeOutput=runtime});
    Console.WriteLine("MATH-RS748-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
Console.WriteLine("MATH-RS748-COMPILER|positive=7|compileNegatives=35|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
