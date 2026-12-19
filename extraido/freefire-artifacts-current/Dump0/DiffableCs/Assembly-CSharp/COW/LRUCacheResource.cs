// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LRUCacheResource : IDisposable // TypeDefIndex: 14381
{

	// Fields
	private readonly int m_capacity; // 0x10
	private readonly Dictionary<ResourceID, LinkedListNode<LRUCacheResource.CacheItem>> m_cache; // 0x18
	private readonly LinkedList<LRUCacheResource.CacheItem> m_lruList; // 0x20
	private readonly Action<ResourceID, GameObject> m_onRemove; // 0x28
	private readonly Action<Exception> m_errorHandler; // 0x30
	private bool m_disposed; // 0x38
	private bool m_disposing; // 0x39
	private const int DefaultCapacity = 5;
	private const int MaxCapacity = -142573568;

	// Properties
	public int Count { get; }
	public int Capacity { get; }
	public List<GameObject> Values { get; }
	public List<ResourceID> Keys { get; }

	// Methods

	// RVA: 0x15C7D84 Offset: 0x15C7D84 VA: 0x15C7D84
	public int get_Count() { }

	// RVA: 0x15C7E24 Offset: 0x15C7E24 VA: 0x15C7E24
	public int get_Capacity() { }

	// RVA: 0x15C7E7C Offset: 0x15C7E7C VA: 0x15C7E7C
	public void .ctor(int capacity, Action<ResourceID, GameObject> onRemoveAction, Action<Exception> errorHandler) { }

	// RVA: 0x15C815C Offset: 0x15C815C VA: 0x15C815C
	private void HandleError(Exception ex) { }

	// RVA: 0x15C8318 Offset: 0x15C8318 VA: 0x15C8318
	public bool Contains(ResourceID key) { }

	// RVA: 0x15C8424 Offset: 0x15C8424 VA: 0x15C8424
	public bool TryGet(ResourceID key, out GameObject value) { }

	// RVA: 0x15C876C Offset: 0x15C876C VA: 0x15C876C
	private void ExecuteRemoveCallback(LRUCacheResource.CacheItem item) { }

	// RVA: 0x15C8AF8 Offset: 0x15C8AF8 VA: 0x15C8AF8
	public void Add(ResourceID key, GameObject value) { }

	// RVA: 0x15C9070 Offset: 0x15C9070 VA: 0x15C9070
	public List<GameObject> get_Values() { }

	// RVA: 0x15C9414 Offset: 0x15C9414 VA: 0x15C9414
	public List<ResourceID> get_Keys() { }

	// RVA: 0x15C9780 Offset: 0x15C9780 VA: 0x15C9780
	public void Clear() { }

	// RVA: 0x15C9B94 Offset: 0x15C9B94 VA: 0x15C9B94
	public bool Remove(ResourceID key) { }

	// RVA: 0x15C9D3C Offset: 0x15C9D3C VA: 0x15C9D3C Slot: 4
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CacheItem // TypeDefIndex: 14380
{

	// Fields
	private readonly ResourceID m_key; // 0x10
	private GameObject m_value; // 0x18

	// Properties
	public ResourceID Key { get; }
	public GameObject Value { get; set; }

	// Methods

	// RVA: 0x15C8AA0 Offset: 0x15C8AA0 VA: 0x15C8AA0
	public ResourceID get_Key() { }

	// RVA: 0x15C8714 Offset: 0x15C8714 VA: 0x15C8714
	public GameObject get_Value() { }

	// RVA: 0x15C9E5C Offset: 0x15C9E5C VA: 0x15C9E5C
	public void set_Value(GameObject value) { }

	// RVA: 0x15C902C Offset: 0x15C902C VA: 0x15C902C
	public void .ctor(ResourceID key, GameObject value) { }
}
