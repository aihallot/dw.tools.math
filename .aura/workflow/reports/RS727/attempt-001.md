# RS727 Attempt 001 Payload Operations

- Operations: 41
- Changed: 14
- No change: 0
- Verified: 27
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS726/attempt-001.json` | run=RS726 attempt=1 lineage=exact |
| 2 | `require.json-value-equals` | Verified | `.aura/workflow/reports/RS726/attempt-001.json` | pointer=/boundaryViolations |
| 3 | `require.json-value-equals` | Verified | `.workflow/runs/RS726/preparation-proof.json` | pointer=/rehearsedValidationCount |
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
| 26 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 27 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/AcousticPower.cs` | bytes=1027 |
| 28 | `files.replace-from-staged` | Changed | `src/projects/dw.quantities/AcousticIntensity.cs` | bytes=1073 |
| 29 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.scientific/ExactAcousticTransfer.cs` | bytes=1438 |
| 30 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs` | bytes=26429 |
| 31 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs` | bytes=7583 |
| 32 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs` | bytes=6131 |
| 33 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticRedTests.cs` | bytes=7474 |
| 34 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs` | bytes=18497 |
| 35 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs` | bytes=18578 |
| 36 | `files.replace-from-staged` | Changed | `tests/projects/dw.quantities.tests/M16AcousticNominalGreenTests.cs` | bytes=4321 |
| 37 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.scientific.tests/M16ExactAcousticGreenTests.cs` | bytes=6706 |
| 38 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m16-exact-acoustic-transfer-green-rs727.md` | bytes=3576 |
| 39 | `files.replace-from-staged` | Changed | `README.md` | bytes=18327 |
| 40 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 41 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M16-W01-C04-T1-G state=in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS726/attempt-001.json`
- Summary: run=RS726 attempt=1 lineage=exact
- After SHA-256: `cd61fb3f7be33db25d0490e215a89c39bfbd24a615bf54d97b08a35ecbb6fec0`

## 2. `require.json-value-equals`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS726/attempt-001.json`
- Summary: pointer=/boundaryViolations

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `.workflow/runs/RS726/preparation-proof.json`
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
- Summary: pointer=/plan_version state=baseline

## 27. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/AcousticPower.cs`
- Summary: bytes=1027
- After SHA-256: `6b509153b9ea22fc3eab269db0798564159bef385e7465f2ec7769e34e085ad6`

## 28. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.quantities/AcousticIntensity.cs`
- Summary: bytes=1073
- After SHA-256: `463e25b2592dd8a352b83a0381c1efdb31cf5374810427accb1d8b30559fb8c1`

## 29. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.scientific/ExactAcousticTransfer.cs`
- Summary: bytes=1438
- After SHA-256: `5b32c76f0b58796c945744dedae71277f6e47f07e0339b62ddffad3abfb52e71`

## 30. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M15NominalVerificationTests.cs`
- Summary: bytes=26429
- Before SHA-256: `1cc30cd0a63c0f1eb1a836de83e263f5e36fc30d0fb5addad3ad4ae5d2fbb4c7`
- After SHA-256: `13da8b1129a4b761e3eaad7688220bc640afcc1552e135704cc3b5aabb4050d0`

## 31. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16MechanicsRedTests.cs`
- Summary: bytes=7583
- Before SHA-256: `683b5087d5bb00bef7a940c24031de60ccade65c8f49dd6317a8d557972b2b11`
- After SHA-256: `304dab7da6dda11f71f2691a74a017d496f7d37f17c124aff5d0223fae54778b`

## 32. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ElectricalRedTests.cs`
- Summary: bytes=6131
- Before SHA-256: `140f648e14466d8b456126661b1099c53696ce81bb1601ab7774db29685e9fcf`
- After SHA-256: `4440a9e0da703fe6b3edc94c284d61b9917eb17551d2e10401476458c825177f`

## 33. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16ThermalOpticalAcousticRedTests.cs`
- Summary: bytes=7474
- Before SHA-256: `859b8c6c93785a919fde9f477151f6ce99b3ae6c23e20689a4e7cb5104228b1b`
- After SHA-256: `eab95a8af325711529ee72ee8ada518e158411ceba4c479b621251d306f4a913`

## 34. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentMetrologyTests.cs`
- Summary: bytes=18497
- Before SHA-256: `6251deaa0ce7d4f398812313af1aec70c3c3c2b3d0c7ff8673a73ed5756161db`
- After SHA-256: `fbbdecba2eb0609c6c7990256dbb4cee21ee0a94b2c0d570f49822b9ef1f009b`

## 35. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16IndependentElectricalApiTests.cs`
- Summary: bytes=18578
- Before SHA-256: `94433e7092f0886b2b64a334df0ffbf1e6ed26f4631c28c883caeb2fd6d713d6`
- After SHA-256: `0f732365c6f61eff47c7dd2992a7f2cef9657b58cf5671aed3d4d4b898446517`

## 36. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.quantities.tests/M16AcousticNominalGreenTests.cs`
- Summary: bytes=4321
- After SHA-256: `36f49d79ccdc54681a34ef5758bc3a4990a25dc6423d2647b137c59772e02f59`

## 37. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.scientific.tests/M16ExactAcousticGreenTests.cs`
- Summary: bytes=6706
- After SHA-256: `46bf1e1991e1951f48167700423a24a0dd762e7fdfe39dbba3f6a2109d0083fc`

## 38. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m16-exact-acoustic-transfer-green-rs727.md`
- Summary: bytes=3576
- After SHA-256: `97df78fb9d79137d7f68579596df314cb039c101946a4b082d3805436e2f6026`

## 39. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=18327
- Before SHA-256: `50e444918a8f6a9418d6707c66a31e1ef3465bfdbb6edf5c7abb04949b7d90b8`
- After SHA-256: `a38702e5f065dd265c2759cfe554723ad908544b81cc34973ab11872b9dd3b92`

## 40. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `fa5ee3f73f3f86667e8590a7f180cdba5e7e05e76d0974835ad315816afb6a47`
- After SHA-256: `f3618e7f0e3ebcb4f88c65e8917fa97579385c8ed85bbcdf23674f0665644a5b`

## 41. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M16-W01-C04-T1-G state=in-progress
- After SHA-256: `912b16c59c4b064ce0a7736f06c6e43fdd4a5d8818a3fedd64edcf61ba724bbf`

