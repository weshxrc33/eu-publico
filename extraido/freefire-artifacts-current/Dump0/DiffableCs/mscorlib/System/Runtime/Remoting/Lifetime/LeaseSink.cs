// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Lifetime
internal class LeaseSink : IMessageSink // TypeDefIndex: 40624
{

	// Fields
	private IMessageSink _nextSink; // 0x10

	// Methods

	// RVA: 0x8A10D68 Offset: 0x8A10D68 VA: 0x8A10D68
	public void .ctor(IMessageSink nextSink) { }

	// RVA: 0x8A10D9C Offset: 0x8A10D9C VA: 0x8A10D9C Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A11160 Offset: 0x8A11160 VA: 0x8A11160 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x8A10E64 Offset: 0x8A10E64 VA: 0x8A10E64
	private void RenewLease(IMessage msg) { }
}
