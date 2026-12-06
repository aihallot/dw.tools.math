# RS659 Attempt 002 Payload Operations

- Operations: 29
- Changed: 2
- No change: 3
- Verified: 24
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS658/attempt-001.json` | run=RS658 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS658/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS658/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS658/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=in-progress |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1-R state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1-G state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1-V state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2-V state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T1 state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2-R state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2-G state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 24 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=target |
| 25 | `files.replace-from-staged` | NoChange | `README.md` | staged content already installed |
| 26 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m15-exact-prefix-catalog-green-rs659.md` | bytes=6154 |
| 27 | `files.replace-from-staged` | NoChange | `src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs` | staged content already installed |
| 28 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M15ExactPrefixCatalogGreenTests.cs` | bytes=13348 |
| 29 | `json.edit-object` | NoChange | `docs/planning/backlog.json` | semantic content already matches |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS658/attempt-001.json`
- Summary: run=RS658 attempt=1 lineage=exact
- After SHA-256: `dfdd83942482f2f6cf52701aeeb742bfecd6e0efd75a7462e189b59b9e705353`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS658/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS658/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS658/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=in-progress
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=in-progress
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01 state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02 state=in-progress
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1 state=in-progress
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1-R state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1-G state=in-progress
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1-V state=not-ready
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2 state=blocked
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2-V state=blocked
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T1 state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2-R state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2-G state=done
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03 state=not-ready
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `14ab232c785101e9992f9c9ea662586a7998a0551ef50c906277ba6d2476e93d`

## 24. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=target

## 25. `files.replace-from-staged`

- Status: `NoChange`
- Path: `README.md`
- Summary: staged content already installed
- Before SHA-256: `8e6a15268a69263a9190683a68edf85551076143b998cea984fca2466cdd5baf`
- After SHA-256: `8e6a15268a69263a9190683a68edf85551076143b998cea984fca2466cdd5baf`

## 26. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m15-exact-prefix-catalog-green-rs659.md`
- Summary: bytes=6154
- Before SHA-256: `0f7c7ced5c5df1508752b2e5349f5255a1a88baa9210184e1b6c6afe28f2784a`
- After SHA-256: `12eda209a04a83c614f44953ae79c5fe316604c0aa1f2239c081477ed7c9c079`

## 27. `files.replace-from-staged`

- Status: `NoChange`
- Path: `src/projects/dw.quantities.standard/ExactPrefixUnitCatalog.cs`
- Summary: staged content already installed
- Before SHA-256: `8d3e6db7970ad921f52cee9d9dc9f3fe6aa483aeaf81bdf077dbb58147eede3c`
- After SHA-256: `8d3e6db7970ad921f52cee9d9dc9f3fe6aa483aeaf81bdf077dbb58147eede3c`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M15ExactPrefixCatalogGreenTests.cs`
- Summary: bytes=13348
- Before SHA-256: `9870cbce236ced165b3b692d0cd20b8fe77b3c910187e2710223d4f248346539`
- After SHA-256: `3448c4fb315b75a35a068e360befe2237fcdd7f08a10039dbff5baef3dcbe2a1`

## 29. `json.edit-object`

- Status: `NoChange`
- Path: `docs/planning/backlog.json`
- Summary: semantic content already matches

