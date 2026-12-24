# RS1007 Attempt 001 Payload Operations

- Operations: 24
- Changed: 4
- No change: 0
- Verified: 20
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1006/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1006/attempt-001.json` | pointer=/priorInvocationFailures/preparationFailureCount |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS1006/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS1006/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/FiniteRawSpectrum64.cs` | bytes=4082 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M17SpectrumGreenTests.cs` | bytes=3203 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-spectrum-green-rs1007.md` | bytes=925 |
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
- Path: `.aura/workflow/reports/RS1006/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1006/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/preparationFailureCount

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1006/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1006/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/FiniteRawSpectrum64.cs`
- Summary: bytes=4082
- After SHA-256: `481440870661e9262d10e07170e909290b419ae70f90d2ab56ba4f044d13aec7`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M17SpectrumGreenTests.cs`
- Summary: bytes=3203
- After SHA-256: `4fd969c0ac957725f9afe809c154242989be89b03f87aa1c216f17be01460211`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-spectrum-green-rs1007.md`
- Summary: bytes=925
- After SHA-256: `26281e93b3c50bae1ac2c44ac6840024094a08c4a454e14c54731ae3d2a5a3c2`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `beb6c1b01e45d2b1d1a37de55ef58ae291e22d1594a2180c18b1a4da4a9b3d2b`
- After SHA-256: `49199df984b5a7aa99f8b88c99305cef75d072b6bc85af984614ded20b972996`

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

