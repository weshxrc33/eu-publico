// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public sealed class ManagedVisualInstanceHolder : VisualInstanceHolder, IObjectPoolCallback // TypeDefIndex: 39447
{

	// Fields
	private bool m_InPool; // 0xF0
	private uint m_UniqueID; // 0xF4
	private uint m_VisibilityMask; // 0xF8
	private EntityVisualEffectManager m_Manager; // 0x100
	private ManagedVisualInstanceHolder.OnManagedInstanceAttached m_OnManagedInstanceAttached; // 0x108
	private ManagedVisualInstanceHolder.OnInstanceFailed m_OnFailedAttached; // 0x110

	// Properties
	public uint UniqueID { get; }
	public bool ActiveSelf { get; }
	public uint VisibilityMask { get; }

	// Methods

	// RVA: 0x730FF34 Offset: 0x730FF34 VA: 0x730FF34
	public uint get_UniqueID() { }

	// RVA: 0x730FF3C Offset: 0x730FF3C VA: 0x730FF3C
	public bool get_ActiveSelf() { }

	// RVA: 0x730FF44 Offset: 0x730FF44 VA: 0x730FF44
	public uint get_VisibilityMask() { }

	// RVA: 0x730DA30 Offset: 0x730DA30 VA: 0x730DA30
	public ManagedVisualInstanceHolder Init(EntityVisualEffectManager manager, ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, uint visibilityMask, ResourceManager.LoadPriority loadPriority, bool asyncInstantiate = false) { }

	// RVA: 0x730DA90 Offset: 0x730DA90 VA: 0x730DA90
	public ManagedVisualInstanceHolder WithInstanceAttachedCallback(ManagedVisualInstanceHolder.OnManagedInstanceAttached callback, ManagedVisualInstanceHolder.OnInstanceFailed failedCallBack) { }

	// RVA: 0x7310064 Offset: 0x7310064 VA: 0x7310064
	public void BindUniqueID(uint uniqueID) { }

	// RVA: 0x731006C Offset: 0x731006C VA: 0x731006C Slot: 4
	protected override void OnTakeFromPool() { }

	// RVA: 0x7310074 Offset: 0x7310074 VA: 0x7310074 Slot: 5
	protected override void OnReturnToPool() { }

	// RVA: 0x73102A0 Offset: 0x73102A0 VA: 0x73102A0 Slot: 14
	public void OnAllocated() { }

	// RVA: 0x73102D8 Offset: 0x73102D8 VA: 0x73102D8 Slot: 15
	public void OnCollected() { }

	// RVA: 0x7310314 Offset: 0x7310314 VA: 0x7310314 Slot: 16
	public bool IsInPool() { }

	// RVA: 0x731031C Offset: 0x731031C VA: 0x731031C Slot: 12
	protected override bool IsActive() { }

	// RVA: 0x7310338 Offset: 0x7310338 VA: 0x7310338 Slot: 6
	protected override void AutoReleaseOnLimitedLifetimeEnded() { }

	// RVA: 0x73104FC Offset: 0x73104FC VA: 0x73104FC Slot: 7
	protected override void AfterInstanceExternalReleased() { }

	// RVA: 0x73105CC Offset: 0x73105CC VA: 0x73105CC Slot: 8
	protected override bool IsAttachedCallbackAssigned() { }

	// RVA: 0x73105DC Offset: 0x73105DC VA: 0x73105DC Slot: 9
	protected override void InvokeCallbackAfterInstantiateForAsyncLoad() { }

	// RVA: 0x7310604 Offset: 0x7310604 VA: 0x7310604 Slot: 10
	protected override void InvokeFailedLoadCallBackForAsyncLoad() { }

	// RVA: 0x7310628 Offset: 0x7310628 VA: 0x7310628 Slot: 11
	protected override void InvokeCallbackAfterInstantiateForSyncLoad() { }

	// RVA: 0x73106FC Offset: 0x73106FC VA: 0x73106FC Slot: 13
	public override void SetActive(bool activeSelf) { }

	// RVA: 0x730DAD0 Offset: 0x730DAD0 VA: 0x730DAD0
	public void SetLocalTransformToDefault() { }

	// RVA: 0x730D300 Offset: 0x730D300 VA: 0x730D300
	public bool IsMaskAssigned() { }

	// RVA: 0x730D52C Offset: 0x730D52C VA: 0x730D52C
	public bool Load() { }

	// RVA: 0x730D5C8 Offset: 0x730D5C8 VA: 0x730D5C8
	public void OnHostVisibilityChanged(bool relativelyVisible) { }

	// RVA: 0x7310B74 Offset: 0x7310B74 VA: 0x7310B74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnManagedInstanceAttached : MulticastDelegate // TypeDefIndex: 39445
{

	// Methods

	// RVA: 0x7310D18 Offset: 0x7310D18 VA: 0x7310D18
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7310DBC Offset: 0x7310DBC VA: 0x7310DBC Slot: 13
	public virtual void Invoke(uint uniqueID, ResourceID vfxResID, GameObject instance);

	// RVA: 0x7310DD4 Offset: 0x7310DD4 VA: 0x7310DD4 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint uniqueID, ResourceID vfxResID, GameObject instance, AsyncCallback callback, object object);

	// RVA: 0x7310EC0 Offset: 0x7310EC0 VA: 0x7310EC0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnInstanceFailed : MulticastDelegate // TypeDefIndex: 39446
{

	// Methods

	// RVA: 0x7310F54 Offset: 0x7310F54 VA: 0x7310F54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7310FF8 Offset: 0x7310FF8 VA: 0x7310FF8 Slot: 13
	public virtual void Invoke(uint uniqueID, ResourceID vfxRedID);

	// RVA: 0x7311010 Offset: 0x7311010 VA: 0x7311010 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint uniqueID, ResourceID vfxRedID, AsyncCallback callback, object object);

	// RVA: 0x73110F0 Offset: 0x73110F0 VA: 0x73110F0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
