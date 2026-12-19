// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class ServerObjectReplySink : IMessageSink // TypeDefIndex: 40718
{

	// Fields
	private IMessageSink _replySink; // 0x10
	private ServerIdentity _identity; // 0x18

	// Methods

	// RVA: 0x8A2C9EC Offset: 0x8A2C9EC VA: 0x8A2C9EC
	public void .ctor(ServerIdentity identity, IMessageSink replySink) { }

	// RVA: 0x8A2CA3C Offset: 0x8A2CA3C VA: 0x8A2CA3C Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A2CB1C Offset: 0x8A2CB1C VA: 0x8A2CB1C Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
