// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class ClientContextReplySink : IMessageSink // TypeDefIndex: 40688
{

	// Fields
	private IMessageSink _replySink; // 0x10
	private Context _context; // 0x18

	// Methods

	// RVA: 0x8A23520 Offset: 0x8A23520 VA: 0x8A23520
	public void .ctor(Context ctx, IMessageSink replySink) { }

	// RVA: 0x8A23570 Offset: 0x8A23570 VA: 0x8A23570 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A236C0 Offset: 0x8A236C0 VA: 0x8A236C0 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
