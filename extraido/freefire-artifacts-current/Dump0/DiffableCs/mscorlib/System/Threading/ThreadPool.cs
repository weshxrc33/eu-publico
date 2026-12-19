// Dll : mscorlib.dll
// Namespace: System.Threading
public static class ThreadPool // TypeDefIndex: 40321
{

	// Properties
	internal static bool IsThreadPoolThread { get; }

	// Methods

	// RVA: 0x8BF8128 Offset: 0x8BF8128 VA: 0x8BF8128
	public static bool SetMinThreads(int workerThreads, int completionPortThreads) { }

	// RVA: 0x8BF8130 Offset: 0x8BF8130 VA: 0x8BF8130
	private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack) { }

	// RVA: 0x8BF8468 Offset: 0x8BF8468 VA: 0x8BF8468
	public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	// RVA: 0x8BF8408 Offset: 0x8BF8408 VA: 0x8BF8408
	public static bool QueueUserWorkItem(WaitCallback callBack, object state) { }

	// RVA: 0x8BF86C8 Offset: 0x8BF86C8 VA: 0x8BF86C8
	public static bool QueueUserWorkItem(WaitCallback callBack) { }

	// RVA: 0x8BF8438 Offset: 0x8BF8438 VA: 0x8BF8438
	public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state) { }

	// RVA: -1 Offset: -1
	public static bool QueueUserWorkItem<TState>(Action<TState> callBack, TState state, bool preferLocal) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BB358 Offset: 0x79BB358 VA: 0x79BB358
	|-ThreadPool.QueueUserWorkItem<object>
	|
	|-RVA: 0x79BB504 Offset: 0x79BB504 VA: 0x79BB504
	|-ThreadPool.QueueUserWorkItem<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8BF85A4 Offset: 0x8BF85A4 VA: 0x8BF85A4
	private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack, bool forceGlobal = true) { }

	// RVA: 0x8BF87BC Offset: 0x8BF87BC VA: 0x8BF87BC
	internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal) { }

	// RVA: 0x8BF8858 Offset: 0x8BF8858 VA: 0x8BF8858
	internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem) { }

	// RVA: 0x8BF5B88 Offset: 0x8BF5B88 VA: 0x8BF5B88
	internal static bool RequestWorkerThread() { }

	// RVA: 0x8BF86FC Offset: 0x8BF86FC VA: 0x8BF86FC
	private static void EnsureVMInitialized() { }

	// RVA: 0x8BF812C Offset: 0x8BF812C VA: 0x8BF812C
	private static bool SetMinThreadsNative(int workerThreads, int completionPortThreads) { }

	// RVA: 0x8BF7530 Offset: 0x8BF7530 VA: 0x8BF7530
	internal static bool NotifyWorkItemComplete() { }

	// RVA: 0x8BF8970 Offset: 0x8BF8970 VA: 0x8BF8970
	internal static void ReportThreadStatus(bool isWorking) { }

	// RVA: 0x8BF8974 Offset: 0x8BF8974 VA: 0x8BF8974
	internal static void NotifyWorkItemProgress() { }

	// RVA: 0x8BF8988 Offset: 0x8BF8988 VA: 0x8BF8988
	internal static void NotifyWorkItemProgressNative() { }

	// RVA: 0x8BF6474 Offset: 0x8BF6474 VA: 0x8BF6474
	internal static void NotifyWorkItemQueued() { }

	// RVA: 0x8BF896C Offset: 0x8BF896C VA: 0x8BF896C
	private static void InitializeVMTp(ref bool enableWorkerTracking) { }

	// RVA: 0x8BF898C Offset: 0x8BF898C VA: 0x8BF898C
	internal static bool get_IsThreadPoolThread() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0<TState> // TypeDefIndex: 40320
{

	// Fields
	public Action<TState> callBack; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B327A8 Offset: 0x7B327A8 VA: 0x7B327A8
	|-ThreadPool.<>c__DisplayClass17_0<object>..ctor
	|
	|-RVA: 0x7B32898 Offset: 0x7B32898 VA: 0x7B32898
	|-ThreadPool.<>c__DisplayClass17_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <QueueUserWorkItem>b__0(object x) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B327B0 Offset: 0x7B327B0 VA: 0x7B327B0
	|-ThreadPool.<>c__DisplayClass17_0<object>.<QueueUserWorkItem>b__0
	|
	|-RVA: 0x7B328A0 Offset: 0x7B328A0 VA: 0x7B328A0
	|-ThreadPool.<>c__DisplayClass17_0<__Il2CppFullySharedGenericType>.<QueueUserWorkItem>b__0
	*/
}
