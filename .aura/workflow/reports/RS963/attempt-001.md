# RS963 Attempt 001 Payload Operations

- Operations: 17
- Changed: 4
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS962/attempt-001.json` | run=RS962 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS962/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS962/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17EstimationInvariantVerifyTests.cs` | bytes=4329 |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-estimation-invariant-verify-rs963.md` | bytes=902 |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=56161 |
| 8 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-R state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-G state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C02-T1-V state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS962/attempt-001.json`
- Summary: run=RS962 attempt=1 lineage=exact
- After SHA-256: `b1d256e2ebb7b70058098f0356d6d0a2fa1dacd03d17d313ad22b6df15416ffb`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS962/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS962/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17EstimationInvariantVerifyTests.cs`
- Summary: bytes=4329
- After SHA-256: `8d6a03c8eb499a88e923eb7def136c9916addd8bf1a38ec03eef92a66214cb91`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-estimation-invariant-verify-rs963.md`
- Summary: bytes=902
- After SHA-256: `635c842c78e7512d291f0c3a99cac98378a1afb58d72b1597cb1ff99d613b9cf`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=56161
- Before SHA-256: `04b4a3d9109a35ffb68a93fe0556a254df82da085bb64044181ab41e119e7c75`
- After SHA-256: `0f0944ad69d1f741725835f856cbcd0e5776233099c58a3cbf80b332760a600c`

## 8. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `4bd45e4c8a293c28b93d6b919e584de7a47cdb3c57dab6d5d84ec93e42cd9ad6`
- After SHA-256: `fe3f59915c809e7f37c197e08d370564a75a6658ed5c7a8c6174a4b08253e65f`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-R state=done
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-G state=done
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C02-T1-V state=in-progress
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `d379e2589542665c1899553a025f0bbd644dc966e584997590278bf49bddbec9`

