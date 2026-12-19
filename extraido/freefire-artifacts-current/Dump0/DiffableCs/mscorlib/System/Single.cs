// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Single : IComparable, IConvertible, IFormattable, IComparable<float>, IEquatable<float>, ISpanFormattable // TypeDefIndex: 40061
{

	// Fields
	private readonly float m_value; // 0x0
	public const float MinValue = -340282350000000000000000000000000000000;
	public const float Epsilon = 0.000000000000000000000000000000000000000000001;
	public const float MaxValue = 340282350000000000000000000000000000000;
	public const float PositiveInfinity = inf;
	public const float NegativeInfinity = -inf;
	public const float NaN = NaN;
	internal const float NegativeZero = -0;

	// Methods

	[NonVersionable]
	// RVA: 0x8B7BEA0 Offset: 0x8B7BEA0 VA: 0x8B7BEA0
	public static bool IsInfinity(float f) { }

	[NonVersionable]
	// RVA: 0x8B7BEB8 Offset: 0x8B7BEB8 VA: 0x8B7BEB8
	public static bool IsNaN(float f) { }

	[NonVersionable]
	// RVA: 0x8B7BED0 Offset: 0x8B7BED0 VA: 0x8B7BED0
	public static bool IsPositiveInfinity(float f) { }

	// RVA: 0x8B7BEE4 Offset: 0x8B7BEE4 VA: 0x8B7BEE4 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B7C038 Offset: 0x8B7C038 VA: 0x8B7C038 Slot: 23
	public int CompareTo(float value) { }

	// RVA: 0x8B7C0E8 Offset: 0x8B7C0E8 VA: 0x8B7C0E8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B7C2B0 Offset: 0x8B7C2B0 VA: 0x8B7C2B0 Slot: 24
	public bool Equals(float obj) { }

	// RVA: 0x8B7C330 Offset: 0x8B7C330 VA: 0x8B7C330 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B7C360 Offset: 0x8B7C360 VA: 0x8B7C360 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B7C468 Offset: 0x8B7C468 VA: 0x8B7C468 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B7C580 Offset: 0x8B7C580 VA: 0x8B7C580
	public string ToString(string format) { }

	// RVA: 0x8B7C690 Offset: 0x8B7C690 VA: 0x8B7C690 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B7C7C0 Offset: 0x8B7C7C0 VA: 0x8B7C7C0 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B7C950 Offset: 0x8B7C950 VA: 0x8B7C950
	public static float Parse(string s) { }

	// RVA: 0x8B7CA28 Offset: 0x8B7CA28 VA: 0x8B7CA28
	public static float Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B7CB08 Offset: 0x8B7CB08 VA: 0x8B7CB08
	public static float Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B7CC00 Offset: 0x8B7CC00 VA: 0x8B7CC00
	public static bool TryParse(string s, out float result) { }

	// RVA: 0x8B7CF74 Offset: 0x8B7CF74 VA: 0x8B7CF74
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result) { }

	// RVA: 0x8B7CC90 Offset: 0x8B7CC90 VA: 0x8B7CC90
	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out float result) { }

	// RVA: 0x8B7D02C Offset: 0x8B7D02C VA: 0x8B7D02C Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B7D03C Offset: 0x8B7D03C VA: 0x8B7D03C Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B7D11C Offset: 0x8B7D11C VA: 0x8B7D11C Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B7D22C Offset: 0x8B7D22C VA: 0x8B7D22C Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B7D30C Offset: 0x8B7D30C VA: 0x8B7D30C Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B7D3EC Offset: 0x8B7D3EC VA: 0x8B7D3EC Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B7D4CC Offset: 0x8B7D4CC VA: 0x8B7D4CC Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B7D5AC Offset: 0x8B7D5AC VA: 0x8B7D5AC Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B7D68C Offset: 0x8B7D68C VA: 0x8B7D68C Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B7D76C Offset: 0x8B7D76C VA: 0x8B7D76C Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B7D84C Offset: 0x8B7D84C VA: 0x8B7D84C Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B7D92C Offset: 0x8B7D92C VA: 0x8B7D92C Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B7D93C Offset: 0x8B7D93C VA: 0x8B7D93C Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B7DA1C Offset: 0x8B7DA1C VA: 0x8B7DA1C Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B7DAFC Offset: 0x8B7DAFC VA: 0x8B7DAFC Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B7DC0C Offset: 0x8B7DC0C VA: 0x8B7DC0C Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
