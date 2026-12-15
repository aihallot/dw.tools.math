# RS929 Attempt 001 Payload Operations

- Operations: 18
- Changed: 5
- No change: 0
- Verified: 13
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS928/attempt-001.json` | run=RS928 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS928/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS928/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.statistics/BinomialDistribution64.cs` | bytes=5049 |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17BinomialEvaluationTests.cs` | bytes=6998 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-binomial-evaluation-green-rs929.md` | bytes=1861 |
| 8 | `files.replace-from-staged` | Changed | `README.md` | bytes=49835 |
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
- Path: `.aura/workflow/reports/RS928/attempt-001.json`
- Summary: run=RS928 attempt=1 lineage=exact
- After SHA-256: `d6e57bcce0674114fab9f4646608c5307d28dc13e77bc0c39bd294d2b61ff28a`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS928/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS928/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.statistics/BinomialDistribution64.cs`
- Summary: bytes=5049
- After SHA-256: `6e212d4363be7b613e65ed7dcd660b4db39858a12bb2ec1ebb709aa5b025eff2`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17BinomialEvaluationTests.cs`
- Summary: bytes=6998
- After SHA-256: `0f9b9782634653a991b9ab6865b2bfddedb4d3c077e2c2bfa00e94b9312d00e5`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-binomial-evaluation-green-rs929.md`
- Summary: bytes=1861
- After SHA-256: `8fabdaf4a373a1fe7f6ba43aa49bd5113e417c7dca8b5f6e0d22152cb49e6ae6`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=49835
- Before SHA-256: `f0bacfa8832a5da65de08ffc90c6e1eb02b4edd2b8653aefebe6c5f974f4e7a7`
- After SHA-256: `8e209ef452d436bd6d6da002d525059918ab88e2d42ed872592d2d63be54def2`

## 9. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `96f1b55909b1c85957ccfa259bf74b7d38762807a4f44f874f65ee3ecea17ccd`
- After SHA-256: `1c8b26134f27145aee849c566f3fea97a1be7acc2995aa041d48a31ff75bfda8`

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

