// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSShopController : UIHudInGameShopBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16279
{

	// Fields
	private List<uint> m_ChoosedItemList; // 0xE8
	protected Dictionary<uint, UIHudCSEquipCategoryController> m_CategroyMap; // 0xF0
	private uint MYSTERYBOX_FILTER; // 0xF8
	protected uint m_FirstCategoryFilter; // 0xFC
	private UIHudAskPurchaseListController m_AskListCtrl; // 0x100
	private float m_AskListYOffset; // 0x108
	private List<UIPanel> m_Panels; // 0x110
	private uint m_QuickBuyItemId; // 0x118
	private Vector3 m_QuickBuyNormalPos; // 0x11C
	[CompilerGenerated]
	private bool <IsInShowPhase>k__BackingField; // 0x128
	public bool IsHideDetail; // 0x129
	private uint m_CurSelectedItemId; // 0x12C
	private uint m_CurSelectedAbilityPointLevelForDetailCtrl; // 0x130
	private uint m_CurSelectedAbilityPointLevel; // 0x134
	private bool m_MysteryBoxDataDirty; // 0x138
	private TweenPosition m_ShopTweenPosition; // 0x140
	private uint m_ItemIndex; // 0x148
	private bool m_IsResetToTop; // 0x14C
	private bool m_NeedResetToTop; // 0x14D
	private bool m_IsDelayRefreshCSShop; // 0x14E
	private string m_RoundShopBuffKey; // 0x150
	private const string LOC_KEY_ASK_BTN = "T_29_HI_TEAMREQ_BTN";
	private const string LOC_KEY_CANCEL_BTN = "TXT_MESSAGEBOX_CANCEL";
	private const uint NO_RANDOM_EVENT_AFFIX_ID = 4009;
	private const int TUTORIAL_TYPE_RARE = 1;
	private UIAtlas m_DefaultEventIconAtlas; // 0x158
	private string m_DefaultEventIconName; // 0x160
	private StringBuilder m_DetailDescSb; // 0x168
	private UIHudCSShopTeammateWeaponInfoController m_TeammateWeaponInfoController; // 0x170
	private UIHudCSShopTeammateWeaponInfoV2Controller m_TeammateWeaponInfoV2Controller; // 0x178
	private UIHudNewCSShopWeaponDetailController m_NewCSShopWeaponDetailController; // 0x180
	private UIHudNewCSShopEventDetailController m_EventDetailController; // 0x188
	private UITutorialIndicatorHandController m_IndicatorHandCtrl; // 0x190
	private uint m_HideCSAIECAGuideDelayID; // 0x198
	private GABHPLADFKO m_PurchaseBuyType; // 0x19C
	private bool m_NeedRefreshUIData; // 0x1A0
	private Coroutine m_RefreshUIDataCoroutine; // 0x1A8
	protected Vector3 m_TitleRootPosDefault; // 0x1B0
	protected Color m_TitleLabelColorDefault; // 0x1BC
	protected Vector3 m_CloseBtnPosDefault; // 0x1CC
	protected Color m_CloseIconColorDefault; // 0x1D8
	protected string m_CloseIconNameDefault; // 0x1E8
	protected Vector3 m_LeftTimeShowPosDefault; // 0x1F0
	protected Color m_BuyBtnLabelColorTopDefault; // 0x1FC
	protected Color m_BuyBtnLabelColorBottomDefault; // 0x20C
	protected string m_BuyBtnIconDefault; // 0x220
	private string m_DisableBuyBtnIconDefault; // 0x228
	private bool m_DisableBuyBtnLabelApplyGradientDefault; // 0x230
	private Color m_DisableBuyBtnLabelColorDefault; // 0x234
	private Color m_DisableBuyBtnLabelColorTopDefault; // 0x244
	private Color m_DisableBuyBtnLabelColorBottomDefault; // 0x254
	protected Color m_AskBtnLabelColorTopDefault; // 0x264
	protected Color m_AskBtnLabelColorBottomDefault; // 0x274
	protected string m_AskBtnIconDefault; // 0x288
	private VisualInstanceHolder m_AdditionalUIHolder; // 0x290
	private bool m_HideByPanel; // 0x298
	private float m_AskPurchaseBtnChatTime; // 0x29C
	private bool m_CanSendCoinMsg; // 0x2A0
	private uint m_ShowNewbieCSShopDragUpGuideDelayCallId; // 0x2A4

	// Properties
	public bool IsInShowPhase { get; set; }
	protected bool IsShowHideByPanelEnabled { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1CE5F00 Offset: 0x1CE5F00 VA: 0x1CE5F00
	public bool get_IsInShowPhase() { }

	[CompilerGenerated]
	// RVA: 0x1CE5F08 Offset: 0x1CE5F08 VA: 0x1CE5F08
	public void set_IsInShowPhase(bool value) { }

	// RVA: 0x1CE5F10 Offset: 0x1CE5F10 VA: 0x1CE5F10
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CE5FB4 Offset: 0x1CE5FB4 VA: 0x1CE5FB4 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x1CE6114 Offset: 0x1CE6114 VA: 0x1CE6114
	public static bool KillCamDontDestroy() { }

	// RVA: 0x1CE6158 Offset: 0x1CE6158 VA: 0x1CE6158 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CE61B0 Offset: 0x1CE61B0 VA: 0x1CE61B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CE620C Offset: 0x1CE620C VA: 0x1CE620C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CE85A4 Offset: 0x1CE85A4 VA: 0x1CE85A4 Slot: 39
	public override void Show() { }

	// RVA: 0x1CE8704 Offset: 0x1CE8704 VA: 0x1CE8704
	private void OnChanegSpecialFilterVisible(bool show) { }

	// RVA: 0x1CE8808 Offset: 0x1CE8808 VA: 0x1CE8808
	private void OnCSRefreshShopOnRefresh(uint filter) { }

	// RVA: 0x1CE88D8 Offset: 0x1CE88D8 VA: 0x1CE88D8
	private void OnCSRefreshShopRefreshCountChange(uint count) { }

	// RVA: 0x1CE8154 Offset: 0x1CE8154 VA: 0x1CE8154
	private void OpenTeammateWeaponInfo() { }

	// RVA: 0x1CE89A8 Offset: 0x1CE89A8 VA: 0x1CE89A8 Slot: 57
	protected override void RefreshCoinBtnStyle() { }

	// RVA: 0x1CE8B04 Offset: 0x1CE8B04 VA: 0x1CE8B04
	private void OnShowCSGuideSecondWeaponBuy(int value) { }

	// RVA: 0x1CE8C48 Offset: 0x1CE8C48 VA: 0x1CE8C48
	private void OnShowCSGuideStoreGold(int value) { }

	// RVA: 0x1CE8DFC Offset: 0x1CE8DFC VA: 0x1CE8DFC
	private void OnShowCSGuideStoreArmorBuy(int value) { }

	// RVA: 0x1CE8F40 Offset: 0x1CE8F40 VA: 0x1CE8F40
	private void OnAniFinishedShowGoldGuide() { }

	// RVA: 0x1CE9024 Offset: 0x1CE9024 VA: 0x1CE9024
	private void OnShowCSGuideStoreArmorItem(int value) { }

	// RVA: 0x1CE92A4 Offset: 0x1CE92A4 VA: 0x1CE92A4
	private void OnShowCSGuideStoreWeaponClose(int value) { }

	// RVA: 0x1CE955C Offset: 0x1CE955C VA: 0x1CE955C
	private void OnShowCSGuideStoreWeaponBuy(int value) { }

	// RVA: 0x1CE96A0 Offset: 0x1CE96A0 VA: 0x1CE96A0
	private void OnAniFinishedShowWeaponGuide() { }

	// RVA: 0x1CE990C Offset: 0x1CE990C VA: 0x1CE990C
	private void OnAniFinishedShowSecondWeaponGuide() { }

	// RVA: 0x1CE93D0 Offset: 0x1CE93D0 VA: 0x1CE93D0
	private void AdjustTutorialDepthAboveTeammateInfo() { }

	[IteratorStateMachine]
	// RVA: 0x1CE8D24 Offset: 0x1CE8D24 VA: 0x1CE8D24
	private IEnumerator DelayCall(float timer, Action action) { }

	// RVA: 0x1CE9B78 Offset: 0x1CE9B78 VA: 0x1CE9B78
	private void OnShowCSGuideSecondWeaponItem(int value) { }

	// RVA: 0x1CE9C6C Offset: 0x1CE9C6C VA: 0x1CE9C6C
	private void OnShowCSGuideStoreWeaponItem(int value) { }

	// RVA: 0x1CE9D60 Offset: 0x1CE9D60 VA: 0x1CE9D60 Slot: 58
	protected override void OnInitSpecialUIElement() { }

	// RVA: 0x1CEAD9C Offset: 0x1CEAD9C VA: 0x1CEAD9C Slot: 56
	protected override void RecordDefaultSkinInfo() { }

	// RVA: 0x1CEA460 Offset: 0x1CEA460 VA: 0x1CEA460
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x1CEB214 Offset: 0x1CEB214 VA: 0x1CEB214 Slot: 65
	protected override void OverrideCountDownColor() { }

	// RVA: 0x1CEAFC8 Offset: 0x1CEAFC8 VA: 0x1CEAFC8
	private void SetSkinElement(UISprite sprite, string name, string defaultName) { }

	// RVA: 0x1CEB2CC Offset: 0x1CEB2CC VA: 0x1CEB2CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CEBA68 Offset: 0x1CEBA68 VA: 0x1CEBA68 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1CED064 Offset: 0x1CED064 VA: 0x1CED064
	private void TryGetChildPanels() { }

	// RVA: 0x1CED234 Offset: 0x1CED234 VA: 0x1CED234 Slot: 69
	protected virtual void SetUIData() { }

	// RVA: 0x1CED564 Offset: 0x1CED564 VA: 0x1CED564
	private void SetItems(Player player) { }

	// RVA: 0x1CEDC80 Offset: 0x1CEDC80 VA: 0x1CEDC80
	private void InitAbilityPointLevelSelection() { }

	// RVA: 0x1CEDF10 Offset: 0x1CEDF10 VA: 0x1CEDF10
	private void OnReplaceRefreshShop() { }

	// RVA: 0x1CEE004 Offset: 0x1CEE004 VA: 0x1CEE004
	private void OnRefreshShop() { }

	// RVA: 0x1CEE080 Offset: 0x1CEE080 VA: 0x1CEE080
	private void DelayRefreshCSShop() { }

	// RVA: 0x1CEE110 Offset: 0x1CEE110 VA: 0x1CEE110 Slot: 70
	protected virtual void ResetShopItems() { }

	// RVA: 0x1CEE46C Offset: 0x1CEE46C VA: 0x1CEE46C
	private void RestrictShopScrollViewYWithinBounds() { }

	// RVA: 0x1CECEE4 Offset: 0x1CECEE4 VA: 0x1CECEE4
	private void RefreshShopScrollViewBounds() { }

	[IteratorStateMachine]
	// RVA: 0x1CEE5E4 Offset: 0x1CEE5E4 VA: 0x1CEE5E4
	private IEnumerator RefreshShopScrollViewBoundsNextFrame() { }

	// RVA: 0x1CEE690 Offset: 0x1CEE690 VA: 0x1CEE690 Slot: 71
	protected virtual void RefreshUIData(bool isPurchaseRefresh = false) { }

	// RVA: 0x1CEED24 Offset: 0x1CEED24 VA: 0x1CEED24 Slot: 72
	protected virtual UIHudCSEquipCategoryController CreateCategory(Transform container) { }

	// RVA: 0x1CEEDFC Offset: 0x1CEEDFC VA: 0x1CEEDFC
	private void OnItemDoubleClickBuy(uint itemId) { }

	// RVA: 0x1CEF000 Offset: 0x1CEF000 VA: 0x1CEF000 Slot: 62
	protected override void OnPurchaseBtnClick() { }

	// RVA: 0x1CF03EC Offset: 0x1CF03EC VA: 0x1CF03EC Slot: 64
	protected override void OnCloseBtnClick() { }

	// RVA: 0x1CF0558 Offset: 0x1CF0558 VA: 0x1CF0558 Slot: 40
	public override void Hide() { }

	// RVA: 0x1CF0814 Offset: 0x1CF0814 VA: 0x1CF0814 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1CF0970 Offset: 0x1CF0970 VA: 0x1CF0970 Slot: 73
	protected virtual bool OnCheckItemCanPurchase(Player player, CSShopItemData item, CHJDJHMPOJG itemData) { }

	// RVA: 0x1CECE84 Offset: 0x1CECE84 VA: 0x1CECE84
	protected bool get_IsShowHideByPanelEnabled() { }

	// RVA: 0x1CF0CF8 Offset: 0x1CF0CF8 VA: 0x1CF0CF8 Slot: 43
	public override bool IsVisible() { }

	// RVA: 0x1CF0E64 Offset: 0x1CF0E64 VA: 0x1CF0E64 Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x1CEFDCC Offset: 0x1CEFDCC VA: 0x1CEFDCC
	private bool CheckBooyahBountyCanBuy() { }

	// RVA: 0x1CEFB00 Offset: 0x1CEFB00 VA: 0x1CEFB00
	private bool CheckTechPointCanBuy() { }

	// RVA: 0x1CF0078 Offset: 0x1CF0078 VA: 0x1CF0078
	private bool CheckMushRoomCanBuy() { }

	// RVA: 0x1CF11CC Offset: 0x1CF11CC VA: 0x1CF11CC
	private bool CheckGhostEffectCanBuy() { }

	// RVA: 0x1CF14C4 Offset: 0x1CF14C4 VA: 0x1CF14C4
	private bool CheckGhostEffectCanAskBuy() { }

	// RVA: 0x1CF1750 Offset: 0x1CF1750 VA: 0x1CF1750
	private void OnAskPurchaseBtnClick() { }

	// RVA: 0x1CEC114 Offset: 0x1CEC114 VA: 0x1CEC114
	private void ClearUIData() { }

	// RVA: 0x1CF1A4C Offset: 0x1CF1A4C VA: 0x1CF1A4C
	private void OnItemSelected(uint selectedItemId, uint selectedPurchaseCnt) { }

	// RVA: 0x1CF22F0 Offset: 0x1CF22F0 VA: 0x1CF22F0
	private void ShowSelectedItemDetail(CSShopItemData shopItem) { }

	// RVA: 0x1CF23F8 Offset: 0x1CF23F8 VA: 0x1CF23F8
	private bool TryShowCSAbilityPointSkillDetail(CSShopItemData shopItem, uint itemId) { }

	// RVA: 0x1CF2188 Offset: 0x1CF2188 VA: 0x1CF2188
	private void SortTransformUnderDetailContainer() { }

	// RVA: 0x1CF2550 Offset: 0x1CF2550 VA: 0x1CF2550
	private void OnAbilityPointSelected(uint level) { }

	// RVA: 0x1CEDD4C Offset: 0x1CEDD4C VA: 0x1CEDD4C
	private void SetCurSelectedAbilityPointLevel(uint level) { }

	// RVA: 0x1CF29A8 Offset: 0x1CF29A8 VA: 0x1CF29A8
	private void RepositionShopTableKeepingCategoryX() { }

	// RVA: 0x1CF2E08 Offset: 0x1CF2E08 VA: 0x1CF2E08
	private void OnCSAbilityPointCanChooseLevelChanged(uint newValue, uint oldValue) { }

	// RVA: 0x1CF2F44 Offset: 0x1CF2F44 VA: 0x1CF2F44
	private void OnCSAbilityPointLevelInfoUpdated() { }

	// RVA: 0x1CF2FB0 Offset: 0x1CF2FB0 VA: 0x1CF2FB0
	private void OnCSAbilityPointInited() { }

	// RVA: 0x1CF3008 Offset: 0x1CF3008 VA: 0x1CF3008
	private void OnReinforceTokenChanged(int newTokenCount, int oldTokenCount) { }

	// RVA: 0x1CE8424 Offset: 0x1CE8424 VA: 0x1CE8424
	private void RefreshLoadoutReinforceTip() { }

	// RVA: 0x1CF1E74 Offset: 0x1CF1E74 VA: 0x1CF1E74
	private void RefreshQuickBuy(uint itemId) { }

	// RVA: 0x1CF307C Offset: 0x1CF307C VA: 0x1CF307C
	private void OnBtnQuickBuyClick() { }

	// RVA: 0x1CEC27C Offset: 0x1CEC27C VA: 0x1CEC27C
	private void RefreshPrices(uint purchaseCnt = 0) { }

	// RVA: 0x1CF3220 Offset: 0x1CF3220 VA: 0x1CF3220
	private void RefreshAskBtn(uint cost, bool isItemValid) { }

	// RVA: 0x1CF3878 Offset: 0x1CF3878 VA: 0x1CF3878
	private void RefreshAskBtnLabelAndState() { }

	// RVA: 0x1CF3750 Offset: 0x1CF3750 VA: 0x1CF3750
	private static bool IsItemListEqual(List<uint> a, List<uint> b) { }

	// RVA: 0x1CF3A6C Offset: 0x1CF3A6C VA: 0x1CF3A6C
	private void OnMysteryBoxChanged() { }

	// RVA: 0x1CECDA0 Offset: 0x1CECDA0 VA: 0x1CECDA0
	private void UpdateMysteryBoxUI() { }

	// RVA: 0x1CF3AF4 Offset: 0x1CF3AF4 VA: 0x1CF3AF4
	private void OnFreeCardCountChanged() { }

	// RVA: 0x1CF3B50 Offset: 0x1CF3B50 VA: 0x1CF3B50
	private void OnMysteryBoxOpen(UiHudOpenMysteryboxContext ctx) { }

	// RVA: 0x1CF3BEC Offset: 0x1CF3BEC VA: 0x1CF3BEC
	private void OnMysteryBoxClose() { }

	// RVA: 0x1CECD2C Offset: 0x1CECD2C VA: 0x1CECD2C
	private void ResetAnim() { }

	// RVA: 0x1CF3C84 Offset: 0x1CF3C84 VA: 0x1CF3C84
	private void OnTeammateCoinChange(int value) { }

	// RVA: 0x1CF3CE8 Offset: 0x1CF3CE8 VA: 0x1CF3CE8
	private void ClearData() { }

	// RVA: 0x1CF3DEC Offset: 0x1CF3DEC VA: 0x1CF3DEC Slot: 67
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1CF42E0 Offset: 0x1CF42E0 VA: 0x1CF42E0 Slot: 68
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1CF4364 Offset: 0x1CF4364 VA: 0x1CF4364
	private void OnItemCountChanged(GEvent data) { }

	// RVA: 0x1CF4540 Offset: 0x1CF4540 VA: 0x1CF4540
	private void OnPurchaseSuccess(UiCspurchaseSuccessContext data) { }

	// RVA: 0x1CF4A24 Offset: 0x1CF4A24 VA: 0x1CF4A24
	private void OnBuyBuffItemSuccess(uint buffId) { }

	// RVA: 0x1CF4C14 Offset: 0x1CF4C14 VA: 0x1CF4C14
	public void SetFreeShowView() { }

	// RVA: 0x1CE78A0 Offset: 0x1CE78A0 VA: 0x1CE78A0
	private void RefreshCSShopTipsValue() { }

	// RVA: 0x1CF4D54 Offset: 0x1CF4D54 VA: 0x1CF4D54
	public void SetCloseLeftTime(float time) { }

	// RVA: 0x1CF4934 Offset: 0x1CF4934 VA: 0x1CF4934
	private uint GetItemBuffId(int itemId) { }

	// RVA: 0x1CE7BEC Offset: 0x1CE7BEC VA: 0x1CE7BEC
	private void OnRoundShopBuffChange() { }

	// RVA: 0x1CF4F4C Offset: 0x1CF4F4C VA: 0x1CF4F4C
	private void OnCoinBtnClick() { }

	// RVA: 0x1CF5410 Offset: 0x1CF5410 VA: 0x1CF5410
	private void OnFilterSingleEffectChanged(int filterID, int itemID) { }

	// RVA: 0x1CF5488 Offset: 0x1CF5488 VA: 0x1CF5488
	private void OnTutorialFinalAffix(uint affixID) { }

	// RVA: 0x1CF54E8 Offset: 0x1CF54E8 VA: 0x1CF54E8
	private GameplayAffixConfigData GetRandomEventDetailData() { }

	// RVA: 0x1CE75D8 Offset: 0x1CE75D8 VA: 0x1CE75D8
	private void RefreshEventIcon() { }

	// RVA: 0x1CF56BC Offset: 0x1CF56BC VA: 0x1CF56BC
	private void OnEventBtnClick() { }

	// RVA: 0x1CF5808 Offset: 0x1CF5808 VA: 0x1CF5808
	public void ShowEventDetails() { }

	// RVA: 0x1CE74E8 Offset: 0x1CE74E8 VA: 0x1CE74E8
	public void HideEventDetails() { }

	// RVA: 0x1CF5BB8 Offset: 0x1CF5BB8 VA: 0x1CF5BB8
	public void RefreshEventDetailState() { }

	// RVA: 0x1CF5CE4 Offset: 0x1CF5CE4 VA: 0x1CF5CE4
	private void OnDetailBtnClick() { }

	// RVA: 0x1CE839C Offset: 0x1CE839C VA: 0x1CE839C
	public void SetDetailBtnVisible(bool isShow) { }

	// RVA: 0x1CECFEC Offset: 0x1CECFEC VA: 0x1CECFEC
	public void RefreshDetailGrid() { }

	// RVA: 0x1CF5F40 Offset: 0x1CF5F40 VA: 0x1CF5F40
	private static void OnWithdrawEnabledBtnClicked() { }

	// RVA: 0x1CF6034 Offset: 0x1CF6034 VA: 0x1CF6034
	private static void OnWithdrawDisabledBtnClicked() { }

	// RVA: 0x1CEA280 Offset: 0x1CEA280 VA: 0x1CEA280
	private void RefreshWithdrawBtnGroup() { }

	// RVA: 0x1CF6148 Offset: 0x1CF6148 VA: 0x1CF6148
	private void OnFinancialTrackedTransactionsChanged() { }

	// RVA: 0x1CF61CC Offset: 0x1CF61CC VA: 0x1CF61CC
	private void OnFinancialTransactionWithdrawalSuccess() { }

	// RVA: 0x1CF6268 Offset: 0x1CF6268 VA: 0x1CF6268
	private void OnBattleLevelLocalPlayerSelectionConfirm() { }

	// RVA: 0x1CF0460 Offset: 0x1CF0460 VA: 0x1CF0460
	private void TryShowNewbieCSShopEntryGuide() { }

	// RVA: 0x1CF6304 Offset: 0x1CF6304 VA: 0x1CF6304
	private void TryShowNewbieCSShopDragUpGuide() { }

	// RVA: 0x1CF64D4 Offset: 0x1CF64D4 VA: 0x1CF64D4
	private void TryShowNewbieCSShopPurchaseGuide() { }

	// RVA: 0x1CEB930 Offset: 0x1CEB930 VA: 0x1CEB930
	private void ClearShowNewbieCSShopDragUpGuideDelayCallId() { }

	// RVA: 0x1CF4E1C Offset: 0x1CF4E1C VA: 0x1CF4E1C
	private void TryShowNewbieCSShopGuide() { }

	// RVA: 0x1CF67F8 Offset: 0x1CF67F8 VA: 0x1CF67F8
	public void ChangeCSAIECAHandGuideState(bool isShow) { }

	// RVA: 0x1CF6868 Offset: 0x1CF6868 VA: 0x1CF6868
	public void ShowCSAIECAHandGuide() { }

	// RVA: 0x1CE84CC Offset: 0x1CE84CC VA: 0x1CE84CC
	public void CloseCSAIECAHandGuide() { }

	// RVA: 0x1CF6D78 Offset: 0x1CF6D78 VA: 0x1CF6D78
	public void OnItemBelowScrollViewBottom(UiBotagentCheckneedguideContext ctx) { }

	// RVA: 0x1CF6FD8 Offset: 0x1CF6FD8 VA: 0x1CF6FD8
	private void OnCSAgentReinforceGuide(uint itemID) { }

	// RVA: 0x1CF6C00 Offset: 0x1CF6C00 VA: 0x1CF6C00
	public void UpdateDepth(UIBaseController ctrl, int depth) { }

	// RVA: 0x1CF4490 Offset: 0x1CF4490 VA: 0x1CF4490
	private void ScheduleRefreshUIData() { }

	[IteratorStateMachine]
	// RVA: 0x1CF7398 Offset: 0x1CF7398 VA: 0x1CF7398
	private IEnumerator RefreshUIDataNextFrame() { }

	// RVA: 0x1CEB9E4 Offset: 0x1CEB9E4 VA: 0x1CEB9E4
	private void CancelPendingRefreshUIData() { }

	// RVA: 0x1CF7444 Offset: 0x1CF7444 VA: 0x1CF7444
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1CF75A8 Offset: 0x1CF75A8 VA: 0x1CF75A8
	private void <OnCoinBtnClick>b__159_0() { }

	[CompilerGenerated]
	// RVA: 0x1CF75B4 Offset: 0x1CF75B4 VA: 0x1CF75B4
	private void <TryShowNewbieCSShopDragUpGuide>b__179_0() { }

	// RVA: 0x1CF7724 Offset: 0x1CF7724 VA: 0x1CF7724
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x1CF772C Offset: 0x1CF772C VA: 0x1CF772C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CF7734 Offset: 0x1CF7734 VA: 0x1CF7734
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CF773C Offset: 0x1CF773C VA: 0x1CF773C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CF7744 Offset: 0x1CF7744 VA: 0x1CF7744
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x1CF774C Offset: 0x1CF774C VA: 0x1CF774C
	public void <>iFixBaseProxy_RefreshCoinBtnStyle() { }

	// RVA: 0x1CF7754 Offset: 0x1CF7754 VA: 0x1CF7754
	public void <>iFixBaseProxy_OnInitSpecialUIElement() { }

	// RVA: 0x1CF775C Offset: 0x1CF775C VA: 0x1CF775C
	public void <>iFixBaseProxy_RecordDefaultSkinInfo() { }

	// RVA: 0x1CF7764 Offset: 0x1CF7764 VA: 0x1CF7764
	public void <>iFixBaseProxy_OverrideCountDownColor() { }

	// RVA: 0x1CF776C Offset: 0x1CF776C VA: 0x1CF776C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1CF7774 Offset: 0x1CF7774 VA: 0x1CF7774
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1CF777C Offset: 0x1CF777C VA: 0x1CF777C
	public void <>iFixBaseProxy_OnPurchaseBtnClick() { }

	// RVA: 0x1CF7784 Offset: 0x1CF7784 VA: 0x1CF7784
	public void <>iFixBaseProxy_OnCloseBtnClick() { }

	// RVA: 0x1CF778C Offset: 0x1CF778C VA: 0x1CF778C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1CF7794 Offset: 0x1CF7794 VA: 0x1CF7794
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1CF779C Offset: 0x1CF779C VA: 0x1CF779C
	public bool <>iFixBaseProxy_IsVisible() { }

	// RVA: 0x1CF77A4 Offset: 0x1CF77A4 VA: 0x1CF77A4
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCall>d__62 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16276
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float timer; // 0x20
	public Action action; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1CF77AC Offset: 0x1CF77AC VA: 0x1CF77AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1CF77D8 Offset: 0x1CF77D8 VA: 0x1CF77D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1CF77DC Offset: 0x1CF77DC VA: 0x1CF77DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1CF78A8 Offset: 0x1CF78A8 VA: 0x1CF78A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1CF78B0 Offset: 0x1CF78B0 VA: 0x1CF78B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1CF78F0 Offset: 0x1CF78F0 VA: 0x1CF78F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshShopScrollViewBoundsNextFrame>d__100 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16277
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1CF78F8 Offset: 0x1CF78F8 VA: 0x1CF78F8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1CF7924 Offset: 0x1CF7924 VA: 0x1CF7924 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1CF7928 Offset: 0x1CF7928 VA: 0x1CF7928 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1CF79E8 Offset: 0x1CF79E8 VA: 0x1CF79E8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1CF79F0 Offset: 0x1CF79F0 VA: 0x1CF79F0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1CF7A30 Offset: 0x1CF7A30 VA: 0x1CF7A30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshUIDataNextFrame>d__190 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16278
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSShopController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1CF7A38 Offset: 0x1CF7A38 VA: 0x1CF7A38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1CF7A64 Offset: 0x1CF7A64 VA: 0x1CF7A64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1CF7A68 Offset: 0x1CF7A68 VA: 0x1CF7A68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1CF7B40 Offset: 0x1CF7B40 VA: 0x1CF7B40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1CF7B48 Offset: 0x1CF7B48 VA: 0x1CF7B48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1CF7B88 Offset: 0x1CF7B88 VA: 0x1CF7B88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
