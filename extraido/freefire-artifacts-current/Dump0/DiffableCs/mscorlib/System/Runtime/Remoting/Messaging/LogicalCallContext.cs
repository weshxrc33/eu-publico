// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
[Serializable]
public sealed class LogicalCallContext : ISerializable, ICloneable // TypeDefIndex: 40675
{

	// Fields
	private static Type s_callContextType; // 0x0
	private const string s_CorrelationMgrSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";
	private Hashtable m_Datastore; // 0x10
	private CallContextRemotingData m_RemotingData; // 0x18
	private CallContextSecurityData m_SecurityData; // 0x20
	private object m_HostContext; // 0x28
	private bool m_IsCorrelationMgr; // 0x30
	private Header[] _sendHeaders; // 0x38
	private Header[] _recvHeaders; // 0x40

	// Properties
	public bool HasInfo { get; }
	private bool HasUserData { get; }
	private Hashtable Datastore { get; }

	// Methods

	// RVA: 0x8A1D828 Offset: 0x8A1D828 VA: 0x8A1D828
	internal void .ctor() { }

	// RVA: 0x8A1D830 Offset: 0x8A1D830 VA: 0x8A1D830
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A1DE10 Offset: 0x8A1DE10 VA: 0x8A1DE10 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A1E228 Offset: 0x8A1E228 VA: 0x8A1E228 Slot: 5
	public object Clone() { }

	// RVA: 0x8A0BDA0 Offset: 0x8A0BDA0 VA: 0x8A0BDA0
	internal void Merge(LogicalCallContext lc) { }

	// RVA: 0x8A0BCF0 Offset: 0x8A0BCF0 VA: 0x8A0BCF0
	public bool get_HasInfo() { }

	// RVA: 0x8A1E1D4 Offset: 0x8A1E1D4 VA: 0x8A1E1D4
	private bool get_HasUserData() { }

	// RVA: 0x8A1DD54 Offset: 0x8A1DD54 VA: 0x8A1DD54
	private Hashtable get_Datastore() { }

	// RVA: 0x8A1EC8C Offset: 0x8A1EC8C VA: 0x8A1EC8C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal struct Reader // TypeDefIndex: 40674
{

	// Fields
	private LogicalCallContext m_ctx; // 0x0

	// Properties
	public bool IsNull { get; }
	public bool HasInfo { get; }

	// Methods

	// RVA: 0x8A1ED68 Offset: 0x8A1ED68 VA: 0x8A1ED68
	public void .ctor(LogicalCallContext ctx) { }

	// RVA: 0x8A1ED78 Offset: 0x8A1ED78 VA: 0x8A1ED78
	public bool get_IsNull() { }

	// RVA: 0x8A1ED98 Offset: 0x8A1ED98 VA: 0x8A1ED98
	public bool get_HasInfo() { }

	// RVA: 0x8A1EF18 Offset: 0x8A1EF18 VA: 0x8A1EF18
	public LogicalCallContext Clone() { }
}
