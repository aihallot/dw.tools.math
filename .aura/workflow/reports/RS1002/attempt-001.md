# RS1002 Attempt 001 Payload Operations

- Operations: 20
- Changed: 3
- No change: 0
- Verified: 17
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1001/attempt-002.json` | pointer=/outcome |
| 2 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 3 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-fft-red-contract-rs1002.md` | bytes=1271 |
| 4 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M17FftRedContractTests.cs` | bytes=1860 |
| 5 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02 state=in-progress |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01 state=in-progress |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1 state=in-progress |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-R state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-G state=not-ready |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C01-T1-V state=not-ready |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C02 state=not-ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W02-C03 state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS1001/attempt-002.json`
- Summary: pointer=/outcome

## 2. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 3. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-fft-red-contract-rs1002.md`
- Summary: bytes=1271
- After SHA-256: `6a9b493fd9dd23ac1276c15a6d63de6afaad299588929130556ff279faa159a8`

## 4. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M17FftRedContractTests.cs`
- Summary: bytes=1860
- After SHA-256: `c44e85545b058343e4f0ed6e3a1c91b1d6e6ec36f2dd471d33e1b8c823da4a70`

## 5. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `1de3ef407d813c1247bdc091a63beea05c05fe4ad2ef4e6dcdb0f2173b9646f4`
- After SHA-256: `a52159efa6fd5e6640d455731c3a25ce9a07be46f33a81db9c85c46100bc50f7`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01 state=done
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02 state=in-progress
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01 state=in-progress
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1 state=in-progress
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-R state=in-progress
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-G state=not-ready
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C01-T1-V state=not-ready
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C02 state=not-ready
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W02-C03 state=not-ready
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `a12fe1cf114144cf58464e3435de96ba2369d30536fd90836d3c6a953591071a`

