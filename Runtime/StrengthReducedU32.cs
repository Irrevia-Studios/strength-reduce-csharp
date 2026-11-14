// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedU32 : System.IEquatable<StrengthReducedU32>
    {
        private readonly ulong _multiplier;
        private readonly uint _divisor;
        private readonly int _shift;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedU32(uint divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            _shift = powerOfTwo ? WideMath.TrailingZeros(divisor) : 0;
            _multiplier = powerOfTwo ? (ulong)0 : WideMath.Add64(ulong.MaxValue / (ulong)divisor, 1);
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _divisor != 0; }

        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint Divide(uint numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow32(WideMath.ShiftRight64(numerator, _shift)); }
            // Products have 32-bit factors; the widened sum is checked explicitly.
            ulong high = (ulong)numerator * (_multiplier >> 32);
            ulong low = ((ulong)numerator * ((ulong)_multiplier & uint.MaxValue)) >> 32;
            return WideMath.Narrow32(WideMath.Add64(high, low) >> 32);
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint Remainder(uint numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.Narrow32((ulong)numerator & ((ulong)_divisor - 1)); }
            ulong residue = WideMath.Multiply64(_multiplier, numerator).Low;
            return WideMath.Narrow32(WideMath.Multiply64(residue, _divisor).High);
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (uint Quotient, uint Remainder) DivRem(uint numerator)
        {
            uint quotient = Divide(numerator);
            (uint Quotient, uint Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = WideMath.Narrow32(WideMath.Remainder64(numerator, quotient, _divisor));
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (uint Quotient, uint Remainder) DivRem(uint numerator, StrengthReducedU32 divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint operator /(uint numerator, StrengthReducedU32 divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint operator %(uint numerator, StrengthReducedU32 divisor) => divisor.Remainder(numerator);
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedU32 other) => _divisor.Equals(other._divisor);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedU32 other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _divisor.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedU32 left, StrengthReducedU32 right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedU32 left, StrengthReducedU32 right) => !left.Equals(right);

    }
}
