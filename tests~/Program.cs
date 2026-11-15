// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using StrengthReduce;
using StrengthReduceChecks;
using U128 = StrengthReduce.UInt128;

internal static class Program
{
    private static long _cases;
    private static long _assertions;
    private static ulong _state = 0x6a09e667f3bcc909UL;
    private static readonly BigInteger Mask128 = (BigInteger.One << 128) - 1;

    private static int Main(string[] args)
    {
        InvalidValues();
        if (args.Length == 2 && args[0] == "--il")
        {
            IlChecks.Dump(args[1]);
            IlChecks.Run(Check);
            return 0;
        }
        if (args.Length > 0 && args[0] == "--codegen")
        {
            ulong input = args.Length > 1 ? ulong.Parse(args[1], CultureInfo.InvariantCulture) : ulong.MaxValue;
            Console.WriteLine(Probe8((byte)(input & byte.MaxValue), new StrengthReducedU8(7)));
            Console.WriteLine(Probe16((ushort)(input & ushort.MaxValue), new StrengthReducedU16(7)));
            Console.WriteLine(Probe32((uint)(input & uint.MaxValue), new StrengthReducedU32(7)));
            Console.WriteLine(Probe64(input, new StrengthReducedU64(7)));
            Console.WriteLine(Probe128(new U128(1, input), new StrengthReducedU128(new U128(7))));
            UIntPtr native = UIntPtr.Size == 4 ? new UIntPtr((uint)(input & uint.MaxValue)) : new UIntPtr(input);
            Console.WriteLine(ProbeSize(native, new StrengthReducedUSize(new UIntPtr(7))));
            Console.WriteLine(ProbeRemainder8((byte)(input & byte.MaxValue), new StrengthReducedU8(7)));
            Console.WriteLine(ProbeRemainder16((ushort)(input & ushort.MaxValue), new StrengthReducedU16(7)));
            Console.WriteLine(ProbeRemainder32((uint)(input & uint.MaxValue), new StrengthReducedU32(7)));
            Console.WriteLine(ProbeRemainder64(input, new StrengthReducedU64(7)));
            Console.WriteLine(ProbeRemainder128(new U128(1, input), new StrengthReducedU128(new U128(7))));
            Console.WriteLine(ProbeRemainderSize(native, new StrengthReducedUSize(new UIntPtr(7))));
            Console.WriteLine(ProbeShift(new U128(1, input), 65));
            return 0;
        }

        Exhaustive8();
        Exhaustive16();
        BoundaryAndRandom();
        ReciprocalRoundingBoundaries();
        WideArithmetic();
        ConcurrentCopiesAndAllocations();
        UnitySampleChecks.Run(Check);
        if (args.Length > 0) { RustVectors(args[0]); }
        IlChecks.Run(Check);
        Console.WriteLine("PASS cases=" + _cases.ToString(CultureInfo.InvariantCulture)
            + " assertions=" + _assertions.ToString(CultureInfo.InvariantCulture)
            + " pointer_bits=" + (UIntPtr.Size * 8).ToString(CultureInfo.InvariantCulture));
        return 0;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static byte Probe8(byte numerator, StrengthReducedU8 divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ushort Probe16(ushort numerator, StrengthReducedU16 divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static uint Probe32(uint numerator, StrengthReducedU32 divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static U128 Probe128(U128 numerator, StrengthReducedU128 divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static UIntPtr ProbeSize(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static byte ProbeRemainder8(byte numerator, StrengthReducedU8 divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ushort ProbeRemainder16(ushort numerator, StrengthReducedU16 divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static uint ProbeRemainder32(uint numerator, StrengthReducedU32 divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ulong ProbeRemainder64(ulong numerator, StrengthReducedU64 divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static U128 ProbeRemainder128(U128 numerator, StrengthReducedU128 divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static UIntPtr ProbeRemainderSize(UIntPtr numerator, StrengthReducedUSize divisor) => divisor.Remainder(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ulong Probe64(ulong numerator, StrengthReducedU64 divisor) => divisor.Divide(numerator);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static U128 ProbeShift(U128 value, int count) => value >> count;

    private static void Check(bool condition, string label)
    {
        _assertions++;
        if (!condition) { throw new InvalidOperationException(label); }
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { _assertions++; return; }
        throw new InvalidOperationException("Expected " + typeof(T).Name);
    }

    private static void InvalidValues()
    {
        Throws<DivideByZeroException>(() => _ = new StrengthReducedU8(0));
        Throws<DivideByZeroException>(() => _ = new StrengthReducedU16(0));
        Throws<DivideByZeroException>(() => _ = new StrengthReducedU32(0));
        Throws<DivideByZeroException>(() => _ = new StrengthReducedU64(0));
        Throws<DivideByZeroException>(() => _ = new StrengthReducedU128(U128.Zero));
        Throws<DivideByZeroException>(() => _ = new StrengthReducedUSize(UIntPtr.Zero));
        Throws<DivideByZeroException>(() => _ = U128.One / U128.Zero);
        Throws<DivideByZeroException>(() => _ = U128.One % U128.Zero);
        Throws<DivideByZeroException>(() => _ = U128.DivRem(U128.One, U128.Zero));

        StrengthReducedU8 a = default;
        StrengthReducedU16 b = default;
        StrengthReducedU32 c = default;
        StrengthReducedU64 d = default;
        StrengthReducedU128 e = default;
        StrengthReducedUSize f = default;
        Check(!a.IsValid && !b.IsValid && !c.IsValid && !d.IsValid && !e.IsValid && !f.IsValid, "default validity");
        Throws<InvalidOperationException>(() => _ = a.Get());
        Throws<InvalidOperationException>(() => _ = a.Divide(1));
        Throws<InvalidOperationException>(() => _ = a.Remainder(1));
        Throws<InvalidOperationException>(() => _ = a.DivRem(1));
        Throws<InvalidOperationException>(() => _ = StrengthReducedU8.DivRem(1, a));
        Throws<InvalidOperationException>(() => _ = (byte)1 / a);
        Throws<InvalidOperationException>(() => _ = (byte)1 % a);
        Throws<InvalidOperationException>(() => _ = b.Get());
        Throws<InvalidOperationException>(() => _ = b.Divide(1));
        Throws<InvalidOperationException>(() => _ = b.Remainder(1));
        Throws<InvalidOperationException>(() => _ = b.DivRem(1));
        Throws<InvalidOperationException>(() => _ = StrengthReducedU16.DivRem(1, b));
        Throws<InvalidOperationException>(() => _ = (ushort)1 / b);
        Throws<InvalidOperationException>(() => _ = (ushort)1 % b);
        Throws<InvalidOperationException>(() => _ = c.Get());
        Throws<InvalidOperationException>(() => _ = c.Divide(1));
        Throws<InvalidOperationException>(() => _ = c.Remainder(1));
        Throws<InvalidOperationException>(() => _ = c.DivRem(1));
        Throws<InvalidOperationException>(() => _ = StrengthReducedU32.DivRem(1, c));
        Throws<InvalidOperationException>(() => _ = 1U / c);
        Throws<InvalidOperationException>(() => _ = 1U % c);
        Throws<InvalidOperationException>(() => _ = d.Get());
        Throws<InvalidOperationException>(() => _ = d.Divide(1));
        Throws<InvalidOperationException>(() => _ = d.Remainder(1));
        Throws<InvalidOperationException>(() => _ = d.DivRem(1));
        Throws<InvalidOperationException>(() => _ = StrengthReducedU64.DivRem(1, d));
        Throws<InvalidOperationException>(() => _ = 1UL / d);
        Throws<InvalidOperationException>(() => _ = 1UL % d);
        Throws<InvalidOperationException>(() => _ = e.Get());
        Throws<InvalidOperationException>(() => _ = e.Divide(U128.One));
        Throws<InvalidOperationException>(() => _ = e.Remainder(U128.One));
        Throws<InvalidOperationException>(() => _ = e.DivRem(U128.One));
        Throws<InvalidOperationException>(() => _ = StrengthReducedU128.DivRem(U128.One, e));
        Throws<InvalidOperationException>(() => _ = U128.One / e);
        Throws<InvalidOperationException>(() => _ = U128.One % e);
        Throws<InvalidOperationException>(() => _ = f.Get());
        Throws<InvalidOperationException>(() => _ = f.Divide(new UIntPtr(1U)));
        Throws<InvalidOperationException>(() => _ = f.Remainder(new UIntPtr(1U)));
        Throws<InvalidOperationException>(() => _ = f.DivRem(new UIntPtr(1U)));
        Throws<InvalidOperationException>(() => _ = StrengthReducedUSize.DivRem(new UIntPtr(1U), f));
        Throws<InvalidOperationException>(() => _ = new UIntPtr(1U) / f);
        Throws<InvalidOperationException>(() => _ = new UIntPtr(1U) % f);

        foreach (int count in new[] { -1, 128, 129, int.MinValue, int.MaxValue })
        {
            Throws<ArgumentOutOfRangeException>(() => _ = U128.One << count);
            Throws<ArgumentOutOfRangeException>(() => _ = U128.One >> count);
        }

        Throws<OverflowException>(() => _ = U128.MaxValue + U128.One);
        Throws<OverflowException>(() => _ = U128.Zero - U128.One);
        Throws<OverflowException>(() => _ = U128.MaxValue * new U128(2));
        Check(default(U128).IsZero, "default UInt128 is valid zero");
        Check(new U128(1, 0) > new U128(ulong.MaxValue), "limb comparison");
        Check(new U128(1).Equals((object)new U128(1)), "boxed equality");
        Check(!new U128(1).Equals(null), "null equality");
        Check(U128.MaxValue.ToString() == "0xffffffffffffffffffffffffffffffff", "invariant formatting");
        Check(new StrengthReducedU8(7) == new StrengthReducedU8(7) && new StrengthReducedU8(7) != default, "u8 value equality");
        Check(new StrengthReducedU16(7) == new StrengthReducedU16(7) && new StrengthReducedU16(7) != default, "u16 value equality");
        Check(new StrengthReducedU32(7) == new StrengthReducedU32(7) && new StrengthReducedU32(7) != default, "u32 value equality");
        Check(new StrengthReducedU64(7) == new StrengthReducedU64(7) && new StrengthReducedU64(7) != default, "u64 value equality");
        Check(new StrengthReducedU128(new U128(7)) == new StrengthReducedU128(new U128(7)) && new StrengthReducedU128(new U128(7)) != default, "u128 value equality");
        Check(new StrengthReducedUSize(new UIntPtr(7U)) == new StrengthReducedUSize(new UIntPtr(7U)) && new StrengthReducedUSize(new UIntPtr(7U)) != default, "native value equality");
        Check(a.Equals(default) && b.Equals(default) && c.Equals(default) && d.Equals(default) && e.Equals(default) && f.Equals(default), "default divisor equality is a query");
    }

    private static void Exhaustive8()
    {
        for (int divisor = 1; divisor <= byte.MaxValue; divisor++)
        {
            var reduced = new StrengthReducedU8((byte)divisor);
            for (int numerator = 0; numerator <= byte.MaxValue; numerator++)
            {
                Check8((byte)numerator, (byte)divisor, reduced);
            }
        }

        Console.WriteLine("PASS exhaustive u8 pairs=65280");
    }

    private static void Check8(byte numerator, byte divisor, StrengthReducedU8 reduced)
    {
        int quotient = numerator / divisor;
        int remainder = numerator % divisor;
        Check(reduced.IsValid && reduced.Get() == divisor, "u8 divisor");
        Check(numerator / reduced == quotient && numerator % reduced == remainder, "u8 operators");
        Check(reduced.Divide(numerator) == quotient && reduced.Remainder(numerator) == remainder, "u8 methods");
        Check(reduced.DivRem(numerator) == (quotient, remainder), "u8 combined");
        Check(StrengthReducedU8.DivRem(numerator, reduced) == (quotient, remainder), "u8 static combined");
        _cases++;
    }

    private static void Exhaustive16()
    {
        for (int divisor = 1; divisor <= ushort.MaxValue; divisor++)
        {
            var reduced = new StrengthReducedU16((ushort)divisor);
            foreach (int numerator in new[] { 0, 1, divisor - 1, divisor, Math.Min(divisor + 1, ushort.MaxValue), 65534, 65535 })
            {
                Check16((ushort)numerator, (ushort)divisor, reduced);
            }
        }

        foreach (ushort divisor in new ushort[] { 1, 2, 3, 7, 255, 256, 257, 32767, 32768, 65535 })
        {
            var reduced = new StrengthReducedU16(divisor);
            for (int numerator = 0; numerator <= ushort.MaxValue; numerator++)
            {
                Check16((ushort)numerator, divisor, reduced);
            }
        }

        Console.WriteLine("PASS all u16 divisors with boundaries and all numerators for ten divisors");
    }

    private static void Check16(ushort numerator, ushort divisor, StrengthReducedU16 reduced)
    {
        int quotient = numerator / divisor;
        int remainder = numerator % divisor;
        Check(reduced.IsValid && reduced.Get() == divisor, "u16 divisor");
        Check(numerator / reduced == quotient && numerator % reduced == remainder, "u16 operators");
        Check(reduced.Divide(numerator) == quotient && reduced.Remainder(numerator) == remainder, "u16 methods");
        Check(reduced.DivRem(numerator) == (quotient, remainder), "u16 combined");
        Check(StrengthReducedU16.DivRem(numerator, reduced) == (quotient, remainder), "u16 static combined");
        _cases++;
    }

    private static void Check32(uint numerator, uint divisor)
    {
        var reduced = new StrengthReducedU32(divisor);
        uint quotient = numerator / divisor;
        uint remainder = numerator % divisor;
        Check(reduced.IsValid && reduced.Get() == divisor, "u32 divisor");
        Check(numerator / reduced == quotient && numerator % reduced == remainder, "u32 operators");
        Check(reduced.Divide(numerator) == quotient && reduced.Remainder(numerator) == remainder, "u32 methods");
        Check(reduced.DivRem(numerator) == (quotient, remainder), "u32 combined");
        Check(StrengthReducedU32.DivRem(numerator, reduced) == (quotient, remainder), "u32 static combined");
        _cases++;
    }

    private static void Check64(ulong numerator, ulong divisor)
    {
        var reduced = new StrengthReducedU64(divisor);
        ulong quotient = numerator / divisor;
        ulong remainder = numerator % divisor;
        Check(reduced.IsValid && reduced.Get() == divisor, "u64 divisor");
        Check(numerator / reduced == quotient && numerator % reduced == remainder, "u64 operators");
        Check(reduced.Divide(numerator) == quotient && reduced.Remainder(numerator) == remainder, "u64 methods");
        Check(reduced.DivRem(numerator) == (quotient, remainder), "u64 combined");
        Check(StrengthReducedU64.DivRem(numerator, reduced) == (quotient, remainder), "u64 static combined");
        if (UIntPtr.Size == 8 || (numerator <= uint.MaxValue && divisor <= uint.MaxValue))
        {
            var nativeNumerator = new UIntPtr(numerator);
            var native = new StrengthReducedUSize(new UIntPtr(divisor));
            Check(native.IsValid && native.Get().ToUInt64() == divisor, "native divisor");
            Check((nativeNumerator / native).ToUInt64() == quotient, "native quotient");
            Check((nativeNumerator % native).ToUInt64() == remainder, "native remainder");
            (UIntPtr q, UIntPtr r) = native.DivRem(nativeNumerator);
            Check(q.ToUInt64() == quotient && r.ToUInt64() == remainder, "native combined");
            Check(StrengthReducedUSize.DivRem(nativeNumerator, native) == (q, r), "native static combined");
        }

        _cases++;
    }

    private static BigInteger Big(U128 value) => ((BigInteger)value.High << 64) | value.Low;

    private static U128 Small(BigInteger value)
    {
        Check(value >= 0 && value <= Mask128, "oracle conversion range");
        return new U128((ulong)(value >> 64), (ulong)(value & ulong.MaxValue));
    }

    private static void Check128(U128 numerator, U128 divisor)
    {
        var reduced = new StrengthReducedU128(divisor);
        BigInteger quotient = BigInteger.DivRem(Big(numerator), Big(divisor), out BigInteger remainder);
        U128 expectedQ = Small(quotient);
        U128 expectedR = Small(remainder);
        Check(reduced.IsValid && reduced.Get() == divisor, "u128 divisor");
        Check(numerator / reduced == expectedQ && numerator % reduced == expectedR, "u128 operators");
        Check(reduced.Divide(numerator) == expectedQ && reduced.Remainder(numerator) == expectedR, "u128 methods");
        Check(reduced.DivRem(numerator) == (expectedQ, expectedR), "u128 combined");
        Check(StrengthReducedU128.DivRem(numerator, reduced) == (expectedQ, expectedR), "u128 static combined");
        Check(U128.DivRem(numerator, divisor) == (expectedQ, expectedR), "general u128 combined");
        Check(numerator / divisor == expectedQ && numerator % divisor == expectedR, "general u128 operators");
        Check(Big(expectedQ) * Big(divisor) + Big(expectedR) == Big(numerator) && expectedR < divisor, "u128 identity");
        _cases++;
    }

    private static SortedSet<BigInteger> Edges(int width)
    {
        var edges = new SortedSet<BigInteger> { 0, 1, 2, 3, 5, 7 };
        BigInteger max = (BigInteger.One << width) - 1;
        edges.Add(max);
        edges.Add(max - 1);
        for (int bit = 0; bit < width; bit++)
        {
            BigInteger value = BigInteger.One << bit;
            edges.Add(value - 1);
            edges.Add(value);
            if (value < max) { edges.Add(value + 1); }
        }

        return edges;
    }

    private static ulong Next()
    {
        _state ^= _state << 13;
        _state ^= _state >> 7;
        _state ^= _state << 17;
        return _state;
    }

    private static void BoundaryAndRandom()
    {
        foreach (int width in new[] { 32, 64, 128 })
        {
            SortedSet<BigInteger> values = Edges(width);
            foreach (BigInteger divisor in values)
            {
                if (divisor.IsZero) { continue; }
                foreach (BigInteger numerator in values)
                {
                    if (width == 32) { Check32((uint)numerator, (uint)divisor); }
                    else if (width == 64) { Check64((ulong)numerator, (ulong)divisor); }
                    else { Check128(Small(numerator), Small(divisor)); }
                }
            }
        }

        for (int i = 0; i < 30000; i++)
        {
            uint d32 = (uint)(Next() & uint.MaxValue);
            Check32((uint)(Next() & uint.MaxValue), d32 == 0 ? 1U : d32);
            ulong d64 = Next();
            Check64(Next(), d64 == 0 ? 1UL : d64);
        }

        for (int i = 0; i < 10000; i++)
        {
            U128 numerator = new U128(Next(), Next());
            U128 divisor = new U128(Next(), Next());
            Check128(numerator, divisor.IsZero ? U128.One : divisor);
            Check128(numerator, new U128(Next() | 1));
            Check128(numerator, new U128((Next() & ushort.MaxValue) + 1));
            Check128(numerator, new U128(Next() & uint.MaxValue, Next() | 1));
        }

        Console.WriteLine("PASS power boundaries, maxima, and deterministic random vectors");
    }

    private static void ReciprocalRoundingBoundaries()
    {
        foreach (int width in new[] { 64, 128 })
        {
            BigInteger maximum = (BigInteger.One << width) - 1;
            foreach (BigInteger divisor in Edges(width))
            {
                if (divisor.IsZero) { continue; }
                foreach (BigInteger numerator in new[] {
                    maximum, maximum - 1, (BigInteger.One << 64) - 1,
                    (BigInteger.One << 65) - 1, maximum - (BigInteger.One << 64),
                    (BigInteger.One << 96) - 1, BigInteger.One << 96, (BigInteger.One << 96) + 1
                })
                {
                    if (numerator < 0 || numerator > maximum) { continue; }
                    if (width == 64) { Check64((ulong)numerator, (ulong)divisor); }
                    else { Check128(Small(numerator), Small(divisor)); }
                }

                BigInteger lastQuotient = maximum / divisor;
                var quotients = new SortedSet<BigInteger> { 0, 1, 2, 3, lastQuotient, lastQuotient / 2 };
                if (lastQuotient > 0) { quotients.Add(lastQuotient - 1); }
                foreach (BigInteger quotient in quotients)
                {
                    if (quotient > lastQuotient) { continue; }
                    BigInteger product = quotient * divisor;
                    foreach (int delta in new[] { -1, 0, 1 })
                    {
                        BigInteger numerator = product + delta;
                        if (numerator < 0 || numerator > maximum) { continue; }
                        if (width == 64) { Check64((ulong)numerator, (ulong)divisor); }
                        else { Check128(Small(numerator), Small(divisor)); }
                    }
                }
            }
        }

        Console.WriteLine("PASS quotient-transition boundaries for wide reciprocals");
    }

    private static void WideArithmetic()
    {
        for (int i = 0; i < 5000; i++)
        {
            U128 left = new U128(Next(), Next());
            U128 right = new U128(Next(), Next());
            BigInteger a = Big(left);
            BigInteger b = Big(right);
            if (a + b <= Mask128) { Check(Big(left + right) == a + b, "wide add"); }
            else { Throws<OverflowException>(() => _ = left + right); }
            if (a >= b) { Check(Big(left - right) == a - b, "wide subtract"); }
            else { Throws<OverflowException>(() => _ = left - right); }
            if (a * b <= Mask128) { Check(Big(left * right) == a * b, "wide multiply"); }
            else { Throws<OverflowException>(() => _ = left * right); }
            U128 narrowLeft = new U128(left.Low);
            U128 narrowRight = new U128(right.Low);
            Check(Big(narrowLeft * narrowRight) == (BigInteger)left.Low * right.Low, "64x64 full product");
            foreach (int shift in new[] { 0, 1, 31, 32, 63, 64, 65, 127 })
            {
                Check(Big(left << shift) == ((a << shift) & Mask128), "wide left shift");
                Check(Big(left >> shift) == (a >> shift), "wide right shift");
            }

            Check(Big(left & right) == (a & b), "wide and");
            Check(Big(left | right) == (a | b), "wide or");
            Check(Big(left ^ right) == (a ^ b), "wide xor");
            Check(Big(~left) == (Mask128 ^ a), "wide complement");
        }

        Check(U128.MaxValue * U128.One == U128.MaxValue, "maximum multiplication");
        Check(U128.MaxValue - U128.MaxValue == U128.Zero, "maximum subtraction");
        Check(U128.Zero + U128.MaxValue == U128.MaxValue, "maximum addition");
        Check(U128.Add(U128.One, U128.One) == new U128(2), "named addition");
        Check(U128.Subtract(new U128(2), U128.One) == U128.One, "named subtraction");
        Check(U128.Multiply(new U128(3), new U128(7)) == new U128(21), "named product");
        Check(U128.Divide(new U128(21), new U128(7)) == new U128(3), "named division");
        Check(U128.Remainder(new U128(22), new U128(7)) == U128.One, "named remainder");
        Check(U128.BitwiseAnd(new U128(3), U128.One) == U128.One, "named and");
        Check(U128.BitwiseOr(new U128(2), U128.One) == new U128(3), "named or");
        Check(U128.Xor(new U128(3), U128.One) == new U128(2), "named xor");
        Check(U128.OnesComplement(U128.Zero) == U128.MaxValue, "named complement");
        Check(U128.LeftShift(U128.One, 64) == new U128(1, 0), "named left shift");
        Check(U128.RightShift(new U128(1, 0), 64) == U128.One, "named right shift");
        Console.WriteLine("PASS portable carry, borrow, product, shift, and overflow oracle");
    }

    private static void ConcurrentCopiesAndAllocations()
    {
        var divisor = new StrengthReducedU64(7);
        var wide = new StrengthReducedU128(new U128(3));
        var tasks = new Task[4];
        for (int worker = 0; worker < tasks.Length; worker++)
        {
            tasks[worker] = Task.Run(() =>
            {
                StrengthReducedU64 copy = divisor;
                for (ulong i = 0; i < 1000; i++)
                {
                    if (copy.Divide(i) != i / 7 || wide.Divide(new U128(i)).Low != i / 3)
                    {
                        throw new InvalidOperationException("Concurrent immutable copy result differs.");
                    }
                }
            });
        }

        Task.WaitAll(tasks);
        Check(divisor.Get() == 7 && wide.Get() == new U128(3), "concurrent values retain state");
        ulong result = 0;
        for (ulong i = 0; i < 100; i++) { result ^= divisor.Divide(i); result ^= wide.Divide(new U128(i)).Low; }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (ulong i = 0; i < 10000; i++)
        {
            result ^= divisor.DivRem(i).Quotient;
            result ^= wide.DivRem(new U128(i)).Remainder.Low;
        }

        long after = GC.GetAllocatedBytesForCurrentThread();
        Check(before == after, "division hot loop allocates no managed bytes");
        GC.KeepAlive(result);
        Console.WriteLine("PASS concurrent immutable copies and zero-allocation hot loop");
    }

    private static void RustVectors(string path)
    {
        using var reader = new BinaryReader(File.OpenRead(path));
        Check(System.Text.Encoding.ASCII.GetString(reader.ReadBytes(8)) == "SRCSV001", "Rust vector magic");
        ulong count = reader.ReadUInt64();
        Check(count > 0 && count < 1000000 && reader.BaseStream.Length == 16 + (long)count * 65, "Rust vector length");
        for (ulong i = 0; i < count; i++)
        {
            byte width = reader.ReadByte();
            ulong nLow = reader.ReadUInt64();
            ulong nHigh = reader.ReadUInt64();
            ulong dLow = reader.ReadUInt64();
            ulong dHigh = reader.ReadUInt64();
            ulong qLow = reader.ReadUInt64();
            ulong qHigh = reader.ReadUInt64();
            ulong rLow = reader.ReadUInt64();
            ulong rHigh = reader.ReadUInt64();
            U128 numerator = new U128(nHigh, nLow);
            U128 divisor = new U128(dHigh, dLow);
            BigInteger expectedQ = BigInteger.DivRem(Big(numerator), Big(divisor), out BigInteger expectedR);
            Check(Big(new U128(qHigh, qLow)) == expectedQ && Big(new U128(rHigh, rLow)) == expectedR, "Rust versus BigInteger");
            switch (width)
            {
                case 8: Check8((byte)nLow, (byte)dLow, new StrengthReducedU8((byte)dLow)); break;
                case 16: Check16((ushort)nLow, (ushort)dLow, new StrengthReducedU16((ushort)dLow)); break;
                case 32: Check32((uint)nLow, (uint)dLow); break;
                case 0:
                case 64: Check64(nLow, dLow); break;
                case 128: Check128(numerator, divisor); break;
                default: throw new InvalidDataException("Unsupported Rust vector width.");
            }
        }

        Console.WriteLine("PASS Rust differential vectors=" + count.ToString(CultureInfo.InvariantCulture));
    }
}
