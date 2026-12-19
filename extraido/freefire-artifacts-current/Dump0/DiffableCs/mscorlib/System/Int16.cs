// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Int16 : IComparable, IConvertible, IFormattable, IComparable<short>, IEquatable<short>, ISpanFormattable // TypeDefIndex: 40018
{

	// Fields
	private readonly short m_value; // 0x0
	public const short MaxValue = 32767;
	public const short MinValue = -32768;

	// Methods

	// RVA: 0x8B5D77C Offset: 0x8B5D77C VA: 0x8B5D77C Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B5D870 Offset: 0x8B5D870 VA: 0x8B5D870 Slot: 23
	public int CompareTo(short value) { }

	// RVA: 0x8B5D888 Offset: 0x8B5D888 VA: 0x8B5D888 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B5D9D8 Offset: 0x8B5D9D8 VA: 0x8B5D9D8 Slot: 24
	public bool Equals(short obj) { }

	// RVA: 0x8B5D9F8 Offset: 0x8B5D9F8 VA: 0x8B5D9F8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B5DA10 Offset: 0x8B5DA10 VA: 0x8B5DA10 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B5DE58 Offset: 0x8B5DE58 VA: 0x8B5DE58 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B5DFA0 Offset: 0x8B5DFA0 VA: 0x8B5DFA0 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B5E3DC Offset: 0x8B5E3DC VA: 0x8B5E3DC Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B5EB64 Offset: 0x8B5EB64 VA: 0x8B5EB64
	public static short Parse(string s) { }

	// RVA: 0x8B5EDA0 Offset: 0x8B5EDA0 VA: 0x8B5EDA0
	public static short Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B5EE44 Offset: 0x8B5EE44 VA: 0x8B5EE44
	public static short Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B5EBF8 Offset: 0x8B5EBF8 VA: 0x8B5EBF8
	private static short Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x8B5F18C Offset: 0x8B5F18C VA: 0x8B5F18C
	public static bool TryParse(string s, out short result) { }

	// RVA: 0x8B5F314 Offset: 0x8B5F314 VA: 0x8B5F314
	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out short result) { }

	// RVA: 0x8B5F5E4 Offset: 0x8B5F5E4 VA: 0x8B5F5E4 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B5F5F4 Offset: 0x8B5F5F4 VA: 0x8B5F5F4 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B5F714 Offset: 0x8B5F714 VA: 0x8B5F714 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B5F834 Offset: 0x8B5F834 VA: 0x8B5F834 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B5F954 Offset: 0x8B5F954 VA: 0x8B5F954 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B5FA74 Offset: 0x8B5FA74 VA: 0x8B5FA74 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B5FA84 Offset: 0x8B5FA84 VA: 0x8B5FA84 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B5FBA4 Offset: 0x8B5FBA4 VA: 0x8B5FBA4 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B5FCC4 Offset: 0x8B5FCC4 VA: 0x8B5FCC4 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B5FDE4 Offset: 0x8B5FDE4 VA: 0x8B5FDE4 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B5FF04 Offset: 0x8B5FF04 VA: 0x8B5FF04 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B60024 Offset: 0x8B60024 VA: 0x8B60024 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B60144 Offset: 0x8B60144 VA: 0x8B60144 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B60264 Offset: 0x8B60264 VA: 0x8B60264 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B60384 Offset: 0x8B60384 VA: 0x8B60384 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B604BC Offset: 0x8B604BC VA: 0x8B604BC Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
