// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunDetailComponentController : UIBaseController, IUIModelDataChangeObserver, IUIEvoGunComponent, IEvoGunPrivilegeInteractionHost // TypeDefIndex: 16631
{

	// Fields
	private UIEvoGunDetailComponentView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private UIModelCollection m_ModelCollection; // 0xC0
	private List<UIEVOGunPrivilegeTitleController> m_UIEVOGunPrivilegeTitleCtrlList; // 0xC8
	private List<UIEVOGunDetailLevelItemController> m_UIEVOGunLevelItemCtrlList; // 0xD0
	private List<UIEVOGunPrivilegeToggleController> m_UIEVOGunSoundCtrlList; // 0xD8
	private int m_CurQuickSwitchIndex; // 0xE0
	private EVOGunUIPrivilegeType m_QuickSwitchPrivilegeType; // 0xE4
	private UIEVOGunPrivilegeUpgradeAttributeController m_UIEvoGunPrivilegeUpgradeAttributesCtrl; // 0xE8
	private UIEvoGunPrivilegeUnlockAbilityController m_UIEvoGunPrivilegeUnlockAbilityCtrl; // 0xF0
	private UIEVOGunCustomPrivilegeController m_UIEVOGunCustomPrivilegeCtrl; // 0xF8
	private UIScopeSelectController m_UIScopeSelectCtrl; // 0x100
	private uint m_EvoGunSelectedScopeId; // 0x108
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x110
	private List<uint> m_EvoGunExchangeItemIdList; // 0x118
	private List<uint> m_EvoGunExchangeItemCountList; // 0x120
	private int m_CurLevelItemIndex; // 0x128
	private int m_NextLevelIndex; // 0x12C
	private uint m_EnableBtnUpgradeCallId; // 0x130
	private UIEvoGunMainController m_MainController; // 0x138
	private bool m_CanUpgrade; // 0x140
	private bool m_HasGetPurchaseSuccessNotify; // 0x141
	private const int SHORT_LINE_NUM = 5;
	private const string SHORT_LINE_SPRITE_EVOGUN = "FF_UI_weapon_upgrade_Arc_02";
	private const string LONG_LINE_SPRITE_EVOGUN = "FF_UI_weapon_upgrade_Arc_01";

	// Properties
	public UIEvoGunMainController MainPageController { get; }
	private bool CanAutoUpgrade { get; }

	// Methods

	// RVA: 0x1E69780 Offset: 0x1E69780 VA: 0x1E69780
	public UIEvoGunMainController get_MainPageController() { }

	// RVA: 0x1E69974 Offset: 0x1E69974 VA: 0x1E69974
	private bool get_CanAutoUpgrade() { }

	// RVA: 0x1E699F8 Offset: 0x1E699F8 VA: 0x1E699F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E69AA4 Offset: 0x1E69AA4 VA: 0x1E69AA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E6A3F4 Offset: 0x1E6A3F4 VA: 0x1E6A3F4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E6A4C8 Offset: 0x1E6A4C8 VA: 0x1E6A4C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1E6A068 Offset: 0x1E6A068 VA: 0x1E6A068
	private void SetupDefaultStateOnInit() { }

	// RVA: 0x1E6A2B8 Offset: 0x1E6A2B8 VA: 0x1E6A2B8
	private void SetLevelLineDefaltState() { }

	// RVA: 0x1E6A81C Offset: 0x1E6A81C VA: 0x1E6A81C
	private void RefreshViewByPageState() { }

	// RVA: 0x1E6A9E0 Offset: 0x1E6A9E0 VA: 0x1E6A9E0
	private void OnRewardWndFinish(RewardWndCfg cfg) { }

	// RVA: 0x1E6AC54 Offset: 0x1E6AC54 VA: 0x1E6AC54
	private void HideAllPrivilegeUI() { }

	// RVA: 0x1E6B1B4 Offset: 0x1E6B1B4 VA: 0x1E6B1B4
	private void RefreshMaxGradeRemainingEvoGunTokenForExchange() { }

	// RVA: 0x1E6B568 Offset: 0x1E6B568 VA: 0x1E6B568
	private void LogGetFragmentSuccess(string param) { }

	// RVA: 0x1E6B6F4 Offset: 0x1E6B6F4 VA: 0x1E6B6F4
	private void ResetLevelItemPos(int num) { }

	// RVA: 0x1E6B91C Offset: 0x1E6B91C VA: 0x1E6B91C
	private void RefreshLevelLineSprite() { }

	// RVA: 0x1E6BC40 Offset: 0x1E6BC40 VA: 0x1E6BC40
	private void SetPrivilegeToggleCtrlState(bool show, int index = 0) { }

	// RVA: 0x1E6A710 Offset: 0x1E6A710 VA: 0x1E6A710
	private void SetPrivilegePropertyCtrlState(bool show) { }

	// RVA: 0x1E6BFF0 Offset: 0x1E6BFF0 VA: 0x1E6BFF0
	private void SetPrivilegeSkillCtrlState(bool show) { }

	// RVA: 0x1E6C0FC Offset: 0x1E6C0FC VA: 0x1E6C0FC
	private void SetPrivilegeTitleCtrlState(bool show, int index = 0) { }

	// RVA: 0x1E6C3BC Offset: 0x1E6C3BC VA: 0x1E6C3BC
	public void RefreshView() { }

	// RVA: 0x1E6D5D4 Offset: 0x1E6D5D4 VA: 0x1E6D5D4
	public void ClickChangeName() { }

	// RVA: 0x1E6D020 Offset: 0x1E6D020 VA: 0x1E6D020
	public void RefreshLevelItemCon() { }

	// RVA: 0x1E6D640 Offset: 0x1E6D640 VA: 0x1E6D640
	public void RefreshPrivilegeUIInDetailComponent() { }

	[IteratorStateMachine]
	// RVA: 0x1E6E718 Offset: 0x1E6E718 VA: 0x1E6E718
	private IEnumerator DelayNavigateToFeature(WeaponSkinFeatureShowStyle targetStyle, WeaponSkinFeature targetFeature, SkinOwnAndOpenInfo skinOwnAndOpenInfo) { }

	// RVA: 0x1E6C424 Offset: 0x1E6C424 VA: 0x1E6C424
	public void RefreshRightBottomUI() { }

	// RVA: 0x1E6E9B8 Offset: 0x1E6E9B8 VA: 0x1E6E9B8
	public void SetSkinAndOwnOpenInfo(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E6E6B8 Offset: 0x1E6E6B8 VA: 0x1E6E6B8
	private static EVOGunUIPrivilegeType GetPrivilegeTypeForFeature(WeaponSkinFeature feature) { }

	// RVA: 0x1E6EA94 Offset: 0x1E6EA94 VA: 0x1E6EA94
	private void ShowEvoGunScopeSelector(uint weaponSkinId) { }

	// RVA: 0x1E6F168 Offset: 0x1E6F168 VA: 0x1E6F168
	private void HideEvoGunScopeSelector() { }

	// RVA: 0x1E6F254 Offset: 0x1E6F254 VA: 0x1E6F254
	private UIEVOGunPrivilegeToggleController GetCurrentQuickSwitchCtrl() { }

	// RVA: 0x1E6F314 Offset: 0x1E6F314 VA: 0x1E6F314
	private void RefreshEvoGunScopeSelectorByQuickSwitch() { }

	// RVA: 0x1E6EFE8 Offset: 0x1E6EFE8 VA: 0x1E6EFE8
	private void OnEvoGunScopeTypeSelected(uint scopeAttachmentId) { }

	// RVA: 0x1E6EE5C Offset: 0x1E6EE5C VA: 0x1E6EE5C
	private static List<uint> BuildScopeListForSightReskin(uint weaponSkinId) { }

	// RVA: 0x1E6F440 Offset: 0x1E6F440 VA: 0x1E6F440
	public void RefreshPreviewComponent(int wpSKinFeature, bool isSpecialToggle = true) { }

	// RVA: 0x1E6F54C Offset: 0x1E6F54C VA: 0x1E6F54C
	public void SetUpgradeBtnState(bool isEnable) { }

	// RVA: 0x1E6F5C8 Offset: 0x1E6F5C8 VA: 0x1E6F5C8
	public uint GetWpSkinID() { }

	// RVA: 0x1E6F648 Offset: 0x1E6F648 VA: 0x1E6F648
	public void GotoNextLevel() { }

	// RVA: 0x1E6E800 Offset: 0x1E6E800 VA: 0x1E6E800
	private void RefreshRedPointView() { }

	// RVA: 0x1E6F7FC Offset: 0x1E6F7FC VA: 0x1E6F7FC
	private void OnClickPurchase() { }

	// RVA: 0x1E6FA24 Offset: 0x1E6FA24 VA: 0x1E6FA24
	private void OnClickGetFragment() { }

	// RVA: 0x1E6AABC Offset: 0x1E6AABC VA: 0x1E6AABC
	private void OnClickUpgrade() { }

	// RVA: 0x1E7042C Offset: 0x1E7042C VA: 0x1E7042C
	private void OnClickDetailPurchase() { }

	// RVA: 0x1E70578 Offset: 0x1E70578 VA: 0x1E70578
	public void OnGotoUpgrade() { }

	// RVA: 0x1E706C4 Offset: 0x1E706C4 VA: 0x1E706C4
	private void OnExchangeRemainToken() { }

	// RVA: 0x1E70D94 Offset: 0x1E70D94 VA: 0x1E70D94
	public void OnPrivilegeItemCtrlNotify(EVOGunUIPrivilegeType uiPrivilegeType, int index = 0) { }

	// RVA: 0x1E70F40 Offset: 0x1E70F40 VA: 0x1E70F40 Slot: 61
	public void OnPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x1E71140 Offset: 0x1E71140 VA: 0x1E71140 Slot: 62
	public void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x1E70FCC Offset: 0x1E70FCC VA: 0x1E70FCC Slot: 63
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x1E712C4 Offset: 0x1E712C4 VA: 0x1E712C4 Slot: 64
	public void SetSightReskinScope(uint scopeId) { }

	// RVA: 0x1E713C8 Offset: 0x1E713C8 VA: 0x1E713C8 Slot: 65
	public void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }

	// RVA: 0x1E71664 Offset: 0x1E71664 VA: 0x1E71664
	public void OnLevelItemCtrlNotify(int index) { }

	// RVA: 0x1E7176C Offset: 0x1E7176C VA: 0x1E7176C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E71904 Offset: 0x1E71904 VA: 0x1E71904 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E6A980 Offset: 0x1E6A980 VA: 0x1E6A980 Slot: 58
	public UIEvoGunPageState GetPageState() { }

	// RVA: 0x1E719F0 Offset: 0x1E719F0 VA: 0x1E719F0 Slot: 59
	public void OnSelectPickItem(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E711C4 Offset: 0x1E711C4 VA: 0x1E711C4 Slot: 60
	public void SyncSkinOwnAndOpenInfoInMain(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E71B24 Offset: 0x1E71B24 VA: 0x1E71B24
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E71C0C Offset: 0x1E71C0C VA: 0x1E71C0C
	private void <OnClickUpgrade>b__67_0() { }

	// RVA: 0x1E71C38 Offset: 0x1E71C38 VA: 0x1E71C38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E71C40 Offset: 0x1E71C40 VA: 0x1E71C40
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E71C48 Offset: 0x1E71C48 VA: 0x1E71C48
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 16629
{

	// Fields
	public UIEvoGunDetailComponentController <>4__this; // 0x10
	public SkinOwnAndOpenInfo skinOwnAndOpenInfo; // 0x18
	public WeaponSkinUpdateItemDesc exchangeItem; // 0x20
	public uint scale; // 0x28

	// Methods

	// RVA: 0x1E71C50 Offset: 0x1E71C50 VA: 0x1E71C50
	public void .ctor() { }

	// RVA: 0x1E71C58 Offset: 0x1E71C58 VA: 0x1E71C58
	internal void <OnExchangeRemainToken>b__0() { }

	// RVA: 0x1E71F48 Offset: 0x1E71F48 VA: 0x1E71F48
	internal void <OnExchangeRemainToken>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayNavigateToFeature>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16630
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvoGunDetailComponentController <>4__this; // 0x20
	public WeaponSkinFeatureShowStyle targetStyle; // 0x28
	public WeaponSkinFeature targetFeature; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1E71F68 Offset: 0x1E71F68 VA: 0x1E71F68
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1E71F94 Offset: 0x1E71F94 VA: 0x1E71F94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E71F98 Offset: 0x1E71F98 VA: 0x1E71F98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1E725D0 Offset: 0x1E725D0 VA: 0x1E725D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1E725D8 Offset: 0x1E725D8 VA: 0x1E725D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1E72618 Offset: 0x1E72618 VA: 0x1E72618 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
