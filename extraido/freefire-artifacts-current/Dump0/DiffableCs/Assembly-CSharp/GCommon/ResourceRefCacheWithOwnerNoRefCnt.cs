// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResourceRefCacheWithOwnerNoRefCnt : IResourceRefCacheWithOwner // TypeDefIndex: 39275
{

	// Fields
	[CompilerGenerated]
	private bool <NoCache>k__BackingField; // 0x10
	private const int OwnerRequestsDefaultCapacity = 1;
	protected Dictionary<object, Dictionary<uint, ResourceRefCacheWithOwnerNoRefCnt.ResCallbackPair>> m_OwnerToRequests; // 0x18
	protected Dictionary<uint, object> m_TicketToOwner; // 0x20

	// Properties
	public virtual bool NoCache { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72A2B5C Offset: 0x72A2B5C VA: 0x72A2B5C Slot: 16
	public virtual bool get_NoCache() { }

	[CompilerGenerated]
	// RVA: 0x72A2B64 Offset: 0x72A2B64 VA: 0x72A2B64 Slot: 17
	public virtual void set_NoCache(bool value) { }

	// RVA: 0x72A2B6C Offset: 0x72A2B6C VA: 0x72A2B6C Slot: 18
	public virtual void Clear() { }

	// RVA: 0x72A2BA0 Offset: 0x72A2BA0 VA: 0x72A2BA0 Slot: 19
	public virtual Object TryGet(ResourceID resId) { }

	// RVA: 0x72A2C04 Offset: 0x72A2C04 VA: 0x72A2C04 Slot: 20
	public virtual Object GetAndRegister(object owner, ResourceID resId) { }

	// RVA: 0x72A2CB0 Offset: 0x72A2CB0 VA: 0x72A2CB0
	protected static Object LoadImpl(ResourceID resId, bool noCache) { }

	// RVA: 0x72A2D3C Offset: 0x72A2D3C VA: 0x72A2D3C Slot: 21
	public virtual bool HasUnRefedRes() { }

	// RVA: 0x72A2D44 Offset: 0x72A2D44 VA: 0x72A2D44 Slot: 22
	public virtual void Register(object owner, Object res) { }

	// RVA: 0x72A2D48 Offset: 0x72A2D48 VA: 0x72A2D48 Slot: 23
	public virtual void UnRegisterAll(object owner) { }

	// RVA: 0x72A2D4C Offset: 0x72A2D4C VA: 0x72A2D4C Slot: 24
	public virtual bool UnloadOneUnRefedRes() { }

	// RVA: 0x72A2D54 Offset: 0x72A2D54 VA: 0x72A2D54 Slot: 11
	public bool IsAsyncLoading() { }

	// RVA: 0x72A2DB0 Offset: 0x72A2DB0 VA: 0x72A2DB0
	protected static uint LoadAsyncImpl(uint ticket, ResourceID resId, Action<uint, bool, Object> callback, bool noCache) { }

	// RVA: 0x72A2E60 Offset: 0x72A2E60 VA: 0x72A2E60 Slot: 25
	public virtual uint GetAndRegisterAsync(object owner, ResourceID resId, uint ticket, Action<uint, Object> callback) { }

	// RVA: 0x72A2E6C Offset: 0x72A2E6C VA: 0x72A2E6C
	protected uint GetAndRegisterAsync(object owner, ResourceID resId, uint ticket, Action<uint, Object> callback, bool checkCache) { }

	// RVA: 0x72A30E0 Offset: 0x72A30E0 VA: 0x72A30E0 Slot: 26
	protected virtual void RemoveAndInvokeAsyncCallback(uint ticket, bool success, Object obj) { }

	// RVA: 0x72A3298 Offset: 0x72A3298 VA: 0x72A3298
	protected void DoInvokeAsyncCallback(uint ticket, Object obj, ResourceRefCacheWithOwnerNoRefCnt.ResCallbackPair pair) { }

	// RVA: 0x72A3344 Offset: 0x72A3344 VA: 0x72A3344 Slot: 27
	public virtual void CancelAsyncs(object owner) { }

	// RVA: 0x72A35F0 Offset: 0x72A35F0 VA: 0x72A35F0 Slot: 28
	public virtual void CancelAllAsyncs() { }

	// RVA: 0x72A387C Offset: 0x72A387C VA: 0x72A387C Slot: 29
	public virtual void RemoveOwner(object owner) { }

	// RVA: 0x72A334C Offset: 0x72A334C VA: 0x72A334C
	protected void CancelAsyncs(object owner, bool remove) { }

	// RVA: 0x72A37D8 Offset: 0x72A37D8 VA: 0x72A37D8
	protected void DoCancelAsync(uint ticket) { }

	// RVA: 0x72A3B88 Offset: 0x72A3B88 VA: 0x72A3B88
	protected void AddTicketOwner(object owner, uint ticket) { }

	// RVA: 0x72A3C48 Offset: 0x72A3C48 VA: 0x72A3C48
	protected object GetAndRemoveTicketOwner(uint ticket) { }

	// RVA: 0x72A3AD8 Offset: 0x72A3AD8 VA: 0x72A3AD8
	protected bool RemoveTicketOwner(uint ticket) { }

	// RVA: 0x72A38C0 Offset: 0x72A38C0 VA: 0x72A38C0
	protected Dictionary<uint, ResourceRefCacheWithOwnerNoRefCnt.ResCallbackPair> GetAsyncCallbacks(object owner, bool create) { }

	// RVA: 0x72A3A30 Offset: 0x72A3A30 VA: 0x72A3A30
	protected Dictionary<uint, ResourceRefCacheWithOwnerNoRefCnt.ResCallbackPair> RemoveAsyncCallbacks(object owner) { }

	// RVA: 0x72A3CF0 Offset: 0x72A3CF0 VA: 0x72A3CF0 Slot: 30
	protected virtual void RegisterAsyncCallback(object owner, uint ticket, ResourceID resId, Action<uint, Object> callback) { }

	// RVA: 0x72A3124 Offset: 0x72A3124 VA: 0x72A3124
	protected ResourceRefCacheWithOwnerNoRefCnt.ResCallbackPair RemoveAsyncCallback(uint ticket, out object owner) { }

	// RVA: 0x72A3E18 Offset: 0x72A3E18 VA: 0x72A3E18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ResCallbackPair // TypeDefIndex: 39274
{

	// Fields
	public ResourceID ResId; // 0x10
	public Action<uint, Object> Callback; // 0x18

	// Methods

	// RVA: 0x72A3DD4 Offset: 0x72A3DD4 VA: 0x72A3DD4
	public void .ctor(ResourceID resId, Action<uint, Object> callback) { }
}
