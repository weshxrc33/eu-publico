// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class EntityVisualEffectManager // TypeDefIndex: 39444
{

	// Fields
	public const uint InvalidUniqueID = 0;
	private readonly EntityVisualEffectManager.VisibilityMode m_Mode; // 0x10
	private uint m_UniqueIDGen; // 0x14
	private uint m_VisibilityRawValue; // 0x18
	private Dictionary<uint, ManagedVisualInstanceHolder> m_InstanceHolders; // 0x20

	// Properties
	private uint NewUniqueID { get; }

	// Methods

	// RVA: 0x730CCA8 Offset: 0x730CCA8 VA: 0x730CCA8
	private uint get_NewUniqueID() { }

	// RVA: 0x730CCBC Offset: 0x730CCBC VA: 0x730CCBC
	private void .ctor(EntityVisualEffectManager.VisibilityMode mode, uint visibilityRawValue) { }

	// RVA: 0x730CCFC Offset: 0x730CCFC VA: 0x730CCFC
	public static EntityVisualEffectManager CreateManager(bool defaultVisibility) { }

	// RVA: 0x730CD6C Offset: 0x730CD6C VA: 0x730CD6C
	public static EntityVisualEffectManager CreateManagerWithBitAndArray(uint bitArrayRawValue) { }

	// RVA: 0x730CDDC Offset: 0x730CDDC VA: 0x730CDDC
	private bool TryGetValueHolder(uint uniqueID, out ManagedVisualInstanceHolder holder) { }

	// RVA: 0x730CE64 Offset: 0x730CE64 VA: 0x730CE64
	private void AddHolder(uint uniqueID, ManagedVisualInstanceHolder holder) { }

	// RVA: 0x730CF24 Offset: 0x730CF24 VA: 0x730CF24
	private bool RemoveHolder(uint uniqueID) { }

	// RVA: 0x730CF94 Offset: 0x730CF94 VA: 0x730CF94
	private bool ContainsKeyHolder(uint uniqueID) { }

	// RVA: 0x730D004 Offset: 0x730D004 VA: 0x730D004
	private bool IsHostVisibleInternal() { }

	// RVA: 0x730D168 Offset: 0x730D168 VA: 0x730D168
	private bool IsRelativelyVisibleInternal(ManagedVisualInstanceHolder holder) { }

	// RVA: 0x730D310 Offset: 0x730D310 VA: 0x730D310
	private void OnHostVisibilityChangedInternal(uint visibilityRawValue) { }

	// RVA: 0x730D614 Offset: 0x730D614 VA: 0x730D614
	private bool TryGetInstanceHolder(uint uniqueID, out ManagedVisualInstanceHolder holder) { }

	// RVA: 0x730D69C Offset: 0x730D69C VA: 0x730D69C
	private uint AttachInstanceInternal(ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, float lifetimeSecs, uint visibilityMask, ManagedVisualInstanceHolder.OnManagedInstanceAttached instanceAttachedCallback, ResourceManager.LoadPriority loadPriority, ManagedVisualInstanceHolder.OnInstanceFailed failedCallBack, bool asyncInstantiate = false, Func<bool> requestValidity, Action<GameObject> instanceReleasing, bool asyncPoolInstantiate = false, PoolCreationScheduler creationScheduler) { }

	// RVA: 0x730DC94 Offset: 0x730DC94 VA: 0x730DC94
	public bool RefreshInstanceLifetime(uint uniqueID, float lifetime, bool replay = true) { }

	// RVA: 0x730DE98 Offset: 0x730DE98 VA: 0x730DE98
	public bool IsRelativelyVisible(ManagedVisualInstanceHolder holder) { }

	// RVA: 0x730DE9C Offset: 0x730DE9C VA: 0x730DE9C
	public void RemoveHolderOnSelfRelease(uint uniqueID) { }

	// RVA: 0x730E1DC Offset: 0x730E1DC VA: 0x730E1DC
	public void ResetUniqueID() { }

	// RVA: 0x730E1E8 Offset: 0x730E1E8 VA: 0x730E1E8
	public bool IsHostVisible() { }

	// RVA: 0x730E1EC Offset: 0x730E1EC VA: 0x730E1EC
	public bool IsVisualInstanceHolderExisted(uint uniqueID) { }

	// RVA: 0x730E25C Offset: 0x730E25C VA: 0x730E25C
	public void OnHostVisibilityChanged(bool hostVisible) { }

	// RVA: 0x730E260 Offset: 0x730E260 VA: 0x730E260
	public void OnHostVisibilityChanged(uint hostVisibilityRawValue) { }

	// RVA: 0x730E264 Offset: 0x730E264 VA: 0x730E264
	public uint AttachVisualEffectInstance(ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, ManagedVisualInstanceHolder.OnManagedInstanceAttached instanceAttachedCallback, ResourceManager.LoadPriority loadPriority = 1, ManagedVisualInstanceHolder.OnInstanceFailed instanceFailed, bool asyncInstantiate = false, bool asyncPoolInstantiate = false, PoolCreationScheduler creationScheduler) { }

	// RVA: 0x730E53C Offset: 0x730E53C VA: 0x730E53C
	public uint AttachVisualEffectInstanceWithLifetime(ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, float lifetimeSecs, ManagedVisualInstanceHolder.OnManagedInstanceAttached instanceAttachedCallback, ResourceManager.LoadPriority loadPriority = 1, bool asyncInstantiate = false, Func<bool> requestValidity, Action<GameObject> instanceReleasing, bool asyncPoolInstantiate = false, PoolCreationScheduler creationScheduler) { }

	// RVA: 0x730E724 Offset: 0x730E724 VA: 0x730E724
	public uint AttachInstanceWithVisibilityMask(ResourceID resID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, uint visibilityMask, ManagedVisualInstanceHolder.OnManagedInstanceAttached instanceAttachedCallback, ResourceManager.LoadPriority loadPriority = 1, bool asyncInstantiate = false) { }

	// RVA: 0x730E8EC Offset: 0x730E8EC VA: 0x730E8EC
	public uint AttachLifetimeInstanceWithVisibilityMask(ResourceID resID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, float lifetimeSecs, uint visibilityMask, ManagedVisualInstanceHolder.OnManagedInstanceAttached instanceAttachedCallback, ResourceManager.LoadPriority loadPriority = 1, bool asyncInstantiate = false) { }

	// RVA: 0x730EACC Offset: 0x730EACC VA: 0x730EACC
	public bool DetachVisualEffectInstance(uint uniqueID) { }

	// RVA: 0x730EE80 Offset: 0x730EE80 VA: 0x730EE80
	public void DetachAnyway(ref uint uniqueID) { }

	// RVA: 0x730F020 Offset: 0x730F020 VA: 0x730F020
	public void DetachAllInstances() { }

	// RVA: 0x730F228 Offset: 0x730F228 VA: 0x730F228
	public bool SetInstanceActive(uint uniqueID, bool active) { }

	// RVA: 0x730F2E0 Offset: 0x730F2E0 VA: 0x730F2E0
	public bool SetInstanceLocalPosition(uint uniqueID, Vector3 localPosition) { }

	// RVA: 0x730F49C Offset: 0x730F49C VA: 0x730F49C
	public bool SetInstanceLocalRotation(uint uniqueID, Quaternion localRotation) { }

	// RVA: 0x730F668 Offset: 0x730F668 VA: 0x730F668
	public bool SetInstanceLocalScale(uint uniqueID, Vector3 localScale) { }

	// RVA: 0x730F820 Offset: 0x730F820 VA: 0x730F820
	public bool SetInstancePosition(uint uniqueID, Vector3 position) { }

	// RVA: 0x730F9DC Offset: 0x730F9DC VA: 0x730F9DC
	public bool SetInstanceRotation(uint uniqueID, Quaternion rotation) { }

	// RVA: 0x730FBA8 Offset: 0x730FBA8 VA: 0x730FBA8
	public bool PlayParticleSystem(uint uniqueID) { }

	// RVA: 0x730FD78 Offset: 0x730FD78 VA: 0x730FD78
	public bool StopParticleSystem(uint uniqueID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum VisibilityMode // TypeDefIndex: 39443
{

	// Fields
	public byte value__; // 0x0
	public const EntityVisualEffectManager.VisibilityMode Boolean = 0;
	public const EntityVisualEffectManager.VisibilityMode BitAndArray = 1;
}
