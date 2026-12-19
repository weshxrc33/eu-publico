// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunNavigationComponentController : UIBaseController, IUIModelDataChangeObserver, IUIEvoGunComponent, IEvoGunPrivilegeInteractionHost // TypeDefIndex: 16651
{

	// Fields
	private const bool ShareButtonEnabled = false;
	private const bool LevelDisplayEnabled = false;
	private UIEvoGunNavigationComponentView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xC0
	private UIEVOGunPropertyController m_UINotOwnedEvoGunPropertyCtrl; // 0xC8
	private UIEVOGunPropertyController m_UIOwnedEvoGunPropertyCtrl; // 0xD0
	private UIEvoGunMainController m_MainController; // 0xD8
	private UIEvoGunCarouselController m_CarouselController; // 0xE0
	private SkinOwnAndOpenInfo m_CurOwnAndOpenInfoData; // 0xE8
	private UIModelCollection m_ModelCollection; // 0xF0
	private UIEvoGunNavigationPrivilegeController m_PrivilegeListController; // 0xF8
	private UIEvoGunPrivilegeTimelineController m_PrivilegeTimelineController; // 0x100
	private UIEVOGunPrivilegeUpgradeAttributeController m_PrivilegePropertyController; // 0x108
	private UIEvoGunPrivilegeUnlockAbilityController m_PrivilegeSkillController; // 0x110
	private UIEVOGunPrivilegeToggleController m_PrivilegeToggleController; // 0x118
	private UIEVOGunCustomizeController m_CustomizeController; // 0x120
	private UIScopeSelectController m_ScopeSelectController; // 0x128
	private EvoGunPrivilegeSelection m_CurrentPrivilegeSelection; // 0x130
	private uint m_PrivilegeTimelineWeaponSet; // 0x138
	private uint m_PrivilegeTimelineOwnedSkinId; // 0x13C
	private uint m_SelectedScopeId; // 0x140
	private uint m_EnableBtnUpgradeCallId; // 0x144
	private uint m_FreeTokenTipCallId; // 0x148
	private ulong m_LastObtainCheckTime; // 0x150
	private bool m_IsFreeObtain; // 0x158
	private uint m_UpgradeRequestSkinId; // 0x15C
	private uint m_AutoUpgradeSkinId; // 0x160
	private bool m_HasAutoUpgradePurchaseSuccess; // 0x164
	private bool m_PrivilegeDetailWasVisibleBeforeScreenshot; // 0x165
	private LogNavigationNotOwnedWeapon m_LogNavigationNotOwnedWeapon; // 0x168
	private UICommonGuideController m_CommonGuidController; // 0x170
	private Vector3 m_TopRightLinePosForCommon; // 0x178
	private Vector3 m_TopRightLinePosForShare; // 0x184
	private UIModelInventory m_ModelInventory; // 0x190

	// Properties
	private UICommonGuideController CommonGuidController { get; }
	private UIEvoGunMainController MainPageController { get; }
	private UIEVOGunPropertyController UINotOwnedEvoGunPropertyCtrl { get; }
	private UIEVOGunPropertyController UIOwnedEvoGunPropertyCtrl { get; }
	public bool IsCustomizeSelected { get; }

	// Methods

	// RVA: 0x1E87A54 Offset: 0x1E87A54 VA: 0x1E87A54
	private UICommonGuideController get_CommonGuidController() { }

	// RVA: 0x1E87BB4 Offset: 0x1E87BB4 VA: 0x1E87BB4
	private UIEvoGunMainController get_MainPageController() { }

	// RVA: 0x1E87D94 Offset: 0x1E87D94 VA: 0x1E87D94
	private UIEVOGunPropertyController get_UINotOwnedEvoGunPropertyCtrl() { }

	// RVA: 0x1E87FB4 Offset: 0x1E87FB4 VA: 0x1E87FB4
	private UIEVOGunPropertyController get_UIOwnedEvoGunPropertyCtrl() { }

	// RVA: 0x1E881E4 Offset: 0x1E881E4 VA: 0x1E881E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E88290 Offset: 0x1E88290 VA: 0x1E88290 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E88CB4 Offset: 0x1E88CB4 VA: 0x1E88CB4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E88648 Offset: 0x1E88648 VA: 0x1E88648
	private void RegisterDelegate() { }

	// RVA: 0x1E88A28 Offset: 0x1E88A28 VA: 0x1E88A28
	private void InitView() { }

	// RVA: 0x1E891A4 Offset: 0x1E891A4 VA: 0x1E891A4
	private void RefreshViewByPageState() { }

	// RVA: 0x1E89368 Offset: 0x1E89368 VA: 0x1E89368
	private void DebugText(string log) { }

	// RVA: 0x1E893CC Offset: 0x1E893CC VA: 0x1E893CC
	private bool IsPrivilegeTimelineWeapon() { }

	// RVA: 0x1E89450 Offset: 0x1E89450 VA: 0x1E89450
	private void HideLegacyPrivilegeViews() { }

	// RVA: 0x1E89710 Offset: 0x1E89710 VA: 0x1E89710
	private void RefreshPrivilegeTimeline(bool preserveCustomizeSelection = false) { }

	// RVA: 0x1E89CAC Offset: 0x1E89CAC VA: 0x1E89CAC
	private void HidePrivilegeDetail() { }

	// RVA: 0x1E8A10C Offset: 0x1E8A10C VA: 0x1E8A10C
	private void RefreshTopRightLine() { }

	// RVA: 0x1E8A5E0 Offset: 0x1E8A5E0 VA: 0x1E8A5E0
	private void RefreshCarousel() { }

	// RVA: 0x1E8A874 Offset: 0x1E8A874 VA: 0x1E8A874
	private void OnObtainBtnClick() { }

	// RVA: 0x1E8AB60 Offset: 0x1E8AB60 VA: 0x1E8AB60
	private bool TryResolveObtainPosition(out uint goPos, out string subGoPos, out bool isFreeObtain) { }

	// RVA: 0x1E8AF38 Offset: 0x1E8AF38 VA: 0x1E8AF38
	private void RestoreActualPreviewForAction() { }

	// RVA: 0x1E8AD64 Offset: 0x1E8AD64 VA: 0x1E8AD64
	private void RefreshObtain() { }

	// RVA: 0x1E8B144 Offset: 0x1E8B144 VA: 0x1E8B144
	private void OnShareBtnClick() { }

	// RVA: 0x1E8B340 Offset: 0x1E8B340 VA: 0x1E8B340 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1E8B67C Offset: 0x1E8B67C VA: 0x1E8B67C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1E8B3B0 Offset: 0x1E8B3B0 VA: 0x1E8B3B0
	private void SetScreenshotObjActive(bool isBefore) { }

	// RVA: 0x1E8B6EC Offset: 0x1E8B6EC VA: 0x1E8B6EC
	private void ShowGuidWithWidgetAndTime(UIWidget widget, float time, UIAnchor.Side side, int depth) { }

	// RVA: 0x1E8B8E4 Offset: 0x1E8B8E4 VA: 0x1E8B8E4
	private void RefreshLevel() { }

	// RVA: 0x1E88E8C Offset: 0x1E88E8C VA: 0x1E88E8C
	private void CancelUpgradeButtonRecovery() { }

	// RVA: 0x1E8BBD4 Offset: 0x1E8BBD4 VA: 0x1E8BBD4
	private void RestoreUpgradeButtonState() { }

	// RVA: 0x1E8BCCC Offset: 0x1E8BCCC VA: 0x1E8BCCC
	private void OnUpgradeBtnClick() { }

	// RVA: 0x1E8C938 Offset: 0x1E8C938 VA: 0x1E8C938
	private void RequestUpgrade(SkinOwnAndOpenInfo ownedInfo) { }

	// RVA: 0x1E89060 Offset: 0x1E89060 VA: 0x1E89060
	private void ClearAutoUpgradeAfterPurchase() { }

	// RVA: 0x1E8CC0C Offset: 0x1E8CC0C VA: 0x1E8CC0C
	private bool IsUpgradeTokenOfSkin(uint skinId, uint itemId) { }

	// RVA: 0x1E8CDB8 Offset: 0x1E8CDB8 VA: 0x1E8CDB8
	private void OnRewardWndFinish(RewardWndCfg cfg) { }

	// RVA: 0x1E8CEA4 Offset: 0x1E8CEA4 VA: 0x1E8CEA4
	private void TryAutoUpgradeAfterPurchase(uint skinId) { }

	// RVA: 0x1E8D010 Offset: 0x1E8D010 VA: 0x1E8D010
	public bool PlayUnlockFeedback(uint skinId) { }

	// RVA: 0x1E8D12C Offset: 0x1E8D12C VA: 0x1E8D12C
	public void FocusUnlockLevel(uint skinId) { }

	// RVA: 0x1E8D220 Offset: 0x1E8D220 VA: 0x1E8D220
	public void ClearUnlockFocus() { }

	// RVA: 0x1E8D2F8 Offset: 0x1E8D2F8 VA: 0x1E8D2F8
	private void OnDisable() { }

	// RVA: 0x1E88D90 Offset: 0x1E88D90 VA: 0x1E88D90
	private void SavePrivilegeToggleState() { }

	// RVA: 0x1E8D3E8 Offset: 0x1E8D3E8 VA: 0x1E8D3E8
	private void OnFreeTokenEntranceClick() { }

	// RVA: 0x1E8D724 Offset: 0x1E8D724 VA: 0x1E8D724
	private void RefreshFreeTokenEntrance() { }

	// RVA: 0x1E88F50 Offset: 0x1E88F50 VA: 0x1E88F50
	private void CancelFreeTokenTip() { }

	// RVA: 0x1E8C0C8 Offset: 0x1E8C0C8 VA: 0x1E8C0C8
	private void OpenUpgradeMaterialPurchase(SkinOwnAndOpenInfo ownedInfo) { }

	// RVA: 0x1E8DA9C Offset: 0x1E8DA9C VA: 0x1E8DA9C
	private void LogGetFragmentSuccess(string param) { }

	// RVA: 0x1E8D930 Offset: 0x1E8D930 VA: 0x1E8D930
	private static void ShowLackUpgradeMaterialTip() { }

	// RVA: 0x1E8DC38 Offset: 0x1E8DC38 VA: 0x1E8DC38
	private void RefreshQuickEquip() { }

	// RVA: 0x1E8DD04 Offset: 0x1E8DD04 VA: 0x1E8DD04
	private void RefreshNotOwnedProperty() { }

	// RVA: 0x1E8DF18 Offset: 0x1E8DF18 VA: 0x1E8DF18
	private void RefreshOwnedProperty() { }

	// RVA: 0x1E8E1A8 Offset: 0x1E8E1A8 VA: 0x1E8E1A8
	private void ProcessPropertyCtrl(uint weaponSkinIDInProperty, uint weaponSkinIDInSkill) { }

	// RVA: 0x1E8B99C Offset: 0x1E8B99C VA: 0x1E8B99C
	private void RefreshOwnedUpgrade() { }

	// RVA: 0x1E8E46C Offset: 0x1E8E46C VA: 0x1E8E46C
	private void RefreshUpgradeCost() { }

	// RVA: 0x1E8E82C Offset: 0x1E8E82C VA: 0x1E8E82C
	private static void SetTokenSprite(UISprite sprite, ResourceID icon) { }

	// RVA: 0x1E8E324 Offset: 0x1E8E324 VA: 0x1E8E324
	private void RefreshUpgradeRedPoint() { }

	// RVA: 0x1E8E9EC Offset: 0x1E8E9EC VA: 0x1E8E9EC
	private void RefreshAfterUpgradeStateChange(bool forceRebuildTimeline) { }

	// RVA: 0x1E8EC54 Offset: 0x1E8EC54 VA: 0x1E8EC54
	private bool IsPrivilegeTimelineOwnedStateCurrent(uint ownedSkinId) { }

	// RVA: 0x1E8ED1C Offset: 0x1E8ED1C VA: 0x1E8ED1C
	private void RefreshNotOwnedPriviliages() { }

	// RVA: 0x1E8EFE4 Offset: 0x1E8EFE4 VA: 0x1E8EFE4
	private void RefreshPrivilegeList() { }

	// RVA: 0x1E8F250 Offset: 0x1E8F250 VA: 0x1E8F250
	private void LogUnOwnedViewTime() { }

	// RVA: 0x1E890C4 Offset: 0x1E890C4 VA: 0x1E890C4
	private void DispatchLogUnOwnedViewTime() { }

	// RVA: 0x1E8F2CC Offset: 0x1E8F2CC VA: 0x1E8F2CC
	private void Update() { }

	// RVA: 0x1E8F440 Offset: 0x1E8F440 VA: 0x1E8F440
	private void RefreshShareButton() { }

	// RVA: 0x1E8F52C Offset: 0x1E8F52C VA: 0x1E8F52C
	private void ShowPrivilegeDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x1E8FDD0 Offset: 0x1E8FDD0 VA: 0x1E8FDD0
	private void ShowQuickSwitchDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x1E89C20 Offset: 0x1E89C20 VA: 0x1E89C20
	public bool get_IsCustomizeSelected() { }

	// RVA: 0x1E9033C Offset: 0x1E9033C VA: 0x1E9033C
	private void ShowCustomizeDetail(EvoGunPrivilegeItemData itemData) { }

	// RVA: 0x1E905E4 Offset: 0x1E905E4 VA: 0x1E905E4
	private void RefreshCustomizeSelection() { }

	// RVA: 0x1E8CAD0 Offset: 0x1E8CAD0 VA: 0x1E8CAD0
	private void ExitCustomizeSelection() { }

	// RVA: 0x1E907A4 Offset: 0x1E907A4 VA: 0x1E907A4
	private void OnCustomizeSelectionChanged(WeaponSkinStat stat) { }

	// RVA: 0x1E90950 Offset: 0x1E90950 VA: 0x1E90950
	public void RefreshCustomizeOnNavigationShowed() { }

	// RVA: 0x1E90A20 Offset: 0x1E90A20 VA: 0x1E90A20
	public void StopCustomizeSound() { }

	// RVA: 0x1E9005C Offset: 0x1E9005C VA: 0x1E9005C
	private void ShowScopeSelector(uint weaponSkinId) { }

	// RVA: 0x1E90FA0 Offset: 0x1E90FA0 VA: 0x1E90FA0
	private static Bounds GetPrivilegeDetailBounds(Transform detailTransform) { }

	// RVA: 0x1E8FCA0 Offset: 0x1E8FCA0 VA: 0x1E8FCA0
	private void LayoutPrivilegeDetail(Transform detailTransform) { }

	// RVA: 0x1E90C84 Offset: 0x1E90C84 VA: 0x1E90C84
	private void LayoutQuickSwitchDetail() { }

	// RVA: 0x1E90E68 Offset: 0x1E90E68 VA: 0x1E90E68
	private void OnScopeSelected(uint scopeId) { }

	// RVA: 0x1E90AF8 Offset: 0x1E90AF8 VA: 0x1E90AF8
	private static List<uint> BuildScopeListForSightReskin(uint weaponSkinId) { }

	// RVA: 0x1E91428 Offset: 0x1E91428 VA: 0x1E91428 Slot: 61
	public void OnPrivilegeSelected(EvoGunPrivilegeSelection selection) { }

	// RVA: 0x1E8F96C Offset: 0x1E8F96C VA: 0x1E8F96C Slot: 62
	public void OnPrivilegeDetailControlSelected(EVOGunUIPrivilegeType type, int index) { }

	// RVA: 0x1E8FB6C Offset: 0x1E8FB6C VA: 0x1E8FB6C Slot: 63
	public void PreviewPrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature, bool isSpecialToggle) { }

	// RVA: 0x1E91580 Offset: 0x1E91580 VA: 0x1E91580
	public bool SelectPrivilegeByNavi(PrivilegeKey key) { }

	// RVA: 0x1E91324 Offset: 0x1E91324 VA: 0x1E91324 Slot: 64
	public void SetSightReskinScope(uint scopeId) { }

	// RVA: 0x1E9171C Offset: 0x1E9171C VA: 0x1E9171C Slot: 65
	public void OpenCustomizePrivilege(SkinOwnAndOpenInfo info, WeaponSkinFeature feature) { }

	// RVA: 0x1E91AE0 Offset: 0x1E91AE0 VA: 0x1E91AE0
	public uint GetWpSkinID() { }

	// RVA: 0x1E91B60 Offset: 0x1E91B60 VA: 0x1E91B60
	public bool IsCoveredByPopupWnd() { }

	// RVA: 0x1E8A004 Offset: 0x1E8A004 VA: 0x1E8A004
	public void RefreshPreview(int type = 1, bool isSpecialToggle = true) { }

	// RVA: 0x1E91C68 Offset: 0x1E91C68 VA: 0x1E91C68
	public void SetSightReskinScopeId(uint scopeId) { }

	// RVA: 0x1E91D68 Offset: 0x1E91D68 VA: 0x1E91D68
	public bool ShowNotOwnedPropertyByState(bool state) { }

	// RVA: 0x1E91EBC Offset: 0x1E91EBC VA: 0x1E91EBC
	public void OnChangeFeatureClick() { }

	// RVA: 0x1E92060 Offset: 0x1E92060 VA: 0x1E92060
	public void ChangeNotOwnedPropertyActiveState(bool state) { }

	// RVA: 0x1E92138 Offset: 0x1E92138 VA: 0x1E92138 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E92688 Offset: 0x1E92688 VA: 0x1E92688 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E89308 Offset: 0x1E89308 VA: 0x1E89308 Slot: 58
	public UIEvoGunPageState GetPageState() { }

	// RVA: 0x1E927D4 Offset: 0x1E927D4 VA: 0x1E927D4 Slot: 59
	public void OnSelectPickItem(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E8B044 Offset: 0x1E8B044 VA: 0x1E8B044 Slot: 60
	public void SyncSkinOwnAndOpenInfoInMain(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E92B60 Offset: 0x1E92B60 VA: 0x1E92B60
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E92C14 Offset: 0x1E92C14 VA: 0x1E92C14
	private void <ShowGuidWithWidgetAndTime>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x1E92CB4 Offset: 0x1E92CB4 VA: 0x1E92CB4
	private void <RequestUpgrade>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x1E92CBC Offset: 0x1E92CBC VA: 0x1E92CBC
	private void <RefreshFreeTokenEntrance>b__80_0() { }

	// RVA: 0x1E92D34 Offset: 0x1E92D34 VA: 0x1E92D34
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E92D3C Offset: 0x1E92D3C VA: 0x1E92D3C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E92D44 Offset: 0x1E92D44 VA: 0x1E92D44
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1E92D4C Offset: 0x1E92D4C VA: 0x1E92D4C
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 16649
{

	// Fields
	public UIEvoGunNavigationComponentController <>4__this; // 0x10
	public uint setId; // 0x18

	// Methods

	// RVA: 0x1E90948 Offset: 0x1E90948 VA: 0x1E90948
	public void .ctor() { }

	// RVA: 0x1E92D54 Offset: 0x1E92D54 VA: 0x1E92D54
	internal void <OnCustomizeSelectionChanged>b__0(bool succeeded) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass68_0 // TypeDefIndex: 16650
{

	// Fields
	public UIEvoGunNavigationComponentController <>4__this; // 0x10
	public SkinOwnAndOpenInfo ownedInfo; // 0x18

	// Methods

	// RVA: 0x1E8C0C0 Offset: 0x1E8C0C0 VA: 0x1E8C0C0
	public void .ctor() { }

	// RVA: 0x1E92F04 Offset: 0x1E92F04 VA: 0x1E92F04
	internal void <OnUpgradeBtnClick>b__0() { }

	// RVA: 0x1E92F24 Offset: 0x1E92F24 VA: 0x1E92F24
	internal void <OnUpgradeBtnClick>b__1() { }
}
