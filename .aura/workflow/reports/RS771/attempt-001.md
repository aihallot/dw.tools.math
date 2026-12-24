# RS771 Attempt 001 Payload Operations

- Operations: 42
- Changed: 5
- No change: 0
- Verified: 37
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | run=RS770 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS770/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | pointer=/validations/0/ExitCode |
| 6 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | pointer=/validations/1/Id |
| 7 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS770/attempt-001.json` | pointer=/validations/1/ExitCode |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1 state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-R state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-G state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-V state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-R state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-G state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-V state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1-G state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1-V state=not-ready |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=in-progress |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=in-progress |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1 state=in-progress |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1-R state=in-progress |
| 34 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 35 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json` | bytes=20134 |
| 36 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16ElectrochemistryReferenceRedTests.cs` | bytes=17505 |
| 37 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-electrochemistry-reference-and-policy-red-rs771.md` | bytes=5496 |
| 38 | `files.replace-from-staged` | Changed | `README.md` | bytes=18359 |
| 39 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=in-progress |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1 state=in-progress |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03-T1-R state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: run=RS770 attempt=1 lineage=exact
- After SHA-256: `fe9d3b6af537d30623823aeb43bf596ca0f6b965a07e9d9f17a35107529b7014`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS770/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: pointer=/validations/1/Id

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS770/attempt-001.json`
- Summary: pointer=/validations/1/ExitCode

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-R state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-G state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-V state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1 state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-R state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-G state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-V state=done
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1-G state=not-ready
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1-V state=not-ready
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1-R state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 34. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json`
- Summary: bytes=20134
- After SHA-256: `6f13b30fee9482ee3539ba76bbd6650609948fcecda89fbf42166e2bcb733519`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16ElectrochemistryReferenceRedTests.cs`
- Summary: bytes=17505
- After SHA-256: `0b19fd7c27837f67e95bedc79b754953a1c45de02267460205676d38c0038f42`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-electrochemistry-reference-and-policy-red-rs771.md`
- Summary: bytes=5496
- After SHA-256: `b4327e5d9fb9206f4d0a33c98b8ee5767fcce97ab187bdf4f95d8b6e0b4b0a4f`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18359
- Before SHA-256: `c31f119a72c5bb25001bfa51925d8f453877d304d2f6b69d7318633713797a8a`
- After SHA-256: `f11d24a75601aac7a94c603c801bdb294ceab31aad57df6ecd13649e4877c2bf`

## 39. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a700466660b44991e30ea4e20b325320baa4bbad802cad9565ce5c57572e27e0`
- After SHA-256: `328c9373c1417038505fd48e9a5f8621fbb81e993a80e51d5d8347cdabccbbb7`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1 state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03-T1-R state=in-progress
- After SHA-256: `d73222ca1216f546b1f0787ac8947df241a3a4fd20fa4a9c19f55c74b3b196a6`

