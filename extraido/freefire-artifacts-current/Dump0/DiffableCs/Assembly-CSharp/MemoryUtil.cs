// Dll : Assembly-CSharp.dll
// Namespace: 
public class MemoryUtil // TypeDefIndex: 237
{

	// Fields
	private static float m_UnloadLastTime; // 0x0
	private static double m_GCCollectLastTime; // 0x8
	private static double m_GCCollectNormalInterval; // 0x10
	private static double m_GCMapCSInterval; // 0x18
	public static int m_UnloadNormalCount; // 0x20
	public static int m_UnloadEmergencyCount; // 0x24
	public static int m_UnloadForceCount; // 0x28
	public static int m_UnloadCount; // 0x2C
	public static int m_UnloadFrameTickCount; // 0x30
	public static int m_OnLowMemoryCount; // 0x34
	public static int m_BR32BitHighQualityLowMemoryUnloadCount; // 0x38
	public static long m_EnterGameMonoUsedSize; // 0x40
	public static long m_EnterGameMonoHeapSize; // 0x48
	public static long m_EnterTotalUnusedReservedMemory; // 0x50
	public static long m_EnterGameTotalAllocatedMemory; // 0x58
	public static long m_EnterTotalReservedMemory; // 0x60
	private static double GCForceInterval; // 0x68
	private static bool s_ReleaseResMgrRefsOnGc; // 0x70
	private static bool s_ReleaseBetterListPoolOnGc; // 0x71
	private static bool s_ClearUserUDPMessagePoolOnGc; // 0x72
	private static long s_MemIncreaseForGc; // 0x78
	private static IEnumerator EmergencyCoroutine; // 0x80
	private static long monoMemForGc; // 0x88
	private static int monoMemFc; // 0x90

	// Methods

	// RVA: 0x1561C34 Offset: 0x1561C34 VA: 0x1561C34
	public static void InitGameVarOptions() { }

	// RVA: 0x1561EB4 Offset: 0x1561EB4 VA: 0x1561EB4
	public static void RecordEnterGameMemroy() { }

	// RVA: 0x156226C Offset: 0x156226C VA: 0x156226C
	public static void RecordMemroy() { }

	// RVA: 0x1562568 Offset: 0x1562568 VA: 0x1562568
	public static void ClearUnloadCounts() { }

	// RVA: 0x15627A0 Offset: 0x15627A0 VA: 0x15627A0
	public static AsyncOperation UnloadUnusedAssets(MemoryUtil.UnloadLevel unloadLevel, bool skipEmergencyCleanup = false) { }

	// RVA: 0x1563244 Offset: 0x1563244 VA: 0x1563244
	private static void ClearLoadedResourceRefsAndPool() { }

	// RVA: 0x1563108 Offset: 0x1563108 VA: 0x1563108
	private static AsyncOperation UnloadUnusedAssetsInternal() { }

	// RVA: 0x1563404 Offset: 0x1563404 VA: 0x1563404
	private static void EmergencyGC() { }

	[IteratorStateMachine]
	// RVA: 0x15636D8 Offset: 0x15636D8 VA: 0x15636D8
	private static IEnumerator EmergencyFCoroutine() { }

	// RVA: 0x1563760 Offset: 0x1563760 VA: 0x1563760
	public static void GCCollect(MemoryUtil.GCCollectLevel gcCollectLevel) { }

	// RVA: 0x1563AB4 Offset: 0x1563AB4 VA: 0x1563AB4
	public static void ReleaseMonoRefs(bool emergency) { }

	// RVA: 0x1563C58 Offset: 0x1563C58 VA: 0x1563C58
	public static void ClearUserUDPMessagePools() { }

	// RVA: 0x15635B8 Offset: 0x15635B8 VA: 0x15635B8
	private static bool NeedClearPreloadWhenEmergency() { }

	// RVA: 0x1563E1C Offset: 0x1563E1C VA: 0x1563E1C
	public static bool CheckAndDisableAutoGcOnMatchStart() { }

	// RVA: 0x1564354 Offset: 0x1564354 VA: 0x1564354
	public static void CheckGCOnMatchUpdate(bool delayGc) { }

	// RVA: 0x15646D0 Offset: 0x15646D0 VA: 0x15646D0
	public void .ctor() { }

	// RVA: 0x15646D8 Offset: 0x15646D8 VA: 0x15646D8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UnloadLevel // TypeDefIndex: 234
{

	// Fields
	public int value__; // 0x0
	public const MemoryUtil.UnloadLevel Normal = 0;
	public const MemoryUtil.UnloadLevel Emergency = 1;
	public const MemoryUtil.UnloadLevel Force = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GCCollectLevel // TypeDefIndex: 235
{

	// Fields
	public int value__; // 0x0
	public const MemoryUtil.GCCollectLevel Normal = 0;
	public const MemoryUtil.GCCollectLevel Emergency = 1;
	public const MemoryUtil.GCCollectLevel Force = 2;
	public const MemoryUtil.GCCollectLevel ForceNoInterval = 3;
	public const MemoryUtil.GCCollectLevel MapAndCS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <EmergencyFCoroutine>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1563734 Offset: 0x1563734 VA: 0x1563734
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x15647BC Offset: 0x15647BC VA: 0x15647BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x15647C0 Offset: 0x15647C0 VA: 0x15647C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1564870 Offset: 0x1564870 VA: 0x1564870 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1564878 Offset: 0x1564878 VA: 0x1564878 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x15648B8 Offset: 0x15648B8 VA: 0x15648B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
