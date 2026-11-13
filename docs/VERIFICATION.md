# Verification: 13 November 2026

The complete matrix passed for source commit
`84147d58633e2194f6d86fd0a424c6468ebaeddc` on x86-64 Linux. The [result record](../verification/2026-11-13/results.json),
[build record](../verification/2026-11-13/build-results.json), and
[retained-file hashes](../verification/2026-11-13/MANIFEST.json) bind the source,
configuration, compiler, library copies, and execution logs.

The compiler was .NET SDK 10.0.404 with C# 8 syntax, all warning waves, all
applicable SDK analyzer rules, XML documentation, and warnings as errors.
Both target-framework assemblies executed under desktop .NET 10.0.15. The
.NET Standard 2.1 DLL result is desktop execution of that DLL, not a Unity run.

| Profile | Library target | Compiler overflow checks | Numerical cases | Result |
| --- | --- | --- | ---: | --- |
| debug | netstandard2.1 | Enabled | 1,713,683 | Passed |
| debug | net10.0 | Enabled | 1,713,683 | Passed |
| release | netstandard2.1 | Disabled | 1,713,683 | Passed |
| release | net10.0 | Disabled | 1,713,683 | Passed |
| release-checked | netstandard2.1 | Enabled | 1,713,683 | Passed |
| release-checked | net10.0 | Enabled | 1,713,683 | Passed |

Each build reported zero warnings and errors. The six executions performed
10,282,098 numerical cases and 69,689,412 assertions, including IL checks.
They repeat the same deterministic numerical suite under different configurations;
the total does not represent ten million unique inputs.

The suite covers every nonzero u8 divisor/numerator pair, every u16 divisor
with boundary numerators, every u16 numerator for ten selected divisors,
power-of-two neighbors, maximum values, random 32/64/128-bit values, large
128-bit quotients, carry, borrow, invalid shifts, default values, zero rejection,
value equality, named operators, concurrent immutable copies, and a warmed
zero-allocation division loop.

Rust 1.100.0 built the complete unmodified strength_reduce reference with unsafe
code forbidden, once with overflow checking enabled and once disabled. Both
oracles matched native unsigned arithmetic and emitted identical 242,772-vector
files. Every C# profile compared those vectors with its own results and an
independent BigInteger oracle. Existing upstream warning allowances and exact
compiler commands remain recorded.

The IL scans cover 162 owned methods and 48 guarded consuming public entries
per profile. They reject unsafe memory/indexing instructions in owned arithmetic
and trace initialization checks through the public call graph. Dynamic rejection
tests complement that structural check. The
[optimized C# assembly](../verification/2026-11-13/csharp-optimized.s) retains
the zero-divisor-state branch to InvalidOperationException and the shift-range
branch to ArgumentOutOfRangeException. Its
[execution settings](../verification/2026-11-13/codegen-supplement.json) are retained.
Rust assembly and LLVM IR for both overflow modes are retained alongside it.
The checked Rust shift probe guards count 127; the unchecked probe omits that
guard. The C# shift guard remains an explicit production requirement.

Node 24.22.1 passed all 65 retained review-tool validator tests without skips.
Owned formatting, ordinary and optimized-Python evidence rejection, source/tree
provenance, authored signatures, empty external-package graphs, Unity GUIDs,
documentation links, and source-import inventory passed. The assembly identity
check rejects stale or substituted library copies before arithmetic evidence
is accepted.

The Unity component compiled with all applicable diagnostics and passed valid
grouping, invalid serialized-input, and counter-wrap checks against a minimal
desktop API model. The package inventory confirms that only Runtime C# files
enter the default Unity import and that sample GUIDs and notices are present.
This does not execute the Unity engine or import the prefab into an Editor.

Unity Editor/player execution, IL2CPP conversion/native execution, 32-bit
processes, ARM, WebGL, and Burst remain unvalidated. No speed ratio, constant-time
guarantee, independent audit, or universal compiler-safety claim follows from
these results. See the [review scope and bounds](AUDIT.md) and
[Unity integration guide](UNITY.md).
