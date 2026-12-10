# RS790 Attempt 002 Payload Operations

- Operations: 29
- Changed: 2
- No change: 0
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS789/attempt-001.json` | run=RS789 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS789/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS789/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS789/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS789/preparation-proof.json` | pointer=/rehearsedValidationCount |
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
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1 state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-A state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-B state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-C state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 28 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md` | bytes=2682 |
| 29 | `files.replace-from-staged` | Changed | `docs/engineering/RestoreM14NodaTimeCandidate.cs` | bytes=9810 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS789/attempt-001.json`
- Summary: run=RS789 attempt=1 lineage=exact
- After SHA-256: `325be9f4f7d5dffa11a55df7ceb451918e7b0e81438b94e330d1422fc29e0113`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS789/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS789/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS789/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS789/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-A state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-B state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-C state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-nodatime-isolated-restore-rs790.md`
- Summary: bytes=2682
- Before SHA-256: `5c3f6fe8ef31d82d29f7b317a85cb70b12147023886432ac3fa1023a3dfd527a`
- After SHA-256: `0467c5754d9c464e773d0feb5be8689e70f5163d4fd57284d2484499a85575fe`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/RestoreM14NodaTimeCandidate.cs`
- Summary: bytes=9810
- Before SHA-256: `543566741ca17853853622e404c9017672b2f5b20c8202605d46c4625a1920ec`
- After SHA-256: `9ee8c67be6858baa4a2fd9177ea36a15ff06a7253e7c8321f508c1e1b2ec2c89`

