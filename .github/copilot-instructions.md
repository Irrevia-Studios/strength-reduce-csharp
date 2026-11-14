# Working on Strength Reduce C#

Read [AGENTS.md](../AGENTS.md) for canonical development requirements.
Preserve unsigned division identities, zero/default rejection, explicit arithmetic
guards, immutable state, and .NET Standard 2.1 portability. Do not introduce
unsafe code or depend on managed-runtime checks for preconditions. Review active
dependency implementations and preserve original notices, complete subtree
history, maintained patches, and provenance. Use the offline build and full
verification matrix. Record tested backends and actual unvalidated paths.
Sign and sign off project-authored commits with the configured Git identity.
Maintain the latest stable Unity release and latest LTS branch as specified in
docs/UNITY.md; older branches and preview releases are outside the target matrix.
