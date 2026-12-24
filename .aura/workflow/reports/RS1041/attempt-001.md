# RS1041 Attempt 001 Payload Operations

- Operations: 25
- Changed: 4
- No change: 0
- Verified: 21
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1040/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1040/attempt-001.json` | pointer=/priorInvocationFailures/preparationFailureCount |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS1040/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS1040/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-xr009-historical-parity-rs1041.md` | bytes=643 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs` | bytes=21224 |
| 8 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/fixtures/M13Xr009HistoricalParity.cs` | bytes=1401 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01 state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02-T1 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02-T1-V state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C03 state=not-ready |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1040/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1040/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/preparationFailureCount

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1040/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1040/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-xr009-historical-parity-rs1041.md`
- Summary: bytes=643
- After SHA-256: `628dfd0baa1c2f7bcb355318fa1986420771be614376285e7c38ae0bde3e9b4d`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs`
- Summary: bytes=21224
- Before SHA-256: `3c2bf3509452e6f19297cd9a19f5491f780eb8b14d4f068121635f9efab37f43`
- After SHA-256: `bdf09af5a18399f78678e0db8169927bd6aada397dbe820a02a0b421538627d7`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/fixtures/M13Xr009HistoricalParity.cs`
- Summary: bytes=1401
- After SHA-256: `083dbee477c9b5b5998b167c3fab199395879c5ed616723261125762fa65c25b`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `abb03d250d55216ff0edcdad8ee5d8232499b244d85dc8e11becd09e5119b47e`
- After SHA-256: `e6376d8fd9f3a43ed4db06f051953252e7e8f9c29cd69a2b50967c6cc3af3550`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02 state=in-progress
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02-T1 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02-T1-V state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C03 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

