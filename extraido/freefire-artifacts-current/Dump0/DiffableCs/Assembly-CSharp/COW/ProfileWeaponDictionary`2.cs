// Dll : Assembly-CSharp.dll
// Namespace: COW
[DefaultMember("Item")]
public class ProfileWeaponDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable // TypeDefIndex: 24491
{

	// Fields
	private static HashSet<TKey> m_WeaponIDs; // 0x0
	private Dictionary<TKey, TValue> m_Dictionary; // 0x0
	private int m_Version; // 0x0

	// Properties
	public TValue Item { get; set; }
	public ICollection<TKey> Keys { get; }
	public ICollection<TValue> Values { get; }
	public int Count { get; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C08CC Offset: 0x84C08CC VA: 0x84C08CC
	|-ProfileWeaponDictionary<uint, uint>..cctor
	|
	|-RVA: 0x84C1ECC Offset: 0x84C1ECC VA: 0x84C1ECC
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C0AB0 Offset: 0x84C0AB0 VA: 0x84C0AB0
	|-ProfileWeaponDictionary<uint, uint>..ctor
	|
	|-RVA: 0x84C2100 Offset: 0x84C2100 VA: 0x84C2100
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C0B70 Offset: 0x84C0B70 VA: 0x84C0B70
	|-ProfileWeaponDictionary<uint, uint>..ctor
	|
	|-RVA: 0x84C21E8 Offset: 0x84C21E8 VA: 0x84C21E8
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public static void SetWeaponsKey(List<TKey> weapons) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C0C38 Offset: 0x84C0C38 VA: 0x84C0C38
	|-ProfileWeaponDictionary<uint, uint>.SetWeaponsKey
	|
	|-RVA: 0x84C22D8 Offset: 0x84C22D8 VA: 0x84C22D8
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SetWeaponsKey
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C0E8C Offset: 0x84C0E8C VA: 0x84C0E8C
	|-ProfileWeaponDictionary<uint, uint>.TryGetValue
	|
	|-RVA: 0x84C257C Offset: 0x84C257C VA: 0x84C257C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C0FE4 Offset: 0x84C0FE4 VA: 0x84C0FE4
	|-ProfileWeaponDictionary<uint, uint>.Add
	|
	|-RVA: 0x84C2908 Offset: 0x84C2908 VA: 0x84C2908
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C11B4 Offset: 0x84C11B4 VA: 0x84C11B4
	|-ProfileWeaponDictionary<uint, uint>.ContainsKey
	|
	|-RVA: 0x84C2D9C Offset: 0x84C2D9C VA: 0x84C2D9C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C12B8 Offset: 0x84C12B8 VA: 0x84C12B8
	|-ProfileWeaponDictionary<uint, uint>.Remove
	|
	|-RVA: 0x84C2FE4 Offset: 0x84C2FE4 VA: 0x84C2FE4
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C12F0 Offset: 0x84C12F0 VA: 0x84C12F0
	|-ProfileWeaponDictionary<uint, uint>.get_Item
	|
	|-RVA: 0x84C301C Offset: 0x84C301C VA: 0x84C301C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1388 Offset: 0x84C1388 VA: 0x84C1388
	|-ProfileWeaponDictionary<uint, uint>.set_Item
	|
	|-RVA: 0x84C3238 Offset: 0x84C3238 VA: 0x84C3238
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public ICollection<TKey> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1474 Offset: 0x84C1474 VA: 0x84C1474
	|-ProfileWeaponDictionary<uint, uint>.get_Keys
	|
	|-RVA: 0x84C36DC Offset: 0x84C36DC VA: 0x84C36DC
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public ICollection<TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1548 Offset: 0x84C1548 VA: 0x84C1548
	|-ProfileWeaponDictionary<uint, uint>.get_Values
	|
	|-RVA: 0x84C37B0 Offset: 0x84C37B0 VA: 0x84C37B0
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void Add(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1A50 Offset: 0x84C1A50 VA: 0x84C1A50
	|-ProfileWeaponDictionary<uint, uint>.Add
	|
	|-RVA: 0x84C406C Offset: 0x84C406C VA: 0x84C406C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public bool Contains(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1AE8 Offset: 0x84C1AE8 VA: 0x84C1AE8
	|-ProfileWeaponDictionary<uint, uint>.Contains
	|
	|-RVA: 0x84C42E4 Offset: 0x84C42E4 VA: 0x84C42E4
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public bool Remove(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1B58 Offset: 0x84C1B58 VA: 0x84C1B58
	|-ProfileWeaponDictionary<uint, uint>.Remove
	|
	|-RVA: 0x84C448C Offset: 0x84C448C VA: 0x84C448C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1BC4 Offset: 0x84C1BC4 VA: 0x84C1BC4
	|-ProfileWeaponDictionary<uint, uint>.Clear
	|
	|-RVA: 0x84C4634 Offset: 0x84C4634 VA: 0x84C4634
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1C8C Offset: 0x84C1C8C VA: 0x84C1C8C
	|-ProfileWeaponDictionary<uint, uint>.CopyTo
	|
	|-RVA: 0x84C4724 Offset: 0x84C4724 VA: 0x84C4724
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1CC4 Offset: 0x84C1CC4 VA: 0x84C1CC4
	|-ProfileWeaponDictionary<uint, uint>.get_Count
	|
	|-RVA: 0x84C475C Offset: 0x84C475C VA: 0x84C475C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1DB4 Offset: 0x84C1DB4 VA: 0x84C1DB4
	|-ProfileWeaponDictionary<uint, uint>.get_IsReadOnly
	|
	|-RVA: 0x84C488C Offset: 0x84C488C VA: 0x84C488C
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 19
	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1DBC Offset: 0x84C1DBC VA: 0x84C1DBC
	|-ProfileWeaponDictionary<uint, uint>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	|
	|-RVA: 0x84C4894 Offset: 0x84C4894 VA: 0x84C4894
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84C1E44 Offset: 0x84C1E44 VA: 0x84C1E44
	|-ProfileWeaponDictionary<uint, uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84C4984 Offset: 0x84C4984 VA: 0x84C4984
	|-ProfileWeaponDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct Enumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable // TypeDefIndex: 24490
{

	// Fields
	private IEnumerator<TKey> weaponsEnum; // 0x0
	private int version; // 0x0
	private KeyValuePair<TKey, TValue> current; // 0x0
	private ProfileWeaponDictionary<TKey, TValue> dictionary; // 0x0

	// Properties
	public KeyValuePair<TKey, TValue> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ProfileWeaponDictionary<TKey, TValue> dict) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F890F4 Offset: 0x7F890F4 VA: 0x7F890F4
	|-ProfileWeaponDictionary.Enumerator<uint, uint>..ctor
	|
	|-RVA: 0x7FA1568 Offset: 0x7FA1568 VA: 0x7FA1568
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F892CC Offset: 0x7F892CC VA: 0x7F892CC
	|-ProfileWeaponDictionary.Enumerator<uint, uint>.MoveNext
	|
	|-RVA: 0x7FA19D0 Offset: 0x7FA19D0 VA: 0x7FA19D0
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TValue> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F89694 Offset: 0x7F89694 VA: 0x7F89694
	|-ProfileWeaponDictionary.Enumerator<uint, uint>.get_Current
	|
	|-RVA: 0x7FA2354 Offset: 0x7FA2354 VA: 0x7FA2354
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F896A4 Offset: 0x7F896A4 VA: 0x7F896A4
	|-ProfileWeaponDictionary.Enumerator<uint, uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7FA250C Offset: 0x7FA250C VA: 0x7FA250C
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F89884 Offset: 0x7F89884 VA: 0x7F89884
	|-ProfileWeaponDictionary.Enumerator<uint, uint>.Dispose
	|
	|-RVA: 0x7FA2908 Offset: 0x7FA2908 VA: 0x7FA2908
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F8988C Offset: 0x7F8988C VA: 0x7F8988C
	|-ProfileWeaponDictionary.Enumerator<uint, uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7FA2910 Offset: 0x7FA2910 VA: 0x7FA2910
	|-ProfileWeaponDictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}
