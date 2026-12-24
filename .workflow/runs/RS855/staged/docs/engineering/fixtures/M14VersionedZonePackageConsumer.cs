using System.Globalization;
using System.Runtime.InteropServices;
using dw.quantities;
using Dw.Tools.Math.Temporal;
using Dw.Tools.Math.Temporal.Zones;

if(args.Length!=1)throw new ArgumentException("Expected explicit test culture.");
var culture=CultureInfo.GetCultureInfo(args[0]);
CultureInfo.CurrentCulture=culture;
CultureInfo.CurrentUICulture=culture;
static void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException(reason);
}
static void Refuse<T>(Action action) where T:Exception
{
    try { action(); }
    catch(T error) when(error.GetType()==typeof(T)){return;}
    throw new InvalidDataException("Expected exact refusal "+typeof(T).Name);
}
static TemporalInstant Point(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
static CivilDateTime Label(int y,int m,int d,long n,long denominator=1)=>
    new(new CivilDate(y,m,d),new CivilTime(new ExactRational(n,denominator)));
static string Coordinate(TemporalInstant point)=>point.EpochSeconds.Numerator.ToString(CultureInfo.InvariantCulture)+"/"+
    point.EpochSeconds.Denominator.ToString(CultureInfo.InvariantCulture);
var platform=OperatingSystem.IsWindows()?"Windows":OperatingSystem.IsLinux()?"Linux":"Unsupported";
Need(platform!="Unsupported","Unsupported test platform.");
var ambient=TimeZoneInfo.Local;
var ambientOffset=(long)ambient.GetUtcOffset(new DateTimeOffset(2024,1,15,12,0,0,TimeSpan.Zero)).TotalSeconds;
Need(CultureInfo.CurrentCulture.Name==args[0]&&CultureInfo.CurrentUICulture.Name==args[0],"Culture selection differs.");
Console.WriteLine(FormattableString.Invariant($"MATH-RS855-ENV|platform={platform}|culture={CultureInfo.CurrentCulture.Name}|zone={ambient.Id}|offset={ambientOffset}|runtime={RuntimeInformation.FrameworkDescription}|architecture={RuntimeInformation.ProcessArchitecture}"));

var rules=new ZoneRulesetIdentity("iana-tzdb-nzd","2026f","b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
var mapping=new WindowsZoneMappingIdentity("49","2021a","03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
var source=VersionedZoneSource.Open(rules,mapping);
var brussels=new VersionedZoneId(rules,"Europe/Brussels");
var label=Label(2024,10,27,9000);
var fold=source.MapLocal(brussels,label);
Need(fold.Count==2&&fold.Zone==brussels&&fold.LocalDateTime==label,"E01 fold identity/cardinality");
var earlier=fold.Resolve(ZoneLocalResolutionPolicy.Earlier);
var later=fold.Resolve(ZoneLocalResolutionPolicy.Later);
Need(earlier.Instant==Point(1729989000)&&later.Instant==Point(1729992600)&&
    earlier.OffsetLabel.Offset.Seconds==7200&&later.OffsetLabel.Offset.Seconds==3600&&
    earlier.Zone==brussels&&later.Zone==brussels&&
    earlier.OffsetLabel.LocalDateTime==label&&later.OffsetLabel.LocalDateTime==label,"E01 literal candidates");
Refuse<InvalidOperationException>(()=>fold.Resolve(ZoneLocalResolutionPolicy.Strict));
Console.WriteLine(FormattableString.Invariant($"MATH-RS855-SEMANTIC|id=E01|zone={fold.Zone.ZoneId}|count={fold.Count}|first={Coordinate(earlier.Instant)}|firstOffset={earlier.OffsetLabel.Offset.Seconds}|second={Coordinate(later.Instant)}|secondOffset={later.OffsetLabel.Offset.Seconds}|strictRefusal=true|PASS"));

Need(source.Ruleset==rules&&source.WindowsMapping==mapping,"E02 source identity");
var raw=source.MapWindows(mapping,"Romance Standard Time","ES");
Need(raw.Ruleset==rules&&raw.Mapping==mapping&&raw.WindowsId=="Romance Standard Time"&&raw.Territory=="ES"&&
    raw.RawZoneIds.SequenceEqual(new[]{"Europe/Madrid","Africa/Ceuta"},StringComparer.Ordinal),"E02 mapping identity/order");
var alias=new VersionedZoneId(rules,"Asia/Katmandu");
var aliasValue=source.AtInstant(alias,Point(-2208988800L));
Need(aliasValue.Zone==alias&&aliasValue.OffsetLabel.Offset.Seconds==20476&&aliasValue.OffsetLabel.LocalDateTime==Label(1900,1,1,20476)&&
    source.Canonicalize(alias).ZoneId=="Asia/Kathmandu","E02 alias/historical projection");
var exact=source.AtInstant(brussels,Point(1,1000000000));
Need(exact.Instant==Point(1,1000000000)&&exact.OffsetLabel.LocalDateTime==Label(1970,1,1,3600000000001L,1000000000)&&
    source.MapLocal(brussels,exact.OffsetLabel.LocalDateTime).Resolve(ZoneLocalResolutionPolicy.Strict)==exact,"E02 exact roundtrip");
var gap=source.MapLocal(brussels,Label(2024,3,31,9000));
Need(gap.Count==0&&gap.First is null&&gap.Second is null,"E02 gap");
Refuse<InvalidOperationException>(()=>gap.Resolve(ZoneLocalResolutionPolicy.Earlier));
Refuse<ArithmeticException>(()=>source.AtInstant(brussels,Point(1,3)));
Refuse<NotSupportedException>(()=>VersionedZoneSource.Open(new(rules.DatasetId,"2025a",rules.ContentSha256),mapping));
Refuse<KeyNotFoundException>(()=>source.MapWindows(mapping,"Romance Standard Time","US"));
Console.WriteLine(FormattableString.Invariant($"MATH-RS855-SEMANTIC|id=E02|rules={source.Ruleset.DatasetId}:{source.Ruleset.Version}:{source.Ruleset.ContentSha256}|mapping={source.WindowsMapping.Version}:{source.WindowsMapping.MappingTzdbVersion}:{source.WindowsMapping.ContentSha256}|raw={string.Join(",",raw.RawZoneIds)}|alias={aliasValue.Zone.ZoneId}|offset={aliasValue.OffsetLabel.Offset.Seconds}|exact={Coordinate(exact.Instant)}|gap={gap.Count}|refusals=InvalidOperationException,ArithmeticException,NotSupportedException,KeyNotFoundException|PASS"));

Refuse<ArgumentNullException>(()=>source.AtInstant(null!,Point(0)));
Refuse<ArgumentNullException>(()=>source.MapLocal(null!,label));
Refuse<ArgumentNullException>(()=>new VersionedZoneId(rules,null!));
Refuse<ArgumentException>(()=>new VersionedZoneId(rules,""));
Refuse<KeyNotFoundException>(()=>source.AtInstant(new(rules,"Unknown/Zone"),Point(0)));
Console.WriteLine("MATH-RS855-SEMANTIC|id=E03|missingAuthorityRefused=true|unknownAuthorityRefused=true|PASS");

var at=typeof(VersionedZoneSource).GetMethod("AtInstant",new[]{typeof(VersionedZoneId),typeof(TemporalInstant)});
var map=typeof(VersionedZoneSource).GetMethod("MapLocal",new[]{typeof(VersionedZoneId),typeof(CivilDateTime)});
Need(at is not null&&map is not null&&!at.IsStatic&&!map.IsStatic,"E04 explicit named-zone signatures");
Need(typeof(VersionedZoneSource).GetMethods().Where(m=>m.Name is "AtInstant" or "MapLocal")
    .All(m=>m.GetParameters()[0].ParameterType==typeof(VersionedZoneId)),"E04 no offset overload");
Need(typeof(FixedUtcOffset)!=typeof(VersionedZoneId),"E04 distinct types");
var fixedLabel=new OffsetCivilDateTime(Label(1970,1,1,3600),new FixedUtcOffset(3600));
Need(fixedLabel.ToInstant(TemporalInstant.UniformUnixSecondsScaleId)==Point(0),"E04 fixed-offset control");
Console.WriteLine("MATH-RS855-SEMANTIC|id=E04|namedZoneRequired=true|fixedOffsetDistinct=true|PASS");

var loaded = new[] { typeof(ExactRational).Assembly, typeof(TemporalInstant).Assembly, typeof(VersionedZoneSource).Assembly,
    AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetName().Name == "NodaTime") };
foreach (var assembly in loaded)
{
    var digest = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(assembly.Location)));
    Console.WriteLine("MATH-RS855-LOADED|id=" + assembly.GetName().Name + "|sha256=" + digest + "|PASS");
}
