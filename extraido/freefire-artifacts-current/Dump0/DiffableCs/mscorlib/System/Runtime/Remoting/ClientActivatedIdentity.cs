// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class ClientActivatedIdentity : ServerIdentity // TypeDefIndex: 40602
{

	// Fields
	private MarshalByRefObject _targetThis; // 0x70

	// Methods

	// RVA: 0x8A059F0 Offset: 0x8A059F0 VA: 0x8A059F0
	public void .ctor(string objectUri, Type objectType) { }

	// RVA: 0x8A06BF4 Offset: 0x8A06BF4 VA: 0x8A06BF4
	public MarshalByRefObject GetServerObject() { }

	// RVA: 0x8A06BFC Offset: 0x8A06BFC VA: 0x8A06BFC
	public void SetClientProxy(MarshalByRefObject obj) { }

	// RVA: 0x8A06C04 Offset: 0x8A06C04 VA: 0x8A06C04 Slot: 5
	public override void OnLifetimeExpired() { }

	// RVA: 0x8A06C94 Offset: 0x8A06C94 VA: 0x8A06C94 Slot: 6
	public override IMessage SyncObjectProcessMessage(IMessage msg) { }

	// RVA: 0x8A06D9C Offset: 0x8A06D9C VA: 0x8A06D9C Slot: 7
	public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }
}
