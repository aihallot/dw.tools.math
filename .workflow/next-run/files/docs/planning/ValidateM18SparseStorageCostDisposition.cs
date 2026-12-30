#:property PublishAot=false
using System.Diagnostics;
using System.Globalization;
using System.Text.Json.Nodes;

const string baseline = "6bd9fa59c9a853adb2e2ebd47cf5d03c75e49e3a";
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("MATH-RS1063: " + detail);
}
static void VerifySourceDelta(string currentPin)
{
    string Git(params string[] args)
    {
        using var p=new Process{StartInfo=new ProcessStartInfo("git"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
        foreach(var a in args)p.StartInfo.ArgumentList.Add(a);
        if(!p.Start())throw new InvalidOperationException("Git unavailable.");
        var o=p.StandardOutput.ReadToEndAsync();var e=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(30000)){p.Kill(true);throw new TimeoutException("Git timeout.");}
        var output=o.GetAwaiter().GetResult();var error=e.GetAwaiter().GetResult();
        if(p.ExitCode!=0)throw new InvalidDataException("Git "+string.Join(" ",args)+" exited "+p.ExitCode+": "+output+" "+error);
        return output;
    }
    string[] scopes=["src","tests/projects","tools","samples","global.json","Directory.Build.props","Directory.Build.targets","Directory.Packages.props","NuGet.config","dw.tools.math.slnx"];
    Dictionary<string,string> Tree(string pin)
    {
        var result=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(var line in Git(["ls-tree","-r",pin,"--",..scopes]).Split('\n',StringSplitOptions.RemoveEmptyEntries))
        {
            var parts=line.TrimEnd('\r').Split('\t',2);
            var meta=parts[0].Split(' ');
            if(meta[1]!="blob")throw new InvalidDataException("Unexpected tree entry.");
            result.Add(parts[1],meta[2]);
        }
        return result;
    }
    var before=Tree("92a1cd3f6ad56449b1d55db4b2eb4e20c8cada3c");var after=Tree("d89b8109235812316b81bb8417754d612d7a73c7");
    var rows=new JsonArray();
    foreach(var path in before.Keys.Union(after.Keys,StringComparer.Ordinal).Order(StringComparer.Ordinal))
    {
        before.TryGetValue(path,out var a);after.TryGetValue(path,out var b);
        if(a!=b)rows.Add(new JsonObject{["path"]=path,["before"]=a,["after"]=b});
    }
    var expected=JsonNode.Parse(File.ReadAllText("docs/discovery/qualification/m13-source-delta-rs1042.json"))!;
    if(before.Count!=430||after.Count!=874||rows.Count!=458||!JsonNode.DeepEquals(rows,expected["rows"]))throw new InvalidDataException("Pinned source delta differs.");
    const string extension = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageRedTests.cs";
    const string extensionBlob = "71f4682e83b099b1ac37e21394803008d7b8700b";
    var current = Tree(currentPin);
    Need(current.Count == 876, "current source count");
    foreach (var item in after)
        Need(current.TryGetValue(item.Key, out var actual) && actual == item.Value,
            "historical source changed or removed: " + item.Key);
    Need(!after.ContainsKey(extension) && current.TryGetValue(extension, out var blob) &&
        blob == extensionBlob, "exact RS1060 source extension");
    const string candidate = "tests/projects/dw.tools.math.numerics.tests/M18SparseStorageCandidateObservationTests.cs";
    const string candidateBlob = "710278b15b0613c19b9f8ccca4826eee3853d739";
    Need(!after.ContainsKey(candidate) && current.TryGetValue(candidate, out var observed) &&
        observed == candidateBlob, "exact RS1062 source extension");
    Git(["diff","--exit-code",currentPin,"--",..scopes]);
    Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
    Console.WriteLine("MATH-RS1063-SOURCE-CONTINUITY|historical=874|authorizedAdded=2|current=876|otherDelta=0|PASS");
}

if (args is ["--verify-source"])
{
    VerifySourceDelta(baseline);
    return;
}
Need(args is ["--check"], "expected --check or --verify-source");
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var report = JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1062/attempt-001.json"))!.AsObject();
Need((string?)report["runId"] == "RS1062" && (int?)report["attempt"] == 1 &&
    (string?)report["outcome"] == "succeeded" && report["boundaryViolations"]!.AsArray().Count == 0,
    "durable RS1062 outcome");
var validation = report["validations"]!.AsArray().Single(x =>
    (string?)x?["Id"] == "math-rs1062-candidate-and-retained-m3")!;
Need((int?)validation["ExitCode"] == 0, "focused exit code");
var output = (string?)validation["StandardOutput"] ?? "";
Need(output.Contains("Total tests: 28", StringComparison.Ordinal) &&
    output.Contains("Passed: 28", StringComparison.Ordinal), "focused count");
foreach (var name in new[] { "ObserveFourDirectionsAtBoundedShapes", "CandidateMatchesAllFrozenSmallOccupancyShapes",
    "CandidateRefusalsAndOwnershipMatchFrozenWitnesses", "CompiledSparseMatrixLacksAllFourCandidateOperations" })
    Need(output.Contains("Passed " + name + " [", StringComparison.Ordinal), "missing test " + name);
var lines = output.Split('\n').Select(x => x.Trim()).Where(x =>
    x.StartsWith("M18-SPARSE-", StringComparison.Ordinal)).ToArray();
var expected = new List<string>
{
    "M18-SPARSE-RUNTIME|.NET 11.0.1|version=11.0.1|tfm=.NETCoreApp,Version=v8.0|arch=X64|samples=5|warmups=3"
};
static int Align8(int value) => (value + 7) / 8 * 8;
static int ImportFit(int rows, int n, bool csc) => 112 + 40 * n + (csc ? Align8(24 + 4 * rows) : 0);
static int ExportFit(int major, int n, bool csc) =>
    240 + Align8(4 * (major + 1)) + Align8(4 * n) + 8 * n + (csc ? Align8(24 + 4 * major) : 0);
static int ImportCeiling(int rows, int n, bool csc) => ImportFit(rows, n, csc) - 112 + 1024;
static int ExportCeiling(int major, int n, bool csc) => ExportFit(major, n, csc) - 240 + 1024;
void AddAllocation(string name, string operation, int bytes) => expected.Add(
    $"M18-SPARSE-ALLOC|{name}|{operation}|samples={string.Join(",", Enumerable.Repeat(bytes, 5))}|min={bytes}|max={bytes}");
var cases = new (string Name, int Rows, int Columns, int N, int Create, int Dense)[]
{
    ("literal", 3, 4, 4, 1080, 320), ("extreme", 2, 2, 4, 1080, 192),
    ("1x4096-empty", 1, 4096, 0, 272, 65664), ("1x4096-full", 1, 4096, 4096, 470640, 65664),
    ("4096x1-empty", 4096, 1, 0, 272, 65664), ("4096x1-full", 4096, 1, 4096, 470640, 65664),
    ("64x64-empty", 64, 64, 0, 272, 65664), ("64x64-full", 64, 64, 4096, 470640, 65664)
};
var maxima = new int[4];
foreach (var (name, rows, columns, n, create, dense) in cases)
{
    AddAllocation(name, "retained-create", create);
    AddAllocation(name, "retained-to-dense", dense);
    foreach (var csc in new[] { false, true })
    {
        var direction = csc ? "CSC" : "CSR";
        int major = csc ? columns : rows, index = csc ? 2 : 0;
        int imported = ImportFit(rows, n, csc), exported = ExportFit(major, n, csc);
        maxima[index] = System.Math.Max(maxima[index], imported);
        maxima[index + 1] = System.Math.Max(maxima[index + 1], exported);
        Need(imported <= ImportCeiling(rows, n, csc) && exported <= ExportCeiling(major, n, csc), "budget " + name);
        AddAllocation(name, direction + "|import", imported);
        AddAllocation(name, direction + "|export", exported);
        expected.Add($"M18-SPARSE-WORK|{name}|{direction}|import|offsets={major + 1}|segments={2 * major}|checked={n}|counts={(csc ? n : 0)}|prefix={(csc ? rows : 0)}|cursors={(csc ? n : 0)}|writes={n}|copies=0");
        expected.Add($"M18-SPARSE-WORK|{name}|{direction}|export|offsets=0|segments=0|checked=0|counts={n}|prefix={major}|cursors={(csc ? major + n : 0)}|writes={n}|copies=0");
    }
}
expected.Add("M18-SPARSE-OBSERVATION|cases=8|candidateDirections=32|retainedContext=16|samplesPerDirection=5|PASS");
Need(lines.Length == 82 && expected.Count == 82 && lines.SequenceEqual(expected), "exact observed row sequence differs");
Need(maxima.SequenceEqual(new[] {163952, 65784, 180360, 82192}), "observed maxima");
int[] ceilings = [ImportCeiling(4096, 4096, false), ExportCeiling(4096, 4096, false),
    ImportCeiling(4096, 4096, true), ExportCeiling(4096, 4096, true)];
Need(ceilings.SequenceEqual(new[] {164864, 66568, 181272, 82976}), "proposed ceilings");
Console.WriteLine("MATH-RS1063-COST-DISPOSITION|candidate=32|context=16|samples=240|work=32|PASS");
Console.WriteLine("MATH-RS1063-ALLOCATION|csrImport=164864|csrExport=66568|cscImport=181272|cscExport=82976|BYTES");
