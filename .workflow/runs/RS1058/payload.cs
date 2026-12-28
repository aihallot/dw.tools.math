using System.Diagnostics;
using System.Text.Json.Nodes;
using Dw.Tools.Workflow.Payloads;

var p = PayloadContext.Create();
p.Require.JsonValueEquals(".aura/workflow/reports/RS1057/attempt-001.json", "/outcome", JsonValue.Create("succeeded"));
p.Require.JsonValueEquals(".aura/workflow/reports/RS1057/attempt-001.json", "/boundaryViolations", new JsonArray());
p.Require.JsonValueEquals(".workflow/runs/RS1057/preparation-proof.json", "/payloadCompiled", JsonValue.Create(true));
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/plan_version", JsonValue.Create("0.1.724"), JsonValue.Create("0.1.725"));

var productBaseline = new JsonObject
{
    ["id"] = "M18-W01-C03",
    ["tag"] = "numerics",
    ["release"] = "M18",
    ["work_package"] = "M18-W01",
    ["title"] = "Dense/sparse linear algebra",
    ["kind"] = "code",
    ["size"] = "M",
    ["status"] = "planned",
    ["depends_on"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" }),
    ["external_dependencies"] = new JsonArray(),
    ["requirements"] = p.Json.StringArray(new[] { "M18-W01-C03-R1" }),
    ["deliverables"] = "Deliver bounded larger matrices, CSR/CSC sparse formats, linear solves, norms, eigenvalue and SVD contracts with measured budgets.",
    ["acceptance"] = "Analytic matrices and independent provider/reference comparison, rank deficiency, ill-conditioning, residual and convergence oracles; no universal solver guarantee.",
    ["boundary_acceptance"] = "Math-owned generic calculations only; no AURA/Decision policy, sibling writes, silent semantic change, package publication or unsupported claims. Classify APIs and preserve or regenerate admitted Discovery contracts and evidence where applicable.",
    ["test_suites"] = p.Json.StringArray(new[] { "CONTRACT", "BOUNDARY", "REPLAY", "INTEROP", "EXACT", "NUMERIC" }),
    ["proposed_files"] = p.Json.StringArray(new[] { "src/projects/dw.tools.math.numerics", "src/projects", "tests/projects", "docs/distribution" }),
    ["proposed_test_file"] = null,
    ["proposed_commands"] = p.Json.StringArray(new[] { "dotnet run --file docs/planning/ValidatePlan.cs -- --check", "Targeted C# qualification command to refine against actual source and runner before ready." }),
    ["files"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" }),
    ["commands"] = new JsonArray(),
    ["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json" }),
    ["tasks"] = p.Json.Array(new JsonNode[]
    {
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T1",
            ["title"] = "Dense/sparse linear algebra",
            ["behavior"] = "Deliver bounded larger matrices, CSR/CSC sparse formats, linear solves, norms, eigenvalue and SVD contracts with measured budgets.",
            ["test_case"] = "Analytic matrices and independent provider/reference comparison, rank deficiency, ill-conditioning, residual and convergence oracles; no universal solver guarantee.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-R",
                    ["title"] = "RED",
                    ["description"] = "Inspect existing reusable functionality and establish a bounded independent failing/negative contract or missing qualification.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement or qualify the minimum admitted slice with explicit numerical and compatibility boundaries.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Independently verify the stated acceptance, historical compatibility, API disposition, generated Discovery and durable evidence.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        }
    }),
    ["readiness"] = "RS1057 selects the already accepted bounded CSR/CSC storage interchange candidate over existing SparseMatrix64; no separate downstream demand has been verified. C03 remains planned/not-ready pending bounded task decomposition and exact RED admission.",
    ["refinement"] = "Preserve RS1056 dependency reconciliation and M3 scope. First candidate: canonical zero-based CSR/CSC import/export using retained SparseMatrix64 coordinates and 4096-cell/entry caps, independent literal/negative/replay oracles, explicit copy and work bounds. Wider matrices, sparse solves, norms, spectral algorithms and all enclosure/provider work remain outside this slice; retain remaining C03 acceptance."
};
var productTarget = new JsonObject
{
    ["id"] = "M18-W01-C03",
    ["tag"] = "numerics",
    ["release"] = "M18",
    ["work_package"] = "M18-W01",
    ["title"] = "Dense/sparse linear algebra",
    ["kind"] = "code",
    ["size"] = "M",
    ["status"] = "planned",
    ["depends_on"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" }),
    ["external_dependencies"] = new JsonArray(),
    ["requirements"] = p.Json.StringArray(new[] { "M18-W01-C03-R1" }),
    ["deliverables"] = "Deliver bounded larger matrices, CSR/CSC sparse formats, linear solves, norms, eigenvalue and SVD contracts with measured budgets.",
    ["acceptance"] = "Analytic matrices and independent provider/reference comparison, rank deficiency, ill-conditioning, residual and convergence oracles; no universal solver guarantee.",
    ["boundary_acceptance"] = "Math-owned generic calculations only; no AURA/Decision policy, sibling writes, silent semantic change, package publication or unsupported claims. Classify APIs and preserve or regenerate admitted Discovery contracts and evidence where applicable.",
    ["test_suites"] = p.Json.StringArray(new[] { "CONTRACT", "BOUNDARY", "REPLAY", "INTEROP", "EXACT", "NUMERIC" }),
    ["proposed_files"] = p.Json.StringArray(new[] { "src/projects/dw.tools.math.numerics", "src/projects", "tests/projects", "docs/distribution" }),
    ["proposed_test_file"] = null,
    ["proposed_commands"] = p.Json.StringArray(new[] { "dotnet run --file docs/planning/ValidatePlan.cs -- --check", "Targeted C# qualification command to refine against actual source and runner before ready." }),
    ["files"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-decomposition-rs1058.md", "docs/planning/ValidateM18LinearAlgebraDecomposition.cs", ".aura/workflow/reports/RS1057/attempt-001.json", ".workflow/runs/RS1057/preparation-proof.json" }),
    ["commands"] = new JsonArray(),
    ["evidence"] = p.Json.StringArray(new[] { "docs/planning/decisions/m18-linear-algebra-dependency-review-rs1055.md", "docs/planning/decisions/m18-interval-frontier-rs1054.md", ".aura/workflow/reports/RS1054/attempt-001.json", ".workflow/runs/RS1054/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-dependency-reconciliation-rs1056.md", "docs/planning/ValidateM18LinearAlgebraDependencyReconciliation.cs", ".aura/workflow/reports/RS1055/attempt-001.json", ".workflow/runs/RS1055/preparation-proof.json", "docs/planning/decisions/m18-sparse-storage-frontier-rs1057.md", ".aura/workflow/reports/RS1056/attempt-001.json", ".workflow/runs/RS1056/preparation-proof.json", "docs/planning/decisions/m18-linear-algebra-decomposition-rs1058.md", "docs/planning/ValidateM18LinearAlgebraDecomposition.cs", ".aura/workflow/reports/RS1057/attempt-001.json", ".workflow/runs/RS1057/preparation-proof.json" }),
    ["tasks"] = p.Json.Array(new JsonNode[]
    {
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T1",
            ["title"] = "Canonical CSR/CSC storage interchange",
            ["behavior"] = "Bounded lossless canonical CSR/CSC import and export over retained SparseMatrix64; 4096 cells/entries, 4097 offsets, defensive immutable ownership, no implicit densification or provider.",
            ["test_case"] = "Freeze literal CSR/CSC and ordered coordinate/dense oracles, exact bit preservation, empty segments, bounds, malformed and ownership refusals; measure work and allocated bytes before GREEN.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-R",
                    ["title"] = "RED",
                    ["description"] = "Freeze the exact RS1058 CSR/CSC contract and independent literal, negative, ownership and replay witnesses; observe missing compiled operations before GREEN.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement only the admitted CSR/CSC interchange with bounded traversal, defensive ownership and explicit refusal; measure costs.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Verify independent bit-exact witnesses, retained M3 compatibility, measured budgets, API disposition and Discovery obligations.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T2",
            ["title"] = "Bounded larger matrices and norms",
            ["behavior"] = "Refine justified larger dense matrix shapes and bounded norms against retained M3 matrix admission; no implicit widening, enclosure or provider admission.",
            ["test_case"] = "Independent analytic matrix and norm references, overflow and shape refusals, scale and ill-conditioning witnesses, measured work/storage and explicit numerical tolerance.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-R",
                    ["title"] = "RED",
                    ["description"] = "Inspect existing reusable functionality and establish a bounded independent failing/negative contract or missing qualification.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement or qualify the minimum admitted slice with explicit numerical and compatibility boundaries.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Independently verify the stated acceptance, historical compatibility, API disposition, generated Discovery and durable evidence.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T3",
            ["title"] = "Bounded dense and sparse linear solves",
            ["behavior"] = "Refine justified dense/sparse linear solve contracts against retained M3 factors and solve gates; no general sparse solver guarantee.",
            ["test_case"] = "Independent analytic/reference solves, rank deficiency, ill-conditioning, residual and convergence oracles; typed nonpartial refusals and measured budgets.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-R",
                    ["title"] = "RED",
                    ["description"] = "Inspect existing reusable functionality and establish a bounded independent failing/negative contract or missing qualification.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement or qualify the minimum admitted slice with explicit numerical and compatibility boundaries.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Independently verify the stated acceptance, historical compatibility, API disposition, generated Discovery and durable evidence.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T4",
            ["title"] = "Bounded eigenvalue contracts",
            ["behavior"] = "Refine justified eigenvalue domains and explicit convergence/precision policies; no universal spectral solver claim.",
            ["test_case"] = "Analytic matrices and independent provider/reference comparison, multiplicity and ill-conditioning, residual and convergence oracles, measured budgets and nonpartial refusal.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-R",
                    ["title"] = "RED",
                    ["description"] = "Inspect existing reusable functionality and establish a bounded independent failing/negative contract or missing qualification.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement or qualify the minimum admitted slice with explicit numerical and compatibility boundaries.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Independently verify the stated acceptance, historical compatibility, API disposition, generated Discovery and durable evidence.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T5",
            ["title"] = "Bounded singular value decomposition contracts",
            ["behavior"] = "Refine justified SVD domains against retained M3 restricted SVD gate; preserve separate admission and no universal solver guarantee.",
            ["test_case"] = "Independent analytic/reference singular values, reconstruction and residual, rank deficiency, ill-conditioning and convergence oracles, measured budgets and nonpartial refusal.",
            ["status"] = "planned",
            ["evidence"] = new JsonArray(),
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-R",
                    ["title"] = "RED",
                    ["description"] = "Inspect existing reusable functionality and establish a bounded independent failing/negative contract or missing qualification.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-G",
                    ["title"] = "GREEN",
                    ["description"] = "Implement or qualify the minimum admitted slice with explicit numerical and compatibility boundaries.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-V",
                    ["title"] = "Verify and document",
                    ["description"] = "Independently verify the stated acceptance, historical compatibility, API disposition, generated Discovery and durable evidence.",
                    ["status"] = "planned",
                    ["evidence"] = new JsonArray()
                }
            })
        }
    }),
    ["readiness"] = "RS1058 decomposes the accepted C03 responsibility into five bounded tasks and binds T1 CSR/CSC RED acceptance; all tasks and leaves remain planned/not-ready until separate durable admission.",
    ["refinement"] = "Preserve RS1056 prerequisites, explicit C02 integrated gate and all HOLDs. Retain the original C03 deliverables and acceptance unchanged. T1 is the only selected candidate; T2-T5 need separate named justified slices and retained M3 gates. No downstream demand, interval API, provider or wider capacity admission."
};
var nativeBaseline = new JsonObject
{
    ["id"] = "M18-W01-C03",
    ["title"] = "Dense/sparse linear algebra",
    ["state"] = "not-ready",
    ["tasks"] = p.Json.Array(new JsonNode[]
    {
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T1",
            ["title"] = "Dense/sparse linear algebra",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        }
    }),
    ["dependsOn"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" })
};
var nativeTarget = new JsonObject
{
    ["id"] = "M18-W01-C03",
    ["title"] = "Dense/sparse linear algebra",
    ["state"] = "not-ready",
    ["tasks"] = p.Json.Array(new JsonNode[]
    {
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T1",
            ["title"] = "Canonical CSR/CSC storage interchange",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T1-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T2",
            ["title"] = "Bounded larger matrices and norms",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T2-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T3",
            ["title"] = "Bounded dense and sparse linear solves",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T3-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T4",
            ["title"] = "Bounded eigenvalue contracts",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T4-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        },
        new JsonObject
        {
            ["id"] = "M18-W01-C03-T5",
            ["title"] = "Bounded singular value decomposition contracts",
            ["state"] = "not-ready",
            ["subtasks"] = p.Json.Array(new JsonNode[]
            {
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-R",
                    ["title"] = "RED",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-G",
                    ["title"] = "GREEN",
                    ["state"] = "not-ready"
                },
                new JsonObject
                {
                    ["id"] = "M18-W01-C03-T5-V",
                    ["title"] = "Verify and document",
                    ["state"] = "not-ready"
                }
            })
        }
    }),
    ["dependsOn"] = p.Json.StringArray(new[] { "M18-W01-C01", "M3-W01-C02", "M3-W01-C03" })
};

// No existing ProjectPlan operation decomposes an existing phase into tasks with subtasks.
// Use the bounded Require and Json.EditObject SDK operations, retaining strict whole-subtree guards.
p.Require.JsonValueBaselineOrTarget("docs/planning/backlog.json", "/chunks/115", productBaseline, productTarget);
p.Require.JsonValueBaselineOrTarget(".aura/workflow/plan/project.json", "/milestones/18/workPackages/0/phases/2", nativeBaseline, nativeTarget);
p.ProjectPlan.RequireDirectChild("M18-W01", "M18-W01-C03");
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/decisions/m18-linear-algebra-decomposition-rs1058.md"));
p.Files.ReplaceFromStagedMirror(PayloadPath.RepositoryFile("docs/planning/ValidateM18LinearAlgebraDecomposition.cs"));
p.Json.EditObject("docs/planning/backlog.json", root =>
{
    var chunks = root["chunks"]!.AsArray();
    if ((string?)root["plan_version"] == "0.1.724" && JsonNode.DeepEquals(chunks[115], productBaseline))
    {
        chunks[115] = productTarget.DeepClone();
        root["plan_version"] = "0.1.725";
    }
    else if ((string?)root["plan_version"] != "0.1.725" || !JsonNode.DeepEquals(chunks[115], productTarget))
        throw new InvalidOperationException("Unexpected C03 product baseline or exact target.");
});
p.Json.EditObject(".aura/workflow/plan/project.json", root =>
{
    var phases = root["milestones"]!.AsArray()[18]!["workPackages"]!.AsArray()[0]!["phases"]!.AsArray();
    if (JsonNode.DeepEquals(phases[2], nativeBaseline)) phases[2] = nativeTarget.DeepClone();
    else if (!JsonNode.DeepEquals(phases[2], nativeTarget)) throw new InvalidOperationException("Unexpected C03 native baseline or exact target.");
});
p.Require.JsonValueEquals("docs/planning/backlog.json", "/chunks/115", productTarget);
p.Require.JsonValueEquals(".aura/workflow/plan/project.json", "/milestones/18/workPackages/0/phases/2", nativeTarget);
foreach (var taskId in new[] { "M18-W01-C03-T1", "M18-W01-C03-T2", "M18-W01-C03-T3", "M18-W01-C03-T4", "M18-W01-C03-T5" })
{
    p.ProjectPlan.RequireDirectChild("M18-W01-C03", taskId);
    p.ProjectPlan.RequireNodeState(taskId, "not-ready");
    foreach (var suffix in new[] { "-R", "-G", "-V" })
    {
        p.ProjectPlan.RequireDirectChild(taskId, taskId + suffix);
        p.ProjectPlan.RequireNodeState(taskId + suffix, "not-ready");
    }
}
foreach (var id in new[] { "M17", "M17-W02", "M13", "M14", "M15", "M16" }) p.ProjectPlan.RequireNodeState(id, "blocked");
foreach (var id in new[] { "M17-W02-C01", "M17-W02-C02", "M14-W02-C03", "M18-W01-C01", "M18-W01-C01-T1", "M18-W01-C01-T1-A", "M18-W01-C01-T1-B", "M18-W01-C01-T1-C", "M3-W01-C02", "M3-W01-C03" }) p.ProjectPlan.RequireNodeState(id, "done");
foreach (var id in new[] { "M17-W02-C03", "M14-W02-C04", "M13-W02-C05", "M18-W01-C02", "M18-W01-C02-T1", "M18-W01-C02-T1-R", "M18-W01-C02-T1-G", "M18-W01-C02-T1-V", "M18-W01-C03", "M18-W01-C03-T1", "M18-W01-C03-T1-R", "M18-W01-C03-T1-G", "M18-W01-C03-T1-V", "M18-W01-C04", "M18-W01-C05" }) p.ProjectPlan.RequireNodeState(id, "not-ready");
foreach (var id in new[] { "M18", "M18-W01" }) p.ProjectPlan.RequireNodeState(id, "in-progress");
using (var renderer = new Process { StartInfo = new ProcessStartInfo { FileName = "dotnet", WorkingDirectory = p.RepositoryRoot, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } })
{
    foreach (var arg in new[] { "run", "--file", "docs/planning/ValidatePlan.cs", "--", "--write" }) renderer.StartInfo.ArgumentList.Add(arg);
    if (!renderer.Start()) throw new InvalidOperationException("Planning renderer unavailable.");
    var stdout = renderer.StandardOutput.ReadToEndAsync(); var stderr = renderer.StandardError.ReadToEndAsync();
    if (!renderer.WaitForExit(240000)) { renderer.Kill(entireProcessTree: true); throw new TimeoutException("Planning renderer timed out."); }
    var output = stdout.GetAwaiter().GetResult() + "\n" + stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if (renderer.ExitCode != 0) throw new InvalidOperationException("Planning renderer failed: " + output);
}
return p.Complete();
