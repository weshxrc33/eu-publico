// Dll : mscorlib.dll
// Namespace: System
internal static class DateTimeFormat // TypeDefIndex: 39983
{

	// Fields
	internal static readonly TimeSpan NullOffset; // 0x0
	internal static char[] allStandardFormats; // 0x8
	internal static readonly DateTimeFormatInfo InvariantFormatInfo; // 0x10
	internal static readonly string[] InvariantAbbreviatedMonthNames; // 0x18
	internal static readonly string[] InvariantAbbreviatedDayNames; // 0x20
	internal static string[] fixedNumberFormats; // 0x28

	// Methods

	// RVA: 0x8B45838 Offset: 0x8B45838 VA: 0x8B45838
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len) { }

	// RVA: 0x8B4597C Offset: 0x8B4597C VA: 0x8B4597C
	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit) { }

	// RVA: 0x8B45A88 Offset: 0x8B45A88 VA: 0x8B45A88
	private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits) { }

	// RVA: 0x8B45B24 Offset: 0x8B45B24 VA: 0x8B45B24
	internal static int ParseRepeatPattern(ReadOnlySpan<char> format, int pos, char patternChar) { }

	// RVA: 0x8B45BCC Offset: 0x8B45BCC VA: 0x8B45BCC
	private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B45C14 Offset: 0x8B45C14 VA: 0x8B45C14
	private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B45C5C Offset: 0x8B45C5C VA: 0x8B45C5C
	private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B45D48 Offset: 0x8B45D48 VA: 0x8B45D48
	internal static int ParseQuoteString(ReadOnlySpan<char> format, int pos, StringBuilder result) { }

	// RVA: 0x8B45F24 Offset: 0x8B45F24 VA: 0x8B45F24
	internal static int ParseNextChar(ReadOnlySpan<char> format, int pos) { }

	// RVA: 0x8B45FA4 Offset: 0x8B45FA4 VA: 0x8B45FA4
	private static bool IsUseGenitiveForm(ReadOnlySpan<char> format, int index, int tokenLen, char patternToMatch) { }

	// RVA: 0x8B4611C Offset: 0x8B4611C VA: 0x8B4611C
	private static StringBuilder FormatCustomized(DateTime dateTime, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, TimeSpan offset, StringBuilder result) { }

	// RVA: 0x8B47BC4 Offset: 0x8B47BC4 VA: 0x8B47BC4
	private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, ReadOnlySpan<char> format, int tokenLen, bool timeOnly, StringBuilder result) { }

	// RVA: 0x8B48104 Offset: 0x8B48104 VA: 0x8B48104
	private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result) { }

	// RVA: 0x8B48494 Offset: 0x8B48494 VA: 0x8B48494
	private static void Append2DigitNumber(StringBuilder result, int val) { }

	// RVA: 0x8B48504 Offset: 0x8B48504 VA: 0x8B48504
	internal static string GetRealFormat(ReadOnlySpan<char> format, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B48830 Offset: 0x8B48830 VA: 0x8B48830
	private static string ExpandPredefinedFormat(ReadOnlySpan<char> format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset) { }

	// RVA: 0x8B3D600 Offset: 0x8B3D600 VA: 0x8B3D600
	internal static string Format(DateTime dateTime, string format, IFormatProvider provider) { }

	// RVA: 0x8B422BC Offset: 0x8B422BC VA: 0x8B422BC
	internal static string Format(DateTime dateTime, string format, IFormatProvider provider, TimeSpan offset) { }

	// RVA: 0x8B3DF7C Offset: 0x8B3DF7C VA: 0x8B3DF7C
	internal static bool TryFormat(DateTime dateTime, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B427BC Offset: 0x8B427BC VA: 0x8B427BC
	internal static bool TryFormat(DateTime dateTime, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider, TimeSpan offset) { }

	// RVA: 0x8B49B38 Offset: 0x8B49B38 VA: 0x8B49B38
	private static StringBuilder FormatStringBuilder(DateTime dateTime, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, TimeSpan offset) { }

	// RVA: 0x8B48DC4 Offset: 0x8B48DC4 VA: 0x8B48DC4
	private static bool TryFormatO(DateTime dateTime, TimeSpan offset, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B495EC Offset: 0x8B495EC VA: 0x8B495EC
	private static bool TryFormatR(DateTime dateTime, TimeSpan offset, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8B49F38 Offset: 0x8B49F38 VA: 0x8B49F38
	private static void WriteTwoDecimalDigits(uint value, Span<char> destination, int offset) { }

	// RVA: 0x8B49F88 Offset: 0x8B49F88 VA: 0x8B49F88
	private static void WriteFourDecimalDigits(uint value, Span<char> buffer, int startingIndex = 0) { }

	// RVA: 0x8B4A02C Offset: 0x8B4A02C VA: 0x8B4A02C
	private static void WriteDigits(ulong value, Span<char> buffer) { }

	// RVA: 0x8B48DC0 Offset: 0x8B48DC0 VA: 0x8B48DC0
	internal static void InvalidFormatForLocal(ReadOnlySpan<char> format, DateTime dateTime) { }

	// RVA: 0x8B4A0D4 Offset: 0x8B4A0D4 VA: 0x8B4A0D4
	private static void .cctor() { }
}
