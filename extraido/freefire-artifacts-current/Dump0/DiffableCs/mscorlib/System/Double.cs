// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Double : IComparable, IConvertible, IFormattable, IComparable<double>, IEquatable<double>, ISpanFormattable // TypeDefIndex: 39973
{

	// Fields
	private readonly double m_value; // 0x0
	public const double MinValue = -179769313486231570000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000;
	public const double MaxValue = 179769313486231570000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000;
	public const double Epsilon = 0.000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000005;
	public const double NegativeInfinity = -inf;
	public const double PositiveInfinity = inf;
	public const double NaN = NaN;
	internal const double NegativeZero = -0;

	// Methods

	[NonVersionable]
	// RVA: 0x8B42EEC Offset: 0x8B42EEC VA: 0x8B42EEC
	public static bool IsFinite(double d) { }

	[NonVersionable]
	// RVA: 0x8B42F00 Offset: 0x8B42F00 VA: 0x8B42F00
	public static bool IsInfinity(double d) { }

	[NonVersionable]
	// RVA: 0x8B42F18 Offset: 0x8B42F18 VA: 0x8B42F18
	public static bool IsNaN(double d) { }

	[NonVersionable]
	// RVA: 0x8B42F30 Offset: 0x8B42F30 VA: 0x8B42F30
	public static bool IsNegative(double d) { }

	[NonVersionable]
	// RVA: 0x8B42F3C Offset: 0x8B42F3C VA: 0x8B42F3C
	public static bool IsNegativeInfinity(double d) { }

	[NonVersionable]
	// RVA: 0x8B42F50 Offset: 0x8B42F50 VA: 0x8B42F50
	public static bool IsPositiveInfinity(double d) { }

	// RVA: 0x8B42F64 Offset: 0x8B42F64 VA: 0x8B42F64 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B430B8 Offset: 0x8B430B8 VA: 0x8B430B8 Slot: 23
	public int CompareTo(double value) { }

	// RVA: 0x8B43168 Offset: 0x8B43168 VA: 0x8B43168 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B43330 Offset: 0x8B43330 VA: 0x8B43330 Slot: 24
	public bool Equals(double obj) { }

	// RVA: 0x8B433B0 Offset: 0x8B433B0 VA: 0x8B433B0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B433F0 Offset: 0x8B433F0 VA: 0x8B433F0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B434F8 Offset: 0x8B434F8 VA: 0x8B434F8
	public string ToString(string format) { }

	// RVA: 0x8B43608 Offset: 0x8B43608 VA: 0x8B43608 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B43720 Offset: 0x8B43720 VA: 0x8B43720 Slot: 22
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B43850 Offset: 0x8B43850 VA: 0x8B43850 Slot: 25
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B439E0 Offset: 0x8B439E0 VA: 0x8B439E0
	public static double Parse(string s) { }

	// RVA: 0x8B43AE0 Offset: 0x8B43AE0 VA: 0x8B43AE0
	public static double Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B43BD0 Offset: 0x8B43BD0 VA: 0x8B43BD0
	public static double Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x8B43CE4 Offset: 0x8B43CE4 VA: 0x8B43CE4
	public static bool TryParse(string s, out double result) { }

	// RVA: 0x8B44058 Offset: 0x8B44058 VA: 0x8B44058
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result) { }

	// RVA: 0x8B43D74 Offset: 0x8B43D74 VA: 0x8B43D74
	private static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out double result) { }

	// RVA: 0x8B44110 Offset: 0x8B44110 VA: 0x8B44110 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B44120 Offset: 0x8B44120 VA: 0x8B44120 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B44200 Offset: 0x8B44200 VA: 0x8B44200 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B44310 Offset: 0x8B44310 VA: 0x8B44310 Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B443F0 Offset: 0x8B443F0 VA: 0x8B443F0 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B444D0 Offset: 0x8B444D0 VA: 0x8B444D0 Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B445B0 Offset: 0x8B445B0 VA: 0x8B445B0 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B44690 Offset: 0x8B44690 VA: 0x8B44690 Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B44770 Offset: 0x8B44770 VA: 0x8B44770 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B44850 Offset: 0x8B44850 VA: 0x8B44850 Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B44930 Offset: 0x8B44930 VA: 0x8B44930 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B44A10 Offset: 0x8B44A10 VA: 0x8B44A10 Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B44AF0 Offset: 0x8B44AF0 VA: 0x8B44AF0 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B44B00 Offset: 0x8B44B00 VA: 0x8B44B00 Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B44BE0 Offset: 0x8B44BE0 VA: 0x8B44BE0 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B44CF0 Offset: 0x8B44CF0 VA: 0x8B44CF0 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}
