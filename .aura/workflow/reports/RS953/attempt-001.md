# RS953 Attempt 001 Payload Operations

- Operations: 21
- Changed: 5
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS952/attempt-001.json` | run=RS952 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS952/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS952/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-likelihood-contract-rs953.md` | bytes=1197 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m17-likelihood-oracles-rs953.json` | bytes=1488 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17LikelihoodRedTests.cs` | bytes=1156 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=54119 |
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
- Path: `.aura/workflow/reports/RS952/attempt-001.json`
- Summary: run=RS952 attempt=1 lineage=exact
- After SHA-256: `8c04c3f58948f0cb6145626998da9b9e0af6138d727956f950dce398624e49bd`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS952/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS952/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-likelihood-contract-rs953.md`
- Summary: bytes=1197
- After SHA-256: `7b72c5db664bc287a748928a5654d1510cb1081af68f3016ad9aa8940627e305`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m17-likelihood-oracles-rs953.json`
- Summary: bytes=1488
- After SHA-256: `d3e4b7edccb64d9f9197792dc5794e839c9f92417f4769fe00bb1029c0563b05`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17LikelihoodRedTests.cs`
- Summary: bytes=1156
- After SHA-256: `b9c2681f6f2cd0bc21aef10cf78ea2b837e97277a19d27de5212aa4f1347c435`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=54119
- Before SHA-256: `717ace56668827a1e96e9e97ba8a1751b0fcd50ce6a6dc95e385157bac13280f`
- After SHA-256: `bb2e59a3547d93eb90440b7367f51287fa7c7f3e83b8a0c958e7c76bd97d2ce7`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `61d2a117dcdc8dd223c07ccf26b271ccfa8e52253102d724cd9dc240c91fb8ae`
- After SHA-256: `8550a1445cb9d584e82a9e72d7cb4b5778a2aa495d9b6f131ccd1331bc0af7e5`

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

