// Dll : mscorlib.dll
// Namespace: System
internal static class DateTimeParse // TypeDefIndex: 39989
{

	// Fields
	internal static DateTimeParse.MatchNumberDelegate m_hebrewNumberParser; // 0x0
	private static DateTimeParse.DS[][] dateParsingStates; // 0x8

	// Methods

	// RVA: 0x8B3CD30 Offset: 0x8B3CD30 VA: 0x8B3CD30
	internal static DateTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style) { }

	// RVA: 0x8B3E714 Offset: 0x8B3E714 VA: 0x8B3E714
	internal static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result) { }

	// RVA: 0x8B4A41C Offset: 0x8B4A41C VA: 0x8B4A41C
	internal static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result) { }

	// RVA: 0x8B4AFFC Offset: 0x8B4AFFC VA: 0x8B4AFFC
	private static bool MatchWord(ref __DTString str, string target) { }

	// RVA: 0x8B4B258 Offset: 0x8B4B258 VA: 0x8B4B258
	private static bool GetTimeZoneName(ref __DTString str) { }

	// RVA: 0x8B4B354 Offset: 0x8B4B354 VA: 0x8B4B354
	internal static bool IsDigit(char ch) { }

	// RVA: 0x8B4B364 Offset: 0x8B4B364 VA: 0x8B4B364
	private static bool ParseFraction(ref __DTString str, out double result) { }

	// RVA: 0x8B4B460 Offset: 0x8B4B460 VA: 0x8B4B460
	private static bool ParseTimeZone(ref __DTString str, ref TimeSpan result) { }

	// RVA: 0x8B4B768 Offset: 0x8B4B768 VA: 0x8B4B768
	private static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result) { }

	// RVA: 0x8B4B958 Offset: 0x8B4B958 VA: 0x8B4B958
	private static bool Lex(DateTimeParse.DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	// RVA: 0x8B4CCEC Offset: 0x8B4CCEC VA: 0x8B4CCEC
	private static Calendar GetJapaneseCalendarDefaultInstance() { }

	// RVA: 0x8B4CE20 Offset: 0x8B4CE20 VA: 0x8B4CE20
	internal static Calendar GetTaiwanCalendarDefaultInstance() { }

	// RVA: 0x8B4CF54 Offset: 0x8B4CF54 VA: 0x8B4CF54
	private static bool VerifyValidPunctuation(ref __DTString str) { }

	// RVA: 0x8B4D160 Offset: 0x8B4D160 VA: 0x8B4D160
	private static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x8B4D404 Offset: 0x8B4D404 VA: 0x8B4D404
	private static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x8B4D5A8 Offset: 0x8B4D5A8 VA: 0x8B4D5A8
	private static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order) { }

	// RVA: 0x8B4D7AC Offset: 0x8B4D7AC VA: 0x8B4D7AC
	private static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear) { }

	// RVA: 0x8B4D8C0 Offset: 0x8B4D8C0 VA: 0x8B4D8C0
	private static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day) { }

	// RVA: 0x8B4D958 Offset: 0x8B4D958 VA: 0x8B4D958
	private static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year) { }

	// RVA: 0x8B4DA3C Offset: 0x8B4DA3C VA: 0x8B4DA3C
	private static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year) { }

	// RVA: 0x8B4DB20 Offset: 0x8B4DB20 VA: 0x8B4DB20
	private static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month) { }

	// RVA: 0x8B4DC04 Offset: 0x8B4DC04 VA: 0x8B4DC04
	private static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles) { }

	// RVA: 0x8B4DF70 Offset: 0x8B4DF70 VA: 0x8B4DF70
	private static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4E218 Offset: 0x8B4E218 VA: 0x8B4E218
	private static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4E52C Offset: 0x8B4E52C VA: 0x8B4E52C
	private static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4E870 Offset: 0x8B4E870 VA: 0x8B4E870
	private static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4E9FC Offset: 0x8B4E9FC VA: 0x8B4E9FC
	private static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4ED40 Offset: 0x8B4ED40 VA: 0x8B4ED40
	private static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4F0C4 Offset: 0x8B4F0C4 VA: 0x8B4F0C4
	private static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4F2A0 Offset: 0x8B4F2A0 VA: 0x8B4F2A0
	private static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4F4B4 Offset: 0x8B4F4B4 VA: 0x8B4F4B4
	private static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F5C8 Offset: 0x8B4F5C8 VA: 0x8B4F5C8
	private static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F6DC Offset: 0x8B4F6DC VA: 0x8B4F6DC
	private static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F7DC Offset: 0x8B4F7DC VA: 0x8B4F7DC
	private static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F8A8 Offset: 0x8B4F8A8 VA: 0x8B4F8A8
	private static bool AdjustHour(ref int hour, DateTimeParse.TM timeMark) { }

	// RVA: 0x8B4F8F4 Offset: 0x8B4F8F4 VA: 0x8B4F8F4
	private static bool GetTimeOfN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F960 Offset: 0x8B4F960 VA: 0x8B4F960
	private static bool GetTimeOfNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4F9EC Offset: 0x8B4F9EC VA: 0x8B4F9EC
	private static bool GetTimeOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4FA8C Offset: 0x8B4FA8C VA: 0x8B4FA8C
	private static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4FAF0 Offset: 0x8B4FAF0 VA: 0x8B4FAF0
	private static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw) { }

	// RVA: 0x8B4FBCC Offset: 0x8B4FBCC VA: 0x8B4FBCC
	private static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4FEC0 Offset: 0x8B4FEC0 VA: 0x8B4FEC0
	private static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok) { }

	// RVA: 0x8B4FFCC Offset: 0x8B4FFCC VA: 0x8B4FFCC
	internal static bool ProcessHebrewTerminalState(DateTimeParse.DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B4C7C8 Offset: 0x8B4C7C8 VA: 0x8B4C7C8
	internal static bool ProcessTerminalState(DateTimeParse.DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B3C984 Offset: 0x8B3C984 VA: 0x8B3C984
	internal static DateTime Parse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles) { }

	// RVA: 0x8B3E2E4 Offset: 0x8B3E2E4 VA: 0x8B3E2E4
	internal static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result) { }

	// RVA: 0x8B505A8 Offset: 0x8B505A8 VA: 0x8B505A8
	internal static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result) { }

	// RVA: 0x8B51988 Offset: 0x8B51988 VA: 0x8B51988
	private static bool DetermineTimeZoneAdjustments(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly) { }

	// RVA: 0x8B51D68 Offset: 0x8B51D68 VA: 0x8B51D68
	private static bool DateTimeOffsetTimeZonePostProcessing(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles) { }

	// RVA: 0x8B52030 Offset: 0x8B52030 VA: 0x8B52030
	private static bool AdjustTimeZoneToUniversal(ref DateTimeResult result) { }

	// RVA: 0x8B521B4 Offset: 0x8B521B4 VA: 0x8B521B4
	private static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly) { }

	// RVA: 0x8B50EAC Offset: 0x8B50EAC VA: 0x8B50EAC
	private static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result) { }

	// RVA: 0x8B52590 Offset: 0x8B52590 VA: 0x8B52590
	internal static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number) { }

	// RVA: 0x8B524E0 Offset: 0x8B524E0 VA: 0x8B524E0
	internal static bool ParseDigits(ref __DTString str, int digitLen, out int result) { }

	// RVA: 0x8B526DC Offset: 0x8B526DC VA: 0x8B526DC
	internal static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result) { }

	// RVA: 0x8B528D0 Offset: 0x8B528D0 VA: 0x8B528D0
	private static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result) { }

	// RVA: 0x8B52BD4 Offset: 0x8B52BD4 VA: 0x8B52BD4
	private static bool ParseSign(ref __DTString str, ref bool result) { }

	// RVA: 0x8B52CEC Offset: 0x8B52CEC VA: 0x8B52CEC
	private static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result) { }

	// RVA: 0x8B53254 Offset: 0x8B53254 VA: 0x8B53254
	private static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x8B53624 Offset: 0x8B53624 VA: 0x8B53624
	private static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x8B538CC Offset: 0x8B538CC VA: 0x8B538CC
	private static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x8B53DE8 Offset: 0x8B53DE8 VA: 0x8B53DE8
	private static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x8B54304 Offset: 0x8B54304 VA: 0x8B54304
	private static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result) { }

	// RVA: 0x8B544E4 Offset: 0x8B544E4 VA: 0x8B544E4
	private static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result) { }

	// RVA: 0x8B546F4 Offset: 0x8B546F4 VA: 0x8B546F4
	private static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result) { }

	// RVA: 0x8B54880 Offset: 0x8B54880 VA: 0x8B54880
	private static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result) { }

	// RVA: 0x8B4DCD0 Offset: 0x8B4DCD0 VA: 0x8B4DCD0
	private static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles) { }

	// RVA: 0x8B51668 Offset: 0x8B51668 VA: 0x8B51668
	private static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles) { }

	// RVA: 0x8B5495C Offset: 0x8B5495C VA: 0x8B5495C
	private static string ExpandPredefinedFormat(ReadOnlySpan<char> format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result) { }

	// RVA: 0x8B54D50 Offset: 0x8B54D50 VA: 0x8B54D50
	private static bool ParseJapaneseEraStart(ref __DTString str, DateTimeFormatInfo dtfi) { }

	// RVA: 0x8B54E94 Offset: 0x8B54E94 VA: 0x8B54E94
	private static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	// RVA: 0x8B563B8 Offset: 0x8B563B8 VA: 0x8B563B8
	internal static bool TryParseQuoteString(ReadOnlySpan<char> format, int pos, StringBuilder result, out int returnValue) { }

	// RVA: 0x8B4A714 Offset: 0x8B4A714 VA: 0x8B4A714
	private static bool DoStrictParse(ReadOnlySpan<char> s, ReadOnlySpan<char> formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result) { }

	// RVA: 0x8B4A524 Offset: 0x8B4A524 VA: 0x8B4A524
	private static Exception GetDateTimeParseException(ref DateTimeResult result) { }

	// RVA: 0x8B564F0 Offset: 0x8B564F0 VA: 0x8B564F0
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class MatchNumberDelegate : MulticastDelegate // TypeDefIndex: 39984
{

	// Methods

	// RVA: 0x8B56C80 Offset: 0x8B56C80 VA: 0x8B56C80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8B56D3C Offset: 0x8B56D3C VA: 0x8B56D3C Slot: 13
	public virtual bool Invoke(ref __DTString str, int digitLen, out int result);
}

// Dll : mscorlib.dll
// Namespace: 
internal enum DTT // TypeDefIndex: 39985
{

	// Fields
	public int value__; // 0x0
	public const DateTimeParse.DTT End = 0;
	public const DateTimeParse.DTT NumEnd = 1;
	public const DateTimeParse.DTT NumAmpm = 2;
	public const DateTimeParse.DTT NumSpace = 3;
	public const DateTimeParse.DTT NumDatesep = 4;
	public const DateTimeParse.DTT NumTimesep = 5;
	public const DateTimeParse.DTT MonthEnd = 6;
	public const DateTimeParse.DTT MonthSpace = 7;
	public const DateTimeParse.DTT MonthDatesep = 8;
	public const DateTimeParse.DTT NumDatesuff = 9;
	public const DateTimeParse.DTT NumTimesuff = 10;
	public const DateTimeParse.DTT DayOfWeek = 11;
	public const DateTimeParse.DTT YearSpace = 12;
	public const DateTimeParse.DTT YearDateSep = 13;
	public const DateTimeParse.DTT YearEnd = 14;
	public const DateTimeParse.DTT TimeZone = 15;
	public const DateTimeParse.DTT Era = 16;
	public const DateTimeParse.DTT NumUTCTimeMark = 17;
	public const DateTimeParse.DTT Unk = 18;
	public const DateTimeParse.DTT NumLocalTimeMark = 19;
	public const DateTimeParse.DTT Max = 20;
}

// Dll : mscorlib.dll
// Namespace: 
internal enum TM // TypeDefIndex: 39986
{

	// Fields
	public int value__; // 0x0
	public const DateTimeParse.TM NotSet = -1;
	public const DateTimeParse.TM AM = 0;
	public const DateTimeParse.TM PM = 1;
}

// Dll : mscorlib.dll
// Namespace: 
internal enum DS // TypeDefIndex: 39987
{

	// Fields
	public int value__; // 0x0
	public const DateTimeParse.DS BEGIN = 0;
	public const DateTimeParse.DS N = 1;
	public const DateTimeParse.DS NN = 2;
	public const DateTimeParse.DS D_Nd = 3;
	public const DateTimeParse.DS D_NN = 4;
	public const DateTimeParse.DS D_NNd = 5;
	public const DateTimeParse.DS D_M = 6;
	public const DateTimeParse.DS D_MN = 7;
	public const DateTimeParse.DS D_NM = 8;
	public const DateTimeParse.DS D_MNd = 9;
	public const DateTimeParse.DS D_NDS = 10;
	public const DateTimeParse.DS D_Y = 11;
	public const DateTimeParse.DS D_YN = 12;
	public const DateTimeParse.DS D_YNd = 13;
	public const DateTimeParse.DS D_YM = 14;
	public const DateTimeParse.DS D_YMd = 15;
	public const DateTimeParse.DS D_S = 16;
	public const DateTimeParse.DS T_S = 17;
	public const DateTimeParse.DS T_Nt = 18;
	public const DateTimeParse.DS T_NNt = 19;
	public const DateTimeParse.DS ERROR = 20;
	public const DateTimeParse.DS DX_NN = 21;
	public const DateTimeParse.DS DX_NNN = 22;
	public const DateTimeParse.DS DX_MN = 23;
	public const DateTimeParse.DS DX_NM = 24;
	public const DateTimeParse.DS DX_MNN = 25;
	public const DateTimeParse.DS DX_DS = 26;
	public const DateTimeParse.DS DX_DSN = 27;
	public const DateTimeParse.DS DX_NDS = 28;
	public const DateTimeParse.DS DX_NNDS = 29;
	public const DateTimeParse.DS DX_YNN = 30;
	public const DateTimeParse.DS DX_YMN = 31;
	public const DateTimeParse.DS DX_YN = 32;
	public const DateTimeParse.DS DX_YM = 33;
	public const DateTimeParse.DS TX_N = 34;
	public const DateTimeParse.DS TX_NN = 35;
	public const DateTimeParse.DS TX_NNN = 36;
	public const DateTimeParse.DS TX_TS = 37;
	public const DateTimeParse.DS DX_NNY = 38;
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39988
{

	// Fields
	public static readonly DateTimeParse.<>c <>9; // 0x0
	public static Func<DateTimeParse.MatchNumberDelegate> <>9__98_0; // 0x8

	// Methods

	// RVA: 0x8B56D50 Offset: 0x8B56D50 VA: 0x8B56D50
	private static void .cctor() { }

	// RVA: 0x8B56DB4 Offset: 0x8B56DB4 VA: 0x8B56DB4
	public void .ctor() { }

	// RVA: 0x8B56DBC Offset: 0x8B56DBC VA: 0x8B56DBC
	internal DateTimeParse.MatchNumberDelegate <DoStrictParse>b__98_0() { }
}
