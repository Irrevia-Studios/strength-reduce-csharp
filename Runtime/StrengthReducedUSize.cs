// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of the strength_reduce native-size API; see docs/PORTING.md.
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedUSize : System.IEquatable<StrengthReducedUSize>
    {
        private readonly StrengthReducedU64 _reduced;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedUSize(UIntPtr divisor)
        {
            ValidateNativeWidth(UIntPtr.Size);
            _reduced = new StrengthReducedU64((ulong)(nuint)divisor);
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _reduced.IsValid; }
        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UIntPtr Get() => ToNative(_reduced.Get());

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UIntPtr Divide(UIntPtr numerator)
        {
            RequireInitialized();
            return ToNative(_reduced.Divide((ulong)(nuint)numerator));
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UIntPtr Remainder(UIntPtr numerator)
        {
            RequireInitialized();
            return ToNative(_reduced.Remainder((ulong)(nuint)numerator));
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator)
        {
            RequireInitialized();
            (ulong quotient, ulong remainder) = _reduced.DivRem((ulong)(nuint)numerator);
            (UIntPtr Quotient, UIntPtr Remainder) result = default;
            result.Quotient = ToNative(quotient);
            result.Remainder = ToNative(remainder);
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (UIntPtr Quotient, UIntPtr Remainder) DivRem(UIntPtr numerator, StrengthReducedUSize divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UIntPtr operator /(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UIntPtr operator %(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Remainder(numerator);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void RequireInitialized()
        {
            if (!_reduced.IsValid) { throw CreateNativeWidthException(0); }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ValidateNativeWidth(int width)
        {
            if (width != 4 && width != 8) { throw CreateNativeWidthException(width); }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SuppressMessage("Maintainability", "CA1508:Avoid dead conditional code",
            Justification = "Native integer width selects explicit narrowing on 32-bit targets.")]
        private static UIntPtr ToNative(ulong value)
        {
            if ((ulong)(~(nuint)0) == uint.MaxValue)
            {
                uint narrowed = WideMath.Narrow32(value);
                return (nuint)narrowed;
            }

            return (nuint)value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Exception CreateNativeWidthException(int width)
        {
            if (width == 0)
            {
                int actualWidth = UIntPtr.Size;
                if (actualWidth == 4 || actualWidth == 8) { return WideMath.CreateUninitializedException(); }
            }

            return new PlatformNotSupportedException("Native-size division requires a 32-bit or 64-bit process.");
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
