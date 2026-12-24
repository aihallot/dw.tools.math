# RS951 Attempt 001 Payload Operations

- Operations: 24
- Changed: 8
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS950/attempt-001.json` | run=RS950 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS950/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS950/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-estimation-red-observation-rs951.md` | bytes=2774 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m17-estimation-oracles-rs951.json` | bytes=4514 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=3701 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=53734 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01 state=done |
| 11 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C02 ready->in-progress |
| 12 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 ready->in-progress |
| 13 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R ready->in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS950/attempt-001.json`
- Summary: run=RS950 attempt=1 lineage=exact
- After SHA-256: `48c39cd59b0100b058534f7e99a28e66b3895dcd6ea62f3371645d672a702528`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS950/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS950/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-estimation-red-observation-rs951.md`
- Summary: bytes=2774
- After SHA-256: `6956eeea6f45d61ff7c8f289e8bc7f0e789e934445df6f859616d9e6c020d1f5`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m17-estimation-oracles-rs951.json`
- Summary: bytes=4514
- After SHA-256: `536afadc962a2ee0b3682641f200e97b9d3b5bde31e866650d3a87387709d89c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=3701
- After SHA-256: `b8381e9970baf62138255829b23d462d1def39f62557ef964c1e4de04f6f540a`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=53734
- Before SHA-256: `bc11d254f21111253a9b4a894f8171cb03df347ee6a0816effa8232ff4d90bc0`
- After SHA-256: `cefbe010fce6fa957a98f7972ce3d05ef062c7d2e9ba2177cf971121e8338bbd`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `2d0c9dbaa34a048adb5fb3f0cc68fe09b20be20a890fd8c94d180423f909d757`
- After SHA-256: `816f79c80559335d815fb3d59b48086b71188110c5bae8d3455ac7f51ebcc87f`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01 state=done
- After SHA-256: `56528b7c7cfd9d777b3cd6a1630321a21f38203b007f701e4167a50a42f479e0`

## 11. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 ready->in-progress
- Before SHA-256: `56528b7c7cfd9d777b3cd6a1630321a21f38203b007f701e4167a50a42f479e0`
- After SHA-256: `228d7e2be7cedea722b097159f714f13dd88d49ee4ad4adf7f4b25d0bba38938`

## 12. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 ready->in-progress
- Before SHA-256: `228d7e2be7cedea722b097159f714f13dd88d49ee4ad4adf7f4b25d0bba38938`
- After SHA-256: `1cf138ca6d0872bce4ad2a2390c67b69fd0b58e4e439aadd1c164479865075bf`

## 13. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R ready->in-progress
- Before SHA-256: `1cf138ca6d0872bce4ad2a2390c67b69fd0b58e4e439aadd1c164479865075bf`
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=in-progress
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `165f8386dba6644a9a9b190cfb1684aadfc0034bafca2cadcec188c1feba7918`

