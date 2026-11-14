// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedU8 : System.IEquatable<StrengthReducedU8>
    {
        private readonly ushort _multiplier;
        private readonly byte _divisor;
        private readonly int _shift;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedU8(byte divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (ushort)0 : WideMath.Narrow16(WideMath.Add64(ushort.MaxValue / (ulong)divisor, 1));
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _divisor != 0; }

        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Divide(byte numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow8(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 8-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * ((ulong)_multiplier >> 8);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & byte.MaxValue)) >> 8;
            return WideMath.Narrow8(WideMath.Add64(high, low) >> 8);
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Remainder(byte numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow8((ulong)numerator & ((ulong)_divisor - 1)); }
            ulong residue = ((ulong)_multiplier * numerator) & ushort.MaxValue;
            return WideMath.Narrow8((residue * _divisor) >> 16);
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (byte Quotient, byte Remainder) DivRem(byte numerator)
        {
            byte quotient = Divide(numerator);
            (byte Quotient, byte Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = WideMath.Narrow8(WideMath.Remainder64(numerator, quotient, _divisor));
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (byte Quotient, byte Remainder) DivRem(byte numerator, StrengthReducedU8 divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte operator /(byte numerator, StrengthReducedU8 divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte operator %(byte numerator, StrengthReducedU8 divisor) => divisor.Remainder(numerator);
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedU8 other) => _divisor.Equals(other._divisor);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedU8 other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _divisor.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedU8 left, StrengthReducedU8 right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedU8 left, StrengthReducedU8 right) => !left.Equals(right);

    }
}
