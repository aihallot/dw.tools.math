# M16 C03 — Independent electrical and circuit reference RED (RS702)

RS701 delivered at `d98e17cfbec4d2bf9954ba9ecc5b68c9266d64ba`, attempt 001, first-pass success, executor 0.1.82. The [receipt](../../../.aura/workflow/reports/RS701/attempt-001.json) and [preparation proof](../../../.workflow/runs/RS701/preparation-proof.json) attest 33/33 focused cases, six observation markers and four structural checks without mutation-boundary violations. The compiled Core roster has 47 public types; ten selected electrical candidate names are absent in that assembly only.

## Independent reference basis

Consulted on 2026-12-08: Ling, Moebs and Sanny, *University Physics Volume 2*, OpenStax, first publication 2016-10-06; the current online chapter equation summaries, and NIST SP 811 (2008), coherent SI dimensions. The [expected-only oracle ledger](../evidence/m16-electrical-reference-oracles-rs702.json) retains edition, chapter and URL:

- [field-force](https://openstax.org/books/university-physics-volume-2/pages/5-key-equations) — Chapter 5 key equations; Signed collinear force and charge in a declared electric field.
- [electric-flux](https://openstax.org/books/university-physics-volume-2/pages/6-key-equations) — Chapter 6 key equations; Uniform field normal to an oriented surface.
- [potential](https://openstax.org/books/university-physics-volume-2/pages/7-key-equations) — Chapter 7 key equations; Potential difference, field orientation and energy transfer.
- [capacitor](https://openstax.org/books/university-physics-volume-2/pages/8-key-equations) — Chapter 8 key equations; Linear capacitor charge and stored energy.
- [dc](https://openstax.org/books/university-physics-volume-2/pages/9-key-equations) — Chapter 9 key equations; Current, ohmic relation and electric power.
- [circuits-rc](https://openstax.org/books/university-physics-volume-2/pages/10-key-equations) — Chapter 10 key equations; Series/parallel resistance and first-order RC response.
- [induction](https://openstax.org/books/university-physics-volume-2/pages/13-key-equations) — Chapter 13 key equations; Oriented magnetic flux and signed induced emf.
- [inductance-rlc](https://openstax.org/books/university-physics-volume-2/pages/14-key-equations) — Chapter 14 key equations; Flux linkage, inductor energy and free damped RLC response.
- [ac](https://openstax.org/books/university-physics-volume-2/pages/15-key-equations) — Chapter 15 key equations; Sinusoidal steady state, reactance, impedance and angular frequency.
- [si](https://www.nist.gov/pml/special-publication-811/nist-guide-si-chapter-4-two-classes-si-units-and-si-prefixes) — Tables 3 and 4; Coherent derived dimensions, not current defining constants.

All numerical examples are newly constructed synthetic controls and mathematical identities. No textbook prose, figures, exercises or provider code are copied; the references are bibliographic and no reuse or publication rights are asserted. NIST is used for coherent dimensions, not defining-constant authority.

## Candidate boundaries and reference corpus

Freeze 23 semantic/dimensional rows, 12 multiplicative families with 26 literal exact tuples, 13 additional exact controls for pairs, dissipation, stored energy and induction, four exact AC component/magnitude rows, 5 finite transient response rows, and 25 prospective refusals. These are expected-only model boundaries, not selected public API signatures or actual new-law refusal evidence.

- Preserve existing nominal electrical types and unqualified dynamic/nominal distinction. Signed electrical power differs from nonnegative resistive dissipation; ideal short resistance zero does not admit a zero-divisor inverse. Pair-only series/parallel controls do not solve arbitrary topology or represent open circuits by infinity.
- Charge is signed, positive linear C and L are selected model inputs, stored energy is nonnegative and does not identify the sign of a component. Distinguish signed electric field/flux, magnetic field normal component, surface flux and flux linkage; average induced emf has the opposite sign of the linked-flux rate. No general field integration, nonlinear component or implicit frame/orientation inference.
- AC uses a declared exp(+j omega t) phasor convention, positive angular frequency in rad/s and positive C/L. Cycle frequency and angular frequency are distinct despite equal dimensions. Exact rational components and rational-square magnitude recognition do not imply exact magnitude or phase for every input; no implicit Hz, RMS or peak conversion.
- RC constant-source response and free underdamped series RLC response are finite approximate comparison controls, not exact transcendental laws. The initial proposed underdamped slice refuses critical and overdamped regimes; assess those regimes explicitly in the subsequent design without deleting the accepted bounded RC/RLC deliverable. The frozen absolute tolerance applies to these five moderate synthetic rows only, not a general certified error bound.

## Reuse and local qualification

The ledger pins 26 actual selected source blobs. Existing ExactRational, ExactRationalBudget and ExactSquareRoot, nominal bridges, explicit unit snapshots and Scientific exact helper remain the reusable authorities. The managed BCL special-function contracts already provide finite approximate exponential and trigonometric evaluations with typed status, radians and no guaranteed error bound; finite complex signal kernels and separate Analysis bounded ODE contracts are comparison candidates, not a reason to introduce a new Scientific-to-Analysis dependency or second numerical provider. Preserve the existing graph and inspect actual compiled Scientific roster before choosing architecture.

Six new test-only methods in `tests/projects/dw.quantities.tests/M16ElectricalReferenceRedTests.cs` validate dimensions, exact tuple arithmetic, additional DC/field controls, exact AC components/root boundary, finite RC/RLC reference consistency and prospective refusal/reference integrity. The finite checks use test-only BCL analytic formulas and frozen numeric literals, not a production circuit solver. Retain all 33 RS701 cases; 39 expected. Actual results remain pending. No new type, provider, catalogue identity, registry enrollment, publication or sibling mutation. RED remains open for measured reference results and a finite model/type/placement decision. M13 and M15 stay blocked. Canonical roadmap revision 0.1.381.

## Attempt 001 correction — MSTest assertion argument naming

[Durable allocated failure evidence](https://github.com/aihallot/dw.tools.math/commit/eaf496fc44a3409851d246df0bcdb297ce27ad60) reports MSTEST0017 in the focused test project at line 92. The payload succeeded, four preparation-safe structural checks were reused and all eight retained mutation paths stayed within the declared boundary. The focused test project did not compile; no new test execution result was acquired.

Read the frozen JSON parallel-resistance value into `expectedParallel` and name the independently calculated scalar result `actualParallel`. Pass them in that order. This removes the misleading local variable name without reversing the scientific oracle, changing its numeric expectations, relaxing any assertion or disabling the analyzer. The same six integrity methods, 33 retained cases, corpus, product scope, payload, contribution, validation command, production sources and gates remain unchanged. Preserve the selected run and exact local correction provenance; no successor, publication or GitHub execution.
