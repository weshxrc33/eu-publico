// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_AvatarVaultController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19374
{

	// Fields
	private UIHUDUGC_AvatarVaultView m_View; // 0xB0
	private UIModelNewVault m_modelNewVault; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private UIModelCollection m_ModelCollection; // 0xC8
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xD0
	private UIHUDUGC_AvatarVaultAdditionalOutfitData m_AdditionalOutfitData; // 0xD8
	private UIStandardDrawerTabRemakeController m_FirstTabCtrl; // 0xE0
	private readonly List<UIHUDUGC_AvatarVaultController.EMainTab> m_MainTabs; // 0xE8
	private UIHUDUGC_AvatarVaultController.EMainTab m_CurrentMainTab; // 0xF0
	private CollectionDataManager.ECollectionWeaponType m_CurrentWeaponType; // 0xF4
	private uint m_CurrentWeaponID; // 0xF8
	private UINewVaultSecondTabController m_secondTabCtrl; // 0x100
	private UINewVaultNormalContainerController m_normalContainer; // 0x108
	private UIHUDUGC_AvatarVaultBundlePreviewController m_BundlePreviewCtrl; // 0x110
	private UIHUDUGC_AvatarVaultClothSetRecommendController m_ClothSetRecommendCtrl; // 0x118
	private UIHUDUGC_AvatarVaultItemDescController m_ItemDescCtrl; // 0x120
	private UIPopMenuSmallControler m_QualityFilterCtrl; // 0x128
	private int m_nCurFirstTabID; // 0x130
	private int m_nCurSecondTabID; // 0x134
	private int m_nCurSecondTabIndex; // 0x138
	private int m_nCurSelectItemID; // 0x13C
	private uint m_nCurSelectClothesSetID; // 0x140
	private bool m_IsClothesSetPanelShow; // 0x144
	private Coroutine m_CoroutineMovePanelShowClothesSet; // 0x148
	private int m_QualityFilterWidthLong; // 0x150
	private const int EMOTE_QUALITY_FILTER_WIDTH = 274;
	private int m_FilterTitleLeftAnchor; // 0x154
	private Vector3 m_CollectionContainerWithFilterPos; // 0x158
	private float m_NewVaultItemContainerScrollViewSizeYWithFilter; // 0x164
	private float m_NewVaultItemContainerScrollViewSizeYWithoutFilter; // 0x168
	private const string LOC_FASHION_EQUIPPED = "T_55_XJ_FASHION_EQUIPPED";
	private const string LOC_FASHION_EQUIP = "T_55_XJ_FASHION_EQUIP";
	private const string LOC_FASHION_DOWNLOAD = "T_55_XJ_FASHION_DOWNLOAD";
	private const string LOC_FASHION_DOWNLOADING = "T_55_XJ_FASHION_DOWNLOADING";
	private const string LOC_FASHION_RETRY = "T_55_XJ_FASHION_RETRY";
	private const string LOC_FASHION_GENDER_ERROR = "T_32_L_C_GENDER_ERROR";
	private const string LOC_FASHION_SPECIAL_AVATAR_ERROR = "T_51_MF_SPECIALSUIT";
	private const string LOC_FASHION_HEAD_ADDITIVE_ERROR = "T_23_L_A_NOT_HEADADDITIVE";
	private const string CLOTH_SET_RECOMMEND_SPRITE = "FF_UI_Vault_Icon_Suit";
	private const string CLOTH_SET_RECOMMEND_RETURN_SPRITE = "FF_UI_Vault_Icon_Return";
	private const int SET_CHANGE_PANEL_ADDITIONAL_SLIDE = 50;
	private const int SET_CHANGE_PANEL_MIN_DELTA = 10;
	private const int SET_CHANGE_PANEL_MOVE_SPEED = 15;
	private readonly uint[] m_DefaultSortIDs; // 0x170
	private uint[] m_curSortedItemIDs; // 0x178
	private List<UINewVaultItemViewData> m_curSortedItemViewDatas; // 0x180
	private Dictionary<uint, uint> m_dicClothesSetSelection; // 0x188
	private readonly UIHUDUGC_AvatarVaultDownloadTracker m_DownloadTracker; // 0x190
	private readonly HashSet<ResourceID> m_FailedWardrobeDownloadRes; // 0x198
	private Dictionary<int, List<UINewVaultSecondTabItemViewData>> m_dicSecondTabViewData; // 0x1A0
	private Dictionary<int, int> m_SecondTabCurrentSelectedQualityFilterDict; // 0x1A8
	private List<PopMenuData> m_QualityFilterPopDatas; // 0x1B0
	private HashSet<int> m_SecondTabCurrentQualityTypeSet; // 0x1B8
	private EQualityFilterType m_currentQualityFilterType; // 0x1C0
	private Dictionary<int, string> m_QualityFilterKeyDict; // 0x1C8
	private Dictionary<int, uint> m_QualityFilterColorDict; // 0x1D0
	private UIHUDUGC_EmoteContainerController m_EmoteContainer; // 0x1D8
	private UIHUDUGC_EmotePanelController m_EmotePanel; // 0x1E0
	private UGCInGameEmoteSlots m_EmoteSlots; // 0x1E8
	private UGCInGameTransformer m_Transformer; // 0x1F0
	private uint m_SelectedEmoteSlot; // 0x1F8
	private uint m_DraggingEmoteID; // 0x1FC
	private UGCInGameWeaponSkins m_WeaponSkins; // 0x200
	private readonly Dictionary<uint, List<uint>> m_WardrobeWeaponsByType; // 0x208
	private GameObject m_WeaponPrivilegeIconTemplate; // 0x210
	private readonly List<UIPrivilegeItemIconController> m_WeaponPrivilegeIcons; // 0x218
	private UIHudInventoryTagController m_WeaponPrivilegeTag; // 0x220
	private UIHUDUGC_WeaponPropertyPanelController m_WeaponPropertyPanel; // 0x228
	private GameObject m_WeaponPreviewStage; // 0x230
	private GameObject m_WeaponPreviewModel; // 0x238
	private Renderer[] m_WeaponPreviewGeometryRenderers; // 0x240
	private Bounds m_WeaponPreviewFitBounds; // 0x248
	private bool m_HasWeaponPreviewFitBounds; // 0x260
	private readonly List<UIHUDUGC_AvatarVaultController.WeaponPreviewTimeline> m_WeaponPreviewTimelines; // 0x268
	private readonly List<Object> m_WeaponPreviewTimelineAssets; // 0x270
	private Camera m_WeaponPreviewCamera; // 0x278
	private Camera m_WeaponPreviewCompositeCamera; // 0x280
	private UIWidget m_WeaponPreviewTouchArea; // 0x288
	private Camera m_WeaponPreviewUICamera; // 0x290
	private Light m_WeaponPreviewKeyLight; // 0x298
	private Light m_WeaponPreviewFillLight; // 0x2A0
	private Quaternion m_WeaponPreviewOriginRotation; // 0x2A8
	private Coroutine m_WeaponPreviewResetCoroutine; // 0x2B8
	private ResourceID m_WeaponPreviewResourceID; // 0x2C0
	private uint m_WeaponPreviewTicket; // 0x2C4
	private uint m_PreviewWeaponID; // 0x2C8
	private int m_PreviewWeaponSkinID; // 0x2CC

	// Properties
	private UINewVaultNormalContainerController NormalContainer { get; }
	private UIHUDUGC_AvatarVaultBundlePreviewController BundlePreviewController { get; }
	private UIHUDUGC_AvatarVaultItemDescController ItemDescController { get; }
	private bool IsTransformerTab { get; }
	private bool UsesEmoteItemContainer { get; }

	// Methods

	// RVA: 0x2B66948 Offset: 0x2B66948 VA: 0x2B66948
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B669FC Offset: 0x2B669FC VA: 0x2B669FC
	private UINewVaultNormalContainerController get_NormalContainer() { }

	// RVA: 0x2B66C30 Offset: 0x2B66C30 VA: 0x2B66C30
	private UIHUDUGC_AvatarVaultBundlePreviewController get_BundlePreviewController() { }

	// RVA: 0x2B66D90 Offset: 0x2B66D90 VA: 0x2B66D90
	private UIHUDUGC_AvatarVaultItemDescController get_ItemDescController() { }

	// RVA: 0x2B66EF0 Offset: 0x2B66EF0 VA: 0x2B66EF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B689EC Offset: 0x2B689EC VA: 0x2B689EC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B69004 Offset: 0x2B69004 VA: 0x2B69004
	private void ResetTransientViewState() { }

	// RVA: 0x2B69630 Offset: 0x2B69630 VA: 0x2B69630
	private void OnBtnCloseMaskClick() { }

	// RVA: 0x2B69730 Offset: 0x2B69730 VA: 0x2B69730
	private void RefreshAdditionalWardrobeOutfit() { }

	// RVA: 0x2B697BC Offset: 0x2B697BC VA: 0x2B697BC
	public void SetAdditionalOutfitData(UIHUDUGC_AvatarVaultAdditionalOutfitData additionalOutfitData) { }

	// RVA: 0x2B68A88 Offset: 0x2B68A88 VA: 0x2B68A88
	private void RefreshVault() { }

	// RVA: 0x2B69978 Offset: 0x2B69978 VA: 0x2B69978
	private void CreateWeaponMainTab() { }

	// RVA: 0x2B69F30 Offset: 0x2B69F30 VA: 0x2B69F30
	private void FitFirstTabHeightToNode() { }

	// RVA: 0x2B6A120 Offset: 0x2B6A120 VA: 0x2B6A120
	private void OnMainTabSelected(UIHUDUGC_AvatarVaultController.EMainTab mainTab) { }

	// RVA: 0x2B6B604 Offset: 0x2B6B604 VA: 0x2B6B604
	private void RefreshWeaponSecondGrid(CollectionDataManager.ECollectionWeaponType weaponType) { }

	// RVA: 0x2B6C05C Offset: 0x2B6C05C VA: 0x2B6C05C
	private void OnWeaponSelected(object data) { }

	// RVA: 0x2B6C158 Offset: 0x2B6C158 VA: 0x2B6C158 Slot: 58
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x2B6C2B0 Offset: 0x2B6C2B0 VA: 0x2B6C2B0 Slot: 59
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B6A958 Offset: 0x2B6A958 VA: 0x2B6A958
	private void RefreshItemDescPosition(UIHUDUGC_AvatarVaultController.EMainTab mainTab) { }

	// RVA: 0x2B6AAB0 Offset: 0x2B6AAB0 VA: 0x2B6AAB0
	private void InitFashionVault() { }

	// RVA: 0x2B6C434 Offset: 0x2B6C434 VA: 0x2B6C434
	private void RefreshCollectionContainerLayout() { }

	// RVA: 0x2B6CBC0 Offset: 0x2B6CBC0 VA: 0x2B6CBC0
	private void OnlyRefreshSecondTab() { }

	// RVA: 0x2B6C6CC Offset: 0x2B6C6CC VA: 0x2B6C6CC
	private List<UINewVaultSecondTabItemViewData> InitSecondTabData(int firstTabId) { }

	// RVA: 0x2B6E5B4 Offset: 0x2B6E5B4 VA: 0x2B6E5B4
	private int CompareSecondTabPriority(int current, int next) { }

	// RVA: 0x2B6E120 Offset: 0x2B6E120 VA: 0x2B6E120
	private bool HasVisibleItemInSecondTab(List<uint> itemList, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B6E794 Offset: 0x2B6E794 VA: 0x2B6E794
	private int SecondTabIndex2SecondTab(int secondIndex) { }

	// RVA: 0x2B6DE8C Offset: 0x2B6DE8C VA: 0x2B6DE8C
	private void SwitchSecondTab(int index, bool isForce = false) { }

	// RVA: 0x2B6D4BC Offset: 0x2B6D4BC VA: 0x2B6D4BC
	private UIEasyList OnlyRefreshItemRenderer() { }

	// RVA: 0x2B6F404 Offset: 0x2B6F404 VA: 0x2B6F404
	private bool CanReuseCurrentItemControllers(UIEasyList itemEasyList) { }

	// RVA: 0x2B6F648 Offset: 0x2B6F648 VA: 0x2B6F648
	private int GetDefaultSelectItemIndex() { }

	// RVA: 0x2B6CEC0 Offset: 0x2B6CEC0 VA: 0x2B6CEC0
	private void RefreshCurSortedItemData() { }

	// RVA: 0x2B6DF78 Offset: 0x2B6DF78 VA: 0x2B6DF78
	private List<uint> GetSortedItemIDsWithAdditional(UIModelNewVault.eSecondTab secondTab, UIModelNewVault.eFirstTab firstTab, bool sort = true) { }

	// RVA: 0x2B70700 Offset: 0x2B70700 VA: 0x2B70700
	private static bool IsWardrobeResourceAllowed(UIModelUGCResourceSelect.ETableType resType, uint resID) { }

	// RVA: 0x2B70770 Offset: 0x2B70770 VA: 0x2B70770
	private bool IsWardrobeItemAllowed(uint itemID, UIModelNewVault.eSecondTab secondTab, uint setID = 0) { }

	// RVA: 0x2B6FEA0 Offset: 0x2B6FEA0 VA: 0x2B6FEA0
	private bool IsAdditionalOutfit(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B6FF3C Offset: 0x2B6FF3C VA: 0x2B6FF3C
	private uint GetItemViewDataClothesSetID(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B70B78 Offset: 0x2B70B78 VA: 0x2B70B78
	private UINewVaultItemViewData GetCurrentSelectedItemViewData() { }

	// RVA: 0x2B6E6A0 Offset: 0x2B6E6A0 VA: 0x2B6E6A0
	private bool ShouldShowItem(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B70158 Offset: 0x2B70158 VA: 0x2B70158
	private bool IsOwnedWardrobeItem(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B70CA4 Offset: 0x2B70CA4 VA: 0x2B70CA4
	private bool IsOwnedClothesSetItem(uint itemID) { }

	// RVA: 0x2B70D98 Offset: 0x2B70D98 VA: 0x2B70D98
	private UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B6C358 Offset: 0x2B6C358 VA: 0x2B6C358
	private void RecycleItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B6E238 Offset: 0x2B6E238 VA: 0x2B6E238
	private int GetSecondTabCount(uint secondTabId, uint firstTabId) { }

	// RVA: 0x2B6FDF8 Offset: 0x2B6FDF8 VA: 0x2B6FDF8
	public EQualityFilterType GetItemQualityFilterType(byte quality) { }

	// RVA: 0x2B70EA0 Offset: 0x2B70EA0 VA: 0x2B70EA0
	private void OnClickSecondTab(int index) { }

	// RVA: 0x2B6F760 Offset: 0x2B6F760 VA: 0x2B6F760
	private void OnClickItem(int index) { }

	// RVA: 0x2B715A8 Offset: 0x2B715A8 VA: 0x2B715A8
	public void DispatchTapWardrobeItemEvent(int index) { }

	// RVA: 0x2B71678 Offset: 0x2B71678 VA: 0x2B71678
	private List<uint> BuildTapWardrobeItemOutfitIDs(int index) { }

	// RVA: 0x2B71770 Offset: 0x2B71770 VA: 0x2B71770
	public bool RecordWardrobeResourceDownloadRequest(UINewVaultItemViewData data, List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B71A00 Offset: 0x2B71A00 VA: 0x2B71A00
	private static UIHUDUGC_WardrobeCollectionType GetWardrobeCollectionType(UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x2B71A9C Offset: 0x2B71A9C VA: 0x2B71A9C
	public void RecordWardrobeResourceDownloadStarted() { }

	// RVA: 0x2B71C18 Offset: 0x2B71C18 VA: 0x2B71C18
	public bool IsWardrobeResourceDownloadRequestTracked(List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B71C8C Offset: 0x2B71C8C VA: 0x2B71C8C
	private bool RecordSelectedWardrobeResourceDownloadRequest(List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B71FD8 Offset: 0x2B71FD8 VA: 0x2B71FD8
	private void OnEquipmentBtnClick() { }

	// RVA: 0x2B72DA8 Offset: 0x2B72DA8 VA: 0x2B72DA8
	private void DispatchConfirmOutfitWardrobeEvent(List<uint> clothes) { }

	// RVA: 0x2B730D8 Offset: 0x2B730D8 VA: 0x2B730D8
	private static bool ShouldSyncOtherPlayerWardrobeOutfit() { }

	// RVA: 0x2B71B0C Offset: 0x2B71B0C VA: 0x2B71B0C
	private static UGCInGameWardrobeStats GetInGameWardrobeStats() { }

	// RVA: 0x2B731E4 Offset: 0x2B731E4 VA: 0x2B731E4
	private void SendConfirmedOutfitToServer(string playerEntityID, List<uint> clothes) { }

	// RVA: 0x2B7380C Offset: 0x2B7380C VA: 0x2B7380C
	private static FGKOEGNKFBE CreateWardrobeSyncParam(int clothID) { }

	// RVA: 0x2B738B8 Offset: 0x2B738B8 VA: 0x2B738B8
	private void OnDownloadBtnClick() { }

	// RVA: 0x2B6D714 Offset: 0x2B6D714 VA: 0x2B6D714
	private void RefreshActionButtons() { }

	// RVA: 0x2B72854 Offset: 0x2B72854 VA: 0x2B72854
	private bool IsCurrentSelectedItemEquipValid() { }

	// RVA: 0x2B74410 Offset: 0x2B74410 VA: 0x2B74410
	private EUIHUDUGCAvatarVaultEquipRestriction GetCurrentSelectedItemEquipRestriction() { }

	// RVA: 0x2B702A0 Offset: 0x2B702A0 VA: 0x2B702A0
	private EUIHUDUGCAvatarVaultEquipRestriction GetWardrobeItemEquipRestriction(uint itemID, UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B74510 Offset: 0x2B74510 VA: 0x2B74510
	private static string GetEquipRestrictionLocKey(EUIHUDUGCAvatarVaultEquipRestriction equipRestriction) { }

	// RVA: 0x2B70F10 Offset: 0x2B70F10 VA: 0x2B70F10
	private void RefreshSetChangeContainer() { }

	// RVA: 0x2B746F0 Offset: 0x2B746F0 VA: 0x2B746F0
	private List<UIHUDUGC_AvatarVaultSetChangeItemController> GetSetChangeItemControllers() { }

	// RVA: 0x2B69474 Offset: 0x2B69474 VA: 0x2B69474
	private void HideSetChangeContainer() { }

	// RVA: 0x2B70A18 Offset: 0x2B70A18 VA: 0x2B70A18
	private uint GetRememberedClothesSetID(uint likeItemID, uint baseSetID, List<uint> linkSetIdList) { }

	// RVA: 0x2B74AA0 Offset: 0x2B74AA0 VA: 0x2B74AA0
	private bool IsValidClothesSetSelection(uint baseSetID, uint selectedSetID, List<uint> linkSetIdList) { }

	// RVA: 0x2B74D50 Offset: 0x2B74D50 VA: 0x2B74D50
	private uint GetPreviewClothesSetID(uint itemID) { }

	// RVA: 0x2B74BD4 Offset: 0x2B74BD4 VA: 0x2B74BD4
	private uint GetEquippedClothesSetID(uint baseSetID, List<uint> linkSetIdList) { }

	// RVA: 0x2B74E70 Offset: 0x2B74E70 VA: 0x2B74E70
	private List<uint> GetCurrentAvatarClothes() { }

	// RVA: 0x2B75190 Offset: 0x2B75190 VA: 0x2B75190
	private uint GetCurrentMatchEquippedItemID(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x2B7533C Offset: 0x2B7533C VA: 0x2B7533C
	private uint GetCurrentMatchEquippedClothesLikeItemID() { }

	// RVA: 0x2B7500C Offset: 0x2B7500C VA: 0x2B7500C
	private bool IsClothesSetEquipped(List<uint> clothes, uint setID) { }

	// RVA: 0x2B71F48 Offset: 0x2B71F48 VA: 0x2B71F48
	private uint GetCurrentPreviewClothesSetID() { }

	// RVA: 0x2B754A4 Offset: 0x2B754A4 VA: 0x2B754A4
	private void OnBtnSetChangePanelClick() { }

	// RVA: 0x2B74944 Offset: 0x2B74944 VA: 0x2B74944
	private void ScrollClothesSetPanel(bool show) { }

	// RVA: 0x2B75518 Offset: 0x2B75518 VA: 0x2B75518
	private int GetSetChangeButtonHeight() { }

	// RVA: 0x2B75618 Offset: 0x2B75618 VA: 0x2B75618
	private void SetPanelClothesSetShow(int posY) { }

	[IteratorStateMachine]
	// RVA: 0x2B756B8 Offset: 0x2B756B8 VA: 0x2B756B8
	private IEnumerator MovePanelShowClothesSet(int posY) { }

	// RVA: 0x2B75784 Offset: 0x2B75784 VA: 0x2B75784
	private void OnClothesSetChangeClick(uint setID) { }

	// RVA: 0x2B745F0 Offset: 0x2B745F0 VA: 0x2B745F0
	private void UpdateCurrentSelectedClothesSetViewData(uint setID) { }

	// RVA: 0x2B75884 Offset: 0x2B75884 VA: 0x2B75884
	private void RefreshSetChangeItemSelectState() { }

	// RVA: 0x2B6DBB4 Offset: 0x2B6DBB4 VA: 0x2B6DBB4
	private void RefreshBundlePreviewTitle() { }

	// RVA: 0x2B6ACC8 Offset: 0x2B6ACC8 VA: 0x2B6ACC8
	private void HideBundlePreviewTitle() { }

	// RVA: 0x2B714F0 Offset: 0x2B714F0 VA: 0x2B714F0
	private void RefreshItemDesc() { }

	// RVA: 0x2B6ADA0 Offset: 0x2B6ADA0 VA: 0x2B6ADA0
	private void HideItemDesc() { }

	// RVA: 0x2B76308 Offset: 0x2B76308 VA: 0x2B76308
	private uint GetCurrentItemDescDisplayItemID() { }

	// RVA: 0x2B6DD38 Offset: 0x2B6DD38 VA: 0x2B6DD38
	private void RefreshClothSetRecommendButton() { }

	// RVA: 0x2B76448 Offset: 0x2B76448 VA: 0x2B76448
	private bool CanShowClothSetRecommend() { }

	// RVA: 0x2B76530 Offset: 0x2B76530 VA: 0x2B76530
	private bool IsClothSetRecommendOpen() { }

	// RVA: 0x2B76618 Offset: 0x2B76618 VA: 0x2B76618
	private void OnClothSetRecommendClick() { }

	// RVA: 0x2B69570 Offset: 0x2B69570 VA: 0x2B69570
	private void CloseClothSetRecommendPanel() { }

	// RVA: 0x2B768DC Offset: 0x2B768DC VA: 0x2B768DC
	private void OnClothSetRecommendClose() { }

	// RVA: 0x2B688D4 Offset: 0x2B688D4 VA: 0x2B688D4
	private void SetActionButtonsActive(bool equipmentActive, bool downloadActive) { }

	// RVA: 0x2B7266C Offset: 0x2B7266C VA: 0x2B7266C
	private List<ResourceID> GetSelectedItemNeedDownloadRes() { }

	// RVA: 0x2B73A5C Offset: 0x2B73A5C VA: 0x2B73A5C
	private EDownloadContextState GetDownloadState(List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B76A24 Offset: 0x2B76A24 VA: 0x2B76A24
	private bool HasWardrobeDownloadFailure(List<ResourceID> needDownloadRes) { }

	// RVA: 0x2B718D0 Offset: 0x2B718D0 VA: 0x2B718D0
	private void ClearWardrobeDownloadFailure(List<ResourceID> needDownloadRes) { }

	[IDTag(1)]
	// RVA: 0x2B728C0 Offset: 0x2B728C0 VA: 0x2B728C0
	private bool IsWardrobeResourceDownloadReady(List<ResourceID> needDownloadRes) { }

	[IDTag(0)]
	// RVA: 0x2B743A4 Offset: 0x2B743A4 VA: 0x2B743A4
	private bool IsWardrobeResourceDownloadReady(EDownloadContextState downloadState) { }

	// RVA: 0x2B7298C Offset: 0x2B7298C VA: 0x2B7298C
	private List<uint> BuildLocalEquipClothes(uint itemID) { }

	// RVA: 0x2B76B78 Offset: 0x2B76B78 VA: 0x2B76B78
	private void ApplyWardrobeDataToClothes(List<uint> clothes, AvatarWardrobeData wardrobeData, bool isFemale, uint avatarID) { }

	// RVA: 0x2B76DA4 Offset: 0x2B76DA4 VA: 0x2B76DA4
	private void RemoveSetSlotInNeed(List<uint> clothes, AvatarWardrobeData wardrobeData) { }

	// RVA: 0x2B76F1C Offset: 0x2B76F1C VA: 0x2B76F1C
	private void RemoveConflictSlotInNeed(List<uint> clothes, AvatarWardrobeData wardrobeData, bool isFemale, uint avatarID) { }

	// RVA: 0x2B70038 Offset: 0x2B70038 VA: 0x2B70038
	private bool IsItemEquippedInLocalAvatar(uint itemID, UIModelNewVault.eSecondTab secondTab, uint clothesSetID = 0) { }

	// RVA: 0x2B705D4 Offset: 0x2B705D4 VA: 0x2B705D4
	private bool HasCurrentSelectedItem() { }

	// RVA: 0x2B72F1C Offset: 0x2B72F1C VA: 0x2B72F1C
	private void RefreshCurrentSecondTabIcon() { }

	// RVA: 0x2B770E8 Offset: 0x2B770E8 VA: 0x2B770E8
	private void OnQualityFilterClick() { }

	// RVA: 0x2B77620 Offset: 0x2B77620 VA: 0x2B77620
	private void OnQualityTypeSelected(object obj) { }

	// RVA: 0x2B6F8B8 Offset: 0x2B6F8B8 VA: 0x2B6F8B8
	private void SetQualityFilter(bool isOpenQualityFilter, EQualityFilterType currentQualityFilterType) { }

	// RVA: 0x2B77940 Offset: 0x2B77940 VA: 0x2B77940
	private void SetCollectionFilterLayout(bool showFilter) { }

	// RVA: 0x2B777CC Offset: 0x2B777CC VA: 0x2B777CC
	private void RefreshCurrentSecondTabCount() { }

	// RVA: 0x2B77BA0 Offset: 0x2B77BA0 VA: 0x2B77BA0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2B77D14 Offset: 0x2B77D14 VA: 0x2B77D14 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2B77DB0 Offset: 0x2B77DB0 VA: 0x2B77DB0
	private void OnOptionalResourceDownloadFailed(OptionalResourceFileDownloadFailedContext ctx) { }

	// RVA: 0x2B759FC Offset: 0x2B759FC VA: 0x2B759FC
	private void RefreshCurrentItemDownloadState() { }

	// RVA: 0x2B6C3C8 Offset: 0x2B6C3C8 VA: 0x2B6C3C8
	private bool get_IsTransformerTab() { }

	// RVA: 0x2B77AD0 Offset: 0x2B77AD0 VA: 0x2B77AD0
	private bool get_UsesEmoteItemContainer() { }

	// RVA: 0x2B74028 Offset: 0x2B74028 VA: 0x2B74028
	private uint GetTransformerEquipmentID(uint itemID) { }

	// RVA: 0x2B6AEBC Offset: 0x2B6AEBC VA: 0x2B6AEBC
	private void InitEmoteVault() { }

	// RVA: 0x2B7838C Offset: 0x2B7838C VA: 0x2B7838C
	private List<uint> GetDisplayedEmoteIDs() { }

	// RVA: 0x2B6E8C4 Offset: 0x2B6E8C4 VA: 0x2B6E8C4
	private void RefreshEmoteList(bool resetScroll = false) { }

	// RVA: 0x2B78E84 Offset: 0x2B78E84 VA: 0x2B78E84
	private void RefreshEmoteSecondTab() { }

	// RVA: 0x2B78980 Offset: 0x2B78980 VA: 0x2B78980
	private void OnEmoteItemSelected(int index, bool tapped = false) { }

	// RVA: 0x2B78FB4 Offset: 0x2B78FB4 VA: 0x2B78FB4
	public uint GetDisplayedEmoteSlotID(uint slot) { }

	// RVA: 0x2B790BC Offset: 0x2B790BC VA: 0x2B790BC
	public void SelectEmoteSlot(uint slot, bool replace = false) { }

	// RVA: 0x2B78D10 Offset: 0x2B78D10 VA: 0x2B78D10
	private void RefreshEmoteSlotOperations() { }

	// RVA: 0x2B79590 Offset: 0x2B79590 VA: 0x2B79590
	public void SetDraggingEmote(uint id, bool refresh = true) { }

	// RVA: 0x2B793C0 Offset: 0x2B793C0 VA: 0x2B793C0
	public void EquipEmoteToSlot(uint slot, uint id, bool fromDrag = false) { }

	// RVA: 0x2B7246C Offset: 0x2B7246C VA: 0x2B7246C
	private void OnEmoteEquipmentClick() { }

	// RVA: 0x2B73EB4 Offset: 0x2B73EB4 VA: 0x2B73EB4
	private bool IsSelectedEmoteItemEquipped() { }

	// RVA: 0x2B7409C Offset: 0x2B7409C VA: 0x2B7409C
	private void RefreshEmoteEquipmentButton() { }

	// RVA: 0x2B79624 Offset: 0x2B79624 VA: 0x2B79624
	private void OnEmoteSlotsChanged() { }

	// RVA: 0x2B78244 Offset: 0x2B78244 VA: 0x2B78244
	private void UnsubscribeEmoteSlots() { }

	// RVA: 0x2B796C0 Offset: 0x2B796C0 VA: 0x2B796C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B6A410 Offset: 0x2B6A410 VA: 0x2B6A410
	private List<uint> GetWardrobeWeaponTypes() { }

	// RVA: 0x2B79870 Offset: 0x2B79870 VA: 0x2B79870
	public uint GetMatchWeaponSkin(uint weaponID) { }

	// RVA: 0x2B798F0 Offset: 0x2B798F0 VA: 0x2B798F0
	public bool IsMatchWeaponSkinEquipped(uint weaponID, uint skinID) { }

	// RVA: 0x2B6B4D8 Offset: 0x2B6B4D8 VA: 0x2B6B4D8
	private void InitWeaponVault() { }

	// RVA: 0x2B7999C Offset: 0x2B7999C VA: 0x2B7999C
	private void Update() { }

	// RVA: 0x2B79A44 Offset: 0x2B79A44 VA: 0x2B79A44
	public List<WeaponSkinBaseInfo> GetWeaponSkinItems(uint weaponID) { }

	// RVA: 0x2B6BD38 Offset: 0x2B6BD38 VA: 0x2B6BD38
	private void RefreshWeaponSkinList() { }

	// RVA: 0x2B7A2D8 Offset: 0x2B7A2D8 VA: 0x2B7A2D8
	public void OnWeaponSkinSelected(WeaponSkinBaseInfo item) { }

	// RVA: 0x2B67500 Offset: 0x2B67500 VA: 0x2B67500
	private void InitWeaponSkinItemDesc() { }

	// RVA: 0x2B75DF8 Offset: 0x2B75DF8 VA: 0x2B75DF8
	private void RefreshWeaponSkinItemDesc() { }

	// RVA: 0x2B7AA88 Offset: 0x2B7AA88 VA: 0x2B7AA88
	private void RefreshWeaponSkinProperties(uint skinID) { }

	// RVA: 0x2B7A5D8 Offset: 0x2B7A5D8 VA: 0x2B7A5D8
	private void RefreshWeaponPrivilegeIcons(uint skinID) { }

	// RVA: 0x2B7AE98 Offset: 0x2B7AE98 VA: 0x2B7AE98
	private bool RefreshWeaponPrivilegeTag() { }

	// RVA: 0x2B7A36C Offset: 0x2B7A36C VA: 0x2B7A36C
	private void RefreshWeaponSkinNameQuality(uint quality) { }

	// RVA: 0x2B72358 Offset: 0x2B72358 VA: 0x2B72358
	private void OnWeaponEquipmentClick() { }

	// RVA: 0x2B73B5C Offset: 0x2B73B5C VA: 0x2B73B5C
	private void RefreshWeaponActionButtons() { }

	// RVA: 0x2B7B224 Offset: 0x2B7B224 VA: 0x2B7B224
	private void OnWeaponSkinsChanged() { }

	// RVA: 0x2B7973C Offset: 0x2B7973C VA: 0x2B7973C
	private void UnsubscribeWeaponSkins() { }

	// RVA: 0x2B77E7C Offset: 0x2B77E7C VA: 0x2B77E7C
	private void RefreshWeaponSkinPreview() { }

	// RVA: 0x2B7BA50 Offset: 0x2B7BA50 VA: 0x2B7BA50
	private void CreateWeaponSkinPreview(GameObject prefab, uint weaponID) { }

	// RVA: 0x2B7CFF8 Offset: 0x2B7CFF8 VA: 0x2B7CFF8
	private void InitializeWeaponPreviewTimelinePose(GameObject model) { }

	// RVA: 0x2B7E670 Offset: 0x2B7E670 VA: 0x2B7E670
	private static void GetWeaponPreviewLoopRange(PlayableDirector director, Transform modelRoot, out double start, out double end) { }

	// RVA: 0x2B7F0FC Offset: 0x2B7F0FC VA: 0x2B7F0FC
	private static void AdvanceWeaponPreviewIdleGraph(PlayableGraph graph, double loopStart, double loopEnd, float deltaTime) { }

	// RVA: 0x2B7F2B8 Offset: 0x2B7F2B8 VA: 0x2B7F2B8
	private void UpdateWeaponPreviewTimelines() { }

	// RVA: 0x2B7F60C Offset: 0x2B7F60C VA: 0x2B7F60C
	private static ControlTrack CreateWeaponPreviewControlTrack(ControlTrack source, PlayableDirector director, Transform modelRoot, List<Object> ownedAssets) { }

	// RVA: 0x2B7D920 Offset: 0x2B7D920 VA: 0x2B7D920
	private static PlayableGraph CreateWeaponPreviewIdleGraph(PlayableDirector director, Transform modelRoot, double time, List<Object> ownedAssets) { }

	// RVA: 0x2B7C5F4 Offset: 0x2B7C5F4 VA: 0x2B7C5F4
	private void EnsureWeaponSkinPreviewStage() { }

	// RVA: 0x2B7FE94 Offset: 0x2B7FE94 VA: 0x2B7FE94
	private Light AddWeaponPreviewLight(string name, LightType type, Vector3 position, Vector3 rotation, Color color, float intensity) { }

	// RVA: 0x2B8014C Offset: 0x2B8014C VA: 0x2B8014C
	private void LateUpdate() { }

	// RVA: 0x2B80260 Offset: 0x2B80260 VA: 0x2B80260
	private bool CanRenderWeaponSkinPreview() { }

	// RVA: 0x2B80474 Offset: 0x2B80474 VA: 0x2B80474
	private static bool IsWeaponPreviewUIRendering(Camera camera) { }

	// RVA: 0x2B805F4 Offset: 0x2B805F4 VA: 0x2B805F4
	private void OnWeaponPreviewCameraPreCull(Camera camera) { }

	// RVA: 0x2B80734 Offset: 0x2B80734 VA: 0x2B80734
	private void OnWeaponPreviewCameraPostRender(Camera camera) { }

	// RVA: 0x2B8083C Offset: 0x2B8083C VA: 0x2B8083C
	private void OnEnable() { }

	// RVA: 0x2B808B0 Offset: 0x2B808B0 VA: 0x2B808B0
	private void OnDisable() { }

	// RVA: 0x2B7D730 Offset: 0x2B7D730 VA: 0x2B7D730
	private void UpdateWeaponSkinPreviewCamera() { }

	// RVA: 0x2B80CDC Offset: 0x2B80CDC VA: 0x2B80CDC
	private static void ConfigureWeaponPreviewCompositeCamera(Camera composite, Camera preview) { }

	// RVA: 0x2B80910 Offset: 0x2B80910 VA: 0x2B80910
	private static bool ConfigureWeaponPreviewViewport(Camera preview, Camera uiCamera, UIWidget border) { }

	// RVA: 0x2B80DC0 Offset: 0x2B80DC0 VA: 0x2B80DC0
	private void FitWeaponSkinPreviewCamera() { }

	// RVA: 0x2B80F58 Offset: 0x2B80F58 VA: 0x2B80F58
	private static bool UpdateWeaponPreviewFitBounds(Renderer[] renderers, Transform root, ref Bounds bounds, bool hasBounds) { }

	// RVA: 0x2B81300 Offset: 0x2B81300 VA: 0x2B81300
	private static Bounds TransformWeaponPreviewBounds(Bounds bounds, Matrix4x4 matrix) { }

	// RVA: 0x2B8152C Offset: 0x2B8152C VA: 0x2B8152C
	private static void FitWeaponPreviewCamera(Camera camera, Bounds bounds) { }

	// RVA: 0x2B81864 Offset: 0x2B81864 VA: 0x2B81864
	private void OnWeaponPreviewDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x2B819D4 Offset: 0x2B819D4 VA: 0x2B819D4
	private void OnWeaponPreviewDragStart(GameObject go) { }

	// RVA: 0x2B81B3C Offset: 0x2B81B3C VA: 0x2B81B3C
	private void OnWeaponPreviewDragEnd(GameObject go) { }

	[IteratorStateMachine]
	// RVA: 0x2B81CA0 Offset: 0x2B81CA0 VA: 0x2B81CA0
	private IEnumerator ResetWeaponPreviewRotation() { }

	// RVA: 0x2B81AB4 Offset: 0x2B81AB4 VA: 0x2B81AB4
	private void StopWeaponPreviewRotationReset() { }

	// RVA: 0x2B7B404 Offset: 0x2B7B404 VA: 0x2B7B404
	private void ClearWeaponSkinPreviewModel() { }

	// RVA: 0x2B690FC Offset: 0x2B690FC VA: 0x2B690FC
	private void ReleaseWeaponSkinPreview() { }

	// RVA: 0x2B81D94 Offset: 0x2B81D94 VA: 0x2B81D94
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B824EC Offset: 0x2B824EC VA: 0x2B824EC
	private void <RefreshVault>b__70_0() { }

	[CompilerGenerated]
	// RVA: 0x2B824F4 Offset: 0x2B824F4 VA: 0x2B824F4
	private void <RefreshVault>b__70_1() { }

	[CompilerGenerated]
	// RVA: 0x2B824FC Offset: 0x2B824FC VA: 0x2B824FC
	private void <CreateWeaponMainTab>b__71_1() { }

	[CompilerGenerated]
	// RVA: 0x2B82504 Offset: 0x2B82504 VA: 0x2B82504
	private bool <RefreshWeaponSecondGrid>b__74_0(PopMenuData data) { }

	[CompilerGenerated]
	// RVA: 0x2B82594 Offset: 0x2B82594 VA: 0x2B82594
	private UIEasyListItemController <InitEmoteVault>b__190_0(Transform parent) { }

	[CompilerGenerated]
	// RVA: 0x2B82654 Offset: 0x2B82654 VA: 0x2B82654
	private bool <RefreshWeaponSkinList>b__218_0(WeaponSkinBaseInfo item) { }

	[CompilerGenerated]
	// RVA: 0x2B82678 Offset: 0x2B82678 VA: 0x2B82678
	private bool <RefreshWeaponSkinList>b__218_1(WeaponSkinBaseInfo item) { }

	// RVA: 0x2B82718 Offset: 0x2B82718 VA: 0x2B82718
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B82720 Offset: 0x2B82720 VA: 0x2B82720
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B82728 Offset: 0x2B82728 VA: 0x2B82728
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMainTab // TypeDefIndex: 19363
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_AvatarVaultController.EMainTab None = -1;
	public const UIHUDUGC_AvatarVaultController.EMainTab Fashion = 0;
	public const UIHUDUGC_AvatarVaultController.EMainTab Emote = 1;
	public const UIHUDUGC_AvatarVaultController.EMainTab Weapon = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class WeaponPreviewTimeline // TypeDefIndex: 19364
{

	// Fields
	public PlayableGraph Graph; // 0x10
	public double LoopStart; // 0x20
	public double LoopEnd; // 0x28
	public bool UseUnscaledTime; // 0x30

	// Methods

	// RVA: 0x2B8CC40 Offset: 0x2B8CC40 VA: 0x2B8CC40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19365
{

	// Fields
	public static readonly UIHUDUGC_AvatarVaultController.<>c <>9; // 0x0
	public static Comparison<uint> <>9__71_0; // 0x8
	public static Predicate<uint> <>9__93_0; // 0x10
	public static Comparison<uint> <>9__217_0; // 0x18

	// Methods

	// RVA: 0x2B8CC48 Offset: 0x2B8CC48 VA: 0x2B8CC48
	private static void .cctor() { }

	// RVA: 0x2B8CCAC Offset: 0x2B8CCAC VA: 0x2B8CCAC
	public void .ctor() { }

	// RVA: 0x2B8CCB4 Offset: 0x2B8CCB4 VA: 0x2B8CCB4
	internal int <CreateWeaponMainTab>b__71_0(uint a, uint b) { }

	// RVA: 0x2B8CD54 Offset: 0x2B8CD54 VA: 0x2B8CD54
	internal bool <IsWardrobeItemAllowed>b__93_0(uint id) { }

	// RVA: 0x2B8CD60 Offset: 0x2B8CD60 VA: 0x2B8CD60
	internal int <GetWeaponSkinItems>b__217_0(uint a, uint b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_0 // TypeDefIndex: 19366
{

	// Fields
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x10
	public uint likeItemID; // 0x18

	// Methods

	// RVA: 0x2B8CDF4 Offset: 0x2B8CDF4 VA: 0x2B8CDF4
	public void .ctor() { }

	// RVA: 0x2B8CDFC Offset: 0x2B8CDFC VA: 0x2B8CDFC
	internal bool <RefreshSetChangeContainer>b__0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 19367
{

	// Fields
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x10
	public int previousID; // 0x18
	public Action<int> <>9__1; // 0x20

	// Methods

	// RVA: 0x2B8CE34 Offset: 0x2B8CE34 VA: 0x2B8CE34
	public void .ctor() { }

	// RVA: 0x2B8CE3C Offset: 0x2B8CE3C VA: 0x2B8CE3C
	internal void <RefreshEmoteList>b__1(int index) { }

	// RVA: 0x2B8CE5C Offset: 0x2B8CE5C VA: 0x2B8CE5C
	internal bool <RefreshEmoteList>b__0(UINewVaultItemViewData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass196_0 // TypeDefIndex: 19368
{

	// Fields
	public uint equipped; // 0x10

	// Methods

	// RVA: 0x2B8CE80 Offset: 0x2B8CE80 VA: 0x2B8CE80
	public void .ctor() { }

	// RVA: 0x2B8CE88 Offset: 0x2B8CE88 VA: 0x2B8CE88
	internal bool <SelectEmoteSlot>b__0(UINewVaultItemViewData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 19369
{

	// Fields
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x10
	public uint weaponID; // 0x18

	// Methods

	// RVA: 0x2B8CEAC Offset: 0x2B8CEAC VA: 0x2B8CEAC
	public void .ctor() { }

	// RVA: 0x2B8CEB4 Offset: 0x2B8CEB4 VA: 0x2B8CEB4
	internal void <RefreshWeaponSkinPreview>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 19370
{

	// Fields
	public CollectionDataManager.ECollectionWeaponType currentWeaponType; // 0x10
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x18

	// Methods

	// RVA: 0x2B8D018 Offset: 0x2B8D018 VA: 0x2B8D018
	public void .ctor() { }

	// RVA: 0x2B8D020 Offset: 0x2B8D020 VA: 0x2B8D020
	internal void <CreateWeaponMainTab>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 19371
{

	// Fields
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x10
	public UIModelNewVault.eSecondTab secondTab; // 0x18

	// Methods

	// RVA: 0x2B8D044 Offset: 0x2B8D044 VA: 0x2B8D044
	public void .ctor() { }

	// RVA: 0x2B8D04C Offset: 0x2B8D04C VA: 0x2B8D04C
	internal bool <GetSortedItemIDsWithAdditional>b__0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MovePanelShowClothesSet>d__141 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19372
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x20
	public int posY; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B8D074 Offset: 0x2B8D074 VA: 0x2B8D074
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B8D0A0 Offset: 0x2B8D0A0 VA: 0x2B8D0A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B8D0A4 Offset: 0x2B8D0A4 VA: 0x2B8D0A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B8D1AC Offset: 0x2B8D1AC VA: 0x2B8D1AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B8D1B4 Offset: 0x2B8D1B4 VA: 0x2B8D1B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B8D1F4 Offset: 0x2B8D1F4 VA: 0x2B8D1F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeaponPreviewRotation>d__277 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19373
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_AvatarVaultController <>4__this; // 0x20
	private Quaternion <rotation>5__2; // 0x28
	private float <time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B8D1FC Offset: 0x2B8D1FC VA: 0x2B8D1FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B8D228 Offset: 0x2B8D228 VA: 0x2B8D228 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B8D22C Offset: 0x2B8D22C VA: 0x2B8D22C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B8D450 Offset: 0x2B8D450 VA: 0x2B8D450 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B8D458 Offset: 0x2B8D458 VA: 0x2B8D458 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B8D498 Offset: 0x2B8D498 VA: 0x2B8D498 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
