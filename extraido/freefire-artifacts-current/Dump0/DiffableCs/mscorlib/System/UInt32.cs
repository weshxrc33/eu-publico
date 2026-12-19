// Dll : mscorlib.dll
// Namespace: System
[CLSCompliant(false)]
[IsReadOnly]
[Serializable]
public struct UInt32 : IComparable, IConvertible, IFormattable, IComparable<uint>, IEquatable<uint>, ISpanFormattable // TypeDefIndex: 40089
{

	// Fields
	private readonly uint m_value; // 0x0
	public const uint MaxValue = 520159231;
	public const uint MinValue = 0;

	// Methods

	// RVA: 0x8B8D34C Offset: 0x8B8D34C VA: 0x8B8D34C Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B8D448 Offset: 0x8B8D448 VA: 0x8B8D448 Slot: 23
	public int CompareTo(uint value) { }

	// RVA: 0x8B8D470 Offset: 0x8B8D470 VA: 0x8B8D470 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8B8D5C0 Offset: 0x8B8D5C0 VA: 0x8B8D5C0 Slot: 24
	public bool Equals(uint obj) { }

	// RVA: 0x8B8D5E0 Offset: 0x8B8D5E0 VA: 0x8B8D5E0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B8D5F0 Offset: 0x8B8D5F0 VA: 0x8B8D5F0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B8D728 Offset: 0x8B8D728 VA: 0x8B8D728 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B8D878 Offset: 0x8B8D878 VA: 0x8B8D878
	public string ToString(string format) { }

	// RVA: 0x8B8DA38 Offset: 0x8B8DA38 VA: 0x8B8DA38 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B8DC10 Offset: 0x8B8DC10 VA: 0x8B8DC10 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8DD70 Offset: 0x8B8DD70 VA: 0x8B8DD70
	public static uint Parse(string s) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8DE48 Offset: 0x8B8DE48 VA: 0x8B8DE48
	public static uint Parse(string s, NumberStyles style) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8DF38 Offset: 0x8B8DF38 VA: 0x8B8DF38
	public static uint Parse(string s, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8E018 Offset: 0x8B8E018 VA: 0x8B8E018
	public static uint Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8E110 Offset: 0x8B8E110 VA: 0x8B8E110
	public static bool TryParse(string s, out uint result) { }

	[CLSCompliant(false)]
	// RVA: 0x8B8E1F0 Offset: 0x8B8E1F0 VA: 0x8B8E1F0
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out uint result) { }

	// RVA: 0x8B8E2E8 Offset: 0x8B8E2E8 VA: 0x8B8E2E8 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B8E2F8 Offset: 0x8B8E2F8 VA: 0x8B8E2F8 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B8E418 Offset: 0x8B8E418 VA: 0x8B8E418 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B8E538 Offset: 0x8B8E538 VA: 0x8B8E538 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B8E658 Offset: 0x8B8E658 VA: 0x8B8E658 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B8E778 Offset: 0x8B8E778 VA: 0x8B8E778 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B8E898 Offset: 0x8B8E898 VA: 0x8B8E898 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B8E9B8 Offset: 0x8B8E9B8 VA: 0x8B8E9B8 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B8EAD8 Offset: 0x8B8EAD8 VA: 0x8B8EAD8 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B8EAE8 Offset: 0x8B8EAE8 VA: 0x8B8EAE8 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B8EC08 Offset: 0x8B8EC08 VA: 0x8B8EC08 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B8ED28 Offset: 0x8B8ED28 VA: 0x8B8ED28 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B8EE48 Offset: 0x8B8EE48 VA: 0x8B8EE48 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B8EF68 Offset: 0x8B8EF68 VA: 0x8B8EF68 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B8F088 Offset: 0x8B8F088 VA: 0x8B8F088 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B8F198 Offset: 0x8B8F198 VA: 0x8B8F198 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
