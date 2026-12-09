# M16 W02 C01 — Existing chemical quantity and solution contract observations (RS741)

RS740 is durably delivered at `8a5041b77a6baf729d18f239f352e867d3f4b85a`, attempt 001, first-pass success, executor 0.1.82. The four physical foundations phases and W01 are done. W02, C01, its task and RED are ready; four rehearsed structural checks, no boundary violations, no pending run.

Activate those four ready nodes without completing any. Preserve the accepted C01 scope: molar mass, amount, concentration, dilution and pH under explicit assumptions and caller-supplied/versioned chemical data provenance. This first RED slice observes existing contracts only, without selecting a new nominal or finite architecture.

The new test class contains six independent, synthetic observations:

- The opt-in molar SI profile retains identity, unit dimensions and exact scale, and the inherited litre is exactly 1/1000 cubic metre.
- Dynamic mass/amount arithmetic: 3/100 kg divided by 5/4 mol gives 3/125 kg/mol; verify the two inverse dimensions using independent expected operands. No material-specific molar mass claim.
- Dynamic concentration: 3/10 mol divided by 3/2000 cubic metres gives 200 mol/m³, with both inverses.
- A conserved synthetic solute amount of 3/10 mol is supplied by 600 mol/m³ and 1/2000 cubic metres; the explicitly supplied final solution volume of 3/2000 cubic metres gives 200 mol/m³. No inference of volume additivity or chemical equilibrium.
- Direct kg-to-mol conversion, incompatible dynamic addition and zero divisors refuse. Raw signed dynamic quantities do not confer chemical admissibility.
- Observe the existing compiled 77-type Core and 18-type Standard surfaces, including Mass and Volume, and the four selected absent candidate Core names AmountOfSubstance, MolarMass, AmountConcentration and HydrogenIonActivity. This is a scoped name observation, not a global absence claim.

The existing test project directly references Core and Standard; no project or lock change is needed. Retain the twelve ElectrochemicalUnitProfileTests (six data rows and six other methods), eight M15NominalVerificationTests and two M16ThermalOpticalAcousticKindCoverageTests. Expect 28 selected cases, not yet measured. Use the existing locked audited Release invocation and four structural checks.

No new chemical type, law, database, provider, catalogue, package, capability registration or publication. RED remains in progress. Next freeze independent chemical and unit reference oracles and explicit model, provenance and domain boundaries for molar quantities, dilution and bounded approximate pH, distinguishing hydrogen-ion activity from concentration and refusing unsupported nonideal regimes. Examine actual qualified logarithm provider range before choosing architecture. M13/M15 blocks and stable latestPatch remain. Roadmap revision 0.1.420.

## Attempt 001 correction — compiled constant identity assertions

[Durable allocated failure evidence](https://github.com/aihallot/dw.tools.math/commit/3ff4e1912a23d6997ea2b70f8825b29143bf22a6) records MSTEST0032 at lines 19 and 20 of the new focused test source: both operands were compile-time constants, making the comparisons statically always true. Payload execution and the four rehearsed structural checks succeeded; all nine retained changed paths were within the declared mutation boundary. The test project did not compile, so no focused test result was acquired.

Read the actual public constant metadata using GetField/nameof and GetRawConstantValue, exactly as the retained ElectrochemicalUnitProfileTests already do. Preserve both expected identity literals, the six new test methods and 28 expected selected cases, the existing assertions and analyzer policy, and the same selected run, payload, contribution, validation profile and local correction provenance. No production, project graph, package, catalogue or planning transition changes. No successor, GitHub execution, publication or capability admission.
