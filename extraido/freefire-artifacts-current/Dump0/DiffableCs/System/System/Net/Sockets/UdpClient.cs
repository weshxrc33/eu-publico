// Dll : System.dll
// Namespace: System.Net.Sockets
public class UdpClient : IDisposable // TypeDefIndex: 43426
{

	// Fields
	private const int MaxUDPSize = 65536;
	private Socket m_ClientSocket; // 0x10
	private bool m_Active; // 0x18
	private byte[] m_Buffer; // 0x20
	private AddressFamily m_Family; // 0x28
	private bool m_CleanedUp; // 0x2C
	private bool m_IsBroadcast; // 0x2D

	// Properties
	public Socket Client { get; set; }
	public int Available { get; }

	// Methods

	// RVA: 0x8CD7448 Offset: 0x8CD7448 VA: 0x8CD7448
	public void .ctor(int port, AddressFamily family) { }

	// RVA: 0x8CD7734 Offset: 0x8CD7734 VA: 0x8CD7734
	public void .ctor(IPEndPoint localEP) { }

	// RVA: 0x8CD7898 Offset: 0x8CD7898 VA: 0x8CD7898
	public Socket get_Client() { }

	// RVA: 0x8CD78A0 Offset: 0x8CD78A0 VA: 0x8CD78A0
	public void set_Client(Socket value) { }

	// RVA: 0x8CD78A8 Offset: 0x8CD78A8 VA: 0x8CD78A8
	public int get_Available() { }

	// RVA: 0x8CD78C4 Offset: 0x8CD78C4 VA: 0x8CD78C4
	public void Close() { }

	// RVA: 0x8CD78F8 Offset: 0x8CD78F8 VA: 0x8CD78F8
	private void FreeResources() { }

	// RVA: 0x8CD7968 Offset: 0x8CD7968 VA: 0x8CD7968 Slot: 4
	public void Dispose() { }

	// RVA: 0x8CD799C Offset: 0x8CD799C VA: 0x8CD799C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8CD7A84 Offset: 0x8CD7A84 VA: 0x8CD7A84
	public void Connect(IPEndPoint endPoint) { }

	// RVA: 0x8CD7B84 Offset: 0x8CD7B84 VA: 0x8CD7B84
	private void CheckForBroadcast(IPAddress ipAddress) { }

	// RVA: 0x8CD7C6C Offset: 0x8CD7C6C VA: 0x8CD7C6C
	private static bool IsBroadcast(IPAddress address) { }

	// RVA: 0x8CD7D10 Offset: 0x8CD7D10 VA: 0x8CD7D10
	public int Send(byte[] dgram, int bytes) { }

	// RVA: 0x8CD7E4C Offset: 0x8CD7E4C VA: 0x8CD7E4C
	public IAsyncResult BeginReceive(AsyncCallback requestCallback, object state) { }

	// RVA: 0x8CD7F84 Offset: 0x8CD7F84 VA: 0x8CD7F84
	public byte[] EndReceive(IAsyncResult asyncResult, ref IPEndPoint remoteEP) { }

	// RVA: 0x8CD76B8 Offset: 0x8CD76B8 VA: 0x8CD76B8
	private void createClientSocket() { }
}
