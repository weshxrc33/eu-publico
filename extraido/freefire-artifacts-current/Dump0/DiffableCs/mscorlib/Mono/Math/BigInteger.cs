// Dll : mscorlib.dll
// Namespace: Mono.Math
internal class BigInteger // TypeDefIndex: 39896
{

	// Fields
	private uint length; // 0x10
	private uint[] data; // 0x18
	private const uint DEFAULT_LEN = 20;
	internal static readonly uint[] smallPrimes; // 0x0
	private const string WouldReturnNegVal = "Operation would return a negative value";
	private static RandomNumberGenerator rng; // 0x8

	// Properties
	private static RandomNumberGenerator Rng { get; }

	// Methods

	// RVA: 0x899CFA8 Offset: 0x899CFA8 VA: 0x899CFA8
	public void .ctor(BigInteger.Sign sign, uint len) { }

	// RVA: 0x899D02C Offset: 0x899D02C VA: 0x899D02C
	public void .ctor(BigInteger bi) { }

	// RVA: 0x899D120 Offset: 0x899D120 VA: 0x899D120
	public void .ctor(BigInteger bi, uint len) { }

	// RVA: 0x8996858 Offset: 0x8996858 VA: 0x8996858
	public void .ctor(byte[] inData) { }

	// RVA: 0x899D294 Offset: 0x899D294 VA: 0x899D294
	public void .ctor(uint ui) { }

	// RVA: 0x89959E4 Offset: 0x89959E4 VA: 0x89959E4
	public static BigInteger op_Implicit(uint value) { }

	// RVA: 0x89960C8 Offset: 0x89960C8 VA: 0x89960C8
	public static BigInteger op_Implicit(int value) { }

	// RVA: 0x89961E0 Offset: 0x89961E0 VA: 0x89961E0
	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8995B30 Offset: 0x8995B30 VA: 0x8995B30
	public static uint op_Modulus(BigInteger bi, uint ui) { }

	// RVA: 0x899639C Offset: 0x899639C VA: 0x899639C
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899BCFC Offset: 0x899BCFC VA: 0x899BCFC
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8995CA8 Offset: 0x8995CA8 VA: 0x8995CA8
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899BBA4 Offset: 0x899BBA4 VA: 0x899BBA4
	public static BigInteger op_Multiply(BigInteger bi, int i) { }

	// RVA: 0x899DFE8 Offset: 0x899DFE8 VA: 0x899DFE8
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x899E264 Offset: 0x899E264 VA: 0x899E264
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x899E474 Offset: 0x899E474 VA: 0x899E474
	private static RandomNumberGenerator get_Rng() { }

	// RVA: 0x899E554 Offset: 0x899E554 VA: 0x899E554
	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	// RVA: 0x899B6BC Offset: 0x899B6BC VA: 0x899B6BC
	public static BigInteger GenerateRandom(int bits) { }

	// RVA: 0x899E75C Offset: 0x899E75C VA: 0x899E75C
	public void Randomize(RandomNumberGenerator rng) { }

	// RVA: 0x899B724 Offset: 0x899B724 VA: 0x899B724
	public void Randomize() { }

	// RVA: 0x8996004 Offset: 0x8996004 VA: 0x8996004
	public int BitCount() { }

	// RVA: 0x899BCBC Offset: 0x899BCBC VA: 0x899BCBC
	public bool TestBit(uint bitNum) { }

	// RVA: 0x899E940 Offset: 0x899E940 VA: 0x899E940
	public bool TestBit(int bitNum) { }

	// RVA: 0x899E9E0 Offset: 0x899E9E0 VA: 0x899E9E0
	public void SetBit(uint bitNum) { }

	// RVA: 0x899EA34 Offset: 0x899EA34 VA: 0x899EA34
	public void SetBit(uint bitNum, bool value) { }

	// RVA: 0x899EAAC Offset: 0x899EAAC VA: 0x899EAAC
	public int LowestSetBit() { }

	// RVA: 0x8997048 Offset: 0x8997048 VA: 0x8997048
	public byte[] GetBytes() { }

	// RVA: 0x899B78C Offset: 0x899B78C VA: 0x899B78C
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	// RVA: 0x899C4E8 Offset: 0x899C4E8 VA: 0x899C4E8
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	// RVA: 0x8996564 Offset: 0x8996564 VA: 0x8996564
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x8995BA0 Offset: 0x8995BA0 VA: 0x8995BA0
	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899EB58 Offset: 0x899EB58 VA: 0x899EB58
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x89960B0 Offset: 0x89960B0 VA: 0x89960B0
	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899B81C Offset: 0x899B81C VA: 0x899B81C
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899BD28 Offset: 0x899BD28 VA: 0x899BD28
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899EB74 Offset: 0x899EB74 VA: 0x899EB74
	public string ToString(uint radix) { }

	// RVA: 0x899EBD4 Offset: 0x899EBD4 VA: 0x899EBD4
	public string ToString(uint radix, string characterSet) { }

	// RVA: 0x899D234 Offset: 0x899D234 VA: 0x899D234
	private void Normalize() { }

	// RVA: 0x8996C0C Offset: 0x8996C0C VA: 0x8996C0C
	public void Clear() { }

	// RVA: 0x899F008 Offset: 0x899F008 VA: 0x899F008 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x899F0C8 Offset: 0x899F0C8 VA: 0x899F0C8 Slot: 3
	public override string ToString() { }

	// RVA: 0x899F124 Offset: 0x899F124 VA: 0x899F124 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8996398 Offset: 0x8996398 VA: 0x8996398
	public BigInteger ModInverse(BigInteger modulus) { }

	// RVA: 0x8996ACC Offset: 0x8996ACC VA: 0x8996ACC
	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	// RVA: 0x899B910 Offset: 0x899B910 VA: 0x899B910
	public bool IsProbablePrime() { }

	// RVA: 0x8995AB0 Offset: 0x8995AB0 VA: 0x8995AB0
	public static BigInteger GeneratePseudoPrime(int bits) { }

	// RVA: 0x899FC68 Offset: 0x899FC68 VA: 0x899FC68
	public void Incr2() { }

	// RVA: 0x899FCF4 Offset: 0x899FCF4 VA: 0x899FCF4
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
public enum Sign // TypeDefIndex: 39893
{

	// Fields
	public int value__; // 0x0
	public const BigInteger.Sign Negative = -1;
	public const BigInteger.Sign Zero = 0;
	public const BigInteger.Sign Positive = 1;
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class ModulusRing // TypeDefIndex: 39894
{

	// Fields
	private BigInteger mod; // 0x10
	private BigInteger constant; // 0x18

	// Methods

	// RVA: 0x899F8E4 Offset: 0x899F8E4 VA: 0x899F8E4
	public void .ctor(BigInteger modulus) { }

	// RVA: 0x899FD90 Offset: 0x899FD90 VA: 0x899FD90
	public void BarrettReduction(BigInteger x) { }

	// RVA: 0x89A0814 Offset: 0x89A0814 VA: 0x89A0814
	public BigInteger Multiply(BigInteger a, BigInteger b) { }

	// RVA: 0x89A0A58 Offset: 0x89A0A58 VA: 0x89A0A58
	public BigInteger Difference(BigInteger a, BigInteger b) { }

	// RVA: 0x899FA6C Offset: 0x899FA6C VA: 0x899FA6C
	public BigInteger Pow(BigInteger a, BigInteger k) { }

	// RVA: 0x89A0C78 Offset: 0x89A0C78 VA: 0x89A0C78
	public BigInteger Pow(uint b, BigInteger exp) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Kernel // TypeDefIndex: 39895
{

	// Methods

	// RVA: 0x899D484 Offset: 0x899D484 VA: 0x899D484
	public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	// RVA: 0x89A04C4 Offset: 0x89A04C4 VA: 0x89A04C4
	public static void MinusEq(BigInteger big, BigInteger small) { }

	// RVA: 0x89A05D0 Offset: 0x89A05D0 VA: 0x89A05D0
	public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899D328 Offset: 0x899D328 VA: 0x899D328
	public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899EF14 Offset: 0x899EF14 VA: 0x899EF14
	public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

	// RVA: 0x899D6C4 Offset: 0x899D6C4 VA: 0x899D6C4
	public static uint DwordMod(BigInteger n, uint d) { }

	// RVA: 0x89A0D5C Offset: 0x89A0D5C VA: 0x89A0D5C
	public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

	// RVA: 0x899D730 Offset: 0x899D730 VA: 0x899D730
	public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x899DFEC Offset: 0x899DFEC VA: 0x899DFEC
	public static BigInteger LeftShift(BigInteger bi, int n) { }

	// RVA: 0x899E268 Offset: 0x899E268 VA: 0x899E268
	public static BigInteger RightShift(BigInteger bi, int n) { }

	// RVA: 0x899DE68 Offset: 0x899DE68 VA: 0x899DE68
	public static BigInteger MultiplyByDword(BigInteger n, uint f) { }

	// RVA: 0x899DD54 Offset: 0x899DD54 VA: 0x899DD54
	public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset) { }

	// RVA: 0x89A0388 Offset: 0x89A0388 VA: 0x89A0388
	public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod) { }

	// RVA: 0x89A0F9C Offset: 0x89A0F9C VA: 0x89A0F9C
	public static uint modInverse(BigInteger bi, uint modulus) { }

	// RVA: 0x899F2B4 Offset: 0x899F2B4 VA: 0x899F2B4
	public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }
}
