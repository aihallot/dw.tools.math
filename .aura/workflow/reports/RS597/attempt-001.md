# RS597 Attempt 001 Payload Operations

- Operations: 13
- Changed: 4
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS596/attempt-001.json` | run=RS596 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12NuGetMetadataProvider.cs` | bytes=21118 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13DeliveredMetadataOracle.cs` | bytes=22596 |
| 12 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs` | bytes=20759 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-retained-math-accounting-observation-rs597.md` | bytes=2915 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS596/attempt-001.json`
- Summary: run=RS596 attempt=1 lineage=exact
- After SHA-256: `a876e78c5dea3f7ac1223e30a39976de7484bf35872aa5e368267e153e41305b`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01 state=done
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=in-progress
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1 state=in-progress
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-R state=done
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-G state=not-ready
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02-T1-V state=not-ready
- After SHA-256: `b07849c18dce5ce313f8f951994c300b04a2755f0c2b66ce15d42b9753ad2f89`

## 8. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12NuGetMetadataProvider.cs`
- Summary: bytes=21118
- Before SHA-256: `2058492766d3b260ce0aa2570deff4fcefc92494f3dc826a1f25908cf0fbc63a`
- After SHA-256: `8ce44bd6fde55a54e4cfb2f5399f6334a7bd72728cad7eb8029c974f28c02779`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13DeliveredMetadataOracle.cs`
- Summary: bytes=22596
- Before SHA-256: `ab550bd1e89d2e10edd5d4e98f7fe3be099b37cd35fab241bc678cd592dec800`
- After SHA-256: `cda28d6be3450bf95d3d3fee085fc7e4b1baee5e3d9bee5003c1b67beab3a6fc`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M13RetainedMathAccountingConsumer.cs`
- Summary: bytes=20759
- After SHA-256: `8c8663282af9334908756a8945959104cbcb7fbfcb208313ce13c03be4e01dec`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-retained-math-accounting-observation-rs597.md`
- Summary: bytes=2915
- After SHA-256: `1b0c89554c49bdc2c561bc7d35c14f42b0028bb10e0c966fa164b8f730ad2733`

