// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
internal struct AsyncMethodBuilderCore // TypeDefIndex: 40932
{

	// Fields
	internal IAsyncStateMachine m_stateMachine; // 0x0
	internal Action m_defaultContextAction; // 0x8

	// Methods

	// RVA: 0x8A5D2DC Offset: 0x8A5D2DC VA: 0x8A5D2DC
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	// RVA: 0x8A5D3A4 Offset: 0x8A5D3A4 VA: 0x8A5D3A4
	internal Action GetCompletionAction(Task taskForTracing, ref AsyncMethodBuilderCore.MoveNextRunner runnerToInitialize) { }

	// RVA: 0x8A5D640 Offset: 0x8A5D640 VA: 0x8A5D640
	private Action OutputAsyncCausalityEvents(Task innerTask, Action continuation) { }

	// RVA: 0x8A5D80C Offset: 0x8A5D80C VA: 0x8A5D80C
	internal void PostBoxInitialization(IAsyncStateMachine stateMachine, AsyncMethodBuilderCore.MoveNextRunner runner, Task builtTask) { }

	// RVA: 0x8A5DA14 Offset: 0x8A5DA14 VA: 0x8A5DA14
	internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext) { }

	// RVA: 0x8A5D740 Offset: 0x8A5D740 VA: 0x8A5D740
	internal static Action CreateContinuationWrapper(Action continuation, Action invokeAction, Task innerTask) { }

	// RVA: 0x8A5DDD4 Offset: 0x8A5DDD4 VA: 0x8A5DDD4
	internal static Task TryGetContinuationTask(Action action) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class MoveNextRunner // TypeDefIndex: 40928
{

	// Fields
	private readonly ExecutionContext m_context; // 0x10
	internal IAsyncStateMachine m_stateMachine; // 0x18
	private static ContextCallback s_invokeMoveNext; // 0x0

	// Methods

	// RVA: 0x8A5D5F0 Offset: 0x8A5D5F0 VA: 0x8A5D5F0
	internal void .ctor(ExecutionContext context, IAsyncStateMachine stateMachine) { }

	// RVA: 0x8A5DE64 Offset: 0x8A5DE64 VA: 0x8A5DE64
	internal void Run() { }

	// RVA: 0x8A5E0E8 Offset: 0x8A5E0E8 VA: 0x8A5E0E8
	private static void InvokeMoveNext(object stateMachine) { }
}

// Dll : mscorlib.dll
// Namespace: 
private class ContinuationWrapper // TypeDefIndex: 40929
{

	// Fields
	internal readonly Action m_continuation; // 0x10
	private readonly Action m_invokeAction; // 0x18
	internal readonly Task m_innerTask; // 0x20

	// Methods

	// RVA: 0x8A5DD00 Offset: 0x8A5DD00 VA: 0x8A5DD00
	internal void .ctor(Action continuation, Action invokeAction, Task innerTask) { }

	// RVA: 0x8A5E1F0 Offset: 0x8A5E1F0 VA: 0x8A5E1F0
	internal void Invoke() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 40930
{

	// Fields
	public Task innerTask; // 0x10
	public Action continuation; // 0x18

	// Methods

	// RVA: 0x8A5D738 Offset: 0x8A5D738 VA: 0x8A5D738
	public void .ctor() { }

	// RVA: 0x8A5E214 Offset: 0x8A5E214 VA: 0x8A5E214
	internal void <OutputAsyncCausalityEvents>b__0() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40931
{

	// Fields
	public static readonly AsyncMethodBuilderCore.<>c <>9; // 0x0
	public static SendOrPostCallback <>9__7_0; // 0x8
	public static WaitCallback <>9__7_1; // 0x10

	// Methods

	// RVA: 0x8A5E27C Offset: 0x8A5E27C VA: 0x8A5E27C
	private static void .cctor() { }

	// RVA: 0x8A5E2E0 Offset: 0x8A5E2E0 VA: 0x8A5E2E0
	public void .ctor() { }

	// RVA: 0x8A5E2E8 Offset: 0x8A5E2E8 VA: 0x8A5E2E8
	internal void <ThrowAsync>b__7_0(object state) { }

	// RVA: 0x8A5E378 Offset: 0x8A5E378 VA: 0x8A5E378
	internal void <ThrowAsync>b__7_1(object state) { }
}
