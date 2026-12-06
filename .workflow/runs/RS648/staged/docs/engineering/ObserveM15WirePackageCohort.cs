#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string core = "dw.quantities";
const string expression = "dw.quantities.expression";
const string standard = "dw.quantities.standard";
const string baseVersion = "20260.20261102.1001";
const string standardVersion = "20260.20261103.1001";
var rows = new (string Id, string Version, int Bytes, string ArchiveSha, string DllSha, string[] Dependencies)[]
{
    (core, baseVersion, 14747, "e8ab26619c72e0f683088ca5e3af1b5c02a01e5ad0793b0bde620ec6eafcf81d", "c7c729bfb97c295a23c5b84760326166bc4f9a876b8d602eee68b71a1ab9f8b4", []),
    (expression, baseVersion, 13951, "d4eda8b7704093cc908056c3d998662931060e7ebf8e4a98b8057e6dab2cecae", "f19c71d1313388f8cf3f05661ef78aaac8687d5230ed5673207f8fc0c9ff03e1", [core]),
    (standard, standardVersion, 13604, "c600644b960b164f0f48c4088924d9d31b9b73c9e3d973e86d088c080a809b75", "5936468ecbcd8d8c27c04fe07ac8ca1e69dbebc9b7aa5145684f4ddf747fae0d", [core, expression])
};
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS648: " + detail);
}
static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
static string ProjectPath(string id) => Path.GetFullPath(Path.Combine("src", "projects", id, id + ".csproj"));
static string Field(XDocument doc, string key) => doc.Descendants(key).Single().Value;
static byte[] ReadArchive(string file, int bytes, string sha)
{
    var info = new FileInfo(file);
    Need(info.Exists && info.Length == bytes && (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) == 0, "missing, redirected or wrong archive length: " + file);
    var content = File.ReadAllBytes(file);
    Need(content.Length == bytes && Hash(content) == sha, "archive identity mismatch: " + file);
    return content;
}
using (var sdk = new Process { StartInfo = new ProcessStartInfo
{
    FileName = "dotnet", WorkingDirectory = Directory.GetCurrentDirectory(), UseShellExecute = false,
    RedirectStandardOutput = true, RedirectStandardError = true
}})
{
    sdk.StartInfo.ArgumentList.Add("--version");
    Need(sdk.Start(), "SDK command unavailable");
    var stdout = sdk.StandardOutput.ReadToEndAsync();
    var stderr = sdk.StandardError.ReadToEndAsync();
    if (!sdk.WaitForExit(30000)) { sdk.Kill(entireProcessTree: true); throw new TimeoutException("SDK query"); }
    Need(sdk.ExitCode == 0 && stdout.GetAwaiter().GetResult().Trim() == "11.0.100", "SDK mismatch: " + stderr.GetAwaiter().GetResult());
}
var props = XDocument.Load("Directory.Build.props");
Need(Field(props, "TargetFramework") == "net11.0" && Field(props, "LangVersion") == "15.0", "source framework/language changed");
foreach (var row in rows)
{
    var path = ProjectPath(row.Id);
    var project = XDocument.Load(path);
    Need(Field(project, "PackageId") == row.Id && Field(project, "AssemblyName") == row.Id &&
        Field(project, "Version") == "0.2.0-preview.1" && Field(project, "IsPackable") == "true" &&
        !project.Descendants("PackageReference").Any() && !project.Descendants("PackageVersion").Any(), "source identity: " + row.Id);
    var dependencies = project.Descendants("ProjectReference").Select(reference =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, (string?)reference.Attribute("Include") ?? throw new InvalidDataException("Missing reference"))))
        .OrderBy(x => x, StringComparer.Ordinal).ToArray();
    Need(dependencies.SequenceEqual(row.Dependencies.Select(ProjectPath).OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal), "source graph: " + row.Id);
    Console.WriteLine("MATH-RS648-SOURCE|id=" + row.Id + "|tfm=net11.0|deps=" + string.Join(",", row.Dependencies) + "|PASS");
}
var feed = Environment.GetEnvironmentVariable("NUGET_LOCAL");
Need(!string.IsNullOrWhiteSpace(feed) && Path.IsPathFullyQualified(feed) && Directory.Exists(feed), "NUGET_LOCAL must be an existing absolute private feed");
Need((File.GetAttributes(feed!) & FileAttributes.ReparsePoint) == 0, "redirected feed root");
var wireNames = new[] { "ExactRationalWireCodec", "ExactQuantityWireCodec", "ExactQuantityWireValue" };
foreach (var row in rows)
{
    var path = Path.Combine(feed!, row.Id + "." + row.Version + ".nupkg");
    var bytes = ReadArchive(path, row.Bytes, row.ArchiveSha);
    using var archive = new ZipArchive(new MemoryStream(bytes, writable: false), ZipArchiveMode.Read);
    var descriptor = archive.Entries.Single(entry => entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));
    Need(descriptor.Length > 0 && descriptor.Length <= 65536, "nuspec budget: " + row.Id);
    using var descriptorStream = descriptor.Open();
    var xml = XDocument.Load(descriptorStream).Root ?? throw new InvalidDataException("Missing nuspec");
    var ns = xml.Name.Namespace;
    var metadata = xml.Element(ns + "metadata") ?? throw new InvalidDataException("Missing metadata");
    Need(metadata.Element(ns + "id")?.Value == row.Id && metadata.Element(ns + "version")?.Value == row.Version, "nuspec identity: " + row.Id);
    var deps = metadata.Descendants(ns + "dependency").ToArray();
    Need(deps.Select(d => (string?)d.Attribute("id") ?? "").OrderBy(x => x, StringComparer.Ordinal)
        .SequenceEqual(row.Dependencies.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal) &&
        deps.All(d => (string?)d.Attribute("version") == "[" + baseVersion + "]"), "historical exact dependency graph: " + row.Id);
    var binary = archive.Entries.Where(entry => entry.FullName.StartsWith("lib/", StringComparison.Ordinal) &&
        entry.FullName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).Single();
    Need(binary.FullName == "lib/net10.0/" + row.Id + ".dll" && binary.Length > 0 && binary.Length <= 1048576, "historical binary asset: " + row.Id);
    using var dllStream = binary.Open();
    using var dll = new MemoryStream();
    dllStream.CopyTo(dll);
    Need(Hash(dll.ToArray()) == row.DllSha, "historical DLL identity: " + row.Id);
    dll.Position = 0;
    using var pe = new PEReader(dll);
    Need(pe.HasMetadata, "missing PE metadata: " + row.Id);
    var reader = pe.GetMetadataReader();
    Need(reader.IsAssembly && reader.GetString(reader.GetAssemblyDefinition().Name) == row.Id, "assembly identity: " + row.Id);
    Need(!reader.TypeDefinitions.Any(handle => wireNames.Contains(reader.GetString(reader.GetTypeDefinition(handle).Name), StringComparer.Ordinal)), "unexpected historical wire type: " + row.Id);
    Console.WriteLine("MATH-RS648-HISTORICAL|id=" + row.Id + "|version=" + row.Version + "|bytes=" + row.Bytes + "|archiveSha256=" + row.ArchiveSha + "|dllSha256=" + row.DllSha + "|tfm=net10.0|wireTypesAbsent=true|exactDeps=" + deps.Length + "|PASS");
}
foreach (var row in rows)
    _ = ReadArchive(Path.Combine(feed!, row.Id + "." + row.Version + ".nupkg"), row.Bytes, row.ArchiveSha);
foreach (var tool in new[] { "nuget-candidate", "nuget-expression-candidate", "nuget-electrochemical-candidate", "nuget-electrochemical-release" })
{
    var toolRoot = Path.Combine("tools", "dw.tools.math." + tool);
    var versions = XDocument.Load(Path.Combine(toolRoot, "Directory.Packages.props"));
    var pin = versions.Descendants("PackageVersion").Single(x => (string?)x.Attribute("Include") == "Dw.Tools.NuGet");
    Need((string?)pin.Attribute("Version") == "[20260.20261026.1010]", "review changed shared helper pin: " + tool);
    Console.WriteLine("MATH-RS648-HELPER|tool=" + tool + "|pin=20260.20261026.1010|historicalOnly=true|PASS");
}
foreach (var tool in new[] { "nuget-expression-candidate", "nuget-electrochemical-candidate" })
{
    var source = File.ReadAllText(Path.Combine("tools", "dw.tools.math." + tool, "Program.cs"));
    Need(source.Contains(baseVersion, StringComparison.Ordinal) && source.Contains("lib/net10.0/", StringComparison.Ordinal) &&
        source.Contains("NuGetAudit=false", StringComparison.Ordinal), "historical candidate route changed: " + tool);
}
var projection = File.ReadAllText("docs/engineering/ProbeM12ModernizedPackageCandidates.cs");
Need(projection.Contains("20260.20261202.1001-rs573", StringComparison.Ordinal) &&
    projection.Contains("NuGetAudit=true", StringComparison.Ordinal) &&
    projection.Contains("--locked-mode", StringComparison.Ordinal) &&
    projection.Contains("lib/net11.0/", StringComparison.Ordinal), "modernized projection changed");
Console.WriteLine("MATH-RS648-COHORT|sdk=11.0.100|historicalPackages=3|historicalBytes=42302|historicalEdges=3|sourcePackages=3|sourceEdges=3|historicalWireTypesAbsent=true|feedRechecked=true|newVersionSelected=false|candidateBuilt=false|publication=false|PASS");
