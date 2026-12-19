// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
public sealed class DateTimeFormatInfo : IFormatProvider, ICloneable // TypeDefIndex: 41218
{

	// Fields
	private static DateTimeFormatInfo s_invariantInfo; // 0x0
	private CultureData _cultureData; // 0x10
	private string _name; // 0x18
	private string _langName; // 0x20
	private CompareInfo _compareInfo; // 0x28
	private CultureInfo _cultureInfo; // 0x30
	private string amDesignator; // 0x38
	private string pmDesignator; // 0x40
	private string dateSeparator; // 0x48
	private string generalShortTimePattern; // 0x50
	private string generalLongTimePattern; // 0x58
	private string timeSeparator; // 0x60
	private string monthDayPattern; // 0x68
	private string dateTimeOffsetPattern; // 0x70
	private const string rfc1123Pattern = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";
	private const string sortableDateTimePattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";
	private const string universalSortableDateTimePattern = "yyyy'-'MM'-'dd HH':'mm':'ss'Z'";
	private Calendar calendar; // 0x78
	private int firstDayOfWeek; // 0x80
	private int calendarWeekRule; // 0x84
	private string fullDateTimePattern; // 0x88
	private string[] abbreviatedDayNames; // 0x90
	private string[] m_superShortDayNames; // 0x98
	private string[] dayNames; // 0xA0
	private string[] abbreviatedMonthNames; // 0xA8
	private string[] monthNames; // 0xB0
	private string[] genitiveMonthNames; // 0xB8
	private string[] m_genitiveAbbreviatedMonthNames; // 0xC0
	private string[] leapYearMonthNames; // 0xC8
	private string longDatePattern; // 0xD0
	private string shortDatePattern; // 0xD8
	private string yearMonthPattern; // 0xE0
	private string longTimePattern; // 0xE8
	private string shortTimePattern; // 0xF0
	private string[] allYearMonthPatterns; // 0xF8
	private string[] allShortDatePatterns; // 0x100
	private string[] allLongDatePatterns; // 0x108
	private string[] allShortTimePatterns; // 0x110
	private string[] allLongTimePatterns; // 0x118
	private string[] m_eraNames; // 0x120
	private string[] m_abbrevEraNames; // 0x128
	private string[] m_abbrevEnglishEraNames; // 0x130
	private CalendarId[] optionalCalendars; // 0x138
	private const int DEFAULT_ALL_DATETIMES_SIZE = 132;
	internal bool _isReadOnly; // 0x140
	private DateTimeFormatFlags formatFlags; // 0x144
	private static readonly char[] s_monthSpaces; // 0x8
	internal const string RoundtripFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.fffffffK";
	internal const string RoundtripDateTimeUnfixed = "yyyy'-'MM'-'ddTHH':'mm':'ss zzz";
	private string _fullTimeSpanPositivePattern; // 0x148
	private string _fullTimeSpanNegativePattern; // 0x150
	internal const DateTimeStyles InvalidDateTimeStyles = -256;
	private DateTimeFormatInfo.TokenHashValue[] _dtfiTokenHash; // 0x158
	private const int TOKEN_HASH_SIZE = 199;
	private const int SECOND_PRIME = 197;
	private const string dateSeparatorOrTimeZoneOffset = "-";
	private const string invariantDateSeparator = "/";
	private const string invariantTimeSeparator = ":";
	internal const string IgnorablePeriod = ".";
	internal const string IgnorableComma = ",";
	internal const string CJKYearSuff = "年";
	internal const string CJKMonthSuff = "月";
	internal const string CJKDaySuff = "日";
	internal const string KoreanYearSuff = "년";
	internal const string KoreanMonthSuff = "월";
	internal const string KoreanDaySuff = "일";
	internal const string KoreanHourSuff = "시";
	internal const string KoreanMinuteSuff = "분";
	internal const string KoreanSecondSuff = "초";
	internal const string CJKHourSuff = "時";
	internal const string ChineseHourSuff = "时";
	internal const string CJKMinuteSuff = "分";
	internal const string CJKSecondSuff = "秒";
	internal const string JapaneseEraStart = "元";
	internal const string LocalTimeMark = "T";
	internal const string GMTName = "GMT";
	internal const string ZuluName = "Z";
	internal const string KoreanLangName = "ko";
	internal const string JapaneseLangName = "ja";
	internal const string EnglishLangName = "en";
	private static DateTimeFormatInfo s_jajpDTFI; // 0x10
	private static DateTimeFormatInfo s_zhtwDTFI; // 0x18

	// Properties
	private string CultureName { get; }
	private CultureInfo Culture { get; }
	private string LanguageName { get; }
	public static DateTimeFormatInfo InvariantInfo { get; }
	public static DateTimeFormatInfo CurrentInfo { get; }
	public string AMDesignator { get; }
	public Calendar Calendar { get; set; }
	private CalendarId[] OptionalCalendars { get; }
	internal string[] EraNames { get; }
	internal string[] AbbreviatedEraNames { get; }
	internal string[] AbbreviatedEnglishEraNames { get; }
	public string DateSeparator { get; }
	public string FullDateTimePattern { get; }
	public string LongDatePattern { get; }
	public string LongTimePattern { get; }
	public string MonthDayPattern { get; }
	public string PMDesignator { get; }
	public string RFC1123Pattern { get; }
	public string ShortDatePattern { get; }
	public string ShortTimePattern { get; }
	public string SortableDateTimePattern { get; }
	internal string GeneralShortTimePattern { get; }
	internal string GeneralLongTimePattern { get; }
	internal string DateTimeOffsetPattern { get; }
	public string TimeSeparator { get; }
	public string UniversalSortableDateTimePattern { get; }
	public string YearMonthPattern { get; }
	public string[] AbbreviatedDayNames { get; }
	public string[] DayNames { get; }
	public string[] AbbreviatedMonthNames { get; }
	public string[] MonthNames { get; }
	internal bool HasSpacesInMonthNames { get; }
	internal bool HasSpacesInDayNames { get; }
	private string[] AllYearMonthPatterns { get; }
	private string[] AllShortDatePatterns { get; }
	private string[] AllShortTimePatterns { get; }
	private string[] AllLongDatePatterns { get; }
	private string[] AllLongTimePatterns { get; }
	private string[] UnclonedYearMonthPatterns { get; }
	private string[] UnclonedShortDatePatterns { get; }
	private string[] UnclonedLongDatePatterns { get; }
	private string[] UnclonedShortTimePatterns { get; }
	private string[] UnclonedLongTimePatterns { get; }
	public bool IsReadOnly { get; }
	public string[] MonthGenitiveNames { get; }
	internal string FullTimeSpanPositivePattern { get; }
	internal string FullTimeSpanNegativePattern { get; }
	internal CompareInfo CompareInfo { get; }
	internal DateTimeFormatFlags FormatFlags { get; }
	internal bool HasForceTwoDigitYears { get; }
	internal bool HasYearMonthAdjustment { get; }

	// Methods

	// RVA: 0x8AEFE88 Offset: 0x8AEFE88 VA: 0x8AEFE88
	private string get_CultureName() { }

	// RVA: 0x8AEFEDC Offset: 0x8AEFEDC VA: 0x8AEFEDC
	private CultureInfo get_Culture() { }

	// RVA: 0x8AEFFB8 Offset: 0x8AEFFB8 VA: 0x8AEFFB8
	private string get_LanguageName() { }

	// RVA: 0x8AF000C Offset: 0x8AF000C VA: 0x8AF000C
	private string[] internalGetAbbreviatedDayOfWeekNames() { }

	// RVA: 0x8AF0020 Offset: 0x8AF0020 VA: 0x8AF0020
	private string[] internalGetAbbreviatedDayOfWeekNamesCore() { }

	// RVA: 0x8AF0094 Offset: 0x8AF0094 VA: 0x8AF0094
	private string[] internalGetDayOfWeekNames() { }

	// RVA: 0x8AF00A8 Offset: 0x8AF00A8 VA: 0x8AF00A8
	private string[] internalGetDayOfWeekNamesCore() { }

	// RVA: 0x8AF011C Offset: 0x8AF011C VA: 0x8AF011C
	private string[] internalGetAbbreviatedMonthNames() { }

	// RVA: 0x8AF0130 Offset: 0x8AF0130 VA: 0x8AF0130
	private string[] internalGetAbbreviatedMonthNamesCore() { }

	// RVA: 0x8AF01A4 Offset: 0x8AF01A4 VA: 0x8AF01A4
	private string[] internalGetMonthNames() { }

	// RVA: 0x8AF01B8 Offset: 0x8AF01B8 VA: 0x8AF01B8
	private string[] internalGetMonthNamesCore() { }

	// RVA: 0x8AF022C Offset: 0x8AF022C VA: 0x8AF022C
	public void .ctor() { }

	// RVA: 0x8AF0500 Offset: 0x8AF0500 VA: 0x8AF0500
	internal void .ctor(CultureData cultureData, Calendar cal) { }

	// RVA: 0x8AF0334 Offset: 0x8AF0334 VA: 0x8AF0334
	private void InitializeOverridableProperties(CultureData cultureData, int calendarId) { }

	// RVA: 0x8AF0A80 Offset: 0x8AF0A80 VA: 0x8AF0A80
	public static DateTimeFormatInfo get_InvariantInfo() { }

	// RVA: 0x8AF0B88 Offset: 0x8AF0B88 VA: 0x8AF0B88
	public static DateTimeFormatInfo get_CurrentInfo() { }

	// RVA: 0x8AF0CB4 Offset: 0x8AF0CB4 VA: 0x8AF0CB4
	public static DateTimeFormatInfo GetInstance(IFormatProvider provider) { }

	// RVA: 0x8AF0EB4 Offset: 0x8AF0EB4 VA: 0x8AF0EB4 Slot: 4
	public object GetFormat(Type formatType) { }

	// RVA: 0x8AF0F58 Offset: 0x8AF0F58 VA: 0x8AF0F58 Slot: 5
	public object Clone() { }

	// RVA: 0x8AF1084 Offset: 0x8AF1084 VA: 0x8AF1084
	public string get_AMDesignator() { }

	// RVA: 0x8AF10D8 Offset: 0x8AF10D8 VA: 0x8AF10D8
	public Calendar get_Calendar() { }

	// RVA: 0x8AF055C Offset: 0x8AF055C VA: 0x8AF055C
	public void set_Calendar(Calendar value) { }

	// RVA: 0x8AF11CC Offset: 0x8AF11CC VA: 0x8AF11CC
	private CalendarId[] get_OptionalCalendars() { }

	// RVA: 0x8AF125C Offset: 0x8AF125C VA: 0x8AF125C
	internal string[] get_EraNames() { }

	// RVA: 0x8AF12F0 Offset: 0x8AF12F0 VA: 0x8AF12F0
	public string GetEraName(int era) { }

	// RVA: 0x8AF1424 Offset: 0x8AF1424 VA: 0x8AF1424
	internal string[] get_AbbreviatedEraNames() { }

	// RVA: 0x8AF14B8 Offset: 0x8AF14B8 VA: 0x8AF14B8
	public string GetAbbreviatedEraName(int era) { }

	// RVA: 0x8AF1604 Offset: 0x8AF1604 VA: 0x8AF1604
	internal string[] get_AbbreviatedEnglishEraNames() { }

	// RVA: 0x8AF1698 Offset: 0x8AF1698 VA: 0x8AF1698
	public string get_DateSeparator() { }

	// RVA: 0x8AF172C Offset: 0x8AF172C VA: 0x8AF172C
	public string get_FullDateTimePattern() { }

	// RVA: 0x8AF17DC Offset: 0x8AF17DC VA: 0x8AF17DC
	public string get_LongDatePattern() { }

	// RVA: 0x8AF18A0 Offset: 0x8AF18A0 VA: 0x8AF18A0
	public string get_LongTimePattern() { }

	// RVA: 0x8AF1A20 Offset: 0x8AF1A20 VA: 0x8AF1A20
	public string get_MonthDayPattern() { }

	// RVA: 0x8AF1AB4 Offset: 0x8AF1AB4 VA: 0x8AF1AB4
	public string get_PMDesignator() { }

	// RVA: 0x8AF1B08 Offset: 0x8AF1B08 VA: 0x8AF1B08
	public string get_RFC1123Pattern() { }

	// RVA: 0x8AF1B4C Offset: 0x8AF1B4C VA: 0x8AF1B4C
	public string get_ShortDatePattern() { }

	// RVA: 0x8AF1CA4 Offset: 0x8AF1CA4 VA: 0x8AF1CA4
	public string get_ShortTimePattern() { }

	// RVA: 0x8AF1D90 Offset: 0x8AF1D90 VA: 0x8AF1D90
	public string get_SortableDateTimePattern() { }

	// RVA: 0x8AF1DD4 Offset: 0x8AF1DD4 VA: 0x8AF1DD4
	internal string get_GeneralShortTimePattern() { }

	// RVA: 0x8AF1E84 Offset: 0x8AF1E84 VA: 0x8AF1E84
	internal string get_GeneralLongTimePattern() { }

	// RVA: 0x8AF1F34 Offset: 0x8AF1F34 VA: 0x8AF1F34
	internal string get_DateTimeOffsetPattern() { }

	// RVA: 0x8AF2100 Offset: 0x8AF2100 VA: 0x8AF2100
	public string get_TimeSeparator() { }

	// RVA: 0x8AF2154 Offset: 0x8AF2154 VA: 0x8AF2154
	public string get_UniversalSortableDateTimePattern() { }

	// RVA: 0x8AF2198 Offset: 0x8AF2198 VA: 0x8AF2198
	public string get_YearMonthPattern() { }

	// RVA: 0x8AF22F0 Offset: 0x8AF22F0 VA: 0x8AF22F0
	public string[] get_AbbreviatedDayNames() { }

	// RVA: 0x8AF2384 Offset: 0x8AF2384 VA: 0x8AF2384
	public string[] get_DayNames() { }

	// RVA: 0x8AF2418 Offset: 0x8AF2418 VA: 0x8AF2418
	public string[] get_AbbreviatedMonthNames() { }

	// RVA: 0x8AF24AC Offset: 0x8AF24AC VA: 0x8AF24AC
	public string[] get_MonthNames() { }

	// RVA: 0x8AF2540 Offset: 0x8AF2540 VA: 0x8AF2540
	internal bool get_HasSpacesInMonthNames() { }

	// RVA: 0x8AF258C Offset: 0x8AF258C VA: 0x8AF258C
	internal bool get_HasSpacesInDayNames() { }

	// RVA: 0x8AF25C0 Offset: 0x8AF25C0 VA: 0x8AF25C0
	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated) { }

	// RVA: 0x8AF2770 Offset: 0x8AF2770 VA: 0x8AF2770
	private string[] internalGetGenitiveMonthNames(bool abbreviated) { }

	// RVA: 0x8AF2848 Offset: 0x8AF2848 VA: 0x8AF2848
	internal string[] internalGetLeapYearMonthNames() { }

	// RVA: 0x8AF28DC Offset: 0x8AF28DC VA: 0x8AF28DC
	public string GetAbbreviatedDayName(DayOfWeek dayofweek) { }

	// RVA: 0x8AF29E8 Offset: 0x8AF29E8 VA: 0x8AF29E8
	private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString) { }

	// RVA: 0x8AF2B50 Offset: 0x8AF2B50 VA: 0x8AF2B50
	public string[] GetAllDateTimePatterns(char format) { }

	// RVA: 0x8AF33F4 Offset: 0x8AF33F4 VA: 0x8AF33F4
	public string GetDayName(DayOfWeek dayofweek) { }

	// RVA: 0x8AF3500 Offset: 0x8AF3500 VA: 0x8AF3500
	public string GetAbbreviatedMonthName(int month) { }

	// RVA: 0x8AF360C Offset: 0x8AF360C VA: 0x8AF360C
	public string GetMonthName(int month) { }

	// RVA: 0x8AF3718 Offset: 0x8AF3718 VA: 0x8AF3718
	private static string[] GetMergedPatterns(string[] patterns, string defaultPattern) { }

	// RVA: 0x8AF3310 Offset: 0x8AF3310 VA: 0x8AF3310
	private string[] get_AllYearMonthPatterns() { }

	// RVA: 0x8AF2FE0 Offset: 0x8AF2FE0 VA: 0x8AF2FE0
	private string[] get_AllShortDatePatterns() { }

	// RVA: 0x8AF31A0 Offset: 0x8AF31A0 VA: 0x8AF31A0
	private string[] get_AllShortTimePatterns() { }

	// RVA: 0x8AF30C0 Offset: 0x8AF30C0 VA: 0x8AF30C0
	private string[] get_AllLongDatePatterns() { }

	// RVA: 0x8AF3258 Offset: 0x8AF3258 VA: 0x8AF3258
	private string[] get_AllLongTimePatterns() { }

	// RVA: 0x8AF225C Offset: 0x8AF225C VA: 0x8AF225C
	private string[] get_UnclonedYearMonthPatterns() { }

	// RVA: 0x8AF1C10 Offset: 0x8AF1C10 VA: 0x8AF1C10
	private string[] get_UnclonedShortDatePatterns() { }

	// RVA: 0x8AF1930 Offset: 0x8AF1930 VA: 0x8AF1930
	private string[] get_UnclonedLongDatePatterns() { }

	// RVA: 0x8AF1D34 Offset: 0x8AF1D34 VA: 0x8AF1D34
	private string[] get_UnclonedShortTimePatterns() { }

	// RVA: 0x8AF19C4 Offset: 0x8AF19C4 VA: 0x8AF19C4
	private string[] get_UnclonedLongTimePatterns() { }

	// RVA: 0x8AF10E0 Offset: 0x8AF10E0 VA: 0x8AF10E0
	public bool get_IsReadOnly() { }

	// RVA: 0x8AF3904 Offset: 0x8AF3904 VA: 0x8AF3904
	public string[] get_MonthGenitiveNames() { }

	// RVA: 0x8AF39DC Offset: 0x8AF39DC VA: 0x8AF39DC
	internal string get_FullTimeSpanPositivePattern() { }

	// RVA: 0x8AF3AD8 Offset: 0x8AF3AD8 VA: 0x8AF3AD8
	internal string get_FullTimeSpanNegativePattern() { }

	// RVA: 0x8AF3B64 Offset: 0x8AF3B64 VA: 0x8AF3B64
	internal CompareInfo get_CompareInfo() { }

	// RVA: 0x8AF3C08 Offset: 0x8AF3C08 VA: 0x8AF3C08
	internal static void ValidateStyles(DateTimeStyles style, string parameterName) { }

	// RVA: 0x8AF2574 Offset: 0x8AF2574 VA: 0x8AF2574
	internal DateTimeFormatFlags get_FormatFlags() { }

	// RVA: 0x8AF3CDC Offset: 0x8AF3CDC VA: 0x8AF3CDC
	private DateTimeFormatFlags InitializeFormatFlags() { }

	// RVA: 0x8AF41B8 Offset: 0x8AF41B8 VA: 0x8AF41B8
	internal bool get_HasForceTwoDigitYears() { }

	// RVA: 0x8AF4204 Offset: 0x8AF4204 VA: 0x8AF4204
	internal bool get_HasYearMonthAdjustment() { }

	// RVA: 0x8AF4238 Offset: 0x8AF4238 VA: 0x8AF4238
	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName) { }

	// RVA: 0x8AF43C4 Offset: 0x8AF43C4 VA: 0x8AF43C4
	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI() { }

	// RVA: 0x8AF45D4 Offset: 0x8AF45D4 VA: 0x8AF45D4
	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI() { }

	// RVA: 0x8AF1228 Offset: 0x8AF1228 VA: 0x8AF1228
	private void ClearTokenHashTable() { }

	// RVA: 0x8AF47E4 Offset: 0x8AF47E4 VA: 0x8AF47E4
	internal DateTimeFormatInfo.TokenHashValue[] CreateTokenHashTable() { }

	// RVA: 0x8AF5FD0 Offset: 0x8AF5FD0 VA: 0x8AF5FD0
	private void PopulateSpecialTokenHashTable(DateTimeFormatInfo.TokenHashValue[] temp, ref bool useDateSepAsIgnorableSymbol) { }

	// RVA: 0x8AF7200 Offset: 0x8AF7200 VA: 0x8AF7200
	private static bool IsJapaneseCalendar(Calendar calendar) { }

	// RVA: 0x8AF6B9C Offset: 0x8AF6B9C VA: 0x8AF6B9C
	private void AddMonthNames(DateTimeFormatInfo.TokenHashValue[] temp, string monthPostfix) { }

	// RVA: 0x8AF7374 Offset: 0x8AF7374 VA: 0x8AF7374
	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number) { }

	// RVA: 0x8AF77C4 Offset: 0x8AF77C4 VA: 0x8AF77C4
	private static bool IsHebrewChar(char ch) { }

	// RVA: 0x8AF77D4 Offset: 0x8AF77D4 VA: 0x8AF77D4
	private bool IsAllowedJapaneseTokenFollowedByNonSpaceLetter(string tokenString, char nextCh) { }

	// RVA: 0x8AF7914 Offset: 0x8AF7914 VA: 0x8AF7914
	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str) { }

	// RVA: 0x8AF8110 Offset: 0x8AF8110 VA: 0x8AF8110
	private void InsertAtCurrentHashNode(DateTimeFormatInfo.TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe) { }

	// RVA: 0x8AF5C64 Offset: 0x8AF5C64 VA: 0x8AF5C64
	private void InsertHash(DateTimeFormatInfo.TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue) { }

	// RVA: 0x8AF836C Offset: 0x8AF836C VA: 0x8AF836C
	private bool CompareStringIgnoreCaseOptimized(string string1, int offset1, int length1, string string2, int offset2, int length2) { }

	// RVA: 0x8AF8488 Offset: 0x8AF8488 VA: 0x8AF8488
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class TokenHashValue // TypeDefIndex: 41217
{

	// Fields
	internal string tokenString; // 0x10
	internal TokenType tokenType; // 0x18
	internal int tokenValue; // 0x1C

	// Methods

	// RVA: 0x8AF8320 Offset: 0x8AF8320 VA: 0x8AF8320
	internal void .ctor(string tokenString, TokenType tokenType, int tokenValue) { }
}
