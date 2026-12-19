// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Boolean : IComparable, IConvertible, IComparable<bool>, IEquatable<bool> // TypeDefIndex: 39958
{

	// Fields
	private readonly bool m_value; // 0x0
	internal const int True = 1;
	internal const int False = 0;
	internal const string TrueLiteral = "True";
	internal const string FalseLiteral = "False";
	public static readonly string TrueString; // 0x0
	public static readonly string FalseString; // 0x8

	// Methods

	// RVA: 0x8AD645C Offset: 0x8AD645C VA: 0x8AD645C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8AD647C Offset: 0x8AD647C VA: 0x8AD647C Slot: 3
	public override string ToString() { }

	// RVA: 0x8AD655C Offset: 0x8AD655C VA: 0x8AD655C Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8AD66AC Offset: 0x8AD66AC VA: 0x8AD66AC Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8AD67FC Offset: 0x8AD67FC VA: 0x8AD67FC Slot: 23
	public bool Equals(bool obj) { }

	// RVA: 0x8AD681C Offset: 0x8AD681C VA: 0x8AD681C Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x8AD6934 Offset: 0x8AD6934 VA: 0x8AD6934 Slot: 22
	public int CompareTo(bool value) { }

	// RVA: 0x8AD696C Offset: 0x8AD696C VA: 0x8AD696C
	public static bool Parse(string value) { }

	// RVA: 0x8AD6A64 Offset: 0x8AD6A64 VA: 0x8AD6A64
	public static bool Parse(ReadOnlySpan<char> value) { }

	// RVA: 0x8AD6E74 Offset: 0x8AD6E74 VA: 0x8AD6E74
	public static bool TryParse(string value, out bool result) { }

	// RVA: 0x8AD6B54 Offset: 0x8AD6B54 VA: 0x8AD6B54
	public static bool TryParse(ReadOnlySpan<char> value, out bool result) { }

	// RVA: 0x8AD6F4C Offset: 0x8AD6F4C VA: 0x8AD6F4C
	private static ReadOnlySpan<char> TrimWhiteSpaceAndNull(ReadOnlySpan<char> value) { }

	// RVA: 0x8AD7308 Offset: 0x8AD7308 VA: 0x8AD7308 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8AD7318 Offset: 0x8AD7318 VA: 0x8AD7318 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8AD7338 Offset: 0x8AD7338 VA: 0x8AD7338 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8AD7448 Offset: 0x8AD7448 VA: 0x8AD7448 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8AD756C Offset: 0x8AD756C VA: 0x8AD756C Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8AD7690 Offset: 0x8AD7690 VA: 0x8AD7690 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8AD77B4 Offset: 0x8AD77B4 VA: 0x8AD77B4 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8AD78D8 Offset: 0x8AD78D8 VA: 0x8AD78D8 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8AD79FC Offset: 0x8AD79FC VA: 0x8AD79FC Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8AD7B20 Offset: 0x8AD7B20 VA: 0x8AD7B20 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8AD7C48 Offset: 0x8AD7C48 VA: 0x8AD7C48 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8AD7D70 Offset: 0x8AD7D70 VA: 0x8AD7D70 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8AD7E64 Offset: 0x8AD7E64 VA: 0x8AD7E64 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8AD7F58 Offset: 0x8AD7F58 VA: 0x8AD7F58 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8AD8190 Offset: 0x8AD8190 VA: 0x8AD8190 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8AD82A0 Offset: 0x8AD82A0 VA: 0x8AD82A0 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x8AD9028 Offset: 0x8AD9028 VA: 0x8AD9028
	private static void .cctor() { }
}
