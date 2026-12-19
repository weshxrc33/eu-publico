// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class JapaneseCalendar : Calendar // TypeDefIndex: 41256
{

	// Fields
	internal static readonly DateTime calendarMinValue; // 0x0
	internal static EraInfo[] japaneseEraInfo; // 0x8
	internal static Calendar s_defaultInstance; // 0x10
	internal GregorianCalendarHelper helper; // 0x20

	// Properties
	[ComVisible(false)]
	public override DateTime MinSupportedDateTime { get; }
	[ComVisible(false)]
	public override DateTime MaxSupportedDateTime { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; }

	// Methods

	// RVA: 0x8B0CC20 Offset: 0x8B0CC20 VA: 0x8B0CC20 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B0CC9C Offset: 0x8B0CC9C VA: 0x8B0CC9C Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B0CD18 Offset: 0x8B0CD18 VA: 0x8B0CD18
	internal static EraInfo[] GetEraInfo() { }

	// RVA: 0x8B0D200 Offset: 0x8B0D200 VA: 0x8B0D200
	private static EraInfo[] GetErasFromRegistry() { }

	// RVA: 0x8B0D208 Offset: 0x8B0D208 VA: 0x8B0D208
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x8B0D2F4 Offset: 0x8B0D2F4 VA: 0x8B0D2F4
	public void .ctor() { }

	// RVA: 0x8B0D4B8 Offset: 0x8B0D4B8 VA: 0x8B0D4B8 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B0D4C0 Offset: 0x8B0D4C0 VA: 0x8B0D4C0 Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B0D4D8 Offset: 0x8B0D4D8 VA: 0x8B0D4D8 Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B0D55C Offset: 0x8B0D55C VA: 0x8B0D55C Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B0D5FC Offset: 0x8B0D5FC VA: 0x8B0D5FC Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B0D6DC Offset: 0x8B0D6DC VA: 0x8B0D6DC Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B0D77C Offset: 0x8B0D77C VA: 0x8B0D77C Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisible(false)]
	// RVA: 0x8B0D7A4 Offset: 0x8B0D7A4 VA: 0x8B0D7A4 Slot: 21
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x8B0D7FC Offset: 0x8B0D7FC VA: 0x8B0D7FC Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B0D814 Offset: 0x8B0D814 VA: 0x8B0D814 Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B0D8B4 Offset: 0x8B0D8B4 VA: 0x8B0D8B4 Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B0D8CC Offset: 0x8B0D8CC VA: 0x8B0D8CC Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B0D958 Offset: 0x8B0D958 VA: 0x8B0D958 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B0D97C Offset: 0x8B0D97C VA: 0x8B0D97C Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B0DAD4 Offset: 0x8B0DAD4 VA: 0x8B0DAD4 Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B07610 Offset: 0x8B07610 VA: 0x8B07610
	internal static string[] EraNames() { }

	// RVA: 0x8B07738 Offset: 0x8B07738 VA: 0x8B07738
	internal static string[] EnglishEraNames() { }

	// RVA: 0x8B0DAEC Offset: 0x8B0DAEC VA: 0x8B0DAEC Slot: 27
	internal override bool IsValidYear(int year, int era) { }

	// RVA: 0x8B0DB18 Offset: 0x8B0DB18 VA: 0x8B0DB18 Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B0DBC8 Offset: 0x8B0DBC8 VA: 0x8B0DBC8
	private static void .cctor() { }
}
