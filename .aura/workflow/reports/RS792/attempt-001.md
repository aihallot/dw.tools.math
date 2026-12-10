# RS792 Attempt 001 Payload Operations

- Operations: 30
- Changed: 3
- No change: 0
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS791/attempt-001.json` | run=RS791 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS791/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS791/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS791/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS791/preparation-proof.json` | pointer=/rehearsedValidationCount |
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
| 28 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md` | bytes=3238 |
| 29 | `files.replace-from-staged` | Changed | `docs/engineering/ObserveM14NodaTimeZones.cs` | bytes=8225 |
| 30 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M14NodaTimeZones.cs` | bytes=6832 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS791/attempt-001.json`
- Summary: run=RS791 attempt=1 lineage=exact
- After SHA-256: `9cd86c1d931efc5c9a0ecbe100f252d1efc83fd49e49d20c62d2ff99a6426cb7`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS791/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS791/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS791/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS791/preparation-proof.json`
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
- Path: `docs/planning/decisions/m14-nodatime-zone-oracles-rs792.md`
- Summary: bytes=3238
- After SHA-256: `3f6f07e4108c35e79a535202741fd7041b6eeb4e28f3f2dcc9a2a45f37a78ed7`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ObserveM14NodaTimeZones.cs`
- Summary: bytes=8225
- After SHA-256: `52bbb72a0e9e41d1823ef772fdd87201e5b064f1c11060cac24fc6672f731a07`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M14NodaTimeZones.cs`
- Summary: bytes=6832
- After SHA-256: `105dbccaf0a4f2621a9f1593167cc6ad0b0372ca5f610b8793bf7efbf0acbfff`

