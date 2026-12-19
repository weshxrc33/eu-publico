// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class MobileMatchGameClient : MatchGameClient, PlatformUtility.INetworkCallback // TypeDefIndex: 14418
{

	// Fields
	private float mLastForceToReconnectTime; // 0x190
	private Dictionary<uint, S2C_C2S_RUDP_SPLITTED_DATAGRAM[]> m_cachedSplittedDatagram; // 0x198
	private MemoryStream m_splittedMsgStream; // 0x1A0
	private BinaryWriter m_splittedMsgWriter; // 0x1A8
	private FastBinaryReader m_splittedMsgReader; // 0x1B0

	// Methods

	// RVA: 0x1624520 Offset: 0x1624520 VA: 0x1624520
	public void .ctor(ISessionHanlder sessionHanlder) { }

	// RVA: 0x1624754 Offset: 0x1624754 VA: 0x1624754
	public void FixDeviceID() { }

	// RVA: 0x1624A0C Offset: 0x1624A0C VA: 0x1624A0C Slot: 12
	public override void OnConnected(bool result) { }

	// RVA: 0x1624A94 Offset: 0x1624A94 VA: 0x1624A94 Slot: 13
	public override void OnDisconnected(DisconnectedReason reason) { }

	// RVA: 0x1624B1C Offset: 0x1624B1C VA: 0x1624B1C Slot: 14
	public override void OnPingSent(int lastSentTime) { }

	// RVA: 0x1624BA4 Offset: 0x1624BA4 VA: 0x1624BA4 Slot: 20
	public void OnNetworkCallback(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after) { }

	// RVA: 0x1624FE8 Offset: 0x1624FE8 VA: 0x1624FE8 Slot: 18
	public override void DebugForceReconnect() { }

	// RVA: 0x162503C Offset: 0x162503C VA: 0x162503C Slot: 15
	protected override UDPMsgPacket OnSplittedDatagram(S2C_C2S_RUDP_SPLITTED_DATAGRAM msg, ref UDPClientMessageBase bigMsg) { }

	// RVA: 0x16255F4 Offset: 0x16255F4 VA: 0x16255F4 Slot: 4
	public override void Close(bool isSendNotification = true) { }

	// RVA: 0x16256C4 Offset: 0x16256C4 VA: 0x16256C4 Slot: 19
	protected override void OnSplittedDatagramOld(S2C_C2S_RUDP_SPLITTED_DATAGRAM msg) { }

	// RVA: 0x1625B1C Offset: 0x1625B1C VA: 0x1625B1C
	private void DispatchMsg(ushort cmd, FastBinaryReader reader, bool isDynamicSize) { }

	// RVA: 0x1625C84 Offset: 0x1625C84 VA: 0x1625C84
	public void <>iFixBaseProxy_OnConnected(bool P0) { }

	// RVA: 0x1625C8C Offset: 0x1625C8C VA: 0x1625C8C
	public void <>iFixBaseProxy_OnDisconnected(DisconnectedReason P0) { }

	// RVA: 0x1625C94 Offset: 0x1625C94 VA: 0x1625C94
	public void <>iFixBaseProxy_OnPingSent(int P0) { }

	// RVA: 0x1625C9C Offset: 0x1625C9C VA: 0x1625C9C
	public void <>iFixBaseProxy_DebugForceReconnect() { }

	// RVA: 0x1625CA4 Offset: 0x1625CA4 VA: 0x1625CA4
	public UDPMsgPacket <>iFixBaseProxy_OnSplittedDatagram(S2C_C2S_RUDP_SPLITTED_DATAGRAM P0, ref UDPClientMessageBase P1) { }

	// RVA: 0x1625CAC Offset: 0x1625CAC VA: 0x1625CAC
	public void <>iFixBaseProxy_Close(bool P0) { }

	// RVA: 0x1625CB4 Offset: 0x1625CB4 VA: 0x1625CB4
	public void <>iFixBaseProxy_OnSplittedDatagramOld(S2C_C2S_RUDP_SPLITTED_DATAGRAM P0) { }
}
