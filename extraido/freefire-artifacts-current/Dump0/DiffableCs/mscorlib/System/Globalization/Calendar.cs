// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public abstract class Calendar : ICloneable // TypeDefIndex: 41249
{

	// Fields
	internal const long TicksPerMillisecond = 10000;
	internal const long TicksPerSecond = 10000000;
	internal const long TicksPerMinute = 600000000;
	internal const long TicksPerHour = 36000000000;
	internal const long TicksPerDay = 864000000000;
	internal const int MillisPerSecond = 1000;
	internal const int MillisPerMinute = 60000;
	internal const int MillisPerHour = 3600000;
	internal const int MillisPerDay = 86400000;
	internal const int DaysPerYear = 365;
	internal const int DaysPer4Years = 1461;
	internal const int DaysPer100Years = 36524;
	internal const int DaysPer400Years = 146097;
	internal const int DaysTo10000 = 3652059;
	internal const long MaxMillis = 315537897600000;
	internal const int CAL_GREGORIAN = 1;
	internal const int CAL_GREGORIAN_US = 2;
	internal const int CAL_JAPAN = 3;
	internal const int CAL_TAIWAN = 4;
	internal const int CAL_KOREA = 5;
	internal const int CAL_HIJRI = 6;
	internal const int CAL_THAI = 7;
	internal const int CAL_HEBREW = 8;
	internal const int CAL_GREGORIAN_ME_FRENCH = 9;
	internal const int CAL_GREGORIAN_ARABIC = 10;
	internal const int CAL_GREGORIAN_XLIT_ENGLISH = 11;
	internal const int CAL_GREGORIAN_XLIT_FRENCH = 12;
	internal const int CAL_JULIAN = 13;
	internal const int CAL_JAPANESELUNISOLAR = 14;
	internal const int CAL_CHINESELUNISOLAR = 15;
	internal const int CAL_SAKA = 16;
	internal const int CAL_LUNAR_ETO_CHN = 17;
	internal const int CAL_LUNAR_ETO_KOR = 18;
	internal const int CAL_LUNAR_ETO_ROKUYOU = 19;
	internal const int CAL_KOREANLUNISOLAR = 20;
	internal const int CAL_TAIWANLUNISOLAR = 21;
	internal const int CAL_PERSIAN = 22;
	internal const int CAL_UMALQURA = 23;
	internal int m_currentEraValue; // 0x10
	[OptionalField(VersionAdded = 2)]
	private bool m_isReadOnly; // 0x14
	public const int CurrentEra = 0;
	internal int twoDigitYearMax; // 0x18

	// Properties
	[ComVisible(false)]
	public virtual DateTime MinSupportedDateTime { get; }
	[ComVisible(false)]
	public virtual DateTime MaxSupportedDateTime { get; }
	internal virtual int ID { get; }
	internal virtual int BaseCalendarID { get; }
	internal virtual int CurrentEraValue { get; }
	public abstract int[] Eras { get; }
	protected virtual int DaysInYearBeforeMinSupportedYear { get; }
	public virtual int TwoDigitYearMax { get; }

	// Methods

	// RVA: 0x8B03F20 Offset: 0x8B03F20 VA: 0x8B03F20 Slot: 5
	public virtual DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B03F9C Offset: 0x8B03F9C VA: 0x8B03F9C Slot: 6
	public virtual DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B04018 Offset: 0x8B04018 VA: 0x8B04018
	protected void .ctor() { }

	// RVA: 0x8B0402C Offset: 0x8B0402C VA: 0x8B0402C Slot: 7
	internal virtual int get_ID() { }

	// RVA: 0x8B04034 Offset: 0x8B04034 VA: 0x8B04034 Slot: 8
	internal virtual int get_BaseCalendarID() { }

	[ComVisible(false)]
	// RVA: 0x8B04064 Offset: 0x8B04064 VA: 0x8B04064 Slot: 9
	public virtual object Clone() { }

	// RVA: 0x8B040F4 Offset: 0x8B040F4 VA: 0x8B040F4
	internal void SetReadOnlyState(bool readOnly) { }

	// RVA: 0x8B040FC Offset: 0x8B040FC VA: 0x8B040FC Slot: 10
	internal virtual int get_CurrentEraValue() { }

	//  Slot: 11
	public abstract int GetDayOfMonth(DateTime time);

	//  Slot: 12
	public abstract DayOfWeek GetDayOfWeek(DateTime time);

	//  Slot: 13
	public abstract int GetDayOfYear(DateTime time);

	//  Slot: 14
	public abstract int GetDaysInMonth(int year, int month, int era);

	//  Slot: 15
	public abstract int GetDaysInYear(int year, int era);

	//  Slot: 16
	public abstract int GetEra(DateTime time);

	//  Slot: 17
	public abstract int[] get_Eras();

	//  Slot: 18
	public abstract int GetMonth(DateTime time);

	//  Slot: 19
	public abstract int GetMonthsInYear(int year, int era);

	// RVA: 0x8B04288 Offset: 0x8B04288 VA: 0x8B04288
	internal int GetFirstDayWeekOfYear(DateTime time, int firstDayOfWeek) { }

	// RVA: 0x8B0435C Offset: 0x8B0435C VA: 0x8B0435C
	private int GetWeekOfYearFullDays(DateTime time, int firstDayOfWeek, int fullDays) { }

	// RVA: 0x8B04538 Offset: 0x8B04538 VA: 0x8B04538
	private int GetWeekOfYearOfMinSupportedDateTime(int firstDayOfWeek, int minimumDaysInFirstWeek) { }

	// RVA: 0x8B046DC Offset: 0x8B046DC VA: 0x8B046DC Slot: 20
	protected virtual int get_DaysInYearBeforeMinSupportedYear() { }

	// RVA: 0x8B046E4 Offset: 0x8B046E4 VA: 0x8B046E4 Slot: 21
	public virtual int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	//  Slot: 22
	public abstract int GetYear(DateTime time);

	// RVA: 0x8B049F4 Offset: 0x8B049F4 VA: 0x8B049F4 Slot: 23
	public virtual bool IsLeapYear(int year) { }

	//  Slot: 24
	public abstract bool IsLeapYear(int year, int era);

	//  Slot: 25
	public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

	// RVA: 0x8B04A34 Offset: 0x8B04A34 VA: 0x8B04A34 Slot: 26
	internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	// RVA: 0x8B04BA4 Offset: 0x8B04BA4 VA: 0x8B04BA4 Slot: 27
	internal virtual bool IsValidYear(int year, int era) { }

	// RVA: 0x8B04C68 Offset: 0x8B04C68 VA: 0x8B04C68 Slot: 28
	internal virtual bool IsValidMonth(int year, int month, int era) { }

	// RVA: 0x8B04CFC Offset: 0x8B04CFC VA: 0x8B04CFC Slot: 29
	internal virtual bool IsValidDay(int year, int month, int day, int era) { }

	// RVA: 0x8B04DA4 Offset: 0x8B04DA4 VA: 0x8B04DA4 Slot: 30
	public virtual int get_TwoDigitYearMax() { }

	// RVA: 0x8B04DAC Offset: 0x8B04DAC VA: 0x8B04DAC Slot: 31
	public virtual int ToFourDigitYear(int year) { }

	// RVA: 0x8B04EC8 Offset: 0x8B04EC8 VA: 0x8B04EC8
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	// RVA: 0x8B05088 Offset: 0x8B05088 VA: 0x8B05088
	internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue) { }
}
