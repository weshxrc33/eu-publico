// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
public class UmAlQuraCalendar : Calendar // TypeDefIndex: 41262
{

	// Fields
	private static readonly UmAlQuraCalendar.DateMapping[] HijriYearInfo; // 0x0
	internal static DateTime minDate; // 0x8
	internal static DateTime maxDate; // 0x10

	// Properties
	public override DateTime MinSupportedDateTime { get; }
	public override DateTime MaxSupportedDateTime { get; }
	internal override int BaseCalendarID { get; }
	internal override int ID { get; }
	protected override int DaysInYearBeforeMinSupportedYear { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; }

	// Methods

	// RVA: 0x8B124A8 Offset: 0x8B124A8 VA: 0x8B124A8
	private static UmAlQuraCalendar.DateMapping[] InitDateMapping() { }

	// RVA: 0x8B12664 Offset: 0x8B12664 VA: 0x8B12664 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B126E0 Offset: 0x8B126E0 VA: 0x8B126E0 Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B1275C Offset: 0x8B1275C VA: 0x8B1275C
	public void .ctor() { }

	// RVA: 0x8B12770 Offset: 0x8B12770 VA: 0x8B12770 Slot: 8
	internal override int get_BaseCalendarID() { }

	// RVA: 0x8B12778 Offset: 0x8B12778 VA: 0x8B12778 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B12780 Offset: 0x8B12780 VA: 0x8B12780 Slot: 20
	protected override int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x8B12788 Offset: 0x8B12788 VA: 0x8B12788
	private static void ConvertHijriToGregorian(int HijriYear, int HijriMonth, int HijriDay, ref int yg, ref int mg, ref int dg) { }

	// RVA: 0x8B128F0 Offset: 0x8B128F0 VA: 0x8B128F0
	private static long GetAbsoluteDateUmAlQura(int year, int month, int day) { }

	// RVA: 0x8B129C0 Offset: 0x8B129C0 VA: 0x8B129C0
	internal static void CheckTicksRange(long ticks) { }

	// RVA: 0x8B12BE0 Offset: 0x8B12BE0 VA: 0x8B12BE0
	internal static void CheckEraRange(int era) { }

	// RVA: 0x8B12C5C Offset: 0x8B12C5C VA: 0x8B12C5C
	internal static void CheckYearRange(int year, int era) { }

	// RVA: 0x8B12DD0 Offset: 0x8B12DD0 VA: 0x8B12DD0
	internal static void CheckYearMonthRange(int year, int month, int era) { }

	// RVA: 0x8B12EDC Offset: 0x8B12EDC VA: 0x8B12EDC
	private static void ConvertGregorianToHijri(DateTime time, ref int HijriYear, ref int HijriMonth, ref int HijriDay) { }

	// RVA: 0x8B131D8 Offset: 0x8B131D8 VA: 0x8B131D8 Slot: 32
	internal virtual int GetDatePart(DateTime time, int part) { }

	// RVA: 0x8B133B8 Offset: 0x8B133B8 VA: 0x8B133B8 Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B133F8 Offset: 0x8B133F8 VA: 0x8B133F8 Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B134AC Offset: 0x8B134AC VA: 0x8B134AC Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B134EC Offset: 0x8B134EC VA: 0x8B134EC Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B135AC Offset: 0x8B135AC VA: 0x8B135AC
	internal static int RealGetDaysInYear(int year) { }

	// RVA: 0x8B136A8 Offset: 0x8B136A8 VA: 0x8B136A8 Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B13718 Offset: 0x8B13718 VA: 0x8B13718 Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B137FC Offset: 0x8B137FC VA: 0x8B137FC Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B13864 Offset: 0x8B13864 VA: 0x8B13864 Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B138A4 Offset: 0x8B138A4 VA: 0x8B138A4 Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x8B13914 Offset: 0x8B13914 VA: 0x8B13914 Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B13954 Offset: 0x8B13954 VA: 0x8B13954 Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B139D0 Offset: 0x8B139D0 VA: 0x8B139D0 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B13C4C Offset: 0x8B13C4C VA: 0x8B13C4C Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B13CFC Offset: 0x8B13CFC VA: 0x8B13CFC Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B13E44 Offset: 0x8B13E44 VA: 0x8B13E44
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal struct DateMapping // TypeDefIndex: 41261
{

	// Fields
	internal int HijriMonthsLengthFlags; // 0x0
	internal DateTime GregorianDate; // 0x8

	// Methods

	// RVA: 0x8B12618 Offset: 0x8B12618 VA: 0x8B12618
	internal void .ctor(int MonthsLengthFlags, int GYear, int GMonth, int GDay) { }
}
