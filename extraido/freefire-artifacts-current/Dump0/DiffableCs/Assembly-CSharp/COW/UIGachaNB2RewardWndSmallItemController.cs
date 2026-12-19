// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2RewardWndSmallItemController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 14706
{

	// Fields
	private UIModelMall m_ModelMall; // 0xC8
	public UIGachaNB2RewardWndSmallItemView m_View; // 0xD0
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
	private bool m_CanEquip; // 0x124
	private uint m_RealItemId; // 0x128
	private UIGachaNB2RewardWndSmallItemController.EquipmentState m_EquipmentState; // 0x12C
	private UIGachaNB2RewardWndController m_CommonRewardWndController; // 0x130
	private bool m_LevelUpRewardItemVfxShowed; // 0x138
	private bool IsOwnedLabelEnable; // 0x139

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UIGachaNB2RewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x16B4668 Offset: 0x16B4668 VA: 0x16B4668
	public bool get_CanEquip() { }

	// RVA: 0x16B46C0 Offset: 0x16B46C0 VA: 0x16B46C0
	public uint get_RealItemID() { }

	// RVA: 0x16B4718 Offset: 0x16B4718 VA: 0x16B4718
	public static ResourceID GetResourceID() { }

	// RVA: 0x16B47C4 Offset: 0x16B47C4 VA: 0x16B47C4
	private UIGachaNB2RewardWndController get_CommonRewardWndController() { }

	// RVA: 0x16B495C Offset: 0x16B495C VA: 0x16B495C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16B4EA8 Offset: 0x16B4EA8 VA: 0x16B4EA8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x16B4F04 Offset: 0x16B4F04 VA: 0x16B4F04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16B4D00 Offset: 0x16B4D00 VA: 0x16B4D00
	private void SetupDefaultState() { }

	// RVA: 0x16B520C Offset: 0x16B520C VA: 0x16B520C
	private void OnButtonCantSelectClick() { }

	// RVA: 0x16B52EC Offset: 0x16B52EC VA: 0x16B52EC
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D8204 Offset: 0x79D8204 VA: 0x79D8204
	|-UIGachaNB2RewardWndSmallItemController.SetViewInfo<object>
	*/

	// RVA: 0x16B53CC Offset: 0x16B53CC VA: 0x16B53CC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x16B636C Offset: 0x16B636C VA: 0x16B636C
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x16B5D54 Offset: 0x16B5D54 VA: 0x16B5D54
	public void ProcessPermanentView() { }

	// RVA: 0x16B56C4 Offset: 0x16B56C4 VA: 0x16B56C4
	public void SetViewInfo(CommonRewardItemInfo info, UICommonRewardWndController.WndStyleEnum style = 0, bool useNewItem = false) { }

	// RVA: 0x16B6F84 Offset: 0x16B6F84 VA: 0x16B6F84
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D8020 Offset: 0x79D8020 VA: 0x79D8020
	|-UIGachaNB2RewardWndSmallItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x16B59AC Offset: 0x16B59AC VA: 0x16B59AC
	public void ShowView(UICommonRewardWndController.WndStyleEnum style) { }

	// RVA: 0x16B4FD0 Offset: 0x16B4FD0 VA: 0x16B4FD0
	public void SetToggleVisible(bool v) { }

	// RVA: 0x16B7270 Offset: 0x16B7270 VA: 0x16B7270
	private void SetRewardToggleRootActive(bool active) { }

	// RVA: 0x16B7130 Offset: 0x16B7130 VA: 0x16B7130
	public void SetCantSeletedVisible() { }

	// RVA: 0x16B73D4 Offset: 0x16B73D4 VA: 0x16B73D4
	public void SetToggleCheckState() { }

	// RVA: 0x16B75E0 Offset: 0x16B75E0 VA: 0x16B75E0
	public void SetToggleUnCheckState() { }

	// RVA: 0x16B764C Offset: 0x16B764C VA: 0x16B764C
	public void SetToggleEquippedState() { }

	// RVA: 0x16B5B94 Offset: 0x16B5B94 VA: 0x16B5B94
	public void RefreshToggleState(int index) { }

	// RVA: 0x16B6050 Offset: 0x16B6050 VA: 0x16B6050
	private void RefreshClanPrivilege(CommonRewardItemInfo info) { }

	// RVA: 0x16B6B60 Offset: 0x16B6B60 VA: 0x16B6B60
	private void SetRealItemID() { }

	// RVA: 0x16B70B0 Offset: 0x16B70B0 VA: 0x16B70B0
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x16B6BCC Offset: 0x16B6BCC VA: 0x16B6BCC
	private bool IsCanEquip() { }

	// RVA: 0x16B76B8 Offset: 0x16B76B8 VA: 0x16B76B8
	private void CheckIsLevelUpNewCharacter() { }

	// RVA: 0x16B7440 Offset: 0x16B7440 VA: 0x16B7440
	public void SetToggleValue(bool v) { }

	// RVA: 0x16B770C Offset: 0x16B770C VA: 0x16B770C
	public void ChangeItemState(bool show) { }

	// RVA: 0x16B77DC Offset: 0x16B77DC VA: 0x16B77DC
	public uint GetItemInfoID() { }

	// RVA: 0x16B4B5C Offset: 0x16B4B5C VA: 0x16B4B5C
	private void AddEventDelegate() { }

	// RVA: 0x16B7854 Offset: 0x16B7854 VA: 0x16B7854
	private void OnClickTipsBtn() { }

	// RVA: 0x16B7978 Offset: 0x16B7978 VA: 0x16B7978
	private void OnGotoPageBtnClick() { }

	// RVA: 0x16B7D70 Offset: 0x16B7D70 VA: 0x16B7D70
	private void OnClickPreviewBtn() { }

	// RVA: 0x16B7F48 Offset: 0x16B7F48 VA: 0x16B7F48
	private void OnToggleSelected() { }

	// RVA: 0x16B7FA0 Offset: 0x16B7FA0 VA: 0x16B7FA0
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x16B8390 Offset: 0x16B8390 VA: 0x16B8390
	private void OnOptionalToggleSelected() { }

	// RVA: 0x16B83E4 Offset: 0x16B83E4 VA: 0x16B83E4
	public void RefreshOptionalToggle(uint count, bool useNoTween = false) { }

	// RVA: 0x16B8454 Offset: 0x16B8454 VA: 0x16B8454
	public void RefreshCurOptionalToggle(bool useNoTween = false) { }

	// RVA: 0x16B74B4 Offset: 0x16B74B4 VA: 0x16B74B4
	private void RefreshUI() { }

	// RVA: 0x16B7C28 Offset: 0x16B7C28 VA: 0x16B7C28
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x16B7CB8 Offset: 0x16B7CB8 VA: 0x16B7CB8
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B84B0 Offset: 0x16B84B0 VA: 0x16B84B0
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B858C Offset: 0x16B858C VA: 0x16B858C
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x16B6EDC Offset: 0x16B6EDC VA: 0x16B6EDC
	private void RefreshGotoGroup() { }

	// RVA: 0x16B8644 Offset: 0x16B8644 VA: 0x16B8644
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x16B6F30 Offset: 0x16B6F30 VA: 0x16B6F30
	private void CheckAndRefreshUsedStatus() { }

	// RVA: 0x16B870C Offset: 0x16B870C VA: 0x16B870C
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x16B8780 Offset: 0x16B8780 VA: 0x16B8780
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x16B8808 Offset: 0x16B8808 VA: 0x16B8808
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x16B886C Offset: 0x16B886C VA: 0x16B886C
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x16B8CD8 Offset: 0x16B8CD8 VA: 0x16B8CD8
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x16B5F58 Offset: 0x16B5F58 VA: 0x16B5F58
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x16B8EA4 Offset: 0x16B8EA4 VA: 0x16B8EA4
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x16B681C Offset: 0x16B681C VA: 0x16B681C
	private void SetPermanentView() { }

	// RVA: 0x16B6454 Offset: 0x16B6454 VA: 0x16B6454
	private void HideWeaponPermanentView() { }

	// RVA: 0x16B91B0 Offset: 0x16B91B0 VA: 0x16B91B0
	private void HideExpireTimeLabel() { }

	// RVA: 0x16B65A4 Offset: 0x16B65A4 VA: 0x16B65A4
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x16B9284 Offset: 0x16B9284 VA: 0x16B9284
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x16B66FC Offset: 0x16B66FC VA: 0x16B66FC
	private void StartPermanentGrow() { }

	// RVA: 0x16B9818 Offset: 0x16B9818 VA: 0x16B9818
	private void ModifyUnPermanentColor() { }

	// RVA: 0x16B9358 Offset: 0x16B9358 VA: 0x16B9358
	public void StartPermanentStep1() { }

	// RVA: 0x16B986C Offset: 0x16B986C VA: 0x16B986C
	public void StartPermanentStep2() { }

	// RVA: 0x16B9AD8 Offset: 0x16B9AD8 VA: 0x16B9AD8
	public void StartPermanentStep4() { }

	// RVA: 0x16B9CA4 Offset: 0x16B9CA4 VA: 0x16B9CA4
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x16B99F8 Offset: 0x16B99F8 VA: 0x16B99F8
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x16B9D90 Offset: 0x16B9D90 VA: 0x16B9D90 Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x16B9F24 Offset: 0x16B9F24 VA: 0x16B9F24 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x16B9FB4 Offset: 0x16B9FB4 VA: 0x16B9FB4 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x16BA044 Offset: 0x16BA044 VA: 0x16BA044
	public void BindDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x16BA0B8 Offset: 0x16BA0B8 VA: 0x16BA0B8
	public void .ctor() { }

	// RVA: 0x16BA0D4 Offset: 0x16BA0D4 VA: 0x16BA0D4
	private static void .cctor() { }

	// RVA: 0x16BA130 Offset: 0x16BA130 VA: 0x16BA130
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16BA138 Offset: 0x16BA138 VA: 0x16BA138
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x16BA140 Offset: 0x16BA140 VA: 0x16BA140
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 14703
{

	// Fields
	public int value__; // 0x0
	public const UIGachaNB2RewardWndSmallItemController.EquipmentState STATE_NONE = 0;
	public const UIGachaNB2RewardWndSmallItemController.EquipmentState STATE_CHECK = 1;
	public const UIGachaNB2RewardWndSmallItemController.EquipmentState STATE_UNCHECK = 2;
	public const UIGachaNB2RewardWndSmallItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 14704
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x16DDE24 Offset: 0x16DDE24 VA: 0x16DDE24
	public void .ctor() { }

	// RVA: 0x16DDE2C Offset: 0x16DDE2C VA: 0x16DDE2C
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__100 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14705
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
	// RVA: 0x16DDE5C Offset: 0x16DDE5C VA: 0x16DDE5C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16DDE88 Offset: 0x16DDE88 VA: 0x16DDE88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16DDE8C Offset: 0x16DDE8C VA: 0x16DDE8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16DDFAC Offset: 0x16DDFAC VA: 0x16DDFAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16DDFB4 Offset: 0x16DDFB4 VA: 0x16DDFB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16DDFF4 Offset: 0x16DDFF4 VA: 0x16DDFF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
