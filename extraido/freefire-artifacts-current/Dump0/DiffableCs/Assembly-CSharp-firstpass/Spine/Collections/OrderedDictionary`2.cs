// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Collections
[DefaultMember("Item")]
[DebuggerTypeProxy]
[DebuggerDisplay(RelatedShaderName2 = , frames = , frames = , CheckHelicopter = , SHA256 = , )]
public sealed class OrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IList<KeyValuePair<TKey, TValue>> // TypeDefIndex: 41932
{

	// Fields
	private readonly Dictionary<TKey, int> dictionary; // 0x0
	private readonly List<TKey> keys; // 0x0
	private readonly List<TValue> values; // 0x0
	private int version; // 0x0
	private const string CollectionModifiedMessage = "Collection was modified; enumeration operation may not execute.";
	private const string EditReadOnlyListMessage = "An attempt was made to edit a read-only list.";
	private const string IndexOutOfRangeMessage = "The index is negative or outside the bounds of the collection.";

	// Properties
	public IEqualityComparer<TKey> Comparer { get; }
	public OrderedDictionary.KeyCollection<TKey, TValue> Keys { get; }
	public OrderedDictionary.ValueCollection<TKey, TValue> Values { get; }
	public TValue Item { get; set; }
	public TValue Item { get; set; }
	public int Count { get; }
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Item { get; set; }
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; }
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2D28 Offset: 0x84A2D28 VA: 0x84A2D28
	|-OrderedDictionary<object, object>..ctor
	|
	|-RVA: 0x84A4C40 Offset: 0x84A4C40 VA: 0x84A4C40
	|-OrderedDictionary<uint, object>..ctor
	|
	|-RVA: 0x84A6B40 Offset: 0x84A6B40 VA: 0x84A6B40
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2D70 Offset: 0x84A2D70 VA: 0x84A2D70
	|-OrderedDictionary<object, object>..ctor
	|
	|-RVA: 0x84A4C88 Offset: 0x84A4C88 VA: 0x84A4C88
	|-OrderedDictionary<uint, object>..ctor
	|
	|-RVA: 0x84A6BC4 Offset: 0x84A6BC4 VA: 0x84A6BC4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2DBC Offset: 0x84A2DBC VA: 0x84A2DBC
	|-OrderedDictionary<object, object>..ctor
	|
	|-RVA: 0x84A4CD4 Offset: 0x84A4CD4 VA: 0x84A4CD4
	|-OrderedDictionary<uint, object>..ctor
	|
	|-RVA: 0x84A6C54 Offset: 0x84A6C54 VA: 0x84A6C54
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A2E08 Offset: 0x84A2E08 VA: 0x84A2E08
	|-OrderedDictionary<object, object>..ctor
	|
	|-RVA: 0x84A4D20 Offset: 0x84A4D20 VA: 0x84A4D20
	|-OrderedDictionary<uint, object>..ctor
	|
	|-RVA: 0x84A6CE4 Offset: 0x84A6CE4 VA: 0x84A6CE4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public IEqualityComparer<TKey> get_Comparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3060 Offset: 0x84A3060 VA: 0x84A3060
	|-OrderedDictionary<object, object>.get_Comparer
	|
	|-RVA: 0x84A4F78 Offset: 0x84A4F78 VA: 0x84A4F78
	|-OrderedDictionary<uint, object>.get_Comparer
	|
	|-RVA: 0x84A6FD4 Offset: 0x84A6FD4 VA: 0x84A6FD4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Comparer
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A30A4 Offset: 0x84A30A4 VA: 0x84A30A4
	|-OrderedDictionary<object, object>.Add
	|
	|-RVA: 0x84A4FBC Offset: 0x84A4FBC VA: 0x84A4FBC
	|-OrderedDictionary<uint, object>.Add
	|
	|-RVA: 0x84A7058 Offset: 0x84A7058 VA: 0x84A7058
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void Insert(int index, TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A325C Offset: 0x84A325C VA: 0x84A325C
	|-OrderedDictionary<object, object>.Insert
	|
	|-RVA: 0x84A516C Offset: 0x84A516C VA: 0x84A516C
	|-OrderedDictionary<uint, object>.Insert
	|
	|-RVA: 0x84A749C Offset: 0x84A749C VA: 0x84A749C
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A34D0 Offset: 0x84A34D0 VA: 0x84A34D0
	|-OrderedDictionary<object, object>.ContainsKey
	|
	|-RVA: 0x84A53E0 Offset: 0x84A53E0 VA: 0x84A53E0
	|-OrderedDictionary<uint, object>.ContainsKey
	|
	|-RVA: 0x84A7C00 Offset: 0x84A7C00 VA: 0x84A7C00
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public TKey GetKey(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A351C Offset: 0x84A351C VA: 0x84A351C
	|-OrderedDictionary<object, object>.GetKey
	|
	|-RVA: 0x84A542C Offset: 0x84A542C VA: 0x84A542C
	|-OrderedDictionary<uint, object>.GetKey
	|
	|-RVA: 0x84A7DB4 Offset: 0x84A7DB4 VA: 0x84A7DB4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetKey
	*/

	// RVA: -1 Offset: -1
	public int IndexOf(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3568 Offset: 0x84A3568 VA: 0x84A3568
	|-OrderedDictionary<object, object>.IndexOf
	|
	|-RVA: 0x84A5478 Offset: 0x84A5478 VA: 0x84A5478
	|-OrderedDictionary<uint, object>.IndexOf
	|
	|-RVA: 0x84A7EE0 Offset: 0x84A7EE0 VA: 0x84A7EE0
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1
	public OrderedDictionary.KeyCollection<TKey, TValue> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A35D4 Offset: 0x84A35D4 VA: 0x84A35D4
	|-OrderedDictionary<object, object>.get_Keys
	|
	|-RVA: 0x84A54E4 Offset: 0x84A54E4 VA: 0x84A54E4
	|-OrderedDictionary<uint, object>.get_Keys
	|
	|-RVA: 0x84A80AC Offset: 0x84A80AC VA: 0x84A80AC
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3688 Offset: 0x84A3688 VA: 0x84A3688
	|-OrderedDictionary<object, object>.Remove
	|
	|-RVA: 0x84A5598 Offset: 0x84A5598 VA: 0x84A5598
	|-OrderedDictionary<uint, object>.Remove
	|
	|-RVA: 0x84A8188 Offset: 0x84A8188 VA: 0x84A8188
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 25
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3754 Offset: 0x84A3754 VA: 0x84A3754
	|-OrderedDictionary<object, object>.RemoveAt
	|
	|-RVA: 0x84A5664 Offset: 0x84A5664 VA: 0x84A5664
	|-OrderedDictionary<uint, object>.RemoveAt
	|
	|-RVA: 0x84A83B4 Offset: 0x84A83B4 VA: 0x84A83B4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A393C Offset: 0x84A393C VA: 0x84A393C
	|-OrderedDictionary<object, object>.TryGetValue
	|
	|-RVA: 0x84A584C Offset: 0x84A584C VA: 0x84A584C
	|-OrderedDictionary<uint, object>.TryGetValue
	|
	|-RVA: 0x84A892C Offset: 0x84A892C VA: 0x84A892C
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public OrderedDictionary.ValueCollection<TKey, TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3A24 Offset: 0x84A3A24 VA: 0x84A3A24
	|-OrderedDictionary<object, object>.get_Values
	|
	|-RVA: 0x84A5934 Offset: 0x84A5934 VA: 0x84A5934
	|-OrderedDictionary<uint, object>.get_Values
	|
	|-RVA: 0x84A8BF0 Offset: 0x84A8BF0 VA: 0x84A8BF0
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1
	public TValue get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3AD8 Offset: 0x84A3AD8 VA: 0x84A3AD8
	|-OrderedDictionary<object, object>.get_Item
	|
	|-RVA: 0x84A59E8 Offset: 0x84A59E8 VA: 0x84A59E8
	|-OrderedDictionary<uint, object>.get_Item
	|
	|-RVA: 0x84A8CCC Offset: 0x84A8CCC VA: 0x84A8CCC
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void set_Item(int index, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3B24 Offset: 0x84A3B24 VA: 0x84A3B24
	|-OrderedDictionary<object, object>.set_Item
	|
	|-RVA: 0x84A5A34 Offset: 0x84A5A34 VA: 0x84A5A34
	|-OrderedDictionary<uint, object>.set_Item
	|
	|-RVA: 0x84A8DF8 Offset: 0x84A8DF8 VA: 0x84A8DF8
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3B80 Offset: 0x84A3B80 VA: 0x84A3B80
	|-OrderedDictionary<object, object>.get_Item
	|
	|-RVA: 0x84A5A90 Offset: 0x84A5A90 VA: 0x84A5A90
	|-OrderedDictionary<uint, object>.get_Item
	|
	|-RVA: 0x84A8FBC Offset: 0x84A8FBC VA: 0x84A8FBC
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3C0C Offset: 0x84A3C0C VA: 0x84A3C0C
	|-OrderedDictionary<object, object>.set_Item
	|
	|-RVA: 0x84A5B1C Offset: 0x84A5B1C VA: 0x84A5B1C
	|-OrderedDictionary<uint, object>.set_Item
	|
	|-RVA: 0x84A921C Offset: 0x84A921C VA: 0x84A921C
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3D40 Offset: 0x84A3D40 VA: 0x84A3D40
	|-OrderedDictionary<object, object>.Clear
	|
	|-RVA: 0x84A5C50 Offset: 0x84A5C50 VA: 0x84A5C50
	|-OrderedDictionary<uint, object>.Clear
	|
	|-RVA: 0x84A9748 Offset: 0x84A9748 VA: 0x84A9748
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3E2C Offset: 0x84A3E2C VA: 0x84A3E2C
	|-OrderedDictionary<object, object>.get_Count
	|
	|-RVA: 0x84A5D24 Offset: 0x84A5D24 VA: 0x84A5D24
	|-OrderedDictionary<uint, object>.get_Count
	|
	|-RVA: 0x84A9888 Offset: 0x84A9888 VA: 0x84A9888
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1 Slot: 19
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3E70 Offset: 0x84A3E70 VA: 0x84A3E70
	|-OrderedDictionary<object, object>.GetEnumerator
	|
	|-RVA: 0x84A5D68 Offset: 0x84A5D68 VA: 0x84A5D68
	|-OrderedDictionary<uint, object>.GetEnumerator
	|
	|-RVA: 0x84A990C Offset: 0x84A990C VA: 0x84A990C
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private int System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IndexOf(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A3F48 Offset: 0x84A3F48 VA: 0x84A3F48
	|-OrderedDictionary<object, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IndexOf
	|
	|-RVA: 0x84A5E40 Offset: 0x84A5E40 VA: 0x84A5E40
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IndexOf
	|
	|-RVA: 0x84A9A40 Offset: 0x84A9A40 VA: 0x84A9A40
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Insert(int index, KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A406C Offset: 0x84A406C VA: 0x84A406C
	|-OrderedDictionary<object, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Insert
	|
	|-RVA: 0x84A5F64 Offset: 0x84A5F64 VA: 0x84A5F64
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Insert
	|
	|-RVA: 0x84A9DB0 Offset: 0x84A9DB0 VA: 0x84A9DB0
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4118 Offset: 0x84A4118 VA: 0x84A4118
	|-OrderedDictionary<object, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item
	|
	|-RVA: 0x84A6010 Offset: 0x84A6010 VA: 0x84A6010
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item
	|
	|-RVA: 0x84AA038 Offset: 0x84AA038 VA: 0x84AA038
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.set_Item(int index, KeyValuePair<TKey, TValue> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A41EC Offset: 0x84A41EC VA: 0x84A41EC
	|-OrderedDictionary<object, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.set_Item
	|
	|-RVA: 0x84A60E4 Offset: 0x84A60E4 VA: 0x84A60E4
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.set_Item
	|
	|-RVA: 0x84AA3AC Offset: 0x84AA3AC VA: 0x84AA3AC
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<TKey,TValue>>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A44EC Offset: 0x84A44EC VA: 0x84A44EC
	|-OrderedDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x84A63E4 Offset: 0x84A63E4 VA: 0x84A63E4
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	|
	|-RVA: 0x84AACB4 Offset: 0x84AACB4 VA: 0x84AACB4
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A45D0 Offset: 0x84A45D0 VA: 0x84A45D0
	|-OrderedDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x84A64C8 Offset: 0x84A64C8 VA: 0x84A64C8
	|-OrderedDictionary<uint, object>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	|
	|-RVA: 0x84AAD30 Offset: 0x84AAD30 VA: 0x84AAD30
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A46B4 Offset: 0x84A46B4 VA: 0x84A46B4
	|-OrderedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x84A65AC Offset: 0x84A65AC VA: 0x84A65AC
	|-OrderedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x84AADAC Offset: 0x84AADAC VA: 0x84AADAC
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4750 Offset: 0x84A4750 VA: 0x84A4750
	|-OrderedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x84A6648 Offset: 0x84A6648 VA: 0x84A6648
	|-OrderedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x84AB024 Offset: 0x84AB024 VA: 0x84AB024
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4870 Offset: 0x84A4870 VA: 0x84A4870
	|-OrderedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x84A6768 Offset: 0x84A6768 VA: 0x84A6768
	|-OrderedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x84AB390 Offset: 0x84AB390 VA: 0x84AB390
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4A88 Offset: 0x84A4A88 VA: 0x84A4A88
	|-OrderedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x84A6988 Offset: 0x84A6988 VA: 0x84A6988
	|-OrderedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x84AB924 Offset: 0x84AB924 VA: 0x84AB924
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4A90 Offset: 0x84A4A90 VA: 0x84A4A90
	|-OrderedDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x84A6990 Offset: 0x84A6990 VA: 0x84A6990
	|-OrderedDictionary<uint, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x84AB92C Offset: 0x84AB92C VA: 0x84AB92C
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84A4C00 Offset: 0x84A4C00 VA: 0x84A4C00
	|-OrderedDictionary<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84A6B00 Offset: 0x84A6B00 VA: 0x84A6B00
	|-OrderedDictionary<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84ABC14 Offset: 0x84ABC14 VA: 0x84ABC14
	|-OrderedDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class KeyCollection<TKey, TValue> : ICollection<TKey>, IEnumerable<TKey>, IEnumerable // TypeDefIndex: 41929
{

	// Fields
	private readonly Dictionary<TKey, int> dictionary; // 0x0

	// Properties
	public int Count { get; }
	[EditorBrowsable]
	private bool System.Collections.Generic.ICollection<TKey>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<TKey, int> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD784 Offset: 0x81CD784 VA: 0x81CD784
	|-OrderedDictionary.KeyCollection<object, object>..ctor
	|
	|-RVA: 0x81E4870 Offset: 0x81E4870 VA: 0x81E4870
	|-OrderedDictionary.KeyCollection<uint, object>..ctor
	|
	|-RVA: 0x81F3F7C Offset: 0x81F3F7C VA: 0x81F3F7C
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TKey[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD7B8 Offset: 0x81CD7B8 VA: 0x81CD7B8
	|-OrderedDictionary.KeyCollection<object, object>.CopyTo
	|
	|-RVA: 0x81E48A4 Offset: 0x81E48A4 VA: 0x81E48A4
	|-OrderedDictionary.KeyCollection<uint, object>.CopyTo
	|
	|-RVA: 0x81F3FB0 Offset: 0x81F3FB0 VA: 0x81F3FB0
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD848 Offset: 0x81CD848 VA: 0x81CD848
	|-OrderedDictionary.KeyCollection<object, object>.get_Count
	|
	|-RVA: 0x81E4934 Offset: 0x81E4934 VA: 0x81E4934
	|-OrderedDictionary.KeyCollection<uint, object>.get_Count
	|
	|-RVA: 0x81F40AC Offset: 0x81F40AC VA: 0x81F40AC
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public IEnumerator<TKey> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD88C Offset: 0x81CD88C VA: 0x81CD88C
	|-OrderedDictionary.KeyCollection<object, object>.GetEnumerator
	|
	|-RVA: 0x81E4978 Offset: 0x81E4978 VA: 0x81E4978
	|-OrderedDictionary.KeyCollection<uint, object>.GetEnumerator
	|
	|-RVA: 0x81F4130 Offset: 0x81F4130 VA: 0x81F4130
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD970 Offset: 0x81CD970 VA: 0x81CD970
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x81E4A5C Offset: 0x81E4A5C VA: 0x81E4A5C
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Contains
	|
	|-RVA: 0x81F42B4 Offset: 0x81F42B4 VA: 0x81F42B4
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Contains
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CD9BC Offset: 0x81CD9BC VA: 0x81CD9BC
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x81E4AA8 Offset: 0x81E4AA8 VA: 0x81E4AA8
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Add
	|
	|-RVA: 0x81F4468 Offset: 0x81F4468 VA: 0x81F4468
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Add
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TKey>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDA08 Offset: 0x81CDA08 VA: 0x81CDA08
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x81E4AF4 Offset: 0x81E4AF4 VA: 0x81E4AF4
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Clear
	|
	|-RVA: 0x81F44B4 Offset: 0x81F44B4 VA: 0x81F44B4
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDA54 Offset: 0x81CDA54 VA: 0x81CDA54
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x81E4B40 Offset: 0x81E4B40 VA: 0x81E4B40
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	|
	|-RVA: 0x81F4500 Offset: 0x81F4500 VA: 0x81F4500
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.get_IsReadOnly
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDA5C Offset: 0x81CDA5C VA: 0x81CDA5C
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x81E4B48 Offset: 0x81E4B48 VA: 0x81E4B48
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.Generic.ICollection<TKey>.Remove
	|
	|-RVA: 0x81F4508 Offset: 0x81F4508 VA: 0x81F4508
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TKey>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81CDAA8 Offset: 0x81CDAA8 VA: 0x81CDAA8
	|-OrderedDictionary.KeyCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81E4B94 Offset: 0x81E4B94 VA: 0x81E4B94
	|-OrderedDictionary.KeyCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x81F4554 Offset: 0x81F4554 VA: 0x81F4554
	|-OrderedDictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class ValueCollection<TKey, TValue> : ICollection<TValue>, IEnumerable<TValue>, IEnumerable // TypeDefIndex: 41930
{

	// Fields
	private readonly List<TValue> values; // 0x0

	// Properties
	public int Count { get; }
	[EditorBrowsable]
	private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(List<TValue> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86990AC Offset: 0x86990AC VA: 0x86990AC
	|-OrderedDictionary.ValueCollection<object, object>..ctor
	|
	|-RVA: 0x86B087C Offset: 0x86B087C VA: 0x86B087C
	|-OrderedDictionary.ValueCollection<uint, object>..ctor
	|
	|-RVA: 0x86BFE94 Offset: 0x86BFE94 VA: 0x86BFE94
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(TValue[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86990E0 Offset: 0x86990E0 VA: 0x86990E0
	|-OrderedDictionary.ValueCollection<object, object>.CopyTo
	|
	|-RVA: 0x86B08B0 Offset: 0x86B08B0 VA: 0x86B08B0
	|-OrderedDictionary.ValueCollection<uint, object>.CopyTo
	|
	|-RVA: 0x86BFEC8 Offset: 0x86BFEC8 VA: 0x86BFEC8
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x869913C Offset: 0x869913C VA: 0x869913C
	|-OrderedDictionary.ValueCollection<object, object>.get_Count
	|
	|-RVA: 0x86B090C Offset: 0x86B090C VA: 0x86B090C
	|-OrderedDictionary.ValueCollection<uint, object>.get_Count
	|
	|-RVA: 0x86BFF64 Offset: 0x86BFF64 VA: 0x86BFF64
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public IEnumerator<TValue> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x869917C Offset: 0x869917C VA: 0x869917C
	|-OrderedDictionary.ValueCollection<object, object>.GetEnumerator
	|
	|-RVA: 0x86B094C Offset: 0x86B094C VA: 0x86B094C
	|-OrderedDictionary.ValueCollection<uint, object>.GetEnumerator
	|
	|-RVA: 0x86BFFE8 Offset: 0x86BFFE8 VA: 0x86BFFE8
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 8
	private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x869920C Offset: 0x869920C VA: 0x869920C
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x86B09DC Offset: 0x86B09DC VA: 0x86B09DC
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Contains
	|
	|-RVA: 0x86C0114 Offset: 0x86C0114 VA: 0x86C0114
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Contains
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699258 Offset: 0x8699258 VA: 0x8699258
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x86B0A28 Offset: 0x86B0A28 VA: 0x86B0A28
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Add
	|
	|-RVA: 0x86C02C8 Offset: 0x86C02C8 VA: 0x86C02C8
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Add
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.ICollection<TValue>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86992A4 Offset: 0x86992A4 VA: 0x86992A4
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x86B0A74 Offset: 0x86B0A74 VA: 0x86B0A74
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Clear
	|
	|-RVA: 0x86C0314 Offset: 0x86C0314 VA: 0x86C0314
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86992F0 Offset: 0x86992F0 VA: 0x86992F0
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x86B0AC0 Offset: 0x86B0AC0 VA: 0x86B0AC0
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	|
	|-RVA: 0x86C0360 Offset: 0x86C0360 VA: 0x86C0360
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.get_IsReadOnly
	*/

	[EditorBrowsable]
	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86992F8 Offset: 0x86992F8 VA: 0x86992F8
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x86B0AC8 Offset: 0x86B0AC8 VA: 0x86B0AC8
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.Generic.ICollection<TValue>.Remove
	|
	|-RVA: 0x86C0368 Offset: 0x86C0368 VA: 0x86C0368
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<TValue>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8699344 Offset: 0x8699344 VA: 0x8699344
	|-OrderedDictionary.ValueCollection<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86B0B14 Offset: 0x86B0B14 VA: 0x86B0B14
	|-OrderedDictionary.ValueCollection<uint, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x86C03B4 Offset: 0x86C03B4 VA: 0x86C03B4
	|-OrderedDictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__34<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable // TypeDefIndex: 41931
{

	// Fields
	private int <>1__state; // 0x0
	private KeyValuePair<TKey, TValue> <>2__current; // 0x0
	public OrderedDictionary<TKey, TValue> <>4__this; // 0x0
	private int <startVersion>5__2; // 0x0
	private int <index>5__3; // 0x0

	// Properties
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D228 Offset: 0x7B4D228 VA: 0x7B4D228
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>..ctor
	|
	|-RVA: 0x7B4D4C0 Offset: 0x7B4D4C0 VA: 0x7B4D4C0
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>..ctor
	|
	|-RVA: 0x7B4D758 Offset: 0x7B4D758 VA: 0x7B4D758
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D254 Offset: 0x7B4D254 VA: 0x7B4D254
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4D4EC Offset: 0x7B4D4EC VA: 0x7B4D4EC
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4D7D8 Offset: 0x7B4D7D8 VA: 0x7B4D7D8
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D258 Offset: 0x7B4D258 VA: 0x7B4D258
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>.MoveNext
	|
	|-RVA: 0x7B4D4F0 Offset: 0x7B4D4F0 VA: 0x7B4D4F0
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>.MoveNext
	|
	|-RVA: 0x7B4D7DC Offset: 0x7B4D7DC VA: 0x7B4D7DC
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D42C Offset: 0x7B4D42C VA: 0x7B4D42C
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	|
	|-RVA: 0x7B4D6C4 Offset: 0x7B4D6C4 VA: 0x7B4D6C4
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	|
	|-RVA: 0x7B4DFCC Offset: 0x7B4DFCC VA: 0x7B4DFCC
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D438 Offset: 0x7B4D438 VA: 0x7B4D438
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4D6D0 Offset: 0x7B4D6D0 VA: 0x7B4D6D0
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4E058 Offset: 0x7B4E058 VA: 0x7B4E058
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4D470 Offset: 0x7B4D470 VA: 0x7B4D470
	|-OrderedDictionary.<GetEnumerator>d__34<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4D708 Offset: 0x7B4D708 VA: 0x7B4D708
	|-OrderedDictionary.<GetEnumerator>d__34<uint, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4E090 Offset: 0x7B4E090 VA: 0x7B4E090
	|-OrderedDictionary.<GetEnumerator>d__34<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
