// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudInGameShopV2Controller : UIBaseController // TypeDefIndex: 17185
{

	// Fields
	private const string m_DescGroupExpandAnimationName = "UIFX_UIHudInGameShopV2_DescriptionGroup_In";
	private const string m_DescGroupCollapseAnimationName = "UIFX_UIHudInGameShopV2_DescriptionGroup_Out";
	private const int m_ShopItemsCreatedPerFrame = 2;
	private static readonly Vector2 m_DefaultHeadlineSize; // 0x0
	private static readonly Vector2 m_DefaultShopItemSize; // 0x8
	private static readonly UITable2.Margin m_DefaultHeadlineMargin; // 0x10
	private static readonly UITable2.Margin m_DefaultShopItemMargin; // 0x18
	private bool m_ShopTypeAssigned; // 0xAA
	protected bool m_IsHideTemporary; // 0xAB
	private bool m_ReceivedChangeWhileHidden; // 0xAC
	private int m_SelectedTabIndex; // 0xB0
	private int m_SelectedShopItemCategory; // 0xB4
	protected int m_SelectedShopItemID; // 0xB8
	private int m_CurrentFocusCategoryTable2ItemIdx; // 0xBC
	private uint m_HideDropCandidateTipsDelayCallID; // 0xC0
	private bool m_SupplementShopDropPurchasePending; // 0xC4
	private JNGDAKAEFCJ m_ShopType; // 0xC8
	protected UIHudInGameShopV2View m_View; // 0xD0
	private UITable2VirtualBoundsHelper m_Table2VirtualBoundsHelper; // 0xD8
	private IPlayerFundStatsController m_FundStatsCtrl; // 0xE0
	private UIHudMinimalBackpackStatsController m_BackpackStatsCtrl; // 0xE8
	private UIHudInGameShopV2DropCandidateTipsController m_DropCandidateTipsCtrl; // 0xF0
	private readonly List<int> m_ViewDataIndices; // 0xF8
	private readonly List<object> m_ViewDataList; // 0x100
	private readonly List<HPNFKCFLLDJ> m_SharedSortedItemsUnderCategory; // 0x108
	private readonly List<UIHudInGameShopV2TabEntryController> m_TabEntries; // 0x110
	private readonly List<UIHudInventoryTagController> m_TagCtrls; // 0x118
	private int m_TagControllerUsedCount; // 0x120
	private const int m_TagPerRow = 2;
	private const int m_TagHeight = 27;
	private bool m_ShopItemDescExpanded; // 0x124
	private UIHudInGameShopV2POIMissionController m_POIMissionContentCtrl; // 0x128
	protected string m_CloseBtnIconNameDefault; // 0x130
	protected string m_BuyBtnIconNameDefault; // 0x138
	protected string m_DisableBuyBtnIconNameDefault; // 0x140
	protected Color m_SkinTitleBgColorDefault; // 0x148
	protected Color m_CloseBtnIconColorDefault; // 0x158
	protected Color m_BuyBtnIconColorDefault; // 0x168
	protected Color m_DisableBuyBtnIconColorDefault; // 0x178
	protected bool m_BuyBtnLabelApplyGradientDefault; // 0x188
	protected Color m_BuyBtnLabelColorDefault; // 0x18C
	protected Color m_BuyBtnLabelGradientTopDefault; // 0x19C
	protected Color m_BuyBtnLabelGradientBottomDefault; // 0x1AC
	protected bool m_DisabledBuyBtnLabelApplyGradientDefault; // 0x1BC
	protected Color m_DisabledBuyBtnLabelColorDefault; // 0x1C0
	protected Color m_DisabledBuyBtnLabelGradientTopDefault; // 0x1D0
	protected Color m_DisabledBuyBtnLabelGradientBottomDefault; // 0x1E0

	// Properties
	protected JNGDAKAEFCJ ShopType { get; set; }
	private bool IsShopItemSelected { get; }

	// Methods

	// RVA: 0x211B4B0 Offset: 0x211B4B0 VA: 0x211B4B0
	protected JNGDAKAEFCJ get_ShopType() { }

	// RVA: 0x211DB78 Offset: 0x211DB78 VA: 0x211DB78
	private void set_ShopType(JNGDAKAEFCJ value) { }

	// RVA: 0x211DD08 Offset: 0x211DD08 VA: 0x211DD08
	private bool get_IsShopItemSelected() { }

	// RVA: 0x211DD84 Offset: 0x211DD84 VA: 0x211DD84
	public static ResourceID GetResourceID() { }

	// RVA: 0x211BA40 Offset: 0x211BA40 VA: 0x211BA40 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x211DE30 Offset: 0x211DE30 VA: 0x211DE30 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x211C4E8 Offset: 0x211C4E8 VA: 0x211C4E8 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x2119D80 Offset: 0x2119D80 VA: 0x2119D80 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x211F4C0 Offset: 0x211F4C0 VA: 0x211F4C0 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShowOrOnCreate, Action OnHideOrDestroy) { }

	// RVA: 0x211AC44 Offset: 0x211AC44 VA: 0x211AC44
	protected void RebuildContentAndLayout() { }

	// RVA: 0x2121180 Offset: 0x2121180 VA: 0x2121180 Slot: 56
	protected virtual void OnInGameShopHideTemporary() { }

	// RVA: 0x211BFF0 Offset: 0x211BFF0 VA: 0x211BFF0 Slot: 57
	protected virtual void OnInGameShopShow() { }

	// RVA: 0x211C118 Offset: 0x211C118 VA: 0x211C118 Slot: 58
	protected virtual void OnInGameShopHide() { }

	// RVA: 0x211C7A4 Offset: 0x211C7A4 VA: 0x211C7A4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x212123C Offset: 0x212123C VA: 0x212123C
	protected void MarkReceivedChangeWhileHidden() { }

	// RVA: 0x21211DC Offset: 0x21211DC VA: 0x21211DC
	private void ResetReceivedChangeWhileHiddenFlag() { }

	// RVA: 0x2121298 Offset: 0x2121298 VA: 0x2121298
	private void OnShowHud(bool visible) { }

	// RVA: 0x2121384 Offset: 0x2121384 VA: 0x2121384
	protected void OnInGameShopItemsRefresh(bool itemCountChanged) { }

	// RVA: 0x212144C Offset: 0x212144C VA: 0x212144C
	protected void OnRefreshShopExtraItems(uint shopId) { }

	// RVA: 0x21215A0 Offset: 0x21215A0 VA: 0x21215A0
	private void OnLocalPlayerBeHurt(LocalplayerBehitContext ctx) { }

	// RVA: 0x21217E4 Offset: 0x21217E4 VA: 0x21217E4
	private void OnBuyResultReceived(int ret) { }

	// RVA: 0x21224E8 Offset: 0x21224E8 VA: 0x21224E8
	private void OnLocalPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x2122564 Offset: 0x2122564 VA: 0x2122564
	private void OnPlayerKnockDown(PlayerKnockdownContext ctx) { }

	// RVA: 0x2122720 Offset: 0x2122720 VA: 0x2122720
	private void OnShopDiscountStarted() { }

	// RVA: 0x21227D8 Offset: 0x21227D8 VA: 0x21227D8
	private void OnPlayerFundsChanged(int data) { }

	// RVA: 0x2122C10 Offset: 0x2122C10 VA: 0x2122C10
	private void OnReviveCardDiscountChanged() { }

	// RVA: 0x2122AC4 Offset: 0x2122AC4 VA: 0x2122AC4
	private void UpdateSelectedShopItemPurchaseBtnState() { }

	// RVA: 0x2122C70 Offset: 0x2122C70 VA: 0x2122C70
	private void UpdateSelectedShopItemDropCandidateTips() { }

	// RVA: 0x2122E9C Offset: 0x2122E9C VA: 0x2122E9C
	private void OnBagCapacityChanged(bool ignoreFullPopup) { }

	// RVA: 0x2123198 Offset: 0x2123198 VA: 0x2123198
	private void UpdateSelectedShopItemLimitationOnChanged() { }

	// RVA: 0x2123534 Offset: 0x2123534 VA: 0x2123534
	private void OnSupplementShopGlobalAvailableNumChanged(int itemId, int availableNum) { }

	// RVA: 0x2123828 Offset: 0x2123828 VA: 0x2123828
	private void OnSupplementShopPersonalBoughtCountChanged(uint itemId, uint boughtCount) { }

	// RVA: 0x212373C Offset: 0x212373C VA: 0x212373C
	private void UpdateSupplementShopSelectedPurchaseState(int itemId) { }

	// RVA: 0x2122320 Offset: 0x2122320 VA: 0x2122320
	private void UpdateSupplementShopSelectedPurchaseTips() { }

	// RVA: 0x21235BC Offset: 0x21235BC VA: 0x21235BC
	private void OnGlobalAvailableNumChanged(int itemId, int value1) { }

	// RVA: 0x21238B0 Offset: 0x21238B0 VA: 0x21238B0
	private void OnPersonalBoughtCountChanged(uint itemId, uint id1) { }

	// RVA: 0x2123DC0 Offset: 0x2123DC0 VA: 0x2123DC0
	private void OnTeamBoughtCountChanged(uint itemId, uint id1) { }

	// RVA: 0x2123F40 Offset: 0x2123F40 VA: 0x2123F40
	private void OnAirDropShopAvailableChanged() { }

	// RVA: 0x212421C Offset: 0x212421C VA: 0x212421C
	private void CheckMissionCardState() { }

	// RVA: 0x21244E8 Offset: 0x21244E8 VA: 0x21244E8
	private void OnPOIMissionStateChanged(uint poimissionId) { }

	[IDTag(0)]
	// RVA: 0x2124550 Offset: 0x2124550 VA: 0x2124550
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventStartContext data) { }

	[IDTag(1)]
	// RVA: 0x21245B8 Offset: 0x21245B8 VA: 0x21245B8
	private void OnAdminAbuseKillEventChanged(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x2124620 Offset: 0x2124620 VA: 0x2124620
	private void OnBattleStylePlayerLevelChange(uint level) { }

	// RVA: 0x21248F8 Offset: 0x21248F8 VA: 0x21248F8
	private void OnShopItemNewTagChanged(uint itemID) { }

	// RVA: 0x211BBB0 Offset: 0x211BBB0 VA: 0x211BBB0 Slot: 59
	protected virtual void RegisterTypeSpecificContainerEvents() { }

	// RVA: 0x2124A5C Offset: 0x2124A5C VA: 0x2124A5C Slot: 60
	protected virtual void RegisterTypeSpecificShopItemsEvents() { }

	// RVA: 0x211E550 Offset: 0x211E550 VA: 0x211E550
	private void RegisterEvents() { }

	// RVA: 0x211EAF4 Offset: 0x211EAF4 VA: 0x211EAF4
	private void AddEventDelegates() { }

	// RVA: 0x211BF98 Offset: 0x211BF98 VA: 0x211BF98 Slot: 61
	protected virtual void AddTypeSpecificEventDelegates() { }

	// RVA: 0x211BED0 Offset: 0x211BED0 VA: 0x211BED0 Slot: 62
	protected virtual void OnExitShopMaskClicked() { }

	// RVA: 0x2124D7C Offset: 0x2124D7C VA: 0x2124D7C
	private void OnCloseBtnClick() { }

	// RVA: 0x2124DF0 Offset: 0x2124DF0 VA: 0x2124DF0
	private bool OnEscapeHandlerInvoked() { }

	// RVA: 0x2124E8C Offset: 0x2124E8C VA: 0x2124E8C
	private void OnPurchaseBtnClick() { }

	// RVA: 0x2125580 Offset: 0x2125580 VA: 0x2125580
	private void OnCollapseShopItemDescBtnClicked() { }

	// RVA: 0x2125818 Offset: 0x2125818 VA: 0x2125818
	private void OnExpandShopItemDescBtnClicked() { }

	// RVA: 0x2125888 Offset: 0x2125888 VA: 0x2125888
	private static string GetBuyButtonTextWithResult(JPFEEMCJEEO buyResult, bool freeItem) { }

	// RVA: 0x2121A08 Offset: 0x2121A08 VA: 0x2121A08
	private void ShowBuyResultConsiderLimitationDetail(JPFEEMCJEEO buyResult, HPNFKCFLLDJ itemInfo) { }

	// RVA: 0x211EDF8 Offset: 0x211EDF8 VA: 0x211EDF8
	private void DeviceInputTuning() { }

	// RVA: 0x211F170 Offset: 0x211F170 VA: 0x211F170
	private void DeviceInputTuningOnDestroy() { }

	// RVA: 0x211E020 Offset: 0x211E020 VA: 0x211E020
	private void SetupDefaultState() { }

	// RVA: 0x211EF5C Offset: 0x211EF5C VA: 0x211EF5C
	private void RecordDefaultSkinInfo() { }

	// RVA: 0x2125B8C Offset: 0x2125B8C VA: 0x2125B8C
	private void OnInGameShopRefreshSkin(uint shopId) { }

	// RVA: 0x211F2A0 Offset: 0x211F2A0 VA: 0x211F2A0
	private void SetSkin(uint skinType) { }

	// RVA: 0x211F990 Offset: 0x211F990 VA: 0x211F990
	private uint GetCurrentInGameShopBRSkinType() { }

	// RVA: 0x2125CE8 Offset: 0x2125CE8 VA: 0x2125CE8
	private void SetSkinElement(UISprite sprite, string name, string defaultName, Color defaultColor, bool resetToDefault) { }

	// RVA: 0x2125F10 Offset: 0x2125F10 VA: 0x2125F10
	private void SetBuyBtnLabelColor(uint skinType, bool resetToDefault) { }

	// RVA: 0x212605C Offset: 0x212605C VA: 0x212605C
	private void SetDisabledBuyBtnLabelColor(uint skinType, bool resetToDefault) { }

	// RVA: 0x21261AC Offset: 0x21261AC VA: 0x21261AC
	private void SetSkinLabelColor(UILabel label, Color color) { }

	// RVA: 0x212626C Offset: 0x212626C VA: 0x212626C
	private void RestoreSkinLabelColor(UILabel label, bool applyGradient, Color color, Color gradientTop, Color gradientBottom) { }

	// RVA: 0x211C17C Offset: 0x211C17C VA: 0x211C17C Slot: 63
	protected virtual void SetupTypeSpecificStaticContent() { }

	// RVA: 0x21263B4 Offset: 0x21263B4 VA: 0x21263B4
	private IPlayerFundStatsController PrepareFundStatsController(GLDEJHDFNOK.DCKBDDFMGNO payMethod) { }

	// RVA: 0x211E45C Offset: 0x211E45C VA: 0x211E45C
	private void PrepareStatsControllers() { }

	// RVA: 0x212662C Offset: 0x212662C VA: 0x212662C
	private void PrepareTypeSpecificStatsControllers() { }

	// RVA: 0x211E2A8 Offset: 0x211E2A8 VA: 0x211E2A8
	private void InitTable2Templates() { }

	// RVA: 0x211E3DC Offset: 0x211E3DC VA: 0x211E3DC
	private void InitVirtualBoundsHelper() { }

	// RVA: 0x211FBB4 Offset: 0x211FBB4 VA: 0x211FBB4
	private void BuildViewDataList(List<HJKACKOKCEF> categories, List<object> viewDataList, List<int> viewDataIndices) { }

	// RVA: 0x211F6B8 Offset: 0x211F6B8 VA: 0x211F6B8
	private void PopulateTabs(List<HJKACKOKCEF> categories) { }

	// RVA: 0x21203E8 Offset: 0x21203E8 VA: 0x21203E8
	private void PopulateShopItems(List<object> viewDataList) { }

	// RVA: 0x211CB64 Offset: 0x211CB64 VA: 0x211CB64 Slot: 64
	protected virtual void UpdateShopBackground() { }

	// RVA: 0x211B230 Offset: 0x211B230 VA: 0x211B230
	protected void UpdateShopTitleGroup(string titleContent, bool showGameMissionIcon, bool showTitleHelpBtn) { }

	// RVA: 0x2120B78 Offset: 0x2120B78 VA: 0x2120B78
	private void UpdateStatsControllers() { }

	// RVA: 0x2120AF8 Offset: 0x2120AF8 VA: 0x2120AF8
	private void UpdateTabsHighlightState() { }

	// RVA: 0x2126908 Offset: 0x2126908 VA: 0x2126908
	private void UpdatePurchaseBtnGroupContent(bool enable, string content) { }

	// RVA: 0x2126A1C Offset: 0x2126A1C VA: 0x2126A1C
	private void OnShopItemStartSale() { }

	// RVA: 0x2120E44 Offset: 0x2120E44 VA: 0x2120E44
	private void UpdatePOIMissionContent(HPNFKCFLLDJ selectedShopItemInfo) { }

	// RVA: 0x2120C88 Offset: 0x2120C88 VA: 0x2120C88
	private void UpdatePurchaseBtnState(HPNFKCFLLDJ selectedShopItemInfo, JPFEEMCJEEO result) { }

	// RVA: 0x212190C Offset: 0x212190C VA: 0x212190C
	private HPNFKCFLLDJ GetShopItemInfoWithSelection(int category, int shopItemID) { }

	// RVA: 0x21221B0 Offset: 0x21221B0 VA: 0x21221B0
	private JPFEEMCJEEO GetShopItemPreCheckResult(HPNFKCFLLDJ itemInfo, out CPDMBDFPHML dropCandidate) { }

	// RVA: 0x2123B1C Offset: 0x2123B1C VA: 0x2123B1C
	private UIHudInGameShopV2ItemController GetValidControllerWithMatchedItemID(int shopItemID) { }

	// RVA: 0x2126CE8 Offset: 0x2126CE8 VA: 0x2126CE8
	private void SelectAndFocusTabWithCategory(byte categoryType) { }

	// RVA: 0x2126778 Offset: 0x2126778 VA: 0x2126778
	private void SelectAndFocusTabWithIndex(int index) { }

	// RVA: 0x2126E90 Offset: 0x2126E90 VA: 0x2126E90
	private void FocusOnShopItemCategory(byte categoryType) { }

	// RVA: 0x2127218 Offset: 0x2127218 VA: 0x2127218
	private void OnScrollToCategoryItemTweenFinished() { }

	[IteratorStateMachine]
	// RVA: 0x2127288 Offset: 0x2127288 VA: 0x2127288
	private IEnumerator DelayFocusedCategoryItemVisualEffect() { }

	// RVA: 0x21207D4 Offset: 0x21207D4 VA: 0x21207D4
	private void SelectShopItemWithID(int selectedShopItemID) { }

	// RVA: 0x212733C Offset: 0x212733C VA: 0x212733C
	private void UpdateShopItemSelection(int selectedShopItemCategory, int selectedShopItemID) { }

	// RVA: 0x2121DF8 Offset: 0x2121DF8 VA: 0x2121DF8
	private void CancelShopItemSelection(bool skipDropCandidateTips) { }

	// RVA: 0x2127464 Offset: 0x2127464 VA: 0x2127464
	private void PlayDescGroupCollapseExpandAnimation(bool collapse) { }

	// RVA: 0x2127568 Offset: 0x2127568 VA: 0x2127568
	private void SampleDescGroupWithAnimation(bool collapse) { }

	// RVA: 0x2125AC8 Offset: 0x2125AC8 VA: 0x2125AC8
	private void HideShopItemDescriptionGroup() { }

	// RVA: 0x21255EC Offset: 0x21255EC VA: 0x21255EC
	private void CollapseExpandShopItemDescGroup(bool collapse, bool playAnimation) { }

	// RVA: 0x21232B8 Offset: 0x21232B8 VA: 0x21232B8
	private void UpdateShopItemLimitationDetails(HPNFKCFLLDJ shopItemInfo) { }

	// RVA: 0x21276D4 Offset: 0x21276D4 VA: 0x21276D4
	private void UpdateShopItemDescriptionGroupDetails(HPNFKCFLLDJ shopItemInfo) { }

	// RVA: 0x2127994 Offset: 0x2127994 VA: 0x2127994
	private void UpdateShopItemTags(HPNFKCFLLDJ shopItemInfo) { }

	// RVA: 0x2127AEC Offset: 0x2127AEC VA: 0x2127AEC
	private void UpdateShopItemUISkin(HPNFKCFLLDJ shopItemInfo) { }

	// RVA: 0x2128228 Offset: 0x2128228 VA: 0x2128228
	private void UpdateTagTableWidgetHeight() { }

	// RVA: 0x21280D0 Offset: 0x21280D0 VA: 0x21280D0
	private void AppendWeaponTags(JLKLCBKGBAO weaponData) { }

	// RVA: 0x2128328 Offset: 0x2128328 VA: 0x2128328
	private UIHudInventoryTagController GetTagController() { }

	// RVA: 0x2127F80 Offset: 0x2127F80 VA: 0x2127F80
	private void HideAllTagControllers() { }

	// RVA: 0x2120DAC Offset: 0x2120DAC VA: 0x2120DAC
	private void UpdateShopItemDescriptionGroup(HPNFKCFLLDJ selectedShopItemInfo) { }

	// RVA: 0x2128514 Offset: 0x2128514 VA: 0x2128514
	private bool IsDropCandidateTipsPresent() { }

	// RVA: 0x2122E30 Offset: 0x2122E30 VA: 0x2122E30
	private bool IsDropCandidateTipsAnimationPlaying() { }

	// RVA: 0x211F0BC Offset: 0x211F0BC VA: 0x211F0BC
	private void TryCancelHideDropCandidateTipsDelayCall() { }

	// RVA: 0x2123A30 Offset: 0x2123A30 VA: 0x2123A30
	private void HideDropCandidateTips() { }

	// RVA: 0x2121FA0 Offset: 0x2121FA0 VA: 0x2121FA0
	private void PlayTipsDropAnimationAndDelayHide() { }

	// RVA: 0x21285F0 Offset: 0x21285F0 VA: 0x21285F0
	private UIHudInGameShopV2DropCandidateTipsController EnsureDropCandidateTipsCtrl() { }

	// RVA: 0x2121060 Offset: 0x2121060 VA: 0x2121060
	private void UpdateDropCandidateTips(HPNFKCFLLDJ selectedShopItemInfo, JPFEEMCJEEO result, CPDMBDFPHML dropCandidate) { }

	// RVA: 0x211C254 Offset: 0x211C254 VA: 0x211C254 Slot: 65
	internal virtual NOKHDOJBDMI BuildInGameShopBuyReqMessage() { }

	// RVA: 0x2125188 Offset: 0x2125188 VA: 0x2125188
	private void SendBuyRequest() { }

	// RVA: 0x2125250 Offset: 0x2125250 VA: 0x2125250
	private bool TrySendBuyWithDroppingRequest(CPDMBDFPHML dropCandidate) { }

	// RVA: 0x2128744 Offset: 0x2128744 VA: 0x2128744
	public void OnTabEntryClicked(byte categoryType) { }

	// RVA: 0x21287BC Offset: 0x21287BC VA: 0x21287BC
	public void OnShopItemSelected(int selectedShopItemCategory, int selectedShopItemID) { }

	// RVA: 0x2128840 Offset: 0x2128840 VA: 0x2128840
	public void OpenWithShopType(JNGDAKAEFCJ shopType) { }

	// RVA: 0x212891C Offset: 0x212891C VA: 0x212891C
	public void EnsureFullRebuildOnTheFirstShow() { }

	// RVA: 0x211B7E4 Offset: 0x211B7E4 VA: 0x211B7E4
	public void .ctor() { }

	// RVA: 0x2128998 Offset: 0x2128998 VA: 0x2128998
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2128A88 Offset: 0x2128A88 VA: 0x2128A88
	private UITable2.IUITable2Item <InitTable2Templates>b__123_0() { }

	[CompilerGenerated]
	// RVA: 0x2128B2C Offset: 0x2128B2C VA: 0x2128B2C
	private UITable2.IUITable2Item <InitTable2Templates>b__123_1() { }

	// RVA: 0x2128BD0 Offset: 0x2128BD0 VA: 0x2128BD0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2128BD8 Offset: 0x2128BD8 VA: 0x2128BD8
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x2128BE0 Offset: 0x2128BE0 VA: 0x2128BE0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2128BE8 Offset: 0x2128BE8 VA: 0x2128BE8
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x2128BF0 Offset: 0x2128BF0 VA: 0x2128BF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TemplateType // TypeDefIndex: 17182
{

	// Fields
	public int value__; // 0x0
	public const UIHudInGameShopV2Controller.TemplateType Headline = 0;
	public const UIHudInGameShopV2Controller.TemplateType ShopItem = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17183
{

	// Fields
	public static readonly UIHudInGameShopV2Controller.<>c <>9; // 0x0
	public static Action <>9__58_0; // 0x8
	public static Action <>9__58_1; // 0x10

	// Methods

	// RVA: 0x2128BF8 Offset: 0x2128BF8 VA: 0x2128BF8
	private static void .cctor() { }

	// RVA: 0x2128C5C Offset: 0x2128C5C VA: 0x2128C5C
	public void .ctor() { }

	// RVA: 0x2128C64 Offset: 0x2128C64 VA: 0x2128C64
	internal void <SetControllerCursorEvent>b__58_0() { }

	// RVA: 0x2128CBC Offset: 0x2128CBC VA: 0x2128CBC
	internal void <SetControllerCursorEvent>b__58_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayFocusedCategoryItemVisualEffect>d__143 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17184
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInGameShopV2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2128D14 Offset: 0x2128D14 VA: 0x2128D14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2128D40 Offset: 0x2128D40 VA: 0x2128D40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2128D44 Offset: 0x2128D44 VA: 0x2128D44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2128FFC Offset: 0x2128FFC VA: 0x2128FFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2129004 Offset: 0x2129004 VA: 0x2129004 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2129044 Offset: 0x2129044 VA: 0x2129044 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
