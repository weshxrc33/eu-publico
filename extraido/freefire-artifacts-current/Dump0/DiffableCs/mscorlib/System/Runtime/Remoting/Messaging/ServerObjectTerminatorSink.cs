// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class ServerObjectTerminatorSink : IMessageSink // TypeDefIndex: 40717
{

	// Fields
	private IMessageSink _nextSink; // 0x10

	// Methods

	// RVA: 0x8A13B04 Offset: 0x8A13B04 VA: 0x8A13B04
	public void .ctor(IMessageSink nextSink) { }

	// RVA: 0x8A2C5FC Offset: 0x8A2C5FC VA: 0x8A2C5FC Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A2C7A8 Offset: 0x8A2C7A8 VA: 0x8A2C7A8 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
