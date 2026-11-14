# Unity integration

The package supports the latest stable Unity release and the latest LTS branch only with the .NET Standard 2.1 API profile
and C# 9-compatible runtime source. The Unity 6.3
[profile reference](https://docs.unity3d.com/6000.3/Documentation/Manual/dotnetProfileSupport.html)
describes that API profile. This target declaration is separate from executed
backend results in [VERIFICATION.md](VERIFICATION.md).

## Install from Git

In Package Manager, choose Add package from git URL and enter:

```text
https://github.com/Irrevia-Studios/strength-reduce-csharp.git#master
```

For reproducible builds, replace master with a reviewed full commit hash.
Runtime/StrengthReduce.asmdef declares the engine-independent assembly with
unsafe code disabled. Desktop verification source lives under tests~, which
Unity ignores under its [package layout rules](https://docs.unity3d.com/6000.3/Documentation/Manual/cus-layout.html).
Samples~ stays outside compilation until a sample is imported.

The repository's SDK build enables all compiler warning waves and applicable
SDK analyzers as errors. Runtime/csc.rsp and the sample's csc.rsp enable nullable
checking, all compiler warning waves, and warnings as errors within their own
assemblies. These scoped settings do not apply to Unity's toolchain packages.
Unity uses the host project's analyzer configuration; run the
[offline SDK gate](BUILD.md) for each source integration.
Unity-specific analyzer setup follows its
[Roslyn analyzer guide](https://docs.unity3d.com/6000.3/Documentation/Manual/roslyn-analyzers.html).

## Code example

```csharp
using StrengthReduce;

var divisor = new StrengthReducedU32(7);
uint quotient = 100U / divisor;  // 14
uint remainder = 100U % divisor; // 2
(uint q, uint r) = divisor.DivRem(100U);

var wide = new StrengthReducedU128(new StrengthReduce.UInt128(3));
var numerator = new StrengthReduce.UInt128(1, 0); // 2^64
var result = wide.DivRem(numerator);
```

Construct the divisor outside a repeated loop. Zero is rejected during
construction; default divisor values are rejected when consumed. UInt128 uses
portable limbs and needs no System.UInt128 API. This implementation does not
claim the upstream Rust benchmark ratios on C# or a Unity backend.

## Component and prefab example

Select Strength Reduce C# in Package Manager and import Unsigned frame groups.
Drag DivisionExample.prefab into a scene, set Frames Per Group to a positive
integer, and enter Play mode. Current Group and Frame In Group show the
quotient and remainder of a bounded frame counter. The component caches its
divisor in Awake. At frame 20 with divisor 7, the values are 2 and 6.

The sample explicitly validates the serialized divisor and wraps its counter
at uint.MaxValue. It disables itself on invalid initialization. Its asmdef
references StrengthReduce and keeps unsafe code disabled.

## IL2CPP and device validation

The [IL2CPP reference](https://docs.unity3d.com/6000.3/Documentation/Manual/IL2CPP.html)
describes conversion of managed assemblies into C++ and native compilation.
The runtime uses explicit precondition, carry, borrow, narrowing, and shift
checks. It has no array indexing, unsafe code, pointer dereference, interop,
aliasing annotation, or check-disabling IL2CPP option.

Run the sample and numerical vectors on the actual target player using its
production compiler settings before relying on a backend result. Preserve
exception support and required validation. A backend must honor the C# and IL
control-flow and unsigned-arithmetic contracts. Source guards cannot establish
correctness of an untested or miscompiling compiler. Burst compatibility is
not claimed; its exception and API restrictions need separate validation.

## Maintained Unity baseline

The maintained branches are Unity 6.6 stable and Unity 6.3 LTS. The release
listing currently identifies 6000.6.9f1 and 6000.3.28f1 respectively. Refresh
these patch versions as their branches advance; when Unity publishes a new
stable or LTS branch, move the corresponding baseline forward.

The package manifest's 6000.3 value is the UPM compatibility floor required for
the maintained LTS branch. It is not a support promise for every intervening
Editor version. Older branches, previews, and alpha/beta releases are outside
the maintained baseline. Execution evidence remains specific to the Editor
version, backend, architecture, and configuration actually tested.
