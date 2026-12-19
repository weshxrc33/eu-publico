// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
[ComVisible(true)]
public interface IDynamicMessageSink // TypeDefIndex: 40641
{

	// Methods

	//  Slot: 0
	public abstract void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync);

	//  Slot: 1
	public abstract void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync);
}
