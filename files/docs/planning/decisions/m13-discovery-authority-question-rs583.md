# M13 C01 — Discovery authority question (RS583)

## Question and decision criteria

Which existing M8 Discovery components can be reused unchanged, which need a Math-specific adapter, and which generic responsibilities belong to an upstream owner? Determine whether the pinned protocol remains compatible with current owner evidence before proposing a version change. Keep metadata discovery, capability admission, generation, package delivery, host installation and broker permission distinct. A missing upstream fact is an explicit unknown, not compatibility or incompatibility evidence.

Compare three alternatives: reuse the existing schema, generators and bindings unchanged; add a bounded compatible Math adapter when a concrete gap is observed; or prepare a source-pinned proposal for the appropriate upstream owner for generic contract or introspection changes. Choose only after Observation and Decision. Do not fork shared responsibilities prematurely or execute arbitrary discovered CLR code.

## Finite observation inputs

- Math baseline commit 9a4a8e38747897e2de6f31cbb29b40c61f96d193; docs/discovery/README.md, agent-surface-candidates.json, qualification/GenerateM8DiscoveryManifest.cs, GenerateM8MathSkill.cs, GenerateM8SkillReference.cs, GenerateM8SkillVersion.cs, ExportM8PortableDiscoverySkill.cs and ValidatePortableProtocol.cs under docs/discovery/qualification; tools/dw.tools.math.discovery-bindings/Program.cs; MathCapabilityCatalog.cs in dw.tools.math.composition.
- Canonical and bundled manifest, selected CLR binding ledger and existing skill pages; pinned Decision schema-2 protocol dw.discovery/1.0.0-draft.1, commit 5d3af8580ea984425b314d589def18e031172c2c, thirteen fixtures (2 accept, 11 refuse).
- Four AgentCallable IDs: math.quantity.exact-pipeline.evaluate, math.replay.try-evaluate, math.ir.canonical.encode, math.ir.hash.semantic. No BrokerReady. Historical fingerprints and package identities are separate from current source identities.
- Portable bundle evidence RS281/RS282/RS283 and docs/discovery/qualification/m8-portable-discovery-bundle.md: historical immutable Composition 20260.20261107.1001, IR 20260.20261104.1001 and Quantities 20260.20261102.1001. These are historical qualified private identities, not a request to promote or rebuild.
- Identify the actual dw.discovery/AURA owning repositories and pin accessible source revisions and applicable schemas, fixture provenance and ownership statements. Missing access, missing package metadata or absent owner alignment must be explicitly classified. No external messages or cross-repository writes.

## Independent observation acceptance

Record a finite source roster and identities, the contract/version and ownership comparison, canonical/bundled parity, the four exact capability IDs and binding fingerprints, the historical package archive hash roster from the immutable evidence, and the 13 fixture expected-outcome roster. Independently validate identities and challenge a substituted ID, a changed protocol pin and an escalated permission. Use C# for executable checks, no rebuild of retained packages, no runtime method discovery or invocation, no broad test replay, no publication. Observation must distinguish recorded historical outcomes from independently reproduced observations. No claim of full API coverage; C02 owns safe full metadata introspection and deferred MATH-XR-008 scope.

RS583 activates Question and reconciles canonical lifecycle. Observation and Decision remain not-ready; a subsequent controlled run completes the question against this explicit scope.
