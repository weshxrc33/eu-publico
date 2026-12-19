// Dll : mscorlib.dll
// Namespace: System.Threading
internal interface IThreadPoolWorkItem // TypeDefIndex: 40309
{

	// Methods

	//  Slot: 0
	public abstract void ExecuteWorkItem();

	//  Slot: 1
	public abstract void MarkAborted(ThreadAbortException tae);
}
