# RS1006 Attempt 001 Payload Operations

- Operations: 24
- Changed: 4
- No change: 0
- Verified: 20
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1005/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1005/attempt-001.json` | pointer=/priorInvocationFailures/preparationFailureCount |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS1005/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS1005/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/FiniteFir64.cs` | bytes=3623 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M17FirGreenTests.cs` | bytes=3141 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-fir-green-rs1006.md` | bytes=898 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-R state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-G state=in-progress |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-V state=not-ready |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02 state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C03 state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1005/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1005/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/preparationFailureCount

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1005/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1005/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/FiniteFir64.cs`
- Summary: bytes=3623
- After SHA-256: `9cb17b20126a5ff8b4bd799e15a7c74ebcb4ef4c496182fbea546cd9cc835038`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M17FirGreenTests.cs`
- Summary: bytes=3141
- After SHA-256: `de06d5fe9b6e936ce8f3bfc31f5bda4a235162b889f523227e84fc9eaea0ac29`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-fir-green-rs1006.md`
- Summary: bytes=898
- After SHA-256: `e829043bb02c26bc793a11f64b9cca9bf2555fc710056861e56516f2f270a311`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `ab9ae9bdeb4314b2ccefc1bc59a0b47c602e0be8e5e257256348189ca2268834`
- After SHA-256: `715a09020ba076abb3d7e188074f65e5cafd7d75f7931c6ec3f717aaf0b39fd9`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01 state=done
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02 state=in-progress
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01 state=in-progress
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1 state=in-progress
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-R state=done
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-G state=in-progress
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-V state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C03 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

