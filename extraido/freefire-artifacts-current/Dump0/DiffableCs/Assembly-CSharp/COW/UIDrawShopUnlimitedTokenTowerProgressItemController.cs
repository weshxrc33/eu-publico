// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenTowerProgressItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20404
{

	// Fields
	private const float NORMAL_ITEM_SCALE = 1;
	private const float RARE_ITEM_SCALE = 1.1;
	private const float SHAKE_AMPLITUDE = 5;
	private const float SHAKE_DURATION = 0.5;
	private const float SHAKE_FREQUENCY = 10;
	private const float COMPLETED_ANIM_SCALE = 1.2;
	private const float ITEM_ICON_SCALE = 1.2;
	private const float COMPLETED_ANIM_DURATION = 0.3;
	private const float REDDOT_PULSE_MIN = 0.8;
	private const float REDDOT_PULSE_MAX = 1;
	private const float REDDOT_PULSE_DURATION = 0.5;
	private DrawShopTowerRewardDesc m_RewardDesc; // 0xB0
	private uint m_ChestId; // 0xB8
	private uint m_CdtValue; // 0xBC
	private bool m_IsCompleted; // 0xC0
	private bool m_IsClaimed; // 0xC1
	private bool m_IsClaimable; // 0xC2
	private bool m_IsRareReward; // 0xC3
	private int m_ProgressBarIndex; // 0xC4
	private UIModelDrawShop m_ModelDrawShop; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private BaseItemInfo m_ItemInfo; // 0xD8
	protected UIDrawShopUnlimitedCardPoolItemView m_View; // 0xE0
	private Coroutine m_ShakeCoroutine; // 0xE8
	private Coroutine m_RedDotPulseCoroutine; // 0xF0
	private Coroutine m_CompletedAnimCoroutine; // 0xF8
	private Vector3 m_OriginalLocalPosition; // 0x100
	private Vector3 m_OriginalLocalScale; // 0x10C
	private Action<int, DrawShopTowerRewardDesc> m_ClickCallback; // 0x118
	private GameObject m_CompletedVFX; // 0x120
	private GameObject m_RareRewardVFX; // 0x128
	private GameObject m_ClaimableVFX; // 0x130
	private bool m_IsPendingClaim; // 0x138
	private readonly Dictionary<VFXCreateHelper, ResourceID> m_CardPoolBigPrizeVFXResIds; // 0x140

	// Properties
	public bool IsClaimable { get; }
	public bool IsClaimed { get; }
	public bool IsRareReward { get; }

	// Methods

	// RVA: 0x3072A30 Offset: 0x3072A30 VA: 0x3072A30
	public bool get_IsClaimable() { }

	// RVA: 0x3072A90 Offset: 0x3072A90 VA: 0x3072A90
	public bool get_IsClaimed() { }

	// RVA: 0x3072AF0 Offset: 0x3072AF0 VA: 0x3072AF0
	public bool get_IsRareReward() { }

	// RVA: 0x3072B50 Offset: 0x3072B50 VA: 0x3072B50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3072ED4 Offset: 0x3072ED4 VA: 0x3072ED4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30733A4 Offset: 0x30733A4 VA: 0x30733A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3073458 Offset: 0x3073458 VA: 0x3073458
	public void SetItemIndex(int index) { }

	// RVA: 0x30734C0 Offset: 0x30734C0 VA: 0x30734C0
	public void SetClickCallback(Action<int, DrawShopTowerRewardDesc> callback) { }

	// RVA: 0x3073530 Offset: 0x3073530 VA: 0x3073530
	public void SetViewData(DrawShopTowerRewardDesc rewardDesc, uint chestId) { }

	// RVA: 0x30748E4 Offset: 0x30748E4 VA: 0x30748E4
	private void RefreshMaxState() { }

	// RVA: 0x30746F0 Offset: 0x30746F0 VA: 0x30746F0
	private void RefreshBigRewardState() { }

	// RVA: 0x307485C Offset: 0x307485C VA: 0x307485C
	private void RefreshRedDotState() { }

	// RVA: 0x3074964 Offset: 0x3074964 VA: 0x3074964 Slot: 58
	protected virtual void RefreshQualityBG(uint quality) { }

	// RVA: 0x3073C58 Offset: 0x3073C58 VA: 0x3073C58
	private void RefreshQualityBGCdn(uint quality) { }

	// RVA: 0x3074BEC Offset: 0x3074BEC VA: 0x3074BEC
	private string GetQualityBgCdnUrl(uint quality) { }

	// RVA: 0x3072F48 Offset: 0x3072F48 VA: 0x3072F48
	private void StopCdnDownload() { }

	// RVA: 0x3073F74 Offset: 0x3073F74 VA: 0x3073F74
	private void RefreshOwnBgCdn() { }

	// RVA: 0x3074D98 Offset: 0x3074D98 VA: 0x3074D98
	private string GetOwnBgCdnUrl() { }

	// RVA: 0x307426C Offset: 0x307426C VA: 0x307426C
	private void RefreshClaimedStateGetCdn() { }

	// RVA: 0x3074E48 Offset: 0x3074E48 VA: 0x3074E48
	private string GetClaimedStateGetCdnUrl() { }

	// RVA: 0x3074564 Offset: 0x3074564 VA: 0x3074564
	private void RefreshCardPoolBigPrizeVFXResources() { }

	// RVA: 0x3075140 Offset: 0x3075140 VA: 0x3075140
	private void ApplyCardPoolBigPrizeVFX(VFXCreateHelper helper, ResourceID resId) { }

	// RVA: 0x3074EF8 Offset: 0x3074EF8 VA: 0x3074EF8
	private ResourceID GetVFXResourceID(string protocolVFXName, string localVFXName) { }

	// RVA: 0x3073BE4 Offset: 0x3073BE4 VA: 0x3073BE4
	private void RefreshItemSelectedState(bool isSelected) { }

	// RVA: 0x3072414 Offset: 0x3072414 VA: 0x3072414
	public void UpdateProgressState(bool isCompleted) { }

	// RVA: 0x307532C Offset: 0x307532C VA: 0x307532C
	public void SetClaimableState(bool isClaimable, bool isClaimed) { }

	// RVA: 0x30753B0 Offset: 0x30753B0 VA: 0x30753B0
	public void PlayShakeAnimation() { }

	// RVA: 0x307540C Offset: 0x307540C VA: 0x307540C
	public void StopShakeAnimation() { }

	// RVA: 0x3072478 Offset: 0x3072478 VA: 0x3072478
	public void PlayCompletedAnimation() { }

	// RVA: 0x3075510 Offset: 0x3075510 VA: 0x3075510
	public void HideRareRewardVfx() { }

	// RVA: 0x3073698 Offset: 0x3073698 VA: 0x3073698
	private void RefreshItemShow() { }

	// RVA: 0x30755EC Offset: 0x30755EC VA: 0x30755EC Slot: 59
	protected virtual BaseItemInfo CreateBaseItemInfo(DrawShopTowerRewardDesc rewardDesc) { }

	// RVA: 0x3073838 Offset: 0x3073838 VA: 0x3073838
	private void RefreshItemScale() { }

	// RVA: 0x30739C4 Offset: 0x30739C4 VA: 0x30739C4
	private void RefreshClaimableState() { }

	// RVA: 0x3073A9C Offset: 0x3073A9C VA: 0x3073A9C
	private void RefreshProgressState() { }

	// RVA: 0x3075A68 Offset: 0x3075A68 VA: 0x3075A68
	private void OnAwardBtnClick() { }

	// RVA: 0x3075CAC Offset: 0x3075CAC VA: 0x3075CAC
	private void ClaimTowerReward() { }

	// RVA: 0x3075D34 Offset: 0x3075D34 VA: 0x3075D34 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3075DF0 Offset: 0x3075DF0 VA: 0x3075DF0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3076034 Offset: 0x3076034 VA: 0x3076034
	private void RefreshOwnedStateOnInventoryChanged() { }

	// RVA: 0x3075FAC Offset: 0x3075FAC VA: 0x3075FAC
	private void OnTowerRewardClaimed() { }

	[IteratorStateMachine]
	// RVA: 0x3075468 Offset: 0x3075468 VA: 0x3075468
	private IEnumerator CompletedAnimationCoroutine() { }

	// RVA: 0x30757A0 Offset: 0x30757A0 VA: 0x30757A0
	private void StartRedDotPulse() { }

	// RVA: 0x3075914 Offset: 0x3075914 VA: 0x3075914
	private void StopRedDotPulse() { }

	[IteratorStateMachine]
	// RVA: 0x30760D4 Offset: 0x30760D4 VA: 0x30760D4
	private IEnumerator RedDotPulseCoroutine() { }

	// RVA: 0x30761A8 Offset: 0x30761A8 VA: 0x30761A8
	private void ShowCompletedVFX() { }

	// RVA: 0x3075998 Offset: 0x3075998 VA: 0x3075998
	private void ShowRareRewardVFX() { }

	// RVA: 0x30756BC Offset: 0x30756BC VA: 0x30756BC
	private void ShowClaimableVFX() { }

	// RVA: 0x3075830 Offset: 0x3075830 VA: 0x3075830
	private void HideClaimableVFX() { }

	// RVA: 0x3073120 Offset: 0x3073120 VA: 0x3073120
	private void ClearVFX() { }

	// RVA: 0x3076278 Offset: 0x3076278 VA: 0x3076278
	private void ClearCardPoolBigPrizeVFX(VFXCreateHelper helper) { }

	// RVA: 0x3076364 Offset: 0x3076364 VA: 0x3076364
	public void .ctor() { }

	// RVA: 0x307641C Offset: 0x307641C VA: 0x307641C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3076424 Offset: 0x3076424 VA: 0x3076424
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CompletedAnimationCoroutine>d__78 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20402
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopUnlimitedTokenTowerProgressItemController <>4__this; // 0x20
	private float <elapsed>5__2; // 0x28
	private Vector3 <originalScale>5__3; // 0x2C
	private Vector3 <targetScale>5__4; // 0x38
	private float <halfDuration>5__5; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30760A8 Offset: 0x30760A8 VA: 0x30760A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x307642C Offset: 0x307642C VA: 0x307642C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3076430 Offset: 0x3076430 VA: 0x3076430 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30766B0 Offset: 0x30766B0 VA: 0x30766B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30766B8 Offset: 0x30766B8 VA: 0x30766B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30766F8 Offset: 0x30766F8 VA: 0x30766F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RedDotPulseCoroutine>d__81 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20403
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopUnlimitedTokenTowerProgressItemController <>4__this; // 0x20
	private float <elapsed>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x307617C Offset: 0x307617C VA: 0x307617C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3076700 Offset: 0x3076700 VA: 0x3076700 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3076704 Offset: 0x3076704 VA: 0x3076704 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3076924 Offset: 0x3076924 VA: 0x3076924 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x307692C Offset: 0x307692C VA: 0x307692C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x307696C Offset: 0x307696C VA: 0x307696C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
