// Dll : mscorlib.dll
// Namespace: System.Globalization
[ComVisible(true)]
[Serializable]
public class GregorianCalendar : Calendar // TypeDefIndex: 41251
{

	// Fields
	internal GregorianCalendarTypes m_type; // 0x1C
	internal static readonly int[] DaysToMonth365; // 0x0
	internal static readonly int[] DaysToMonth366; // 0x8
	private static Calendar s_defaultInstance; // 0x10

	// Properties
	[ComVisible(false)]
	public override DateTime MinSupportedDateTime { get; }
	[ComVisible(false)]
	public override DateTime MaxSupportedDateTime { get; }
	internal override int ID { get; }
	public override int[] Eras { get; }
	public override int TwoDigitYearMax { get; }

	// Methods

	[OnDeserialized]
	// RVA: 0x8B07A7C Offset: 0x8B07A7C VA: 0x8B07A7C
	private void OnDeserialized(StreamingContext ctx) { }

	// RVA: 0x8B07B50 Offset: 0x8B07B50 VA: 0x8B07B50 Slot: 5
	public override DateTime get_MinSupportedDateTime() { }

	// RVA: 0x8B07BCC Offset: 0x8B07BCC VA: 0x8B07BCC Slot: 6
	public override DateTime get_MaxSupportedDateTime() { }

	// RVA: 0x8B07C48 Offset: 0x8B07C48 VA: 0x8B07C48
	internal static Calendar GetDefaultInstance() { }

	// RVA: 0x8B07D4C Offset: 0x8B07D4C VA: 0x8B07D4C
	public void .ctor() { }

	// RVA: 0x8B07D84 Offset: 0x8B07D84 VA: 0x8B07D84
	public void .ctor(GregorianCalendarTypes type) { }

	// RVA: 0x8B07EE0 Offset: 0x8B07EE0 VA: 0x8B07EE0 Slot: 7
	internal override int get_ID() { }

	// RVA: 0x8B07EE8 Offset: 0x8B07EE8 VA: 0x8B07EE8 Slot: 32
	internal virtual int GetDatePart(long ticks, int part) { }

	// RVA: 0x8B08110 Offset: 0x8B08110 VA: 0x8B08110
	internal static long GetAbsoluteDate(int year, int month, int day) { }

	// RVA: 0x8B082F8 Offset: 0x8B082F8 VA: 0x8B082F8 Slot: 11
	public override int GetDayOfMonth(DateTime time) { }

	// RVA: 0x8B08394 Offset: 0x8B08394 VA: 0x8B08394 Slot: 12
	public override DayOfWeek GetDayOfWeek(DateTime time) { }

	// RVA: 0x8B08448 Offset: 0x8B08448 VA: 0x8B08448 Slot: 13
	public override int GetDayOfYear(DateTime time) { }

	// RVA: 0x8B084E4 Offset: 0x8B084E4 VA: 0x8B084E4 Slot: 14
	public override int GetDaysInMonth(int year, int month, int era) { }

	// RVA: 0x8B087AC Offset: 0x8B087AC VA: 0x8B087AC Slot: 15
	public override int GetDaysInYear(int year, int era) { }

	// RVA: 0x8B08954 Offset: 0x8B08954 VA: 0x8B08954 Slot: 16
	public override int GetEra(DateTime time) { }

	// RVA: 0x8B0895C Offset: 0x8B0895C VA: 0x8B0895C Slot: 17
	public override int[] get_Eras() { }

	// RVA: 0x8B089C4 Offset: 0x8B089C4 VA: 0x8B089C4 Slot: 18
	public override int GetMonth(DateTime time) { }

	// RVA: 0x8B08A60 Offset: 0x8B08A60 VA: 0x8B08A60 Slot: 19
	public override int GetMonthsInYear(int year, int era) { }

	// RVA: 0x8B08BB8 Offset: 0x8B08BB8 VA: 0x8B08BB8 Slot: 22
	public override int GetYear(DateTime time) { }

	// RVA: 0x8B08C54 Offset: 0x8B08C54 VA: 0x8B08C54 Slot: 24
	public override bool IsLeapYear(int year, int era) { }

	// RVA: 0x8B08E18 Offset: 0x8B08E18 VA: 0x8B08E18 Slot: 25
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	// RVA: 0x8B08EB8 Offset: 0x8B08EB8 VA: 0x8B08EB8 Slot: 26
	internal override bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	// RVA: 0x8B08FC4 Offset: 0x8B08FC4 VA: 0x8B08FC4 Slot: 30
	public override int get_TwoDigitYearMax() { }

	// RVA: 0x8B09074 Offset: 0x8B09074 VA: 0x8B09074 Slot: 31
	public override int ToFourDigitYear(int year) { }

	// RVA: 0x8B0919C Offset: 0x8B0919C VA: 0x8B0919C
	private static void .cctor() { }
}
