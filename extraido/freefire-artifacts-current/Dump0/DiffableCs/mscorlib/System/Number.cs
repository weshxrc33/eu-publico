// Dll : mscorlib.dll
// Namespace: System
internal static class Number // TypeDefIndex: 40044
{

	// Fields
	private static readonly string[] s_posCurrencyFormats; // 0x0
	private static readonly string[] s_negCurrencyFormats; // 0x8
	private static readonly string[] s_posPercentFormats; // 0x10
	private static readonly string[] s_negPercentFormats; // 0x18
	private static readonly string[] s_negNumberFormats; // 0x20
	private static readonly int[] s_charToHexLookup; // 0x28
	private static readonly ulong[] s_rgval64Power10; // 0x30
	private static readonly sbyte[] s_rgexp64Power10; // 0x38
	private static readonly ulong[] s_rgval64Power10By16; // 0x40
	private static readonly short[] s_rgexp64Power10By16; // 0x48

	// Methods

	// RVA: 0x8B67DFC Offset: 0x8B67DFC VA: 0x8B67DFC
	public static string FormatDecimal(Decimal value, ReadOnlySpan<char> format, NumberFormatInfo info) { }

	// RVA: 0x8B69B9C Offset: 0x8B69B9C VA: 0x8B69B9C
	public static bool TryFormatDecimal(Decimal value, ReadOnlySpan<char> format, NumberFormatInfo info, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B68114 Offset: 0x8B68114 VA: 0x8B68114
	private static void DecimalToNumber(Decimal value, ref Number.NumberBuffer number) { }

	// RVA: 0x8B69DB0 Offset: 0x8B69DB0 VA: 0x8B69DB0
	public static string FormatDouble(double value, string format, NumberFormatInfo info) { }

	// RVA: 0x8B6A20C Offset: 0x8B6A20C VA: 0x8B6A20C
	public static bool TryFormatDouble(double value, ReadOnlySpan<char> format, NumberFormatInfo info, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B69EFC Offset: 0x8B69EFC VA: 0x8B69EFC
	private static string FormatDouble(ref ValueStringBuilder sb, double value, ReadOnlySpan<char> format, NumberFormatInfo info) { }

	// RVA: 0x8B6AF00 Offset: 0x8B6AF00 VA: 0x8B6AF00
	public static string FormatSingle(float value, string format, NumberFormatInfo info) { }

	// RVA: 0x8B6B364 Offset: 0x8B6B364 VA: 0x8B6B364
	public static bool TryFormatSingle(float value, ReadOnlySpan<char> format, NumberFormatInfo info, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6B04C Offset: 0x8B6B04C VA: 0x8B6B04C
	private static string FormatSingle(ref ValueStringBuilder sb, float value, ReadOnlySpan<char> format, NumberFormatInfo info) { }

	// RVA: 0x8B6A3F8 Offset: 0x8B6A3F8 VA: 0x8B6A3F8
	private static bool TryCopyTo(string source, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B5DAA8 Offset: 0x8B5DAA8 VA: 0x8B5DAA8
	public static string FormatInt32(int value, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B5E7EC Offset: 0x8B5E7EC VA: 0x8B5E7EC
	public static bool TryFormatInt32(int value, ReadOnlySpan<char> format, IFormatProvider provider, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B5E124 Offset: 0x8B5E124 VA: 0x8B5E124
	public static string FormatUInt32(uint value, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B5E4F4 Offset: 0x8B5E4F4 VA: 0x8B5E4F4
	public static bool TryFormatUInt32(uint value, ReadOnlySpan<char> format, IFormatProvider provider, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B62ACC Offset: 0x8B62ACC VA: 0x8B62ACC
	public static string FormatInt64(long value, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B633F4 Offset: 0x8B633F4 VA: 0x8B633F4
	public static bool TryFormatInt64(long value, ReadOnlySpan<char> format, IFormatProvider provider, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6D4DC Offset: 0x8B6D4DC VA: 0x8B6D4DC
	public static string FormatUInt64(ulong value, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B6D94C Offset: 0x8B6D94C VA: 0x8B6D94C
	public static bool TryFormatUInt64(ulong value, ReadOnlySpan<char> format, IFormatProvider provider, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6DC40 Offset: 0x8B6DC40 VA: 0x8B6DC40
	private static void Int32ToNumber(int value, ref Number.NumberBuffer number) { }

	// RVA: 0x8B6B6F4 Offset: 0x8B6B6F4 VA: 0x8B6B6F4
	private static string NegativeInt32ToDecStr(int value, int digits, string sNegative) { }

	// RVA: 0x8B6BD2C Offset: 0x8B6BD2C VA: 0x8B6BD2C
	private static bool TryNegativeInt32ToDecStr(int value, int digits, string sNegative, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6B8AC Offset: 0x8B6B8AC VA: 0x8B6B8AC
	private static string Int32ToHexStr(int value, char hexBase, int digits) { }

	// RVA: 0x8B6BF08 Offset: 0x8B6BF08 VA: 0x8B6BF08
	private static bool TryInt32ToHexStr(int value, char hexBase, int digits, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6DD74 Offset: 0x8B6DD74 VA: 0x8B6DD74
	private static char* Int32ToHexChars(char* buffer, uint value, int hexBase, int digits) { }

	// RVA: 0x8B6DDC8 Offset: 0x8B6DDC8 VA: 0x8B6DDC8
	private static void UInt32ToNumber(uint value, ref Number.NumberBuffer number) { }

	// RVA: 0x8B69D5C Offset: 0x8B69D5C VA: 0x8B69D5C
	internal static char* UInt32ToDecChars(char* bufferEnd, uint value, int digits) { }

	// RVA: 0x8B6B550 Offset: 0x8B6B550 VA: 0x8B6B550
	private static string UInt32ToDecStr(uint value, int digits) { }

	// RVA: 0x8B6BB40 Offset: 0x8B6BB40 VA: 0x8B6BB40
	private static bool TryUInt32ToDecStr(uint value, int digits, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6CA20 Offset: 0x8B6CA20 VA: 0x8B6CA20
	private static void Int64ToNumber(long input, ref Number.NumberBuffer number) { }

	// RVA: 0x8B6C480 Offset: 0x8B6C480 VA: 0x8B6C480
	private static string NegativeInt64ToDecStr(long input, int digits, string sNegative) { }

	// RVA: 0x8B6CED4 Offset: 0x8B6CED4 VA: 0x8B6CED4
	private static bool TryNegativeInt64ToDecStr(long input, int digits, string sNegative, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6C7D0 Offset: 0x8B6C7D0 VA: 0x8B6C7D0
	private static string Int64ToHexStr(long value, char hexBase, int digits) { }

	// RVA: 0x8B6D264 Offset: 0x8B6D264 VA: 0x8B6D264
	private static bool TryInt64ToHexStr(long value, char hexBase, int digits, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B6D788 Offset: 0x8B6D788 VA: 0x8B6D788
	private static void UInt64ToNumber(ulong value, ref Number.NumberBuffer number) { }

	// RVA: 0x8B6C1B8 Offset: 0x8B6C1B8 VA: 0x8B6C1B8
	private static string UInt64ToDecStr(ulong value, int digits) { }

	// RVA: 0x8B6CBF8 Offset: 0x8B6CBF8 VA: 0x8B6CBF8
	private static bool TryUInt64ToDecStr(ulong value, int digits, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B67F94 Offset: 0x8B67F94 VA: 0x8B67F94
	internal static char ParseFormatSpecifier(ReadOnlySpan<char> format, out int digits) { }

	// RVA: 0x8B6836C Offset: 0x8B6836C VA: 0x8B6836C
	internal static void NumberToString(ref ValueStringBuilder sb, ref Number.NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal) { }

	// RVA: 0x8B68990 Offset: 0x8B68990 VA: 0x8B68990
	internal static void NumberToStringFormat(ref ValueStringBuilder sb, ref Number.NumberBuffer number, ReadOnlySpan<char> format, NumberFormatInfo info) { }

	// RVA: 0x8B6E06C Offset: 0x8B6E06C VA: 0x8B6E06C
	private static void FormatCurrency(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x8B6E2FC Offset: 0x8B6E2FC VA: 0x8B6E2FC
	private static void FormatFixed(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, int[] groupDigits, string sDecimal, string sGroup) { }

	// RVA: 0x8B6E8C4 Offset: 0x8B6E8C4 VA: 0x8B6E8C4
	private static void FormatNumber(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x8B6EB28 Offset: 0x8B6EB28 VA: 0x8B6EB28
	private static void FormatScientific(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar) { }

	// RVA: 0x8B6F588 Offset: 0x8B6F588 VA: 0x8B6F588
	private static void FormatExponent(ref ValueStringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign) { }

	// RVA: 0x8B6EDD0 Offset: 0x8B6EDD0 VA: 0x8B6EDD0
	private static void FormatGeneral(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific) { }

	// RVA: 0x8B6F1AC Offset: 0x8B6F1AC VA: 0x8B6F1AC
	private static void FormatPercent(ref ValueStringBuilder sb, ref Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info) { }

	// RVA: 0x8B6DF24 Offset: 0x8B6DF24 VA: 0x8B6DF24
	private static void RoundNumber(ref Number.NumberBuffer number, int pos) { }

	// RVA: 0x8B6F43C Offset: 0x8B6F43C VA: 0x8B6F43C
	private static int FindSection(ReadOnlySpan<char> format, int section) { }

	// RVA: 0x8B6DF20 Offset: 0x8B6DF20 VA: 0x8B6DF20
	private static uint Low32(ulong value) { }

	// RVA: 0x8B6DF18 Offset: 0x8B6DF18 VA: 0x8B6DF18
	private static uint High32(ulong value) { }

	// RVA: 0x8B6DEE4 Offset: 0x8B6DEE4 VA: 0x8B6DEE4
	private static uint Int64DivMod1E9(ref ulong value) { }

	// RVA: 0x8B6F994 Offset: 0x8B6F994 VA: 0x8B6F994
	private static bool NumberToInt32(ref Number.NumberBuffer number, ref int value) { }

	// RVA: 0x8B6FA5C Offset: 0x8B6FA5C VA: 0x8B6FA5C
	private static bool NumberToInt64(ref Number.NumberBuffer number, ref long value) { }

	// RVA: 0x8B6FB24 Offset: 0x8B6FB24 VA: 0x8B6FB24
	private static bool NumberToUInt32(ref Number.NumberBuffer number, ref uint value) { }

	// RVA: 0x8B6FC08 Offset: 0x8B6FC08 VA: 0x8B6FC08
	private static bool NumberToUInt64(ref Number.NumberBuffer number, ref ulong value) { }

	// RVA: 0x8B5EEF8 Offset: 0x8B5EEF8 VA: 0x8B5EEF8
	internal static int ParseInt32(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B63908 Offset: 0x8B63908 VA: 0x8B63908
	internal static long ParseInt64(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B71AF8 Offset: 0x8B71AF8 VA: 0x8B71AF8
	internal static uint ParseUInt32(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B72630 Offset: 0x8B72630 VA: 0x8B72630
	internal static ulong ParseUInt64(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B72FE0 Offset: 0x8B72FE0 VA: 0x8B72FE0
	private static bool ParseNumber(ref char* str, char* strEnd, NumberStyles styles, ref Number.NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	// RVA: 0x8B5F3E4 Offset: 0x8B5F3E4 VA: 0x8B5F3E4
	internal static bool TryParseInt32(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out int result) { }

	// RVA: 0x8B6FCEC Offset: 0x8B6FCEC VA: 0x8B6FCEC
	private static bool TryParseInt32IntegerStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out int result, ref bool failureIsOverflow) { }

	// RVA: 0x8B70D38 Offset: 0x8B70D38 VA: 0x8B70D38
	private static bool TryParseInt64IntegerStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out long result, ref bool failureIsOverflow) { }

	// RVA: 0x8B63ED4 Offset: 0x8B63ED4 VA: 0x8B63ED4
	internal static bool TryParseInt64(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out long result) { }

	// RVA: 0x8B73F88 Offset: 0x8B73F88 VA: 0x8B73F88
	internal static bool TryParseUInt32(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out uint result) { }

	// RVA: 0x8B71D58 Offset: 0x8B71D58 VA: 0x8B71D58
	private static bool TryParseUInt32IntegerStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out uint result, ref bool failureIsOverflow) { }

	// RVA: 0x8B70670 Offset: 0x8B70670 VA: 0x8B70670
	private static bool TryParseUInt32HexNumberStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out uint result, ref bool failureIsOverflow) { }

	// RVA: 0x8B7417C Offset: 0x8B7417C VA: 0x8B7417C
	internal static bool TryParseUInt64(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out ulong result) { }

	// RVA: 0x8B72890 Offset: 0x8B72890 VA: 0x8B72890
	private static bool TryParseUInt64IntegerStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out ulong result, ref bool failureIsOverflow) { }

	// RVA: 0x8B714E0 Offset: 0x8B714E0 VA: 0x8B714E0
	private static bool TryParseUInt64HexNumberStyle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out ulong result, ref bool failureIsOverflow) { }

	// RVA: 0x8B74370 Offset: 0x8B74370 VA: 0x8B74370
	internal static Decimal ParseDecimal(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B744CC Offset: 0x8B744CC VA: 0x8B744CC
	private static bool NumberBufferToDecimal(ref Number.NumberBuffer number, ref Decimal value) { }

	// RVA: 0x8B74808 Offset: 0x8B74808 VA: 0x8B74808
	internal static double ParseDouble(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B74CE4 Offset: 0x8B74CE4 VA: 0x8B74CE4
	internal static float ParseSingle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info) { }

	// RVA: 0x8B75164 Offset: 0x8B75164 VA: 0x8B75164
	internal static bool TryParseDouble(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out double result) { }

	// RVA: 0x8B752E0 Offset: 0x8B752E0 VA: 0x8B752E0
	internal static bool TryParseSingle(ReadOnlySpan<char> value, NumberStyles styles, NumberFormatInfo info, out float result) { }

	// RVA: 0x8B70B48 Offset: 0x8B70B48 VA: 0x8B70B48
	private static void StringToNumber(ReadOnlySpan<char> value, NumberStyles styles, ref Number.NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	// RVA: 0x8B73D34 Offset: 0x8B73D34 VA: 0x8B73D34
	internal static bool TryStringToNumber(ReadOnlySpan<char> value, NumberStyles styles, ref Number.NumberBuffer number, NumberFormatInfo info, bool parseDecimal) { }

	// RVA: 0x8B73ED8 Offset: 0x8B73ED8 VA: 0x8B73ED8
	private static bool TrailingZeros(ReadOnlySpan<char> value, int index) { }

	// RVA: 0x8B73C7C Offset: 0x8B73C7C VA: 0x8B73C7C
	private static char* MatchChars(char* p, char* pEnd, string value) { }

	// RVA: 0x8B73C68 Offset: 0x8B73C68 VA: 0x8B73C68
	private static bool IsWhite(int ch) { }

	// RVA: 0x8B73D24 Offset: 0x8B73D24 VA: 0x8B73D24
	private static bool IsDigit(int ch) { }

	// RVA: 0x8B705D0 Offset: 0x8B705D0 VA: 0x8B705D0
	private static void ThrowOverflowOrFormatException(bool overflow, string overflowResourceKey) { }

	// RVA: 0x8B74C58 Offset: 0x8B74C58 VA: 0x8B74C58
	private static bool NumberBufferToDouble(ref Number.NumberBuffer number, ref double value) { }

	// RVA: 0x8B754BC Offset: 0x8B754BC VA: 0x8B754BC
	private static uint DigitsToInt(char* p, int count) { }

	// RVA: 0x8B754F0 Offset: 0x8B754F0 VA: 0x8B754F0
	private static ulong Mul32x32To64(uint a, uint b) { }

	// RVA: 0x8B754F8 Offset: 0x8B754F8 VA: 0x8B754F8
	private static ulong Mul64Lossy(ulong a, ulong b, ref int pexp) { }

	// RVA: 0x8B7559C Offset: 0x8B7559C VA: 0x8B7559C
	private static int abs(int value) { }

	// RVA: 0x8B6A8F0 Offset: 0x8B6A8F0 VA: 0x8B6A8F0
	private static double NumberToDouble(ref Number.NumberBuffer number) { }

	// RVA: 0x8B6A4EC Offset: 0x8B6A4EC VA: 0x8B6A4EC
	private static void DoubleToNumber(double value, int precision, ref Number.NumberBuffer number) { }

	// RVA: 0x8B755A8 Offset: 0x8B755A8 VA: 0x8B755A8
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
internal struct NumberBuffer // TypeDefIndex: 40043
{

	// Fields
	public int precision; // 0x0
	public int scale; // 0x4
	private int _sign; // 0x8
	private Number.NumberBuffer.DigitsAndNullTerminator _digits; // 0xC
	private char* _allDigits; // 0x72

	// Properties
	public bool sign { get; set; }
	public char* digits { get; }

	// Methods

	// RVA: 0x8B7671C Offset: 0x8B7671C VA: 0x8B7671C
	public bool get_sign() { }

	// RVA: 0x8B7672C Offset: 0x8B7672C VA: 0x8B7672C
	public void set_sign(bool value) { }

	// RVA: 0x8B76734 Offset: 0x8B76734 VA: 0x8B76734
	public char* get_digits() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct DigitsAndNullTerminator // TypeDefIndex: 40042
{
}
