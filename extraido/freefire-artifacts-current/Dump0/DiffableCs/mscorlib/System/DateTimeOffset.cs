// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[Serializable]
public struct DateTimeOffset : IComparable, IFormattable, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>, ISerializable, IDeserializationCallback, ISpanFormattable // TypeDefIndex: 39969
{

	// Fields
	internal const long MaxOffset = 504000000000;
	internal const long MinOffset = -504000000000;
	private const long UnixEpochSeconds = 62135596800;
	private const long UnixEpochMilliseconds = 62135596800000;
	internal const long UnixMinSeconds = -62135596800;
	internal const long UnixMaxSeconds = 253402300799;
	public static readonly DateTimeOffset MinValue; // 0x0
	public static readonly DateTimeOffset MaxValue; // 0x10
	public static readonly DateTimeOffset UnixEpoch; // 0x20
	private readonly DateTime _dateTime; // 0x0
	private readonly short _offsetMinutes; // 0x8

	// Properties
	public static DateTimeOffset UtcNow { get; }
	public DateTime UtcDateTime { get; }
	public DateTime LocalDateTime { get; }
	private DateTime ClockDateTime { get; }
	public int DayOfYear { get; }
	public TimeSpan Offset { get; }
	public int Year { get; }

	// Methods

	// RVA: 0x8B3FDB0 Offset: 0x8B3FDB0 VA: 0x8B3FDB0
	public void .ctor(long ticks, TimeSpan offset) { }

	// RVA: 0x8B40218 Offset: 0x8B40218 VA: 0x8B40218
	public void .ctor(DateTime dateTime) { }

	// RVA: 0x8B403A4 Offset: 0x8B403A4 VA: 0x8B403A4
	public void .ctor(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x8B40660 Offset: 0x8B40660 VA: 0x8B40660
	public static DateTimeOffset get_UtcNow() { }

	// RVA: 0x8B40738 Offset: 0x8B40738 VA: 0x8B40738
	public DateTime get_UtcDateTime() { }

	// RVA: 0x8B40878 Offset: 0x8B40878 VA: 0x8B40878
	public DateTime get_LocalDateTime() { }

	// RVA: 0x8B40998 Offset: 0x8B40998 VA: 0x8B40998
	private DateTime get_ClockDateTime() { }

	// RVA: 0x8B40B3C Offset: 0x8B40B3C VA: 0x8B40B3C
	public int get_DayOfYear() { }

	// RVA: 0x8B40AFC Offset: 0x8B40AFC VA: 0x8B40AFC
	public TimeSpan get_Offset() { }

	// RVA: 0x8B40D0C Offset: 0x8B40D0C VA: 0x8B40D0C
	public int get_Year() { }

	// RVA: 0x8B40EA4 Offset: 0x8B40EA4 VA: 0x8B40EA4
	public DateTimeOffset AddHours(double hours) { }

	// RVA: 0x8B41010 Offset: 0x8B41010 VA: 0x8B41010
	public DateTimeOffset AddTicks(long ticks) { }

	// RVA: 0x8B41124 Offset: 0x8B41124 VA: 0x8B41124 Slot: 4
	private int System.IComparable.CompareTo(object obj) { }

	// RVA: 0x8B41338 Offset: 0x8B41338 VA: 0x8B41338 Slot: 6
	public int CompareTo(DateTimeOffset other) { }

	// RVA: 0x8B414C8 Offset: 0x8B414C8 VA: 0x8B414C8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8B41624 Offset: 0x8B41624 VA: 0x8B41624 Slot: 7
	public bool Equals(DateTimeOffset other) { }

	// RVA: 0x8B41728 Offset: 0x8B41728 VA: 0x8B41728
	public static DateTimeOffset FromFileTime(long fileTime) { }

	// RVA: 0x8B417A8 Offset: 0x8B417A8 VA: 0x8B417A8
	public static DateTimeOffset FromUnixTimeSeconds(long seconds) { }

	// RVA: 0x8B4191C Offset: 0x8B4191C VA: 0x8B4191C
	public static DateTimeOffset FromUnixTimeMilliseconds(long milliseconds) { }

	// RVA: 0x8B41A90 Offset: 0x8B41A90 VA: 0x8B41A90 Slot: 9
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8B41C28 Offset: 0x8B41C28 VA: 0x8B41C28 Slot: 8
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B41D04 Offset: 0x8B41D04 VA: 0x8B41D04
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B41ECC Offset: 0x8B41ECC VA: 0x8B41ECC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8B41FF4 Offset: 0x8B41FF4 VA: 0x8B41FF4
	public DateTimeOffset ToLocalTime() { }

	// RVA: 0x8B4207C Offset: 0x8B4207C VA: 0x8B4207C
	internal DateTimeOffset ToLocalTime(bool throwOnOverflow) { }

	// RVA: 0x8B421F4 Offset: 0x8B421F4 VA: 0x8B421F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x8B425D4 Offset: 0x8B425D4 VA: 0x8B425D4 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8B426B4 Offset: 0x8B426B4 VA: 0x8B426B4 Slot: 10
	public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider formatProvider) { }

	// RVA: 0x8B3FF14 Offset: 0x8B3FF14 VA: 0x8B3FF14
	private static short ValidateOffset(TimeSpan offset) { }

	// RVA: 0x8B400A0 Offset: 0x8B400A0 VA: 0x8B400A0
	private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset) { }

	// RVA: 0x8B429E8 Offset: 0x8B429E8 VA: 0x8B429E8
	public static DateTimeOffset op_Implicit(DateTime dateTime) { }

	// RVA: 0x8B42A14 Offset: 0x8B42A14 VA: 0x8B42A14
	public static bool op_Equality(DateTimeOffset left, DateTimeOffset right) { }

	// RVA: 0x8B42B10 Offset: 0x8B42B10 VA: 0x8B42B10
	private static void .cctor() { }
}
