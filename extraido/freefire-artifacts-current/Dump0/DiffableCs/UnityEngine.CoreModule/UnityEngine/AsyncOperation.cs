// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
[NativeHeader("Runtime/Misc/AsyncOperation.h")]
[NativeHeader("Runtime/Export/Scripting/AsyncOperation.bindings.h")]
public class AsyncOperation : YieldInstruction // TypeDefIndex: 42408
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	private Action<AsyncOperation> m_completeCallback; // 0x18

	// Properties
	public bool isDone { get; }
	public float progress { get; }
	public int priority { get; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	[StaticAccessor("AsyncOperationBindings")]
	// RVA: 0x8D984F4 Offset: 0x8D984F4 VA: 0x8D984F4
	private static void InternalDestroy(IntPtr ptr) { }

	[NativeMethod("GetLoadingStageInfo")]
	[StaticAccessor("AsyncOperationBindings")]
	// RVA: 0x8D98544 Offset: 0x8D98544 VA: 0x8D98544
	private static void GetLoadingStageInfoInternal(IntPtr ptr, out int loadingStage, out int preloadStatus) { }

	[NativeMethod("GetLoadingQueueInfo")]
	[StaticAccessor("AsyncOperationBindings")]
	// RVA: 0x8D985B0 Offset: 0x8D985B0 VA: 0x8D985B0
	private static void GetLoadingQueueInfoInternal(IntPtr ptr, out int integrateQueueLength, out int integrateQueueIndex, out int queueHeadLoadingStage, out int queueHeadPreloadStatus) { }

	// RVA: 0x8D98638 Offset: 0x8D98638 VA: 0x8D98638
	public void GetLoadingStageInfo(out int loadingStage, out int preloadStatus) { }

	// RVA: 0x8D986A4 Offset: 0x8D986A4 VA: 0x8D986A4
	public void GetLoadingQueueInfo(out int integrateQueueLength, out int integrateQueueIndex, out int queueHeadLoadingStage, out int queueHeadPreloadStatus) { }

	[NativeMethod("IsDone")]
	// RVA: 0x8D9872C Offset: 0x8D9872C VA: 0x8D9872C
	public bool get_isDone() { }

	[NativeMethod("GetProgress")]
	// RVA: 0x8D9877C Offset: 0x8D9877C VA: 0x8D9877C
	public float get_progress() { }

	[NativeMethod("GetPriority")]
	// RVA: 0x8D987CC Offset: 0x8D987CC VA: 0x8D987CC
	public int get_priority() { }

	// RVA: 0x8D9881C Offset: 0x8D9881C VA: 0x8D9881C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8D988D4 Offset: 0x8D988D4 VA: 0x8D988D4
	public void DoDispose() { }

	[RequiredByNativeCode]
	// RVA: 0x8D989A8 Offset: 0x8D989A8 VA: 0x8D989A8
	internal void InvokeCompletionEvent() { }

	// RVA: 0x8D989FC Offset: 0x8D989FC VA: 0x8D989FC
	public void add_completed(Action<AsyncOperation> value) { }

	// RVA: 0x8D98B28 Offset: 0x8D98B28 VA: 0x8D98B28
	public void remove_completed(Action<AsyncOperation> value) { }

	// RVA: 0x8D97540 Offset: 0x8D97540 VA: 0x8D97540
	public void .ctor() { }
}
