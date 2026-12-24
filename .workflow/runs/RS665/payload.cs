using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p=PayloadContext.Create();
p.Workflow.RequirePriorSuccess("RS664",1,"docs: close bounded catalogue C02 and ready typed quantity RED","0.1.82",0,0,0,true);
p.Require.JsonValueEquals(".aura/workflow/reports/RS664/attempt-001.json","/boundaryViolations",new JsonArray());
p.ProjectPlan.RequireNodeState("M12","done");
p.ProjectPlan.RequireNodeState("M13","blocked");
p.ProjectPlan.RequireNodeState("M15","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01","in-progress");
p.ProjectPlan.RequireNodeState("M15-W01-C01","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1","done");
p.ProjectPlan.RequireNodeState("M15-W01-C02-T1-V","done");
p.ProjectPlan.RequireNodeState("M15-W01-C03-T1-G","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C03-T1-V","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C04","not-ready");
p.ProjectPlan.RequireNodeState("M15-W01-C05","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2","blocked");
p.ProjectPlan.RequireNodeState("M15-W01-C05-T2-V","blocked");
p.ProjectPlan.RequireNodeState("M20","not-ready");
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json","/plan_version",JsonValue.Create("0.1.343"),JsonValue.Create("0.1.344"));
foreach(var path in new string[]{"README.md","docs/planning/decisions/m15-typed-quantity-red-observation-rs665.md","tests/projects/dw.quantities.tests/M15TypedQuantityRedTests.cs"})
    p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile(path));
string[] beforeFiles=new string[]{"docs/planning/decisions/m15-catalog-closure-and-typed-quantity-red-readiness-rs664.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md",".aura/workflow/reports/RS638/attempt-001.json","docs/planning/decisions/m15-typed-quantity-design-observation-rs638.md","docs/planning/decisions/m15-quantity-observation-closure-rs639.md","docs/engineering/ProbeM15TypedQuantityDesign.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs","src/projects/dw.quantities.standard/ApproximateUnitCatalog64.cs","docs/discovery/qualification/m15-catalog-api-disposition-rs662.json",".aura/workflow/reports/RS663/attempt-001.json","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15TypedQuantityRedTests.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/M15CatalogVerificationTests.cs","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs"};
string[] afterFiles=new string[]{"docs/planning/decisions/m15-catalog-closure-and-typed-quantity-red-readiness-rs664.md","docs/planning/decisions/m15-quantity-architecture-adr-rs640.md",".aura/workflow/reports/RS638/attempt-001.json","docs/planning/decisions/m15-typed-quantity-design-observation-rs638.md","docs/planning/decisions/m15-quantity-observation-closure-rs639.md","docs/engineering/ProbeM15TypedQuantityDesign.cs","src/projects/dw.quantities/Quantity.cs","src/projects/dw.quantities/DimensionVector.cs","src/projects/dw.quantities/ExactRational.cs","src/projects/dw.quantities/ExactBinaryNumber.cs","src/projects/dw.quantities/UnitDefinition.cs","src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs","src/projects/dw.quantities.standard/ExactLinearUnitCatalog.cs","src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs","src/projects/dw.quantities.standard/ApproximateUnitCatalog64.cs","docs/discovery/qualification/m15-catalog-api-disposition-rs662.json",".aura/workflow/reports/RS663/attempt-001.json","tests/projects/dw.quantities.tests/dw.quantities.tests.csproj","tests/projects/dw.quantities.tests/M15TypedQuantityRedTests.cs","tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs","tests/projects/dw.quantities.tests/M15CatalogVerificationTests.cs","tests/projects/dw.quantities.tests/M15CatalogObservationTests.cs",".aura/workflow/reports/RS664/attempt-001.json",".workflow/runs/RS664/preparation-proof.json","docs/planning/decisions/m15-typed-quantity-red-observation-rs665.md"};
string[] commands=new string[]{"dotnet run --file docs/planning/ValidatePlan.cs -- --check","dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter \"FullyQualifiedName~M15TypedQuantityRedTests|FullyQualifiedName~ElectrochemicalUnitProfileTests|FullyQualifiedName~M15CatalogVerificationTests|FullyQualifiedName~M15CatalogObservationTests\" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true"};
const string beforeReadiness="RS664 readies C03/T1/RED after C02 closure. Observe the actual absence of five proposed nominal core types, existing exact dynamic arithmetic, explicit unit/kind and approximate-policy controls in the existing quantity tests. No production mutation; GREEN/VERIFY and typed compiler qualification remain pending.";
const string afterReadiness="RS665 activates C03/T1/RED and stages five missing-contract observations against the actual exact kernel, explicit catalogue kinds and approximate policy. The 24 retained tests plus five new observations are expected to total 29; actual qualification and RED closure remain pending. No production mutation; GREEN/VERIFY not ready.";
const string beforeRefinement="RED: reuse RS638's observed disposable language experiment and the RS640 ADR, not a second arithmetic engine. First bounded nominal contract targets dw.quantities.Resistance, ElectricCurrent, Voltage, Energy and Torque. Add five test-only observations in M15TypedQuantityRedTests: compiled absence of those five proposed public types; exact dynamic Ohm-law product and both inverse controls with zero-divisor refusal; explicit selected kOhm/mA/V and energy/torque catalogue and legacy dimension-only controls; decimal-exact versus binary-exact and explicitly approximate angle controls; existing default Quantity/rational semantics. Use independent literal expectations (3/2 ohm * 4/3 ampere = 2 volt, 2 kiloohm * 3 milliampere = 6 volt, equal-dimension energy/torque legacy addition remains permitted, decimal 0.1=1/10 vs binary64 exact ratio 3602879701896397/36028797018963968). Pin relevant 12 electrochemical, seven C02 verification and five catalogue observation cases; expected 29 tests if unchanged. RED succeeds on measured missing contract, not invented production types. No project/dependency/production mutation. GREEN: use readonly nominal value facades over existing ExactRational/Quantity in the core, explicit exact base magnitude construction, checked dynamic bridge requiring dimension, ordinal declared kind and explicit provenance (caller declaration, not authentication), explicit signed-value/default policy per kind. First electrical slice: nonnegative passive Resistance, signed current and voltage, zero admissible defaults; R*I and I*R -> Voltage, V/R -> ElectricCurrent, V/I -> Resistance, denominator zero refusal and negative passive resistance refusal. Same-kind arithmetic uses core operations and does not infer a kind from dimensions. Energy and Torque are separate even with identical exponents, no mixed-kind addition; signed exact values with declared reference convention. Reuse versioned Standard catalogue for exact presentation conversions through explicit selected ID/kind; no implicit double coercion or unvalidated catalogue inference. Independently compile actual production API positives and individual expected CS0019/CS0029 refusals in bounded ignored build/artifacts workspaces using the RS638 probe methodology (locked audited restore, exact SDK, no maintained new project or provider); source-project typed qualification rather than prototype-only proof. Refine later nominal equal-dimension frequency/activity and angle/scalar boundaries and explicitly approximate typed angle policy over the C02 binary64 catalogue, including domain/default/refusal and no implicit exact/approximate bridge; keep C03's full acceptance, tagged temperature and historical wire separation. VERIFY independently checks actual signatures/compile and runtime evidence, compatibility and Documented-only API disposition before closure. C04 generation remains separate. No AURA/Decision policy, package publication, provider selection, wire/Discovery enrolment or sibling writes.";
const string afterRefinement="RED: reuse RS638's observed disposable language experiment and the RS640 ADR, not a second arithmetic engine. First bounded nominal contract targets dw.quantities.Resistance, ElectricCurrent, Voltage, Energy and Torque. Add five test-only observations in M15TypedQuantityRedTests: compiled absence of those five proposed public types; exact dynamic Ohm-law product and both inverse controls with zero-divisor refusal; explicit selected kOhm/mA/V and energy/torque catalogue and legacy dimension-only controls; decimal-exact versus binary-exact and explicitly approximate angle controls; existing default Quantity/rational semantics. Use independent literal expectations (3/2 ohm * 4/3 ampere = 2 volt, 2 kiloohm * 3 milliampere = 6 volt, equal-dimension energy/torque legacy addition remains permitted, decimal 0.1=1/10 vs binary64 exact ratio 3602879701896397/36028797018963968). Pin relevant 12 electrochemical, seven C02 verification and five catalogue observation cases; expected 29 tests if unchanged. RED succeeds on measured missing contract, not invented production types. No project/dependency/production mutation. GREEN: use readonly nominal value facades over existing ExactRational/Quantity in the core, explicit exact base magnitude construction, checked dynamic bridge requiring dimension, ordinal declared kind and explicit provenance (caller declaration, not authentication), explicit signed-value/default policy per kind. First electrical slice: nonnegative passive Resistance, signed current and voltage, zero admissible defaults; R*I and I*R -> Voltage, V/R -> ElectricCurrent, V/I -> Resistance, denominator zero refusal and negative passive resistance refusal. Same-kind arithmetic uses core operations and does not infer a kind from dimensions. Energy and Torque are separate even with identical exponents, no mixed-kind addition; signed exact values with declared reference convention. Reuse versioned Standard catalogue for exact presentation conversions through explicit selected ID/kind; no implicit double coercion or unvalidated catalogue inference. Independently compile actual production API positives and individual expected CS0019/CS0029 refusals in bounded ignored build/artifacts workspaces using the RS638 probe methodology (locked audited restore, exact SDK, no maintained new project or provider); source-project typed qualification rather than prototype-only proof. Refine later nominal equal-dimension frequency/activity and angle/scalar boundaries and explicitly approximate typed angle policy over the C02 binary64 catalogue, including domain/default/refusal and no implicit exact/approximate bridge; keep C03's full acceptance, tagged temperature and historical wire separation. VERIFY independently checks actual signatures/compile and runtime evidence, compatibility and Documented-only API disposition before closure. C04 generation remains separate. No AURA/Decision policy, package publication, provider selection, wire/Discovery enrolment or sibling writes. RS665 activates the first test-only RED with five named observation markers (TYPED-API, OHM, KIND, NUMERIC, DEFAULT), including both dynamic multiplication orders, both zero-divisor refusals, the exact prefix IDs and result policy, and legacy default scalar-only addition. Replay 24 retained cases; expect 29 total, reconcile actual receipt before RED closure.";
const string wireBlocker="MATH-XR-007 G1 HOLD: RS654 confirms two ordinary per-ID ordinal mismatches; stable G1 admission, actual destination and separate owner authorization, exact whole-group promotion, independent feed readback and recipient readiness are outstanding.";
static JsonNode Find(JsonNode root,string key,string id)=>root[key]!.AsArray().Single(x=>(string?)x?["id"]==id)!;
static string[] Strings(JsonNode node,string field)=>node[field]!.AsArray().Select(x=>(string)x!).ToArray();
p.Json.EditObject("docs/planning/backlog.json",root=>
{
    bool target=(string?)root["plan_version"]=="0.1.344";
    if(!target&&(string?)root["plan_version"]!="0.1.343")
        throw new InvalidOperationException("RS665 version.");
    var chunk=Find(root,"chunks","M15-W01-C03");
    var task=Find(chunk,"tasks","M15-W01-C03-T1");
    var red=Find(task,"subtasks","M15-W01-C03-T1-R");
    var green=Find(task,"subtasks","M15-W01-C03-T1-G");
    var verify=Find(task,"subtasks","M15-W01-C03-T1-V");
    var wire=Find(root,"chunks","M15-W01-C05");
    var wireTask=Find(wire,"tasks","M15-W01-C05-T2");
    var wireVerify=Find(wireTask,"subtasks","M15-W01-C05-T2-V");
    if((string?)Find(root,"chunks","M15-W01-C02")["status"]!="done"||
       new[]{chunk,task,red}.Any(n=>(string?)n["status"]!=(target?"in_progress":"ready")||Strings(n,"evidence").Length!=0)||
       new[]{green,verify}.Any(n=>(string?)n["status"]!="planned"||Strings(n,"evidence").Length!=0)||
       new[]{wire,wireTask,wireVerify}.Any(n=>(string?)n["status"]!="blocked"||(string?)n["blocker"]!=wireBlocker)||
       !Strings(chunk,"depends_on").SequenceEqual(new[]{"M15-W01-C02"},StringComparer.Ordinal)||
       Strings(chunk,"external_dependencies").Length!=0||
       !Strings(chunk,"files").SequenceEqual(target?afterFiles:beforeFiles,StringComparer.Ordinal)||
       !Strings(chunk,"commands").SequenceEqual(commands,StringComparer.Ordinal)||
       (string?)chunk["readiness"]!=(target?afterReadiness:beforeReadiness)||
       (string?)chunk["refinement"]!=(target?afterRefinement:beforeRefinement))
        throw new InvalidOperationException("RS665 canonical baseline or target mismatch.");
    if(!target)
    {
        foreach(var n in new[]{chunk,task,red})n["status"]="in_progress";
        chunk["files"]=p.Json.StringArray(afterFiles);
        chunk["readiness"]=afterReadiness;
        chunk["refinement"]=afterRefinement;
        root["plan_version"]="0.1.344";
    }
});
foreach(var id in new string[]{"M15-W01-C03","M15-W01-C03-T1","M15-W01-C03-T1-R"})p.ProjectPlan.TransitionNode(id,"ready","in-progress");
foreach(var id in new string[]{"M15-W01-C03","M15-W01-C03-T1","M15-W01-C03-T1-R"})p.ProjectPlan.RequireNodeState(id,"in-progress");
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
