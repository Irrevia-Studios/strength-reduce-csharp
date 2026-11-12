// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of the strength_reduce native-size API; see docs/PORTING.md.
using System;

namespace StrengthReduce
{
    public readonly struct StrengthReducedUSize
    {
        private readonly StrengthReducedU64 _reduced;

        public StrengthReducedUSize(UIntPtr divisor)
        {
            RequireNativeWidth();
            _reduced = new StrengthReducedU64(divisor.ToUInt64());
        }

        public bool IsValid => _reduced.IsValid;
        public UIntPtr Get() => ToNative(_reduced.Get());

        public UIntPtr Divide(UIntPtr numerator)
        {
            RequireNativeWidth();
            return ToNative(_reduced.Divide(numerator.ToUInt64()));
        }

        public UIntPtr Remainder(UIntPtr numerator)
        {
            RequireNativeWidth();
            return ToNative(_reduced.Remainder(numerator.ToUInt64()));
        }

        public (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator)
        {
            RequireNativeWidth();
            (ulong quotient, ulong remainder) = _reduced.DivRem(numerator.ToUInt64());
            return (ToNative(quotient), ToNative(remainder));
        }

        public static (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator, StrengthReducedUSize divisor)
            => divisor.DivRem(numerator);
        public static UIntPtr operator /(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Divide(numerator);
        public static UIntPtr operator %(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Remainder(numerator);

        private static void RequireNativeWidth()
        {
            if (UIntPtr.Size != 4 && UIntPtr.Size != 8)
            {
                throw new PlatformNotSupportedException("Native-size division requires a 32-bit or 64-bit process.");
            }
        }

        private static UIntPtr ToNative(ulong value)
        {
            RequireNativeWidth();
            if (UIntPtr.Size == 4)
            {
                uint narrowed = WideMath.Narrow32(value);
                return new UIntPtr(narrowed);
            }

            return new UIntPtr(value);
        }
    }
}
