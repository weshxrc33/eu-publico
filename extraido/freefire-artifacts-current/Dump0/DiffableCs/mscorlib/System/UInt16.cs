// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
[IsReadOnly]
[Serializable]
public struct UInt16 : IComparable, IConvertible, IFormattable, IComparable<ushort>, IEquatable<ushort>, ISpanFormattable // TypeDefIndex: 40088
{

	// Fields
	private readonly ushort m_value; // 0x0
	public const ushort MaxValue = 65535;
	public const ushort MinValue = 0;

	// Methods

	// RVA: 0x8B8B3B8 Offset: 0x8B8B3B8 VA: 0x8B8B3B8 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B8B4AC Offset: 0x8B8B4AC VA: 0x8B8B4AC Slot: 23
	public int CompareTo(ushort value) { }

	// RVA: 0x8B8B4C4 Offset: 0x8B8B4C4 VA: 0x8B8B4C4 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B8B614 Offset: 0x8B8B614 VA: 0x8B8B614 Slot: 24
	public bool Equals(ushort obj) { }

	// RVA: 0x8B8B634 Offset: 0x8B8B634 VA: 0x8B8B634 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B8B644 Offset: 0x8B8B644 VA: 0x8B8B644 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B8B77C Offset: 0x8B8B77C VA: 0x8B8B77C Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B8B8CC Offset: 0x8B8B8CC VA: 0x8B8B8CC
	public string ToString(string format) { }

	// RVA: 0x8B8BA8C Offset: 0x8B8BA8C VA: 0x8B8BA8C Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B8BC64 Offset: 0x8B8BC64 VA: 0x8B8BC64 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8BDC4 Offset: 0x8B8BDC4 VA: 0x8B8BDC4
	public static ushort Parse(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8BFEC Offset: 0x8B8BFEC VA: 0x8B8BFEC
	public static ushort Parse(string s, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8C08C Offset: 0x8B8C08C VA: 0x8B8C08C
	public static ushort Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B8BE54 Offset: 0x8B8BE54 VA: 0x8B8BE54
	private static ushort Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8C13C Offset: 0x8B8C13C VA: 0x8B8C13C
	public static bool TryParse(string s, out ushort result) { }

	// RVA: 0x8B8C264 Offset: 0x8B8C264 VA: 0x8B8C264
	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out ushort result) { }

	// RVA: 0x8B8C32C Offset: 0x8B8C32C VA: 0x8B8C32C Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B8C33C Offset: 0x8B8C33C VA: 0x8B8C33C Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B8C45C Offset: 0x8B8C45C VA: 0x8B8C45C Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B8C57C Offset: 0x8B8C57C VA: 0x8B8C57C Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B8C69C Offset: 0x8B8C69C VA: 0x8B8C69C Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B8C7BC Offset: 0x8B8C7BC VA: 0x8B8C7BC Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B8C8DC Offset: 0x8B8C8DC VA: 0x8B8C8DC Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B8C8EC Offset: 0x8B8C8EC VA: 0x8B8C8EC Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B8CA0C Offset: 0x8B8CA0C VA: 0x8B8CA0C Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B8CB2C Offset: 0x8B8CB2C VA: 0x8B8CB2C Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B8CC4C Offset: 0x8B8CC4C VA: 0x8B8CC4C Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B8CD6C Offset: 0x8B8CD6C VA: 0x8B8CD6C Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B8CE8C Offset: 0x8B8CE8C VA: 0x8B8CE8C Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B8CFAC Offset: 0x8B8CFAC VA: 0x8B8CFAC Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B8D0CC Offset: 0x8B8D0CC VA: 0x8B8D0CC Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B8D1DC Offset: 0x8B8D1DC VA: 0x8B8D1DC Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
