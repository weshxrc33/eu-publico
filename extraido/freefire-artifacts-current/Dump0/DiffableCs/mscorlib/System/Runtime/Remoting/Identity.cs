// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal abstract class Identity // TypeDefIndex: 40589
{

	// Fields
	protected string _objectUri; // 0x10
	protected IMessageSink _channelSink; // 0x18
	protected IMessageSink _envoySink; // 0x20
	private DynamicPropertyCollection _clientDynamicProperties; // 0x28
	private DynamicPropertyCollection _serverDynamicProperties; // 0x30
	protected ObjRef _objRef; // 0x38
	private bool _disposed; // 0x40

	// Properties
	public IMessageSink ChannelSink { get; set; }
	public IMessageSink EnvoySink { get; }
	public string ObjectUri { get; set; }
	public bool IsConnected { get; }
	public bool Disposed { get; set; }
	public DynamicPropertyCollection ClientDynamicProperties { get; }
	public bool HasServerDynamicSinks { get; }

	// Methods

	// RVA: 0x89F73F0 Offset: 0x89F73F0 VA: 0x89F73F0
	public void .ctor(string objectUri) { }

	//  Slot: 4
	public abstract ObjRef CreateObjRef(Type requestedType);

	// RVA: 0x89F7424 Offset: 0x89F7424 VA: 0x89F7424
	public IMessageSink get_ChannelSink() { }

	// RVA: 0x89F742C Offset: 0x89F742C VA: 0x89F742C
	public void set_ChannelSink(IMessageSink value) { }

	// RVA: 0x89F7434 Offset: 0x89F7434 VA: 0x89F7434
	public IMessageSink get_EnvoySink() { }

	// RVA: 0x89F743C Offset: 0x89F743C VA: 0x89F743C
	public string get_ObjectUri() { }

	// RVA: 0x89F7444 Offset: 0x89F7444 VA: 0x89F7444
	public void set_ObjectUri(string value) { }

	// RVA: 0x89F744C Offset: 0x89F744C VA: 0x89F744C
	public bool get_IsConnected() { }

	// RVA: 0x89F745C Offset: 0x89F745C VA: 0x89F745C
	public bool get_Disposed() { }

	// RVA: 0x89F7464 Offset: 0x89F7464 VA: 0x89F7464
	public void set_Disposed(bool value) { }

	// RVA: 0x89F746C Offset: 0x89F746C VA: 0x89F746C
	public DynamicPropertyCollection get_ClientDynamicProperties() { }

	// RVA: 0x89F74F4 Offset: 0x89F74F4 VA: 0x89F74F4
	public bool get_HasServerDynamicSinks() { }

	// RVA: 0x89F7508 Offset: 0x89F7508 VA: 0x89F7508
	public void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }

	// RVA: 0x89F758C Offset: 0x89F758C VA: 0x89F758C
	public void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async) { }
}
