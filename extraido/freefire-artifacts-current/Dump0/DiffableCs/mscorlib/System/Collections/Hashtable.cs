// Dll : mscorlib.dll
// Namespace: System.Collections
[DebuggerTypeProxy]
[DebuggerDisplay(RelatedShaderName2 = , frames = , frames = , CheckHelicopter = , SHA256 = , ClanPresetLevels = , name = , "Item")]
[Serializable]
public class Hashtable : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback, ICloneable // TypeDefIndex: 41338
{

	// Fields
	internal const int HashPrime = 101;
	private const int InitialSize = 3;
	private const string LoadFactorName = "LoadFactor";
	private const string VersionName = "Version";
	private const string ComparerName = "Comparer";
	private const string HashCodeProviderName = "HashCodeProvider";
	private const string HashSizeName = "HashSize";
	private const string KeysName = "Keys";
	private const string ValuesName = "Values";
	private const string KeyComparerName = "KeyComparer";
	private Hashtable.bucket[] _buckets; // 0x10
	private int _count; // 0x18
	private int _occupancy; // 0x1C
	private int _loadsize; // 0x20
	private float _loadFactor; // 0x24
	private int _version; // 0x28
	private bool _isWriterInProgress; // 0x2C
	private ICollection _keys; // 0x30
	private ICollection _values; // 0x38
	private IEqualityComparer _keycomparer; // 0x40
	private object _syncRoot; // 0x48
	private static ConditionalWeakTable<object, SerializationInfo> s_serializationInfoTable; // 0x0

	// Properties
	private static ConditionalWeakTable<object, SerializationInfo> SerializationInfoTable { get; }
	public virtual object Item { get; set; }
	public virtual bool IsReadOnly { get; }
	public virtual bool IsFixedSize { get; }
	public virtual bool IsSynchronized { get; }
	public virtual ICollection Keys { get; }
	public virtual ICollection Values { get; }
	public virtual object SyncRoot { get; }
	public virtual int Count { get; }

	// Methods

	// RVA: 0x8B31BE4 Offset: 0x8B31BE4 VA: 0x8B31BE4
	private static ConditionalWeakTable<object, SerializationInfo> get_SerializationInfoTable() { }

	// RVA: 0x8B31C4C Offset: 0x8B31C4C VA: 0x8B31C4C
	public void .ctor() { }

	// RVA: 0x8B31FCC Offset: 0x8B31FCC VA: 0x8B31FCC
	public void .ctor(int capacity) { }

	// RVA: 0x8B31D0C Offset: 0x8B31D0C VA: 0x8B31D0C
	public void .ctor(int capacity, float loadFactor) { }

	// RVA: 0x8B31FD4 Offset: 0x8B31FD4 VA: 0x8B31FD4
	public void .ctor(int capacity, float loadFactor, IEqualityComparer equalityComparer) { }

	// RVA: 0x8B32004 Offset: 0x8B32004 VA: 0x8B32004
	public void .ctor(IEqualityComparer equalityComparer) { }

	// RVA: 0x8B320D0 Offset: 0x8B320D0 VA: 0x8B320D0
	public void .ctor(int capacity, IEqualityComparer equalityComparer) { }

	// RVA: 0x8B32104 Offset: 0x8B32104 VA: 0x8B32104
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B321C8 Offset: 0x8B321C8 VA: 0x8B321C8
	private uint InitHash(object key, int hashsize, out uint seed, out uint incr) { }

	// RVA: 0x8B32248 Offset: 0x8B32248 VA: 0x8B32248 Slot: 23
	public virtual void Add(object key, object value) { }

	[ReliabilityContract]
	// RVA: 0x8B32700 Offset: 0x8B32700 VA: 0x8B32700 Slot: 24
	public virtual void Clear() { }

	// RVA: 0x8B32828 Offset: 0x8B32828 VA: 0x8B32828 Slot: 25
	public virtual object Clone() { }

	// RVA: 0x8B3295C Offset: 0x8B3295C VA: 0x8B3295C Slot: 26
	public virtual bool Contains(object key) { }

	// RVA: 0x8B32998 Offset: 0x8B32998 VA: 0x8B32998 Slot: 27
	public virtual bool ContainsKey(object key) { }

	// RVA: 0x8B32B44 Offset: 0x8B32B44 VA: 0x8B32B44
	private void CopyKeys(Array array, int arrayIndex) { }

	// RVA: 0x8B32C48 Offset: 0x8B32C48 VA: 0x8B32C48
	private void CopyEntries(Array array, int arrayIndex) { }

	// RVA: 0x8B32DFC Offset: 0x8B32DFC VA: 0x8B32DFC Slot: 28
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8B32FE4 Offset: 0x8B32FE4 VA: 0x8B32FE4
	private void CopyValues(Array array, int arrayIndex) { }

	// RVA: 0x8B330EC Offset: 0x8B330EC VA: 0x8B330EC Slot: 29
	public virtual object get_Item(object key) { }

	// RVA: 0x8B3332C Offset: 0x8B3332C VA: 0x8B3332C Slot: 30
	public virtual void set_Item(object key, object value) { }

	// RVA: 0x8B33334 Offset: 0x8B33334 VA: 0x8B33334
	private void expand() { }

	// RVA: 0x8B3355C Offset: 0x8B3355C VA: 0x8B3355C
	private void rehash() { }

	// RVA: 0x8B327F8 Offset: 0x8B327F8 VA: 0x8B327F8
	private void UpdateVersion() { }

	// RVA: 0x8B33428 Offset: 0x8B33428 VA: 0x8B33428
	private void rehash(int newsize) { }

	// RVA: 0x8B33680 Offset: 0x8B33680 VA: 0x8B33680 Slot: 19
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8B336EC Offset: 0x8B336EC VA: 0x8B336EC Slot: 31
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x8B33758 Offset: 0x8B33758 VA: 0x8B33758 Slot: 32
	protected virtual int GetHash(object key) { }

	// RVA: 0x8B33844 Offset: 0x8B33844 VA: 0x8B33844 Slot: 33
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x8B3384C Offset: 0x8B3384C VA: 0x8B3384C Slot: 34
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x8B33854 Offset: 0x8B33854 VA: 0x8B33854 Slot: 35
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B3385C Offset: 0x8B3385C VA: 0x8B3385C Slot: 36
	protected virtual bool KeyEquals(object item, object key) { }

	// RVA: 0x8B3399C Offset: 0x8B3399C VA: 0x8B3399C Slot: 37
	public virtual ICollection get_Keys() { }

	// RVA: 0x8B33A3C Offset: 0x8B33A3C VA: 0x8B33A3C Slot: 38
	public virtual ICollection get_Values() { }

	// RVA: 0x8B32250 Offset: 0x8B32250 VA: 0x8B32250
	private void Insert(object key, object nvalue, bool add) { }

	// RVA: 0x8B33578 Offset: 0x8B33578 VA: 0x8B33578
	private void putEntry(Hashtable.bucket[] newBuckets, object key, object nvalue, int hashcode) { }

	[ReliabilityContract]
	// RVA: 0x8B33ADC Offset: 0x8B33ADC VA: 0x8B33ADC Slot: 39
	public virtual void Remove(object key) { }

	// RVA: 0x8B33D0C Offset: 0x8B33D0C VA: 0x8B33D0C Slot: 40
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B33D94 Offset: 0x8B33D94 VA: 0x8B33D94 Slot: 41
	public virtual int get_Count() { }

	// RVA: 0x8B33D9C Offset: 0x8B33D9C VA: 0x8B33D9C Slot: 42
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8B34304 Offset: 0x8B34304 VA: 0x8B34304 Slot: 43
	public virtual void OnDeserialization(object sender) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct bucket // TypeDefIndex: 41333
{

	// Fields
	public object key; // 0x0
	public object val; // 0x8
	public int hash_coll; // 0x10
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class KeyCollection : ICollection, IEnumerable // TypeDefIndex: 41334
{

	// Fields
	private Hashtable _hashtable; // 0x10

	// Properties
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }
	public virtual int Count { get; }

	// Methods

	// RVA: 0x8B34EC0 Offset: 0x8B34EC0 VA: 0x8B34EC0
	internal void .ctor(Hashtable hashtable) { }

	// RVA: 0x8B34EF4 Offset: 0x8B34EF4 VA: 0x8B34EF4 Slot: 9
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8B350BC Offset: 0x8B350BC VA: 0x8B350BC Slot: 10
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x8B351D4 Offset: 0x8B351D4 VA: 0x8B351D4 Slot: 11
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B35210 Offset: 0x8B35210 VA: 0x8B35210 Slot: 12
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B3524C Offset: 0x8B3524C VA: 0x8B3524C Slot: 13
	public virtual int get_Count() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class ValueCollection : ICollection, IEnumerable // TypeDefIndex: 41335
{

	// Fields
	private Hashtable _hashtable; // 0x10

	// Properties
	public virtual bool IsSynchronized { get; }
	public virtual object SyncRoot { get; }
	public virtual int Count { get; }

	// Methods

	// RVA: 0x8B35268 Offset: 0x8B35268 VA: 0x8B35268
	internal void .ctor(Hashtable hashtable) { }

	// RVA: 0x8B3529C Offset: 0x8B3529C VA: 0x8B3529C Slot: 9
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x8B35464 Offset: 0x8B35464 VA: 0x8B35464 Slot: 10
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x8B3550C Offset: 0x8B3550C VA: 0x8B3550C Slot: 11
	public virtual bool get_IsSynchronized() { }

	// RVA: 0x8B35548 Offset: 0x8B35548 VA: 0x8B35548 Slot: 12
	public virtual object get_SyncRoot() { }

	// RVA: 0x8B35584 Offset: 0x8B35584 VA: 0x8B35584 Slot: 13
	public virtual int get_Count() { }
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
private class HashtableEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable // TypeDefIndex: 41336
{

	// Fields
	private Hashtable _hashtable; // 0x10
	private int _bucket; // 0x18
	private int _version; // 0x1C
	private bool _current; // 0x20
	private int _getObjectRetType; // 0x24
	private object _currentKey; // 0x28
	private object _currentValue; // 0x30

	// Properties
	public virtual object Key { get; }
	public virtual DictionaryEntry Entry { get; }
	public virtual object Current { get; }
	public virtual object Value { get; }

	// Methods

	// RVA: 0x8B35164 Offset: 0x8B35164 VA: 0x8B35164
	internal void .ctor(Hashtable hashtable, int getObjRetType) { }

	// RVA: 0x8B355A0 Offset: 0x8B355A0 VA: 0x8B355A0 Slot: 10
	public object Clone() { }

	// RVA: 0x8B355A8 Offset: 0x8B355A8 VA: 0x8B355A8 Slot: 11
	public virtual object get_Key() { }

	// RVA: 0x8B3560C Offset: 0x8B3560C VA: 0x8B3560C Slot: 12
	public virtual bool MoveNext() { }

	// RVA: 0x8B35754 Offset: 0x8B35754 VA: 0x8B35754 Slot: 13
	public virtual DictionaryEntry get_Entry() { }

	// RVA: 0x8B357DC Offset: 0x8B357DC VA: 0x8B357DC Slot: 14
	public virtual object get_Current() { }

	// RVA: 0x8B358DC Offset: 0x8B358DC VA: 0x8B358DC Slot: 15
	public virtual object get_Value() { }

	// RVA: 0x8B35940 Offset: 0x8B35940 VA: 0x8B35940 Slot: 16
	public virtual void Reset() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class HashtableDebugView // TypeDefIndex: 41337
{
}
