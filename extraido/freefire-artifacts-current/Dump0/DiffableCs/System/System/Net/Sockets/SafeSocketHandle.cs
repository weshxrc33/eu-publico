// Dll : System.dll
// Namespace: System.Net.Sockets
internal sealed class SafeSocketHandle : SafeHandleMinusOneIsInvalid // TypeDefIndex: 43427
{

	// Fields
	private List<Thread> blocking_threads; // 0x20
	private Dictionary<Thread, StackTrace> threads_stacktraces; // 0x28
	private bool in_cleanup; // 0x30
	private const int SOCKET_CLOSED = 10004;
	private const int ABORT_RETRIES = 10;
	private static bool THROW_ON_ABORT_RETRIES; // 0x0

	// Methods

	// RVA: 0x8CD8194 Offset: 0x8CD8194 VA: 0x8CD8194
	public void .ctor(IntPtr preexistingHandle, bool ownsHandle) { }

	// RVA: 0x8CD8294 Offset: 0x8CD8294 VA: 0x8CD8294 Slot: 7
	protected override bool ReleaseHandle() { }

	// RVA: 0x8CD891C Offset: 0x8CD891C VA: 0x8CD891C
	public void RegisterForBlockingSyscall() { }

	// RVA: 0x8CD8CD4 Offset: 0x8CD8CD4 VA: 0x8CD8CD4
	public void UnRegisterForBlockingSyscall() { }

	// RVA: 0x8CD8EF8 Offset: 0x8CD8EF8 VA: 0x8CD8EF8
	private static void .cctor() { }
}
