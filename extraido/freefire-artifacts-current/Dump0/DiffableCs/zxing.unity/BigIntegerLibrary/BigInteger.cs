// Dll : zxing.unity.dll
// Namespace: BigIntegerLibrary
internal sealed class BigInteger : IEquatable<BigInteger>, IComparable, IComparable<BigInteger> // TypeDefIndex: 42855
{

	// Fields
	public static readonly BigInteger Zero; // 0x0
	public static readonly BigInteger One; // 0x8
	public static readonly BigInteger Two; // 0x10
	public static readonly BigInteger Ten; // 0x18
	private BigInteger.DigitContainer digits; // 0x10
	private int size; // 0x18
	private Sign sign; // 0x1C

	// Methods

	// RVA: 0x8E472C8 Offset: 0x8E472C8 VA: 0x8E472C8
	public void .ctor() { }

	// RVA: 0x8E47500 Offset: 0x8E47500 VA: 0x8E47500
	public void .ctor(long n) { }

	// RVA: 0x8E47658 Offset: 0x8E47658 VA: 0x8E47658
	public void .ctor(BigInteger n) { }

	// RVA: 0x8E4782C Offset: 0x8E4782C VA: 0x8E4782C
	public void .ctor(string numberString) { }

	// RVA: 0x8E47F54 Offset: 0x8E47F54 VA: 0x8E47F54 Slot: 4
	public bool Equals(BigInteger other) { }

	// RVA: 0x8E480C8 Offset: 0x8E480C8 VA: 0x8E480C8 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8E48148 Offset: 0x8E48148 VA: 0x8E48148 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E481DC Offset: 0x8E481DC VA: 0x8E481DC Slot: 3
	public override string ToString() { }

	// RVA: 0x8E48448 Offset: 0x8E48448 VA: 0x8E48448
	public static BigInteger Parse(string str) { }

	// RVA: 0x8E484AC Offset: 0x8E484AC VA: 0x8E484AC Slot: 6
	public int CompareTo(BigInteger other) { }

	// RVA: 0x8E4880C Offset: 0x8E4880C VA: 0x8E4880C Slot: 5
	public int CompareTo(object obj) { }

	// RVA: 0x8E48934 Offset: 0x8E48934 VA: 0x8E48934
	public static BigInteger Opposite(BigInteger n) { }

	// RVA: 0x8E48560 Offset: 0x8E48560 VA: 0x8E48560
	public static bool Greater(BigInteger a, BigInteger b) { }

	// RVA: 0x8E48A24 Offset: 0x8E48A24 VA: 0x8E48A24
	public static bool GreaterOrEqual(BigInteger a, BigInteger b) { }

	// RVA: 0x8E48AD0 Offset: 0x8E48AD0 VA: 0x8E48AD0
	public static bool Smaller(BigInteger a, BigInteger b) { }

	// RVA: 0x8E48BCC Offset: 0x8E48BCC VA: 0x8E48BCC
	public static bool SmallerOrEqual(BigInteger a, BigInteger b) { }

	// RVA: 0x8E48C3C Offset: 0x8E48C3C VA: 0x8E48C3C
	public static BigInteger Abs(BigInteger n) { }

	// RVA: 0x8E48CAC Offset: 0x8E48CAC VA: 0x8E48CAC
	public static BigInteger Addition(BigInteger a, BigInteger b) { }

	// RVA: 0x8E49AEC Offset: 0x8E49AEC VA: 0x8E49AEC
	public static BigInteger Subtraction(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4A194 Offset: 0x8E4A194 VA: 0x8E4A194
	public static BigInteger Multiplication(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4A7C4 Offset: 0x8E4A7C4 VA: 0x8E4A7C4
	public static BigInteger Division(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4B2A8 Offset: 0x8E4B2A8 VA: 0x8E4B2A8
	public static BigInteger Modulo(BigInteger a, BigInteger b) { }

	// RVA: 0x8E47E64 Offset: 0x8E47E64 VA: 0x8E47E64
	public static BigInteger op_Implicit(long n) { }

	// RVA: 0x8E4B6F0 Offset: 0x8E4B6F0 VA: 0x8E4B6F0
	public static BigInteger op_Implicit(int n) { }

	// RVA: 0x8E4B754 Offset: 0x8E4B754 VA: 0x8E4B754
	public static int op_Explicit(BigInteger value) { }

	// RVA: 0x8E4B7F0 Offset: 0x8E4B7F0 VA: 0x8E4B7F0
	public static ulong op_Explicit(BigInteger value) { }

	// RVA: 0x8E4A3B0 Offset: 0x8E4A3B0 VA: 0x8E4A3B0
	public static bool op_Equality(BigInteger a, BigInteger b) { }

	// RVA: 0x8E48A08 Offset: 0x8E48A08 VA: 0x8E48A08
	public static bool op_Inequality(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4B888 Offset: 0x8E4B888 VA: 0x8E4B888
	public static bool op_GreaterThan(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4ABF8 Offset: 0x8E4ABF8 VA: 0x8E4ABF8
	public static bool op_LessThan(BigInteger a, BigInteger b) { }

	// RVA: 0x8E49410 Offset: 0x8E49410 VA: 0x8E49410
	public static bool op_GreaterThanOrEqual(BigInteger a, BigInteger b) { }

	// RVA: 0x8E49754 Offset: 0x8E49754 VA: 0x8E49754
	public static bool op_LessThanOrEqual(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4981C Offset: 0x8E4981C VA: 0x8E4981C
	public static BigInteger op_UnaryNegation(BigInteger n) { }

	// RVA: 0x8E47EC8 Offset: 0x8E47EC8 VA: 0x8E47EC8
	public static BigInteger op_Addition(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4B664 Offset: 0x8E4B664 VA: 0x8E4B664
	public static BigInteger op_Subtraction(BigInteger a, BigInteger b) { }

	// RVA: 0x8E47DD8 Offset: 0x8E47DD8 VA: 0x8E47DD8
	public static BigInteger op_Multiply(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4B5D8 Offset: 0x8E4B5D8 VA: 0x8E4B5D8
	public static BigInteger op_Division(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4B914 Offset: 0x8E4B914 VA: 0x8E4B914
	public static BigInteger op_Modulus(BigInteger a, BigInteger b) { }

	// RVA: 0x8E49504 Offset: 0x8E49504 VA: 0x8E49504
	private static BigInteger Add(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4989C Offset: 0x8E4989C VA: 0x8E4989C
	private static BigInteger Subtract(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4A3B8 Offset: 0x8E4A3B8 VA: 0x8E4A3B8
	private static BigInteger Multiply(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4AC84 Offset: 0x8E4AC84 VA: 0x8E4AC84
	private static BigInteger DivideByOneDigitNumber(BigInteger a, long b) { }

	// RVA: 0x8E4AE54 Offset: 0x8E4AE54 VA: 0x8E4AE54
	private static BigInteger DivideByBigNumber(BigInteger a, BigInteger b) { }

	// RVA: 0x8E4BB80 Offset: 0x8E4BB80 VA: 0x8E4BB80
	private static bool DivideByBigNumberSmaller(BigInteger r, BigInteger dq, int k, int m) { }

	// RVA: 0x8E4BD84 Offset: 0x8E4BD84 VA: 0x8E4BD84
	private static void Difference(BigInteger r, BigInteger dq, int k, int m) { }

	// RVA: 0x8E4B9A0 Offset: 0x8E4B9A0 VA: 0x8E4B9A0
	private static long Trial(BigInteger r, BigInteger d, int k, int m) { }

	// RVA: 0x8E4BF10 Offset: 0x8E4BF10 VA: 0x8E4BF10
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
[DefaultMember("Item")]
private class DigitContainer // TypeDefIndex: 42854
{

	// Fields
	private readonly long[][] digits; // 0x10

	// Properties
	public long Item { get; set; }

	// Methods

	// RVA: 0x8E473B4 Offset: 0x8E473B4 VA: 0x8E473B4
	public void .ctor() { }

	// RVA: 0x8E477C0 Offset: 0x8E477C0 VA: 0x8E477C0
	public long get_Item(int index) { }

	// RVA: 0x8E47424 Offset: 0x8E47424 VA: 0x8E47424
	public void set_Item(int index, long value) { }
}
