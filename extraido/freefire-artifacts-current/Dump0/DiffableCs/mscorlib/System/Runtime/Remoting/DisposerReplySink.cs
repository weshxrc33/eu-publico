// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class DisposerReplySink : IMessageSink // TypeDefIndex: 40605
{

	// Fields
	private IMessageSink _next; // 0x10
	private IDisposable _disposable; // 0x18

	// Methods

	// RVA: 0x8A07740 Offset: 0x8A07740 VA: 0x8A07740
	public void .ctor(IMessageSink next, IDisposable disposable) { }

	// RVA: 0x8A07790 Offset: 0x8A07790 VA: 0x8A07790 Slot: 4
	public IMessage SyncProcessMessage(IMessage msg) { }

	// RVA: 0x8A078E8 Offset: 0x8A078E8 VA: 0x8A078E8 Slot: 5
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }
}
