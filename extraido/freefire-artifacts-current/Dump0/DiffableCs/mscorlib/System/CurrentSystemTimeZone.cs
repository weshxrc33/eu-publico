// Dll : mscorlib.dll
// Namespace: System
[Obsolete("System.CurrentSystemTimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo.Local instead.")]
[Serializable]
internal class CurrentSystemTimeZone : TimeZone // TypeDefIndex: 39965
{

	// Fields
	private long m_ticksOffset; // 0x10
	private string m_standardName; // 0x18
	private string m_daylightName; // 0x20
	private readonly Hashtable m_CachedDaylightChanges; // 0x28

	// Properties
	public override string StandardName { get; }

	// Methods

	// RVA: 0x8B36A00 Offset: 0x8B36A00 VA: 0x8B36A00
	internal void .ctor() { }

	// RVA: 0x8B36B14 Offset: 0x8B36B14 VA: 0x8B36B14 Slot: 4
	public override string get_StandardName() { }

	// RVA: 0x8B36B1C Offset: 0x8B36B1C VA: 0x8B36B1C
	internal long GetUtcOffsetFromUniversalTime(DateTime time, ref bool isAmbiguousLocalDst) { }

	// RVA: 0x8B37454 Offset: 0x8B37454 VA: 0x8B37454 Slot: 6
	public override DateTime ToLocalTime(DateTime time) { }

	// RVA: 0x8B378A4 Offset: 0x8B378A4 VA: 0x8B378A4 Slot: 7
	public override DaylightTime GetDaylightChanges(int year) { }

	// RVA: 0x8B37BB0 Offset: 0x8B37BB0 VA: 0x8B37BB0
	private static DaylightTime CreateDaylightChanges(int year) { }

	// RVA: 0x8B37EAC Offset: 0x8B37EAC VA: 0x8B37EAC Slot: 5
	public override TimeSpan GetUtcOffset(DateTime time) { }

	// RVA: 0x8B38034 Offset: 0x8B38034 VA: 0x8B38034
	public static bool GetTimeZoneData(int year, out long[] data, out string[] names, out bool daylight_inverted) { }

	// RVA: 0x8B37978 Offset: 0x8B37978 VA: 0x8B37978
	private DaylightTime GetCachedDaylightChanges(int year) { }
}
