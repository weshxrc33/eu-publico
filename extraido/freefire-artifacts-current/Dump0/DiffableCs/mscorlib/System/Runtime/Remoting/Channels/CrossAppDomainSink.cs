// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Channels
[MonoTODO("Handle domain unloading?")]
internal class CrossAppDomainSink : IMessageSink // TypeDefIndex: 40647
{

	// Fields
	private static Hashtable s_sinks; // 0x0
	private static MethodInfo processMessageMethod; // 0x8
	private int _domainID; // 0x10

	// Properties
	internal int TargetDomainId { get; }

	// Methods

	// RVA: 0x8A19A6C Offset: 0x8A19A6C VA: 0x8A19A6C
	internal void .ctor(int domainID) { }

	// RVA: 0x8A196E0 Offset: 0x8A196E0 VA: 0x8A196E0
	internal static CrossAppDomainSink GetSink(int domainID) { }

	// RVA: 0x8A19A98 Offset: 0x8A19A98 VA: 0x8A19A98
	internal int get_TargetDomainId() { }

	// RVA: 0x8A19AA0 Offset: 0x8A19AA0 VA: 0x8A19AA0
	private static CrossAppDomainSink.ProcessMessageRes ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg) { }

	// RVA: 0x8A19D80 Offset: 0x8A19D80 VA: 0x8A19D80 Slot: 6
	public virtual IMessage SyncProcessMessage(IMessage msgRequest) { }

	// RVA: 0x8A1A7CC Offset: 0x8A1A7CC VA: 0x8A1A7CC Slot: 7
	public virtual IMessageCtrl AsyncProcessMessage(IMessage reqMsg, IMessageSink replySink) { }

	// RVA: 0x8A1A90C Offset: 0x8A1A90C VA: 0x8A1A90C
	public void SendAsyncMessage(object data) { }

	// RVA: 0x8A1AA3C Offset: 0x8A1AA3C VA: 0x8A1AA3C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x8A1AB4C Offset: 0x8A1AB4C VA: 0x8A1AB4C
	private void <AsyncProcessMessage>b__10_0(object data) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct ProcessMessageRes // TypeDefIndex: 40646
{

	// Fields
	public byte[] arrResponse; // 0x0
	public CADMethodReturnMessage cadMrm; // 0x8
}
