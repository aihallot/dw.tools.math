# M17 distribution kernel reuse RED observation (RS922)

RS921 delivered 72 passing retained tests on allocated attempt 001, first-pass success, without warnings or mutation-boundary violations. Preserve all 42 proposed analytic/refusal references from RS919–RS921 unchanged. These remain unexecuted distribution targets, not claims of new distribution accuracy.

## Source observation at the pinned baseline

Commit `e3a4edcd64679048b71639721e40991258ad1323`. This is a bounded inspection of existing statistical, scientific, analysis and numerical project surfaces; it is not an exhaustive external provider survey or new product qualification.

| Existing responsibility | Observed boundary and reuse disposition |
| --- | --- |
| `BoundedExactScientific.Factorial` and `Binomial` | Exact BigInteger results under explicit bit/step budgets; hard argument caps 256 for each. Reuse for small independent combinatorial witnesses only within the actual contract. Binomial n=4096 and Poisson index=512 cannot be implemented by silently lifting this cap or converting enormous exact counts to binary64. |
| `BoundedSpecialFunctions64`, `ManagedBclSpecialFunctionsProvider64`, `SpecialFunctionBoundaryAudit64` | Public real Gamma uses a finite positive-real Lanczos approximation on [0.5,20]; no certified error bound. At shape 21 the sidecar refuses OutsideQualifiedRange. Existing natural logarithm and exponential also have a real magnitude cap 20. The Gamma/Beta proposed shape range to 32 and beta's shape sum to 64 exceed the existing Gamma boundary; ordinary Gamma is not log-Gamma or a regularized incomplete Gamma/Beta function. No public erf/erfc, log-Gamma or regularized incomplete functions in the observed enumeration. Do not copy coefficients or relax the prior policy. |
| `BoundedUnivariateAnalysis64.SolveBracketed` / `UnivariateBoundaryAudit64.AuditRoot` | Bounded bisection; maximum 256 iterations. The legacy solver admits residual OR width; the sidecar adds explicit residual checking but neither proves root error or continuity. Candidate reuse for continuous inverse calculations only with separately established monotonicity, probability and x-bracket criteria, and explicit refusal; not a discrete generalized inverse. |
| `BoundedUnivariateAnalysis64.IntegrateSimpson` / audited quadrature | Maximum 256 panels, finite evaluation budget, smoothness assumption and heuristic estimate, not rigorous tail precision. Candidate independent smooth-case cross-check, not an automatic distribution CDF/survival implementation or proof of relative tail accuracy. |
| `SplitMix64Random` | Existing raw-word, high-53-bit half-open mapping, exact bounded rejection and checkpoint identity must stay unchanged. Distribution transforms have separate versioning and budget requirements. |
| Project references | Statistics and Scientific currently reference only dw.quantities; Analysis is dependency-free. No new references or packages are selected in this run. Subsequent implementation must choose a single reusable owner or explicitly justify a bounded independent algorithm; no provider selection, dependency cycle or sibling access. |

Source git blobs (not content SHA-256):

| Repository path | Blob |
| --- | --- |
| `src/projects/dw.tools.math.scientific/ManagedSpecialFunctions64.cs` | `639bac31ec338b210f612acf9ec9931b4a8c1e90` |
| `src/projects/dw.tools.math.scientific/SpecialFunctionContracts64.cs` | `d6abbdb8bcb8f6f0feb27bd0bc8befbf21ffdea7` |
| `src/projects/dw.tools.math.scientific/SpecialFunctionBoundaryAudit64.cs` | `6db620b0ca91680b1827fa1022090cef339351a3` |
| `src/projects/dw.tools.math.scientific/BoundedExactScientific.cs` | `2d6184d9b578a3dbfb2813083a15a1fc7ee6bbce` |
| `src/projects/dw.tools.math.scientific/ExactScientificContracts.cs` | `64256454c62e1d78fb964d0dbbcea63120155ea1` |
| `src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj` | `468ee07d8747655bd32e21f93f4cf1ce223a43da` |
| `src/projects/dw.tools.math.scientific/packages.lock.json` | `0d23634d669018ab00b92c65d3574e75ee214d99` |
| `src/projects/dw.tools.math.analysis/BoundedUnivariateAnalysis64.cs` | `1448d6cba5fe8a413f7775b35985b4041728f419` |
| `src/projects/dw.tools.math.analysis/UnivariateBoundaryAudit64.cs` | `5a8eb09a03fc3c2aac191333d85b1aececaf0f0e` |
| `src/projects/dw.tools.math.analysis/dw.tools.math.analysis.csproj` | `b10d0d2af7e3851427183d092c69052adc873aeb` |
| `src/projects/dw.tools.math.analysis/packages.lock.json` | `00d04ec6782de62987c42e3657ad66c63ef35ad8` |

## Bounded falsification

Re-run selected historical scientific combinatorial, Gamma range and error-provenance witnesses, selected analysis bracket/budget/regularity witnesses, and all 72 retained distribution/replay observations. The tests exercise existing compiled kernels only; they do not execute the 42 proposed new-distribution references. All source and historical tests remain pinned and untouched by this documentary run.

Before GREEN, refine the sampling raw-word and iteration budgets, endpoint and underflow behavior (including tails below the current relative-error threshold), and choose bounded slices with independently evaluated reference cases. Do not claim a universal accuracy bound or use the existing numerical success status as a probability or inverse guarantee. Keep RED active; all existing HOLDs, later milestones, registry, provider and publication constraints remain unchanged.
