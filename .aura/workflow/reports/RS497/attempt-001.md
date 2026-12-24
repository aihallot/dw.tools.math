# RS497 Attempt 001 Payload Operations

- Operations: 17
- Changed: 13
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS496/attempt-001.json` | run=RS496 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-R state=in-progress |
| 3 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `README.md` | bytes=13319 |
| 6 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 7 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=323221 |
| 13 | `files.replace-from-staged` | Changed | `tools/dw.tools.math.benchmarks/Program.cs` | bytes=32255 |
| 14 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12BenchmarkMeasurements.cs` | bytes=19014 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/m12-streaming-moments-protocol-rs497.json` | bytes=1738 |
| 16 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-streaming-moments-red-baseline-rs497.md` | bytes=1669 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS496/attempt-001.json`
- Summary: run=RS496 attempt=1 lineage=exact
- After SHA-256: `6550662b8e119ad980db5d1185ba920d59042e9eb77d11214934d6c32c18c41b`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-R state=in-progress
- After SHA-256: `4f41ccaeb8f84b2ea48c78eb05daf55ee9aa0b0a5b17f0b3c99144869d19cb0d`

## 3. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=13319
- Before SHA-256: `7c651c134da5e56e7412fb1de7e59412ffac3de02c9ec5d85c7856ef4b745baa`
- After SHA-256: `75c6f978a01f8f7dcdeed0292d5ab9558d16f0d5d81970c0ce44309c1488224e`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `aed40dbb384b1c073781ac70556e8d770b30870e1036a69e9441d1788f73d69a`
- After SHA-256: `76e57d100256a8e6eafbababa135874ec54ebff4226c6fe4dee7956c7a3a95ba`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `b0234fd724efb474486f0e488a9ec4070dab7f912811ec2853d1893ef94b2e5f`
- After SHA-256: `28f49bd71a90f0282b65ebdf3118bb693c71d3f493ce9ae6580960ab12003e84`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `0241e19cc15a279cf41a3138fbc2f5caa7775f76d519911a0cffde96eb9d07f7`
- After SHA-256: `71112db6a3858f9db3832fd7a6eb9d12ff47eb0f1caaee089c1e6c1cd0da4b7a`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `18cfe665316dd3830491dd1e9378ed11ad835767d2965f2cd3e406a86761fccf`
- After SHA-256: `dd93d916c1d0356176d1615c68c970777b1feb1388fec4a8cc01761a0bb5e3ae`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `dc32cbacb36ff7a6f133722097745cdfb11d05fbe773c9a376bc063cfd19cdbe`
- After SHA-256: `ff56cb0cc8c014f7d5e6fb372f3c1c37e32fc8a8f5927bb25c6b46bace19a1bd`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `0eecda91c2346312cce6003665e7d817237036c12fc9c3ddcacfabdeee79e333`
- After SHA-256: `e769f75b7edda8ed7fee86fadeac2d81880dd54161d0d2f1812c8cfb4ff8db44`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=323221
- Before SHA-256: `098b0b860ad0421ccc20309587c1b4a722fa5aea92a050bcf0c9fbd3c5b89d6b`
- After SHA-256: `b6e7394a70963c07b81418a7df2b5e6bfc4ed0aaa89f08aa053b33a36d86f59a`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `tools/dw.tools.math.benchmarks/Program.cs`
- Summary: bytes=32255
- Before SHA-256: `3eea0b9dda9ef41f743f05ecf0c6f9cc020a6e54a5ed86c288c6f8dbb935a5d0`
- After SHA-256: `d1b373394730447145006422b87f1beec6e8e0124bc29ae7084b55212d22054d`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12BenchmarkMeasurements.cs`
- Summary: bytes=19014
- Before SHA-256: `743c63d8f489feb44954ee50e9dbe30f675909d2545b5f9c92b22e90e06d94a1`
- After SHA-256: `5d421ec3a0aa84fd83a17f1d1777a53f17c2ae62a21ab8f5f7f80e399de27e9e`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-streaming-moments-protocol-rs497.json`
- Summary: bytes=1738
- After SHA-256: `b64677c09410a003e81e30d0a47d550d3f21fe3ce347c8ac8299223e512701a9`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-streaming-moments-red-baseline-rs497.md`
- Summary: bytes=1669
- After SHA-256: `445e41410a3daf200af1c546f83ecd22a79367f12c4321448d8cbf87cf22f656`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `acdbb01e3506a4d6fe37f4f583c6f6249abafd74bf3a076f9c67680c30534c1a`
- After SHA-256: `ef6cd335d28e015f77b57e03d8fd7ec116158ee7d2f99bdba370d073b9acf0d5`

