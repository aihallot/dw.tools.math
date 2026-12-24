# M16 C03 — Independent electrical numerical verification (RS715)

RS714 delivered at `5fa032528356096c53a445289f38116fbac854d7`, attempt 001, first-pass success, executor 0.1.82. Actual independent API scope: 4/4; 21 types, 52 named methods, four retained Ohm forms, 55 distinct documentary law IDs and 56 exact declaration bindings. Four rehearsed structural checks, no mutation-boundary violations, no pending run. VERIFY is in progress.

## Fresh independent numerical controls

Seven new tests cover 48 named exact methods (10 DC, 17 storage, 15 electromagnetic, six AC), four retained Ohm forms, four finite models, and refusal boundaries. Rational expected results are literal, not calculated by the production laws. The four original synthetic finite controls were evaluated analytically with mpmath at 70 decimal digits independently of the product and rounded to binary64 literals:

| Model | Independent solution for charge q(t); current is dq/dt | t | q | i |
| --- | --- | --- | --- | --- |
| RC, R=2, C=3/2, U=-4, q0=3 | -6+9 exp(-t/3) | 3/2 | -0.541224062586299187565804 | -1.8195919791379002708114 |
| Underdamped, R=2, L=2, C=1/2, q0=-2, i0=3 | exp(-t/2)(-2 cos(w t)+(2/w) sin(w t)), w=sqrt(3)/2 | 3/4 | -0.134719539293017540635923 | 1.88200955775621749642667 |
| Critical, R=4, L=2, C=1/2, q0=3, i0=-2 | (3+t) exp(-t) | 3/2 | 1.00408572066793423019976 | -0.780955560519504401266482 |
| Overdamped, R=5, L=2, C=1/2, q0=4, i0=-5 | 2 exp(-t/2)+2 exp(-2t) | 5/4 | 1.2346928542857780742523 | -0.863601423014585422634737 |

All primitive input values use explicit SI typed quantities. Absolute tolerance 1e-12 applies only to these finite examples; no certified error bound is claimed. Independent controls include signed/passive semantics, ideal short and zero divisor, unique positive inverse, distinct semantic kinds, exact 4096-bit resource limit, nonrational root, restricted conversion, exact regime/conditioning refusal and four pre-cancelled finite calls with no partial result.

Run the seven new and four retained RS714 tests together, 11 expected, with locked audited restore and four structural validations. Results remain unmeasured until the local run is durably delivered. No changes to production code, prior tests, frozen corpora, projects, locks, Discovery or package authority.

## Remaining scope

VERIFY stays in progress. Independently reconcile frozen reference rows and their focused receipt attribution, verify retained historical and read-only Discovery authorities, then separately qualify exact diagnostic Core and Scientific archives with a locked audited package-only consumer and independent retained-byte refusal/recovery. No publication or capability admission; M13 and M15 stay blocked. Roadmap revision 0.1.394.
