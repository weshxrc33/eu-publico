// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation // TypeDefIndex: 40378
{

	// Fields
	private readonly TaskScheduler m_scheduler; // 0x20

	// Methods

	// RVA: 0x8C0385C Offset: 0x8C0385C VA: 0x8C0385C
	internal void .ctor(TaskScheduler scheduler, Action action, bool flowExecutionContext) { }

	// RVA: 0x8C09850 Offset: 0x8C09850 VA: 0x8C09850 Slot: 4
	internal sealed override void Run(Task ignored, bool canInlineContinuationTask) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40377
{

	// Fields
	public static readonly TaskSchedulerAwaitTaskContinuation.<>c <>9; // 0x0
	public static Action<object> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x8C09E14 Offset: 0x8C09E14 VA: 0x8C09E14
	private static void .cctor() { }

	// RVA: 0x8C09E78 Offset: 0x8C09E78 VA: 0x8C09E78
	public void .ctor() { }

	// RVA: 0x8C09E80 Offset: 0x8C09E80 VA: 0x8C09E80
	internal void <Run>b__2_0(object state) { }
}
