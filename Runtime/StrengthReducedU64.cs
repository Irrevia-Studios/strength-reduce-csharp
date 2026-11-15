// SPDX-License-Identifier: MIT OR Apache-2.0
// C# rewrite of strength_reduce 0.2.4; see COPYRIGHT and docs/PORTING.md.
using System.Runtime.CompilerServices;

namespace StrengthReduce
{
    /// <summary>Caches a nonzero unsigned divisor for repeated division and remainder.</summary>
    public readonly struct StrengthReducedU64 : System.IEquatable<StrengthReducedU64>
    {
        private readonly ulong _multiplier;
        private readonly bool _increment;
        private readonly ulong _divisor;
        private readonly int _shift;

        /// <summary>Creates a reciprocal divisor; zero is rejected explicitly.</summary>
        public StrengthReducedU64(ulong divisor)
        {
            WideMath.RequireNonzero(divisor);
            _divisor = divisor;
            bool powerOfTwo = WideMath.IsPowerOfTwo(divisor);
            if (powerOfTwo)
            {
                _shift = WideMath.TrailingZeros(divisor);
                _multiplier = 0;
                _increment = false;
            }
            else
            {
                (ulong multiplier, int shift, bool increment) = WideMath.Reciprocal64(divisor);
                _multiplier = multiplier;
                _shift = shift;
                _increment = increment;
            }
        }

        /// <summary>Reports whether the divisor has been initialized.</summary>
        public bool IsValid { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => _divisor != 0; }

        /// <summary>Returns the original divisor; an uninitialized value is rejected.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong Get()
        {
            WideMath.RequireInitialized(_divisor);
            return _divisor;
        }

        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong Divide(ulong numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return WideMath.ShiftRight64(numerator, _shift); }
            if (_increment)
            {
                if (numerator == ulong.MaxValue) { return WideMath.ShiftRight64(_multiplier, _shift); }
                numerator += 1;
            }

            ulong quotient = WideMath.Multiply64(numerator, _multiplier).High;
            return WideMath.ShiftRight64(quotient, _shift);
        }

        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong Remainder(ulong numerator)
        {
            WideMath.RequireInitialized(_divisor);
            if (_multiplier == 0) { return numerator & (_divisor - 1); }
            return WideMath.Remainder64(numerator, Divide(numerator), _divisor);
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (ulong Quotient, ulong Remainder) DivRem(ulong numerator)
        {
            ulong quotient = Divide(numerator);
            (ulong Quotient, ulong Remainder) result = default;
            result.Quotient = quotient;
            result.Remainder = WideMath.Remainder64(numerator, quotient, _divisor);
            return result;
        }

        /// <summary>Returns the quotient and remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (ulong Quotient, ulong Remainder) DivRem(ulong numerator, StrengthReducedU64 divisor)
            => divisor.DivRem(numerator);
        /// <summary>Returns the truncated unsigned quotient after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong operator /(ulong numerator, StrengthReducedU64 divisor) => divisor.Divide(numerator);
        /// <summary>Returns the unsigned remainder after validating initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong operator %(ulong numerator, StrengthReducedU64 divisor) => divisor.Remainder(numerator);
        /// <summary>Reports whether two values represent the same divisor, including default values.</summary>
        public bool Equals(StrengthReducedU64 other) => _divisor.Equals(other._divisor);
        /// <summary>Reports whether the object represents the same divisor value.</summary>
        public override bool Equals(object? obj) => obj is StrengthReducedU64 other && Equals(other);
        /// <summary>Returns a hash of the represented divisor value.</summary>
        public override int GetHashCode() => _divisor.GetHashCode();
        /// <summary>Compares represented divisor values, including default values.</summary>
        public static bool operator ==(StrengthReducedU64 left, StrengthReducedU64 right) => left.Equals(right);
        /// <summary>Compares represented divisor values for inequality.</summary>
        public static bool operator !=(StrengthReducedU64 left, StrengthReducedU64 right) => !left.Equals(right);

    }
}
