# M15 C01 — Bounded typed quantity architecture observation (RS638)

RS637 delivered at `41c4aa93722a2df61f80740fbe8972a9ddb09177`, attempt 001, first-pass success, executor 0.1.82. The owner ratified the exact historical private cohort for Tools and admitted the independent planned wire phase M15-W01-C05. EXT-MATH-WIRE remains HOLD. C05 requires only C01 closure, and must be prioritized after it. Observation remains active. M13 remains blocked on MATH-XR-009.

## Compare the actual language choices against the existing exact core

Run the disposable C# 15 / .NET 11 language experiment in an ignored, fresh build/artifacts workspace. Link only the four unchanged Math files ExactRational, ExactBinaryNumber, DimensionVector and Quantity. There is no package restore of an external provider, no new maintained product project, and no new arithmetic implementation. Preserve the source and lock hashes. The temporary project restores without external packages, uses the pinned SDK and audited locked restore, and compiles one positive executable plus five independently invalid programs.

| Alternative | Positive expectation | Negative boundary |
| --- | --- | --- |
| Nominal wrappers with explicit operator result | Resistance * Current gives Voltage, exact rational product; same-kind addition | Energy + Torque and Resistance * Resistance rejected at compile time |
| Kind-tagged generic value with explicit law | Static kind dimension and exact value reused; explicit law returns Tagged<VoltageKind>; same-kind addition | Mixed-kind addition refused; unconstrained multiplication does not infer a result kind |
| Dynamic bridge | Legacy Quantity is still valid independently | No implicit promotion of equal-dimension Quantity to a semantic kind |
| Default value policy | Nominal example default denotes known zero; generic experiment uses explicit initialization and rejects default | A policy must be chosen by kind; type-level identity alone is not provenance or physical domain admission |
| Exact numeric semantics | Exact decimal 0.1 = 1/10; binary64 0.1 = 3602879701896397/36028797018963968; normalized -1/-2 = 1/2 | Do not coerce decimal text through binary64 |

These are expected observations until local execution. The nominal and generic types exist only inside the disposable probe, deliberately do not model all physics or enforce full domain constraints, and must not be copied as a second engine. The generic negative only demonstrates the selected generic design has no inferred multiplication result; it is not an impossibility theorem about C#. A later generation strategy can produce nominal operators from an explicitly admitted law table. No code generator is selected or benchmarked now. Select an architecture in the Decision leaf after the actual diagnostics are delivered, not from assumptions.

## Version-pinned external candidate assessment (source-only)

Compare with the already identified UnitsNet alternative, with explicit version/representation boundary. On 2026-12-05, the [NuGet listing for 5.75.1](https://www.nuget.org/packages/UnitsNet/5.75.1) identifies MIT-0 licensing and the versioned package. The exact release tag UnitsNet/5.75.1 resolves to commit `950a0e66758329d0df1c5fdafc93031f8febafa7`:

- [Project metadata](https://github.com/angularsen/UnitsNet/blob/950a0e66758329d0df1c5fdafc93031f8febafa7/UnitsNet/UnitsNet.csproj) (blob `e6b24ba4335822c9d4cd1fc31ef31232051f2396`) declares MIT-0, version 5.75.1 and source targets netstandard2.0/net8.0/net9.0. Actual package assets have not been independently inspected.
- [Generated Length](https://github.com/angularsen/UnitsNet/blob/950a0e66758329d0df1c5fdafc93031f8febafa7/UnitsNet/GeneratedCode/Quantities/Length.g.cs) (blob `551fc442f20549873c702e4ef9b9e7cc1dc82ad4`) stores double; [generated Information](https://github.com/angularsen/UnitsNet/blob/950a0e66758329d0df1c5fdafc93031f8febafa7/UnitsNet/GeneratedCode/Quantities/Information.g.cs) (blob `072bc7725963313dcea835b48aad2302eb21a3af`) stores decimal. [QuantityValue](https://github.com/angularsen/UnitsNet/blob/950a0e66758329d0df1c5fdafc93031f8febafa7/UnitsNet/QuantityValue.cs) (blob `16663d798016fa84249e8ae5a6702dc3aa921261`) uses these two bounded representations, not the existing Math arbitrary-precision exact rational contract.
- [License](https://github.com/angularsen/UnitsNet/blob/950a0e66758329d0df1c5fdafc93031f8febafa7/LICENSE) (blob `acb4389ad68f30a2e5be8f67441864b080f53d25`). No external source is copied or incorporated.

Do not generalize v5 representation limits to v6. The separately inspected prerelease UnitsNet/6.0.0-pre021 resolves to `29feec4d36df3b0d1d606d3d585e30ff8b27dee3`. Its [generated Length](https://github.com/angularsen/UnitsNet/blob/29feec4d36df3b0d1d606d3d585e30ff8b27dee3/UnitsNet/GeneratedCode/Quantities/Length.g.cs) (blob `8f17b0c158fc922f250432cf0577557609a2bac4`) uses QuantityValue and rational BigInteger expressions; its [serialization documentation](https://github.com/angularsen/UnitsNet/blob/29feec4d36df3b0d1d606d3d585e30ff8b27dee3/Docs/serialization.md) (blob `eeb2a6f2fd15fb7f77b505e933e012189bfb03af`) describes fraction-backed values and explicit serialization policies. This is relevant future research, not a claim that the prerelease supplies the requested Math wire. It has not been restored, built, audited, independently qualified or selected. Source observations do not authenticate package contents, exact conversion behavior, ABI, platform, trimming, AOT or catalogue provenance. No public/provider type leaks into Math.

For the bounded immediate C05 requirement, reuse of the existing Math core is the only already qualified numerical foundation. An external provider could later serve as an independently versioned adapter/data source or design reference after concrete need and qualification. Do not incur that provider qualification merely to deliver the minimal wire. The retained BIPM/UCUM reference boundary from RS636 still applies.

## Acceptance and continuation

The focused local receipt must contain seven positive markers and exactly five intended compiler refusals, not a restore or unrelated compiler failure, plus unchanged linked source and lock hashes. This run does not close Observation, admit any production type, introduce a package or publish a wire. Next reconcile the observed architecture limits and ready the C01 Decision; then prioritize C05 RED independently of C02/C03/C04/Discovery/IR. Keep the original C01 and C04 acceptance and all historical API/IR evidence.
