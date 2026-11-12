---
name: csharp-development
description: Implement and review portable C# arithmetic, Unity packages, AOT boundaries, explicit validation, offline builds, and reproducible numerical verification.
---

# C# development

Read the repository contracts, source, working tree, target frameworks, pinned
compiler, package layout, and existing tests before editing. Preserve unrelated
changes and public API behavior. Use matching local official documentation or
narrowly authorized documentation downloads for version-sensitive claims.

Represent ownership with immutable values and private readonly state. Keep
mutable buffers, aliases, callbacks, reflection, interop, and native pointers
out of scalar arithmetic. Do not use unsafe code to avoid language checks.
Choose safe dependency APIs and review active implementations before updates.
Reject unnecessary unsafe additions and preserve original licenses and provenance.

Validate every public precondition before dependent arithmetic. A struct's
default value bypasses constructors, so check initialized state on every
consuming entry point. Define errors for zero divisors, unsupported widths,
invalid shift counts, narrowing, and invariant violations. Throw explicitly;
do not rely on incidental runtime exceptions or assertion instrumentation.

Give every intermediate a width bound. Use carry/borrow calculations and explicit
range guards. Confine deliberate modular arithmetic to named helpers whose
contracts match the underlying fixed-width algorithm. C# shifts mask their
count, so reject invalid counts before shifting. Check conversion bounds before
constructing native-width values. Keep identical preconditions in production.

Keep the runtime within the supported Unity language/API profile. Avoid implicit
tool or package downloads. Build with the pinned SDK, empty package feeds,
warnings as errors, analyzers, deterministic output, and unsafe code disabled.
Review generated IL and optimized code for guards when backend behavior matters.
Compiler output supports a specific build claim, not arbitrary AOT guarantees.

Verify results against an independent oracle, boundary values, exhaustive small
domains, and deterministic random vectors. Check quotient/remainder identities,
default and invalid values, wide arithmetic, and both overflow configurations.
Exercise the installed package layout and actual backend before claiming platform
validation. State unavailable hardware or compilers precisely. Never weaken a
guard or disable diagnostics to obtain a passing result.

Document current behavior and material limits. Keep code comments local to
algorithms and invariants. Use concrete commit messages, signed commits,
configured attribution, and authorized incremental publication.
