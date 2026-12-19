// Dll : mscorlib.dll
// Namespace: System.Threading
internal sealed class QueueUserWorkItemCallback : IThreadPoolWorkItem // TypeDefIndex: 40319
{

	// Fields
	private WaitCallback callback; // 0x10
	private ExecutionContext context; // 0x18
	private object state; // 0x20
	internal static ContextCallback ccb; // 0x0

	// Methods

	// RVA: 0x8BF7E14 Offset: 0x8BF7E14 VA: 0x8BF7E14
	internal void .ctor(WaitCallback waitCallback, object stateObj, bool compressStack, ref StackCrawlMark stackMark) { }

	// RVA: 0x8BF7F10 Offset: 0x8BF7F10 VA: 0x8BF7F10 Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8BF800C Offset: 0x8BF800C VA: 0x8BF800C Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x8BF8010 Offset: 0x8BF8010 VA: 0x8BF8010
	private static void WaitCallback_Context(object state) { }

	// RVA: 0x8BF808C Offset: 0x8BF808C VA: 0x8BF808C
	private static void .cctor() { }
}
