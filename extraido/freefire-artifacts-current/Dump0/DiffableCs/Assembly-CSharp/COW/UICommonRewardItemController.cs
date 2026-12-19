// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonRewardItemController : UIEasyListItemController // TypeDefIndex: 20201
{

	// Fields
	private UIModelMall m_ModelMall; // 0xC8
	public UICommonRewardItemView m_View; // 0xD0
	private UIStandardItemMAXBController m_childController; // 0xD8
	public CommonRewardItemInfo m_Info; // 0xE0
	public OptionalBundleShowData m_OptionalBundleInfo; // 0xE8
	private bool isAvatarSelected; // 0xF0
	private bool isPetSelected; // 0xF1
	private bool isPetSkinSelected; // 0xF2
	private uint m_PermanentGrowAnimDC; // 0xF4
	private uint m_PermanentMergeAnimDC; // 0xF8
	private uint m_UpgradableCallSignAnimDC; // 0xFC
	private GameObject m_RankCallsignVfxGo; // 0x100
	private bool m_RankCallsignVfxPending; // 0x108
	private bool m_HasPlayedPermanentAnim; // 0x109
	private float m_Step2Duration; // 0x10C
	private float m_Step4Duration; // 0x110
	private static Color SixthB_UnPermanentIcon_Color; // 0x0
	private static Color SixthB_AfterLabel_Color; // 0x10
	private CommonRewardNoLimitData m_NoLimitData; // 0x118
	public int m_DataIndex; // 0x120
	private bool m_HasProcessBigRewardVFX; // 0x124
	private bool m_ItemAttributesPlayed; // 0x125
	private bool m_IsVoucher2; // 0x126
	private GameObject m_WeaponSkinMergeVFX; // 0x128
	private float m_WeaponSkinMergeVFXLength; // 0x130
	private const float WEAPONSKIN_MERGE_VFX_DEFAULT_LENGTH = 0.75;
	private HashSet<int> m_BundleOpenedVFXSet; // 0x138
	private bool m_CanEquip; // 0x140
	private uint m_RealItemId; // 0x144
	private UICommonRewardItemController.EquipmentState m_EquipmentState; // 0x148
	private UICommonRewardWndController m_CommonRewardWndController; // 0x150
	private const string RankCallsignVfxUpgradeName = "UIFX_INFOBOARD_RANK2027_UPGLOW";
	private bool m_LevelUpRewardItemVfxShowed; // 0x158
	private bool IsOwnedLabelEnable; // 0x159

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UICommonRewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x2FB1614 Offset: 0x2FB1614 VA: 0x2FB1614
	public bool get_CanEquip() { }

	// RVA: 0x2FB1674 Offset: 0x2FB1674 VA: 0x2FB1674
	public uint get_RealItemID() { }

	// RVA: 0x2FB16D4 Offset: 0x2FB16D4 VA: 0x2FB16D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FB1780 Offset: 0x2FB1780 VA: 0x2FB1780
	private UICommonRewardWndController get_CommonRewardWndController() { }

	// RVA: 0x2FB1918 Offset: 0x2FB1918 VA: 0x2FB1918 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FB2250 Offset: 0x2FB2250 VA: 0x2FB2250 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2FB22B4 Offset: 0x2FB22B4 VA: 0x2FB22B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FB1F24 Offset: 0x2FB1F24 VA: 0x2FB1F24
	private void SetupDefaultState() { }

	// RVA: 0x2FB2BB8 Offset: 0x2FB2BB8 VA: 0x2FB2BB8
	private void OnButtonCantSelectClick() { }

	// RVA: 0x2FB2CA0 Offset: 0x2FB2CA0 VA: 0x2FB2CA0
	private void VoucherCarousel() { }

	// RVA: 0x2FB2ED8 Offset: 0x2FB2ED8 VA: 0x2FB2ED8
	private void OnGoVaultBtnClick() { }

	// RVA: 0x2FB309C Offset: 0x2FB309C VA: 0x2FB309C
	private void OnGoWeaponBtnClick() { }

	// RVA: 0x2FB3294 Offset: 0x2FB3294 VA: 0x2FB3294
	private void OnGoPhotoGroupBtnClick() { }

	// RVA: 0x2FB3458 Offset: 0x2FB3458 VA: 0x2FB3458
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CED7C Offset: 0x79CED7C VA: 0x79CED7C
	|-UICommonRewardItemController.SetViewInfo<object>
	*/

	// RVA: 0x2FB3538 Offset: 0x2FB3538 VA: 0x2FB3538 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2FB2914 Offset: 0x2FB2914 VA: 0x2FB2914
	private void RefreshIchisTierBadge(CommonRewardItemInfo itemInfo) { }

	// RVA: 0x2FB46A4 Offset: 0x2FB46A4 VA: 0x2FB46A4
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x2FB48CC Offset: 0x2FB48CC VA: 0x2FB48CC
	public void TryShowBeforeOpenBundleVFX() { }

	// RVA: 0x2FB4794 Offset: 0x2FB4794 VA: 0x2FB4794
	private void TryShowAfterOpenBundleVFX(bool show, int data_index) { }

	// RVA: 0x2FB4070 Offset: 0x2FB4070 VA: 0x2FB4070
	public void ProcessPermanentView() { }

	// RVA: 0x2FB3998 Offset: 0x2FB3998 VA: 0x2FB3998
	public void SetViewInfo(CommonRewardItemInfo info, UICommonRewardWndController.WndStyleEnum style = 0, bool useNewItem = false) { }

	// RVA: 0x2FB5984 Offset: 0x2FB5984 VA: 0x2FB5984
	private void RefreshUpgradableCallSign() { }

	// RVA: 0x2FB5DF4 Offset: 0x2FB5DF4 VA: 0x2FB5DF4
	private void PlayRankCallsignVfx(bool justUpgraded, RankCallsignAwardProgressData data) { }

	// RVA: 0x2FB6000 Offset: 0x2FB6000 VA: 0x2FB6000
	private void PlayRankCallsignTuoWeiFly() { }

	// RVA: 0x2FB66F4 Offset: 0x2FB66F4 VA: 0x2FB66F4
	private void OnRankCallsignTuoWeiFlyFinished() { }

	// RVA: 0x2FB65F0 Offset: 0x2FB65F0 VA: 0x2FB65F0
	private Vector3 GetRankCallsignIconWorldPos() { }

	// RVA: 0x2FB6754 Offset: 0x2FB6754 VA: 0x2FB6754
	private void SpawnRankCallsignVfx(string vfxName) { }

	// RVA: 0x2FB6A4C Offset: 0x2FB6A4C VA: 0x2FB6A4C
	private void RevealUpgradedRankCallsign(RankCallsignAwardProgressData data) { }

	// RVA: 0x2FB23B4 Offset: 0x2FB23B4 VA: 0x2FB23B4
	private void DestroyRankCallsignVfx() { }

	// RVA: 0x2FB24B4 Offset: 0x2FB24B4 VA: 0x2FB24B4
	private void NotifyRankCallsignVfxFinishedIfPending() { }

	// RVA: 0x2FB5D00 Offset: 0x2FB5D00 VA: 0x2FB5D00
	private void ShowCallSignStageIcon(RankCallsignAwardDesc desc) { }

	// RVA: 0x2FB6C34 Offset: 0x2FB6C34 VA: 0x2FB6C34
	private void ShowCallSignHeadPic(uint headPicItemId) { }

	// RVA: 0x2FB5858 Offset: 0x2FB5858 VA: 0x2FB5858
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CEB6C Offset: 0x79CEB6C VA: 0x79CEB6C
	|-UICommonRewardItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x2FB3CA0 Offset: 0x2FB3CA0 VA: 0x2FB3CA0
	public void ShowView(UICommonRewardWndController.WndStyleEnum style) { }

	// RVA: 0x2FB25A4 Offset: 0x2FB25A4 VA: 0x2FB25A4
	public void SetToggleVisible(bool v) { }

	// RVA: 0x2FB6DE8 Offset: 0x2FB6DE8 VA: 0x2FB6DE8
	public void SetCantSeletedVisible() { }

	// RVA: 0x2FB6F28 Offset: 0x2FB6F28 VA: 0x2FB6F28
	private void SetGoVaultVisible() { }

	// RVA: 0x2FB7068 Offset: 0x2FB7068 VA: 0x2FB7068
	private void SetGoWeaponVisible() { }

	// RVA: 0x2FB71A8 Offset: 0x2FB71A8 VA: 0x2FB71A8
	private void SetGoPhotoGroupVisible() { }

	// RVA: 0x2FB6BC8 Offset: 0x2FB6BC8 VA: 0x2FB6BC8
	public void SetToggleCheckState() { }

	// RVA: 0x2FB7488 Offset: 0x2FB7488 VA: 0x2FB7488
	public void SetToggleUnCheckState() { }

	// RVA: 0x2FB74F4 Offset: 0x2FB74F4 VA: 0x2FB74F4
	public void SetToggleEquippedState() { }

	// RVA: 0x2FB3EB0 Offset: 0x2FB3EB0 VA: 0x2FB3EB0
	public void RefreshToggleState(int index) { }

	// RVA: 0x2FB4380 Offset: 0x2FB4380 VA: 0x2FB4380
	private void RefreshClanPrivilege(CommonRewardItemInfo info) { }

	// RVA: 0x2FB5074 Offset: 0x2FB5074 VA: 0x2FB5074
	private void SetRealItemID() { }

	// RVA: 0x2FB6D68 Offset: 0x2FB6D68 VA: 0x2FB6D68
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x2FB50E0 Offset: 0x2FB50E0 VA: 0x2FB50E0
	private bool IsCanEquip() { }

	// RVA: 0x2FB5C04 Offset: 0x2FB5C04 VA: 0x2FB5C04
	private void CheckIsLevelUpNewCharacter() { }

	// RVA: 0x2FB72E8 Offset: 0x2FB72E8 VA: 0x2FB72E8
	public void SetToggleValue(bool v) { }

	// RVA: 0x2FB7570 Offset: 0x2FB7570 VA: 0x2FB7570
	public bool GetToggleActiveState() { }

	// RVA: 0x2FB75EC Offset: 0x2FB75EC VA: 0x2FB75EC
	public void ChangeItemState(bool show) { }

	// RVA: 0x2FB7714 Offset: 0x2FB7714 VA: 0x2FB7714
	public uint GetItemInfoID() { }

	// RVA: 0x2FB1B80 Offset: 0x2FB1B80 VA: 0x2FB1B80
	private void AddEventDelegate() { }

	// RVA: 0x2FB7794 Offset: 0x2FB7794 VA: 0x2FB7794
	private void OnClickTipsBtn() { }

	// RVA: 0x2FB78C0 Offset: 0x2FB78C0 VA: 0x2FB78C0
	private void OnGotoPageBtnClick() { }

	// RVA: 0x2FB7CC8 Offset: 0x2FB7CC8 VA: 0x2FB7CC8
	private void OnClickPreviewBtn() { }

	// RVA: 0x2FB7F58 Offset: 0x2FB7F58 VA: 0x2FB7F58
	private void OnToggleSelected() { }

	// RVA: 0x2FB7FB8 Offset: 0x2FB7FB8 VA: 0x2FB7FB8
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x2FB843C Offset: 0x2FB843C VA: 0x2FB843C
	private void OnOptionalToggleSelected() { }

	// RVA: 0x2FB8704 Offset: 0x2FB8704 VA: 0x2FB8704
	public void RefreshOptionalToggle(uint count, bool useNoTween = false) { }

	// RVA: 0x2FB8888 Offset: 0x2FB8888 VA: 0x2FB8888
	public void RefreshCurOptionalToggle(bool useNoTween = false) { }

	// RVA: 0x2FB735C Offset: 0x2FB735C VA: 0x2FB735C
	private void RefreshUI() { }

	// RVA: 0x2FB7B78 Offset: 0x2FB7B78 VA: 0x2FB7B78
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x2FB7C08 Offset: 0x2FB7C08 VA: 0x2FB7C08
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x2FB8C10 Offset: 0x2FB8C10 VA: 0x2FB8C10
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x2FB8CEC Offset: 0x2FB8CEC VA: 0x2FB8CEC
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x2FB5464 Offset: 0x2FB5464 VA: 0x2FB5464
	private void RefreshGotoGroup() { }

	// RVA: 0x2FB8DA4 Offset: 0x2FB8DA4 VA: 0x2FB8DA4
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x2FB57A4 Offset: 0x2FB57A4 VA: 0x2FB57A4
	private void CheckAndRefreshUsedStatus() { }

	// RVA: 0x2FB8E6C Offset: 0x2FB8E6C VA: 0x2FB8E6C
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x2FB8EE8 Offset: 0x2FB8EE8 VA: 0x2FB8EE8
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x2FB8FD4 Offset: 0x2FB8FD4 VA: 0x2FB8FD4
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x2FB9040 Offset: 0x2FB9040 VA: 0x2FB9040
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x2FB9360 Offset: 0x2FB9360 VA: 0x2FB9360
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x2FB4278 Offset: 0x2FB4278 VA: 0x2FB4278
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x2FB9534 Offset: 0x2FB9534 VA: 0x2FB9534
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x2FB4D28 Offset: 0x2FB4D28 VA: 0x2FB4D28
	private void SetPermanentView() { }

	// RVA: 0x2FB4948 Offset: 0x2FB4948 VA: 0x2FB4948
	private void HideWeaponPermanentView() { }

	// RVA: 0x2FB9848 Offset: 0x2FB9848 VA: 0x2FB9848
	private void HideExpireTimeLabel() { }

	// RVA: 0x2FB4AA0 Offset: 0x2FB4AA0 VA: 0x2FB4AA0
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x2FB9924 Offset: 0x2FB9924 VA: 0x2FB9924
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x2FB4C00 Offset: 0x2FB4C00 VA: 0x2FB4C00
	private void StartPermanentGrow() { }

	// RVA: 0x2FB9ECC Offset: 0x2FB9ECC VA: 0x2FB9ECC
	private void ModifyUnPermanentColor() { }

	// RVA: 0x2FB9A00 Offset: 0x2FB9A00 VA: 0x2FB9A00
	public void StartPermanentStep1() { }

	// RVA: 0x2FB9F28 Offset: 0x2FB9F28 VA: 0x2FB9F28
	public void StartPermanentStep2() { }

	// RVA: 0x2FBA1B4 Offset: 0x2FBA1B4 VA: 0x2FBA1B4
	public void StartPermanentStep4() { }

	// RVA: 0x2FBA388 Offset: 0x2FBA388 VA: 0x2FBA388
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x2FBA0D0 Offset: 0x2FBA0D0 VA: 0x2FBA0D0
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x2FBA4A8 Offset: 0x2FBA4A8 VA: 0x2FBA4A8
	public void .ctor() { }

	// RVA: 0x2FBA550 Offset: 0x2FBA550 VA: 0x2FBA550
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2FBA5AC Offset: 0x2FBA5AC VA: 0x2FBA5AC
	private void <PlayRankCallsignTuoWeiFly>b__60_0() { }

	[CompilerGenerated]
	// RVA: 0x2FBA5B4 Offset: 0x2FBA5B4 VA: 0x2FBA5B4
	private void <PlayRankCallsignTuoWeiFly>b__60_1() { }

	[CompilerGenerated]
	// RVA: 0x2FBA5BC Offset: 0x2FBA5BC VA: 0x2FBA5BC
	private void <PlayRankCallsignTuoWeiFly>b__60_2() { }

	// RVA: 0x2FBA620 Offset: 0x2FBA620 VA: 0x2FBA620
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FBA628 Offset: 0x2FBA628 VA: 0x2FBA628
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2FBA630 Offset: 0x2FBA630 VA: 0x2FBA630
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 20197
{

	// Fields
	public int value__; // 0x0
	public const UICommonRewardItemController.EquipmentState STATE_NONE = 0;
	public const UICommonRewardItemController.EquipmentState STATE_CHECK = 1;
	public const UICommonRewardItemController.EquipmentState STATE_UNCHECK = 2;
	public const UICommonRewardItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 20198
{

	// Fields
	public UICommonRewardItemController <>4__this; // 0x10
	public bool justUpgraded; // 0x18
	public RankCallsignAwardProgressData capturedData; // 0x20
	public Action <>9__2; // 0x28
	public Action <>9__1; // 0x30

	// Methods

	// RVA: 0x2FB5FF8 Offset: 0x2FB5FF8 VA: 0x2FB5FF8
	public void .ctor() { }

	// RVA: 0x2FBA638 Offset: 0x2FBA638 VA: 0x2FBA638
	internal void <PlayRankCallsignVfx>b__0() { }

	// RVA: 0x2FBA780 Offset: 0x2FBA780 VA: 0x2FBA780
	internal void <PlayRankCallsignVfx>b__1() { }

	// RVA: 0x2FBA8D8 Offset: 0x2FBA8D8 VA: 0x2FBA8D8
	internal void <PlayRankCallsignVfx>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 20199
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x2FB7568 Offset: 0x2FB7568 VA: 0x2FB7568
	public void .ctor() { }

	// RVA: 0x2FBA8F4 Offset: 0x2FBA8F4 VA: 0x2FBA8F4
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__127 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20200
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProgressBar bar; // 0x20
	public float endValue; // 0x28
	public float duration; // 0x2C
	private float <startValue>5__2; // 0x30
	private float <startTime>5__3; // 0x34
	private float <percent>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FBA47C Offset: 0x2FBA47C VA: 0x2FBA47C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FBA924 Offset: 0x2FBA924 VA: 0x2FBA924 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FBA928 Offset: 0x2FBA928 VA: 0x2FBA928 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FBAA48 Offset: 0x2FBAA48 VA: 0x2FBAA48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FBAA50 Offset: 0x2FBAA50 VA: 0x2FBAA50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FBAA90 Offset: 0x2FBAA90 VA: 0x2FBAA90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
