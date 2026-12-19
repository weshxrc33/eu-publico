// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLRUDataCachePool<TKey, TValue> // TypeDefIndex: 14238
{

	// Fields
	private readonly Dictionary<TKey, UGCLRUDataCachePool.CacheNode<TKey, TValue>> m_CacheMap; // 0x0
	private readonly UGCLRUDataCachePool.CacheNode<TKey, TValue> m_Head; // 0x0
	private readonly UGCLRUDataCachePool.CacheNode<TKey, TValue> m_Tail; // 0x0
	private readonly int m_MaxCapacity; // 0x0
	private int m_CurrentSize; // 0x0
	private int m_PinnedCount; // 0x0
	private long m_HitCount; // 0x0
	private long m_TotalAccess; // 0x0

	// Properties
	public int Count { get; }
	public int MaxCapacity { get; }
	public bool IsFull { get; }
	public float HitRate { get; }
	public int PinnedCount { get; }
	public int RemovableCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647314 Offset: 0x8647314 VA: 0x8647314
	|-UGCLRUDataCachePool<object, object>.get_Count
	|
	|-RVA: 0x8647F9C Offset: 0x8647F9C VA: 0x8647F9C
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public int get_MaxCapacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864731C Offset: 0x864731C VA: 0x864731C
	|-UGCLRUDataCachePool<object, object>.get_MaxCapacity
	|
	|-RVA: 0x8647FA4 Offset: 0x8647FA4 VA: 0x8647FA4
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_MaxCapacity
	*/

	// RVA: -1 Offset: -1
	public bool get_IsFull() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647324 Offset: 0x8647324 VA: 0x8647324
	|-UGCLRUDataCachePool<object, object>.get_IsFull
	|
	|-RVA: 0x8647FAC Offset: 0x8647FAC VA: 0x8647FAC
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_IsFull
	*/

	// RVA: -1 Offset: -1
	public float get_HitRate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647334 Offset: 0x8647334 VA: 0x8647334
	|-UGCLRUDataCachePool<object, object>.get_HitRate
	|
	|-RVA: 0x8647FBC Offset: 0x8647FBC VA: 0x8647FBC
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_HitRate
	*/

	// RVA: -1 Offset: -1
	public int get_PinnedCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864735C Offset: 0x864735C VA: 0x864735C
	|-UGCLRUDataCachePool<object, object>.get_PinnedCount
	|
	|-RVA: 0x8647FE4 Offset: 0x8647FE4 VA: 0x8647FE4
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_PinnedCount
	*/

	// RVA: -1 Offset: -1
	public int get_RemovableCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647364 Offset: 0x8647364 VA: 0x8647364
	|-UGCLRUDataCachePool<object, object>.get_RemovableCount
	|
	|-RVA: 0x8647FEC Offset: 0x8647FEC VA: 0x8647FEC
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_RemovableCount
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int maxCapacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647370 Offset: 0x8647370 VA: 0x8647370
	|-UGCLRUDataCachePool<object, object>..ctor
	|
	|-RVA: 0x8647FF8 Offset: 0x8647FF8 VA: 0x8647FF8
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public bool TryGet(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647604 Offset: 0x8647604 VA: 0x8647604
	|-UGCLRUDataCachePool<object, object>.TryGet
	|
	|-RVA: 0x8648594 Offset: 0x8648594 VA: 0x8648594
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGet
	*/

	// RVA: -1 Offset: -1
	public void Put(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647730 Offset: 0x8647730 VA: 0x8647730
	|-UGCLRUDataCachePool<object, object>.Put
	|
	|-RVA: 0x86488F0 Offset: 0x86488F0 VA: 0x86488F0
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Put
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86479C8 Offset: 0x86479C8 VA: 0x86479C8
	|-UGCLRUDataCachePool<object, object>.Remove
	|
	|-RVA: 0x8649024 Offset: 0x8649024 VA: 0x8649024
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	public bool Pin(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647AFC Offset: 0x8647AFC VA: 0x8647AFC
	|-UGCLRUDataCachePool<object, object>.Pin
	|
	|-RVA: 0x86493A0 Offset: 0x86493A0 VA: 0x86493A0
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Pin
	*/

	// RVA: -1 Offset: -1
	public bool Unpin(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647B90 Offset: 0x8647B90 VA: 0x8647B90
	|-UGCLRUDataCachePool<object, object>.Unpin
	|
	|-RVA: 0x8649618 Offset: 0x8649618 VA: 0x8649618
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Unpin
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647C24 Offset: 0x8647C24 VA: 0x8647C24
	|-UGCLRUDataCachePool<object, object>.Clear
	|
	|-RVA: 0x8649890 Offset: 0x8649890 VA: 0x8649890
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1
	private bool RemoveSingleLRU() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647D00 Offset: 0x8647D00 VA: 0x8647D00
	|-UGCLRUDataCachePool<object, object>.RemoveSingleLRU
	|
	|-RVA: 0x8649BE8 Offset: 0x8649BE8 VA: 0x8649BE8
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveSingleLRU
	*/

	// RVA: -1 Offset: -1
	private void AddToHead(UGCLRUDataCachePool.CacheNode<TKey, TValue> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647E44 Offset: 0x8647E44 VA: 0x8647E44
	|-UGCLRUDataCachePool<object, object>.AddToHead
	|
	|-RVA: 0x8649F04 Offset: 0x8649F04 VA: 0x8649F04
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddToHead
	*/

	// RVA: -1 Offset: -1
	private void RemoveNode(UGCLRUDataCachePool.CacheNode<TKey, TValue> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647EC0 Offset: 0x8647EC0 VA: 0x8647EC0
	|-UGCLRUDataCachePool<object, object>.RemoveNode
	|
	|-RVA: 0x864A0FC Offset: 0x864A0FC VA: 0x864A0FC
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.RemoveNode
	*/

	// RVA: -1 Offset: -1
	private void MoveToHead(UGCLRUDataCachePool.CacheNode<TKey, TValue> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647F08 Offset: 0x8647F08 VA: 0x8647F08
	|-UGCLRUDataCachePool<object, object>.MoveToHead
	|
	|-RVA: 0x864A2A4 Offset: 0x864A2A4 VA: 0x864A2A4
	|-UGCLRUDataCachePool<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveToHead
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CacheNode<TKey, TValue> // TypeDefIndex: 14237
{

	// Fields
	public TKey Key; // 0x0
	public TValue Value; // 0x0
	public UGCLRUDataCachePool.CacheNode<TKey, TValue> Prev; // 0x0
	public UGCLRUDataCachePool.CacheNode<TKey, TValue> Next; // 0x0
	public long LastAccessTime; // 0x0
	public bool IsPinned; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83673B8 Offset: 0x83673B8 VA: 0x83673B8
	|-UGCLRUDataCachePool.CacheNode<object, object>..ctor
	|
	|-RVA: 0x83675D8 Offset: 0x83675D8 VA: 0x83675D8
	|-UGCLRUDataCachePool.CacheNode<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void UpdateAccessTime() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x83674AC Offset: 0x83674AC VA: 0x83674AC
	|-UGCLRUDataCachePool.CacheNode<object, object>.UpdateAccessTime
	|
	|-RVA: 0x83678AC Offset: 0x83678AC VA: 0x83678AC
	|-UGCLRUDataCachePool.CacheNode<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.UpdateAccessTime
	*/

	// RVA: -1 Offset: -1
	private static long GetCurrentTimestamp() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8367568 Offset: 0x8367568 VA: 0x8367568
	|-UGCLRUDataCachePool.CacheNode<object, object>.GetCurrentTimestamp
	|
	|-RVA: 0x8367974 Offset: 0x8367974 VA: 0x8367974
	|-UGCLRUDataCachePool.CacheNode<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetCurrentTimestamp
	*/
}
