// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
public interface IReadOnlyList<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 41370
{

	// Properties
	public abstract T Item { get; }

	// Methods

	//  Slot: 0
	public abstract T get_Item(int index);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IReadOnlyList<__Il2CppFullySharedGenericType>.get_Item
	*/
}
