// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VisualInstanceHolder // TypeDefIndex: 39453
{

	// Fields
	private readonly Action<uint, bool, Object> m_OnVfxResourceLoaded; // 0x10
	private readonly Action<uint, bool, Object> m_OnVfxPoolInstantiated; // 0x18
	protected ResourceID m_VfxResID; // 0x20
	private VisualEffectLoadMethod m_LoadMethod; // 0x24
	private Transform m_NodeTransform; // 0x28
	private bool m_AsyncInstantiate; // 0x30
	private bool m_ResetTransform; // 0x31
	private ResourceManager.LoadPriority m_AsyncLoadPriority; // 0x34
	private bool m_AutoRelease; // 0x38
	private float m_LifetimeSecs; // 0x3C
	private float m_LifetimeEndTime; // 0x40
	private VisualInstanceHolder.OnInstanceAttached m_OnInstanceAttached; // 0x48
	private bool m_LoadStarted; // 0x50
	private bool m_LoadSucceed; // 0x51
	private bool m_ReceivedNullTransform; // 0x52
	private bool m_HasDisabledReusableComp; // 0x53
	private bool m_HasBindReusableCallback; // 0x54
	private bool m_PoolGetFallbackToNonPooled; // 0x55
	private uint m_InstantAsyncGeneration; // 0x58
	private uint m_AsyncLoadTicket; // 0x5C
	private uint m_AutoReleaseDelayCallID; // 0x60
	protected uint m_SyncLoadCallbackDelayCallID; // 0x64
	protected GameObject m_Instance; // 0x68
	internal Func<bool> RequestValidity; // 0x70
	internal bool AsyncPoolInstantiate; // 0x78
	internal PoolCreationScheduler CreationScheduler; // 0x80
	internal Action<GameObject> InstanceReleasing; // 0x88
	private Action m_ValidateRequest; // 0x90
	private uint m_RequestValidationTicket; // 0x98
	private bool m_RequestRejected; // 0x9C
	protected long m_PropertyStatus; // 0xA0
	protected bool m_ActiveSelf; // 0xA8
	private Vector3 m_LocalPosition; // 0xAC
	private Quaternion m_LocalRotation; // 0xB8
	private Vector3 m_LocalScale; // 0xC8
	private Vector3 m_Position; // 0xD4
	private Quaternion m_Rotation; // 0xE0

	// Properties
	public ResourceID VfxResID { get; }
	public bool IsLoadStarted { get; }
	public bool IsInstanceAlive { get; }

	// Methods

	// RVA: 0x7311194 Offset: 0x7311194 VA: 0x7311194
	private float GetLifetimeEndTime() { }

	// RVA: 0x73111B4 Offset: 0x73111B4 VA: 0x73111B4
	public ResourceID get_VfxResID() { }

	// RVA: 0x73111BC Offset: 0x73111BC VA: 0x73111BC
	public bool get_IsLoadStarted() { }

	// RVA: 0x730D530 Offset: 0x730D530 VA: 0x730D530
	public bool get_IsInstanceAlive() { }

	// RVA: 0x7310B78 Offset: 0x7310B78 VA: 0x7310B78
	public void .ctor() { }

	// RVA: 0x730E444 Offset: 0x730E444 VA: 0x730E444
	public static bool ShouldApplyDefaultAsyncInstantiate(VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform) { }

	// RVA: 0x730FF4C Offset: 0x730FF4C VA: 0x730FF4C
	protected VisualInstanceHolder Init(ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, ResourceManager.LoadPriority loadPriority, bool asyncInstantiate = false) { }

	// RVA: 0x73111C4 Offset: 0x73111C4 VA: 0x73111C4
	public VisualInstanceHolder WithInstanceAttachedCallback(VisualInstanceHolder.OnInstanceAttached callback) { }

	// RVA: 0x730DAD4 Offset: 0x730DAD4 VA: 0x730DAD4
	public void StartLimitedLifetime(float lifetimeSecs) { }

	// RVA: 0x730DD68 Offset: 0x730DD68 VA: 0x730DD68
	internal void RefreshLifetime(float lifetime, bool replay) { }

	// RVA: 0x7310070 Offset: 0x7310070 VA: 0x7310070 Slot: 4
	protected virtual void OnTakeFromPool() { }

	// RVA: 0x73100B4 Offset: 0x73100B4 VA: 0x73100B4 Slot: 5
	protected virtual void OnReturnToPool() { }

	// RVA: 0x7311484 Offset: 0x7311484 VA: 0x7311484
	private void TryCancelAutoReleaseDelayCall() { }

	// RVA: 0x7310368 Offset: 0x7310368 VA: 0x7310368 Slot: 6
	protected virtual void AutoReleaseOnLimitedLifetimeEnded() { }

	// RVA: 0x73111EC Offset: 0x73111EC VA: 0x73111EC
	private void StartLimitedLifetimeInternal() { }

	// RVA: 0x731052C Offset: 0x731052C VA: 0x731052C Slot: 7
	protected virtual void AfterInstanceExternalReleased() { }

	// RVA: 0x731199C Offset: 0x731199C VA: 0x731199C
	private void RecoverReusableOnRelease(ReusableObject reusableComp) { }

	// RVA: 0x7311A04 Offset: 0x7311A04 VA: 0x7311A04 Slot: 8
	protected virtual bool IsAttachedCallbackAssigned() { }

	// RVA: 0x7311A14 Offset: 0x7311A14 VA: 0x7311A14 Slot: 9
	protected virtual void InvokeCallbackAfterInstantiateForAsyncLoad() { }

	// RVA: 0x7311A34 Offset: 0x7311A34 VA: 0x7311A34 Slot: 10
	protected virtual void InvokeFailedLoadCallBackForAsyncLoad() { }

	// RVA: 0x7311A38 Offset: 0x7311A38 VA: 0x7311A38 Slot: 11
	protected virtual void InvokeCallbackAfterInstantiateForSyncLoad() { }

	// RVA: 0x73118E0 Offset: 0x73118E0 VA: 0x73118E0
	private void TryCancelSyncLoadCallbackDelayCall() { }

	// RVA: 0x7311B04 Offset: 0x7311B04 VA: 0x7311B04
	private void HandleCallbackAfterInstantiate() { }

	// RVA: 0x7311960 Offset: 0x7311960 VA: 0x7311960
	private void CleanUpAfterInstanceReleased() { }

	// RVA: 0x7311D6C Offset: 0x7311D6C VA: 0x7311D6C
	private void AfterInstantiate() { }

	// RVA: 0x7312010 Offset: 0x7312010 VA: 0x7312010
	private bool SyncGetVfxInstance() { }

	// RVA: 0x7312518 Offset: 0x7312518 VA: 0x7312518
	private bool SyncPoolGetVfxInstance() { }

	// RVA: 0x7312688 Offset: 0x7312688 VA: 0x7312688
	private bool AsyncGetVfxInstance() { }

	// RVA: 0x73127E8 Offset: 0x73127E8 VA: 0x73127E8
	private bool AsyncPoolGetVfxInstance() { }

	// RVA: 0x7312B44 Offset: 0x7312B44 VA: 0x7312B44
	private void LogDetailsForAsyncGetTicketMismatched(uint savedTicket, uint receivedTicket, string resName, Object resource) { }

	// RVA: 0x7312F74 Offset: 0x7312F74 VA: 0x7312F74
	private void OnVfxResourceLoaded(uint ticket, bool success, Object resource) { }

	// RVA: 0x73123F0 Offset: 0x73123F0 VA: 0x73123F0
	private void StartInstantAsync(GameObject prefab) { }

	// RVA: 0x7313444 Offset: 0x7313444 VA: 0x7313444
	private void OnInstantAsyncCompleted(uint generation, GameObject instance) { }

	// RVA: 0x7313850 Offset: 0x7313850 VA: 0x7313850
	private void LogDetailsForAsyncPoolGetTicketMismatched(uint savedTicket, uint receivedTicket, string resName, Object instance) { }

	// RVA: 0x7313C80 Offset: 0x7313C80 VA: 0x7313C80
	private void OnVfxPoolInstantiated(uint ticket, bool success, Object instance) { }

	// RVA: 0x73141A0 Offset: 0x73141A0 VA: 0x73141A0
	private bool StartVFXLoading() { }

	// RVA: 0x7311504 Offset: 0x7311504 VA: 0x7311504
	private void CancelAsyncLoading() { }

	// RVA: 0x73115E8 Offset: 0x73115E8 VA: 0x73115E8
	private void ReleaseVfxInstance() { }

	// RVA: 0x730DB6C Offset: 0x730DB6C VA: 0x730DB6C
	internal void StartRequestValidation() { }

	// RVA: 0x7314338 Offset: 0x7314338 VA: 0x7314338
	private void ValidateRequest() { }

	// RVA: 0x7311350 Offset: 0x7311350 VA: 0x7311350
	private void CancelRequestValidation() { }

	// RVA: 0x73133E4 Offset: 0x73133E4 VA: 0x73133E4
	private bool IsRequestValid() { }

	// RVA: 0x7310A40 Offset: 0x7310A40 VA: 0x7310A40
	protected bool LoadInternal() { }

	// RVA: 0x730EC98 Offset: 0x730EC98 VA: 0x730EC98
	public void Release() { }

	// RVA: 0x731441C Offset: 0x731441C VA: 0x731441C
	public bool Start(ResourceID vfxResID, VisualEffectLoadMethod loadMethod, Transform nodeTransform, bool resetTransform, float lifetimeSecs = 0, VisualInstanceHolder.OnInstanceAttached callback, ResourceManager.LoadPriority loadPriority = 1, bool asyncInstantiate = false) { }

	// RVA: 0x73145AC Offset: 0x73145AC VA: 0x73145AC
	public bool Restart() { }

	// RVA: 0x73145E4 Offset: 0x73145E4 VA: 0x73145E4 Slot: 12
	protected virtual bool IsActive() { }

	// RVA: 0x73107C8 Offset: 0x73107C8 VA: 0x73107C8
	protected void SetLocalTransformToDefaultInternal() { }

	// RVA: 0x73145EC Offset: 0x73145EC VA: 0x73145EC
	private void ApplyActivePropertyStatus() { }

	// RVA: 0x7314630 Offset: 0x7314630 VA: 0x7314630
	private void ApplyLocalTransformPropertyStatus() { }

	// RVA: 0x73146DC Offset: 0x73146DC VA: 0x73146DC
	private void ApplyGlobalTransformPropertyStatus() { }

	// RVA: 0x731475C Offset: 0x731475C VA: 0x731475C
	private void ApplyTransformPropertyStatus() { }

	// RVA: 0x7314780 Offset: 0x7314780 VA: 0x7314780
	private void ApplyAnimationPropertyStatus() { }

	// RVA: 0x7311FB8 Offset: 0x7311FB8 VA: 0x7311FB8
	private void ApplyPropertyStatusAfterInstantiate() { }

	// RVA: 0x73113D0 Offset: 0x73113D0 VA: 0x73113D0
	private void ResetPropertyStatusInternal() { }

	// RVA: 0x73148A4 Offset: 0x73148A4 VA: 0x73148A4
	public void ResetPropertyStatus() { }

	// RVA: 0x731493C Offset: 0x731493C VA: 0x731493C Slot: 13
	public virtual void SetActive(bool activeSelf) { }

	// RVA: 0x730F3A0 Offset: 0x730F3A0 VA: 0x730F3A0
	public void SetLocalPosition(Vector3 localPosition) { }

	// RVA: 0x7314A00 Offset: 0x7314A00 VA: 0x7314A00
	public Vector3 GetLocalPosition() { }

	// RVA: 0x730F564 Offset: 0x730F564 VA: 0x730F564
	public void SetLocalRotation(Quaternion localRotation) { }

	// RVA: 0x730F728 Offset: 0x730F728 VA: 0x730F728
	public void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x730F8E0 Offset: 0x730F8E0 VA: 0x730F8E0
	public void SetPosition(Vector3 position) { }

	// RVA: 0x730FAA4 Offset: 0x730FAA4 VA: 0x730FAA4
	public void SetRotation(Quaternion rotation) { }

	// RVA: 0x730FC40 Offset: 0x730FC40 VA: 0x730FC40
	public void PlayParticleSystem() { }

	// RVA: 0x730FE10 Offset: 0x730FE10 VA: 0x730FE10
	public void StopParticleSystem() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnInstanceAttached : MulticastDelegate // TypeDefIndex: 39450
{

	// Methods

	// RVA: 0x7314A90 Offset: 0x7314A90 VA: 0x7314A90
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7314B44 Offset: 0x7314B44 VA: 0x7314B44 Slot: 13
	public virtual void Invoke(GameObject instance);

	// RVA: 0x7314B58 Offset: 0x7314B58 VA: 0x7314B58 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject instance, AsyncCallback callback, object object);

	// RVA: 0x7314BA8 Offset: 0x7314BA8 VA: 0x7314BA8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 39451
{

	// Fields
	public VisualInstanceHolder <>4__this; // 0x10
	public bool completed; // 0x18
	public uint generation; // 0x1C
	public ResourceID resourceID; // 0x20

	// Methods

	// RVA: 0x7312B3C Offset: 0x7312B3C VA: 0x7312B3C
	public void .ctor() { }

	// RVA: 0x7314BB4 Offset: 0x7314BB4 VA: 0x7314BB4
	internal void <AsyncPoolGetVfxInstance>b__0(uint ticket, bool success, Object instance) { }

	// RVA: 0x7314D78 Offset: 0x7314D78 VA: 0x7314D78
	internal bool <AsyncPoolGetVfxInstance>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 39452
{

	// Fields
	public VisualInstanceHolder <>4__this; // 0x10
	public uint generation; // 0x18

	// Methods

	// RVA: 0x731343C Offset: 0x731343C VA: 0x731343C
	public void .ctor() { }

	// RVA: 0x7314E9C Offset: 0x7314E9C VA: 0x7314E9C
	internal void <StartInstantAsync>b__0(GameObject instance) { }
}
