# RS928 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS927/attempt-001.json` | run=RS927 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS927/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS927/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs` | bytes=3933 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17ExponentialSamplingTests.cs` | bytes=4865 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-exponential-sampling-green-rs928.md` | bytes=1742 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=49624 |
| 9 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-G state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C01-T1-V state=not-ready |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS927/attempt-001.json`
- Summary: run=RS927 attempt=1 lineage=exact
- After SHA-256: `99b6077ede1bb62083302afcb4370baa14fa1157bd9290fea7b8cfd0c797f89d`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS927/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS927/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/ExponentialDistribution64.cs`
- Summary: bytes=3933
- Before SHA-256: `0a6a6cf41b203f4b106d0ed0e0cef1d29631f310b8fa53496bf80b97d314409b`
- After SHA-256: `e48e27edd0b9947e3bc31bf5a3f7051f7d2b2f33011933258ad4ee8bb3b20c7e`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17ExponentialSamplingTests.cs`
- Summary: bytes=4865
- After SHA-256: `ff9531f65e626a68a5ab5c87265b3070279a0ab771fb1125fecddbc921000e37`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-exponential-sampling-green-rs928.md`
- Summary: bytes=1742
- After SHA-256: `e1c321033c82cf5dd105352c429a89f6f07bf89221bbebdb212a97043b7133f1`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=49624
- Before SHA-256: `eb44c7443c1ed3357b9f80b1f0c10aacf89bc7eae9e6fe0fa74442c32f672566`
- After SHA-256: `f0bacfa8832a5da65de08ffc90c6e1eb02b4edd2b8653aefebe6c5f974f4e7a7`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `90588ceaab95864ff8238ea62669bdc870370f5df8e9f4e68ffb284eb58171b4`
- After SHA-256: `3d08947a44b581c87d436f220c6f424ccff5fd5edd30c9a680770ee8d28e5918`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-R state=done
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-G state=in-progress
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C01-T1-V state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `1f1e01f9b18d546697ad36089f8a027ed59541d393eee0c8c83a7212d76c0b0f`

