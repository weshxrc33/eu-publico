// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
internal class LowLevelDictionary<TKey, TValue> // TypeDefIndex: 41382
{

	// Fields
	private LowLevelDictionary.Entry<TKey, TValue>[] _buckets; // 0x0
	private int _numEntries; // 0x0
	private int _version; // 0x0
	private IEqualityComparer<TKey> _comparer; // 0x0

	// Properties
	public TKey Item { set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8413E9C Offset: 0x8413E9C VA: 0x8413E9C
	|-LowLevelDictionary<int, object>..ctor
	|
	|-RVA: 0x8414AEC Offset: 0x8414AEC VA: 0x8414AEC
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8413F88 Offset: 0x8413F88 VA: 0x8413F88
	|-LowLevelDictionary<int, object>..ctor
	|
	|-RVA: 0x8414C24 Offset: 0x8414C24 VA: 0x8414C24
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8414044 Offset: 0x8414044 VA: 0x8414044
	|-LowLevelDictionary<int, object>.set_Item
	|
	|-RVA: 0x8414CCC Offset: 0x8414CCC VA: 0x8414CCC
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item
	*/

	// RVA: -1 Offset: -1
	public void Clear(int capacity = 17) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84140EC Offset: 0x84140EC VA: 0x84140EC
	|-LowLevelDictionary<int, object>.Clear
	|
	|-RVA: 0x8415138 Offset: 0x8415138 VA: 0x8415138
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841416C Offset: 0x841416C VA: 0x841416C
	|-LowLevelDictionary<int, object>.Remove
	|
	|-RVA: 0x84151B8 Offset: 0x84151B8 VA: 0x84151B8
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	private LowLevelDictionary.Entry<TKey, TValue> Find(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8414374 Offset: 0x8414374 VA: 0x8414374
	|-LowLevelDictionary<int, object>.Find
	|
	|-RVA: 0x84157BC Offset: 0x84157BC VA: 0x84157BC
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Find
	*/

	// RVA: -1 Offset: -1
	private LowLevelDictionary.Entry<TKey, TValue> UncheckedAdd(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84144FC Offset: 0x84144FC VA: 0x84144FC
	|-LowLevelDictionary<int, object>.UncheckedAdd
	|
	|-RVA: 0x8415BC4 Offset: 0x8415BC4 VA: 0x8415BC4
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UncheckedAdd
	*/

	// RVA: -1 Offset: -1
	private void ExpandBuckets() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84146AC Offset: 0x84146AC VA: 0x84146AC
	|-LowLevelDictionary<int, object>.ExpandBuckets
	|
	|-RVA: 0x8416050 Offset: 0x8416050 VA: 0x8416050
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ExpandBuckets
	*/

	// RVA: -1 Offset: -1
	private int GetBucket(TKey key, int numBuckets = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84149B8 Offset: 0x84149B8 VA: 0x84149B8
	|-LowLevelDictionary<int, object>.GetBucket
	|
	|-RVA: 0x8416440 Offset: 0x8416440 VA: 0x8416440
	|-LowLevelDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetBucket
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Entry<TKey, TValue> // TypeDefIndex: 41380
{

	// Fields
	public TKey _key; // 0x0
	public TValue _value; // 0x0
	public LowLevelDictionary.Entry<TKey, TValue> _next; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECD330 Offset: 0x7ECD330 VA: 0x7ECD330
	|-LowLevelDictionary.Entry<int, object>..ctor
	|
	|-RVA: 0x7ECD338 Offset: 0x7ECD338 VA: 0x7ECD338
	|-LowLevelDictionary.Entry<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class DefaultComparer<TKey, TValue, T> : IEqualityComparer<T> // TypeDefIndex: 41381
{

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873D154 Offset: 0x873D154 VA: 0x873D154
	|-LowLevelDictionary.DefaultComparer<int, object, int>.Equals
	|
	|-RVA: 0x873D37C Offset: 0x873D37C VA: 0x873D37C
	|-LowLevelDictionary.DefaultComparer<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public int GetHashCode(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873D30C Offset: 0x873D30C VA: 0x873D30C
	|-LowLevelDictionary.DefaultComparer<int, object, int>.GetHashCode
	|
	|-RVA: 0x873D884 Offset: 0x873D884 VA: 0x873D884
	|-LowLevelDictionary.DefaultComparer<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873D374 Offset: 0x873D374 VA: 0x873D374
	|-LowLevelDictionary.DefaultComparer<int, object, int>..ctor
	|
	|-RVA: 0x873D9D0 Offset: 0x873D9D0 VA: 0x873D9D0
	|-LowLevelDictionary.DefaultComparer<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/
}
