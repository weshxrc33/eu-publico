// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion // TypeDefIndex: 40919
{

	// Fields
	private readonly Task<TResult> m_task; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860BE48 Offset: 0x860BE48 VA: 0x860BE48
	|-TaskAwaiter<bool>..ctor
	|
	|-RVA: 0x860BFB8 Offset: 0x860BFB8 VA: 0x860BFB8
	|-TaskAwaiter<int>..ctor
	|
	|-RVA: 0x860C128 Offset: 0x860C128 VA: 0x860C128
	|-TaskAwaiter<Int32Enum>..ctor
	|
	|-RVA: 0x860C298 Offset: 0x860C298 VA: 0x860C298
	|-TaskAwaiter<object>..ctor
	|
	|-RVA: 0x860C408 Offset: 0x860C408 VA: 0x860C408
	|-TaskAwaiter<VoidTaskResult>..ctor
	|
	|-RVA: 0x860C578 Offset: 0x860C578 VA: 0x860C578
	|-TaskAwaiter<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860BE58 Offset: 0x860BE58 VA: 0x860BE58
	|-TaskAwaiter<bool>.get_IsCompleted
	|
	|-RVA: 0x860BFC8 Offset: 0x860BFC8 VA: 0x860BFC8
	|-TaskAwaiter<int>.get_IsCompleted
	|
	|-RVA: 0x860C138 Offset: 0x860C138 VA: 0x860C138
	|-TaskAwaiter<Int32Enum>.get_IsCompleted
	|
	|-RVA: 0x860C2A8 Offset: 0x860C2A8 VA: 0x860C2A8
	|-TaskAwaiter<object>.get_IsCompleted
	|
	|-RVA: 0x860C418 Offset: 0x860C418 VA: 0x860C418
	|-TaskAwaiter<VoidTaskResult>.get_IsCompleted
	|
	|-RVA: 0x860C588 Offset: 0x860C588 VA: 0x860C588
	|-TaskAwaiter<__Il2CppFullySharedGenericType>.get_IsCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860BE90 Offset: 0x860BE90 VA: 0x860BE90
	|-TaskAwaiter<bool>.UnsafeOnCompleted
	|
	|-RVA: 0x860C000 Offset: 0x860C000 VA: 0x860C000
	|-TaskAwaiter<int>.UnsafeOnCompleted
	|
	|-RVA: 0x860C170 Offset: 0x860C170 VA: 0x860C170
	|-TaskAwaiter<Int32Enum>.UnsafeOnCompleted
	|
	|-RVA: 0x860C2E0 Offset: 0x860C2E0 VA: 0x860C2E0
	|-TaskAwaiter<object>.UnsafeOnCompleted
	|
	|-RVA: 0x860C450 Offset: 0x860C450 VA: 0x860C450
	|-TaskAwaiter<VoidTaskResult>.UnsafeOnCompleted
	|
	|-RVA: 0x860C5C0 Offset: 0x860C5C0 VA: 0x860C5C0
	|-TaskAwaiter<__Il2CppFullySharedGenericType>.UnsafeOnCompleted
	*/

	[StackTraceHidden]
	// RVA: -1 Offset: -1
	public TResult GetResult() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860BEB8 Offset: 0x860BEB8 VA: 0x860BEB8
	|-TaskAwaiter<bool>.GetResult
	|
	|-RVA: 0x860C028 Offset: 0x860C028 VA: 0x860C028
	|-TaskAwaiter<int>.GetResult
	|
	|-RVA: 0x860C198 Offset: 0x860C198 VA: 0x860C198
	|-TaskAwaiter<Int32Enum>.GetResult
	|
	|-RVA: 0x860C308 Offset: 0x860C308 VA: 0x860C308
	|-TaskAwaiter<object>.GetResult
	|
	|-RVA: 0x860C478 Offset: 0x860C478 VA: 0x860C478
	|-TaskAwaiter<VoidTaskResult>.GetResult
	|
	|-RVA: 0x860C5E8 Offset: 0x860C5E8 VA: 0x860C5E8
	|-TaskAwaiter<__Il2CppFullySharedGenericType>.GetResult
	*/
}
