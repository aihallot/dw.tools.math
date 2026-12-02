#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Xml.Linq;

if (args is not ["--check"]) throw new ArgumentException("Expected --check.");
static void Need(bool ok, string message) { if (!ok) throw new InvalidDataException("M12 modernized full regression: " + message); }
static string Hash(string path) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
var root = Path.GetFullPath(".");
int sequence=0;
string? logRoot=null;
string Run(string cwd, int timeout, params string[] arguments)
{
    var start = new ProcessStartInfo("dotnet") { WorkingDirectory = cwd, UseShellExecute = false,
        RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var arg in arguments) start.ArgumentList.Add(arg);
    using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start dotnet.");
    var stdout = process.StandardOutput.ReadToEndAsync();
    var stderr = process.StandardError.ReadToEndAsync();
    if (!process.WaitForExit(timeout)) { process.Kill(entireProcessTree: true); throw new TimeoutException(string.Join(" ", arguments)); }
    var output = stdout.GetAwaiter().GetResult();
    var error = stderr.GetAwaiter().GetResult();
    if(logRoot is not null)
        File.WriteAllText(Path.Combine(logRoot,"command-"+(++sequence).ToString("000",System.Globalization.CultureInfo.InvariantCulture)+".txt"),output+"\n"+error);
    if (process.ExitCode != 0) throw new InvalidOperationException(string.Join(" ", arguments) + " failed:\n" + output + "\n" + error);
    return output;
}
var sdk = Run(root, 30000, "--version").Trim();
Need(sdk == "11.0.100", "Actual SDK differs: " + sdk);
var rid = RuntimeInformation.RuntimeIdentifier;
Need(!string.IsNullOrWhiteSpace(rid), "Runtime identifier absent.");
Console.WriteLine("MATH-RS571-SDK|observed=" + sdk + "|rid=" + rid + "|PASS");
var solution = XDocument.Load("dw.tools.math.slnx").Descendants("Project")
    .Select(x => ((string)x.Attribute("Path")!).Replace('\\', '/')).OrderBy(x => x, StringComparer.Ordinal).ToArray();
Need(solution.Length == 24 && solution.Count(x => x.StartsWith("src/projects/", StringComparison.Ordinal)) == 13 && solution.Count(x => x.StartsWith("tests/projects/", StringComparison.Ordinal)) == 11, "Solution roster differs.");
var expectedSolution=new string[]{
    "src/projects/dw.quantities.expression/dw.quantities.expression.csproj",
    "src/projects/dw.quantities.standard/dw.quantities.standard.csproj",
    "src/projects/dw.quantities/dw.quantities.csproj",
    "src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj",
    "src/projects/dw.tools.math.codecs/dw.tools.math.codecs.csproj",
    "src/projects/dw.tools.math.composition/dw.tools.math.composition.csproj",
    "src/projects/dw.tools.math.distribution/dw.tools.math.distribution.csproj",
    "src/projects/dw.tools.math.foundation/dw.tools.math.foundation.csproj",
    "src/projects/dw.tools.math.ir/dw.tools.math.ir.csproj",
    "src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj",
    "src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj",
    "src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj",
    "src/projects/dw.tools.math.symbolics/dw.tools.math.symbolics.csproj",
    "tests/projects/dw.quantities.tests/dw.quantities.tests.csproj",
    "tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj",
    "tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj",
    "tests/projects/dw.tools.math.composition.tests/dw.tools.math.composition.tests.csproj",
    "tests/projects/dw.tools.math.distribution.tests/dw.tools.math.distribution.tests.csproj",
    "tests/projects/dw.tools.math.foundation.tests/dw.tools.math.foundation.tests.csproj",
    "tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj",
    "tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj",
    "tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj",
    "tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj",
    "tests/projects/dw.tools.math.symbolics.tests/dw.tools.math.symbolics.tests.csproj"
};
Need(solution.SequenceEqual(expectedSolution,StringComparer.Ordinal),"Exact solution roster.");
var historicalMinimum=new Dictionary<string,int>(StringComparer.Ordinal)
{
    ["tests/projects/dw.quantities.tests/dw.quantities.tests.csproj"]=127,
    ["tests/projects/dw.tools.math.analysis.tests/dw.tools.math.analysis.tests.csproj"]=328,
    ["tests/projects/dw.tools.math.codecs.tests/dw.tools.math.codecs.tests.csproj"]=350,
    ["tests/projects/dw.tools.math.composition.tests/dw.tools.math.composition.tests.csproj"]=74,
    ["tests/projects/dw.tools.math.distribution.tests/dw.tools.math.distribution.tests.csproj"]=155,
    ["tests/projects/dw.tools.math.foundation.tests/dw.tools.math.foundation.tests.csproj"]=1,
    ["tests/projects/dw.tools.math.ir.tests/dw.tools.math.ir.tests.csproj"]=49,
    ["tests/projects/dw.tools.math.numerics.tests/dw.tools.math.numerics.tests.csproj"]=81,
    ["tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj"]=995,
    ["tests/projects/dw.tools.math.statistics.tests/dw.tools.math.statistics.tests.csproj"]=192,
    ["tests/projects/dw.tools.math.symbolics.tests/dw.tools.math.symbolics.tests.csproj"]=370
};
var protectedInputs=new[]{"global.json","Directory.Build.props","Directory.Packages.props","NuGet.config","dw.tools.math.slnx"}
    .Concat(new[]{"src/projects","tests/projects"}.SelectMany(dir=>Directory.GetFiles(dir,"*",SearchOption.AllDirectories)
        .Where(path=>path.EndsWith(".cs",StringComparison.Ordinal)||path.EndsWith(".csproj",StringComparison.Ordinal)||Path.GetFileName(path)=="packages.lock.json")))
    .Distinct(StringComparer.Ordinal).ToDictionary(path=>path,Hash,StringComparer.Ordinal);
var prior=JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS570/attempt-001.json"))!;
Need((string?)prior["outcome"]=="succeeded"&&(int?)prior["attempt"]==1&&
    (string?)prior["executor"]?["toolVersion"]=="0.1.82"&&
    (bool?)prior["priorInvocationFailures"]?["firstPassSucceeded"]==true,"Delivered fragile prerequisite.");
var priorValidation=prior["validations"]!.AsArray().Single(x=>(string?)x?["Id"]=="math-rs570-fragile-regressions")!;
Need((int?)priorValidation["ExitCode"]==0&&((string)priorValidation["StandardOutput"]!).Split('\n')
    .Select(x=>x.TrimEnd('\r')).Contains("MATH-RS570-FRAGILE-REGRESSION|sdk=11.0.100|rid=win-x64|projects=4|classes=18|passed=140|failed=0|skipped=0|lockedRestore=true|audit=true|fullSuite=false|publication=false|workspace=build/artifacts/m12-rs570-fragile-d6510419be14|PASS",StringComparer.Ordinal),"Exact fragile predecessor marker.");
var work = Path.Combine(root, "build", "artifacts", "m12-rs571-regression", Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(work);
logRoot=work;
try
{
    var packages = Path.Combine(work, "packages");
    Console.WriteLine(Run(root, 480000, "restore", "dw.tools.math.slnx", "--locked-mode", "--configfile", "NuGet.config", "--packages", packages, "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-warnaserror"));
    Console.WriteLine(Run(root, 480000, "build", "dw.tools.math.slnx", "-c", "Release", "--no-restore", "--no-incremental", "-warnaserror"));
    string Dll(string project)
    {
        var id = Path.GetFileNameWithoutExtension(project);
        var assets = Path.Combine(root, "build", "artifacts", "obj", id, "project.assets.json");
        var targets = JsonNode.Parse(File.ReadAllText(assets))!["targets"]!.AsObject();
        Need(targets.Count > 0 && targets.All(x => x.Key == "net11.0" || x.Key.StartsWith("net11.0/", StringComparison.Ordinal)), "Actual target differs: " + project);
        var dll = Path.Combine(root, "build", "artifacts", "bin", id, "Release", "net11.0", id + ".dll");
        Need(File.Exists(dll), "Missing target assembly: " + project);
        return dll;
    }
    foreach (var project in solution)
        Console.WriteLine("MATH-RS571-PROJECT|path=" + project + "|tfm=net11.0|dllSha256=" + Hash(Dll(project)) + "|PASS");
    var testProjects = solution.Where(x => x.StartsWith("tests/projects/", StringComparison.Ordinal)).ToArray();
    int total = 0;
    foreach (var project in testProjects)
    {
        var id = Path.GetFileNameWithoutExtension(project);
        var resultDir = Path.Combine(work, "full-tests", id);
        Directory.CreateDirectory(resultDir);
        Console.WriteLine(Run(root, 480000, "test", project, "-c", "Release", "--no-build", "--no-restore",
            "--results-directory", resultDir, "--logger", "trx;LogFileName=full.trx"));
        var trxPath = Path.Combine(resultDir, "full.trx");
        var trx = XDocument.Load(trxPath);
        var counters = trx.Descendants().Single(x => x.Name.LocalName == "Counters");
        var results = trx.Descendants().Where(x => x.Name.LocalName == "UnitTestResult").ToArray();
        var count = (int?)counters.Attribute("total") ?? 0;
        Need(historicalMinimum.TryGetValue(project,out var minimum) && count >= minimum && (int?)counters.Attribute("executed") == count &&
            (int?)counters.Attribute("passed") == count && (int?)counters.Attribute("failed") == 0 &&
            results.Length == count && results.All(x => (string?)x.Attribute("outcome") == "Passed"),
            "Full regression differs or has unexecuted tests: " + project);
        total = checked(total + count);
        Console.WriteLine("MATH-RS571-FULL-PROJECT|project=" + project + "|total=" + count + "|passed=" + count +
            "|failed=0|trxSha256=" + Hash(trxPath) + "|PASS");
    }
    Need(testProjects.Length == 11 && total >= 2722, "Incomplete full test roster.");
    Need(protectedInputs.All(x => Hash(x.Key) == x.Value), "Regression mutated protected input.");
    Console.WriteLine("MATH-RS571-REGRESSION|sdk=" + sdk + "|rid=" + rid +
        "|tfm=net11.0|projects=24|priorFocused=140|testProjects=11|fullPassed=" + total +
        "|failed=0|skipped=0|lockedRestore=PASS|audit=true|build=PASS|publication=false|workspace="+Path.GetRelativePath(root,work).Replace('\\','/')+"|PASS");
}
finally
{
    // Retain ignored build artifacts and TRX files with the invocation's isolated restore cache.
}
