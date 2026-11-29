# RS486 Attempt 001 Payload Operations

- Operations: 17
- Changed: 12
- No change: 0
- Verified: 5
- Artifacts: 0

| # | Operation | Status | Path | Summary |
|---:|---|---|---|---|
| 1 | `workflow.require-prior-success` | Verified | `.aura/workflow/reports/RS485/attempt-001.json` | run=RS485 attempt=1 lineage=exact |
| 2 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C01-T1-R state=done |
| 3 | `project-plan.require-node-state` | Verified | `.aura/workflow/plan/project.json` | node=M12-W02-C01-T1-G state=in-progress |
| 4 | `require.json-value-baseline-or-target` | Verified | `docs/planning/backlog.json` | pointer=/plan_version state=baseline |
| 5 | `require.json-value-equals` | Verified | `docs/workflow/manifest.json` | pointer=/guidanceVersion |
| 6 | `files.replace-from-staged` | Changed | `README.md` | bytes=13327 |
| 7 | `files.replace-from-staged` | Changed | `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs` | bytes=67823 |
| 8 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9AssessaPublishedHandoff.cs` | bytes=5241 |
| 9 | `files.replace-from-staged` | Changed | `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs` | bytes=3343 |
| 10 | `files.replace-from-staged` | Changed | `docs/planning/ValidateAssessaM9Admission.cs` | bytes=43404 |
| 11 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM10MigrationAdmission.cs` | bytes=97584 |
| 12 | `files.replace-from-staged` | Changed | `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs` | bytes=61444 |
| 13 | `files.replace-from-staged` | Changed | `docs/planning/ValidateMath20Admission.cs` | bytes=275971 |
| 14 | `files.replace-from-staged` | Changed | `docs/planning/decisions/m12-binary64-decode-experiment-rs486.md` | bytes=2374 |
| 15 | `files.replace-from-staged` | Changed | `docs/engineering/ProbeM12Binary64Decode.cs` | bytes=22309 |
| 16 | `files.replace-from-staged` | Changed | `docs/engineering/fixtures/M12Binary64DecodeCorpus.cs` | bytes=1858 |
| 17 | `json.edit-object` | Changed | `docs/planning/backlog.json` | semantic object updated |

## 1. `workflow.require-prior-success`

- Status: `Verified`
- Path: `.aura/workflow/reports/RS485/attempt-001.json`
- Summary: run=RS485 attempt=1 lineage=exact
- After SHA-256: `d926b73a06af718c0ec74e0a2e842138b890d61f8c38743d16b9fcb6ac23e851`

## 2. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C01-T1-R state=done
- After SHA-256: `8ae6b6515e40889bc6e9bdd7540d035e12abe35c66642ee8221ed5e31ed6a253`

## 3. `project-plan.require-node-state`

- Status: `Verified`
- Path: `.aura/workflow/plan/project.json`
- Summary: node=M12-W02-C01-T1-G state=in-progress
- After SHA-256: `8ae6b6515e40889bc6e9bdd7540d035e12abe35c66642ee8221ed5e31ed6a253`

## 4. `require.json-value-baseline-or-target`

- Status: `Verified`
- Path: `docs/planning/backlog.json`
- Summary: pointer=/plan_version state=baseline

## 5. `require.json-value-equals`

- Status: `Verified`
- Path: `docs/workflow/manifest.json`
- Summary: pointer=/guidanceVersion

## 6. `files.replace-from-staged`

- Status: `Changed`
- Path: `README.md`
- Summary: bytes=13327
- Before SHA-256: `66e5050c89f1f7280ef984ce5d53a7593e786ffd4c88ba3cdb34c3e7b3bc9a98`
- After SHA-256: `72fd272b69f7bac5d195d9d697d3bd4057b07312960880d1eb80f4a5eb701a67`

## 7. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/discovery/qualification/ValidateM8W01EvidenceFrontier.cs`
- Summary: bytes=67823
- Before SHA-256: `b620c56925df41da6741b92fd24f2f3de13461edbb2b4d25b53487c341f258e3`
- After SHA-256: `e92b698de50e7dff313c1c5590f3f54756207ba2c3ccbee1deb76a59291c8baf`

## 8. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9AssessaPublishedHandoff.cs`
- Summary: bytes=5241
- Before SHA-256: `ddd318f74748c46beddbecda3048762d1c177024f5e0e0e1eb03040fa5544f8f`
- After SHA-256: `5769064ae01ae228cc93909e7be6755cb1189be5cf35c9f73cc17974201c91ca`

## 9. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ValidateM9RequestDeliveryReconciliation.cs`
- Summary: bytes=3343
- Before SHA-256: `d487ba2ce44d37fae18e28271fc3550c85f9aa33d870b68f06c8875bd570957e`
- After SHA-256: `a039f0e287e7ef5a0f9ba781de641072f5eaa63fc5930520fa5c5c123e8269d2`

## 10. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateAssessaM9Admission.cs`
- Summary: bytes=43404
- Before SHA-256: `00b7723cd5c90bb3bada58385fd2e47a4668e87af9582a24b9c9f7a6b8c3eab3`
- After SHA-256: `4585ace283c7081a62831f0a1ec0a5ce8aecd7a32193b9be105d0500c9de4571`

## 11. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM10MigrationAdmission.cs`
- Summary: bytes=97584
- Before SHA-256: `6f8d0e1e22c2601e7f379c0b7655e039ff3eb585a66cbfe27711daf8d951d6e8`
- After SHA-256: `2252d5cb0f8dbc6344c3fde3c6c48d0f0015fc5b387df590734b88c20c9af706`

## 12. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateM11NumericSubsidiarityAdmission.cs`
- Summary: bytes=61444
- Before SHA-256: `9b90106f18f6da422c45cf11992aff40502a5f1624eb17614662c028e258bd2b`
- After SHA-256: `82a4e42cc3dfc78668c58106850d24f172f26b9fbc9ea3e1846c25b82af1c50d`

## 13. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/ValidateMath20Admission.cs`
- Summary: bytes=275971
- Before SHA-256: `71c9138e32dd29b083274a39cc17ed27434b6f7309e3c350efcddef1399b8f56`
- After SHA-256: `ed3a02e32514390924d8d94d86b5c2d9142c413daac07817f8b03a9778e22ad0`

## 14. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/planning/decisions/m12-binary64-decode-experiment-rs486.md`
- Summary: bytes=2374
- After SHA-256: `aceefab41589b53a25abae0554fa1fada1d7661ff6b99fbc3cb9457425a7fc26`

## 15. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/ProbeM12Binary64Decode.cs`
- Summary: bytes=22309
- After SHA-256: `6f31c62cfab598e793fd978f753b1d060545decb8ae69b523574ba2427e96b06`

## 16. `files.replace-from-staged`

- Status: `Changed`
- Path: `docs/engineering/fixtures/M12Binary64DecodeCorpus.cs`
- Summary: bytes=1858
- After SHA-256: `e16b157aca49e5a1efb2c3cde6b19515f408288eb3b4fe39061d0474f980486b`

## 17. `json.edit-object`

- Status: `Changed`
- Path: `docs/planning/backlog.json`
- Summary: semantic object updated
- Before SHA-256: `8c2aa2de18ba35a5380064e89dd47292b974ec5250b2d5ee036b72226457de3c`
- After SHA-256: `2c065f47c73363f2c15d8e6a021c84ca9a126903ea37ea09977d0b296821b4fb`

