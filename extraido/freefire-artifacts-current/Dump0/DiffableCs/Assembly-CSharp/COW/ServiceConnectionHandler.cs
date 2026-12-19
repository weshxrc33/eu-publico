// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ServiceConnectionHandler : ISessionHanlder, ISessionMonitor // TypeDefIndex: 14421
{

	// Fields
	protected ServiceClient2 m_Client; // 0x10
	protected string m_Addr; // 0x18
	protected int m_Port; // 0x20
	public bool m_IsConfirmed; // 0x24
	protected ServiceConnectionHandler.ReconnectInfo m_ReconnectInfo; // 0x28
	protected bool m_NeedLogout; // 0x30
	protected EAccount.Proto m_DisconnectByServerReason; // 0x34
	protected string m_LogTag; // 0x38
	public uint DisconnectCount; // 0x40
	public string m_Token; // 0x48
	protected AntiAddicHistoryInfo m_AntiAddicHistoryInfo; // 0x50
	public bool IsQuickReconnecting; // 0x58
	protected bool m_HasEverConfirmed; // 0x59
	private AccessValidInfo m_AccessValidInfo; // 0x60

	// Methods

	// RVA: 0x161FA64 Offset: 0x161FA64 VA: 0x161FA64
	public void .ctor(string token, string logTag, AntiAddicHistoryInfo antiAddicHistoryInfo, AccessValidInfo accessValidInfo, bool needInitWatermark = false) { }

	[IDTag(1)]
	// RVA: 0x1625D28 Offset: 0x1625D28 VA: 0x1625D28
	public void Connect() { }

	// RVA: 0x1625FFC Offset: 0x1625FFC VA: 0x1625FFC
	public void SetInitWatermark(bool enabled, string key) { }

	[IDTag(0)]
	// RVA: 0x1625D88 Offset: 0x1625D88 VA: 0x1625D88
	public bool Connect(string addr, int port) { }

	// RVA: 0x16263FC Offset: 0x16263FC VA: 0x16263FC Slot: 10
	public virtual void OnConnected(bool result) { }

	// RVA: 0x1626670 Offset: 0x1626670 VA: 0x1626670
	public void QuickReconnect() { }

	// RVA: 0x1626CD8 Offset: 0x1626CD8 VA: 0x1626CD8
	private void CheckConnectPendingTimeout(float gameTime) { }

	// RVA: 0x1626F44 Offset: 0x1626F44 VA: 0x1626F44
	public void Update(float gameTime) { }

	// RVA: 0x1627188 Offset: 0x1627188 VA: 0x1627188
	public void Close() { }

	// RVA: 0x16271F8 Offset: 0x16271F8 VA: 0x16271F8
	public void Destroy() { }

	// RVA: 0x1627278 Offset: 0x1627278 VA: 0x1627278 Slot: 11
	public virtual void OnPingSent(int lastSentTime) { }

	// RVA: 0x16272D4 Offset: 0x16272D4 VA: 0x16272D4 Slot: 12
	public virtual void OnPingReceiveTimeout() { }

	// RVA: 0x1627328 Offset: 0x1627328 VA: 0x1627328 Slot: 13
	public virtual void OnReconnect() { }

	[IDTag(1)]
	// RVA: 0x162737C Offset: 0x162737C VA: 0x162737C Slot: 5
	public void OnDisconnected(DisconnectedReason reason = 0) { }

	[IDTag(0)]
	// RVA: 0x16214C0 Offset: 0x16214C0 VA: 0x16214C0 Slot: 14
	public virtual void OnDisconnected(EAccount.Proto reason) { }

	// RVA: 0x1620FCC Offset: 0x1620FCC VA: 0x1620FCC Slot: 15
	protected virtual void OnServerConfirmed(TCPEmptyMessage res) { }

	// RVA: -1 Offset: -1
	public static T MessageNotifyContentUnSerializeObject<T>(MessageNotify msg) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AA548 Offset: 0x79AA548 VA: 0x79AA548
	|-ServiceConnectionHandler.MessageNotifyContentUnSerializeObject<object>
	|
	|-RVA: 0x79AA980 Offset: 0x79AA980 VA: 0x79AA980
	|-ServiceConnectionHandler.MessageNotifyContentUnSerializeObject<ulong>
	|
	|-RVA: 0x79AADF0 Offset: 0x79AADF0 VA: 0x79AADF0
	|-ServiceConnectionHandler.MessageNotifyContentUnSerializeObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1627B74 Offset: 0x1627B74 VA: 0x1627B74
	public void SendAntiAddictionInfo(EAntiAddiction.Proto proto) { }

	// RVA: 0x1627454 Offset: 0x1627454 VA: 0x1627454
	private static void StampTRPolicyRegion(AntiAddictionInitReq req) { }

	// RVA: 0x1626BD8 Offset: 0x1626BD8 VA: 0x1626BD8
	public bool IsConfirmed() { }

	// RVA: 0x1627CEC Offset: 0x1627CEC VA: 0x1627CEC
	public bool Send(EProtocol.Proto cmdType, ProtoReq message, byte regionID = 0, object backendLogData) { }

	// RVA: 0x16280E8 Offset: 0x16280E8 VA: 0x16280E8
	public string CheckProtoType(EProtocol.Proto cmd, uint res_cmd) { }

	// RVA: 0x1628CF8 Offset: 0x1628CF8 VA: 0x1628CF8
	public bool NeedLogout() { }

	// RVA: 0x1628D50 Offset: 0x1628D50 VA: 0x1628D50
	public EAccount.Proto GetDisconnectionReason() { }

	// RVA: 0x1621E9C Offset: 0x1621E9C VA: 0x1621E9C Slot: 16
	public virtual EServiceHandler GetServiceHandlerName() { }

	// RVA: 0x1628DA8 Offset: 0x1628DA8 VA: 0x1628DA8
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x1628E20 Offset: 0x1628E20 VA: 0x1628E20 Slot: 9
	public bool OnHandlePacket(TCPMsgPacket tcpPacket, object tcpMsg) { }

	// RVA: 0x1628E94 Offset: 0x1628E94 VA: 0x1628E94
	public void SetServiceClientMsgHandleMode(EMsgHandleMode mode) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class ReconnectInfo // TypeDefIndex: 14420
{

	// Fields
	public bool NeedReconnected; // 0x10
	public float NextReconnectTime; // 0x14
	public int ReconnectCount; // 0x18
	public string LogTag; // 0x20

	// Methods

	// RVA: 0x1626090 Offset: 0x1626090 VA: 0x1626090
	public void TryReconnect() { }

	// RVA: 0x1620C40 Offset: 0x1620C40 VA: 0x1620C40
	public void Reset(bool isDeep) { }

	// RVA: 0x1625CBC Offset: 0x1625CBC VA: 0x1625CBC
	public void .ctor() { }
}
