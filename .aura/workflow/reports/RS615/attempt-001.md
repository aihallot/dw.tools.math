# RS615 Attempt 001 Payload Operations

- Operations: 14
- Changed: 4
- No change: 0
- Verified: 10
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS614/attempt-001.json` | run=RS614 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=not-ready |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 10 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 11 | `files.replace-from-staged` | Changed | `tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs` | bytes=11032 |
| 12 | `files.replace-from-staged` | Changed | `tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs` | bytes=18417 |
| 13 | `files.replace-from-staged` | Changed | `tests/consumers/m13-semantic-registry/Program.cs` | bytes=12888 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-semantic-registry-green-legacy-adapter-rs615.md` | bytes=2788 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS614/attempt-001.json`
- Summary: run=RS614 attempt=1 lineage=exact
- After SHA-256: `4ecc5e0cf652f3c3fa1d048c39944c05d36806855ffedfebb525a1f61311c832`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C02 state=done
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03 state=in-progress
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 4. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1 state=in-progress
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 5. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-R state=done
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 6. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-G state=in-progress
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 7. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C03-T1-V state=not-ready
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 8. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M13-W01-C04 state=not-ready
- After SHA-256: `987e2e0ac10e880ec2004a6cf82d3aa148cc8bcc958630480958d6387bc0c38d`

## 9. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version

## 10. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs`
- Summary: bytes=11032
- After SHA-256: `983c8f823da1473107e02e79ed4d7042e01eed4c73c20a88b121d547f6df6fef`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs`
- Summary: bytes=18417
- After SHA-256: `d6da28337537a61373bbf974224cb4acce5c6661c142313f247bddc1ecfa0458`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-semantic-registry/Program.cs`
- Summary: bytes=12888
- Before SHA-256: `781cd716374d541b60f3872a114625db51de994547155b5551fb7713939a6b30`
- After SHA-256: `8b2e81aadb7c497b0311719e525293ed88a7062b5e382a7019013eecc0e07377`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-semantic-registry-green-legacy-adapter-rs615.md`
- Summary: bytes=2788
- After SHA-256: `e7e6e972efbff30667834b2f97d3539da847c3f2979caa7cba734b61146f5e73`

