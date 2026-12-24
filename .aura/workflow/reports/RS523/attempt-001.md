# RS523 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS522/attempt-001.json` | run=RS522 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=230585 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-elementwise-simd-evidence-rs522.json` | bytes=8994 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-elementwise-simd-experiment-verification-rs523.md` | bytes=1599 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS522/attempt-001.json`
- Summary: run=RS522 attempt=1 lineage=exact
- After SHA-256: `be5d6f797a099ab6e81c6b0f2776c941f5c11356a666f73452c231bd10d8bdce`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C02-T1-G state=in-progress
- After SHA-256: `14ae52fefc8e5b088ba6b023dadac0c5525cc27784eb50736ef00e47c324691c`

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
- Summary: bytes=230585
- Before SHA-256: `8f260db1a19458d654af13aee52b5c43a3a8b4855695b3721e63c5ad4df5f499`
- After SHA-256: `e16ffb7142c78f62fff70841e35c2e7d5ace9d52acf8fb24b5b4fea545659e34`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-elementwise-simd-evidence-rs522.json`
- Summary: bytes=8994
- After SHA-256: `7db782ce83bf1ba569ec1d18039634a34d0667aeb9ae9b38b315ee02c1f03899`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-elementwise-simd-experiment-verification-rs523.md`
- Summary: bytes=1599
- After SHA-256: `f40dc36e887e511b0290a824802308fc0d2b1785847112dbb85cd386b82924fe`

