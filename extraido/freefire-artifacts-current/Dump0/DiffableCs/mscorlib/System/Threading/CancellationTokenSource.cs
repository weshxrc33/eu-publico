// Dll : mscorlib.dll
// Namespace: System.Threading
public class CancellationTokenSource : IDisposable // TypeDefIndex: 40276
{

	// Fields
	internal static readonly CancellationTokenSource s_canceledSource; // 0x0
	internal static readonly CancellationTokenSource s_neverCanceledSource; // 0x8
	private static readonly int s_nLists; // 0x10
	private ManualResetEvent _kernelEvent; // 0x10
	private SparselyPopulatedArray<CancellationCallbackInfo>[] _registeredCallbacksLists; // 0x18
	private const int CannotBeCanceled = 0;
	private const int NotCanceledState = 1;
	private const int NotifyingState = 2;
	private const int NotifyingCompleteState = 3;
	private int _state; // 0x20
	private int _threadIDExecutingCallbacks; // 0x24
	private bool _disposed; // 0x28
	private CancellationCallbackInfo _executingCallback; // 0x30
	private Timer _timer; // 0x38
	private static readonly TimerCallback s_timerCallback; // 0x18

	// Properties
	public bool IsCancellationRequested { get; }
	internal bool IsCancellationCompleted { get; }
	internal bool IsDisposed { get; }
	internal int ThreadIDExecutingCallbacks { get; set; }
	public CancellationToken Token { get; }
	internal CancellationCallbackInfo ExecutingCallback { get; }

	// Methods

	// RVA: 0x8BE6654 Offset: 0x8BE6654 VA: 0x8BE6654
	public bool get_IsCancellationRequested() { }

	// RVA: 0x8BE9F44 Offset: 0x8BE9F44 VA: 0x8BE9F44
	internal bool get_IsCancellationCompleted() { }

	// RVA: 0x8BEA43C Offset: 0x8BEA43C VA: 0x8BEA43C
	internal bool get_IsDisposed() { }

	// RVA: 0x8BE9F6C Offset: 0x8BE9F6C VA: 0x8BE9F6C
	internal int get_ThreadIDExecutingCallbacks() { }

	// RVA: 0x8BEA444 Offset: 0x8BEA444 VA: 0x8BEA444
	internal void set_ThreadIDExecutingCallbacks(int value) { }

	// RVA: 0x8BEA46C Offset: 0x8BEA46C VA: 0x8BEA46C
	public CancellationToken get_Token() { }

	// RVA: 0x8BEA554 Offset: 0x8BEA554 VA: 0x8BEA554
	internal CancellationCallbackInfo get_ExecutingCallback() { }

	// RVA: 0x8BEA578 Offset: 0x8BEA578 VA: 0x8BEA578
	public void .ctor() { }

	// RVA: 0x8BEA5B8 Offset: 0x8BEA5B8 VA: 0x8BEA5B8
	public void Cancel() { }

	// RVA: 0x8BEA5E0 Offset: 0x8BEA5E0 VA: 0x8BEA5E0
	public void Cancel(bool throwOnFirstException) { }

	// RVA: 0x8BEA704 Offset: 0x8BEA704 VA: 0x8BEA704
	private static void TimerCallbackLogic(object obj) { }

	// RVA: 0x8BEA824 Offset: 0x8BEA824 VA: 0x8BEA824 Slot: 4
	public void Dispose() { }

	// RVA: 0x8BEA8BC Offset: 0x8BEA8BC VA: 0x8BEA8BC Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8BEA4A8 Offset: 0x8BEA4A8 VA: 0x8BEA4A8
	internal void ThrowIfDisposed() { }

	// RVA: 0x8BEA964 Offset: 0x8BEA964 VA: 0x8BEA964
	private static void ThrowObjectDisposedException() { }

	// RVA: 0x8BE6BEC Offset: 0x8BE6BEC VA: 0x8BE6BEC
	internal CancellationTokenRegistration InternalRegister(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext) { }

	// RVA: 0x8BEA60C Offset: 0x8BEA60C VA: 0x8BEA60C
	private void NotifyCancellation(bool throwOnFirstException) { }

	// RVA: 0x8BEAAD0 Offset: 0x8BEAAD0 VA: 0x8BEAAD0
	private void ExecuteCallbackHandlers(bool throwOnFirstException) { }

	// RVA: 0x8BEB250 Offset: 0x8BEB250 VA: 0x8BEB250
	private void CancellationCallbackCoreWork_OnSyncContext(object obj) { }

	// RVA: 0x8BEB190 Offset: 0x8BEB190 VA: 0x8BEB190
	private void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args) { }

	// RVA: 0x8BEB454 Offset: 0x8BEB454 VA: 0x8BEB454
	public static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2) { }

	// RVA: 0x8BEB8F8 Offset: 0x8BEB8F8 VA: 0x8BEB8F8
	internal static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token) { }

	// RVA: 0x8BE9F90 Offset: 0x8BE9F90 VA: 0x8BE9F90
	internal void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo) { }

	// RVA: 0x8BEB9EC Offset: 0x8BEB9EC VA: 0x8BEB9EC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Linked1CancellationTokenSource : CancellationTokenSource // TypeDefIndex: 40272
{

	// Fields
	private readonly CancellationTokenRegistration _reg1; // 0x40

	// Methods

	// RVA: 0x8BEB598 Offset: 0x8BEB598 VA: 0x8BEB598
	internal void .ctor(CancellationToken token1) { }

	// RVA: 0x8BEBB7C Offset: 0x8BEBB7C VA: 0x8BEBB7C Slot: 5
	protected override void Dispose(bool disposing) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Linked2CancellationTokenSource : CancellationTokenSource // TypeDefIndex: 40273
{

	// Fields
	private readonly CancellationTokenRegistration _reg1; // 0x40
	private readonly CancellationTokenRegistration _reg2; // 0x58

	// Methods

	// RVA: 0x8BEB70C Offset: 0x8BEB70C VA: 0x8BEB70C
	internal void .ctor(CancellationToken token1, CancellationToken token2) { }

	// RVA: 0x8BEBBB8 Offset: 0x8BEBBB8 VA: 0x8BEBBB8 Slot: 5
	protected override void Dispose(bool disposing) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class LinkedNCancellationTokenSource : CancellationTokenSource // TypeDefIndex: 40275
{

	// Fields
	internal static readonly Action<object> s_linkedTokenCancelDelegate; // 0x0

	// Methods

	// RVA: 0x8BEBBFC Offset: 0x8BEBBFC VA: 0x8BEBBFC
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40274
{

	// Fields
	public static readonly CancellationTokenSource.LinkedNCancellationTokenSource.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8BEBCC8 Offset: 0x8BEBCC8 VA: 0x8BEBCC8
	private static void .cctor() { }

	// RVA: 0x8BEBD2C Offset: 0x8BEBD2C VA: 0x8BEBD2C
	public void .ctor() { }

	// RVA: 0x8BEBD34 Offset: 0x8BEBD34 VA: 0x8BEBD34
	internal void <.cctor>b__4_0(object s) { }
}
