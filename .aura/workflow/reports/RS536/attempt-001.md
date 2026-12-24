# RS536 Attempt 001 Payload Operations

- Operations: 6
- Changed: 2
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS535/attempt-002.json` | run=RS535 attempt=2 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12StableSdkFeatures.cs` | bytes=6582 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-stable-sdk-feature-red-rs536.md` | bytes=1245 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS535/attempt-002.json`
- Summary: run=RS535 attempt=2 lineage=exact
- After SHA-256: `56cbb2ff89b55f23779233ce0d9d2cbb2d306fc7926ece506318ac73378015ca`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-R state=in-progress
- After SHA-256: `e968abb057c20bd5138690c64d1d5c2d2cbddd45e6b3c94d766cfc755ca57e86`

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12StableSdkFeatures.cs`
- Summary: bytes=6582
- After SHA-256: `d78e24a1183e85ec91b1383cfa72eedd404cbcf891355d4bf00530dd428ce1fa`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-stable-sdk-feature-red-rs536.md`
- Summary: bytes=1245
- After SHA-256: `2b60cd5260514572ff4fac2b81163dea29fdf8bd7bf85bad37e3fb92c1f236a8`

