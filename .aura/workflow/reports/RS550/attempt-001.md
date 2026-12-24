# RS550 Attempt 001 Payload Operations

- Operations: 7
- Changed: 3
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS549/attempt-001.json` | run=RS549 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `docs/engineering/VerifyM12RetainedBenchmark.cs` | bytes=362396 |
| 6 | `files.replace-from-staged` | Changed | `docs/engineering/m12-direct-generated-json-boundaries-evidence-rs549.json` | bytes=873 |
| 7 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-direct-generated-json-boundaries-verification-rs550.md` | bytes=771 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS549/attempt-001.json`
- Summary: run=RS549 attempt=1 lineage=exact
- After SHA-256: `716acca1c0f8420a09f9b7b0e8fefff9209e9eb8503345c2d017466be13feace`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C03-T1-G state=in-progress
- After SHA-256: `0b6c73e93350b149d6fb294eb3b09dea357a630c801abfe095a4ad8c71eeeb6f`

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
- Summary: bytes=362396
- Before SHA-256: `c8b1d7664cc2e8c400b1c181cd66981d40e87b1b83460907c08167d00aa43c54`
- After SHA-256: `dff7a56f92e3953c9dbcde42c41c7ea0811c763d465a5ae97e30bb4ea8d00aba`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/m12-direct-generated-json-boundaries-evidence-rs549.json`
- Summary: bytes=873
- After SHA-256: `2e547e4eaf962740048ec1b801c7256ef174ebf00be0049fa8c38a878a014092`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-direct-generated-json-boundaries-verification-rs550.md`
- Summary: bytes=771
- After SHA-256: `30e1716a81d091ad558285bab17fb9ffdd4869e7364460e043fba4119d41c307`

