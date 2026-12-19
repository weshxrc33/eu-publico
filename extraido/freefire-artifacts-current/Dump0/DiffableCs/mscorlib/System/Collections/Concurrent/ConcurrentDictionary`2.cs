// Dll : mscorlib.dll
// Namespace: System.Collections.Concurrent
[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
[DebuggerTypeProxy]
[Serializable]
public class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>> // TypeDefIndex: 41345
{

	// Fields
	private ConcurrentDictionary.Tables<TKey, TValue> _tables; // 0x0
	private IEqualityComparer<TKey> _comparer; // 0x0
	private readonly bool _growLockArray; // 0x0
	private int _budget; // 0x0
	private KeyValuePair<TKey, TValue>[] _serializationArray; // 0x0
	private int _serializationConcurrencyLevel; // 0x0
	private int _serializationCapacity; // 0x0
	private static readonly bool s_isValueWriteAtomic; // 0x0

	// Properties
	public TValue Item { get; set; }
	public int Count { get; }
	public ICollection<TKey> Keys { get; }
	public ICollection<TValue> Values { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; }
	private bool System.Collections.IDictionary.IsFixedSize { get; }
	private bool System.Collections.IDictionary.IsReadOnly { get; }
	private ICollection System.Collections.IDictionary.Keys { get; }
	private ICollection System.Collections.IDictionary.Values { get; }
	private object System.Collections.IDictionary.Item { get; set; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	private static int DefaultConcurrencyLevel { get; }

	// Methods

	// RVA: -1 Offset: -1
	private static bool IsValueWriteAtomic() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871E624 Offset: 0x871E624 VA: 0x871E624
	|-ConcurrentDictionary<object, object>.IsValueWriteAtomic
	|
	|-RVA: 0x8724C84 Offset: 0x8724C84 VA: 0x8724C84
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IsValueWriteAtomic
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871E798 Offset: 0x871E798 VA: 0x871E798
	|-ConcurrentDictionary<object, object>..ctor
	|
	|-RVA: 0x8724DF8 Offset: 0x8724DF8 VA: 0x8724DF8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871E8D0 Offset: 0x871E8D0 VA: 0x871E8D0
	|-ConcurrentDictionary<object, object>..ctor
	|
	|-RVA: 0x8724F40 Offset: 0x8724F40 VA: 0x8724F40
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private void InitializeFromCollection(IEnumerable<KeyValuePair<TKey, TValue>> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871EA14 Offset: 0x871EA14 VA: 0x871EA14
	|-ConcurrentDictionary<object, object>.InitializeFromCollection
	|
	|-RVA: 0x872508C Offset: 0x872508C VA: 0x872508C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.InitializeFromCollection
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871EFD4 Offset: 0x871EFD4 VA: 0x871EFD4
	|-ConcurrentDictionary<object, object>..ctor
	|
	|-RVA: 0x8725A80 Offset: 0x8725A80 VA: 0x8725A80
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool TryAdd(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871F310 Offset: 0x871F310 VA: 0x871F310
	|-ConcurrentDictionary<object, object>.TryAdd
	|
	|-RVA: 0x8725E24 Offset: 0x8725E24 VA: 0x8725E24
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool ContainsKey(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871F4F4 Offset: 0x871F4F4 VA: 0x871F4F4
	|-ConcurrentDictionary<object, object>.ContainsKey
	|
	|-RVA: 0x8726334 Offset: 0x8726334 VA: 0x8726334
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public bool TryRemove(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871F5E0 Offset: 0x871F5E0 VA: 0x871F5E0
	|-ConcurrentDictionary<object, object>.TryRemove
	|
	|-RVA: 0x8726640 Offset: 0x8726640 VA: 0x8726640
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryRemove
	*/

	// RVA: -1 Offset: -1
	private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871F6D8 Offset: 0x871F6D8 VA: 0x871F6D8
	|-ConcurrentDictionary<object, object>.TryRemoveInternal
	|
	|-RVA: 0x8726990 Offset: 0x8726990 VA: 0x8726990
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryRemoveInternal
	*/

	// RVA: -1 Offset: -1 Slot: 36
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871FC90 Offset: 0x871FC90 VA: 0x871FC90
	|-ConcurrentDictionary<object, object>.TryGetValue
	|
	|-RVA: 0x87274C4 Offset: 0x87274C4 VA: 0x87274C4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	private bool TryGetValueInternal(TKey key, int hashcode, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x871FE58 Offset: 0x871FE58 VA: 0x871FE58
	|-ConcurrentDictionary<object, object>.TryGetValueInternal
	|
	|-RVA: 0x8727920 Offset: 0x8727920 VA: 0x8727920
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValueInternal
	*/

	// RVA: -1 Offset: -1 Slot: 27
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87200A4 Offset: 0x87200A4 VA: 0x87200A4
	|-ConcurrentDictionary<object, object>.Clear
	|
	|-RVA: 0x8727E78 Offset: 0x8727E78 VA: 0x8727E78
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87203F8 Offset: 0x87203F8 VA: 0x87203F8
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	|
	|-RVA: 0x87282A4 Offset: 0x87282A4 VA: 0x87282A4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public KeyValuePair<TKey, TValue>[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8720690 Offset: 0x8720690 VA: 0x8720690
	|-ConcurrentDictionary<object, object>.ToArray
	|
	|-RVA: 0x872863C Offset: 0x872863C VA: 0x872863C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToArray
	*/

	// RVA: -1 Offset: -1
	private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87208B8 Offset: 0x87208B8 VA: 0x87208B8
	|-ConcurrentDictionary<object, object>.CopyToPairs
	|
	|-RVA: 0x872897C Offset: 0x872897C VA: 0x872897C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyToPairs
	*/

	// RVA: -1 Offset: -1
	private void CopyToEntries(DictionaryEntry[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8720A0C Offset: 0x8720A0C VA: 0x8720A0C
	|-ConcurrentDictionary<object, object>.CopyToEntries
	|
	|-RVA: 0x8728DA0 Offset: 0x8728DA0 VA: 0x8728DA0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyToEntries
	*/

	// RVA: -1 Offset: -1
	private void CopyToObjects(object[] array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8720B14 Offset: 0x8720B14 VA: 0x8720B14
	|-ConcurrentDictionary<object, object>.CopyToObjects
	|
	|-RVA: 0x872904C Offset: 0x872904C VA: 0x872904C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyToObjects
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1 Slot: 19
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8720CF0 Offset: 0x8720CF0 VA: 0x8720CF0
	|-ConcurrentDictionary<object, object>.GetEnumerator
	|
	|-RVA: 0x872943C Offset: 0x872943C VA: 0x872943C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private bool TryAddInternal(TKey key, int hashcode, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8720DC8 Offset: 0x8720DC8 VA: 0x8720DC8
	|-ConcurrentDictionary<object, object>.TryAddInternal
	|
	|-RVA: 0x8729570 Offset: 0x8729570 VA: 0x8729570
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAddInternal
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public TValue get_Item(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87215F8 Offset: 0x87215F8 VA: 0x87215F8
	|-ConcurrentDictionary<object, object>.get_Item
	|
	|-RVA: 0x872A604 Offset: 0x872A604 VA: 0x872A604
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87216F4 Offset: 0x87216F4 VA: 0x87216F4
	|-ConcurrentDictionary<object, object>.set_Item
	|
	|-RVA: 0x872A918 Offset: 0x872A918 VA: 0x872A918
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1
	private static void ThrowKeyNotFoundException(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87218D8 Offset: 0x87218D8 VA: 0x87218D8
	|-ConcurrentDictionary<object, object>.ThrowKeyNotFoundException
	|
	|-RVA: 0x872AE24 Offset: 0x872AE24 VA: 0x872AE24
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ThrowKeyNotFoundException
	*/

	// RVA: -1 Offset: -1
	private static void ThrowKeyNullException() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x872194C Offset: 0x872194C VA: 0x872194C
	|-ConcurrentDictionary<object, object>.ThrowKeyNullException
	|
	|-RVA: 0x872AE98 Offset: 0x872AE98 VA: 0x872AE98
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ThrowKeyNullException
	*/

	// RVA: -1 Offset: -1 Slot: 37
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721998 Offset: 0x8721998 VA: 0x8721998
	|-ConcurrentDictionary<object, object>.get_Count
	|
	|-RVA: 0x872AEE4 Offset: 0x872AEE4 VA: 0x872AEE4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	private int GetCountInternal() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721A78 Offset: 0x8721A78 VA: 0x8721A78
	|-ConcurrentDictionary<object, object>.GetCountInternal
	|
	|-RVA: 0x872B0D8 Offset: 0x872B0D8 VA: 0x872B0D8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetCountInternal
	*/

	// RVA: -1 Offset: -1
	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721B14 Offset: 0x8721B14 VA: 0x8721B14
	|-ConcurrentDictionary<object, object>.GetOrAdd
	|
	|-RVA: 0x872B174 Offset: 0x872B174 VA: 0x872B174
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetOrAdd
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721DA0 Offset: 0x8721DA0 VA: 0x8721DA0
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Add
	|
	|-RVA: 0x872B880 Offset: 0x872B880 VA: 0x872B880
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721E40 Offset: 0x8721E40 VA: 0x8721E40
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.IDictionary<TKey,TValue>.Remove
	|
	|-RVA: 0x872BAF8 Offset: 0x872BAF8 VA: 0x872BAF8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IDictionary<TKey,TValue>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public ICollection<TKey> get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721E9C Offset: 0x8721E9C VA: 0x8721E9C
	|-ConcurrentDictionary<object, object>.get_Keys
	|
	|-RVA: 0x872BCC8 Offset: 0x872BCC8 VA: 0x872BCC8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public ICollection<TValue> get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721EDC Offset: 0x8721EDC VA: 0x8721EDC
	|-ConcurrentDictionary<object, object>.get_Values
	|
	|-RVA: 0x872BD44 Offset: 0x872BD44 VA: 0x872BD44
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 14
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8721F1C Offset: 0x8721F1C VA: 0x8721F1C
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	|
	|-RVA: 0x872BDC0 Offset: 0x872BDC0 VA: 0x872BDC0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x872205C Offset: 0x872205C VA: 0x872205C
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	|
	|-RVA: 0x872C0A0 Offset: 0x872C0A0 VA: 0x872C0A0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722178 Offset: 0x8722178 VA: 0x8722178
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	|
	|-RVA: 0x872C42C Offset: 0x872C42C VA: 0x872C42C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722180 Offset: 0x8722180 VA: 0x8722180
	|-ConcurrentDictionary<object, object>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	|
	|-RVA: 0x872C434 Offset: 0x872C434 VA: 0x872C434
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 20
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87222A0 Offset: 0x87222A0 VA: 0x87222A0
	|-ConcurrentDictionary<object, object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x872C7B4 Offset: 0x872C7B4 VA: 0x872C7B4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 26
	private void System.Collections.IDictionary.Add(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87222E0 Offset: 0x87222E0 VA: 0x87222E0
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Add
	|
	|-RVA: 0x872C830 Offset: 0x872C830 VA: 0x872C830
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Add
	*/

	// RVA: -1 Offset: -1 Slot: 25
	private bool System.Collections.IDictionary.Contains(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722660 Offset: 0x8722660 VA: 0x8722660
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Contains
	|
	|-RVA: 0x872CD0C Offset: 0x872CD0C VA: 0x872CD0C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 30
	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x872281C Offset: 0x872281C VA: 0x872281C
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.GetEnumerator
	|
	|-RVA: 0x872CFD4 Offset: 0x872CFD4 VA: 0x872CFD4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 29
	private bool System.Collections.IDictionary.get_IsFixedSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722918 Offset: 0x8722918 VA: 0x8722918
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_IsFixedSize
	|
	|-RVA: 0x872D0B0 Offset: 0x872D0B0 VA: 0x872D0B0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsFixedSize
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private bool System.Collections.IDictionary.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722920 Offset: 0x8722920 VA: 0x8722920
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_IsReadOnly
	|
	|-RVA: 0x872D0B8 Offset: 0x872D0B8 VA: 0x872D0B8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 23
	private ICollection System.Collections.IDictionary.get_Keys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722928 Offset: 0x8722928 VA: 0x8722928
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Keys
	|
	|-RVA: 0x872D0C0 Offset: 0x872D0C0 VA: 0x872D0C0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Keys
	*/

	// RVA: -1 Offset: -1 Slot: 31
	private void System.Collections.IDictionary.Remove(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722968 Offset: 0x8722968 VA: 0x8722968
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.Remove
	|
	|-RVA: 0x872D13C Offset: 0x872D13C VA: 0x872D13C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 24
	private ICollection System.Collections.IDictionary.get_Values() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722B3C Offset: 0x8722B3C VA: 0x8722B3C
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Values
	|
	|-RVA: 0x872D430 Offset: 0x872D430 VA: 0x872D430
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Values
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private object System.Collections.IDictionary.get_Item(object key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722B7C Offset: 0x8722B7C VA: 0x8722B7C
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.get_Item
	|
	|-RVA: 0x872D4AC Offset: 0x872D4AC VA: 0x872D4AC
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 22
	private void System.Collections.IDictionary.set_Item(object key, object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8722D5C Offset: 0x8722D5C VA: 0x8722D5C
	|-ConcurrentDictionary<object, object>.System.Collections.IDictionary.set_Item
	|
	|-RVA: 0x872D800 Offset: 0x872D800 VA: 0x872D800
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IDictionary.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 32
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723048 Offset: 0x8723048 VA: 0x8723048
	|-ConcurrentDictionary<object, object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x872DC14 Offset: 0x872DC14 VA: 0x872DC14
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 35
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x872344C Offset: 0x872344C VA: 0x872344C
	|-ConcurrentDictionary<object, object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x872E164 Offset: 0x872E164 VA: 0x872E164
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 34
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723454 Offset: 0x8723454 VA: 0x8723454
	|-ConcurrentDictionary<object, object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x872E16C Offset: 0x872E16C VA: 0x872E16C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	private void GrowTable(ConcurrentDictionary.Tables<TKey, TValue> tables) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87234A0 Offset: 0x87234A0 VA: 0x87234A0
	|-ConcurrentDictionary<object, object>.GrowTable
	|
	|-RVA: 0x872E1B8 Offset: 0x872E1B8 VA: 0x872E1B8
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GrowTable
	*/

	// RVA: -1 Offset: -1
	private static int GetBucket(int hashcode, int bucketCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723D54 Offset: 0x8723D54 VA: 0x8723D54
	|-ConcurrentDictionary<object, object>.GetBucket
	|
	|-RVA: 0x872EF80 Offset: 0x872EF80 VA: 0x872EF80
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetBucket
	*/

	// RVA: -1 Offset: -1
	private static void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount, int lockCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723D64 Offset: 0x8723D64 VA: 0x8723D64
	|-ConcurrentDictionary<object, object>.GetBucketAndLockNo
	|
	|-RVA: 0x872EF90 Offset: 0x872EF90 VA: 0x872EF90
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetBucketAndLockNo
	*/

	// RVA: -1 Offset: -1
	private static int get_DefaultConcurrencyLevel() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723D84 Offset: 0x8723D84 VA: 0x8723D84
	|-ConcurrentDictionary<object, object>.get_DefaultConcurrencyLevel
	|
	|-RVA: 0x872EFB0 Offset: 0x872EFB0 VA: 0x872EFB0
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_DefaultConcurrencyLevel
	*/

	// RVA: -1 Offset: -1
	private void AcquireAllLocks(ref int locksAcquired) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723DF4 Offset: 0x8723DF4 VA: 0x8723DF4
	|-ConcurrentDictionary<object, object>.AcquireAllLocks
	|
	|-RVA: 0x872F020 Offset: 0x872F020 VA: 0x872F020
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AcquireAllLocks
	*/

	// RVA: -1 Offset: -1
	private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8723F4C Offset: 0x8723F4C VA: 0x8723F4C
	|-ConcurrentDictionary<object, object>.AcquireLocks
	|
	|-RVA: 0x872F1EC Offset: 0x872F1EC VA: 0x872F1EC
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AcquireLocks
	*/

	// RVA: -1 Offset: -1
	private void ReleaseLocks(int fromInclusive, int toExclusive) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87240B4 Offset: 0x87240B4 VA: 0x87240B4
	|-ConcurrentDictionary<object, object>.ReleaseLocks
	|
	|-RVA: 0x872F354 Offset: 0x872F354 VA: 0x872F354
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ReleaseLocks
	*/

	// RVA: -1 Offset: -1
	private ReadOnlyCollection<TKey> GetKeys() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8724144 Offset: 0x8724144 VA: 0x8724144
	|-ConcurrentDictionary<object, object>.GetKeys
	|
	|-RVA: 0x872F3E4 Offset: 0x872F3E4 VA: 0x872F3E4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetKeys
	*/

	// RVA: -1 Offset: -1
	private ReadOnlyCollection<TValue> GetValues() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87244F0 Offset: 0x87244F0 VA: 0x87244F0
	|-ConcurrentDictionary<object, object>.GetValues
	|
	|-RVA: 0x872FA40 Offset: 0x872FA40 VA: 0x872FA40
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetValues
	*/

	[OnSerializing]
	// RVA: -1 Offset: -1
	private void OnSerializing(StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x872489C Offset: 0x872489C VA: 0x872489C
	|-ConcurrentDictionary<object, object>.OnSerializing
	|
	|-RVA: 0x87300A4 Offset: 0x87300A4 VA: 0x87300A4
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.OnSerializing
	*/

	[OnSerialized]
	// RVA: -1 Offset: -1
	private void OnSerialized(StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8724928 Offset: 0x8724928 VA: 0x8724928
	|-ConcurrentDictionary<object, object>.OnSerialized
	|
	|-RVA: 0x873015C Offset: 0x873015C VA: 0x873015C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.OnSerialized
	*/

	[OnDeserialized]
	// RVA: -1 Offset: -1
	private void OnDeserialized(StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8724934 Offset: 0x8724934 VA: 0x8724934
	|-ConcurrentDictionary<object, object>.OnDeserialized
	|
	|-RVA: 0x8730168 Offset: 0x8730168 VA: 0x8730168
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.OnDeserialized
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8724B9C Offset: 0x8724B9C VA: 0x8724B9C
	|-ConcurrentDictionary<object, object>..cctor
	|
	|-RVA: 0x873042C Offset: 0x873042C VA: 0x873042C
	|-ConcurrentDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..cctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Tables<TKey, TValue> // TypeDefIndex: 41341
{

	// Fields
	internal readonly ConcurrentDictionary.Node<TKey, TValue>[] _buckets; // 0x0
	internal readonly object[] _locks; // 0x0
	internal int[] _countPerLock; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ConcurrentDictionary.Node<TKey, TValue>[] buckets, object[] locks, int[] countPerLock) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860BD78 Offset: 0x860BD78 VA: 0x860BD78
	|-ConcurrentDictionary.Tables<object, object>..ctor
	|
	|-RVA: 0x860BDE0 Offset: 0x860BDE0 VA: 0x860BDE0
	|-ConcurrentDictionary.Tables<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class Node<TKey, TValue> // TypeDefIndex: 41342
{

	// Fields
	internal readonly TKey _key; // 0x0
	internal TValue _value; // 0x0
	internal ConcurrentDictionary.Node<TKey, TValue> _next; // 0x0
	internal readonly int _hashcode; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(TKey key, TValue value, int hashcode, ConcurrentDictionary.Node<TKey, TValue> next) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8452A0C Offset: 0x8452A0C VA: 0x8452A0C
	|-ConcurrentDictionary.Node<object, object>..ctor
	|
	|-RVA: 0x8452A88 Offset: 0x8452A88 VA: 0x8452A88
	|-ConcurrentDictionary.Node<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private sealed class DictionaryEnumerator<TKey, TValue> : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 41343
{

	// Fields
	private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator; // 0x0

	// Properties
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }
	public object Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ConcurrentDictionary<TKey, TValue> dictionary) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E168 Offset: 0x873E168 VA: 0x873E168
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>..ctor
	|
	|-RVA: 0x873E830 Offset: 0x873E830 VA: 0x873E830
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public DictionaryEntry get_Entry() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E1D4 Offset: 0x873E1D4 VA: 0x873E1D4
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Entry
	|
	|-RVA: 0x873E8C8 Offset: 0x873E8C8 VA: 0x873E8C8
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Entry
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public object get_Key() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E3EC Offset: 0x873E3EC VA: 0x873E3EC
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Key
	|
	|-RVA: 0x873ED08 Offset: 0x873ED08 VA: 0x873ED08
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Key
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public object get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E4FC Offset: 0x873E4FC VA: 0x873E4FC
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Value
	|
	|-RVA: 0x873EF64 Offset: 0x873EF64 VA: 0x873EF64
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Value
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public object get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E608 Offset: 0x873E608 VA: 0x873E608
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.get_Current
	|
	|-RVA: 0x873F1C0 Offset: 0x873F1C0 VA: 0x873F1C0
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E694 Offset: 0x873E694 VA: 0x873E694
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.MoveNext
	|
	|-RVA: 0x873F280 Offset: 0x873F280 VA: 0x873F280
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873E760 Offset: 0x873E760 VA: 0x873E760
	|-ConcurrentDictionary.DictionaryEnumerator<object, object>.Reset
	|
	|-RVA: 0x873F34C Offset: 0x873F34C VA: 0x873F34C
	|-ConcurrentDictionary.DictionaryEnumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Reset
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__35<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator // TypeDefIndex: 41344
{

	// Fields
	private int <>1__state; // 0x0
	private KeyValuePair<TKey, TValue> <>2__current; // 0x0
	public ConcurrentDictionary<TKey, TValue> <>4__this; // 0x0
	private ConcurrentDictionary.Node<TKey, TValue>[] <buckets>5__2; // 0x0
	private int <i>5__3; // 0x0
	private ConcurrentDictionary.Node<TKey, TValue> <current>5__4; // 0x0

	// Properties
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E194 Offset: 0x7B4E194 VA: 0x7B4E194
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>..ctor
	|
	|-RVA: 0x7B4E3D0 Offset: 0x7B4E3D0 VA: 0x7B4E3D0
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E1C0 Offset: 0x7B4E1C0 VA: 0x7B4E1C0
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4E450 Offset: 0x7B4E450 VA: 0x7B4E450
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E1C4 Offset: 0x7B4E1C4 VA: 0x7B4E1C4
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>.MoveNext
	|
	|-RVA: 0x7B4E454 Offset: 0x7B4E454 VA: 0x7B4E454
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E33C Offset: 0x7B4E33C VA: 0x7B4E33C
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	|
	|-RVA: 0x7B4ECE4 Offset: 0x7B4ECE4 VA: 0x7B4ECE4
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E348 Offset: 0x7B4E348 VA: 0x7B4E348
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4ED70 Offset: 0x7B4ED70 VA: 0x7B4ED70
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4E380 Offset: 0x7B4E380 VA: 0x7B4E380
	|-ConcurrentDictionary.<GetEnumerator>d__35<object, object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4EDA8 Offset: 0x7B4EDA8 VA: 0x7B4EDA8
	|-ConcurrentDictionary.<GetEnumerator>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
