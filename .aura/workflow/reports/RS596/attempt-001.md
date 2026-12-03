# RS596 Attempt 001 Payload Operations

- Operations: 13
- Changed: 4
- No change: 0
- Verified: 9
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS595/attempt-001.json` | run=RS595 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02-T1-V state=not-ready |
| 8 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 9 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/InspectM12EvaluatedProjects.cs` | bytes=12310 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12PinnedAssemblies.cs` | bytes=16508 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-delivered-provider-fixture-evidence-and-roster-rs596.md` | bytes=3855 |
| 13 | `files.replace-from-staged` | Changed | `docs/coordination/requests/README.md` | bytes=1864 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS595/attempt-001.json`
- Summary: run=RS595 attempt=1 lineage=exact
- After SHA-256: `97960c265102361fc47066d93e29e62824c6c095118e4e978cc359455c39c621`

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
- Path: `docs/engineering/InspectM12EvaluatedProjects.cs`
- Summary: bytes=12310
- Before SHA-256: `3a417193f39dc2acdae00138bd8a58f15117b15bbb657f55db3e19b1534b1a8e`
- After SHA-256: `5ef1df909acd65bdd9d17537c230167933780115c2ab2ad1a065f2553624343b`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12PinnedAssemblies.cs`
- Summary: bytes=16508
- Before SHA-256: `e487ec9665336e3ec5d820ecd7bbf594e1d07767944ad313e34aa16d04754322`
- After SHA-256: `c09d7ef9ded2563e93caa7d310cb857805052b9512b2720c92a634592627fc08`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-delivered-provider-fixture-evidence-and-roster-rs596.md`
- Summary: bytes=3855
- After SHA-256: `e5d8fcba280e3001314330f6140b3e5b887bf8c88ca5d5f31f0cbd6529c0f7b5`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/coordination/requests/README.md`
- Summary: bytes=1864
- Before SHA-256: `a9ab922c82462c32ebb7e704219908ed68803a2d36859e75bfacde60d53a32bf`
- After SHA-256: `3aee602935811bc10292614f417d3d689751cafe553e74a6fe8645936b610f98`

