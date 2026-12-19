// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Services
[ComVisible(true)]
public interface ITrackingHandler // TypeDefIndex: 40613
{

	// Methods

	//  Slot: 0
	public abstract void DisconnectedObject(object obj);

	//  Slot: 1
	public abstract void MarshaledObject(object obj, ObjRef or);

	//  Slot: 2
	public abstract void UnmarshaledObject(object obj, ObjRef or);
}
