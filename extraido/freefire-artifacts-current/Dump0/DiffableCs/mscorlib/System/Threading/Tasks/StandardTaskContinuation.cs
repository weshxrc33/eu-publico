// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal class StandardTaskContinuation : TaskContinuation // TypeDefIndex: 40374
{

	// Fields
	internal readonly Task m_task; // 0x10
	internal readonly TaskContinuationOptions m_options; // 0x18
	private readonly TaskScheduler m_taskScheduler; // 0x20

	// Methods

	// RVA: 0x8C05A3C Offset: 0x8C05A3C VA: 0x8C05A3C
	internal void .ctor(Task task, TaskContinuationOptions options, TaskScheduler scheduler) { }

	// RVA: 0x8C08E88 Offset: 0x8C08E88 VA: 0x8C08E88 Slot: 4
	internal override void Run(Task completedTask, bool bCanInlineContinuationTask) { }
}
