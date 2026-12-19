// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class CompletionActionInvoker : IThreadPoolWorkItem // TypeDefIndex: 40359
{

	// Fields
	private readonly ITaskCompletionAction m_action; // 0x10
	private readonly Task m_completingTask; // 0x18

	// Methods

	// RVA: 0x8C0506C Offset: 0x8C0506C VA: 0x8C0506C
	internal void .ctor(ITaskCompletionAction action, Task completingTask) { }

	// RVA: 0x8C08ADC Offset: 0x8C08ADC VA: 0x8C08ADC Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8C08B9C Offset: 0x8C08B9C VA: 0x8C08B9C Slot: 5
	public void MarkAborted(ThreadAbortException e) { }
}
