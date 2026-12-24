# RS681 Attempt 001 Payload Operations

- Operations: 22
- Changed: 6
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS680/attempt-001.json` | run=RS680 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS680/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS680/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS680/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS680/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-R state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-G state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01-T1-V state=not-ready |
| 16 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 17 | `files.replace-from-staged` | Changed | `README.md` | bytes=18659 |
| 18 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-linearized-variance-green-rs681.md` | bytes=3630 |
| 19 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/LinearizedVariancePropagation.cs` | bytes=9021 |
| 20 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs` | bytes=4122 |
| 21 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16LinearizedVarianceGreenTests.cs` | bytes=14701 |
| 22 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS680/attempt-001.json`
- Summary: run=RS680 attempt=1 lineage=exact
- After SHA-256: `810ab6187fb9dac3d9937e836851e6a6f2c1c23327e2ae05c66a7fca6d35ccc4`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS680/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS680/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS680/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS680/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1 state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-R state=done
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-G state=in-progress
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01-T1-V state=not-ready
- After SHA-256: `cd20cc7caab26b75040b386b5cb7679a6090d17540cc8c4ddb1d3ada645576b5`

## 16. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 17. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18659
- Before SHA-256: `f0a261430a217bbea2d021ffb30484ecb5b695111e4a80828e08d3f9422eb575`
- After SHA-256: `40fedd9f0b8c99044afe435c8afab64d5f52656721cb7b8526aace461b5c49b1`

## 18. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-linearized-variance-green-rs681.md`
- Summary: bytes=3630
- After SHA-256: `d271ebde15df2784332de255c8316a5ec14c969ed22ac80b10ac388d43f10e1f`

## 19. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/LinearizedVariancePropagation.cs`
- Summary: bytes=9021
- After SHA-256: `3e20cbc9084fe12fa1d9b87d36cd70b288d6cedd2c730566eefb56bc7b046c93`

## 20. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/QuantityWithStandardUncertainty.cs`
- Summary: bytes=4122
- Before SHA-256: `ec3c832b79fa0c366dd735480aa2445ff508e15866bedae5d32406262defcd38`
- After SHA-256: `05d1bb9cea8f8f319e9717174431e6499a02bae85ea4d5b8e58bb7f09394e39d`

## 21. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16LinearizedVarianceGreenTests.cs`
- Summary: bytes=14701
- After SHA-256: `4a2371135aa4cb2e865355e96ea0b84c388f3a07888d8b3e3bd9028e23998a08`

## 22. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `f1e379a8d01c7a6a607c3d345c4a2344ee2a89934dd76418c94fc92e4ef2d0bb`
- After SHA-256: `f2003bfdc7a797d6e0a26f9860140f20d65c50f7122283c5f58f68f4191ebdb8`

