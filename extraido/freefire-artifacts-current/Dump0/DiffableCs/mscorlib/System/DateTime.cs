// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct DateTime : IComparable, IFormattable, IConvertible, IComparable<DateTime>, IEquatable<DateTime>, ISerializable, ISpanFormattable // TypeDefIndex: 39967
{

	// Fields
	private const long TicksPerMillisecond = 10000;
	private const long TicksPerSecond = 10000000;
	private const long TicksPerMinute = 600000000;
	private const long TicksPerHour = 36000000000;
	private const long TicksPerDay = 864000000000;
	private const int MillisPerSecond = 1000;
	private const int MillisPerMinute = 60000;
	private const int MillisPerHour = 3600000;
	private const int MillisPerDay = 86400000;
	private const int DaysPerYear = 365;
	private const int DaysPer4Years = 1461;
	private const int DaysPer100Years = 36524;
	private const int DaysPer400Years = 146097;
	private const int DaysTo1601 = 584388;
	private const int DaysTo1899 = 693593;
	internal const int DaysTo1970 = 719162;
	private const int DaysTo10000 = 3652059;
	internal const long MinTicks = 0;
	internal const long MaxTicks = 3155378975999999999;
	private const long MaxMillis = 315537897600000;
	internal const long UnixEpochTicks = 621355968000000000;
	private const long FileTimeOffset = 504911232000000000;
	private const long DoubleDateOffset = 599264352000000000;
	private const long OADateMinAsTicks = 31241376000000000;
	private const double OADateMinAsDouble = -657435;
	private const double OADateMaxAsDouble = 2958466;
	private const int DatePartYear = 0;
	private const int DatePartDayOfYear = 1;
	private const int DatePartMonth = 2;
	private const int DatePartDay = 3;
	private static readonly int[] s_daysToMonth365; // 0x0
	private static readonly int[] s_daysToMonth366; // 0x8
	public static readonly DateTime MinValue; // 0x10
	public static readonly DateTime MaxValue; // 0x18
	public static readonly DateTime UnixEpoch; // 0x20
	private const ulong TicksMask = 4611686018427387903;
	private const ulong FlagsMask = 13835058055282163712;
	private const ulong LocalMask = 9223372036854775808;
	private const long TicksCeiling = 4611686018427387904;
	private const ulong KindUnspecified = 0;
	private const ulong KindUtc = 4611686018427387904;
	private const ulong KindLocal = 9223372036854775808;
	private const ulong KindLocalAmbiguousDst = 13835058055282163712;
	private const int KindShift = 62;
	private const string TicksField = "ticks";
	private const string DateDataField = "dateData";
	private readonly ulong _dateData; // 0x0

	// Properties
	internal long InternalTicks { get; }
	private ulong InternalKind { get; }
	public DateTime Date { get; }
	public int Day { get; }
	public DayOfWeek DayOfWeek { get; }
	public int DayOfYear { get; }
	public int Hour { get; }
	public DateTimeKind Kind { get; }
	public int Millisecond { get; }
	public int Minute { get; }
	public int Month { get; }
	public static DateTime Now { get; }
	public int Second { get; }
	public long Ticks { get; }
	public TimeSpan TimeOfDay { get; }
	public static DateTime Today { get; }
	public int Year { get; }
	public static DateTime UtcNow { get; }

	// Methods

	// RVA: 0x8B386C4 Offset: 0x8B386C4 VA: 0x8B386C4
	public void .ctor(long ticks) { }

	// RVA: 0x8B387D4 Offset: 0x8B387D4 VA: 0x8B387D4
	private void .ctor(ulong dateData) { }

	// RVA: 0x8B37710 Offset: 0x8B37710 VA: 0x8B37710
	public void .ctor(long ticks, DateTimeKind kind) { }

	// RVA: 0x8B37808 Offset: 0x8B37808 VA: 0x8B37808
	internal void .ctor(long ticks, DateTimeKind kind, bool isAmbiguousDst) { }

	// RVA: 0x8B38888 Offset: 0x8B38888 VA: 0x8B38888
	public void .ctor(int year, int month, int day) { }

	// RVA: 0x8B38B4C Offset: 0x8B38B4C VA: 0x8B38B4C
	public void .ctor(int year, int month, int day, int hour, int minute, int second) { }

	// RVA: 0x8B38D94 Offset: 0x8B38D94 VA: 0x8B38D94
	public void .ctor(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind) { }

	// RVA: 0x8B38EC0 Offset: 0x8B38EC0 VA: 0x8B38EC0
	public void .ctor(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	// RVA: 0x8B390A8 Offset: 0x8B390A8 VA: 0x8B390A8
	public void .ctor(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind) { }

	// RVA: 0x8B39304 Offset: 0x8B39304 VA: 0x8B39304
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B39610 Offset: 0x8B39610 VA: 0x8B39610
	internal long get_InternalTicks() { }

	// RVA: 0x8B39630 Offset: 0x8B39630 VA: 0x8B39630
	private ulong get_InternalKind() { }

	// RVA: 0x8B39648 Offset: 0x8B39648 VA: 0x8B39648
	public DateTime Add(TimeSpan value) { }

	// RVA: 0x8B39868 Offset: 0x8B39868 VA: 0x8B39868
	private DateTime Add(double value, int scale) { }

	// RVA: 0x8B399A4 Offset: 0x8B399A4 VA: 0x8B399A4
	public DateTime AddDays(double value) { }

	// RVA: 0x8B39A94 Offset: 0x8B39A94 VA: 0x8B39A94
	public DateTime AddHours(double value) { }

	// RVA: 0x8B39B84 Offset: 0x8B39B84 VA: 0x8B39B84
	public DateTime AddMilliseconds(double value) { }

	// RVA: 0x8B39C6C Offset: 0x8B39C6C VA: 0x8B39C6C
	public DateTime AddMinutes(double value) { }

	// RVA: 0x8B39D54 Offset: 0x8B39D54 VA: 0x8B39D54
	public DateTime AddMonths(int months) { }

	// RVA: 0x8B3A32C Offset: 0x8B3A32C VA: 0x8B3A32C
	public DateTime AddSeconds(double value) { }

	// RVA: 0x8B396D4 Offset: 0x8B396D4 VA: 0x8B396D4
	public DateTime AddTicks(long value) { }

	// RVA: 0x8B3A41C Offset: 0x8B3A41C VA: 0x8B3A41C
	public DateTime AddYears(int value) { }

	// RVA: 0x8B3A500 Offset: 0x8B3A500 VA: 0x8B3A500
	public static int Compare(DateTime t1, DateTime t2) { }

	// RVA: 0x8B3A574 Offset: 0x8B3A574 VA: 0x8B3A574 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0x8B3A6BC Offset: 0x8B3A6BC VA: 0x8B3A6BC Slot: 23
	public int CompareTo(DateTime value) { }

	// RVA: 0x8B3890C Offset: 0x8B3890C VA: 0x8B3890C
	private static long DateToTicks(int year, int month, int day) { }

	// RVA: 0x8B38C04 Offset: 0x8B38C04 VA: 0x8B38C04
	private static long TimeToTicks(int hour, int minute, int second) { }

	// RVA: 0x8B3A1D0 Offset: 0x8B3A1D0 VA: 0x8B3A1D0
	public static int DaysInMonth(int year, int month) { }

	// RVA: 0x8B3A930 Offset: 0x8B3A930 VA: 0x8B3A930 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x8B3AAB8 Offset: 0x8B3AAB8 VA: 0x8B3AAB8 Slot: 24
	public bool Equals(DateTime value) { }

	// RVA: 0x8B3AB98 Offset: 0x8B3AB98 VA: 0x8B3AB98
	public static DateTime FromBinary(long dateData) { }

	// RVA: 0x8B3AE60 Offset: 0x8B3AE60 VA: 0x8B3AE60
	internal static DateTime FromBinaryRaw(long dateData) { }

	// RVA: 0x8B3AEE8 Offset: 0x8B3AEE8 VA: 0x8B3AEE8
	public static DateTime FromFileTime(long fileTime) { }

	// RVA: 0x8B3B034 Offset: 0x8B3B034 VA: 0x8B3B034
	public static DateTime FromFileTimeUtc(long fileTime) { }

	// RVA: 0x8B3B150 Offset: 0x8B3B150 VA: 0x8B3B150 Slot: 25
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B3B254 Offset: 0x8B3B254 VA: 0x8B3B254
	public static DateTime SpecifyKind(DateTime value, DateTimeKind kind) { }

	// RVA: 0x8B3B2D4 Offset: 0x8B3B2D4 VA: 0x8B3B2D4
	public long ToBinary() { }

	// RVA: 0x8B3B484 Offset: 0x8B3B484 VA: 0x8B3B484
	public DateTime get_Date() { }

	// RVA: 0x8B3B5AC Offset: 0x8B3B5AC VA: 0x8B3B5AC
	private int GetDatePart(int part) { }

	// RVA: 0x8B39FA4 Offset: 0x8B39FA4 VA: 0x8B39FA4
	internal void GetDatePart(out int year, out int month, out int day) { }

	// RVA: 0x8B3B7DC Offset: 0x8B3B7DC VA: 0x8B3B7DC
	public int get_Day() { }

	// RVA: 0x8B3B8EC Offset: 0x8B3B8EC VA: 0x8B3B8EC
	public DayOfWeek get_DayOfWeek() { }

	// RVA: 0x8B3BA1C Offset: 0x8B3BA1C VA: 0x8B3BA1C
	public int get_DayOfYear() { }

	// RVA: 0x8B3BBA8 Offset: 0x8B3BBA8 VA: 0x8B3BBA8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B3BC78 Offset: 0x8B3BC78 VA: 0x8B3BC78
	public int get_Hour() { }

	// RVA: 0x8B3BDA0 Offset: 0x8B3BDA0 VA: 0x8B3BDA0
	internal bool IsAmbiguousDaylightSavingTime() { }

	// RVA: 0x8B3760C Offset: 0x8B3760C VA: 0x8B3760C
	public DateTimeKind get_Kind() { }

	// RVA: 0x8B3BEF4 Offset: 0x8B3BEF4 VA: 0x8B3BEF4
	public int get_Millisecond() { }

	// RVA: 0x8B3C024 Offset: 0x8B3C024 VA: 0x8B3C024
	public int get_Minute() { }

	// RVA: 0x8B3C14C Offset: 0x8B3C14C VA: 0x8B3C14C
	public int get_Month() { }

	// RVA: 0x8B3C25C Offset: 0x8B3C25C VA: 0x8B3C25C
	public static DateTime get_Now() { }

	// RVA: 0x8B3C4A4 Offset: 0x8B3C4A4 VA: 0x8B3C4A4
	public int get_Second() { }

	// RVA: 0x8B37688 Offset: 0x8B37688 VA: 0x8B37688
	public long get_Ticks() { }

	// RVA: 0x8B3C654 Offset: 0x8B3C654 VA: 0x8B3C654
	public TimeSpan get_TimeOfDay() { }

	// RVA: 0x8B3C76C Offset: 0x8B3C76C VA: 0x8B3C76C
	public static DateTime get_Today() { }

	// RVA: 0x8B37044 Offset: 0x8B37044 VA: 0x8B37044
	public int get_Year() { }

	// RVA: 0x8B3A864 Offset: 0x8B3A864 VA: 0x8B3A864
	public static bool IsLeapYear(int year) { }

	// RVA: 0x8B3C868 Offset: 0x8B3C868 VA: 0x8B3C868
	public static DateTime Parse(string s) { }

	// RVA: 0x8B3CA78 Offset: 0x8B3CA78 VA: 0x8B3CA78
	public static DateTime Parse(string s, IFormatProvider provider) { }

	// RVA: 0x8B3CBA4 Offset: 0x8B3CBA4 VA: 0x8B3CBA4
	public static DateTime ParseExact(string s, string format, IFormatProvider provider) { }

	// RVA: 0x8B3CE3C Offset: 0x8B3CE3C VA: 0x8B3CE3C
	public TimeSpan Subtract(DateTime value) { }

	// RVA: 0x8B3CF1C Offset: 0x8B3CF1C VA: 0x8B3CF1C
	public long ToFileTime() { }

	// RVA: 0x8B3D078 Offset: 0x8B3D078 VA: 0x8B3D078
	public long ToFileTimeUtc() { }

	// RVA: 0x8B3B0C8 Offset: 0x8B3B0C8 VA: 0x8B3B0C8
	public DateTime ToLocalTime() { }

	// RVA: 0x8B3D218 Offset: 0x8B3D218 VA: 0x8B3D218
	internal DateTime ToLocalTime(bool throwOnOverflow) { }

	// RVA: 0x8B3D508 Offset: 0x8B3D508 VA: 0x8B3D508
	public string ToLongTimeString() { }

	// RVA: 0x8B3D68C Offset: 0x8B3D68C VA: 0x8B3D68C
	public string ToShortDateString() { }

	// RVA: 0x8B3D78C Offset: 0x8B3D78C VA: 0x8B3D78C Slot: 3
	public override string ToString() { }

	// RVA: 0x8B3D934 Offset: 0x8B3D934 VA: 0x8B3D934
	public string ToString(string format) { }

	// RVA: 0x8B3DAE4 Offset: 0x8B3DAE4 VA: 0x8B3DAE4 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8B3DC94 Offset: 0x8B3DC94 VA: 0x8B3DC94 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8B3DE5C Offset: 0x8B3DE5C VA: 0x8B3DE5C Slot: 26
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider) { }

	// RVA: 0x8B3D00C Offset: 0x8B3D00C VA: 0x8B3D00C
	public DateTime ToUniversalTime() { }

	// RVA: 0x8B3E1C8 Offset: 0x8B3E1C8 VA: 0x8B3E1C8
	public static bool TryParse(string s, out DateTime result) { }

	// RVA: 0x8B3E3E8 Offset: 0x8B3E3E8 VA: 0x8B3E3E8
	public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result) { }

	// RVA: 0x8B3E55C Offset: 0x8B3E55C VA: 0x8B3E55C
	public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result) { }

	// RVA: 0x8B3E830 Offset: 0x8B3E830 VA: 0x8B3E830
	public static DateTime op_Addition(DateTime d, TimeSpan t) { }

	// RVA: 0x8B371D4 Offset: 0x8B371D4 VA: 0x8B371D4
	public static DateTime op_Subtraction(DateTime d, TimeSpan t) { }

	// RVA: 0x8B3E934 Offset: 0x8B3E934 VA: 0x8B3E934
	public static TimeSpan op_Subtraction(DateTime d1, DateTime d2) { }

	// RVA: 0x8B3E9A0 Offset: 0x8B3E9A0 VA: 0x8B3E9A0
	public static bool op_Equality(DateTime d1, DateTime d2) { }

	// RVA: 0x8B3EA0C Offset: 0x8B3EA0C VA: 0x8B3EA0C
	public static bool op_Inequality(DateTime d1, DateTime d2) { }

	// RVA: 0x8B37374 Offset: 0x8B37374 VA: 0x8B37374
	public static bool op_LessThan(DateTime t1, DateTime t2) { }

	// RVA: 0x8B3EA78 Offset: 0x8B3EA78 VA: 0x8B3EA78
	public static bool op_LessThanOrEqual(DateTime t1, DateTime t2) { }

	// RVA: 0x8B37304 Offset: 0x8B37304 VA: 0x8B37304
	public static bool op_GreaterThan(DateTime t1, DateTime t2) { }

	// RVA: 0x8B373E4 Offset: 0x8B373E4 VA: 0x8B373E4
	public static bool op_GreaterThanOrEqual(DateTime t1, DateTime t2) { }

	// RVA: 0x8B3EAE8 Offset: 0x8B3EAE8 VA: 0x8B3EAE8 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0x8B3EAF8 Offset: 0x8B3EAF8 VA: 0x8B3EAF8 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8B3EC08 Offset: 0x8B3EC08 VA: 0x8B3EC08 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8B3ED18 Offset: 0x8B3ED18 VA: 0x8B3ED18 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8B3EE28 Offset: 0x8B3EE28 VA: 0x8B3EE28 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8B3EF38 Offset: 0x8B3EF38 VA: 0x8B3EF38 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8B3F048 Offset: 0x8B3F048 VA: 0x8B3F048 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8B3F158 Offset: 0x8B3F158 VA: 0x8B3F158 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8B3F268 Offset: 0x8B3F268 VA: 0x8B3F268 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8B3F378 Offset: 0x8B3F378 VA: 0x8B3F378 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8B3F488 Offset: 0x8B3F488 VA: 0x8B3F488 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8B3F598 Offset: 0x8B3F598 VA: 0x8B3F598 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8B3F6A8 Offset: 0x8B3F6A8 VA: 0x8B3F6A8 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8B3F7B8 Offset: 0x8B3F7B8 VA: 0x8B3F7B8 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8B3F8C8 Offset: 0x8B3F8C8 VA: 0x8B3F8C8 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8B3F8D8 Offset: 0x8B3F8D8 VA: 0x8B3F8D8 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x8B3FA48 Offset: 0x8B3FA48 VA: 0x8B3FA48
	internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result) { }

	// RVA: 0x8B3C43C Offset: 0x8B3C43C VA: 0x8B3C43C
	public static DateTime get_UtcNow() { }

	// RVA: 0x8B3FC88 Offset: 0x8B3FC88 VA: 0x8B3FC88
	internal static long GetSystemTimeAsFileTime() { }

	// RVA: 0x8B3FC8C Offset: 0x8B3FC8C VA: 0x8B3FC8C
	internal long ToBinaryRaw() { }

	// RVA: 0x8B3FC9C Offset: 0x8B3FC9C VA: 0x8B3FC9C
	private static void .cctor() { }
}
