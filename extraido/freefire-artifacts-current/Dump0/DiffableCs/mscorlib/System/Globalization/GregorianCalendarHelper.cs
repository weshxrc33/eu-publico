// Dll : mscorlib.dll
// Namespace: System.Globalization
[Serializable]
internal class GregorianCalendarHelper // TypeDefIndex: 41253
{

	// Fields
	internal static readonly int[] DaysToMonth365; // 0x0
	internal static readonly int[] DaysToMonth366; // 0x8
	[OptionalField(VersionAdded = 1)]
	internal int m_maxYear; // 0x10
	[OptionalField(VersionAdded = 1)]
	internal int m_minYear; // 0x14
	internal Calendar m_Cal; // 0x18
	[OptionalField(VersionAdded = 1)]
	internal EraInfo[] m_EraInfo; // 0x20
	[OptionalField(VersionAdded = 1)]
	internal int[] m_eras; // 0x28
	[OptionalField(VersionAdded = 1)]
	internal DateTime m_minDate; // 0x30

	// Properties
	internal int MaxYear { get; }
	public int[] Eras { get; }

	// Methods

	// RVA: 0x8B09484 Offset: 0x8B09484 VA: 0x8B09484
	internal int get_MaxYear() { }

	// RVA: 0x8B0948C Offset: 0x8B0948C VA: 0x8B0948C
	internal void .ctor(Calendar cal, EraInfo[] eraInfo) { }

	// RVA: 0x8B0953C Offset: 0x8B0953C VA: 0x8B0953C
	private int GetYearOffset(int year, int era, bool throwOnError) { }

	// RVA: 0x8B09854 Offset: 0x8B09854 VA: 0x8B09854
	internal int GetGregorianYear(int year, int era) { }

	// RVA: 0x8B0987C Offset: 0x8B0987C VA: 0x8B0987C
	internal bool IsValidYear(int year, int era) { }

	// RVA: 0x8B0989C Offset: 0x8B0989C VA: 0x8B0989C Slot: 4
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x8B09CCC Offset: 0x8B09CCC VA: 0x8B09CCC
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	// RVA: 0x8B09EB4 Offset: 0x8B09EB4 VA: 0x8B09EB4
	internal static long DateToTicks(int year, int month, int day) { }

	// RVA: 0x8B09F40 Offset: 0x8B09F40 VA: 0x8B09F40
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	// RVA: 0x8B09AD8 Offset: 0x8B09AD8 VA: 0x8B09AD8
	internal void CheckTicksRange(long ticks) { }

	// RVA: 0x8B0A100 Offset: 0x8B0A100 VA: 0x8B0A100
	public int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B0A198 Offset: 0x8B0A198 VA: 0x8B0A198
	public DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B0A270 Offset: 0x8B0A270 VA: 0x8B0A270
	public int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B0A308 Offset: 0x8B0A308 VA: 0x8B0A308
	public int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B0A4B4 Offset: 0x8B0A4B4 VA: 0x8B0A4B4
	public int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B0A52C Offset: 0x8B0A52C VA: 0x8B0A52C
	public int GetEra(DateTime time) { }

	// RVA: 0x8B0A654 Offset: 0x8B0A654 VA: 0x8B0A654
	public int[] get_Eras() { }

	// RVA: 0x8B0A760 Offset: 0x8B0A760 VA: 0x8B0A760
	public int GetMonth(DateTime time) { }

	// RVA: 0x8B0A7F8 Offset: 0x8B0A7F8 VA: 0x8B0A7F8
	public int GetMonthsInYear(int year, int era) { }

	// RVA: 0x8B0A814 Offset: 0x8B0A814 VA: 0x8B0A814
	public int GetYear(DateTime time) { }

	// RVA: 0x8B0A940 Offset: 0x8B0A940 VA: 0x8B0A940
	public bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B0A9C0 Offset: 0x8B0A9C0 VA: 0x8B0A9C0
	public DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B0AB1C Offset: 0x8B0AB1C VA: 0x8B0AB1C Slot: 5
	public virtual int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek) { }

	// RVA: 0x8B0AC10 Offset: 0x8B0AC10 VA: 0x8B0AC10
	public int ToFourDigitYear(int year, int twoDigitYearMax) { }

	// RVA: 0x8B0AD90 Offset: 0x8B0AD90 VA: 0x8B0AD90
	private static void .cctor() { }
}
