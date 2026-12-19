// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks.Sources
public interface IValueTaskSource<TResult> // TypeDefIndex: 40396
{

	// Methods

	//  Slot: 0
	public abstract ValueTaskSourceStatus GetStatus(short token);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IValueTaskSource<__Il2CppFullySharedGenericType>.GetStatus
	*/

	//  Slot: 1
	public abstract void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IValueTaskSource<__Il2CppFullySharedGenericType>.OnCompleted
	*/

	//  Slot: 2
	public abstract TResult GetResult(short token);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IValueTaskSource<__Il2CppFullySharedGenericType>.GetResult
	*/
}
