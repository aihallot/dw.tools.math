# RS533 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS532/attempt-001.json` | run=RS532 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-R state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=284933 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-codecs-evidence-rs532.json` | bytes=2705 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-codecs-retained-verification-rs533.md` | bytes=1442 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS532/attempt-001.json`
- Summary: run=RS532 attempt=1 lineage=exact
- After SHA-256: `d9d37e0cf98c6b1420249e49cacc7ee8f4a08168f7a43bcf8b6e6d73340473d4`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-R state=in-progress
- After SHA-256: `e968abb057c20bd5138690c64d1d5c2d2cbddd45e6b3c94d766cfc755ca57e86`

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
- Summary: bytes=284933
- Before SHA-256: `88f84cfbbdc9a2b81c56d9fcb5df04cb9ad6b037342b77d5064b209a8b4dbebf`
- After SHA-256: `a958326a641bb7ba17209155dd16cc4e4f5aedbd4962fc5e68d63f5ac6532bc0`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-codecs-evidence-rs532.json`
- Summary: bytes=2705
- After SHA-256: `53dbac68b3c8d4f24ba1bc9e6a065b76d430a45c08d9263ed78074237b91d477`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-codecs-retained-verification-rs533.md`
- Summary: bytes=1442
- After SHA-256: `17649e6822e5039eac06f692e5b086bd71ce2529e44cdebaec37482a728d5adb`

