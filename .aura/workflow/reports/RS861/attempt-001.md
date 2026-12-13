# RS861 Attempt 001 Payload Operations

- Operations: 43
- Changed: 3
- No change: 0
- Verified: 40
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS860/attempt-001.json` | run=RS860 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS860/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS860/preparation-proof.json` | pointer=/preparationValidationIds |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS860/attempt-001.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS860/attempt-001.json` | pointer=/validations/0/ExitCode |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS860/attempt-001.json` | pointer=/validations/1/Id |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS860/attempt-001.json` | pointer=/validations/1/ExitCode |
| 8 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-independent-versioned-zone-environment-package-verification-rs861.md` | bytes=1949 |
| 10 | `files.replace-from-staged` | Changed | `README.md` | bytes=38969 |
| 11 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-V state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-R state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-G state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=in-progress |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS860/attempt-001.json`
- Summary: run=RS860 attempt=1 lineage=exact
- After SHA-256: `c151f32dae6a31cd4d5b57697bdfab14c1b2ecc74582e1fc4e8070b5af8b6899`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS860/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS860/preparation-proof.json`
- Summary: pointer=/preparationValidationIds

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS860/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS860/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS860/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS860/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 8. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-independent-versioned-zone-environment-package-verification-rs861.md`
- Summary: bytes=1949
- After SHA-256: `0864fd6e5618de452ac63fc4a945b142ee73a947b502bd85d2ef5bf7dba4ce98`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=38969
- Before SHA-256: `5a0637750c9fb94b233fcd40f0ee297dfc6788b145a717b945b915c4d09b5614`
- After SHA-256: `64b24f38c06bfab27a4772e0fc12870e800b51b0cf76ca6414ebec2d4ff2b4da`

## 11. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4a7010d73916cd8305eba03878eb4c87eb7bb3db16030c71c6989189daf9c1c7`
- After SHA-256: `4dc6e9891c1b2fe1061546043e862523f161ed96088a19729e72cbbd0b8a448d`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-V state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

