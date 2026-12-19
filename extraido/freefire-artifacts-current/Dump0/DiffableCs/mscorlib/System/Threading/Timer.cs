// Dll : mscorlib.dll
// Namespace: System.Threading
[ComVisible(true)]
public sealed class Timer : MarshalByRefObject, IDisposable // TypeDefIndex: 40332
{

	// Fields
	private TimerCallback callback; // 0x18
	private object state; // 0x20
	private long due_time_ms; // 0x28
	private long period_ms; // 0x30
	private long next_run; // 0x38
	private bool disposed; // 0x40
	private bool is_dead; // 0x41
	private bool is_added; // 0x42
	private const long MaxValue = 4294967294;

	// Properties
	private static Timer.Scheduler scheduler { get; }

	// Methods

	// RVA: 0x8BFABA0 Offset: 0x8BFABA0 VA: 0x8BFABA0
	private static Timer.Scheduler get_scheduler() { }

	// RVA: 0x8BFAC64 Offset: 0x8BFAC64 VA: 0x8BFAC64
	public void .ctor(TimerCallback callback, object state, int dueTime, int period) { }

	// RVA: 0x8BFAD6C Offset: 0x8BFAD6C VA: 0x8BFAD6C
	public void .ctor(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period) { }

	// RVA: 0x8BFACBC Offset: 0x8BFACBC VA: 0x8BFACBC
	private void Init(TimerCallback callback, object state, long dueTime, long period) { }

	// RVA: 0x8BFB0E4 Offset: 0x8BFB0E4 VA: 0x8BFB0E4
	public bool Change(TimeSpan dueTime, TimeSpan period) { }

	// RVA: 0x8BFB1A4 Offset: 0x8BFB1A4 VA: 0x8BFB1A4 Slot: 6
	public void Dispose() { }

	// RVA: 0x8BFAE48 Offset: 0x8BFAE48 VA: 0x8BFAE48
	private bool Change(long dueTime, long period, bool first) { }

	// RVA: 0x8BFB558 Offset: 0x8BFB558 VA: 0x8BFB558
	internal void KeepRootedWhileScheduled() { }

	// RVA: 0x8BFB384 Offset: 0x8BFB384 VA: 0x8BFB384
	private static long GetTimeMonotonic() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct TimerComparer : IComparer, IComparer<Timer> // TypeDefIndex: 40330
{

	// Methods

	// RVA: 0x8BFB55C Offset: 0x8BFB55C VA: 0x8BFB55C Slot: 4
	private int System.Collections.IComparer.Compare(object x, object y) { }

	// RVA: 0x8BFB688 Offset: 0x8BFB688 VA: 0x8BFB688 Slot: 5
	public int Compare(Timer tx, Timer ty) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Scheduler // TypeDefIndex: 40331
{

	// Fields
	private static readonly Timer.Scheduler instance; // 0x0
	private bool needReSort; // 0x10
	private List<Timer> list; // 0x18
	private long current_next_run; // 0x20
	private ManualResetEvent changed; // 0x28

	// Properties
	public static Timer.Scheduler Instance { get; }

	// Methods

	// RVA: 0x8BFB8DC Offset: 0x8BFB8DC VA: 0x8BFB8DC
	private void InitScheduler() { }

	// RVA: 0x8BFB9E8 Offset: 0x8BFB9E8 VA: 0x8BFB9E8
	private void WakeupScheduler() { }

	// RVA: 0x8BFBA04 Offset: 0x8BFBA04 VA: 0x8BFBA04
	private void SchedulerThread() { }

	// RVA: 0x8BFBEC8 Offset: 0x8BFBEC8 VA: 0x8BFBEC8
	public static Timer.Scheduler get_Instance() { }

	// RVA: 0x8BFBF44 Offset: 0x8BFBF44 VA: 0x8BFBF44
	private void .ctor() { }

	// RVA: 0x8BFB294 Offset: 0x8BFB294 VA: 0x8BFB294
	public void Remove(Timer timer) { }

	// RVA: 0x8BFB388 Offset: 0x8BFB388 VA: 0x8BFB388
	public void Change(Timer timer, long new_next_run) { }

	// RVA: 0x8BFC024 Offset: 0x8BFC024 VA: 0x8BFC024
	private void Add(Timer timer) { }

	// RVA: 0x8BFBFF0 Offset: 0x8BFBFF0 VA: 0x8BFBFF0
	private void InternalRemove(Timer timer) { }

	// RVA: 0x8BFC13C Offset: 0x8BFC13C VA: 0x8BFC13C
	private static void TimerCB(object o) { }

	// RVA: 0x8BFC1B8 Offset: 0x8BFC1B8 VA: 0x8BFC1B8
	private void FireTimer(Timer timer) { }

	// RVA: 0x8BFBB60 Offset: 0x8BFBB60 VA: 0x8BFBB60
	private int RunSchedulerLoop() { }

	// RVA: 0x8BFC284 Offset: 0x8BFC284 VA: 0x8BFC284
	private static void .cctor() { }
}
