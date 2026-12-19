// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Decimal : IFormattable, IComparable, IConvertible, IComparable<Decimal>, IEquatable<Decimal>, IDeserializationCallback, ISpanFormattable // TypeDefIndex: 40244
{

	// Fields
	[DecimalConstant(0, 0, 0, 0, 0)]
	public static readonly Decimal Zero; // 0x0
	[DecimalConstant(0, 0, 0, 0, 1)]
	public static readonly Decimal One; // 0x10
	[DecimalConstant(0, 128, 0, 0, 1)]
	public static readonly Decimal MinusOne; // 0x20
	[DecimalConstant(0, 0, 520748809)]
	public static readonly Decimal MaxValue; // 0x30
	[DecimalConstant(0, 128, 520748809)]
	public static readonly Decimal MinValue; // 0x40
	private readonly int flags; // 0x0
	private readonly int hi; // 0x4
	private readonly int lo; // 0x8
	private readonly int mid; // 0xC
	private readonly ulong ulomidLE; // 0x8

	// Properties
	internal uint High { get; }
	internal uint Low { get; }
	internal uint Mid { get; }
	internal bool IsNegative { get; }
	internal int Scale { get; }
	private ulong Low64 { get; }

	// Methods

	// RVA: 0x8BDC0C4 Offset: 0x8BDC0C4 VA: 0x8BDC0C4
	internal uint get_High() { }

	// RVA: 0x8BDC0D4 Offset: 0x8BDC0D4 VA: 0x8BDC0D4
	internal uint get_Low() { }

	// RVA: 0x8BDC0E4 Offset: 0x8BDC0E4 VA: 0x8BDC0E4
	internal uint get_Mid() { }

	// RVA: 0x8BDC0F4 Offset: 0x8BDC0F4 VA: 0x8BDC0F4
	internal bool get_IsNegative() { }

	// RVA: 0x8BDC10C Offset: 0x8BDC10C VA: 0x8BDC10C
	internal int get_Scale() { }

	// RVA: 0x8BDC11C Offset: 0x8BDC11C VA: 0x8BDC11C
	private ulong get_Low64() { }

	// RVA: 0x8BDC19C Offset: 0x8BDC19C VA: 0x8BDC19C
	private static ref Decimal.DecCalc AsMutable(ref Decimal d) { }

	// RVA: 0x8BDC1A0 Offset: 0x8BDC1A0 VA: 0x8BDC1A0
	internal static uint DecDivMod1E9(ref Decimal value) { }

	// RVA: 0x8BDC2F0 Offset: 0x8BDC2F0 VA: 0x8BDC2F0
	public void .ctor(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDC320 Offset: 0x8BDC320 VA: 0x8BDC320
	public void .ctor(uint value) { }

	// RVA: 0x8BDC338 Offset: 0x8BDC338 VA: 0x8BDC338
	public void .ctor(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDC378 Offset: 0x8BDC378 VA: 0x8BDC378
	public void .ctor(ulong value) { }

	// RVA: 0x8BDC388 Offset: 0x8BDC388 VA: 0x8BDC388
	public void .ctor(float value) { }

	// RVA: 0x8BDC938 Offset: 0x8BDC938 VA: 0x8BDC938
	public void .ctor(double value) { }

	// RVA: 0x8BDCEEC Offset: 0x8BDCEEC VA: 0x8BDCEEC
	private static bool IsValid(int flags) { }

	// RVA: 0x8BDCF08 Offset: 0x8BDCF08 VA: 0x8BDCF08
	public void .ctor(int[] bits) { }

	// RVA: 0x8BDD068 Offset: 0x8BDD068 VA: 0x8BDD068
	public void .ctor(int lo, int mid, int hi, bool isNegative, byte scale) { }

	// RVA: 0x8BDD188 Offset: 0x8BDD188 VA: 0x8BDD188 Slot: 25
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8BDD270 Offset: 0x8BDD270 VA: 0x8BDD270
	private void .ctor(in Decimal d, int flags) { }

	// RVA: 0x8BDD290 Offset: 0x8BDD290 VA: 0x8BDD290
	public static Decimal Ceiling(Decimal d) { }

	// RVA: 0x8BDD6D0 Offset: 0x8BDD6D0 VA: 0x8BDD6D0 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0x8BDD9C0 Offset: 0x8BDD9C0 VA: 0x8BDD9C0 Slot: 23
	public int CompareTo(Decimal value) { }

	// RVA: 0x8BDDB00 Offset: 0x8BDDB00 VA: 0x8BDDB00 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8BDDC18 Offset: 0x8BDDC18 VA: 0x8BDDC18 Slot: 24
	public bool Equals(Decimal value) { }

	// RVA: 0x8BDDD68 Offset: 0x8BDDD68 VA: 0x8BDDD68 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BDDFFC Offset: 0x8BDDFFC VA: 0x8BDDFFC
	public static Decimal Floor(Decimal d) { }

	// RVA: 0x8BDE0EC Offset: 0x8BDE0EC VA: 0x8BDE0EC Slot: 3
	public override string ToString() { }

	// RVA: 0x8BDE1A8 Offset: 0x8BDE1A8 VA: 0x8BDE1A8
	public string ToString(string format) { }

	// RVA: 0x8BDE2B4 Offset: 0x8BDE2B4 VA: 0x8BDE2B4 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8BDE378 Offset: 0x8BDE378 VA: 0x8BDE378 Slot: 4
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8BDE474 Offset: 0x8BDE474 VA: 0x8BDE474 Slot: 26
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8BDE614 Offset: 0x8BDE614 VA: 0x8BDE614
	public static Decimal Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8BDE704 Offset: 0x8BDE704 VA: 0x8BDE704
	public static Decimal Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8BDE818 Offset: 0x8BDE818 VA: 0x8BDE818
	public static int[] GetBits(Decimal d) { }

	// RVA: 0x8BDE8B8 Offset: 0x8BDE8B8 VA: 0x8BDE8B8
	public static Decimal Round(Decimal d, int decimals) { }

	// RVA: 0x8BDEB40 Offset: 0x8BDEB40 VA: 0x8BDEB40
	public static Decimal Round(Decimal d, int decimals, MidpointRounding mode) { }

	// RVA: 0x8BDE95C Offset: 0x8BDE95C VA: 0x8BDE95C
	private static Decimal Round(ref Decimal d, int decimals, MidpointRounding mode) { }

	// RVA: 0x8BDEBE8 Offset: 0x8BDEBE8 VA: 0x8BDEBE8
	public static byte ToByte(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDEF3C Offset: 0x8BDEF3C VA: 0x8BDEF3C
	public static sbyte ToSByte(Decimal value) { }

	// RVA: 0x8BDF298 Offset: 0x8BDF298 VA: 0x8BDF298
	public static short ToInt16(Decimal value) { }

	// RVA: 0x8BDF41C Offset: 0x8BDF41C VA: 0x8BDF41C
	public static double ToDouble(Decimal d) { }

	// RVA: 0x8BDF0C0 Offset: 0x8BDF0C0 VA: 0x8BDF0C0
	public static int ToInt32(Decimal d) { }

	// RVA: 0x8BDF5F0 Offset: 0x8BDF5F0 VA: 0x8BDF5F0
	public static long ToInt64(Decimal d) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDF7E0 Offset: 0x8BDF7E0 VA: 0x8BDF7E0
	public static ushort ToUInt16(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDED6C Offset: 0x8BDED6C VA: 0x8BDED6C
	public static uint ToUInt32(Decimal d) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDF964 Offset: 0x8BDF964 VA: 0x8BDF964
	public static ulong ToUInt64(Decimal d) { }

	// RVA: 0x8BDFB4C Offset: 0x8BDFB4C VA: 0x8BDFB4C
	public static float ToSingle(Decimal d) { }

	// RVA: 0x8BDFCA0 Offset: 0x8BDFCA0 VA: 0x8BDFCA0
	public static Decimal Truncate(Decimal d) { }

	// RVA: 0x8BDFDE4 Offset: 0x8BDFDE4 VA: 0x8BDFDE4
	private static void Truncate(ref Decimal d) { }

	// RVA: 0x8BDFE9C Offset: 0x8BDFE9C VA: 0x8BDFE9C
	public static Decimal op_Implicit(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDFEA8 Offset: 0x8BDFEA8 VA: 0x8BDFEA8
	public static Decimal op_Implicit(sbyte value) { }

	// RVA: 0x8BDFEBC Offset: 0x8BDFEBC VA: 0x8BDFEBC
	public static Decimal op_Implicit(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDFED0 Offset: 0x8BDFED0 VA: 0x8BDFED0
	public static Decimal op_Implicit(ushort value) { }

	// RVA: 0x8BDFEDC Offset: 0x8BDFEDC VA: 0x8BDFEDC
	public static Decimal op_Implicit(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDFEF0 Offset: 0x8BDFEF0 VA: 0x8BDFEF0
	public static Decimal op_Implicit(uint value) { }

	// RVA: 0x8BDFEFC Offset: 0x8BDFEFC VA: 0x8BDFEFC
	public static Decimal op_Implicit(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BDFF10 Offset: 0x8BDFF10 VA: 0x8BDFF10
	public static Decimal op_Implicit(ulong value) { }

	// RVA: 0x8BDFF1C Offset: 0x8BDFF1C VA: 0x8BDFF1C
	public static Decimal op_Explicit(float value) { }

	// RVA: 0x8BE0008 Offset: 0x8BE0008 VA: 0x8BE0008
	public static Decimal op_Explicit(double value) { }

	// RVA: 0x8BE00F4 Offset: 0x8BE00F4 VA: 0x8BE00F4
	public static int op_Explicit(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8BE0180 Offset: 0x8BE0180 VA: 0x8BE0180
	public static uint op_Explicit(Decimal value) { }

	// RVA: 0x8BE020C Offset: 0x8BE020C VA: 0x8BE020C
	public static long op_Explicit(Decimal value) { }

	// RVA: 0x8BE0298 Offset: 0x8BE0298 VA: 0x8BE0298
	public static float op_Explicit(Decimal value) { }

	// RVA: 0x8BE03F0 Offset: 0x8BE03F0 VA: 0x8BE03F0
	public static double op_Explicit(Decimal value) { }

	// RVA: 0x8BE04FC Offset: 0x8BE04FC VA: 0x8BE04FC
	public static Decimal op_UnaryNegation(Decimal d) { }

	// RVA: 0x8BE0504 Offset: 0x8BE0504 VA: 0x8BE0504
	public static Decimal op_Subtraction(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE0CF0 Offset: 0x8BE0CF0 VA: 0x8BE0CF0
	public static Decimal op_Multiply(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE13EC Offset: 0x8BE13EC VA: 0x8BE13EC
	public static Decimal op_Division(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE24E4 Offset: 0x8BE24E4 VA: 0x8BE24E4
	public static bool op_Equality(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE2584 Offset: 0x8BE2584 VA: 0x8BE2584
	public static bool op_Inequality(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE2624 Offset: 0x8BE2624 VA: 0x8BE2624
	public static bool op_LessThan(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE26C0 Offset: 0x8BE26C0 VA: 0x8BE26C0
	public static bool op_LessThanOrEqual(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE2760 Offset: 0x8BE2760 VA: 0x8BE2760
	public static bool op_GreaterThan(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE2800 Offset: 0x8BE2800 VA: 0x8BE2800
	public static bool op_GreaterThanOrEqual(Decimal d1, Decimal d2) { }

	// RVA: 0x8BE28A0 Offset: 0x8BE28A0 VA: 0x8BE28A0 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0x8BE28B0 Offset: 0x8BE28B0 VA: 0x8BE28B0 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8BE2988 Offset: 0x8BE2988 VA: 0x8BE2988 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8BE2A98 Offset: 0x8BE2A98 VA: 0x8BE2A98 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8BE2B70 Offset: 0x8BE2B70 VA: 0x8BE2B70 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8BE2C48 Offset: 0x8BE2C48 VA: 0x8BE2C48 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8BE2D20 Offset: 0x8BE2D20 VA: 0x8BE2D20 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8BE2DF8 Offset: 0x8BE2DF8 VA: 0x8BE2DF8 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8BE2ED0 Offset: 0x8BE2ED0 VA: 0x8BE2ED0 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8BE2FA8 Offset: 0x8BE2FA8 VA: 0x8BE2FA8 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8BE3080 Offset: 0x8BE3080 VA: 0x8BE3080 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8BE3158 Offset: 0x8BE3158 VA: 0x8BE3158 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8BE3230 Offset: 0x8BE3230 VA: 0x8BE3230 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8BE3308 Offset: 0x8BE3308 VA: 0x8BE3308 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8BE3320 Offset: 0x8BE3320 VA: 0x8BE3320 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8BE3430 Offset: 0x8BE3430 VA: 0x8BE3430 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x8BE35F8 Offset: 0x8BE35F8 VA: 0x8BE35F8
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct DecCalc // TypeDefIndex: 40243
{

	// Fields
	private uint uflags; // 0x0
	private uint uhi; // 0x4
	private uint ulo; // 0x8
	private uint umid; // 0xC
	private ulong ulomidLE; // 0x8
	private static readonly uint[] s_powers10; // 0x0
	private static readonly ulong[] s_ulongPowers10; // 0x8
	private static readonly double[] s_doublePowers10; // 0x10
	private static readonly Decimal.DecCalc.PowerOvfl[] PowerOvflValues; // 0x18

	// Properties
	private uint High { get; set; }
	private uint Low { get; set; }
	private uint Mid { get; set; }
	private bool IsNegative { get; }
	private ulong Low64 { get; set; }

	// Methods

	// RVA: 0x8BE3688 Offset: 0x8BE3688 VA: 0x8BE3688
	private uint get_High() { }

	// RVA: 0x8BE3698 Offset: 0x8BE3698 VA: 0x8BE3698
	private void set_High(uint value) { }

	// RVA: 0x8BE36A8 Offset: 0x8BE36A8 VA: 0x8BE36A8
	private uint get_Low() { }

	// RVA: 0x8BE36B8 Offset: 0x8BE36B8 VA: 0x8BE36B8
	private void set_Low(uint value) { }

	// RVA: 0x8BE36C8 Offset: 0x8BE36C8 VA: 0x8BE36C8
	private uint get_Mid() { }

	// RVA: 0x8BE36D8 Offset: 0x8BE36D8 VA: 0x8BE36D8
	private void set_Mid(uint value) { }

	// RVA: 0x8BE36E8 Offset: 0x8BE36E8 VA: 0x8BE36E8
	private bool get_IsNegative() { }

	// RVA: 0x8BE3700 Offset: 0x8BE3700 VA: 0x8BE3700
	private ulong get_Low64() { }

	// RVA: 0x8BE3710 Offset: 0x8BE3710 VA: 0x8BE3710
	private void set_Low64(ulong value) { }

	// RVA: 0x8BE3720 Offset: 0x8BE3720 VA: 0x8BE3720
	private static uint GetExponent(float f) { }

	// RVA: 0x8BE372C Offset: 0x8BE372C VA: 0x8BE372C
	private static uint GetExponent(double d) { }

	// RVA: 0x8BE3738 Offset: 0x8BE3738 VA: 0x8BE3738
	private static ulong UInt32x32To64(uint a, uint b) { }

	// RVA: 0x8BE3740 Offset: 0x8BE3740 VA: 0x8BE3740
	private static void UInt64x64To128(ulong a, ulong b, ref Decimal.DecCalc result) { }

	// RVA: 0x8BE3874 Offset: 0x8BE3874 VA: 0x8BE3874
	private static uint Div96By32(ref Decimal.DecCalc.Buf12 bufNum, uint den) { }

	// RVA: 0x8BE38F0 Offset: 0x8BE38F0 VA: 0x8BE38F0
	private static bool Div96ByConst(ref ulong high64, ref uint low, uint pow) { }

	// RVA: 0x8BE392C Offset: 0x8BE392C VA: 0x8BE392C
	private static void Unscale(ref uint low, ref ulong high64, ref int scale) { }

	// RVA: 0x8BE3BC4 Offset: 0x8BE3BC4 VA: 0x8BE3BC4
	private static uint Div96By64(ref Decimal.DecCalc.Buf12 bufNum, ulong den) { }

	// RVA: 0x8BE3CE0 Offset: 0x8BE3CE0 VA: 0x8BE3CE0
	private static uint Div128By96(ref Decimal.DecCalc.Buf16 bufNum, ref Decimal.DecCalc.Buf12 bufDen) { }

	// RVA: 0x8BE3E18 Offset: 0x8BE3E18 VA: 0x8BE3E18
	private static uint IncreaseScale(ref Decimal.DecCalc.Buf12 bufNum, uint power) { }

	// RVA: 0x8BE3EA0 Offset: 0x8BE3EA0 VA: 0x8BE3EA0
	private static void IncreaseScale64(ref Decimal.DecCalc.Buf12 bufNum, uint power) { }

	// RVA: 0x8BE3F1C Offset: 0x8BE3F1C VA: 0x8BE3F1C
	private static int ScaleResult(Decimal.DecCalc.Buf24* bufRes, uint hiRes, int scale) { }

	// RVA: 0x8BE4B48 Offset: 0x8BE4B48 VA: 0x8BE4B48
	private static uint DivByConst(uint* result, uint hiRes, out uint quotient, out uint remainder, uint power) { }

	// RVA: 0x8BE4B98 Offset: 0x8BE4B98 VA: 0x8BE4B98
	private static int LeadingZeroCount(uint value) { }

	// RVA: 0x8BE4BFC Offset: 0x8BE4BFC VA: 0x8BE4BFC
	private static int OverflowUnscale(ref Decimal.DecCalc.Buf12 bufQuo, int scale, bool sticky) { }

	// RVA: 0x8BE4D84 Offset: 0x8BE4D84 VA: 0x8BE4D84
	private static int SearchScale(ref Decimal.DecCalc.Buf12 bufQuo, int scale) { }

	// RVA: 0x8BE4D54 Offset: 0x8BE4D54 VA: 0x8BE4D54
	private static bool Add32To96(ref Decimal.DecCalc.Buf12 bufNum, uint value) { }

	// RVA: 0x8BE05EC Offset: 0x8BE05EC VA: 0x8BE05EC
	internal static void DecAddSub(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2, bool sign) { }

	// RVA: 0x8BDD824 Offset: 0x8BDD824 VA: 0x8BDD824
	internal static int VarDecCmp(in Decimal d1, in Decimal d2) { }

	// RVA: 0x8BE4FA4 Offset: 0x8BE4FA4 VA: 0x8BE4FA4
	private static int VarDecCmpSub(in Decimal d1, in Decimal d2) { }

	// RVA: 0x8BE0DD4 Offset: 0x8BE0DD4 VA: 0x8BE0DD4
	internal static void VarDecMul(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2) { }

	// RVA: 0x8BDC440 Offset: 0x8BDC440 VA: 0x8BDC440
	internal static void VarDecFromR4(float input, out Decimal.DecCalc result) { }

	// RVA: 0x8BDC9F0 Offset: 0x8BDC9F0 VA: 0x8BDC9F0
	internal static void VarDecFromR8(double input, out Decimal.DecCalc result) { }

	// RVA: 0x8BDFC38 Offset: 0x8BDFC38 VA: 0x8BDFC38
	internal static float VarR4FromDec(in Decimal value) { }

	// RVA: 0x8BDF4AC Offset: 0x8BDF4AC VA: 0x8BDF4AC
	internal static double VarR8FromDec(in Decimal value) { }

	// RVA: 0x8BDDDE8 Offset: 0x8BDDDE8 VA: 0x8BDDDE8
	internal static int GetHashCode(in Decimal d) { }

	// RVA: 0x8BE14D0 Offset: 0x8BE14D0 VA: 0x8BE14D0
	internal static void VarDecDiv(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2) { }

	// RVA: 0x8BDD380 Offset: 0x8BDD380 VA: 0x8BDD380
	internal static void InternalRound(ref Decimal.DecCalc d, uint scale, Decimal.DecCalc.RoundingMode mode) { }

	// RVA: 0x8BDC298 Offset: 0x8BDC298 VA: 0x8BDC298
	internal static uint DecDivMod1E9(ref Decimal.DecCalc value) { }

	// RVA: 0x8BE544C Offset: 0x8BE544C VA: 0x8BE544C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum RoundingMode // TypeDefIndex: 40238
{

	// Fields
	public int value__; // 0x0
	public const Decimal.DecCalc.RoundingMode ToEven = 0;
	public const Decimal.DecCalc.RoundingMode AwayFromZero = 1;
	public const Decimal.DecCalc.RoundingMode Truncate = 2;
	public const Decimal.DecCalc.RoundingMode Floor = 3;
	public const Decimal.DecCalc.RoundingMode Ceiling = 4;
}

// Dll : mscorlib.dll
// Namespace: 
private struct PowerOvfl // TypeDefIndex: 40239
{

	// Fields
	public readonly uint Hi; // 0x0
	public readonly ulong MidLo; // 0x8

	// Methods

	// RVA: 0x8BE5690 Offset: 0x8BE5690 VA: 0x8BE5690
	public void .ctor(uint hi, uint mid, uint lo) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct Buf12 // TypeDefIndex: 40240
{

	// Fields
	public uint U0; // 0x0
	public uint U1; // 0x4
	public uint U2; // 0x8
	private ulong ulo64LE; // 0x0
	private ulong uhigh64LE; // 0x4

	// Properties
	public ulong Low64 { get; set; }
	public ulong High64 { get; set; }

	// Methods

	// RVA: 0x8BE38E0 Offset: 0x8BE38E0 VA: 0x8BE38E0
	public ulong get_Low64() { }

	// RVA: 0x8BE38E8 Offset: 0x8BE38E8 VA: 0x8BE38E8
	public void set_Low64(ulong value) { }

	// RVA: 0x8BE38D0 Offset: 0x8BE38D0 VA: 0x8BE38D0
	public ulong get_High64() { }

	// RVA: 0x8BE38D8 Offset: 0x8BE38D8 VA: 0x8BE38D8
	public void set_High64(ulong value) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct Buf16 // TypeDefIndex: 40241
{

	// Fields
	public uint U0; // 0x0
	public uint U1; // 0x4
	public uint U2; // 0x8
	public uint U3; // 0xC
	private ulong ulo64LE; // 0x0
	private ulong uhigh64LE; // 0x8

	// Properties
	public ulong Low64 { get; set; }
	public ulong High64 { get; set; }

	// Methods

	// RVA: 0x8BE3E08 Offset: 0x8BE3E08 VA: 0x8BE3E08
	public ulong get_Low64() { }

	// RVA: 0x8BE3E10 Offset: 0x8BE3E10 VA: 0x8BE3E10
	public void set_Low64(ulong value) { }

	// RVA: 0x8BE3E00 Offset: 0x8BE3E00 VA: 0x8BE3E00
	public ulong get_High64() { }

	// RVA: 0x8BE5444 Offset: 0x8BE5444 VA: 0x8BE5444
	public void set_High64(ulong value) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct Buf24 // TypeDefIndex: 40242
{

	// Fields
	public uint U0; // 0x0
	public uint U1; // 0x4
	public uint U2; // 0x8
	public uint U3; // 0xC
	public uint U4; // 0x10
	public uint U5; // 0x14
	private ulong ulo64LE; // 0x0
	private ulong umid64LE; // 0x8
	private ulong uhigh64LE; // 0x10

	// Properties
	public ulong Low64 { get; set; }
	public ulong Mid64 { set; }
	public ulong High64 { set; }

	// Methods

	// RVA: 0x8BE4F9C Offset: 0x8BE4F9C VA: 0x8BE4F9C
	public ulong get_Low64() { }

	// RVA: 0x8BE4F8C Offset: 0x8BE4F8C VA: 0x8BE4F8C
	public void set_Low64(ulong value) { }

	// RVA: 0x8BE4F94 Offset: 0x8BE4F94 VA: 0x8BE4F94
	public void set_Mid64(ulong value) { }

	// RVA: 0x8BE51A4 Offset: 0x8BE51A4 VA: 0x8BE51A4
	public void set_High64(ulong value) { }
}
