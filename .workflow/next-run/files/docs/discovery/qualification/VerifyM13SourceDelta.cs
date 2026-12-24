#:property PublishAot=false
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
if(args is not ["--verify"]) throw new ArgumentException("Expected --verify.");
string Git(params string[] args)
{
    using var p=new Process{StartInfo=new ProcessStartInfo("git"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
    foreach(var a in args)p.StartInfo.ArgumentList.Add(a);
    if(!p.Start())throw new InvalidOperationException("Git unavailable.");
    var o=p.StandardOutput.ReadToEndAsync();var e=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(30000)){p.Kill(true);throw new TimeoutException("Git timeout.");}
    if(p.ExitCode!=0)throw new InvalidDataException(e.GetAwaiter().GetResult());
    return o.GetAwaiter().GetResult();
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
Git(["diff","--exit-code","d89b8109235812316b81bb8417754d612d7a73c7","--",..scopes]);
Console.WriteLine("MATH-RS1042-SOURCE-DELTA|before=430|after=874|added=444|modified=14|removed=0|PASS");
