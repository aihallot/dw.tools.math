# RS1040 Attempt 001 Payload Operations

- Operations: 27
- Changed: 6
- No change: 0
- Verified: 21
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1039/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1039/attempt-001.json` | pointer=/priorInvocationFailures/preparationFailureCount |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS1039/preparation-proof.json` | pointer=/payloadCompiled |
| 4 | `require.json-value-equals` | Verified | `.workflow/runs/RS1039/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-xr009-side-effect-rs1040.md` | bytes=2377 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs` | bytes=18149 |
| 8 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/fixtures/M13Xr009SemanticConsumer.cs` | bytes=48382 |
| 9 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/fixtures/M13Xr009SideEffectAttribute.cs` | bytes=643 |
| 10 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/fixtures/M13Xr009SideEffectTarget.cs` | bytes=1007 |
| 11 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02 state=in-progress |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02-T1 state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02-T1-V state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C03 state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C03 state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W02-C05 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1039/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1039/attempt-001.json`
- Summary: pointer=/priorInvocationFailures/preparationFailureCount

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1039/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS1039/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-xr009-side-effect-rs1040.md`
- Summary: bytes=2377
- After SHA-256: `3ca733159a1deeb9c3d5dfd12170371ba40329ac4edd62cc30dcb9317e02b12f`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ProbeM13Xr009RetainedCandidate.cs`
- Summary: bytes=18149
- Before SHA-256: `d06e31c27b0e48a8ad3a31f20cef7c9e957f01b7d8dc6e3a305f1592a5ef8e7b`
- After SHA-256: `3c2bf3509452e6f19297cd9a19f5491f780eb8b14d4f068121635f9efab37f43`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/fixtures/M13Xr009SemanticConsumer.cs`
- Summary: bytes=48382
- Before SHA-256: `5776bbe9062067dd0751f609106d23441d8b4a52d96ade348f534949c2bbe254`
- After SHA-256: `40a6824ac0c0a872a1b83035cbd2230cff063ccb3743a09ea4f9748fc6ffa8e6`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/fixtures/M13Xr009SideEffectAttribute.cs`
- Summary: bytes=643
- After SHA-256: `fe9665cb8ca9fdededb56cc62ea1ed8b6032957969fbeb66688256ab86897b11`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/fixtures/M13Xr009SideEffectTarget.cs`
- Summary: bytes=1007
- After SHA-256: `d7c0326f20816b88c8e3beb3528cf3c18bb9fc5d1dee75caef2f286c8a08171a`

## 11. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `ac9727ab538951eefbe8367fa663414804a05c287774e793bf9a4e13bb83f5bf`
- After SHA-256: `cb0435de9bd2f83c264680aeba0c271add4d20b36d18248830a92f6d6a8e0241`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02 state=in-progress
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02-T1 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02-T1-V state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C03 state=done
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C03 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W02-C05 state=not-ready
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `497b22e4e5b76c41871f0bd340a2dc61e8e77d36c08f8acbd6b2a815e4eb28fd`

