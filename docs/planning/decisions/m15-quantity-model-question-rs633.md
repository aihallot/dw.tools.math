# M15 C01 — Quantity semantics and source inventory question (RS633)

RS632 delivered at `11fcba21355ddb293ccee3bb74e26f2f3e912dbe`, attempt 001, first-pass success, executor 0.1.82. The owner-approved canonical replan 0.1.313 suspended M13 VERIFY, retained all six domain Discovery gates and made this Question the sole ready leaf. RS633 activates its existing five-node hierarchy, updates canonical status to in_progress and pins the question. No completion, implementation or provider selection is asserted. M13 remains blocked on MATH-XR-009.

## Question and existing responsibility

How can Math provide compiler-checked quantities and explicitly qualified runtime conversion without creating a second arithmetic engine, conflating dimensions with quantity kinds or breaking existing exact consumers?

- `ExactRational` supplies normalized exact BigInteger arithmetic. `Quantity` carries a value and eight-exponent `DimensionVector`; its TryAdd checks dimensional equality only. This legacy contract is not a kind-aware physical algebra and is not retroactively made one.
- `UnitDefinition` carries ID, symbol, system, dimension, exact scale and offset; its transform enum currently distinguishes Linear and AbsoluteTemperature, not general logarithmic transforms. `TemperatureMeasurement` already distinguishes absolute temperature and interval and rejects invalid affine arithmetic.
- `PureUnitConverter` handles exact source/base/target conversion with compatibility checks; tagged temperature has a separate route. `ExplicitProfileExpressionUnitResolver` retains caller-selected profile and refuses ambiguity. `ExpressionParser` retains temperature semantics and explicit finite budgets.
- Existing historical evidence records separate catalogues: 14 strict entries, 58 inherited entries and six electrochemical profile entries. These are historical counts, not a new local inventory result or 78 unique units. Preserve profile IDs, versions, scales and ambiguities; compare current actual rosters before admission.
- Core package has no package reference; the standard catalogue references the core and expression projects. The current test project already references these components. No new project or external dependency is justified by the Question.

## Bounded alternatives for Observation

1. Keep the existing dynamic exact core; add nominal strongly typed value wrappers and explicit operation signatures. Assess whether this permits natural expressions such as voltage = resistance * current without duplicating conversion or arithmetic. Preserve unit/kind policy and exact representation.
2. Consider a generic kind-tagged exact value with generated nominal operators or typed facades. C# constraints alone do not prove a dimension/kind result; compare hand-authored versus deterministic generation, compile-positive/negative fixtures, generic/default-value safety and API/IR/JSON compatibility.
3. Assess existing external catalog/quantity tooling as a bounded data source or adapter, not as the owner of public Math types. UnitsNet is a research candidate only; pin source/package, version, rights, representation, build/AOT/interop and approximation limits before considering reuse. Do not select or restore it in this run.

BIPM SI Brochure and UCUM are candidate normative references for the later finite catalog comparison. Pin the applicable edition/version, exact source location, rights and mapping limitations before using external definitions. Distinguish SI quantity kind/dimension/unit authority from UCUM machine-readable unit coding; do not treat a unit code or equal exponent vector as semantic equivalence. No external edition, catalogue import or provider availability is certified here. Inherited source rights remain scoped to the retained owner attestation, not a general external redistribution grant.

## Independent decision criteria and finite oracle corpus (expected, not newly executed)

| Case | Expected decision criterion |
| --- | --- |
| Energy versus torque | Both use L^2 M T^-2; addition/substitution is not automatically admitted by equal exponents. Preserve distinct kind; existing dynamic equality is not an error by itself. |
| Frequency versus activity | Both use T^-1; Hz and Bq need distinct kind semantics and explicit context. |
| Plane angle versus scalar | Both have zero SI base exponents; preserve angle semantics rather than infer an interchangeable scalar. No exact rational radian/degree conversion claim involving pi. |
| Absolute temperature versus interval | 0 degrees Celsius = 273.15 K absolute; interval 10 degrees Celsius = 10 K; 9 Fahrenheit degrees of interval = 5 K. Absolute + absolute and interval - absolute refuse. Reuse tagged temperature contract. |
| Electrical law | 3 ohm * 2 ampere = 6 volt exactly; 6 volt * 2 ampere = 12 watt exactly. Wrong kind/dimension must fail at the appropriate static or explicit runtime boundary; zero denominator refuses. |
| Exact unit conversion | 1 inch = 127/5000 metre; 1/2 mol/L = 500 mol/m^3 with explicit definitions; no silent binary64 conversion or default system. |
| Logarithmic unit | Require explicit log/reference/domain and precision policy; existing Linear/AbsoluteTemperature must not be used to fake a log conversion. Until independently qualified, refuse. |
| Profile ambiguity | A bare cup token may resolve differently across admitted systems. Require explicit selection; retain old IDs and ambiguity behavior. |
| Dynamic bridge/default value | Require a qualified kind source; dimension equality alone cannot recover lost kind. Reject invalid or ambiguous inputs; do not permit default-value state to smuggle an invalid kind. |
| Budget and loss | Preserve historical exact, rounding, overflow, replay and numerical bounds. Explicit approximate conversion only, with policy and evidence; no universal error or uncertainty claim. |

Expected compile-time negatives and result type fixtures belong to C03; no artificial compile-time test of an API that does not yet exist. Observation must record current dynamic behavior versus intended kind-aware boundary, not turn existing supported behavior into a failing historical regression.

## Pinned repository corpus

All rows below identify exact Git blobs at the RS632 result commit. Recheck the retained source/evidence delta locally. Historical evidence is not a fresh provider or scientific qualification.

| Repository path | Git blob |
| --- | --- |
| `src/projects/dw.quantities/ExactRational.cs` | `fc9161f534bef09e8796c6fb1ae49e1a8c3b4b7c` |
| `src/projects/dw.quantities/Quantity.cs` | `d5c1db65ac480e2ba278db6473fe1d980f3e7257` |
| `src/projects/dw.quantities/DimensionVector.cs` | `4bc57f20ec00e8c0850045c0d167ba5bcb6f0a44` |
| `src/projects/dw.quantities/UnitDefinition.cs` | `7a56b442eb961d035ef67ea6b681c0d3953c0d71` |
| `src/projects/dw.quantities.standard/PureUnitConverter.cs` | `43495768c13ae68f7f1a0d38aa8cd72b849c98d7` |
| `src/projects/dw.quantities.standard/InheritedStandardUnitCatalog.cs` | `96b2d9a6639791b8c409c10beaa457a195e62dbd` |
| `src/projects/dw.quantities.standard/StandardUnitCatalog.cs` | `f6c7c393026f353992dc03fe5ecef64834e1b290` |
| `src/projects/dw.quantities.standard/ElectrochemicalUnitProfile.cs` | `396f5fec6730f0d35e1e8482b9056aa7bbdf8c5e` |
| `src/projects/dw.quantities.standard/ExplicitProfileExpressionUnitResolver.cs` | `3f7788466e135bf69a7c0b74e4d0fd2a726c288f` |
| `src/projects/dw.quantities.standard/StandardExpressionUnitResolver.cs` | `b78b9cfed202bc53ed57927928dfe96bb2e92cef` |
| `src/projects/dw.quantities.expression/ExpressionParser.cs` | `d9dde0c689a4ea87c0096244afac9ae9e4b521c2` |
| `src/projects/dw.quantities/dw.quantities.csproj` | `710e20698b91593e49002cb01160949662b717e4` |
| `src/projects/dw.quantities.standard/dw.quantities.standard.csproj` | `78ca410f37f38101a735d88a6eca5115537d0909` |
| `tests/projects/dw.quantities.tests/dw.quantities.tests.csproj` | `5154899d8b962a637366876359d5464b83f50144` |
| `tests/projects/dw.quantities.tests/ElectrochemicalUnitProfileTests.cs` | `4af8c60193754f52e10efbce26306f4ac9c18af7` |
| `tests/projects/dw.quantities.tests/M1W01C03Tests.cs` | `f2670c91f7489af561d8626aefe2a2f1a6879d54` |
| `tests/projects/dw.quantities.tests/M1W02C02Tests.cs` | `ac5820af75406c1b21c48abd3f154e6e5c4f9e2f` |
| `docs/distribution/electrochemical-unit-profile-source-qualified.json` | `30c78f10a601592eb3aaf83c738bdbbc779cdc00` |
| `docs/planning/evidence/M1-W02-C01-source-parity-qualified.json` | `f6c4db3b5618502ad6bfd947ab85836afc729da2` |
| `docs/planning/evidence/M1-W01-C03-boundary-qualified.json` | `5b650de692f42c89114fc1f35b0f855b1046cfd1` |
| `docs/planning/evidence/M0-W02-C01-owner-rights-attestation.json` | `6ee2f208ce78c68d9e7b67fe07cf19e0ee697d38` |
| `docs/engineering/m12-quantities-compatibility-evidence-rs459.json` | `b84d2b486d350d2b7773b40d5a684bdffb7827d4` |

Replay the existing audited locked electrochemical source test filter, expected twelve tests from prior evidence. The test is a regression baseline, not a complete M15 acceptance oracle. Scope: one existing test project and one filter; no full suite, feed write, pack, publication, sibling change or new public API. If the pinned source or baseline fails, correct the same run rather than broadening the test profile.

Next: after durable activation and baseline receipt, complete the Question only against the pinned criteria and ready Observation. The Observation will pin actual catalogue comparisons and qualified alternatives before an ADR; the existing Discovery and final M20 gates remain intact.
