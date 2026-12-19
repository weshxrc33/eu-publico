// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIIVTWRewardItemController : UIBaseController // TypeDefIndex: 20671
{

	// Fields
	private UIModelMall m_ModelMall; // 0xB0
	public UIGachaIIV1_TWIIVRewardItemView m_View; // 0xB8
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
	private GameObject m_WeaponSkinMergeVFX; // 0x100
	private float m_WeaponSkinMergeVFXLength; // 0x108
	private const float WEAPONSKIN_MERGE_VFX_DEFAULT_LENGTH = 0.75;
	private bool m_CanEquip; // 0x10C
	private uint m_RealItemId; // 0x110
	private UIGachaIIVTWRewardItemController.EquipmentState m_EquipmentState; // 0x114
	private UIGachaIIVTWRewardWndController m_CommonRewardWndController; // 0x118
	private bool m_LevelUpRewardItemVfxShowed; // 0x120
	private bool IsOwnedLabelEnable; // 0x121

	// Properties
	public bool CanEquip { get; }
	public uint RealItemID { get; }
	private UIGachaIIVTWRewardWndController CommonRewardWndController { get; }

	// Methods

	// RVA: 0x31AEDB4 Offset: 0x31AEDB4 VA: 0x31AEDB4
	public bool get_CanEquip() { }

	// RVA: 0x31AEE14 Offset: 0x31AEE14 VA: 0x31AEE14
	public uint get_RealItemID() { }

	// RVA: 0x31AEE74 Offset: 0x31AEE74 VA: 0x31AEE74
	public static ResourceID GetResourceID() { }

	// RVA: 0x31AEF28 Offset: 0x31AEF28 VA: 0x31AEF28
	private UIGachaIIVTWRewardWndController get_CommonRewardWndController() { }

	// RVA: 0x31AF0C0 Offset: 0x31AF0C0 VA: 0x31AF0C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31AF694 Offset: 0x31AF694 VA: 0x31AF694 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31AF6F8 Offset: 0x31AF6F8 VA: 0x31AF6F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31AF4C8 Offset: 0x31AF4C8 VA: 0x31AF4C8
	private void SetupDefaultState() { }

	// RVA: 0x31AFA54 Offset: 0x31AFA54 VA: 0x31AFA54
	private void OnButtonCantSelectClick() { }

	// RVA: 0x31AFB3C Offset: 0x31AFB3C VA: 0x31AFB3C
	private void OnGoVaultBtnClick() { }

	// RVA: 0x31AFD00 Offset: 0x31AFD00 VA: 0x31AFD00
	public UIWidget GetParticleWidget() { }

	// RVA: -1 Offset: -1
	public void SetViewInfo<T>(CommonRewardItemInfo info) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D7848 Offset: 0x79D7848 VA: 0x79D7848
	|-UIGachaIIVTWRewardItemController.SetViewInfo<object>
	*/

	// RVA: 0x31AFDE0 Offset: 0x31AFDE0 VA: 0x31AFDE0
	private void SetQuantityLabel() { }

	// RVA: 0x31AFECC Offset: 0x31AFECC VA: 0x31AFECC
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x31B0EB8 Offset: 0x31B0EB8 VA: 0x31B0EB8
	private void ShowHidePermenentVFXContainer() { }

	// RVA: 0x31B08A0 Offset: 0x31B08A0 VA: 0x31B08A0
	public void ProcessPermanentView() { }

	// RVA: 0x31B01C4 Offset: 0x31B01C4 VA: 0x31B01C4
	public void SetViewInfo(CommonRewardItemInfo info, UICommonRewardWndController.WndStyleEnum style = 0, bool useNewItem = false) { }

	// RVA: 0x31B1E24 Offset: 0x31B1E24 VA: 0x31B1E24
	private void TryShowLevelUpRewardItemVfx() { }

	// RVA: -1 Offset: -1
	public void SetOptionalBundleInfo<T>(CommonRewardItemInfo info, OptionalBundleShowData optionalBundleInfo) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D7664 Offset: 0x79D7664 VA: 0x79D7664
	|-UIGachaIIVTWRewardItemController.SetOptionalBundleInfo<object>
	*/

	// RVA: 0x31B04F8 Offset: 0x31B04F8 VA: 0x31B04F8
	public void ShowView(UICommonRewardWndController.WndStyleEnum style) { }

	// RVA: 0x31AF7CC Offset: 0x31AF7CC VA: 0x31AF7CC
	public void SetToggleVisible(bool v) { }

	// RVA: 0x31B1FD0 Offset: 0x31B1FD0 VA: 0x31B1FD0
	public void SetCantSeletedVisible() { }

	// RVA: 0x31B2110 Offset: 0x31B2110 VA: 0x31B2110
	private void SetGoVaultVisible() { }

	// RVA: 0x31B2250 Offset: 0x31B2250 VA: 0x31B2250
	public void SetToggleCheckState() { }

	// RVA: 0x31B245C Offset: 0x31B245C VA: 0x31B245C
	public void SetToggleUnCheckState() { }

	// RVA: 0x31B24C8 Offset: 0x31B24C8 VA: 0x31B24C8
	public void SetToggleEquippedState() { }

	// RVA: 0x31B06E0 Offset: 0x31B06E0 VA: 0x31B06E0
	public void RefreshToggleState(int index) { }

	// RVA: 0x31B0B9C Offset: 0x31B0B9C VA: 0x31B0B9C
	private void RefreshClanPrivilege(CommonRewardItemInfo info) { }

	// RVA: 0x31B16AC Offset: 0x31B16AC VA: 0x31B16AC
	private void SetRealItemID() { }

	// RVA: 0x31B1F50 Offset: 0x31B1F50 VA: 0x31B1F50
	private bool ExchangeVoucherCanShow() { }

	// RVA: 0x31B1718 Offset: 0x31B1718 VA: 0x31B1718
	private bool IsCanEquip() { }

	// RVA: 0x31B253C Offset: 0x31B253C VA: 0x31B253C
	private void CheckIsLevelUpNewCharacter() { }

	// RVA: 0x31B22BC Offset: 0x31B22BC VA: 0x31B22BC
	public void SetToggleValue(bool v) { }

	// RVA: 0x31B2598 Offset: 0x31B2598 VA: 0x31B2598
	public bool GetToggleActiveState() { }

	// RVA: 0x31B260C Offset: 0x31B260C VA: 0x31B260C
	public void ChangeItemState(bool show) { }

	// RVA: 0x31B26E4 Offset: 0x31B26E4 VA: 0x31B26E4
	public uint GetItemInfoID() { }

	// RVA: 0x31AF2C8 Offset: 0x31AF2C8 VA: 0x31AF2C8
	private void AddEventDelegate() { }

	// RVA: 0x31B2764 Offset: 0x31B2764 VA: 0x31B2764
	private void OnClickTipsBtn() { }

	// RVA: 0x31B2890 Offset: 0x31B2890 VA: 0x31B2890
	private void OnGotoPageBtnClick() { }

	// RVA: 0x31B2CAC Offset: 0x31B2CAC VA: 0x31B2CAC
	private void OnClickPreviewBtn() { }

	// RVA: 0x31B2E8C Offset: 0x31B2E8C VA: 0x31B2E8C
	private void OnToggleSelected() { }

	// RVA: 0x31B2EEC Offset: 0x31B2EEC VA: 0x31B2EEC
	private void OnToggleSelectedWithNoLimit() { }

	// RVA: 0x31B32EC Offset: 0x31B32EC VA: 0x31B32EC
	private void OnOptionalToggleSelected() { }

	// RVA: 0x31B3348 Offset: 0x31B3348 VA: 0x31B3348
	public void RefreshOptionalToggle(uint count, bool useNoTween = false) { }

	// RVA: 0x31B33C0 Offset: 0x31B33C0 VA: 0x31B33C0
	public void RefreshCurOptionalToggle(bool useNoTween = false) { }

	// RVA: 0x31B2330 Offset: 0x31B2330 VA: 0x31B2330
	private void RefreshUI() { }

	// RVA: 0x31B2B54 Offset: 0x31B2B54 VA: 0x31B2B54
	private static uint GetGoPosWithItem(CSSharedItemData itemData) { }

	// RVA: 0x31B2BEC Offset: 0x31B2BEC VA: 0x31B2BEC
	private static string GetGoParamWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x31B341C Offset: 0x31B341C VA: 0x31B341C
	private static string GetGoPageNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x31B3500 Offset: 0x31B3500 VA: 0x31B3500
	private static string GetGoPosSpriteNameWithItemSubType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x31B1D7C Offset: 0x31B1D7C VA: 0x31B1D7C
	private void RefreshGotoGroup() { }

	// RVA: 0x31B35C0 Offset: 0x31B35C0 VA: 0x31B35C0
	private bool IsRewardItemConsideredUsed() { }

	// RVA: 0x31B1DD0 Offset: 0x31B1DD0 VA: 0x31B1DD0
	private void CheckAndRefreshUsedStatus() { }

	// RVA: 0x31B3690 Offset: 0x31B3690 VA: 0x31B3690
	public void SetVoucherAnimEnable(bool b) { }

	// RVA: 0x31B3704 Offset: 0x31B3704 VA: 0x31B3704
	public void SetUseNewGachaAnimatoin(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x31B378C Offset: 0x31B378C VA: 0x31B378C
	public void ShowVFX(bool useNewItem) { }

	// RVA: 0x31B37F0 Offset: 0x31B37F0 VA: 0x31B37F0
	private void TryCreatePermanentEffect(bool useNewItem) { }

	// RVA: 0x31B3AD8 Offset: 0x31B3AD8 VA: 0x31B3AD8
	public void PlayAudio(bool useNewAudio = false) { }

	// RVA: 0x31B0AA4 Offset: 0x31B0AA4 VA: 0x31B0AA4
	public void PlayAttributes(bool useNewGachaAnimatoin, bool showTween) { }

	// RVA: 0x31B3CA4 Offset: 0x31B3CA4 VA: 0x31B3CA4
	private void ShowMergeVFXEffectOnItem(ResourceID resID) { }

	// RVA: 0x31B1368 Offset: 0x31B1368 VA: 0x31B1368
	private void SetPermanentView() { }

	// RVA: 0x31B0FA0 Offset: 0x31B0FA0 VA: 0x31B0FA0
	private void HideWeaponPermanentView() { }

	// RVA: 0x31B3FB0 Offset: 0x31B3FB0 VA: 0x31B3FB0
	private void HideExpireTimeLabel() { }

	// RVA: 0x31B10F0 Offset: 0x31B10F0 VA: 0x31B10F0
	private void StartWeaponSkinMergeAnim() { }

	// RVA: 0x31B40A4 Offset: 0x31B40A4 VA: 0x31B40A4
	private void HideWeaponSkinMergeVFX() { }

	// RVA: 0x31B1248 Offset: 0x31B1248 VA: 0x31B1248
	private void StartPermanentGrow() { }

	// RVA: 0x31B4608 Offset: 0x31B4608 VA: 0x31B4608
	private void ModifyUnPermanentColor() { }

	// RVA: 0x31B4178 Offset: 0x31B4178 VA: 0x31B4178
	public void StartPermanentStep1() { }

	// RVA: 0x31B46C4 Offset: 0x31B46C4 VA: 0x31B46C4
	public void StartPermanentStep2() { }

	// RVA: 0x31B4930 Offset: 0x31B4930 VA: 0x31B4930
	public void StartPermanentStep4() { }

	// RVA: 0x31B4AFC Offset: 0x31B4AFC VA: 0x31B4AFC
	public void StartPermanentStep5() { }

	[IteratorStateMachine]
	// RVA: 0x31B4850 Offset: 0x31B4850 VA: 0x31B4850
	private IEnumerator PlayProgressBarAnim(UIProgressBar bar, float endValue, float duration = 0.5) { }

	// RVA: 0x31B1A28 Offset: 0x31B1A28 VA: 0x31B1A28
	private void SetQualityBG() { }

	// RVA: 0x31B1CF8 Offset: 0x31B1CF8 VA: 0x31B1CF8
	private void SetExprieTime() { }

	// RVA: 0x31B4BE8 Offset: 0x31B4BE8 VA: 0x31B4BE8
	public void .ctor() { }

	// RVA: 0x31B4C78 Offset: 0x31B4C78 VA: 0x31B4C78
	private static void .cctor() { }

	// RVA: 0x31B4CD4 Offset: 0x31B4CD4 VA: 0x31B4CD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31B4CDC Offset: 0x31B4CDC VA: 0x31B4CDC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31B4CE4 Offset: 0x31B4CE4 VA: 0x31B4CE4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 20668
{

	// Fields
	public int value__; // 0x0
	public const UIGachaIIVTWRewardItemController.EquipmentState STATE_NONE = 0;
	public const UIGachaIIVTWRewardItemController.EquipmentState STATE_CHECK = 1;
	public const UIGachaIIVTWRewardItemController.EquipmentState STATE_UNCHECK = 2;
	public const UIGachaIIVTWRewardItemController.EquipmentState STATE_EQUIPPED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 20669
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x31CEE98 Offset: 0x31CEE98 VA: 0x31CEE98
	public void .ctor() { }

	// RVA: 0x31CEEA0 Offset: 0x31CEEA0 VA: 0x31CEEA0
	internal bool <IsCanEquip>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressBarAnim>d__103 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20670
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
	// RVA: 0x31CEED0 Offset: 0x31CEED0 VA: 0x31CEED0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31CEEFC Offset: 0x31CEEFC VA: 0x31CEEFC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31CEF00 Offset: 0x31CEF00 VA: 0x31CEF00 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31CF020 Offset: 0x31CF020 VA: 0x31CF020 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31CF028 Offset: 0x31CF028 VA: 0x31CF028 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31CF068 Offset: 0x31CF068 VA: 0x31CF068 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
