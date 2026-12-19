// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
[IsReadOnly]
public struct TaskAwaiter : ICriticalNotifyCompletion // TypeDefIndex: 40918
{

	// Fields
	internal readonly Task m_task; // 0x0

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x8A5C20C Offset: 0x8A5C20C VA: 0x8A5C20C
	internal void .ctor(Task task) { }

	// RVA: 0x8A5C21C Offset: 0x8A5C21C VA: 0x8A5C21C
	public bool get_IsCompleted() { }

	// RVA: 0x8A5C008 Offset: 0x8A5C008 VA: 0x8A5C008 Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }

	[StackTraceHidden]
	// RVA: 0x8A5C318 Offset: 0x8A5C318 VA: 0x8A5C318
	public void GetResult() { }

	[StackTraceHidden]
	// RVA: 0x8A5C320 Offset: 0x8A5C320 VA: 0x8A5C320
	internal static void ValidateEnd(Task task) { }

	[StackTraceHidden]
	// RVA: 0x8A5C3B8 Offset: 0x8A5C3B8 VA: 0x8A5C3B8
	private static void HandleNonSuccessAndDebuggerNotification(Task task) { }

	[StackTraceHidden]
	// RVA: 0x8A5C428 Offset: 0x8A5C428 VA: 0x8A5C428
	private static void ThrowForNonSuccess(Task task) { }

	// RVA: 0x8A5C254 Offset: 0x8A5C254 VA: 0x8A5C254
	internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) { }

	// RVA: 0x8A5C594 Offset: 0x8A5C594 VA: 0x8A5C594
	private static Action OutputWaitEtwEvents(Task task, Action continuation) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 40917
{

	// Fields
	public Task task; // 0x10
	public Action continuation; // 0x18

	// Methods

	// RVA: 0x8A5C7EC Offset: 0x8A5C7EC VA: 0x8A5C7EC
	public void .ctor() { }

	// RVA: 0x8A5C7F4 Offset: 0x8A5C7F4 VA: 0x8A5C7F4
	internal void <OutputWaitEtwEvents>b__0() { }
}
