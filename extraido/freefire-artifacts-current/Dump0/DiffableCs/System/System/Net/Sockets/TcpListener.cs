// Dll : System.dll
// Namespace: System.Net.Sockets
public class TcpListener // TypeDefIndex: 43424
{

	// Fields
	private IPEndPoint m_ServerSocketEP; // 0x10
	private Socket m_ServerSocket; // 0x18
	private bool m_Active; // 0x20
	private bool m_ExclusiveAddressUse; // 0x21

	// Methods

	// RVA: 0x8CD6DAC Offset: 0x8CD6DAC VA: 0x8CD6DAC
	public void .ctor(IPAddress localaddr, int port) { }

	// RVA: 0x8CD6F7C Offset: 0x8CD6F7C VA: 0x8CD6F7C
	public void Start() { }

	// RVA: 0x8CD6F84 Offset: 0x8CD6F84 VA: 0x8CD6F84
	public void Start(int backlog) { }

	// RVA: 0x8CD7110 Offset: 0x8CD7110 VA: 0x8CD7110
	public void Stop() { }

	// RVA: 0x8CD7208 Offset: 0x8CD7208 VA: 0x8CD7208
	public IAsyncResult BeginAcceptTcpClient(AsyncCallback callback, object state) { }

	// RVA: 0x8CD72C0 Offset: 0x8CD72C0 VA: 0x8CD72C0
	public TcpClient EndAcceptTcpClient(IAsyncResult asyncResult) { }
}
