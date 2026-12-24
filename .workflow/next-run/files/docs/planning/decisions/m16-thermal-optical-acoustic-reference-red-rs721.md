# M16 C04 — Independent thermal, optical and acoustic reference RED (RS721)

RS720 delivered at `a1a6edd19c7e8e0e8fcf01a1f72b8549c890f6a3`, attempt 001, first-pass success, executor 0.1.82. Actual 27/27 Core cases, all six new observation markers, four rehearsed structural checks, no mutation-boundary violations. The observed Core roster is 61 types, Standard 18, and nine selected candidate names remain absent from compiled Core. RED stays in progress.

## Frozen independent corpus

The [reference fixture](../evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json) pins 30 current Git source/proof blobs and ten bibliographic sources consulted on 2026-12-09. Mathematical equations, independently authored synthetic examples and bibliographic references only; no textbook exercises, copied prose, diagrams or external code.

| Family | Reference rows | Proposed model boundary |
| --- | ---: | --- |
| Tagged temperatures | 6 exact | Point/interval distinction and existing explicit temperature catalogue; ordinary below-zero refusal. |
| Multiplicative relations | 15 exact | Constant positive heat capacity, signed sensible heat, reversible isothermal entropy, positive periodic wave speed, supplied nonnegative acoustic power/intensity. |
| Calorimetry and first law | 6 exact | Constant supplied specific heat without phase change; signed heat into system and work by system. |
| Medium index and thin lens | 7 exact | Exact SI vacuum light speed, ordinary n >= 1 phase-speed model; finite real object and signed focal/image distances, thin paraxial lens, no infinite sentinel. |
| Snell refraction | 4 finite | Positive real indices, nonnegative angles from normal in radians, real forward transmitted angle; TIR is not a transmitted ray. |
| Sound intensity level | 6 finite | 10 log10(I/Iref), explicit positive intensity/reference, inverse ratio; not pressure level or dBA. |
| Domain and model witnesses | 27 expected-only refusals | Zero, negative, nonunique, incompatible domain, missing declaration and unsupported regime; no claim that unimplemented law calls refuse today. |

Total 34 exact and ten finite positive rows; 23 dimension/kind rows. Exact rational results concern idealized mathematical models, not measured empirical material properties. The Snell and dB numerical literals were evaluated independently using mpmath at 70 decimal digits and rounded to binary64. Absolute tolerances are 1e-12 for these angles, sines and dB values and 1e-9 for these inverse ratios only. No general accuracy bound, conditioning policy or platform guarantee is claimed.

Reference authorities include the [BIPM SI definition](https://www.bipm.org/en/measurement-units/), OpenStax University Physics Vol. 2 [temperature](https://openstax.org/books/university-physics-volume-2/pages/1-2-thermometers-and-temperature-scales), [calorimetry](https://openstax.org/books/university-physics-volume-2/pages/1-4-heat-transfer-specific-heat-and-calorimetry), [first law](https://openstax.org/books/university-physics-volume-2/pages/3-3-first-law-of-thermodynamics), [entropy](https://openstax.org/books/university-physics-volume-2/pages/4-6-entropy); Vol. 1 [waves](https://openstax.org/books/university-physics-volume-1/pages/16-key-equations) and [sound](https://openstax.org/books/university-physics-volume-1/pages/17-key-equations); Vol. 3 [refraction](https://openstax.org/books/university-physics-volume-3/pages/1-3-refraction), [TIR](https://openstax.org/books/university-physics-volume-3/pages/1-4-total-internal-reflection) and [thin lenses](https://openstax.org/books/university-physics-volume-3/pages/2-4-thin-lenses).

## Execution boundary

Eight new test methods verify dimensions, existing exact tagged catalogue conversions, multiplicative arithmetic, thermal balances, exact optics, finite Snell and sound-level comparisons, and the expected-only refusal/source/reference inventory. Retain all 27 RS720 tests (35 expected). These are reference integrity tests, not production physical-law admission. The existing managed special-function subset has sine, cosine, exponential and natural logarithm but no arcsine entry point; its finite real argument cap is 20. Future model design must explicitly qualify any additional bounded operations or restricted reduction, not silently equate generic BCL evaluation with qualified provider support.

`dotnet test tests/projects/dw.quantities.tests/dw.quantities.tests.csproj --configuration Release --filter "FullyQualifiedName~M16ThermalOpticalAcousticRedTests|FullyQualifiedName~M15ExactConventionalCatalogGreenTests|FullyQualifiedName~M15CatalogVerificationTests|FullyQualifiedName~M15NominalVerificationTests|FullyQualifiedName~M16ThermalOpticalAcousticReferenceRedTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

Four structural checks preserve all prior product and Discovery authority. No production mutation, new provider, unit catalogue, dependency, package or registry admission. After durable delivery, reconcile actual observations and decide bounded exact/finite contract placement, type identities, inverse and refusal policies, numerical resource/conditioning limits and implementation slices. M13 and M15 stay blocked. Stable SDK 11.0.1xx servicing policy retained. Canonical roadmap revision 0.1.400.
