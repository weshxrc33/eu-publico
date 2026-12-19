// Dll : mscorlib.dll
// Namespace: System.Collections
public interface ICollection : IEnumerable // TypeDefIndex: 41307
{

	// Properties
	public abstract int Count { get; }
	public abstract object SyncRoot { get; }
	public abstract bool IsSynchronized { get; }

	// Methods

	//  Slot: 0
	public abstract void CopyTo(Array array, int index);

	//  Slot: 1
	public abstract int get_Count();

	//  Slot: 2
	public abstract object get_SyncRoot();

	//  Slot: 3
	public abstract bool get_IsSynchronized();
}
