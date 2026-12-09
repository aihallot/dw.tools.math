# RS729 Attempt 002 Payload Operations

- Operations: 35
- Changed: 2
- No change: 6
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS728/attempt-001.json` | run=RS728 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS728/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS728/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=in-progress |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C01 state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C02 state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03 state=done |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1 state=done |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-R state=done |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-G state=done |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C03-T1-V state=done |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04 state=in-progress |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1 state=in-progress |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-R state=done |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=in-progress |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-V state=not-ready |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=not-ready |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 26 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=target |
| 27 | `files.replace-from-staged` | NoChange | `src/projects/dw.tools.math.scientific/FiniteSnellResult64.cs` | staged content already installed |
| 28 | `files.replace-from-staged` | NoChange | `src/projects/dw.tools.math.scientific/FiniteSnellRefraction64.cs` | staged content already installed |
| 29 | `files.replace-from-staged` | NoChange | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | staged content already installed |
| 30 | `files.replace-from-staged` | NoChange | `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs` | staged content already installed |
| 31 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16FiniteSnellGreenTests.cs` | bytes=13250 |
| 32 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-finite-snell-green-rs729.md` | bytes=5266 |
| 33 | `files.replace-from-staged` | NoChange | `README.md` | staged content already installed |
| 34 | `json.edit-object` | NoChange | `docs/planning/backlog.json` | semantic content already matches |
| 35 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS728/attempt-001.json`
- Summary: run=RS728 attempt=1 lineage=exact
- After SHA-256: `9d61afbb483da370e5bc3c2f8a734d04ccea33b0fcf789ec396e42deeb241e94`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS728/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS728/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C01 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C02 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1 state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-R state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-G state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C03-T1-V state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1 state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-R state=done
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-V state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

## 26. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=target

## 27. `files.replace-from-staged`

- Status: `NoChange`
- Path: `src/projects/dw.tools.math.scientific/FiniteSnellResult64.cs`
- Summary: staged content already installed
- Before SHA-256: `9b60d4d7eb4a29ecf683b530e066b904845762f438769a4eff1d5207b5559591`
- After SHA-256: `9b60d4d7eb4a29ecf683b530e066b904845762f438769a4eff1d5207b5559591`

## 28. `files.replace-from-staged`

- Status: `NoChange`
- Path: `src/projects/dw.tools.math.scientific/FiniteSnellRefraction64.cs`
- Summary: staged content already installed
- Before SHA-256: `6a7c7d3b9a0d37ae69ed965487a45eac3608328082e538a8248fedcf724cd87e`
- After SHA-256: `6a7c7d3b9a0d37ae69ed965487a45eac3608328082e538a8248fedcf724cd87e`

## 29. `files.replace-from-staged`

- Status: `NoChange`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: staged content already installed
- Before SHA-256: `5b928405f9ea78105dba0cb1391a655ea024513668ae6dc7f0c4d3dc1fd490b9`
- After SHA-256: `5b928405f9ea78105dba0cb1391a655ea024513668ae6dc7f0c4d3dc1fd490b9`

## 30. `files.replace-from-staged`

- Status: `NoChange`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs`
- Summary: staged content already installed
- Before SHA-256: `5db25cd7aa79947d6bd3d90abff4cebcfbef38f0f99538d67aef0f161e1d416c`
- After SHA-256: `5db25cd7aa79947d6bd3d90abff4cebcfbef38f0f99538d67aef0f161e1d416c`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16FiniteSnellGreenTests.cs`
- Summary: bytes=13250
- Before SHA-256: `4c313086e1cbc7096bfe5472c0e7df026161bae1f6f50a35aee6704533845e7f`
- After SHA-256: `79203e7767737de959f1cb73a03d498b5feb34c2e906a8bbbed77619f37bebf8`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-finite-snell-green-rs729.md`
- Summary: bytes=5266
- Before SHA-256: `6c06970f5e08a6c4a898b0f9273145a7101117cb6270a2996cd4da9a533f0795`
- After SHA-256: `b3e3751c10e242ccc3eee95ca5715b65bcb2fece5269dfa9f1d82be3202d3c0b`

## 33. `files.replace-from-staged`

- Status: `NoChange`
- Path: `README.md`
- Summary: staged content already installed
- Before SHA-256: `996228a54555a23debe4c53de8b1aed7ec9411e12345ecac343a713902247c94`
- After SHA-256: `996228a54555a23debe4c53de8b1aed7ec9411e12345ecac343a713902247c94`

## 34. `json.edit-object`

- Status: `NoChange`
- Path: `docs/planning/backlog.json`
- Summary: semantic content already matches

## 35. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

