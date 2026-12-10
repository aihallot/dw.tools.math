# RS797 Attempt 001 Payload Operations

- Operations: 37
- Changed: 5
- No change: 0
- Verified: 32
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS796/attempt-001.json` | run=RS796 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS796/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS796/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS796/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS796/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-A state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-B state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1 state=done |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-C state=done |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=in-progress |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=in-progress |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=in-progress |
| 32 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 33 | `files.replace-from-staged` | Changed | `README.md` | bytes=18320 |
| 34 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-temporal-core-contract-refinement-rs797.md` | bytes=9164 |
| 35 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M14TemporalRationalSubstrateRedTests.cs` | bytes=2036 |
| 36 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-temporal-core-limits-rs797.json` | bytes=5789 |
| 37 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS796/attempt-001.json`
- Summary: run=RS796 attempt=1 lineage=exact
- After SHA-256: `e2884ea5587786e1cab25efe984cf3b2b4e4046fa8ec00e8426454a44c585b5f`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS796/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS796/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS796/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS796/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-A state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-B state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=not-ready
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1 state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-C state=done
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=in-progress
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=in-progress
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=in-progress
- After SHA-256: `2f6c67972b7ffe79d10a211101a286a1388deb5e819fda4a9e987a4bd04e84bc`

## 32. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 33. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18320
- Before SHA-256: `30b843b91e2464e390e3c2dbdfb03357c5f66041eb39e2957bc89997fc1f957a`
- After SHA-256: `e71d6d759685a16bd2bd499664fdeb9f7f5da5fbd73fd5569e94b11e9cafe28d`

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-temporal-core-contract-refinement-rs797.md`
- Summary: bytes=9164
- After SHA-256: `c1747666de91e9e5edd6b9b05b3a0dbf575da280b2acae83074aade9d59f10e7`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M14TemporalRationalSubstrateRedTests.cs`
- Summary: bytes=2036
- After SHA-256: `46666c74b1237df8fd69ea06d0ea21b886e38a59c9e52cdb1dedd1c0083a2ea8`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-temporal-core-limits-rs797.json`
- Summary: bytes=5789
- After SHA-256: `88b6b44a7a429ec69072af9a191b982790cab49f77bf17387f0441d695573195`

## 37. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `357eba54516f95998c49c772bb43d879707386ef58b1639315253398c0d349c8`
- After SHA-256: `f1e250af03743de64c1fa0893e5c3bf3f4ff7ef231734424ccfe84f3d57d1b2c`

