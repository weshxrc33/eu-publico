// Dll : mscorlib.dll
// Namespace: System.Collections.ObjectModel
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[DefaultMember("Item")]
[Serializable]
public class Collection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 41347
{

	// Fields
	private IList<T> items; // 0x0

	// Properties
	public int Count { get; }
	public T Item { get; set; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370A88 Offset: 0x8370A88 VA: 0x8370A88
	|-Collection<object>..ctor
	|
	|-RVA: 0x8373B3C Offset: 0x8373B3C VA: 0x8373B3C
	|-Collection<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 34
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370B48 Offset: 0x8370B48 VA: 0x8370B48
	|-Collection<object>.get_Count
	|
	|-RVA: 0x8373C24 Offset: 0x8373C24 VA: 0x8373C24
	|-Collection<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 33
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370C40 Offset: 0x8370C40 VA: 0x8370C40
	|-Collection<object>.get_Item
	|
	|-RVA: 0x8373D1C Offset: 0x8373D1C VA: 0x8373D1C
	|-Collection<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370D2C Offset: 0x8370D2C VA: 0x8370D2C
	|-Collection<object>.set_Item
	|
	|-RVA: 0x8373EBC Offset: 0x8373EBC VA: 0x8373EBC
	|-Collection<__Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8370F60 Offset: 0x8370F60 VA: 0x8370F60
	|-Collection<object>.Add
	|
	|-RVA: 0x8374200 Offset: 0x8374200 VA: 0x8374200
	|-Collection<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 22
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371168 Offset: 0x8371168 VA: 0x8371168
	|-Collection<object>.Clear
	|
	|-RVA: 0x8374518 Offset: 0x8374518 VA: 0x8374518
	|-Collection<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371290 Offset: 0x8371290 VA: 0x8371290
	|-Collection<object>.CopyTo
	|
	|-RVA: 0x8374640 Offset: 0x8374640 VA: 0x8374640
	|-Collection<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371390 Offset: 0x8371390 VA: 0x8371390
	|-Collection<object>.Contains
	|
	|-RVA: 0x8374740 Offset: 0x8374740 VA: 0x8374740
	|-Collection<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371480 Offset: 0x8371480 VA: 0x8371480
	|-Collection<object>.GetEnumerator
	|
	|-RVA: 0x8374954 Offset: 0x8374954 VA: 0x8374954
	|-Collection<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371578 Offset: 0x8371578 VA: 0x8371578
	|-Collection<object>.IndexOf
	|
	|-RVA: 0x8374A4C Offset: 0x8374A4C VA: 0x8374A4C
	|-Collection<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371668 Offset: 0x8371668 VA: 0x8371668
	|-Collection<object>.Insert
	|
	|-RVA: 0x8374C60 Offset: 0x8374C60 VA: 0x8374C60
	|-Collection<__Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x837189C Offset: 0x837189C VA: 0x837189C
	|-Collection<object>.Remove
	|
	|-RVA: 0x8374FA4 Offset: 0x8374FA4 VA: 0x8374FA4
	|-Collection<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 28
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371AD0 Offset: 0x8371AD0 VA: 0x8371AD0
	|-Collection<object>.RemoveAt
	|
	|-RVA: 0x83752B0 Offset: 0x83752B0 VA: 0x83752B0
	|-Collection<__Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 35
	protected virtual void ClearItems() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371CF4 Offset: 0x8371CF4 VA: 0x8371CF4
	|-Collection<object>.ClearItems
	|
	|-RVA: 0x83754D4 Offset: 0x83754D4 VA: 0x83754D4
	|-Collection<__Il2CppFullySharedGenericType>.ClearItems
	*/

	// RVA: -1 Offset: -1 Slot: 36
	protected virtual void InsertItem(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371DF0 Offset: 0x8371DF0 VA: 0x8371DF0
	|-Collection<object>.InsertItem
	|
	|-RVA: 0x83755D0 Offset: 0x83755D0 VA: 0x83755D0
	|-Collection<__Il2CppFullySharedGenericType>.InsertItem
	*/

	// RVA: -1 Offset: -1 Slot: 37
	protected virtual void RemoveItem(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371EF0 Offset: 0x8371EF0 VA: 0x8371EF0
	|-Collection<object>.RemoveItem
	|
	|-RVA: 0x83757F4 Offset: 0x83757F4 VA: 0x83757F4
	|-Collection<__Il2CppFullySharedGenericType>.RemoveItem
	*/

	// RVA: -1 Offset: -1 Slot: 38
	protected virtual void SetItem(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8371FE0 Offset: 0x8371FE0 VA: 0x8371FE0
	|-Collection<object>.SetItem
	|
	|-RVA: 0x83758E4 Offset: 0x83758E4 VA: 0x83758E4
	|-Collection<__Il2CppFullySharedGenericType>.SetItem
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83720E0 Offset: 0x83720E0 VA: 0x83720E0
	|-Collection<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8375B08 Offset: 0x8375B08 VA: 0x8375B08
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83721DC Offset: 0x83721DC VA: 0x83721DC
	|-Collection<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8375C04 Offset: 0x8375C04 VA: 0x8375C04
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83722A8 Offset: 0x83722A8 VA: 0x83722A8
	|-Collection<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8375CD0 Offset: 0x8375CD0 VA: 0x8375CD0
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83722B0 Offset: 0x83722B0 VA: 0x83722B0
	|-Collection<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8375CD8 Offset: 0x8375CD8 VA: 0x8375CD8
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x837239C Offset: 0x837239C VA: 0x837239C
	|-Collection<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8375DC4 Offset: 0x8375DC4 VA: 0x8375DC4
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private object System.Collections.IList.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83729E4 Offset: 0x83729E4 VA: 0x83729E4
	|-Collection<object>.System.Collections.IList.get_Item
	|
	|-RVA: 0x83764F8 Offset: 0x83764F8 VA: 0x83764F8
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private void System.Collections.IList.set_Item(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8372AD0 Offset: 0x8372AD0 VA: 0x8372AD0
	|-Collection<object>.System.Collections.IList.set_Item
	|
	|-RVA: 0x83766A4 Offset: 0x83766A4 VA: 0x83766A4
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private bool System.Collections.IList.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8372CA4 Offset: 0x8372CA4 VA: 0x8372CA4
	|-Collection<object>.System.Collections.IList.get_IsReadOnly
	|
	|-RVA: 0x8376974 Offset: 0x8376974 VA: 0x8376974
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private bool System.Collections.IList.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8372DA0 Offset: 0x8372DA0 VA: 0x8372DA0
	|-Collection<object>.System.Collections.IList.get_IsFixedSize
	|
	|-RVA: 0x8376A70 Offset: 0x8376A70 VA: 0x8376A70
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private int System.Collections.IList.Add(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8372F34 Offset: 0x8372F34 VA: 0x8372F34
	|-Collection<object>.System.Collections.IList.Add
	|
	|-RVA: 0x8376C04 Offset: 0x8376C04 VA: 0x8376C04
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.Add
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.IList.Contains(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8373218 Offset: 0x8373218 VA: 0x8373218
	|-Collection<object>.System.Collections.IList.Contains
	|
	|-RVA: 0x8377008 Offset: 0x8377008 VA: 0x8377008
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private int System.Collections.IList.IndexOf(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83733B4 Offset: 0x83733B4 VA: 0x83733B4
	|-Collection<object>.System.Collections.IList.IndexOf
	|
	|-RVA: 0x83771F4 Offset: 0x83771F4 VA: 0x83771F4
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IList.Insert(int index, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8373554 Offset: 0x8373554 VA: 0x8373554
	|-Collection<object>.System.Collections.IList.Insert
	|
	|-RVA: 0x83773DC Offset: 0x83773DC VA: 0x83773DC
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private void System.Collections.IList.Remove(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8373820 Offset: 0x8373820 VA: 0x8373820
	|-Collection<object>.System.Collections.IList.Remove
	|
	|-RVA: 0x8377798 Offset: 0x8377798 VA: 0x8377798
	|-Collection<__Il2CppFullySharedGenericType>.System.Collections.IList.Remove
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8373AA8 Offset: 0x8373AA8 VA: 0x8373AA8
	|-Collection<object>.IsCompatibleObject
	|
	|-RVA: 0x8377A80 Offset: 0x8377A80 VA: 0x8377A80
	|-Collection<__Il2CppFullySharedGenericType>.IsCompatibleObject
	*/
}
