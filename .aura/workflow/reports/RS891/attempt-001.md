# RS891 Attempt 001 Payload Operations

- Operations: 47
- Changed: 11
- No change: 0
- Verified: 36
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS890/attempt-001.json` | run=RS890 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS890/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS890/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilYearPolicyKind.cs` | bytes=183 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilYearPolicyIdentity.cs` | bytes=1000 |
| 7 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilYearBoundary.cs` | bytes=1012 |
| 8 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.temporal/CivilYearPolicy.cs` | bytes=2373 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14CivilYearPolicyTests.cs` | bytes=6808 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14AcademicFiscalRedTests.cs` | bytes=5015 |
| 11 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs` | bytes=24042 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-civil-year-policy-green-rs891.md` | bytes=1361 |
| 13 | `files.replace-from-staged` | Changed | `README.md` | bytes=41361 |
| 14 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 15 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-G ready->in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-G state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02 state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1 state=in-progress |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01 state=done |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1 state=done |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-R state=done |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-G state=done |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C01-T1-V state=done |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C02-T1-V state=not-ready |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=not-ready |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 43 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 44 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 45 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 46 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 47 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS890/attempt-001.json`
- Summary: run=RS890 attempt=1 lineage=exact
- After SHA-256: `699e9d20142e5f14559169ab30b4d4677dbcd2f2a3ffde53bdb5f6001894479a`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS890/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS890/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilYearPolicyKind.cs`
- Summary: bytes=183
- After SHA-256: `ce93c80026b7db94ffc7f8a9dab8209eb3f9a7b26d9f5b02578c1542f99f2699`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilYearPolicyIdentity.cs`
- Summary: bytes=1000
- After SHA-256: `2b08e6b1f56f0af465c74a0480a0787d373d788fefa0f5d6b35c90149c28590c`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilYearBoundary.cs`
- Summary: bytes=1012
- After SHA-256: `3933a4e8ba7d99fa315f11a267f32652be173bb57b15951d09adacc9bde6dd0a`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.temporal/CivilYearPolicy.cs`
- Summary: bytes=2373
- After SHA-256: `9db1a46298ba67c54086e24abfe001648bb8fc20455f1dd997b158be1023bd0b`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14CivilYearPolicyTests.cs`
- Summary: bytes=6808
- After SHA-256: `db4e027bf1921ef14d9b25a550bd2da12070f2d50f0373ade500dabd7db6ef6c`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14AcademicFiscalRedTests.cs`
- Summary: bytes=5015
- Before SHA-256: `355c0f81bc5cff52415436c68aca0615b0aaf5453141ab72b7d333a6c55c4da8`
- After SHA-256: `5a96c5726e42c008a7dd71a9d323029a7ab3af6fa81cfd0f2ac111c0f7b75bd5`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.tests/M14IndependentTemporalApiTests.cs`
- Summary: bytes=24042
- Before SHA-256: `2edcbe8c6910460ce04dcd358d456029666de95ccbae24f955f4b2c23bb049e6`
- After SHA-256: `58e854ac73365b2a3c2f299950f948337850f3f78b72388393a4a148d58b31de`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-civil-year-policy-green-rs891.md`
- Summary: bytes=1361
- After SHA-256: `33294ad5e56765482e5caa6a5fb354d18281813fc56fc1607070c97602b4bdcb`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=41361
- Before SHA-256: `c478710e6c039c5e965de0c60683ef1662738df41940dc2487dba47456b64dd5`
- After SHA-256: `d123b32d9f5e3ba55f731331a3e125143b059824c57ae02fdee856a4ab75afe7`

## 14. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a781959a3f8e5d2ba18f373d611b99f4fed17d1ec66fef1fc4ead3e44ee8f5c8`
- After SHA-256: `077ee1f5ac5e5f020621d2fabb7bb0b407843b7fa4264c7d23095f3a19d5f856`

## 15. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-G ready->in-progress
- Before SHA-256: `dfdb1f6e9a1dcc756d37ac4b856f32b36ace6b8c5421d448e195a47df63a8124`
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-R state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-G state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1 state=in-progress
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1 state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-R state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-G state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C01-T1-V state=done
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C02-T1-V state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 43. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 44. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 45. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 46. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

## 47. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `9923e9667f6db131423c900b22308fc403512f49b6593a26c455e18c68e874f2`

