using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Xml.Linq;

const string source = "https://api.nuget.org/v3-flatcontainer/nodatime/3.3.7/nodatime.3.3.7.nupkg";
const string packageName = "nodatime.3.3.7.nupkg";
const long limit = 64L * 1024 * 1024;
string directory = Path.GetFullPath("build/artifacts/m14-rs789-nodatime-3.3.7");
Directory.CreateDirectory(directory);
string retained = Path.Combine(directory, packageName);
string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + "-" + packageName);
static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
static string Hash(Stream stream) => Convert.ToHexStringLower(SHA256.HashData(stream));
static string HashFile(string path)
{
    using var stream = File.OpenRead(path);
    return Hash(stream);
}
static string HashEntry(ZipArchiveEntry entry)
{
    using var stream = entry.Open();
    return Hash(stream);
}
static XElement Child(XElement parent, string name) =>
    parent.Elements().Single(e => e.Name.LocalName == name);
static string Attr(XElement element, string name) =>
    (string?)element.Attribute(name) ?? throw new InvalidOperationException("Missing attribute " + name);
try
{
    using (var handler = new HttpClientHandler { AllowAutoRedirect = false })
    using (var http = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(3) })
    using (var response = await http.GetAsync(source, HttpCompletionOption.ResponseHeadersRead))
    {
        Require(response.StatusCode == HttpStatusCode.OK, "Exact source refused: HTTP " + (int)response.StatusCode);
        long? advertised = response.Content.Headers.ContentLength;
        Require(advertised is null || (advertised > 0 && advertised <= limit), "Invalid advertised archive size");
        using var read = await response.Content.ReadAsStreamAsync();
        using var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        byte[] buffer = new byte[81920];
        long count = 0;
        int n;
        using var transferDeadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        while ((n = await read.ReadAsync(buffer.AsMemory(), transferDeadline.Token)) > 0)
        {
            count += n;
            Require(count <= limit, "Archive size limit exceeded");
            await output.WriteAsync(buffer.AsMemory(0, n), transferDeadline.Token);
        }
        Require(count > 0 && (advertised is null || count == advertised.Value), "Incomplete archive transfer");
        output.Flush(flushToDisk: true);
    }
    string archiveHash = HashFile(temporary);
    long archiveLength = new FileInfo(temporary).Length;
    Console.WriteLine($"source={source}; package=NodaTime; version=3.3.7; bytes={archiveLength}; sha256={archiveHash}");
    using (var zip = ZipFile.OpenRead(temporary))
    {
        Require(zip.Entries.Select(e => e.FullName).Distinct(StringComparer.OrdinalIgnoreCase).Count() == zip.Entries.Count,
            "Duplicate ZIP entries");
        var nuspec = zip.Entries.Single(e => e.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase) && !e.FullName.Contains('/'));
        Require(nuspec.Length > 0 && nuspec.Length <= 1024 * 1024, "Invalid nuspec length");
        using var nuspecStream = nuspec.Open();
        var metadata = Child(XDocument.Load(nuspecStream).Root ?? throw new InvalidOperationException("Missing package root"), "metadata");
        Require(Child(metadata, "id").Value == "NodaTime" && Child(metadata, "version").Value == "3.3.7", "Exact package identity mismatch");
        var license = Child(metadata, "license");
        Require(Attr(license, "type") == "expression" && license.Value == "Apache-2.0", "License expression mismatch");
        var dependencies = Child(metadata, "dependencies");
        var groups = dependencies.Elements().ToArray();
        Require(groups.Length == 2 && groups.All(e => e.Name.LocalName == "group"), "Unexpected dependency group count or shape");
        var net8 = groups.Single(e => Attr(e, "targetFramework").Equals("net8.0", StringComparison.OrdinalIgnoreCase));
        var standard = groups.Single(e => Attr(e, "targetFramework").TrimStart('.').Equals("NETStandard2.0", StringComparison.OrdinalIgnoreCase));
        Require(!net8.Elements().Any(), "net8.0 dependency group is not empty");
        var dependency = standard.Elements().Single();
        string range = Attr(dependency, "version");
        Require(dependency.Name.LocalName == "dependency" && Attr(dependency, "id") == "System.Runtime.CompilerServices.Unsafe" &&
            (range == "6.1.2" || range == "[6.1.2,)"), "netstandard2.0 dependency mismatch");
        Console.WriteLine($"nuspec={nuspec.FullName}; sha256={HashEntry(nuspec)}; license={license.Value}");
        Console.WriteLine($"dependencyGroup={Attr(net8, "targetFramework")}; dependencies=0");
        Console.WriteLine($"dependencyGroup={Attr(standard, "targetFramework")}; dependency={Attr(dependency, "id")}; version={range}");
        var libraries = zip.Entries.Where(e => e.FullName.StartsWith("lib/", StringComparison.Ordinal) &&
            e.FullName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)).OrderBy(e => e.FullName, StringComparer.Ordinal).ToArray();
        Require(libraries.Select(e => e.FullName).SequenceEqual(new[] { "lib/net8.0/NodaTime.dll", "lib/netstandard2.0/NodaTime.dll" }),
            "Unexpected library asset roster");
        foreach (var library in libraries)
        {
            Require(library.Length > 0 && library.Length <= limit, "Invalid library size");
            Console.WriteLine($"candidateAsset={library.FullName}; bytes={library.Length}; sha256={HashEntry(library)}");
        }
        Console.WriteLine($"repositorySignatureEntry={zip.Entries.Any(e => e.FullName == ".signature.p7s")}");
    }
    var start = new ProcessStartInfo("dotnet")
    {
        UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true
    };
    foreach (string argument in new[] { "nuget", "verify", "--all", temporary })
        start.ArgumentList.Add(argument);
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start NuGet signature verifier");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync();
    Console.WriteLine(await stdout);
    Console.WriteLine(await stderr);
    Console.WriteLine($"signatureVerificationExit={process.ExitCode}");
    Require(process.ExitCode == 0, "NuGet signature verification failed");
    Require(HashFile(temporary) == archiveHash, "Archive changed during verification");
    if (File.Exists(retained))
    {
        Require(new FileInfo(retained).Length == archiveLength && HashFile(retained) == archiveHash, "Retained archive collision: bytes differ");
        Console.WriteLine("custody=existing-identical");
    }
    else
    {
        File.Move(temporary, retained, overwrite: false);
        Console.WriteLine("custody=created-without-overwrite");
    }
    Require(HashFile(retained) == archiveHash && new FileInfo(retained).Length == archiveLength, "Retained bytes mismatch");
    Console.WriteLine($"retained=build/artifacts/m14-rs789-nodatime-3.3.7/{packageName}; sha256={archiveHash}");
    Console.WriteLine("selection=not-observed; anticipated=lib/net8.0/NodaTime.dll; lockedRestore=deferred; audit=deferred; runtime=deferred");
    Console.WriteLine("MATH-RS789-NODATIME-CUSTODY|exactIdentity=true|archiveRetained=true|signatureVerificationExit=0|PASS");
    return 0;
}
finally
{
    if (File.Exists(temporary)) File.Delete(temporary);
}
