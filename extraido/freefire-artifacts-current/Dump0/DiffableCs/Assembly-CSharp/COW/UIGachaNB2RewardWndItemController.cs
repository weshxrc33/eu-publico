// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2RewardWndItemController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 14702
{

	// Fields
	private UIModelMall m_ModelMall; // 0xC8
	public UIGachaNB2RewardWndItemView m_View; // 0xD0
	private UIStandardItemMAXNB2Controller m_childController; // 0xD8
	public CommonRewardItemInfo m_Info; // 0xE0
	public OptionalBundleShowData m_OptionalBundleInfo; // 0xE8
	private bool isAvatarSelected; // 0xF0
	private bool isPetSelected; // 0xF1
	private bool isPetSkinSelected; // 0xF2
	private uint m_PermanentGrowAnimDC; // 0xF4
	private uint m_PermanentMergeAnimDC; // 0xF8
	private bool m_HasPlayedPermanentAnim; // 0xFC
	private float m_Step2Duration; // 0x100
	private float m_Step4Duration; // 0x104
	private static Color SixthB_UnPermanentIcon_Color; // 0x0
	private static Color SixthB_AfterLabel_Color; // 0x10
	private CommonRewardNoLimitData m_NoLimitData; // 0x108
	public int m_DataIndex; // 0x110
	private bool m_HasProcessBigRewardVFX; // 0x114
	private bool m_ItemAttributesPlayed; // 0x115
	private GameObject m_WeaponSkinMergeVFX; // 0x118
	private float m_WeaponSkinMergeVFXLength; // 0x120
	private const float WEAPONSKIN_MERGE_VFX_DEFAULT_LENGTH = 0.75;
	private Vector3 m_UpMoveContainerPos; // 0x124
	private bool m_CanEquip; // 0x130
	private uint m_RealItemId; // 0x134
	private UIGachaNB2RewardWndItemController.EquipmentState m_EquipmentState; // 0x138
	private UIGachaNB2RewardWndController m_CommonRewardWndController; // 0x140
	private bool m_LevelUpRewardItemVfxShowed; // 0x148
	private bool IsOwnedLabelEnable; // 0x149

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UIGachaNB2RewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x16AE89C Offset: 0x16AE89C VA: 0x16AE89C
	public bool get_CanEquip() { }

	// RVA: 0x16AE8F4 Offset: 0x16AE8F4 VA: 0x16AE8F4
	public uint get_RealItemID() { }

	// RVA: 0x16AE94C Offset: 0x16AE94C VA: 0x16AE94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x16AE9F8 Offset: 0x16AE9F8 VA: 0x16AE9F8
	private UIGachaNB2RewardWndController get_CommonRewardWndController() { }

	// RVA: 0x16AEB90 Offset: 0x16AEB90 VA: 0x16AEB90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16AF0DC Offset: 0x16AF0DC VA: 0x16AF0DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x16AF138 Offset: 0x16AF138 VA: 0x16AF138 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16AEF34 Offset: 0x16AEF34 VA: 0x16AEF34
	private void SetupDefaultState() { }

	// RVA: 0x16AF440 Offset: 0x16AF440 VA: 0x16AF440
	private void OnButtonCantSelectClick() { }

	// RVA: 0x16AF520 Offset: 0x16AF520 VA: 0x16AF520
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D7D40 Offset: 0x79D7D40 VA: 0x79D7D40
	|-UIGachaNB2RewardWndItemController.SetViewInfo<object>
	*/

	// RVA: 0x16AF600 Offset: 0x16AF600 VA: 0x16AF600 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x16B05A0 Offset: 0x16B05A0 VA: 0x16B05A0
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x16AFF88 Offset: 0x16AFF88 VA: 0x16AFF88
	public void ProcessPermanentView() { }

	// RVA: 0x16AF8F8 Offset: 0x16AF8F8 VA: 0x16AF8F8
	public void SetViewInfo(CommonRewardItemInfo info, UICommonRewardWndController.WndStyleEnum style = 0, bool useNewItem = false) { }

	// RVA: 0x16B11B8 Offset: 0x16B11B8 VA: 0x16B11B8
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D7B5C Offset: 0x79D7B5C VA: 0x79D7B5C
	|-UIGachaNB2RewardWndItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x16AFBE0 Offset: 0x16AFBE0 VA: 0x16AFBE0
	public void ShowView(UICommonRewardWndController.WndStyleEnum style) { }

	// RVA: 0x16AF204 Offset: 0x16AF204 VA: 0x16AF204
	public void SetToggleVisible(bool v) { }

	// RVA: 0x16B14A4 Offset: 0x16B14A4 VA: 0x16B14A4
	private void SetRewardToggleRootActive(bool active) { }

	// RVA: 0x16B1364 Offset: 0x16B1364 VA: 0x16B1364
	public void SetCantSeletedVisible() { }

	// RVA: 0x16B1608 Offset: 0x16B1608 VA: 0x16B1608
	public void SetToggleCheckState() { }

	// RVA: 0x16B1814 Offset: 0x16B1814 VA: 0x16B1814
	public void SetToggleUnCheckState() { }

	// RVA: 0x16B1880 Offset: 0x16B1880 VA: 0x16B1880
	public void SetToggleEquippedState() { }

	// RVA: 0x16AFDC8 Offset: 0x16AFDC8 VA: 0x16AFDC8
	public void RefreshToggleState(int index) { }

	// RVA: 0x16B0284 Offset: 0x16B0284 VA: 0x16B0284
	private void RefreshClanPrivilege(CommonRewardItemInfo info) { }

	// RVA: 0x16B0D94 Offset: 0x16B0D94 VA: 0x16B0D94
	private void SetRealItemID() { }

	// RVA: 0x16B12E4 Offset: 0x16B12E4 VA: 0x16B12E4
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x16B0E00 Offset: 0x16B0E00 VA: 0x16B0E00
	private bool IsCanEquip() { }

	// RVA: 0x16B18F4 Offset: 0x16B18F4 VA: 0x16B18F4
	private void CheckIsLevelUpNewCharacter() { }

	// RVA: 0x16B1674 Offset: 0x16B1674 VA: 0x16B1674
	public void SetToggleValue(bool v) { }

	// RVA: 0x16B1948 Offset: 0x16B1948 VA: 0x16B1948
	public void ChangeItemState(bool show) { }

	// RVA: 0x16B1A18 Offset: 0x16B1A18 VA: 0x16B1A18
	public uint GetItemInfoID() { }

	// RVA: 0x16AED90 Offset: 0x16AED90 VA: 0x16AED90
	private void AddEventDelegate() { }

	// RVA: 0x16B1A90 Offset: 0x16B1A90 VA: 0x16B1A90
	private void OnClickTipsBtn() { }

	// RVA: 0x16B1BB4 Offset: 0x16B1BB4 VA: 0x16B1BB4
	private void OnGotoPageBtnClick() { }

	// RVA: 0x16B1FAC Offset: 0x16B1FAC VA: 0x16B1FAC
	private void OnClickPreviewBtn() { }

	// RVA: 0x16B2184 Offset: 0x16B2184 VA: 0x16B2184
	private void OnToggleSelected() { }

	// RVA: 0x16B21DC Offset: 0x16B21DC VA: 0x16B21DC
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x16B25CC Offset: 0x16B25CC VA: 0x16B25CC
	private void OnOptionalToggleSelected() { }

	// RVA: 0x16B2620 Offset: 0x16B2620 VA: 0x16B2620
	public void RefreshOptionalToggle(uint count, bool useNoTween = false) { }

	// RVA: 0x16B2690 Offset: 0x16B2690 VA: 0x16B2690
	public void RefreshCurOptionalToggle(bool useNoTween = false) { }

	// RVA: 0x16B16E8 Offset: 0x16B16E8 VA: 0x16B16E8
	private void RefreshUI() { }

	// RVA: 0x16B1E64 Offset: 0x16B1E64 VA: 0x16B1E64
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x16B1EF4 Offset: 0x16B1EF4 VA: 0x16B1EF4
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B26EC Offset: 0x16B26EC VA: 0x16B26EC
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B27C8 Offset: 0x16B27C8 VA: 0x16B27C8
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B1110 Offset: 0x16B1110 VA: 0x16B1110
	private void RefreshGotoGroup() { }

	// RVA: 0x16B2880 Offset: 0x16B2880 VA: 0x16B2880
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x16B1164 Offset: 0x16B1164 VA: 0x16B1164
	private void CheckAndRefreshUsedStatus() { }

	// RVA: 0x16B2948 Offset: 0x16B2948 VA: 0x16B2948
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x16B29BC Offset: 0x16B29BC VA: 0x16B29BC
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x16B2A44 Offset: 0x16B2A44 VA: 0x16B2A44
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x16B2AA8 Offset: 0x16B2AA8 VA: 0x16B2AA8
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x16B2F14 Offset: 0x16B2F14 VA: 0x16B2F14
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x16B018C Offset: 0x16B018C VA: 0x16B018C
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x16B30E0 Offset: 0x16B30E0 VA: 0x16B30E0
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x16B0A50 Offset: 0x16B0A50 VA: 0x16B0A50
	private void SetPermanentView() { }

	// RVA: 0x16B0688 Offset: 0x16B0688 VA: 0x16B0688
	private void HideWeaponPermanentView() { }

	// RVA: 0x16B33EC Offset: 0x16B33EC VA: 0x16B33EC
	private void HideExpireTimeLabel() { }

	// RVA: 0x16B07D8 Offset: 0x16B07D8 VA: 0x16B07D8
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x16B34C0 Offset: 0x16B34C0 VA: 0x16B34C0
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x16B0930 Offset: 0x16B0930 VA: 0x16B0930
	private void StartPermanentGrow() { }

	// RVA: 0x16B3A54 Offset: 0x16B3A54 VA: 0x16B3A54
	private void ModifyUnPermanentColor() { }

	// RVA: 0x16B3594 Offset: 0x16B3594 VA: 0x16B3594
	public void StartPermanentStep1() { }

	// RVA: 0x16B3AA8 Offset: 0x16B3AA8 VA: 0x16B3AA8
	public void StartPermanentStep2() { }

	// RVA: 0x16B3D10 Offset: 0x16B3D10 VA: 0x16B3D10
	public void StartPermanentStep4() { }

	// RVA: 0x16B3EDC Offset: 0x16B3EDC VA: 0x16B3EDC
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x16B3C34 Offset: 0x16B3C34 VA: 0x16B3C34
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x16B3FF4 Offset: 0x16B3FF4 VA: 0x16B3FF4
	public void SetMoveContainerPosition(bool isKeepOriginPos = true) { }

	// RVA: 0x16B40EC Offset: 0x16B40EC VA: 0x16B40EC Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x16B4290 Offset: 0x16B4290 VA: 0x16B4290 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x16B4320 Offset: 0x16B4320 VA: 0x16B4320 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x16B43B0 Offset: 0x16B43B0 VA: 0x16B43B0
	public void BindDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x16B4424 Offset: 0x16B4424 VA: 0x16B4424
	public void .ctor() { }

	// RVA: 0x16B4450 Offset: 0x16B4450 VA: 0x16B4450
	private static void .cctor() { }

	// RVA: 0x16B44AC Offset: 0x16B44AC VA: 0x16B44AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16B44B4 Offset: 0x16B44B4 VA: 0x16B44B4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x16B44BC Offset: 0x16B44BC VA: 0x16B44BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 14699
{

	// Fields
	public int value__; // 0x0
	public const UIGachaNB2RewardWndItemController.EquipmentState STATE_NONE = 0;
	public const UIGachaNB2RewardWndItemController.EquipmentState STATE_CHECK = 1;
	public const UIGachaNB2RewardWndItemController.EquipmentState STATE_UNCHECK = 2;
	public const UIGachaNB2RewardWndItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 14700
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x16B18EC Offset: 0x16B18EC VA: 0x16B18EC
	public void .ctor() { }

	// RVA: 0x16B44C4 Offset: 0x16B44C4 VA: 0x16B44C4
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__101 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14701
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
	// RVA: 0x16B3FC8 Offset: 0x16B3FC8 VA: 0x16B3FC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16B44F4 Offset: 0x16B44F4 VA: 0x16B44F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16B44F8 Offset: 0x16B44F8 VA: 0x16B44F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16B4618 Offset: 0x16B4618 VA: 0x16B4618 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16B4620 Offset: 0x16B4620 VA: 0x16B4620 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16B4660 Offset: 0x16B4660 VA: 0x16B4660 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
