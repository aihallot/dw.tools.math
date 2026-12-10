# RS791 Attempt 001 Payload Operations

- Operations: 30
- Changed: 3
- No change: 0
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS790/attempt-002.json` | run=RS790 attempt=2 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS790/attempt-002.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS790/attempt-002.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS790/attempt-002.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS790/preparation-proof.json` | pointer=/rehearsedValidationCount |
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
| 28 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md` | bytes=2800 |
| 29 | `files.replace-from-staged` | Changed | `docs/engineering/ObserveM14NodaTimeCandidate.cs` | bytes=8230 |
| 30 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M14NodaTimeRuntime.cs` | bytes=5806 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS790/attempt-002.json`
- Summary: run=RS790 attempt=2 lineage=exact
- After SHA-256: `d839532a9142b5bf4de34b8d478d1c4e6e475fc5ebc3f0ae057cd03fe00fb997`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS790/attempt-002.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS790/attempt-002.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS790/attempt-002.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS790/preparation-proof.json`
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
- Path: `docs/planning/decisions/m14-nodatime-runtime-oracles-rs791.md`
- Summary: bytes=2800
- After SHA-256: `b545bc9c974b5c457c71963be44335add0eb29606eae0d6d9ff8e0c17dd95e82`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ObserveM14NodaTimeCandidate.cs`
- Summary: bytes=8230
- After SHA-256: `9e9209a5bf5a41347e46ca855918ced22cd2ef92cd32c5d9975cf948178f2fcb`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M14NodaTimeRuntime.cs`
- Summary: bytes=5806
- After SHA-256: `be0f83d6fad8f2f793bc3f019544c9b1e57c8acc679b43d524ad26efba734a85`

