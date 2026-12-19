// Dll : mscorlib.dll
// Namespace: System
[Obsolete("System.TimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo instead.")]
[Serializable]
public abstract class TimeZone // TypeDefIndex: 40077
{

	// Fields
	private static TimeZone currentTimeZone; // 0x0
	private static object s_InternalSyncObject; // 0x8

	// Properties
	private static object InternalSyncObject { get; }
	public static TimeZone CurrentTimeZone { get; }
	public abstract string StandardName { get; }

	// Methods

	// RVA: 0x8B82F94 Offset: 0x8B82F94 VA: 0x8B82F94
	private static object get_InternalSyncObject() { }

	// RVA: 0x8B8304C Offset: 0x8B8304C VA: 0x8B8304C
	protected void .ctor() { }

	// RVA: 0x8B83054 Offset: 0x8B83054 VA: 0x8B83054
	public static TimeZone get_CurrentTimeZone() { }

	//  Slot: 4
	public abstract string get_StandardName();

	//  Slot: 5
	public abstract TimeSpan GetUtcOffset(DateTime time);

	// RVA: 0x8B83244 Offset: 0x8B83244 VA: 0x8B83244 Slot: 6
	public virtual DateTime ToLocalTime(DateTime time) { }

	//  Slot: 7
	public abstract DaylightTime GetDaylightChanges(int year);

	// RVA: 0x8B833A8 Offset: 0x8B833A8 VA: 0x8B833A8
	internal static TimeSpan CalculateUtcOffset(DateTime time, DaylightTime daylightTimes) { }
}
