// Dll : Mono.Security.dll
// Namespace: Mono.Math
public class BigInteger // TypeDefIndex: 44412
{

	// Fields
	private uint length; // 0x10
	private uint[] data; // 0x18
	internal static readonly uint[] smallPrimes; // 0x0

	// Methods

	[CLSCompliant(false)]
	// RVA: 0x8976A9C Offset: 0x8976A9C VA: 0x8976A9C
	public void .ctor(BigInteger.Sign sign, uint len) { }

	// RVA: 0x8976B20 Offset: 0x8976B20 VA: 0x8976B20
	public void .ctor(BigInteger bi) { }

	[CLSCompliant(false)]
	// RVA: 0x8976C14 Offset: 0x8976C14 VA: 0x8976C14
	public void .ctor(BigInteger bi, uint len) { }

	// RVA: 0x8976D28 Offset: 0x8976D28 VA: 0x8976D28
	public void .ctor(byte[] inData) { }

	[CLSCompliant(false)]
	// RVA: 0x8976FFC Offset: 0x8976FFC VA: 0x8976FFC
	public void .ctor(uint ui) { }

	[CLSCompliant(false)]
	// RVA: 0x8977090 Offset: 0x8977090 VA: 0x8977090
	public static BigInteger op_Implicit(uint value) { }

	// RVA: 0x897715C Offset: 0x897715C VA: 0x897715C
	public static BigInteger op_Implicit(int value) { }

	// RVA: 0x8977274 Offset: 0x8977274 VA: 0x8977274
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x89778C8 Offset: 0x89778C8 VA: 0x89778C8
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x89778F4 Offset: 0x89778F4 VA: 0x89778F4
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8977DF4 Offset: 0x8977DF4 VA: 0x8977DF4
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x8978070 Offset: 0x8978070 VA: 0x8978070
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x8978280 Offset: 0x8978280 VA: 0x8978280
	public int BitCount() { }

	// RVA: 0x897832C Offset: 0x897832C VA: 0x897832C
	public bool TestBit(int bitNum) { }

	// RVA: 0x89783CC Offset: 0x89783CC VA: 0x89783CC
	public byte[] GetBytes() { }

	[CLSCompliant(false)]
	// RVA: 0x8977C50 Offset: 0x8977C50 VA: 0x8977C50
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	[CLSCompliant(false)]
	// RVA: 0x897865C Offset: 0x897865C VA: 0x897865C
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	// RVA: 0x89786EC Offset: 0x89786EC VA: 0x89786EC
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8978950 Offset: 0x8978950 VA: 0x8978950
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x897896C Offset: 0x897896C VA: 0x897896C
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8978988 Offset: 0x8978988 VA: 0x8978988
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[CLSCompliant(false)]
	// RVA: 0x89789A4 Offset: 0x89789A4 VA: 0x89789A4
	public string ToString(uint radix) { }

	[CLSCompliant(false)]
	// RVA: 0x8978A04 Offset: 0x8978A04 VA: 0x8978A04
	public string ToString(uint radix, string characterSet) { }

	// RVA: 0x8976F9C Offset: 0x8976F9C VA: 0x8976F9C
	private void Normalize() { }

	// RVA: 0x8978D10 Offset: 0x8978D10 VA: 0x8978D10 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8978DD0 Offset: 0x8978DD0 VA: 0x8978DD0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8978E2C Offset: 0x8978E2C VA: 0x8978E2C Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8978FBC Offset: 0x8978FBC VA: 0x8978FBC
	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	// RVA: 0x897936C Offset: 0x897936C VA: 0x897936C
	private static void .cctor() { }
}

// Dll : Mono.Security.dll
// Namespace: 
public enum Sign // TypeDefIndex: 44409
{

	// Fields
	public int value__; // 0x0
	public const BigInteger.Sign Negative = -1;
	public const BigInteger.Sign Zero = 0;
	public const BigInteger.Sign Positive = 1;
}

// Dll : Mono.Security.dll
// Namespace: 
public sealed class ModulusRing // TypeDefIndex: 44410
{

	// Fields
	private BigInteger mod; // 0x10
	private BigInteger constant; // 0x18

	// Methods

	// RVA: 0x8979040 Offset: 0x8979040 VA: 0x8979040
	public void .ctor(BigInteger modulus) { }

	// RVA: 0x8979408 Offset: 0x8979408 VA: 0x8979408
	public void BarrettReduction(BigInteger x) { }

	// RVA: 0x8979E8C Offset: 0x8979E8C VA: 0x8979E8C
	public BigInteger Multiply(BigInteger a, BigInteger b) { }

	// RVA: 0x89791C8 Offset: 0x89791C8 VA: 0x89791C8
	public BigInteger Pow(BigInteger a, BigInteger k) { }
}

// Dll : Mono.Security.dll
// Namespace: 
private sealed class Kernel // TypeDefIndex: 44411
{

	// Methods

	// RVA: 0x8979B3C Offset: 0x8979B3C VA: 0x8979B3C
	public static void MinusEq(BigInteger big, BigInteger small) { }

	// RVA: 0x8979C48 Offset: 0x8979C48 VA: 0x8979C48
	public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x89787F4 Offset: 0x89787F4 VA: 0x89787F4
	public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8978C5C Offset: 0x8978C5C VA: 0x8978C5C
	public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

	// RVA: 0x897A0D0 Offset: 0x897A0D0 VA: 0x897A0D0
	public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

	// RVA: 0x89772A4 Offset: 0x89772A4 VA: 0x89772A4
	public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8977DF8 Offset: 0x8977DF8 VA: 0x8977DF8
	public static BigInteger LeftShift(BigInteger bi, int n) { }

	// RVA: 0x8978074 Offset: 0x8978074 VA: 0x8978074
	public static BigInteger RightShift(BigInteger bi, int n) { }

	// RVA: 0x8977CE0 Offset: 0x8977CE0 VA: 0x8977CE0
	public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset) { }

	// RVA: 0x8979A00 Offset: 0x8979A00 VA: 0x8979A00
	public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod) { }
}
