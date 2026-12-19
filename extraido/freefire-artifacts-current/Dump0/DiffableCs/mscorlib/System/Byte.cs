// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Byte : IComparable, IConvertible, IFormattable, IComparable<byte>, IEquatable<byte>, ISpanFormattable // TypeDefIndex: 39959
{

	// Fields
	private readonly byte m_value; // 0x0
	public const byte MaxValue = 255;
	public const byte MinValue = 0;

	// Methods

	// RVA: 0x8AD90BC Offset: 0x8AD90BC VA: 0x8AD90BC Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8AD91AC Offset: 0x8AD91AC VA: 0x8AD91AC Slot: 23
	public int CompareTo(byte value) { }

	// RVA: 0x8AD91C4 Offset: 0x8AD91C4 VA: 0x8AD91C4 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8AD9314 Offset: 0x8AD9314 VA: 0x8AD9314 Slot: 24
	public bool Equals(byte obj) { }

	// RVA: 0x8AD9334 Offset: 0x8AD9334 VA: 0x8AD9334 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8AD9344 Offset: 0x8AD9344 VA: 0x8AD9344
	public static byte Parse(string s) { }

	// RVA: 0x8AD9578 Offset: 0x8AD9578 VA: 0x8AD9578
	public static byte Parse(string s, NumberStyles style) { }

	// RVA: 0x8AD9624 Offset: 0x8AD9624 VA: 0x8AD9624
	public static byte Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8AD96C8 Offset: 0x8AD96C8 VA: 0x8AD96C8
	public static byte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8AD93D8 Offset: 0x8AD93D8 VA: 0x8AD93D8
	private static byte Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x8AD977C Offset: 0x8AD977C VA: 0x8AD977C
	public static bool TryParse(string s, out byte result) { }

	// RVA: 0x8AD98A4 Offset: 0x8AD98A4 VA: 0x8AD98A4
	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out byte result) { }

	// RVA: 0x8AD996C Offset: 0x8AD996C VA: 0x8AD996C Slot: 3
	public override string ToString() { }

	// RVA: 0x8AD9AA4 Offset: 0x8AD9AA4 VA: 0x8AD9AA4
	public string ToString(string format) { }

	// RVA: 0x8AD9C64 Offset: 0x8AD9C64 VA: 0x8AD9C64 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8AD9DB4 Offset: 0x8AD9DB4 VA: 0x8AD9DB4 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8AD9F8C Offset: 0x8AD9F8C VA: 0x8AD9F8C Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8ADA0EC Offset: 0x8ADA0EC VA: 0x8ADA0EC Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8ADA0FC Offset: 0x8ADA0FC VA: 0x8ADA0FC Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8ADA228 Offset: 0x8ADA228 VA: 0x8ADA228 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8ADA33C Offset: 0x8ADA33C VA: 0x8ADA33C Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8ADA514 Offset: 0x8ADA514 VA: 0x8ADA514 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8ADA524 Offset: 0x8ADA524 VA: 0x8ADA524 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8ADA638 Offset: 0x8ADA638 VA: 0x8ADA638 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8ADA74C Offset: 0x8ADA74C VA: 0x8ADA74C Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8ADA860 Offset: 0x8ADA860 VA: 0x8ADA860 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8ADA974 Offset: 0x8ADA974 VA: 0x8ADA974 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8ADAA8C Offset: 0x8ADAA8C VA: 0x8ADAA8C Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8ADABA4 Offset: 0x8ADABA4 VA: 0x8ADABA4 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8ADACBC Offset: 0x8ADACBC VA: 0x8ADACBC Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8ADADD4 Offset: 0x8ADADD4 VA: 0x8ADADD4 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8ADB02C Offset: 0x8ADB02C VA: 0x8ADB02C Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8ADB13C Offset: 0x8ADB13C VA: 0x8ADB13C Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
