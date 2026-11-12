# Third-party source and licenses

Project-owned work uses MIT OR Apache-2.0, matching the upstream strength_reduce
license choice. The original RustFFT Developers notice remains in LICENSE-MIT
and COPYRIGHT. The four additional 2026 notices apply to the rewrite.

| Component | Role | Terms |
| --- | --- | --- |
| strength_reduce 0.2.4 | Complete Rust reference subtree; outside C# runtime | MIT OR Apache-2.0; MIT selected for reference use |
| Cloudflare security-audit-skill | Complete review-tooling subtree; outside runtime | MIT |
| irralloc development safeguards and Rust guide | Adapted development material; outside runtime | MIT OR Apache-2.0 for the copied material in this repository |
| .NET SDK and framework reference packs | Separately installed compiler and build inputs | Provider licenses and third-party notices |
| .NET runtime | Desktop verifier runtime; separately installed | Provider licenses and third-party notices |
| Rust compiler and standard library | Separately installed differential-test tools | Provider licenses and component notices |

The runtime contains no external package dependency. Framework references are
supplied by the selected compiler. Complete vendored license files and original
notices remain in their respective trees. See [PATCHES.md](vendor/PATCHES.md),
[PROVENANCE.json](vendor/PROVENANCE.json), and the
[dependency policy](docs/LICENSING.md).
