// Dll : ECAPackage.dll
// Namespace: ECAPackage
public interface IDebugProxy // TypeDefIndex: 44047
{

	// Methods

	//  Slot: 0
	public abstract void Log(string s);

	//  Slot: 1
	public abstract void LogError(string s, Exception exception);

	//  Slot: 2
	public abstract void Assert(bool condition, string message);
}
