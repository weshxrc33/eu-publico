// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct ConfiguredTaskAwaitable<TResult> // TypeDefIndex: 40923
{

	// Fields
	private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TResult> m_configuredTaskAwaiter; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task, bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8731E10 Offset: 0x8731E10 VA: 0x8731E10
	|-ConfiguredTaskAwaitable<bool>..ctor
	|
	|-RVA: 0x8731F38 Offset: 0x8731F38 VA: 0x8731F38
	|-ConfiguredTaskAwaitable<int>..ctor
	|
	|-RVA: 0x8732060 Offset: 0x8732060 VA: 0x8732060
	|-ConfiguredTaskAwaitable<Int32Enum>..ctor
	|
	|-RVA: 0x8732188 Offset: 0x8732188 VA: 0x8732188
	|-ConfiguredTaskAwaitable<object>..ctor
	|
	|-RVA: 0x87322B0 Offset: 0x87322B0 VA: 0x87322B0
	|-ConfiguredTaskAwaitable<VoidTaskResult>..ctor
	|
	|-RVA: 0x87323D8 Offset: 0x87323D8 VA: 0x87323D8
	|-ConfiguredTaskAwaitable<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<TResult> GetAwaiter() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8731F20 Offset: 0x8731F20 VA: 0x8731F20
	|-ConfiguredTaskAwaitable<bool>.GetAwaiter
	|
	|-RVA: 0x8732048 Offset: 0x8732048 VA: 0x8732048
	|-ConfiguredTaskAwaitable<int>.GetAwaiter
	|
	|-RVA: 0x8732170 Offset: 0x8732170 VA: 0x8732170
	|-ConfiguredTaskAwaitable<Int32Enum>.GetAwaiter
	|
	|-RVA: 0x8732298 Offset: 0x8732298 VA: 0x8732298
	|-ConfiguredTaskAwaitable<object>.GetAwaiter
	|
	|-RVA: 0x87323C0 Offset: 0x87323C0 VA: 0x87323C0
	|-ConfiguredTaskAwaitable<VoidTaskResult>.GetAwaiter
	|
	|-RVA: 0x87324E8 Offset: 0x87324E8 VA: 0x87324E8
	|-ConfiguredTaskAwaitable<__Il2CppFullySharedGenericType>.GetAwaiter
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[IsReadOnly]
public struct ConfiguredTaskAwaiter<TResult> : ICriticalNotifyCompletion // TypeDefIndex: 40922
{

	// Fields
	private readonly Task<TResult> m_task; // 0x0
	private readonly bool m_continueOnCapturedContext; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Task<TResult> task, bool continueOnCapturedContext) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8732500 Offset: 0x8732500 VA: 0x8732500
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>..ctor
	|
	|-RVA: 0x87326C4 Offset: 0x87326C4 VA: 0x87326C4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>..ctor
	|
	|-RVA: 0x8732888 Offset: 0x8732888 VA: 0x8732888
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>..ctor
	|
	|-RVA: 0x8732A4C Offset: 0x8732A4C VA: 0x8732A4C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>..ctor
	|
	|-RVA: 0x8732C10 Offset: 0x8732C10 VA: 0x8732C10
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>..ctor
	|
	|-RVA: 0x8732DD4 Offset: 0x8732DD4 VA: 0x8732DD4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool get_IsCompleted() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873255C Offset: 0x873255C VA: 0x873255C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.get_IsCompleted
	|
	|-RVA: 0x8732720 Offset: 0x8732720 VA: 0x8732720
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.get_IsCompleted
	|
	|-RVA: 0x87328E4 Offset: 0x87328E4 VA: 0x87328E4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.get_IsCompleted
	|
	|-RVA: 0x8732AA8 Offset: 0x8732AA8 VA: 0x8732AA8
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.get_IsCompleted
	|
	|-RVA: 0x8732C6C Offset: 0x8732C6C VA: 0x8732C6C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.get_IsCompleted
	|
	|-RVA: 0x8732E30 Offset: 0x8732E30 VA: 0x8732E30
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<__Il2CppFullySharedGenericType>.get_IsCompleted
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8732594 Offset: 0x8732594 VA: 0x8732594
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.UnsafeOnCompleted
	|
	|-RVA: 0x8732758 Offset: 0x8732758 VA: 0x8732758
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.UnsafeOnCompleted
	|
	|-RVA: 0x873291C Offset: 0x873291C VA: 0x873291C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.UnsafeOnCompleted
	|
	|-RVA: 0x8732AE0 Offset: 0x8732AE0 VA: 0x8732AE0
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.UnsafeOnCompleted
	|
	|-RVA: 0x8732CA4 Offset: 0x8732CA4 VA: 0x8732CA4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.UnsafeOnCompleted
	|
	|-RVA: 0x8732E68 Offset: 0x8732E68 VA: 0x8732E68
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<__Il2CppFullySharedGenericType>.UnsafeOnCompleted
	*/

	[StackTraceHidden]
	// RVA: -1 Offset: -1
	public TResult GetResult() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87325C4 Offset: 0x87325C4 VA: 0x87325C4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool>.GetResult
	|
	|-RVA: 0x8732788 Offset: 0x8732788 VA: 0x8732788
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int>.GetResult
	|
	|-RVA: 0x873294C Offset: 0x873294C VA: 0x873294C
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Int32Enum>.GetResult
	|
	|-RVA: 0x8732B10 Offset: 0x8732B10 VA: 0x8732B10
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>.GetResult
	|
	|-RVA: 0x8732CD4 Offset: 0x8732CD4 VA: 0x8732CD4
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<VoidTaskResult>.GetResult
	|
	|-RVA: 0x8732E98 Offset: 0x8732E98 VA: 0x8732E98
	|-ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<__Il2CppFullySharedGenericType>.GetResult
	*/
}
