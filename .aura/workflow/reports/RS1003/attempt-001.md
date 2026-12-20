# RS1003 Attempt 001 Payload Operations

- Operations: 20
- Changed: 3
- No change: 0
- Verified: 17
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS1002/attempt-001.json` | pointer=/outcome |
| 2 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 3 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m17-filter-spectrum-correlation-red-rs1003.md` | bytes=2549 |
| 4 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M17FilterSpectrumCorrelationRedTests.cs` | bytes=2840 |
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
- Path: `.aura/workflow/reports/RS1002/attempt-001.json`
- Summary: pointer=/outcome

## 2. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 3. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m17-filter-spectrum-correlation-red-rs1003.md`
- Summary: bytes=2549
- After SHA-256: `0fdcb4f4043b93f9ce3d7928b29e6e2f19e8be2b88bb2dfb37bd0ad67585a29f`

## 4. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M17FilterSpectrumCorrelationRedTests.cs`
- Summary: bytes=2840
- After SHA-256: `0ae4da5385940d2ebed13e53d9c73ea7cd349fd17494ed7209ffab1f13c6ec57`

## 5. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `a53b3583791528f4eca22e8ebb8c9ea3422eb2d121cb890e50ce24f94df5659f`
- After SHA-256: `949d4af9780eacf814497dde73de6be3aa3a42127ee7e3ef8fdd891cbdc29f09`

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

