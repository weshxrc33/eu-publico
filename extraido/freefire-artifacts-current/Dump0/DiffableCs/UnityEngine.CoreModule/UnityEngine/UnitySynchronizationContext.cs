// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal sealed class UnitySynchronizationContext : SynchronizationContext // TypeDefIndex: 42460
{

	// Fields
	private readonly List<UnitySynchronizationContext.WorkRequest> m_AsyncWorkQueue; // 0x18
	private readonly List<UnitySynchronizationContext.WorkRequest> m_CurrentFrameWork; // 0x20
	private readonly int m_MainThreadID; // 0x28
	private int m_TrackedCount; // 0x2C

	// Methods

	// RVA: 0x8DA41A0 Offset: 0x8DA41A0 VA: 0x8DA41A0
	private void .ctor(int mainThreadID) { }

	// RVA: 0x8DA4270 Offset: 0x8DA4270 VA: 0x8DA4270
	private void .ctor(List<UnitySynchronizationContext.WorkRequest> queue, int mainThreadID) { }

	// RVA: 0x8DA432C Offset: 0x8DA432C VA: 0x8DA432C Slot: 4
	public override void Send(SendOrPostCallback callback, object state) { }

	// RVA: 0x8DA4700 Offset: 0x8DA4700 VA: 0x8DA4700 Slot: 5
	public override void Post(SendOrPostCallback callback, object state) { }

	// RVA: 0x8DA48F0 Offset: 0x8DA48F0 VA: 0x8DA48F0 Slot: 7
	public override SynchronizationContext CreateCopy() { }

	// RVA: 0x8DA4960 Offset: 0x8DA4960 VA: 0x8DA4960
	public void Exec() { }

	// RVA: 0x8DA4C38 Offset: 0x8DA4C38 VA: 0x8DA4C38
	private bool HasPendingTasks() { }

	[RequiredByNativeCode]
	// RVA: 0x8DA4CA4 Offset: 0x8DA4CA4 VA: 0x8DA4CA4
	private static void InitializeSynchronizationContext() { }

	[RequiredByNativeCode]
	// RVA: 0x8DA4D1C Offset: 0x8DA4D1C VA: 0x8DA4D1C
	private static void ExecuteTasks() { }

	[RequiredByNativeCode]
	// RVA: 0x8DA4D84 Offset: 0x8DA4D84 VA: 0x8DA4D84
	private static bool ExecutePendingTasks(long millisecondsTimeout) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private struct WorkRequest // TypeDefIndex: 42459
{

	// Fields
	private readonly SendOrPostCallback m_DelagateCallback; // 0x0
	private readonly object m_DelagateState; // 0x8
	private readonly ManualResetEvent m_WaitHandle; // 0x10

	// Methods

	// RVA: 0x8DA46B0 Offset: 0x8DA46B0 VA: 0x8DA46B0
	public void .ctor(SendOrPostCallback callback, object state, ManualResetEvent waitHandle) { }

	// RVA: 0x8DA4B54 Offset: 0x8DA4B54 VA: 0x8DA4B54
	public void Invoke() { }
}
