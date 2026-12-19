// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
internal class ClientContextTerminatorSink : IMessageSink // TypeDefIndex: 40687
{

	// Fields
	private Context _context; // 0x10

	// Methods

	// RVA: 0x8A13804 Offset: 0x8A13804 VA: 0x8A13804
	public void .ctor(Context ctx) { }

	// RVA: 0x8A22F58 Offset: 0x8A22F58 VA: 0x8A22F58 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A231E8 Offset: 0x8A231E8 VA: 0x8A231E8 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
