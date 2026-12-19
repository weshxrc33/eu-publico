// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResourceRefCacheWithOwner : ResourceRefCacheWithOwnerNoRefCnt // TypeDefIndex: 39277
{

	// Fields
	private const object AnonymousOwner;
	private Dictionary<ResourceID, ResourceRefCacheWithOwner.ObjectRef> m_IdToRef; // 0x28
	private Dictionary<Object, ResourceRefCacheWithOwner.ObjectRef> m_ResToRefs; // 0x30
	private Dictionary<object, HashSet<ResourceRefCacheWithOwner.ObjectRef>> m_OwnerToRef; // 0x38
	private List<ResourceRefCacheWithOwner.ObjectRef> m_PendingUnloadReses; // 0x40
	private const bool SkipUnloadingWhileAsyncLoading = true;

	// Properties
	public override bool NoCache { get; set; }

	// Methods

	// RVA: 0x72A3E20 Offset: 0x72A3E20 VA: 0x72A3E20 Slot: 16
	public override bool get_NoCache() { }

	// RVA: 0x72A3E28 Offset: 0x72A3E28 VA: 0x72A3E28 Slot: 17
	public override void set_NoCache(bool value) { }

	// RVA: 0x72A3E2C Offset: 0x72A3E2C VA: 0x72A3E2C Slot: 18
	public override void Clear() { }

	// RVA: 0x72A3F28 Offset: 0x72A3F28 VA: 0x72A3F28 Slot: 19
	public override Object TryGet(ResourceID resId) { }

	// RVA: 0x72A3FC8 Offset: 0x72A3FC8 VA: 0x72A3FC8 Slot: 20
	public override Object GetAndRegister(object owner, ResourceID resId) { }

	// RVA: 0x72A4510 Offset: 0x72A4510 VA: 0x72A4510 Slot: 22
	public override void Register(object owner, Object res) { }

	// RVA: 0x72A422C Offset: 0x72A422C VA: 0x72A422C
	protected ResourceRefCacheWithOwner.ObjectRef Register(object owner, ResourceID resId, Object res) { }

	// RVA: 0x72A46E0 Offset: 0x72A46E0 VA: 0x72A46E0 Slot: 23
	public override void UnRegisterAll(object owner) { }

	// RVA: 0x72A4A08 Offset: 0x72A4A08 VA: 0x72A4A08 Slot: 21
	public override bool HasUnRefedRes() { }

	// RVA: 0x72A4A5C Offset: 0x72A4A5C VA: 0x72A4A5C Slot: 24
	public override bool UnloadOneUnRefedRes() { }

	// RVA: 0x72A4594 Offset: 0x72A4594 VA: 0x72A4594
	private ResourceRefCacheWithOwner.ObjectRef GetObjRef(Object res, bool create) { }

	// RVA: 0x72A4F08 Offset: 0x72A4F08 VA: 0x72A4F08
	private HashSet<ResourceRefCacheWithOwner.ObjectRef> GetOwnerSet(object owner, bool create) { }

	// RVA: 0x72A4824 Offset: 0x72A4824 VA: 0x72A4824
	private HashSet<ResourceRefCacheWithOwner.ObjectRef> GetAndRemoveOwnerSet(object owner) { }

	// RVA: 0x72A4194 Offset: 0x72A4194 VA: 0x72A4194
	private bool IncreaseRefInNeed(ResourceRefCacheWithOwner.ObjectRef objRef, object owner) { }

	// RVA: 0x72A48CC Offset: 0x72A48CC VA: 0x72A48CC
	private void DecreaseRef(ResourceRefCacheWithOwner.ObjectRef objRef) { }

	// RVA: 0x72A4B78 Offset: 0x72A4B78 VA: 0x72A4B78
	private bool TryUnloadRes(ResourceRefCacheWithOwner.ObjectRef objRef) { }

	// RVA: 0x72A5040 Offset: 0x72A5040 VA: 0x72A5040 Slot: 25
	public override uint GetAndRegisterAsync(object owner, ResourceID resId, uint ticket, Action<uint, Object> callback) { }

	// RVA: 0x72A504C Offset: 0x72A504C VA: 0x72A504C Slot: 26
	protected override void RemoveAndInvokeAsyncCallback(uint ticket, bool success, Object obj) { }

	// RVA: 0x72A50BC Offset: 0x72A50BC VA: 0x72A50BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class ObjectRef // TypeDefIndex: 39276
{

	// Fields
	public Object Res; // 0x10
	public ResourceID ResID; // 0x18
	public LinkedList<ResourceID> ResIDList; // 0x20
	public short RefCnt; // 0x28

	// Methods

	// RVA: 0x72A4E94 Offset: 0x72A4E94 VA: 0x72A4E94
	public void .ctor() { }
}
