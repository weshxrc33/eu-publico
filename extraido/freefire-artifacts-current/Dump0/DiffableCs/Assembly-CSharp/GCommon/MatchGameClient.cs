// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class MatchGameClient : NetworkClient, ISessionHanlder // TypeDefIndex: 39055
{

	// Fields
	protected INetworkSession m_UDPSession; // 0x20
	protected MemoryStream m_SendMemoryStream; // 0x28
	protected MemoryStream m_RecvMemoryStream; // 0x30
	protected FastBinaryReader m_BinaryReader; // 0x38
	protected FastBinaryWriter m_BinaryWriter; // 0x40
	protected MemoryStream m_PriDataMemoryStream; // 0x48
	protected FastBinaryReader m_PriDataBinaryReader; // 0x50
	protected List<UDPMsgPacket> m_RecvUDPMsgList; // 0x58
	protected List<UDPMsgPacket> m_RecvUDPMsgListToRemove; // 0x60
	protected Queue<UDPClientMessageBase> m_UnSerializedMsgList; // 0x68
	protected Queue<ushort> m_UnSerializedMsgCmdList; // 0x70
	protected Queue<UDPMsgPacket> m_UnSerializedMsgPacketList; // 0x78
	protected List<UDPClientMessageBase> m_HandleMsgList; // 0x80
	protected List<ushort> m_HandleMsgCmdList; // 0x88
	protected List<UDPMsgPacket> m_HandleMsgPacketList; // 0x90
	protected Dictionary<ushort, float> m_HandleMsgPacketRecTime; // 0x98
	protected List<int> m_HandleMsgPacketListToRemove; // 0xA0
	protected ISessionHanlder m_SessionHandler; // 0xA8
	protected float m_LastRecvPingPacketTime; // 0xB0
	protected float m_LastRecvAnyPacketTime; // 0xB4
	protected bool m_UseMUDP; // 0xB8
	protected Thread m_UnSerializeMsgThread; // 0xC0
	protected Thread m_SerializeMsgThread; // 0xC8
	protected AutoResetEvent m_SendMsgGotSignal; // 0xD0
	protected MobileReplayManager m_ReplayMgr; // 0xD8
	protected KillCamManager m_KillCamMgr; // 0xE0
	protected bool m_ReplayUsingOptimized1P; // 0xE8
	public int LastHandledRecvPacketCnt; // 0xEC
	public ulong m_RudpMaxDelayTime; // 0xF0
	public ulong m_RudpAllDelayTime; // 0xF8
	public ulong m_RudpAllDelayProcessTime; // 0x100
	public ulong m_RudpReceivedCount; // 0x108
	public ulong m_RudpDelayReceivedCount; // 0x110
	protected HashSet<ushort> m_DelayedRudpOrderId; // 0x118
	public List<ushort> m_CurFrameHandleMsgCmdList; // 0x120
	public float m_CurFrameHandleTime; // 0x128
	public List<ushort> m_LastFrameHandleMsgCmdList; // 0x130
	public float m_LastFrameHandleTime; // 0x138
	protected bool m_CanDisableHandleUDPPackets; // 0x13C
	protected bool m_HandleUDPPackets; // 0x13D
	protected bool m_HandleUDPPacketsTimeLimit; // 0x13E
	protected bool m_HandleUDPPacketsWaitTimeMaxMs; // 0x13F
	private FTimer m_Timer; // 0x140
	protected bool mEnableUnSerializeRudpMsgThread; // 0x148
	protected bool mEnableSerializeRudpMsgThread; // 0x149
	protected bool mHasUnserializeException; // 0x14A
	protected HashSet<uint> m_UdpCmdHandleAtFrameEndList; // 0x150
	private ushort m_lastRudpOrderID; // 0x158
	private ushort m_lastRudpCmd; // 0x15A
	private bool m_HasCleared; // 0x15C
	private Dictionary<uint, List<S2C_C2S_RUDP_SPLITTED_DATAGRAM>> m_cachedSplittedDatagram; // 0x160
	private MemoryStream m_splittedMsgStream; // 0x168
	private BinaryWriter m_splittedMsgWriter; // 0x170
	private FastBinaryReader m_splittedMsgReader; // 0x178
	protected Queue<UDPClientMessageBase> m_SendMsgQueue; // 0x180
	protected Queue<ulong> m_SendMsgCmdQueue; // 0x188

	// Properties
	public bool HasUnserializeException { get; set; }
	public float MLastRecvPingPacketTime { get; }
	public float MLastRecvAnyPacketTime { get; }

	// Methods

	// RVA: 0x71C312C Offset: 0x71C312C VA: 0x71C312C
	public bool get_HasUnserializeException() { }

	// RVA: 0x71C3134 Offset: 0x71C3134 VA: 0x71C3134
	public void set_HasUnserializeException(bool value) { }

	// RVA: 0x71C313C Offset: 0x71C313C VA: 0x71C313C
	public void .ctor(ISessionHanlder sessionHanlder) { }

	// RVA: 0x71C44DC Offset: 0x71C44DC VA: 0x71C44DC
	protected void StartUnSerializeMsgThread() { }

	// RVA: 0x71C45E8 Offset: 0x71C45E8 VA: 0x71C45E8
	protected void StartSerializeMsgThread() { }

	// RVA: 0x71C471C Offset: 0x71C471C VA: 0x71C471C Slot: 4
	public override void Close(bool isSendNotification = true) { }

	// RVA: 0x71C49C0 Offset: 0x71C49C0 VA: 0x71C49C0
	public void ResetIsPendingResend() { }

	// RVA: 0x71C4A48 Offset: 0x71C4A48 VA: 0x71C4A48
	public void SetKeepAliveInterval(double interval) { }

	// RVA: 0x71C4B14 Offset: 0x71C4B14 VA: 0x71C4B14
	public void SetSessionSecretKey(byte[] key) { }

	// RVA: 0x71C4BE4 Offset: 0x71C4BE4 VA: 0x71C4BE4
	public void ActivateSessionSecretKey(bool enable, bool cmdCipher) { }

	// RVA: 0x71C4CC8 Offset: 0x71C4CC8 VA: 0x71C4CC8
	public void ClearRudpLog() { }

	// RVA: 0x71C4CE8 Offset: 0x71C4CE8 VA: 0x71C4CE8
	public void SaveLastPing() { }

	// RVA: 0x71C4DB8 Offset: 0x71C4DB8 VA: 0x71C4DB8
	public int GetLastPing() { }

	// RVA: 0x71C4E88 Offset: 0x71C4E88 VA: 0x71C4E88
	public void CanDisableNetworkProcess(bool enable) { }

	// RVA: 0x71C4E90 Offset: 0x71C4E90 VA: 0x71C4E90
	public void EnableNetworkProcess(bool enable) { }

	// RVA: 0x71C4E98 Offset: 0x71C4E98 VA: 0x71C4E98
	public void EnableNetworkLimitTime(bool enable) { }

	// RVA: 0x71C4EA0 Offset: 0x71C4EA0 VA: 0x71C4EA0
	public void EnableNetworkWaitTimeMax(bool enable) { }

	// RVA: 0x71C4EA8 Offset: 0x71C4EA8 VA: 0x71C4EA8
	public void SetNetworkLimitTime(uint milliSeconds) { }

	// RVA: 0x71C4F38 Offset: 0x71C4F38 VA: 0x71C4F38 Slot: 10
	public virtual void Update() { }

	// RVA: 0x71C5308 Offset: 0x71C5308 VA: 0x71C5308 Slot: 8
	public void OnPingReceiveTimeout() { }

	// RVA: 0x71C53E4 Offset: 0x71C53E4 VA: 0x71C53E4 Slot: 9
	public void OnReconnect() { }

	// RVA: 0x71C54D8 Offset: 0x71C54D8 VA: 0x71C54D8 Slot: 11
	public virtual bool Send(uint messageID, UDPClientMessageBase msg, byte sendOption = 0, bool cacheMsgAnyWay = false) { }

	// RVA: 0x71C5AA8 Offset: 0x71C5AA8 VA: 0x71C5AA8 Slot: 12
	public virtual void OnConnected(bool result) { }

	// RVA: 0x71C5C94 Offset: 0x71C5C94 VA: 0x71C5C94 Slot: 13
	public virtual void OnDisconnected(DisconnectedReason reason) { }

	// RVA: 0x71C5E48 Offset: 0x71C5E48 VA: 0x71C5E48 Slot: 14
	public virtual void OnPingSent(int lastSentTime) { }

	// RVA: 0x71C5F18 Offset: 0x71C5F18 VA: 0x71C5F18 Slot: 15
	protected virtual UDPMsgPacket OnSplittedDatagram(S2C_C2S_RUDP_SPLITTED_DATAGRAM msg, ref UDPClientMessageBase bigMsg) { }

	// RVA: 0x71C64B8 Offset: 0x71C64B8 VA: 0x71C64B8
	public void OnApplicationQuit() { }

	// RVA: 0x71C4798 Offset: 0x71C4798 VA: 0x71C4798
	private void ClearThreadAndSignal() { }

	// RVA: 0x71C64BC Offset: 0x71C64BC VA: 0x71C64BC
	protected void OnSerializeMessageThread() { }

	// RVA: 0x71C6BFC Offset: 0x71C6BFC VA: 0x71C6BFC
	protected void OnUnSerializeMessageThread() { }

	// RVA: 0x71C7A04 Offset: 0x71C7A04 VA: 0x71C7A04
	protected void GetHandleMsgList(List<UDPClientMessageBase> msgList, List<ushort> cmdList, List<UDPMsgPacket> packetList) { }

	// RVA: 0x71C7E00 Offset: 0x71C7E00 VA: 0x71C7E00
	public void ForceUpdateLastRecPingPacketTime() { }

	// RVA: 0x71C7E34 Offset: 0x71C7E34 VA: 0x71C7E34
	public void ResetLastRudpOrderID() { }

	// RVA: 0x71C7E3C Offset: 0x71C7E3C VA: 0x71C7E3C Slot: 16
	protected virtual void HandleRecvPacket() { }

	// RVA: 0x71C9158 Offset: 0x71C9158 VA: 0x71C9158 Slot: 17
	protected virtual void HandleRecvPacketOld() { }

	// RVA: 0x71CA3C4 Offset: 0x71CA3C4 VA: 0x71CA3C4
	protected void OnNetworkChanged(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x71CA498 Offset: 0x71CA498 VA: 0x71CA498 Slot: 18
	public virtual void DebugForceReconnect() { }

	// RVA: 0x71CA49C Offset: 0x71CA49C VA: 0x71CA49C
	public float get_MLastRecvPingPacketTime() { }

	// RVA: 0x71CA4A4 Offset: 0x71CA4A4 VA: 0x71CA4A4
	public float get_MLastRecvAnyPacketTime() { }

	// RVA: 0x71CA4AC Offset: 0x71CA4AC VA: 0x71CA4AC Slot: 19
	protected virtual void OnSplittedDatagramOld(S2C_C2S_RUDP_SPLITTED_DATAGRAM msg) { }

	// RVA: 0x71CA8E0 Offset: 0x71CA8E0 VA: 0x71CA8E0
	private void DispatchMsg(ushort cmd, FastBinaryReader reader, bool isDynamicSize) { }
}
