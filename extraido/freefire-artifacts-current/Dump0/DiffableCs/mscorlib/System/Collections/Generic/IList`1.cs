// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
public interface IList<T> : ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 41367
{

	// Properties
	public abstract T Item { get; set; }

	// Methods

	//  Slot: 0
	public abstract T get_Item(int index);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IList<__Il2CppFullySharedGenericType>.get_Item
	*/

	//  Slot: 1
	public abstract void set_Item(int index, T value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IList<__Il2CppFullySharedGenericType>.set_Item
	*/

	//  Slot: 2
	public abstract int IndexOf(T item);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IList<__Il2CppFullySharedGenericType>.IndexOf
	*/

	//  Slot: 3
	public abstract void Insert(int index, T item);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IList<__Il2CppFullySharedGenericType>.Insert
	*/

	//  Slot: 4
	public abstract void RemoveAt(int index);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IList<__Il2CppFullySharedGenericType>.RemoveAt
	*/
}
