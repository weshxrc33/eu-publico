// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class MUDPSession : NetworkSession, IUDPSession // TypeDefIndex: 39059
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
	private object m_HelloPacketLock; // 0xB0
	private MUDPSession.HelloData m_HelloPacket; // 0xB8
	private Queue<UDPMsgPacket> m_SendPacketQueue; // 0xC0
	private double m_MaxDeactiveTime; // 0xC8
	private object m_LastAliveTimeLock; // 0xD0
	private double m_LastAliveTime; // 0xD8
	private bool m_NeedKeepAlive; // 0xE0
	private MemoryStream m_AckStream; // 0xE8
	private BinaryWriter m_AckWriter; // 0xF0
	private byte[] m_AckBitsCopy; // 0xF8
	private object m_SocketExceptionLock; // 0x100
	private bool m_IsSocketRaiseException; // 0x108
	private bool m_NeedReconnectFlag; // 0x109
	private double m_ReconnectEndTime; // 0x110
	private string m_SessionKey; // 0x118
	private string m_Addr; // 0x120
	private bool m_HasConnected; // 0x128
	public static bool DebugDropAll; // 0x2
	[CompilerGenerated]
	private ENetworkType <NetworkType>k__BackingField; // 0x12C
	[CompilerGenerated]
	private EClientState <ClientState>k__BackingField; // 0x130
	public bool NetworkAvailableFromMonitor; // 0x134
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; // 0x135
	private byte[] m_DecTempBuffer; // 0x138
	private TeaDecTempBuffer m_DecBuffer; // 0x140
	private byte[] m_EncTempBuffer; // 0x148
	private TeaEncTempBuffer m_EncBuffer; // 0x150
	private byte[] m_ZipWorkingBuffer; // 0x158
	private byte[] m_ZipOutputBuffer; // 0x160
	private GZipInputStream m_GZipInputStream; // 0x168
	[CompilerGenerated]
	private MultiNetworkSession <ParentMultiNetworkSession>k__BackingField; // 0x170
	private string m_DeviceID; // 0x178
	private List<UDPMsgPacket> m_PacketToResend; // 0x180
	private MUDPConnectionTracking m_ConnectionTracking; // 0x188
	private Nullable<bool> m_IPV6Only; // 0x190
	private byte[] m_Nat64Prefix; // 0x198
	private byte[] m_TargetSecretKey; // 0x1A0
	private int[] m_TargetHeadSecretKey; // 0x1A8
	private byte[] m_TargetProxySecretKey; // 0x1B0
	private byte[] m_SessionSecretKey; // 0x1B8
	private bool m_SessionSecretKeyActive; // 0x1C0
	private bool m_ForceUseDefaultUDP; // 0x1C1
	private MemoryStream m_sendSplitStream; // 0x1C8
	private FastBinaryWriter m_sendSplitWriter; // 0x1D0
	private S2C_C2S_RUDP_SPLITTED_DATAGRAM m_splittedDatagram; // 0x1D8
	private List<byte> m_splittedDatagramBuf; // 0x1E0
	private uint m_datagramID; // 0x1E8
	private Random m_Random; // 0x1F0

	// Properties
	public ENetworkType NetworkType { get; set; }
	public EClientState ClientState { get; set; }
	public bool IsInitialized { get; set; }
	public byte[] DecTempBuffer { get; }
	public TeaDecTempBuffer DecBuffer { get; }
	public byte[] EncTempBuffer { get; }
	public TeaEncTempBuffer EncBuffer { get; }
	public byte[] ZipWorkingBuffer { get; }
	public byte[] ZipOutputBuffer { get; }
	public GZipInputStream GZipInputStream { get; }
	public MultiNetworkSession ParentMultiNetworkSession { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71CBA44 Offset: 0x71CBA44 VA: 0x71CBA44
	public ENetworkType get_NetworkType() { }

	[CompilerGenerated]
	// RVA: 0x71CBA4C Offset: 0x71CBA4C VA: 0x71CBA4C
	private void set_NetworkType(ENetworkType value) { }

	[CompilerGenerated]
	// RVA: 0x71CBA54 Offset: 0x71CBA54 VA: 0x71CBA54
	public EClientState get_ClientState() { }

	[CompilerGenerated]
	// RVA: 0x71CBA5C Offset: 0x71CBA5C VA: 0x71CBA5C
	private void set_ClientState(EClientState value) { }

	[CompilerGenerated]
	// RVA: 0x71CBA64 Offset: 0x71CBA64 VA: 0x71CBA64
	public bool get_IsInitialized() { }

	[CompilerGenerated]
	// RVA: 0x71CBA6C Offset: 0x71CBA6C VA: 0x71CBA6C
	private void set_IsInitialized(bool value) { }

	// RVA: 0x71CBA74 Offset: 0x71CBA74 VA: 0x71CBA74 Slot: 18
	public byte[] get_DecTempBuffer() { }

	// RVA: 0x71CBA7C Offset: 0x71CBA7C VA: 0x71CBA7C Slot: 19
	public TeaDecTempBuffer get_DecBuffer() { }

	// RVA: 0x71CBA84 Offset: 0x71CBA84 VA: 0x71CBA84 Slot: 20
	public byte[] get_EncTempBuffer() { }

	// RVA: 0x71CBA8C Offset: 0x71CBA8C VA: 0x71CBA8C Slot: 14
	public TeaEncTempBuffer get_EncBuffer() { }

	// RVA: 0x71CBA94 Offset: 0x71CBA94 VA: 0x71CBA94 Slot: 16
	public byte[] get_ZipWorkingBuffer() { }

	// RVA: 0x71CBB40 Offset: 0x71CBB40 VA: 0x71CBB40 Slot: 15
	public byte[] get_ZipOutputBuffer() { }

	// RVA: 0x71CBBEC Offset: 0x71CBBEC VA: 0x71CBBEC Slot: 17
	public GZipInputStream get_GZipInputStream() { }

	[CompilerGenerated]
	// RVA: 0x71CBCAC Offset: 0x71CBCAC VA: 0x71CBCAC
	public MultiNetworkSession get_ParentMultiNetworkSession() { }

	[CompilerGenerated]
	// RVA: 0x71CBCB4 Offset: 0x71CBCB4 VA: 0x71CBCB4
	public void set_ParentMultiNetworkSession(MultiNetworkSession value) { }

	// RVA: 0x71CBCC0 Offset: 0x71CBCC0 VA: 0x71CBCC0
	public void .ctor(MultiNetworkSession session, string deviceId, ENetworkType type, bool need_keep_alive = true) { }

	// RVA: 0x71CC0CC Offset: 0x71CC0CC VA: 0x71CC0CC Slot: 4
	public override bool IsConnected() { }

	// RVA: 0x71CC100 Offset: 0x71CC100 VA: 0x71CC100
	private bool CreateAndConnectSocket(IPEndPoint endPoint, bool isReconnect = false) { }

	// RVA: 0x71CC76C Offset: 0x71CC76C VA: 0x71CC76C
	public void ForceToUseDefaultUDP() { }

	// RVA: 0x71CC778 Offset: 0x71CC778 VA: 0x71CC778
	public void ForceToRecconnect() { }

	// RVA: 0x71CC920 Offset: 0x71CC920 VA: 0x71CC920
	private bool CheckReconnect() { }

	// RVA: 0x71CCAA0 Offset: 0x71CCAA0 VA: 0x71CCAA0
	private void InvokeConnectionResult() { }

	// RVA: 0x71CCB78 Offset: 0x71CCB78 VA: 0x71CCB78
	private void UpdateSessionKey(string key, string addr) { }

	// RVA: 0x71CCC68 Offset: 0x71CCC68 VA: 0x71CCC68 Slot: 11
	protected override bool OnConnect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71CCC70 Offset: 0x71CCC70 VA: 0x71CCC70
	public bool MConnect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false) { }

	// RVA: 0x71CDAE4 Offset: 0x71CDAE4 VA: 0x71CDAE4
	public void SetSecretKey(byte[] key) { }

	// RVA: 0x71CDAF0 Offset: 0x71CDAF0 VA: 0x71CDAF0 Slot: 21
	public byte[] GetSecretKey() { }

	// RVA: 0x71CDAF8 Offset: 0x71CDAF8 VA: 0x71CDAF8
	public void SetSessionSecretKey(byte[] key) { }

	// RVA: 0x71CDB5C Offset: 0x71CDB5C VA: 0x71CDB5C
	public void ActivateSessionSecretKey(bool enable) { }

	// RVA: 0x71CDB9C Offset: 0x71CDB9C VA: 0x71CDB9C Slot: 26
	public void ConfirmSessionSecretKey() { }

	// RVA: 0x71CDBD0 Offset: 0x71CDBD0 VA: 0x71CDBD0 Slot: 24
	public byte[] GetPayloadKey(ushort cmd) { }

	// RVA: 0x71CDC88 Offset: 0x71CDC88 VA: 0x71CDC88 Slot: 25
	public byte[] GetFallbackPayloadKey(ushort cmd) { }

	// RVA: 0x71CDD48 Offset: 0x71CDD48 VA: 0x71CDD48 Slot: 27
	public bool IsCmdCipherActive() { }

	// RVA: 0x71CDE08 Offset: 0x71CDE08 VA: 0x71CDE08 Slot: 28
	public void ConfirmCmdCipher() { }

	// RVA: 0x71CDE3C Offset: 0x71CDE3C VA: 0x71CDE3C Slot: 29
	public uint NextXorNonce() { }

	// RVA: 0x71CDE8C Offset: 0x71CDE8C VA: 0x71CDE8C
	public void SetHeadSecretKey(int[] key) { }

	// RVA: 0x71CDF1C Offset: 0x71CDF1C VA: 0x71CDF1C Slot: 22
	public int[] GetHeadSecretKey() { }

	// RVA: 0x71CDF24 Offset: 0x71CDF24 VA: 0x71CDF24
	public void SetProxySecretKey(byte[] key) { }

	// RVA: 0x71CDF30 Offset: 0x71CDF30 VA: 0x71CDF30 Slot: 23
	public byte[] GetProxySecretKey() { }

	// RVA: 0x71CDF38 Offset: 0x71CDF38 VA: 0x71CDF38
	public void ClearCachedIPV6State() { }

	// RVA: 0x71CDF4C Offset: 0x71CDF4C VA: 0x71CDF4C Slot: 12
	protected override void OnUpdate() { }

	// RVA: 0x71CE964 Offset: 0x71CE964 VA: 0x71CE964
	private void OnReconnectSuccess() { }

	// RVA: 0x71CEAF4 Offset: 0x71CEAF4 VA: 0x71CEAF4 Slot: 13
	protected override void OnClose() { }

	// RVA: 0x71CD7CC Offset: 0x71CD7CC VA: 0x71CD7CC
	private void SendHello() { }

	// RVA: 0x71CE490 Offset: 0x71CE490 VA: 0x71CE490
	public void SendReconnect(string sessionKey, string addr) { }

	// RVA: 0x71CEA40 Offset: 0x71CEA40 VA: 0x71CEA40
	private void UpdateResendConnectionPacket() { }

	// RVA: 0x71CF874 Offset: 0x71CF874 VA: 0x71CF874 Slot: 8
	public override void Send(uint cmd, byte[] data, int byteCount, byte sendOption = 0) { }

	// RVA: 0x71CFAE8 Offset: 0x71CFAE8 VA: 0x71CFAE8
	public void Send(UDPMsgPacket packet) { }

	// RVA: 0x71CF0E4 Offset: 0x71CF0E4 VA: 0x71CF0E4
	public void Resend(List<UDPMsgPacket> packets) { }

	// RVA: 0x71CD698 Offset: 0x71CD698 VA: 0x71CD698
	private void CreateKeepAliveThread() { }

	// RVA: 0x71CFC70 Offset: 0x71CFC70 VA: 0x71CFC70
	private void OnRecvDataThreadNoSleep() { }

	// RVA: 0x71D0B70 Offset: 0x71D0B70 VA: 0x71D0B70
	private void OnRecvDataThread() { }

	// RVA: 0x71D02BC Offset: 0x71D02BC VA: 0x71D02BC
	private void HandleRecv(BinaryReader binaryReader) { }

	// RVA: 0x71D141C Offset: 0x71D141C VA: 0x71D141C
	private void HandleRecvDatagram(BinaryReader binaryReader, int availableLength, ref bool updateMultiSessionActiveTime, ref bool needDatagramAck, ref bool needDatagramCarryAck) { }

	// RVA: 0x71D1A0C Offset: 0x71D1A0C VA: 0x71D1A0C
	private bool HandleRecvPacket(UDPMsgPacket newMsgPacket, bool isBundle, ref bool updateMultiSessionActiveTime, ref bool needDatagramAck, ref bool needDatagramCarryAck) { }

	// RVA: 0x71D2600 Offset: 0x71D2600 VA: 0x71D2600
	private void SendAck(ushort firstBitOrderID, byte[] ackOrderBits, int len) { }

	// RVA: 0x71D3018 Offset: 0x71D3018 VA: 0x71D3018
	private void TryAttachCarryAck(UDPMsgPacket packet) { }

	// RVA: 0x71D31D8 Offset: 0x71D31D8 VA: 0x71D31D8
	private void OnSendDataThread() { }

	// RVA: 0x71D3320 Offset: 0x71D3320 VA: 0x71D3320
	private void RealSendDataThread() { }

	// RVA: 0x71D444C Offset: 0x71D444C VA: 0x71D444C
	private void OnKeepAliveThread() { }

	// RVA: 0x71D4E94 Offset: 0x71D4E94 VA: 0x71D4E94
	public bool IsClosed() { }

	// RVA: 0x71CEE80 Offset: 0x71CEE80 VA: 0x71CEE80
	public void OnDisconnected() { }

	// RVA: 0x71D4EB8 Offset: 0x71D4EB8 VA: 0x71D4EB8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HelloData // TypeDefIndex: 39058
{

	// Fields
	public bool HasNewConnectionResponse; // 0x10
	public UDPMessageIDReserved Cmd; // 0x14
	public string SessionKey; // 0x18
	public string Addr; // 0x20

	// Methods

	// RVA: 0x71CC0C4 Offset: 0x71CC0C4 VA: 0x71CC0C4
	public void .ctor() { }
}
