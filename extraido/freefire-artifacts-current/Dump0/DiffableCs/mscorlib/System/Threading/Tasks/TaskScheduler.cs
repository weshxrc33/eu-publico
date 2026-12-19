// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
[DebuggerDisplay("Id={Id}")]
[DebuggerTypeProxy]
public abstract class TaskScheduler // TypeDefIndex: 40384
{

	// Fields
	private static ConditionalWeakTable<TaskScheduler, object> s_activeTaskSchedulers; // 0x0
	private static readonly TaskScheduler s_defaultTaskScheduler; // 0x8
	internal static int s_taskSchedulerIdCounter; // 0x10
	private int m_taskSchedulerId; // 0x10
	private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException; // 0x18
	private static readonly Lock _unobservedTaskExceptionLockObject; // 0x20

	// Properties
	internal virtual bool RequiresAtomicStartTransition { get; }
	public static TaskScheduler Default { get; }
	public static TaskScheduler Current { get; }
	internal static TaskScheduler InternalCurrent { get; }
	public int Id { get; }

	// Methods

	//  Slot: 4
	protected internal abstract void QueueTask(Task task);

	//  Slot: 5
	protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued);

	// RVA: 0x8C0438C Offset: 0x8C0438C VA: 0x8C0438C
	internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued) { }

	// RVA: 0x8C0B998 Offset: 0x8C0B998 VA: 0x8C0B998 Slot: 6
	protected internal virtual bool TryDequeue(Task task) { }

	// RVA: 0x8C0B9A0 Offset: 0x8C0B9A0 VA: 0x8C0B9A0 Slot: 7
	internal virtual void NotifyWorkItemProgress() { }

	// RVA: 0x8C0B9A4 Offset: 0x8C0B9A4 VA: 0x8C0B9A4 Slot: 8
	internal virtual bool get_RequiresAtomicStartTransition() { }

	// RVA: 0x8C0B9AC Offset: 0x8C0B9AC VA: 0x8C0B9AC
	protected void .ctor() { }

	// RVA: 0x8C0B9B4 Offset: 0x8C0B9B4 VA: 0x8C0B9B4
	public static TaskScheduler get_Default() { }

	// RVA: 0x8C0518C Offset: 0x8C0518C VA: 0x8C0518C
	public static TaskScheduler get_Current() { }

	// RVA: 0x8C03698 Offset: 0x8C03698 VA: 0x8C03698
	internal static TaskScheduler get_InternalCurrent() { }

	// RVA: 0x8C045BC Offset: 0x8C045BC VA: 0x8C045BC
	public int get_Id() { }

	// RVA: 0x8C0A7A0 Offset: 0x8C0A7A0 VA: 0x8C0A7A0
	internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea) { }

	// RVA: 0x8C0BA74 Offset: 0x8C0BA74 VA: 0x8C0BA74
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class SystemThreadingTasks_TaskSchedulerDebugView // TypeDefIndex: 40383
{
}
