// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[ComVisible(true)]
public interface IMessageSink // TypeDefIndex: 40699
{

	// Methods

	//  Slot: 0
	public abstract IMessage SyncProcessMessage(IMessage msg);

	//  Slot: 1
	public abstract IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink);
}
