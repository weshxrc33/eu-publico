// Dll : mscorlib.dll
// Namespace: System.Threading.Tasks
internal interface ITaskCompletionAction // TypeDefIndex: 40366
{

	// Properties
	public abstract bool InvokeMayRunArbitraryCode { get; }

	// Methods

	//  Slot: 0
	public abstract void Invoke(Task completingTask);

	//  Slot: 1
	public abstract bool get_InvokeMayRunArbitraryCode();
}
