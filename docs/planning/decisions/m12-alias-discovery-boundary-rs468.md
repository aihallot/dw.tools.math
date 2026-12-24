# M12 — Scoped alias Discovery boundary (RS468)

[RS467 result](https://github.com/aihallot/dw.tools.math/commit/58f6c15e8af57946f3f6b24247443333dae33c7f) and [ledger](../../engineering/m12-scientific-aggregate-alias-evidence-rs467.json) qualify two scientific aggregate forwarding entry points with 142 passing tests and preservation of 61 prior exported types. [RS466 evidence](../../engineering/m12-financial-alias-evidence-rs466.json) qualifies the four financial forwarding methods.

The [scoped classification](../../discovery/qualification/m12-developer-facing-alias-disposition-rs468.json) records six new methods as Documented, developer-facing, not AgentCallable or BrokerReady. Existing legacy names remain supported without changing the selected agent binding identities. The new names are CLR entry points, not new Discovery capability IDs or legacy capability IDs. A public symbol, a successful source build, or forwarding parity cannot by itself admit an agent execution contract.

| Developer-facing entry type | Selected methods | Retained implementation |
| --- | --- | --- |
| BoundedFinancialMath64 | Discount, SolveIrr | M6W02C04Contract |
| BoundedDatedFinancialMath64 | DiscountDated, SolveDatedIrr | M6W02C04Boundary64 |
| BoundedScientificAggregate64 | Evaluate | M6W02C03Contract |
| BoundedScientificBoundaryAggregate64 | Evaluate | M6W02C03BoundaryAggregate64 |

Keep the four existing admitted capability IDs and exact canonical and bundled manifest identities unchanged. Reuse the existing manifest generator in check mode, bundled-manifest, strict-binding, bundle-consistency and navigation-chain checks. None of the new or corresponding legacy Scientific entry types is selected in these manifests. No package, skill generation, AURA installation, broker authorization or new exposure is requested. This is scoped structural Discovery consistency only; M13 complete API accounting and independent runtime/package qualification remain separate. Current operational documentation remains open; GREEN is not closed.
