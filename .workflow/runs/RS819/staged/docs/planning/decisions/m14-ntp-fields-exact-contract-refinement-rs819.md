# M14 C03 — Exact uniform NTP era and fractional field contracts (RS819)

RS818 delivered at `88209244a574a427afd072201ed87fd262fc510a`, attempt 001, first-pass success, executor 0.1.82. The report attests eleven positive core/substrate controls, four actual compiler refusals, three rebuilt binary references and unchanged sources and locks. No Julian day adapter is admitted yet.

## Scope and frozen reference authority

Preserve N01–N07 and all other frozen representation oracle rows. RFC 5905 section 6 (https://www.rfc-editor.org/rfc/rfc5905.html) distinguishes the unsigned seconds and fraction fields of the 64-bit timestamp, the external era information and the special zero timestamp for unknown or unsynchronized time. Select only a Math-owned computational coordinate consisting of explicit signed 32-bit era and unsigned 32-bit seconds and fraction fields, under the uniform-unix-seconds-v1 scale. This is not a native NTP packet, the 128-bit date format, a protocol codec, clock synchronization, leap indicator handling, era unfolding or a UTC conversion. The extra era is mandatory; the current clock must never infer it. The numeric tuple with all fields zero denotes the uniform origin in this computational model; this does not authorize treating a zero packet timestamp as a known instant. Protocol-level sentinel interpretation is outside this API.

Use 1900-01-01 as the uniform computational origin; the offset to Unix epoch is 2208988800 seconds. A full era contains 4294967296 seconds. Each fraction field represents its integer value divided by 4294967296 seconds. No binary64, CLR tick, nanosecond or decimal quantization.

## Proposed exact signatures (not implemented)

One immutable sealed record UniformNtpFields with explicit constructor taking int era, uint seconds, uint fraction, and read-only Era, Seconds and Fraction properties. All three constructor arguments are required; no default era or implicit casts. A reference type prevents implicit default construction of an era-less coordinate; null refuses on import. The era range is Int32; the two unsigned field ranges are UInt32. Wider raw values such as 4294967296 cannot be passed implicitly; a future decoder must validate before narrowing. Unchecked caller casts are not within this contract.

One static NtpFieldConversions facade in the existing temporal project:

- `TemporalInstant FromUniformNtpExact(UniformNtpFields fields, string scaleId)`
- `UniformNtpFields ToUniformNtpExact(TemporalInstant instant)`

Import: after explicit scale validation, calculate total NTP whole seconds as era times 4294967296 plus seconds, using BigInteger or existing budgeted rational arithmetic before any subtraction. Subtract 2208988800 and add the exact fractional rational. Do not narrow the Unix-relative value to Int64; the earliest admitted era crosses the signed Int64 Unix-second boundary.

Export: add the epoch displacement and multiply by 4294967296 using existing ExactRationalBudget operations and the 4096-bit operation limit. Require the exact scaled result to be integral, otherwise refuse ArithmeticException. Do not use the Int64-only scaling result as the combined field integer; the latter can require 96 signed bits. Obtain mathematical floor division and nonnegative remainder by 4294967296 for whole seconds and fractional field; divide whole seconds again with mathematical floor and nonnegative remainder for era and seconds field. Reuse an existing bounded floor/remainder pattern where applicable; BigInteger.DivRem truncates toward zero and requires a negative-remainder correction. Validate era range before narrowing; refuse ArgumentOutOfRangeException for an exact but out-of-range era. No wrapping, saturation or rounding. Null arguments refuse ArgumentNullException; unsupported scale refuses ArgumentException; resource refusal uses ArithmeticException. Retain the existing 2048-bit normalized scalar admission and 4096-bit operation budgets. The facade has a narrower representational range than the instant core; no core range change.

Exact inverse holds for all admitted field tuples and representable instants. Negative eras and the rollover between eras are ordinary coordinate transitions, not special cases inferred from dates. Exact era extremes and field extremes must be covered independently. The RFC's zero packet sentinel must remain excluded from claims of wire/protocol admission; no direct conversion from an unqualified raw packet.

## Actual compiled RED observation and eventual GREEN

Reuse the actual-binary consumer pattern with locked restore, audit and unchanged source/lock identity. Observe frozen N01–N04 on existing exact arithmetic and civil/instant substrate, and N07 on checked exact scaling without claiming product NTP behavior. Observe the missing public facade and coordinate identity, and current implicit conversion refusals. GREEN must replay all seven frozen N rows, constructor omission and field-width compiler refusals, unsupported scale and null, both signed era extremes, negative-era and rollover floor decomposition, exact inverse, maximum fractional field, nonintegral resolution refusal, era overflow, and preserved broad core range. The existing BigInteger budgeted operations are the reusable numeric substrate; no extra generic engine, scientific dependency or provider package.

Roadmap 0.1.486. GPS/TAI/UTC scale disposition and bounded RED closure remain outstanding. No production, registry, provider or publication mutation.
