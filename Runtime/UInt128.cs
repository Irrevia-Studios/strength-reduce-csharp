// SPDX-License-Identifier: MIT OR Apache-2.0
// Portable C# arithmetic representation; see COPYRIGHT and docs/PORTING.md.
using System;
using System.Globalization;

namespace StrengthReduce
{
    public readonly struct UInt128 : IEquatable<UInt128>, IComparable<UInt128>
    {
        public UInt128(ulong high, ulong low)
        {
            High = high;
            Low = low;
        }

        public UInt128(ulong low) : this(0, low) { }

        public ulong High { get; }
        public ulong Low { get; }
        public bool IsZero => (High | Low) == 0;
        public static UInt128 Zero => default;
        public static UInt128 One => new UInt128(1);
        public static UInt128 MaxValue => new UInt128(ulong.MaxValue, ulong.MaxValue);

        public static (UInt128 Quotient, UInt128 Remainder) DivRem(UInt128 numerator, UInt128 divisor)
            => WideMath.DivRem128(numerator, divisor);

        public int CompareTo(UInt128 other)
        {
            int high = High.CompareTo(other.High);
            return high != 0 ? high : Low.CompareTo(other.Low);
        }

        public bool Equals(UInt128 other) => High == other.High && Low == other.Low;
        public override bool Equals(object? obj) => obj is UInt128 other && Equals(other);
        public override int GetHashCode() => High.GetHashCode() ^ Low.GetHashCode();

        public override string ToString()
            => "0x" + High.ToString("x16", CultureInfo.InvariantCulture)
                + Low.ToString("x16", CultureInfo.InvariantCulture);

        public static bool operator ==(UInt128 left, UInt128 right) => left.Equals(right);
        public static bool operator !=(UInt128 left, UInt128 right) => !left.Equals(right);
        public static bool operator <(UInt128 left, UInt128 right) => left.CompareTo(right) < 0;
        public static bool operator >(UInt128 left, UInt128 right) => left.CompareTo(right) > 0;
        public static bool operator <=(UInt128 left, UInt128 right) => left.CompareTo(right) <= 0;
        public static bool operator >=(UInt128 left, UInt128 right) => left.CompareTo(right) >= 0;
        public static UInt128 operator &(UInt128 left, UInt128 right)
            => new UInt128(left.High & right.High, left.Low & right.Low);
        public static UInt128 operator |(UInt128 left, UInt128 right)
            => new UInt128(left.High | right.High, left.Low | right.Low);
        public static UInt128 operator ^(UInt128 left, UInt128 right)
            => new UInt128(left.High ^ right.High, left.Low ^ right.Low);
        public static UInt128 operator ~(UInt128 value) => new UInt128(~value.High, ~value.Low);
        public static UInt128 operator <<(UInt128 value, int count) => WideMath.ShiftLeft128(value, count);
        public static UInt128 operator >>(UInt128 value, int count) => WideMath.ShiftRight128(value, count);
        public static UInt128 operator +(UInt128 left, UInt128 right) => WideMath.Add128(left, right);
        public static UInt128 operator -(UInt128 left, UInt128 right) => WideMath.Subtract128(left, right);

        public static UInt128 operator *(UInt128 left, UInt128 right)
        {
            UInt256 product = WideMath.Multiply128(left, right);
            if (!product.High.IsZero)
            {
                throw new OverflowException("The unsigned 128-bit product exceeds its range.");
            }

            return product.Low;
        }

        public static UInt128 operator /(UInt128 left, UInt128 right) => DivRem(left, right).Quotient;
        public static UInt128 operator %(UInt128 left, UInt128 right) => DivRem(left, right).Remainder;
    }
}
