# RS955 Attempt 001 Payload Operations

- Operations: 21
- Changed: 5
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS954/attempt-001.json` | run=RS954 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS954/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS954/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-comparison-pearson-contract-rs955.md` | bytes=1605 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json` | bytes=1815 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs` | bytes=1065 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=54585 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=not-ready |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS954/attempt-001.json`
- Summary: run=RS954 attempt=1 lineage=exact
- After SHA-256: `266867c709d3ff9bf31be22f9664d287e7ba4ecb4fd69fdb4d054c78a7298ee7`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS954/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS954/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-comparison-pearson-contract-rs955.md`
- Summary: bytes=1605
- After SHA-256: `9b03eab1c99fcd3530abf364acf6a279d9677d5775b26c0ea75a2dd3906135fa`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m17-comparison-pearson-oracles-rs955.json`
- Summary: bytes=1815
- After SHA-256: `23d8cb315a727718ceed4aeb551dc4519b54eb4197a123fd4a1f9ebd04654622`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonRedTests.cs`
- Summary: bytes=1065
- After SHA-256: `aa209f8376f0109b6e12d2a3c3e09eb33288b1f006956b05e52486a4dde10b3c`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=54585
- Before SHA-256: `cdc871e5bbf26e96dd9c926265a558c126d16e4c544cad31f9dd9f4599828a70`
- After SHA-256: `48f3090ed94520dc28f0268e4148da772be45ba5fbe3b3fd6bff0f5306a13948`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `13ebca49e476c3911b5c549c6059b9d22d111b624609d1979ee2ba3f88dbaeb5`
- After SHA-256: `fc360ef167dea3b2ca05b5a0c0de32752c3d44f79ac42fbf258608650c3c537f`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01 state=done
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

