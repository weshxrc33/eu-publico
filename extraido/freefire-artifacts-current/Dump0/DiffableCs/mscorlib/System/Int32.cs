// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Int32 : IComparable, IConvertible, IFormattable, IComparable<int>, IEquatable<int>, ISpanFormattable // TypeDefIndex: 40019
{

	// Fields
	private readonly int m_value; // 0x0
	public const int MaxValue = -260046848;
	public const int MinValue = -268435456;

	// Methods

	// RVA: 0x8B6062C Offset: 0x8B6062C VA: 0x8B6062C Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B60728 Offset: 0x8B60728 VA: 0x8B60728 Slot: 23
	public int CompareTo(int value) { }

	// RVA: 0x8B60750 Offset: 0x8B60750 VA: 0x8B60750 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B608A0 Offset: 0x8B608A0 VA: 0x8B608A0 Slot: 24
	public bool Equals(int obj) { }

	// RVA: 0x8B608C0 Offset: 0x8B608C0 VA: 0x8B608C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B608D0 Offset: 0x8B608D0 VA: 0x8B608D0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B60A00 Offset: 0x8B60A00 VA: 0x8B60A00
	public string ToString(string format) { }

	// RVA: 0x8B60BB8 Offset: 0x8B60BB8 VA: 0x8B60BB8 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B60D00 Offset: 0x8B60D00 VA: 0x8B60D00 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B60ED0 Offset: 0x8B60ED0 VA: 0x8B60ED0 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B61028 Offset: 0x8B61028 VA: 0x8B61028
	public static int Parse(string s) { }

	// RVA: 0x8B61124 Offset: 0x8B61124 VA: 0x8B61124
	public static int Parse(string s, NumberStyles style) { }

	// RVA: 0x8B61244 Offset: 0x8B61244 VA: 0x8B61244
	public static int Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B61330 Offset: 0x8B61330 VA: 0x8B61330
	public static int Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B61440 Offset: 0x8B61440 VA: 0x8B61440
	public static bool TryParse(string s, out int result) { }

	// RVA: 0x8B6157C Offset: 0x8B6157C VA: 0x8B6157C
	public static bool TryParse(ReadOnlySpan<char> s, out int result) { }

	// RVA: 0x8B6167C Offset: 0x8B6167C VA: 0x8B6167C
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result) { }

	// RVA: 0x8B61770 Offset: 0x8B61770 VA: 0x8B61770 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B61780 Offset: 0x8B61780 VA: 0x8B61780 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B618A0 Offset: 0x8B618A0 VA: 0x8B618A0 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B619C0 Offset: 0x8B619C0 VA: 0x8B619C0 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B61AE0 Offset: 0x8B61AE0 VA: 0x8B61AE0 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B61C00 Offset: 0x8B61C00 VA: 0x8B61C00 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B61D20 Offset: 0x8B61D20 VA: 0x8B61D20 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B61E40 Offset: 0x8B61E40 VA: 0x8B61E40 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B61E50 Offset: 0x8B61E50 VA: 0x8B61E50 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B61F70 Offset: 0x8B61F70 VA: 0x8B61F70 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B62090 Offset: 0x8B62090 VA: 0x8B62090 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B621B0 Offset: 0x8B621B0 VA: 0x8B621B0 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B622D0 Offset: 0x8B622D0 VA: 0x8B622D0 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B623F0 Offset: 0x8B623F0 VA: 0x8B623F0 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B62510 Offset: 0x8B62510 VA: 0x8B62510 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B62618 Offset: 0x8B62618 VA: 0x8B62618 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
