# M14 W02 C01 — Independent calendar label and ISO VERIFY (RS877)

RS876 delivered at `cccf2341c7de8dc8783ad7c342eda0b82b33a4c3`, attempt 001, first-pass success, executor 0.1.82. GREEN is done and VERIFY ready; the final six focused validations passed 30 tests.

Activate VERIFY with four independently authored tests using integer Gregorian/Julian JDN arithmetic and the January-4 Monday rule for ISO week one. No BCL calendar or product conversion produces the expected coordinates. Emit individual markers for C01–C12 and C14–C23 (22 identities); C13 typed separation is deliberately reserved for actual compiler qualification, not inferred from numeric behavior. Include a deterministic sweep of four civil dates per Gregorian year (39,996 dates) and two ISO boundary slots per year (19,998 slots), with exact civil range checks. These are bounded samples, not exhaustive day coverage or disjoint reference identities.

Retain the six focused GREEN validation groups after the new tests. The local report is the actual qualification; this preparation document is not a pass claim. Remaining recurrence/business-day independent references, compiler cases (including C13 and R11), historical compatibility and read-only Discovery disposition remain open. No product, dependency, provider, registry or distribution admission. Roadmap 0.1.544.
