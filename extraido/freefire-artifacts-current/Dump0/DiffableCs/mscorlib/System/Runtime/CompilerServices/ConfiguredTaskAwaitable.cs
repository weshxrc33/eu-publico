// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct ConfiguredTaskAwaitable // TypeDefIndex: 40921
{

	// Fields
	private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter m_configuredTaskAwaiter; // 0x0

	// Methods

	// RVA: 0x8A5CA04 Offset: 0x8A5CA04 VA: 0x8A5CA04
	internal void .ctor(Task task, bool continueOnCapturedContext) { }

	// RVA: 0x8A5CAC8 Offset: 0x8A5CAC8 VA: 0x8A5CAC8
	public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter GetAwaiter() { }
}

// Dll : mscorlib.dll
// Namespace: 
[IsReadOnly]
public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion // TypeDefIndex: 40920
{

	// Fields
	internal readonly Task m_task; // 0x0
	internal readonly bool m_continueOnCapturedContext; // 0x8

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x8A5CA50 Offset: 0x8A5CA50 VA: 0x8A5CA50
	internal void .ctor(Task task, bool continueOnCapturedContext) { }

	// RVA: 0x8A5CB4C Offset: 0x8A5CB4C VA: 0x8A5CB4C
	public bool get_IsCompleted() { }

	// RVA: 0x8A5CB84 Offset: 0x8A5CB84 VA: 0x8A5CB84 Slot: 5
	public void OnCompleted(Action continuation) { }

	// RVA: 0x8A5CBAC Offset: 0x8A5CBAC VA: 0x8A5CBAC Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }

	[StackTraceHidden]
	// RVA: 0x8A5CBD4 Offset: 0x8A5CBD4 VA: 0x8A5CBD4
	public void GetResult() { }
}
