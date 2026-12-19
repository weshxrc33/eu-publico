// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class SingletonIdentity : ServerIdentity // TypeDefIndex: 40603
{

	// Methods

	// RVA: 0x8A05B30 Offset: 0x8A05B30 VA: 0x8A05B30
	public void .ctor(string objectUri, Context context, Type objectType) { }

	// RVA: 0x8A06EB8 Offset: 0x8A06EB8 VA: 0x8A06EB8
	public MarshalByRefObject GetServerObject() { }

	// RVA: 0x8A070E8 Offset: 0x8A070E8 VA: 0x8A070E8 Slot: 6
	public override IMessage SyncObjectProcessMessage(IMessage msg) { }

	// RVA: 0x8A071E4 Offset: 0x8A071E4 VA: 0x8A071E4 Slot: 7
	public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink) { }
}
