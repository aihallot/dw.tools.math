#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdkBaseline="11.0.100";
const string scientificProject="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
const string temporalProject="src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m14-rs830-representation-boundary-compiled-contracts-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS830: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.tools.math.scientific","dw.tools.math.temporal"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config","dw.tools.math.slnx","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
string[] SourceFiles()=>
    assemblies.SelectMany(name=>Directory.EnumerateFiles(
        Path.Combine(repo,"src","projects",name),"*",SearchOption.AllDirectories))
    .Concat(policyFiles.Select(name=>Path.Combine(repo,name)))
    .Order(StringComparer.Ordinal).ToArray();
var sourcePaths=SourceFiles();
var sourceHashes=sourcePaths.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
Need(assemblies.All(name=>sourceHashes.ContainsKey(Path.Combine(repo,"src","projects",name,"packages.lock.json"))),
    "three committed source project locks required");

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

string sdk=Require(repo,"--version").Trim();
Need(Version.TryParse(sdk,out var parsed)&&parsed.Major==11&&parsed.Minor==0&&parsed.Build>=100&&parsed.Build<200,"source SDK must match 11.0.1xx latestPatch policy");
Need(File.Exists(Path.Combine(repo,temporalProject))&&File.Exists(Path.Combine(repo,"tests/projects/dw.tools.math.temporal.tests/packages.lock.json")),"delivered temporal project and test lock required");
Need(File.ReadAllText(Path.Combine(repo,"dw.tools.math.slnx")).Contains(temporalProject,StringComparison.Ordinal),"temporal solution registration missing");
var sourceRestore=Require(repo,"restore",scientificProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var sourceBuild=Require(repo,"build",scientificProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
sourceRestore+="\n"+Require(repo,"restore",temporalProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
sourceBuild+="\n"+Require(repo,"build",temporalProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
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
    Console.WriteLine("MATH-RS830-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
static void Check(bool condition,string id)
{
    if(!condition)throw new InvalidOperationException(id);
    Console.WriteLine("TEMPORAL-POSITIVE|"+id+"|PASS");
}
static bool Scalar(ExactRational value,long n,long d)=>value.Numerator==n&&value.Denominator==d;
const string scale="uniform-unix-seconds-v1";
var enumType=typeof(UnixTimeUnit);
Check(enumType.IsPublic&&enumType.IsEnum&&Enum.GetUnderlyingType(enumType)==typeof(int)&&
    Enum.GetNames<UnixTimeUnit>().SequenceEqual(new[]{"Seconds","Milliseconds","Microseconds","Nanoseconds"})&&
    Enum.GetValues<UnixTimeUnit>().Select(x=>(int)x).SequenceEqual(new[]{1,2,3,4}),"actual-unit-roster");
var facade=typeof(UniformUnixTimeConversions);
var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly;
var methods=facade.GetMethods(flags);
Check(facade.IsPublic&&facade.IsAbstract&&facade.IsSealed&&methods.Length==3&&
    facade.GetConstructors().Length==0&&methods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-static-facade-roster");
var from=facade.GetMethod("FromCount",flags,null,new[]{typeof(long),typeof(UnixTimeUnit)},null);
Check(from is not null&&from.ReturnType==typeof(TemporalInstant)&&
    from.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"count","unit"}),"actual-import-signature");
var to=facade.GetMethod("ToCountExact",flags,null,new[]{typeof(TemporalInstant),typeof(UnixTimeUnit)},null);
Check(to is not null&&to.ReturnType==typeof(ExactInt64ScaleResult)&&
    to.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"instant","unit"}),"actual-export-signature");
Func<long,UnixTimeUnit,TemporalInstant> import=UniformUnixTimeConversions.FromCount;
Func<TemporalInstant,UnixTimeUnit,ExactInt64ScaleResult> export=UniformUnixTimeConversions.ToCountExact;
var instant=import(-1,UnixTimeUnit.Nanoseconds);
Check(instant.ScaleId==scale&&Scalar(instant.EpochSeconds,-1,1000000000),"actual-typed-negative-nanosecond-import");
var count=export(instant,UnixTimeUnit.Nanoseconds);
Check(count.Status==ExactInt64ScaleStatus.Success&&count.Value==-1,"actual-typed-exact-export");
var refused=export(instant,UnixTimeUnit.Seconds);
Check(refused.Status==ExactInt64ScaleStatus.NonIntegral&&refused.Value is null,"actual-nonintegral-refusal");
var wide=new TemporalInstant(scale,new ExactRational((System.Numerics.BigInteger)long.MaxValue+1,1));
var overflow=export(wide,UnixTimeUnit.Seconds);
Check(overflow.Status==ExactInt64ScaleStatus.Overflow&&overflow.Value is null,"actual-overflow-refusal");
bool defaultRefused=false;
try { _=import(1000,default); } catch(ArgumentOutOfRangeException e) { defaultRefused=e.ParamName=="unit"; }
Check(defaultRefused,"actual-default-unit-refusal");
var roundingHelper=typeof(ExactRationalBudget).GetMethod("RoundToInteger",flags,null,new[]{typeof(ExactRational),typeof(DecimalRoundingMode),typeof(int)},null);
Check(roundingHelper is not null&&roundingHelper.ReturnType==typeof(System.Numerics.BigInteger)&&roundingHelper.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue),"actual-numeric-rounding-signature");
Func<ExactRational,DecimalRoundingMode,int,System.Numerics.BigInteger> numericRound=ExactRationalBudget.RoundToInteger;
Check(numericRound(new ExactRational(-3,2),DecimalRoundingMode.HalfEven,4096)==-2,"actual-numeric-rounding-consumer");
var roundedMethod=facade.GetMethod("ToCountRounded",flags,null,new[]{typeof(TemporalInstant),typeof(UnixTimeUnit),typeof(DecimalRoundingMode)},null);
Check(roundedMethod is not null&&roundedMethod.ReturnType==typeof(UnixTimeRoundedResult)&&roundedMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"instant","unit","rounding"}),"actual-rounded-export-signature");
var resultType=typeof(UnixTimeRoundedResult);
var properties=resultType.GetProperties(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.DeclaredOnly);
var expectedProperties=new (string Name,Type Type)[]{("Count",typeof(long)),("Unit",typeof(UnixTimeUnit)),("Rounding",typeof(DecimalRoundingMode)),("Source",typeof(TemporalInstant)),("Represented",typeof(TemporalInstant)),("Error",typeof(SignedElapsedDuration)),("ResolutionSeconds",typeof(ExactRational)),("IsExact",typeof(bool))};
Check(resultType.IsPublic&&resultType.IsSealed&&resultType.GetConstructors().Length==0&&properties.Length==expectedProperties.Length&&
    expectedProperties.All(x=>properties.Any(p=>p.Name==x.Name&&p.PropertyType==x.Type&&p.GetMethod is { IsPublic:true,IsStatic:false }&&!p.CanWrite&&p.GetIndexParameters().Length==0))&&
    resultType.GetFields(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly).Length==0,"actual-immutable-loss-result-roster");
Func<TemporalInstant,UnixTimeUnit,DecimalRoundingMode,UnixTimeRoundedResult> roundedExport=UniformUnixTimeConversions.ToCountRounded;
var source=new TemporalInstant(scale,new ExactRational(-1,2));
var rounded=roundedExport(source,UnixTimeUnit.Seconds,DecimalRoundingMode.Floor);
Check(rounded.Count==-1&&rounded.Unit==UnixTimeUnit.Seconds&&rounded.Rounding==DecimalRoundingMode.Floor&&ReferenceEquals(rounded.Source,source)&&Scalar(rounded.Represented.EpochSeconds,-1,1)&&Scalar(rounded.Error.Seconds,-1,2)&&Scalar(rounded.ResolutionSeconds,1,1)&&!rounded.IsExact,"actual-typed-rounded-loss-provenance");
var tickFacade=typeof(ClrTickConversions);
var tickMethods=tickFacade.GetMethods(flags);
Check(tickFacade.IsPublic&&tickFacade.IsAbstract&&tickFacade.IsSealed&&tickFacade.GetConstructors().Length==0&&
    tickMethods.Length==4&&tickMethods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-clr-static-facade-roster");
var tickImportMethod=tickFacade.GetMethod("FromUniformCivilTicks",flags,null,new[]{typeof(long),typeof(string)},null);
var tickExportMethod=tickFacade.GetMethod("ToUniformCivilTicksExact",flags,null,new[]{typeof(TemporalInstant)},null);
var elapsedTickImportMethod=tickFacade.GetMethod("FromElapsedTicks",flags,null,new[]{typeof(long)},null);
var elapsedTickExportMethod=tickFacade.GetMethod("ToElapsedTicksExact",flags,null,new[]{typeof(SignedElapsedDuration)},null);
Check(tickImportMethod is not null&&tickImportMethod.ReturnType==typeof(TemporalInstant)&&
    tickImportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"ticks","scaleId"})&&
    tickExportMethod is not null&&tickExportMethod.ReturnType==typeof(long)&&
    elapsedTickImportMethod is not null&&elapsedTickImportMethod.ReturnType==typeof(SignedElapsedDuration)&&
    elapsedTickExportMethod is not null&&elapsedTickExportMethod.ReturnType==typeof(ExactInt64ScaleResult),"actual-clr-signatures");
Func<long,string,TemporalInstant> civilTickImport=ClrTickConversions.FromUniformCivilTicks;
Func<TemporalInstant,long> civilTickExport=ClrTickConversions.ToUniformCivilTicksExact;
Func<long,SignedElapsedDuration> elapsedTickImport=ClrTickConversions.FromElapsedTicks;
Func<SignedElapsedDuration,ExactInt64ScaleResult> elapsedTickExport=ClrTickConversions.ToElapsedTicksExact;
var beforeEpoch=civilTickImport(621355967999999999L,scale);
Check(beforeEpoch.ScaleId==scale&&Scalar(beforeEpoch.EpochSeconds,-1,10000000)&&civilTickExport(beforeEpoch)==621355967999999999L,"actual-clr-civil-epoch");
Check(Scalar(civilTickImport(0,scale).EpochSeconds,-62135596800L,1)&&civilTickExport(civilTickImport(3155378975999999999L,scale))==3155378975999999999L,"actual-clr-civil-bounds");
var elapsedMinimum=elapsedTickImport(long.MinValue);
var elapsedMinimumCount=elapsedTickExport(elapsedMinimum);
Check(elapsedMinimum.Seconds==new ExactRational(long.MinValue,10000000)&&elapsedMinimumCount.Status==ExactInt64ScaleStatus.Success&&elapsedMinimumCount.Value==long.MinValue,"actual-clr-elapsed-signed-range");
var fractionalTickInstant=new TemporalInstant(scale,new ExactRational(1,1000000000));
bool civilFractionRefused=false;
try { _=civilTickExport(fractionalTickInstant); } catch(ArithmeticException e) { civilFractionRefused=e.GetType()==typeof(ArithmeticException); }
var elapsedFractionRefused=elapsedTickExport(new SignedElapsedDuration(new ExactRational(1,1000000000)));
Check(civilFractionRefused&&elapsedFractionRefused.Status==ExactInt64ScaleStatus.NonIntegral&&elapsedFractionRefused.Value is null,"actual-clr-exact-resolution-refusals");
var textFacade=typeof(UniformTimestampText);
var textMethods=textFacade.GetMethods(flags);
Check(textFacade.IsPublic&&textFacade.IsAbstract&&textFacade.IsSealed&&textFacade.GetConstructors().Length==0&&
    textMethods.Length==2&&textMethods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-text-static-facade-roster");
var parseTextMethod=textFacade.GetMethod("ParseExact",flags,null,new[]{typeof(string),typeof(string)},null);
var formatTextMethod=textFacade.GetMethod("FormatExact",flags,null,new[]{typeof(TemporalInstant)},null);
Check(parseTextMethod is not null&&parseTextMethod.ReturnType==typeof(TemporalInstant)&&
    parseTextMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"text","scaleId"})&&
    formatTextMethod is not null&&formatTextMethod.ReturnType==typeof(string),"actual-text-signatures");
Func<string,string,TemporalInstant> parseText=UniformTimestampText.ParseExact;
Func<TemporalInstant,string> formatText=UniformTimestampText.FormatExact;
var negativeTextInstant=parseText("1969-12-31T23:59:59.999999999Z",scale);
Check(negativeTextInstant.ScaleId==scale&&Scalar(negativeTextInstant.EpochSeconds,-1,1000000000)&&
    formatText(negativeTextInstant)=="1969-12-31T23:59:59.999999999Z","actual-text-negative-nanosecond");
var canonicalTextInstant=parseText("2024-01-01T00:00:00.125000000+02:00",scale);
Check(formatText(canonicalTextInstant)=="2023-12-31T22:00:00.125Z"&&parseText(formatText(canonicalTextInstant),scale)==canonicalTextInstant,"actual-text-offset-canonicalization");
bool repeatTextRefused=false,negativeZeroTextRefused=false;
try { _=formatText(new TemporalInstant(scale,new ExactRational(1,3))); } catch(ArithmeticException e) { repeatTextRefused=e.GetType()==typeof(ArithmeticException); }
try { _=parseText("1970-01-01T00:00:00-00:00",scale); } catch(FormatException) { negativeZeroTextRefused=true; }
Check(repeatTextRefused&&negativeZeroTextRefused,"actual-text-exactness-and-negative-zero-refusals");
bool textScaleRefused=false;
try { _=parseText("1970-01-01T00:00:00Z","utc"); } catch(ArgumentException e) { textScaleRefused=e.GetType()==typeof(ArgumentException)&&e.ParamName=="scaleId"; }
Check(textScaleRefused,"actual-text-unsupported-scale-refusal");
var serialEnum=typeof(ExcelDateSystem);
Check(serialEnum.IsPublic&&serialEnum.IsEnum&&Enum.GetUnderlyingType(serialEnum)==typeof(int)&&
    Enum.GetNames<ExcelDateSystem>().SequenceEqual(new[]{"Excel1900","Excel1904"})&&
    Enum.GetValues<ExcelDateSystem>().Select(x=>(int)x).SequenceEqual(new[]{1,2}),"actual-excel-date-system-roster");
var serialFacade=typeof(CivilSerialConversions);
var serialMethods=serialFacade.GetMethods(flags);
Check(serialFacade.IsPublic&&serialFacade.IsAbstract&&serialFacade.IsSealed&&serialFacade.GetConstructors().Length==0&&
    serialMethods.Length==4&&serialMethods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-serial-static-facade-roster");
var oleImportMethod=serialFacade.GetMethod("FromOleExact",flags,null,new[]{typeof(ExactRational)},null);
var oleExportMethod=serialFacade.GetMethod("ToOleCanonicalExact",flags,null,new[]{typeof(CivilDateTime)},null);
var excelImportMethod=serialFacade.GetMethod("FromExcelExact",flags,null,new[]{typeof(ExactRational),typeof(ExcelDateSystem)},null);
var excelExportMethod=serialFacade.GetMethod("ToExcelExact",flags,null,new[]{typeof(CivilDateTime),typeof(ExcelDateSystem)},null);
Check(oleImportMethod is not null&&oleImportMethod.ReturnType==typeof(CivilDateTime)&&oleExportMethod is not null&&oleExportMethod.ReturnType==typeof(ExactRational)&&
    excelImportMethod is not null&&excelImportMethod.ReturnType==typeof(CivilDateTime)&&excelImportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"serial","system"})&&
    excelExportMethod is not null&&excelExportMethod.ReturnType==typeof(ExactRational)&&excelExportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"civil","system"}),"actual-serial-signatures");
Func<ExactRational,CivilDateTime> oleImport=CivilSerialConversions.FromOleExact;
Func<CivilDateTime,ExactRational> oleExport=CivilSerialConversions.ToOleCanonicalExact;
Func<ExactRational,ExcelDateSystem,CivilDateTime> excelImport=CivilSerialConversions.FromExcelExact;
Func<CivilDateTime,ExcelDateSystem,ExactRational> excelExport=CivilSerialConversions.ToExcelExact;
var oleNegative=oleImport(new ExactRational(-5,4));
Check(oleNegative.Date==new CivilDate(1899,12,29)&&Scalar(oleNegative.Time.SecondsOfDay,21600,1)&&Scalar(oleExport(oleNegative),-5,4),"actual-ole-negative-fraction");
var oleDuplicate=oleImport(new ExactRational(-1,4));
Check(oleDuplicate==oleImport(new ExactRational(1,4))&&Scalar(oleExport(oleDuplicate),1,4),"actual-ole-canonical-inverse");
var excelShared=excelImport(new ExactRational(1462,1),ExcelDateSystem.Excel1900);
Check(excelShared.Date==new CivilDate(1904,1,1)&&excelShared==excelImport(ExactRational.Zero,ExcelDateSystem.Excel1904)&&
    Scalar(excelExport(excelShared,ExcelDateSystem.Excel1904),0,1),"actual-excel-system-identity");
bool phantomRefused=false,systemRefused=false;
try { _=excelImport(new ExactRational(121,2),ExcelDateSystem.Excel1900); } catch(ArgumentOutOfRangeException e) { phantomRefused=e.ParamName=="serial"; }
try { _=excelImport(ExactRational.One,default); } catch(ArgumentOutOfRangeException e) { systemRefused=e.ParamName=="system"; }
Check(phantomRefused&&systemRefused,"actual-excel-phantom-and-system-refusal");
var julianFacade=typeof(JulianDayConversions);
var julianMethods=julianFacade.GetMethods(flags);
Check(julianFacade.IsPublic&&julianFacade.IsAbstract&&julianFacade.IsSealed&&julianFacade.GetConstructors().Length==0&&
    julianMethods.Length==4&&julianMethods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-julian-static-facade-roster");
var jdImportMethod=julianFacade.GetMethod("FromUniformJulianDayExact",flags,null,new[]{typeof(ExactRational),typeof(string)},null);
var jdExportMethod=julianFacade.GetMethod("ToUniformJulianDayExact",flags,null,new[]{typeof(TemporalInstant)},null);
var mjdImportMethod=julianFacade.GetMethod("FromUniformModifiedJulianDayExact",flags,null,new[]{typeof(ExactRational),typeof(string)},null);
var mjdExportMethod=julianFacade.GetMethod("ToUniformModifiedJulianDayExact",flags,null,new[]{typeof(TemporalInstant)},null);
Check(jdImportMethod is not null&&jdImportMethod.ReturnType==typeof(TemporalInstant)&&jdImportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"julianDay","scaleId"})&&
    jdExportMethod is not null&&jdExportMethod.ReturnType==typeof(ExactRational)&&mjdImportMethod is not null&&mjdImportMethod.ReturnType==typeof(TemporalInstant)&&
    mjdImportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"modifiedJulianDay","scaleId"})&&mjdExportMethod is not null&&mjdExportMethod.ReturnType==typeof(ExactRational),"actual-julian-signatures");
Func<ExactRational,string,TemporalInstant> jdImport=JulianDayConversions.FromUniformJulianDayExact;
Func<TemporalInstant,ExactRational> jdExport=JulianDayConversions.ToUniformJulianDayExact;
Func<ExactRational,string,TemporalInstant> mjdImport=JulianDayConversions.FromUniformModifiedJulianDayExact;
Func<TemporalInstant,ExactRational> mjdExport=JulianDayConversions.ToUniformModifiedJulianDayExact;
var jdOrigin=jdImport(new ExactRational(4881175,2),scale);
Check(jdOrigin.ScaleId==scale&&Scalar(jdOrigin.EpochSeconds,0,1)&&jdOrigin==mjdImport(new ExactRational(40587,1),scale),"actual-julian-epoch-identity");
var jdNoon=jdImport(new ExactRational(2451545,1),scale);
Check(Scalar(jdNoon.EpochSeconds,946728000,1)&&Scalar(jdExport(jdNoon),2451545,1)&&Scalar(mjdExport(jdNoon),103089,2),"actual-julian-computational-noon");
var jdFraction=new TemporalInstant(scale,new ExactRational(-1,7));
Check(jdImport(jdExport(jdFraction),scale)==jdFraction&&mjdImport(mjdExport(jdFraction),scale)==jdFraction&&Scalar(jdExport(jdFraction)-mjdExport(jdFraction),4800001,2),"actual-julian-exact-fraction-inverses");
bool julianScaleRefused=false;
try { _=jdImport(ExactRational.Zero,"tt"); } catch(ArgumentException e) { julianScaleRefused=e.GetType()==typeof(ArgumentException)&&e.ParamName=="scaleId"; }
Check(julianScaleRefused,"actual-julian-unsupported-scale-refusal");
var ntpFieldType=typeof(UniformNtpFields);
var ntpConstructors=ntpFieldType.GetConstructors();
var ntpProperties=ntpFieldType.GetProperties(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.DeclaredOnly);
Check(ntpFieldType.IsPublic&&ntpFieldType.IsSealed&&!ntpFieldType.IsValueType&&ntpConstructors.Length==1&&
    ntpConstructors[0].GetParameters().Select(x=>x.ParameterType).SequenceEqual(new[]{typeof(int),typeof(uint),typeof(uint)})&&
    ntpConstructors[0].GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"era","seconds","fraction"})&&
    ntpConstructors[0].GetParameters().All(x=>!x.IsOptional&&!x.HasDefaultValue),"actual-ntp-field-constructor");
Check(ntpProperties.Length==3&&new[]{("Era",typeof(int)),("Seconds",typeof(uint)),("Fraction",typeof(uint))}.All(x=>
    ntpProperties.Any(p=>p.Name==x.Item1&&p.PropertyType==x.Item2&&!p.CanWrite&&p.GetMethod is { IsPublic:true,IsStatic:false })),"actual-ntp-immutable-fields");
var ntpFacade=typeof(NtpFieldConversions);
var ntpMethods=ntpFacade.GetMethods(flags);
Check(ntpFacade.IsPublic&&ntpFacade.IsAbstract&&ntpFacade.IsSealed&&ntpFacade.GetConstructors().Length==0&&
    ntpMethods.Length==2&&ntpMethods.All(x=>!x.IsGenericMethod&&x.GetParameters().All(p=>!p.IsOptional&&!p.HasDefaultValue)),"actual-ntp-static-facade-roster");
var ntpImportMethod=ntpFacade.GetMethod("FromUniformNtpExact",flags,null,new[]{typeof(UniformNtpFields),typeof(string)},null);
var ntpExportMethod=ntpFacade.GetMethod("ToUniformNtpExact",flags,null,new[]{typeof(TemporalInstant)},null);
Check(ntpImportMethod is not null&&ntpImportMethod.ReturnType==typeof(TemporalInstant)&&ntpImportMethod.GetParameters().Select(x=>x.Name).SequenceEqual(new[]{"fields","scaleId"})&&
    ntpExportMethod is not null&&ntpExportMethod.ReturnType==typeof(UniformNtpFields),"actual-ntp-signatures");
Func<UniformNtpFields,string,TemporalInstant> ntpImport=NtpFieldConversions.FromUniformNtpExact;
Func<TemporalInstant,UniformNtpFields> ntpExport=NtpFieldConversions.ToUniformNtpExact;
var ntpEpoch=ntpImport(new UniformNtpFields(0,2208988800U,0),scale);
Check(ntpEpoch.ScaleId==scale&&Scalar(ntpEpoch.EpochSeconds,0,1)&&ntpExport(ntpEpoch)==new UniformNtpFields(0,2208988800U,0),"actual-ntp-epoch-identity");
var ntpFraction=ntpImport(new UniformNtpFields(0,2208988800U,1),scale);
Check(Scalar(ntpFraction.EpochSeconds,1,4294967296L)&&ntpExport(ntpFraction)==new UniformNtpFields(0,2208988800U,1),"actual-ntp-exact-binary-quantum");
var ntpNegative=new UniformNtpFields(-1,uint.MaxValue,uint.MaxValue);
var ntpRollover=new UniformNtpFields(1,0,0);
Check(ntpExport(ntpImport(ntpNegative,scale))==ntpNegative&&Scalar(ntpImport(ntpRollover,scale).EpochSeconds,2085978496L,1)&&
    ntpExport(ntpImport(ntpRollover,scale))==ntpRollover,"actual-ntp-negative-era-and-rollover");
bool ntpResolutionRefused=false,ntpScaleRefused=false;
try { _=ntpExport(new TemporalInstant(scale,new ExactRational(1,3))); } catch(ArithmeticException e) { ntpResolutionRefused=e.GetType()==typeof(ArithmeticException); }
try { _=ntpImport(new UniformNtpFields(0,0,0),"utc"); } catch(ArgumentException e) { ntpScaleRefused=e.GetType()==typeof(ArgumentException)&&e.ParamName=="scaleId"; }
Check(ntpResolutionRefused&&ntpScaleRefused,"actual-ntp-resolution-and-scale-refusals");
static bool BoundaryRefusesScale(Action action, Type expectedType)
{
    try { action(); return false; }
    catch (ArgumentException error) { return error.GetType()==expectedType&&error.ParamName=="scaleId"; }
}
var boundaryCivil=new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero));
var boundaryFixed=new OffsetCivilDateTime(boundaryCivil,new FixedUtcOffset(0));
var boundaryImports=new Func<string,TemporalInstant>[]
{
    authority=>new TemporalInstant(authority,ExactRational.Zero),
    authority=>boundaryFixed.ToInstant(authority),
    authority=>ClrTickConversions.FromUniformCivilTicks(621355968000000000L,authority),
    authority=>UniformTimestampText.ParseExact("1970-01-01T00:00:00Z",authority),
    authority=>JulianDayConversions.FromUniformJulianDayExact(new ExactRational(4881175,2),authority),
    authority=>JulianDayConversions.FromUniformModifiedJulianDayExact(new ExactRational(40587,1),authority),
    authority=>NtpFieldConversions.FromUniformNtpExact(new UniformNtpFields(0,2208988800U,0),authority)
};
Check(boundaryImports.All(call=>call(scale)==new TemporalInstant(scale,ExactRational.Zero)),"actual-cross-family-uniform-scale-identity");
Check(boundaryImports.All(call=>new[]{"gps","tai","utc","",scale+" ",scale.ToUpperInvariant()}.All(authority=>BoundaryRefusesScale(()=>{_=call(authority);},typeof(ArgumentException)))&&BoundaryRefusesScale(()=>{_=call(null!);},typeof(ArgumentNullException))),"actual-cross-family-unsupported-and-null-scale-refusal");
var boundaryGpsLabel=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1980,1,6),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0));
Check(Scalar(boundaryGpsLabel.ToInstant(scale).EpochSeconds,315964800,1)&&BoundaryRefusesScale(()=>{_=boundaryGpsLabel.ToInstant("gps");},typeof(ArgumentException)),"actual-uniform-civil-label-not-gps");
var boundaryEast=new OffsetCivilDateTime(boundaryCivil,new FixedUtcOffset(3600)).ToInstant(scale);
Check(Scalar(boundaryEast.EpochSeconds,-3600,1)&&Scalar(boundaryEast.DifferenceFrom(boundaryFixed.ToInstant(scale)).Seconds,-3600,1),"actual-explicit-fixed-offset-not-zone-rules");
""";
string[] positiveIds=["actual-unit-roster","actual-static-facade-roster","actual-import-signature","actual-export-signature","actual-typed-negative-nanosecond-import","actual-typed-exact-export","actual-nonintegral-refusal","actual-overflow-refusal","actual-default-unit-refusal","actual-numeric-rounding-signature","actual-numeric-rounding-consumer","actual-rounded-export-signature","actual-immutable-loss-result-roster","actual-typed-rounded-loss-provenance","actual-clr-static-facade-roster","actual-clr-signatures","actual-clr-civil-epoch","actual-clr-civil-bounds","actual-clr-elapsed-signed-range","actual-clr-exact-resolution-refusals","actual-text-static-facade-roster","actual-text-signatures","actual-text-negative-nanosecond","actual-text-offset-canonicalization","actual-text-exactness-and-negative-zero-refusals","actual-text-unsupported-scale-refusal","actual-excel-date-system-roster","actual-serial-static-facade-roster","actual-serial-signatures","actual-ole-negative-fraction","actual-ole-canonical-inverse","actual-excel-system-identity","actual-excel-phantom-and-system-refusal","actual-julian-static-facade-roster","actual-julian-signatures","actual-julian-epoch-identity","actual-julian-computational-noon","actual-julian-exact-fraction-inverses","actual-julian-unsupported-scale-refusal","actual-ntp-field-constructor","actual-ntp-immutable-fields","actual-ntp-static-facade-roster","actual-ntp-signatures","actual-ntp-epoch-identity","actual-ntp-exact-binary-quantum","actual-ntp-negative-era-and-rollover","actual-ntp-resolution-and-scale-refusals","actual-cross-family-uniform-scale-identity","actual-cross-family-unsupported-and-null-scale-refusal","actual-uniform-civil-label-not-gps","actual-explicit-fixed-offset-not-zone-rules"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("import-unit-required","CS7036","_=UniformUnixTimeConversions.FromCount(1000L);"),
    ("export-unit-required","CS7036","_=UniformUnixTimeConversions.ToCountExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero));"),
    ("untyped-import-unit","CS1503","_=UniformUnixTimeConversions.FromCount(1000L,1000);"),
    ("untyped-export-unit","CS1503","_=UniformUnixTimeConversions.ToCountExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),1000);"),
    ("non-count-input","CS1503","_=UniformUnixTimeConversions.FromCount(new ExactRational(1,2),UnixTimeUnit.Seconds);"),
    ("elapsed-is-not-instant","CS1503","_=UniformUnixTimeConversions.ToCountExact(new SignedElapsedDuration(ExactRational.Zero),UnixTimeUnit.Seconds);"),
    ("untyped-count-to-instant","CS0029","TemporalInstant value=1000L; GC.KeepAlive(value);"),
    ("instant-to-untyped-count","CS0029","long value=new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero); GC.KeepAlive(value);"),
    ("result-to-untyped-count","CS0029","long value=UniformUnixTimeConversions.ToCountExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),UnixTimeUnit.Seconds); GC.KeepAlive(value);"),
    ("rounded-policy-required","CS7036","_=UniformUnixTimeConversions.ToCountRounded(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),UnixTimeUnit.Seconds);"),
    ("rounded-unit-required","CS7036","_=UniformUnixTimeConversions.ToCountRounded(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),rounding:DecimalRoundingMode.HalfEven);"),
    ("rounded-untyped-policy","CS1503","_=UniformUnixTimeConversions.ToCountRounded(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),UnixTimeUnit.Seconds,99);"),
    ("numeric-budget-required","CS7036","_=ExactRationalBudget.RoundToInteger(ExactRational.Zero,DecimalRoundingMode.HalfEven);"),
    ("numeric-policy-required","CS7036","_=ExactRationalBudget.RoundToInteger(ExactRational.Zero,maxBits:4096);"),
    ("rounded-result-not-count","CS0029","long value=UniformUnixTimeConversions.ToCountRounded(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),UnixTimeUnit.Seconds,DecimalRoundingMode.HalfEven); GC.KeepAlive(value);"),
    ("rounded-error-is-readonly","CS0200","var value=UniformUnixTimeConversions.ToCountRounded(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),UnixTimeUnit.Seconds,DecimalRoundingMode.HalfEven); value.Error=default;"),
    ("civil-ticks-scale-required","CS7036","_=ClrTickConversions.FromUniformCivilTicks(621355968000000000L);"),
    ("civil-ticks-not-bcl-datetime","CS1503","_=ClrTickConversions.FromUniformCivilTicks(DateTime.UnixEpoch,TemporalInstant.UniformUnixSecondsScaleId);"),
    ("elapsed-ticks-not-bcl-timespan","CS1503","_=ClrTickConversions.FromElapsedTicks(TimeSpan.Zero);"),
    ("elapsed-not-civil-instant","CS1503","_=ClrTickConversions.ToUniformCivilTicksExact(new SignedElapsedDuration(ExactRational.Zero));"),
    ("instant-not-elapsed-duration","CS1503","_=ClrTickConversions.ToElapsedTicksExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero));"),
    ("elapsed-import-not-instant","CS0029","TemporalInstant value=ClrTickConversions.FromElapsedTicks(1L); GC.KeepAlive(value);"),
    ("civil-import-not-elapsed","CS0029","SignedElapsedDuration value=ClrTickConversions.FromUniformCivilTicks(621355968000000000L,TemporalInstant.UniformUnixSecondsScaleId); GC.KeepAlive(value);"),
    ("text-scale-required","CS7036","_=UniformTimestampText.ParseExact(\"1970-01-01T00:00:00Z\");"),
    ("civil-label-not-text","CS1503","_=UniformTimestampText.ParseExact(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),TemporalInstant.UniformUnixSecondsScaleId);"),
    ("elapsed-not-formattable-instant","CS1503","_=UniformTimestampText.FormatExact(new SignedElapsedDuration(ExactRational.Zero));"),
    ("parsed-instant-not-string","CS0029","string value=UniformTimestampText.ParseExact(\"1970-01-01T00:00:00Z\",TemporalInstant.UniformUnixSecondsScaleId); GC.KeepAlive(value);"),
    ("formatted-text-not-instant","CS0029","TemporalInstant value=UniformTimestampText.FormatExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero)); GC.KeepAlive(value);"),
    ("excel-import-system-required","CS7036","_=CivilSerialConversions.FromExcelExact(ExactRational.One);"),
    ("excel-export-system-required","CS7036","_=CivilSerialConversions.ToExcelExact(new CivilDateTime(new CivilDate(1904,1,1),new CivilTime(ExactRational.Zero)));"),
    ("excel-system-not-untyped-number","CS1503","_=CivilSerialConversions.FromExcelExact(ExactRational.One,99);"),
    ("ole-binary64-not-exact-rational","CS1503","_=CivilSerialConversions.FromOleExact(0.25d);"),
    ("ole-civil-label-not-instant","CS0029","TemporalInstant value=CivilSerialConversions.FromOleExact(ExactRational.Zero); GC.KeepAlive(value);"),
    ("excel-civil-label-not-instant","CS0029","TemporalInstant value=CivilSerialConversions.FromExcelExact(ExactRational.One,ExcelDateSystem.Excel1900); GC.KeepAlive(value);"),
    ("instant-not-ole-civil-label","CS1503","_=CivilSerialConversions.ToOleCanonicalExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero));"),
    ("instant-not-excel-civil-label","CS1503","_=CivilSerialConversions.ToExcelExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero),ExcelDateSystem.Excel1900);"),
    ("julian-scale-required","CS7036","_=JulianDayConversions.FromUniformJulianDayExact(ExactRational.Zero);"),
    ("modified-julian-scale-required","CS7036","_=JulianDayConversions.FromUniformModifiedJulianDayExact(ExactRational.Zero);"),
    ("julian-binary64-not-exact-rational","CS1503","_=JulianDayConversions.FromUniformJulianDayExact(2440587.5d,TemporalInstant.UniformUnixSecondsScaleId);"),
    ("julian-elapsed-not-instant","CS1503","_=JulianDayConversions.ToUniformJulianDayExact(new SignedElapsedDuration(ExactRational.Zero));"),
    ("julian-day-not-implicit-instant","CS0029","TemporalInstant value=JulianDayConversions.ToUniformJulianDayExact(new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero)); GC.KeepAlive(value);"),
    ("modified-julian-instant-not-untyped-day","CS0029","ExactRational value=JulianDayConversions.FromUniformModifiedJulianDayExact(ExactRational.Zero,TemporalInstant.UniformUnixSecondsScaleId); GC.KeepAlive(value);"),
    ("ntp-era-required","CS7036","_=new UniformNtpFields(seconds:0U,fraction:0U);"),
    ("ntp-fraction-required","CS7036","_=new UniformNtpFields(0,0U);"),
    ("ntp-fraction-field-width","CS1503","_=new UniformNtpFields(0,0U,4294967296L);"),
    ("ntp-seconds-field-width","CS1503","_=new UniformNtpFields(0,4294967296L,0U);"),
    ("ntp-scale-required","CS7036","_=NtpFieldConversions.FromUniformNtpExact(new UniformNtpFields(0,0U,0U));"),
    ("ntp-fields-not-instant","CS0029","TemporalInstant value=new UniformNtpFields(0,0U,0U); GC.KeepAlive(value);"),
    ("ntp-raw-count-not-fields","CS1503","_=NtpFieldConversions.FromUniformNtpExact(0L,TemporalInstant.UniformUnixSecondsScaleId);"),
    ("ntp-era-readonly","CS0200","var value=new UniformNtpFields(0,0U,0U); value.Era=1;"),
    ("instant-requires-scale","CS7036","_=new TemporalInstant(epochSeconds:ExactRational.Zero);"),
    ("civil-projection-requires-scale","CS7036","_=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0)).ToInstant();"),
    ("bcl-instant-not-implicit","CS0029","TemporalInstant value=DateTimeOffset.UnixEpoch; GC.KeepAlive(value);"),
    ("named-zone-not-fixed-offset","CS0029","FixedUtcOffset value=TimeZoneInfo.Utc; GC.KeepAlive(value);"),
    ("civil-projection-requires-offset","CS7036","_=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)));"),
    ("local-civil-not-instant","CS0029","TemporalInstant value=new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)); GC.KeepAlive(value);"),
    ("named-zone-not-offset-argument","CS1503","_=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),TimeZoneInfo.Utc);"),
};
var rows=new List<string>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Scientific;\nusing Dw.Tools.Math.Temporal;\n"+item.Body+"\n");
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
            .Where(x=>x.StartsWith("TEMPORAL-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"TEMPORAL-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS830-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="4"&&locations[0].Code==item.Diagnostic&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add("case="+item.Id+"\nexpectedDiagnostic="+item.Diagnostic+"\nbody="+item.Body+
        "\nexit="+build.Exit+"\ndiagnostics="+string.Join(",",diagnostics)+
        "\nlocations="+string.Join(";",locations.Select(x=>x.Line+":"+x.Column+":"+x.Code))+
        "\nbuildOutput:\n"+build.Output+"\nruntimeOutput:\n"+runtime);
    Console.WriteLine("MATH-RS830-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
}
Console.WriteLine("MATH-RS830-ORACLE|id=U09|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=Q08|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=K09|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=O06|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=E09|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=E10|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=J06|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=N05|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=N06|PASS");
Console.WriteLine("MATH-RS830-ORACLE|id=X04|disposition=deferred-C04|separation=PASS");
Need(SourceFiles().SequenceEqual(sourcePaths,StringComparer.Ordinal)&&
    sourceHashes.All(x=>Hash(x.Key)==x.Value)&&Hash(lockPath)==lockHash,
    "source graph, policy files and locks unchanged");
foreach(var name in assemblies)
{
    var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    Need(Hash(original)==binaryHashes[name]&&Hash(Path.Combine(referenceRoot,name+".dll"))==binaryHashes[name],
        "source and consumer reference unchanged "+name);
}
var evidenceLines=new List<string>
{
    "schemaVersion=1","sdkBaseline="+sdkBaseline,"sdk="+sdk,"tfm=net11.0","language=15.0",
    "sourceProjects="+scientificProject+";"+temporalProject,"consumerLockSha256="+lockHash,
    "lockedRestore=true","auditEnabled=true","actualBinaryReferences=true","prototypeRedeclarations=false",
    "productionChanged=false","representationGreenCompiledQualification=true","providerAdmission=false","publication=false",
    "sourceRestore:\n"+sourceRestore,"sourceBuild:\n"+sourceBuild
};
foreach(var pair in sourceHashes.OrderBy(x=>x.Key,StringComparer.Ordinal))
    evidenceLines.Add("source="+Path.GetRelativePath(repo,pair.Key).Replace('\\','/')+"|sha256="+pair.Value);
foreach(var pair in binaryHashes.OrderBy(x=>x.Key,StringComparer.Ordinal))
    evidenceLines.Add("assembly="+pair.Key+"|sha256="+pair.Value);
evidenceLines.AddRange(rows);
string evidence=string.Join("\n",evidenceLines)+"\n";
var evidencePath=Path.Combine(root,"compiler-report.txt");
Need(System.Text.Encoding.UTF8.GetByteCount(evidence)<=2097152,"report bound");
File.WriteAllText(evidencePath,evidence,new System.Text.UTF8Encoding(false));
Console.WriteLine("MATH-RS830-BOUNDARY-GREEN-COMPILER|positive=51|compileNegatives=57|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256="+Hash(evidencePath)+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
