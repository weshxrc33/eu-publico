// Dll : mscorlib.dll
// Namespace: System
public interface IAsyncResult // TypeDefIndex: 40006
{

	// Properties
	public abstract WaitHandle AsyncWaitHandle { get; }
	public abstract object AsyncState { get; }
	public abstract bool CompletedSynchronously { get; }

	// Methods

	//  Slot: 0
	public abstract WaitHandle get_AsyncWaitHandle();

	//  Slot: 1
	public abstract object get_AsyncState();

	//  Slot: 2
	public abstract bool get_CompletedSynchronously();
}
