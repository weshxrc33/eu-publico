// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MultiNetworkSession : ISessionHanlder, INetworkSession, PlatformUtility.INetworkCallback // TypeDefIndex: 39064
{

	// Fields
	private Dictionary<int, MUDPSession> m_Sessions; // 0x10
	private readonly object m_SessionsLock; // 0x18
	private UDPReliableTracking m_ReliableTracking; // 0x20
	private bool m_EnableCarryAck; // 0x28
	private object m_CarryAckFlushLock; // 0x30
	private MemoryStream m_CarryAckFlushStream; // 0x38
	private BinaryWriter m_CarryAckFlushWriter; // 0x40
	private byte[] m_CarryAckFlushBits; // 0x48
	private int m_PacketId; // 0x50
	private Queue<UDPMsgPacket> m_SendPacketQueue; // 0x58
	private List<UDPMsgPacket> m_PacketToResend; // 0x60
	private Queue<UDPMsgPacket> m_RecvPacketQueue; // 0x68
	private LinkedList<UDPMsgPacket> m_PendingReliableRecvPacket; // 0x70
	private bool m_UseMUDP; // 0x78
	private ENetworkType m_ExceptionNetworkType; // 0x7C
	private bool m_CellularDisconnectedHalfway; // 0x80
	private bool m_ForceCheckCellularNoNetworkValid; // 0x81
	private bool m_TryToUseDefaultUDP; // 0x82
	private ISessionHanlder m_SessionHandler; // 0x88
	private object m_Locker; // 0x90
	private object m_exceptionLocker; // 0x98
	private string m_DeviceID; // 0xA0
	private const uint m_TickInterval = 10;
	private string m_EndPointIp; // 0xA8
	private int m_EndPointPort; // 0xB0
	private string m_ProxyIp; // 0xB8
	private int m_ProxyPort; // 0xC0
	private byte[] m_TargetSecretKey; // 0xC8
	private int[] m_TargetHeadSecretKey; // 0xD0
	private byte[] m_TargetProxySecretKey; // 0xD8
	private int m_Tickout; // 0xE0
	private int m_TimeOutTickCount; // 0xE4
	private int m_LastPingSentTickcount; // 0xE8
	private StringBuilder m_SendLog; // 0xF0
	private StringBuilder m_RecvLog; // 0xF8
	private bool m_Init; // 0x100
	private AutoResetEvent m_UnSerializeMsgSignalEvent; // 0x108
	private byte[] m_SessionSecretKey; // 0x110
	private bool m_SessionSecretKeyActive; // 0x118
	private int m_CmdCipherState; // 0x11C
	private int m_XorNonce; // 0x120
	private int m_LastPing; // 0x124
	private int m_A500; // 0x128
	protected bool m_ConnectProxy; // 0x12C
	private bool m_NeedKeepAlive; // 0x12D
	private double m_KeepAliveInterval; // 0x130
	private double m_LastKeepAliveTime; // 0x138
	private MemoryStream m_PingStream; // 0x140
	private FastBinaryWriter m_PingBinaryWriter; // 0x148
	private C2S_UDP_Ping_Req m_PingKeepAliveMsg; // 0x150
	private MultiNetworkSession.EReconnectState m_Reconnection; // 0x158

	// Properties
	public UDPReliableTracking SharedReliableTracking { get; set; }
	public bool EnableCarryAck { get; }

	// Methods

	// RVA: 0x71D4F0C Offset: 0x71D4F0C VA: 0x71D4F0C
	public UDPReliableTracking get_SharedReliableTracking() { }

	// RVA: 0x71D4F14 Offset: 0x71D4F14 VA: 0x71D4F14
	private void set_SharedReliableTracking(UDPReliableTracking value) { }

	// RVA: 0x71D237C Offset: 0x71D237C VA: 0x71D237C
	public bool get_EnableCarryAck() { }

	// RVA: 0x71C4020 Offset: 0x71C4020 VA: 0x71C4020
	public void .ctor(bool need_keep_alive = true, ISessionHanlder cb) { }

	// RVA: 0x71D4F1C Offset: 0x71D4F1C VA: 0x71D4F1C
	public void InitSession(MUDPSession sess) { }

	// RVA: 0x71D52F4 Offset: 0x71D52F4 VA: 0x71D52F4 Slot: 12
	public void SetKeepAliveInterval(double interval) { }

	// RVA: 0x71D52FC Offset: 0x71D52FC VA: 0x71D52FC Slot: 13
	public void SetSessionSecretKey(byte[] key) { }

	// RVA: 0x71D5610 Offset: 0x71D5610 VA: 0x71D5610 Slot: 14
	public void ActivateSessionSecretKey(bool enable, bool cmdCipher) { }

	// RVA: 0x71CDDB8 Offset: 0x71CDDB8 VA: 0x71CDDB8
	public bool IsCmdCipherActive() { }

	// RVA: 0x71CDE28 Offset: 0x71CDE28 VA: 0x71CDE28
	public void ConfirmCmdCipher() { }

	// RVA: 0x71CDE6C Offset: 0x71CDE6C VA: 0x71CDE6C
	public uint NextXorNonce() { }

	// RVA: 0x71D58E0 Offset: 0x71D58E0 VA: 0x71D58E0 Slot: 20
	public int GetLastPing() { }

	// RVA: 0x71D58E8 Offset: 0x71D58E8 VA: 0x71D58E8 Slot: 19
	public void SaveLastPing() { }

	// RVA: 0x71D59E4 Offset: 0x71D59E4 VA: 0x71D59E4 Slot: 25
	public virtual void Update() { }

	// RVA: 0x71D67A8 Offset: 0x71D67A8 VA: 0x71D67A8 Slot: 9
	public bool IsConnected() { }

	// RVA: 0x71D6E74 Offset: 0x71D6E74 VA: 0x71D6E74 Slot: 17
	public bool Connect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71D7840 Offset: 0x71D7840 VA: 0x71D7840 Slot: 18
	public void Close(bool isSendNotification = true) { }

	// RVA: 0x71D7998 Offset: 0x71D7998 VA: 0x71D7998 Slot: 10
	public void ForceToRecconnect() { }

	// RVA: 0x71D7EA8 Offset: 0x71D7EA8 VA: 0x71D7EA8 Slot: 22
	public AutoResetEvent ReceiveNewMsgSignal() { }

	// RVA: 0x71D7EB0 Offset: 0x71D7EB0 VA: 0x71D7EB0 Slot: 23
	public void CloseReceiveNewMsgSignal() { }

	// RVA: 0x71D7F04 Offset: 0x71D7F04 VA: 0x71D7F04 Slot: 11
	public void GetUDPPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x71D80F8 Offset: 0x71D80F8 VA: 0x71D80F8
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x71D8260 Offset: 0x71D8260 VA: 0x71D8260 Slot: 16
	public void Send(uint cmd, byte[] data, int byteCount, byte sendOption = 0) { }

	// RVA: 0x71D6310 Offset: 0x71D6310 VA: 0x71D6310
	private void UpdateKeepAlive() { }

	// RVA: 0x71D6910 Offset: 0x71D6910 VA: 0x71D6910
	private void UpdateResend() { }

	// RVA: 0x71D86DC Offset: 0x71D86DC VA: 0x71D86DC
	public void ResetIsPendingResend() { }

	// RVA: 0x71D86F0 Offset: 0x71D86F0 VA: 0x71D86F0 Slot: 4
	public void OnConnected(bool result) { }

	// RVA: 0x71D6D94 Offset: 0x71D6D94 VA: 0x71D6D94 Slot: 5
	public void OnDisconnected(DisconnectedReason reason) { }

	// RVA: 0x71D0A78 Offset: 0x71D0A78 VA: 0x71D0A78
	public void OnSocketException(DisconnectedReason reason = 0, ENetworkType networkType = 0) { }

	// RVA: 0x71D5C64 Offset: 0x71D5C64 VA: 0x71D5C64
	private void CheckException() { }

	// RVA: 0x71D8854 Offset: 0x71D8854 VA: 0x71D8854 Slot: 6
	public void OnPingSent(int lastSentTime) { }

	// RVA: 0x71D8858 Offset: 0x71D8858 VA: 0x71D8858 Slot: 7
	public void OnPingReceiveTimeout() { }

	// RVA: 0x71D885C Offset: 0x71D885C VA: 0x71D885C Slot: 8
	public void OnReconnect() { }

	// RVA: 0x71D2490 Offset: 0x71D2490 VA: 0x71D2490
	public void GenerateAckBits(UDPMsgPacket newMsgPacket, ref ushort firstBitOrderID, byte[] outAckBits, ref int outAckBitsLen) { }

	// RVA: 0x71D2738 Offset: 0x71D2738 VA: 0x71D2738
	public void SetEnableCarryAck(bool enable) { }

	// RVA: 0x71D23A0 Offset: 0x71D23A0 VA: 0x71D23A0
	public void MarkCarryAckDirty(UDPMsgPacket newMsgPacket) { }

	// RVA: 0x71D3174 Offset: 0x71D3174 VA: 0x71D3174
	public static byte CarryAckChannelBitOf(ENetworkType type) { }

	// RVA: 0x71D8938 Offset: 0x71D8938 VA: 0x71D8938
	public byte ActiveCarryAckChannelMask() { }

	// RVA: 0x71D318C Offset: 0x71D318C VA: 0x71D318C
	public bool TryConsumeCarryAckForChannel(UDPMsgPacket packet, byte channelBit) { }

	// RVA: 0x71D4B64 Offset: 0x71D4B64 VA: 0x71D4B64
	public void FlushCarryAckIfTimeout() { }

	// RVA: 0x71D2760 Offset: 0x71D2760 VA: 0x71D2760
	public void OnMUDPPacketRecv(UDPMsgPacket newMsgPacket, ENetworkType networkType) { }

	// RVA: 0x71D8B78 Offset: 0x71D8B78 VA: 0x71D8B78 Slot: 24
	public void OnNetworkCallback(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x71D8B7C Offset: 0x71D8B7C VA: 0x71D8B7C
	private void CheckAndBindSession(ENetworkType networkType) { }

	// RVA: 0x71D8E4C Offset: 0x71D8E4C VA: 0x71D8E4C Slot: 21
	public void OnNetworkChanged(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EReconnectState // TypeDefIndex: 39063
{

	// Fields
	public int value__; // 0x0
	public const MultiNetworkSession.EReconnectState NetworkFailure = 0;
	public const MultiNetworkSession.EReconnectState NetworkRecoverCheckCellular = 1;
	public const MultiNetworkSession.EReconnectState NetworkRequest = 2;
	public const MultiNetworkSession.EReconnectState NetworkAvailable = 3;
}
