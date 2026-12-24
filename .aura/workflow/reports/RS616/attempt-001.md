# RS616 Attempt 001 Payload Operations

- Operations: 15
- Changed: 5
- No change: 0
- Verified: 10
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS615/attempt-001.json` | run=RS615 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C02 state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03 state=in-progress |
| 4 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1 state=in-progress |
| 5 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-R state=done |
| 6 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-G state=in-progress |
| 7 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C03-T1-V state=not-ready |
| 8 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M13-W01-C04 state=not-ready |
| 9 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 10 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 11 | `files.replace-from-staged` | Changed | `tools/dw.tools.math.semantic-registry/SemanticRegistry.cs` | bytes=16845 |
| 12 | `files.replace-from-staged` | Changed | `tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs` | bytes=14418 |
| 13 | `files.replace-from-staged` | Changed | `tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs` | bytes=29353 |
| 14 | `files.replace-from-staged` | Changed | `tests/consumers/m13-semantic-registry/Program.cs` | bytes=13007 |
| 15 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m13-semantic-registry-green-provenance-rs616.md` | bytes=2764 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS615/attempt-001.json`
- Summary: run=RS615 attempt=1 lineage=exact
- After SHA-256: `b2076e131ef306a843a86467be730cb4019e5eb501f2e8c5f8626127710a7fec`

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
- Path: `tools/dw.tools.math.semantic-registry/SemanticRegistry.cs`
- Summary: bytes=16845
- Before SHA-256: `6947885d6d08fc3dfc47590ccbda2366bed22b7269695d9aa9e461d23d47fe98`
- After SHA-256: `1acca27a785d42e32aff7ed2f130a545aae5e679daecaf96490c8c410f15b838`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs`
- Summary: bytes=14418
- Before SHA-256: `983c8f823da1473107e02e79ed4d7042e01eed4c73c20a88b121d547f6df6fef`
- After SHA-256: `9497bf2850976a6137e8e4b5c35fdea835833d3b2eaf688ac82820fa238a097b`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs`
- Summary: bytes=29353
- Before SHA-256: `d6da28337537a61373bbf974224cb4acce5c6661c142313f247bddc1ecfa0458`
- After SHA-256: `760fd5c01de8c54ef17c34ea0ffb0353b4c4cba56dc2c7b2a1cd6045b87cb581`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/consumers/m13-semantic-registry/Program.cs`
- Summary: bytes=13007
- Before SHA-256: `8b2e81aadb7c497b0311719e525293ed88a7062b5e382a7019013eecc0e07377`
- After SHA-256: `3b4511e83b62822c0be042c2255ca07206be037b409df9974253f880e705e3d2`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m13-semantic-registry-green-provenance-rs616.md`
- Summary: bytes=2764
- After SHA-256: `0fc1bbe32477c65a773993245129ab5f18f6e27b26af12ac03699e7ca7ce412f`

