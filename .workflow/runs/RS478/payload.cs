using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;
var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS477",1,"chore: ready measured modernization RED","0.1.82",0,0,0,true);
p.ProjectPlan.RequireNodeState("M12-W01","done");
p.ProjectPlan.RequireNodeState("M12-W01-C03","done");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.240"),JsonValue.Create("0.1.241"));
p.Require.JsonValueEquals("docs/workflow/manifest.json","/guidanceVersion",JsonValue.Create("0.32"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9AssessaPublishedHandoff.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ValidateM9RequestDeliveryReconciliation.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateAssessaM9Admission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM10MigrationAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM11NumericSubsidiarityAdmission.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("README.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/m12-rational-hot-paths-protocol-rs478.json"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m12-rational-hot-path-red-baseline-rs478.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("tools/dw.tools.math.benchmarks/Program.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/engineering/ProbeM12BenchmarkMeasurements.cs"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateMath20Admission.cs"));
p.Json.EditObject("docs/planning/backlog.json",doc =>
{
    var work=doc["work_packages"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02")!;
    var chunk=doc["chunks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01")!;
    var task=chunk["tasks"]!.AsArray().Single()!;
    var red=task["subtasks"]!.AsArray().Single(x=>(string?)x?["id"]=="M12-W02-C01-T1-R")!;
    const string readiness="M12-W02 and C01 RED activated. RS478 targets a measured current net11 baseline with eight workloads, independent exact and refusal oracles, three process launches and retained raw observations. No production optimization is admitted yet.";
    const string refinement="Reuse the M12 benchmark laboratory and RS343 integrated span parsing. Observe small and long rational multiplication, comparison, decimal/fraction/mixed parsing and raw budget refusals; select changes only after durable measured evidence.";
    const string command="dotnet run --file docs/engineering/ProbeM12BenchmarkMeasurements.cs -- --check-rational-hot-paths";
    string[] additions=["docs/planning/decisions/m12-rational-hot-path-red-baseline-rs478.md","docs/engineering/m12-rational-hot-paths-protocol-rs478.json","docs/engineering/ProbeM12BenchmarkMeasurements.cs","tools/dw.tools.math.benchmarks/Program.cs"];
    var target=(string?)doc["plan_version"]=="0.1.241";
    if(!target && (string?)doc["plan_version"]!="0.1.240")throw new InvalidOperationException("RS478 version.");
    foreach(var node in new[]{work,chunk,task,red})
    {
        if((string?)node["status"]!=(target?"in_progress":"planned") || node["evidence"]!.AsArray().Count!=0)
            throw new InvalidOperationException("RS478 lifecycle baseline.");
        if(!target)node["status"]="in_progress";
    }
    var paths=chunk["files"]!.AsArray().Select(x=>(string)x!).ToArray();
    var commands=chunk["commands"]!.AsArray().Select(x=>(string)x!).ToArray();
    if(!target)
    {
        if(additions.Any(x=>paths.Contains(x,StringComparer.Ordinal)) || commands.Contains(command,StringComparer.Ordinal))
            throw new InvalidOperationException("RS478 baseline paths.");
        chunk["files"]=p.Json.StringArray(paths.Concat(additions).ToArray());
        chunk["commands"]=p.Json.StringArray(commands.Append(command).ToArray());
        chunk["readiness"]=readiness;
        chunk["refinement"]=refinement;
        doc["plan_version"]="0.1.241";
    }
    else if(additions.Any(x=>paths.Count(y=>y==x)!=1) || commands.Count(x=>x==command)!=1 ||
        (string?)chunk["readiness"]!=readiness || (string?)chunk["refinement"]!=refinement)
        throw new InvalidOperationException("RS478 canonical target mismatch.");
});
using (var process=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,
    RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"}) process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start()) throw new InvalidOperationException("Renderer unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0) throw new InvalidOperationException("Renderer failed: "+output);
}
p.ProjectPlan.TransitionNode("M12-W02","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C01","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C01-T1","ready","in-progress");
p.ProjectPlan.TransitionNode("M12-W02-C01-T1-R","ready","in-progress");
return p.Complete();
