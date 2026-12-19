// Dll : System.dll
// Namespace: System.Net.Sockets
internal sealed class SocketAsyncResult : IOAsyncResult // TypeDefIndex: 43430
{

	// Fields
	public Socket socket; // 0x30
	public SocketOperation operation; // 0x38
	private Exception DelayedException; // 0x40
	public EndPoint EndPoint; // 0x48
	public Memory<byte> Buffer; // 0x50
	public int Offset; // 0x60
	public int Size; // 0x64
	public SocketFlags SockFlags; // 0x68
	public Socket AcceptSocket; // 0x70
	public IPAddress[] Addresses; // 0x78
	public int Port; // 0x80
	public IList<ArraySegment<byte>> Buffers; // 0x88
	public bool ReuseSocket; // 0x90
	public int CurrentAddress; // 0x94
	public Socket AcceptedSocket; // 0x98
	public int Total; // 0xA0
	internal int error; // 0xA4
	public int EndCalled; // 0xA8

	// Properties
	public IntPtr Handle { get; }
	public SocketError ErrorCode { get; }

	// Methods

	// RVA: 0x8CD9148 Offset: 0x8CD9148 VA: 0x8CD9148
	public IntPtr get_Handle() { }

	// RVA: 0x8CD8FD4 Offset: 0x8CD8FD4 VA: 0x8CD8FD4
	public void .ctor() { }

	// RVA: 0x8CD915C Offset: 0x8CD915C VA: 0x8CD915C
	public void .ctor(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

	// RVA: 0x8CD91AC Offset: 0x8CD91AC VA: 0x8CD91AC
	public SocketError get_ErrorCode() { }

	// RVA: 0x8CD923C Offset: 0x8CD923C VA: 0x8CD923C
	public void CheckIfThrowDelayedException() { }

	// RVA: 0x8CD92E0 Offset: 0x8CD92E0 VA: 0x8CD92E0 Slot: 8
	internal override void CompleteDisposed() { }

	// RVA: 0x8CD4810 Offset: 0x8CD4810 VA: 0x8CD4810
	public void Complete() { }

	// RVA: 0x8CD92E4 Offset: 0x8CD92E4 VA: 0x8CD92E4
	public void Complete(bool synch) { }

	// RVA: 0x8CD53D4 Offset: 0x8CD53D4 VA: 0x8CD53D4
	public void Complete(int total) { }

	// RVA: 0x8CD92EC Offset: 0x8CD92EC VA: 0x8CD92EC
	public void Complete(Exception e, bool synch) { }

	// RVA: 0x8CD3EC4 Offset: 0x8CD3EC4 VA: 0x8CD3EC4
	public void Complete(Exception e) { }

	// RVA: 0x8CD3EEC Offset: 0x8CD3EEC VA: 0x8CD3EEC
	public void Complete(Socket s) { }

	// RVA: 0x8CD41CC Offset: 0x8CD41CC VA: 0x8CD41CC
	public void Complete(Socket s, int total) { }
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43429
{

	// Fields
	public static readonly SocketAsyncResult.<>c <>9; // 0x0
	public static WaitCallback <>9__27_0; // 0x8

	// Methods

	// RVA: 0x8CD931C Offset: 0x8CD931C VA: 0x8CD931C
	private static void .cctor() { }

	// RVA: 0x8CD9380 Offset: 0x8CD9380 VA: 0x8CD9380
	public void .ctor() { }

	// RVA: 0x8CD9388 Offset: 0x8CD9388 VA: 0x8CD9388
	internal void <Complete>b__27_0(object state) { }
}
