using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS656",1,"test: observe bounded catalogue conversion policy gaps","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS656/attempt-001.json","/boundaryViolations",new JsonArray());
p.Require.JsonValueEquals(".aura/workflow/reports/RS656/attempt-001.json","/validations/0/Id",JsonValue.Create("math-rs656-catalog-policy-red-observations"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS656/attempt-001.json","/validations/0/ExitCode",JsonValue.Create(0));
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M15","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-V","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T1","done");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-R","done");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-G","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C03","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.335"),JsonValue.Create("0.1.336"));
foreach(var path in new string[]{"README.md","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md"})
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m15-wire-promotion-disposition-and-catalog-red-readiness-rs655.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md","docs/planning/decisions/m15-catalog-observation-rs635.md",".aura/workflow/reports/RS635/attempt-001.json",".aura/workflow/reports/RS636/attempt-001.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs","tests/projects/dw.quantities.tests/M15CatalogPolicyRedTests.cs",".aura/workflow/reports/RS655/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md"};
string[] afterFiles=new string[]{"docs/planning/decisions/m15-wire-promotion-disposition-and-catalog-red-readiness-rs655.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md","docs/planning/decisions/m15-catalog-observation-rs635.md",".aura/workflow/reports/RS635/attempt-001.json",".aura/workflow/reports/RS636/attempt-001.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs","tests/projects/dw.quantities.tests/M15CatalogPolicyRedTests.cs",".aura/workflow/reports/RS655/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md",".aura/workflow/reports/RS656/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs"};
string[] beforeCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] afterCommands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15ExactLinearCatalogGreenTests|FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] completedEvidence=new string[]{".aura/workflow/reports/RS656/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md"};
const string beforeReadiness="RS656 activates C02/T1/RED and measures six bounded catalogue-policy observations plus the five retained RS635 roster/profile/kind checks. Actual local receipt required before any GREEN readiness. C05 and M13 remain blocked; no product mutation.";
const string afterReadiness="RS657 closes C02 RED from the actual RS656 11/11 receipt and readies GREEN for an additive immutable versioned exact-linear catalogue slice in the existing Standard project. GREEN remains incomplete until the full C02 acceptance, including explicit affine and approximate/logarithmic boundaries, is addressed; C05/M13 remain blocked.";
const string beforeRefinement="RED: reuse RS635's 78 declared IDs and RS636's finite reference comparison, without relabeling historical catalogues or importing an external standard. Pin independent expected controls for existing linear and tagged absolute/interval temperature conversions (including 32 F = 0 C, 18 F interval = 10 C interval, and incompatible dimensions refusal), observe the current constructor's acceptance of negative scale and nonzero offset for a linear definition as legacy policy gaps rather than rewriting the old contract, observe the two existing transform kinds and the seven absent literal symbols cd, N, J, Hz, Bq, rad, dB; no claim about entire SI/UCUM coverage. Test-only missing-policy observations should pass when the documented gap is measured; unexpected observations fail. Use the existing MSTest project and the retained roster/profile test, with locked restore and NuGet Audit. No source/catalogue mutation or new package during RED. Subsequent GREEN must separately admit versioned catalogue extension and explicit transform/numeric policy, distinguish quantity kind from dimension, preserve all historical identities and wire selectors, and refuse rather than approximate unsupported nonlinear conversions. Refine later slices from RED evidence; no blanket coverage, provider, generator or Discovery admission. Verify exact golden values, inverse/round-trip and invalid operations against independent oracles; retain final Discovery gate. Stop on any baseline mismatch; one focused test invocation and no full suite for the RED observation. RS656 stages six focused observations: three exact linear golden/inverse pairs, tagged temperature point/interval golden and inverse controls, three dimension/transform refusals, legacy negative scale and zero refusal, legacy linear offset and two tagged offset refusals, two transform names and seven absent literal symbols. Preserve the existing five RS635 tests; detailed actual output required. No historical contract is altered and no prospective policy is admitted by these observations.";
const string afterRefinement="RED: reuse RS635's 78 declared IDs and RS636's finite reference comparison, without relabeling historical catalogues or importing an external standard. Pin independent expected controls for existing linear and tagged absolute/interval temperature conversions (including 32 F = 0 C, 18 F interval = 10 C interval, and incompatible dimensions refusal), observe the current constructor's acceptance of negative scale and nonzero offset for a linear definition as legacy policy gaps rather than rewriting the old contract, observe the two existing transform kinds and the seven absent literal symbols cd, N, J, Hz, Bq, rad, dB; no claim about entire SI/UCUM coverage. Test-only missing-policy observations should pass when the documented gap is measured; unexpected observations fail. Use the existing MSTest project and the retained roster/profile test, with locked restore and NuGet Audit. No source/catalogue mutation or new package during RED. Subsequent GREEN must separately admit versioned catalogue extension and explicit transform/numeric policy, distinguish quantity kind from dimension, preserve all historical identities and wire selectors, and refuse rather than approximate unsupported nonlinear conversions. Refine later slices from RED evidence; no blanket coverage, provider, generator or Discovery admission. Verify exact golden values, inverse/round-trip and invalid operations against independent oracles; retain final Discovery gate. Stop on any baseline mismatch; one focused test invocation and no full suite for the RED observation. RS656 stages six focused observations: three exact linear golden/inverse pairs, tagged temperature point/interval golden and inverse controls, three dimension/transform refusals, legacy negative scale and zero refusal, legacy linear offset and two tagged offset refusals, two transform names and seven absent literal symbols. Preserve the existing five RS635 tests; detailed actual output required. No historical contract is altered and no prospective policy is admitted by these observations. RS657 accepts the measured 11/11 RED results and readies GREEN only. First slice: a separate immutable ExactLinearUnitCatalog and ExactLinearCatalogEntry with explicit stable catalogue/version/unit identity, kind and provenance over existing UnitDefinition and ExactRational, positive linear scale/zero offset admission, bounded exact IDs, duplicate/case-alias refusal and ordinal-only lookup, same-kind and same-dimension conversion via PureUnitConverter. Built-in separate Math SI exact extension with cd/N/J/Hz/Bq/rad and kN/kJ/kHz/kBq/mrad (11 entries); no merge, implicit alias/profile fallback, historical mutation or wire admission. Freeze independent exponent/scale/kind and inverse/refusal tests; no nonlinear approximation through rational scale. Subsequent GREEN slices qualify prefix policy, selected imperial and affine extensions and explicit approximate/logarithmic policies with independent oracles and documented domain/precision limits; full existing C02 acceptance and API/Discovery disposition remain open. No GREEN completion or VERIFY readiness based solely on first exact-linear slice.";
const string wireBlocker="MATH-XR-007 G1 HOLD: RS654 confirms two ordinary per-ID ordinal mismatches; stable G1 admission, actual destination and separate owner authorization, exact whole-group promotion, independent feed readback and recipient readiness are outstanding.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.336";
    if(!target&&(string?)root["plan_version"]!="0.1.335")
        throw new InvalidOperationException("RS657 version.");
    var chunk=Find(root,"chunks","M15-W01-C02");
    var task=Find(chunk,"tasks","M15-W01-C02-T1");
    var red=Find(task,"subtasks","M15-W01-C02-T1-R");
    var green=Find(task,"subtasks","M15-W01-C02-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C02-T1-V");
    var wire=Find(root,"chunks","M15-W01-C05");
    var wireTask=Find(wire,"tasks","M15-W01-C05-T2");
    var wireVerify=Find(wireTask,"subtasks","M15-W01-C05-T2-V");
    if(new[]{chunk,task}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       (string?)red["status"]!=(target?"done":"in_progress")||
       !Strings(red,"evidence").SequenceEqual(target?completedEvidence:Array.Empty<string>(),StringComparer.Ordinal)||
       (string?)green["status"]!=(target?"ready":"planned")||Strings(green,"evidence").Length!=0||
       (string?)verify["status"]!="planned"||Strings(verify,"evidence").Length!=0||
       new[]{wire,wireTask,wireVerify}.Any(n=>(string?)n["status"]!="blocked"||(string?)n["blocker"]!=wireBlocker)||
       !Strings(chunk,"depends_on").SequenceEqual(new[]{"M15-W01-C01"},StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(target?afterCommands:beforeCommands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS657 canonical baseline or target mismatch.");
    if(!target)
    {
        red["status"]="done";red["evidence"]=p.Json.StringArray(completedEvidence);
        green["status"]="ready";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["commands"]=p.Json.StringArray(afterCommands);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.336";
    }
});
p.ProjectPlan.ConvergeNodeToDone("M15-W01-C02-T1-R");
p.ProjectPlan.TransitionNode("M15-W01-C02-T1-G","not-ready","ready");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-G","ready");
using(var renderer=new Process{StartInfo=new ProcessStartInfo
{
    FileName="dotnet",WorkingDirectory=p.RepositoryRoot,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
}})
{
    foreach(var arg in new[]{"run","--file","docs/planning/ValidatePlan.cs","--","--write"})renderer.StartInfo.ArgumentList.Add(arg);
    if(!renderer.Start())throw new InvalidOperationException("Renderer unavailable.");
    var stdout=renderer.StandardOutput.ReadToEndAsync();var stderr=renderer.StandardError.ReadToEndAsync();
    if(!renderer.WaitForExit(240000)){renderer.Kill(entireProcessTree:true);throw new TimeoutException("Renderer timed out.");}
    var renderOutput=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(renderOutput);
    if(renderer.ExitCode!=0)throw new InvalidOperationException("Renderer failed: "+renderOutput);
}
return p.Complete();
