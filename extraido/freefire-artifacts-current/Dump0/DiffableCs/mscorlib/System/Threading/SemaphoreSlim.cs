// Dll : mscorlib.dll
// Namespace: System.Threading
[DebuggerDisplay("Current Count = {m_currentCount}")]
[ComVisible(false)]
public class SemaphoreSlim : IDisposable // TypeDefIndex: 40287
{

	// Fields
	private int m_currentCount; // 0x10
	private readonly int m_maxCount; // 0x14
	private int m_waitCount; // 0x18
	private object m_lockObj; // 0x20
	private ManualResetEvent m_waitHandle; // 0x28
	private SemaphoreSlim.TaskNode m_asyncHead; // 0x30
	private SemaphoreSlim.TaskNode m_asyncTail; // 0x38
	private static readonly Task<bool> s_trueTask; // 0x0
	private static readonly Task<bool> s_falseTask; // 0x8
	private const int NO_MAXIMUM = 251658498;
	private static Action<object> s_cancellationTokenCanceledEventHandler; // 0x10

	// Methods

	// RVA: 0x8BEC260 Offset: 0x8BEC260 VA: 0x8BEC260
	public void .ctor(int initialCount, int maxCount) { }

	// RVA: 0x8BEC404 Offset: 0x8BEC404 VA: 0x8BEC404
	public void Wait() { }

	// RVA: 0x8BEC410 Offset: 0x8BEC410 VA: 0x8BEC410
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8BECF44 Offset: 0x8BECF44 VA: 0x8BECF44
	private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken) { }

	// RVA: 0x8BED1A4 Offset: 0x8BED1A4 VA: 0x8BED1A4
	public Task WaitAsync() { }

	// RVA: 0x8BECB84 Offset: 0x8BECB84 VA: 0x8BECB84
	public Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8BED1B0 Offset: 0x8BED1B0 VA: 0x8BED1B0
	private SemaphoreSlim.TaskNode CreateAndAddAsyncWaiter() { }

	// RVA: 0x8BED450 Offset: 0x8BED450 VA: 0x8BED450
	private bool RemoveAsyncWaiter(SemaphoreSlim.TaskNode task) { }

	[AsyncStateMachine]
	// RVA: 0x8BED29C Offset: 0x8BED29C VA: 0x8BED29C
	private Task<bool> WaitUntilCountOrTimeoutAsync(SemaphoreSlim.TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x8BED558 Offset: 0x8BED558 VA: 0x8BED558
	public int Release() { }

	// RVA: 0x8BED560 Offset: 0x8BED560 VA: 0x8BED560
	public int Release(int releaseCount) { }

	// RVA: 0x8BED9B4 Offset: 0x8BED9B4 VA: 0x8BED9B4
	private static void QueueWaiterTask(SemaphoreSlim.TaskNode waiterTask) { }

	// RVA: 0x8BED9C0 Offset: 0x8BED9C0 VA: 0x8BED9C0 Slot: 4
	public void Dispose() { }

	// RVA: 0x8BEDA58 Offset: 0x8BEDA58 VA: 0x8BEDA58 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8BEDB08 Offset: 0x8BEDB08 VA: 0x8BEDB08
	private static void CancellationTokenCanceledEventHandler(object obj) { }

	// RVA: 0x8BECB0C Offset: 0x8BECB0C VA: 0x8BECB0C
	private void CheckDispose() { }

	// RVA: 0x8BEC3FC Offset: 0x8BEC3FC VA: 0x8BEC3FC
	private static string GetResourceString(string str) { }

	// RVA: 0x8BEDC80 Offset: 0x8BEDC80 VA: 0x8BEDC80
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class TaskNode : Task<bool>, IThreadPoolWorkItem // TypeDefIndex: 40285
{

	// Fields
	internal SemaphoreSlim.TaskNode Prev; // 0x58
	internal SemaphoreSlim.TaskNode Next; // 0x60

	// Methods

	// RVA: 0x8BED3F8 Offset: 0x8BED3F8 VA: 0x8BED3F8
	internal void .ctor() { }

	// RVA: 0x8BEDDBC Offset: 0x8BEDDBC VA: 0x8BEDDBC Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x8BEDE18 Offset: 0x8BEDE18 VA: 0x8BEDE18 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private struct <WaitUntilCountOrTimeoutAsync>d__32 : IAsyncStateMachine // TypeDefIndex: 40286
{

	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public CancellationToken cancellationToken; // 0x20
	public SemaphoreSlim.TaskNode asyncWaiter; // 0x28
	public int millisecondsTimeout; // 0x30
	public SemaphoreSlim <>4__this; // 0x38
	private CancellationTokenSource <cts>5__2; // 0x40
	private object <>7__wrap2; // 0x48
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<Task> <>u__1; // 0x50
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<bool> <>u__2; // 0x60

	// Methods

	// RVA: 0x8BEDE1C Offset: 0x8BEDE1C VA: 0x8BEDE1C Slot: 4
	private void MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x8BEE860 Offset: 0x8BEE860 VA: 0x8BEE860 Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}
