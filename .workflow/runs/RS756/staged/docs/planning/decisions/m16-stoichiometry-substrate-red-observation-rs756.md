# M16 W02 C02 — First bounded stoichiometry RED substrate observations (RS756)

RS755 delivered at `1c40974bd9fae2a390e0c450a13d0cae338a9af0`, attempt 001, first-pass success, executor 0.1.82. Its four structural preparation validations passed, with no mutation boundary violation. C01, its task and VERIFY are done; C02, its task and RED are ready. Activate only that continuation. No completion achievement is declared in this run.

## Existing contracts and deliberately limited observations

Scientific already depends on Core only. Reuse candidates are the existing ExactRational, ExactRationalBudget, internal ExactPhysicalLawArithmetic, AmountOfSubstance and caller ChemicalDataProvenance. Observe the actual internal helper with test-only reflection delegates without widening its visibility. Its checked multiply/add/subtract/divide path has a 4096-bit policy; unbudgeted ExactRational.CompareTo is used only for the two small supplied fractions, not proposed as general bounded comparison. IrMatrix representation and finite approximate BoundedLinearAlgebra64 are not qualified exact solvers.

Six new MSTest methods stage the following observations, all abstract and caller-declared:
- Signed component matrix residuals: two zero rows for [-2,-1,2], then [-2,-1] residuals for [-2,-1,1].
- Separate signed charge rows: conserved components and an independent nonzero charge residual -1.
- Scaled witness [-4,-2,4] and two nonproportional positive solutions in a separate synthetic matrix, with nonzero minor 1; not a balancing solver.
- Exact extent of 3/4, remaining second input 1/4 and output 3/2 under explicitly declared complete conversion; typed amounts, no physical prediction.
- Actual zero-divisor and 4096-bit operand/intermediate refusals, including zero product and quotient with an oversized operand.
- Compiled exported rosters 81 Core and 105 Scientific, existing identity checks, eight selected candidate names absent in those assemblies only.

Repeat the six independent C01 numerical methods from RS751. Expect twelve focused methods in one locked audited test invocation; measured results remain prospective until durable local delivery.

`dotnet test tests/projects/dw.tools.math.scientific.tests/dw.tools.math.scientific.tests.csproj --configuration Release --filter "FullyQualifiedName~M16StoichiometryRedTests|FullyQualifiedName~M16IndependentChemicalQuantitiesNumericalTests" --logger console;verbosity=detailed -p:RestoreLockedMode=true -p:NuGetAudit=true`

RED remains in progress. Next freeze independent exact conservation and extent oracles and explicit representation, charge, rank/nullity, positivity, normalization, ambiguity, resource and refusal policy before architectural selection. No formula parser, real reaction selection, synthesis instructions, chemical database, feasibility, kinetics, equilibrium, production API, dependency, provider, registry or publication changes. M13 and M15 remain blocked. Roadmap revision 0.1.435.
