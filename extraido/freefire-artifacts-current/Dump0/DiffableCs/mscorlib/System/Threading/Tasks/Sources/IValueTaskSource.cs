// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks.Sources
public interface IValueTaskSource // TypeDefIndex: 40395
{

	// Methods

	//  Slot: 0
	public abstract ValueTaskSourceStatus GetStatus(short token);

	//  Slot: 1
	public abstract void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags);

	//  Slot: 2
	public abstract void GetResult(short token);
}
