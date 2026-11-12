# Maintained subtree changes

## Security review tooling

The complete upstream tree and history are retained under
`vendor/security-audit-skill` from
`c1c8a8c1471069fb0e188eeaff69b8e8db6564a8` in
https://github.com/cloudflare/security-audit-skill.
The MIT license and original notices remain intact.

The maintained tree reproduces irralloc commit
`fd1b332177fef6930687327a3179c69d9a09b4f7` byte for byte.
The upstream and maintained file hashes, exact changed paths, and resulting
subtree tree hash are in [SECURITY_AUDIT_SKILL.json](SECURITY_AUDIT_SKILL.json).
The changes support operator-managed execution and sequential review while
retaining evidence, provenance, secret protection, and coverage requirements.
Executable validators and their tests are unchanged.

## Rust arithmetic reference

`vendor/strength-reduce` is unmodified upstream
`10c15455b0ed5e92446973609fa16265d58c8fff` from
https://github.com/ejmahler/strength_reduce.git, with complete upstream history,
MIT and Apache-2.0 licenses, original notices, tests, and benchmarks.
It is a reference and differential-test input; no Rust code ships in the C# assembly.
The C# implementation changes are described in [PORTING.md](../docs/PORTING.md).
