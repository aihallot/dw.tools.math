# RS967 Attempt 001 Payload Operations

- Operations: 24
- Changed: 8
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS966/attempt-001.json` | run=RS966 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS966/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS966/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-regression-resampling-red-observation-rs967.md` | bytes=1371 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m17-regression-resampling-oracles-rs967.json` | bytes=3128 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingObservationTests.cs` | bytes=6636 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=56955 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=done |
| 11 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C03 ready->in-progress |
| 12 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1 ready->in-progress |
| 13 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-R ready->in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-R state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-G state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-V state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS966/attempt-001.json`
- Summary: run=RS966 attempt=1 lineage=exact
- After SHA-256: `a86529f389b4246761a2ca789ebb9671c0b44f54175e37ce3498b6bf6f4b7db0`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS966/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS966/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-regression-resampling-red-observation-rs967.md`
- Summary: bytes=1371
- After SHA-256: `894000bcab9014da3fa1be42bd7111a59c5c8e19665b92ddd3b87c685e95373e`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m17-regression-resampling-oracles-rs967.json`
- Summary: bytes=3128
- After SHA-256: `b5200c70bb7e05b26bae66999cd69c7f3c763a37febb54b5067beebc64ef3da1`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17RegressionResamplingObservationTests.cs`
- Summary: bytes=6636
- After SHA-256: `24c94a6525e1d3a57fa723ac5d6e8afa3ab17b38814d0d7df86f9cac86b6866d`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=56955
- Before SHA-256: `33043417ac22a5db4a5ed018d509bfe71e136f717c6b0a1a0d18099248983295`
- After SHA-256: `eb7c5ba90b84eb2b3c63d9805a85e64bef947be928896691abfdf3ad75333e27`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `2fdbbca0b5d5226ac3ee0fa6f31b1806c73e7c7ab8a9bb9eb2fce3b21ecf1979`
- After SHA-256: `e782372929c1d5fdf98863e5670302d801101717cc92233659241d58167d12c0`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=done
- After SHA-256: `358d7c0d8de0f67fbeb9572ffed2e3c6fbc2e01e0daad9cd0d9245cd69ca2158`

## 11. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 ready->in-progress
- Before SHA-256: `358d7c0d8de0f67fbeb9572ffed2e3c6fbc2e01e0daad9cd0d9245cd69ca2158`
- After SHA-256: `565c18a1aa27a517b6667d527482d7b9eb7bc8cef4b752e1509358da396fc45c`

## 12. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1 ready->in-progress
- Before SHA-256: `565c18a1aa27a517b6667d527482d7b9eb7bc8cef4b752e1509358da396fc45c`
- After SHA-256: `ebcaf7448379326231b96abcf1e18664e3506163147734fc326675892661c1c9`

## 13. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-R ready->in-progress
- Before SHA-256: `ebcaf7448379326231b96abcf1e18664e3506163147734fc326675892661c1c9`
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1 state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-R state=in-progress
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-G state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-V state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `ac09ed5ffec3f52e2b9d53ac745d59a89372da9d16a0b73bf91c851936c620d3`

