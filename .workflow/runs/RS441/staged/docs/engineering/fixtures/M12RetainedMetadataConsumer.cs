using System.Security.Cryptography;
using System.Text.Json;
using Dw.Tools.NuGet;

if (args.Length != 3) throw new ArgumentException("Expected evidence, provider DLL hash, output directory.");
static void Need(bool ok,string reason)
{
    if (!ok) throw new InvalidDataException("M12 retained metadata: " + reason);
}
static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string Hash(string path)
{
    using var input = File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(input));
}
static string Text(JsonElement value,string name) => value.GetProperty(name).GetString() ??
    throw new InvalidDataException("Missing " + name);
var evidencePath = Path.GetFullPath(args[0]);
using var doc = JsonDocument.Parse(File.ReadAllText(evidencePath));
var root = doc.RootElement;
var repo = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(evidencePath)!,"..",".."));
Need(Text(root,"sourceResultCommit") == "5231f20c8157615fe306b53910706e810dba6a18" &&
    Text(root,"workspace") == "build/artifacts/m12-rs440-f592afe88f61","Evidence identity differs.");
var work = Path.Combine(repo,Text(root,"workspace"));
Need(Hash(Path.Combine(work,"source-snapshot.json")) == Text(root,"sourceSnapshotSha256") &&
    Hash(Path.Combine(work,"assembly-identities.json")) == Text(root,"identityReportSha256"),"Retained witness digest differs.");
var witnesses = root.GetProperty("assemblies").EnumerateArray().ToArray();
Need(witnesses.Length == 13 && witnesses.Select(x=>Text(x,"assemblyName")).Distinct(StringComparer.Ordinal).Count() == 13,"Witness roster differs.");
var provider = typeof(DotNetAssemblyMetadataReader).Assembly;
Need(Hash(provider.Location) == args[1] && args[1] == "b16d2e96f45862fbb0feb11d85b58d4a3a452555cd06444e3d6d53285de9bb61","Loaded provider differs.");
var limits = DotNetAssemblyInspectionPolicy.Default with { IncludePublicMethods = true, IncludePublicMembers = true };
var output = Path.GetFullPath(args[2]);
Directory.CreateDirectory(output);
var count = 0;
var refused = 0;
long total = 0;
var expected = new Dictionary<string,string>(StringComparer.Ordinal);
foreach (var w in witnesses)
{
    var name = Text(w,"assemblyName");
    Need(name.All(c=>char.IsAsciiLetterOrDigit(c)||c=='.') && name.Length > 0,"Unsafe assembly name.");
    var relative = Text(w,"targetPath");
    Need(relative == "build/artifacts/bin/" + name + "/Release/net11.0/" + name + ".dll","Unexpected target path.");
    var binary = Path.Combine(work,relative);
    var assets = Path.Combine(work,"build","artifacts","obj",name,"project.assets.json");
    Need(new FileInfo(binary).Length == w.GetProperty("byteCount").GetInt64() &&
        new FileInfo(binary).Length is > 0 and <= 67_108_864 && Hash(binary) == Text(w,"sha256") &&
        Hash(assets) == Text(w,"assetsSha256"),"Retained binary or assets drift: " + name);
    expected.Add(binary,Text(w,"sha256"));
    expected.Add(assets,Text(w,"assetsSha256"));
}
Console.WriteLine("MATH-RS441-REHASH|assemblies=13|assets=13|snapshot=PASS|identityReport=PASS|PASS");
foreach (var w in witnesses)
{
    var name = Text(w,"assemblyName");
    var binary = Path.Combine(work,Text(w,"targetPath"));
    var bytes = File.ReadAllBytes(binary);
    Need(Sha(bytes) == Text(w,"sha256"),"Binary changed before observation.");
    var outcome = DotNetAssemblyMetadataReader.Read(bytes,limits,CancellationToken.None);
    string status;
    int types = 0, methods = 0, members = 0;
    object record;
    if (outcome is DotNetAssemblyInspectionOutcome.Success success)
    {
        var assembly = success.Assembly;
        Need(assembly.Name == name && assembly.Version == Text(w,"assemblyVersion") &&
            assembly.ModuleVersionId == Guid.Parse(Text(w,"mvid")) && assembly.SourceBytes == bytes.Length,"Reader identity differs: " + name);
        var ms = assembly.Methods ?? throw new InvalidDataException("Methods absent.");
        var ds = assembly.Members ?? throw new InvalidDataException("Members absent.");
        Need(ms.Select(x=>x.MetadataToken).Concat(ds.Select(x=>x.MetadataToken)).Distinct().Count() == ms.Count + ds.Count,
            "Duplicate returned metadata token: " + name);
        types = assembly.Types.Count;
        methods = ms.Count;
        members = ds.Count;
        status = "bounded-success";
        record = new { assemblyName = name, sha256 = Text(w,"sha256"), status, assembly, completeInventory = false };
        count++;
    }
    else if (outcome is DotNetAssemblyInspectionOutcome.Failure failure)
    {
        status = "refused-" + failure.Kind;
        record = new { assemblyName = name, sha256 = Text(w,"sha256"), status, completeInventory = false };
        refused++;
    }
    else throw new InvalidDataException("Unknown provider outcome.");
    var json = JsonSerializer.SerializeToUtf8Bytes(record);
    total += json.Length;
    Need(total <= 16_777_216,"Observation exceeds aggregate report budget.");
    var path = Path.Combine(output,name + ".json");
    File.WriteAllBytes(path,json);
    Console.WriteLine("MATH-RS441-DECLARATIONS|" + JsonSerializer.Serialize(new
    {
        assemblyName = name, assemblySha256 = Text(w,"sha256"), status, reportedTypes = types, publicMethods = methods,
        publicMembers = members, reportSha256 = Hash(path), reportBytes = json.Length, completeInventory = false
    }));
}
Need(count + refused == 13 && expected.All(x=>Hash(x.Key)==x.Value) &&
    Hash(Path.Combine(work,"source-snapshot.json")) == Text(root,"sourceSnapshotSha256") &&
    Hash(Path.Combine(work,"assembly-identities.json")) == Text(root,"identityReportSha256") &&
    Hash(provider.Location) == args[1],"Post-observation drift.");
Console.WriteLine("MATH-RS441-BOUNDED-METADATA|assemblies=13|success=" + count + "|refused=" + refused +
    "|reportBytes=" + total + "|completeInventory=false|publication=false|PASS");
