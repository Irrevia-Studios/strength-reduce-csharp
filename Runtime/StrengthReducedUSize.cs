// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of the strength_reduce native-size API; see docs/PORTING.md.
using System;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedUSize : System.IEquatable<StrengthReducedUSize>
    {
        private readonly StrengthReducedU64 _reduced;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedUSize(UIntPtr divisor)
        {
            RequireNativeWidth();
            _reduced = new StrengthReducedU64(divisor.ToUInt64());
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid => _reduced.IsValid;
        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        public UIntPtr Get() => ToNative(_reduced.Get());

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        public UIntPtr Divide(UIntPtr numerator)
        {
            RequireNativeWidth();
            return ToNative(_reduced.Divide(numerator.ToUInt64()));
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        public UIntPtr Remainder(UIntPtr numerator)
        {
            RequireNativeWidth();
            return ToNative(_reduced.Remainder(numerator.ToUInt64()));
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        public (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator)
        {
            RequireNativeWidth();
            (ulong quotient, ulong remainder) = _reduced.DivRem(numerator.ToUInt64());
            return (ToNative(quotient), ToNative(remainder));
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        public static (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator, StrengthReducedUSize divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        public static UIntPtr operator /(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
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
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedUSize other) => _reduced.Equals(other._reduced);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedUSize other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _reduced.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedUSize left, StrengthReducedUSize right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedUSize left, StrengthReducedUSize right) => !left.Equals(right);

    }
}
