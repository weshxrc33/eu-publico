// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class Impl // TypeDefIndex: 44259
{

	// Fields
	private static readonly string LogString; // 0x0
	private static readonly string SetKeyValueString; // 0x8
	private static readonly string SetUserIdentifierString; // 0x10
	private static readonly string LogExceptionString; // 0x18
	private static readonly string LogExceptionAsFatalString; // 0x20
	private static readonly string IsCrashlyticsCollectionEnabledString; // 0x28
	private static readonly string SetCrashlyticsCollectionEnabledString; // 0x30

	// Methods

	// RVA: 0x782F4AC Offset: 0x782F4AC VA: 0x782F4AC
	public static Impl Make() { }

	// RVA: 0x78301CC Offset: 0x78301CC VA: 0x78301CC Slot: 4
	public virtual bool IsSDKInitialized() { }

	// RVA: 0x78301D4 Offset: 0x78301D4 VA: 0x78301D4 Slot: 5
	public virtual void Log(string message) { }

	// RVA: 0x783027C Offset: 0x783027C VA: 0x783027C Slot: 6
	public virtual void SetCustomKey(string key, string value) { }

	// RVA: 0x783032C Offset: 0x783032C VA: 0x783032C Slot: 7
	public virtual void SetUserId(string identifier) { }

	// RVA: 0x78303D4 Offset: 0x78303D4 VA: 0x78303D4 Slot: 8
	public virtual void LogException(Exception exception) { }

	// RVA: 0x783047C Offset: 0x783047C VA: 0x783047C Slot: 9
	public virtual void LogExceptionAsFatal(Exception exception) { }

	// RVA: 0x7830524 Offset: 0x7830524 VA: 0x7830524 Slot: 10
	public virtual bool IsCrashlyticsCollectionEnabled() { }

	// RVA: 0x78305F4 Offset: 0x78305F4 VA: 0x78305F4 Slot: 11
	public virtual void SetCrashlyticsCollectionEnabled(bool enabled) { }

	// RVA: 0x78301C4 Offset: 0x78301C4 VA: 0x78301C4
	public void .ctor() { }

	// RVA: 0x78306D0 Offset: 0x78306D0 VA: 0x78306D0
	private static void .cctor() { }
}
