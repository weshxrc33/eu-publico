// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
[IsReadOnly]
[Serializable]
public struct SByte : IComparable, IConvertible, IFormattable, IComparable<sbyte>, IEquatable<sbyte>, ISpanFormattable // TypeDefIndex: 40059
{

	// Fields
	private readonly sbyte m_value; // 0x0
	public const sbyte MaxValue = 127;
	public const sbyte MinValue = -128;

	// Methods

	// RVA: 0x8B7A400 Offset: 0x8B7A400 VA: 0x8B7A400 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x8B7A4F4 Offset: 0x8B7A4F4 VA: 0x8B7A4F4 Slot: 23
	public int CompareTo(sbyte value) { }

	// RVA: 0x8B7A50C Offset: 0x8B7A50C VA: 0x8B7A50C Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B7A65C Offset: 0x8B7A65C VA: 0x8B7A65C Slot: 24
	public bool Equals(sbyte obj) { }

	// RVA: 0x8B7A67C Offset: 0x8B7A67C VA: 0x8B7A67C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B7A694 Offset: 0x8B7A694 VA: 0x8B7A694 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B7A7CC Offset: 0x8B7A7CC VA: 0x8B7A7CC Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B7A91C Offset: 0x8B7A91C VA: 0x8B7A91C Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B7AAB0 Offset: 0x8B7AAB0 VA: 0x8B7AAB0 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B7ABD8 Offset: 0x8B7ABD8 VA: 0x8B7ABD8
	public static sbyte Parse(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x8B7AE38 Offset: 0x8B7AE38 VA: 0x8B7AE38
	public static sbyte Parse(string s, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B7AED8 Offset: 0x8B7AED8 VA: 0x8B7AED8
	public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B7AC94 Offset: 0x8B7AC94 VA: 0x8B7AC94
	private static sbyte Parse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x8B7AF88 Offset: 0x8B7AF88 VA: 0x8B7AF88 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B7AF98 Offset: 0x8B7AF98 VA: 0x8B7AF98 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B7B0B8 Offset: 0x8B7B0B8 VA: 0x8B7B0B8 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B7B1D8 Offset: 0x8B7B1D8 VA: 0x8B7B1D8 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B7B1E8 Offset: 0x8B7B1E8 VA: 0x8B7B1E8 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B7B308 Offset: 0x8B7B308 VA: 0x8B7B308 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B7B428 Offset: 0x8B7B428 VA: 0x8B7B428 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B7B548 Offset: 0x8B7B548 VA: 0x8B7B548 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B7B558 Offset: 0x8B7B558 VA: 0x8B7B558 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B7B678 Offset: 0x8B7B678 VA: 0x8B7B678 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B7B798 Offset: 0x8B7B798 VA: 0x8B7B798 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B7B8B8 Offset: 0x8B7B8B8 VA: 0x8B7B8B8 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B7B9D8 Offset: 0x8B7B9D8 VA: 0x8B7B9D8 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B7BAF8 Offset: 0x8B7BAF8 VA: 0x8B7BAF8 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B7BC18 Offset: 0x8B7BC18 VA: 0x8B7BC18 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B7BD28 Offset: 0x8B7BD28 VA: 0x8B7BD28 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
