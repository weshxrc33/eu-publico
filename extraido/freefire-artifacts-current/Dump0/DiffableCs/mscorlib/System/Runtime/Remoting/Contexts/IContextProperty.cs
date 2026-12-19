// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Contexts
[ComVisible(true)]
public interface IContextProperty // TypeDefIndex: 40635
{

	// Properties
	public abstract string Name { get; }

	// Methods

	//  Slot: 0
	public abstract string get_Name();

	//  Slot: 1
	public abstract void Freeze(Context newContext);

	//  Slot: 2
	public abstract bool IsNewContextOK(Context newCtx);
}
