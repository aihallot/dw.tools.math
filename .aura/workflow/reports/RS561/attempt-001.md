# RS561 Attempt 001 Payload Operations

- Operations: 20
- Changed: 13
- No change: 0
- Verified: 7
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS560/attempt-001.json` | run=RS560 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02 state=in-progress |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03 state=done |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1 state=done |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-V state=done |
| 6 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 7 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=14041 |
| 9 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 11 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=488501 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md` | bytes=1453 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 18 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04 not-ready->ready |
| 19 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1 not-ready->ready |
| 20 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R not-ready->ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS560/attempt-001.json`
- Summary: run=RS560 attempt=1 lineage=exact
- After SHA-256: `329a53261e4ef97ade7df0caa2cb6040e4bdc2237a1e5d210bf38657f26ee636`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02 state=in-progress
- After SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03 state=done
- After SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1 state=done
- After SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-V state=done
- After SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`

## 6. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 7. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=14041
- Before SHA-256: `cdc1a25e5486281f402d0bb2d60076bd986cd15357c45f5b47e26eb7b73620e7`
- After SHA-256: `06fb8b4f4d99e7e73ddf2406eb0233b97d3e0dd6daf7411f6e65634c0b5fee8e`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `19744d4eeb7127a293ca65477a44b01620609fb3bee5fda31a13fa531675764c`
- After SHA-256: `39bd8d24809616eb3f29f466c83be33248deb7b6159900fe07520895f5b31c09`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `3e6838c00eac548e5667e78d4d6a2f57445e3d65c641973214db199c95888b4d`
- After SHA-256: `67c5e9b6c5e71b3c567c3ade73e02388dd0dbbd7738cd294cdf4e4dc1c9f1025`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `2195eb48083323fb77e14e5e009bf71f5ed636c2bb733e7c5c80d862cc865a27`
- After SHA-256: `e442928ce83ea0dafac8a548ca4274d01be12eadd0dcd6a700664182efbd8aa1`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `3c757a9f9063f5c30beb26251eedd997361cc6eee8a9c1cdef089ef40907ba36`
- After SHA-256: `cd71aee205654984266a97d177c0d47aa729f8a1c4d676b0cd89394fcca668fc`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `4f5eac6b494baee37459e8c5ce72976ff0b60bb09ad9f295bfa32817315c4f4d`
- After SHA-256: `7cedf1d719337082bce447acf72bfbf1895a05b1874b9b08763445b7d7b06d9c`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `6edbf993e7be44116d088c69669eaf7d14996b03ef53b1302a82782037c973bd`
- After SHA-256: `496b8927ea61609759e4c1876f660866716ceb2f05f591f4b526090e79ffd16b`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=488501
- Before SHA-256: `1b409b11c92944cd224712d826bc8de15a14d4fc9586af27babb3f3a463b1a81`
- After SHA-256: `93b397fa617518ddb9dc42be9b96c213ef9a487581c4f47941879dba845e9c72`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-trimming-red-readiness-rs561.md`
- Summary: bytes=1453
- After SHA-256: `5e7c7a49a14befa11040c0e5a845ac88ea7b6f0b70c9e47650508868ac1f4f88`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `5a1e94b54de9dc36153735a8ef7d3f3a63e4c23ef2a39f9eb09c22b2813f3748`
- After SHA-256: `4e7624f277115b176e0497f43d37279f7737f7377024e0b6d172d7d1a3790393`

## 18. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04 not-ready->ready
- Before SHA-256: `374a26f5be5bea56f3ae981085856728668725932361e3290aa81a5340321981`
- After SHA-256: `77eb78c869a4015cf171b2d0bda32e7bf62aed3339e7f91942bcf1f8c46f6c87`

## 19. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1 not-ready->ready
- Before SHA-256: `77eb78c869a4015cf171b2d0bda32e7bf62aed3339e7f91942bcf1f8c46f6c87`
- After SHA-256: `e77effd5e93789b5b3643db5a787b875336b46f83aba253a1c30300cb2c81cba`

## 20. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R not-ready->ready
- Before SHA-256: `e77effd5e93789b5b3643db5a787b875336b46f83aba253a1c30300cb2c81cba`
- After SHA-256: `67589ed89d9d1b804cb05c2f1970144201b289ec4260d16b89c1fd955f728b3d`

