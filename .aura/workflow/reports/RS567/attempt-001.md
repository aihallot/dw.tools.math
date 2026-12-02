# RS567 Attempt 001 Payload Operations

- Operations: 18
- Changed: 12
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS566/attempt-001.json` | run=RS566 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04 state=in-progress |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=done |
| 5 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `README.md` | bytes=14301 |
| 8 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 10 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=507185 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12AotAnalyzers.cs` | bytes=5549 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-analyzer-observation-rs567.md` | bytes=862 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |
| 18 | `project-plan.transition-node` | Changed | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-G ready->in-progress |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS566/attempt-001.json`
- Summary: run=RS566 attempt=1 lineage=exact
- After SHA-256: `b4f8105e244b6c27a03d0632e44dac50c0302ecf90bb09ed2480250ac093119c`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04 state=in-progress
- After SHA-256: `b87263887c2299b0b4233a2c2a86c1ad4cae065bd1880c58096ab74c1ae53393`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1 state=in-progress
- After SHA-256: `b87263887c2299b0b4233a2c2a86c1ad4cae065bd1880c58096ab74c1ae53393`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=done
- After SHA-256: `b87263887c2299b0b4233a2c2a86c1ad4cae065bd1880c58096ab74c1ae53393`

## 5. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=14301
- Before SHA-256: `98863b3057f886cccb804bbbf9467f0a939b5cc47fdd52d8af6f919eec3472e8`
- After SHA-256: `0d2a9fb1fe02be9009e8f8ff21edd5aff358f486ea9d61433cc1bf7b94e4d116`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `ccecc30a10998a31f1c130d662686805211c3c95731255a311706a8fe8831e8b`
- After SHA-256: `98a1925b628d02c32f8cc3a7ccdbed7e20e036d5a3942ed56194af8787be83b9`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `26e293e5f5a4db33b4e071716ef0aaad531d994348d949419346eba11869fcc1`
- After SHA-256: `7d82c8b8f8320b2026ba735fbdc72c851938e9c4a92941e5f386583446dc2c2f`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `bc5eb6646def5f33a95eb4c385bcd5ef2cddd6006f692d8cd33c192152baa58c`
- After SHA-256: `db53facedb6a8c148368f9eba80d215cead7c499b7b807721ec588a6918d28ff`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `698c1c776f68a68a0a2b82fbfaee9446ddd46c2e24432beb7f1db9a7c941cd43`
- After SHA-256: `e2e90e6129350c350398c723d1f601e12e42a1dc62673487bb74d25a367f4a80`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `eade8da06c922b2099456c42bf957f0e3a77f5a292ecea744fd6de14ef9ec1c2`
- After SHA-256: `9f9031fbd09d6ac005eec36abcd1b409abbf1bd6120c8265cbbf9646a0a0dfb2`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `6bce9ffe4f206b3aab832ef8901344f56cef05b591f5cdf9310bd848cc7235c0`
- After SHA-256: `8d6e60cf26fb2cdcd7e47da44789552a729d016ba704950bde04dbb2de97eace`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=507185
- Before SHA-256: `00f2aa6562258e80a00121b88cf25702bdc08bdb5a7dc9fdc9a5969c51933f23`
- After SHA-256: `20ea027b7e2107d398708d55e413f02b40c69079af6adaf7df2f5d457c037943`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12AotAnalyzers.cs`
- Summary: bytes=5549
- After SHA-256: `b30adfee9ee7c5d5828c335c477aa12968b054633a5d4fd7624d19f2e5537f14`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-analyzer-observation-rs567.md`
- Summary: bytes=862
- After SHA-256: `a72234d0e0d85acf4b37fe20aab5e7d0fc2e06b71947587fdc00d6ce02b112cf`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `0aadaa2ac7cb310373897114a713e5beb00d1f2def55152368c7354b18c2090f`
- After SHA-256: `a125cb1a0fb7fd0b2a1ef72c3a8eff132fe29185f05423f99a1001d260c18ed5`

## 18. `project-plan.transition-node`

- Status: `Changed`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-G ready->in-progress
- Before SHA-256: `b87263887c2299b0b4233a2c2a86c1ad4cae065bd1880c58096ab74c1ae53393`
- After SHA-256: `bb4388abdffd54fe50aeafa3f1c094e5fad79e523357a776d13410470690b3f2`

