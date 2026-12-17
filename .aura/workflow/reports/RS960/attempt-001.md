# RS960 Attempt 001 Payload Operations

- Operations: 24
- Changed: 8
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS959/attempt-001.json` | run=RS959 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS959/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS959/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/ComparisonStatistics64.cs` | bytes=2162 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/PearsonStatistics64.cs` | bytes=4677 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonGreenTests.cs` | bytes=4350 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-comparison-pearson-green-rs960.md` | bytes=697 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=4452 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs` | bytes=15151 |
| 11 | `files.replace-from-staged` | Changed | `README.md` | bytes=55577 |
| 12 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS959/attempt-001.json`
- Summary: run=RS959 attempt=1 lineage=exact
- After SHA-256: `313717311f2f65a943fdbbb6ae8ad1fc0df600568acee1431224c2acc02439f4`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS959/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS959/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/ComparisonStatistics64.cs`
- Summary: bytes=2162
- After SHA-256: `dd24735c8d37d71510f63fb3adc2a37c4f620915182954350bf8341480eb2330`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/PearsonStatistics64.cs`
- Summary: bytes=4677
- After SHA-256: `4be89c1f274006114328006331fc449a2ce1cd430951aa4f0c0dca2f338602b1`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17ComparisonPearsonGreenTests.cs`
- Summary: bytes=4350
- After SHA-256: `fd3e5fa7bdab2d5da43af3da9ca8eeba057325cf93c3c40f8b19c0a55cd807a3`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-comparison-pearson-green-rs960.md`
- Summary: bytes=697
- After SHA-256: `f1f48dbd226ffddd8cc0fe69c2d002eb5c777799563624c5c7c604e1921cb5b0`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=4452
- Before SHA-256: `d3795a5da6f983e442be88f18856791bf2d2a9aedf8fd37d0f31b14ed8763204`
- After SHA-256: `bcb3cb934594ace2378c7c8ac0a55a9a32d2fce99998779721a11af5d70bfb5b`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs`
- Summary: bytes=15151
- Before SHA-256: `0aff955422f9486cabf1b52ab2bf471c890542a405c97151c2ae571340811a0e`
- After SHA-256: `c3329a637df054a4af13855491f4c215eea91f14783dbcc1b993cc4fb4ffa0f5`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=55577
- Before SHA-256: `a8c667386fccb48538b191c62e632a2e3682d09fe0bdbe5ca48d820285aa357c`
- After SHA-256: `01d5b1760af89303ff0882202182e8b031268044e1b44fe30b16135850256ce9`

## 12. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4ce0b042a674c21b48c8c92e38ba62f2e9db987ed6d6060fa9063a8e1699d810`
- After SHA-256: `f07c75f4b2984196d5c1607473e3997dac503914ab057de524a32d41abec95fc`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01 state=done
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=done
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=not-ready
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

