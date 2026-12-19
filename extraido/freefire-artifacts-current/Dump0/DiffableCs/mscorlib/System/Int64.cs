// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Int64 : IComparable, IConvertible, IFormattable, IComparable<long>, IEquatable<long>, ISpanFormattable // TypeDefIndex: 40020
{

	// Fields
	private readonly long m_value; // 0x0
	public const long MaxValue = 9223372036854775807;
	public const long MinValue = -9223372036854775808;

	// Methods

	// RVA: 0x8B62788 Offset: 0x8B62788 VA: 0x8B62788 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B62884 Offset: 0x8B62884 VA: 0x8B62884 Slot: 23
	public int CompareTo(long value) { }

	// RVA: 0x8B628AC Offset: 0x8B628AC VA: 0x8B628AC Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B629FC Offset: 0x8B629FC VA: 0x8B629FC Slot: 24
	public bool Equals(long obj) { }

	// RVA: 0x8B62A1C Offset: 0x8B62A1C VA: 0x8B62A1C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B62A34 Offset: 0x8B62A34 VA: 0x8B62A34 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B62E78 Offset: 0x8B62E78 VA: 0x8B62E78 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B62FC0 Offset: 0x8B62FC0 VA: 0x8B62FC0
	public string ToString(string format) { }

	// RVA: 0x8B63178 Offset: 0x8B63178 VA: 0x8B63178 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B63348 Offset: 0x8B63348 VA: 0x8B63348 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B6380C Offset: 0x8B6380C VA: 0x8B6380C
	public static long Parse(string s) { }

	// RVA: 0x8B63B9C Offset: 0x8B63B9C VA: 0x8B63B9C
	public static long Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B63C88 Offset: 0x8B63C88 VA: 0x8B63C88
	public static long Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B63D98 Offset: 0x8B63D98 VA: 0x8B63D98
	public static bool TryParse(string s, out long result) { }

	// RVA: 0x8B640D4 Offset: 0x8B640D4 VA: 0x8B640D4
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out long result) { }

	// RVA: 0x8B641C8 Offset: 0x8B641C8 VA: 0x8B641C8 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B641D8 Offset: 0x8B641D8 VA: 0x8B641D8 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B642F8 Offset: 0x8B642F8 VA: 0x8B642F8 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B64418 Offset: 0x8B64418 VA: 0x8B64418 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B64538 Offset: 0x8B64538 VA: 0x8B64538 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B64658 Offset: 0x8B64658 VA: 0x8B64658 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B64778 Offset: 0x8B64778 VA: 0x8B64778 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B64898 Offset: 0x8B64898 VA: 0x8B64898 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B649B8 Offset: 0x8B649B8 VA: 0x8B649B8 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B64AD8 Offset: 0x8B64AD8 VA: 0x8B64AD8 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B64AE8 Offset: 0x8B64AE8 VA: 0x8B64AE8 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B64C08 Offset: 0x8B64C08 VA: 0x8B64C08 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B64D28 Offset: 0x8B64D28 VA: 0x8B64D28 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B64E48 Offset: 0x8B64E48 VA: 0x8B64E48 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B64F68 Offset: 0x8B64F68 VA: 0x8B64F68 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B65070 Offset: 0x8B65070 VA: 0x8B65070 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
