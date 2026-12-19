// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Proxies
internal class RemotingProxy : RealProxy, IRemotingTypeInfo // TypeDefIndex: 40618
{

	// Fields
	private static MethodInfo _cache_GetTypeMethod; // 0x0
	private static MethodInfo _cache_GetHashCodeMethod; // 0x8
	private IMessageSink _sink; // 0x50
	private bool _hasEnvoySink; // 0x58
	private ConstructionCall _ctorCall; // 0x60

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x8A0CDFC Offset: 0x8A0CDFC VA: 0x8A0CDFC
	internal void .ctor(Type type, ClientIdentity identity) { }

	// RVA: 0x8A09C40 Offset: 0x8A09C40 VA: 0x8A09C40
	internal void .ctor(Type type, string activationUrl, object[] activationAttributes) { }

	// RVA: 0x8A0D9D0 Offset: 0x8A0D9D0 VA: 0x8A0D9D0 Slot: 5
	public override IMessage Invoke(IMessage request) { }

	// RVA: 0x8A0E530 Offset: 0x8A0E530 VA: 0x8A0E530
	internal void AttachIdentity(Identity identity) { }

	// RVA: 0x8A0B81C Offset: 0x8A0B81C VA: 0x8A0B81C
	internal IMessage ActivateRemoteObject(IMethodMessage request) { }

	// RVA: 0x8A0EEB4 Offset: 0x8A0EEB4 VA: 0x8A0EEB4 Slot: 8
	public string get_TypeName() { }

	// RVA: 0x8A0F06C Offset: 0x8A0F06C VA: 0x8A0F06C Slot: 9
	public bool CanCastTo(Type fromType, object o) { }

	// RVA: 0x8A0F2D0 Offset: 0x8A0F2D0 VA: 0x8A0F2D0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8A0F3EC Offset: 0x8A0F3EC VA: 0x8A0F3EC
	private static void .cctor() { }
}
