using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS657",1,"docs: close catalogue RED and ready exact linear GREEN","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS657/attempt-001.json","/boundaryViolations",new JsonArray());
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M15","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-R","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-V","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T1","done");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-R","done");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-G","done");
p.ProjectPlan.RequireNodeState("M15-W01-C03","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.336"),JsonValue.Create("0.1.337"));
foreach(var path in new string[]{"README.md","docs/planning/decisions/m15-exact-linear-catalog-green-implementation-rs658.md","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs"})
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m15-wire-promotion-disposition-and-catalog-red-readiness-rs655.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md","docs/planning/decisions/m15-catalog-observation-rs635.md",".aura/workflow/reports/RS635/attempt-001.json",".aura/workflow/reports/RS636/attempt-001.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs","tests/projects/dw.quantities.tests/M15CatalogPolicyRedTests.cs",".aura/workflow/reports/RS655/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md",".aura/workflow/reports/RS656/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m15-wire-promotion-disposition-and-catalog-red-readiness-rs655.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md","docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md","docs/planning/decisions/m15-catalog-observation-rs635.md",".aura/workflow/reports/RS635/attempt-001.json",".aura/workflow/reports/RS636/attempt-001.json","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities.standard/StandardUnitCatalog.cs","src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs","src/projects/dw.quantities.standard/PureUnitConverter.cs","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs","tests/projects/dw.quantities.tests/M15CatalogPolicyRedTests.cs",".aura/workflow/reports/RS655/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md",".aura/workflow/reports/RS656/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","tests/projects/dw.quantities.tests/M15ExactLinearCatalogGreenTests.cs",".aura/workflow/reports/RS657/attempt-001.json","docs/planning/decisions/m15-exact-linear-catalog-green-implementation-rs658.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15ExactLinearCatalogGreenTests|FullyQualifiedName~M15CatalogPolicyRedTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
string[] redEvidence=new string[]{".aura/workflow/reports/RS656/attempt-001.json","docs/planning/decisions/m15-catalog-policy-red-observation-rs656.md","docs/planning/decisions/m15-catalog-policy-red-closure-and-exact-green-readiness-rs657.md"};
const string beforeReadiness="RS657 closes C02 RED from the actual RS656 11/11 receipt and readies GREEN for an additive immutable versioned exact-linear catalogue slice in the existing Standard project. GREEN remains incomplete until the full C02 acceptance, including explicit affine and approximate/logarithmic boundaries, is addressed; C05/M13 remain blocked.";
const string afterReadiness="RS658 activates C02 GREEN and stages the additive immutable exact-linear catalogue slice with eight new focused tests and eleven retained observations. Actual receipt required; remaining prefix, imperial, affine and approximate/logarithmic acceptance remains open. VERIFY not-ready; C05/M13 blocked.";
const string beforeRefinement="RED: reuse RS635's 78 declared IDs and RS636's finite reference comparison, without relabeling historical catalogues or importing an external standard. Pin independent expected controls for existing linear and tagged absolute/interval temperature conversions (including 32 F = 0 C, 18 F interval = 10 C interval, and incompatible dimensions refusal), observe the current constructor's acceptance of negative scale and nonzero offset for a linear definition as legacy policy gaps rather than rewriting the old contract, observe the two existing transform kinds and the seven absent literal symbols cd, N, J, Hz, Bq, rad, dB; no claim about entire SI/UCUM coverage. Test-only missing-policy observations should pass when the documented gap is measured; unexpected observations fail. Use the existing MSTest project and the retained roster/profile test, with locked restore and NuGet Audit. No source/catalogue mutation or new package during RED. Subsequent GREEN must separately admit versioned catalogue extension and explicit transform/numeric policy, distinguish quantity kind from dimension, preserve all historical identities and wire selectors, and refuse rather than approximate unsupported nonlinear conversions. Refine later slices from RED evidence; no blanket coverage, provider, generator or Discovery admission. Verify exact golden values, inverse/round-trip and invalid operations against independent oracles; retain final Discovery gate. Stop on any baseline mismatch; one focused test invocation and no full suite for the RED observation. RS656 stages six focused observations: three exact linear golden/inverse pairs, tagged temperature point/interval golden and inverse controls, three dimension/transform refusals, legacy negative scale and zero refusal, legacy linear offset and two tagged offset refusals, two transform names and seven absent literal symbols. Preserve the existing five RS635 tests; detailed actual output required. No historical contract is altered and no prospective policy is admitted by these observations. RS657 accepts the measured 11/11 RED results and readies GREEN only. First slice: a separate immutable ExactLinearUnitCatalog and ExactLinearCatalogEntry with explicit stable catalogue/version/unit identity, kind and provenance over existing UnitDefinition and ExactRational, positive linear scale/zero offset admission, bounded exact IDs, duplicate/case-alias refusal and ordinal-only lookup, same-kind and same-dimension conversion via PureUnitConverter. Built-in separate Math SI exact extension with cd/N/J/Hz/Bq/rad and kN/kJ/kHz/kBq/mrad (11 entries); no merge, implicit alias/profile fallback, historical mutation or wire admission. Freeze independent exponent/scale/kind and inverse/refusal tests; no nonlinear approximation through rational scale. Subsequent GREEN slices qualify prefix policy, selected imperial and affine extensions and explicit approximate/logarithmic policies with independent oracles and documented domain/precision limits; full existing C02 acceptance and API/Discovery disposition remain open. No GREEN completion or VERIFY readiness based solely on first exact-linear slice.";
const string afterRefinement="RED: reuse RS635's 78 declared IDs and RS636's finite reference comparison, without relabeling historical catalogues or importing an external standard. Pin independent expected controls for existing linear and tagged absolute/interval temperature conversions (including 32 F = 0 C, 18 F interval = 10 C interval, and incompatible dimensions refusal), observe the current constructor's acceptance of negative scale and nonzero offset for a linear definition as legacy policy gaps rather than rewriting the old contract, observe the two existing transform kinds and the seven absent literal symbols cd, N, J, Hz, Bq, rad, dB; no claim about entire SI/UCUM coverage. Test-only missing-policy observations should pass when the documented gap is measured; unexpected observations fail. Use the existing MSTest project and the retained roster/profile test, with locked restore and NuGet Audit. No source/catalogue mutation or new package during RED. Subsequent GREEN must separately admit versioned catalogue extension and explicit transform/numeric policy, distinguish quantity kind from dimension, preserve all historical identities and wire selectors, and refuse rather than approximate unsupported nonlinear conversions. Refine later slices from RED evidence; no blanket coverage, provider, generator or Discovery admission. Verify exact golden values, inverse/round-trip and invalid operations against independent oracles; retain final Discovery gate. Stop on any baseline mismatch; one focused test invocation and no full suite for the RED observation. RS656 stages six focused observations: three exact linear golden/inverse pairs, tagged temperature point/interval golden and inverse controls, three dimension/transform refusals, legacy negative scale and zero refusal, legacy linear offset and two tagged offset refusals, two transform names and seven absent literal symbols. Preserve the existing five RS635 tests; detailed actual output required. No historical contract is altered and no prospective policy is admitted by these observations. RS657 accepts the measured 11/11 RED results and readies GREEN only. First slice: a separate immutable ExactLinearUnitCatalog and ExactLinearCatalogEntry with explicit stable catalogue/version/unit identity, kind and provenance over existing UnitDefinition and ExactRational, positive linear scale/zero offset admission, bounded exact IDs, duplicate/case-alias refusal and ordinal-only lookup, same-kind and same-dimension conversion via PureUnitConverter. Built-in separate Math SI exact extension with cd/N/J/Hz/Bq/rad and kN/kJ/kHz/kBq/mrad (11 entries); no merge, implicit alias/profile fallback, historical mutation or wire admission. Freeze independent exponent/scale/kind and inverse/refusal tests; no nonlinear approximation through rational scale. Subsequent GREEN slices qualify prefix policy, selected imperial and affine extensions and explicit approximate/logarithmic policies with independent oracles and documented domain/precision limits; full existing C02 acceptance and API/Discovery disposition remain open. No GREEN completion or VERIFY readiness based solely on first exact-linear slice. RS658 implements the first exact-linear slice only: sealed immutable entry record and catalogue snapshot in the existing Standard assembly, explicit selected identity, ordinal lookup, case-collision rejection, exact scale/offset/system/transform and declared-kind admission, reuse of PureUnitConverter, eleven SI definitions and eight focused independent tests including the historical wire refusal. Keep GREEN in progress and retain the eleven RED observations and all remaining C02 acceptance; no publication or Discovery admission.";
const string wireBlocker="MATH-XR-007 G1 HOLD: RS654 confirms two ordinary per-ID ordinal mismatches; stable G1 admission, actual destination and separate owner authorization, exact whole-group promotion, independent feed readback and recipient readiness are outstanding.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.337";
    if(!target&&(string?)root["plan_version"]!="0.1.336")
        throw new InvalidOperationException("RS658 version.");
    var chunk=Find(root,"chunks","M15-W01-C02");
    var task=Find(chunk,"tasks","M15-W01-C02-T1");
    var red=Find(task,"subtasks","M15-W01-C02-T1-R");
    var green=Find(task,"subtasks","M15-W01-C02-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C02-T1-V");
    var wire=Find(root,"chunks","M15-W01-C05");
    var wireTask=Find(wire,"tasks","M15-W01-C05-T2");
    var wireVerify=Find(wireTask,"subtasks","M15-W01-C05-T2-V");
    if(new[]{chunk,task}.Any(n=>(string?)n["status"]!="in_progress"||Strings(n,"evidence").Length!=0)||
       (string?)red["status"]!="done"||!Strings(red,"evidence").SequenceEqual(redEvidence,StringComparer.Ordinal)||
       (string?)green["status"]!=(target?"in_progress":"ready")||Strings(green,"evidence").Length!=0||
       (string?)verify["status"]!="planned"||Strings(verify,"evidence").Length!=0||
       new[]{wire,wireTask,wireVerify}.Any(n=>(string?)n["status"]!="blocked"||(string?)n["blocker"]!=wireBlocker)||
       !Strings(chunk,"depends_on").SequenceEqual(new[]{"M15-W01-C01"},StringComparer.Ordinal)||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS658 canonical baseline or target mismatch.");
    if(!target)
    {
        green["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.337";
    }
});
p.ProjectPlan.TransitionNode("M15-W01-C02-T1-G","ready","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-G","in-progress");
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
