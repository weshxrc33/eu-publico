// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkSession // TypeDefIndex: 39100
{

	// Fields
	protected const int CONNECT_NONE = 1;
	protected const int CONNECT_PENDING = 2;
	protected const int CONNECT_OK = 3;
	protected int m_ConnectState; // 0x10
	protected bool m_Closed; // 0x14
	protected int m_JoinTimeout; // 0x18
	protected ISessionHanlder m_SessionHandler; // 0x20
	protected Thread m_SendThread; // 0x28
	protected Thread m_RecvThread; // 0x30
	protected AutoResetEvent m_SendSignalEvent; // 0x38
	protected AutoResetEvent m_RecvSignalEvent; // 0x40
	protected AutoResetEvent m_NotifySendEvent; // 0x48
	protected object m_CloseRequiredLock; // 0x50
	protected bool m_HasCloseRequired; // 0x58
	protected DisconnectedReason m_DisconnectedReason; // 0x5C
	public static bool SupportIPv6Only; // 0x0
	protected string m_ServerAddr; // 0x60
	protected int m_ServerPort; // 0x68
	protected string m_ProxyServerAddr; // 0x70
	protected int m_ProxyServerPort; // 0x78
	protected bool m_ConnectProxy; // 0x7C

	// Methods

	// RVA: 0x71E508C Offset: 0x71E508C VA: 0x71E508C
	public void .ctor(ISessionHanlder cb) { }

	// RVA: 0x71E5128 Offset: 0x71E5128 VA: 0x71E5128 Slot: 4
	public virtual bool IsConnected() { }

	// RVA: 0x71E5138 Offset: 0x71E5138 VA: 0x71E5138 Slot: 5
	public bool Connect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71E2D44 Offset: 0x71E2D44 VA: 0x71E2D44 Slot: 6
	public void Update() { }

	// RVA: 0x71E51C4 Offset: 0x71E51C4 VA: 0x71E51C4 Slot: 7
	public void Close(bool isSendNotification = true) { }

	// RVA: 0x71E55E8 Offset: 0x71E55E8 VA: 0x71E55E8 Slot: 8
	public virtual void Send(uint cmd, byte[] data, int byteCount, byte sendOption = 0) { }

	// RVA: 0x71E55EC Offset: 0x71E55EC VA: 0x71E55EC Slot: 9
	public virtual void SetKeepAliveInterval(double interval) { }

	// RVA: 0x71E55F0 Offset: 0x71E55F0 VA: 0x71E55F0 Slot: 10
	public virtual void OnApplicationPause(bool paused) { }

	// RVA: 0x71E55F4 Offset: 0x71E55F4 VA: 0x71E55F4
	protected void RequestCloseSession(DisconnectedReason reason = 0) { }

	// RVA: 0x71E572C Offset: 0x71E572C VA: 0x71E572C Slot: 11
	protected virtual bool OnConnect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71E5734 Offset: 0x71E5734 VA: 0x71E5734 Slot: 12
	protected virtual void OnUpdate() { }

	// RVA: 0x71E5738 Offset: 0x71E5738 VA: 0x71E5738 Slot: 13
	protected virtual void OnClose() { }

	// RVA: 0x71E573C Offset: 0x71E573C VA: 0x71E573C
	protected void CreateRecvThread(ThreadStart threadFunc) { }

	// RVA: 0x71E5830 Offset: 0x71E5830 VA: 0x71E5830
	protected void CreateSendThread(ThreadStart threadFunc) { }

	// RVA: 0x71E5924 Offset: 0x71E5924 VA: 0x71E5924
	protected ulong ServerIpPortToUint64() { }

	// RVA: 0x71E59FC Offset: 0x71E59FC VA: 0x71E59FC
	protected void WriteHelloPayload(BinaryWriter binaryWriter, string deviceId, bool isMUDP, int maxRecvDatagram) { }
}
