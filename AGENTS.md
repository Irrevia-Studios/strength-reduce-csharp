# Working on Strength Reduce C#

This repository contains an independent C# rewrite of the Rust strength_reduce
crate for Unity games. These requirements apply to project-owned source,
documentation, tests, packaging, and commit messages.

## Locate the affected path

| Area | Source |
| --- | --- |
| Public unsigned divisor types | Runtime/StrengthReduced*.cs |
| Portable wide arithmetic | Runtime/UInt128.cs, Runtime/WideMath.cs |
| Unity assembly and package | Runtime/StrengthReduce.asmdef, package.json |
| Compiler and build policy | build.py, Directory.Build.props, global.json, NuGet.Config |
| Oracles, matrix, and evidence | verify.py, tests~/, verification/ |
| Upstream reference and review tooling | vendor/ |

Read [BUILD.md](docs/BUILD.md), [CONTRACT.md](docs/CONTRACT.md), and
[PORTING.md](docs/PORTING.md) before implementation changes. Follow the reusable
[C# development guide](skills/csharp-development/SKILL.md). The
[Rust guide](skills/rust-development/SKILL.md) applies to the owned Rust oracle.
Neither guide relaxes this repository's requirements.

## Change discipline

Inspect the working tree and preserve unrelated edits. Validate review claims
against source and reproducible evidence. Keep public declarations, documentation,
Unity packaging, and both target-framework builds consistent. Performance claims
require a stated workload, measured backend, configuration, and results.
Maintain compatibility with the latest stable Unity release and the latest LTS
branch only. Follow docs/UNITY.md when advancing those baselines; older branches
and preview releases are outside the maintained target matrix.

Do not introduce unsafe code for performance, unchecked indexing, pointers,
native calls, layout reinterpretation, intrinsics, aliasing assumptions, or
reflection-based access to production state. A required operation that cannot
be expressed safely needs a documented reason and explicit scope review.
The arithmetic implementation needs none of these operations.

## Required invariants

- Divisors are immutable values. Every consuming API rejects the zero-initialized
  default value before arithmetic, including getters and combined division.
- Constructors reject zero before computing a reciprocal. Powers of two retain
  their shift-and-mask path. Valid results satisfy `n = q*d + r` and `r < d`.
- Preserve every unsigned width, including portable 128-bit values and 32/64-bit
  native-size inputs. Validate narrowing conversions and supported pointer widths.
- Make overflow, carry, borrow, and shift semantics explicit. Validate invalid
  counts before shifting. Deliberate modular arithmetic must match a documented
  upstream wrapping operation or fixed-width limb calculation.
- Production checks must survive Release and AOT compilation. Do not rely on
  C# array checks, checked compiler modes, assertions, managed exceptions from
  arithmetic, or IL2CPP instrumentation to establish preconditions.
- Validate input before division, narrowing, indexing, or other dependent work.
  Keep bounds, lifetime, initialization, aliasing, and synchronization distinct.
- Keep mutable shared state, lazy initialization, allocations, and external
  callbacks out of division paths. Safe immutable copies need no locking.
- Do not add IL2CPP options that disable checks, unsafe assembly settings, or
  compiler flags that discard required validation. Source-level guards do not
  establish correctness of an untested compiler or device.
- Debug instrumentation and production behavior are separate evidence. Do not
  claim Unity, IL2CPP, Burst, WebGL, ARM, or 32-bit execution from a desktop pass.

## Dependencies and licensing

Apply [LICENSING.md](docs/LICENSING.md) before adding or updating runtime,
build-time, test, or bundled sources. Prefer MIT and reviewed permissive choices;
preserve every applicable license and notice. Do not copy the irralloc license.

Use the frozen local graph in [DEPENDENCIES.md](docs/DEPENDENCIES.md). Runtime
code has no external package dependency. Never silently accept upstream unsafe
code; review the active implementation and choose a maintained safe alternative
unless the required operation cannot be expressed safely. Do not introduce
hand-written cryptographic primitives or constructions.

Retain complete upstream subtree history, sibling trees, and licenses. Exclude
vendor/ from owned formatting and broad linting. Document each vendor source
change in [PATCHES.md](vendor/PATCHES.md), with full upstream and maintained
commit hashes, exact changed files, rationale, and validation. Record source and
notice hashes in vendor/PROVENANCE.json and SECURITY_AUDIT_SKILL.json. Verify
the imported tree and expected delta before updates. Keep reference code outside
the shipped assembly. Keep network use and publication within task authorization.

## Security review

Use the vendored [security-audit guidance](vendor/security-audit-skill/skills/security-audit/SKILL.md)
with its memory-safety/binary and supply-chain companions for relevant reviews.
Its complete history, MIT license, upstream hashes, and maintained hashes remain
recorded in [SECURITY_AUDIT_SKILL.json](vendor/SECURITY_AUDIT_SKILL.json).
Sequential review is permitted; identify the actual mode and coverage honestly.
Keep source evidence, observed results, provenance, secret protection, and exact
unvalidated paths. Follow enforced platform restrictions and offline builds.

## Agent entry points and attribution

This root AGENTS.md is canonical. Keep CLAUDE.md and GEMINI.md as imports of it,
and keep .github/copilot-instructions.md and .gemini/styleguide.md consistent.
Use exact filename casing; do not create parallel lowercase instruction files
or local overrides that hide these requirements. Use nested instructions only
for additional directory-specific requirements. See
[AGENT_CONFIGURATION.md](docs/AGENT_CONFIGURATION.md).

Sign every project-authored commit and add Signed-off-by using the configured
Git author identity. Keep related changes in separate commits. Push authorized
checkpoints directly to master. Preserve original upstream authorship and
signatures when importing dependency history. Commit messages describe the
resulting source or behavior and contain no conversation, operating instructions,
or generation commentary.

Use third-party marks only to identify their software or interfaces, with exact
spelling and retained notices. Follow [trademarks.md](trademarks.md); do not imply
affiliation, certification, endorsement, or ownership.

## Build and verify

Use the pinned SDK in global.json. Build offline with the checked-in NuGet.Config;
do not fetch packages implicitly. Keep warnings as errors, SDK analyzers,
nullable checking, deterministic builds, and the unsafe-code prohibition enabled.
Format owned C# and Rust without changing vendored bytes. New diagnostic
allowances need a specific, narrow reason.

Run `python3 build.py` and `python3 verify.py` for implementation changes.
The matrix separates Debug/checked, Release, and Release/checked builds, both
netstandard2.1 and the desktop verification target, native and BigInteger
oracles, exhaustive small-width coverage, deterministic random vectors,
invalid/default values, and portable wide-arithmetic boundaries. Run the Rust
reference with overflow checking both enabled and disabled. Test the packaged
runtime source separately from the desktop project when changing Unity delivery.

Inspect IL and optimized machine code for security-sensitive paths. Record actual
backend, architecture, toolchain, flags, source hashes, and observed guards.
Never disable checks to hide a finding. Add meaningful regression cases for
changed behavior. A passing test suite does not establish blanket memory safety,
constant-time behavior, compiler correctness, or hardware enforcement.

## Documentation and evidence

Describe current behavior, requirements, and limits without conversational history,
self-referential commentary, or unsupported security or performance claims.
Keep commands runnable and local links valid. Do not include personal context,
credentials, private keys, login codes, or confidential vulnerability details in
public artifacts. Security reporting follows [security.md](security.md).

Keep generated binaries and build caches outside tracked source. Refresh current
source and binary hashes before publishing evidence. Reject stale, interrupted,
or partial evidence even when a process prefix returned zero. Validation drivers
must fail under optimized Python as well as normal execution; do not use assert
for required checks. Retain historical records as historical evidence only.
