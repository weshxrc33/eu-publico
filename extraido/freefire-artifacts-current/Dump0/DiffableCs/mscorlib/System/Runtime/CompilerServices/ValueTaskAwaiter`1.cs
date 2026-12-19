// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct ValueTaskAwaiter<TResult> : ICriticalNotifyCompletion // TypeDefIndex: 40916
{

	// Fields
	private readonly ValueTask<TResult> _value; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ValueTask<TResult> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C65B0 Offset: 0x86C65B0 VA: 0x86C65B0
	|-ValueTaskAwaiter<int>..ctor
	|
	|-RVA: 0x86C6A9C Offset: 0x86C6A9C VA: 0x86C6A9C
	|-ValueTaskAwaiter<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C65C8 Offset: 0x86C65C8 VA: 0x86C65C8
	|-ValueTaskAwaiter<int>.get_IsCompleted
	|
	|-RVA: 0x86C6BA8 Offset: 0x86C6BA8 VA: 0x86C6BA8
	|-ValueTaskAwaiter<__Il2CppFullySharedGenericType>.get_IsCompleted
	*/

	[StackTraceHidden]
	// RVA: -1 Offset: -1
	public TResult GetResult() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C6698 Offset: 0x86C6698 VA: 0x86C6698
	|-ValueTaskAwaiter<int>.GetResult
	|
	|-RVA: 0x86C6CBC Offset: 0x86C6CBC VA: 0x86C6CBC
	|-ValueTaskAwaiter<__Il2CppFullySharedGenericType>.GetResult
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C6768 Offset: 0x86C6768 VA: 0x86C6768
	|-ValueTaskAwaiter<int>.UnsafeOnCompleted
	|
	|-RVA: 0x86C6E90 Offset: 0x86C6E90 VA: 0x86C6E90
	|-ValueTaskAwaiter<__Il2CppFullySharedGenericType>.UnsafeOnCompleted
	*/
}
