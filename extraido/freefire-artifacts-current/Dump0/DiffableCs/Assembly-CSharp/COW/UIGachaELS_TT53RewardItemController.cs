// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53RewardItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 20626
{

	// Fields
	private UIModelMall m_ModelMall; // 0xB0
	public UIGachaELS_TT53RewardItemView m_View; // 0xB8
	private UIStandardItemMAXBController m_childController; // 0xC0
	public CommonRewardItemInfo m_Info; // 0xC8
	public OptionalBundleShowData m_OptionalBundleInfo; // 0xD0
	private bool isAvatarSelected; // 0xD8
	private bool isPetSelected; // 0xD9
	private bool isPetSkinSelected; // 0xDA
	private uint m_PermanentGrowAnimDC; // 0xDC
	private uint m_PermanentMergeAnimDC; // 0xE0
	private bool m_HasPlayedPermanentAnim; // 0xE4
	private float m_Step2Duration; // 0xE8
	private float m_Step4Duration; // 0xEC
	private static Color SixthB_UnPermanentIcon_Color; // 0x0
	private static Color SixthB_AfterLabel_Color; // 0x10
	private CommonRewardNoLimitData m_NoLimitData; // 0xF0
	public int m_DataIndex; // 0xF8
	private bool m_HasProcessBigRewardVFX; // 0xFC
	private bool m_ItemAttributesPlayed; // 0xFD
	private bool m_IsVoucher2; // 0xFE
	private GameObject m_WeaponSkinMergeVFX; // 0x100
	private float m_WeaponSkinMergeVFXLength; // 0x108
	private const float WEAPONSKIN_MERGE_VFX_DEFAULT_LENGTH = 0.75;
	private HashSet<int> m_BundleOpenedVFXSet; // 0x110
	private GameObject m_BGUIFX; // 0x118
	private GameObject m_QualityUIFX; // 0x120
	private bool m_CanEquip; // 0x128
	private uint m_RealItemId; // 0x12C
	private UIGachaELS_TT53RewardItemController.EquipmentState m_EquipmentState; // 0x130
	private UIGachaELS_TT53RewardWndController m_CommonRewardWndController; // 0x138
	private bool m_LevelUpRewardItemVfxShowed; // 0x140
	private bool IsOwnedLabelEnable; // 0x141

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UIGachaELS_TT53RewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x31933CC Offset: 0x31933CC VA: 0x31933CC
	public bool get_CanEquip() { }

	// RVA: 0x319342C Offset: 0x319342C VA: 0x319342C
	public uint get_RealItemID() { }

	// RVA: 0x319348C Offset: 0x319348C VA: 0x319348C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3193540 Offset: 0x3193540 VA: 0x3193540
	private UIGachaELS_TT53RewardWndController get_CommonRewardWndController() { }

	// RVA: 0x319376C Offset: 0x319376C VA: 0x319376C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3193F68 Offset: 0x3193F68 VA: 0x3193F68 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3193FCC Offset: 0x3193FCC VA: 0x3193FCC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3193CD0 Offset: 0x3193CD0 VA: 0x3193CD0
	private void SetupDefaultState() { }

	// RVA: 0x3194410 Offset: 0x3194410 VA: 0x3194410
	private void OnButtonCantSelectClick() { }

	// RVA: 0x31944F8 Offset: 0x31944F8 VA: 0x31944F8
	private void VoucherCarousel() { }

	// RVA: 0x3194730 Offset: 0x3194730 VA: 0x3194730
	private void OnGoVaultBtnClick() { }

	// RVA: 0x31948F4 Offset: 0x31948F4 VA: 0x31948F4
	private void OnGoWeaponBtnClick() { }

	// RVA: 0x3194AEC Offset: 0x3194AEC VA: 0x3194AEC
	private void OnGoPhotoGroupBtnClick() { }

	// RVA: 0x3194CB0 Offset: 0x3194CB0 VA: 0x3194CB0
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D739C Offset: 0x79D739C VA: 0x79D739C
	|-UIGachaELS_TT53RewardItemController.SetViewInfo<object>
	*/

	// RVA: 0x3194D90 Offset: 0x3194D90 VA: 0x3194D90
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x3195A18 Offset: 0x3195A18 VA: 0x3195A18
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x3195C30 Offset: 0x3195C30 VA: 0x3195C30
	public void TryShowBeforeOpenBundleVFX() { }

	// RVA: 0x3195B00 Offset: 0x3195B00 VA: 0x3195B00
	private void TryShowAfterOpenBundleVFX(bool show, int data_index) { }

	// RVA: 0x319571C Offset: 0x319571C VA: 0x319571C
	public void ProcessPermanentView() { }

	// RVA: 0x31950DC Offset: 0x31950DC VA: 0x31950DC
	public void SetViewInfo(CommonRewardItemInfo info, bool useNewItem = false) { }

	// RVA: 0x3197140 Offset: 0x3197140 VA: 0x3197140
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D7250 Offset: 0x79D7250 VA: 0x79D7250
	|-UIGachaELS_TT53RewardItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x31953B8 Offset: 0x31953B8 VA: 0x31953B8
	public void ShowView() { }

	// RVA: 0x31940A0 Offset: 0x31940A0 VA: 0x31940A0
	public void SetToggleVisible(bool v) { }

	// RVA: 0x31972EC Offset: 0x31972EC VA: 0x31972EC
	public void SetCantSeletedVisible() { }

	// RVA: 0x319742C Offset: 0x319742C VA: 0x319742C
	private void SetGoVaultVisible() { }

	// RVA: 0x319756C Offset: 0x319756C VA: 0x319756C
	private void SetGoWeaponVisible() { }

	// RVA: 0x31976AC Offset: 0x31976AC VA: 0x31976AC
	private void SetGoPhotoGroupVisible() { }

	// RVA: 0x31977EC Offset: 0x31977EC VA: 0x31977EC
	public void SetToggleCheckState() { }

	// RVA: 0x31979F8 Offset: 0x31979F8 VA: 0x31979F8
	public void SetToggleUnCheckState() { }

	// RVA: 0x3197A64 Offset: 0x3197A64 VA: 0x3197A64
	public void SetToggleEquippedState() { }

	// RVA: 0x319555C Offset: 0x319555C VA: 0x319555C
	public void RefreshToggleState(int index) { }

	// RVA: 0x31963C0 Offset: 0x31963C0 VA: 0x31963C0
	private void SetRealItemID() { }

	// RVA: 0x319726C Offset: 0x319726C VA: 0x319726C
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x319642C Offset: 0x319642C VA: 0x319642C
	private bool IsCanEquip() { }

	// RVA: 0x3197858 Offset: 0x3197858 VA: 0x3197858
	public void SetToggleValue(bool v) { }

	// RVA: 0x3197AE0 Offset: 0x3197AE0 VA: 0x3197AE0
	public bool GetToggleActiveState() { }

	// RVA: 0x3197B5C Offset: 0x3197B5C VA: 0x3197B5C
	public void ChangeItemState(bool show) { }

	// RVA: 0x3197C84 Offset: 0x3197C84 VA: 0x3197C84
	public uint GetItemInfoID() { }

	// RVA: 0x31939D4 Offset: 0x31939D4 VA: 0x31939D4
	private void AddEventDelegate() { }

	// RVA: 0x3197D04 Offset: 0x3197D04 VA: 0x3197D04
	private void OnClickTipsBtn() { }

	// RVA: 0x3197E30 Offset: 0x3197E30 VA: 0x3197E30
	private void OnGotoPageBtnClick() { }

	// RVA: 0x3198238 Offset: 0x3198238 VA: 0x3198238
	private void OnClickPreviewBtn() { }

	// RVA: 0x3198418 Offset: 0x3198418 VA: 0x3198418
	private void OnToggleSelected() { }

	// RVA: 0x3198478 Offset: 0x3198478 VA: 0x3198478
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x31978CC Offset: 0x31978CC VA: 0x31978CC
	private void RefreshUI() { }

	// RVA: 0x31980E8 Offset: 0x31980E8 VA: 0x31980E8
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x3198178 Offset: 0x3198178 VA: 0x3198178
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x31988FC Offset: 0x31988FC VA: 0x31988FC
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x31989D8 Offset: 0x31989D8 VA: 0x31989D8
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x3196E50 Offset: 0x3196E50 VA: 0x3196E50
	private void RefreshGotoGroup() { }

	// RVA: 0x3198A90 Offset: 0x3198A90 VA: 0x3198A90
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x3198B60 Offset: 0x3198B60 VA: 0x3198B60
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x3198BD4 Offset: 0x3198BD4 VA: 0x3198BD4
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x3198CB8 Offset: 0x3198CB8 VA: 0x3198CB8
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x3198D1C Offset: 0x3198D1C VA: 0x3198D1C
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x3199188 Offset: 0x3199188 VA: 0x3199188
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x3195920 Offset: 0x3195920 VA: 0x3195920
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x3199354 Offset: 0x3199354 VA: 0x3199354
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x319607C Offset: 0x319607C VA: 0x319607C
	private void SetPermanentView() { }

	// RVA: 0x3195CB4 Offset: 0x3195CB4 VA: 0x3195CB4
	private void HideWeaponPermanentView() { }

	// RVA: 0x3199660 Offset: 0x3199660 VA: 0x3199660
	private void HideExpireTimeLabel() { }

	// RVA: 0x3195E04 Offset: 0x3195E04 VA: 0x3195E04
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x3199734 Offset: 0x3199734 VA: 0x3199734
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x3195F5C Offset: 0x3195F5C VA: 0x3195F5C
	private void StartPermanentGrow() { }

	// RVA: 0x3199CC8 Offset: 0x3199CC8 VA: 0x3199CC8
	private void ModifyUnPermanentColor() { }

	// RVA: 0x3199808 Offset: 0x3199808 VA: 0x3199808
	public void StartPermanentStep1() { }

	// RVA: 0x3199D1C Offset: 0x3199D1C VA: 0x3199D1C
	public void StartPermanentStep2() { }

	// RVA: 0x3199F84 Offset: 0x3199F84 VA: 0x3199F84
	public void StartPermanentStep4() { }

	// RVA: 0x319A150 Offset: 0x319A150 VA: 0x319A150
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x3199EA8 Offset: 0x3199EA8 VA: 0x3199EA8
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x319A268 Offset: 0x319A268 VA: 0x319A268 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x319A2FC Offset: 0x319A2FC VA: 0x319A2FC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x319A394 Offset: 0x319A394 VA: 0x319A394 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x319673C Offset: 0x319673C VA: 0x319673C
	private void SetQualityBG() { }

	// RVA: 0x3196A68 Offset: 0x3196A68 VA: 0x3196A68
	private void SetUIFX() { }

	// RVA: 0x3196DC4 Offset: 0x3196DC4 VA: 0x3196DC4
	private void SetLimitAndQuantityLabel() { }

	// RVA: 0x319A42C Offset: 0x319A42C VA: 0x319A42C
	public void .ctor() { }

	// RVA: 0x319A4F8 Offset: 0x319A4F8 VA: 0x319A4F8
	private static void .cctor() { }

	// RVA: 0x319A554 Offset: 0x319A554 VA: 0x319A554
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x319A55C Offset: 0x319A55C VA: 0x319A55C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x319A564 Offset: 0x319A564 VA: 0x319A564
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 20623
{

	// Fields
	public int value__; // 0x0
	public const UIGachaELS_TT53RewardItemController.EquipmentState STATE_NONE = 0;
	public const UIGachaELS_TT53RewardItemController.EquipmentState STATE_CHECK = 1;
	public const UIGachaELS_TT53RewardItemController.EquipmentState STATE_UNCHECK = 2;
	public const UIGachaELS_TT53RewardItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 20624
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x3197AD8 Offset: 0x3197AD8 VA: 0x3197AD8
	public void .ctor() { }

	// RVA: 0x319A56C Offset: 0x319A56C VA: 0x319A56C
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__107 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20625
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
	// RVA: 0x319A23C Offset: 0x319A23C VA: 0x319A23C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319A59C Offset: 0x319A59C VA: 0x319A59C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319A5A0 Offset: 0x319A5A0 VA: 0x319A5A0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319A6C0 Offset: 0x319A6C0 VA: 0x319A6C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319A6C8 Offset: 0x319A6C8 VA: 0x319A6C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319A708 Offset: 0x319A708 VA: 0x319A708 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
