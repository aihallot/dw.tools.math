# RS611 Attempt 001 Payload Operations

- Operations: 13
- Changed: 3
- No change: 0
- Verified: 10
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS610/attempt-001.json` | run=RS610 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=in-progress |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=not-ready |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=not-ready |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 10 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 11 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs` | bytes=15169 |
| 12 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json` | bytes=8339 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-semantic-registry-red-fixtures-rs611.md` | bytes=4371 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS610/attempt-001.json`
- Summary: run=RS610 attempt=1 lineage=exact
- After SHA-256: `5b99760fb976ea4a3f50722a2012eec0d85e6fd4e6ef58394cb29221b7cefd63`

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
- Path: `docs/discovery/qualification/ObserveM13SemanticRegistryRed.cs`
- Summary: bytes=15169
- After SHA-256: `652a37da12a00417abc4d5b9b394b080e04c4c63fa942583986e10a656ce7a05`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json`
- Summary: bytes=8339
- After SHA-256: `90cb9fc831f6247d2ad190f81c81312e3abe16cb2a5baf10e603d59faf0edd1d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-semantic-registry-red-fixtures-rs611.md`
- Summary: bytes=4371
- After SHA-256: `3970e5d0a16c79e7424a7c3662a176a8c632784721c9a209d8b58fe700d6fb3b`

