// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
internal class CrossContextChannel : IMessageSink // TypeDefIndex: 40632
{

	// Methods

	// RVA: 0x8A14ED0 Offset: 0x8A14ED0 VA: 0x8A14ED0 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A153A8 Offset: 0x8A153A8 VA: 0x8A153A8 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	// RVA: 0x8A158C0 Offset: 0x8A158C0 VA: 0x8A158C0
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class ContextRestoreSink : IMessageSink // TypeDefIndex: 40631
{

	// Fields
	private IMessageSink _next; // 0x10
	private Context _context; // 0x18
	private IMessage _call; // 0x20

	// Methods

	// RVA: 0x8A1585C Offset: 0x8A1585C VA: 0x8A1585C
	public void .ctor(IMessageSink next, Context context, IMessage call) { }

	// RVA: 0x8A158C8 Offset: 0x8A158C8 VA: 0x8A158C8 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A15C20 Offset: 0x8A15C20 VA: 0x8A15C20 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
