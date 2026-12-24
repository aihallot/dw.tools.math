# RS565 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS564/attempt-001.json` | run=RS564 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=411503 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-aot-codecs-random-evidence-rs564.json` | bytes=741 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-codecs-random-retained-verification-rs565.md` | bytes=1140 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS564/attempt-001.json`
- Summary: run=RS564 attempt=1 lineage=exact
- After SHA-256: `5071d293d3cca7a13bd06c3635838dc886911a1518cb8263c2d5e25e9fce9970`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C04-T1-R state=in-progress
- After SHA-256: `17730626606a1d23099c380c3eeeaed3b36751665263e93008cdd997620b185e`

## 3. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 4. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 5. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/VerifyM12RetainedBenchmark.cs`
- Summary: bytes=411503
- Before SHA-256: `2d56c24bffd1a6c09f39f921852e0c3bbdbba62189bdfe5edf4bf65b0a99c346`
- After SHA-256: `600f0f0a241df5a487dec1af0c3cf587f3ab95c7fbf24b94768fbab471648c15`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-aot-codecs-random-evidence-rs564.json`
- Summary: bytes=741
- After SHA-256: `0068fbca101597b54ec345bd0b53bfd774b53a3a238ecedb3cc540286d59cdb5`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-codecs-random-retained-verification-rs565.md`
- Summary: bytes=1140
- After SHA-256: `2f52153d908c0e611eb5b3c44bd91c32088688b75cc74497dce109994a8f2c23`

