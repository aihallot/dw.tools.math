# RS958 Attempt 001 Payload Operations

- Operations: 23
- Changed: 7
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS957/attempt-001.json` | run=RS957 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS957/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS957/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-likelihood-green-rs958.md` | bytes=564 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/LikelihoodStatistics64.cs` | bytes=2285 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17LikelihoodGreenTests.cs` | bytes=2786 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=3992 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs` | bytes=14979 |
| 10 | `files.replace-from-staged` | Changed | `README.md` | bytes=55185 |
| 11 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS957/attempt-001.json`
- Summary: run=RS957 attempt=1 lineage=exact
- After SHA-256: `bee89009b85bed9ef32f8c22e24dea7d585ee7b25f27090ed37f35b6d61e3a1c`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS957/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS957/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-likelihood-green-rs958.md`
- Summary: bytes=564
- After SHA-256: `0c7b0a1125fc3bd9016aecf9a37c31df1773e784d1c7ca9ade4fd291a0f3d6db`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/LikelihoodStatistics64.cs`
- Summary: bytes=2285
- After SHA-256: `46cf1bc4b1510e48301054cf1e2048d37a52ef869f6e7e29b8424e6aa4c8ea2a`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17LikelihoodGreenTests.cs`
- Summary: bytes=2786
- After SHA-256: `dbb3cb62dcbd31a3b90a0b22e1d64a616429444ad144d06fb83051f91e22a85c`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=3992
- Before SHA-256: `c022819c1b6769c160ebdead2ad9b13c63811335bd788d8735a73f53e819e94a`
- After SHA-256: `ac31f388dd502331afd3c5792f23d08c221b1da967315541ec9a561614a0bf51`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs`
- Summary: bytes=14979
- Before SHA-256: `1a9156211a17801567c4be64cc0d14ab65fff5173464c05df85bc89584a14687`
- After SHA-256: `72c46649a937bb00923997a158ed6b7b94cd76e3b69bf8bf8df6df84420ddcf7`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=55185
- Before SHA-256: `ac86d0dfdf42ae89478791caba4d6f1e1ed58ad6cb2f43567d720b30d73b564e`
- After SHA-256: `6c1212f9b4f32b95e79f174287d126872d7dc174270b60a1f6f6095e1ce6a599`

## 11. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `b5665f63bd0fbbec29fb3efaf9540b42ddd6ebd1dd23307fab5da6ed9fcbf511`
- After SHA-256: `1bd4af83fcc10fe0acc9e3898234d352b1a8e4b3718d46dcff3bd7c7740f297e`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01 state=done
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1 state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=done
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=in-progress
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=not-ready
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `72f5b223024976ddfae91468f030b1c1c4a52c3d54bcfda929ed6ddf7292375c`

