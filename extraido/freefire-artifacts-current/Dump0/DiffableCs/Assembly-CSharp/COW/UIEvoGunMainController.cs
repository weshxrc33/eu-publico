// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIEvoGunMainController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16645
{

	// Fields
	private bool m_FlagOwnedToggle; // 0x124
	private UIEvoGunMainView m_View; // 0x128
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x130
	private UIModelCollection m_ModelCollection; // 0x138
	private UIModelInventory m_ModelInventory; // 0x140
	private UIModelEvoPass m_ModelEvoPass; // 0x148
	private List<int> m_ListPage; // 0x150
	private UIBaseController[] m_OpenedController; // 0x158
	private ResourceID m_BgResID; // 0x160
	private string m_BgCDNStr; // 0x168
	private ResourceID m_BgEffectResID; // 0x170
	private UIPrivilegePreviewController.SwitchType m_SwitchType; // 0x174
	private UINavigationData m_EvoGunNavData; // 0x178
	private UINewDownloadInfoController m_WeaponModelDownloader; // 0x180
	private List<SkinOwnAndOpenInfo> m_ShowSkinList; // 0x188
	private List<EvoGunTabItemData> m_LevelPickItemList; // 0x190
	private uint m_NaviToSkinID; // 0x198
	public int m_NaviToWeaponSkinFeature; // 0x19C
	private UIEvoGunKillCountController m_SharedKillCountCtrl; // 0x1A0
	private UIEvoGunKillCountController m_MainKillCountCtrl; // 0x1A8
	private UIEvoGunTokenChangeSecondConfirm m_TokenChangeSecondConfirmCtrl; // 0x1B0
	[CompilerGenerated]
	private uint <SelectedWeaponSet>k__BackingField; // 0x1B8
	private bool m_CurrentPreviewIsSpecialToggle; // 0x1BC
	private int m_CurrentPreviewWeaponSKinFeature; // 0x1C0
	private Dictionary<uint, BaseItemInfo> m_RemainExchangeSkinIdToItemInfoDict; // 0x1C8
	private GameObject m_RenameVFX; // 0x1D0
	private ResourceID m_RenameVFXResId; // 0x1D8
	private readonly uint m_GeneralTokenId; // 0x1DC
	private const string REMAIN_TOKEN_AUTO_POPUP_DISMISS_KEY = "EvoGunRemainTokenAutoPopupDismiss_";
	private bool m_PendingAutoRemainTokenCheck; // 0x1E0
	private GameObject m_WeaponNameVer2Vfx; // 0x1E8
	private UIEvoGunSpecialGiftPopupWndController m_SpecialGiftPopupWndCtrl; // 0x1F0
	private UIEVOGunPrevieweController m_UIEVOGunPrevieweCtrl; // 0x1F8
	private bool m_CustomizePreviewHidden; // 0x200
	private int m_CurLevelItemIndex; // 0x204
	private WeaponSkinFeature m_CurWPSkinFeature; // 0x208
	private SkinOwnAndOpenInfo m_SkinOwnAndOpenInfo; // 0x210
	private bool m_FirstOpenPage; // 0x218
	private uint m_UpgradeFeedbackWeaponSet; // 0x21C
	private uint m_UpgradeFeedbackOldSkinId; // 0x220
	private uint m_UpgradeFeedbackOldLevel; // 0x224
	private uint m_UpgradeFeedbackNewSkinId; // 0x228
	private uint m_PendingEquipSkinId; // 0x22C
	private const float EQUIP_CLICK_CD = 1;
	private float m_LastEquipClickTime; // 0x230
	private bool m_UpgradeFeedbackPopupFinished; // 0x234
	private const float LevelUpShowDuration = 1.4;
	private Coroutine m_LevelUpShowCoroutine; // 0x238
	private UIEvoGunCollectionOnTrialController m_CollectionTrialBtnCtrl; // 0x240
	private UIWishListBtnController m_WishListBtnController; // 0x248
	private UIModelWishList m_ModelWishList; // 0x250

	// Properties
	public uint SelectedWeaponSet { get; set; }
	public UIEvoGunPageState CurrentPageState { get; }
	public UIBaseController CurPageStateCtrl { get; }
	public UIPrivilegePreviewController.SwitchType CurSwitchType { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1E77284 Offset: 0x1E77284 VA: 0x1E77284
	public uint get_SelectedWeaponSet() { }

	[CompilerGenerated]
	// RVA: 0x1E7728C Offset: 0x1E7728C VA: 0x1E7728C
	private void set_SelectedWeaponSet(uint value) { }

	// RVA: 0x1E77294 Offset: 0x1E77294 VA: 0x1E77294
	public UIEvoGunPageState get_CurrentPageState() { }

	// RVA: 0x1E77418 Offset: 0x1E77418 VA: 0x1E77418
	public UIBaseController get_CurPageStateCtrl() { }

	// RVA: 0x1E774F4 Offset: 0x1E774F4 VA: 0x1E774F4
	public void SetCustomizePreviewHidden(bool hidden) { }

	// RVA: 0x1E775EC Offset: 0x1E775EC VA: 0x1E775EC
	public UIPrivilegePreviewController.SwitchType get_CurSwitchType() { }

	// RVA: 0x1E7764C Offset: 0x1E7764C VA: 0x1E7764C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E776F8 Offset: 0x1E776F8 VA: 0x1E776F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E782B4 Offset: 0x1E782B4 VA: 0x1E782B4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E784C0 Offset: 0x1E784C0 VA: 0x1E784C0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1E79968 Offset: 0x1E79968 VA: 0x1E79968 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1E79CAC Offset: 0x1E79CAC VA: 0x1E79CAC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E79EC8 Offset: 0x1E79EC8 VA: 0x1E79EC8
	private void OnDisable() { }

	// RVA: 0x1E7A008 Offset: 0x1E7A008 VA: 0x1E7A008 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x1E7A5AC Offset: 0x1E7A5AC VA: 0x1E7A5AC
	public void RefreshTopBarTokens(uint uniqueToken = 0, uint generalToken = 0) { }

	// RVA: 0x1E7AAFC Offset: 0x1E7AAFC VA: 0x1E7AAFC Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x1E797EC Offset: 0x1E797EC VA: 0x1E797EC
	private void RefreshHelpButtonView() { }

	// RVA: 0x1E7AC10 Offset: 0x1E7AC10 VA: 0x1E7AC10
	private void RefreshKillCounterCardView() { }

	// RVA: 0x1E7B084 Offset: 0x1E7B084 VA: 0x1E7B084
	private void RefreshSpecialGiftView() { }

	// RVA: 0x1E7AD68 Offset: 0x1E7AD68 VA: 0x1E7AD68
	private bool CheckWeaponModelABReady(uint skinID) { }

	// RVA: 0x1E77F7C Offset: 0x1E77F7C VA: 0x1E77F7C
	private void SetDefaultUIState() { }

	// RVA: 0x1E7B54C Offset: 0x1E7B54C VA: 0x1E7B54C
	private void RequestProto() { }

	// RVA: 0x1E7B664 Offset: 0x1E7B664 VA: 0x1E7B664
	private Type GetClassTypeFromPageState(UIEvoGunPageState pageState) { }

	// RVA: 0x1E7B794 Offset: 0x1E7B794 VA: 0x1E7B794
	private void DebugText(string para) { }

	// RVA: 0x1E77D7C Offset: 0x1E77D7C VA: 0x1E77D7C
	private void RegisterDelegate() { }

	// RVA: 0x1E7B7F8 Offset: 0x1E7B7F8 VA: 0x1E7B7F8
	private void ShowOwnPickListStateChange() { }

	// RVA: 0x1E7C2D8 Offset: 0x1E7C2D8 VA: 0x1E7C2D8
	private void RefreshPickList(bool flagOwnedToggle, bool forceRefreshListData = true, bool NeedRefreshNoClearAndClick = true) { }

	// RVA: 0x1E79628 Offset: 0x1E79628 VA: 0x1E79628
	private void RefreshOwnStateOnNavigationBack() { }

	// RVA: 0x1E7C980 Offset: 0x1E7C980 VA: 0x1E7C980
	private bool HasNewOwnedWeaponSet() { }

	// RVA: 0x1E7B910 Offset: 0x1E7B910 VA: 0x1E7B910
	private bool PreparePickListData(bool flagOwnedToggle, bool forceRefreshListData) { }

	// RVA: 0x1E7D054 Offset: 0x1E7D054 VA: 0x1E7D054
	private void SyncSkinAndOwnInfoInPreview(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E7D148 Offset: 0x1E7D148 VA: 0x1E7D148
	private uint GetDisplaySkinId(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E7D248 Offset: 0x1E7D248 VA: 0x1E7D248
	private SkinOwnAndOpenInfo GetDisplaySkinInfo(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E7D2F4 Offset: 0x1E7D2F4 VA: 0x1E7D2F4
	private void RefreshDefaultModelPreview() { }

	// RVA: 0x1E7D404 Offset: 0x1E7D404 VA: 0x1E7D404
	private void UpdatePreviewUIState(int wpSKinFeature) { }

	// RVA: 0x1E7D4C8 Offset: 0x1E7D4C8 VA: 0x1E7D4C8
	public void RefreshCollectionTrialBtn() { }

	// RVA: 0x1E7D8A8 Offset: 0x1E7D8A8 VA: 0x1E7D8A8
	private void RefreshBottomBtnsLayout() { }

	// RVA: 0x1E7D9A0 Offset: 0x1E7D9A0 VA: 0x1E7D9A0
	private void RefreshEquipBtn() { }

	// RVA: 0x1E7DD1C Offset: 0x1E7DD1C VA: 0x1E7DD1C
	private void OnEquipBtnClick() { }

	// RVA: 0x1E7DF40 Offset: 0x1E7DF40 VA: 0x1E7DF40
	private void OnEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x1E7E0DC Offset: 0x1E7E0DC VA: 0x1E7E0DC
	private void RefreshNewPrivilege() { }

	// RVA: 0x1E7E30C Offset: 0x1E7E30C VA: 0x1E7E30C
	private void RefreshWishListBtn() { }

	// RVA: 0x1E7B458 Offset: 0x1E7B458 VA: 0x1E7B458
	private void SetWishListNodeActive(bool v) { }

	// RVA: 0x1E7E5DC Offset: 0x1E7E5DC VA: 0x1E7E5DC
	private void RefreshWeaponName(bool isRestName = false) { }

	// RVA: 0x1E7EF10 Offset: 0x1E7EF10 VA: 0x1E7EF10
	private void RefreshIPTag(WeaponSetData weaponSetData) { }

	// RVA: 0x1E7F0B8 Offset: 0x1E7F0B8 VA: 0x1E7F0B8
	private void RefreshRenameAnchor() { }

	// RVA: 0x1E7AE30 Offset: 0x1E7AE30 VA: 0x1E7AE30
	private void RefreshGunKillView() { }

	// RVA: 0x1E7F1F8 Offset: 0x1E7F1F8 VA: 0x1E7F1F8
	private void RefreshWeaponRenameBtn() { }

	// RVA: 0x1E7F3AC Offset: 0x1E7F3AC VA: 0x1E7F3AC
	private void OnBtnExchangeRemainToken() { }

	// RVA: 0x1E7F4B0 Offset: 0x1E7F4B0 VA: 0x1E7F4B0
	private void ShowRemainTokenExchangePopup(bool isAuto) { }

	// RVA: 0x1E7FB50 Offset: 0x1E7FB50 VA: 0x1E7FB50
	private string GetRemainTokenAutoPopupDismissKey() { }

	// RVA: 0x1E7FC6C Offset: 0x1E7FC6C VA: 0x1E7FC6C
	private void TryAutoShowRemainTokenExchange() { }

	// RVA: 0x1E7FF20 Offset: 0x1E7FF20 VA: 0x1E7FF20
	private void OnConfirmExchangeRemainToken(List<BaseItemInfo> exchangeItems, List<uint> skinIds, bool flag) { }

	// RVA: 0x1E801A4 Offset: 0x1E801A4 VA: 0x1E801A4
	private void ProcessRenameVFX(ResourceID curRenameVFXResID) { }

	// RVA: 0x1E79D40 Offset: 0x1E79D40 VA: 0x1E79D40
	private void DestroyRenameVFX() { }

	// RVA: 0x1E8044C Offset: 0x1E8044C VA: 0x1E8044C
	private void NaviToEasyListItem() { }

	// RVA: 0x1E805E4 Offset: 0x1E805E4 VA: 0x1E805E4
	private void ApplyNaviToPrivilege() { }

	// RVA: 0x1E80780 Offset: 0x1E80780 VA: 0x1E80780
	private uint GetFirstSkinWithFeature(uint skinID, WeaponSkinFeature targetFeature) { }

	// RVA: 0x1E78A88 Offset: 0x1E78A88 VA: 0x1E78A88
	public void OpenPage(UIEvoGunPageState PageState) { }

	// RVA: 0x1E72490 Offset: 0x1E72490 VA: 0x1E72490
	public void RefreshPreviewComponent(int wpSKinFeature, bool isSpecialToggle = true) { }

	// RVA: 0x1E80924 Offset: 0x1E80924 VA: 0x1E80924
	public void PreviewPrivilege(SkinOwnAndOpenInfo previewInfo, WeaponSkinFeature feature, bool isSpecialToggle = true) { }

	// RVA: 0x1E80A64 Offset: 0x1E80A64 VA: 0x1E80A64
	public void SetSightReskinScopeId(uint scopeId) { }

	// RVA: 0x1E80B58 Offset: 0x1E80B58 VA: 0x1E80B58
	public void SetUIMaskState(bool isShow) { }

	// RVA: 0x1E80C1C Offset: 0x1E80C1C VA: 0x1E80C1C
	public void SetSkinAndOwnInfo(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E7CB8C Offset: 0x1E7CB8C VA: 0x1E7CB8C
	public void OnSelectedItem(SkinOwnAndOpenInfo infoData) { }

	// RVA: 0x1E7C48C Offset: 0x1E7C48C VA: 0x1E7C48C
	public void ClickLastClickEasyList() { }

	// RVA: 0x1E7C6C8 Offset: 0x1E7C6C8 VA: 0x1E7C6C8
	public void SelectLastClickEasyList() { }

	// RVA: 0x1E7C15C Offset: 0x1E7C15C VA: 0x1E7C15C
	private void SelectLastClickEasyListWithoutScroll() { }

	// RVA: 0x1E7C904 Offset: 0x1E7C904 VA: 0x1E7C904
	public void SetSelectedWeaponSet(uint weaponSet) { }

	// RVA: 0x1E7CA9C Offset: 0x1E7CA9C VA: 0x1E7CA9C
	private int GetSelectedWeaponSetIndex() { }

	// RVA: 0x1E80E1C Offset: 0x1E80E1C VA: 0x1E80E1C
	public void SwitchChange(UIPrivilegePreviewController.SwitchType type) { }

	// RVA: 0x1E7A370 Offset: 0x1E7A370 VA: 0x1E7A370
	public void RotateWeaponByPageChange(bool isBackButtonClick = false) { }

	// RVA: 0x1E7A4E8 Offset: 0x1E7A4E8 VA: 0x1E7A4E8
	public void ShowTabBrd(UIEvoGunPageState pageState) { }

	// RVA: 0x1E80F4C Offset: 0x1E80F4C VA: 0x1E80F4C
	public void SetScreenshotObjActive(bool isBefore) { }

	// RVA: 0x1E80FF0 Offset: 0x1E80FF0 VA: 0x1E80FF0
	public void RefreshShareLabel(SkinOwnAndOpenInfo info) { }

	// RVA: 0x1E81480 Offset: 0x1E81480 VA: 0x1E81480
	public uint GetDetailConWpSkinID() { }

	// RVA: 0x1E8162C Offset: 0x1E8162C VA: 0x1E8162C
	public uint GetNaviConWpSkinID() { }

	// RVA: 0x1E817D8 Offset: 0x1E817D8 VA: 0x1E817D8
	public void SetRenameVFX() { }

	// RVA: 0x1E80C98 Offset: 0x1E80C98 VA: 0x1E80C98
	public void SetTopBarTokensState() { }

	// RVA: 0x1E79154 Offset: 0x1E79154 VA: 0x1E79154
	public void RefreshRemainTokenForAllWeaponSkins(List<SkinOwnAndOpenInfo> skinList) { }

	// RVA: 0x1E81A94 Offset: 0x1E81A94 VA: 0x1E81A94
	public void SetCloseButtonSprite(string spriteName) { }

	// RVA: 0x1E81C18 Offset: 0x1E81C18 VA: 0x1E81C18
	public void SetCloseButtonBGActive(bool flag) { }

	// RVA: 0x1E81C8C Offset: 0x1E81C8C VA: 0x1E81C8C
	private void OnInterfaceMaskClick() { }

	// RVA: 0x1E81D18 Offset: 0x1E81D18 VA: 0x1E81D18
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x1E81FF0 Offset: 0x1E81FF0 VA: 0x1E81FF0
	public void BeginUpgradeFeedback(WeaponSkinData skin) { }

	// RVA: 0x1E79B64 Offset: 0x1E79B64 VA: 0x1E79B64
	public void ClearUpgradeFeedback() { }

	// RVA: 0x1E82078 Offset: 0x1E82078 VA: 0x1E82078
	private void RecordUpgradeFeedbackResult(object[] param) { }

	// RVA: 0x1E822B8 Offset: 0x1E822B8 VA: 0x1E822B8 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x1E82324 Offset: 0x1E82324 VA: 0x1E82324
	private void TryPlayUpgradeFeedback() { }

	// RVA: 0x1E824F4 Offset: 0x1E824F4 VA: 0x1E824F4
	private void PlayLevelUpShow(WeaponSkinData skinData) { }

	[IteratorStateMachine]
	// RVA: 0x1E827D8 Offset: 0x1E827D8 VA: 0x1E827D8
	private IEnumerator WaitForLevelUpShow(uint skinId) { }

	// RVA: 0x1E79F28 Offset: 0x1E79F28 VA: 0x1E79F28
	private void StopLevelUpShow() { }

	// RVA: 0x1E828CC Offset: 0x1E828CC VA: 0x1E828CC
	private void OnUpgradePopupFinish(uint skinID) { }

	// RVA: 0x1E82D78 Offset: 0x1E82D78 VA: 0x1E82D78
	private void OnZoomBtnClick() { }

	// RVA: 0x1E82E50 Offset: 0x1E82E50 VA: 0x1E82E50
	private void OnSwitchBtnClick() { }

	// RVA: 0x1E82F38 Offset: 0x1E82F38 VA: 0x1E82F38
	public void OnRenameBtnClick() { }

	// RVA: 0x1E7B20C Offset: 0x1E7B20C VA: 0x1E7B20C
	private void OnSpecialGiftBtnClick() { }

	// RVA: 0x1E8312C Offset: 0x1E8312C VA: 0x1E8312C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E83CA8 Offset: 0x1E83CA8 VA: 0x1E83CA8 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E83DF4 Offset: 0x1E83DF4 VA: 0x1E83DF4 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1E83ED4 Offset: 0x1E83ED4 VA: 0x1E83ED4 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1E83F44 Offset: 0x1E83F44 VA: 0x1E83F44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E8412C Offset: 0x1E8412C VA: 0x1E8412C
	private void <RefreshIPTag>b__99_0() { }

	// RVA: 0x1E841F4 Offset: 0x1E841F4 VA: 0x1E841F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E841FC Offset: 0x1E841FC VA: 0x1E841FC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E84204 Offset: 0x1E84204 VA: 0x1E84204
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1E8420C Offset: 0x1E8420C VA: 0x1E8420C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1E84214 Offset: 0x1E84214 VA: 0x1E84214
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1E8421C Offset: 0x1E8421C VA: 0x1E8421C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x1E84224 Offset: 0x1E84224 VA: 0x1E84224
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x1E8422C Offset: 0x1E8422C VA: 0x1E8422C
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 16642
{

	// Fields
	public UIEvoGunMainController <>4__this; // 0x10
	public List<BaseItemInfo> list; // 0x18

	// Methods

	// RVA: 0x1E7FB48 Offset: 0x1E7FB48 VA: 0x1E7FB48
	public void .ctor() { }

	// RVA: 0x1E84234 Offset: 0x1E84234 VA: 0x1E84234
	internal void <ShowRemainTokenExchangePopup>b__0(List<uint> skinIds, bool flag) { }

	// RVA: 0x1E8425C Offset: 0x1E8425C VA: 0x1E8425C
	internal void <ShowRemainTokenExchangePopup>b__1(bool isConfirmed) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 16643
{

	// Fields
	public uint uniqueToken; // 0x10
	public uint generalToken; // 0x14

	// Methods

	// RVA: 0x1E7AAB4 Offset: 0x1E7AAB4 VA: 0x1E7AAB4
	public void .ctor() { }

	// RVA: 0x1E84330 Offset: 0x1E84330 VA: 0x1E84330
	internal void <RefreshTopBarTokens>b__0() { }

	// RVA: 0x1E84424 Offset: 0x1E84424 VA: 0x1E84424
	internal void <RefreshTopBarTokens>b__1() { }

	// RVA: 0x1E84518 Offset: 0x1E84518 VA: 0x1E84518
	internal void <RefreshTopBarTokens>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForLevelUpShow>d__145 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16644
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvoGunMainController <>4__this; // 0x20
	public uint skinId; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1E828A0 Offset: 0x1E828A0 VA: 0x1E828A0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1E8460C Offset: 0x1E8460C VA: 0x1E8460C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E84610 Offset: 0x1E84610 VA: 0x1E84610 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1E8482C Offset: 0x1E8482C VA: 0x1E8482C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1E84834 Offset: 0x1E84834 VA: 0x1E84834 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1E84874 Offset: 0x1E84874 VA: 0x1E84874 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
