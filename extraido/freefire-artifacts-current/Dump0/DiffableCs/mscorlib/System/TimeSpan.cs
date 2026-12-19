// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct TimeSpan : IComparable, IComparable<TimeSpan>, IEquatable<TimeSpan>, IFormattable, ISpanFormattable // TypeDefIndex: 40076
{

	// Fields
	public const long TicksPerMillisecond = 10000;
	private const double MillisecondsPerTick = 0.0001;
	public const long TicksPerSecond = 10000000;
	private const double SecondsPerTick = 0.0000001;
	public const long TicksPerMinute = 600000000;
	private const double MinutesPerTick = 0.0000000016666666666666667;
	public const long TicksPerHour = 36000000000;
	private const double HoursPerTick = 0.000000000027777777777777777;
	public const long TicksPerDay = 864000000000;
	private const double DaysPerTick = 0.0000000000011574074074074074;
	private const int MillisPerSecond = 1000;
	private const int MillisPerMinute = 60000;
	private const int MillisPerHour = 3600000;
	private const int MillisPerDay = 86400000;
	internal const long MaxSeconds = 922337203685;
	internal const long MinSeconds = -922337203685;
	internal const long MaxMilliSeconds = 922337203685477;
	internal const long MinMilliSeconds = -922337203685477;
	internal const long TicksPerTenthSecond = 1000000;
	public static readonly TimeSpan Zero; // 0x0
	public static readonly TimeSpan MaxValue; // 0x8
	public static readonly TimeSpan MinValue; // 0x10
	internal readonly long _ticks; // 0x0

	// Properties
	public long Ticks { get; }
	public int Days { get; }
	public int Hours { get; }
	public int Minutes { get; }
	public int Seconds { get; }
	public double TotalDays { get; }
	public double TotalHours { get; }
	public double TotalMilliseconds { get; }
	public double TotalMinutes { get; }
	public double TotalSeconds { get; }

	// Methods

	// RVA: 0x8B81884 Offset: 0x8B81884 VA: 0x8B81884
	public void .ctor(long ticks) { }

	// RVA: 0x8B81894 Offset: 0x8B81894 VA: 0x8B81894
	public void .ctor(int hours, int minutes, int seconds) { }

	// RVA: 0x8B81A40 Offset: 0x8B81A40 VA: 0x8B81A40
	public void .ctor(int days, int hours, int minutes, int seconds, int milliseconds) { }

	// RVA: 0x8B81B08 Offset: 0x8B81B08 VA: 0x8B81B08
	public long get_Ticks() { }

	// RVA: 0x8B81B18 Offset: 0x8B81B18 VA: 0x8B81B18
	public int get_Days() { }

	// RVA: 0x8B81B70 Offset: 0x8B81B70 VA: 0x8B81B70
	public int get_Hours() { }

	// RVA: 0x8B81BF8 Offset: 0x8B81BF8 VA: 0x8B81BF8
	public int get_Minutes() { }

	// RVA: 0x8B81C88 Offset: 0x8B81C88 VA: 0x8B81C88
	public int get_Seconds() { }

	// RVA: 0x8B81D20 Offset: 0x8B81D20 VA: 0x8B81D20
	public double get_TotalDays() { }

	// RVA: 0x8B81D50 Offset: 0x8B81D50 VA: 0x8B81D50
	public double get_TotalHours() { }

	// RVA: 0x8B81D80 Offset: 0x8B81D80 VA: 0x8B81D80
	public double get_TotalMilliseconds() { }

	// RVA: 0x8B81DF0 Offset: 0x8B81DF0 VA: 0x8B81DF0
	public double get_TotalMinutes() { }

	// RVA: 0x8B81E20 Offset: 0x8B81E20 VA: 0x8B81E20
	public double get_TotalSeconds() { }

	// RVA: 0x8B81E50 Offset: 0x8B81E50 VA: 0x8B81E50
	public TimeSpan Add(TimeSpan ts) { }

	// RVA: 0x8B81F28 Offset: 0x8B81F28 VA: 0x8B81F28 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B82024 Offset: 0x8B82024 VA: 0x8B82024 Slot: 5
	public int CompareTo(TimeSpan value) { }

	// RVA: 0x8B8204C Offset: 0x8B8204C VA: 0x8B8204C
	public static TimeSpan FromDays(double value) { }

	// RVA: 0x8B821AC Offset: 0x8B821AC VA: 0x8B821AC Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B822FC Offset: 0x8B822FC VA: 0x8B822FC Slot: 6
	public bool Equals(TimeSpan obj) { }

	// RVA: 0x8B8231C Offset: 0x8B8231C VA: 0x8B8231C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B82334 Offset: 0x8B82334 VA: 0x8B82334
	public static TimeSpan FromHours(double value) { }

	// RVA: 0x8B820B4 Offset: 0x8B820B4 VA: 0x8B820B4
	private static TimeSpan Interval(double value, int scale) { }

	// RVA: 0x8B8239C Offset: 0x8B8239C VA: 0x8B8239C
	public static TimeSpan FromMilliseconds(double value) { }

	// RVA: 0x8B82424 Offset: 0x8B82424 VA: 0x8B82424
	public static TimeSpan FromMinutes(double value) { }

	// RVA: 0x8B824AC Offset: 0x8B824AC VA: 0x8B824AC
	public TimeSpan Negate() { }

	// RVA: 0x8B82590 Offset: 0x8B82590 VA: 0x8B82590
	public static TimeSpan FromSeconds(double value) { }

	// RVA: 0x8B82618 Offset: 0x8B82618 VA: 0x8B82618
	public TimeSpan Subtract(TimeSpan ts) { }

	// RVA: 0x8B826F0 Offset: 0x8B826F0 VA: 0x8B826F0
	public static TimeSpan FromTicks(long value) { }

	// RVA: 0x8B81998 Offset: 0x8B81998 VA: 0x8B81998
	internal static long TimeToTicks(int hour, int minute, int second) { }

	// RVA: 0x8B826F4 Offset: 0x8B826F4 VA: 0x8B826F4
	public static TimeSpan Parse(string s) { }

	// RVA: 0x8B82770 Offset: 0x8B82770 VA: 0x8B82770
	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, out TimeSpan result) { }

	// RVA: 0x8B82848 Offset: 0x8B82848 VA: 0x8B82848 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B82928 Offset: 0x8B82928 VA: 0x8B82928
	public string ToString(string format) { }

	// RVA: 0x8B82A10 Offset: 0x8B82A10 VA: 0x8B82A10 Slot: 7
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8B82B10 Offset: 0x8B82B10 VA: 0x8B82B10 Slot: 8
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

	// RVA: 0x8B82C70 Offset: 0x8B82C70 VA: 0x8B82C70
	public static TimeSpan op_UnaryNegation(TimeSpan t) { }

	// RVA: 0x8B82D44 Offset: 0x8B82D44 VA: 0x8B82D44
	public static TimeSpan op_Subtraction(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82E1C Offset: 0x8B82E1C VA: 0x8B82E1C
	public static TimeSpan op_Addition(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82EF0 Offset: 0x8B82EF0 VA: 0x8B82EF0
	public static bool op_Equality(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82EFC Offset: 0x8B82EFC VA: 0x8B82EFC
	public static bool op_Inequality(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82F08 Offset: 0x8B82F08 VA: 0x8B82F08
	public static bool op_LessThan(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82F14 Offset: 0x8B82F14 VA: 0x8B82F14
	public static bool op_LessThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82F20 Offset: 0x8B82F20 VA: 0x8B82F20
	public static bool op_GreaterThan(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82F2C Offset: 0x8B82F2C VA: 0x8B82F2C
	public static bool op_GreaterThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	// RVA: 0x8B82F38 Offset: 0x8B82F38 VA: 0x8B82F38
	private static void .cctor() { }
}
