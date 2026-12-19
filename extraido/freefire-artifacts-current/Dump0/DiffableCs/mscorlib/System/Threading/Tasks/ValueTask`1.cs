// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[IsReadOnly]
[AsyncMethodBuilder]
public struct ValueTask<TResult> : IEquatable<ValueTask<TResult>> // TypeDefIndex: 40344
{

	// Fields
	internal readonly object _obj; // 0x0
	internal readonly TResult _result; // 0x0
	internal readonly short _token; // 0x0
	internal readonly bool _continueOnCapturedContext; // 0x0

	// Properties
	public bool IsCompleted { get; }
	public bool IsCompletedSuccessfully { get; }
	public TResult Result { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C739C Offset: 0x86C739C VA: 0x86C739C
	|-ValueTask<int>..ctor
	|
	|-RVA: 0x86C8084 Offset: 0x86C8084 VA: 0x86C8084
	|-ValueTask<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Task<TResult> task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7410 Offset: 0x86C7410 VA: 0x86C7410
	|-ValueTask<int>..ctor
	|
	|-RVA: 0x86C82F4 Offset: 0x86C82F4 VA: 0x86C82F4
	|-ValueTask<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C74A8 Offset: 0x86C74A8 VA: 0x86C74A8
	|-ValueTask<int>.GetHashCode
	|
	|-RVA: 0x86C8510 Offset: 0x86C8510 VA: 0x86C8510
	|-ValueTask<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C75F8 Offset: 0x86C75F8 VA: 0x86C75F8
	|-ValueTask<int>.Equals
	|
	|-RVA: 0x86C894C Offset: 0x86C894C VA: 0x86C894C
	|-ValueTask<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTask<TResult> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7784 Offset: 0x86C7784 VA: 0x86C7784
	|-ValueTask<int>.Equals
	|
	|-RVA: 0x86C8BA0 Offset: 0x86C8BA0 VA: 0x86C8BA0
	|-ValueTask<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7874 Offset: 0x86C7874 VA: 0x86C7874
	|-ValueTask<int>.get_IsCompleted
	|
	|-RVA: 0x86C9238 Offset: 0x86C9238 VA: 0x86C9238
	|-ValueTask<__Il2CppFullySharedGenericType>.get_IsCompleted
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompletedSuccessfully() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7A58 Offset: 0x86C7A58 VA: 0x86C7A58
	|-ValueTask<int>.get_IsCompletedSuccessfully
	|
	|-RVA: 0x86C94B8 Offset: 0x86C94B8 VA: 0x86C94B8
	|-ValueTask<__Il2CppFullySharedGenericType>.get_IsCompletedSuccessfully
	*/

	// RVA: -1 Offset: -1
	public TResult get_Result() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7C3C Offset: 0x86C7C3C VA: 0x86C7C3C
	|-ValueTask<int>.get_Result
	|
	|-RVA: 0x86C9738 Offset: 0x86C9738 VA: 0x86C9738
	|-ValueTask<__Il2CppFullySharedGenericType>.get_Result
	*/

	// RVA: -1 Offset: -1
	public ValueTaskAwaiter<TResult> GetAwaiter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7E48 Offset: 0x86C7E48 VA: 0x86C7E48
	|-ValueTask<int>.GetAwaiter
	|
	|-RVA: 0x86C9B40 Offset: 0x86C9B40 VA: 0x86C9B40
	|-ValueTask<__Il2CppFullySharedGenericType>.GetAwaiter
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C7F08 Offset: 0x86C7F08 VA: 0x86C7F08
	|-ValueTask<int>.ToString
	|
	|-RVA: 0x86C9CDC Offset: 0x86C9CDC VA: 0x86C9CDC
	|-ValueTask<__Il2CppFullySharedGenericType>.ToString
	*/
}
