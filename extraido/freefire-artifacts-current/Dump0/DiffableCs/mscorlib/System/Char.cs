// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct Char : IComparable, IComparable<char>, IEquatable<char>, IConvertible // TypeDefIndex: 39961
{

	// Fields
	private readonly char m_value; // 0x0
	public const char MaxValue = '￿';
	public const char MinValue = '\0';
	private static readonly byte[] s_categoryForLatin1; // 0x0
	internal const int UNICODE_PLANE00_END = 65535;
	internal const int UNICODE_PLANE01_START = 65536;
	internal const int UNICODE_PLANE16_END = 1114111;
	internal const int HIGH_SURROGATE_START = 55296;
	internal const int LOW_SURROGATE_END = 57343;

	// Methods

	// RVA: 0x8ADB2D0 Offset: 0x8ADB2D0 VA: 0x8ADB2D0
	private static bool IsLatin1(char ch) { }

	// RVA: 0x8ADB2DC Offset: 0x8ADB2DC VA: 0x8ADB2DC
	private static bool IsAscii(char ch) { }

	// RVA: 0x8ADB2E8 Offset: 0x8ADB2E8 VA: 0x8ADB2E8
	private static UnicodeCategory GetLatin1UnicodeCategory(char ch) { }

	// RVA: 0x8ADB388 Offset: 0x8ADB388 VA: 0x8ADB388 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8ADB3A0 Offset: 0x8ADB3A0 VA: 0x8ADB3A0 Slot: 0
	public override bool Equals(object obj) { }

	[NonVersionable]
	// RVA: 0x8ADB4F0 Offset: 0x8ADB4F0 VA: 0x8ADB4F0 Slot: 6
	public bool Equals(char obj) { }

	// RVA: 0x8ADB510 Offset: 0x8ADB510 VA: 0x8ADB510 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8ADB600 Offset: 0x8ADB600 VA: 0x8ADB600 Slot: 5
	public int CompareTo(char value) { }

	// RVA: 0x8AC5FD8 Offset: 0x8AC5FD8 VA: 0x8AC5FD8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8ADB6B0 Offset: 0x8ADB6B0 VA: 0x8ADB6B0 Slot: 22
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8ADB618 Offset: 0x8ADB618 VA: 0x8ADB618
	public static string ToString(char c) { }

	// RVA: 0x8ADB7D0 Offset: 0x8ADB7D0 VA: 0x8ADB7D0
	public static char Parse(string s) { }

	// RVA: 0x8ADB88C Offset: 0x8ADB88C VA: 0x8ADB88C
	public static bool TryParse(string s, out char result) { }

	// RVA: 0x8AD1B0C Offset: 0x8AD1B0C VA: 0x8AD1B0C
	public static bool IsDigit(char c) { }

	// RVA: 0x8ADB8D8 Offset: 0x8ADB8D8 VA: 0x8ADB8D8
	internal static bool CheckLetter(UnicodeCategory uc) { }

	// RVA: 0x8ADB8E4 Offset: 0x8ADB8E4 VA: 0x8ADB8E4
	public static bool IsLetter(char c) { }

	// RVA: 0x8ADBA88 Offset: 0x8ADBA88 VA: 0x8ADBA88
	private static bool IsWhiteSpaceLatin1(char c) { }

	// RVA: 0x8AD7244 Offset: 0x8AD7244 VA: 0x8AD7244
	public static bool IsWhiteSpace(char c) { }

	// RVA: 0x8ADBAB0 Offset: 0x8ADBAB0 VA: 0x8ADBAB0
	public static bool IsUpper(char c) { }

	// RVA: 0x8ADBC20 Offset: 0x8ADBC20 VA: 0x8ADBC20
	public static bool IsLower(char c) { }

	// RVA: 0x8ADBD90 Offset: 0x8ADBD90 VA: 0x8ADBD90
	internal static bool CheckPunctuation(UnicodeCategory uc) { }

	// RVA: 0x8ADBDA0 Offset: 0x8ADBDA0 VA: 0x8ADBDA0
	public static bool IsPunctuation(char c) { }

	// RVA: 0x8ADBED8 Offset: 0x8ADBED8 VA: 0x8ADBED8
	internal static bool CheckLetterOrDigit(UnicodeCategory uc) { }

	// RVA: 0x8ADBEF0 Offset: 0x8ADBEF0 VA: 0x8ADBEF0
	public static bool IsLetterOrDigit(char c) { }

	// RVA: 0x8ADC068 Offset: 0x8ADC068 VA: 0x8ADC068
	public static char ToUpper(char c) { }

	// RVA: 0x8ADC134 Offset: 0x8ADC134 VA: 0x8ADC134
	public static char ToUpperInvariant(char c) { }

	// RVA: 0x8ADC200 Offset: 0x8ADC200 VA: 0x8ADC200
	public static char ToLower(char c) { }

	// RVA: 0x8ADC2CC Offset: 0x8ADC2CC VA: 0x8ADC2CC
	public static char ToLowerInvariant(char c) { }

	// RVA: 0x8ADC398 Offset: 0x8ADC398 VA: 0x8ADC398 Slot: 7
	public TypeCode GetTypeCode() { }

	// RVA: 0x8ADC3A8 Offset: 0x8ADC3A8 VA: 0x8ADC3A8 Slot: 8
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8ADC4B8 Offset: 0x8ADC4B8 VA: 0x8ADC4B8 Slot: 9
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8ADC4C8 Offset: 0x8ADC4C8 VA: 0x8ADC4C8 Slot: 10
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8ADC6B4 Offset: 0x8ADC6B4 VA: 0x8ADC6B4 Slot: 11
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8ADC8A0 Offset: 0x8ADC8A0 VA: 0x8ADC8A0 Slot: 12
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8ADCA78 Offset: 0x8ADCA78 VA: 0x8ADCA78 Slot: 13
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8ADCB8C Offset: 0x8ADCB8C VA: 0x8ADCB8C Slot: 14
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8ADCCA0 Offset: 0x8ADCCA0 VA: 0x8ADCCA0 Slot: 15
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8ADCDB4 Offset: 0x8ADCDB4 VA: 0x8ADCDB4 Slot: 16
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8ADCECC Offset: 0x8ADCECC VA: 0x8ADCECC Slot: 17
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8ADCFE4 Offset: 0x8ADCFE4 VA: 0x8ADCFE4 Slot: 18
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8ADD0F4 Offset: 0x8ADD0F4 VA: 0x8ADD0F4 Slot: 19
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8ADD204 Offset: 0x8ADD204 VA: 0x8ADD204 Slot: 20
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8ADD314 Offset: 0x8ADD314 VA: 0x8ADD314 Slot: 21
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8ADD424 Offset: 0x8ADD424 VA: 0x8ADD424 Slot: 23
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x8ADD58C Offset: 0x8ADD58C VA: 0x8ADD58C
	public static bool IsControl(char c) { }

	// RVA: 0x8ADD6C0 Offset: 0x8ADD6C0 VA: 0x8ADD6C0
	public static bool IsDigit(string s, int index) { }

	// RVA: 0x8ADD810 Offset: 0x8ADD810 VA: 0x8ADD810
	public static bool IsLetterOrDigit(string s, int index) { }

	// RVA: 0x8ADDA30 Offset: 0x8ADDA30 VA: 0x8ADDA30
	internal static bool CheckNumber(UnicodeCategory uc) { }

	// RVA: 0x8ADDA40 Offset: 0x8ADDA40 VA: 0x8ADDA40
	public static bool IsNumber(char c) { }

	// RVA: 0x8ADDBCC Offset: 0x8ADDBCC VA: 0x8ADDBCC
	public static bool IsSurrogate(char c) { }

	// RVA: 0x8ADDBE0 Offset: 0x8ADDBE0 VA: 0x8ADDBE0
	public static bool IsSurrogate(string s, int index) { }

	// RVA: 0x8ADDD00 Offset: 0x8ADDD00 VA: 0x8ADDD00
	internal static bool CheckSymbol(UnicodeCategory uc) { }

	// RVA: 0x8ADDD10 Offset: 0x8ADDD10 VA: 0x8ADDD10
	public static bool IsSymbol(char c) { }

	// RVA: 0x8ADDE48 Offset: 0x8ADDE48 VA: 0x8ADDE48
	public static UnicodeCategory GetUnicodeCategory(char c) { }

	// RVA: 0x8ADDF68 Offset: 0x8ADDF68 VA: 0x8ADDF68
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	// RVA: 0x8ADE144 Offset: 0x8ADE144 VA: 0x8ADE144
	public static bool IsHighSurrogate(char c) { }

	// RVA: 0x8ADE158 Offset: 0x8ADE158 VA: 0x8ADE158
	public static bool IsHighSurrogate(string s, int index) { }

	// RVA: 0x8ADE284 Offset: 0x8ADE284 VA: 0x8ADE284
	public static bool IsLowSurrogate(char c) { }

	// RVA: 0x8ADE298 Offset: 0x8ADE298 VA: 0x8ADE298
	public static bool IsSurrogatePair(string s, int index) { }

	// RVA: 0x8ADE400 Offset: 0x8ADE400 VA: 0x8ADE400
	public static bool IsSurrogatePair(char highSurrogate, char lowSurrogate) { }

	// RVA: 0x8ADE420 Offset: 0x8ADE420 VA: 0x8ADE420
	public static int ConvertToUtf32(char highSurrogate, char lowSurrogate) { }

	// RVA: 0x8ADE564 Offset: 0x8ADE564 VA: 0x8ADE564
	public static int ConvertToUtf32(string s, int index) { }

	// RVA: 0x8ADE78C Offset: 0x8ADE78C VA: 0x8ADE78C
	private static void .cctor() { }
}
