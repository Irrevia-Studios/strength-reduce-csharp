// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedU16 : System.IEquatable<StrengthReducedU16>
    {
        private readonly uint _multiplier;
        private readonly ushort _divisor;
        private readonly int _shift;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedU16(ushort divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (uint)0 : WideMath.Narrow32(WideMath.Add64(uint.MaxValue / (ulong)divisor, 1));
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _divisor != 0; }

        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort Divide(ushort numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow16(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 16-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * (_multiplier >> 16);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & ushort.MaxValue)) >> 16;
            return WideMath.Narrow16(WideMath.Add64(high, low) >> 16);
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort Remainder(ushort numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow16((ulong)numerator & ((ulong)_divisor - 1)); }
            ushort quotient = Divide(numerator);
            return WideMath.Narrow16(WideMath.Remainder64(numerator, quotient, _divisor));
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (ushort Quotient, ushort Remainder) DivRem(ushort numerator)
        {
            ushort quotient = Divide(numerator);
            (ushort Quotient, ushort Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = WideMath.Narrow16(WideMath.Remainder64(numerator, quotient, _divisor));
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (ushort Quotient, ushort Remainder) DivRem(ushort numerator, StrengthReducedU16 divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort operator /(ushort numerator, StrengthReducedU16 divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort operator %(ushort numerator, StrengthReducedU16 divisor) => divisor.Remainder(numerator);
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedU16 other) => _divisor.Equals(other._divisor);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedU16 other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _divisor.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedU16 left, StrengthReducedU16 right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedU16 left, StrengthReducedU16 right) => !left.Equals(right);

    }
}
