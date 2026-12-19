// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
public struct AsyncValueTaskMethodBuilder<TResult> // TypeDefIndex: 40890
{

	// Fields
	private AsyncTaskMethodBuilder<TResult> _methodBuilder; // 0x0
	private TResult _result; // 0x0
	private bool _haveResult; // 0x0
	private bool _useBuilder; // 0x0

	// Properties
	public ValueTask<TResult> Task { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static AsyncValueTaskMethodBuilder<TResult> Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AA4D8 Offset: 0x81AA4D8 VA: 0x81AA4D8
	|-AsyncValueTaskMethodBuilder<int>.Create
	|
	|-RVA: 0x81AA9CC Offset: 0x81AA9CC VA: 0x81AA9CC
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.Create
	*/

	// RVA: -1 Offset: -1
	public void Start<TStateMachine>(ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78483C4 Offset: 0x78483C4 VA: 0x78483C4
	|-AsyncValueTaskMethodBuilder<int>.Start<Stream.<<ReadAsync>g__FinishReadAsync|44_0>d>
	|
	|-RVA: 0x78486DC Offset: 0x78486DC VA: 0x78486DC
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.Start<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AA4E4 Offset: 0x81AA4E4 VA: 0x81AA4E4
	|-AsyncValueTaskMethodBuilder<int>.SetStateMachine
	|
	|-RVA: 0x81AAA40 Offset: 0x81AAA40 VA: 0x81AAA40
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetStateMachine
	*/

	// RVA: -1 Offset: -1
	public void SetResult(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AA5D8 Offset: 0x81AA5D8 VA: 0x81AA5D8
	|-AsyncValueTaskMethodBuilder<int>.SetResult
	|
	|-RVA: 0x81AABD8 Offset: 0x81AABD8 VA: 0x81AABD8
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetResult
	*/

	// RVA: -1 Offset: -1
	public void SetException(Exception exception) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AA700 Offset: 0x81AA700 VA: 0x81AA700
	|-AsyncValueTaskMethodBuilder<int>.SetException
	|
	|-RVA: 0x81AAFF0 Offset: 0x81AAFF0 VA: 0x81AAFF0
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.SetException
	*/

	// RVA: -1 Offset: -1
	public ValueTask<TResult> get_Task() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81AA808 Offset: 0x81AA808 VA: 0x81AA808
	|-AsyncValueTaskMethodBuilder<int>.get_Task
	|
	|-RVA: 0x81AB188 Offset: 0x81AB188 VA: 0x81AB188
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.get_Task
	*/

	// RVA: -1 Offset: -1
	public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78482B4 Offset: 0x78482B4 VA: 0x78482B4
	|-AsyncValueTaskMethodBuilder<int>.AwaitUnsafeOnCompleted<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>, Stream.<<ReadAsync>g__FinishReadAsync|44_0>d>
	|
	|-RVA: 0x78484BC Offset: 0x78484BC VA: 0x78484BC
	|-AsyncValueTaskMethodBuilder<__Il2CppFullySharedGenericType>.AwaitUnsafeOnCompleted<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/
}
