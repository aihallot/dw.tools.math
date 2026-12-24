# RS860 Attempt 001 Payload Operations

- Operations: 42
- Changed: 4
- No change: 0
- Verified: 38
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS859/attempt-002.json` | run=RS859 attempt=2 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS859/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS859/preparation-proof.json` | pointer=/preparationValidationIds |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS859/attempt-002.json` | pointer=/validations/0/Id |
| 5 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS859/attempt-002.json` | pointer=/validations/0/ExitCode |
| 6 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-independent-versioned-zone-compiler-discovery-verification-rs860.md` | bytes=1482 |
| 8 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneMetadataTests.cs` | bytes=3582 |
| 9 | `files.replace-from-staged` | Changed | `README.md` | bytes=38582 |
| 10 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-V state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-G state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02-T1-V state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03 state=done |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1 state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-R state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-G state=done |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C03-T1-V state=done |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-R state=done |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1-G state=done |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 28 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 29 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 30 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 31 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 32 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 33 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 34 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 36 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 37 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 38 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 39 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 40 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04 state=in-progress |
| 42 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C04-T1 state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS859/attempt-002.json`
- Summary: run=RS859 attempt=2 lineage=exact
- After SHA-256: `a43e8700052952f536a988b87b618a51caafbe4de09a36a203055b4b6aa5ecea`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS859/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS859/preparation-proof.json`
- Summary: pointer=/preparationValidationIds

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS859/attempt-002.json`
- Summary: pointer=/validations/0/Id

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS859/attempt-002.json`
- Summary: pointer=/validations/0/ExitCode

## 6. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-independent-versioned-zone-compiler-discovery-verification-rs860.md`
- Summary: bytes=1482
- After SHA-256: `6fe4cd987b3617107a4105945f8385a048865ee2901cd9121c0f24b0f43fc395`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.temporal.zones.tests/M14IndependentVersionedZoneMetadataTests.cs`
- Summary: bytes=3582
- After SHA-256: `4687836031c5be27b226f21eafad070b4ccd522e7332babdaf5c840791210b8d`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=38582
- Before SHA-256: `5f70bde9b7133dc1499c723aebea7c369a90ede1558f6a5ef73e6246635f5ae1`
- After SHA-256: `5a0637750c9fb94b233fcd40f0ee297dfc6788b145a717b945b915c4d09b5614`

## 10. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `dc9dba82bc184ca8fb60cba1109be7569fc6ce7e0820a194b0765ef060155b6b`
- After SHA-256: `59fd36273fcfffdf47fbcc635128b08d181c00fc1a0988693c5c295aa799c29d`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-V state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C03-T1-V state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-R state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1-G state=done
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 28. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 29. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 30. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 31. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 32. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 33. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 34. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 36. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 37. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 38. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 39. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 40. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

## 42. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C04-T1 state=in-progress
- After SHA-256: `08bb98f4aa91c71b9d2221629eaf3f239d289d5510b76ea3f521b959f5380158`

