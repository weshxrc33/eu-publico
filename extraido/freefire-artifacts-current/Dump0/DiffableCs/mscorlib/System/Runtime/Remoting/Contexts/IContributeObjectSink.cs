// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
[ComVisible(true)]
public interface IContributeObjectSink // TypeDefIndex: 40639
{

	// Methods

	//  Slot: 0
	public abstract IMessageSink GetObjectSink(MarshalByRefObject obj, IMessageSink nextSink);
}
