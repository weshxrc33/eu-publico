// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GcUtil // TypeDefIndex: 13737
{

	// Fields
	private const string LogPrefixTime = "[yyyy-MM-dd HH:mm:ss.fff] ";
	private const string LogPrefix = "OnGcFinished() manualCnt/totalCnt thisTime/totalTime=";
	private static MutableString s_CbString; // 0x0
	public static int ManualGcCount; // 0x8
	public static int LastManualGcFrame; // 0xC
	public static int GcCount; // 0x10
	public static int GcMs; // 0x14
	public static bool Recorded; // 0x18
	public static bool AutoGcDisabled; // 0x19
	private static int s_DumpIl2cppStatsCnt; // 0x1C
	private static bool s_Il2cppStatsFileDeleted; // 0x20

	// Methods

	// RVA: 0x68F4FD8 Offset: 0x68F4FD8 VA: 0x68F4FD8
	public static void SetGcStart() { }

	// RVA: 0x68F5098 Offset: 0x68F5098 VA: 0x68F5098
	public static long GetLastGCFinishTime() { }

	// RVA: 0x68F515C Offset: 0x68F515C VA: 0x68F515C
	public static void RegisterGcFinishedCallback(bool log) { }

	[MonoPInvokeCallback]
	[SafeOnAnyThread("???")]
	// RVA: 0x68F4F48 Offset: 0x68F4F48 VA: 0x68F4F48
	private static void OnGcFinished(int ms) { }

	// RVA: 0x68F51B0 Offset: 0x68F51B0 VA: 0x68F51B0
	public static void CheckGcCounts() { }

	// RVA: 0x68F527C Offset: 0x68F527C VA: 0x68F527C
	public static void ClearGcCounts() { }

	// RVA: 0x68F5374 Offset: 0x68F5374 VA: 0x68F5374
	public static void RecordGcInfo() { }

	// RVA: 0x68F54B4 Offset: 0x68F54B4 VA: 0x68F54B4
	public static void Collect(EventLogger.ManualGCReason reason = 0) { }

	// RVA: 0x68F57A4 Offset: 0x68F57A4 VA: 0x68F57A4
	public static void DisableAutoGc() { }

	// RVA: 0x68F5840 Offset: 0x68F5840 VA: 0x68F5840
	public static void EnableAutoGc() { }

	// RVA: 0x68F56E0 Offset: 0x68F56E0 VA: 0x68F56E0
	private static void EnableGcImpl(bool enable) { }

	// RVA: 0x68F5930 Offset: 0x68F5930 VA: 0x68F5930
	private static void SetGcFinishCallback(IntPtr callback) { }

	// RVA: 0x68F5158 Offset: 0x68F5158 VA: 0x68F5158
	private static long GetGCFinishTime() { }

	// RVA: 0x68F5094 Offset: 0x68F5094 VA: 0x68F5094
	private static void SetGCFinishTimeCallBack() { }

	// RVA: 0x68F5984 Offset: 0x68F5984 VA: 0x68F5984
	public static void EnableLazyInitIl2cppMetaInfo(uint flags) { }

	// RVA: 0x68F59D8 Offset: 0x68F59D8 VA: 0x68F59D8
	public static void SetJoinThreadsWithTimeoutOnNativeDone(int timeoutMs, bool killOnTimeout) { }

	// RVA: 0x68F5A34 Offset: 0x68F5A34 VA: 0x68F5A34
	public static void SetUnityPlayerDestroyTimeout(int ms) { }

	// RVA: 0x68F5A88 Offset: 0x68F5A88 VA: 0x68F5A88
	public static void SetUnityPlayerUpdateDisplayTimeout(int ms, bool checkRunning) { }

	// RVA: 0x68F5AE4 Offset: 0x68F5AE4 VA: 0x68F5AE4
	public static long GetGcTotalBytes() { }

	// RVA: 0x68F5B28 Offset: 0x68F5B28 VA: 0x68F5B28
	public static void SetGcDirtyTestFirst(bool enable) { }

	// RVA: 0x68F5B7C Offset: 0x68F5B7C VA: 0x68F5B7C
	public static void IL2cppClearNativeSymbol() { }

	// RVA: 0x68F5BBC Offset: 0x68F5BBC VA: 0x68F5BBC
	private static void il2cpp_stats_dump_to_file(string file) { }

	// RVA: 0x68F5C10 Offset: 0x68F5C10 VA: 0x68F5C10
	private static void il2cpp_stats_set_dump_stack_deep(int deep) { }

	// RVA: 0x68F5C64 Offset: 0x68F5C64 VA: 0x68F5C64
	public static void SetDumpStackDeep(int deep) { }

	// RVA: 0x68F5CD8 Offset: 0x68F5CD8 VA: 0x68F5CD8
	public static void DumpIl2cppStats(string label) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OnGcFinishedDelegate : MulticastDelegate // TypeDefIndex: 13736
{

	// Methods

	// RVA: 0x68F5D9C Offset: 0x68F5D9C VA: 0x68F5D9C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x68F5E40 Offset: 0x68F5E40 VA: 0x68F5E40 Slot: 13
	public virtual void Invoke(int ms);

	// RVA: 0x68F5E54 Offset: 0x68F5E54 VA: 0x68F5E54 Slot: 14
	public virtual IAsyncResult BeginInvoke(int ms, AsyncCallback callback, object object);

	// RVA: 0x68F5F10 Offset: 0x68F5F10 VA: 0x68F5F10 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
