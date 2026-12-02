# RS563 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS562/attempt-001.json` | run=RS562 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C04-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=397748 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-aot-ir-evidence-rs562.json` | bytes=697 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-aot-ir-retained-verification-rs563.md` | bytes=1383 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS562/attempt-001.json`
- Summary: run=RS562 attempt=1 lineage=exact
- After SHA-256: `f2df8c4ff59f5c134e78eaf13ccb90bff52257b314eab437aed16f0b965aacb7`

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
- Summary: bytes=397748
- Before SHA-256: `217300d63e38e50e74fe8bfbc04fc79138cadd1bd89403f64f2db5e5b04c7bf6`
- After SHA-256: `2d56c24bffd1a6c09f39f921852e0c3bbdbba62189bdfe5edf4bf65b0a99c346`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-aot-ir-evidence-rs562.json`
- Summary: bytes=697
- After SHA-256: `bd76a265e7cf0ec206782165d2ebceb6b761f8b89eb5bdbe083c0e04e83e85b4`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-aot-ir-retained-verification-rs563.md`
- Summary: bytes=1383
- After SHA-256: `4bf5c993328eff0f9332fb8d8190b5364c424dc4344ed7b51033bd1d609a9172`

