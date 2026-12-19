// Dll : System.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
[DebuggerTypeProxy]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
public class SortedList<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>> // TypeDefIndex: 43305
{

	// Fields
	private TKey[] keys; // 0x0
	private TValue[] values; // 0x0
	private int _size; // 0x0
	private int version; // 0x0
	private IComparer<TKey> comparer; // 0x0
	private SortedList.KeyList<TKey, TValue> keyList; // 0x0
	private SortedList.ValueList<TKey, TValue> valueList; // 0x0
	private object _syncRoot; // 0x0
	private const int DefaultCapacity = 4;
	private const int MaxArrayLength = -142573552;

	// Properties
	public int Capacity { set; }
	public IComparer<TKey> Comparer { get; }
	public int Count { get; }
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public TValue Item { get; set; }
	private object System.Collections.IDictionary.Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D9864 Offset: 0x85D9864 VA: 0x85D9864
	|-SortedList<int, object>..ctor
	|
	|-RVA: 0x85DCD18 Offset: 0x85DCD18 VA: 0x85DCD18
	|-SortedList<uint, uint>..ctor
	|
	|-RVA: 0x85E0158 Offset: 0x85E0158 VA: 0x85E0158
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D9928 Offset: 0x85D9928 VA: 0x85D9928
	|-SortedList<int, object>..ctor
	|
	|-RVA: 0x85DCDDC Offset: 0x85DCDDC VA: 0x85DCDDC
	|-SortedList<uint, uint>..ctor
	|
	|-RVA: 0x85E02AC Offset: 0x85E02AC VA: 0x85E02AC
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D9988 Offset: 0x85D9988 VA: 0x85D9988
	|-SortedList<int, object>..ctor
	|
	|-RVA: 0x85DCE3C Offset: 0x85DCE3C VA: 0x85DCE3C
	|-SortedList<uint, uint>..ctor
	|
	|-RVA: 0x85E0348 Offset: 0x85E0348 VA: 0x85E0348
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D9A50 Offset: 0x85D9A50 VA: 0x85D9A50
	|-SortedList<int, object>..ctor
	|
	|-RVA: 0x85DCF04 Offset: 0x85DCF04 VA: 0x85DCF04
	|-SortedList<uint, uint>..ctor
	|
	|-RVA: 0x85E0434 Offset: 0x85E0434 VA: 0x85E0434
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D9A9C Offset: 0x85D9A9C VA: 0x85D9A9C
	|-SortedList<int, object>..ctor
	|
	|-RVA: 0x85DCF50 Offset: 0x85DCF50 VA: 0x85DCF50
	|-SortedList<uint, uint>..ctor
	|
	|-RVA: 0x85E04C4 Offset: 0x85E04C4 VA: 0x85E04C4
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA29C Offset: 0x85DA29C VA: 0x85DA29C
	|-SortedList<int, object>.Add
	|
	|-RVA: 0x85DD750 Offset: 0x85DD750 VA: 0x85DD750
	|-SortedList<uint, uint>.Add
	|
	|-RVA: 0x85E0EF0 Offset: 0x85E0EF0 VA: 0x85E0EF0
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA3D4 Offset: 0x85DA3D4 VA: 0x85DA3D4
	|-SortedList<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x85DD888 Offset: 0x85DD888 VA: 0x85DD888
	|-SortedList<uint, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x85E13AC Offset: 0x85E13AC VA: 0x85E13AC
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA470 Offset: 0x85DA470 VA: 0x85DA470
	|-SortedList<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x85DD920 Offset: 0x85DD920 VA: 0x85DD920
	|-SortedList<uint, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x85E1624 Offset: 0x85E1624 VA: 0x85E1624
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA5DC Offset: 0x85DA5DC VA: 0x85DA5DC
	|-SortedList<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x85DDA80 Offset: 0x85DDA80 VA: 0x85DDA80
	|-SortedList<uint, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x85E19B0 Offset: 0x85E19B0 VA: 0x85E19B0
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1
	public void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA770 Offset: 0x85DA770 VA: 0x85DA770
	|-SortedList<int, object>.set_Capacity
	|
	|-RVA: 0x85DDC08 Offset: 0x85DDC08 VA: 0x85DDC08
	|-SortedList<uint, uint>.set_Capacity
	|
	|-RVA: 0x85E1DA8 Offset: 0x85E1DA8 VA: 0x85E1DA8
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Capacity
	*/

	// RVA: -1 Offset: -1
	public IComparer<TKey> get_Comparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA9B0 Offset: 0x85DA9B0 VA: 0x85DA9B0
	|-SortedList<int, object>.get_Comparer
	|
	|-RVA: 0x85DDE48 Offset: 0x85DDE48 VA: 0x85DDE48
	|-SortedList<uint, uint>.get_Comparer
	|
	|-RVA: 0x85E2048 Offset: 0x85E2048 VA: 0x85E2048
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Comparer
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DA9B8 Offset: 0x85DA9B8 VA: 0x85DA9B8
	|-SortedList<int, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x85DDE50 Offset: 0x85DDE50 VA: 0x85DDE50
	|-SortedList<uint, uint>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x85E2050 Offset: 0x85E2050 VA: 0x85E2050
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 37
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAD2C Offset: 0x85DAD2C VA: 0x85DAD2C
	|-SortedList<int, object>.get_Count
	|
	|-RVA: 0x85DE1DC Offset: 0x85DE1DC VA: 0x85DE1DC
	|-SortedList<uint, uint>.get_Count
	|
	|-RVA: 0x85E2508 Offset: 0x85E2508 VA: 0x85E2508
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAD34 Offset: 0x85DAD34 VA: 0x85DAD34
	|-SortedList<int, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x85DE1E4 Offset: 0x85DE1E4 VA: 0x85DE1E4
	|-SortedList<uint, uint>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x85E2510 Offset: 0x85E2510 VA: 0x85E2510
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAD74 Offset: 0x85DAD74 VA: 0x85DAD74
	|-SortedList<int, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x85DE224 Offset: 0x85DE224 VA: 0x85DE224
	|-SortedList<uint, uint>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x85E258C Offset: 0x85E258C VA: 0x85E258C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DADB4 Offset: 0x85DADB4 VA: 0x85DADB4
	|-SortedList<int, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x85DE264 Offset: 0x85DE264 VA: 0x85DE264
	|-SortedList<uint, uint>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x85E2608 Offset: 0x85E2608 VA: 0x85E2608
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DADF4 Offset: 0x85DADF4 VA: 0x85DADF4
	|-SortedList<int, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x85DE2A4 Offset: 0x85DE2A4 VA: 0x85DE2A4
	|-SortedList<uint, uint>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x85E2684 Offset: 0x85E2684 VA: 0x85E2684
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1
	private SortedList.KeyList<TKey, TValue> GetKeyListHelper() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAE34 Offset: 0x85DAE34 VA: 0x85DAE34
	|-SortedList<int, object>.GetKeyListHelper
	|
	|-RVA: 0x85DE2E4 Offset: 0x85DE2E4 VA: 0x85DE2E4
	|-SortedList<uint, uint>.GetKeyListHelper
	|
	|-RVA: 0x85E2700 Offset: 0x85E2700 VA: 0x85E2700
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetKeyListHelper
	*/

	// RVA: -1 Offset: -1
	private SortedList.ValueList<TKey, TValue> GetValueListHelper() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAF14 Offset: 0x85DAF14 VA: 0x85DAF14
	|-SortedList<int, object>.GetValueListHelper
	|
	|-RVA: 0x85DE3C4 Offset: 0x85DE3C4 VA: 0x85DE3C4
	|-SortedList<uint, uint>.GetValueListHelper
	|
	|-RVA: 0x85E2808 Offset: 0x85E2808 VA: 0x85E2808
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetValueListHelper
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAFF4 Offset: 0x85DAFF4 VA: 0x85DAFF4
	|-SortedList<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x85DE4A4 Offset: 0x85DE4A4 VA: 0x85DE4A4
	|-SortedList<uint, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x85E2910 Offset: 0x85E2910 VA: 0x85E2910
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private bool System.Collections.IDictionary.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DAFFC Offset: 0x85DAFFC VA: 0x85DAFFC
	|-SortedList<int, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x85DE4AC Offset: 0x85DE4AC VA: 0x85DE4AC
	|-SortedList<uint, uint>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x85E2918 Offset: 0x85E2918 VA: 0x85E2918
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private bool System.Collections.IDictionary.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB004 Offset: 0x85DB004 VA: 0x85DB004
	|-SortedList<int, object>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x85DE4B4 Offset: 0x85DE4B4 VA: 0x85DE4B4
	|-SortedList<uint, uint>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x85E2920 Offset: 0x85E2920 VA: 0x85E2920
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 35
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB00C Offset: 0x85DB00C VA: 0x85DB00C
	|-SortedList<int, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85DE4BC Offset: 0x85DE4BC VA: 0x85DE4BC
	|-SortedList<uint, uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85E2928 Offset: 0x85E2928 VA: 0x85E2928
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 34
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB014 Offset: 0x85DB014 VA: 0x85DB014
	|-SortedList<int, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85DE4C4 Offset: 0x85DE4C4 VA: 0x85DE4C4
	|-SortedList<uint, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85E2930 Offset: 0x85E2930 VA: 0x85E2930
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB0A0 Offset: 0x85DB0A0 VA: 0x85DB0A0
	|-SortedList<int, object>.Clear
	|
	|-RVA: 0x85DE550 Offset: 0x85DE550 VA: 0x85DE550
	|-SortedList<uint, uint>.Clear
	|
	|-RVA: 0x85E29BC Offset: 0x85E29BC VA: 0x85E29BC
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB0DC Offset: 0x85DB0DC VA: 0x85DB0DC
	|-SortedList<int, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x85DE560 Offset: 0x85DE560 VA: 0x85DE560
	|-SortedList<uint, uint>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x85E2A8C Offset: 0x85E2A8C VA: 0x85E2A8C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB224 Offset: 0x85DB224 VA: 0x85DB224
	|-SortedList<int, object>.ContainsKey
	|
	|-RVA: 0x85DE6A8 Offset: 0x85DE6A8 VA: 0x85DE6A8
	|-SortedList<uint, uint>.ContainsKey
	|
	|-RVA: 0x85E2C78 Offset: 0x85E2C78 VA: 0x85E2C78
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool ContainsValue(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB2B0 Offset: 0x85DB2B0 VA: 0x85DB2B0
	|-SortedList<int, object>.ContainsValue
	|
	|-RVA: 0x85DE734 Offset: 0x85DE734 VA: 0x85DE734
	|-SortedList<uint, uint>.ContainsValue
	|
	|-RVA: 0x85E2E24 Offset: 0x85E2E24 VA: 0x85E2E24
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsValue
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB334 Offset: 0x85DB334 VA: 0x85DB334
	|-SortedList<int, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x85DE7B8 Offset: 0x85DE7B8 VA: 0x85DE7B8
	|-SortedList<uint, uint>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x85E2FD0 Offset: 0x85E2FD0 VA: 0x85E2FD0
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DB594 Offset: 0x85DB594 VA: 0x85DB594
	|-SortedList<int, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85DEA10 Offset: 0x85DEA10 VA: 0x85DEA10
	|-SortedList<uint, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85E3538 Offset: 0x85E3538 VA: 0x85E3538
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	private void EnsureCapacity(int min) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBB48 Offset: 0x85DBB48 VA: 0x85DBB48
	|-SortedList<int, object>.EnsureCapacity
	|
	|-RVA: 0x85DEFBC Offset: 0x85DEFBC VA: 0x85DEFBC
	|-SortedList<uint, uint>.EnsureCapacity
	|
	|-RVA: 0x85E3F68 Offset: 0x85E3F68 VA: 0x85E3F68
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EnsureCapacity
	*/

	// RVA: -1 Offset: -1
	private TValue GetByIndex(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBBC8 Offset: 0x85DBBC8 VA: 0x85DBBC8
	|-SortedList<int, object>.GetByIndex
	|
	|-RVA: 0x85DF03C Offset: 0x85DF03C VA: 0x85DF03C
	|-SortedList<uint, uint>.GetByIndex
	|
	|-RVA: 0x85E4024 Offset: 0x85E4024 VA: 0x85E4024
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetByIndex
	*/

	// RVA: -1 Offset: -1
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBC98 Offset: 0x85DBC98 VA: 0x85DBC98
	|-SortedList<int, object>.GetEnumerator
	|
	|-RVA: 0x85DF10C Offset: 0x85DF10C VA: 0x85DF10C
	|-SortedList<uint, uint>.GetEnumerator
	|
	|-RVA: 0x85E4138 Offset: 0x85E4138 VA: 0x85E4138
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBD30 Offset: 0x85DBD30 VA: 0x85DBD30
	|-SortedList<int, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x85DF198 Offset: 0x85DF198 VA: 0x85DF198
	|-SortedList<uint, uint>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x85E422C Offset: 0x85E422C VA: 0x85E422C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBDC8 Offset: 0x85DBDC8 VA: 0x85DBDC8
	|-SortedList<int, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x85DF224 Offset: 0x85DF224 VA: 0x85DF224
	|-SortedList<uint, uint>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x85E4320 Offset: 0x85E4320 VA: 0x85E4320
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBE60 Offset: 0x85DBE60 VA: 0x85DBE60
	|-SortedList<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85DF2B0 Offset: 0x85DF2B0 VA: 0x85DF2B0
	|-SortedList<uint, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85E4414 Offset: 0x85E4414 VA: 0x85E4414
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private TKey GetKey(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBEF8 Offset: 0x85DBEF8 VA: 0x85DBEF8
	|-SortedList<int, object>.GetKey
	|
	|-RVA: 0x85DF33C Offset: 0x85DF33C VA: 0x85DF33C
	|-SortedList<uint, uint>.GetKey
	|
	|-RVA: 0x85E4508 Offset: 0x85E4508 VA: 0x85E4508
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetKey
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DBFC8 Offset: 0x85DBFC8 VA: 0x85DBFC8
	|-SortedList<int, object>.get_Item
	|
	|-RVA: 0x85DF40C Offset: 0x85DF40C VA: 0x85DF40C
	|-SortedList<uint, uint>.get_Item
	|
	|-RVA: 0x85E461C Offset: 0x85E461C VA: 0x85E461C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC0FC Offset: 0x85DC0FC VA: 0x85DC0FC
	|-SortedList<int, object>.set_Item
	|
	|-RVA: 0x85DF540 Offset: 0x85DF540 VA: 0x85DF540
	|-SortedList<uint, uint>.set_Item
	|
	|-RVA: 0x85E4930 Offset: 0x85E4930 VA: 0x85E4930
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC208 Offset: 0x85DC208 VA: 0x85DC208
	|-SortedList<int, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x85DF644 Offset: 0x85DF644 VA: 0x85DF644
	|-SortedList<uint, uint>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x85E4E68 Offset: 0x85E4E68 VA: 0x85E4E68
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC37C Offset: 0x85DC37C VA: 0x85DC37C
	|-SortedList<int, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x85DF7F0 Offset: 0x85DF7F0 VA: 0x85DF7F0
	|-SortedList<uint, uint>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x85E510C Offset: 0x85E510C VA: 0x85E510C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1
	public int IndexOfKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC634 Offset: 0x85DC634 VA: 0x85DC634
	|-SortedList<int, object>.IndexOfKey
	|
	|-RVA: 0x85DFAB8 Offset: 0x85DFAB8 VA: 0x85DFAB8
	|-SortedList<uint, uint>.IndexOfKey
	|
	|-RVA: 0x85E5590 Offset: 0x85E5590 VA: 0x85E5590
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IndexOfKey
	*/

	// RVA: -1 Offset: -1
	public int IndexOfValue(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC6A0 Offset: 0x85DC6A0 VA: 0x85DC6A0
	|-SortedList<int, object>.IndexOfValue
	|
	|-RVA: 0x85DFB24 Offset: 0x85DFB24 VA: 0x85DFB24
	|-SortedList<uint, uint>.IndexOfValue
	|
	|-RVA: 0x85E580C Offset: 0x85E580C VA: 0x85E580C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IndexOfValue
	*/

	// RVA: -1 Offset: -1
	private void Insert(int index, TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC6F8 Offset: 0x85DC6F8 VA: 0x85DC6F8
	|-SortedList<int, object>.Insert
	|
	|-RVA: 0x85DFB7C Offset: 0x85DFB7C VA: 0x85DFB7C
	|-SortedList<uint, uint>.Insert
	|
	|-RVA: 0x85E59D4 Offset: 0x85E59D4 VA: 0x85E59D4
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC860 Offset: 0x85DC860 VA: 0x85DC860
	|-SortedList<int, object>.TryGetValue
	|
	|-RVA: 0x85DFCDC Offset: 0x85DFCDC VA: 0x85DFCDC
	|-SortedList<uint, uint>.TryGetValue
	|
	|-RVA: 0x85E5D6C Offset: 0x85E5D6C VA: 0x85E5D6C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DC940 Offset: 0x85DC940 VA: 0x85DC940
	|-SortedList<int, object>.RemoveAt
	|
	|-RVA: 0x85DFDB0 Offset: 0x85DFDB0 VA: 0x85DFDB0
	|-SortedList<uint, uint>.RemoveAt
	|
	|-RVA: 0x85E5FF0 Offset: 0x85E5FF0 VA: 0x85E5FF0
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DCA78 Offset: 0x85DCA78 VA: 0x85DCA78
	|-SortedList<int, object>.Remove
	|
	|-RVA: 0x85DFEB8 Offset: 0x85DFEB8 VA: 0x85DFEB8
	|-SortedList<uint, uint>.Remove
	|
	|-RVA: 0x85E6378 Offset: 0x85E6378 VA: 0x85E6378
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private void System.Collections.IDictionary.Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DCB48 Offset: 0x85DCB48 VA: 0x85DCB48
	|-SortedList<int, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x85DFF88 Offset: 0x85DFF88 VA: 0x85DFF88
	|-SortedList<uint, uint>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x85E657C Offset: 0x85E657C VA: 0x85E657C
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Remove
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleKey(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85DCC44 Offset: 0x85DCC44 VA: 0x85DCC44
	|-SortedList<int, object>.IsCompatibleKey
	|
	|-RVA: 0x85E0084 Offset: 0x85E0084 VA: 0x85E0084
	|-SortedList<uint, uint>.IsCompatibleKey
	|
	|-RVA: 0x85E6770 Offset: 0x85E6770 VA: 0x85E6770
	|-SortedList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IsCompatibleKey
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
private struct Enumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator // TypeDefIndex: 43300
{

	// Fields
	private SortedList<TKey, TValue> _sortedList; // 0x0
	private TKey _key; // 0x0
	private TValue _value; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private int _getEnumeratorRetType; // 0x0

	// Properties
	private object System.Collections.IDictionaryEnumerator.Key { get; }
	private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry { get; }
	public KeyValuePair<TKey, TValue> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }
	private object System.Collections.IDictionaryEnumerator.Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A44C Offset: 0x7F3A44C VA: 0x7F3A44C
	|-SortedList.Enumerator<int, object>..ctor
	|
	|-RVA: 0x7F899BC Offset: 0x7F899BC VA: 0x7F899BC
	|-SortedList.Enumerator<uint, uint>..ctor
	|
	|-RVA: 0x7FA4CD4 Offset: 0x7FA4CD4 VA: 0x7FA4CD4
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A4EC Offset: 0x7F3A4EC VA: 0x7F3A4EC
	|-SortedList.Enumerator<int, object>.Dispose
	|
	|-RVA: 0x7F89A54 Offset: 0x7F89A54 VA: 0x7F89A54
	|-SortedList.Enumerator<uint, uint>.Dispose
	|
	|-RVA: 0x7FA504C Offset: 0x7FA504C VA: 0x7FA504C
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IDictionaryEnumerator.get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A50C Offset: 0x7F3A50C VA: 0x7F3A50C
	|-SortedList.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0x7F89A6C Offset: 0x7F89A6C VA: 0x7F89A6C
	|-SortedList.Enumerator<uint, uint>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0x7FA5228 Offset: 0x7FA5228 VA: 0x7FA5228
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A628 Offset: 0x7F3A628 VA: 0x7F3A628
	|-SortedList.Enumerator<int, object>.MoveNext
	|
	|-RVA: 0x7F89B88 Offset: 0x7F89B88 VA: 0x7F89B88
	|-SortedList.Enumerator<uint, uint>.MoveNext
	|
	|-RVA: 0x7FA5574 Offset: 0x7FA5574 VA: 0x7FA5574
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A7BC Offset: 0x7F3A7BC VA: 0x7F3A7BC
	|-SortedList.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0x7F89D08 Offset: 0x7F89D08 VA: 0x7F89D08
	|-SortedList.Enumerator<uint, uint>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0x7FA5E20 Offset: 0x7FA5E20 VA: 0x7FA5E20
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Entry
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TValue> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A8F4 Offset: 0x7F3A8F4 VA: 0x7F3A8F4
	|-SortedList.Enumerator<int, object>.get_Current
	|
	|-RVA: 0x7F89E84 Offset: 0x7F89E84 VA: 0x7F89E84
	|-SortedList.Enumerator<uint, uint>.get_Current
	|
	|-RVA: 0x7FA6294 Offset: 0x7FA6294 VA: 0x7FA6294
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3A9C4 Offset: 0x7F3A9C4 VA: 0x7F3A9C4
	|-SortedList.Enumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F89F4C Offset: 0x7F89F4C VA: 0x7F89F4C
	|-SortedList.Enumerator<uint, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7FA6634 Offset: 0x7FA6634 VA: 0x7FA6634
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private object System.Collections.IDictionaryEnumerator.get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3ABB8 Offset: 0x7F3ABB8 VA: 0x7F3ABB8
	|-SortedList.Enumerator<int, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0x7F8A188 Offset: 0x7F8A188 VA: 0x7F8A188
	|-SortedList.Enumerator<uint, uint>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0x7FA6DC0 Offset: 0x7FA6DC0 VA: 0x7FA6DC0
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F3AC90 Offset: 0x7F3AC90 VA: 0x7F3AC90
	|-SortedList.Enumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F8A2A4 Offset: 0x7F8A2A4 VA: 0x7F8A2A4
	|-SortedList.Enumerator<uint, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7FA710C Offset: 0x7FA710C VA: 0x7FA710C
	|-SortedList.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
private sealed class SortedListKeyEnumerator<TKey, TValue> : IEnumerator<TKey>, IDisposable, IEnumerator // TypeDefIndex: 43301
{

	// Fields
	private SortedList<TKey, TValue> _sortedList; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private TKey _currentKey; // 0x0

	// Properties
	public TKey Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedList<TKey, TValue> sortedList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D781C Offset: 0x85D781C VA: 0x85D781C
	|-SortedList.SortedListKeyEnumerator<int, object>..ctor
	|
	|-RVA: 0x85D7AEC Offset: 0x85D7AEC VA: 0x85D7AEC
	|-SortedList.SortedListKeyEnumerator<uint, uint>..ctor
	|
	|-RVA: 0x85D7DBC Offset: 0x85D7DBC VA: 0x85D7DBC
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D7864 Offset: 0x85D7864 VA: 0x85D7864
	|-SortedList.SortedListKeyEnumerator<int, object>.Dispose
	|
	|-RVA: 0x85D7B34 Offset: 0x85D7B34 VA: 0x85D7B34
	|-SortedList.SortedListKeyEnumerator<uint, uint>.Dispose
	|
	|-RVA: 0x85D7E98 Offset: 0x85D7E98 VA: 0x85D7E98
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D7870 Offset: 0x85D7870 VA: 0x85D7870
	|-SortedList.SortedListKeyEnumerator<int, object>.MoveNext
	|
	|-RVA: 0x85D7B40 Offset: 0x85D7B40 VA: 0x85D7B40
	|-SortedList.SortedListKeyEnumerator<uint, uint>.MoveNext
	|
	|-RVA: 0x85D7F68 Offset: 0x85D7F68 VA: 0x85D7F68
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TKey get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D7990 Offset: 0x85D7990 VA: 0x85D7990
	|-SortedList.SortedListKeyEnumerator<int, object>.get_Current
	|
	|-RVA: 0x85D7C60 Offset: 0x85D7C60 VA: 0x85D7C60
	|-SortedList.SortedListKeyEnumerator<uint, uint>.get_Current
	|
	|-RVA: 0x85D83F4 Offset: 0x85D83F4 VA: 0x85D83F4
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D7998 Offset: 0x85D7998 VA: 0x85D7998
	|-SortedList.SortedListKeyEnumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x85D7C68 Offset: 0x85D7C68 VA: 0x85D7C68
	|-SortedList.SortedListKeyEnumerator<uint, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x85D8480 Offset: 0x85D8480 VA: 0x85D8480
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D7A70 Offset: 0x85D7A70 VA: 0x85D7A70
	|-SortedList.SortedListKeyEnumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x85D7D40 Offset: 0x85D7D40 VA: 0x85D7D40
	|-SortedList.SortedListKeyEnumerator<uint, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x85D86C8 Offset: 0x85D86C8 VA: 0x85D86C8
	|-SortedList.SortedListKeyEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
private sealed class SortedListValueEnumerator<TKey, TValue> : IEnumerator<TValue>, IDisposable, IEnumerator // TypeDefIndex: 43302
{

	// Fields
	private SortedList<TKey, TValue> _sortedList; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private TValue _currentValue; // 0x0

	// Properties
	public TValue Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedList<TKey, TValue> sortedList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D8854 Offset: 0x85D8854 VA: 0x85D8854
	|-SortedList.SortedListValueEnumerator<int, object>..ctor
	|
	|-RVA: 0x85D8AFC Offset: 0x85D8AFC VA: 0x85D8AFC
	|-SortedList.SortedListValueEnumerator<uint, uint>..ctor
	|
	|-RVA: 0x85D8DCC Offset: 0x85D8DCC VA: 0x85D8DCC
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D889C Offset: 0x85D889C VA: 0x85D889C
	|-SortedList.SortedListValueEnumerator<int, object>.Dispose
	|
	|-RVA: 0x85D8B44 Offset: 0x85D8B44 VA: 0x85D8B44
	|-SortedList.SortedListValueEnumerator<uint, uint>.Dispose
	|
	|-RVA: 0x85D8EA8 Offset: 0x85D8EA8 VA: 0x85D8EA8
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D88A8 Offset: 0x85D88A8 VA: 0x85D88A8
	|-SortedList.SortedListValueEnumerator<int, object>.MoveNext
	|
	|-RVA: 0x85D8B50 Offset: 0x85D8B50 VA: 0x85D8B50
	|-SortedList.SortedListValueEnumerator<uint, uint>.MoveNext
	|
	|-RVA: 0x85D8F78 Offset: 0x85D8F78 VA: 0x85D8F78
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D89D4 Offset: 0x85D89D4 VA: 0x85D89D4
	|-SortedList.SortedListValueEnumerator<int, object>.get_Current
	|
	|-RVA: 0x85D8C70 Offset: 0x85D8C70 VA: 0x85D8C70
	|-SortedList.SortedListValueEnumerator<uint, uint>.get_Current
	|
	|-RVA: 0x85D9404 Offset: 0x85D9404 VA: 0x85D9404
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D89DC Offset: 0x85D89DC VA: 0x85D89DC
	|-SortedList.SortedListValueEnumerator<int, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x85D8C78 Offset: 0x85D8C78 VA: 0x85D8C78
	|-SortedList.SortedListValueEnumerator<uint, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x85D9490 Offset: 0x85D9490 VA: 0x85D9490
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85D8A80 Offset: 0x85D8A80 VA: 0x85D8A80
	|-SortedList.SortedListValueEnumerator<int, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x85D8D50 Offset: 0x85D8D50 VA: 0x85D8D50
	|-SortedList.SortedListValueEnumerator<uint, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x85D96D8 Offset: 0x85D96D8 VA: 0x85D96D8
	|-SortedList.SortedListValueEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.dll
// Namespace: 
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[DefaultMember("Item")]
[Serializable]
private sealed class KeyList<TKey, TValue> : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection // TypeDefIndex: 43303
{

	// Fields
	private SortedList<TKey, TValue> _dict; // 0x0

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public TKey Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedList<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6940 Offset: 0x81F6940 VA: 0x81F6940
	|-SortedList.KeyList<int, object>..ctor
	|
	|-RVA: 0x81F70C8 Offset: 0x81F70C8 VA: 0x81F70C8
	|-SortedList.KeyList<uint, uint>..ctor
	|
	|-RVA: 0x81F7850 Offset: 0x81F7850 VA: 0x81F7850
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6974 Offset: 0x81F6974 VA: 0x81F6974
	|-SortedList.KeyList<int, object>.get_Count
	|
	|-RVA: 0x81F70FC Offset: 0x81F70FC VA: 0x81F70FC
	|-SortedList.KeyList<uint, uint>.get_Count
	|
	|-RVA: 0x81F7884 Offset: 0x81F7884 VA: 0x81F7884
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6990 Offset: 0x81F6990 VA: 0x81F6990
	|-SortedList.KeyList<int, object>.get_IsReadOnly
	|
	|-RVA: 0x81F7118 Offset: 0x81F7118 VA: 0x81F7118
	|-SortedList.KeyList<uint, uint>.get_IsReadOnly
	|
	|-RVA: 0x81F78A0 Offset: 0x81F78A0 VA: 0x81F78A0
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6998 Offset: 0x81F6998 VA: 0x81F6998
	|-SortedList.KeyList<int, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x81F7120 Offset: 0x81F7120 VA: 0x81F7120
	|-SortedList.KeyList<uint, uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x81F78A8 Offset: 0x81F78A8 VA: 0x81F78A8
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F69A0 Offset: 0x81F69A0 VA: 0x81F69A0
	|-SortedList.KeyList<int, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x81F7128 Offset: 0x81F7128 VA: 0x81F7128
	|-SortedList.KeyList<uint, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x81F78B0 Offset: 0x81F78B0 VA: 0x81F78B0
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6A70 Offset: 0x81F6A70 VA: 0x81F6A70
	|-SortedList.KeyList<int, object>.Add
	|
	|-RVA: 0x81F71F8 Offset: 0x81F71F8 VA: 0x81F71F8
	|-SortedList.KeyList<uint, uint>.Add
	|
	|-RVA: 0x81F7980 Offset: 0x81F7980 VA: 0x81F7980
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6ABC Offset: 0x81F6ABC VA: 0x81F6ABC
	|-SortedList.KeyList<int, object>.Clear
	|
	|-RVA: 0x81F7244 Offset: 0x81F7244 VA: 0x81F7244
	|-SortedList.KeyList<uint, uint>.Clear
	|
	|-RVA: 0x81F79CC Offset: 0x81F79CC VA: 0x81F79CC
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6B08 Offset: 0x81F6B08 VA: 0x81F6B08
	|-SortedList.KeyList<int, object>.Contains
	|
	|-RVA: 0x81F7290 Offset: 0x81F7290 VA: 0x81F7290
	|-SortedList.KeyList<uint, uint>.Contains
	|
	|-RVA: 0x81F7A18 Offset: 0x81F7A18 VA: 0x81F7A18
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(TKey[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6B54 Offset: 0x81F6B54 VA: 0x81F6B54
	|-SortedList.KeyList<int, object>.CopyTo
	|
	|-RVA: 0x81F72DC Offset: 0x81F72DC VA: 0x81F72DC
	|-SortedList.KeyList<uint, uint>.CopyTo
	|
	|-RVA: 0x81F7BCC Offset: 0x81F7BCC VA: 0x81F7BCC
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6BBC Offset: 0x81F6BBC VA: 0x81F6BBC
	|-SortedList.KeyList<int, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x81F7344 Offset: 0x81F7344 VA: 0x81F7344
	|-SortedList.KeyList<uint, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x81F7C78 Offset: 0x81F7C78 VA: 0x81F7C78
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, TKey value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6D38 Offset: 0x81F6D38 VA: 0x81F6D38
	|-SortedList.KeyList<int, object>.Insert
	|
	|-RVA: 0x81F74C0 Offset: 0x81F74C0 VA: 0x81F74C0
	|-SortedList.KeyList<uint, uint>.Insert
	|
	|-RVA: 0x81F7E2C Offset: 0x81F7E2C VA: 0x81F7E2C
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TKey get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6D84 Offset: 0x81F6D84 VA: 0x81F6D84
	|-SortedList.KeyList<int, object>.get_Item
	|
	|-RVA: 0x81F750C Offset: 0x81F750C VA: 0x81F750C
	|-SortedList.KeyList<uint, uint>.get_Item
	|
	|-RVA: 0x81F7E78 Offset: 0x81F7E78 VA: 0x81F7E78
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, TKey value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6DD0 Offset: 0x81F6DD0 VA: 0x81F6DD0
	|-SortedList.KeyList<int, object>.set_Item
	|
	|-RVA: 0x81F7558 Offset: 0x81F7558 VA: 0x81F7558
	|-SortedList.KeyList<uint, uint>.set_Item
	|
	|-RVA: 0x81F7FA4 Offset: 0x81F7FA4 VA: 0x81F7FA4
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<TKey> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6E1C Offset: 0x81F6E1C VA: 0x81F6E1C
	|-SortedList.KeyList<int, object>.GetEnumerator
	|
	|-RVA: 0x81F75A4 Offset: 0x81F75A4 VA: 0x81F75A4
	|-SortedList.KeyList<uint, uint>.GetEnumerator
	|
	|-RVA: 0x81F7FF0 Offset: 0x81F7FF0 VA: 0x81F7FF0
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6ED0 Offset: 0x81F6ED0 VA: 0x81F6ED0
	|-SortedList.KeyList<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81F7658 Offset: 0x81F7658 VA: 0x81F7658
	|-SortedList.KeyList<uint, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81F80CC Offset: 0x81F80CC VA: 0x81F80CC
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F6F84 Offset: 0x81F6F84 VA: 0x81F6F84
	|-SortedList.KeyList<int, object>.IndexOf
	|
	|-RVA: 0x81F770C Offset: 0x81F770C VA: 0x81F770C
	|-SortedList.KeyList<uint, uint>.IndexOf
	|
	|-RVA: 0x81F81A8 Offset: 0x81F81A8 VA: 0x81F81A8
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F7030 Offset: 0x81F7030 VA: 0x81F7030
	|-SortedList.KeyList<int, object>.Remove
	|
	|-RVA: 0x81F77B8 Offset: 0x81F77B8 VA: 0x81F77B8
	|-SortedList.KeyList<uint, uint>.Remove
	|
	|-RVA: 0x81F8480 Offset: 0x81F8480 VA: 0x81F8480
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F707C Offset: 0x81F707C VA: 0x81F707C
	|-SortedList.KeyList<int, object>.RemoveAt
	|
	|-RVA: 0x81F7804 Offset: 0x81F7804 VA: 0x81F7804
	|-SortedList.KeyList<uint, uint>.RemoveAt
	|
	|-RVA: 0x81F84CC Offset: 0x81F84CC VA: 0x81F84CC
	|-SortedList.KeyList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveAt
	*/
}

// Dll : System.dll
// Namespace: 
[DefaultMember("Item")]
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
private sealed class ValueList<TKey, TValue> : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection // TypeDefIndex: 43304
{

	// Fields
	private SortedList<TKey, TValue> _dict; // 0x0

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public TValue Item { get; set; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedList<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C23EC Offset: 0x86C23EC VA: 0x86C23EC
	|-SortedList.ValueList<int, object>..ctor
	|
	|-RVA: 0x86C2B48 Offset: 0x86C2B48 VA: 0x86C2B48
	|-SortedList.ValueList<uint, uint>..ctor
	|
	|-RVA: 0x86C32A4 Offset: 0x86C32A4 VA: 0x86C32A4
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2420 Offset: 0x86C2420 VA: 0x86C2420
	|-SortedList.ValueList<int, object>.get_Count
	|
	|-RVA: 0x86C2B7C Offset: 0x86C2B7C VA: 0x86C2B7C
	|-SortedList.ValueList<uint, uint>.get_Count
	|
	|-RVA: 0x86C32D8 Offset: 0x86C32D8 VA: 0x86C32D8
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C243C Offset: 0x86C243C VA: 0x86C243C
	|-SortedList.ValueList<int, object>.get_IsReadOnly
	|
	|-RVA: 0x86C2B98 Offset: 0x86C2B98 VA: 0x86C2B98
	|-SortedList.ValueList<uint, uint>.get_IsReadOnly
	|
	|-RVA: 0x86C32F4 Offset: 0x86C32F4 VA: 0x86C32F4
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2444 Offset: 0x86C2444 VA: 0x86C2444
	|-SortedList.ValueList<int, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x86C2BA0 Offset: 0x86C2BA0 VA: 0x86C2BA0
	|-SortedList.ValueList<uint, uint>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x86C32FC Offset: 0x86C32FC VA: 0x86C32FC
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C244C Offset: 0x86C244C VA: 0x86C244C
	|-SortedList.ValueList<int, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x86C2BA8 Offset: 0x86C2BA8 VA: 0x86C2BA8
	|-SortedList.ValueList<uint, uint>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x86C3304 Offset: 0x86C3304 VA: 0x86C3304
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(TValue key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C251C Offset: 0x86C251C VA: 0x86C251C
	|-SortedList.ValueList<int, object>.Add
	|
	|-RVA: 0x86C2C78 Offset: 0x86C2C78 VA: 0x86C2C78
	|-SortedList.ValueList<uint, uint>.Add
	|
	|-RVA: 0x86C33D4 Offset: 0x86C33D4 VA: 0x86C33D4
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2568 Offset: 0x86C2568 VA: 0x86C2568
	|-SortedList.ValueList<int, object>.Clear
	|
	|-RVA: 0x86C2CC4 Offset: 0x86C2CC4 VA: 0x86C2CC4
	|-SortedList.ValueList<uint, uint>.Clear
	|
	|-RVA: 0x86C3420 Offset: 0x86C3420 VA: 0x86C3420
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C25B4 Offset: 0x86C25B4 VA: 0x86C25B4
	|-SortedList.ValueList<int, object>.Contains
	|
	|-RVA: 0x86C2D10 Offset: 0x86C2D10 VA: 0x86C2D10
	|-SortedList.ValueList<uint, uint>.Contains
	|
	|-RVA: 0x86C346C Offset: 0x86C346C VA: 0x86C346C
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(TValue[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2600 Offset: 0x86C2600 VA: 0x86C2600
	|-SortedList.ValueList<int, object>.CopyTo
	|
	|-RVA: 0x86C2D5C Offset: 0x86C2D5C VA: 0x86C2D5C
	|-SortedList.ValueList<uint, uint>.CopyTo
	|
	|-RVA: 0x86C3620 Offset: 0x86C3620 VA: 0x86C3620
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2668 Offset: 0x86C2668 VA: 0x86C2668
	|-SortedList.ValueList<int, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86C2DC4 Offset: 0x86C2DC4 VA: 0x86C2DC4
	|-SortedList.ValueList<uint, uint>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86C36CC Offset: 0x86C36CC VA: 0x86C36CC
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C27E4 Offset: 0x86C27E4 VA: 0x86C27E4
	|-SortedList.ValueList<int, object>.Insert
	|
	|-RVA: 0x86C2F40 Offset: 0x86C2F40 VA: 0x86C2F40
	|-SortedList.ValueList<uint, uint>.Insert
	|
	|-RVA: 0x86C3880 Offset: 0x86C3880 VA: 0x86C3880
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2830 Offset: 0x86C2830 VA: 0x86C2830
	|-SortedList.ValueList<int, object>.get_Item
	|
	|-RVA: 0x86C2F8C Offset: 0x86C2F8C VA: 0x86C2F8C
	|-SortedList.ValueList<uint, uint>.get_Item
	|
	|-RVA: 0x86C38CC Offset: 0x86C38CC VA: 0x86C38CC
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C287C Offset: 0x86C287C VA: 0x86C287C
	|-SortedList.ValueList<int, object>.set_Item
	|
	|-RVA: 0x86C2FD8 Offset: 0x86C2FD8 VA: 0x86C2FD8
	|-SortedList.ValueList<uint, uint>.set_Item
	|
	|-RVA: 0x86C39F8 Offset: 0x86C39F8 VA: 0x86C39F8
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C28C8 Offset: 0x86C28C8 VA: 0x86C28C8
	|-SortedList.ValueList<int, object>.GetEnumerator
	|
	|-RVA: 0x86C3024 Offset: 0x86C3024 VA: 0x86C3024
	|-SortedList.ValueList<uint, uint>.GetEnumerator
	|
	|-RVA: 0x86C3A44 Offset: 0x86C3A44 VA: 0x86C3A44
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C297C Offset: 0x86C297C VA: 0x86C297C
	|-SortedList.ValueList<int, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86C30D8 Offset: 0x86C30D8 VA: 0x86C30D8
	|-SortedList.ValueList<uint, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86C3B20 Offset: 0x86C3B20 VA: 0x86C3B20
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2A30 Offset: 0x86C2A30 VA: 0x86C2A30
	|-SortedList.ValueList<int, object>.IndexOf
	|
	|-RVA: 0x86C318C Offset: 0x86C318C VA: 0x86C318C
	|-SortedList.ValueList<uint, uint>.IndexOf
	|
	|-RVA: 0x86C3BFC Offset: 0x86C3BFC VA: 0x86C3BFC
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2AB0 Offset: 0x86C2AB0 VA: 0x86C2AB0
	|-SortedList.ValueList<int, object>.Remove
	|
	|-RVA: 0x86C320C Offset: 0x86C320C VA: 0x86C320C
	|-SortedList.ValueList<uint, uint>.Remove
	|
	|-RVA: 0x86C3E24 Offset: 0x86C3E24 VA: 0x86C3E24
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C2AFC Offset: 0x86C2AFC VA: 0x86C2AFC
	|-SortedList.ValueList<int, object>.RemoveAt
	|
	|-RVA: 0x86C3258 Offset: 0x86C3258 VA: 0x86C3258
	|-SortedList.ValueList<uint, uint>.RemoveAt
	|
	|-RVA: 0x86C3E70 Offset: 0x86C3E70 VA: 0x86C3E70
	|-SortedList.ValueList<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveAt
	*/
}
