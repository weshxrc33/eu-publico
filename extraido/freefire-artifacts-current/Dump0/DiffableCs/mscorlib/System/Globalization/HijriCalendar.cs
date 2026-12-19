// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class HijriCalendar : Calendar // TypeDefIndex: 41255
{

	// Fields
	public static readonly int HijriEra; // 0x0
	internal static readonly int[] HijriMonthDays; // 0x8
	private int m_HijriAdvance; // 0x1C
	internal static readonly DateTime calendarMinValue; // 0x10
	internal static readonly DateTime calendarMaxValue; // 0x18

	// Properties
	[ComVisible(false)]
	public override DateTime MinSupportedDateTime { get; }
	[ComVisible(false)]
	public override DateTime MaxSupportedDateTime { get; }
	internal override int ID { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	public int HijriAdjustment { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; }

	// Methods

	// RVA: 0x8B0AE78 Offset: 0x8B0AE78 VA: 0x8B0AE78 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B0AEF4 Offset: 0x8B0AEF4 VA: 0x8B0AEF4 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B0AF70 Offset: 0x8B0AF70 VA: 0x8B0AF70
	public void .ctor() { }

	// RVA: 0x8B0AF8C Offset: 0x8B0AF8C VA: 0x8B0AF8C Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B0AF94 Offset: 0x8B0AF94 VA: 0x8B0AF94 Slot: 20
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x8B0AF9C Offset: 0x8B0AF9C VA: 0x8B0AF9C
	private long GetAbsoluteDateHijri(int y, int m, int d) { }

	// RVA: 0x8B0B138 Offset: 0x8B0B138 VA: 0x8B0B138
	private long DaysUpToHijriYear(int HijriYear) { }

	// RVA: 0x8B0B1FC Offset: 0x8B0B1FC VA: 0x8B0B1FC
	public int get_HijriAdjustment() { }

	// RVA: 0x8B0B298 Offset: 0x8B0B298 VA: 0x8B0B298
	private static int GetAdvanceHijriDate() { }

	// RVA: 0x8B0B2A0 Offset: 0x8B0B2A0 VA: 0x8B0B2A0
	internal static void CheckTicksRange(long ticks) { }

	// RVA: 0x8B0B4C0 Offset: 0x8B0B4C0 VA: 0x8B0B4C0
	internal static void CheckEraRange(int era) { }

	// RVA: 0x8B0B590 Offset: 0x8B0B590 VA: 0x8B0B590
	internal static void CheckYearRange(int year, int era) { }

	// RVA: 0x8B0B714 Offset: 0x8B0B714 VA: 0x8B0B714
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x8B0B8CC Offset: 0x8B0B8CC VA: 0x8B0B8CC Slot: 32
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x8B0BF9C Offset: 0x8B0BF9C VA: 0x8B0BF9C Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B0C038 Offset: 0x8B0C038 VA: 0x8B0C038 Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B0C0EC Offset: 0x8B0C0EC VA: 0x8B0C0EC Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B0C188 Offset: 0x8B0C188 VA: 0x8B0C188 Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B0C274 Offset: 0x8B0C274 VA: 0x8B0C274 Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B0C31C Offset: 0x8B0C31C VA: 0x8B0C31C Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B0C3F4 Offset: 0x8B0C3F4 VA: 0x8B0C3F4 Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B0C4B8 Offset: 0x8B0C4B8 VA: 0x8B0C4B8 Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B0C554 Offset: 0x8B0C554 VA: 0x8B0C554 Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x8B0C5C4 Offset: 0x8B0C5C4 VA: 0x8B0C5C4 Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B0C660 Offset: 0x8B0C660 VA: 0x8B0C660 Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B0C704 Offset: 0x8B0C704 VA: 0x8B0C704 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B0C900 Offset: 0x8B0C900 VA: 0x8B0C900 Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B0C9B0 Offset: 0x8B0C9B0 VA: 0x8B0C9B0 Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B0CAF8 Offset: 0x8B0CAF8 VA: 0x8B0CAF8
	private static void .cctor() { }
}
