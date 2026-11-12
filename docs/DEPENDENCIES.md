# Dependency graph

The C# runtime uses only framework value types, exceptions, formatting interfaces,
and scalar operations available in .NET Standard 2.1. It has no NuGet package
references, native dependency, reflection, or System.Numerics.BigInteger use.
BigInteger is confined to the desktop test oracle.

NuGet.Config clears all package feeds. The pinned SDK supplies both framework
reference packs; restoration resolves those installed inputs locally. Reference
Rust code and review tooling remain outside the runtime compile list.

Subtree revisions and exact trees are recorded in
[PROVENANCE.json](../vendor/PROVENANCE.json), with maintained changes in
[PATCHES.md](../vendor/PATCHES.md). Licenses and roles are listed in
[third_party.md](../third_party.md).
