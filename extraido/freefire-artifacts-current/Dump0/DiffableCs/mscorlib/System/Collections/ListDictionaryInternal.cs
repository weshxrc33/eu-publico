// Dll : mscorlib.dll
// Namespace: System.Collections
[DefaultMember("Item")]
[Serializable]
internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable // TypeDefIndex: 41321
{

	// Fields
	private ListDictionaryInternal.DictionaryNode head; // 0x10
	private int version; // 0x18
	private int count; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public object Item { get; set; }
	public int Count { get; }
	public ICollection Keys { get; }
	public bool IsReadOnly { get; }
	public bool IsFixedSize { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x8B2BE94 Offset: 0x8B2BE94 VA: 0x8B2BE94
	public void .ctor() { }

	// RVA: 0x8B2BE9C Offset: 0x8B2BE9C VA: 0x8B2BE9C Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x8B2BF74 Offset: 0x8B2BF74 VA: 0x8B2BF74 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x8B2C10C Offset: 0x8B2C10C VA: 0x8B2C10C Slot: 16
	public int get_Count() { }

	// RVA: 0x8B2C114 Offset: 0x8B2C114 VA: 0x8B2C114 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x8B2C1D8 Offset: 0x8B2C1D8 VA: 0x8B2C1D8 Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x8B2C1E0 Offset: 0x8B2C1E0 VA: 0x8B2C1E0 Slot: 12
	public bool get_IsFixedSize() { }

	// RVA: 0x8B2C1E8 Offset: 0x8B2C1E8 VA: 0x8B2C1E8 Slot: 18
	public bool get_IsSynchronized() { }

	// RVA: 0x8B2C1F0 Offset: 0x8B2C1F0 VA: 0x8B2C1F0 Slot: 17
	public object get_SyncRoot() { }

	// RVA: 0x8B2C278 Offset: 0x8B2C278 VA: 0x8B2C278 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x8B2C2F0 Offset: 0x8B2C2F0 VA: 0x8B2C2F0 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x8B2C4C4 Offset: 0x8B2C4C4 VA: 0x8B2C4C4 Slot: 10
	public void Clear() { }

	// RVA: 0x8B2C500 Offset: 0x8B2C500 VA: 0x8B2C500 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x8B2C5D4 Offset: 0x8B2C5D4 VA: 0x8B2C5D4 Slot: 15
	public void CopyTo(Array array, int index) { }

	// RVA: 0x8B2C818 Offset: 0x8B2C818 VA: 0x8B2C818 Slot: 13
	public IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x8B2C910 Offset: 0x8B2C910 VA: 0x8B2C910 Slot: 19
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8B2C9AC Offset: 0x8B2C9AC VA: 0x8B2C9AC Slot: 14
	public void Remove(object key) { }
}

// Dll : mscorlib.dll
// Namespace: 
private class NodeEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 41317
{

	// Fields
	private ListDictionaryInternal list; // 0x10
	private ListDictionaryInternal.DictionaryNode current; // 0x18
	private int version; // 0x20
	private bool start; // 0x24

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x8B2C8B4 Offset: 0x8B2C8B4 VA: 0x8B2C8B4
	public void .ctor(ListDictionaryInternal list) { }

	// RVA: 0x8B2CAE4 Offset: 0x8B2CAE4 VA: 0x8B2CAE4 Slot: 8
	public object get_Current() { }

	// RVA: 0x8B2CB54 Offset: 0x8B2CB54 VA: 0x8B2CB54 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x8B2CBEC Offset: 0x8B2CBEC VA: 0x8B2CBEC Slot: 4
	public object get_Key() { }

	// RVA: 0x8B2CC50 Offset: 0x8B2CC50 VA: 0x8B2CC50 Slot: 5
	public object get_Value() { }

	// RVA: 0x8B2CCB4 Offset: 0x8B2CCB4 VA: 0x8B2CCB4 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x8B2CD94 Offset: 0x8B2CD94 VA: 0x8B2CD94 Slot: 9
	public void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class NodeKeyValueCollection : ICollection, IEnumerable // TypeDefIndex: 41319
{

	// Fields
	private ListDictionaryInternal list; // 0x10
	private bool isKeys; // 0x18

	// Properties
	private int System.Collections.ICollection.Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: 0x8B2C190 Offset: 0x8B2C190 VA: 0x8B2C190
	public void .ctor(ListDictionaryInternal list, bool isKeys) { }

	// RVA: 0x8B2CE20 Offset: 0x8B2CE20 VA: 0x8B2CE20 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x8B2D01C Offset: 0x8B2D01C VA: 0x8B2D01C Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x8B2D05C Offset: 0x8B2D05C VA: 0x8B2D05C Slot: 7
	private bool System.Collections.ICollection.get_IsSynchronized() { }

	// RVA: 0x8B2D064 Offset: 0x8B2D064 VA: 0x8B2D064 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x8B2D0F4 Offset: 0x8B2D0F4 VA: 0x8B2D0F4 Slot: 8
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class NodeKeyValueEnumerator : IEnumerator // TypeDefIndex: 41318
{

	// Fields
	private ListDictionaryInternal list; // 0x10
	private ListDictionaryInternal.DictionaryNode current; // 0x18
	private int version; // 0x20
	private bool isKeys; // 0x24
	private bool start; // 0x25

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8B2D19C Offset: 0x8B2D19C VA: 0x8B2D19C
	public void .ctor(ListDictionaryInternal list, bool isKeys) { }

	// RVA: 0x8B2D20C Offset: 0x8B2D20C VA: 0x8B2D20C Slot: 5
	public object get_Current() { }

	// RVA: 0x8B2D284 Offset: 0x8B2D284 VA: 0x8B2D284 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8B2D364 Offset: 0x8B2D364 VA: 0x8B2D364 Slot: 6
	public void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class DictionaryNode // TypeDefIndex: 41320
{

	// Fields
	public object key; // 0x10
	public object value; // 0x18
	public ListDictionaryInternal.DictionaryNode next; // 0x20

	// Methods

	// RVA: 0x8B2C104 Offset: 0x8B2C104 VA: 0x8B2C104
	public void .ctor() { }
}
