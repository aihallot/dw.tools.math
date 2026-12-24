# RS551 Attempt 001 Payload Operations

- Operations: 8
- Changed: 4
- No change: 0
- Verified: 4
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS550/attempt-001.json` | run=RS550 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C03-T1-G state=in-progress |
| 3 | `require.json-value-equals` | Verified | `docs/planning/backlog.json` | pointer=/plan_version |
| 4 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 5 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs` | bytes=7438 |
| 6 | `files.replace-from-staged` | Changed | `src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs` | bytes=2951 |
| 7 | `files.replace-from-staged` | Changed | `tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs` | bytes=3739 |
| 8 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-direct-generated-json-admission-rs551.md` | bytes=1080 |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS550/attempt-001.json`
- Summary: run=RS550 attempt=1 lineage=exact
- After SHA-256: `5b93992fb15108ccdbb3d832c073c81b6e6012e1a0a269283cae33944e18404b`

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
- Path: `src/projects/dw.tools.math.ir/IrCanonicalJsonCodec.cs`
- Summary: bytes=7438
- Before SHA-256: `e82f19e9631bac5b862a2327c65342d67ae242fc770f3b1655ba2d4764e898f2`
- After SHA-256: `761e3bf369ff97859a2472c98651087ecf957f859c5e3792eb490b709ce3e654`

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `src/projects/dw.tools.math.ir/IrCanonicalJsonWire.cs`
- Summary: bytes=2951
- After SHA-256: `c2dfd78a40ef04ea3917749a0844fd4635aa3bf7627eddd51e254ff7e4c5082f`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `tests/projects/dw.tools.math.ir.tests/M12DirectGeneratedJsonTests.cs`
- Summary: bytes=3739
- After SHA-256: `d4b58b212c0247544283fa5fbd663efa4cde05d3d9d841b7c174fc5e47d529a7`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-direct-generated-json-admission-rs551.md`
- Summary: bytes=1080
- After SHA-256: `822cd394310d1b2eef5975083e6bd1c6f3e37066b4e3cc091c34e7327a449cab`

