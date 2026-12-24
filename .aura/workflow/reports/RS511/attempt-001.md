# RS511 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS510/attempt-001.json` | run=RS510 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C02-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=134376 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-generic-math-kernel-evidence-rs510.json` | bytes=5489 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-generic-math-kernel-verification-rs511.md` | bytes=1518 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS510/attempt-001.json`
- Summary: run=RS510 attempt=1 lineage=exact
- After SHA-256: `7131ee0472f8e0ac3ce1ab1ed51352f5adb52604cedec0ebd91f365030cffd6b`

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
- Summary: bytes=134376
- Before SHA-256: `d26419c934093a4d7f92093a876530bd0635a24ed32c2d570acecb66d064d399`
- After SHA-256: `26d5478fa681f6b51951fe77e19900b65a71e1c56a220631f6bcd53af013f514`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-generic-math-kernel-evidence-rs510.json`
- Summary: bytes=5489
- After SHA-256: `817524c81270cc322c4a3cadd9356abd62771a24be2769c1b38499b63a0888c3`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-generic-math-kernel-verification-rs511.md`
- Summary: bytes=1518
- After SHA-256: `519abfc2353bef61a8241e5008d65bdc94a498a5b391e136eca4f7bffbfa49a2`

