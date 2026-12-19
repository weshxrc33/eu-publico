// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
[DebuggerDisplay("Count = {Count}")]
internal class LowLevelList<T> // TypeDefIndex: 41390
{

	// Fields
	private const int _defaultCapacity = 4;
	protected T[] _items; // 0x0
	protected int _size; // 0x0
	protected int _version; // 0x0
	private static readonly T[] s_emptyArray; // 0x0

	// Properties
	public int Capacity { get; set; }
	public int Count { get; }
	public T Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416CE0 Offset: 0x8416CE0 VA: 0x8416CE0
	|-LowLevelList<object>..ctor
	|
	|-RVA: 0x8418428 Offset: 0x8418428 VA: 0x8418428
	|-LowLevelList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416DC0 Offset: 0x8416DC0 VA: 0x8416DC0
	|-LowLevelList<object>..ctor
	|
	|-RVA: 0x8418508 Offset: 0x8418508 VA: 0x8418508
	|-LowLevelList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416F34 Offset: 0x8416F34 VA: 0x8416F34
	|-LowLevelList<object>.get_Capacity
	|
	|-RVA: 0x841867C Offset: 0x841867C VA: 0x841867C
	|-LowLevelList<__Il2CppFullySharedGenericType>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416F50 Offset: 0x8416F50 VA: 0x8416F50
	|-LowLevelList<object>.set_Capacity
	|
	|-RVA: 0x8418698 Offset: 0x8418698 VA: 0x8418698
	|-LowLevelList<__Il2CppFullySharedGenericType>.set_Capacity
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417114 Offset: 0x8417114 VA: 0x8417114
	|-LowLevelList<object>.get_Count
	|
	|-RVA: 0x841885C Offset: 0x841885C VA: 0x841885C
	|-LowLevelList<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841711C Offset: 0x841711C VA: 0x841711C
	|-LowLevelList<object>.get_Item
	|
	|-RVA: 0x8418864 Offset: 0x8418864 VA: 0x8418864
	|-LowLevelList<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417190 Offset: 0x8417190 VA: 0x8417190
	|-LowLevelList<object>.set_Item
	|
	|-RVA: 0x8418928 Offset: 0x8418928 VA: 0x8418928
	|-LowLevelList<__Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841721C Offset: 0x841721C VA: 0x841721C
	|-LowLevelList<object>.Add
	|
	|-RVA: 0x8418B04 Offset: 0x8418B04 VA: 0x8418B04
	|-LowLevelList<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841732C Offset: 0x841732C VA: 0x841732C
	|-LowLevelList<object>.EnsureCapacity
	|
	|-RVA: 0x8418D20 Offset: 0x8418D20 VA: 0x8418D20
	|-LowLevelList<__Il2CppFullySharedGenericType>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84173AC Offset: 0x84173AC VA: 0x84173AC
	|-LowLevelList<object>.AddRange
	|
	|-RVA: 0x8418DF4 Offset: 0x8418DF4 VA: 0x8418DF4
	|-LowLevelList<__Il2CppFullySharedGenericType>.AddRange
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417404 Offset: 0x8417404 VA: 0x8417404
	|-LowLevelList<object>.Clear
	|
	|-RVA: 0x8418E88 Offset: 0x8418E88 VA: 0x8418E88
	|-LowLevelList<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841744C Offset: 0x841744C VA: 0x841744C
	|-LowLevelList<object>.Contains
	|
	|-RVA: 0x8418ED0 Offset: 0x8418ED0 VA: 0x8418ED0
	|-LowLevelList<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841753C Offset: 0x841753C VA: 0x841753C
	|-LowLevelList<object>.CopyTo
	|
	|-RVA: 0x84191A8 Offset: 0x84191A8 VA: 0x84191A8
	|-LowLevelList<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841755C Offset: 0x841755C VA: 0x841755C
	|-LowLevelList<object>.IndexOf
	|
	|-RVA: 0x84191C8 Offset: 0x84191C8 VA: 0x84191C8
	|-LowLevelList<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84175B4 Offset: 0x84175B4 VA: 0x84175B4
	|-LowLevelList<object>.Insert
	|
	|-RVA: 0x8419390 Offset: 0x8419390 VA: 0x8419390
	|-LowLevelList<__Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1
	public void InsertRange(int index, IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417718 Offset: 0x8417718 VA: 0x8417718
	|-LowLevelList<object>.InsertRange
	|
	|-RVA: 0x8419630 Offset: 0x8419630 VA: 0x8419630
	|-LowLevelList<__Il2CppFullySharedGenericType>.InsertRange
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417E9C Offset: 0x8417E9C VA: 0x8417E9C
	|-LowLevelList<object>.Remove
	|
	|-RVA: 0x8419E9C Offset: 0x8419E9C VA: 0x8419E9C
	|-LowLevelList<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	public int RemoveAll(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8417F5C Offset: 0x8417F5C VA: 0x8417F5C
	|-LowLevelList<object>.RemoveAll
	|
	|-RVA: 0x841A0A0 Offset: 0x841A0A0 VA: 0x841A0A0
	|-LowLevelList<__Il2CppFullySharedGenericType>.RemoveAll
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841815C Offset: 0x841815C VA: 0x841815C
	|-LowLevelList<object>.RemoveAt
	|
	|-RVA: 0x841A4E4 Offset: 0x841A4E4 VA: 0x841A4E4
	|-LowLevelList<__Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8418228 Offset: 0x8418228 VA: 0x8418228
	|-LowLevelList<object>.ToArray
	|
	|-RVA: 0x841A6B8 Offset: 0x841A6B8 VA: 0x841A6B8
	|-LowLevelList<__Il2CppFullySharedGenericType>.ToArray
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84182AC Offset: 0x84182AC VA: 0x84182AC
	|-LowLevelList<object>..cctor
	|
	|-RVA: 0x841A73C Offset: 0x841A73C VA: 0x841A73C
	|-LowLevelList<__Il2CppFullySharedGenericType>..cctor
	*/
}
