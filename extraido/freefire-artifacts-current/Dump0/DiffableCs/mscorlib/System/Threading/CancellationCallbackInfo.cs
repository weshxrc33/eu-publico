// Dll : mscorlib.dll
// Namespace: System.Threading
internal class CancellationCallbackInfo // TypeDefIndex: 40279
{

	// Fields
	internal readonly Action<object> Callback; // 0x10
	internal readonly object StateForCallback; // 0x18
	internal readonly ExecutionContext TargetExecutionContext; // 0x20
	internal readonly CancellationTokenSource CancellationTokenSource; // 0x28
	private static ContextCallback s_executionContextCallback; // 0x0

	// Methods

	// RVA: 0x8BEA9BC Offset: 0x8BEA9BC VA: 0x8BEA9BC
	internal void .ctor(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource) { }

	// RVA: 0x8BEB2D4 Offset: 0x8BEB2D4 VA: 0x8BEB2D4
	internal void ExecuteCallback() { }

	// RVA: 0x8BEC084 Offset: 0x8BEC084 VA: 0x8BEC084
	private static void ExecutionContextCallback(object obj) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class WithSyncContext : CancellationCallbackInfo // TypeDefIndex: 40278
{

	// Fields
	internal readonly SynchronizationContext TargetSyncContext; // 0x30

	// Methods

	// RVA: 0x8BEAA3C Offset: 0x8BEAA3C VA: 0x8BEAA3C
	internal void .ctor(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext) { }
}
