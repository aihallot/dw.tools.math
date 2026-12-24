# M14 C03 — Exact uniform NTP era and fractional field GREEN (RS829)

RS828 delivered at `7586bd59749f7e2dff8d320e9a290d5ea98f1b84`, attempt 001, first-pass success, executor 0.1.82. The receipt attests 43 temporal tests, five J runtime references, 39 actual compiled positive controls and 42 isolated compiler refusals including J06. All four structural rehearsals passed and no mutation boundary was violated.

Implement the seventh bounded representation slice selected by RS819 and RS821. UniformNtpFields is an immutable reference record with mandatory signed Int32 era and UInt32 seconds/fraction. NtpFieldConversions explicitly maps these computational coordinates in the admitted uniform scale. The 1900-01-01 origin precedes the Unix origin by 2208988800 seconds; a full era and the fractional radix are 4294967296. Import uses field-width-bounded wide integer arithmetic and existing checked rational addition. Export reuses checked addition and multiplication with the 4096-bit operation limit and refuses nonintegral scaled coordinates before checking era range. Two mathematical floor decompositions preserve nonnegative seconds and fractional remainders for negative eras. No Int64 narrowing of the combined coordinate, no rounding or saturation.

The all-zero numeric tuple is an explicit computational origin, not admission of a protocol timestamp sentinel. The model does not implement NTP packet parsing, synchronization, era inference, leap indicators, native wire compatibility or real UTC conversion. Preserve the existing 2048-bit normalized scalar admission and wider instant range; the selected signed era range constrains only this representation.

Five focused tests exercise the five runtime N rows, independent epoch and rollover literals, both signed era extremes, unsigned field extremes, 112 field tuple round trips, exact fraction refusal, era overflow, and explicit scale/null authority. The incremental actual-binary harness retains 39 positive and 42 negative cases and adds eight positive and eight negative cases, including N05 mandatory era and N06 field-width refusal. Prior representation and core civil/elapsed tests remain selected. Actual outcomes remain pending local execution.

Preserve the historical NTP RED probe and its delivered receipt; remove its command from the active recipe. No changes to the numerical substrate, prior adapters, project/lock/dependency graphs, Discovery, provider or distribution policy.

Roadmap 0.1.496. GREEN remains in progress; the cross-family scale refusal and provenance slice follows durable qualification.
