# RS612 Attempt 001 Payload Operations

- Operations: 13
- Changed: 3
- No change: 0
- Verified: 10
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS611/attempt-001.json` | run=RS611 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=in-progress |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=not-ready |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 10 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 11 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/VerifyM13SemanticRedContract.cs` | bytes=18810 |
| 12 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json` | bytes=29099 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-semantic-registry-red-contract-rs612.md` | bytes=3538 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS611/attempt-001.json`
- Summary: run=RS611 attempt=1 lineage=exact
- After SHA-256: `822610f05e877c8521f5a73222362097180baf87fe3fc662ee13f3abdba29f51`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=done
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=in-progress
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1 state=in-progress
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-R state=in-progress
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-G state=not-ready
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-V state=not-ready
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C04 state=not-ready
- After SHA-256: `da3834a69c277264a457378551f73fb293b0db78e4ede02999813c329db8d783`

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/VerifyM13SemanticRedContract.cs`
- Summary: bytes=18810
- After SHA-256: `f46974c16cee5b27d75c568f998e20d6cec5abc1eb4d007e5fa16e8b3d206ee8`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json`
- Summary: bytes=29099
- After SHA-256: `1301f20336c7c734a963a691006c4b2ee1aebd418440a8565b079320f4375400`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-semantic-registry-red-contract-rs612.md`
- Summary: bytes=3538
- After SHA-256: `1b4ba9160c69844e21e2d811f0bafb80c90b973274831a8dc82bfcb1db3ace26`

