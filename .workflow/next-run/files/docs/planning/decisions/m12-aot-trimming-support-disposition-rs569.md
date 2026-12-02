# M12 C04 GREEN — bounded AOT and trimming support disposition (RS569)

## Decision

Retain the production baseline unchanged. Do not set IsAotCompatible, IsTrimmable, or assembly-wide compatibility metadata; do not suppress diagnostics or add speculative preservation annotations. The supported evidence is a bounded source-consumer observation on win-x64 with SDK 11.0.100 and net11.0, not a package-wide compatibility guarantee. Single-file analyzer observation is not a single-file deployment qualification.

RS563 and RS565 independently verified two selected source graphs in managed, trimmed and Native AOT execution (six successful observations; twelve negative controls). RS568 independently authenticated four analyzer builds, 46 inputs, 14 commands, 16 post-locked-restore lock snapshots and ten negative controls. The recorded build logs had no diagnostic IDs matching the recorded pattern. This is not a trace of evaluated MSBuild properties or proof of compiler provenance. RS562 final lock hashes remain unrecorded; RS565 authenticated fifteen per-mode lockfiles. Do not replay these already verified experiments for this decision.

## Package and API disposition

| Package | Direct project dependency | Observed scope |
| --- | --- | --- |
| dw.quantities | none | Selected exact quantity/rational operations; analyzer build |
| dw.tools.math.ir | dw.quantities | Selected typed IR, canonical JSON and refusal paths; analyzer build |
| dw.tools.math.codecs | dw.tools.math.ir | Selected codecs, interop and refusal paths; analyzer build |
| dw.tools.math.statistics | dw.quantities | Selected portable random and checkpoint paths; analyzer build |

All four source projects are packable; their committed net11.0 locks contain only project dependencies, not external package dependencies. Codecs transitively reaches Quantities. Packaged dependency metadata, final archives, resolution from a feed and package-consumer trimming/AOT remain unqualified by these source observations. No package is published or promoted. The retained source-generated IR JSON context removes reliance on reflection-based serialization for the admitted encode path; it does not establish coverage of arbitrary dynamic types or all public paths. XML reader/LINQ-to-XML codec paths and the wider statistics/quantity surface are not universally qualified by fixture reachability. Existing public API contracts and Discovery remain unchanged; this decision does not certify their parity.

## Future admission and C04 continuation

Before advertising package-level compatibility or enabling metadata, require exact package graph and archive identity, a package-consumer fixture covering the intended API scope, evaluated analyzer settings and reviewed diagnostic dispositions, and explicit target/runtime/platform boundaries. Add only justified targeted annotations with regression coverage; do not introduce blanket suppressions. Other RIDs, deployment configurations and arbitrary APIs are unqualified, not demonstrated failures. No immediate production change is justified by the retained evidence.

Continue GREEN with differential certification of the modernized baseline, historical fragile regressions first, then the required broad boundary validation. Compare retained performance evidence without repeating independently verified measurements; certify source/package identity and public compatibility, and verify Discovery. Preserve the distinction between historical measurements and guarantees. GREEN remains in progress.
