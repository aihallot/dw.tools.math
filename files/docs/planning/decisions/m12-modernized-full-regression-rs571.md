# M12 C04 GREEN — modernized full baseline regression (RS571)

RS570 delivered 140/140 focused tests across 18 classes, with no failure or skip. This is the prerequisite to broad validation, not a reason to run the focused gate again.

Reuse the RS419 post-cutover solution and TRX pattern for the current modernized source: exact 24-project solution roster (13 libraries, 11 test projects), actual SDK 11.0.100, locked audited restore, clean Release build with warnings as errors, actual net11.0 assets and assembly hashes. Execute every test project exactly once without rebuilding or restoring in the test step. Require no failures or unexecuted tests and at least the RS419 historical per-project test counts (2722 total), allowing admitted added tests. Protect current source, project and lock identities; retain command logs and TRX files with durable hashes.

The current validation is a full baseline regression at the C04 trust boundary. It does not rerun benchmarks or AOT deployments, and does not qualify NuGet archives or package consumers. Package identity, performance synthesis, public API and Discovery verification remain separate bounded work. GREEN remains in progress.
