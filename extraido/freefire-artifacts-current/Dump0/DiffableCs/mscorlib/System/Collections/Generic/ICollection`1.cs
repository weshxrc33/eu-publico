// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
public interface ICollection<T> : IEnumerable<T>, IEnumerable // TypeDefIndex: 41357
{

	// Properties
	public abstract int Count { get; }
	public abstract bool IsReadOnly { get; }

	// Methods

	//  Slot: 0
	public abstract int get_Count();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.get_Count
	*/

	//  Slot: 1
	public abstract bool get_IsReadOnly();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	//  Slot: 2
	public abstract void Add(T item);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.Add
	*/

	//  Slot: 3
	public abstract void Clear();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.Clear
	*/

	//  Slot: 4
	public abstract bool Contains(T item);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.Contains
	*/

	//  Slot: 5
	public abstract void CopyTo(T[] array, int arrayIndex);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.CopyTo
	*/

	//  Slot: 6
	public abstract bool Remove(T item);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-ICollection<__Il2CppFullySharedGenericType>.Remove
	*/
}
