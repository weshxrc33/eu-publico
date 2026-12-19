// Dll : System.dll
// Namespace: System
internal class IOSelectorJob : IThreadPoolWorkItem // TypeDefIndex: 43185
{

	// Fields
	private IOOperation operation; // 0x10
	private IOAsyncCallback callback; // 0x18
	private IOAsyncResult state; // 0x20

	// Methods

	// RVA: 0x8C8CC64 Offset: 0x8C8CC64 VA: 0x8C8CC64
	public void .ctor(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state) { }

	// RVA: 0x8C8CCBC Offset: 0x8C8CCBC VA: 0x8C8CCBC Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8C8CCE4 Offset: 0x8C8CCE4 VA: 0x8C8CCE4 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x8C8CCE8 Offset: 0x8C8CCE8 VA: 0x8C8CCE8
	public void MarkDisposed() { }
}
