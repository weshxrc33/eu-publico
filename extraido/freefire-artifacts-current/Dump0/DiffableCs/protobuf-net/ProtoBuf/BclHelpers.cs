// Dll : protobuf-net.dll
// Namespace: ProtoBuf
public static class BclHelpers // TypeDefIndex: 43462
{

	// Fields
	internal static readonly DateTime[] EpochOrigin; // 0x0
	private static readonly DateTime TimestampEpoch; // 0x8

	// Methods

	// RVA: 0x8C14640 Offset: 0x8C14640 VA: 0x8C14640
	public static object GetUninitializedObject(Type type) { }

	// RVA: 0x8C146C8 Offset: 0x8C146C8 VA: 0x8C146C8
	public static void WriteTimeSpan(TimeSpan timeSpan, ProtoWriter dest) { }

	// RVA: 0x8C14734 Offset: 0x8C14734 VA: 0x8C14734
	private static void WriteTimeSpanImpl(TimeSpan timeSpan, ProtoWriter dest, DateTimeKind kind) { }

	// RVA: 0x8C15B9C Offset: 0x8C15B9C VA: 0x8C15B9C
	public static TimeSpan ReadTimeSpan(ProtoReader source) { }

	// RVA: 0x8C16020 Offset: 0x8C16020 VA: 0x8C16020
	public static TimeSpan ReadDuration(ProtoReader source) { }

	// RVA: 0x8C16D70 Offset: 0x8C16D70 VA: 0x8C16D70
	public static void WriteDuration(TimeSpan value, ProtoWriter dest) { }

	// RVA: 0x8C16F08 Offset: 0x8C16F08 VA: 0x8C16F08
	private static void WriteSecondsNanos(long seconds, int nanos, ProtoWriter dest) { }

	// RVA: 0x8C170CC Offset: 0x8C170CC VA: 0x8C170CC
	public static DateTime ReadTimestamp(ProtoReader source) { }

	// RVA: 0x8C17170 Offset: 0x8C17170 VA: 0x8C17170
	public static void WriteTimestamp(DateTime value, ProtoWriter dest) { }

	// RVA: 0x8C16C60 Offset: 0x8C16C60 VA: 0x8C16C60
	private static TimeSpan FromDurationSeconds(long seconds, int nanos) { }

	// RVA: 0x8C16E70 Offset: 0x8C16E70 VA: 0x8C16E70
	private static long ToDurationSeconds(TimeSpan value, out int nanos) { }

	// RVA: 0x8C172FC Offset: 0x8C172FC VA: 0x8C172FC
	public static DateTime ReadDateTime(ProtoReader source) { }

	// RVA: 0x8C17490 Offset: 0x8C17490 VA: 0x8C17490
	public static void WriteDateTime(DateTime value, ProtoWriter dest) { }

	// RVA: 0x8C17828 Offset: 0x8C17828 VA: 0x8C17828
	public static void WriteDateTimeWithKind(DateTime value, ProtoWriter dest) { }

	// RVA: 0x8C174FC Offset: 0x8C174FC VA: 0x8C174FC
	private static void WriteDateTimeImpl(DateTime value, ProtoWriter dest, bool includeKind) { }

	// RVA: 0x8C15CA8 Offset: 0x8C15CA8 VA: 0x8C15CA8
	private static long ReadTimeSpanTicks(ProtoReader source, out DateTimeKind kind) { }

	// RVA: 0x8C178E8 Offset: 0x8C178E8 VA: 0x8C178E8
	public static Decimal ReadDecimal(ProtoReader reader) { }

	// RVA: 0x8C17DA4 Offset: 0x8C17DA4 VA: 0x8C17DA4
	public static void WriteDecimal(Decimal value, ProtoWriter writer) { }

	// RVA: 0x8C18364 Offset: 0x8C18364 VA: 0x8C18364
	public static void WriteGuid(Guid value, ProtoWriter dest) { }

	// RVA: 0x8C188AC Offset: 0x8C188AC VA: 0x8C188AC
	public static Guid ReadGuid(ProtoReader source) { }

	// RVA: 0x8C18A70 Offset: 0x8C18A70 VA: 0x8C18A70
	public static object ReadNetObject(object value, ProtoReader source, int key, Type type, BclHelpers.NetObjectOptions options) { }

	// RVA: 0x8C19830 Offset: 0x8C19830 VA: 0x8C19830
	public static void WriteNetObject(object value, ProtoWriter dest, int key, BclHelpers.NetObjectOptions options) { }

	// RVA: 0x8C1A5B0 Offset: 0x8C1A5B0 VA: 0x8C1A5B0
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
[Flags]
public enum NetObjectOptions // TypeDefIndex: 43461
{

	// Fields
	public byte value__; // 0x0
	public const BclHelpers.NetObjectOptions None = 0;
	public const BclHelpers.NetObjectOptions AsReference = 1;
	public const BclHelpers.NetObjectOptions DynamicType = 2;
	public const BclHelpers.NetObjectOptions UseConstructor = 4;
	public const BclHelpers.NetObjectOptions LateSet = 8;
}
