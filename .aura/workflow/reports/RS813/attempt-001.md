# RS813 Attempt 001 Payload Operations

- Operations: 38
- Changed: 4
- No change: 0
- Verified: 34
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS812/attempt-002.json` | run=RS812 attempt=2 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS812/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS812/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS812/attempt-002.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS812/attempt-002.json` | pointer=/validations/0/ExitCode |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=not-ready |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=in-progress |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=in-progress |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=in-progress |
| 34 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 35 | `files.replace-from-staged` | Changed | `docs/engineering/ObserveM14UnixRepresentationCompilerRed.cs` | bytes=14511 |
| 36 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-uniform-unix-exact-contract-refinement-rs813.md` | bytes=4124 |
| 37 | `files.replace-from-staged` | Changed | `README.md` | bytes=20709 |
| 38 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS812/attempt-002.json`
- Summary: run=RS812 attempt=2 lineage=exact
- After SHA-256: `a8e1160126a90f97e7540079821b19da9e0080c03a43e24050a506e5d229aef5`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS812/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS812/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS812/attempt-002.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS812/attempt-002.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=in-progress
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=in-progress
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=in-progress
- After SHA-256: `9936f2d3079baec96c979a3eb98dcb0ea564f013f75a9cd7dba3c38451bd9b81`

## 34. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ObserveM14UnixRepresentationCompilerRed.cs`
- Summary: bytes=14511
- After SHA-256: `42f3d136d5ec837f0ab8e5130433fdd1d3442f0ccf7dad4adcabd7c55e404e8f`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-uniform-unix-exact-contract-refinement-rs813.md`
- Summary: bytes=4124
- After SHA-256: `6e481b4216d984688452a71c98829e823fa333ae37b4085507a8113253d5eb2c`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=20709
- Before SHA-256: `3c3d5114a4230d054b3f448c71e59c1f8772d9c42e0b808035cf987655c5b990`
- After SHA-256: `d1d15ccd0f31841dd5baf822663dd6aecf24d43db8010fb709c6a570bc8b338c`

## 38. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `52b819a4e385695236549e0b5a4755de9b2747361c038140863f2b1d695a81ce`
- After SHA-256: `312ca77b1b609352c064d08b34436b566cfa237a9af538525b8cef49bc1c612e`

