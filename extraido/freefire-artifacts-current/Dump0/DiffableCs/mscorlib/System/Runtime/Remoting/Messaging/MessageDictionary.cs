// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Messaging
[DefaultMember("Item")]
[Serializable]
internal class MessageDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 40706
{

	// Fields
	private IDictionary _internalProperties; // 0x10
	protected IMethodMessage _message; // 0x18
	private string[] _methodKeys; // 0x20
	private bool _ownProperties; // 0x28

	// Properties
	internal IDictionary InternalDictionary { get; }
	public string[] MethodKeys { set; }
	public bool IsFixedSize { get; }
	public bool IsReadOnly { get; }
	public object Item { get; set; }
	public ICollection Keys { get; }
	public ICollection Values { get; }
	public int Count { get; }
	public bool IsSynchronized { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x8A24AFC Offset: 0x8A24AFC VA: 0x8A24AFC
	public void .ctor(IMethodMessage message) { }

	// RVA: 0x8A20E7C Offset: 0x8A20E7C VA: 0x8A20E7C
	internal bool HasUserData() { }

	// RVA: 0x8A20FC8 Offset: 0x8A20FC8 VA: 0x8A20FC8
	internal IDictionary get_InternalDictionary() { }

	// RVA: 0x8A2799C Offset: 0x8A2799C VA: 0x8A2799C
	public void set_MethodKeys(string[] value) { }

	// RVA: 0x8A279A4 Offset: 0x8A279A4 VA: 0x8A279A4 Slot: 20
	protected virtual IDictionary AllocInternalProperties() { }

	// RVA: 0x8A2399C Offset: 0x8A2399C VA: 0x8A2399C
	public IDictionary GetInternalProperties() { }

	// RVA: 0x8A27A10 Offset: 0x8A27A10 VA: 0x8A27A10
	private bool IsOverridenKey(string key) { }

	// RVA: 0x8A27A9C Offset: 0x8A27A9C VA: 0x8A27A9C Slot: 12
	public bool get_IsFixedSize() { }

	// RVA: 0x8A27AA4 Offset: 0x8A27AA4 VA: 0x8A27AA4 Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x8A27AAC Offset: 0x8A27AAC VA: 0x8A27AAC Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x8A27C18 Offset: 0x8A27C18 VA: 0x8A27C18 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x8A24F34 Offset: 0x8A24F34 VA: 0x8A24F34 Slot: 21
	protected virtual object GetMethodProperty(string key) { }

	// RVA: 0x8A257B0 Offset: 0x8A257B0 VA: 0x8A257B0 Slot: 22
	protected virtual void SetMethodProperty(string key, object value) { }

	// RVA: 0x8A27DB0 Offset: 0x8A27DB0 VA: 0x8A27DB0 Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x8A28280 Offset: 0x8A28280 VA: 0x8A28280 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x8A27C1C Offset: 0x8A27C1C VA: 0x8A27C1C Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x8A28758 Offset: 0x8A28758 VA: 0x8A28758 Slot: 10
	public void Clear() { }

	// RVA: 0x8A28834 Offset: 0x8A28834 VA: 0x8A28834 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x8A2898C Offset: 0x8A2898C VA: 0x8A2898C Slot: 14
	public void Remove(object key) { }

	// RVA: 0x8A28B14 Offset: 0x8A28B14 VA: 0x8A28B14 Slot: 16
	public int get_Count() { }

	// RVA: 0x8A28C14 Offset: 0x8A28C14 VA: 0x8A28C14 Slot: 18
	public bool get_IsSynchronized() { }

	// RVA: 0x8A28C1C Offset: 0x8A28C1C VA: 0x8A28C1C Slot: 17
	public object get_SyncRoot() { }

	// RVA: 0x8A28C20 Offset: 0x8A28C20 VA: 0x8A28C20 Slot: 15
	public void CopyTo(Array array, int index) { }

	// RVA: 0x8A28CFC Offset: 0x8A28CFC VA: 0x8A28CFC Slot: 19
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8A28E7C Offset: 0x8A28E7C VA: 0x8A28E7C Slot: 13
	public IDictionaryEnumerator GetEnumerator() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator // TypeDefIndex: 40705
{

	// Fields
	private MessageDictionary _methodDictionary; // 0x10
	private IDictionaryEnumerator _hashtableEnum; // 0x18
	private int _posMethod; // 0x20

	// Properties
	public object Current { get; }
	public DictionaryEntry Entry { get; }
	public object Key { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x8A28D60 Offset: 0x8A28D60 VA: 0x8A28D60
	public void .ctor(MessageDictionary methodDictionary) { }

	// RVA: 0x8A28EE0 Offset: 0x8A28EE0 VA: 0x8A28EE0 Slot: 8
	public object get_Current() { }

	// RVA: 0x8A290E8 Offset: 0x8A290E8 VA: 0x8A290E8 Slot: 7
	public bool MoveNext() { }

	// RVA: 0x8A2933C Offset: 0x8A2933C VA: 0x8A2933C Slot: 9
	public void Reset() { }

	// RVA: 0x8A28F50 Offset: 0x8A28F50 VA: 0x8A28F50 Slot: 6
	public DictionaryEntry get_Entry() { }

	// RVA: 0x8A29414 Offset: 0x8A29414 VA: 0x8A29414 Slot: 4
	public object get_Key() { }

	// RVA: 0x8A29418 Offset: 0x8A29418 VA: 0x8A29418 Slot: 5
	public object get_Value() { }
}
