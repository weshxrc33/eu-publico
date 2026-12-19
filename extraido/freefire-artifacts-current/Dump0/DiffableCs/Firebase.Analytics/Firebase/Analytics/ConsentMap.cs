// Dll : Firebase.Analytics.dll
// Namespace: Firebase.Analytics
[DefaultMember("Item")]
internal class ConsentMap : IDisposable, IDictionary<ConsentType, ConsentStatus>, ICollection<KeyValuePair<ConsentType, ConsentStatus>>, IEnumerable<KeyValuePair<ConsentType, ConsentStatus>>, IEnumerable // TypeDefIndex: 44460
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public ConsentStatus Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	public ICollection<ConsentType> Keys { get; }
	public ICollection<ConsentStatus> Values { get; }

	// Methods

	// RVA: 0x781A068 Offset: 0x781A068 VA: 0x781A068
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x781A0D4 Offset: 0x781A0D4 VA: 0x781A0D4
	internal static HandleRef getCPtr(ConsentMap obj) { }

	// RVA: 0x781A11C Offset: 0x781A11C VA: 0x781A11C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x781A1CC Offset: 0x781A1CC VA: 0x781A1CC Slot: 4
	public void Dispose() { }

	// RVA: 0x781A268 Offset: 0x781A268 VA: 0x781A268 Slot: 22
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x781A440 Offset: 0x781A440 VA: 0x781A440 Slot: 5
	public ConsentStatus get_Item(ConsentType key) { }

	// RVA: 0x781A520 Offset: 0x781A520 VA: 0x781A520 Slot: 6
	public void set_Item(ConsentType key, ConsentStatus value) { }

	// RVA: 0x781A608 Offset: 0x781A608 VA: 0x781A608 Slot: 12
	public bool TryGetValue(ConsentType key, out ConsentStatus value) { }

	// RVA: 0x781A750 Offset: 0x781A750 VA: 0x781A750 Slot: 13
	public int get_Count() { }

	// RVA: 0x781A864 Offset: 0x781A864 VA: 0x781A864 Slot: 14
	public bool get_IsReadOnly() { }

	// RVA: 0x781A86C Offset: 0x781A86C VA: 0x781A86C Slot: 7
	public ICollection<ConsentType> get_Keys() { }

	// RVA: 0x781ACE0 Offset: 0x781ACE0 VA: 0x781ACE0 Slot: 8
	public ICollection<ConsentStatus> get_Values() { }

	// RVA: 0x781B2A8 Offset: 0x781B2A8 VA: 0x781B2A8 Slot: 15
	public void Add(KeyValuePair<ConsentType, ConsentStatus> item) { }

	// RVA: 0x781B3F0 Offset: 0x781B3F0 VA: 0x781B3F0 Slot: 19
	public bool Remove(KeyValuePair<ConsentType, ConsentStatus> item) { }

	// RVA: 0x781B4BC Offset: 0x781B4BC VA: 0x781B4BC Slot: 17
	public bool Contains(KeyValuePair<ConsentType, ConsentStatus> item) { }

	// RVA: 0x781B60C Offset: 0x781B60C VA: 0x781B60C Slot: 18
	public void CopyTo(KeyValuePair<ConsentType, ConsentStatus>[] array, int arrayIndex) { }

	// RVA: 0x781B9D4 Offset: 0x781B9D4 VA: 0x781B9D4 Slot: 20
	private IEnumerator<KeyValuePair<ConsentType, ConsentStatus>> global::System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Firebase.Analytics.ConsentType,Firebase.Analytics.ConsentStatus>>.GetEnumerator() { }

	// RVA: 0x781BB20 Offset: 0x781BB20 VA: 0x781BB20 Slot: 21
	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x781AF8C Offset: 0x781AF8C VA: 0x781AF8C
	public ConsentMap.ConsentMapEnumerator GetEnumerator() { }

	// RVA: 0x781BB84 Offset: 0x781BB84 VA: 0x781BB84
	public void .ctor() { }

	// RVA: 0x781A754 Offset: 0x781A754 VA: 0x781A754
	private uint size() { }

	// RVA: 0x781BCA0 Offset: 0x781BCA0 VA: 0x781BCA0 Slot: 16
	public void Clear() { }

	// RVA: 0x781A444 Offset: 0x781A444 VA: 0x781A444
	private ConsentStatus getitem(ConsentType key) { }

	// RVA: 0x781A524 Offset: 0x781A524 VA: 0x781A524
	private void setitem(ConsentType key, ConsentStatus x) { }

	// RVA: 0x781A670 Offset: 0x781A670 VA: 0x781A670 Slot: 9
	public bool ContainsKey(ConsentType key) { }

	// RVA: 0x781B30C Offset: 0x781B30C VA: 0x781B30C Slot: 10
	public void Add(ConsentType key, ConsentStatus value) { }

	// RVA: 0x781B52C Offset: 0x781B52C VA: 0x781B52C Slot: 11
	public bool Remove(ConsentType key) { }

	// RVA: 0x781A9E4 Offset: 0x781A9E4 VA: 0x781A9E4
	private IntPtr create_iterator_begin() { }

	// RVA: 0x781AAF4 Offset: 0x781AAF4 VA: 0x781AAF4
	private ConsentType get_next_key(IntPtr swigiterator) { }

	// RVA: 0x781ABD0 Offset: 0x781ABD0 VA: 0x781ABD0
	private void destroy_iterator(IntPtr swigiterator) { }
}

// Dll : Firebase.Analytics.dll
// Namespace: 
public sealed class ConsentMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<ConsentType, ConsentStatus>>, IDisposable // TypeDefIndex: 44459
{

	// Fields
	private ConsentMap collectionRef; // 0x10
	private IList<ConsentType> keyCollection; // 0x18
	private int currentIndex; // 0x20
	private object currentObject; // 0x28
	private int currentSize; // 0x30

	// Properties
	public KeyValuePair<ConsentType, ConsentStatus> Current { get; }
	private object global::System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x781BA38 Offset: 0x781BA38 VA: 0x781BA38
	public void .ctor(ConsentMap collection) { }

	// RVA: 0x781AFF0 Offset: 0x781AFF0 VA: 0x781AFF0 Slot: 7
	public KeyValuePair<ConsentType, ConsentStatus> get_Current() { }

	// RVA: 0x781BE40 Offset: 0x781BE40 VA: 0x781BE40 Slot: 5
	private object global::System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x781B104 Offset: 0x781B104 VA: 0x781B104 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x781BEB0 Offset: 0x781BEB0 VA: 0x781BEB0 Slot: 6
	public void Reset() { }

	// RVA: 0x781BF4C Offset: 0x781BF4C VA: 0x781BF4C Slot: 8
	public void Dispose() { }
}
