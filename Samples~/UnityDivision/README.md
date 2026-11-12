# Unsigned frame groups

Import this sample from the package's Samples list. Drag DivisionExample.prefab
into a scene and enter Play mode. The component caches its divisor in Awake and
updates Current Group and Frame In Group once per frame. With Frames Per Group
set to 7, frame 20 has group 2 and offset 6. The counter wraps explicitly after
uint.MaxValue. A nonpositive divisor disables the component before division.

The example uses the StrengthReduce runtime assembly and UnityEngine only.
It does not require unsafe code, native plugins, or an external package.
Changing Frames Per Group during Play mode does not rebuild the cached divisor;
set it before entering Play mode.
