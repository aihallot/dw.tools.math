# RS586 Attempt 001 Payload Operations

- Operations: 9
- Changed: 3
- No change: 0
- Verified: 6
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS585/attempt-001.json` | run=RS585 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-A state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-B state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C01-T1-C state=not-ready |
| 5 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 6 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs` | bytes=10869 |
| 8 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/m13-discovery-authority-observation-rs586.json` | bytes=35656 |
| 9 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-discovery-authority-observation-rs586.md` | bytes=2605 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS585/attempt-001.json`
- Summary: run=RS585 attempt=1 lineage=exact
- After SHA-256: `acffe44884d21d73435d628f08aed480cb807c120f2f6662bd5da9fe3be855e9`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-A state=done
- After SHA-256: `8531168aeebdaa931d29668f0fd0fbe496ace31119807af9607365b0914108e9`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-B state=in-progress
- After SHA-256: `8531168aeebdaa931d29668f0fd0fbe496ace31119807af9607365b0914108e9`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C01-T1-C state=not-ready
- After SHA-256: `8531168aeebdaa931d29668f0fd0fbe496ace31119807af9607365b0914108e9`

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 6. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/VerifyM13DiscoveryAuthority.cs`
- Summary: bytes=10869
- After SHA-256: `a8126bd2bbe6ea65e5ad557a2d3162c0d8f3f438912839441a517796e47b8c64`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/m13-discovery-authority-observation-rs586.json`
- Summary: bytes=35656
- After SHA-256: `6ba9bfb9da8a3ba286f511e93efdc00cd2dcc8483fbf9dac8a77e6f358213d9e`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-discovery-authority-observation-rs586.md`
- Summary: bytes=2605
- After SHA-256: `57aad46839e29ca9ce5fd3efb96c2241315c5cb3a98ce1f1a4f80d22b99076d5`

