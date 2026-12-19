// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCMyWorksV2Controller : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23745
{

	// Fields
	private UIUGCMyWorksV2View m_View; // 0xB0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xB8
	private UIModelUGCMyWorks m_ModelUGCMyWorks; // 0xC0
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xC8
	private UIWaitingForRequestCircleController m_LoadingUI; // 0xD0
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0xD8
	private const string m_NewbiePopGuideKey = "NewbiePopGuide";
	private int m_CurrentSlotInfoIndex; // 0xE0
	private uint m_RefreshSlotScrollBoundsDelayCallKey; // 0xE4
	private uint m_RestoreSelectedSlotAfterNavigationDelayCallKey; // 0xE8
	private UIRoomCardListController m_RoomCardCtrl; // 0xF0
	private Transform m_BtnUpdateLogOriginalParent; // 0xF8
	private Vector3 m_BtnUpdateLogOriginalLocalPos; // 0x100
	private Transform m_BtnGoToCreatorCenterOriginalParent; // 0x110
	private Vector3 m_BtnGoToCreatorCenterOriginalLocalPos; // 0x118
	private bool m_ButtonsReparented; // 0x124
	private bool m_NeedNaviToCreateMap; // 0x125
	private int m_NaviModeID; // 0x128
	private int m_NaviMapID; // 0x12C
	private int m_NaviTemplateMap; // 0x130
	private UINavigationUtil.UINavigationFrom m_NaviFrom; // 0x134
	private string m_NaviFromInfo; // 0x138
	private Dictionary<string, UGCResourceForGameData.PackageOrABFileInfo> m_EditResourceBytesFileInfos; // 0x140
	private List<UGCResInfo> m_EditResInfos; // 0x148
	private bool m_IsRequestingEditResourceBytes; // 0x150
	private bool m_HasEditDownloadSlotKey; // 0x151
	private uint m_EditDownloadSlotId; // 0x154
	private uint m_EditDownloadServerSlotId; // 0x158
	private EWorkshop.SlotType m_EditDownloadSlotType; // 0x15C
	private UINewDownloadInfoController m_OptionalEditMapResDownloader; // 0x160
	private UINewDownloadInfoController m_OptionalCreateNewResDownloader; // 0x168
	private bool m_NeedCheckEditAutoDownload; // 0x170
	private bool m_NeedCheckCreateNewAutoDownload; // 0x171
	private EUGCSlotDisplayType m_CurrentSlotTypeValue; // 0x174
	private List<SceneEditSlotInfo> m_DraftSlotInfos; // 0x178
	private List<SceneEditSlotInfo> m_PublishedSlotInfos; // 0x180
	private List<UIUGCMyWorksV2Controller.SlotDisplayData> m_DraftSlotDisplayDatas; // 0x188
	private List<UIUGCMyWorksV2Controller.SlotDisplayData> m_PublishedSlotDisplayDatas; // 0x190
	private int m_DraftCount; // 0x198
	private int m_PublishedCount; // 0x19C
	private uint m_CreatorLevel; // 0x1A0
	private int m_CreatorLevelUnlockDelta; // 0x1A4
	private int m_DraftMinSlotCount; // 0x1A8
	private bool m_DraftHasListChanged; // 0x1AC
	private bool m_PublishedHasListChanged; // 0x1AD
	private UIUGCMyWorksV2Controller.EInspectorType m_CurrentInspectorType; // 0x1B0
	private UIUGCMyWorksV2Controller.ETopMapTipType m_CurrentTopMapTipType; // 0x1B4
	private UIClickMask m_ClickMask; // 0x1B8
	private Vector3 m_MoveUpOriginalPos; // 0x1C0
	private Color m_BtnMoreWhiteLabelColor; // 0x1CC
	private Color m_BtnMoreRedLabelColor; // 0x1DC
	private Color m_BtnPublishOriginalDefaultColor; // 0x1EC
	private Color m_BtnPublishOriginalHover; // 0x1FC
	private Color m_BtnEditOriginalDefaultColor; // 0x20C
	private Color m_BtnEditOriginalHover; // 0x21C
	private Color m_BtnPlayOriginalDefaultColor; // 0x22C
	private Color m_BtnPlayOriginalHover; // 0x23C
	private Color m_BtnShareOriginalDefaultColor; // 0x24C
	private Color m_BtnShareOriginalHover; // 0x25C
	private Color m_BtnPreviewRoomOriginalDefaultColor; // 0x26C
	private Color m_BtnPreviewRoomOriginalHover; // 0x27C
	private string m_BtnLocalEditDefaultText; // 0x290
	private float m_TopMapTipLabelOriginalPosX; // 0x298
	private int m_TopMapTipLabelOriginalWidth; // 0x29C
	private int m_TopMapTipSpriteOriginalLeftAnchorAbsolute; // 0x2A0
	private bool m_TopMapTipLayoutInited; // 0x2A4
	private Color m_BtnUnpublishLabelOriginalColor; // 0x2A8
	private const string m_AnimationInspectorInName = "UIFX_UIUGCMyWorksV2_Right_In";
	private const string m_AnimationInspectorOutName = "UIFX_UIUGCMyWorksV2_Right_Out";
	private uint m_AnimationDelayCallKey; // 0x2B8
	private string m_CacheUnpublishTweenTipKey; // 0x2C0
	private const string CommerceIAPMapBlockTipKey = "T_55_M_TOKEN_COMMERCIAL_MAP_DELETE_OFFLINE_BLOCK";
	private UIWorkshopTipBubbleController m_ShareGuideCtrl; // 0x2C8

	// Properties
	private SceneEditSlotInfo m_CurrentSlotInfo { get; }
	private EUGCSlotDisplayType m_CurrentSlotType { get; set; }

	// Methods

	// RVA: 0x40D4DF4 Offset: 0x40D4DF4 VA: 0x40D4DF4
	private SceneEditSlotInfo get_m_CurrentSlotInfo() { }

	// RVA: 0x40D4F9C Offset: 0x40D4F9C VA: 0x40D4F9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x40D5050 Offset: 0x40D5050 VA: 0x40D5050 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40D8288 Offset: 0x40D8288 VA: 0x40D8288 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40D879C Offset: 0x40D879C VA: 0x40D879C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x40D8098 Offset: 0x40D8098 VA: 0x40D8098
	private void RequestRefreshSlotScrollBoundsOnce() { }

	// RVA: 0x40D8928 Offset: 0x40D8928 VA: 0x40D8928
	private void RefreshSlotScrollBounds() { }

	// RVA: 0x40D8AF0 Offset: 0x40D8AF0 VA: 0x40D8AF0
	private void OnBtnCreateMapClickForTutorial() { }

	// RVA: 0x40D8EFC Offset: 0x40D8EFC VA: 0x40D8EFC
	private void RefreshSlotListAndResetDisplay(uint selectedSlotId = 0, uint selectedServerSlotId = 0, bool allowEmptyPublishedSlot = false) { }

	[IDTag(1)]
	// RVA: 0x40D7EE0 Offset: 0x40D7EE0 VA: 0x40D7EE0
	private void RefreshSelectedSlot() { }

	[IDTag(0)]
	// RVA: 0x40D8FA4 Offset: 0x40D8FA4 VA: 0x40D8FA4
	private void RefreshSelectedSlot(uint selectedSlotId, uint selectedServerSlotId, bool allowEmptyPublishedSlot, bool processRequestedSlot) { }

	// RVA: 0x40DA7F4 Offset: 0x40DA7F4 VA: 0x40DA7F4
	public void StoreBeforeClose() { }

	// RVA: 0x40DA930 Offset: 0x40DA930 VA: 0x40DA930
	public void CacheSelectedSlotBeforeNavigation() { }

	// RVA: 0x40DA9A8 Offset: 0x40DA9A8 VA: 0x40DA9A8
	public void RestoreSelectedSlotAfterNavigation() { }

	// RVA: 0x40DAADC Offset: 0x40DAADC VA: 0x40DAADC
	private void ReorderButtonsInTable() { }

	// RVA: 0x40D83A8 Offset: 0x40D83A8 VA: 0x40D83A8
	private void RestoreButtons() { }

	// RVA: 0x40DABC8 Offset: 0x40DABC8 VA: 0x40DABC8
	public void SetNavigationParams(int mode, int map, int template, UINavigationUtil.UINavigationFrom from, string fromInfo) { }

	// RVA: 0x40DAC90 Offset: 0x40DAC90 VA: 0x40DAC90
	private void NavigationToCreateMap() { }

	// RVA: 0x40D81CC Offset: 0x40D81CC VA: 0x40D81CC
	private void RefreshOptionalMapResDownloaders() { }

	// RVA: 0x40DA198 Offset: 0x40DA198 VA: 0x40DA198
	public bool RefreshEditOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x40DB6FC Offset: 0x40DB6FC VA: 0x40DB6FC
	private bool CompleteEditOptionalMapResDownloaderRefresh(bool result, bool wasMapTipBlocked) { }

	// RVA: 0x40DB3F4 Offset: 0x40DB3F4 VA: 0x40DB3F4
	private bool IsEditDownloadMapTipActive() { }

	[IDTag(1)]
	// RVA: 0x40DB37C Offset: 0x40DB37C VA: 0x40DB37C
	public bool RefreshCreateNewOptionalMapResDownloader(bool showDownloadPop = false) { }

	[IDTag(0)]
	// RVA: 0x40DD280 Offset: 0x40DD280 VA: 0x40DD280
	private bool RefreshCreateNewOptionalMapResDownloader(bool showDownloadPop, bool useTutorialTask) { }

	// RVA: 0x40DD700 Offset: 0x40DD700 VA: 0x40DD700
	private bool CheckEditOptionalDownload() { }

	// RVA: 0x40DD76C Offset: 0x40DD76C VA: 0x40DD76C
	private bool CheckCreateNewOptionalDownload(bool useTutorialTask) { }

	// RVA: 0x40DB4CC Offset: 0x40DB4CC VA: 0x40DB4CC
	private SceneEditSlotInfo GetResolvedCurrentEditSlotInfo() { }

	// RVA: 0x40DB96C Offset: 0x40DB96C VA: 0x40DB96C
	private bool CanCheckEditMapResources(SceneEditSlotInfo info) { }

	// RVA: 0x40DC3E4 Offset: 0x40DC3E4 VA: 0x40DC3E4
	private bool ShouldCheckEditNecessaryResources(SceneEditSlotInfo info) { }

	// RVA: 0x40DB7C4 Offset: 0x40DB7C4 VA: 0x40DB7C4
	private void EnsureEditDownloadCacheForSlot(SceneEditSlotInfo info) { }

	// RVA: 0x40DBA40 Offset: 0x40DBA40 VA: 0x40DBA40
	private void ResetEditDownloadCache() { }

	// RVA: 0x40DBD84 Offset: 0x40DBD84 VA: 0x40DBD84
	private static void ResetFailedResourceBytesToPrepare(Dictionary<string, UGCResourceForGameData.PackageOrABFileInfo> fileInfos) { }

	// RVA: 0x40DBAC0 Offset: 0x40DBAC0 VA: 0x40DBAC0
	private static bool AreShopResourceBytesReadyOnDisk(List<UGCResInfo> resInfos) { }

	// RVA: 0x40DD36C Offset: 0x40DD36C VA: 0x40DD36C
	private bool TryBuildCreateNewTutorialDownloadTask(out UGCSimpleDownloadTask resDownloadTask) { }

	// RVA: 0x40DC0D0 Offset: 0x40DC0D0 VA: 0x40DC0D0
	private bool RefreshDownloadTaskOnDownloader(UINewDownloadInfoController downloader, UGCSimpleDownloadTask resDownloadTask, bool showDownloadPop, ref bool needCheckAutoDownload) { }

	// RVA: 0x40DC47C Offset: 0x40DC47C VA: 0x40DC47C
	private bool RefreshNecessaryResourcesOnDownloader(UINewDownloadInfoController downloader, bool showDownloadPop, ref bool needCheckAutoDownload) { }

	// RVA: 0x40DBF1C Offset: 0x40DBF1C VA: 0x40DBF1C
	private UINewDownloadInfoController GetEditMapResDownloader() { }

	// RVA: 0x40DD53C Offset: 0x40DD53C VA: 0x40DD53C
	private UINewDownloadInfoController GetCreateNewMapResDownloader() { }

	// RVA: 0x40DB604 Offset: 0x40DB604 VA: 0x40DB604
	private void RefreshDownloadMainGroup(UINewDownloadInfoController downloader, bool visible) { }

	// RVA: 0x40DDB78 Offset: 0x40DDB78 VA: 0x40DDB78
	private void OnUGCResDownloaderClick(List<ResourceID> resList) { }

	// RVA: 0x40DD864 Offset: 0x40DD864 VA: 0x40DD864
	private void OnUGCResDownloaderTaskClick(UGCSimpleDownloadTask resDownloadTask, bool autoDownload = false) { }

	// RVA: 0x40DDC2C Offset: 0x40DDC2C VA: 0x40DDC2C Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40DE6CC Offset: 0x40DE6CC VA: 0x40DE6CC Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40D4F3C Offset: 0x40D4F3C VA: 0x40D4F3C
	private EUGCSlotDisplayType get_m_CurrentSlotType() { }

	// RVA: 0x40D9764 Offset: 0x40D9764 VA: 0x40D9764
	private void set_m_CurrentSlotType(EUGCSlotDisplayType value) { }

	// RVA: 0x40DE7EC Offset: 0x40DE7EC VA: 0x40DE7EC
	private bool ShouldShowRedPoint(EUGCSlotDisplayType slotType) { }

	// RVA: 0x40D966C Offset: 0x40D966C VA: 0x40D966C
	private void RefreshRedPoints() { }

	// RVA: 0x40DE51C Offset: 0x40DE51C VA: 0x40DE51C
	private void MarkListChange(EUGCSlotDisplayType slotType) { }

	// RVA: 0x40DE91C Offset: 0x40DE91C VA: 0x40DE91C
	private bool IsTutorialSlot(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40DE46C Offset: 0x40DE46C VA: 0x40DE46C
	private void SetLocalSlotTutorialFlag(SceneEditSlotInfo slotInfo, bool isTutorial) { }

	// RVA: 0x40DE5A4 Offset: 0x40DE5A4 VA: 0x40DE5A4
	private SceneEditSlotInfo GetSlotInfoFromDisplayData(object data) { }

	// RVA: 0x40DE9A0 Offset: 0x40DE9A0 VA: 0x40DE9A0
	private bool ShouldShowUnlockPublishedSlot() { }

	// RVA: 0x40D61F0 Offset: 0x40D61F0 VA: 0x40D61F0
	private void RefreshSlotList(bool init = false) { }

	// RVA: 0x40D75B8 Offset: 0x40D75B8 VA: 0x40D75B8
	private void RefreshSlotDisplay() { }

	// RVA: 0x40DEBD4 Offset: 0x40DEBD4 VA: 0x40DEBD4
	private void RefreshCreatorLevelSlotData(bool isDraft) { }

	// RVA: 0x40DEA7C Offset: 0x40DEA7C VA: 0x40DEA7C
	private bool TryGetRealNextCreatorLevelInfo(out WorkShopCreatorLevel currentLevelInfo, out WorkShopCreatorLevel nextLevelInfo) { }

	// RVA: 0x40DED00 Offset: 0x40DED00 VA: 0x40DED00 Slot: 56
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x40DEEA8 Offset: 0x40DEEA8 VA: 0x40DEEA8 Slot: 57
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x40DEF18 Offset: 0x40DEF18 VA: 0x40DEF18
	private void OnBtnDraftClick() { }

	// RVA: 0x40DF054 Offset: 0x40DF054 VA: 0x40DF054
	private void OnBtnPublishedClick() { }

	// RVA: 0x40DF1A0 Offset: 0x40DF1A0 VA: 0x40DF1A0
	private void OnCreatorLvTipClick() { }

	// RVA: 0x40DF6BC Offset: 0x40DF6BC VA: 0x40DF6BC
	private void OnBtnUpdateLogClick() { }

	// RVA: 0x40DF7D4 Offset: 0x40DF7D4 VA: 0x40DF7D4
	private void GotoCreatorCenter() { }

	// RVA: 0x40DF908 Offset: 0x40DF908 VA: 0x40DF908
	private void GotoCreatorCenterByTabName(string tabName, int subType) { }

	// RVA: 0x40D5FC8 Offset: 0x40D5FC8 VA: 0x40D5FC8
	private void OnUIInitRightDisplay() { }

	// RVA: 0x40D97F0 Offset: 0x40D97F0 VA: 0x40D97F0
	private void RefreshRightDisplay() { }

	// RVA: 0x40E0670 Offset: 0x40E0670 VA: 0x40E0670
	private void OnBtnOnlineDataClick() { }

	// RVA: 0x40E080C Offset: 0x40E080C VA: 0x40E080C
	private void OnBtnLocalEditClick() { }

	// RVA: 0x40E0BC0 Offset: 0x40E0BC0 VA: 0x40E0BC0
	private void OnBtnCreateMapClick() { }

	// RVA: 0x40DD0B4 Offset: 0x40DD0B4 VA: 0x40DD0B4
	private bool CheckNewbiePopGuideLevel() { }

	// RVA: 0x40E1040 Offset: 0x40E1040 VA: 0x40E1040
	private void OnBtnMoreClick() { }

	// RVA: 0x40E1320 Offset: 0x40E1320 VA: 0x40E1320
	private void OnBtnSaveAsClick() { }

	// RVA: 0x40E1728 Offset: 0x40E1728 VA: 0x40E1728
	private void OnLobbySaveAsComplete(bool success, uint destSlotId) { }

	// RVA: 0x40DFC04 Offset: 0x40DFC04 VA: 0x40DFC04
	private bool IsCurrentSlotCommerceIAPMap() { }

	// RVA: 0x40E1A08 Offset: 0x40E1A08 VA: 0x40E1A08
	private bool IsCurrentSlotProtected() { }

	// RVA: 0x40E1AFC Offset: 0x40E1AFC VA: 0x40E1AFC
	private void OnBtnUnpublishClick() { }

	// RVA: 0x40E2184 Offset: 0x40E2184 VA: 0x40E2184
	private void OnBtnDeleteClick() { }

	// RVA: 0x40E27B8 Offset: 0x40E27B8 VA: 0x40E27B8
	private void OnBtnResetClick() { }

	// RVA: 0x40E2B60 Offset: 0x40E2B60 VA: 0x40E2B60
	private void OnBtnExpiringCountdownClick() { }

	// RVA: 0x40DFB58 Offset: 0x40DFB58 VA: 0x40DFB58
	private void HideTopMapTip() { }

	// RVA: 0x40E2EBC Offset: 0x40E2EBC VA: 0x40E2EBC
	private void SetTopMapTip(UIUGCMyWorksV2Controller.ETopMapTipType tipType, string tipText) { }

	// RVA: 0x40E2FB4 Offset: 0x40E2FB4 VA: 0x40E2FB4
	private void CaptureTopMapTipLayout() { }

	// RVA: 0x40E3134 Offset: 0x40E3134 VA: 0x40E3134
	private void RefreshTopMapTipLayout(bool showExpiringIcon) { }

	// RVA: 0x40E2C60 Offset: 0x40E2C60 VA: 0x40E2C60
	private void RestoreTopMapTipLayout() { }

	// RVA: 0x40E3534 Offset: 0x40E3534 VA: 0x40E3534
	private bool HasMapBugTip() { }

	// RVA: 0x40E35B4 Offset: 0x40E35B4 VA: 0x40E35B4
	private void RefreshMapBugTopMapTip() { }

	// RVA: 0x40E3670 Offset: 0x40E3670 VA: 0x40E3670
	private void RefreshCoverAuditFailedTopMapTip() { }

	// RVA: 0x40E372C Offset: 0x40E372C VA: 0x40E372C
	private bool HasCoverAuditFailedTip() { }

	// RVA: 0x40E3888 Offset: 0x40E3888 VA: 0x40E3888
	private int GetExpiringCountdownDay() { }

	// RVA: 0x40E39B0 Offset: 0x40E39B0 VA: 0x40E39B0
	private void RefreshTopMapTip() { }

	// RVA: 0x40E3BAC Offset: 0x40E3BAC VA: 0x40E3BAC
	private void SetButtonGray(UIButton button, bool gray, Color originalDefaultColor, Color originalHover) { }

	// RVA: 0x40E3D58 Offset: 0x40E3D58 VA: 0x40E3D58
	private bool IsCurrentSlotExpired() { }

	// RVA: 0x40E3DD8 Offset: 0x40E3DD8 VA: 0x40E3DD8
	private void RefreshBtnPublish() { }

	// RVA: 0x40E3ED0 Offset: 0x40E3ED0 VA: 0x40E3ED0
	private void RefreshBtnEdit() { }

	// RVA: 0x40E3FD0 Offset: 0x40E3FD0 VA: 0x40E3FD0
	private void RefreshBtnPlay() { }

	// RVA: 0x40E4104 Offset: 0x40E4104 VA: 0x40E4104
	private void RefreshBtnShare() { }

	// RVA: 0x40E37D8 Offset: 0x40E37D8 VA: 0x40E37D8
	private bool HasLocalCoverEdited(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40E4204 Offset: 0x40E4204 VA: 0x40E4204
	private void SetMapTipIcon(UIUGCMyWorksV2Controller.EmapTipIcon icon) { }

	// RVA: 0x40E24D4 Offset: 0x40E24D4 VA: 0x40E24D4
	private void RequestDelPop(UIModelSceneEdit.EWorkshopDelType type, Action callback) { }

	// RVA: 0x40DFCEC Offset: 0x40DFCEC VA: 0x40DFCEC
	private void RefreshOnlineDataDisplay() { }

	// RVA: 0x40E4864 Offset: 0x40E4864 VA: 0x40E4864
	private void OnBtnNotCrossRegionClick() { }

	// RVA: 0x40E4A90 Offset: 0x40E4A90 VA: 0x40E4A90
	private string GetMapTipLocKey(string normalKey, string feKey) { }

	// RVA: 0x40E4540 Offset: 0x40E4540 VA: 0x40E4540
	private void RefreshOnlineDataMapTip() { }

	// RVA: 0x40E432C Offset: 0x40E432C VA: 0x40E432C
	private void RefreshRankDisplay() { }

	// RVA: 0x40E4B34 Offset: 0x40E4B34 VA: 0x40E4B34
	private void OnBtnBanDetailClick() { }

	// RVA: 0x40E4D4C Offset: 0x40E4D4C VA: 0x40E4D4C
	private void OnBtnShareClick() { }

	// RVA: 0x40E51F0 Offset: 0x40E51F0 VA: 0x40E51F0
	private void OnBtnPlayClick() { }

	// RVA: 0x40E5834 Offset: 0x40E5834 VA: 0x40E5834
	private void OnBtnRankTipClick() { }

	// RVA: 0x40E5B2C Offset: 0x40E5B2C VA: 0x40E5B2C
	private void OnBtnStatisticalDetailsClick() { }

	// RVA: 0x40E5BE4 Offset: 0x40E5BE4 VA: 0x40E5BE4
	private void OnBtnVisitDatabaseClick() { }

	// RVA: 0x40E01E4 Offset: 0x40E01E4 VA: 0x40E01E4
	private void RefreshLocalEditDisplay() { }

	// RVA: 0x40E5F58 Offset: 0x40E5F58 VA: 0x40E5F58
	private void RefreshPreReleaseLocalEditButtons(SceneEditSlotInfo displaySlotInfo) { }

	// RVA: 0x40E5C74 Offset: 0x40E5C74 VA: 0x40E5C74
	private string GetLocalEditMapNameText(SceneEditSlotInfo displaySlotInfo) { }

	// RVA: 0x40DC9F0 Offset: 0x40DC9F0 VA: 0x40DC9F0
	private SceneEditSlotInfo GetLocalEditDisplaySlotInfo() { }

	// RVA: 0x40E0AE0 Offset: 0x40E0AE0 VA: 0x40E0AE0
	private bool HasCurrentPreReleaseSlotInfo() { }

	// RVA: 0x40E5D60 Offset: 0x40E5D60 VA: 0x40E5D60
	private void RefreshPreviewRoomButton(SceneEditSlotInfo displaySlotInfo) { }

	// RVA: 0x40DCB1C Offset: 0x40DCB1C VA: 0x40DCB1C
	private void RefreshLocalEditMapTip(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40E60D0 Offset: 0x40E60D0 VA: 0x40E60D0
	private void OnBtnPreviewRoomClick() { }

	// RVA: 0x40E6600 Offset: 0x40E6600 VA: 0x40E6600
	private void OnBtnEditClick() { }

	// RVA: 0x40E6C60 Offset: 0x40E6C60 VA: 0x40E6C60
	private void OnBtnPublishClick() { }

	// RVA: 0x40E6FB8 Offset: 0x40E6FB8 VA: 0x40E6FB8
	private void OpenPublishCheckWindow(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40D7F74 Offset: 0x40D7F74 VA: 0x40D7F74
	private void TryOpenPendingPublishCheck() { }

	// RVA: 0x40E71E0 Offset: 0x40E71E0 VA: 0x40E71E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40E734C Offset: 0x40E734C VA: 0x40E734C
	private void <OnUIInit>b__12_0(UgcResourceBytesDownloadedContext data) { }

	[CompilerGenerated]
	// RVA: 0x40E7358 Offset: 0x40E7358 VA: 0x40E7358
	private void <OnUIInit>b__12_1(UgcResourceBytesDownloadFailedContext data) { }

	[CompilerGenerated]
	// RVA: 0x40E7388 Offset: 0x40E7388 VA: 0x40E7388
	private void <RequestRefreshSlotScrollBoundsOnce>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x40E738C Offset: 0x40E738C VA: 0x40E738C
	private void <RestoreSelectedSlotAfterNavigation>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x40E749C Offset: 0x40E749C VA: 0x40E749C
	private void <OnBtnOnlineDataClick>b__142_0() { }

	[CompilerGenerated]
	// RVA: 0x40E7508 Offset: 0x40E7508 VA: 0x40E7508
	private void <OnBtnLocalEditClick>b__143_0() { }

	[CompilerGenerated]
	// RVA: 0x40E7578 Offset: 0x40E7578 VA: 0x40E7578
	private void <OnBtnMoreClick>b__146_0() { }

	[CompilerGenerated]
	// RVA: 0x40E7638 Offset: 0x40E7638 VA: 0x40E7638
	private void <OnBtnUnpublishClick>b__153_0() { }

	[CompilerGenerated]
	// RVA: 0x40E7768 Offset: 0x40E7768 VA: 0x40E7768
	private void <OnBtnResetClick>b__155_0() { }

	[CompilerGenerated]
	// RVA: 0x40E78F8 Offset: 0x40E78F8 VA: 0x40E78F8
	private void <OnBtnResetClick>b__155_1(bool succeed) { }

	[CompilerGenerated]
	// RVA: 0x40E7950 Offset: 0x40E7950 VA: 0x40E7950
	private void <OnBtnPlayClick>b__185_0(bool succeed) { }

	// RVA: 0x40E7A2C Offset: 0x40E7A2C VA: 0x40E7A2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40E7A34 Offset: 0x40E7A34 VA: 0x40E7A34
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x40E7A3C Offset: 0x40E7A3C VA: 0x40E7A3C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SlotDisplayData // TypeDefIndex: 23736
{

	// Fields
	public UIUGCMyWorksSlotItemController.ESpecialSlot SpecialSlot; // 0x10
	public SceneEditSlotInfo SlotInfo; // 0x18

	// Methods

	// RVA: 0x40E7A44 Offset: 0x40E7A44 VA: 0x40E7A44
	public void .ctor(SceneEditSlotInfo slotInfo, UIUGCMyWorksSlotItemController.ESpecialSlot specialSlot = 0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EInspectorType // TypeDefIndex: 23737
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMyWorksV2Controller.EInspectorType OnlineData = 0;
	public const UIUGCMyWorksV2Controller.EInspectorType LocalEdit = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EmapTipIcon // TypeDefIndex: 23738
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMyWorksV2Controller.EmapTipIcon Warning = 0;
	public const UIUGCMyWorksV2Controller.EmapTipIcon Error = 1;
	public const UIUGCMyWorksV2Controller.EmapTipIcon Clock = 2;
	public const UIUGCMyWorksV2Controller.EmapTipIcon Lock = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ETopMapTipType // TypeDefIndex: 23739
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMyWorksV2Controller.ETopMapTipType None = 0;
	public const UIUGCMyWorksV2Controller.ETopMapTipType MapBug = 1;
	public const UIUGCMyWorksV2Controller.ETopMapTipType CoverAuditFailed = 2;
	public const UIUGCMyWorksV2Controller.ETopMapTipType ExpiringCountdown = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23740
{

	// Fields
	public static readonly UIUGCMyWorksV2Controller.<>c <>9; // 0x0
	public static Comparison<SceneEditSlotInfo> <>9__100_0; // 0x8
	public static Comparison<SceneEditSlotInfo> <>9__100_1; // 0x10
	public static Action <>9__108_0; // 0x18

	// Methods

	// RVA: 0x40E7A8C Offset: 0x40E7A8C VA: 0x40E7A8C
	private static void .cctor() { }

	// RVA: 0x40E7AF0 Offset: 0x40E7AF0 VA: 0x40E7AF0
	public void .ctor() { }

	// RVA: 0x40E7AF8 Offset: 0x40E7AF8 VA: 0x40E7AF8
	internal int <RefreshSlotList>b__100_0(SceneEditSlotInfo a, SceneEditSlotInfo b) { }

	// RVA: 0x40E7B20 Offset: 0x40E7B20 VA: 0x40E7B20
	internal int <RefreshSlotList>b__100_1(SceneEditSlotInfo a, SceneEditSlotInfo b) { }

	// RVA: 0x40E7B48 Offset: 0x40E7B48 VA: 0x40E7B48
	internal void <OnCreatorLvTipClick>b__108_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass176_0 // TypeDefIndex: 23741
{

	// Fields
	public UIUGCMyWorksV2Controller <>4__this; // 0x10
	public UIModelSceneEdit.EWorkshopDelType type; // 0x18
	public Action callback; // 0x20

	// Methods

	// RVA: 0x40E7D70 Offset: 0x40E7D70 VA: 0x40E7D70
	public void .ctor() { }

	// RVA: 0x40E7D78 Offset: 0x40E7D78 VA: 0x40E7D78
	internal void <RequestDelPop>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 23742
{

	// Fields
	public UIUGCMyWorksV2Controller <>4__this; // 0x10
	public bool isNewPublish; // 0x18

	// Methods

	// RVA: 0x40E7E14 Offset: 0x40E7E14 VA: 0x40E7E14
	public void .ctor() { }

	// RVA: 0x40E7E1C Offset: 0x40E7E1C VA: 0x40E7E1C
	internal void <OpenPublishCheckWindow>b__0(uint slotId, uint serverSlotId, bool isPublish) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass69_0 // TypeDefIndex: 23743
{

	// Fields
	public UIUGCMyWorksV2Controller <>4__this; // 0x10
	public UGCSimpleDownloadTask resDownloadTask; // 0x18

	// Methods

	// RVA: 0x40E8108 Offset: 0x40E8108 VA: 0x40E8108
	public void .ctor() { }

	// RVA: 0x40E8110 Offset: 0x40E8110 VA: 0x40E8110
	internal void <RefreshDownloadTaskOnDownloader>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 23744
{

	// Fields
	public UIUGCMyWorksV2Controller <>4__this; // 0x10
	public List<ResourceID> remainIds; // 0x18

	// Methods

	// RVA: 0x40E8138 Offset: 0x40E8138 VA: 0x40E8138
	public void .ctor() { }

	// RVA: 0x40E8140 Offset: 0x40E8140 VA: 0x40E8140
	internal void <RefreshNecessaryResourcesOnDownloader>b__0() { }
}
