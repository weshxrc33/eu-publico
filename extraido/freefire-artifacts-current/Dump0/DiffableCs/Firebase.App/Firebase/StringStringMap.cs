// Dll : Firebase.App.dll
// Namespace: Firebase
[DefaultMember("Item")]
internal class StringStringMap : IDisposable, IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable // TypeDefIndex: 44189
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public string Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	public ICollection<string> Keys { get; }
	public ICollection<string> Values { get; }

	// Methods

	// RVA: 0x7820CF8 Offset: 0x7820CF8 VA: 0x7820CF8
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7820D64 Offset: 0x7820D64 VA: 0x7820D64
	internal static HandleRef getCPtr(StringStringMap obj) { }

	// RVA: 0x7820DAC Offset: 0x7820DAC VA: 0x7820DAC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7820E5C Offset: 0x7820E5C VA: 0x7820E5C Slot: 4
	public void Dispose() { }

	// RVA: 0x7820EF8 Offset: 0x7820EF8 VA: 0x7820EF8 Slot: 22
	public virtual void Dispose(bool disposing) { }

	// RVA: 0x78210D0 Offset: 0x78210D0 VA: 0x78210D0 Slot: 5
	public string get_Item(string key) { }

	// RVA: 0x7821250 Offset: 0x7821250 VA: 0x7821250 Slot: 6
	public void set_Item(string key, string value) { }

	// RVA: 0x78213DC Offset: 0x78213DC VA: 0x78213DC Slot: 12
	public bool TryGetValue(string key, out string value) { }

	// RVA: 0x78215AC Offset: 0x78215AC VA: 0x78215AC Slot: 13
	public int get_Count() { }

	// RVA: 0x7821730 Offset: 0x7821730 VA: 0x7821730 Slot: 14
	public bool get_IsReadOnly() { }

	// RVA: 0x7821738 Offset: 0x7821738 VA: 0x7821738 Slot: 7
	public ICollection<string> get_Keys() { }

	// RVA: 0x7821D18 Offset: 0x7821D18 VA: 0x7821D18 Slot: 8
	public ICollection<string> get_Values() { }

	// RVA: 0x78222E0 Offset: 0x78222E0 VA: 0x78222E0 Slot: 15
	public void Add(KeyValuePair<string, string> item) { }

	// RVA: 0x78224D0 Offset: 0x78224D0 VA: 0x78224D0 Slot: 19
	public bool Remove(KeyValuePair<string, string> item) { }

	// RVA: 0x782257C Offset: 0x782257C VA: 0x782257C Slot: 17
	public bool Contains(KeyValuePair<string, string> item) { }

	// RVA: 0x782275C Offset: 0x782275C VA: 0x782275C Slot: 18
	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) { }

	// RVA: 0x7822B24 Offset: 0x7822B24 VA: 0x7822B24 Slot: 20
	private IEnumerator<KeyValuePair<string, string>> global::System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

	// RVA: 0x7822C70 Offset: 0x7822C70 VA: 0x7822C70 Slot: 21
	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x7821FC4 Offset: 0x7821FC4 VA: 0x7821FC4
	public StringStringMap.StringStringMapEnumerator GetEnumerator() { }

	// RVA: 0x7822CD4 Offset: 0x7822CD4 VA: 0x7822CD4
	public void .ctor() { }

	// RVA: 0x78215B0 Offset: 0x78215B0 VA: 0x78215B0
	private uint size() { }

	// RVA: 0x7822E6C Offset: 0x7822E6C VA: 0x7822E6C Slot: 16
	public void Clear() { }

	// RVA: 0x78210D4 Offset: 0x78210D4 VA: 0x78210D4
	private string getitem(string key) { }

	// RVA: 0x7821254 Offset: 0x7821254 VA: 0x7821254
	private void setitem(string key, string x) { }

	// RVA: 0x782143C Offset: 0x782143C VA: 0x782143C Slot: 9
	public bool ContainsKey(string key) { }

	// RVA: 0x7822348 Offset: 0x7822348 VA: 0x7822348 Slot: 10
	public void Add(string key, string value) { }

	// RVA: 0x78225EC Offset: 0x78225EC VA: 0x78225EC Slot: 11
	public bool Remove(string key) { }

	// RVA: 0x78218B0 Offset: 0x78218B0 VA: 0x78218B0
	private IntPtr create_iterator_begin() { }

	// RVA: 0x7821A30 Offset: 0x7821A30 VA: 0x7821A30
	private string get_next_key(IntPtr swigiterator) { }

	// RVA: 0x7821B98 Offset: 0x7821B98 VA: 0x7821B98
	private void destroy_iterator(IntPtr swigiterator) { }
}

// Dll : Firebase.App.dll
// Namespace: 
public sealed class StringStringMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<string, string>>, IDisposable // TypeDefIndex: 44188
{

	// Fields
	private StringStringMap collectionRef; // 0x10
	private IList<string> keyCollection; // 0x18
	private int currentIndex; // 0x20
	private object currentObject; // 0x28
	private int currentSize; // 0x30

	// Properties
	public KeyValuePair<string, string> Current { get; }
	private object global::System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x7822B88 Offset: 0x7822B88 VA: 0x7822B88
	public void .ctor(StringStringMap collection) { }

	// RVA: 0x7822028 Offset: 0x7822028 VA: 0x7822028 Slot: 7
	public KeyValuePair<string, string> get_Current() { }

	// RVA: 0x78231DC Offset: 0x78231DC VA: 0x78231DC Slot: 5
	private object global::System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x782213C Offset: 0x782213C VA: 0x782213C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x782324C Offset: 0x782324C VA: 0x782324C Slot: 6
	public void Reset() { }

	// RVA: 0x78232E8 Offset: 0x78232E8 VA: 0x78232E8 Slot: 8
	public void Dispose() { }
}
