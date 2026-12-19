// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelGacha : UIBaseModel // TypeDefIndex: 26032
{

	// Fields
	private UIDataModelGacha m_DataModel; // 0x20
	[CompilerGenerated]
	private bool <NoShowConfirmWnd>k__BackingField; // 0x28
	[CompilerGenerated]
	private uint <LobbyGachaId>k__BackingField; // 0x2C
	[CompilerGenerated]
	private uint <LobbyGachaPrimeID>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <NewBieGachaId>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <IsInventoryBagPackReady>k__BackingField; // 0x38
	private List<uint> m_GachaSortedIDs; // 0x40
	private Dictionary<uint, ulong> m_DicCouponDateTime; // 0x48
	private Dictionary<uint, bool> m_IsResetEPDict; // 0x50
	private Dictionary<uint, CSGetLotteryProbabilityRes> m_GachaRareProbability; // 0x58
	private Dictionary<uint, uint> m_CurrentShowTypeDic; // 0x60
	private Dictionary<uint, List<uint>> m_RemoveItemsDic; // 0x68
	public const uint GACHALIMIT_REMOVE_COUNT = 2;
	public const uint GACHALIMIT_ALL_COUNT = 10;
	public const float GUARANTEED_DROP_HIGHLIGHT_THRESHOLD = 0.2;
	private CSGetGachaInfoRes m_InfoRes; // 0x70
	private UIModelGacha.GachaCachePrefs m_CacheGachaPrefs; // 0x78
	private CSVAsyncDataMap<uint, ChestChangeSkinData> m_ChangeSkinCSV; // 0x80
	private CSVAsyncDataMap<uint, ChestChangeTextData> m_ChangeTextCSV; // 0x88
	private const string Prefs_CacheGachaIdSubIds = "CacheGachaIdSubIds";
	private const string m_GachaAnimPrefix = "GACHA_FULLSCREEN_ANIM";
	private const string m_HASAUTODOWNLOADITEM = "HASAUTODOWNLOADITEM";
	public const string Prefs_HasShownCompleteReminder = "Gacha_Shown_CompleteReminder";
	private const string Prefs_JackpotOwnedConfirmSkip = "GachaJackpotOwnedSkip_{0}";
	private const string JackpotOwnedSpinConfirmTextKey = "T_55_ZT_GACHA_SPIN_CONFIRM";
	public const uint PropID_GachaAds_Update = 2;
	public const uint PropID_GachaInfo_Update = 4;
	public const uint PropID_PurchaseSuccess = 8;
	public const uint PropID_GachaDesc_Update = 16;
	public const uint PropID_NoGachaData = 32;
	public const uint PropID_PurchaseFailed = 64;
	public const uint PropID_Gacha_Probability_Getted = 128;
	public const uint PropID_GachaSpDesc_Update = 256;
	public const uint PropID_GachaSpExchange_Success = 512;
	public const uint PropID_ShouldNotifyChange = 1024;
	public const uint PropID_SpicalDrawDataUpdate = 2048;
	public const uint PropID_GachaLimitPoolStateUpdate = 4096;
	public const uint PropID_GachaLimitedChestInfoUpdate = 8192;
	public const uint PropID_GachaLimitedChestProbabilityUpdate = 16384;
	public const uint PropID_GachaInfo_Update_Failed = 32768;
	public const uint PropID_GachaHistory_Update = 65536;
	private readonly Dictionary<ulong, List<GachaHistoryRecordData>> m_HistoryRecords; // 0x90
	private readonly Dictionary<ulong, object> m_HistoryRequests; // 0x98
	private CSGetLimitedChestInfoRes m_hackerStoreInfo; // 0xA0
	private Dictionary<uint, List<LimitedChestGoods>> m_hackerStoreShowItemIDs; // 0xA8
	private Dictionary<uint, uint> m_hackerStoreCacheRewardID; // 0xB0
	private const string cm_strShowLimitChestSplashKey = "LimitChestSplash{0}_{1}";
	public const int HackerStoreRareTypeSuperRareIndex = 2;
	public const int HackerStoreRareTypeRareIndex = 3;
	private Dictionary<uint, CSGetLimitedChestProbabilityRes> m_limitChestRareProbabilitys; // 0xB8
	private const int MOCORAREITEMCOUNT = 8;
	private const string Prefs_GuestFreeDrawIntercepted = "GachaGuestFreeDrawIntercepted_{0}_{1}_{2}_{3}";
	private readonly HashSet<ulong> m_DismissedGuestFreeDraws; // 0xC0
	private ulong m_GuestFreeDrawAccountId; // 0xC8
	public const string GACHA_RARE_EXCHANGE_DAILY_KEY = "Gacha_Rare_Exchange_Daily";

	// Properties
	public bool NoShowConfirmWnd { get; set; }
	public uint LobbyGachaId { get; set; }
	public uint LobbyGachaPrimeID { get; set; }
	public uint NewBieGachaId { get; set; }
	public bool IsInventoryBagPackReady { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4840950 Offset: 0x4840950 VA: 0x4840950
	public bool get_NoShowConfirmWnd() { }

	[CompilerGenerated]
	// RVA: 0x4840958 Offset: 0x4840958 VA: 0x4840958
	public void set_NoShowConfirmWnd(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4840960 Offset: 0x4840960 VA: 0x4840960
	public uint get_LobbyGachaId() { }

	[CompilerGenerated]
	// RVA: 0x4840968 Offset: 0x4840968 VA: 0x4840968
	private void set_LobbyGachaId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4840970 Offset: 0x4840970 VA: 0x4840970
	public uint get_LobbyGachaPrimeID() { }

	[CompilerGenerated]
	// RVA: 0x4840978 Offset: 0x4840978 VA: 0x4840978
	private void set_LobbyGachaPrimeID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4840980 Offset: 0x4840980 VA: 0x4840980
	public uint get_NewBieGachaId() { }

	[CompilerGenerated]
	// RVA: 0x4840988 Offset: 0x4840988 VA: 0x4840988
	private void set_NewBieGachaId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4840990 Offset: 0x4840990 VA: 0x4840990
	public bool get_IsInventoryBagPackReady() { }

	[CompilerGenerated]
	// RVA: 0x4840998 Offset: 0x4840998 VA: 0x4840998
	public void set_IsInventoryBagPackReady(bool value) { }

	// RVA: 0x48409A0 Offset: 0x48409A0 VA: 0x48409A0 Slot: 4
	public override void Init() { }

	// RVA: 0x4840B2C Offset: 0x4840B2C VA: 0x4840B2C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4840D44 Offset: 0x4840D44 VA: 0x4840D44 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4840DA4 Offset: 0x4840DA4 VA: 0x4840DA4
	private static ulong GetHistoryKey(uint chestId, uint chestSubId) { }

	// RVA: 0x4840E08 Offset: 0x4840E08 VA: 0x4840E08
	public bool IsHistoryEnabled(uint gachaId) { }

	// RVA: 0x484106C Offset: 0x484106C VA: 0x484106C
	public List<GachaHistoryRecordData> GetHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x4841180 Offset: 0x4841180 VA: 0x4841180
	public bool RequestHistoryRecords(uint gachaId) { }

	// RVA: 0x48411E4 Offset: 0x48411E4 VA: 0x48411E4
	private void InvalidateHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x4840C98 Offset: 0x4840C98 VA: 0x4840C98
	private void ClearHistoryRecords() { }

	// RVA: 0x48412F4 Offset: 0x48412F4 VA: 0x48412F4
	private void SortHackerStoreShowItem(uint gachaID) { }

	// RVA: 0x48416C0 Offset: 0x48416C0 VA: 0x48416C0
	public GachaShowItem GethackerStoreShowItemInfo(uint gachaID, uint id) { }

	// RVA: 0x48418E8 Offset: 0x48418E8 VA: 0x48418E8
	public ELottery.RareType GetLimitChestGoodsStatus(uint gachaID, uint id) { }

	// RVA: 0x4841AC8 Offset: 0x4841AC8 VA: 0x4841AC8
	public uint GetLimitChestGoodIDByGachaIDAndRareType(uint gachaID, ELottery.RareType rareType) { }

	// RVA: 0x4841CB8 Offset: 0x4841CB8 VA: 0x4841CB8
	public bool IsShowLimitChestSplashCDN(uint gachaID) { }

	// RVA: 0x4841F2C Offset: 0x4841F2C VA: 0x4841F2C
	public void ShowedLimitChestSplashCDN(uint gachaID) { }

	// RVA: 0x48420A0 Offset: 0x48420A0 VA: 0x48420A0
	public List<int> GetHackerStorePurchasedAnimatorIndexes(uint gachaID) { }

	// RVA: 0x48424E4 Offset: 0x48424E4 VA: 0x48424E4
	private uint GetHackerStorePurchaseCnt(uint gachaID) { }

	// RVA: 0x484231C Offset: 0x484231C VA: 0x484231C
	public uint GetCacheHackerStoreLastGetID(uint gachaID) { }

	// RVA: 0x484265C Offset: 0x484265C VA: 0x484265C
	private void CacheHackerStoreLastGetID(uint gachaID, uint gachaRewardID) { }

	// RVA: 0x484275C Offset: 0x484275C VA: 0x484275C
	private void RefreshHackerStoreShowItems() { }

	// RVA: 0x4842920 Offset: 0x4842920 VA: 0x4842920
	private void RefreshHackerStoreSuperGrandPrize() { }

	// RVA: 0x4842B48 Offset: 0x4842B48 VA: 0x4842B48
	private void UpdateHackerStoreShowItemState(uint gachaID, uint gachaRewardID) { }

	// RVA: 0x4842C9C Offset: 0x4842C9C VA: 0x4842C9C
	private void RefreshHackerStoreShowItemsBySelectRes(uint chestID, uint[] goods) { }

	// RVA: 0x4842F54 Offset: 0x4842F54 VA: 0x4842F54
	public bool IsPurchasedForHackerStore(uint chestID, uint id) { }

	// RVA: 0x48430C8 Offset: 0x48430C8 VA: 0x48430C8
	public bool IsAllPurchasedForHackerStore(uint chestID) { }

	// RVA: 0x4843210 Offset: 0x4843210 VA: 0x4843210
	public void RequestLimitedChestProbability(uint chestID) { }

	// RVA: 0x4843690 Offset: 0x4843690 VA: 0x4843690
	public void RequestHackerStoreInfo(LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false) { }

	// RVA: 0x4843898 Offset: 0x4843898 VA: 0x4843898
	public void SelectHackerStoreLimitedChestPrize(uint gachaID, uint firstItemID, uint secondItemID) { }

	// RVA: 0x4843B64 Offset: 0x4843B64 VA: 0x4843B64
	public bool IsHackerStoreSelected(uint chestID) { }

	// RVA: 0x48423E0 Offset: 0x48423E0 VA: 0x48423E0
	public List<LimitedChestGoods> GetHackerStoreShowItemIDs(uint chestID) { }

	// RVA: 0x4843C48 Offset: 0x4843C48 VA: 0x4843C48
	public List<GachaShowItem> GetHackerStoreSelectPageItem1(uint chestID) { }

	// RVA: 0x4843FCC Offset: 0x4843FCC VA: 0x4843FCC
	public List<GachaShowItem> GetHackerStoreSelectPageItem2(uint chestID) { }

	// RVA: 0x4844350 Offset: 0x4844350 VA: 0x4844350
	private int SortGachaShowItemList(GachaShowItem itemA, GachaShowItem itemB) { }

	// RVA: 0x4844AF0 Offset: 0x4844AF0 VA: 0x4844AF0
	public string GetGachaTutorialWndKeyByType(ELottery.Type type) { }

	// RVA: 0x4844BB4 Offset: 0x4844BB4 VA: 0x4844BB4
	public List<uint> GetAllRemoveItems(uint gachaID) { }

	// RVA: 0x4844CB4 Offset: 0x4844CB4 VA: 0x4844CB4
	public bool CheckRemoveListFull(uint gachaID) { }

	// RVA: 0x4844D98 Offset: 0x4844D98 VA: 0x4844D98
	public bool GachaLimitRemoveListContain(uint gachaID, uint itemID) { }

	// RVA: 0x4844E8C Offset: 0x4844E8C VA: 0x4844E8C
	public void SetCurrentShowType(uint gachaID, UIGachaSceneShowType sceneShowType) { }

	// RVA: 0x4844FA4 Offset: 0x4844FA4 VA: 0x4844FA4
	public int GetCurrentRemoveCnt(uint gachaID) { }

	[IDTag(0)]
	// RVA: 0x4845080 Offset: 0x4845080 VA: 0x4845080
	public void SetGachaLimitRemoveItems(uint GachaID, uint itemID) { }

	[IDTag(1)]
	// RVA: 0x4845300 Offset: 0x4845300 VA: 0x4845300
	public void SetGachaLimitRemoveItems(uint GachaID, List<uint> itemIDs, bool needNotify = true) { }

	// RVA: 0x48455F8 Offset: 0x48455F8 VA: 0x48455F8
	public void CancelGachaLimitRemoveItems(uint GachaID, uint itemID) { }

	// RVA: 0x4845758 Offset: 0x4845758 VA: 0x4845758
	public void RequestRemoveGachaLimitItems(uint gachaID, uint subID) { }

	// RVA: 0x4845A2C Offset: 0x4845A2C VA: 0x4845A2C
	public void GetGachaAdRes() { }

	// RVA: 0x4845AF0 Offset: 0x4845AF0 VA: 0x4845AF0
	public List<AdvertDesc> GetCurAdList(uint chestID) { }

	// RVA: 0x4845B6C Offset: 0x4845B6C VA: 0x4845B6C
	public AdvertDesc GetTabRes(uint chestID) { }

	// RVA: 0x4845BE8 Offset: 0x4845BE8 VA: 0x4845BE8
	public AdvertDesc GetTurntableCDNRes(uint chestID) { }

	// RVA: 0x4845C64 Offset: 0x4845C64 VA: 0x4845C64
	public AdvertDesc GachaCDNBgCDNRes(uint chestID) { }

	// RVA: 0x4845CE0 Offset: 0x4845CE0 VA: 0x4845CE0
	public AdvertDesc GetTitleCDNBgRes(uint chestID) { }

	// RVA: 0x4845D54 Offset: 0x4845D54 VA: 0x4845D54
	public AdvertDesc GetFrontEndCDNBgRes(uint chestID) { }

	// RVA: 0x4841EB0 Offset: 0x4841EB0 VA: 0x4841EB0
	public AdvertDesc GetSplashCDNRes(uint chestID) { }

	// RVA: 0x4845DC8 Offset: 0x4845DC8 VA: 0x4845DC8
	public List<AdvertDesc> GetUnlimtedCustomCDNBg(uint chestID) { }

	// RVA: 0x4845E44 Offset: 0x4845E44 VA: 0x4845E44
	public AdvertDesc GetUnlimtedCDNBg(uint chestID) { }

	// RVA: 0x4845EC0 Offset: 0x4845EC0 VA: 0x4845EC0
	public AdvertDesc GetExchangeCDNIcon(uint chestID) { }

	// RVA: 0x4845F3C Offset: 0x4845F3C VA: 0x4845F3C
	public AdvertDesc GetOneBuyBtnCDNBg(uint chestID) { }

	// RVA: 0x4845FB0 Offset: 0x4845FB0 VA: 0x4845FB0
	public AdvertDesc GetMultiBuyBtnCDNBg(uint chestID) { }

	// RVA: 0x4846024 Offset: 0x4846024 VA: 0x4846024
	public AdvertDesc GetGachaOneDiscountTagCDNBg(uint chestID) { }

	// RVA: 0x4846098 Offset: 0x4846098 VA: 0x4846098
	public AdvertDesc GetGachaMultiDiscountTagCDNBg(uint chestID) { }

	// RVA: 0x484610C Offset: 0x484610C VA: 0x484610C
	public AdvertDesc GetPurchaseConfirmationBoxCDNIcon(uint chestID) { }

	// RVA: 0x4846180 Offset: 0x4846180 VA: 0x4846180
	public AdvertDesc GetTokenTowerPreviewBtnSmallCDNBg(uint chestID) { }

	// RVA: 0x48461FC Offset: 0x48461FC VA: 0x48461FC
	public AdvertDesc GetTokenTowerPreviewBtnBigCDNBg(uint chestID) { }

	// RVA: 0x4846278 Offset: 0x4846278 VA: 0x4846278
	public AdvertDesc GetTokenTowerPrivilegePanelCDNBg(uint chestID) { }

	// RVA: 0x48462F4 Offset: 0x48462F4 VA: 0x48462F4
	public AdvertDesc GetTokenTowerPropertyBtnCDNBg(uint chestID) { }

	// RVA: 0x4846370 Offset: 0x4846370 VA: 0x4846370
	public AdvertDesc GetTokenTowerAvatarTransformCDNBg(uint chestID) { }

	// RVA: 0x48463EC Offset: 0x48463EC VA: 0x48463EC
	public AdvertDesc GetTokenTowerGuaranteedDropCDNBg(uint chestID) { }

	// RVA: 0x4846468 Offset: 0x4846468 VA: 0x4846468
	public AdvertDesc GetTokenTowerCDNSpinForTokens(uint chestID) { }

	// RVA: 0x48464E4 Offset: 0x48464E4 VA: 0x48464E4
	public AdvertDesc GetTokenTowerProgressBarCDNBg(uint chestID) { }

	// RVA: 0x4846558 Offset: 0x4846558 VA: 0x4846558
	public AdvertDesc GetTokenTowerCDNProgressBarPoint(uint chestID) { }

	// RVA: 0x48465CC Offset: 0x48465CC VA: 0x48465CC
	public AdvertDesc GetTokenTowerCDNProgressBarSegment1(uint chestID) { }

	// RVA: 0x4846648 Offset: 0x4846648 VA: 0x4846648
	public AdvertDesc GetTokenTowerCDNProgressBarSegment2(uint chestID) { }

	// RVA: 0x48466C4 Offset: 0x48466C4 VA: 0x48466C4
	public AdvertDesc GetTokenTowerCDNProgressBarSegment3(uint chestID) { }

	// RVA: 0x4846740 Offset: 0x4846740 VA: 0x4846740
	public AdvertDesc GetTokenTowerCDNProgressBarSegment4(uint chestID) { }

	// RVA: 0x48467BC Offset: 0x48467BC VA: 0x48467BC
	public AdvertDesc GetTokenTowerCDNProgressBarSegment5(uint chestID) { }

	// RVA: 0x4846838 Offset: 0x4846838 VA: 0x4846838
	public AdvertDesc GetTokenTowerExtraListItem1(uint chestID) { }

	// RVA: 0x48468AC Offset: 0x48468AC VA: 0x48468AC
	public AdvertDesc GetTokenTowerExtraListItem2(uint chestID) { }

	// RVA: 0x4846920 Offset: 0x4846920 VA: 0x4846920
	public AdvertDesc GetTokenTowerExtraListItem3(uint chestID) { }

	// RVA: 0x4846994 Offset: 0x4846994 VA: 0x4846994
	public AdvertDesc GetTokenTowerExtraListItem4(uint chestID) { }

	// RVA: 0x4846A08 Offset: 0x4846A08 VA: 0x4846A08
	public AdvertDesc GetTokenTowerExtraListItem5(uint chestID) { }

	// RVA: 0x4846A7C Offset: 0x4846A7C VA: 0x4846A7C
	public AdvertDesc GetFadedWheelRewardPoolCDNBg(uint chestID) { }

	// RVA: 0x4846AF8 Offset: 0x4846AF8 VA: 0x4846AF8
	public AdvertDesc GetDoubleWheelCDNBg(uint chestID) { }

	// RVA: 0x4846B74 Offset: 0x4846B74 VA: 0x4846B74
	public AdvertDesc GetDoubleWheelKeyCDN(uint chestID) { }

	// RVA: 0x4846BF0 Offset: 0x4846BF0 VA: 0x4846BF0
	public List<AdvertDesc> GetUnlimitedChestInfoCDN(uint chestID) { }

	// RVA: 0x4846C6C Offset: 0x4846C6C VA: 0x4846C6C
	public AdvertDesc GetSwitchBtnCDNBg(uint chestID) { }

	// RVA: 0x4846CE0 Offset: 0x4846CE0 VA: 0x4846CE0
	public AdvertDesc GetPopMenuCDNBg(uint chestID) { }

	// RVA: 0x4846D54 Offset: 0x4846D54 VA: 0x4846D54
	public AdvertDesc GetPopMenuItemCDNBg(uint chestID) { }

	// RVA: 0x4846DC8 Offset: 0x4846DC8 VA: 0x4846DC8
	public ChestChangeSkinData GetChestChangeSkinData(uint chestID) { }

	// RVA: 0x4846EEC Offset: 0x4846EEC VA: 0x4846EEC
	public ChestChangeTextData GetChestChangeTextData(uint chestID, UIModelGacha.ChestChangeTextType type) { }

	// RVA: 0x4847028 Offset: 0x4847028 VA: 0x4847028
	public ELottery.Type GetLotteryTypeByID(uint gachaID) { }

	// RVA: 0x4847094 Offset: 0x4847094 VA: 0x4847094
	public uint GetDefaultGachaID() { }

	// RVA: 0x48475F0 Offset: 0x48475F0 VA: 0x48475F0
	public GachaResultInfo GetGachaResultInfo(uint chestID) { }

	// RVA: 0x48476BC Offset: 0x48476BC VA: 0x48476BC
	public List<GachaShowItem> GetGachaGrandPrizePoolList(List<GachaShowItem> list) { }

	// RVA: 0x484795C Offset: 0x484795C VA: 0x484795C
	public List<GachaShowItem> GetGachaCommonRewardPoolList(List<GachaShowItem> list) { }

	[IDTag(0)]
	// RVA: 0x4847BFC Offset: 0x4847BFC VA: 0x4847BFC
	public List<BaseItemInfo> GetGachaRewardPoolList(List<GachaShowItem> list) { }

	[IDTag(1)]
	// RVA: 0x4847EE0 Offset: 0x4847EE0 VA: 0x4847EE0
	public List<BaseItemInfo> GetGachaRewardPoolList(uint gachaID, uint rewardPoolID = 0) { }

	// RVA: 0x4848054 Offset: 0x4848054 VA: 0x4848054
	public bool HasRareRewardItem(uint gachaID) { }

	// RVA: 0x48481F4 Offset: 0x48481F4 VA: 0x48481F4
	public int GetGachaCnt() { }

	// RVA: 0x484828C Offset: 0x484828C VA: 0x484828C
	private void FilterInvalidLimitPoolGachaTabs() { }

	// RVA: 0x484749C Offset: 0x484749C VA: 0x484749C
	private bool IsInvalidLimitPoolGachaTab(uint gachaID) { }

	// RVA: 0x4848390 Offset: 0x4848390 VA: 0x4848390
	public Dictionary<uint, GachaInfoDataBase> GetAllGachaInfo() { }

	// RVA: 0x48483F0 Offset: 0x48483F0 VA: 0x48483F0
	public bool GetCurGachaAnimIsPlayed(uint chestID) { }

	// RVA: 0x484861C Offset: 0x484861C VA: 0x484861C
	public FullscreenCgDesc GetCurGachaAnimData(uint gachaID) { }

	// RVA: 0x4848928 Offset: 0x4848928 VA: 0x4848928
	public void SetCurGachaAnimPlayed(uint chestID) { }

	// RVA: 0x4848AC0 Offset: 0x4848AC0 VA: 0x4848AC0
	private static string GetGuestFreeDrawInterceptionKey(uint chestID, uint chestSubID) { }

	// RVA: 0x4848D1C Offset: 0x4848D1C VA: 0x4848D1C
	internal static bool WasGuestFreeDrawIntercepted(uint chestID, uint chestSubID) { }

	// RVA: 0x4848DEC Offset: 0x4848DEC VA: 0x4848DEC
	internal static void PersistGuestFreeDrawInterception(uint chestID, uint chestSubID) { }

	// RVA: 0x4848EF0 Offset: 0x4848EF0 VA: 0x4848EF0
	private bool IsGuestFreeDrawRestricted(uint chestID) { }

	// RVA: 0x48490FC Offset: 0x48490FC VA: 0x48490FC
	public bool ShouldHideGuestFreeDraw(uint chestID) { }

	// RVA: 0x484928C Offset: 0x484928C VA: 0x484928C
	private bool ShouldSkipGuestCountDiscount(uint chestID, uint price) { }

	// RVA: 0x484932C Offset: 0x484932C VA: 0x484932C
	public bool TryShowGuestFreeDrawBind(uint chestID, UIModelGacha.GachaDrawType drawType, UIGachaBuyBtnController.BuyBtnState state) { }

	// RVA: 0x484A0A4 Offset: 0x484A0A4 VA: 0x484A0A4
	private void LogGuestFreeDrawState(uint chestID, string stage, string details) { }

	// RVA: 0x484A7CC Offset: 0x484A7CC VA: 0x484A7CC
	internal static void ShowGuestFreeDrawBindPopup(string textKey, Action onClosed) { }

	// RVA: 0x484A544 Offset: 0x484A544 VA: 0x484A544
	private void ShowGuestFreeDrawBind(uint chestID) { }

	// RVA: 0x484A9E0 Offset: 0x484A9E0 VA: 0x484A9E0
	public void ClearData() { }

	// RVA: 0x484AAD0 Offset: 0x484AAD0 VA: 0x484AAD0
	public void RequestGachaDescRes(uint httpOption = 0, LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false) { }

	// RVA: 0x484ACE0 Offset: 0x484ACE0 VA: 0x484ACE0
	public void ProcessGachaDes(CSGetGachaDescRes gachaRes) { }

	// RVA: 0x484B468 Offset: 0x484B468 VA: 0x484B468
	private bool FilterFresherGacha(GachaDesc gachaDesc) { }

	// RVA: 0x484B928 Offset: 0x484B928 VA: 0x484B928
	public bool HasDrawnGacha(uint gachaID) { }

	// RVA: 0x484BC6C Offset: 0x484BC6C VA: 0x484BC6C
	public void RequestGachaSpecialExchangeDesc(LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false) { }

	// RVA: 0x484BF10 Offset: 0x484BF10 VA: 0x484BF10
	public void RequestDoGachaSpecialExchange(ChestSpecialExchangeDesc exchangeDes, uint count = 1) { }

	[IDTag(1)]
	// RVA: 0x484C2CC Offset: 0x484C2CC VA: 0x484C2CC
	private void UpdateSuperPrizeInfoByExchange(uint chestId, List<CommonRewardItemInfo> rewardList) { }

	[IDTag(0)]
	// RVA: 0x484C7B0 Offset: 0x484C7B0 VA: 0x484C7B0
	private void UpdateSuperPrizeInfoByExchange(uint chestId, List<ExchangedAward> awardList) { }

	// RVA: 0x484CA3C Offset: 0x484CA3C VA: 0x484CA3C
	public void CheckLuckyDataByExchange(uint chestId, List<CommonRewardItemInfo> rewardList, bool includeType1 = false) { }

	// RVA: 0x484C6A8 Offset: 0x484C6A8 VA: 0x484C6A8
	private void GotSuperGrandPrizeByExchange(uint chestID) { }

	// RVA: 0x484D004 Offset: 0x484D004 VA: 0x484D004
	private List<BaseItemInfo> AssembleAwardList(List<Item> add_list, List<Item> del_list) { }

	// RVA: 0x484D268 Offset: 0x484D268 VA: 0x484D268
	public void RequestGachaInfoRes(uint httpOption = 0, bool isSpecial = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false, bool needRefreshNowGachaView = false) { }

	// RVA: 0x484D4C8 Offset: 0x484D4C8 VA: 0x484D4C8
	public void RequestGachaProbability(uint gachaId, uint httpOption = 0, uint[] rounds) { }

	// RVA: 0x484D938 Offset: 0x484D938 VA: 0x484D938
	public void GetItemNeedDownLoad(uint chestID) { }

	// RVA: 0x484DE10 Offset: 0x484DE10 VA: 0x484DE10
	public void GetMocoItemNeedDownLoad(uint chestID) { }

	// RVA: 0x484E418 Offset: 0x484E418 VA: 0x484E418
	public string GetGachaRulesPriceString(uint chestID) { }

	// RVA: 0x484C224 Offset: 0x484C224 VA: 0x484C224
	private void ClearFirstSuperGrandPrizeByExchange(uint chestID) { }

	// RVA: 0x484F654 Offset: 0x484F654 VA: 0x484F654
	public void ExchangeGachaExtraReward(uint chestID, uint condition_num) { }

	// RVA: 0x484FA20 Offset: 0x484FA20 VA: 0x484FA20
	private void UpdatePrizePreOwnedStatus(uint chestID) { }

	// RVA: 0x484FC6C Offset: 0x484FC6C VA: 0x484FC6C
	public bool IsPrizePreOwned(uint chestID, uint itemId) { }

	// RVA: 0x484FD70 Offset: 0x484FD70 VA: 0x484FD70
	public void MixedPurchase(uint chestID, uint exchangeType, uint couponCnt, uint Price, bool isRepurchase = false, bool ignoreTokenProgress = false) { }

	// RVA: 0x4850EB4 Offset: 0x4850EB4 VA: 0x4850EB4
	private void HackConsumeTypeForBackEnd(uint chestID, ref ELottery.ConsumeType consumeType) { }

	// RVA: 0x4850F9C Offset: 0x4850F9C VA: 0x4850F9C
	public void Purchase(uint chestID, UIModelGacha.GachaDrawType drawType, ELottery.ConsumeType consumeType, uint exchangeType, bool isRepurchase = false, bool ignoreTokenProgress = false) { }

	// RVA: 0x4852138 Offset: 0x4852138 VA: 0x4852138
	public void UpdateEPDict(uint chestID, bool IsReset) { }

	// RVA: 0x48522D0 Offset: 0x48522D0 VA: 0x48522D0
	public bool IsEPReset(uint chestID) { }

	// RVA: 0x48523B4 Offset: 0x48523B4 VA: 0x48523B4
	public bool IsOnlySupportCoupon(uint gachaID) { }

	[IDTag(1)]
	// RVA: 0x48524E8 Offset: 0x48524E8 VA: 0x48524E8
	public uint GetCouponCount(uint gachaID, uint exchangeType) { }

	// RVA: 0x48529C0 Offset: 0x48529C0 VA: 0x48529C0
	private bool HasCouponItemConfig(uint[] exchangeId) { }

	[IDTag(0)]
	// RVA: 0x48527E4 Offset: 0x48527E4 VA: 0x48527E4
	private uint GetCouponCount(uint[] exchangeId) { }

	[IDTag(1)]
	// RVA: 0x4852EA4 Offset: 0x4852EA4 VA: 0x4852EA4
	public List<CSSharedItemData> GetCouponItemsInfo(uint gachaID, uint exchangeType, bool sort = true) { }

	[IDTag(0)]
	// RVA: 0x4853240 Offset: 0x4853240 VA: 0x4853240
	public List<CSSharedItemData> GetCouponItemsInfo(uint[] exchangId) { }

	// RVA: 0x48534C0 Offset: 0x48534C0 VA: 0x48534C0
	private int SortCouponItem(CSSharedItemData a, CSSharedItemData b) { }

	// RVA: 0x485370C Offset: 0x485370C VA: 0x485370C
	public uint GetExtraListCurCount(uint chestID) { }

	// RVA: 0x485379C Offset: 0x485379C VA: 0x485379C
	public ExtraRewardDesc GetExtralRewardDesc(uint chestID, int index) { }

	// RVA: 0x4853924 Offset: 0x4853924 VA: 0x4853924
	public ExtraRewardDesc GetExtraRewardDescByCondition(uint chestID, uint conditionNum) { }

	// RVA: 0x4853AB0 Offset: 0x4853AB0 VA: 0x4853AB0
	public bool IsCompletionExtraRewardSupported(uint chestID) { }

	// RVA: 0x4853BD0 Offset: 0x4853BD0 VA: 0x4853BD0
	public List<ExtraRewardDesc> GetCompletionExtraRewardDescs(uint chestID, uint[] cdtValues) { }

	// RVA: 0x485448C Offset: 0x485448C VA: 0x485448C
	private void TryClaimCompletionExtraRewards(uint chestID, CSLotteryRes gachaRes) { }

	// RVA: 0x4854720 Offset: 0x4854720 VA: 0x4854720
	private void ClaimCompletionExtraRewards(uint chestID, CompletionExtraRewardClaim claim) { }

	// RVA: 0x484F9B0 Offset: 0x484F9B0 VA: 0x484F9B0
	public CompletionExtraRewardClaim GetCompletionExtraRewardClaim(uint chestID) { }

	// RVA: 0x4850C40 Offset: 0x4850C40 VA: 0x4850C40
	public bool IsCompletionExtraRewardClaiming(uint chestID) { }

	// RVA: 0x485499C Offset: 0x485499C VA: 0x485499C
	public bool IsCompletionExtraRewardGifted(uint chestID, uint cdtValue) { }

	// RVA: 0x4849798 Offset: 0x4849798 VA: 0x4849798
	public UIModelGacha.LuckySpinState GetLuckySpinState(uint chestID) { }

	// RVA: 0x4854A60 Offset: 0x4854A60 VA: 0x4854A60
	public bool IsExtralRewardRecieved(uint chestID, int index) { }

	// RVA: 0x4854C7C Offset: 0x4854C7C VA: 0x4854C7C
	public UIGachaBuyBtnController.BuyBtnState CalOneBuyBtnState(uint chestID) { }

	// RVA: 0x4855220 Offset: 0x4855220 VA: 0x4855220
	public UIGachaBuyBtnController.BuyBtnState CalTenBuyBtnState(uint chestID) { }

	// RVA: 0x485545C Offset: 0x485545C VA: 0x485545C
	public UIGachaBuyBtnController.BuyBtnState CalTenBuyBtnStateForCounts(uint chestID, uint drawCount, uint couponNeed1, uint couponNeed2) { }

	// RVA: 0x4849870 Offset: 0x4849870 VA: 0x4849870
	public uint GetExchangeType(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	[IDTag(1)]
	// RVA: 0x4855E80 Offset: 0x4855E80 VA: 0x4855E80
	public bool GetMixed_Coupon_Price(uint chestID, uint exchangeType, out uint couponConsumeCnt, out uint originalPrice, out uint discountPrice) { }

	[IDTag(0)]
	// RVA: 0x4849E70 Offset: 0x4849E70 VA: 0x4849E70
	public bool GetMixed_Coupon_Price(uint chestID, uint exchangeType, out uint couponConsumeCnt, out uint price) { }

	// RVA: 0x4856898 Offset: 0x4856898 VA: 0x4856898
	public bool GetMixed_Price(uint chestID, uint exchangeType, out uint price) { }

	// RVA: 0x4849D34 Offset: 0x4849D34 VA: 0x4849D34
	public uint GetCurrentPrice(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x4856410 Offset: 0x4856410 VA: 0x4856410
	public uint GetOriginPrice(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x485667C Offset: 0x485667C VA: 0x485667C
	public uint GetDiscountPrice(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x4856CAC Offset: 0x4856CAC VA: 0x4856CAC
	private uint GetMultiDiscountPrice(ClientChestType ct, int multiDrawLevel) { }

	// RVA: 0x4856D78 Offset: 0x4856D78 VA: 0x4856D78
	private uint GetMultiOriginPrice(ClientChestType ct, int multiDrawLevel) { }

	// RVA: 0x4856E60 Offset: 0x4856E60 VA: 0x4856E60
	public List<uint> GetAvatarList(uint chestID) { }

	// RVA: 0x4856EE0 Offset: 0x4856EE0 VA: 0x4856EE0
	public uint GetAvatarModelId(uint chestID, bool isfemale) { }

	// RVA: 0x4856AAC Offset: 0x4856AAC VA: 0x4856AAC
	public uint GetLimitPrice(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x48558A8 Offset: 0x48558A8 VA: 0x48558A8
	public uint GetLimitPurchaseCount(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x485566C Offset: 0x485566C VA: 0x485566C
	public uint GetLimitPurchaseCurCount(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x4856FF4 Offset: 0x4856FF4 VA: 0x4856FF4
	public int GetLuckyStep(uint chestID) { }

	// RVA: 0x48572F4 Offset: 0x48572F4 VA: 0x48572F4
	public UIModelGacha.ChestHintColor GetHintColor(uint chestID) { }

	// RVA: 0x48560E0 Offset: 0x48560E0 VA: 0x48560E0
	public bool IsInDiscountPeriod(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x4855B3C Offset: 0x4855B3C VA: 0x4855B3C
	public bool IsInLimitPeriod(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x485736C Offset: 0x485736C VA: 0x485736C
	public bool IsInDropUpPeriod(uint chestID) { }

	// RVA: 0x48573F4 Offset: 0x48573F4 VA: 0x48573F4
	public bool IsSupportExtraDraw(uint chestID) { }

	// RVA: 0x4857464 Offset: 0x4857464 VA: 0x4857464
	public uint GetExtraDrawCount(uint chestID) { }

	// RVA: 0x4857588 Offset: 0x4857588 VA: 0x4857588
	public UIModelGacha.LimitResetType GetLimitResetType(uint chestID) { }

	// RVA: 0x48552DC Offset: 0x48552DC VA: 0x48552DC
	public uint GetDrawCount(uint chestID, UIModelGacha.GachaDrawType type) { }

	// RVA: 0x4849B38 Offset: 0x4849B38 VA: 0x4849B38
	public uint GetExchangeNeedCouponCount(uint chestID, UIModelGacha.GachaDrawType type, uint exchangeType) { }

	// RVA: 0x48576B8 Offset: 0x48576B8 VA: 0x48576B8
	public EInventory.CurrencyType GetCurrencyType(uint chestID) { }

	// RVA: 0x4840F60 Offset: 0x4840F60 VA: 0x4840F60
	public ulong GetGachaEndTime(uint chestID) { }

	// RVA: 0x4857730 Offset: 0x4857730 VA: 0x4857730
	public bool CheckIsCurrencyEnough(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x4857A0C Offset: 0x4857A0C VA: 0x4857A0C
	public uint GetNeedGemsNumber(uint chestID, UIModelGacha.GachaDrawType type, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x4857940 Offset: 0x4857940 VA: 0x4857940
	private uint GetRequiredRegularGemsAfterPrimeGems(uint gemCost) { }

	[IDTag(1)]
	// RVA: 0x48550D0 Offset: 0x48550D0 VA: 0x48550D0
	public bool CheckIsCouponEnough(uint chestID, UIModelGacha.GachaDrawType type, uint exchangeType) { }

	[IDTag(0)]
	// RVA: 0x4857B5C Offset: 0x4857B5C VA: 0x4857B5C
	private bool CheckIsCouponEnough(uint couponNeed, uint couponOwned) { }

	[IDTag(1)]
	// RVA: 0x4857BD8 Offset: 0x4857BD8 VA: 0x4857BD8
	public bool CheckIsPriceFreeByID(uint chestID) { }

	[IDTag(0)]
	// RVA: 0x4854D5C Offset: 0x4854D5C VA: 0x4854D5C
	public bool CheckIsPriceFreeByID(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x4855004 Offset: 0x4855004 VA: 0x4855004
	public bool CheckIsLimitCDFreeById(uint chestID) { }

	// RVA: 0x4857E6C Offset: 0x4857E6C VA: 0x4857E6C
	public bool CheckHasPrimeLimitByID(uint chestID) { }

	// RVA: 0x4857FC4 Offset: 0x4857FC4 VA: 0x4857FC4
	public bool CheckCanReceiveExtraReward(uint chestID) { }

	// RVA: 0x485819C Offset: 0x485819C VA: 0x485819C
	public bool HasRareExchange(uint chestID) { }

	// RVA: 0x4858948 Offset: 0x4858948 VA: 0x4858948
	public bool HasFreeGacha() { }

	// RVA: 0x484B5AC Offset: 0x484B5AC VA: 0x484B5AC
	public void UpdateCacheGachaIdSubIds() { }

	// RVA: 0x4858CD4 Offset: 0x4858CD4 VA: 0x4858CD4
	public bool IsHasFreeGacha(uint chestID) { }

	// RVA: 0x4858D74 Offset: 0x4858D74 VA: 0x4858D74
	public bool IsCfgExtraReward(uint chestID) { }

	[IDTag(1)]
	// RVA: 0x4858E88 Offset: 0x4858E88 VA: 0x4858E88
	public ResourceID GetPropIconRes(uint chestID, uint exchangeType) { }

	[IDTag(0)]
	// RVA: 0x4859010 Offset: 0x4859010 VA: 0x4859010
	private ResourceID GetPropIconRes(uint[] exchangeId) { }

	// RVA: 0x484F574 Offset: 0x484F574 VA: 0x484F574
	private bool IsInTimePeriod(ulong begin, ulong end) { }

	// RVA: 0x4852D84 Offset: 0x4852D84 VA: 0x4852D84
	public uint GetPropsCntByID(uint id) { }

	// RVA: 0x484BBF4 Offset: 0x484BBF4 VA: 0x484BBF4
	public GachaInfo GetGachaInfo(uint chestID) { }

	// RVA: -1 Offset: -1
	public T GetGachaPackageInfo<T>(uint gachaID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DFB58 Offset: 0x79DFB58 VA: 0x79DFB58
	|-UIModelGacha.GetGachaPackageInfo<object>
	*/

	// RVA: 0x485853C Offset: 0x485853C VA: 0x485853C
	public int ChestID2ForgeTabID(uint chestID) { }

	// RVA: 0x485942C Offset: 0x485942C VA: 0x485942C
	public bool IsRewardRemoved(uint chestID, uint rewardId) { }

	// RVA: 0x4859730 Offset: 0x4859730 VA: 0x4859730
	public bool IsDoubleWheelRewardRemoved(uint chestID, uint rewardId) { }

	// RVA: 0x4859870 Offset: 0x4859870 VA: 0x4859870
	public bool IsAllGrandPrizeRemovable(uint chestID) { }

	// RVA: 0x4859B94 Offset: 0x4859B94 VA: 0x4859B94
	public bool IsAllGrandPrizeRemoved(uint chestID) { }

	// RVA: 0x4859554 Offset: 0x4859554 VA: 0x4859554
	public GachaShowItem GetGachaShowItemInfoByID(uint chestID, uint gachaShowItemID, uint rewardPoolID = 0) { }

	// RVA: 0x4859F6C Offset: 0x4859F6C VA: 0x4859F6C
	public GachaShowItem GetGachaShowItemInfoByGachaRewardIDFormServerDesc(uint chestID, uint GachaRewardID) { }

	// RVA: 0x485A1C4 Offset: 0x485A1C4 VA: 0x485A1C4
	public List<GachaShowItem> GetCurrentRewardPoolList(uint chestID) { }

	// RVA: 0x4847F70 Offset: 0x4847F70 VA: 0x4847F70
	public List<GachaShowItem> GetGachaShowItemInfoList(uint chestID, uint rewardPoolID = 0) { }

	// RVA: 0x485A70C Offset: 0x485A70C VA: 0x485A70C
	public List<GachaShowItem> GetDoubleWheelCurrentRewardList(uint chestID) { }

	// RVA: 0x485A84C Offset: 0x485A84C VA: 0x485A84C
	public List<GachaShowItem> GetDoubleWheelGrandPrizeList(uint chestID) { }

	// RVA: 0x485A8FC Offset: 0x485A8FC VA: 0x485A8FC
	public List<GachaShowItem> GetDoubleWheelCurrentRoundCommonRewardList(uint chestID) { }

	// RVA: 0x485A9AC Offset: 0x485A9AC VA: 0x485A9AC
	public List<GachaShowItem> GetGrandPrizeList(uint chestID, uint rewardPoolID = 0) { }

	// RVA: 0x485ACAC Offset: 0x485ACAC VA: 0x485ACAC
	public bool IsItemInGachaShowItemList(uint itemId, uint chestID, uint rewardPoolID = 0) { }

	// RVA: 0x485AE44 Offset: 0x485AE44 VA: 0x485AE44
	public bool GachaDescHasData() { }

	// RVA: 0x485AEE8 Offset: 0x485AEE8 VA: 0x485AEE8
	public bool GachaSpEchDescHasData() { }

	// RVA: 0x485AF8C Offset: 0x485AF8C VA: 0x485AF8C
	public bool GachaInfoHasData() { }

	// RVA: 0x485AFF4 Offset: 0x485AFF4 VA: 0x485AFF4
	public GachaSpDescData GetGachaSpDescData(uint forgeTabID) { }

	// RVA: 0x48585CC Offset: 0x48585CC VA: 0x48585CC
	public List<ChestSpecialExchangeDesc> GetGachaSpDescList(uint forgeTabID) { }

	// RVA: 0x485B0F8 Offset: 0x485B0F8 VA: 0x485B0F8
	public ChestSpecialExchangeDesc FindChestSpecialExchangeDesc(uint forgeTabID, uint itemId, uint id = 520093697) { }

	// RVA: 0x48586E0 Offset: 0x48586E0 VA: 0x48586E0
	public bool CanSpecialExchangePurchase(ChestSpecialExchangeDesc item) { }

	// RVA: 0x485B38C Offset: 0x485B38C VA: 0x485B38C
	public Dictionary<uint, GachaSpDescData> GetGachaSpDescDict() { }

	// RVA: 0x4841648 Offset: 0x4841648 VA: 0x4841648
	public GachaDesc GetGachaDesc(uint chestID) { }

	// RVA: 0x485B3F4 Offset: 0x485B3F4 VA: 0x485B3F4
	public GachaDesc GetSortedGachaDesc(int index) { }

	// RVA: 0x485B538 Offset: 0x485B538 VA: 0x485B538
	public int FindGachaIdListIdx(uint chestID) { }

	// RVA: 0x485B658 Offset: 0x485B658 VA: 0x485B658
	public uint GetTokenGachaExchangeItemID(uint chestID) { }

	// RVA: 0x4852A60 Offset: 0x4852A60 VA: 0x4852A60
	public uint GetLimitPoolTokenItemID(uint chestID) { }

	// RVA: 0x485B8F0 Offset: 0x485B8F0 VA: 0x485B8F0
	public List<uint> GetAllTokenGachaExchangeItemID() { }

	// RVA: 0x4844438 Offset: 0x4844438 VA: 0x4844438
	public bool IsItemOwned(uint id) { }

	// RVA: 0x485BD4C Offset: 0x485BD4C VA: 0x485BD4C
	public bool IsJackpotOwnedConfirmSkipToday() { }

	// RVA: 0x485BF24 Offset: 0x485BF24 VA: 0x485BF24
	public void SetJackpotOwnedConfirmSkipToday() { }

	// RVA: 0x485C098 Offset: 0x485C098 VA: 0x485C098
	public bool IsAllJackpotOwned(uint chestId) { }

	// RVA: 0x485CEC8 Offset: 0x485CEC8 VA: 0x485CEC8
	public string GetJackpotOwnedConfirmTextKey(uint chestId) { }

	// RVA: 0x485CCF4 Offset: 0x485CCF4 VA: 0x485CCF4
	private bool IsAllJackpotOwnedForUnlimited(uint chestId) { }

	// RVA: 0x485CAB8 Offset: 0x485CAB8 VA: 0x485CAB8
	private bool IsAllJackpotOwnedForLegendary(uint chestId) { }

	// RVA: 0x485C1BC Offset: 0x485C1BC VA: 0x485C1BC
	private bool IsAllJackpotOwnedForLimitPool(uint chestId) { }

	// RVA: 0x485C4E8 Offset: 0x485C4E8 VA: 0x485C4E8
	private bool IsAllJackpotOwnedForHackerStore(uint chestId) { }

	// RVA: 0x485C6D4 Offset: 0x485C6D4 VA: 0x485C6D4
	private bool IsAllJackpotOwnedForDoubleWheel(uint chestId) { }

	// RVA: 0x485C8DC Offset: 0x485C8DC VA: 0x485C8DC
	private bool IsAllJackpotOwnedForSharedGacha(uint chestId, uint chestSubId) { }

	// RVA: 0x485CF5C Offset: 0x485CF5C VA: 0x485CF5C
	public int CompareLotteryItem(GachaShowItem a, GachaShowItem b) { }

	// RVA: 0x485D030 Offset: 0x485D030 VA: 0x485D030
	private int CalcLotteryItemSortWeight(GachaShowItem item) { }

	// RVA: 0x485D17C Offset: 0x485D17C VA: 0x485D17C
	private int GetLotteryItemSortTypeWeight(CSSharedItemData baseitem) { }

	// RVA: 0x485D278 Offset: 0x485D278 VA: 0x485D278
	public uint WeightTypeToEnergyStar(ELottery.WeightType type) { }

	// RVA: 0x485D2FC Offset: 0x485D2FC VA: 0x485D2FC
	private void UpdateNotifies() { }

	// RVA: 0x4840EF4 Offset: 0x4840EF4 VA: 0x4840EF4
	public ClientChestType GetClientChestTypeByID(uint gachaID) { }

	// RVA: 0x485D4C8 Offset: 0x485D4C8 VA: 0x485D4C8
	public bool GetGachaTipsByID(uint chestID) { }

	// RVA: 0x4857600 Offset: 0x4857600 VA: 0x4857600
	public uint GetDoubleWheelMultiSpinCount(uint chestID) { }

	// RVA: 0x485D740 Offset: 0x485D740 VA: 0x485D740
	public bool IsGachaFinished(uint chestID) { }

	// RVA: 0x485D990 Offset: 0x485D990 VA: 0x485D990
	public bool IsMocoStoreFinished(uint chestID) { }

	// RVA: 0x485D848 Offset: 0x485D848 VA: 0x485D848
	public bool IsFadedWheelFinished(uint chestID) { }

	// RVA: 0x485DA60 Offset: 0x485DA60 VA: 0x485DA60
	public bool IsDoubleWheelFinished(uint chestID) { }

	// RVA: 0x485DB74 Offset: 0x485DB74 VA: 0x485DB74
	public uint GetDoubleWheelGuaranteedDropSpins(uint chestID) { }

	// RVA: 0x485DC68 Offset: 0x485DC68 VA: 0x485DC68
	public bool IsGuaranteedDropActiveInDoubleWheel(uint chestID) { }

	// RVA: 0x485DD74 Offset: 0x485DD74 VA: 0x485DD74
	public bool IsSuperGrandPrizeById(uint chestID, uint showItemId) { }

	// RVA: 0x484C560 Offset: 0x484C560 VA: 0x484C560
	public bool IsSuperGrandPrizeByItemId(uint chestID, uint itemId, uint count, uint duration) { }

	// RVA: 0x485DE48 Offset: 0x485DE48 VA: 0x485DE48
	public bool IsGainFirstSuperPrizeEarly(uint chestID, GachaResultInfo info, out GachaLuckyData data) { }

	// RVA: 0x485E32C Offset: 0x485E32C VA: 0x485E32C
	public bool IsGainFirstPrizeEarly(uint chestID, uint showItemId, GachaResultInfo info, out GachaLuckyData data) { }

	// RVA: 0x485E8EC Offset: 0x485E8EC VA: 0x485E8EC
	public bool IsAccumulatedSuperPrizeMonthly(uint chestID, GachaResultInfo info, out GachaLuckyData data) { }

	// RVA: 0x485ECE4 Offset: 0x485ECE4 VA: 0x485ECE4
	public bool IsMultiplePrizeAtOnce(uint chestID, GachaResultInfo info, out GachaLuckyData data) { }

	// RVA: 0x485EF04 Offset: 0x485EF04 VA: 0x485EF04
	public GachaLuckyData GetPriorityGachaLuckyDataExcludeMultiplePrize(uint chestID, GachaResultInfo info) { }

	// RVA: 0x485F1AC Offset: 0x485F1AC VA: 0x485F1AC
	public string GetDefaultChestName(uint chestID, ELottery.Type type) { }

	// RVA: 0x485F230 Offset: 0x485F230 VA: 0x485F230
	public string GetDefaultChestRule(uint chestID, ELottery.Type type) { }

	// RVA: 0x485F2B4 Offset: 0x485F2B4 VA: 0x485F2B4
	public GachaRuleInfo GetGachaRuleInfo(uint chestID) { }

	// RVA: 0x485F364 Offset: 0x485F364 VA: 0x485F364
	public bool IsItemNeedShowRemoved(uint chestID, uint id) { }

	// RVA: 0x485F4A8 Offset: 0x485F4A8 VA: 0x485F4A8
	public bool IsItemNeedShowFinished(uint chestID, uint id, bool isDoubleWheelGrandPrize = false) { }

	// RVA: 0x485F6B4 Offset: 0x485F6B4 VA: 0x485F6B4
	public bool IsItemNeedShowObtained(uint chestID, uint itemID, bool isDoubleWheelGrandPrize = false) { }

	// RVA: 0x485F7B4 Offset: 0x485F7B4 VA: 0x485F7B4
	public bool IsItemNeedShowMax1(uint chestID, uint id) { }

	// RVA: 0x485F8D4 Offset: 0x485F8D4 VA: 0x485F8D4
	public uint GetGuaranteedDropRemainingPoint(uint currentPoint, uint totalPoint) { }

	// RVA: 0x485F954 Offset: 0x485F954 VA: 0x485F954
	public bool IsGuaranteedDropNeedShowHighlight(uint chestID, uint currentPoint, uint totalPoint) { }

	[IDTag(1)]
	// RVA: 0x485FB10 Offset: 0x485FB10 VA: 0x485FB10
	public bool IsSupportMultiDraw(uint chestID) { }

	[IDTag(0)]
	// RVA: 0x485FBB8 Offset: 0x485FBB8 VA: 0x485FBB8
	private bool IsSupportMultiDraw(GachaPackageInfoData info) { }

	// RVA: 0x485FCDC Offset: 0x485FCDC VA: 0x485FCDC
	private static bool IsSupportedMultiDrawType(ELottery.Type type) { }

	// RVA: 0x485FD44 Offset: 0x485FD44 VA: 0x485FD44
	public void AddMultiDrawLevel(uint chestID) { }

	// RVA: 0x485FE14 Offset: 0x485FE14 VA: 0x485FE14
	public void SetMultiDrawLevel(uint chestID, int level, bool persist = true) { }

	// RVA: 0x485FF0C Offset: 0x485FF0C VA: 0x485FF0C
	public List<ChestMultiPrice> GetMultiPriceList(uint chestID) { }

	// RVA: 0x4850D08 Offset: 0x4850D08 VA: 0x4850D08
	public int GetMultiDrawLevel(uint chestID) { }

	// RVA: 0x485FFE4 Offset: 0x485FFE4 VA: 0x485FFE4
	public bool IsCurrentMultiDrawDiscountBest(uint chestID) { }

	// RVA: 0x4860360 Offset: 0x4860360 VA: 0x4860360
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x48606B0 Offset: 0x48606B0 VA: 0x48606B0
	private void <RequestHackerStoreInfo>b__106_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x48607D0 Offset: 0x48607D0 VA: 0x48607D0
	private void <RequestGachaDescRes>b__197_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x486087C Offset: 0x486087C VA: 0x486087C
	private int <ProcessGachaDes>b__198_1(uint idA, uint idB) { }

	[CompilerGenerated]
	// RVA: 0x4860B08 Offset: 0x4860B08 VA: 0x4860B08
	private void <RequestGachaSpecialExchangeDesc>b__201_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4860D6C Offset: 0x4860D6C VA: 0x4860D6C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4860D74 Offset: 0x4860D74 VA: 0x4860D74
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GachaCachePref // TypeDefIndex: 25989
{

	// Fields
	public uint id; // 0x10
	public uint subId; // 0x14

	// Methods

	// RVA: 0x4869724 Offset: 0x4869724 VA: 0x4869724
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GachaCachePrefs // TypeDefIndex: 25990
{

	// Fields
	public List<UIModelGacha.GachaCachePref> gachaCaches; // 0x10

	// Methods

	// RVA: 0x486972C Offset: 0x486972C VA: 0x486972C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum GachaAnimState // TypeDefIndex: 25991
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaAnimState NO_PLAYED = 0;
	public const UIModelGacha.GachaAnimState PLAYERD = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaOpenChestType // TypeDefIndex: 25992
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaOpenChestType Default = 0;
	public const UIModelGacha.GachaOpenChestType OpenChest = 1;
	public const UIModelGacha.GachaOpenChestType LoopAnimation = 2;
	public const UIModelGacha.GachaOpenChestType OpenChestV2 = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum GachaFreeType // TypeDefIndex: 25993
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaFreeType Free = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LuckySpinState // TypeDefIndex: 25994
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.LuckySpinState None = 0;
	public const UIModelGacha.LuckySpinState Ready = 1;
	public const UIModelGacha.LuckySpinState Done = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaRewardPanelSource // TypeDefIndex: 25995
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaRewardPanelSource GachaSpin = 0;
	public const UIModelGacha.GachaRewardPanelSource ExtraRewardClaim = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaActivityType // TypeDefIndex: 25996
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaActivityType NONE = 0;
	public const UIModelGacha.GachaActivityType ACTIVITY_TYPE1 = 1;
	public const UIModelGacha.GachaActivityType ACTIVITY_TYPE2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LotteryTheme // TypeDefIndex: 25997
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.LotteryTheme THEME1 = 1;
	public const UIModelGacha.LotteryTheme THEME2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaDrawType // TypeDefIndex: 25998
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaDrawType TYPE_NONE = 0;
	public const UIModelGacha.GachaDrawType TYPE_SINGLE = 1;
	public const UIModelGacha.GachaDrawType TYPE_MULTI = 2;
	public const UIModelGacha.GachaDrawType TYPE_BUFF_BUY = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChestHintColor // TypeDefIndex: 25999
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.ChestHintColor WHITE = 0;
	public const UIModelGacha.ChestHintColor BLACK = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LimitResetType // TypeDefIndex: 26000
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.LimitResetType NONE = 0;
	public const UIModelGacha.LimitResetType DAILY = 1;
	public const UIModelGacha.LimitResetType TERM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChestChangeTextType // TypeDefIndex: 26001
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.ChestChangeTextType TokenTowerPreviewPrizePool = 1;
	public const UIModelGacha.ChestChangeTextType TokenTowerPreviewPrivilege = 2;
	public const UIModelGacha.ChestChangeTextType TokenTowerGuaranteedDrop = 3;
	public const UIModelGacha.ChestChangeTextType TokenTowerExtraListLock = 4;
	public const UIModelGacha.ChestChangeTextType TokenTowerExtraListUnLock = 5;
	public const UIModelGacha.ChestChangeTextType TokenWheelExchangButton = 6;
	public const UIModelGacha.ChestChangeTextType TokenTowerAvatarTransform = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaLuckyType // TypeDefIndex: 26002
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaLuckyType None = 0;
	public const UIModelGacha.GachaLuckyType GainFirstSuperPrizeEarly = 1;
	public const UIModelGacha.GachaLuckyType AccumulatedSuperPrizesMonthly = 2;
	public const UIModelGacha.GachaLuckyType MultiplePrizesAtOnce = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GachaCustomType // TypeDefIndex: 26003
{

	// Fields
	public int value__; // 0x0
	public const UIModelGacha.GachaCustomType IIVTW = 5;
	public const UIModelGacha.GachaCustomType TT53 = 6;
	public const UIModelGacha.GachaCustomType SH = 7;
	public const UIModelGacha.GachaCustomType Halloween26 = 8;
	public const UIModelGacha.GachaCustomType Ninth = 9;
	public const UIModelGacha.GachaCustomType RM26 = 10;
	public const UIModelGacha.GachaCustomType NB1RE = 11;
	public const UIModelGacha.GachaCustomType WB_Gacha = 12;
	public const UIModelGacha.GachaCustomType NB2RE = 14;
	public const UIModelGacha.GachaCustomType NightParty = 15;
	public const UIModelGacha.GachaCustomType WinterLand = 16;
	public const UIModelGacha.GachaCustomType Silverblade = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26004
{

	// Fields
	public static readonly UIModelGacha.<>c <>9; // 0x0
	public static Comparison<ChestLuckyRemindConfigDesc> <>9__198_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__202_1; // 0x10
	public static Func<ExchangedAward, bool> <>9__214_1; // 0x18
	public static Func<ExchangedAward, uint> <>9__214_2; // 0x20
	public static Comparison<ExtraRewardDesc> <>9__233_0; // 0x28
	public static Func<uint, bool> <>9__256_0; // 0x30

	// Methods

	// RVA: 0x48697B8 Offset: 0x48697B8 VA: 0x48697B8
	private static void .cctor() { }

	// RVA: 0x486981C Offset: 0x486981C VA: 0x486981C
	public void .ctor() { }

	// RVA: 0x4869824 Offset: 0x4869824 VA: 0x4869824
	internal int <ProcessGachaDes>b__198_0(ChestLuckyRemindConfigDesc x, ChestLuckyRemindConfigDesc y) { }

	// RVA: 0x4869864 Offset: 0x4869864 VA: 0x4869864
	internal CommonRewardItemInfo <RequestDoGachaSpecialExchange>b__202_1(BaseItemInfo item) { }

	// RVA: 0x4869870 Offset: 0x4869870 VA: 0x4869870
	internal bool <ExchangeGachaExtraReward>b__214_1(ExchangedAward x) { }

	// RVA: 0x486988C Offset: 0x486988C VA: 0x486988C
	internal uint <ExchangeGachaExtraReward>b__214_2(ExchangedAward x) { }

	// RVA: 0x48698A4 Offset: 0x48698A4 VA: 0x48698A4
	internal int <GetCompletionExtraRewardDescs>b__233_0(ExtraRewardDesc a, ExtraRewardDesc b) { }

	// RVA: 0x48698D0 Offset: 0x48698D0 VA: 0x48698D0
	internal bool <GetLimitPurchaseCount>b__256_0(uint priceType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 26005
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint chestID; // 0x18

	// Methods

	// RVA: 0x48698DC Offset: 0x48698DC VA: 0x48698DC
	public void .ctor() { }

	// RVA: 0x48698E4 Offset: 0x48698E4 VA: 0x48698E4
	internal void <RequestLimitedChestProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 26006
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint gachaID; // 0x18

	// Methods

	// RVA: 0x4869A44 Offset: 0x4869A44 VA: 0x4869A44
	public void .ctor() { }

	// RVA: 0x4869A4C Offset: 0x4869A4C VA: 0x4869A4C
	internal void <SelectHackerStoreLimitedChestPrize>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 26007
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint gachaID; // 0x18
	public List<uint> removeItems; // 0x20

	// Methods

	// RVA: 0x4869B4C Offset: 0x4869B4C VA: 0x4869B4C
	public void .ctor() { }

	// RVA: 0x4869B54 Offset: 0x4869B54 VA: 0x4869B54
	internal void <RequestRemoveGachaLimitItems>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_0 // TypeDefIndex: 26008
{

	// Fields
	public ulong accountId; // 0x10
	public UIModelGacha <>4__this; // 0x18
	public uint chestID; // 0x20

	// Methods

	// RVA: 0x4869CB8 Offset: 0x4869CB8 VA: 0x4869CB8
	public void .ctor() { }

	// RVA: 0x4869CC0 Offset: 0x4869CC0 VA: 0x4869CC0
	internal void <ShowGuestFreeDrawBind>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass202_0 // TypeDefIndex: 26009
{

	// Fields
	public ChestSpecialExchangeDesc exchangeDes; // 0x10
	public uint count; // 0x18
	public UIModelGacha <>4__this; // 0x20
	public GachaInfoDataBase gachaInfo; // 0x28

	// Methods

	// RVA: 0x4869E1C Offset: 0x4869E1C VA: 0x4869E1C
	public void .ctor() { }

	// RVA: 0x4869E24 Offset: 0x4869E24 VA: 0x4869E24
	internal void <RequestDoGachaSpecialExchange>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass208_0 // TypeDefIndex: 26010
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public bool needRefreshNowGachaView; // 0x18
	public bool isSpecial; // 0x19

	// Methods

	// RVA: 0x486A64C Offset: 0x486A64C VA: 0x486A64C
	public void .ctor() { }

	// RVA: 0x486A654 Offset: 0x486A654 VA: 0x486A654
	internal void <RequestGachaInfoRes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass209_0 // TypeDefIndex: 26011
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint gachaId; // 0x18

	// Methods

	// RVA: 0x486AF6C Offset: 0x486AF6C VA: 0x486AF6C
	public void .ctor() { }

	// RVA: 0x486AF74 Offset: 0x486AF74 VA: 0x486AF74
	internal void <RequestGachaProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 26012
{

	// Fields
	public int round; // 0x10

	// Methods

	// RVA: 0x486B0CC Offset: 0x486B0CC VA: 0x486B0CC
	public void .ctor() { }

	// RVA: 0x486B0D4 Offset: 0x486B0D4 VA: 0x486B0D4
	internal bool <GetGachaRulesPriceString>b__0(ClientDoubleWheelPrice x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass214_0 // TypeDefIndex: 26013
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint chestID; // 0x18
	public uint condition_num; // 0x1C

	// Methods

	// RVA: 0x486B0F8 Offset: 0x486B0F8 VA: 0x486B0F8
	public void .ctor() { }

	// RVA: 0x486B100 Offset: 0x486B100 VA: 0x486B100
	internal void <ExchangeGachaExtraReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass214_1 // TypeDefIndex: 26014
{

	// Fields
	public HashSet<uint> autoOpenedSourceIds; // 0x10

	// Methods

	// RVA: 0x486B6A4 Offset: 0x486B6A4 VA: 0x486B6A4
	public void .ctor() { }

	// RVA: 0x486B6AC Offset: 0x486B6AC VA: 0x486B6AC
	internal bool <ExchangeGachaExtraReward>b__3(ExchangedAward x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass217_0 // TypeDefIndex: 26015
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint chestID; // 0x18
	public uint exchangeType; // 0x1C
	public uint couponCnt; // 0x20
	public uint Price; // 0x24
	public bool isRepurchase; // 0x28
	public CSLotteryReq req; // 0x30

	// Methods

	// RVA: 0x486B728 Offset: 0x486B728 VA: 0x486B728
	public void .ctor() { }

	// RVA: 0x486B730 Offset: 0x486B730 VA: 0x486B730
	internal void <MixedPurchase>b__1() { }

	// RVA: 0x486B760 Offset: 0x486B760 VA: 0x486B760
	internal void <MixedPurchase>b__2() { }

	// RVA: 0x486B790 Offset: 0x486B790 VA: 0x486B790
	internal void <MixedPurchase>b__3() { }

	// RVA: 0x486B7C0 Offset: 0x486B7C0 VA: 0x486B7C0
	internal void <MixedPurchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_0 // TypeDefIndex: 26016
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint chestID; // 0x18
	public UIModelGacha.GachaDrawType drawType; // 0x1C
	public bool isRepurchase; // 0x20
	public ELottery.ConsumeType consumeType; // 0x24
	public uint exchangeType; // 0x28
	public CSLotteryReq req; // 0x30

	// Methods

	// RVA: 0x486BDD0 Offset: 0x486BDD0 VA: 0x486BDD0
	public void .ctor() { }

	// RVA: 0x486BDD8 Offset: 0x486BDD8 VA: 0x486BDD8
	internal void <Purchase>b__2() { }

	// RVA: 0x486BE08 Offset: 0x486BE08 VA: 0x486BE08
	internal void <Purchase>b__3() { }

	// RVA: 0x486BE38 Offset: 0x486BE38 VA: 0x486BE38
	internal void <Purchase>b__4() { }

	// RVA: 0x486BE68 Offset: 0x486BE68 VA: 0x486BE68
	internal void <Purchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_1 // TypeDefIndex: 26017
{

	// Fields
	public CSPurchaseLimitedChestReq msgReq; // 0x10
	public UIModelGacha.<>c__DisplayClass219_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x486C480 Offset: 0x486C480 VA: 0x486C480
	public void .ctor() { }

	// RVA: 0x486C488 Offset: 0x486C488 VA: 0x486C488
	internal void <Purchase>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass231_0 // TypeDefIndex: 26018
{

	// Fields
	public uint conditionNum; // 0x10

	// Methods

	// RVA: 0x486CC14 Offset: 0x486CC14 VA: 0x486CC14
	public void .ctor() { }

	// RVA: 0x486CC1C Offset: 0x486CC1C VA: 0x486CC1C
	internal bool <GetExtraRewardDescByCondition>b__0(ExtraRewardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 26019
{

	// Fields
	public uint chestID; // 0x10
	public uint subID; // 0x14

	// Methods

	// RVA: 0x486CC3C Offset: 0x486CC3C VA: 0x486CC3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_1 // TypeDefIndex: 26020
{

	// Fields
	public uint value; // 0x10
	public UIModelGacha.<>c__DisplayClass233_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x486CC44 Offset: 0x486CC44 VA: 0x486CC44
	public void .ctor() { }

	// RVA: 0x486CC4C Offset: 0x486CC4C VA: 0x486CC4C
	internal bool <GetCompletionExtraRewardDescs>b__1(ExtraRewardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 26021
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint chestID; // 0x18
	public CompletionExtraRewardClaim claim; // 0x20

	// Methods

	// RVA: 0x486CCC4 Offset: 0x486CCC4 VA: 0x486CCC4
	public void .ctor() { }

	// RVA: 0x486CCCC Offset: 0x486CCCC VA: 0x486CCCC
	internal void <ClaimCompletionExtraRewards>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass297_0 // TypeDefIndex: 26022
{

	// Fields
	public uint gachaShowItemID; // 0x10

	// Methods

	// RVA: 0x486CF44 Offset: 0x486CF44 VA: 0x486CF44
	public void .ctor() { }

	// RVA: 0x486CF4C Offset: 0x486CF4C VA: 0x486CF4C
	internal bool <GetGachaShowItemInfoByID>b__0(GachaShowItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass299_0 // TypeDefIndex: 26023
{

	// Fields
	public LimitedChestGoods good; // 0x10

	// Methods

	// RVA: 0x486CF70 Offset: 0x486CF70 VA: 0x486CF70
	public void .ctor() { }

	// RVA: 0x486CF78 Offset: 0x486CF78 VA: 0x486CF78
	internal bool <GetCurrentRewardPoolList>b__0(GachaShowItem x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass305_0 // TypeDefIndex: 26024
{

	// Fields
	public uint itemId; // 0x10

	// Methods

	// RVA: 0x486CFA8 Offset: 0x486CFA8 VA: 0x486CFA8
	public void .ctor() { }

	// RVA: 0x486CFB0 Offset: 0x486CFB0 VA: 0x486CFB0
	internal bool <IsItemInGachaShowItemList>b__0(GachaShowItem reward) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass316_0 // TypeDefIndex: 26025
{

	// Fields
	public uint chestID; // 0x10

	// Methods

	// RVA: 0x486CFD4 Offset: 0x486CFD4 VA: 0x486CFD4
	public void .ctor() { }

	// RVA: 0x486CFDC Offset: 0x486CFDC VA: 0x486CFDC
	internal bool <FindGachaIdListIdx>b__0(uint item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass347_0 // TypeDefIndex: 26026
{

	// Fields
	public GachaInfoDataBase gachaInfo; // 0x10

	// Methods

	// RVA: 0x486D008 Offset: 0x486D008 VA: 0x486D008
	public void .ctor() { }

	// RVA: 0x486D010 Offset: 0x486D010 VA: 0x486D010
	internal bool <IsGainFirstSuperPrizeEarly>b__0(ChestLuckyRemindConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass348_0 // TypeDefIndex: 26027
{

	// Fields
	public GachaInfoDataBase gachaInfo; // 0x10

	// Methods

	// RVA: 0x486D060 Offset: 0x486D060 VA: 0x486D060
	public void .ctor() { }

	// RVA: 0x486D068 Offset: 0x486D068 VA: 0x486D068
	internal bool <IsGainFirstPrizeEarly>b__0(ChestLuckyRemindConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass349_0 // TypeDefIndex: 26028
{

	// Fields
	public GachaInfoDataBase gachaInfo; // 0x10

	// Methods

	// RVA: 0x486D0B8 Offset: 0x486D0B8 VA: 0x486D0B8
	public void .ctor() { }

	// RVA: 0x486D0C0 Offset: 0x486D0C0 VA: 0x486D0C0
	internal bool <IsAccumulatedSuperPrizeMonthly>b__0(ChestLuckyRemindConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass350_0 // TypeDefIndex: 26029
{

	// Fields
	public GachaInfoDataBase gachaInfo; // 0x10

	// Methods

	// RVA: 0x486D110 Offset: 0x486D110 VA: 0x486D110
	public void .ctor() { }

	// RVA: 0x486D118 Offset: 0x486D118 VA: 0x486D118
	internal bool <IsMultiplePrizeAtOnce>b__0(ChestLuckyRemindConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 26030
{

	// Fields
	public UIModelGacha <>4__this; // 0x10
	public uint gachaID; // 0x18

	// Methods

	// RVA: 0x486D168 Offset: 0x486D168 VA: 0x486D168
	public void .ctor() { }

	// RVA: 0x486D170 Offset: 0x486D170 VA: 0x486D170
	internal bool <SortHackerStoreShowItem>b__0(LimitedChestGoods good) { }

	// RVA: 0x486D1B8 Offset: 0x486D1B8 VA: 0x486D1B8
	internal bool <SortHackerStoreShowItem>b__1(LimitedChestGoods good) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 26031
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x486D200 Offset: 0x486D200 VA: 0x486D200
	public void .ctor() { }

	// RVA: 0x486D208 Offset: 0x486D208 VA: 0x486D208
	internal bool <GethackerStoreShowItemInfo>b__0(GachaShowItem info) { }
}
