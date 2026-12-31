# RS1068 — Qualify bounded M18 sparse storage VERIFY

RS1067 attempt 1 succeeded first pass at 24903f6ba7c4ea249f122a178e4e7e6282830c66. Activate only M18-W01-C03-T1-V (ready -> in-progress). RED and GREEN remain done. Preserve all other nodes, HOLDs, dependency and production boundaries.

Execute the independent fixture tests/projects/dw.tools.math.numerics.tests/M18SparseStorageVerifyTests.cs with the retained 31 tests. Expected 36 tests, including all 4096 masks and 8192 shapes, literal cross-format, maximum shapes, exact finite bits, 58 refusals and ownership/replay, and actual four-member CLR metadata. The frozen production measurement and retained M3 checks remain mandatory. No elapsed-time guarantee.

Stage docs/discovery/qualification/m18-sparse-storage-api-disposition.json as four member-level Documented-only entries, with actual reflection verification as a required local gate. No AgentCallable, BrokerReady, registry, seed, provider, package or production changes. No new public type or overload.

The exact source delta is one test fixture added to the 877-file pinned source tree; preserve the historical 874-file authority including the authorized RS1065 modification and three extensions. Require actual local validation, then separately decide VERIFY closure. This preparation does not claim successful execution or closure.
