// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Networking.PlayerConnection
[Serializable]
internal class PlayerEditorConnectionEvents // TypeDefIndex: 42704
{

	// Fields
	[SerializeField]
	public List<PlayerEditorConnectionEvents.MessageTypeSubscribers> messageTypeSubscribers; // 0x10
	[SerializeField]
	public PlayerEditorConnectionEvents.ConnectionChangeEvent connectionEvent; // 0x18
	[SerializeField]
	public PlayerEditorConnectionEvents.ConnectionChangeEvent disconnectionEvent; // 0x20

	// Methods

	// RVA: 0x8DB8314 Offset: 0x8DB8314 VA: 0x8DB8314
	public void InvokeMessageIdSubscribers(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x8DB87D4 Offset: 0x8DB87D4 VA: 0x8DB87D4
	public UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId) { }

	// RVA: 0x8DB8BD8 Offset: 0x8DB8BD8 VA: 0x8DB8BD8
	public void UnregisterManagedCallback(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x8DB8D58 Offset: 0x8DB8D58 VA: 0x8DB8D58
	public void .ctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Serializable]
public class MessageEvent : UnityEvent<MessageEventArgs> // TypeDefIndex: 42698
{

	// Methods

	// RVA: 0x8DB8B80 Offset: 0x8DB8B80 VA: 0x8DB8B80
	public void .ctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Serializable]
public class ConnectionChangeEvent : UnityEvent<int> // TypeDefIndex: 42699
{

	// Methods

	// RVA: 0x8DB8E94 Offset: 0x8DB8E94 VA: 0x8DB8E94
	public void .ctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Serializable]
public class MessageTypeSubscribers // TypeDefIndex: 42700
{

	// Fields
	[SerializeField]
	private string m_messageTypeId; // 0x10
	public int subscriberCount; // 0x18
	public PlayerEditorConnectionEvents.MessageEvent messageCallback; // 0x20

	// Properties
	public Guid MessageTypeId { get; set; }

	// Methods

	// RVA: 0x8DB8278 Offset: 0x8DB8278 VA: 0x8DB8278
	public Guid get_MessageTypeId() { }

	// RVA: 0x8DB8B3C Offset: 0x8DB8B3C VA: 0x8DB8B3C
	public void set_MessageTypeId(Guid value) { }

	// RVA: 0x8DB8A94 Offset: 0x8DB8A94 VA: 0x8DB8A94
	public void .ctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 42701
{

	// Fields
	public Guid messageId; // 0x10

	// Methods

	// RVA: 0x8DB87CC Offset: 0x8DB87CC VA: 0x8DB87CC
	public void .ctor() { }

	// RVA: 0x8DB8EEC Offset: 0x8DB8EEC VA: 0x8DB8EEC
	internal bool <InvokeMessageIdSubscribers>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 42702
{

	// Fields
	public Guid messageId; // 0x10

	// Methods

	// RVA: 0x8DB8A8C Offset: 0x8DB8A8C VA: 0x8DB8A8C
	public void .ctor() { }

	// RVA: 0x8DB8F3C Offset: 0x8DB8F3C VA: 0x8DB8F3C
	internal bool <AddAndCreate>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 42703
{

	// Fields
	public Guid messageId; // 0x10

	// Methods

	// RVA: 0x8DB8D50 Offset: 0x8DB8D50 VA: 0x8DB8D50
	public void .ctor() { }

	// RVA: 0x8DB8F8C Offset: 0x8DB8F8C VA: 0x8DB8F8C
	internal bool <UnregisterManagedCallback>b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x) { }
}
