# M16 C03 — Freeze bounded finite transient response contracts (RS708)

RS707 delivered at `e573b0e80d700bb6c45696bc27b2e725199cb703`, attempt 001, first-pass success, executor 0.1.82. The [durable receipt](../../../.aura/workflow/reports/RS707/attempt-001.json) records 62/62 Core and 46/46 Scientific cases, four structural checks and no boundary violations. All four exact electrical GREEN slices remain accepted. This run selects the finite numerical boundary and observes the reusable substrate; it does not add a production API or complete GREEN.

## Reuse and placement decision

The existing Scientific project references only dw.quantities. Numerics owns a correctly rounded general RationalBinary64Conversion.TryConvert with a 4096-bit policy and explicit rounding status; it references IR and is not an existing Scientific dependency. Do not copy its rounding algorithm, introduce a project edge, or move its public API in this slice. Core ExactBinaryNumber.FromDouble is an exact decoder, not a forward converter. Select a deliberately narrower conversion for this response model: admit only normalized numerator magnitude and positive denominator each at most 53 bits, cast these exactly representable integers to double, and divide once under binary64 round-to-nearest. This is a restricted forward admission using standard arithmetic, not a second general conversion kernel or a promise of an exact rational result. If future requirements need general rational admission, review an extraction/reuse architecture preserving the existing Numerics API and independently qualify it before widening.

Use the existing Scientific BoundedSpecialFunctions64.EvaluateReal for exp, sin and cos, default policy with maximum real argument magnitude 20. Use BCL square root only for a strictly positive admitted approximate squared angular frequency; no new provider, no dependency on Analysis or Numerics. Preserve existing exact laws and the shared 4096-bit exact physical-law arithmetic. No production source, graph, version, lock, registry or Discovery changes in RS708.

Pinned source and fixture observations at the RS707 result tree:

| Path | Git blob |
| --- | --- |
| `docs/planning/evidence/m16-electrical-reference-oracles-rs702.json` | `88559ef801c1ae0c5b46a39598b245a03b9d1eb5` |
| `src/projects/dw.tools.math.numerics/RationalBinary64Conversion.cs` | `bf6a99ba6dab823cd3370a517c9d965ba04cc826` |
| `src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs` | `639bac31ec338b210f612acf9ec9931b4a8c1e90` |
| `src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs` | `d6abbdb8bcb8f6f0feb27bd0bc8befbf21ffdea7` |
| `src/projects/dw.quantities/ExactBinaryNumber.cs` | `bf69261ea8b612ef4b7d077121f3a6742e31e0b5` |
| `src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj` | `468ee07d8747655bd32e21f93f4cf1ce223a43da` |
| `src/projects/dw.tools.math.numerics/dw.tools.math.numerics.csproj` | `0df7bc2cabba17d742660c83f344a5e664e0aa26` |
| `src/projects/dw.tools.math.scientific/ExactPhysicalLawArithmetic.cs` | `ed49cd7a1295a2f36a0638ef0d7071751f18c859` |

## Selected public surface for subsequent implementation

Three public types in the existing Scientific assembly, no new Core type:

- FiniteElectricalResponseStatus64: Success=1, InvalidInput=2, UnsupportedRegime=3, ResourceLimit=4, ConversionRefused=5, OutsideQualifiedRange=6, NonFiniteResult=7, BackendRefused=8, Cancelled=9.
- FiniteElectricalResponse64: sealed immutable result with internal construction; read-only Status, nullable double ChargeCoulombs and CurrentAmperes, string RuleId, string ProviderId, bool ErrorBoundGuaranteed (always false), bool Succeeded. Both values are present, finite and within the selected result range only for Success; both null for every refusal. Succeeded requires the complete successful pair. The API provides no implicit exact quantity conversion or error interval.
- FiniteElectricalTransient64: two named methods and stable model rule constants RcRuleId = "dw-math-finite-series-rc-1" and FreeUnderdampedRlcRuleId = "dw-math-finite-free-underdamped-series-rlc-1".

| Method | Exact typed inputs, in order | Return |
| --- | --- | --- |
| RcConstantSource | Resistance resistance, Capacitance capacitance, Voltage sourceVoltage, ElectricCharge initialCharge, Duration elapsedTime, CancellationToken cancellationToken = default | FiniteElectricalResponse64 |
| FreeUnderdampedRlc | Resistance resistance, Inductance inductance, Capacitance capacitance, ElectricCharge initialCharge, ElectricCurrent initialCurrent, Duration elapsedTime, CancellationToken cancellationToken = default | FiniteElectricalResponse64 |

ProviderId identifies ManagedBclSpecialFunctionsProvider64.ProviderIdentity even on refusal or the initial-time branch, as the selected backend authority, not a claim that a provider evaluation was performed. The result is a single finite approximate state at a caller-supplied time, not an ODE integration, sampled trajectory or exact transcendental quantity.

## Exact admission and finite numerical policy

All input nominal values use SI base units. Validate cancellation first and poll before each major exact/approximate stage, before and after each backend evaluation, and before returning success. Cooperative cancellation returns a nonpartial Cancelled status, not an exception.

Validate positive R,C for RC and positive L,C with nonnegative R for free RLC. Elapsed duration is nonnegative; negative elapsed time is already refused by Duration construction. Zero time is admissible but is not a bypass for model or resource admission. Sign restrictions on typed constructors remain unchanged and outside the response status contract.

Use the existing ExactPhysicalLawArithmetic.Multiply, Divide and RequirePositive where applicable and ExactRationalBudget.Add with the same conservative 4096-bit intermediate limit for addition/subtraction. Negation is multiplication by -1 through the same bounded helper. Check numerator magnitude and denominator bit lengths of all input operands before arithmetic. Any exact resource refusal maps to ResourceLimit. Derive and classify the model in exact rationals before any conversion or transcendental call, including at zero time. Do not infer the damping regime from rounded doubles.

The first profile is fixed, not a caller-adjustable budget:

| Boundary | Selected limit |
| --- | --- |
| Exact input and intermediate numerator/denominator | 4096 bits (existing policy) |
| Each primitive input actually supplied | magnitude <= 10^6 in its stated base unit; also normalized numerator and denominator each <= 53 bits |
| Each exact scalar selected for binary64 conversion | numerator magnitude and denominator each <= 53 bits; magnitude <= 10^12 |
| Nonzero damped angular frequency squared | >= 10^-12 and <= 10^12 in inverse square seconds |
| Exp and trigonometric argument magnitude | <= 20, including exact prechecks and post-conversion checks |
| Every named finite intermediate | finite and magnitude <= 10^18 |
| Both returned finite components | magnitude <= 10^12 C and A respectively |

Check exact size before exact range comparison, and range before casting. Primitive inputs are checked even if not individually converted; oversize relative to 4096 bits is ResourceLimit, outside 53-bit conversion admission is ConversionRefused, magnitude refusal is OutsideQualifiedRange. Derive exact normalized intermediates using the shared 4096-bit arithmetic before applying the narrower conversion checks to values actually converted. No claim is made that every physical circuit or even every finite rational is covered. The 53-bit limit makes integer casts exact and any admitted nonzero quotient at least 1/(2^53-1), safely away from binary64 underflow. Still check a nonzero exact value did not convert to zero and that the quotient is finite; either anomaly is ConversionRefused. Signed zero is not distinguished by the exact input representation. Approximate arithmetic after conversion may suffer cancellation and rounding; no certified forward error, relative error, precision, or general underflow theorem is claimed. Check nonfinite intermediate/output as NonFiniteResult, finite magnitude breach as OutsideQualifiedRange. No clipping, saturation, fallback, partial state or silently widened argument range.

## RC constant-source series model

Positive ideal constant R and C; caller supplies constant oriented source voltage and signed initial charge, with current positive into the declared capacitor plate. Derive exactly tau=RC using ExactElectricalStorage.RcTimeConstant; qInf=C*U using the existing charge law; delta=qInf-q0 and i0=delta/tau through bounded arithmetic; x=t/tau. All required derived quantities are finite rational identities; exact x must be in [0,20] before conversion. Convert q0, qInf, delta, i0 and x under the stated profile, after primitive admission. For t=0 return converted q0 and i0, without a transcendental call. Otherwise obtain e=exp(-x) from BoundedSpecialFunctions64 and compute q=qInf-delta*e, i=i0*e with checked finite intermediates/results. The formula can cancel near zero; do not claim relative accuracy or a generic error bound. No switching, time-dependent source or arbitrary topology.

## Free underdamped series RLC

Positive ideal L,C; finite nonnegative R, independent signed q0 and i0, no driving source. Derive exactly alpha=R/(2L), delta=1/(LC)-alpha^2, a=alpha*t, phaseSquared=delta*t^2, and numerator b=i0+alpha*q0. Classify delta <= 0 as UnsupportedRegime (critical or overdamped), with no reinterpretation or fallback. Delta must additionally be >=10^-12 and <=10^12; a must be in [0,20] and phaseSquared in [0,400] before conversion. Convert q0, i0, alpha, delta, a, b and t; obtain omega=sqrt(converted delta) and phase=omega*t, checking finite positive omega, finite intermediates and the actual phase <=20. At t=0 return converted q0,i0 after admission, without exp/sin/cos. Otherwise B=b/omega, e=exp(-a), c=cos(phase), s=sin(phase); h=q0*c+B*s; q=e*h; i=e*(-alpha*h-omega*q0*s+omega*B*c). Evaluate and check each named product, quotient, sum and final pair in the stated operation order with finite and magnitude checks. Do not use the exact square-root recognizer to reject nonrational omega: this is explicitly approximate, positive exact delta is the domain authority.

Status precedence: cancellation at checkpoints, nominal model admission, 4096-bit exact resource admission, exact regime classification, exact conversion/range admission, finite arithmetic and backend outcomes. For deterministic primitive checking use signature order; derive quantities in the order stated. For a provider refusal map Cancelled, OutsideQualifiedRange and NonFiniteResult to their matching response status; all unexpected invalid policy/input or unsupported-domain statuses map to BackendRefused. No partial values even if the second component or a later provider evaluation refuses. Check the cancellation token again before constructing success. The initial-time branch still runs all exact parameter and conversion admission checks stated for its model, including regime and argument restrictions.

## Independent controls and continuation

Retain the immutable [RS702 reference corpus](../evidence/m16-electrical-reference-oracles-rs702.json) and all five finite comparison rows (three RC, two free underdamped RLC). Their absolute tolerance 1e-12 is for these rows only. Preserve the four transient refusal rows. In this documentary/test-only run, add five focused tests of the existing substrate and the selected restricted conversion/analytic assumptions: exact integer cast/one rounded quotient, exact model classification for underdamped/critical/overdamped and lossless cases, initial condition identities, managed real-function range and nonfinite/unsupported status, and pre-cancelled evaluation. These do not execute or qualify the future response API. The following implementation must use independent actual response tests covering all five rows and four refusals, both initial branches, 53/54-bit conversion boundary, 4096/4097-bit resource boundary, component/argument caps, nonrational positive damping, near-regime rejection, no partial state, cooperative cancellation and exact/approximate API shape. Defensive nonfinite result paths must be reasoned about and tested at the reusable arithmetic/status boundary where reachable, not falsely claimed reachable through admitted inputs.

Critical and overdamped free RLC are explicitly unsupported by the first underdamped API; the accepted bounded RC/RLC objective remains unchanged. After the first implementation, select and qualify the remaining bounded free regimes separately using new independent analytic oracles (including the repeated-root case and close-to-critical stability restrictions), or record a specific scoped owner decision before final closure. Do not treat the two refusal rows as completion of those regimes. Driven RLC, nonlinear circuits and general ODE/topology simulation remain outside the selected first models. No new law IDs or capability enrollment in RS708. Compiler, complete scoped API/law-ID accounting, independent Discovery and package qualification remain open. M13 and M15 stay blocked.

Expected validation: five focused substrate tests plus four structural checks. No full suite or new compiled public type; existing exact receipts remain authoritative. Canonical roadmap revision 0.1.387.
