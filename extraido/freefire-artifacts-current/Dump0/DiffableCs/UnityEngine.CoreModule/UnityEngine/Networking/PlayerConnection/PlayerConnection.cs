// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Networking.PlayerConnection
[Serializable]
public class PlayerConnection : ScriptableObject // TypeDefIndex: 42697
{

	// Fields
	internal static IPlayerEditorConnectionNative connectionNative; // 0x0
	[SerializeField]
	private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents; // 0x18
	[SerializeField]
	private List<int> m_connectedPlayers; // 0x20
	private bool m_IsInitilized; // 0x28
	private static PlayerConnection s_Instance; // 0x8

	// Properties
	public static PlayerConnection instance { get; }
	public bool isConnected { get; }

	// Methods

	// RVA: 0x8DB69A4 Offset: 0x8DB69A4 VA: 0x8DB69A4
	public static PlayerConnection get_instance() { }

	// RVA: 0x8DB6BCC Offset: 0x8DB6BCC VA: 0x8DB6BCC
	public bool get_isConnected() { }

	// RVA: 0x8DB6B08 Offset: 0x8DB6B08 VA: 0x8DB6B08
	private static PlayerConnection CreateInstance() { }

	// RVA: 0x8DB6DB4 Offset: 0x8DB6DB4 VA: 0x8DB6DB4
	public void OnEnable() { }

	// RVA: 0x8DB6D1C Offset: 0x8DB6D1C VA: 0x8DB6D1C
	private IPlayerEditorConnectionNative GetConnectionNativeApi() { }

	// RVA: 0x8DB6EF8 Offset: 0x8DB6EF8 VA: 0x8DB6EF8 Slot: 4
	public void Register(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x8DB71A8 Offset: 0x8DB71A8 VA: 0x8DB71A8 Slot: 5
	public void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x8DB73B8 Offset: 0x8DB73B8 VA: 0x8DB73B8 Slot: 6
	public void RegisterConnection(UnityAction<int> callback) { }

	// RVA: 0x8DB7550 Offset: 0x8DB7550 VA: 0x8DB7550 Slot: 7
	public void RegisterDisconnection(UnityAction<int> callback) { }

	// RVA: 0x8DB75BC Offset: 0x8DB75BC VA: 0x8DB75BC Slot: 8
	public void UnregisterConnection(UnityAction<int> callback) { }

	// RVA: 0x8DB7628 Offset: 0x8DB7628 VA: 0x8DB7628 Slot: 9
	public void UnregisterDisconnection(UnityAction<int> callback) { }

	// RVA: 0x8DB7694 Offset: 0x8DB7694 VA: 0x8DB7694 Slot: 10
	public void Send(Guid messageId, byte[] data) { }

	// RVA: 0x8DB785C Offset: 0x8DB785C VA: 0x8DB785C Slot: 11
	public bool TrySend(Guid messageId, byte[] data) { }

	// RVA: 0x8DB7A24 Offset: 0x8DB7A24 VA: 0x8DB7A24
	public bool BlockUntilRecvMsg(Guid messageId, int timeout) { }

	// RVA: 0x8DB7CB4 Offset: 0x8DB7CB4 VA: 0x8DB7CB4 Slot: 12
	public void DisconnectAll() { }

	[RequiredByNativeCode]
	// RVA: 0x8DB7E04 Offset: 0x8DB7E04 VA: 0x8DB7E04
	private static void MessageCallbackInternal(IntPtr data, ulong size, ulong guid, string messageId) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB7F30 Offset: 0x8DB7F30 VA: 0x8DB7F30
	private static void ConnectedCallbackInternal(int playerId) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB8020 Offset: 0x8DB8020 VA: 0x8DB8020
	private static void DisconnectedCallback(int playerId) { }

	// RVA: 0x8DB80B8 Offset: 0x8DB80B8 VA: 0x8DB80B8
	public void .ctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 42694
{

	// Fields
	public Guid messageId; // 0x10

	// Methods

	// RVA: 0x8DB8220 Offset: 0x8DB8220 VA: 0x8DB8220
	public void .ctor() { }

	// RVA: 0x8DB8228 Offset: 0x8DB8228 VA: 0x8DB8228
	internal bool <Register>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 42695
{

	// Fields
	public Guid messageId; // 0x10

	// Methods

	// RVA: 0x8DB82A8 Offset: 0x8DB82A8 VA: 0x8DB82A8
	public void .ctor() { }

	// RVA: 0x8DB82B0 Offset: 0x8DB82B0 VA: 0x8DB82B0
	internal bool <Unregister>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 42696
{

	// Fields
	public bool msgReceived; // 0x10

	// Methods

	// RVA: 0x8DB8300 Offset: 0x8DB8300 VA: 0x8DB8300
	public void .ctor() { }

	// RVA: 0x8DB8308 Offset: 0x8DB8308 VA: 0x8DB8308
	internal void <BlockUntilRecvMsg>b__0(MessageEventArgs args) { }
}
