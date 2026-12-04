# M13 C03 — Observe common method attribute accounting gap (RS621)

RS620 was durably delivered at `8c722403335ed98f7296744fd6f52e5d32c35571`: attempt 001, first-pass success, executor 0.1.82, three structural checks and one focused validation, no boundary violations. Exact dw.discovery 20260.20261027.1001 archive/DLL and isolated locked net11 consumer were qualified; all twelve opt-in controls passed. This is not metadata-only extraction or a Math migration.

## Read-only shared owner source observation

At qualified producer handoff `aihallot/dw.tools@cd1e8dc7d889e706bada63c870cc028cdd2283c2`:

- `dw.tools.nuget/src/dw.tools.nuget/inspection/DotNetApiAccountingContract.cs`, blob `9e6e2ee93a2b2f7bd43c0c463410b22b8f66ff74`: method identities and physical rows with owner tokens, typed parameter/nullable attribute facts only.
- `DotNetApiAccountingReader.cs`, blob `f306cfd4bc050e14f4bd6c4915ae6892155cf307`: remaining CustomAttribute rows are excluded with reason attribute-not-in-v1-policy, preserving owner token, not type/constructor arguments.
- `DotNetApiAccountingNullableAttributes.cs`, blob `7636f0c3dfa5b781ee63ce04e00e57097d8333c1`: selected nullable compiler attributes only.
- `DotNetApiAccountingParameterAttributes.cs`, blob `06c8bcaad975a27c51b30bb4d3f7c31a894f4b24`: bounded parameter attributes, not arbitrary method opt-in metadata.

## Local observation

Compose the two existing acquisition probes (RS620 and RS595) in fresh ignored workspaces rather than implementing a third acquisition route. Reuse their exact archives, locked audited restores and package identities. Rebuild the test-owned RS620 synthetic fixture and perform the existing twelve controls in its separate process; no synthetic provider method is invoked. Then use an independent metadata-only consumer, with the exact existing shared provider and verified lock. The BCL oracle is restricted to eight known fixture declarations and the known two-string common attribute constructor. It independently checks five physical attributes, including both overload selection and repeated IDs, three unselected methods, exact attribute assembly scope and argument bytes. It is not a general attribute reader or a production fallback.

The shared route is expected to preserve exact method keys and attribute owner/row tokens under both visibility policies, while excluding all five common attributes from typed projection (ten policy-scoped witnesses). If these observations differ, stop and inspect the real result. No provider fixture or Discovery dependency is loaded by the accounting process. Retain the five C02 semantic restrictions and 2,332 prior witnesses separately; the new fixture observations are not additions to the old production count.

After the durable result, assess an owner-owned additive metadata-only attribute fact contract (exact declaration association, constructor/scope identity, bounded typed arguments, explicit refusals), draft a request if needed, and preserve the outstanding semantic classification obligation. No second generic parser, sibling writes, request transmission, package publication, runtime admission or native C03 closure.
