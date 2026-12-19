// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class ThaiBuddhistCalendar : Calendar // TypeDefIndex: 41260
{

	// Fields
	internal static EraInfo[] thaiBuddhistEraInfo; // 0x0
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

	// RVA: 0x8B11B20 Offset: 0x8B11B20 VA: 0x8B11B20 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B11B9C Offset: 0x8B11B9C VA: 0x8B11B9C Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B11C18 Offset: 0x8B11C18 VA: 0x8B11C18
	public void .ctor() { }

	// RVA: 0x8B11CD0 Offset: 0x8B11CD0 VA: 0x8B11CD0 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B11CD8 Offset: 0x8B11CD8 VA: 0x8B11CD8 Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B11CF0 Offset: 0x8B11CF0 VA: 0x8B11CF0 Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B11D74 Offset: 0x8B11D74 VA: 0x8B11D74 Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B11E14 Offset: 0x8B11E14 VA: 0x8B11E14 Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B11EF4 Offset: 0x8B11EF4 VA: 0x8B11EF4 Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B11F94 Offset: 0x8B11F94 VA: 0x8B11F94 Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisible(false)]
	// RVA: 0x8B11FBC Offset: 0x8B11FBC VA: 0x8B11FBC Slot: 21
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x8B12014 Offset: 0x8B12014 VA: 0x8B12014 Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B1202C Offset: 0x8B1202C VA: 0x8B1202C Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B120CC Offset: 0x8B120CC VA: 0x8B120CC Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B120E4 Offset: 0x8B120E4 VA: 0x8B120E4 Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B12170 Offset: 0x8B12170 VA: 0x8B12170 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B12194 Offset: 0x8B12194 VA: 0x8B12194 Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B121AC Offset: 0x8B121AC VA: 0x8B121AC Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B1225C Offset: 0x8B1225C VA: 0x8B1225C Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B12324 Offset: 0x8B12324 VA: 0x8B12324
	private static void .cctor() { }
}
