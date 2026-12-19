// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal abstract class TaskContinuation // TypeDefIndex: 40373
{

	// Methods

	//  Slot: 4
	internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask);

	// RVA: 0x8C08D14 Offset: 0x8C08D14 VA: 0x8C08D14
	protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection) { }

	// RVA: 0x8C08E80 Offset: 0x8C08E80 VA: 0x8C08E80
	protected void .ctor() { }
}
