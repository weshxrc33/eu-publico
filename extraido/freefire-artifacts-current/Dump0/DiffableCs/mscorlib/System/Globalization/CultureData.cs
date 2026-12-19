// Dll : mscorlib.dll
// Namespace: System.Globalization
internal class CultureData // TypeDefIndex: 41266
{

	// Fields
	private string sAM1159; // 0x10
	private string sPM2359; // 0x18
	private string sTimeSeparator; // 0x20
	private string[] saLongTimes; // 0x28
	private string[] saShortTimes; // 0x30
	private int iFirstDayOfWeek; // 0x38
	private int iFirstWeekOfYear; // 0x3C
	private int[] waCalendars; // 0x40
	private CalendarData[] calendars; // 0x48
	private string sISO639Language; // 0x50
	private readonly string sRealName; // 0x58
	private bool bUseOverrides; // 0x60
	private int calendarId; // 0x64
	private int numberIndex; // 0x68
	private int iDefaultAnsiCodePage; // 0x6C
	private int iDefaultOemCodePage; // 0x70
	private int iDefaultMacCodePage; // 0x74
	private int iDefaultEbcdicCodePage; // 0x78
	private bool isRightToLeft; // 0x7C
	private string sListSeparator; // 0x80
	private static CultureData s_Invariant; // 0x0

	// Properties
	public static CultureData Invariant { get; }
	internal string[] LongTimes { get; }
	internal string[] ShortTimes { get; }
	internal string SISO639LANGNAME { get; }
	internal int IFIRSTDAYOFWEEK { get; }
	internal int IFIRSTWEEKOFYEAR { get; }
	internal string SAM1159 { get; }
	internal string SPM2359 { get; }
	internal string TimeSeparator { get; }
	internal int[] CalendarIds { get; }
	internal bool IsInvariantCulture { get; }
	internal string CultureName { get; }
	internal string SCOMPAREINFO { get; }
	internal string STEXTINFO { get; }
	internal int IDEFAULTOEMCODEPAGE { get; }
	internal bool UseUserOverride { get; }

	// Methods

	// RVA: 0x8B14974 Offset: 0x8B14974 VA: 0x8B14974
	private void .ctor(string name) { }

	// RVA: 0x8B0FF84 Offset: 0x8B0FF84 VA: 0x8B0FF84
	public static CultureData get_Invariant() { }

	// RVA: 0x8B149A8 Offset: 0x8B149A8 VA: 0x8B149A8
	public static CultureData GetCultureData(string cultureName, bool useUserOverride) { }

	// RVA: 0x8B14AA8 Offset: 0x8B14AA8 VA: 0x8B14AA8
	public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator) { }

	// RVA: 0x8B14BE0 Offset: 0x8B14BE0 VA: 0x8B14BE0
	private void fill_culture_data(int datetimeIndex) { }

	// RVA: 0x8B0793C Offset: 0x8B0793C VA: 0x8B0793C
	public CalendarData GetCalendar(int calendarId) { }

	// RVA: 0x8B14BE4 Offset: 0x8B14BE4 VA: 0x8B14BE4
	internal string[] get_LongTimes() { }

	// RVA: 0x8B14C08 Offset: 0x8B14C08 VA: 0x8B14C08
	internal string[] get_ShortTimes() { }

	// RVA: 0x8B14C2C Offset: 0x8B14C2C VA: 0x8B14C2C
	internal string get_SISO639LANGNAME() { }

	// RVA: 0x8B14C34 Offset: 0x8B14C34 VA: 0x8B14C34
	internal int get_IFIRSTDAYOFWEEK() { }

	// RVA: 0x8B14C3C Offset: 0x8B14C3C VA: 0x8B14C3C
	internal int get_IFIRSTWEEKOFYEAR() { }

	// RVA: 0x8B14C44 Offset: 0x8B14C44 VA: 0x8B14C44
	internal string get_SAM1159() { }

	// RVA: 0x8B14C4C Offset: 0x8B14C4C VA: 0x8B14C4C
	internal string get_SPM2359() { }

	// RVA: 0x8B14C54 Offset: 0x8B14C54 VA: 0x8B14C54
	internal string get_TimeSeparator() { }

	// RVA: 0x8B14C5C Offset: 0x8B14C5C VA: 0x8B14C5C
	internal int[] get_CalendarIds() { }

	// RVA: 0x8B14E38 Offset: 0x8B14E38 VA: 0x8B14E38
	internal CalendarId[] GetCalendarIds() { }

	// RVA: 0x8B0E6B0 Offset: 0x8B0E6B0 VA: 0x8B0E6B0
	internal bool get_IsInvariantCulture() { }

	// RVA: 0x8B14F34 Offset: 0x8B14F34 VA: 0x8B14F34
	internal string get_CultureName() { }

	// RVA: 0x8B14F3C Offset: 0x8B14F3C VA: 0x8B14F3C
	internal string get_SCOMPAREINFO() { }

	// RVA: 0x8B14F80 Offset: 0x8B14F80 VA: 0x8B14F80
	internal string get_STEXTINFO() { }

	// RVA: 0x8B14F88 Offset: 0x8B14F88 VA: 0x8B14F88
	internal int get_IDEFAULTOEMCODEPAGE() { }

	// RVA: 0x8B14F90 Offset: 0x8B14F90 VA: 0x8B14F90
	internal bool get_UseUserOverride() { }

	// RVA: 0x8B14F98 Offset: 0x8B14F98 VA: 0x8B14F98
	internal string[] EraNames(int calendarId) { }

	// RVA: 0x8B14FB8 Offset: 0x8B14FB8 VA: 0x8B14FB8
	internal string[] AbbrevEraNames(int calendarId) { }

	// RVA: 0x8B14FD8 Offset: 0x8B14FD8 VA: 0x8B14FD8
	internal string[] AbbreviatedEnglishEraNames(int calendarId) { }

	// RVA: 0x8B14FF8 Offset: 0x8B14FF8 VA: 0x8B14FF8
	internal string[] ShortDates(int calendarId) { }

	// RVA: 0x8B15018 Offset: 0x8B15018 VA: 0x8B15018
	internal string[] LongDates(int calendarId) { }

	// RVA: 0x8B15038 Offset: 0x8B15038 VA: 0x8B15038
	internal string[] YearMonths(int calendarId) { }

	// RVA: 0x8B15058 Offset: 0x8B15058 VA: 0x8B15058
	internal string[] DayNames(int calendarId) { }

	// RVA: 0x8B15078 Offset: 0x8B15078 VA: 0x8B15078
	internal string[] AbbreviatedDayNames(int calendarId) { }

	// RVA: 0x8B15098 Offset: 0x8B15098 VA: 0x8B15098
	internal string[] MonthNames(int calendarId) { }

	// RVA: 0x8B150B8 Offset: 0x8B150B8 VA: 0x8B150B8
	internal string[] GenitiveMonthNames(int calendarId) { }

	// RVA: 0x8B150D8 Offset: 0x8B150D8 VA: 0x8B150D8
	internal string[] AbbreviatedMonthNames(int calendarId) { }

	// RVA: 0x8B150F8 Offset: 0x8B150F8 VA: 0x8B150F8
	internal string[] AbbreviatedGenitiveMonthNames(int calendarId) { }

	// RVA: 0x8B15118 Offset: 0x8B15118 VA: 0x8B15118
	internal string[] LeapYearMonthNames(int calendarId) { }

	// RVA: 0x8B15138 Offset: 0x8B15138 VA: 0x8B15138
	internal string MonthDay(int calendarId) { }

	// RVA: 0x8B15158 Offset: 0x8B15158 VA: 0x8B15158
	internal string DateSeparator(int calendarId) { }

	// RVA: 0x8B15248 Offset: 0x8B15248 VA: 0x8B15248
	private static string GetDateSeparator(string format) { }

	// RVA: 0x8B152A0 Offset: 0x8B152A0 VA: 0x8B152A0
	private static string GetSeparator(string format, string timeParts) { }

	// RVA: 0x8B153A4 Offset: 0x8B153A4 VA: 0x8B153A4
	private static int IndexOfTimePart(string format, int startIndex, string timeParts) { }

	// RVA: 0x8B154A0 Offset: 0x8B154A0 VA: 0x8B154A0
	private static string UnescapeNlsString(string str, int start, int end) { }

	// RVA: 0x8B06B20 Offset: 0x8B06B20 VA: 0x8B06B20
	internal static string[] ReescapeWin32Strings(string[] array) { }

	// RVA: 0x8B06B24 Offset: 0x8B06B24 VA: 0x8B06B24
	internal static string ReescapeWin32String(string str) { }

	// RVA: 0x8B15660 Offset: 0x8B15660 VA: 0x8B15660
	private static int strlen(byte* s) { }

	// RVA: 0x8B15678 Offset: 0x8B15678 VA: 0x8B15678
	private static string idx2string(byte* data, int idx) { }

	// RVA: 0x8B156C0 Offset: 0x8B156C0 VA: 0x8B156C0
	private int[] create_group_sizes_array(int gs0, int gs1) { }

	// RVA: 0x8B0E2B4 Offset: 0x8B0E2B4 VA: 0x8B0E2B4
	internal void GetNFIValues(NumberFormatInfo nfi) { }

	// RVA: 0x8B15790 Offset: 0x8B15790 VA: 0x8B15790
	private static byte* fill_number_data(int index, ref CultureData.NumberFormatEntryManaged nfe) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal struct NumberFormatEntryManaged // TypeDefIndex: 41265
{

	// Fields
	internal int currency_decimal_digits; // 0x0
	internal int currency_decimal_separator; // 0x4
	internal int currency_group_separator; // 0x8
	internal int currency_group_sizes0; // 0xC
	internal int currency_group_sizes1; // 0x10
	internal int currency_negative_pattern; // 0x14
	internal int currency_positive_pattern; // 0x18
	internal int currency_symbol; // 0x1C
	internal int nan_symbol; // 0x20
	internal int negative_infinity_symbol; // 0x24
	internal int negative_sign; // 0x28
	internal int number_decimal_digits; // 0x2C
	internal int number_decimal_separator; // 0x30
	internal int number_group_separator; // 0x34
	internal int number_group_sizes0; // 0x38
	internal int number_group_sizes1; // 0x3C
	internal int number_negative_pattern; // 0x40
	internal int per_mille_symbol; // 0x44
	internal int percent_negative_pattern; // 0x48
	internal int percent_positive_pattern; // 0x4C
	internal int percent_symbol; // 0x50
	internal int positive_infinity_symbol; // 0x54
	internal int positive_sign; // 0x58
}
