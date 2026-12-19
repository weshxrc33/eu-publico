// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ServiceClient2 // TypeDefIndex: 32108
{

	// Fields
	private TCPSession2 m_TCPSession; // 0x10
	private Queue<TCPMsgPacket> m_RecvTCPMsgList; // 0x18
	private string m_LogTag; // 0x20
	protected NetworkMessageDispatcher m_MessageDispatcher; // 0x28
	private string m_Token; // 0x30
	private ISessionHanlder m_Hanlder; // 0x38
	public float StartConnectTime; // 0x40
	private Queue<Action> m_EventMQ; // 0x48
	private EMsgHandleMode m_MsgHandleMode; // 0x50
	private Dictionary<int, Dictionary<int, Type>> m_MessageSubDataTypes; // 0x58
	public static bool UnserializeMessageContentInThread; // 0x0
	public static JsonData BackendTcpLogJsonData; // 0x8
	private static readonly byte[] s_EmptyNotifyContent; // 0x10

	// Methods

	// RVA: 0x551D6F8 Offset: 0x551D6F8 VA: 0x551D6F8
	public void .ctor(string token, string tag, AccessValidInfo accessValidInfo, ISessionHanlder sessionHanlder, bool needInitWatermark = false) { }

	// RVA: 0x551DEAC Offset: 0x551DEAC VA: 0x551DEAC
	public void OpenUTCTime(bool state) { }

	// RVA: 0x551DFBC Offset: 0x551DFBC VA: 0x551DFBC
	public void SetInitWatermark(bool enabled, string key) { }

	// RVA: 0x551E0E8 Offset: 0x551E0E8 VA: 0x551E0E8
	public string ConsumeLastConnectException() { }

	// RVA: 0x551E1EC Offset: 0x551E1EC VA: 0x551E1EC
	private void OnSocketConnected(bool result) { }

	// RVA: 0x551E3E8 Offset: 0x551E3E8 VA: 0x551E3E8
	private void OnTCPException() { }

	// RVA: 0x551E590 Offset: 0x551E590 VA: 0x551E590
	public bool Connect(string addr, int port) { }

	// RVA: 0x551F064 Offset: 0x551F064 VA: 0x551F064
	public bool Send(byte cmd, byte[] data, int byteCount, byte region) { }

	// RVA: 0x551F518 Offset: 0x551F518 VA: 0x551F518
	public void SetMsgHandleType(EMsgHandleMode mode) { }

	// RVA: 0x551F578 Offset: 0x551F578 VA: 0x551F578
	public void RegisterMessageSubDataType(int packetCmd, int messageSubCmd, Type messageSubDataType) { }

	// RVA: 0x551F71C Offset: 0x551F71C VA: 0x551F71C
	public void Update() { }

	// RVA: 0x551FA08 Offset: 0x551FA08 VA: 0x551FA08
	private void HandleRecvPacket() { }

	// RVA: 0x5520580 Offset: 0x5520580 VA: 0x5520580
	private static bool UseIMessageFastPath(Type type) { }

	// RVA: 0x55206B8 Offset: 0x55206B8 VA: 0x55206B8
	private void UnSerializeHandlerInThread(TCPMsgPacket packet) { }

	// RVA: 0x5520A3C Offset: 0x5520A3C VA: 0x5520A3C
	private bool VerifyNotifySignature(TCPMsgPacket packet, MessageNotify msg) { }

	// RVA: 0x551FD68 Offset: 0x551FD68 VA: 0x551FD68
	private void HandleMsg(TCPMsgPacket packet) { }

	// RVA: -1 Offset: -1
	public void RegisterHandler<T>(uint cmd, NetworkMessageDispatcher.NetworkMessageHandler<T> handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AA218 Offset: 0x79AA218 VA: 0x79AA218
	|-ServiceClient2.RegisterHandler<object>
	|
	|-RVA: 0x79AA288 Offset: 0x79AA288 VA: 0x79AA288
	|-ServiceClient2.RegisterHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5520FF4 Offset: 0x5520FF4 VA: 0x5520FF4
	public void Close(bool notify = false) { }

	// RVA: 0x55214B8 Offset: 0x55214B8 VA: 0x55214B8
	public bool Closed() { }

	// RVA: 0x5521958 Offset: 0x5521958 VA: 0x5521958
	public bool Connected() { }

	// RVA: 0x5521A44 Offset: 0x5521A44 VA: 0x5521A44
	public bool ConnectPending() { }

	// RVA: 0x5521B30 Offset: 0x5521B30 VA: 0x5521B30
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x5521D54 Offset: 0x5521D54 VA: 0x5521D54
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5521DD8 Offset: 0x5521DD8 VA: 0x5521DD8
	private void <OnTCPException>b__17_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 32107
{

	// Fields
	public ServiceClient2 <>4__this; // 0x10
	public bool result; // 0x18

	// Methods

	// RVA: 0x551E3E0 Offset: 0x551E3E0 VA: 0x551E3E0
	public void .ctor() { }

	// RVA: 0x5521F50 Offset: 0x5521F50 VA: 0x5521F50
	internal void <OnSocketConnected>b__0() { }
}
