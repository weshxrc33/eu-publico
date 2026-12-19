// Dll : System.dll
// Namespace: System.Net.Sockets
public class TcpClient : IDisposable // TypeDefIndex: 43423
{

	// Fields
	private Socket m_ClientSocket; // 0x10
	private bool m_Active; // 0x18
	private NetworkStream m_DataStream; // 0x20
	private AddressFamily m_Family; // 0x28
	private bool m_CleanedUp; // 0x2C

	// Properties
	public Socket Client { get; set; }
	public bool Connected { get; }
	public int ReceiveBufferSize { get; set; }
	public int SendBufferSize { set; }
	public bool NoDelay { set; }

	// Methods

	// RVA: 0x8CD63EC Offset: 0x8CD63EC VA: 0x8CD63EC
	public void .ctor(AddressFamily family) { }

	// RVA: 0x8CD65E0 Offset: 0x8CD65E0 VA: 0x8CD65E0
	internal void .ctor(Socket acceptedSocket) { }

	// RVA: 0x8CD6634 Offset: 0x8CD6634 VA: 0x8CD6634
	public Socket get_Client() { }

	// RVA: 0x8CD663C Offset: 0x8CD663C VA: 0x8CD663C
	public void set_Client(Socket value) { }

	// RVA: 0x8CD6644 Offset: 0x8CD6644 VA: 0x8CD6644
	public bool get_Connected() { }

	// RVA: 0x8CD6660 Offset: 0x8CD6660 VA: 0x8CD6660
	public void Connect(IPEndPoint remoteEP) { }

	// RVA: 0x8CD6760 Offset: 0x8CD6760 VA: 0x8CD6760
	public IAsyncResult BeginConnect(IPAddress address, int port, AsyncCallback requestCallback, object state) { }

	// RVA: 0x8CD67D8 Offset: 0x8CD67D8 VA: 0x8CD67D8
	public void EndConnect(IAsyncResult asyncResult) { }

	// RVA: 0x8CD6824 Offset: 0x8CD6824 VA: 0x8CD6824
	public void Close() { }

	// RVA: 0x8CD68E0 Offset: 0x8CD68E0 VA: 0x8CD68E0 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8CD6B34 Offset: 0x8CD6B34 VA: 0x8CD6B34 Slot: 4
	public void Dispose() { }

	// RVA: 0x8CD6B68 Offset: 0x8CD6B68 VA: 0x8CD6B68 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8CD6C14 Offset: 0x8CD6C14 VA: 0x8CD6C14
	public int get_ReceiveBufferSize() { }

	// RVA: 0x8CD6D34 Offset: 0x8CD6D34 VA: 0x8CD6D34
	public void set_ReceiveBufferSize(int value) { }

	// RVA: 0x8CD6D5C Offset: 0x8CD6D5C VA: 0x8CD6D5C
	public void set_SendBufferSize(int value) { }

	// RVA: 0x8CD6D84 Offset: 0x8CD6D84 VA: 0x8CD6D84
	public void set_NoDelay(bool value) { }

	// RVA: 0x8CD655C Offset: 0x8CD655C VA: 0x8CD655C
	private void initialize() { }

	// RVA: 0x8CD6C9C Offset: 0x8CD6C9C VA: 0x8CD6C9C
	private int numericOption(SocketOptionLevel optionLevel, SocketOptionName optionName) { }
}
