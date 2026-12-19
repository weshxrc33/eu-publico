// Dll : mscorlib.dll
// Namespace: System.Globalization
internal class CalendarData // TypeDefIndex: 41250
{

	// Fields
	internal const int MAX_CALENDARS = 23;
	internal string sNativeName; // 0x10
	internal string[] saShortDates; // 0x18
	internal string[] saYearMonths; // 0x20
	internal string[] saLongDates; // 0x28
	internal string sMonthDay; // 0x30
	internal string[] saEraNames; // 0x38
	internal string[] saAbbrevEraNames; // 0x40
	internal string[] saAbbrevEnglishEraNames; // 0x48
	internal string[] saDayNames; // 0x50
	internal string[] saAbbrevDayNames; // 0x58
	internal string[] saSuperShortDayNames; // 0x60
	internal string[] saMonthNames; // 0x68
	internal string[] saAbbrevMonthNames; // 0x70
	internal string[] saMonthGenitiveNames; // 0x78
	internal string[] saAbbrevMonthGenitiveNames; // 0x80
	internal string[] saLeapYearMonthNames; // 0x88
	internal int iTwoDigitYearMax; // 0x90
	internal int iCurrentEra; // 0x94
	internal bool bUseUserOverrides; // 0x98
	internal static CalendarData Invariant; // 0x0
	private static string[] HEBREW_MONTH_NAMES; // 0x8
	private static string[] HEBREW_LEAP_MONTH_NAMES; // 0x10

	// Methods

	// RVA: 0x8B0514C Offset: 0x8B0514C VA: 0x8B0514C
	private void .ctor() { }

	// RVA: 0x8B0515C Offset: 0x8B0515C VA: 0x8B0515C
	private static void .cctor() { }

	// RVA: 0x8B06360 Offset: 0x8B06360 VA: 0x8B06360
	internal void .ctor(string localeName, int calendarId, bool bUseUserOverrides) { }

	// RVA: 0x8B06B28 Offset: 0x8B06B28 VA: 0x8B06B28
	private void InitializeEraNames(string localeName, int calendarId) { }

	// RVA: 0x8B074E4 Offset: 0x8B074E4 VA: 0x8B074E4
	private static string[] GetJapaneseEraNames() { }

	// RVA: 0x8B073B8 Offset: 0x8B073B8 VA: 0x8B073B8
	private static string[] GetJapaneseEnglishEraNames() { }

	// RVA: 0x8B06FC4 Offset: 0x8B06FC4 VA: 0x8B06FC4
	private void InitializeAbbreviatedEraNames(string localeName, int calendarId) { }

	// RVA: 0x8B041A0 Offset: 0x8B041A0 VA: 0x8B041A0
	internal static CalendarData GetCalendarData(int calendarId) { }

	// RVA: 0x8B07860 Offset: 0x8B07860 VA: 0x8B07860
	private static string CalendarIdToCultureName(int calendarId) { }

	// RVA: 0x8B05108 Offset: 0x8B05108 VA: 0x8B05108
	public static int nativeGetTwoDigitYearMax(int calID) { }

	// RVA: 0x8B06A4C Offset: 0x8B06A4C VA: 0x8B06A4C
	private static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId) { }

	// RVA: 0x8B07A78 Offset: 0x8B07A78 VA: 0x8B07A78
	private bool fill_calendar_data(string localeName, int datetimeIndex) { }
}
