// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
[IsReadOnly]
[Serializable]
public struct UInt64 : IComparable, IConvertible, IFormattable, IComparable<ulong>, IEquatable<ulong>, ISpanFormattable // TypeDefIndex: 40090
{

	// Fields
	private readonly ulong m_value; // 0x0
	public const ulong MaxValue = 18446744073709551615;
	public const ulong MinValue = 0;

	// Methods

	// RVA: 0x8B8F308 Offset: 0x8B8F308 VA: 0x8B8F308 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B8F404 Offset: 0x8B8F404 VA: 0x8B8F404 Slot: 23
	public int CompareTo(ulong value) { }

	// RVA: 0x8B8F42C Offset: 0x8B8F42C VA: 0x8B8F42C Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B8F57C Offset: 0x8B8F57C VA: 0x8B8F57C Slot: 24
	public bool Equals(ulong obj) { }

	// RVA: 0x8B8F59C Offset: 0x8B8F59C VA: 0x8B8F59C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B8F5B4 Offset: 0x8B8F5B4 VA: 0x8B8F5B4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B8F6EC Offset: 0x8B8F6EC VA: 0x8B8F6EC Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B8F83C Offset: 0x8B8F83C VA: 0x8B8F83C
	public string ToString(string format) { }

	// RVA: 0x8B8F9FC Offset: 0x8B8F9FC VA: 0x8B8F9FC Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B8FBD4 Offset: 0x8B8FBD4 VA: 0x8B8FBD4 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8FD34 Offset: 0x8B8FD34 VA: 0x8B8FD34
	public static ulong Parse(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8FE0C Offset: 0x8B8FE0C VA: 0x8B8FE0C
	public static ulong Parse(string s, NumberStyles style) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8FEFC Offset: 0x8B8FEFC VA: 0x8B8FEFC
	public static ulong Parse(string s, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8FFDC Offset: 0x8B8FFDC VA: 0x8B8FFDC
	public static ulong Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B900D4 Offset: 0x8B900D4 VA: 0x8B900D4
	public static bool TryParse(string s, out ulong result) { }

	[CLSCompliant(false)]
	// RVA: 0x8B901B4 Offset: 0x8B901B4 VA: 0x8B901B4
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ulong result) { }

	// RVA: 0x8B902AC Offset: 0x8B902AC VA: 0x8B902AC Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B902BC Offset: 0x8B902BC VA: 0x8B902BC Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B903DC Offset: 0x8B903DC VA: 0x8B903DC Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B904FC Offset: 0x8B904FC VA: 0x8B904FC Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B9061C Offset: 0x8B9061C VA: 0x8B9061C Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B9073C Offset: 0x8B9073C VA: 0x8B9073C Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B9085C Offset: 0x8B9085C VA: 0x8B9085C Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B9097C Offset: 0x8B9097C VA: 0x8B9097C Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B90A9C Offset: 0x8B90A9C VA: 0x8B90A9C Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B90BBC Offset: 0x8B90BBC VA: 0x8B90BBC Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B90CDC Offset: 0x8B90CDC VA: 0x8B90CDC Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B90CEC Offset: 0x8B90CEC VA: 0x8B90CEC Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B90E0C Offset: 0x8B90E0C VA: 0x8B90E0C Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B90F2C Offset: 0x8B90F2C VA: 0x8B90F2C Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B9104C Offset: 0x8B9104C VA: 0x8B9104C Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B9115C Offset: 0x8B9115C VA: 0x8B9115C Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
