#:property PublishAot=false
using System.Diagnostics;
using System.Text;
using System.Text.Json.Nodes;

const string baseline = "e76938c4121341af1089aad97e0f8b19d5155fa2";
static void Need(bool ok,string message){if(!ok)throw new InvalidDataException("MATH-RS1084: "+message);}
static string Git(string spec){
 using var p=new Process{StartInfo=new ProcessStartInfo{FileName="git",UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8}};
 p.StartInfo.ArgumentList.Add("show");p.StartInfo.ArgumentList.Add(spec);
 Need(p.Start(),"git show start");var o=p.StandardOutput.ReadToEndAsync();var e=p.StandardError.ReadToEndAsync();
 if(!p.WaitForExit(30000)){p.Kill(true);throw new TimeoutException("git show timeout");}
 Need(p.ExitCode==0,e.GetAwaiter().GetResult());return o.GetAwaiter().GetResult();
}
Need(args is ["--check"],"expected --check");
var expected=JsonNode.Parse(Git(baseline+":docs/planning/backlog.json"))!.AsObject();
var actual=JsonNode.Parse(File.ReadAllText("docs/planning/backlog.json"))!.AsObject();
Need((string?)expected["plan_version"]=="0.1.747","baseline backlog version");
var c=expected["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03")!;
var t=c["tasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03-T2")!;
Need((string?)t["status"]=="in_progress" && t["subtasks"]!.AsArray().All(x=>(string?)x?["status"]=="done"),"baseline task leaves");
expected["plan_version"]="0.1.748";
t["status"]="done";
var evidence=(JsonArray)t["evidence"]!.DeepClone();
foreach(var path in new[]{"docs/planning/decisions/m18-larger-matrix-capacity-disposition-rs1083.md",".aura/workflow/reports/RS1083/attempt-001.json",".workflow/runs/RS1083/preparation-proof.json","docs/planning/decisions/m18-bounded-linear-algebra-task-closure-rs1084.md",".aura/workflow/reports/RS1084/attempt-001.json",".workflow/runs/RS1084/preparation-proof.json"})
 if(!evidence.Any(x=>(string?)x==path))evidence.Add(path);
t["evidence"]=evidence;
Need(JsonNode.DeepEquals(expected,actual),"backlog delta differs from exact T2 closure");
var nativeExpected=JsonNode.Parse(Git(baseline+":.aura/workflow/plan/project.json"))!.AsObject();
var nativeActual=JsonNode.Parse(File.ReadAllText(".aura/workflow/plan/project.json"))!.AsObject();
var phase=nativeExpected["milestones"]!.AsArray().Single(x=>(string?)x?["id"]=="M18")!["workPackages"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01")!["phases"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03")!;
var task=phase["tasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M18-W01-C03-T2")!;
Need((string?)task["state"]=="in-progress" && task["subtasks"]!.AsArray().All(x=>(string?)x?["state"]=="done"),"native baseline");
task["state"]="done";
Need(JsonNode.DeepEquals(nativeExpected,nativeActual),"native plan delta differs from exact T2 closure");
var report=JsonNode.Parse(File.ReadAllText(".aura/workflow/reports/RS1083/attempt-001.json"))!.AsObject();
Need((string?)report["runId"]=="RS1083" && (int?)report["attempt"]==1 && (string?)report["outcome"]=="succeeded" && (string?)report["executor"]?["toolVersion"]=="0.1.85","RS1083 durable success");
Need((bool?)report["priorInvocationFailures"]?["firstPassSucceeded"]==true && (int?)report["priorInvocationFailures"]?["count"]==0 && report["boundaryViolations"]!.AsArray().Count==0,"RS1083 first-pass boundaries");
var tr=report["progress"]?["transitions"]!.AsArray();
Need(tr!.Count==0 && report["progress"]?["scope"]!.AsArray().Any(x=>(string?)x?["id"]=="M18-W01-C03-T2" && (string?)x?["state"]=="in-progress")==true,"RS1083 did not close task");
var v=report["validations"]!.AsArray().Single(x=>(string?)x?["Id"]=="math-rs1083-independent-production-and-retained-m3")!;
Need((int?)v["ExitCode"]==0 && ((string?)v["StandardOutput"])!.Contains("Total tests: 70",StringComparison.Ordinal) && ((string?)v["StandardOutput"])!.Contains("Passed: 70",StringComparison.Ordinal),"70/70 retained production suite");
var source=report["validations"]!.AsArray().Single(x=>(string?)x?["Id"]=="math-rs1083-source-continuity")!;
Need((int?)source["ExitCode"]==0 && ((string?)source["StandardOutput"])!.Contains("current=882|otherDelta=0|PASS",StringComparison.Ordinal),"882 source continuity");
Need(File.Exists("docs/planning/decisions/m18-larger-matrix-capacity-disposition-rs1083.md"),"RS1083 DEFER decision missing");
Console.WriteLine("MATH-RS1084-T2-CLOSURE|leaves=3/3|priorTests=70/70|priorSource=882|capacity=DEFER|task=done|phase=in-progress|HOLDs=preserved|PASS");
