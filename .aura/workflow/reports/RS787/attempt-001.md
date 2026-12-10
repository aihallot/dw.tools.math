# RS787 Attempt 001 Payload Operations

- Operations: 29
- Changed: 3
- No change: 0
- Verified: 26
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS786/attempt-002.json` | run=RS786 attempt=2 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS786/attempt-002.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS786/attempt-002.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS786/attempt-002.json` | pointer=/validations/0/ExitCode |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=in-progress |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01 state=in-progress |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01 state=in-progress |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-A state=done |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-B state=in-progress |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C01-T1-C state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W01-C02 state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17 state=not-ready |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 27 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-bcl-temporal-observation-rs787.md` | bytes=2383 |
| 28 | `files.replace-from-staged` | Changed | `docs/engineering/ObserveM14BclTemporal.cs` | bytes=6255 |
| 29 | `files.replace-from-staged` | Changed | `docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json` | bytes=4202 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS786/attempt-002.json`
- Summary: run=RS786 attempt=2 lineage=exact
- After SHA-256: `1dff9b2fd3485bc4939f6555502344ec4964d0a0b659cff5a55069ceba1c9d96`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS786/attempt-002.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS786/attempt-002.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS786/attempt-002.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=blocked
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1 state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-A state=done
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-B state=in-progress
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C01-T1-C state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W01-C02 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `497931b380ceb7c05252f5fa6cc558e9ee202226b0686e9d8b322ae555feeb92`

## 27. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m14-bcl-temporal-observation-rs787.md`
- Summary: bytes=2383
- After SHA-256: `aa03a48f8cb470d8e5fb28249abecef97d19a9f02af4163ce210793957780f9d`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ObserveM14BclTemporal.cs`
- Summary: bytes=6255
- After SHA-256: `185d8678360264e93e3c1a6687cc24a790b5bd413c28911650fab7ace413ce67`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/evidence/m14-bcl-temporal-oracles-rs787.json`
- Summary: bytes=4202
- After SHA-256: `c25b1797f20eb5fd5dcd61a7588e60ee9ec8d0cf8a7841affb6beb57b2f6ccea`

