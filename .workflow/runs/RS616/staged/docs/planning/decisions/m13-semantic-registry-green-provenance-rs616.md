# M13 C03 GREEN — preserve historical semantic provenance (RS616)

RS615 was delivered at `f0302b3367ef67ba2f8b773a4c80c19ef7efc7e9`: attempt 001, first-pass success, five structural validations, two focused validations and zero boundary violations. All 31 core controls and all 27 original RED contract cases passed. The nine accepted gaps from the frozen legacy generator have explicit outcomes in the new internal implementation.

## Remaining representation gap

The nine normalized categories and exact declaration keys are not a substitute for the twenty source-backed or explicitly unavailable RS612 fact dispositions and the retained technical parameter observations. The first implementation preserved these in the input authority, but its output rows did not retain every original fact, signature byte witness, source reference or parameter-name/default observation. RS616 adds a detached immutable historical provenance record to the existing internal row. It distinguishes documentary observations from the effective normalized facts. The historical fingerprint is checked against its own canonical signature; the separate C02 key and signature bytes are retained, not decoded or requalified.

The legacy adapter checks structural consistency of the supplied provenance (bounded fields, parameter cardinality, name drift, optional defaults and explicit fact states) and delegates resolution of its source and authority references to the existing normalizer. It attaches evidence only after whole-batch acceptance; unresolved normalized unit/domain facts cannot be upgraded by the retained documentary record. The original authority remains independently pinned by the RS612 verifier. This is not a new source-authenticity proof, CLR parser, neutral protocol, or runtime authorization check.

The independent consumer must retain all four historical rows, 20 assertions (14 known, 4 not-applicable, 2 unresolved), seven parameter observations, one distinct Encode node/root drift (two visibility observations in C02), and two optional parameters. It exercises ten negative provenance controls, input permutation determinism and an unresolved-fact non-escalation case. Both previous core and original adapter fixture suites remain mandatory. No source truth is inferred from old text and no scientific fact, capability or runtime permission is newly admitted.

The GREEN frontier remains open until the delivered result is independently reviewed. C04 owns typed schema and binding qualification. No public API, package, production dependency, manifest generation, sibling mutation or invocation.

Local provenance check: `dotnet run --project tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj --configuration Release -- --provenance`.
