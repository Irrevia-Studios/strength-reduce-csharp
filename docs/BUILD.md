# Build and verification

Install the SDK version in global.json from the official .NET distribution and
verify its published archive checksum. Put its `dotnet` executable on PATH.
The SDK supplies the .NET 10 reference pack. Install NETStandard.Library.Ref
2.1.0 from its official distribution into the SDK's packs directory when absent.
Build and verification use empty package feeds and disable telemetry and update
notifications. No external NuGet package is required.

```sh
python3 build.py
python3 verify.py
```

The build driver compiles netstandard2.1 and net10.0 separately for Debug,
Release, and Release with checked arithmetic enabled. Runtime preconditions are
explicit source guards in all profiles. The checked configurations add compiler
instrumentation independently.

The verifier compares the C# results with native integer arithmetic, BigInteger,
and the preserved Rust reference, and checks repository hygiene and provenance.
Rust 1.100.0 is used for the differential fixture; builds run with overflow
checks on and off. All package restoration is offline.

Generated outputs belong under the ignored builds/ directory. A verification
record is complete only after all required terminal checks and source hashes
are recorded. Platform availability and executed configurations are reported
in [VERIFICATION.md](VERIFICATION.md).

`DOTNET`, `RUSTC`, and `NODE` select already installed executables. The corresponding
`--dotnet`, `--rustc`, and `--node` options override them. The reference checks
require Rust 1.100.0 and matching Rustfmt; the review-tool checks require Node.js.
No script installs tools or changes shared compiler configuration.

The verifier runs owned C# formatting in folder mode, owned Rust formatting,
both ordinary and optimized-Python evidence rejection tests, six compiled/runtime
profiles, two Rust overflow modes, IL inspection, JIT and Rust code generation,
review-tool validator tests, source import inventory, and provenance checks.
The JIT record requires division and remainder probes for every divisor width,
as well as the explicit shift-range probe; missing probe output fails verification.
JIT assembly is captured in a separate, freshly created file so console values
cannot interleave with method headers. The assembly file is hashed with the
other retained artifacts.
The Unity sample is compiled and exercised against a minimal desktop API model;
that check does not execute the Unity engine.

Default source items exclude nested bin/ and obj/ directories. Every runtime
test verifies that its loaded library copy has the exact hash of the selected
build, so another configuration or an old local output cannot supply evidence
for that profile.

Historical project signature keys are recorded in
[signing-keys.allowed_signers](../verification/signing-keys.allowed_signers).
Repository-local Git signature verification can select that public-key file:

```sh
git config --local gpg.ssh.allowedSignersFile "$(git rev-parse --show-toplevel)/verification/signing-keys.allowed_signers"
```
