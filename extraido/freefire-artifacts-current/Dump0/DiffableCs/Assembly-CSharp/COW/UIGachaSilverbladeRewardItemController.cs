// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeRewardItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 20765
{

	// Fields
	private UIModelMall m_ModelMall; // 0xB0
	public UIGachaSilverbladeRewardItemView m_View; // 0xB8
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
	private ResourceID m_QualityUIFXResId; // 0x128
	private bool m_CanEquip; // 0x12C
	private uint m_RealItemId; // 0x130
	private UIGachaSilverbladeRewardItemController.EquipmentState m_EquipmentState; // 0x134
	private UIGachaSilverbladeRewardWndController m_CommonRewardWndController; // 0x138
	private bool m_LevelUpRewardItemVfxShowed; // 0x140
	private bool IsOwnedLabelEnable; // 0x141

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UIGachaSilverbladeRewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x3268030 Offset: 0x3268030 VA: 0x3268030
	public bool get_CanEquip() { }

	// RVA: 0x3268090 Offset: 0x3268090 VA: 0x3268090
	public uint get_RealItemID() { }

	// RVA: 0x32680F0 Offset: 0x32680F0 VA: 0x32680F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x32681A4 Offset: 0x32681A4 VA: 0x32681A4
	private UIGachaSilverbladeRewardWndController get_CommonRewardWndController() { }

	// RVA: 0x32683D0 Offset: 0x32683D0 VA: 0x32683D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3268BCC Offset: 0x3268BCC VA: 0x3268BCC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3268C30 Offset: 0x3268C30 VA: 0x3268C30 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3268934 Offset: 0x3268934 VA: 0x3268934
	private void SetupDefaultState() { }

	// RVA: 0x3269074 Offset: 0x3269074 VA: 0x3269074
	private void OnButtonCantSelectClick() { }

	// RVA: 0x326915C Offset: 0x326915C VA: 0x326915C
	private void VoucherCarousel() { }

	// RVA: 0x3269394 Offset: 0x3269394 VA: 0x3269394
	private void OnGoVaultBtnClick() { }

	// RVA: 0x3269558 Offset: 0x3269558 VA: 0x3269558
	private void OnGoWeaponBtnClick() { }

	// RVA: 0x3269750 Offset: 0x3269750 VA: 0x3269750
	private void OnGoPhotoGroupBtnClick() { }

	// RVA: 0x3269914 Offset: 0x3269914 VA: 0x3269914
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D8630 Offset: 0x79D8630 VA: 0x79D8630
	|-UIGachaSilverbladeRewardItemController.SetViewInfo<object>
	*/

	// RVA: 0x32699FC Offset: 0x32699FC VA: 0x32699FC
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x326A6B8 Offset: 0x326A6B8 VA: 0x326A6B8
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x326A8D0 Offset: 0x326A8D0 VA: 0x326A8D0
	public void TryShowBeforeOpenBundleVFX() { }

	// RVA: 0x326A7A0 Offset: 0x326A7A0 VA: 0x326A7A0
	private void TryShowAfterOpenBundleVFX(bool show, int data_index) { }

	// RVA: 0x326A3BC Offset: 0x326A3BC VA: 0x326A3BC
	public void ProcessPermanentView() { }

	// RVA: 0x3269D48 Offset: 0x3269D48 VA: 0x3269D48
	public void SetViewInfo(CommonRewardItemInfo info, bool useNewItem = false) { }

	// RVA: 0x326BDB4 Offset: 0x326BDB4 VA: 0x326BDB4
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D84E4 Offset: 0x79D84E4 VA: 0x79D84E4
	|-UIGachaSilverbladeRewardItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x326A058 Offset: 0x326A058 VA: 0x326A058
	public void ShowView() { }

	// RVA: 0x3268D04 Offset: 0x3268D04 VA: 0x3268D04
	public void SetToggleVisible(bool v) { }

	// RVA: 0x326BF60 Offset: 0x326BF60 VA: 0x326BF60
	public void SetCantSeletedVisible() { }

	// RVA: 0x326C0A0 Offset: 0x326C0A0 VA: 0x326C0A0
	private void SetGoVaultVisible() { }

	// RVA: 0x326C1E0 Offset: 0x326C1E0 VA: 0x326C1E0
	private void SetGoWeaponVisible() { }

	// RVA: 0x326C320 Offset: 0x326C320 VA: 0x326C320
	private void SetGoPhotoGroupVisible() { }

	// RVA: 0x326C460 Offset: 0x326C460 VA: 0x326C460
	public void SetToggleCheckState() { }

	// RVA: 0x326C66C Offset: 0x326C66C VA: 0x326C66C
	public void SetToggleUnCheckState() { }

	// RVA: 0x326C6D8 Offset: 0x326C6D8 VA: 0x326C6D8
	public void SetToggleEquippedState() { }

	// RVA: 0x326A1FC Offset: 0x326A1FC VA: 0x326A1FC
	public void RefreshToggleState(int index) { }

	// RVA: 0x326B190 Offset: 0x326B190 VA: 0x326B190
	private void SetRealItemID() { }

	// RVA: 0x326BEE0 Offset: 0x326BEE0 VA: 0x326BEE0
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x326B1FC Offset: 0x326B1FC VA: 0x326B1FC
	private bool IsCanEquip() { }

	// RVA: 0x326C4CC Offset: 0x326C4CC VA: 0x326C4CC
	public void SetToggleValue(bool v) { }

	// RVA: 0x326C754 Offset: 0x326C754 VA: 0x326C754
	public bool GetToggleActiveState() { }

	// RVA: 0x326C7D0 Offset: 0x326C7D0 VA: 0x326C7D0
	public void ChangeItemState(bool show) { }

	// RVA: 0x326C8F8 Offset: 0x326C8F8 VA: 0x326C8F8
	public uint GetItemInfoID() { }

	// RVA: 0x3268638 Offset: 0x3268638 VA: 0x3268638
	private void AddEventDelegate() { }

	// RVA: 0x326C978 Offset: 0x326C978 VA: 0x326C978
	private void OnClickTipsBtn() { }

	// RVA: 0x326CAA4 Offset: 0x326CAA4 VA: 0x326CAA4
	private void OnGotoPageBtnClick() { }

	// RVA: 0x326CEAC Offset: 0x326CEAC VA: 0x326CEAC
	private void OnClickPreviewBtn() { }

	// RVA: 0x326D08C Offset: 0x326D08C VA: 0x326D08C
	private void OnToggleSelected() { }

	// RVA: 0x326D0EC Offset: 0x326D0EC VA: 0x326D0EC
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x326C540 Offset: 0x326C540 VA: 0x326C540
	private void RefreshUI() { }

	// RVA: 0x326CD5C Offset: 0x326CD5C VA: 0x326CD5C
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x326CDEC Offset: 0x326CDEC VA: 0x326CDEC
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x326D574 Offset: 0x326D574 VA: 0x326D574
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x326D650 Offset: 0x326D650 VA: 0x326D650
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x326BAC4 Offset: 0x326BAC4 VA: 0x326BAC4
	private void RefreshGotoGroup() { }

	// RVA: 0x326D708 Offset: 0x326D708 VA: 0x326D708
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x326D7D8 Offset: 0x326D7D8 VA: 0x326D7D8
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x326D84C Offset: 0x326D84C VA: 0x326D84C
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x326D930 Offset: 0x326D930 VA: 0x326D930
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x326D994 Offset: 0x326D994 VA: 0x326D994
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x326DA74 Offset: 0x326DA74 VA: 0x326DA74
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x326A5C0 Offset: 0x326A5C0 VA: 0x326A5C0
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x326DC40 Offset: 0x326DC40 VA: 0x326DC40
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x326AD14 Offset: 0x326AD14 VA: 0x326AD14
	private void SetPermanentView() { }

	// RVA: 0x326A94C Offset: 0x326A94C VA: 0x326A94C
	private void HideWeaponPermanentView() { }

	// RVA: 0x326DF4C Offset: 0x326DF4C VA: 0x326DF4C
	private void HideExpireTimeLabel() { }

	// RVA: 0x326AA9C Offset: 0x326AA9C VA: 0x326AA9C
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x326E020 Offset: 0x326E020 VA: 0x326E020
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x326ABF4 Offset: 0x326ABF4 VA: 0x326ABF4
	private void StartPermanentGrow() { }

	// RVA: 0x326E5B4 Offset: 0x326E5B4 VA: 0x326E5B4
	private void ModifyUnPermanentColor() { }

	// RVA: 0x326E0F4 Offset: 0x326E0F4 VA: 0x326E0F4
	public void StartPermanentStep1() { }

	// RVA: 0x326E608 Offset: 0x326E608 VA: 0x326E608
	public void StartPermanentStep2() { }

	// RVA: 0x326E870 Offset: 0x326E870 VA: 0x326E870
	public void StartPermanentStep4() { }

	// RVA: 0x326EA3C Offset: 0x326EA3C VA: 0x326EA3C
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x326E794 Offset: 0x326E794 VA: 0x326E794
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x326EB54 Offset: 0x326EB54 VA: 0x326EB54 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x326EBE8 Offset: 0x326EBE8 VA: 0x326EBE8 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x326EC80 Offset: 0x326EC80 VA: 0x326EC80 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x326B50C Offset: 0x326B50C VA: 0x326B50C
	private void SetQualityBG() { }

	// RVA: 0x326B6EC Offset: 0x326B6EC VA: 0x326B6EC
	private void SetUIFX() { }

	// RVA: 0x326BA38 Offset: 0x326BA38 VA: 0x326BA38
	private void SetLimitAndQuantityLabel() { }

	// RVA: 0x326ED18 Offset: 0x326ED18 VA: 0x326ED18
	public void .ctor() { }

	// RVA: 0x326EE18 Offset: 0x326EE18 VA: 0x326EE18
	private static void .cctor() { }

	// RVA: 0x326EE74 Offset: 0x326EE74 VA: 0x326EE74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x326EE7C Offset: 0x326EE7C VA: 0x326EE7C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x326EE84 Offset: 0x326EE84 VA: 0x326EE84
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 20762
{

	// Fields
	public int value__; // 0x0
	public const UIGachaSilverbladeRewardItemController.EquipmentState STATE_NONE = 0;
	public const UIGachaSilverbladeRewardItemController.EquipmentState STATE_CHECK = 1;
	public const UIGachaSilverbladeRewardItemController.EquipmentState STATE_UNCHECK = 2;
	public const UIGachaSilverbladeRewardItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 20763
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x326C74C Offset: 0x326C74C VA: 0x326C74C
	public void .ctor() { }

	// RVA: 0x326EE8C Offset: 0x326EE8C VA: 0x326EE8C
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__108 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20764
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
	// RVA: 0x326EB28 Offset: 0x326EB28 VA: 0x326EB28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x326EEBC Offset: 0x326EEBC VA: 0x326EEBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x326EEC0 Offset: 0x326EEC0 VA: 0x326EEC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x326EFE0 Offset: 0x326EFE0 VA: 0x326EFE0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x326EFE8 Offset: 0x326EFE8 VA: 0x326EFE8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x326F028 Offset: 0x326F028 VA: 0x326F028 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
