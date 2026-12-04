# M13 C03 — Exact seed declaration dispositions (RS624)

RS623 delivered at `bc4a7eb232acc908b1e8671ab74437f3bf11cfc8`, attempt 001, first-pass success, executor 0.1.82. The bounded 5,103 policy observations include eight historical-only and 5,095 pending rows; omission, duplicate identity, cross-policy drift, historical drift and reverse-order controls passed. Retained frontier SHA-256 `a8e76ffc86df6e0a43c08219cf576fdda00044e21d4a9583171a686ee04d9bad`.

## Explicit source-backed scope

Bind the seven already-recorded nonselected seed entries (RS610/RS612) to exact physical declarations in the unchanged RS605 projection. Source review at the retained source revision identified these ten unique public static declarations:

| Owner | Members | Disposition |
| --- | --- | --- |
| MathCapabilityCatalog | Discover(), Find(string?) | documented-only |
| ExactPipelineStep | Start(ExactRational, UnitDefinition), Convert(UnitDefinition), Divide(ExactRational, UnitDefinition), Add(ExactRational, UnitDefinition) | documented-only |
| NumericalMatrixTransport | ToApproximateIr(FiniteMatrix64), FromApproximateIr(IrMatrix) | excluded |
| FiniteMatrix64 | Create(int, int, IEnumerable<double>) | excluded |
| SparseMatrix64 | Create(int, int, IEnumerable<SparseEntry64>) | excluded |

These are explicit historical nonselection decisions, not mathematical judgments derived from method names. Each reviewed source signature is pinned through the RS604 source snapshot, each fully qualified top-level owner must be unique, and the same-named method roster must be singular in each policy. An unexpected overload is refused, not silently selected. Require public/static/non-generic flags and exact declared parameter names/order; preserve raw signature, canonical key, owner and physical tokens and binary provenance from the independently qualified projection, without decoding another CLR signature. Reconcile the exact identity against the previous frontier and preserve all other rows. Record the source, seed reason, exact key and policy witnesses in the overlay. This does not claim general source-to-CLR signature equivalence beyond the pinned, uniquely reviewed declarations.

Expected result: 20 newly classified policy observations (12 documented-only and eight excluded); eight historical-only and 5,075 pending unchanged in meaning, three deferred operations still unbound. The ten declarations are not new capabilities or permissions. Do not bind deferred Multiply/Dot/Solve by name; their own disposition requires separate review. Preserve all historical manifests and public API.

The local focused observation emits a digest-bound artifact under ignored build artifacts and exact row markers. Negative controls: missing/duplicate declaration, wrong owner, parameter roster drift; reverse input produces identical output. No publication, invocation, new provider dependency, new metadata parser, or sibling write. C03 VERIFY remains in progress and C04 remains not-ready; MATH-XR-009 is still an independent owner dependency.

## Attempt 001 correction — C# local declaration space

[Durable allocated failure evidence](https://github.com/aihallot/dw.tools.math/commit/9019c7dd2cedbbe24850b79b25af5d40f417ceb6) records CS0136 at line 105 in the focused consumer: the source-loop variable `path` conflicts with the later top-level artifact path. Payload execution succeeded, three preparation-safe checks were reused, and both retained mutation paths were inside the declared boundary. Rename the source loop variable to `reviewedSourcePath` and the output variable to `outputArtifactPath`, with all corresponding references. Static review of the remaining top-level and nested local declarations found no additional collision of that form. Preserve the same run, existing payload, declared validations, all controls and expected classification counts; no scientific or metadata qualification is inferred from this correction. Compilation and actual observations remain operator-local.
