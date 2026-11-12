# Build and verification

Install the SDK version in global.json from the official .NET distribution and
verify its published archive checksum. Put its `dotnet` executable on PATH.
The .NET Standard 2.1 and .NET 10 reference packs come with that SDK.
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
