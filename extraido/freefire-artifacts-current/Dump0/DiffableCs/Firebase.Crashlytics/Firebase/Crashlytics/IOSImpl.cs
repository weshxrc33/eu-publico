// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class IOSImpl : Impl // TypeDefIndex: 44266
{

	// Methods

	// RVA: 0x78316F0 Offset: 0x78316F0 VA: 0x78316F0
	private static extern bool CLUIsInitialized() { }

	// RVA: 0x783170C Offset: 0x783170C VA: 0x783170C
	private static extern void CLULog(string msg) { }

	// RVA: 0x7831734 Offset: 0x7831734 VA: 0x7831734
	private static extern void CLUSetKeyValue(string key, string value) { }

	// RVA: 0x783177C Offset: 0x783177C VA: 0x783177C
	private static extern void CLUSetInternalKeyValue(string key, string value) { }

	// RVA: 0x78317C4 Offset: 0x78317C4 VA: 0x78317C4
	private static extern void CLUSetUserIdentifier(string identifier) { }

	// RVA: 0x78317EC Offset: 0x78317EC VA: 0x78317EC
	private static extern void CLUSetDevelopmentPlatform(string name, string version) { }

	// RVA: 0x7831834 Offset: 0x7831834 VA: 0x7831834
	private static extern void CLURecordCustomException(string name, string reason, Frame[] frames, int frameCount, bool isOnDemand) { }

	// RVA: 0x78319B8 Offset: 0x78319B8 VA: 0x78319B8
	private static extern bool CLUIsCrashlyticsCollectionEnabled() { }

	// RVA: 0x78319D4 Offset: 0x78319D4 VA: 0x78319D4
	private static extern void CLUSetCrashlyticsCollectionEnabled(bool enabled) { }

	// RVA: 0x782FFF4 Offset: 0x782FFF4 VA: 0x782FFF4
	public void .ctor() { }

	// RVA: 0x78319D8 Offset: 0x78319D8 VA: 0x78319D8 Slot: 4
	public override bool IsSDKInitialized() { }

	// RVA: 0x78319F4 Offset: 0x78319F4 VA: 0x78319F4 Slot: 5
	public override void Log(string message) { }

	// RVA: 0x7831A20 Offset: 0x7831A20 VA: 0x7831A20 Slot: 6
	public override void SetCustomKey(string key, string value) { }

	// RVA: 0x7831A6C Offset: 0x7831A6C VA: 0x7831A6C Slot: 7
	public override void SetUserId(string identifier) { }

	// RVA: 0x7831A98 Offset: 0x7831A98 VA: 0x7831A98 Slot: 8
	public override void LogException(Exception exception) { }

	// RVA: 0x7831E90 Offset: 0x7831E90 VA: 0x7831E90 Slot: 9
	public override void LogExceptionAsFatal(Exception exception) { }

	// RVA: 0x7831EB0 Offset: 0x7831EB0 VA: 0x7831EB0 Slot: 10
	public override bool IsCrashlyticsCollectionEnabled() { }

	// RVA: 0x7831ECC Offset: 0x7831ECC VA: 0x7831ECC Slot: 11
	public override void SetCrashlyticsCollectionEnabled(bool enabled) { }

	// RVA: 0x7831AB8 Offset: 0x7831AB8 VA: 0x7831AB8
	private void RecordCustomException(LoggedException loggedException, bool isOnDemand) { }
}
