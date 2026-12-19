// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkDetectionClient : NetworkClient, ISessionHanlder // TypeDefIndex: 39092
{

	// Fields
	protected UDPSession m_UDPSession; // 0x20
	protected MemoryStream m_SendMemoryStream; // 0x28
	protected MemoryStream m_RecvMemoryStream; // 0x30
	protected FastBinaryReader m_BinaryReader; // 0x38
	protected FastBinaryWriter m_BinaryWriter; // 0x40
	protected List<UDPMsgPacket> m_RecvUDPMsgList; // 0x48
	protected float m_LastRecvPingPacketTime; // 0x50
	protected bool m_HavePingSent; // 0x54
	private int m_LastSendTime; // 0x58
	private Queue<int> m_PingQueue; // 0x60
	private int m_TotalPingValue; // 0x68
	private int m_CurPingValue; // 0x6C
	private int m_TimeOutCount; // 0x70
	private const int PING_COUNT = 5;
	private float m_PingTimeout; // 0x74

	// Properties
	private int PING_MAXVALUE { get; }

	// Methods

	// RVA: 0x71E2220 Offset: 0x71E2220 VA: 0x71E2220
	private int get_PING_MAXVALUE() { }

	// RVA: 0x71E1A74 Offset: 0x71E1A74 VA: 0x71E1A74
	public void .ctor(float ping_timeout) { }

	// RVA: 0x71E1E60 Offset: 0x71E1E60 VA: 0x71E1E60
	public int CurrentPingValue() { }

	// RVA: 0x71E1EC8 Offset: 0x71E1EC8 VA: 0x71E1EC8
	public float PingLossRate() { }

	// RVA: 0x71E1E0C Offset: 0x71E1E0C VA: 0x71E1E0C
	public bool IsReadyForReadPing() { }

	// RVA: 0x71E224C Offset: 0x71E224C VA: 0x71E224C
	private void Clear() { }

	// RVA: 0x71E22A8 Offset: 0x71E22A8 VA: 0x71E22A8
	private bool IsTimeOut() { }

	// RVA: 0x71E230C Offset: 0x71E230C VA: 0x71E230C
	private void RequestPing() { }

	// RVA: 0x71E28A8 Offset: 0x71E28A8 VA: 0x71E28A8
	private void OnMsgPingRes(S2C_UDP_Ping_Res msg) { }

	// RVA: 0x71E2A50 Offset: 0x71E2A50 VA: 0x71E2A50
	private void PushPingPack(int sendCount) { }

	// RVA: 0x71E2B60 Offset: 0x71E2B60 VA: 0x71E2B60
	private void PushPingValue(int value) { }

	// RVA: 0x71E1CD8 Offset: 0x71E1CD8 VA: 0x71E1CD8
	public void Update() { }

	// RVA: 0x71E24F8 Offset: 0x71E24F8 VA: 0x71E24F8
	public bool Send(uint messageID, UDPClientMessageBase msg, byte sendOption = 0, bool cacheMsgAnyWay = false) { }

	// RVA: 0x71E2E84 Offset: 0x71E2E84 VA: 0x71E2E84 Slot: 5
	public void OnConnected(bool result) { }

	// RVA: 0x71E30FC Offset: 0x71E30FC VA: 0x71E30FC Slot: 6
	public void OnDisconnected(DisconnectedReason reason = 0) { }

	// RVA: 0x71E321C Offset: 0x71E321C VA: 0x71E321C Slot: 7
	public void OnPingSent(int lastSentTime) { }

	// RVA: 0x71E3324 Offset: 0x71E3324 VA: 0x71E3324 Slot: 8
	public void OnPingReceiveTimeout() { }

	// RVA: 0x71E3328 Offset: 0x71E3328 VA: 0x71E3328 Slot: 9
	public void OnReconnect() { }

	// RVA: 0x71E332C Offset: 0x71E332C VA: 0x71E332C Slot: 10
	protected virtual void HandleRecvPacket() { }
}
