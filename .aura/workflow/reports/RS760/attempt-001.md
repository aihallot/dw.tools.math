# RS760 Attempt 001 Payload Operations

- Operations: 42
- Changed: 14
- No change: 0
- Verified: 28
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS759/attempt-001.json` | run=RS759 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS759/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS759/attempt-001.json` | pointer=/validations/0/Id |
| 4 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS759/attempt-001.json` | pointer=/validations/0/ExitCode |
| 5 | `require.json-value-equals` | Verified | `.workflow/runs/RS759/preparation-proof.json` | pointer=/rehearsedValidationCount |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12 state=done |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01 state=done |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01 state=done |
| 9 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1 state=done |
| 10 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-R state=done |
| 11 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-G state=done |
| 12 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C01-T1-V state=done |
| 13 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-R state=done |
| 14 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13 state=blocked |
| 15 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=blocked |
| 16 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15 state=blocked |
| 17 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01 state=blocked |
| 18 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M15-W01-C05 state=blocked |
| 19 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-V state=not-ready |
| 20 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C03 state=not-ready |
| 21 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C04 state=not-ready |
| 22 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M20 state=not-ready |
| 23 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16 state=in-progress |
| 24 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02 state=in-progress |
| 25 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02 state=in-progress |
| 26 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1 state=in-progress |
| 27 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W02-C02-T1-G state=in-progress |
| 28 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 29 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometricBalance.cs` | bytes=1377 |
| 30 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometryArithmeticContext.cs` | bytes=4325 |
| 31 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/StoichiometricConservationResult.cs` | bytes=1632 |
| 32 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ExactStoichiometry.cs` | bytes=10434 |
| 33 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | bytes=19242 |
| 34 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs` | bytes=18580 |
| 35 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentThermalOpticalAcousticApiTests.cs` | bytes=19180 |
| 36 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesApiTests.cs` | bytes=22622 |
| 37 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs` | bytes=7631 |
| 38 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs` | bytes=15633 |
| 39 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16StoichiometricBalanceGreenTests.cs` | bytes=12650 |
| 40 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-stoichiometry-exact-primitive-balance-green-rs760.md` | bytes=4269 |
| 41 | `files.replace-from-staged` | Changed | `README.md` | bytes=18358 |
| 42 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS759/attempt-001.json`
- Summary: run=RS759 attempt=1 lineage=exact
- After SHA-256: `4cdefc9653e0f3bc6a238807760a1480d43b310d5d9d2dd00a9ea6198f954101`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS759/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS759/attempt-001.json`
- Summary: pointer=/validations/0/Id

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS759/attempt-001.json`
- Summary: pointer=/validations/0/ExitCode

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS759/preparation-proof.json`
- Summary: pointer=/rehearsedValidationCount

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 9. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1 state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 10. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-R state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 11. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-G state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 12. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C01-T1-V state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 13. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-R state=done
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 14. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 15. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 16. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 17. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 18. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M15-W01-C05 state=blocked
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 19. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-V state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 20. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C03 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 21. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C04 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 22. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M20 state=not-ready
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 23. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 24. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 25. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 26. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1 state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 27. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W02-C02-T1-G state=in-progress
- After SHA-256: `ffa5b2b153c4280fe00976d21c93cedf65321de866236d0c5379a9611b5621c5`

## 28. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometricBalance.cs`
- Summary: bytes=1377
- After SHA-256: `caf77a24b3ae6d1fb34b9cbefd7c33addf3278b2ad8b4566beb3d5c7266ff51e`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometryArithmeticContext.cs`
- Summary: bytes=4325
- Before SHA-256: `ebd8877c35c20891eab233e1e3f419afd561e80259095ea7e64457b747f90eb5`
- After SHA-256: `be60e78152828c6ee205b9a73756216b6974762c74d9fc6bfb1196d9a2417084`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/StoichiometricConservationResult.cs`
- Summary: bytes=1632
- Before SHA-256: `309ac83bc89acea92c81b222e5a5b64f29977810ab10c4d4157fe01780416d93`
- After SHA-256: `54b95646b66064b59a762cb6c3e4903b841374a0abb4121f97178496ff83af7a`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ExactStoichiometry.cs`
- Summary: bytes=10434
- Before SHA-256: `c487bd1b431cf50a27e00841ec3c9809b1b06cbec264a6a1ecc27128fb0e4bb3`
- After SHA-256: `7c05c42ebb4d3c38c0a39529580676e8af9463d49b3a5e59b55f55ec0d242ef0`

## 33. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: bytes=19242
- Before SHA-256: `846be077de58b81ecac8a53ae3774aa9c74b8a44e28c514a0872a7c15a148c25`
- After SHA-256: `57601c8eecf14ca5beb8d8d056c67d229d5f7a7f42203ee9d7d6941fe10b64a5`

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs`
- Summary: bytes=18580
- Before SHA-256: `0a8b2e7fa7cec499e760096e265ce0de8eef5ead6f31922de37e318c35d3dda7`
- After SHA-256: `330d2463de6ffd70cb0007c086f0dc79e380d6cc39d989b7279d385ef8b6f0df`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentThermalOpticalAcousticApiTests.cs`
- Summary: bytes=19180
- Before SHA-256: `a332687c32e6eb0a543867756c2256d8008d50f2759aa5f8064e41d5aaae16ef`
- After SHA-256: `9b08f0f6a61ff3d6a56190a5891df5162958d14eb0f41ed2dbea0cfb895a3daf`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentChemicalQuantitiesApiTests.cs`
- Summary: bytes=22622
- Before SHA-256: `c9f90fc478e924c1eccd1874154460ea7ed7d6d2df80a8adbcd79aa8ae07e90b`
- After SHA-256: `5912929deef91cacb43982f0d3a4621bf7b035d01f969d5652fac6e6584c33ca`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryRedTests.cs`
- Summary: bytes=7631
- Before SHA-256: `f997365819ee1837d7b3465ca0aca3e6e4eee7b01e0280e30e86d645fde0b187`
- After SHA-256: `56961abfd8c4f29c0308b3f788ecb876033163c5956ece8e3c5c29096dab4331`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometryReferenceRedTests.cs`
- Summary: bytes=15633
- Before SHA-256: `bd24373ff0992c782e14bee841310a665f7d000874a562937ef5791b41ef903d`
- After SHA-256: `a52e4d5602d18b90345fd29b1d0ad2c0f5298297949f0532eab07def87b853e3`

## 39. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16StoichiometricBalanceGreenTests.cs`
- Summary: bytes=12650
- After SHA-256: `23930c955be381f779bf81c870d241f34d7abb6a7668ea9180536b37732d5d40`

## 40. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-stoichiometry-exact-primitive-balance-green-rs760.md`
- Summary: bytes=4269
- After SHA-256: `d28dd88f78f2e1a9e89409da780bd6a82c2b3ba34a98c55ca3118c6111cfd0d9`

## 41. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18358
- Before SHA-256: `f76f507475199ff84dedcfaf279eac38171cd9ecf859506595c48be3b885b414`
- After SHA-256: `7a5167a0e616da2b186a9e0491f9709d64b5ed3bb36afd9ebb344012bda84b43`

## 42. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `1253940bf90046f1676438a35127d0b5e769db135681370bd9bbff0458f37a31`
- After SHA-256: `1cbbaeded7dbdd156078fab023939562bbfb28e498425eb7285459aabb0ff652`

