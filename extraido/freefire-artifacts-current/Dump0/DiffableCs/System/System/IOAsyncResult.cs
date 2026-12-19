// Dll : System.dll
// Namespace: System
internal abstract class IOAsyncResult : IAsyncResult // TypeDefIndex: 43184
{

	// Fields
	private AsyncCallback async_callback; // 0x10
	private object async_state; // 0x18
	private ManualResetEvent wait_handle; // 0x20
	private bool completed_synchronously; // 0x28
	private bool completed; // 0x29

	// Properties
	public AsyncCallback AsyncCallback { get; }
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; set; }
	public bool IsCompleted { get; set; }

	// Methods

	// RVA: 0x8C8C96C Offset: 0x8C8C96C VA: 0x8C8C96C
	protected void .ctor() { }

	// RVA: 0x8C8C974 Offset: 0x8C8C974 VA: 0x8C8C974
	protected void .ctor(AsyncCallback async_callback, object async_state) { }

	// RVA: 0x8C8C9C4 Offset: 0x8C8C9C4 VA: 0x8C8C9C4
	public AsyncCallback get_AsyncCallback() { }

	// RVA: 0x8C8C9CC Offset: 0x8C8C9CC VA: 0x8C8C9CC Slot: 5
	public object get_AsyncState() { }

	// RVA: 0x8C8C9D4 Offset: 0x8C8C9D4 VA: 0x8C8C9D4 Slot: 4
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x8C8CB2C Offset: 0x8C8CB2C VA: 0x8C8CB2C Slot: 6
	public bool get_CompletedSynchronously() { }

	// RVA: 0x8C8CB34 Offset: 0x8C8CB34 VA: 0x8C8CB34
	protected void set_CompletedSynchronously(bool value) { }

	// RVA: 0x8C8CB3C Offset: 0x8C8CB3C VA: 0x8C8CB3C Slot: 7
	public bool get_IsCompleted() { }

	// RVA: 0x8C8CB44 Offset: 0x8C8CB44 VA: 0x8C8CB44
	protected void set_IsCompleted(bool value) { }

	//  Slot: 8
	internal abstract void CompleteDisposed();
}
