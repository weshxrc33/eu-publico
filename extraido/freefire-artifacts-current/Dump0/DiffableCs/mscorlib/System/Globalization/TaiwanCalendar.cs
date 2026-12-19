// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class TaiwanCalendar : Calendar // TypeDefIndex: 41258
{

	// Fields
	internal static EraInfo[] taiwanEraInfo; // 0x0
	internal static Calendar s_defaultInstance; // 0x8
	internal GregorianCalendarHelper helper; // 0x20
	internal static readonly DateTime calendarMinValue; // 0x10

	// Properties
	[ComVisible(false)]
	public override DateTime MinSupportedDateTime { get; }
	[ComVisible(false)]
	public override DateTime MaxSupportedDateTime { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; }

	// Methods

	// RVA: 0x8B0F254 Offset: 0x8B0F254 VA: 0x8B0F254
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x8B0F508 Offset: 0x8B0F508 VA: 0x8B0F508 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B0F584 Offset: 0x8B0F584 VA: 0x8B0F584 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B0F340 Offset: 0x8B0F340 VA: 0x8B0F340
	public void .ctor() { }

	// RVA: 0x8B0F600 Offset: 0x8B0F600 VA: 0x8B0F600 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B0F608 Offset: 0x8B0F608 VA: 0x8B0F608 Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B0F620 Offset: 0x8B0F620 VA: 0x8B0F620 Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B0F6A4 Offset: 0x8B0F6A4 VA: 0x8B0F6A4 Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B0F744 Offset: 0x8B0F744 VA: 0x8B0F744 Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B0F824 Offset: 0x8B0F824 VA: 0x8B0F824 Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B0F8C4 Offset: 0x8B0F8C4 VA: 0x8B0F8C4 Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	[ComVisible(false)]
	// RVA: 0x8B0F8EC Offset: 0x8B0F8EC VA: 0x8B0F8EC Slot: 21
	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x8B0F944 Offset: 0x8B0F944 VA: 0x8B0F944 Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B0F95C Offset: 0x8B0F95C VA: 0x8B0F95C Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B0F9FC Offset: 0x8B0F9FC VA: 0x8B0F9FC Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B0FA14 Offset: 0x8B0FA14 VA: 0x8B0FA14 Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B0FAA0 Offset: 0x8B0FAA0 VA: 0x8B0FAA0 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B0FAC4 Offset: 0x8B0FAC4 VA: 0x8B0FAC4 Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B0FADC Offset: 0x8B0FADC VA: 0x8B0FADC Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B0FB8C Offset: 0x8B0FB8C VA: 0x8B0FB8C Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B0FCE4 Offset: 0x8B0FCE4 VA: 0x8B0FCE4
	private static void .cctor() { }
}
