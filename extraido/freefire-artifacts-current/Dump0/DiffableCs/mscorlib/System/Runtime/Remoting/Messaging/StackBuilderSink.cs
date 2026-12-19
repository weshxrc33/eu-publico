// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class StackBuilderSink : IMessageSink // TypeDefIndex: 40719
{

	// Fields
	private MarshalByRefObject _target; // 0x10
	private RealProxy _rp; // 0x18

	// Methods

	// RVA: 0x8A13A28 Offset: 0x8A13A28 VA: 0x8A13A28
	public void .ctor(MarshalByRefObject obj, bool forceInternalExecute) { }

	// RVA: 0x8A2CB5C Offset: 0x8A2CB5C VA: 0x8A2CB5C Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A2D078 Offset: 0x8A2D078 VA: 0x8A2D078 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x8A2D1B8 Offset: 0x8A2D1B8 VA: 0x8A2D1B8
	private void ExecuteAsyncMessage(object ob) { }

	// RVA: 0x8A2CC5C Offset: 0x8A2CC5C VA: 0x8A2CC5C
	private void CheckParameters(IMessage msg) { }

	[CompilerGenerated]
	// RVA: 0x8A2D3F8 Offset: 0x8A2D3F8 VA: 0x8A2D3F8
	private void <AsyncProcessMessage>b__4_0(object data) { }
}
