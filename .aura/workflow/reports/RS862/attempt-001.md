# RS862 Attempt 001 Payload Operations

- Operations: 44
- Changed: 4
- No change: 0
- Verified: 40
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS861/attempt-001.json` | run=RS861 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS861/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS861/preparation-proof.json` | pointer=/preparationValidationIds |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS861/attempt-001.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS861/attempt-001.json` | pointer=/validations/0/ExitCode |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS861/attempt-001.json` | pointer=/validations/1/Id |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS861/attempt-001.json` | pointer=/validations/1/ExitCode |
| 8 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-versioned-zone-retained-regression-and-verify-reconciliation-rs862.md` | bytes=1637 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneDispositionTests.cs` | bytes=20471 |
| 11 | `files.replace-from-staged` | Changed | `README.md` | bytes=39439 |
| 12 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-V state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-R state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-G state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=in-progress |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS861/attempt-001.json`
- Summary: run=RS861 attempt=1 lineage=exact
- After SHA-256: `d53e1263879cf9c9dccd9c7a5e1d006d4446594344f0d94718f2a012df30d0f8`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS861/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS861/preparation-proof.json`
- Summary: pointer=/preparationValidationIds

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS861/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS861/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS861/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS861/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 8. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-versioned-zone-retained-regression-and-verify-reconciliation-rs862.md`
- Summary: bytes=1637
- After SHA-256: `a73c1cd5c64e31f4143527d1baee67ac4f4556f32544c32fec36a976f4885069`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneDispositionTests.cs`
- Summary: bytes=20471
- Before SHA-256: `af2062bebecf6b82b6fd9a61a9d637992a7b60db9b72ff2e84f2aa82c4c64b68`
- After SHA-256: `c6187f40a538ddb37cd53e435c8e07a6378efbc4ee0156cae43722fe4efa5c0f`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=39439
- Before SHA-256: `64b24f38c06bfab27a4772e0fc12870e800b51b0cf76ca6414ebec2d4ff2b4da`
- After SHA-256: `2bd11b1a9e04ee21c5e60b44b4c1689f9dc855311ffb12448addfe2f16df1c0d`

## 12. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `c730fc72fd009ab1b2d558964870bebbd602ddc8e92b58bf144f4293a1be74d1`
- After SHA-256: `fcd29a3547ead161ea9636c32ae7d4521a3b5625fbaf1ec5ca786a626605d9e1`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-V state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

