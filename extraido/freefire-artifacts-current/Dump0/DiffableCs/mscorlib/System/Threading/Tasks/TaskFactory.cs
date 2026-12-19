// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
public class TaskFactory // TypeDefIndex: 40382
{

	// Fields
	private readonly CancellationToken m_defaultCancellationToken; // 0x10
	private readonly TaskScheduler m_defaultScheduler; // 0x18
	private readonly TaskCreationOptions m_defaultCreationOptions; // 0x20
	private readonly TaskContinuationOptions m_defaultContinuationOptions; // 0x24

	// Methods

	// RVA: 0x8C0822C Offset: 0x8C0822C VA: 0x8C0822C
	public void .ctor() { }

	// RVA: 0x8C0B0F8 Offset: 0x8C0B0F8 VA: 0x8C0B0F8
	public void .ctor(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler) { }

	// RVA: 0x8C0B2D0 Offset: 0x8C0B2D0 VA: 0x8C0B2D0
	internal static void CheckCreationOptions(TaskCreationOptions creationOptions) { }

	// RVA: 0x8C0B334 Offset: 0x8C0B334 VA: 0x8C0B334
	public Task StartNew(Action<object> action, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }

	// RVA: -1 Offset: -1
	public Task<TResult> StartNew<TResult>(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79BA774 Offset: 0x79BA774 VA: 0x79BA774
	|-TaskFactory.StartNew<object>
	|
	|-RVA: 0x79BA860 Offset: 0x79BA860 VA: 0x79BA860
	|-TaskFactory.StartNew<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8C07784 Offset: 0x8C07784 VA: 0x8C07784
	internal static Task<Task> CommonCWAnyLogic(IList<Task> tasks) { }

	// RVA: 0x8C0B1BC Offset: 0x8C0B1BC VA: 0x8C0B1BC
	internal static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal sealed class CompleteOnInvokePromise : Task<Task>, ITaskCompletionAction // TypeDefIndex: 40381
{

	// Fields
	private IList<Task> _tasks; // 0x58

	// Properties
	public bool InvokeMayRunArbitraryCode { get; }

	// Methods

	// RVA: 0x8C0B478 Offset: 0x8C0B478 VA: 0x8C0B478
	public void .ctor(IList<Task> tasks) { }

	// RVA: 0x8C0B5F4 Offset: 0x8C0B5F4 VA: 0x8C0B5F4 Slot: 14
	public void Invoke(Task completingTask) { }

	// RVA: 0x8C0B950 Offset: 0x8C0B950 VA: 0x8C0B950 Slot: 15
	public bool get_InvokeMayRunArbitraryCode() { }
}
