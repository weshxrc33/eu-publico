// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal class AwaitTaskContinuation : TaskContinuation, IThreadPoolWorkItem // TypeDefIndex: 40379
{

	// Fields
	private readonly ExecutionContext m_capturedContext; // 0x10
	protected readonly Action m_action; // 0x18
	private static ContextCallback s_invokeActionCallback; // 0x0

	// Properties
	internal static bool IsValidLocationForInlining { get; }

	// Methods

	// RVA: 0x8C09048 Offset: 0x8C09048 VA: 0x8C09048
	internal void .ctor(Action action, bool flowExecutionContext) { }

	// RVA: 0x8C09D80 Offset: 0x8C09D80 VA: 0x8C09D80
	protected Task CreateTask(Action<object> action, object state, TaskScheduler scheduler) { }

	// RVA: 0x8C09BBC Offset: 0x8C09BBC VA: 0x8C09BBC Slot: 4
	internal override void Run(Task ignored, bool canInlineContinuationTask) { }

	// RVA: 0x8C0A008 Offset: 0x8C0A008 VA: 0x8C0A008
	internal static bool get_IsValidLocationForInlining() { }

	// RVA: 0x8C0A180 Offset: 0x8C0A180 VA: 0x8C0A180 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8C0A2E8 Offset: 0x8C0A2E8 VA: 0x8C0A2E8
	private static void InvokeAction(object state) { }

	// RVA: 0x8C0A358 Offset: 0x8C0A358 VA: 0x8C0A358
	protected static ContextCallback GetInvokeActionCallback() { }

	// RVA: 0x8C09264 Offset: 0x8C09264 VA: 0x8C09264
	protected void RunCallback(ContextCallback callback, object state, ref Task currentTask) { }

	// RVA: 0x8C04E74 Offset: 0x8C04E74 VA: 0x8C04E74
	internal static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask) { }

	// RVA: 0x8C03A38 Offset: 0x8C03A38 VA: 0x8C03A38
	internal static void UnsafeScheduleAction(Action action) { }

	// RVA: 0x8C09F80 Offset: 0x8C09F80 VA: 0x8C09F80
	protected static void ThrowAsyncIfNecessary(Exception exc) { }

	// RVA: 0x8C0A4C8 Offset: 0x8C0A4C8 VA: 0x8C0A4C8 Slot: 6
	public void MarkAborted(ThreadAbortException e) { }
}
