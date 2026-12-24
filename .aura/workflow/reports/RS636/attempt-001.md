# RS636 Attempt 001 Payload Operations

- Operations: 10
- Changed: 2
- No change: 0
- Verified: 8
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS635/attempt-001.json` | run=RS635 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=blocked |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-A state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-B state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C01-T1-C state=not-ready |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C04 state=not-ready |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM15ReferenceComparison.cs` | bytes=6076 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md` | bytes=5760 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS635/attempt-001.json`
- Summary: run=RS635 attempt=1 lineage=exact
- After SHA-256: `bcd46d9d1cac4f1fc2c82045945b293115bc3934e962550778c289a5ec60ae0c`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-V state=blocked
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-A state=done
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-B state=in-progress
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C01-T1-C state=not-ready
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C04 state=not-ready
- After SHA-256: `4b66a9bdc790f34959c79cadcfdb73fd47832180e9059afe87d8764fe65bc7f9`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM15ReferenceComparison.cs`
- Summary: bytes=6076
- After SHA-256: `48104e9ed362ea3a2be0107ec236cc4d1300315d9cd46039a6ec9038181910e5`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m15-si-ucum-reference-comparison-rs636.md`
- Summary: bytes=5760
- After SHA-256: `67df31851e5a4e90e41b3f3f9ba76eaffa3f6084f714e12398d9bb3665a2c80b`

