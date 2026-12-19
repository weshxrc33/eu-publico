// Dll : mscorlib.dll
// Namespace: System.IO
internal class FileStreamAsyncResult : IAsyncResult // TypeDefIndex: 41182
{

	// Fields
	private object state; // 0x10
	private ManualResetEvent wh; // 0x18
	private AsyncCallback cb; // 0x20
	private bool completedSynch; // 0x28
	public int Count; // 0x2C
	public int OriginalCount; // 0x30
	public int BytesRead; // 0x34
	private AsyncCallback realcb; // 0x38

	// Properties
	public object AsyncState { get; }
	public bool CompletedSynchronously { get; }
	public WaitHandle AsyncWaitHandle { get; }

	// Methods

	// RVA: 0x8ABB8B8 Offset: 0x8ABB8B8 VA: 0x8ABB8B8
	public void .ctor(AsyncCallback cb, object state) { }

	// RVA: 0x8ABCCA4 Offset: 0x8ABCCA4 VA: 0x8ABCCA4
	private static void CBWrapper(IAsyncResult ares) { }

	// RVA: 0x8ABCD3C Offset: 0x8ABCD3C VA: 0x8ABCD3C Slot: 5
	public object get_AsyncState() { }

	// RVA: 0x8ABCD44 Offset: 0x8ABCD44 VA: 0x8ABCD44 Slot: 6
	public bool get_CompletedSynchronously() { }

	// RVA: 0x8ABCD4C Offset: 0x8ABCD4C VA: 0x8ABCD4C Slot: 4
	public WaitHandle get_AsyncWaitHandle() { }
}
