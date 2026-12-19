// Dll : System.dll
// Namespace: System.Collections.Generic
[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
[DebuggerTypeProxy]
[Serializable]
public class SortedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>> // TypeDefIndex: 43298
{

	// Fields
	private SortedDictionary.KeyCollection<TKey, TValue> _keys; // 0x0
	private SortedDictionary.ValueCollection<TKey, TValue> _values; // 0x0
	private TreeSet<KeyValuePair<TKey, TValue>> _set; // 0x0

	// Properties
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }
	public TValue Item { get; set; }
	public int Count { get; }
	public SortedDictionary.KeyCollection<TKey, TValue> Keys { get; }
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; }
	public SortedDictionary.ValueCollection<TKey, TValue> Values { get; }
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC694 Offset: 0x85CC694 VA: 0x85CC694
	|-SortedDictionary<object, object>..ctor
	|
	|-RVA: 0x85CE98C Offset: 0x85CE98C VA: 0x85CE98C
	|-SortedDictionary<uint, bool>..ctor
	|
	|-RVA: 0x85D0A78 Offset: 0x85D0A78 VA: 0x85D0A78
	|-SortedDictionary<uint, object>..ctor
	|
	|-RVA: 0x85D2C48 Offset: 0x85D2C48 VA: 0x85D2C48
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC6D8 Offset: 0x85CC6D8 VA: 0x85CC6D8
	|-SortedDictionary<object, object>..ctor
	|
	|-RVA: 0x85CE9D0 Offset: 0x85CE9D0 VA: 0x85CE9D0
	|-SortedDictionary<uint, bool>..ctor
	|
	|-RVA: 0x85D0ABC Offset: 0x85D0ABC VA: 0x85D0ABC
	|-SortedDictionary<uint, object>..ctor
	|
	|-RVA: 0x85D2CC8 Offset: 0x85D2CC8 VA: 0x85D2CC8
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC828 Offset: 0x85CC828 VA: 0x85CC828
	|-SortedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x85CEB20 Offset: 0x85CEB20 VA: 0x85CEB20
	|-SortedDictionary<uint, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x85D0C0C Offset: 0x85D0C0C VA: 0x85D0C0C
	|-SortedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x85D2E70 Offset: 0x85D2E70 VA: 0x85D2E70
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC884 Offset: 0x85CC884 VA: 0x85CC884
	|-SortedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x85CEB6C Offset: 0x85CEB6C VA: 0x85CEB6C
	|-SortedDictionary<uint, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x85D0C68 Offset: 0x85D0C68 VA: 0x85D0C68
	|-SortedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x85D2F84 Offset: 0x85D2F84 VA: 0x85D2F84
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CC9DC Offset: 0x85CC9DC VA: 0x85CC9DC
	|-SortedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x85CEC8C Offset: 0x85CEC8C VA: 0x85CEC8C
	|-SortedDictionary<uint, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x85D0DC0 Offset: 0x85D0DC0 VA: 0x85D0DC0
	|-SortedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x85D3494 Offset: 0x85D3494 VA: 0x85D3494
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CCB44 Offset: 0x85CCB44 VA: 0x85CCB44
	|-SortedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x85CEDF0 Offset: 0x85CEDF0 VA: 0x85CEDF0
	|-SortedDictionary<uint, bool>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x85D0F28 Offset: 0x85D0F28 VA: 0x85D0F28
	|-SortedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x85D38B0 Offset: 0x85D38B0 VA: 0x85D38B0
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CCB4C Offset: 0x85CCB4C VA: 0x85CCB4C
	|-SortedDictionary<object, object>.get_Item
	|
	|-RVA: 0x85CEDF8 Offset: 0x85CEDF8 VA: 0x85CEDF8
	|-SortedDictionary<uint, bool>.get_Item
	|
	|-RVA: 0x85D0F30 Offset: 0x85D0F30 VA: 0x85D0F30
	|-SortedDictionary<uint, object>.get_Item
	|
	|-RVA: 0x85D38B8 Offset: 0x85D38B8 VA: 0x85D38B8
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CCCC8 Offset: 0x85CCCC8 VA: 0x85CCCC8
	|-SortedDictionary<object, object>.set_Item
	|
	|-RVA: 0x85CEF3C Offset: 0x85CEF3C VA: 0x85CEF3C
	|-SortedDictionary<uint, bool>.set_Item
	|
	|-RVA: 0x85D108C Offset: 0x85D108C VA: 0x85D108C
	|-SortedDictionary<uint, object>.set_Item
	|
	|-RVA: 0x85D3E30 Offset: 0x85D3E30 VA: 0x85D3E30
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 37
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CCF08 Offset: 0x85CCF08 VA: 0x85CCF08
	|-SortedDictionary<object, object>.get_Count
	|
	|-RVA: 0x85CF12C Offset: 0x85CF12C VA: 0x85CF12C
	|-SortedDictionary<uint, bool>.get_Count
	|
	|-RVA: 0x85D128C Offset: 0x85D128C VA: 0x85D128C
	|-SortedDictionary<uint, object>.get_Count
	|
	|-RVA: 0x85D467C Offset: 0x85D467C VA: 0x85D467C
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public SortedDictionary.KeyCollection<TKey, TValue> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CCF4C Offset: 0x85CCF4C VA: 0x85CCF4C
	|-SortedDictionary<object, object>.get_Keys
	|
	|-RVA: 0x85CF170 Offset: 0x85CF170 VA: 0x85CF170
	|-SortedDictionary<uint, bool>.get_Keys
	|
	|-RVA: 0x85D12D0 Offset: 0x85D12D0 VA: 0x85D12D0
	|-SortedDictionary<uint, object>.get_Keys
	|
	|-RVA: 0x85D4700 Offset: 0x85D4700 VA: 0x85D4700
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD02C Offset: 0x85CD02C VA: 0x85CD02C
	|-SortedDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x85CF250 Offset: 0x85CF250 VA: 0x85CF250
	|-SortedDictionary<uint, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x85D13B0 Offset: 0x85D13B0 VA: 0x85D13B0
	|-SortedDictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x85D4808 Offset: 0x85D4808 VA: 0x85D4808
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1
	public SortedDictionary.ValueCollection<TKey, TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD06C Offset: 0x85CD06C VA: 0x85CD06C
	|-SortedDictionary<object, object>.get_Values
	|
	|-RVA: 0x85CF290 Offset: 0x85CF290 VA: 0x85CF290
	|-SortedDictionary<uint, bool>.get_Values
	|
	|-RVA: 0x85D13F0 Offset: 0x85D13F0 VA: 0x85D13F0
	|-SortedDictionary<uint, object>.get_Values
	|
	|-RVA: 0x85D4884 Offset: 0x85D4884 VA: 0x85D4884
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD14C Offset: 0x85CD14C VA: 0x85CD14C
	|-SortedDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x85CF370 Offset: 0x85CF370 VA: 0x85CF370
	|-SortedDictionary<uint, bool>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x85D14D0 Offset: 0x85D14D0 VA: 0x85D14D0
	|-SortedDictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x85D498C Offset: 0x85D498C VA: 0x85D498C
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD18C Offset: 0x85CD18C VA: 0x85CD18C
	|-SortedDictionary<object, object>.Add
	|
	|-RVA: 0x85CF3B0 Offset: 0x85CF3B0 VA: 0x85CF3B0
	|-SortedDictionary<uint, bool>.Add
	|
	|-RVA: 0x85D1510 Offset: 0x85D1510 VA: 0x85D1510
	|-SortedDictionary<uint, object>.Add
	|
	|-RVA: 0x85D4A08 Offset: 0x85D4A08 VA: 0x85D4A08
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD26C Offset: 0x85CD26C VA: 0x85CD26C
	|-SortedDictionary<object, object>.Clear
	|
	|-RVA: 0x85CF44C Offset: 0x85CF44C VA: 0x85CF44C
	|-SortedDictionary<uint, bool>.Clear
	|
	|-RVA: 0x85D15B0 Offset: 0x85D15B0 VA: 0x85D15B0
	|-SortedDictionary<uint, object>.Clear
	|
	|-RVA: 0x85D4DE4 Offset: 0x85D4DE4 VA: 0x85D4DE4
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD2A8 Offset: 0x85CD2A8 VA: 0x85CD2A8
	|-SortedDictionary<object, object>.ContainsKey
	|
	|-RVA: 0x85CF488 Offset: 0x85CF488 VA: 0x85CF488
	|-SortedDictionary<uint, bool>.ContainsKey
	|
	|-RVA: 0x85D15EC Offset: 0x85D15EC VA: 0x85D15EC
	|-SortedDictionary<uint, object>.ContainsKey
	|
	|-RVA: 0x85D4E20 Offset: 0x85D4E20 VA: 0x85D4E20
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool ContainsValue(TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD37C Offset: 0x85CD37C VA: 0x85CD37C
	|-SortedDictionary<object, object>.ContainsValue
	|
	|-RVA: 0x85CF50C Offset: 0x85CF50C VA: 0x85CF50C
	|-SortedDictionary<uint, bool>.ContainsValue
	|
	|-RVA: 0x85D167C Offset: 0x85D167C VA: 0x85D167C
	|-SortedDictionary<uint, object>.ContainsValue
	|
	|-RVA: 0x85D5180 Offset: 0x85D5180 VA: 0x85D5180
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsValue
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD718 Offset: 0x85CD718 VA: 0x85CD718
	|-SortedDictionary<object, object>.CopyTo
	|
	|-RVA: 0x85CF7A0 Offset: 0x85CF7A0 VA: 0x85CF7A0
	|-SortedDictionary<uint, bool>.CopyTo
	|
	|-RVA: 0x85D1A18 Offset: 0x85D1A18 VA: 0x85D1A18
	|-SortedDictionary<uint, object>.CopyTo
	|
	|-RVA: 0x85D57AC Offset: 0x85D57AC VA: 0x85D57AC
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public SortedDictionary.Enumerator<TKey, TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD774 Offset: 0x85CD774 VA: 0x85CD774
	|-SortedDictionary<object, object>.GetEnumerator
	|
	|-RVA: 0x85CF7FC Offset: 0x85CF7FC VA: 0x85CF7FC
	|-SortedDictionary<uint, bool>.GetEnumerator
	|
	|-RVA: 0x85D1A74 Offset: 0x85D1A74 VA: 0x85D1A74
	|-SortedDictionary<uint, object>.GetEnumerator
	|
	|-RVA: 0x85D5848 Offset: 0x85D5848 VA: 0x85D5848
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD7C8 Offset: 0x85CD7C8 VA: 0x85CD7C8
	|-SortedDictionary<object, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x85CF850 Offset: 0x85CF850 VA: 0x85CF850
	|-SortedDictionary<uint, bool>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x85D1AC8 Offset: 0x85D1AC8 VA: 0x85D1AC8
	|-SortedDictionary<uint, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x85D589C Offset: 0x85D589C VA: 0x85D589C
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD860 Offset: 0x85CD860 VA: 0x85CD860
	|-SortedDictionary<object, object>.Remove
	|
	|-RVA: 0x85CF8E8 Offset: 0x85CF8E8 VA: 0x85CF8E8
	|-SortedDictionary<uint, bool>.Remove
	|
	|-RVA: 0x85D1B60 Offset: 0x85D1B60 VA: 0x85D1B60
	|-SortedDictionary<uint, object>.Remove
	|
	|-RVA: 0x85D5934 Offset: 0x85D5934 VA: 0x85D5934
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CD93C Offset: 0x85CD93C VA: 0x85CD93C
	|-SortedDictionary<object, object>.TryGetValue
	|
	|-RVA: 0x85CF980 Offset: 0x85CF980 VA: 0x85CF980
	|-SortedDictionary<uint, bool>.TryGetValue
	|
	|-RVA: 0x85D1BFC Offset: 0x85D1BFC VA: 0x85D1BFC
	|-SortedDictionary<uint, object>.TryGetValue
	|
	|-RVA: 0x85D5CDC Offset: 0x85D5CDC VA: 0x85D5CDC
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDA78 Offset: 0x85CDA78 VA: 0x85CDA78
	|-SortedDictionary<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85CFA68 Offset: 0x85CFA68 VA: 0x85CFA68
	|-SortedDictionary<uint, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85D1CF8 Offset: 0x85D1CF8 VA: 0x85D1CF8
	|-SortedDictionary<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85D61C0 Offset: 0x85D61C0 VA: 0x85D61C0
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private bool System.Collections.IDictionary.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDB48 Offset: 0x85CDB48 VA: 0x85CDB48
	|-SortedDictionary<object, object>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x85CFB38 Offset: 0x85CFB38 VA: 0x85CFB38
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x85D1DC8 Offset: 0x85D1DC8 VA: 0x85D1DC8
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x85D6290 Offset: 0x85D6290 VA: 0x85D6290
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private bool System.Collections.IDictionary.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDB50 Offset: 0x85CDB50 VA: 0x85CDB50
	|-SortedDictionary<object, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x85CFB40 Offset: 0x85CFB40 VA: 0x85CFB40
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x85D1DD0 Offset: 0x85D1DD0 VA: 0x85D1DD0
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x85D6298 Offset: 0x85D6298 VA: 0x85D6298
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDB58 Offset: 0x85CDB58 VA: 0x85CDB58
	|-SortedDictionary<object, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x85CFB48 Offset: 0x85CFB48 VA: 0x85CFB48
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x85D1DD8 Offset: 0x85D1DD8 VA: 0x85D1DD8
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x85D62A0 Offset: 0x85D62A0 VA: 0x85D62A0
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDB98 Offset: 0x85CDB98 VA: 0x85CDB98
	|-SortedDictionary<object, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x85CFB88 Offset: 0x85CFB88 VA: 0x85CFB88
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x85D1E18 Offset: 0x85D1E18 VA: 0x85D1E18
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x85D631C Offset: 0x85D631C VA: 0x85D631C
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDBD8 Offset: 0x85CDBD8 VA: 0x85CDBD8
	|-SortedDictionary<object, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x85CFBC8 Offset: 0x85CFBC8 VA: 0x85CFBC8
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x85D1E58 Offset: 0x85D1E58 VA: 0x85D1E58
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x85D6398 Offset: 0x85D6398 VA: 0x85D6398
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CDD18 Offset: 0x85CDD18 VA: 0x85CDD18
	|-SortedDictionary<object, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x85CFD14 Offset: 0x85CFD14 VA: 0x85CFD14
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x85D1F7C Offset: 0x85D1F7C VA: 0x85D1F7C
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x85D6620 Offset: 0x85D6620 VA: 0x85D6620
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE0CC Offset: 0x85CE0CC VA: 0x85CE0CC
	|-SortedDictionary<object, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x85D00D8 Offset: 0x85D00D8 VA: 0x85D00D8
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x85D2338 Offset: 0x85D2338 VA: 0x85D2338
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x85D6BC0 Offset: 0x85D6BC0 VA: 0x85D6BC0
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE480 Offset: 0x85CE480 VA: 0x85CE480
	|-SortedDictionary<object, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x85D0528 Offset: 0x85D0528 VA: 0x85D0528
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x85D26F4 Offset: 0x85D26F4 VA: 0x85D26F4
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x85D7160 Offset: 0x85D7160 VA: 0x85D7160
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1
	private static bool IsCompatibleKey(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE598 Offset: 0x85CE598 VA: 0x85CE598
	|-SortedDictionary<object, object>.IsCompatibleKey
	|
	|-RVA: 0x85D06A0 Offset: 0x85D06A0 VA: 0x85D06A0
	|-SortedDictionary<uint, bool>.IsCompatibleKey
	|
	|-RVA: 0x85D2870 Offset: 0x85D2870 VA: 0x85D2870
	|-SortedDictionary<uint, object>.IsCompatibleKey
	|
	|-RVA: 0x85D734C Offset: 0x85D734C VA: 0x85D734C
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IsCompatibleKey
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE66C Offset: 0x85CE66C VA: 0x85CE66C
	|-SortedDictionary<object, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x85D0774 Offset: 0x85D0774 VA: 0x85D0774
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x85D2944 Offset: 0x85D2944 VA: 0x85D2944
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x85D7420 Offset: 0x85D7420 VA: 0x85D7420
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private void System.Collections.IDictionary.Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE704 Offset: 0x85CE704 VA: 0x85CE704
	|-SortedDictionary<object, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x85D080C Offset: 0x85D080C VA: 0x85D080C
	|-SortedDictionary<uint, bool>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x85D29DC Offset: 0x85D29DC VA: 0x85D29DC
	|-SortedDictionary<uint, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x85D74B8 Offset: 0x85D74B8 VA: 0x85D74B8
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 35
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE81C Offset: 0x85CE81C VA: 0x85CE81C
	|-SortedDictionary<object, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85D0908 Offset: 0x85D0908 VA: 0x85D0908
	|-SortedDictionary<uint, bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85D2AD8 Offset: 0x85D2AD8 VA: 0x85D2AD8
	|-SortedDictionary<uint, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x85D76AC Offset: 0x85D76AC VA: 0x85D76AC
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 34
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE824 Offset: 0x85CE824 VA: 0x85CE824
	|-SortedDictionary<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85D0910 Offset: 0x85D0910 VA: 0x85D0910
	|-SortedDictionary<uint, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85D2AE0 Offset: 0x85D2AE0 VA: 0x85D2AE0
	|-SortedDictionary<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x85D76B4 Offset: 0x85D76B4 VA: 0x85D76B4
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85CE8F4 Offset: 0x85CE8F4 VA: 0x85CE8F4
	|-SortedDictionary<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85D09E0 Offset: 0x85D09E0 VA: 0x85D09E0
	|-SortedDictionary<uint, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85D2BB0 Offset: 0x85D2BB0 VA: 0x85D2BB0
	|-SortedDictionary<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85D7784 Offset: 0x85D7784 VA: 0x85D7784
	|-SortedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : System.dll
// Namespace: 
public struct Enumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator // TypeDefIndex: 43286
{

	// Fields
	private SortedSet.Enumerator<KeyValuePair<TKey, TValue>> _treeEnum; // 0x0
	private int _getEnumeratorRetType; // 0x0

	// Properties
	public KeyValuePair<TKey, TValue> Current { get; }
	internal bool NotStartedOrEnded { get; }
	private object System.Collections.IEnumerator.Current { get; }
	private object System.Collections.IDictionaryEnumerator.Key { get; }
	private object System.Collections.IDictionaryEnumerator.Value { get; }
	private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B034 Offset: 0x7F5B034 VA: 0x7F5B034
	|-SortedDictionary.Enumerator<object, object>..ctor
	|
	|-RVA: 0x7F7BE94 Offset: 0x7F7BE94 VA: 0x7F7BE94
	|-SortedDictionary.Enumerator<uint, bool>..ctor
	|
	|-RVA: 0x7F83AE4 Offset: 0x7F83AE4 VA: 0x7F83AE4
	|-SortedDictionary.Enumerator<uint, object>..ctor
	|
	|-RVA: 0x7FA2B64 Offset: 0x7FA2B64 VA: 0x7FA2B64
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B0D8 Offset: 0x7F5B0D8 VA: 0x7F5B0D8
	|-SortedDictionary.Enumerator<object, object>.MoveNext
	|
	|-RVA: 0x7F7BF38 Offset: 0x7F7BF38 VA: 0x7F7BF38
	|-SortedDictionary.Enumerator<uint, bool>.MoveNext
	|
	|-RVA: 0x7F83B88 Offset: 0x7F83B88 VA: 0x7F83B88
	|-SortedDictionary.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0x7FA2C74 Offset: 0x7FA2C74 VA: 0x7FA2C74
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B1D4 Offset: 0x7F5B1D4 VA: 0x7F5B1D4
	|-SortedDictionary.Enumerator<object, object>.Dispose
	|
	|-RVA: 0x7F7C034 Offset: 0x7F7C034 VA: 0x7F7C034
	|-SortedDictionary.Enumerator<uint, bool>.Dispose
	|
	|-RVA: 0x7F83C84 Offset: 0x7F83C84 VA: 0x7F83C84
	|-SortedDictionary.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0x7FA2DC4 Offset: 0x7FA2DC4 VA: 0x7FA2DC4
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TValue> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B2D0 Offset: 0x7F5B2D0 VA: 0x7F5B2D0
	|-SortedDictionary.Enumerator<object, object>.get_Current
	|
	|-RVA: 0x7F7C130 Offset: 0x7F7C130 VA: 0x7F7C130
	|-SortedDictionary.Enumerator<uint, bool>.get_Current
	|
	|-RVA: 0x7F83D80 Offset: 0x7F83D80 VA: 0x7F83D80
	|-SortedDictionary.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0x7FA2F14 Offset: 0x7FA2F14 VA: 0x7FA2F14
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1
	internal bool get_NotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B3CC Offset: 0x7F5B3CC VA: 0x7F5B3CC
	|-SortedDictionary.Enumerator<object, object>.get_NotStartedOrEnded
	|
	|-RVA: 0x7F7C22C Offset: 0x7F7C22C VA: 0x7F7C22C
	|-SortedDictionary.Enumerator<uint, bool>.get_NotStartedOrEnded
	|
	|-RVA: 0x7F83E7C Offset: 0x7F83E7C VA: 0x7F83E7C
	|-SortedDictionary.Enumerator<uint, object>.get_NotStartedOrEnded
	|
	|-RVA: 0x7FA3100 Offset: 0x7FA3100 VA: 0x7FA3100
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_NotStartedOrEnded
	*/

	// RVA: -1 Offset: -1
	internal void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B4C8 Offset: 0x7F5B4C8 VA: 0x7F5B4C8
	|-SortedDictionary.Enumerator<object, object>.Reset
	|
	|-RVA: 0x7F7C328 Offset: 0x7F7C328 VA: 0x7F7C328
	|-SortedDictionary.Enumerator<uint, bool>.Reset
	|
	|-RVA: 0x7F83F78 Offset: 0x7F83F78 VA: 0x7F83F78
	|-SortedDictionary.Enumerator<uint, object>.Reset
	|
	|-RVA: 0x7FA3250 Offset: 0x7FA3250 VA: 0x7FA3250
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B5C4 Offset: 0x7F5B5C4 VA: 0x7F5B5C4
	|-SortedDictionary.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F7C424 Offset: 0x7F7C424 VA: 0x7F7C424
	|-SortedDictionary.Enumerator<uint, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F84074 Offset: 0x7F84074 VA: 0x7F84074
	|-SortedDictionary.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7FA33A0 Offset: 0x7FA33A0 VA: 0x7FA33A0
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5B6C0 Offset: 0x7F5B6C0 VA: 0x7F5B6C0
	|-SortedDictionary.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F7C520 Offset: 0x7F7C520 VA: 0x7F7C520
	|-SortedDictionary.Enumerator<uint, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F84170 Offset: 0x7F84170 VA: 0x7F84170
	|-SortedDictionary.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7FA34F0 Offset: 0x7FA34F0 VA: 0x7FA34F0
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private object System.Collections.IDictionaryEnumerator.get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5BA60 Offset: 0x7F5BA60 VA: 0x7F5BA60
	|-SortedDictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0x7F7C980 Offset: 0x7F7C980 VA: 0x7F7C980
	|-SortedDictionary.Enumerator<uint, bool>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0x7F84554 Offset: 0x7F84554 VA: 0x7F84554
	|-SortedDictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Key
	|
	|-RVA: 0x7FA3F80 Offset: 0x7FA3F80 VA: 0x7FA3F80
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private object System.Collections.IDictionaryEnumerator.get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5BB94 Offset: 0x7F5BB94 VA: 0x7F5BB94
	|-SortedDictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0x7F7CB1C Offset: 0x7F7CB1C VA: 0x7F7CB1C
	|-SortedDictionary.Enumerator<uint, bool>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0x7F846F0 Offset: 0x7F846F0 VA: 0x7F846F0
	|-SortedDictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Value
	|
	|-RVA: 0x7FA4340 Offset: 0x7FA4340 VA: 0x7FA4340
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5BCC8 Offset: 0x7F5BCC8 VA: 0x7F5BCC8
	|-SortedDictionary.Enumerator<object, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0x7F7CCC0 Offset: 0x7F7CCC0 VA: 0x7F7CCC0
	|-SortedDictionary.Enumerator<uint, bool>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0x7F84824 Offset: 0x7F84824 VA: 0x7F84824
	|-SortedDictionary.Enumerator<uint, object>.System.Collections.IDictionaryEnumerator.get_Entry
	|
	|-RVA: 0x7FA4700 Offset: 0x7FA4700 VA: 0x7FA4700
	|-SortedDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionaryEnumerator.get_Entry
	*/
}

// Dll : System.dll
// Namespace: 
[DebuggerTypeProxy]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
public sealed class KeyCollection<TKey, TValue> : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey> // TypeDefIndex: 43290
{

	// Fields
	private SortedDictionary<TKey, TValue> _dictionary; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<TKey>.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(SortedDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDAE8 Offset: 0x81CDAE8 VA: 0x81CDAE8
	|-SortedDictionary.KeyCollection<object, object>..ctor
	|
	|-RVA: 0x81E0818 Offset: 0x81E0818 VA: 0x81E0818
	|-SortedDictionary.KeyCollection<uint, bool>..ctor
	|
	|-RVA: 0x81E4BD4 Offset: 0x81E4BD4 VA: 0x81E4BD4
	|-SortedDictionary.KeyCollection<uint, object>..ctor
	|
	|-RVA: 0x81F45D0 Offset: 0x81F45D0 VA: 0x81F45D0
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDB68 Offset: 0x81CDB68 VA: 0x81CDB68
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x81E0898 Offset: 0x81E0898 VA: 0x81E0898
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x81E4C54 Offset: 0x81E4C54 VA: 0x81E4C54
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	|
	|-RVA: 0x81F4650 Offset: 0x81F4650 VA: 0x81F4650
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TKey>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDBFC Offset: 0x81CDBFC VA: 0x81CDBFC
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81E092C Offset: 0x81E092C VA: 0x81E092C
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81E4CE8 Offset: 0x81E4CE8 VA: 0x81E4CE8
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81F46E4 Offset: 0x81F46E4 VA: 0x81F46E4
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TKey[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDC90 Offset: 0x81CDC90 VA: 0x81CDC90
	|-SortedDictionary.KeyCollection<object, object>.CopyTo
	|
	|-RVA: 0x81E09C0 Offset: 0x81E09C0 VA: 0x81E09C0
	|-SortedDictionary.KeyCollection<uint, bool>.CopyTo
	|
	|-RVA: 0x81E4D7C Offset: 0x81E4D7C VA: 0x81E4D7C
	|-SortedDictionary.KeyCollection<uint, object>.CopyTo
	|
	|-RVA: 0x81F4778 Offset: 0x81F4778 VA: 0x81F4778
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDFC4 Offset: 0x81CDFC4 VA: 0x81CDFC4
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x81E0CF4 Offset: 0x81E0CF4 VA: 0x81E0CF4
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x81E50B0 Offset: 0x81E50B0 VA: 0x81E50B0
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x81F4AFC Offset: 0x81F4AFC VA: 0x81F4AFC
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE514 Offset: 0x81CE514 VA: 0x81CE514
	|-SortedDictionary.KeyCollection<object, object>.get_Count
	|
	|-RVA: 0x81E1244 Offset: 0x81E1244 VA: 0x81E1244
	|-SortedDictionary.KeyCollection<uint, bool>.get_Count
	|
	|-RVA: 0x81E5600 Offset: 0x81E5600 VA: 0x81E5600
	|-SortedDictionary.KeyCollection<uint, object>.get_Count
	|
	|-RVA: 0x81F50E8 Offset: 0x81F50E8 VA: 0x81F50E8
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE558 Offset: 0x81CE558 VA: 0x81CE558
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x81E1288 Offset: 0x81E1288 VA: 0x81E1288
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x81E5644 Offset: 0x81E5644 VA: 0x81E5644
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x81F516C Offset: 0x81F516C VA: 0x81F516C
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE560 Offset: 0x81CE560 VA: 0x81CE560
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x81E1290 Offset: 0x81E1290 VA: 0x81E1290
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x81E564C Offset: 0x81E564C VA: 0x81E564C
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x81F5174 Offset: 0x81F5174 VA: 0x81F5174
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TKey>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE5AC Offset: 0x81CE5AC VA: 0x81CE5AC
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x81E12DC Offset: 0x81E12DC VA: 0x81E12DC
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x81E5698 Offset: 0x81E5698 VA: 0x81E5698
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x81F51C0 Offset: 0x81F51C0 VA: 0x81F51C0
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE5F8 Offset: 0x81CE5F8 VA: 0x81CE5F8
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x81E1328 Offset: 0x81E1328 VA: 0x81E1328
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x81E56E4 Offset: 0x81E56E4 VA: 0x81E56E4
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x81F520C Offset: 0x81F520C VA: 0x81F520C
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE644 Offset: 0x81CE644 VA: 0x81CE644
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x81E1374 Offset: 0x81E1374 VA: 0x81E1374
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x81E5730 Offset: 0x81E5730 VA: 0x81E5730
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x81F53C0 Offset: 0x81F53C0 VA: 0x81F53C0
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE690 Offset: 0x81CE690 VA: 0x81CE690
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x81E13C0 Offset: 0x81E13C0 VA: 0x81E13C0
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x81E577C Offset: 0x81E577C VA: 0x81E577C
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x81F540C Offset: 0x81F540C VA: 0x81F540C
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CE698 Offset: 0x81CE698 VA: 0x81CE698
	|-SortedDictionary.KeyCollection<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x81E13C8 Offset: 0x81E13C8 VA: 0x81E13C8
	|-SortedDictionary.KeyCollection<uint, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x81E5784 Offset: 0x81E5784 VA: 0x81E5784
	|-SortedDictionary.KeyCollection<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x81F5414 Offset: 0x81F5414 VA: 0x81F5414
	|-SortedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/
}

// Dll : System.dll
// Namespace: 
public struct Enumerator<TKey, TValue> : IEnumerator<TKey>, IDisposable, IEnumerator // TypeDefIndex: 43287
{

	// Fields
	private SortedDictionary.Enumerator<TKey, TValue> _dictEnum; // 0x0

	// Properties
	public TKey Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C3AC Offset: 0x7F5C3AC VA: 0x7F5C3AC
	|-SortedDictionary.KeyCollection.Enumerator<object, object>..ctor
	|
	|-RVA: 0x7F7D4DC Offset: 0x7F7D4DC VA: 0x7F7D4DC
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>..ctor
	|
	|-RVA: 0x7F84F84 Offset: 0x7F84F84 VA: 0x7F84F84
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>..ctor
	|
	|-RVA: 0x7FA8FD4 Offset: 0x7FA8FD4 VA: 0x7FA8FD4
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C4B4 Offset: 0x7F5C4B4 VA: 0x7F5C4B4
	|-SortedDictionary.KeyCollection.Enumerator<object, object>.Dispose
	|
	|-RVA: 0x7F7D5E4 Offset: 0x7F7D5E4 VA: 0x7F7D5E4
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>.Dispose
	|
	|-RVA: 0x7F8508C Offset: 0x7F8508C VA: 0x7F8508C
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0x7FA90CC Offset: 0x7FA90CC VA: 0x7FA90CC
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C584 Offset: 0x7F5C584 VA: 0x7F5C584
	|-SortedDictionary.KeyCollection.Enumerator<object, object>.MoveNext
	|
	|-RVA: 0x7F7D6B4 Offset: 0x7F7D6B4 VA: 0x7F7D6B4
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>.MoveNext
	|
	|-RVA: 0x7F8515C Offset: 0x7F8515C VA: 0x7F8515C
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0x7FA927C Offset: 0x7FA927C VA: 0x7FA927C
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TKey get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C654 Offset: 0x7F5C654 VA: 0x7F5C654
	|-SortedDictionary.KeyCollection.Enumerator<object, object>.get_Current
	|
	|-RVA: 0x7F7D784 Offset: 0x7F7D784 VA: 0x7F7D784
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>.get_Current
	|
	|-RVA: 0x7F8522C Offset: 0x7F8522C VA: 0x7F8522C
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0x7FA942C Offset: 0x7FA942C VA: 0x7FA942C
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C6FC Offset: 0x7F5C6FC VA: 0x7F5C6FC
	|-SortedDictionary.KeyCollection.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F7D82C Offset: 0x7F7D82C VA: 0x7F7D82C
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F852D4 Offset: 0x7F852D4 VA: 0x7F852D4
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7FA96E8 Offset: 0x7FA96E8 VA: 0x7FA96E8
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C7FC Offset: 0x7F5C7FC VA: 0x7F5C7FC
	|-SortedDictionary.KeyCollection.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F7D97C Offset: 0x7F7D97C VA: 0x7F7D97C
	|-SortedDictionary.KeyCollection.Enumerator<uint, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F85424 Offset: 0x7F85424 VA: 0x7F85424
	|-SortedDictionary.KeyCollection.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7FA9950 Offset: 0x7FA9950 VA: 0x7FA9950
	|-SortedDictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0<TKey, TValue> // TypeDefIndex: 43288
{

	// Fields
	public TKey[] array; // 0x0
	public int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37250 Offset: 0x7B37250 VA: 0x7B37250
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<object, object>..ctor
	|
	|-RVA: 0x7B373B8 Offset: 0x7B373B8 VA: 0x7B373B8
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<uint, bool>..ctor
	|
	|-RVA: 0x7B37514 Offset: 0x7B37514 VA: 0x7B37514
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<uint, object>..ctor
	|
	|-RVA: 0x7B37674 Offset: 0x7B37674 VA: 0x7B37674
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <CopyTo>b__0(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37258 Offset: 0x7B37258 VA: 0x7B37258
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<object, object>.<CopyTo>b__0
	|
	|-RVA: 0x7B373C0 Offset: 0x7B373C0 VA: 0x7B373C0
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<uint, bool>.<CopyTo>b__0
	|
	|-RVA: 0x7B3751C Offset: 0x7B3751C VA: 0x7B3751C
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<uint, object>.<CopyTo>b__0
	|
	|-RVA: 0x7B3767C Offset: 0x7B3767C VA: 0x7B3767C
	|-SortedDictionary.KeyCollection.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<CopyTo>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0<TKey, TValue> // TypeDefIndex: 43289
{

	// Fields
	public int index; // 0x0
	public object[] objects; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B38884 Offset: 0x7B38884 VA: 0x7B38884
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<object, object>..ctor
	|
	|-RVA: 0x7B38A34 Offset: 0x7B38A34 VA: 0x7B38A34
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<uint, bool>..ctor
	|
	|-RVA: 0x7B38C94 Offset: 0x7B38C94 VA: 0x7B38C94
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<uint, object>..ctor
	|
	|-RVA: 0x7B38E98 Offset: 0x7B38E98 VA: 0x7B38E98
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <System.Collections.ICollection.CopyTo>b__0(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3888C Offset: 0x7B3888C VA: 0x7B3888C
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<object, object>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B38A3C Offset: 0x7B38A3C VA: 0x7B38A3C
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<uint, bool>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B38C9C Offset: 0x7B38C9C VA: 0x7B38C9C
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<uint, object>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B38EA0 Offset: 0x7B38EA0 VA: 0x7B38EA0
	|-SortedDictionary.KeyCollection.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<System.Collections.ICollection.CopyTo>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[DebuggerTypeProxy]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
public sealed class ValueCollection<TKey, TValue> : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue> // TypeDefIndex: 43294
{

	// Fields
	private SortedDictionary<TKey, TValue> _dictionary; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(SortedDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699384 Offset: 0x8699384 VA: 0x8699384
	|-SortedDictionary.ValueCollection<object, object>..ctor
	|
	|-RVA: 0x86AC800 Offset: 0x86AC800 VA: 0x86AC800
	|-SortedDictionary.ValueCollection<uint, bool>..ctor
	|
	|-RVA: 0x86B0B54 Offset: 0x86B0B54 VA: 0x86B0B54
	|-SortedDictionary.ValueCollection<uint, object>..ctor
	|
	|-RVA: 0x86C0430 Offset: 0x86C0430 VA: 0x86C0430
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699404 Offset: 0x8699404 VA: 0x8699404
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x86AC880 Offset: 0x86AC880 VA: 0x86AC880
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x86B0BD4 Offset: 0x86B0BD4 VA: 0x86B0BD4
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	|
	|-RVA: 0x86C04B0 Offset: 0x86C04B0 VA: 0x86C04B0
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<TValue>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699498 Offset: 0x8699498 VA: 0x8699498
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86AC914 Offset: 0x86AC914 VA: 0x86AC914
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86B0C68 Offset: 0x86B0C68 VA: 0x86B0C68
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86C0544 Offset: 0x86C0544 VA: 0x86C0544
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TValue[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x869952C Offset: 0x869952C VA: 0x869952C
	|-SortedDictionary.ValueCollection<object, object>.CopyTo
	|
	|-RVA: 0x86AC9A8 Offset: 0x86AC9A8 VA: 0x86AC9A8
	|-SortedDictionary.ValueCollection<uint, bool>.CopyTo
	|
	|-RVA: 0x86B0CFC Offset: 0x86B0CFC VA: 0x86B0CFC
	|-SortedDictionary.ValueCollection<uint, object>.CopyTo
	|
	|-RVA: 0x86C05D8 Offset: 0x86C05D8 VA: 0x86C05D8
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699860 Offset: 0x8699860 VA: 0x8699860
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86ACCDC Offset: 0x86ACCDC VA: 0x86ACCDC
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86B1030 Offset: 0x86B1030 VA: 0x86B1030
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86C095C Offset: 0x86C095C VA: 0x86C095C
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699DB0 Offset: 0x8699DB0 VA: 0x8699DB0
	|-SortedDictionary.ValueCollection<object, object>.get_Count
	|
	|-RVA: 0x86AD22C Offset: 0x86AD22C VA: 0x86AD22C
	|-SortedDictionary.ValueCollection<uint, bool>.get_Count
	|
	|-RVA: 0x86B1580 Offset: 0x86B1580 VA: 0x86B1580
	|-SortedDictionary.ValueCollection<uint, object>.get_Count
	|
	|-RVA: 0x86C0F48 Offset: 0x86C0F48 VA: 0x86C0F48
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699DF4 Offset: 0x8699DF4 VA: 0x8699DF4
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x86AD270 Offset: 0x86AD270 VA: 0x86AD270
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x86B15C4 Offset: 0x86B15C4 VA: 0x86B15C4
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x86C0FCC Offset: 0x86C0FCC VA: 0x86C0FCC
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699DFC Offset: 0x8699DFC VA: 0x8699DFC
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x86AD278 Offset: 0x86AD278 VA: 0x86AD278
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x86B15CC Offset: 0x86B15CC VA: 0x86B15CC
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x86C0FD4 Offset: 0x86C0FD4 VA: 0x86C0FD4
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TValue>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699E48 Offset: 0x8699E48 VA: 0x8699E48
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x86AD2C4 Offset: 0x86AD2C4 VA: 0x86AD2C4
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x86B1618 Offset: 0x86B1618 VA: 0x86B1618
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x86C1020 Offset: 0x86C1020 VA: 0x86C1020
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699E94 Offset: 0x8699E94 VA: 0x8699E94
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x86AD310 Offset: 0x86AD310 VA: 0x86AD310
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x86B1664 Offset: 0x86B1664 VA: 0x86B1664
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x86C106C Offset: 0x86C106C VA: 0x86C106C
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699EE0 Offset: 0x8699EE0 VA: 0x8699EE0
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x86AD35C Offset: 0x86AD35C VA: 0x86AD35C
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x86B16B0 Offset: 0x86B16B0 VA: 0x86B16B0
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x86C1220 Offset: 0x86C1220 VA: 0x86C1220
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699F2C Offset: 0x8699F2C VA: 0x8699F2C
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x86AD3A8 Offset: 0x86AD3A8 VA: 0x86AD3A8
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x86B16FC Offset: 0x86B16FC VA: 0x86B16FC
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x86C126C Offset: 0x86C126C VA: 0x86C126C
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699F34 Offset: 0x8699F34 VA: 0x8699F34
	|-SortedDictionary.ValueCollection<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x86AD3B0 Offset: 0x86AD3B0 VA: 0x86AD3B0
	|-SortedDictionary.ValueCollection<uint, bool>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x86B1704 Offset: 0x86B1704 VA: 0x86B1704
	|-SortedDictionary.ValueCollection<uint, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x86C1274 Offset: 0x86C1274 VA: 0x86C1274
	|-SortedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/
}

// Dll : System.dll
// Namespace: 
public struct Enumerator<TKey, TValue> : IEnumerator<TValue>, IDisposable, IEnumerator // TypeDefIndex: 43291
{

	// Fields
	private SortedDictionary.Enumerator<TKey, TValue> _dictEnum; // 0x0

	// Properties
	public TValue Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(SortedDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C8CC Offset: 0x7F5C8CC VA: 0x7F5C8CC
	|-SortedDictionary.ValueCollection.Enumerator<object, object>..ctor
	|
	|-RVA: 0x7F7DA4C Offset: 0x7F7DA4C VA: 0x7F7DA4C
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>..ctor
	|
	|-RVA: 0x7F854F4 Offset: 0x7F854F4 VA: 0x7F854F4
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>..ctor
	|
	|-RVA: 0x7FA9B00 Offset: 0x7FA9B00 VA: 0x7FA9B00
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5C9D4 Offset: 0x7F5C9D4 VA: 0x7F5C9D4
	|-SortedDictionary.ValueCollection.Enumerator<object, object>.Dispose
	|
	|-RVA: 0x7F7DB54 Offset: 0x7F7DB54 VA: 0x7F7DB54
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>.Dispose
	|
	|-RVA: 0x7F855FC Offset: 0x7F855FC VA: 0x7F855FC
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>.Dispose
	|
	|-RVA: 0x7FA9BF8 Offset: 0x7FA9BF8 VA: 0x7FA9BF8
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5CAA4 Offset: 0x7F5CAA4 VA: 0x7F5CAA4
	|-SortedDictionary.ValueCollection.Enumerator<object, object>.MoveNext
	|
	|-RVA: 0x7F7DC24 Offset: 0x7F7DC24 VA: 0x7F7DC24
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>.MoveNext
	|
	|-RVA: 0x7F856CC Offset: 0x7F856CC VA: 0x7F856CC
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>.MoveNext
	|
	|-RVA: 0x7FA9DA8 Offset: 0x7FA9DA8 VA: 0x7FA9DA8
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5CB74 Offset: 0x7F5CB74 VA: 0x7F5CB74
	|-SortedDictionary.ValueCollection.Enumerator<object, object>.get_Current
	|
	|-RVA: 0x7F7DCF4 Offset: 0x7F7DCF4 VA: 0x7F7DCF4
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>.get_Current
	|
	|-RVA: 0x7F8579C Offset: 0x7F8579C VA: 0x7F8579C
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>.get_Current
	|
	|-RVA: 0x7FA9F58 Offset: 0x7FA9F58 VA: 0x7FA9F58
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5CC1C Offset: 0x7F5CC1C VA: 0x7F5CC1C
	|-SortedDictionary.ValueCollection.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F7DD9C Offset: 0x7F7DD9C VA: 0x7F7DD9C
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F85844 Offset: 0x7F85844 VA: 0x7F85844
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7FAA214 Offset: 0x7FAA214 VA: 0x7FAA214
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5CD1C Offset: 0x7F5CD1C VA: 0x7F5CD1C
	|-SortedDictionary.ValueCollection.Enumerator<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F7DEEC Offset: 0x7F7DEEC VA: 0x7F7DEEC
	|-SortedDictionary.ValueCollection.Enumerator<uint, bool>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F85944 Offset: 0x7F85944 VA: 0x7F85944
	|-SortedDictionary.ValueCollection.Enumerator<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7FAA47C Offset: 0x7FAA47C VA: 0x7FAA47C
	|-SortedDictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0<TKey, TValue> // TypeDefIndex: 43292
{

	// Fields
	public TValue[] array; // 0x0
	public int index; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B37304 Offset: 0x7B37304 VA: 0x7B37304
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<object, object>..ctor
	|
	|-RVA: 0x7B37464 Offset: 0x7B37464 VA: 0x7B37464
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<uint, bool>..ctor
	|
	|-RVA: 0x7B375C0 Offset: 0x7B375C0 VA: 0x7B375C0
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<uint, object>..ctor
	|
	|-RVA: 0x7B378FC Offset: 0x7B378FC VA: 0x7B378FC
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <CopyTo>b__0(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3730C Offset: 0x7B3730C VA: 0x7B3730C
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<object, object>.<CopyTo>b__0
	|
	|-RVA: 0x7B3746C Offset: 0x7B3746C VA: 0x7B3746C
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<uint, bool>.<CopyTo>b__0
	|
	|-RVA: 0x7B375C8 Offset: 0x7B375C8 VA: 0x7B375C8
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<uint, object>.<CopyTo>b__0
	|
	|-RVA: 0x7B37904 Offset: 0x7B37904 VA: 0x7B37904
	|-SortedDictionary.ValueCollection.<>c__DisplayClass5_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<CopyTo>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0<TKey, TValue> // TypeDefIndex: 43293
{

	// Fields
	public int index; // 0x0
	public object[] objects; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3895C Offset: 0x7B3895C VA: 0x7B3895C
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<object, object>..ctor
	|
	|-RVA: 0x7B38B60 Offset: 0x7B38B60 VA: 0x7B38B60
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<uint, bool>..ctor
	|
	|-RVA: 0x7B38DC0 Offset: 0x7B38DC0 VA: 0x7B38DC0
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<uint, object>..ctor
	|
	|-RVA: 0x7B390FC Offset: 0x7B390FC VA: 0x7B390FC
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <System.Collections.ICollection.CopyTo>b__0(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B38964 Offset: 0x7B38964 VA: 0x7B38964
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<object, object>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B38B68 Offset: 0x7B38B68 VA: 0x7B38B68
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<uint, bool>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B38DC8 Offset: 0x7B38DC8 VA: 0x7B38DC8
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<uint, object>.<System.Collections.ICollection.CopyTo>b__0
	|
	|-RVA: 0x7B39104 Offset: 0x7B39104 VA: 0x7B39104
	|-SortedDictionary.ValueCollection.<>c__DisplayClass6_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<System.Collections.ICollection.CopyTo>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[Serializable]
internal sealed class KeyValuePairComparer<TKey, TValue> : Comparer<KeyValuePair<TKey, TValue>> // TypeDefIndex: 43295
{

	// Fields
	internal IComparer<TKey> keyComparer; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(IComparer<TKey> keyComparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F86B8 Offset: 0x81F86B8 VA: 0x81F86B8
	|-SortedDictionary.KeyValuePairComparer<object, object>..ctor
	|
	|-RVA: 0x81F8884 Offset: 0x81F8884 VA: 0x81F8884
	|-SortedDictionary.KeyValuePairComparer<uint, bool>..ctor
	|
	|-RVA: 0x81F8A50 Offset: 0x81F8A50 VA: 0x81F8A50
	|-SortedDictionary.KeyValuePairComparer<uint, object>..ctor
	|
	|-RVA: 0x81F8C1C Offset: 0x81F8C1C VA: 0x81F8C1C
	|-SortedDictionary.KeyValuePairComparer<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81F8754 Offset: 0x81F8754 VA: 0x81F8754
	|-SortedDictionary.KeyValuePairComparer<object, object>.Compare
	|
	|-RVA: 0x81F8920 Offset: 0x81F8920 VA: 0x81F8920
	|-SortedDictionary.KeyValuePairComparer<uint, bool>.Compare
	|
	|-RVA: 0x81F8AEC Offset: 0x81F8AEC VA: 0x81F8AEC
	|-SortedDictionary.KeyValuePairComparer<uint, object>.Compare
	|
	|-RVA: 0x81F8D14 Offset: 0x81F8D14 VA: 0x81F8D14
	|-SortedDictionary.KeyValuePairComparer<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Compare
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0<TKey, TValue> // TypeDefIndex: 43296
{

	// Fields
	public bool found; // 0x0
	public TValue value; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B34624 Offset: 0x7B34624 VA: 0x7B34624
	|-SortedDictionary.<>c__DisplayClass34_0<object, object>..ctor
	|
	|-RVA: 0x7B346D0 Offset: 0x7B346D0 VA: 0x7B346D0
	|-SortedDictionary.<>c__DisplayClass34_0<uint, bool>..ctor
	|
	|-RVA: 0x7B34748 Offset: 0x7B34748 VA: 0x7B34748
	|-SortedDictionary.<>c__DisplayClass34_0<uint, object>..ctor
	|
	|-RVA: 0x7B347F4 Offset: 0x7B347F4 VA: 0x7B347F4
	|-SortedDictionary.<>c__DisplayClass34_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <ContainsValue>b__0(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3462C Offset: 0x7B3462C VA: 0x7B3462C
	|-SortedDictionary.<>c__DisplayClass34_0<object, object>.<ContainsValue>b__0
	|
	|-RVA: 0x7B346D8 Offset: 0x7B346D8 VA: 0x7B346D8
	|-SortedDictionary.<>c__DisplayClass34_0<uint, bool>.<ContainsValue>b__0
	|
	|-RVA: 0x7B34750 Offset: 0x7B34750 VA: 0x7B34750
	|-SortedDictionary.<>c__DisplayClass34_0<uint, object>.<ContainsValue>b__0
	|
	|-RVA: 0x7B347FC Offset: 0x7B347FC VA: 0x7B347FC
	|-SortedDictionary.<>c__DisplayClass34_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<ContainsValue>b__0
	*/
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_1<TKey, TValue> // TypeDefIndex: 43297
{

	// Fields
	public EqualityComparer<TValue> valueComparer; // 0x0
	public SortedDictionary.<>c__DisplayClass34_0<TKey, TValue> CS$<>8__locals1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B34A74 Offset: 0x7B34A74 VA: 0x7B34A74
	|-SortedDictionary.<>c__DisplayClass34_1<object, object>..ctor
	|
	|-RVA: 0x7B34B48 Offset: 0x7B34B48 VA: 0x7B34B48
	|-SortedDictionary.<>c__DisplayClass34_1<uint, bool>..ctor
	|
	|-RVA: 0x7B34C20 Offset: 0x7B34C20 VA: 0x7B34C20
	|-SortedDictionary.<>c__DisplayClass34_1<uint, object>..ctor
	|
	|-RVA: 0x7B34CF4 Offset: 0x7B34CF4 VA: 0x7B34CF4
	|-SortedDictionary.<>c__DisplayClass34_1<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal bool <ContainsValue>b__1(SortedSet.Node<KeyValuePair<TKey, TValue>> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B34A7C Offset: 0x7B34A7C VA: 0x7B34A7C
	|-SortedDictionary.<>c__DisplayClass34_1<object, object>.<ContainsValue>b__1
	|
	|-RVA: 0x7B34B50 Offset: 0x7B34B50 VA: 0x7B34B50
	|-SortedDictionary.<>c__DisplayClass34_1<uint, bool>.<ContainsValue>b__1
	|
	|-RVA: 0x7B34C28 Offset: 0x7B34C28 VA: 0x7B34C28
	|-SortedDictionary.<>c__DisplayClass34_1<uint, object>.<ContainsValue>b__1
	|
	|-RVA: 0x7B34CFC Offset: 0x7B34CFC VA: 0x7B34CFC
	|-SortedDictionary.<>c__DisplayClass34_1<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.<ContainsValue>b__1
	*/
}
