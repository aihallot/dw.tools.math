# RS671 Attempt 001 Payload Operations

- Operations: 27
- Changed: 4
- No change: 0
- Verified: 23
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS670/attempt-001.json` | run=RS670 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS670/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS670/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS670/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=in-progress |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1 state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C02-T1-V state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03-T1 state=in-progress |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03-T1-R state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03-T1-G state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C03-T1-V state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05-T2-V state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 23 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 24 | `files.replace-from-staged` | Changed | `README.md` | bytes=18711 |
| 25 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m15-nominal-compiler-contracts-green-rs671.md` | bytes=3340 |
| 26 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM15NominalCompilerContracts.cs` | bytes=15793 |
| 27 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS670/attempt-001.json`
- Summary: run=RS670 attempt=1 lineage=exact
- After SHA-256: `169a99c5ef060ca8d918fbb985b03db24030fd7f9f84111d5f6271e62f03c2e7`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS670/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS670/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS670/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=in-progress
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=in-progress
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01 state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02 state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1 state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C02-T1-V state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03 state=in-progress
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03-T1 state=in-progress
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03-T1-R state=done
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03-T1-G state=in-progress
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C03-T1-V state=not-ready
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2 state=blocked
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05-T2-V state=blocked
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `3abd96d319d72f48f9864fb6002a332f4f0e571d50c9016a4370c89a1880d5d0`

## 23. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 24. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18711
- Before SHA-256: `7d8609cea3ae52ab5015087774863e3f51a13798ab77c9c7dabb742e50d5074e`
- After SHA-256: `77ef5eff6b6831b5677de527dd7d85309ab74300f0947e2ae93037d126acba4f`

## 25. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m15-nominal-compiler-contracts-green-rs671.md`
- Summary: bytes=3340
- After SHA-256: `37813f4e8b6e1a57717e1972a71641fe0c587a7433911bd82257523b20c0c800`

## 26. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM15NominalCompilerContracts.cs`
- Summary: bytes=15793
- After SHA-256: `ccbb187c50bd04e39b013877a10450a53c3c731b0016a41c3db77dd39a7b4400`

## 27. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `d3e62d67c961b638bba124a70c38d321249b735fe67cf511d0b51a6af328c35c`
- After SHA-256: `8e88c334afbe71e5c1214f58936318b36b0dbd4b0f63eef2d9784a7cec43cbe9`

