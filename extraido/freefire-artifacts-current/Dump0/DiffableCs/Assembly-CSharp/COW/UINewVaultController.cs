// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewVaultController : UIPreviewNavigationController, IUIModelDataChangeObserver, INewVaultMultiSelectComponent // TypeDefIndex: 22857
{

	// Fields
	private UINewVaultView m_View; // 0x150
	private UIModelNewVault m_modelNewVault; // 0x158
	private UIModelCollection m_modelCollection; // 0x160
	private UIModelRandomCollection m_modelRandomCollection; // 0x168
	private UIModelInventory m_modelInventory; // 0x170
	private UIModelLadderMatch m_modelLadder; // 0x178
	private UIModelOptionalDownload m_modelOptionalDownload; // 0x180
	private UIModelTailor m_ModelTailor; // 0x188
	private UIModelBigEvent m_ModelBigEvent; // 0x190
	private UIModelMall m_ModelMall; // 0x198
	private UIModelHyperBook m_ModelHyperBook; // 0x1A0
	private UIStandardTabController m_TabCtrl; // 0x1A8
	private UINewVaultSecondTabController m_secondTabCtrl; // 0x1B0
	private UIFrontEndPreviewController m_PreviewUIController; // 0x1B8
	private List<int> m_listSortedFirstTabID; // 0x1C0
	private uint[] m_curSortedItemIDs; // 0x1C8
	private List<UINewVaultItemViewData> m_curSortedItemViewDatas; // 0x1D0
	private int m_CurSortedTabEquipedItemIndex; // 0x1D8
	private int m_CurSortedTabEquipedItem; // 0x1DC
	private bool m_NeedScroll; // 0x1E0
	private List<StandardTabItemViewData> m_listFirstTabViewData; // 0x1E8
	private Dictionary<int, List<UINewVaultSecondTabItemViewData>> m_dicSecondTabViewData; // 0x1F0
	private UINewVaultEmoteSlotController[] m_emoteSlotControllerArray; // 0x1F8
	private UINewVaultEmoteSlotController m_curSelectEmoteSlot; // 0x200
	private UINewVaultNormalContainerController m_normalContainer; // 0x208
	private UINewVaultBannerContainerController m_bannerContainer; // 0x210
	private UINewVaultEmoteContainerController m_emoteContainer; // 0x218
	private UINewVaultHeadPicContainerController m_headPicContainer; // 0x220
	private UINewVaultMusicContainerController m_musicContainer; // 0x228
	private UINewVaultHeadPreviewController m_headPreviewCtrl; // 0x230
	private UINewVaultClothSetRecommendController m_ClothSetRecommendCtrl; // 0x238
	private UIColorPaletteController m_TailorColorPalette; // 0x240
	private UIPopMenuSmallControler m_QualityFilterCtrl; // 0x248
	private uint m_TailorId; // 0x250
	private bool m_bIsClickCloth; // 0x254
	private bool m_DefaultMusicCheckState; // 0x255
	private AvatarWardrobeData m_ClothesDataForHideBackpack; // 0x258
	private List<EventLogger.EventTypeItemsLoveChange.ItemChangeInfo> m_listItemsLoveChange; // 0x260
	private Coroutine m_CorShowEmote; // 0x268
	private Coroutine m_CorShowFinishAnim; // 0x270
	private Coroutine m_InitDelay; // 0x278
	private bool m_InitOwnOptionalData; // 0x280
	private int m_nTempEquipItemID; // 0x284
	private bool m_SelectOnlyWithoutEquip; // 0x288
	private int m_nCurFirstTabID; // 0x28C
	private int m_nCurFirstIndex; // 0x290
	private int m_nCurSecondTabID; // 0x294
	private int m_nCurSecondTabIndex; // 0x298
	private int m_nCurSelectItemID; // 0x29C
	private int m_nCurSelectItemIndex; // 0x2A0
	private uint m_nCurSelectClothesSetID; // 0x2A4
	private bool m_IsUsingOwnClothesSetBg; // 0x2A8
	private string m_CurrentOwnClothesSetBgUrl; // 0x2B0
	private Dictionary<uint, uint> m_dicClothesSetSelection; // 0x2B8
	private int m_nLastFirstTabID; // 0x2C0
	private int m_nLastFirstIndex; // 0x2C4
	private int m_nLastSecondTabID; // 0x2C8
	private int m_nLastSecondTabIndex; // 0x2CC
	private int m_nLastSelectItemID; // 0x2D0
	private int m_nLastSelectItemIndex; // 0x2D4
	private int m_nSelectEmoteSlotBagIndex; // 0x2D8
	private bool m_isSelectingEmoteSlotFromRefresh; // 0x2DC
	private bool m_NeedRecoverPreviewAfterOptionalDownload; // 0x2DD
	private bool m_bIsNewVaultModelInit; // 0x2DE
	private bool m_bISNewVaultModel_LovedItemsInit; // 0x2DF
	private bool m_bIsInventoryModelInit; // 0x2E0
	private bool m_bIsShowNavigationInit; // 0x2E1
	private bool m_bIsNewVaultModel_ClothesSetLovedItemsInit; // 0x2E2
	private InitState m_InitState; // 0x2E4
	private bool m_IsColorPanelShow; // 0x2E8
	private bool m_IsClothesSetPanelShow; // 0x2E9
	private Coroutine m_CoroutineMovePanelShowColor; // 0x2F0
	private Coroutine m_CoroutineMovePanelShowClothesSet; // 0x2F8
	private Coroutine m_CoroutineFollowEmoteSelectTips; // 0x300
	private uint m_PendingAutoDefaultFollowEmoteID; // 0x308
	private bool m_bIsNeedHandleJump; // 0x30C
	private int m_nJumpFirstTabId; // 0x310
	private int m_nJumpSecondTabId; // 0x314
	private int m_nJumpItemId; // 0x318
	private int m_nLastNavigationCloseFirstTabID; // 0x31C
	private int m_nLastNavigationCloseSecondTabID; // 0x320
	private int m_nLastNavigationCloseItemID; // 0x324
	private uint m_GuideDelayCall; // 0x328
	private const string DEFAULT_NEW_VAULT_GOTO_KEY = "T_32_LC_NEWVAULT_GOTO";
	private const string LOC_KEY_FOLLOWEMOTE_DEFAULT_TIPS = "T_54_SY_FOLLOWEMOTE_DEFAULT";
	private const string FINALSHOT_TAB_ENTERED = "FINALSHOT_TAB_ENTERED";
	private GameObject m_BGMPreview; // 0x330
	private UISprite m_BMGRecordIcon; // 0x338
	private List<UINewVaultClothItemController> m_CachedUINewVaultClothItems; // 0x340
	private List<UINewVaultCommonItemController> m_CachedUINewVaultCommonItems; // 0x348
	private List<UINewVaultClothesSetItemController> m_CachedNewVaultClothesSetItems; // 0x350
	private UINewVaultConfigController m_Config; // 0x358
	private bool m_NeedRefreshAvatar; // 0x360
	private bool m_ExternalIconFriendSwitchShow; // 0x361
	private uint m_LastAvatarId; // 0x364
	private UINewVaultEmotePanelController m_NewVaultEmotePanelCtrl; // 0x368
	private UINewVaultEmoteSlotItemController m_CurSelectEmoteSlotItemCtrl; // 0x370
	private bool m_IsDraggingNewVaultEmote; // 0x378
	private FrontendPreviewType m_CurPreviewUIType; // 0x37C
	private bool m_IsOpenMultiSelect; // 0x380
	private bool m_IsMultiSelectSwitchOpen; // 0x381
	private UIModelInventory m_ModelInventory; // 0x388
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x390
	private InventoryClothSeriesInfo m_curPreviewClothSeriesInfo; // 0x398
	private int m_QualityFilterWidthLong; // 0x3A0
	private int m_QualityFilterWidthShort; // 0x3A4
	private int m_QualityFilterWidthVeryShort; // 0x3A8
	private int m_FilterTitleLeftAnchor; // 0x3AC
	private Vector3 m_CollectionContainerWithFilterPos; // 0x3B0
	private Vector3 m_QualityFilterCtrlPosForMusic; // 0x3BC
	private float m_NewVaultItemContainerScrollViewSizeYWithFilter; // 0x3C8
	private float m_NewVaultItemContainerScrollViewSizeYWithoutFilter; // 0x3CC
	private EQualityFilterType m_currentQualityFilterType; // 0x3D0
	private string m_SearchKeyword; // 0x3D8
	private bool m_IsSearchActive; // 0x3E0
	private bool m_bIsWaitingHttp; // 0x3E1
	private readonly uint[] m_DefaultSortIDs; // 0x3E8
	private List<PopMenuData> m_QualityFilterPopDatas; // 0x3F0
	private Dictionary<int, string> m_QualityFilterKeyDict; // 0x3F8
	private Dictionary<int, uint> m_QualityFilterColorDict; // 0x400
	private Dictionary<int, int> m_SecondTabCurrentSelectedQualityFilterDict; // 0x408
	private HashSet<int> m_SecondTabCurrentQualityTypeSet; // 0x410
	private UIModelAvatar m_modelAvatar; // 0x418
	private uint m_unRefreshAvatarPos; // 0x420

	// Properties
	private UINewVaultNormalContainerController NormalContainer { get; }
	private UINewVaultBannerContainerController BannerContainer { get; }
	private UINewVaultEmoteContainerController EmoteContainer { get; }
	private UINewVaultHeadPicContainerController HeadPicContainer { get; }
	private UINewVaultMusicContainerController MusicContainer { get; }
	public int CurSecondTabID { get; }

	// Methods

	// RVA: 0x3CCA430 Offset: 0x3CCA430 VA: 0x3CCA430
	private UINewVaultNormalContainerController get_NormalContainer() { }

	// RVA: 0x3CCA65C Offset: 0x3CCA65C VA: 0x3CCA65C
	private UINewVaultBannerContainerController get_BannerContainer() { }

	// RVA: 0x3CCA830 Offset: 0x3CCA830 VA: 0x3CCA830
	private UINewVaultEmoteContainerController get_EmoteContainer() { }

	// RVA: 0x3CCAA04 Offset: 0x3CCAA04 VA: 0x3CCAA04
	private UINewVaultHeadPicContainerController get_HeadPicContainer() { }

	// RVA: 0x3CCABD8 Offset: 0x3CCABD8 VA: 0x3CCABD8
	private UINewVaultMusicContainerController get_MusicContainer() { }

	// RVA: 0x3CCADAC Offset: 0x3CCADAC VA: 0x3CCADAC
	public int get_CurSecondTabID() { }

	// RVA: 0x3CCAE0C Offset: 0x3CCAE0C VA: 0x3CCAE0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CCAEB8 Offset: 0x3CCAEB8 VA: 0x3CCAEB8 Slot: 94
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3CCAF18 Offset: 0x3CCAF18 VA: 0x3CCAF18
	private Transform GetSlotParentNodeByIndex(int index) { }

	// RVA: 0x3CCB068 Offset: 0x3CCB068 VA: 0x3CCB068
	private void OnSwitchSecondTabModifyEasyContainer() { }

	// RVA: 0x3CCB1E4 Offset: 0x3CCB1E4 VA: 0x3CCB1E4
	private UIEasyList GetCurEasyList() { }

	// RVA: 0x3CCB308 Offset: 0x3CCB308 VA: 0x3CCB308
	private void LoadEmoteSlots() { }

	// RVA: 0x3CCB4E8 Offset: 0x3CCB4E8 VA: 0x3CCB4E8
	private void RefreshEmoteBooyahCheck() { }

	// RVA: 0x3CCB640 Offset: 0x3CCB640 VA: 0x3CCB640
	private void RefreshEmoteBooyahCheckNew() { }

	// RVA: 0x3CCB798 Offset: 0x3CCB798 VA: 0x3CCB798
	private void OnClickEmoteSlot(int index, bool isSelectItem) { }

	// RVA: 0x3CCC04C Offset: 0x3CCC04C VA: 0x3CCC04C
	public UINewVaultEmoteSlotItemController GetEmoteSlotItemViewByIndex(int index) { }

	// RVA: 0x3CCC144 Offset: 0x3CCC144 VA: 0x3CCC144
	private void OnClickEmoteSlotNew(int index, bool isSelectItem) { }

	// RVA: 0x3CCC1CC Offset: 0x3CCC1CC VA: 0x3CCC1CC
	private void SelectEmoteSlotNew(int index, bool isSelectItem, bool needVibrate) { }

	// RVA: 0x3CCB9D0 Offset: 0x3CCB9D0 VA: 0x3CCB9D0
	private bool TrySelectEmoteItemFromSlot(uint emoteID) { }

	// RVA: 0x3CCCAF4 Offset: 0x3CCCAF4 VA: 0x3CCCAF4
	private void SelectEmoteItemInCurrentEasyList(uint emoteID, int dataIndex) { }

	// RVA: 0x3CCCA64 Offset: 0x3CCCA64 VA: 0x3CCCA64
	private int GetSelectableItemIndexForEmoteSlotItem(uint emoteID) { }

	// RVA: 0x3CCCDB4 Offset: 0x3CCCDB4 VA: 0x3CCCDB4
	private bool EnsureQualityFilterContainsItem(uint itemID) { }

	// RVA: 0x3CCC490 Offset: 0x3CCC490 VA: 0x3CCC490
	private bool TryQuickEquipSelectedEmoteToCurrentSlot(bool isSelectItem, uint slotEmoteID, bool isReplaceClick) { }

	// RVA: 0x3CCBAD8 Offset: 0x3CCBAD8 VA: 0x3CCBAD8
	private void RefreshEmoteEquipBtnAndUnEquipBtnState() { }

	// RVA: 0x3CCEBD8 Offset: 0x3CCEBD8 VA: 0x3CCEBD8
	private bool CurrentSelectItemCanSetDefaultFollowEmote() { }

	// RVA: 0x3CCEE9C Offset: 0x3CCEE9C VA: 0x3CCEE9C
	private bool CanSetDefaultFollowEmote(EmoteData emoteData) { }

	// RVA: 0x3CCEF3C Offset: 0x3CCEF3C VA: 0x3CCEF3C
	private bool IsFollowMoveEmote(uint emoteID) { }

	// RVA: 0x3CCF014 Offset: 0x3CCF014 VA: 0x3CCF014
	private int GetEquippedFollowMoveEmoteCount() { }

	// RVA: 0x3CCF134 Offset: 0x3CCF134 VA: 0x3CCF134
	private bool HasValidDefaultFollowEmote() { }

	// RVA: 0x3CCE804 Offset: 0x3CCE804 VA: 0x3CCE804
	private void PrepareAutoDefaultFollowEmote(uint emoteID) { }

	// RVA: 0x3CCF2AC Offset: 0x3CCF2AC VA: 0x3CCF2AC
	private bool IsPendingAutoDefaultFollowEmoteUpdate(UiCollectionEmoteUpdateContext data, uint emoteID) { }

	// RVA: 0x3CCF348 Offset: 0x3CCF348 VA: 0x3CCF348
	private void TryApplyPendingAutoDefaultFollowEmote(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x3CCED00 Offset: 0x3CCED00 VA: 0x3CCED00
	private void RefreshSetDefaultFollowEmoteButtonIcons() { }

	// RVA: 0x3CCF4AC Offset: 0x3CCF4AC VA: 0x3CCF4AC
	private void OnSetDefaultFollowEmoteBtnClick() { }

	// RVA: 0x3CCF868 Offset: 0x3CCF868 VA: 0x3CCF868
	private void InitFollowEmoteSelectTips() { }

	// RVA: 0x3CCF670 Offset: 0x3CCF670 VA: 0x3CCF670
	private void ShowFollowEmoteSelectTipsBriefly() { }

	[IteratorStateMachine]
	// RVA: 0x3CCFA10 Offset: 0x3CCFA10 VA: 0x3CCFA10
	private IEnumerator CoHideFollowEmoteSelectTips() { }

	// RVA: 0x3CCFAC4 Offset: 0x3CCFAC4 VA: 0x3CCFAC4
	private void TrySelectEquippedEmoteSlotNew() { }

	// RVA: 0x3CCC76C Offset: 0x3CCC76C VA: 0x3CCC76C
	private void RefreshEmoteSlotOperationStateNew() { }

	// RVA: 0x3CCFD18 Offset: 0x3CCFD18 VA: 0x3CCFD18
	private int GetFirstAvailableUnlockedEmptyEmoteSlotIndex() { }

	// RVA: 0x3CCFF98 Offset: 0x3CCFF98 VA: 0x3CCFF98
	private void RefreshEmoteSlots() { }

	// RVA: 0x3CD0520 Offset: 0x3CD0520 VA: 0x3CD0520
	private void RefreshEmoteLabel() { }

	// RVA: 0x3CD0730 Offset: 0x3CD0730 VA: 0x3CD0730
	private void OnSlotStartDrag() { }

	// RVA: 0x3CD07A4 Offset: 0x3CD07A4 VA: 0x3CD07A4
	private void OnSlotStartDragNew(Vector3 cloneObjectPos, ResourceID spriteResID) { }

	// RVA: 0x3CD0BC8 Offset: 0x3CD0BC8 VA: 0x3CD0BC8
	private void OnSlotEndDrag() { }

	// RVA: 0x3CD0C3C Offset: 0x3CD0C3C VA: 0x3CD0C3C
	private void OnSlotEndDragNew() { }

	// RVA: 0x3CD0CBC Offset: 0x3CD0CBC VA: 0x3CD0CBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CD2CC0 Offset: 0x3CD2CC0 VA: 0x3CD2CC0
	private void OnClothesUpdate() { }

	// RVA: 0x3CD30C8 Offset: 0x3CD30C8 VA: 0x3CD30C8
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x3CD3164 Offset: 0x3CD3164 VA: 0x3CD3164
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x3CD238C Offset: 0x3CD238C VA: 0x3CD238C
	private void BGMPreviewSetActive(bool active) { }

	// RVA: 0x3CD3200 Offset: 0x3CD3200 VA: 0x3CD3200
	private void OnBtnZoomInClick(bool needZoomInOrOut) { }

	// RVA: 0x3CD3288 Offset: 0x3CD3288 VA: 0x3CD3288
	private void OnEmoteUpdate(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x3CD3368 Offset: 0x3CD3368 VA: 0x3CD3368
	private void OnCallsignBtnToggled() { }

	// RVA: 0x3CD4964 Offset: 0x3CD4964 VA: 0x3CD4964
	private void OnHelpButtonClicked() { }

	// RVA: 0x3CD4B90 Offset: 0x3CD4B90 VA: 0x3CD4B90
	private void OnExternalIconHelpButtonClicked() { }

	// RVA: 0x3CD4DBC Offset: 0x3CD4DBC VA: 0x3CD4DBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3CD4E44 Offset: 0x3CD4E44 VA: 0x3CD4E44
	private void OnEmoteCheckClick() { }

	// RVA: 0x3CD5130 Offset: 0x3CD5130 VA: 0x3CD5130
	private void OnSuperEmoteCheckClick() { }

	// RVA: 0x3CD52E0 Offset: 0x3CD52E0 VA: 0x3CD52E0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3CD5B14 Offset: 0x3CD5B14 VA: 0x3CD5B14
	private void Init() { }

	// RVA: 0x3CD6370 Offset: 0x3CD6370 VA: 0x3CD6370 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	[IteratorStateMachine]
	// RVA: 0x3CD62BC Offset: 0x3CD62BC VA: 0x3CD62BC
	private IEnumerator InitDelay() { }

	// RVA: 0x3CD64EC Offset: 0x3CD64EC VA: 0x3CD64EC
	private void GenerateFullJumpParam(bool IsDirectUse) { }

	// RVA: 0x3CD58B4 Offset: 0x3CD58B4 VA: 0x3CD58B4
	private void NavigationByLastClostTab() { }

	// RVA: 0x3CD592C Offset: 0x3CD592C VA: 0x3CD592C
	private void NavigationByDataParm(UINavigationData navigationData) { }

	// RVA: 0x3CD65AC Offset: 0x3CD65AC VA: 0x3CD65AC
	private void Update() { }

	// RVA: 0x3CD6884 Offset: 0x3CD6884 VA: 0x3CD6884 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3CD6690 Offset: 0x3CD6690 VA: 0x3CD6690
	private bool IsHttpWaiting() { }

	// RVA: 0x3CD6E78 Offset: 0x3CD6E78 VA: 0x3CD6E78 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3CD8298 Offset: 0x3CD8298 VA: 0x3CD8298
	private void InitFirstTabData() { }

	// RVA: 0x3CD85F0 Offset: 0x3CD85F0 VA: 0x3CD85F0
	private List<UINewVaultSecondTabItemViewData> InitSecondTabData(int firstTabId) { }

	// RVA: 0x3CD8D78 Offset: 0x3CD8D78 VA: 0x3CD8D78
	private void SyncRefreshSecondViewDataByClothesBundle(int firstTabId) { }

	// RVA: 0x3CD907C Offset: 0x3CD907C VA: 0x3CD907C
	private void OnCloseTips(UIModelNewVault.eSecondTab obj) { }

	// RVA: 0x3CD90E0 Offset: 0x3CD90E0 VA: 0x3CD90E0
	private void OnRefreshSecondIcon(UIModelNewVault.eSecondTab tab, UINewVaultSecondTabItemController ctrl) { }

	// RVA: 0x3CD9158 Offset: 0x3CD9158 VA: 0x3CD9158
	private void RefreshFinalShotTabNewTips() { }

	// RVA: 0x3CD9794 Offset: 0x3CD9794 VA: 0x3CD9794
	private void OnClickSecondTab(int index) { }

	// RVA: 0x3CD9B00 Offset: 0x3CD9B00 VA: 0x3CD9B00
	private int ItemId2Index(int itemId) { }

	// RVA: 0x3CCCF74 Offset: 0x3CCCF74 VA: 0x3CCCF74
	private int GetItemViewDataIndexByItemID(int itemId) { }

	// RVA: 0x3CD9BEC Offset: 0x3CD9BEC VA: 0x3CD9BEC
	private void OnClickItem(int index) { }

	// RVA: 0x3CD9E44 Offset: 0x3CD9E44 VA: 0x3CD9E44
	private void RefreshSetRecommendBtnClickSameItem() { }

	// RVA: 0x3CDBE9C Offset: 0x3CDBE9C VA: 0x3CDBE9C
	private void ClearTempEquipID() { }

	// RVA: 0x3CD69A0 Offset: 0x3CD69A0 VA: 0x3CD69A0
	private bool ShouldCommitVaultPendingData(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x3CDBF00 Offset: 0x3CDBF00 VA: 0x3CDBF00
	private bool HasMusicAutoEquipPendingChange() { }

	// RVA: 0x3CDC004 Offset: 0x3CDC004 VA: 0x3CDC004
	private void RefreshLocalEquipState() { }

	// RVA: 0x3CDC644 Offset: 0x3CDC644 VA: 0x3CDC644
	private UINewVaultSecondTabItemViewData GetCurSecondTabViewData() { }

	// RVA: 0x3CDC808 Offset: 0x3CDC808 VA: 0x3CDC808
	public UIModelNewVault.eFirstTab GetCurFirstTab() { }

	// RVA: 0x3CDC868 Offset: 0x3CDC868 VA: 0x3CDC868
	public void SetSelectOnlyWithoutEquip(bool selectOnly) { }

	// RVA: 0x3CDC8D0 Offset: 0x3CDC8D0 VA: 0x3CDC8D0
	public bool ShouldSelectOnlyWithoutEquip() { }

	// RVA: 0x3CDCA04 Offset: 0x3CDCA04 VA: 0x3CDCA04
	private void RefreshSelectOnlyEquipState() { }

	// RVA: 0x3CDD004 Offset: 0x3CDD004 VA: 0x3CDD004
	private void OnSelectOnlyEquipBtnClick() { }

	// RVA: 0x3CDA96C Offset: 0x3CDA96C VA: 0x3CDA96C
	private void RecordTempEquipID(int selectItemID) { }

	// RVA: 0x3CD9F38 Offset: 0x3CD9F38 VA: 0x3CD9F38
	private void OnItemEnter() { }

	// RVA: 0x3CDAB64 Offset: 0x3CDAB64 VA: 0x3CDAB64
	private void OnItemExit() { }

	// RVA: 0x3CDEBCC Offset: 0x3CDEBCC VA: 0x3CDEBCC
	private bool CheckIsEquipedCurrentSelectClothesSet() { }

	// RVA: 0x3CDCE74 Offset: 0x3CDCE74 VA: 0x3CDCE74
	private void RefreshCanEquipBtnLabel() { }

	// RVA: 0x3CDDC0C Offset: 0x3CDDC0C VA: 0x3CDDC0C
	private void RefreshClothesSetEquipState() { }

	// RVA: 0x3CDDDE4 Offset: 0x3CDDDE4 VA: 0x3CDDDE4
	private void RefreshSetChangeContainer() { }

	// RVA: 0x3CDEC28 Offset: 0x3CDEC28 VA: 0x3CDEC28
	private void OnBtnSetChangePanelClick() { }

	// RVA: 0x3CDEC9C Offset: 0x3CDEC9C VA: 0x3CDEC9C
	private void ScrollClothesSetPanel(bool show) { }

	// RVA: 0x3CDEE48 Offset: 0x3CDEE48 VA: 0x3CDEE48
	private void SetPanelClothesSetShow(int posY) { }

	[IteratorStateMachine]
	// RVA: 0x3CDEEE8 Offset: 0x3CDEEE8 VA: 0x3CDEEE8
	private IEnumerator MovePanelShowClothesSet(int posY) { }

	// RVA: 0x3CDEFB4 Offset: 0x3CDEFB4 VA: 0x3CDEFB4
	private void OnClothesSetChangeClick(uint setID) { }

	// RVA: 0x3CDF10C Offset: 0x3CDF10C VA: 0x3CDF10C
	private void RefreshOwnClothesSetBg(uint setID, uint likeItemID = 0) { }

	// RVA: 0x3CDF2AC Offset: 0x3CDF2AC VA: 0x3CDF2AC
	private uint GetOwnClothesSetBgBundleID(uint setID, uint likeItemID = 0) { }

	// RVA: 0x3CDF40C Offset: 0x3CDF40C VA: 0x3CDF40C
	private string GetOwnClothesSetBgUrl(uint bundleID) { }

	// RVA: 0x3CDF588 Offset: 0x3CDF588 VA: 0x3CDF588
	private uint GetOwnClothesSetPreviewSetID(uint likeItemID) { }

	// RVA: 0x3CD8054 Offset: 0x3CD8054 VA: 0x3CD8054
	private void RestoreOwnClothesSetBg() { }

	// RVA: 0x3CD81FC Offset: 0x3CD81FC VA: 0x3CD81FC
	private void ClearUnequipedClothesSetSelection() { }

	// RVA: 0x3CCE624 Offset: 0x3CCE624 VA: 0x3CCE624
	private void RefreshCurrentSecondTabCount() { }

	// RVA: 0x3CD89B4 Offset: 0x3CD89B4 VA: 0x3CD89B4
	private int GetSecondTabCount(uint secondTabId, uint firstTabId) { }

	// RVA: 0x3CDF6B4 Offset: 0x3CDF6B4 VA: 0x3CDF6B4
	private void OnlyShowItemToPreview(int index = 0, bool isNavigation = false) { }

	// RVA: 0x3CDFFD8 Offset: 0x3CDFFD8 VA: 0x3CDFFD8
	private void OnChooseItemInPage(int index = 0) { }

	// RVA: 0x3CE091C Offset: 0x3CE091C VA: 0x3CE091C
	private void OnEquipVehicle(int itemID) { }

	[IDTag(1)]
	// RVA: 0x3CE0A5C Offset: 0x3CE0A5C VA: 0x3CE0A5C
	private void RequestChooseItem(UIModelNewVault.eSecondTab secondTab, int itemID, Action callback) { }

	[IDTag(0)]
	// RVA: 0x3CD3530 Offset: 0x3CD3530 VA: 0x3CD3530
	private void RequestChooseItem(UIModelNewVault.eSecondTab secondTab, int itemID, UIModelNewVault.eFirstTab firstTab) { }

	// RVA: 0x3CE1364 Offset: 0x3CE1364 VA: 0x3CE1364
	private void OnlyRefreshTabRedPoint() { }

	// RVA: 0x3CD8E20 Offset: 0x3CD8E20 VA: 0x3CD8E20
	private void SyncRefreshOthersTabRedPointByClothesBundle(int othersID) { }

	// RVA: 0x3CDAD2C Offset: 0x3CDAD2C VA: 0x3CDAD2C
	private void OnClickItemByID(int itemID) { }

	// RVA: 0x3CE1D2C Offset: 0x3CE1D2C VA: 0x3CE1D2C
	private UISprite BMGRecordIcon() { }

	// RVA: 0x3CE03AC Offset: 0x3CE03AC VA: 0x3CE03AC
	private void RefreshBGMPreview(uint itemId) { }

	// RVA: 0x3CE1870 Offset: 0x3CE1870 VA: 0x3CE1870
	private void UpdateNewGet(int itemId) { }

	// RVA: 0x3CE1BB0 Offset: 0x3CE1BB0 VA: 0x3CE1BB0
	private void RefreshClothSecondTab() { }

	// RVA: 0x3CDE730 Offset: 0x3CDE730 VA: 0x3CDE730
	private bool RefreshGotoBtn() { }

	// RVA: 0x3CDDA94 Offset: 0x3CDDA94 VA: 0x3CDDA94
	private void RefreshClothItemEquipState() { }

	// RVA: 0x3CDBD68 Offset: 0x3CDBD68 VA: 0x3CDBD68
	private void RefreshClothSetBtnState() { }

	// RVA: 0x3CCFCB8 Offset: 0x3CCFCB8 VA: 0x3CCFCB8
	private UIModelNewVault.eSecondTab GetCurSecondTab() { }

	// RVA: 0x3CD9DA8 Offset: 0x3CD9DA8 VA: 0x3CD9DA8
	private int Index2ItemID(int index) { }

	// RVA: 0x3CD98DC Offset: 0x3CD98DC VA: 0x3CD98DC
	private void SwitchSecondTab(int index, bool isForce = false) { }

	// RVA: 0x3CE25A0 Offset: 0x3CE25A0 VA: 0x3CE25A0
	private void OnQualityFilterClick() { }

	// RVA: 0x3CE2A94 Offset: 0x3CE2A94 VA: 0x3CE2A94
	private void OnQualityTypeSelected(object obj) { }

	// RVA: 0x3CE2F7C Offset: 0x3CE2F7C VA: 0x3CE2F7C
	public void CloseAllPreviewUI(bool isclear = false) { }

	// RVA: 0x3CDCDE8 Offset: 0x3CDCDE8 VA: 0x3CDCDE8
	private AvatarWardrobeData CurrentClothWardrobe(InventoryClothSeriesInfo clothSeriesInfo) { }

	// RVA: 0x3CCD108 Offset: 0x3CCD108 VA: 0x3CCD108
	private void RefreshCurSortedItemData(bool select_more = false) { }

	// RVA: 0x3CE3B70 Offset: 0x3CE3B70 VA: 0x3CE3B70
	private void RefreshSearchEmptyNode() { }

	// RVA: 0x3CE3F08 Offset: 0x3CE3F08 VA: 0x3CE3F08
	private bool CheckContainKeyWord(string keyword, string itemName) { }

	// RVA: 0x3CE3C98 Offset: 0x3CE3C98 VA: 0x3CE3C98
	private uint GetCurClothSeriesItemID(uint ClothItemID) { }

	// RVA: 0x3CE40AC Offset: 0x3CE40AC VA: 0x3CE40AC
	private void RefreshQualityFilterUI(EQualityFilterType qualityFilterType) { }

	// RVA: 0x3CCDC94 Offset: 0x3CCDC94 VA: 0x3CCDC94
	private void SetQualityFilterAndSearch(bool isOpenQualityFilter, EQualityFilterType currentQualityFilterType) { }

	// RVA: 0x3CCD060 Offset: 0x3CCD060 VA: 0x3CCD060
	public EQualityFilterType GetItemQualityFilterType(byte quality) { }

	// RVA: 0x3CE00E4 Offset: 0x3CE00E4 VA: 0x3CE00E4
	public void OnlyShowPreviewItem(bool needRefreshAvatar = true, uint showItemID = 0) { }

	// RVA: 0x3CDD508 Offset: 0x3CDD508 VA: 0x3CDD508
	private void UpdateLocalAvatarCloth(List<uint> checkOptionalIds) { }

	// RVA: 0x3CDD978 Offset: 0x3CDD978 VA: 0x3CDD978
	private void ClickDefaultClothStyle(uint showItemID = 0) { }

	// RVA: 0x3CE430C Offset: 0x3CE430C VA: 0x3CE430C
	public void OnOneKeySetClothBtnClick(UiInventoryClothpreviewContext ctx) { }

	// RVA: 0x3CE3024 Offset: 0x3CE3024 VA: 0x3CE3024
	private void AdjustUIOnSecondTabEnter() { }

	// RVA: 0x3CE232C Offset: 0x3CE232C VA: 0x3CE232C
	private void OnSecondTabEnter() { }

	// RVA: 0x3CE22AC Offset: 0x3CE22AC VA: 0x3CE22AC
	private void ApplyCurrentTabScrollViewLayout() { }

	// RVA: 0x3CE209C Offset: 0x3CE209C VA: 0x3CE209C
	private void OnSecondTabExit() { }

	// RVA: 0x3CE4CD8 Offset: 0x3CE4CD8 VA: 0x3CE4CD8
	private void ClearUIOnSecondTabExit() { }

	// RVA: 0x3CD6A64 Offset: 0x3CD6A64 VA: 0x3CD6A64
	private void UpdateDataToServer(UIModelNewVault.eSecondTab secondTab, int itemId, UIModelNewVault.eFirstTab firstTab) { }

	// RVA: 0x3CE590C Offset: 0x3CE590C VA: 0x3CE590C
	private void RequestChooseBagShow(bool isBagShowInGame, int itemID) { }

	// RVA: 0x3CE4878 Offset: 0x3CE4878 VA: 0x3CE4878
	private void CloseTipBySecondTabExit() { }

	// RVA: 0x3CE1EA4 Offset: 0x3CE1EA4 VA: 0x3CE1EA4
	private int SecondTabIndex2SecondTab(int secondIndex) { }

	// RVA: 0x3CE5A40 Offset: 0x3CE5A40 VA: 0x3CE5A40
	private int SecondTabId2Index(int secondTabId) { }

	// RVA: 0x3CE5B70 Offset: 0x3CE5B70 VA: 0x3CE5B70
	private int FirstTabIndex2FirstTabID(int index) { }

	// RVA: 0x3CE178C Offset: 0x3CE178C VA: 0x3CE178C
	private int FirstTabID2Index(int tabId) { }

	// RVA: 0x3CE5C48 Offset: 0x3CE5C48 VA: 0x3CE5C48
	private void SwitchFirstTab(int index) { }

	// RVA: 0x3CE62BC Offset: 0x3CE62BC VA: 0x3CE62BC
	private void OnFirstTabEnter() { }

	// RVA: 0x3CD25B0 Offset: 0x3CD25B0 VA: 0x3CD25B0
	private void ClearAllRightNode() { }

	// RVA: 0x3CE5D50 Offset: 0x3CE5D50 VA: 0x3CE5D50
	private void OnFirstTabExit() { }

	// RVA: 0x3CE69A0 Offset: 0x3CE69A0 VA: 0x3CE69A0
	private void OnClickFirstTab(int index) { }

	// RVA: 0x3CE6AE4 Offset: 0x3CE6AE4 VA: 0x3CE6AE4
	private void OnlyRefreshFirstTab() { }

	// RVA: 0x3CE60E4 Offset: 0x3CE60E4 VA: 0x3CE60E4
	private void OnlyRefreshSecondTab() { }

	// RVA: 0x3CCD9E4 Offset: 0x3CCD9E4 VA: 0x3CCD9E4
	private UIEasyList OnlyRefreshItemRenderer(bool reset_scroll = true) { }

	// RVA: 0x3CE6C80 Offset: 0x3CE6C80 VA: 0x3CE6C80
	private void RefreshPlatformHeadPic() { }

	// RVA: 0x3CE6DB0 Offset: 0x3CE6DB0 VA: 0x3CE6DB0
	private int GetDefualtHeadPicIndex() { }

	// RVA: 0x3CE6EB4 Offset: 0x3CE6EB4 VA: 0x3CE6EB4
	private void OnIfSeriesItemChosen(InventoryClothSeriesInfo ctx) { }

	// RVA: 0x3CE7754 Offset: 0x3CE7754 VA: 0x3CE7754
	private void OnSeriesItemChangeIndex(UiLegendClothVaultColorPickContext ctx) { }

	// RVA: 0x3CE80E0 Offset: 0x3CE80E0 VA: 0x3CE80E0
	private void OnBtnColorPanelClick() { }

	// RVA: 0x3CE5760 Offset: 0x3CE5760 VA: 0x3CE5760
	private void ScrollColorPanel(bool show) { }

	// RVA: 0x3CE8154 Offset: 0x3CE8154 VA: 0x3CE8154
	private void SetPanelColorShow(int posY) { }

	[IteratorStateMachine]
	// RVA: 0x3CE81F4 Offset: 0x3CE81F4 VA: 0x3CE81F4
	private IEnumerator MovePanelShowColor(int posY) { }

	// RVA: 0x3CE7304 Offset: 0x3CE7304 VA: 0x3CE7304
	private void RefreshColorPanel(uint legendId) { }

	// RVA: 0x3CE82C0 Offset: 0x3CE82C0 VA: 0x3CE82C0
	private void OnClothSetRecommendClick() { }

	// RVA: 0x3CE0694 Offset: 0x3CE0694 VA: 0x3CE0694
	private void RefreshSwitchBackpack(uint id) { }

	// RVA: 0x3CE885C Offset: 0x3CE885C VA: 0x3CE885C
	private void OnClothSetRecommendClose() { }

	// RVA: 0x3CE8944 Offset: 0x3CE8944 VA: 0x3CE8944
	private void OnGotoAvatarProfileBtn() { }

	// RVA: 0x3CE8A90 Offset: 0x3CE8A90 VA: 0x3CE8A90
	private void OnOpenBtnClick() { }

	// RVA: 0x3CE91A8 Offset: 0x3CE91A8 VA: 0x3CE91A8
	private void OnFinalShotGotoBtnClick() { }

	// RVA: 0x3CD221C Offset: 0x3CD221C VA: 0x3CD221C
	private void RefreshSearchBtnIcon() { }

	// RVA: 0x3CE93B4 Offset: 0x3CE93B4 VA: 0x3CE93B4
	private void ApplySearchFilter() { }

	// RVA: 0x3CE9518 Offset: 0x3CE9518 VA: 0x3CE9518
	private void OnSearchBtnClick() { }

	// RVA: 0x3CDE3A8 Offset: 0x3CDE3A8 VA: 0x3CDE3A8
	private void RefreshFinalShotGotoBtn() { }

	// RVA: 0x3CE8EDC Offset: 0x3CE8EDC VA: 0x3CE8EDC
	private bool CheckUseRank(uint id) { }

	// RVA: 0x3CE96F8 Offset: 0x3CE96F8 VA: 0x3CE96F8
	private void OnGotoBtnClick() { }

	// RVA: 0x3CE9B1C Offset: 0x3CE9B1C VA: 0x3CE9B1C
	private bool DefaultGotoHandler(uint itemId) { }

	// RVA: 0x3CE9D14 Offset: 0x3CE9D14 VA: 0x3CE9D14
	private int GetGachaIDByItemID(uint itemId) { }

	// RVA: 0x3CCE8A8 Offset: 0x3CCE8A8 VA: 0x3CCE8A8
	private void OnEquipBtnClick() { }

	// RVA: 0x3CEA010 Offset: 0x3CEA010 VA: 0x3CEA010
	private void OnUnEquipBtnClick() { }

	// RVA: 0x3CEA1B4 Offset: 0x3CEA1B4 VA: 0x3CEA1B4
	private void OnSelectMoreBtnClick() { }

	// RVA: 0x3CEA378 Offset: 0x3CEA378 VA: 0x3CEA378
	private void OnOpenAllBtnClick() { }

	// RVA: 0x3CEA734 Offset: 0x3CEA734 VA: 0x3CEA734
	private void OnCancelBtnClick() { }

	// RVA: 0x3CEA904 Offset: 0x3CEA904 VA: 0x3CEA904 Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CE07C4 Offset: 0x3CE07C4 VA: 0x3CE07C4
	private void RefreshAvatar() { }

	// RVA: 0x3CD2DC8 Offset: 0x3CD2DC8 VA: 0x3CD2DC8
	private void RefreshAllPage(int firstTabID, int secondTabID, Nullable<int> selectItemID) { }

	// RVA: 0x3CEADEC Offset: 0x3CEADEC VA: 0x3CEADEC Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CEAF08 Offset: 0x3CEAF08 VA: 0x3CEAF08
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3CEB834 Offset: 0x3CEB834 VA: 0x3CEB834
	public void RecycleItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3CEB130 Offset: 0x3CEB130 VA: 0x3CEB130
	private UINewVaultClothItemController GetUINewVaultClothItemController(Transform parent) { }

	// RVA: 0x3CEB610 Offset: 0x3CEB610 VA: 0x3CEB610
	private UINewVaultCommonItemController GetUINewVaultCommonItemController(Transform parent) { }

	// RVA: 0x3CEB3EC Offset: 0x3CEB3EC VA: 0x3CEB3EC
	private UINewVaultClothesSetItemController GetUINewVaultClothesSetItemController(Transform parent) { }

	// RVA: 0x3CEBE4C Offset: 0x3CEBE4C VA: 0x3CEBE4C Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x3CEBEE8 Offset: 0x3CEBEE8 VA: 0x3CEBEE8 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3CEBF50 Offset: 0x3CEBF50 VA: 0x3CEBF50 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3CDD8B0 Offset: 0x3CDD8B0 VA: 0x3CDD8B0
	public FrontEndPreviewComponent_NewVault GetFrontEndPreviewComponentInternal() { }

	// RVA: 0x3CEBFB0 Offset: 0x3CEBFB0 VA: 0x3CEBFB0
	private void OnTailorBtnClick() { }

	// RVA: 0x3CEC07C Offset: 0x3CEC07C VA: 0x3CEC07C
	private IUINewVaultLovableItem GetCurLovableItemController(bool needScroll) { }

	// RVA: 0x3CEC1C0 Offset: 0x3CEC1C0 VA: 0x3CEC1C0
	private void OnLoveBtnClick() { }

	// RVA: 0x3CDE8FC Offset: 0x3CDE8FC VA: 0x3CDE8FC
	private void RefreshLoveBtn(bool playVFX = false, bool forceHide = false) { }

	// RVA: 0x3CD72FC Offset: 0x3CD72FC VA: 0x3CD72FC
	private void LogItemsLoveChange() { }

	// RVA: 0x3CD7A10 Offset: 0x3CD7A10 VA: 0x3CD7A10
	private void LogClothesSetLoveChange() { }

	// RVA: 0x3CEC854 Offset: 0x3CEC854 VA: 0x3CEC854
	private void AddItemsLoveChangeLog(uint itemID, EventLogger.EventTypeItemsLoveChange.LoveChangeType change) { }

	// RVA: 0x3CECA14 Offset: 0x3CECA14 VA: 0x3CECA14
	private void OnNewVaultConfigClick() { }

	// RVA: 0x3CECD54 Offset: 0x3CECD54 VA: 0x3CECD54
	private void OnHyperBookClick() { }

	// RVA: 0x3CECE0C Offset: 0x3CECE0C VA: 0x3CECE0C
	private void OnConfigClose() { }

	// RVA: 0x3CECEAC Offset: 0x3CECEAC VA: 0x3CECEAC
	public void ShowExternalIconConfig(bool isShow) { }

	// RVA: 0x3CECF40 Offset: 0x3CECF40 VA: 0x3CECF40
	public void ShowLoveNode(bool isShow) { }

	// RVA: 0x3CECFBC Offset: 0x3CECFBC VA: 0x3CECFBC
	private void ChangeAvatarRefresh() { }

	// RVA: 0x3CE4704 Offset: 0x3CE4704 VA: 0x3CE4704
	public void ChangePreviewType() { }

	// RVA: 0x3CD61E0 Offset: 0x3CD61E0 VA: 0x3CD61E0
	private void RefreshCarolineSet() { }

	// RVA: 0x3CED094 Offset: 0x3CED094 VA: 0x3CED094
	private FrontendPreviewType GetPreviewType() { }

	// RVA: 0x3CED138 Offset: 0x3CED138 VA: 0x3CED138
	public GameObject GetDragDropCloneObject() { }

	// RVA: 0x3CD0AFC Offset: 0x3CD0AFC VA: 0x3CD0AFC
	public void SetDragDropIcon(ResourceID resourceID) { }

	// RVA: 0x3CD0A44 Offset: 0x3CD0A44 VA: 0x3CD0A44
	public void SetDragMove(Vector3 pos) { }

	// RVA: 0x3CD097C Offset: 0x3CD097C VA: 0x3CD097C
	public void SetDragDropConActive(bool show) { }

	// RVA: 0x3CD0884 Offset: 0x3CD0884 VA: 0x3CD0884
	public void SetDragPanelDepth() { }

	// RVA: 0x3CED1A0 Offset: 0x3CED1A0 VA: 0x3CED1A0
	public void SetEmoteTrashContainerActive(bool show) { }

	// RVA: 0x3CED21C Offset: 0x3CED21C VA: 0x3CED21C
	private uint GetOwnedItemCntInThridTab() { }

	// RVA: 0x3CE9644 Offset: 0x3CE9644 VA: 0x3CE9644
	private uint GetAllItemCntInSecondTab() { }

	// RVA: 0x3CED3EC Offset: 0x3CED3EC VA: 0x3CED3EC
	private void OnSkipAnimMaskBtnClick() { }

	// RVA: 0x3CED570 Offset: 0x3CED570 VA: 0x3CED570
	private void OnClothesSetEquipBtnClick() { }

	// RVA: 0x3CE43A8 Offset: 0x3CE43A8 VA: 0x3CE43A8
	private void RefreshMultiSelectSate(uint collectionSubType, uint uniqueID) { }

	// RVA: 0x3CEE098 Offset: 0x3CEE098 VA: 0x3CEE098
	public void RefreshRandomColletionMultiSelectLabel() { }

	// RVA: 0x3CEE244 Offset: 0x3CEE244 VA: 0x3CEE244
	private void OnClickRandomCheckBoxBtn() { }

	// RVA: 0x3CDC748 Offset: 0x3CDC748 VA: 0x3CDC748
	private uint GetMultiSelectEquipFirstItemID(int secondTab, int firstTab) { }

	// RVA: 0x3CEE590 Offset: 0x3CEE590 VA: 0x3CEE590
	private uint GetCurrentEquipSkinIDForMultiSelect() { }

	// RVA: 0x3CEE634 Offset: 0x3CEE634 VA: 0x3CEE634
	private void SortItemViewDatasWithMultiSelectRandomToSingle(uint firstSkinID) { }

	// RVA: 0x3CE11B4 Offset: 0x3CE11B4 VA: 0x3CE11B4
	private bool IsMultiSelectOpenInCache(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x3CE1264 Offset: 0x3CE1264 VA: 0x3CE1264
	private bool NeedRequestMultiSelectInRandomSkin(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x3CE1098 Offset: 0x3CE1098 VA: 0x3CE1098
	private bool NeedRequestMultiSelectInRandomSlot(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x3CD5C6C Offset: 0x3CD5C6C VA: 0x3CD5C6C
	private void SyncMultiSelectRandomCacheData() { }

	// RVA: 0x3CE1FCC Offset: 0x3CE1FCC VA: 0x3CE1FCC
	private void SetMultiSelectIsOpen() { }

	// RVA: 0x3CDEB40 Offset: 0x3CDEB40 VA: 0x3CDEB40
	private void TryShowRandomMultiSelectGuide() { }

	// RVA: 0x3CEE7C0 Offset: 0x3CEE7C0 VA: 0x3CEE7C0
	private void ShowRandomMultiSelectGuide() { }

	// RVA: 0x3CEE984 Offset: 0x3CEE984 VA: 0x3CEE984
	private void OnClickMultiTipsBtn() { }

	// RVA: 0x3CDA8E8 Offset: 0x3CDA8E8 VA: 0x3CDA8E8 Slot: 121
	public bool IsMultiSelectOpen() { }

	// RVA: 0x3CEEBB0 Offset: 0x3CEEBB0 VA: 0x3CEEBB0 Slot: 122
	public void RefreshMultiSelectLabel() { }

	// RVA: 0x3CEEC10 Offset: 0x3CEEC10 VA: 0x3CEEC10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3CEF1FC Offset: 0x3CEF1FC VA: 0x3CEF1FC
	private void <RefreshSetChangeContainer>b__219_0() { }

	[CompilerGenerated]
	// RVA: 0x3CEF204 Offset: 0x3CEF204 VA: 0x3CEF204
	private void <RefreshColorPanel>b__302_0() { }

	[CompilerGenerated]
	// RVA: 0x3CEF20C Offset: 0x3CEF20C VA: 0x3CEF20C
	private void <OnOpenAllBtnClick>b__320_0() { }

	// RVA: 0x3CEF3F4 Offset: 0x3CEF3F4 VA: 0x3CEF3F4
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x3CEF3FC Offset: 0x3CEF3FC VA: 0x3CEF3FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CEF404 Offset: 0x3CEF404 VA: 0x3CEF404
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3CEF40C Offset: 0x3CEF40C VA: 0x3CEF40C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3CEF414 Offset: 0x3CEF414 VA: 0x3CEF414
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x3CEF41C Offset: 0x3CEF41C VA: 0x3CEF41C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x3CEF424 Offset: 0x3CEF424 VA: 0x3CEF424
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3CEF42C Offset: 0x3CEF42C VA: 0x3CEF42C
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22848
{

	// Fields
	public static readonly UINewVaultController.<>c <>9; // 0x0
	public static Converter<UIEasyListItemController, UINewVaultEmoteItemController> <>9__140_0; // 0x8
	public static Action <>9__320_1; // 0x10

	// Methods

	// RVA: 0x3CF05AC Offset: 0x3CF05AC VA: 0x3CF05AC
	private static void .cctor() { }

	// RVA: 0x3CF0610 Offset: 0x3CF0610 VA: 0x3CF0610
	public void .ctor() { }

	// RVA: 0x3CF0618 Offset: 0x3CF0618 VA: 0x3CF0618
	internal UINewVaultEmoteItemController <SelectEmoteItemInCurrentEasyList>b__140_0(UIEasyListItemController item) { }

	// RVA: 0x3CF069C Offset: 0x3CF069C VA: 0x3CF069C
	internal void <OnOpenAllBtnClick>b__320_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass140_0 // TypeDefIndex: 22849
{

	// Fields
	public uint emoteID; // 0x10

	// Methods

	// RVA: 0x3CF06A0 Offset: 0x3CF06A0 VA: 0x3CF06A0
	public void .ctor() { }

	// RVA: 0x3CF06A8 Offset: 0x3CF06A8 VA: 0x3CF06A8
	internal bool <SelectEmoteItemInCurrentEasyList>b__1(UINewVaultEmoteItemController item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 22850
{

	// Fields
	public int index; // 0x10
	public UINewVaultController <>4__this; // 0x18

	// Methods

	// RVA: 0x3CF0838 Offset: 0x3CF0838 VA: 0x3CF0838
	public void .ctor() { }

	// RVA: 0x3CF0840 Offset: 0x3CF0840 VA: 0x3CF0840
	internal void <InitFirstTabData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass339_0 // TypeDefIndex: 22851
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x3CF0864 Offset: 0x3CF0864 VA: 0x3CF0864
	public void .ctor() { }

	// RVA: 0x3CF086C Offset: 0x3CF086C VA: 0x3CF086C
	internal bool <LogItemsLoveChange>b__0(EventLogger.EventTypeItemsLoveChange.ItemChangeInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass366_0 // TypeDefIndex: 22852
{

	// Fields
	public uint firstSkinID; // 0x10

	// Methods

	// RVA: 0x3CF0890 Offset: 0x3CF0890 VA: 0x3CF0890
	public void .ctor() { }

	// RVA: 0x3CF0898 Offset: 0x3CF0898 VA: 0x3CF0898
	internal bool <SortItemViewDatasWithMultiSelectRandomToSingle>b__0(UINewVaultItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoHideFollowEmoteSelectTips>d__157 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22853
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewVaultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3CF08BC Offset: 0x3CF08BC VA: 0x3CF08BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3CF08E8 Offset: 0x3CF08E8 VA: 0x3CF08E8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3CF08EC Offset: 0x3CF08EC VA: 0x3CF08EC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3CF0A50 Offset: 0x3CF0A50 VA: 0x3CF0A50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3CF0A58 Offset: 0x3CF0A58 VA: 0x3CF0A58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3CF0A98 Offset: 0x3CF0A98 VA: 0x3CF0A98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__183 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22854
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewVaultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3CF0AA0 Offset: 0x3CF0AA0 VA: 0x3CF0AA0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3CF0ACC Offset: 0x3CF0ACC VA: 0x3CF0ACC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3CF0AD0 Offset: 0x3CF0AD0 VA: 0x3CF0AD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3CF10F4 Offset: 0x3CF10F4 VA: 0x3CF10F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3CF10FC Offset: 0x3CF10FC VA: 0x3CF10FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3CF113C Offset: 0x3CF113C VA: 0x3CF113C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MovePanelShowClothesSet>d__223 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22855
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewVaultController <>4__this; // 0x20
	public int posY; // 0x28
	private int <minDelta>5__2; // 0x2C
	private int <moveSpeed>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3CF1144 Offset: 0x3CF1144 VA: 0x3CF1144
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3CF1170 Offset: 0x3CF1170 VA: 0x3CF1170 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3CF1174 Offset: 0x3CF1174 VA: 0x3CF1174 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3CF1288 Offset: 0x3CF1288 VA: 0x3CF1288 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3CF1290 Offset: 0x3CF1290 VA: 0x3CF1290 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3CF12D0 Offset: 0x3CF12D0 VA: 0x3CF12D0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MovePanelShowColor>d__301 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22856
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewVaultController <>4__this; // 0x20
	public int posY; // 0x28
	private int <minDelta>5__2; // 0x2C
	private int <moveSpeed>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3CF12D8 Offset: 0x3CF12D8 VA: 0x3CF12D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3CF1304 Offset: 0x3CF1304 VA: 0x3CF1304 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3CF1308 Offset: 0x3CF1308 VA: 0x3CF1308 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3CF1414 Offset: 0x3CF1414 VA: 0x3CF1414 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3CF141C Offset: 0x3CF141C VA: 0x3CF141C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3CF145C Offset: 0x3CF145C VA: 0x3CF145C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
