# RS987 Attempt 002 Payload Operations

- Operations: 20
- Changed: 1
- No change: 3
- Verified: 16
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS986/attempt-001.json` | run=RS986 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.workflow/runs/RS986/preparation-proof.json` | pointer=/payloadCompiled |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS986/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=target |
| 5 | `files.replace-from-staged` | NoChange | `docs/planning/decisions/m17-finite-markov-red-rs987.md` | staged content already installed |
| 6 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovRedTests.cs` | bytes=1954 |
| 7 | `files.replace-from-staged` | NoChange | `README.md` | staged content already installed |
| 8 | `json.edit-object` | NoChange | `docs/planning/backlog.json` | semantic content already matches |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C03 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-R state=in-progress |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-G state=not-ready |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M17-W01-C04-T1-V state=not-ready |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=blocked |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M14-W02-C04 state=not-ready |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS986/attempt-001.json`
- Summary: run=RS986 attempt=1 lineage=exact
- After SHA-256: `fa577be8156f81282d71d536183d1517a7ae550baede67891e3b7cddbb803b31`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS986/preparation-proof.json`
- Summary: pointer=/payloadCompiled

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS986/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=target

## 5. `files.replace-from-staged`

- Status: `NoChange`
- Path: `docs/planning/decisions/m17-finite-markov-red-rs987.md`
- Summary: staged content already installed
- Before SHA-256: `c81d3e022484e074b807fb5c82ceef7b1f25b5407d039007f9be016b8b4edd20`
- After SHA-256: `c81d3e022484e074b807fb5c82ceef7b1f25b5407d039007f9be016b8b4edd20`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.statistics.tests/M17FiniteMarkovRedTests.cs`
- Summary: bytes=1954
- Before SHA-256: `b3b0b8080865ee3fdbdd011560485c499b9d3fe3c8710b3745d75a15d2f886fa`
- After SHA-256: `159e5d9cb95aadde429520a1584dd69dde5769706317db10a76f8b4b3f4dbf4d`

## 7. `files.replace-from-staged`

- Status: `NoChange`
- Path: `README.md`
- Summary: staged content already installed
- Before SHA-256: `77a62f0e189316e0838cd933f4ecab05d245499a7051716daa30c751c871a95c`
- After SHA-256: `77a62f0e189316e0838cd933f4ecab05d245499a7051716daa30c751c871a95c`

## 8. `json.edit-object`

- Status: `NoChange`
- Path: `docs/planning/backlog.json`
- Summary: semantic content already matches

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C03 state=done
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04 state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1 state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-R state=in-progress
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-G state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M17-W01-C04-T1-V state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=blocked
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M14-W02-C04 state=not-ready
- After SHA-256: `0507916a20142346e6211d93878122f64aa01f097257b44be2b4012bc0bfa644`

