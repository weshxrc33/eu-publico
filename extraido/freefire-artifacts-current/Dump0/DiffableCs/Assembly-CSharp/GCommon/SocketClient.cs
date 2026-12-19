// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class SocketClient // TypeDefIndex: 39146
{

	// Fields
	private const int RECV_BUFF_SIZE = 512000;
	private const int SEND_BUFF_SIZE = 128000;
	private UdpClient m_UDPClient; // 0x10
	private TcpClient m_TCPClient; // 0x18
	private bool useUDP; // 0x20
	private byte[] m_TCPSendBuffer; // 0x28

	// Properties
	public SocketClient Client { get; }
	public int Available { get; }

	// Methods

	// RVA: 0x71F7A48 Offset: 0x71F7A48 VA: 0x71F7A48
	public void .ctor(bool udp = true) { }

	// RVA: 0x71F7B0C Offset: 0x71F7B0C VA: 0x71F7B0C
	public void CreateUDPSocket(IPEndPoint endPoint, IPAddress localAddr) { }

	// RVA: 0x71F7EA0 Offset: 0x71F7EA0 VA: 0x71F7EA0
	public bool BindUDPSocket(int networkType) { }

	// RVA: 0x71F7EA8 Offset: 0x71F7EA8 VA: 0x71F7EA8
	public bool ConnectUDPSocket(IPEndPoint endPoint) { }

	// RVA: 0x71F7FF4 Offset: 0x71F7FF4 VA: 0x71F7FF4
	public bool Connect(IPEndPoint endPoint, IPAddress localAddr) { }

	// RVA: 0x71F8684 Offset: 0x71F8684 VA: 0x71F8684
	public void Close() { }

	// RVA: 0x71F86B8 Offset: 0x71F86B8 VA: 0x71F86B8
	public SocketClient get_Client() { }

	// RVA: 0x71F86BC Offset: 0x71F86BC VA: 0x71F86BC
	public int get_Available() { }

	// RVA: 0x71F86F8 Offset: 0x71F86F8 VA: 0x71F86F8
	public Socket Socket() { }

	// RVA: 0x71F8728 Offset: 0x71F8728 VA: 0x71F8728
	public int Receive(byte[] buffer) { }

	// RVA: 0x71F8884 Offset: 0x71F8884 VA: 0x71F8884
	public void Send(byte[] buffer, int len) { }
}
