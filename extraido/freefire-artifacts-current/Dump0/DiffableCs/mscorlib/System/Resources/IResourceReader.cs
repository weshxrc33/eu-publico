// Dll : mscorlib.dll
// Namespace: System.Resources
public interface IResourceReader : IEnumerable, IDisposable // TypeDefIndex: 40948
{

	// Methods

	//  Slot: 0
	public abstract void Close();

	//  Slot: 1
	public abstract IDictionaryEnumerator GetEnumerator();
}
