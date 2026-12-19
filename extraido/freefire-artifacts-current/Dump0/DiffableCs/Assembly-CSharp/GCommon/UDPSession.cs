// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UDPSession : NetworkSession, IUDPSession, INetworkSession // TypeDefIndex: 39148
{

	// Fields
	public static bool UseTCPMode; // 0x0
	public static bool EnableCachedIPV6State; // 0x1
	private const int RECV_BUFF_SIZE = 512000;
	private const int SEND_BUFF_SIZE = 128000;
	private SocketClient m_UDPConnetion; // 0x80
	private IPEndPoint m_IPEndPoint; // 0x88
	private Thread m_KeepAliveThread; // 0x90
	private AutoResetEvent m_KeepAliveSignalEvent; // 0x98
	private NetworkByteStream m_RecvBuffer; // 0xA0
	private MemoryStream m_RecvMemoryStream; // 0xA8
	private Queue<UDPMsgPacket> m_RecvPacketQueue; // 0xB0
	private LinkedList<UDPMsgPacket> m_PendingReliableRecvPacket; // 0xB8
	private object m_HelloPacketLock; // 0xC0
	private UDPSession.HelloData m_HelloPacket; // 0xC8
	private bool m_EnableCarryAck; // 0xD0
	private MemoryStream m_CarryAckFlushStream; // 0xD8
	private BinaryWriter m_CarryAckFlushWriter; // 0xE0
	private byte[] m_CarryAckFlushBits; // 0xE8
	private Queue<UDPMsgPacket> m_SendPacketQueue; // 0xF0
	private double m_KeepAliveInterval; // 0xF8
	private double m_LastKeepAliveTime; // 0x100
	private MemoryStream m_PingStream; // 0x108
	private FastBinaryWriter m_PingBinaryWriter; // 0x110
	private C2S_UDP_Ping_Req m_PingKeepAliveMsg; // 0x118
	private int m_LastPingSentTickcount; // 0x120
	private double m_MaxDeactiveTime; // 0x128
	private object m_LastAliveTimeLock; // 0x130
	private double m_LastAliveTime; // 0x138
	private bool m_NeedKeepAlive; // 0x140
	private AutoResetEvent m_UnSerializeMsgSignalEvent; // 0x148
	private UDPReliableTracking m_ReliableTracking; // 0x150
	private List<UDPMsgPacket> m_PacketToResend; // 0x158
	private MemoryStream m_AckStream; // 0x160
	private BinaryWriter m_AckWriter; // 0x168
	private object m_SocketExceptionLock; // 0x170
	private bool m_IsSocketRaiseException; // 0x178
	private bool m_NeedReconnectFlag; // 0x179
	private double m_ReconnectEndTime; // 0x180
	private string m_SessionKey; // 0x188
	private bool m_HasConnected; // 0x190
	public static bool DebugDropAll; // 0x2
	private StringBuilder m_SendLog; // 0x198
	private StringBuilder m_RecvLog; // 0x1A0
	private StringBuilder m_RUDPSendLog; // 0x1A8
	private StringBuilder m_RUDPRecvLog; // 0x1B0
	private byte[] m_TargetSecretKey; // 0x1B8
	private int[] m_TargetHeadSecretKey; // 0x1C0
	private byte[] m_TargetProxySecretKey; // 0x1C8
	private byte[] m_SessionSecretKey; // 0x1D0
	private bool m_SessionSecretKeyActive; // 0x1D8
	private int m_CmdCipherState; // 0x1DC
	private int m_XorNonce; // 0x1E0
	private Nullable<bool> m_IPV6Only; // 0x1E4
	private byte[] m_Nat64Prefix; // 0x1E8
	private byte[] m_DecTempBuffer; // 0x1F0
	private TeaDecTempBuffer m_DecBuffer; // 0x1F8
	private byte[] m_EncTempBuffer; // 0x200
	private TeaEncTempBuffer m_EncBuffer; // 0x208
	private byte[] m_ZipWorkingBuffer; // 0x210
	private byte[] m_ZipOutputBuffer; // 0x218
	private GZipInputStream m_GZipInputStream; // 0x220
	private string m_DeviceID; // 0x228
	private MemoryStream m_sendSplitStream; // 0x230
	private FastBinaryWriter m_sendSplitWriter; // 0x238
	private S2C_C2S_RUDP_SPLITTED_DATAGRAM m_splittedDatagram; // 0x240
	private List<byte> m_splittedDatagramBuf; // 0x248
	private uint m_datagramID; // 0x250
	private int m_LastPing; // 0x254
	private int m_A500; // 0x258
	private Random m_Random; // 0x260

	// Properties
	public byte[] DecTempBuffer { get; }
	public TeaDecTempBuffer DecBuffer { get; }
	public byte[] EncTempBuffer { get; }
	public TeaEncTempBuffer EncBuffer { get; }
	public byte[] ZipWorkingBuffer { get; }
	public byte[] ZipOutputBuffer { get; }
	public GZipInputStream GZipInputStream { get; }

	// Methods

	// RVA: 0x71F8A0C Offset: 0x71F8A0C VA: 0x71F8A0C Slot: 18
	public byte[] get_DecTempBuffer() { }

	// RVA: 0x71F8A14 Offset: 0x71F8A14 VA: 0x71F8A14 Slot: 19
	public TeaDecTempBuffer get_DecBuffer() { }

	// RVA: 0x71F8A1C Offset: 0x71F8A1C VA: 0x71F8A1C Slot: 20
	public byte[] get_EncTempBuffer() { }

	// RVA: 0x71F8A24 Offset: 0x71F8A24 VA: 0x71F8A24 Slot: 14
	public TeaEncTempBuffer get_EncBuffer() { }

	// RVA: 0x71F8A2C Offset: 0x71F8A2C VA: 0x71F8A2C Slot: 16
	public byte[] get_ZipWorkingBuffer() { }

	// RVA: 0x71F8ADC Offset: 0x71F8ADC VA: 0x71F8ADC Slot: 15
	public byte[] get_ZipOutputBuffer() { }

	// RVA: 0x71F8B8C Offset: 0x71F8B8C VA: 0x71F8B8C Slot: 17
	public GZipInputStream get_GZipInputStream() { }

	// RVA: 0x71F8C50 Offset: 0x71F8C50 VA: 0x71F8C50
	public void .ctor(ISessionHanlder cb, bool need_keep_alive = true) { }

	// RVA: 0x71F9398 Offset: 0x71F9398 VA: 0x71F9398 Slot: 4
	public override bool IsConnected() { }

	// RVA: 0x71F93CC Offset: 0x71F93CC VA: 0x71F93CC
	private bool CreateAndConnectSocket(IPEndPoint endPoint, bool isReconnect = false) { }

	// RVA: 0x71F95A0 Offset: 0x71F95A0 VA: 0x71F95A0 Slot: 31
	public void ForceToRecconnect() { }

	// RVA: 0x71F9670 Offset: 0x71F9670 VA: 0x71F9670
	private bool CheckReconnect() { }

	// RVA: 0x71F97F0 Offset: 0x71F97F0 VA: 0x71F97F0
	private void InvokeConnectionResult() { }

	// RVA: 0x71F98C8 Offset: 0x71F98C8 VA: 0x71F98C8 Slot: 43
	public AutoResetEvent ReceiveNewMsgSignal() { }

	// RVA: 0x71F98D0 Offset: 0x71F98D0 VA: 0x71F98D0 Slot: 44
	public void CloseReceiveNewMsgSignal() { }

	// RVA: 0x71F9924 Offset: 0x71F9924 VA: 0x71F9924
	private void UpdateSessionKey(string key) { }

	// RVA: 0x71F9A30 Offset: 0x71F9A30 VA: 0x71F9A30 Slot: 11
	protected override bool OnConnect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71FA620 Offset: 0x71FA620 VA: 0x71FA620
	private void UpdateKeepAlive() { }

	// RVA: 0x71FA8D4 Offset: 0x71FA8D4 VA: 0x71FA8D4 Slot: 12
	protected override void OnUpdate() { }

	// RVA: 0x71FB5E0 Offset: 0x71FB5E0 VA: 0x71FB5E0
	private void OnReconnectSuccess() { }

	// RVA: 0x71FBDF0 Offset: 0x71FBDF0 VA: 0x71FBDF0 Slot: 13
	protected override void OnClose() { }

	// RVA: 0x71FC09C Offset: 0x71FC09C VA: 0x71FC09C Slot: 8
	public override void Send(uint cmd, byte[] data, int byteCount, byte sendOption = 0) { }

	// RVA: 0x71FB6BC Offset: 0x71FB6BC VA: 0x71FB6BC
	public void Resend(List<UDPMsgPacket> packets) { }

	// RVA: 0x71FC310 Offset: 0x71FC310 VA: 0x71FC310 Slot: 32
	public void GetUDPPackets(List<UDPMsgPacket> outPackets) { }

	// RVA: 0x71FC504 Offset: 0x71FC504 VA: 0x71FC504 Slot: 33
	public void SetKeepAliveInterval(double interval) { }

	// RVA: 0x71FC50C Offset: 0x71FC50C VA: 0x71FC50C Slot: 41
	public int GetLastPing() { }

	// RVA: 0x71FC514 Offset: 0x71FC514 VA: 0x71FC514 Slot: 40
	public void SaveLastPing() { }

	// RVA: 0x71FC610 Offset: 0x71FC610 VA: 0x71FC610
	public void SetSecretKey(byte[] key) { }

	// RVA: 0x71FC61C Offset: 0x71FC61C VA: 0x71FC61C Slot: 21
	public byte[] GetSecretKey() { }

	// RVA: 0x71FC624 Offset: 0x71FC624 VA: 0x71FC624 Slot: 34
	public void SetSessionSecretKey(byte[] key) { }

	// RVA: 0x71FC6F0 Offset: 0x71FC6F0 VA: 0x71FC6F0 Slot: 35
	public void ActivateSessionSecretKey(bool enable, bool cmdCipher) { }

	// RVA: 0x71FC750 Offset: 0x71FC750 VA: 0x71FC750 Slot: 27
	public bool IsCmdCipherActive() { }

	// RVA: 0x71FC7AC Offset: 0x71FC7AC VA: 0x71FC7AC Slot: 28
	public void ConfirmCmdCipher() { }

	// RVA: 0x71FC7C0 Offset: 0x71FC7C0 VA: 0x71FC7C0 Slot: 29
	public uint NextXorNonce() { }

	// RVA: 0x71FC7E0 Offset: 0x71FC7E0 VA: 0x71FC7E0 Slot: 26
	public void ConfirmSessionSecretKey() { }

	// RVA: 0x71FC814 Offset: 0x71FC814 VA: 0x71FC814 Slot: 24
	public byte[] GetPayloadKey(ushort cmd) { }

	// RVA: 0x71FC8CC Offset: 0x71FC8CC VA: 0x71FC8CC Slot: 25
	public byte[] GetFallbackPayloadKey(ushort cmd) { }

	// RVA: 0x71F9308 Offset: 0x71F9308 VA: 0x71F9308
	public void SetHeadSecretKey(int[] key) { }

	// RVA: 0x71FC98C Offset: 0x71FC98C VA: 0x71FC98C Slot: 22
	public int[] GetHeadSecretKey() { }

	// RVA: 0x71FC994 Offset: 0x71FC994 VA: 0x71FC994
	public void SetProxySecretKey(byte[] key) { }

	// RVA: 0x71FC9A0 Offset: 0x71FC9A0 VA: 0x71FC9A0 Slot: 23
	public byte[] GetProxySecretKey() { }

	// RVA: 0x71FA4EC Offset: 0x71FA4EC VA: 0x71FA4EC
	private void CreateKeepAliveThread() { }

	// RVA: 0x71FC9A8 Offset: 0x71FC9A8 VA: 0x71FC9A8
	private void OnRecvDataThreadNoSleep() { }

	// RVA: 0x71FD508 Offset: 0x71FD508 VA: 0x71FD508
	private void OnRecvDataThread() { }

	// RVA: 0x71FCF04 Offset: 0x71FCF04 VA: 0x71FCF04
	private void HandleRecv(BinaryReader binaryReader) { }

	// RVA: 0x71FDB58 Offset: 0x71FDB58 VA: 0x71FDB58
	private void HandleRecvDatagram(BinaryReader binaryReader, int availableLength, ref bool needDatagramAck, ref bool needDatagramCarryAck) { }

	// RVA: 0x71FE0F0 Offset: 0x71FE0F0 VA: 0x71FE0F0
	private bool HandleRecvPacket(UDPMsgPacket newMsgPacket, bool isBundle, ref bool needDatagramAck, ref bool needDatagramCarryAck) { }

	// RVA: 0x71FEB84 Offset: 0x71FEB84 VA: 0x71FEB84
	private void SendAck(ushort firstBitOrderID, byte[] ackOrderBits) { }

	// RVA: 0x71FECAC Offset: 0x71FECAC VA: 0x71FECAC
	private void OnSendDataThread() { }

	// RVA: 0x71FFE2C Offset: 0x71FFE2C VA: 0x71FFE2C
	public void ResetIsPendingResend() { }

	// RVA: 0x71FFB78 Offset: 0x71FFB78 VA: 0x71FFB78
	private void TryAttachCarryAck(UDPMsgPacket packet) { }

	// RVA: 0x71FFE3C Offset: 0x71FFE3C VA: 0x71FFE3C
	private void FlushCarryAckIfTimeout() { }

	// RVA: 0x72000A4 Offset: 0x72000A4 VA: 0x72000A4
	private void OnKeepAliveThread() { }

	// RVA: 0x7200678 Offset: 0x7200678 VA: 0x7200678 Slot: 42
	public void OnNetworkChanged(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x71FC088 Offset: 0x71FC088 VA: 0x71FC088
	public void ClearCachedIPV6State() { }

	// RVA: 0x720068C Offset: 0x720068C VA: 0x720068C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HelloData // TypeDefIndex: 39147
{

	// Fields
	public bool HasNewConnectionResponse; // 0x10
	public UDPMessageIDReserved Cmd; // 0x14
	public string SessionKey; // 0x18

	// Methods

	// RVA: 0x71F9300 Offset: 0x71F9300 VA: 0x71F9300
	public void .ctor() { }
}
