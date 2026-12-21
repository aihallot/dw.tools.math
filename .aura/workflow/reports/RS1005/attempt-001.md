# RS1005 Attempt 001 Payload Operations

- Operations: 25
- Changed: 5
- No change: 0
- Verified: 20
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1004/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1004/attempt-001.json` | pointer=/priorInvocationFailures/preparationFailureCount |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS1004/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS1004/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/FiniteRadix2Fft64.cs` | bytes=6131 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M17FftGreenTests.cs` | bytes=5453 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-fft-green-rs1005.md` | bytes=1549 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01 state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1 state=in-progress |
| 14 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-G ready->in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-R state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-G state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-V state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02 state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C03 state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1004/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1004/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/preparationFailureCount

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1004/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1004/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/FiniteRadix2Fft64.cs`
- Summary: bytes=6131
- After SHA-256: `d844c523aa2c1c960a340aac6b3f5da723106b57db409039a2db27069ec4dd4f`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M17FftGreenTests.cs`
- Summary: bytes=5453
- After SHA-256: `639a02bfb7d20eaf589132a06fbc49d68b5a4f6a358d18878437cf685c759b21`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-fft-green-rs1005.md`
- Summary: bytes=1549
- After SHA-256: `3d38e11597e21664f38546bdc3a8586dfe4b8066c4578401d34f25d093b4d386`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `55fbd8d7d89db39a61b7636e104988c485168dc2b2d9603487274319ad1eb559`
- After SHA-256: `77998a470b0af40d0561a7a3143324a2e940005ccc7537f17c130d10c78a578c`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01 state=done
- After SHA-256: `c68d78e11c24b0710fff2d83cf6c4d47f7a36a189fc2d60e2ee2397b878f78c5`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02 state=in-progress
- After SHA-256: `c68d78e11c24b0710fff2d83cf6c4d47f7a36a189fc2d60e2ee2397b878f78c5`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01 state=in-progress
- After SHA-256: `c68d78e11c24b0710fff2d83cf6c4d47f7a36a189fc2d60e2ee2397b878f78c5`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1 state=in-progress
- After SHA-256: `c68d78e11c24b0710fff2d83cf6c4d47f7a36a189fc2d60e2ee2397b878f78c5`

## 14. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-G ready->in-progress
- Before SHA-256: `c68d78e11c24b0710fff2d83cf6c4d47f7a36a189fc2d60e2ee2397b878f78c5`
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-R state=done
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-G state=in-progress
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-V state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C03 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `897fec3c8332757a0bfb8dca17461b35d2f7eadeec70e0f5882a1950217e4de3`

