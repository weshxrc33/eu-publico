// Dll : zxing.unity.dll
// Namespace: BigIntegerLibrary
internal sealed class Base10BigInteger // TypeDefIndex: 42853
{

	// Fields
	private static readonly Base10BigInteger Zero; // 0x0
	private static readonly Base10BigInteger One; // 0x8
	private Base10BigInteger.DigitContainer digits; // 0x10
	private int size; // 0x18
	private Sign sign; // 0x1C

	// Properties
	internal Sign NumberSign { set; }

	// Methods

	// RVA: 0x8E44D64 Offset: 0x8E44D64 VA: 0x8E44D64
	internal void set_NumberSign(Sign value) { }

	// RVA: 0x8E44D6C Offset: 0x8E44D6C VA: 0x8E44D6C
	public void .ctor() { }

	// RVA: 0x8E44FA4 Offset: 0x8E44FA4 VA: 0x8E44FA4
	public void .ctor(long n) { }

	// RVA: 0x8E45114 Offset: 0x8E45114 VA: 0x8E45114
	public void .ctor(Base10BigInteger n) { }

	// RVA: 0x8E452E8 Offset: 0x8E452E8 VA: 0x8E452E8
	public bool Equals(Base10BigInteger other) { }

	// RVA: 0x8E4545C Offset: 0x8E4545C VA: 0x8E4545C Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8E454DC Offset: 0x8E454DC VA: 0x8E454DC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8E45570 Offset: 0x8E45570 VA: 0x8E45570 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E456F8 Offset: 0x8E456F8 VA: 0x8E456F8
	public static Base10BigInteger Opposite(Base10BigInteger n) { }

	// RVA: 0x8E457E8 Offset: 0x8E457E8 VA: 0x8E457E8
	public static bool Greater(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E45A94 Offset: 0x8E45A94 VA: 0x8E45A94
	public static bool GreaterOrEqual(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E45B40 Offset: 0x8E45B40 VA: 0x8E45B40
	public static bool SmallerOrEqual(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E45BB0 Offset: 0x8E45BB0 VA: 0x8E45BB0
	public static Base10BigInteger Abs(Base10BigInteger n) { }

	// RVA: 0x8E45C20 Offset: 0x8E45C20 VA: 0x8E45C20
	public static Base10BigInteger Addition(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E46A80 Offset: 0x8E46A80 VA: 0x8E46A80
	public static Base10BigInteger Multiplication(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E470C4 Offset: 0x8E470C4 VA: 0x8E470C4
	public static Base10BigInteger op_Implicit(long n) { }

	// RVA: 0x8E46C9C Offset: 0x8E46C9C VA: 0x8E46C9C
	public static bool op_Equality(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E457CC Offset: 0x8E457CC VA: 0x8E457CC
	public static bool op_Inequality(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E46384 Offset: 0x8E46384 VA: 0x8E46384
	public static bool op_GreaterThanOrEqual(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E466DC Offset: 0x8E466DC VA: 0x8E466DC
	public static bool op_LessThanOrEqual(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E467A4 Offset: 0x8E467A4 VA: 0x8E467A4
	public static Base10BigInteger op_UnaryNegation(Base10BigInteger n) { }

	// RVA: 0x8E47128 Offset: 0x8E47128 VA: 0x8E47128
	public static Base10BigInteger op_Addition(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E471B4 Offset: 0x8E471B4 VA: 0x8E471B4
	public static Base10BigInteger op_Multiply(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E46478 Offset: 0x8E46478 VA: 0x8E46478
	private static Base10BigInteger Add(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E46824 Offset: 0x8E46824 VA: 0x8E46824
	private static Base10BigInteger Subtract(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E46CA4 Offset: 0x8E46CA4 VA: 0x8E46CA4
	private static Base10BigInteger Multiply(Base10BigInteger a, Base10BigInteger b) { }

	// RVA: 0x8E47240 Offset: 0x8E47240 VA: 0x8E47240
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
[DefaultMember("Item")]
private class DigitContainer // TypeDefIndex: 42852
{

	// Fields
	private readonly long[][] digits; // 0x10

	// Properties
	public long Item { get; set; }

	// Methods

	// RVA: 0x8E44E58 Offset: 0x8E44E58 VA: 0x8E44E58
	public void .ctor() { }

	// RVA: 0x8E4527C Offset: 0x8E4527C VA: 0x8E4527C
	public long get_Item(int index) { }

	// RVA: 0x8E44EC8 Offset: 0x8E44EC8 VA: 0x8E44EC8
	public void set_Item(int index, long value) { }
}
