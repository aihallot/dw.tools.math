# RS975 Attempt 001 Payload Operations

- Operations: 24
- Changed: 8
- No change: 0
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS974/attempt-002.json` | run=RS974 attempt=2 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS974/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS974/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-logistic-regression-green-rs975.md` | bytes=2487 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/RegressionStatistics64.cs` | bytes=15934 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17LogisticRegressionGreenTests.cs` | bytes=7159 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs` | bytes=15235 |
| 9 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs` | bytes=10562 |
| 10 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs` | bytes=4680 |
| 11 | `files.replace-from-staged` | Changed | `README.md` | bytes=58922 |
| 12 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1 state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-G state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03-T1-V state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS974/attempt-002.json`
- Summary: run=RS974 attempt=2 lineage=exact
- After SHA-256: `5dd9716d1152852746233eae639851bd5b8993a840bf91e542dd085a76cd3fce`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS974/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS974/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-logistic-regression-green-rs975.md`
- Summary: bytes=2487
- After SHA-256: `9e745afedef869318693bcb4737cd78297333ed6adc1b7c3cdd02c2e54345c5a`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/RegressionStatistics64.cs`
- Summary: bytes=15934
- Before SHA-256: `aaa2cf63f14d9415c0fbcbe1e458b5b927627e266544f4416c6f0483ae745233`
- After SHA-256: `57dd5f35247431362b57d6a97d562b1b77d089a44aac0ee3f9d04d52f04f88e2`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17LogisticRegressionGreenTests.cs`
- Summary: bytes=7159
- After SHA-256: `107f1bddcca8d6d951f4358ca847bc2fd1e91b6c2b6c7f8445f91bd2d46d291b`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17DistributionApiDispositionTests.cs`
- Summary: bytes=15235
- Before SHA-256: `eb96739de1572de6eba07ef89cdd9cd9379cf1e3ed329fb852c38282b681b9de`
- After SHA-256: `020448868a3c2ab46002ae347700368c0ca476e97be7a0d027e748ad882afb4b`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationApiDispositionTests.cs`
- Summary: bytes=10562
- Before SHA-256: `50753af21a796372749723f504c8f6e3f21d14f93965464c4b88d5fc8715728f`
- After SHA-256: `b14b966573ba02ac5ccdbbb59c43257526866f5f3ffbc18e9ec86ee54029fe55`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationObservationTests.cs`
- Summary: bytes=4680
- Before SHA-256: `40cdff0e57df834bc61952a7e933225a399d9c56478e424de1cf3ae9fb3286de`
- After SHA-256: `1392f200c491c84a0fc9099f14f87ea5606d307e2e85fef81acfde6840824883`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=58922
- Before SHA-256: `8cdeac9e0a16a1b9e167614a9b13da9d693d6f6afd2c90d211fb382b407313b9`
- After SHA-256: `c684aebd81a087f12daa66861455cfbb810b2a6c2c21e079c1a4bb4b18b007e2`

## 12. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `b667f24e1df8c275979c1f4e7da7ae544773d81bdb79d556cd9fcf668c37a8a8`
- After SHA-256: `56429d6f34648d4a93bfa23ed6c7bc4ac5f9d65a6889854ace8a7bfe99808c7a`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02 state=done
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=in-progress
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1 state=in-progress
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-R state=done
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-G state=in-progress
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03-T1-V state=not-ready
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `f28c484213b0c12fb2926a367be397128665ccf28be092869eed99460aea9703`

