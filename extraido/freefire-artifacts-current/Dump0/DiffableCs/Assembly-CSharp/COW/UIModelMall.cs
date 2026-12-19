// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelMall : UIBaseModel // TypeDefIndex: 26534
{

	// Fields
	private List<StoreDesc> m_StoreItemList; // 0x20
	private Dictionary<uint, List<ExchangeStoreItemDesc>> m_ExchangeStoreItemIdDict; // 0x28
	private Dictionary<uint, ExchangeStoreDesc> m_ExchangeStoreDict; // 0x30
	private List<ExchangeStoreItemDesc> m_ExchangeStoreItemList; // 0x38
	private List<ClanStoreCommodityConfigDesc> m_ClanExchangeStoreConfigList; // 0x40
	private Dictionary<uint, ExchangeStoreDesc> m_ExchangeStoreBoxDict; // 0x48
	public Dictionary<uint, CSGetTreasureBoxPRRes> m_TreasureBoxProbabilityDict; // 0x50
	public Dictionary<uint, CSGetInGameBonusPRRes> m_InGameBonusProbabilityDict; // 0x58
	private List<DiscountStoreDesc> m_StoreDiscountItemList; // 0x60
	private List<VeteranStoreDesc> m_VeteranDiscountStoreItemList; // 0x68
	private List<StarterStoreItemDesc> m_StarterStoreItemList; // 0x70
	private Dictionary<uint, StarterStoreItemDesc> m_DictStoreIdToStoreDesc; // 0x78
	private Dictionary<uint, List<StarterStoreItemDesc>> m_DictSubTypeToStoreDescList; // 0x80
	private Dictionary<uint, string> m_DictNewBieStoreTypeToKey; // 0x88
	private List<RankExchangeDisplayDesc> m_RankExchangeStoreDisplayItemList; // 0x90
	private Dictionary<uint, PVEExchangeStoreDesc> m_PveExchangeStoreItemDic; // 0x98
	private Dictionary<uint, RankExchangeLimitItemDesc> m_RankExchangeStoreCurrentSeasonItemDict; // 0xA0
	private Dictionary<uint, RankExchangeLimitItemDesc> m_RankExchangeStorePreviousSeasonItemDict; // 0xA8
	public Dictionary<int, OtherChannelInfo> OtherChannelInfo; // 0xB0
	private Dictionary<uint, Dictionary<uint, StoreTableDesc>> m_MallTabInfoDict; // 0xB8
	public const uint PropID_StoreItemListUpdate = 2;
	public const uint PropID_PurchaseSuccess = 4;
	public const uint PropID_GetAds = 16;
	public const uint PropID_ExchangeStoreItemListUpdate = 32;
	public const uint PropID_ExchangePurchaseSuccess = 64;
	public const uint PropID_TreasureBoxProbability_Update = 128;
	public const uint PropID_DiscountStoreItemListUpdate = 256;
	public const uint PropID_DiscountItemPurchaseSuccess = 512;
	public const uint PropID_TreasureBoxOpenSuccess = 4096;
	public const uint PropID_TreasureBoxOpenFailed = 8192;
	public const uint PropID_BundleOpenFailed = 16384;
	public const uint PropID_BundleOpenSuccess = 32768;
	public const uint PropID_PickOptionBundleSuccess = 65536;
	public const uint PropID_InGameBonusProbabilityUpdate = 131072;
	public const uint PropID_TreasureBoxOpenWithAnimation = 262144;
	public const uint PropID_StoreMultipleStuffOK = 524288;
	public const uint PropID_UnlockVeteranStoreDiscount = 1048576;
	public const uint PropID_StarterStoreItemListUpdate = 2097152;
	public const uint PropID_StarterStoreItemPurchaseSuccess = 4194304;
	public const uint PropID_CheckOwnedBeforeSendGift = 8388608;
	public const uint PropID_PrimeStoreItemPurchaseSuccess = 16777216;
	public const uint PropID_PrimeStoreItemListUpdate = 33554432;
	private float m_LastUpdateStoreResTime; // 0xC0
	private float m_LastUpdateDiscountResTime; // 0xC4
	private float m_LastUpdatePrimeStoreResTime; // 0xC8
	private float m_LastUpdateExchangeResTime; // 0xCC
	private float m_LastUpdateStarterResTime; // 0xD0
	private float m_LastUpdateStoreResStuffTime; // 0xD4
	private float m_LastUpdateFirstPayBonusInfoTime; // 0xD8
	private float m_LastUpdateCheckOwnedBeforeSendGiftTime; // 0xDC
	private bool m_RequestStoreResIsCD; // 0xE0
	private float m_GetStoreResCoolDown; // 0xE4
	private float m_GetFirstPayBonusInfoCoolDown; // 0xE8
	private float m_GetCheckOwnedBeforeSendGiftCoolDown; // 0xEC
	private bool m_IsNewbieOfferStoreOpen; // 0xF0
	public bool m_ActiveRefreshStoreRes; // 0xF1
	private const string m_MallItemAnimPrefix = "MALLITEM_FULLSCREEN_ANIM";
	private const string m_HASAUTODOWNLOADITEM = "HASAUTODOWNLOADITEM";
	private bool m_IsSendGiftRepeatRequesting; // 0xF2
	private UIModelInventory m_ModelInventory; // 0xF8
	private UIModelAvatarProfile m_ModelAvatarPorfile; // 0x100
	private UIModelAvatar m_ModelAvatar; // 0x108
	private UIModelStoreBox m_ModelStoreBox; // 0x110
	public Dictionary<uint, List<UIModelMall.ClanExchangeData>> CommodityGroup2ItemList; // 0x118
	public Dictionary<uint, uint> CommodityId2CommodityGroupId; // 0x120
	private Dictionary<uint, UIModelMall.CompareData> m_CompareDataDict; // 0x128
	private Dictionary<uint, MallV2TabData> m_dicTabCfg; // 0x130
	private Dictionary<uint, MallV2SecondTabData> m_dicSecondTabCfg; // 0x138
	private Dictionary<uint, List<uint>> m_dicFirstTabData; // 0x140
	private Dictionary<uint, List<StoreDesc>> m_dicSecondTabData; // 0x148
	private Dictionary<uint, List<StoreDesc>> m_MixCoinWeaponStores; // 0x150
	private Dictionary<uint, List<StoreDesc>> m_MixGemWeaponStores; // 0x158
	private List<uint> m_sortFirstTabList; // 0x160
	public const uint Magic_Cube_Item = 271583663;
	private const uint Magic_Cube_Debris_Item = 284641982;
	public const uint Clan_Exchange_Item = 277063556;
	private const uint NEW_BIE_OFFER_SUBTYPE_NORMAL_ITEM = 1;

	// Properties
	public uint ClanExchangeStoreTokenID { get; }
	public List<StoreDesc> StoreItemList { get; }
	public Dictionary<uint, List<ExchangeStoreItemDesc>> ExchangeStoreItemDict { get; }
	public Dictionary<uint, ExchangeStoreDesc> ExchangeStoreDict { get; }
	public List<ExchangeStoreItemDesc> ExchangeStoreItemList { get; }
	public List<ClanStoreCommodityConfigDesc> ClanExchangeStoreConfigList { get; }
	public List<DiscountStoreDesc> StoreDiscountItemList { get; }
	public List<VeteranStoreDesc> VeteranDiscountStoreItemList { get; }
	public List<StarterStoreItemDesc> StarterStoreItemList { get; }
	public Dictionary<uint, StarterStoreItemDesc> DictStoreIdToStoreDesc { get; }
	public Dictionary<uint, string> DictNewBieStoreTypeToKey { get; }
	public Dictionary<uint, RankExchangeLimitItemDesc> RankExchangeStoreCurrentSeasonItemDict { get; }
	public Dictionary<uint, RankExchangeLimitItemDesc> RankExchangeStorePreviousSeasonItemDict { get; }
	public bool IsNewbieOfferStoreOpen { get; set; }
	public bool IsSendGiftRepeatRequesting { get; }
	private UIModelInventory ModelInventory { get; }
	private UIModelAvatarProfile ModelAvatarProfile { get; }
	private UIModelAvatar ModelAvatar { get; }
	private UIModelStoreBox ModelStoreBox { get; }
	public Dictionary<uint, List<uint>> FirstTabDataDic { get; }
	public Dictionary<uint, List<StoreDesc>> SecondTabDataDic { get; }
	public Dictionary<uint, MallV2TabData> FirstTabCfgDic { get; }
	public Dictionary<uint, MallV2SecondTabData> SecondTabCfgDic { get; }
	public List<uint> SortFirstTabList { get; }
	public Dictionary<uint, List<StoreDesc>> MixCoinWeaponStores { get; }
	public Dictionary<uint, List<StoreDesc>> MixGemWeaponStores { get; }

	// Methods

	// RVA: 0x4A53E84 Offset: 0x4A53E84 VA: 0x4A53E84
	public uint get_ClanExchangeStoreTokenID() { }

	// RVA: 0x4A53F44 Offset: 0x4A53F44 VA: 0x4A53F44 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4A53FA4 Offset: 0x4A53FA4 VA: 0x4A53FA4
	public List<StoreDesc> get_StoreItemList() { }

	// RVA: 0x4A54004 Offset: 0x4A54004 VA: 0x4A54004
	public Dictionary<uint, List<ExchangeStoreItemDesc>> get_ExchangeStoreItemDict() { }

	// RVA: 0x4A54064 Offset: 0x4A54064 VA: 0x4A54064
	public Dictionary<uint, ExchangeStoreDesc> get_ExchangeStoreDict() { }

	// RVA: 0x4A540C4 Offset: 0x4A540C4 VA: 0x4A540C4
	public List<ExchangeStoreItemDesc> get_ExchangeStoreItemList() { }

	// RVA: 0x4A54124 Offset: 0x4A54124 VA: 0x4A54124
	public List<ClanStoreCommodityConfigDesc> get_ClanExchangeStoreConfigList() { }

	// RVA: 0x4A54184 Offset: 0x4A54184 VA: 0x4A54184
	public List<DiscountStoreDesc> get_StoreDiscountItemList() { }

	// RVA: 0x4A541DC Offset: 0x4A541DC VA: 0x4A541DC
	public List<VeteranStoreDesc> get_VeteranDiscountStoreItemList() { }

	// RVA: 0x4A54234 Offset: 0x4A54234 VA: 0x4A54234
	public List<StarterStoreItemDesc> get_StarterStoreItemList() { }

	// RVA: 0x4A54294 Offset: 0x4A54294 VA: 0x4A54294
	public Dictionary<uint, StarterStoreItemDesc> get_DictStoreIdToStoreDesc() { }

	// RVA: 0x4A542F4 Offset: 0x4A542F4 VA: 0x4A542F4
	public Dictionary<uint, string> get_DictNewBieStoreTypeToKey() { }

	// RVA: 0x4A54354 Offset: 0x4A54354 VA: 0x4A54354
	public RankExchangeDisplayDesc GetRankExchangeStoreDisplayItem() { }

	// RVA: 0x4A54410 Offset: 0x4A54410 VA: 0x4A54410
	public Dictionary<uint, RankExchangeLimitItemDesc> get_RankExchangeStoreCurrentSeasonItemDict() { }

	// RVA: 0x4A54470 Offset: 0x4A54470 VA: 0x4A54470
	public Dictionary<uint, RankExchangeLimitItemDesc> get_RankExchangeStorePreviousSeasonItemDict() { }

	// RVA: 0x4A544D0 Offset: 0x4A544D0 VA: 0x4A544D0
	public bool get_IsNewbieOfferStoreOpen() { }

	// RVA: 0x4A54530 Offset: 0x4A54530 VA: 0x4A54530
	public void set_IsNewbieOfferStoreOpen(bool value) { }

	// RVA: 0x4A54598 Offset: 0x4A54598 VA: 0x4A54598
	public bool get_IsSendGiftRepeatRequesting() { }

	// RVA: 0x4A545F8 Offset: 0x4A545F8 VA: 0x4A545F8
	private UIModelInventory get_ModelInventory() { }

	// RVA: 0x4A546C4 Offset: 0x4A546C4 VA: 0x4A546C4
	private UIModelAvatarProfile get_ModelAvatarProfile() { }

	// RVA: 0x4A54790 Offset: 0x4A54790 VA: 0x4A54790
	private UIModelAvatar get_ModelAvatar() { }

	// RVA: 0x4A54864 Offset: 0x4A54864 VA: 0x4A54864
	private UIModelStoreBox get_ModelStoreBox() { }

	// RVA: 0x4A54930 Offset: 0x4A54930 VA: 0x4A54930
	public void GetStoreMultipleStuff(LoadingType loadingType = 0, uint httpOption = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, bool isStarter = false, bool sendImmediately = false) { }

	// RVA: 0x4A54DA0 Offset: 0x4A54DA0 VA: 0x4A54DA0
	public void GetStoreRes(bool refreshByItemInfoWrong = false, LoadingType loadingType = 0, uint httpOption = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, bool sendImmediately = false) { }

	// RVA: 0x4A55130 Offset: 0x4A55130 VA: 0x4A55130
	public void UnlockVeteranStoreDiscount() { }

	// RVA: 0x4A5531C Offset: 0x4A5531C VA: 0x4A5531C
	private void OnGetStoreRes(CSGetStoreRes storeRes, bool refreshByItemInfoWrong = false) { }

	// RVA: 0x4A55A90 Offset: 0x4A55A90 VA: 0x4A55A90
	public uint GetBRRankLimit(ExchangeStoreItemDesc desc) { }

	// RVA: 0x4A55C88 Offset: 0x4A55C88 VA: 0x4A55C88
	public uint GetCSRankLimit(ExchangeStoreItemDesc desc) { }

	// RVA: 0x4A55E80 Offset: 0x4A55E80 VA: 0x4A55E80
	public void GetDiscountStoreDesc(bool force = false, uint option = 0, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A5614C Offset: 0x4A5614C VA: 0x4A5614C
	public void GetPrimeStoreDesc(bool force = false, uint option = 0, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A564C0 Offset: 0x4A564C0 VA: 0x4A564C0
	public void PurchaseDiscountItem(uint storeID, bool isFreeItem = false, EInventory.CurrencyType currencyType = 1, uint count = 1, uint voucherID = 0) { }

	// RVA: 0x4A56E3C Offset: 0x4A56E3C VA: 0x4A56E3C
	public void PurchaseVeteranDiscountItem(uint PoolID, uint discount, EInventory.CurrencyType currencyType = 1, uint count = 1, uint voucherID = 0) { }

	// RVA: 0x4A57344 Offset: 0x4A57344 VA: 0x4A57344
	private void UpdateMallTipsNum() { }

	// RVA: 0x4A573E4 Offset: 0x4A573E4 VA: 0x4A573E4
	private int NormalMallTipsNum() { }

	// RVA: 0x4A5748C Offset: 0x4A5748C VA: 0x4A5748C
	private int DiscountMallTipsNum() { }

	// RVA: 0x4A57534 Offset: 0x4A57534 VA: 0x4A57534
	private int DiscountMallFreeItemTipsNum() { }

	// RVA: 0x4A575DC Offset: 0x4A575DC VA: 0x4A575DC
	public int DiscountMallUnClaimFreeItemNum() { }

	// RVA: 0x4A577CC Offset: 0x4A577CC VA: 0x4A577CC
	public void ProcessDiscountStoreDesc(CSGetDiscountStoreDescRes res) { }

	// RVA: 0x4A58154 Offset: 0x4A58154 VA: 0x4A58154
	public void ProcessVeteranDiscountStoreDesc(CSGetVeteranStoreDescRes res) { }

	// RVA: 0x4A58450 Offset: 0x4A58450 VA: 0x4A58450
	private void ResetRefreshStoreItemColdData() { }

	// RVA: 0x4A58500 Offset: 0x4A58500 VA: 0x4A58500
	public void SaveData() { }

	// RVA: 0x4A588D0 Offset: 0x4A588D0 VA: 0x4A588D0
	public void LoadData() { }

	// RVA: 0x4A589DC Offset: 0x4A589DC VA: 0x4A589DC Slot: 12
	protected override void OnSceneChange(object[] data) { }

	// RVA: 0x4A58C20 Offset: 0x4A58C20 VA: 0x4A58C20
	public void RequestProbability(uint itemId, Action callback) { }

	// RVA: 0x4A58DC0 Offset: 0x4A58DC0 VA: 0x4A58DC0
	public void RequestTreasureBoxProbability(uint id, Action next) { }

	// RVA: 0x4A590EC Offset: 0x4A590EC VA: 0x4A590EC
	public void RequestInGameBonusProbability(uint Id, Action next) { }

	// RVA: 0x4A5953C Offset: 0x4A5953C VA: 0x4A5953C
	private void ClearTreasureBoxProbabilityCache() { }

	// RVA: 0x4A595C4 Offset: 0x4A595C4 VA: 0x4A595C4
	public List<uint> GetOverrideTypeList(string overrideType) { }

	// RVA: 0x4A5980C Offset: 0x4A5980C VA: 0x4A5980C
	public List<ExchangeStoreItemDesc> GetMallStoreItemList(uint storeID, uint currencyID, MallType storeType, uint tab) { }

	// RVA: 0x4A59BDC Offset: 0x4A59BDC VA: 0x4A59BDC
	public int SortExchangeStorePreviousSeasonRankItem(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x4A59D80 Offset: 0x4A59D80 VA: 0x4A59D80
	public int SortExchangeStoreCurrentSeasonRankItem(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x4A59F40 Offset: 0x4A59F40 VA: 0x4A59F40
	public void GetExchangeStoreRes(bool force = false, bool refreshByItemInfoWrong = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1) { }

	// RVA: 0x4A5A2C8 Offset: 0x4A5A2C8 VA: 0x4A5A2C8
	private void ProcessExchangeStore(CSGetExchangeStoreRes res, bool refreshByItemInfoWrong) { }

	// RVA: 0x4A5B5D4 Offset: 0x4A5B5D4 VA: 0x4A5B5D4
	public void ProcessRankExchangeStoreSeasonItemRankMapping() { }

	// RVA: 0x4A5BA30 Offset: 0x4A5BA30 VA: 0x4A5BA30
	public ExchangeStoreDesc GetExchangeDescByBoxId(uint boxId) { }

	// RVA: 0x4A5BAF4 Offset: 0x4A5BAF4 VA: 0x4A5BAF4
	public ExchangeStoreItemDesc GetExchangeItemDescBySotreId(uint storeId) { }

	// RVA: 0x4A5AA54 Offset: 0x4A5AA54 VA: 0x4A5AA54
	private void UpdateExchangeStore(ExchangeStore exchangeStore) { }

	// RVA: 0x4A56A28 Offset: 0x4A56A28 VA: 0x4A56A28
	public bool CheckHasEnoughCurrency(EInventory.CurrencyType currencyType, uint totalPrice) { }

	// RVA: 0x4A5BC90 Offset: 0x4A5BC90 VA: 0x4A5BC90
	private static void AddAutoOpenedCurrency(EInventory.AwardType awardType, uint awardNum, ref long coinNum, ref long gemNum) { }

	// RVA: 0x4A5BD4C Offset: 0x4A5BD4C VA: 0x4A5BD4C
	private static List<ExchangedAward> GetAutoOpenRewards(ExchangeChangeData data) { }

	// RVA: 0x4A5C49C Offset: 0x4A5C49C VA: 0x4A5C49C
	private bool TrySetGachaStyleAutoOpenCfg(uint itemId, uint itemNum, uint itemTime, ExchangeChangeData data, out RewardWndCfg cfg, Action closeAction) { }

	[IDTag(1)]
	// RVA: 0x4A5C734 Offset: 0x4A5C734 VA: 0x4A5C734
	public void Purchase(uint itemId, uint itemCount = 1, EInventory.CurrencyType currencyType = 1, uint voucherID = 0, bool isOffer = true, bool isItemId = true, bool isQuickPurchase = false, bool isIgnoreShowPurchaseReward = false, int targetPlanIndex = -1, uint targetSlot = 0) { }

	[IDTag(0)]
	// RVA: 0x4A5CC1C Offset: 0x4A5CC1C VA: 0x4A5CC1C
	public void Purchase(StoreDesc storeDesc, uint count = 1, EInventory.CurrencyType currencyType = 1, uint voucherID = 0, bool isOffer = true, bool isQuickPurchase = false, bool isIgnoreShowPurchaseReward = false, int targetPlanIndex = -1, uint targetSlot = 0, Action<CSPurchaseReq> initReq) { }

	// RVA: 0x4A5D594 Offset: 0x4A5D594 VA: 0x4A5D594
	public void Exchange(ExchangeStoreItemDesc exchangeStoreItem, uint count = 1, uint entryFrom = 1) { }

	// RVA: 0x4A5DACC Offset: 0x4A5DACC VA: 0x4A5DACC
	public void RequestPurchaseClanPrivilege() { }

	// RVA: 0x4A5DD90 Offset: 0x4A5DD90 VA: 0x4A5DD90
	public void ShowPurchaseReward(uint itemId, List<BaseItemInfo> awardlist, uint count, int targetPlanIndex = -1, uint targetSlot = 0, Action closeAction) { }

	// RVA: 0x4A5E258 Offset: 0x4A5E258 VA: 0x4A5E258
	public void RefreshStoreRes() { }

	// RVA: 0x4A5E2D8 Offset: 0x4A5E2D8 VA: 0x4A5E2D8
	public void RefreshExchangeStoreRes() { }

	// RVA: 0x4A5E34C Offset: 0x4A5E34C VA: 0x4A5E34C
	public void RefreshDiscountStoreRes() { }

	// RVA: 0x4A5C85C Offset: 0x4A5C85C VA: 0x4A5C85C
	public StoreDesc FindStoreItemDescById(uint id, uint awardTime = 0, bool ignoreAwardTime = false) { }

	// RVA: 0x4A5CA64 Offset: 0x4A5CA64 VA: 0x4A5CA64
	public StoreDesc FindStoreItemDescByStoreId(uint storeId) { }

	// RVA: 0x4A5E3C4 Offset: 0x4A5E3C4 VA: 0x4A5E3C4
	public ExchangeStoreItemDesc FindExchagneItemDescByCommodityID(uint commodityId) { }

	// RVA: 0x4A5E574 Offset: 0x4A5E574 VA: 0x4A5E574
	public DiscountStoreDesc FindDiscountItemDescById(uint id) { }

	// RVA: 0x4A5E72C Offset: 0x4A5E72C VA: 0x4A5E72C
	public bool IsSameAndCanPurchaseDiscountItem(uint id, uint storeId) { }

	// RVA: 0x4A56870 Offset: 0x4A56870 VA: 0x4A56870
	public DiscountStoreDesc FindDiscountItemDescByStoreId(uint id) { }

	// RVA: 0x4A5E800 Offset: 0x4A5E800 VA: 0x4A5E800
	public VeteranStoreDesc FindVeteranItemDescByAwardId(uint id) { }

	// RVA: 0x4A5718C Offset: 0x4A5718C VA: 0x4A5718C
	public VeteranStoreDesc FindVeteranItemDescByPoolId(uint id) { }

	// RVA: 0x4A5E9B8 Offset: 0x4A5E9B8 VA: 0x4A5E9B8
	public bool CheckIsPreItemOwnedAndNotExpired(StoreDesc itemDesc, ulong curTime) { }

	// RVA: 0x4A5EA6C Offset: 0x4A5EA6C VA: 0x4A5EA6C
	public bool CheckIsOwnedAndNotExpired(uint itemID, ulong curTime) { }

	[IDTag(0)]
	// RVA: 0x4A5EC84 Offset: 0x4A5EC84 VA: 0x4A5EC84
	public bool CheckIsUniqueAndOwned(uint id) { }

	[IDTag(1)]
	// RVA: 0x4A5EE4C Offset: 0x4A5EE4C VA: 0x4A5EE4C
	public bool CheckIsUniqueAndOwned(CSSharedItemData itemData) { }

	[IDTag(0)]
	// RVA: 0x4A5EEF8 Offset: 0x4A5EEF8 VA: 0x4A5EEF8
	public bool ItemCanPurchase(StoreDesc storeDesc) { }

	// RVA: 0x4A5F030 Offset: 0x4A5F030 VA: 0x4A5F030
	public uint GetItemLimitedPurchaseTime(ExchangeStoreItemDesc exchangeItemDesc) { }

	// RVA: 0x4A5F404 Offset: 0x4A5F404 VA: 0x4A5F404
	public uint GetPrimeItemLimitedPurchaseTimes(PrimeStoreItemDesc primeItemDesc) { }

	// RVA: 0x4A5AFB0 Offset: 0x4A5AFB0 VA: 0x4A5AFB0
	private void HandleClanExchangeStoreConfigList() { }

	// RVA: 0x4A5F510 Offset: 0x4A5F510 VA: 0x4A5F510
	public ExchangeStoreItemDesc FindExchagneItemDescByCommodityGroupId(uint groupId) { }

	[IDTag(1)]
	// RVA: 0x4A5F930 Offset: 0x4A5F930 VA: 0x4A5F930
	public bool ItemCanPurchase(ExchangeStoreItemDesc exchangeItemDesc) { }

	// RVA: 0x4A5EFB4 Offset: 0x4A5EFB4 VA: 0x4A5EFB4
	public bool CheckItemCanPurchase(uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x4A5FA04 Offset: 0x4A5FA04 VA: 0x4A5FA04
	public bool ReachItemLimitedCount(uint id) { }

	// RVA: 0x4A5FB00 Offset: 0x4A5FB00 VA: 0x4A5FB00
	private static bool IsBonusCardItem(uint itemId) { }

	[IDTag(0)]
	// RVA: 0x4A5FBF0 Offset: 0x4A5FBF0 VA: 0x4A5FBF0
	public static List<BaseItemInfo> AssembleAwardList(List<Item> add_list, List<Item> del_list, uint[] lengendClothesIDList, List<ItemTagInfo> launchTagInfoList, bool allowBPCardDisplay = false) { }

	[IDTag(1)]
	// RVA: 0x4A6000C Offset: 0x4A6000C VA: 0x4A6000C
	public static List<BaseItemInfo> AssembleAwardList(List<BaseItemInfo> add_list, List<BaseItemInfo> del_list) { }

	// RVA: 0x4A60374 Offset: 0x4A60374 VA: 0x4A60374
	public void OpenGrate(uint item_id, uint count = 1, bool iscrate = false, UICommonRewardWndController.WndStyleEnum wndStyle = 0, bool isNeedPlayAnimation = false, bool showBoxTag = true, Action closeAction) { }

	// RVA: 0x4A6060C Offset: 0x4A6060C VA: 0x4A6060C
	public void OpenTreasureBoxes(UICommonRewardWndController.WndStyleEnum wndStyle = 0) { }

	// RVA: 0x4A60888 Offset: 0x4A60888 VA: 0x4A60888
	public void GetItemNeedDownLoad() { }

	// RVA: 0x4A61168 Offset: 0x4A61168 VA: 0x4A61168
	public void OpenOptionalBundle(uint itemId, uint autoOpenNum = 0) { }

	// RVA: 0x4A61240 Offset: 0x4A61240 VA: 0x4A61240
	public bool CheckOptionalBundleHasRepeatedOpen(uint itemID) { }

	// RVA: 0x4A61950 Offset: 0x4A61950 VA: 0x4A61950
	private void OpenOptionalBundleChooseNumWnd(Item item) { }

	// RVA: 0x4A6149C Offset: 0x4A6149C VA: 0x4A6149C
	private void ShowOptionalBundleView(uint item_id, uint count = 1) { }

	// RVA: 0x4A61D64 Offset: 0x4A61D64 VA: 0x4A61D64
	public void PickOptionalBundle(uint item_id, List<uint> openOptionalBundleRequestList, UICommonRewardWndController.WndStyleEnum wndStyle = 0) { }

	// RVA: 0x4A6204C Offset: 0x4A6204C VA: 0x4A6204C
	public void OpenBundle(uint item_id, UICommonRewardWndController.WndStyleEnum wndStyle = 0) { }

	// RVA: 0x4A62508 Offset: 0x4A62508 VA: 0x4A62508
	public void OpenBundleBatch(List<uint> bundleIDList, UICommonRewardWndController.WndStyleEnum wndStyle = 0, bool showBundleTag = true, Action closeAction) { }

	// RVA: 0x4A62C14 Offset: 0x4A62C14 VA: 0x4A62C14
	public bool IsOtherChannelItem(StoreDesc desc) { }

	// RVA: 0x4A62CA0 Offset: 0x4A62CA0 VA: 0x4A62CA0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4A62D18 Offset: 0x4A62D18 VA: 0x4A62D18
	private void ResetData() { }

	// RVA: 0x4A62E90 Offset: 0x4A62E90 VA: 0x4A62E90
	public FullscreenCgDesc GetFullScreenAnimdata(uint id) { }

	// RVA: 0x4A5D338 Offset: 0x4A5D338 VA: 0x4A5D338
	private ulong GetRoomIDByItemList(List<uint> IDList) { }

	// RVA: 0x4A62948 Offset: 0x4A62948 VA: 0x4A62948
	private ulong GetRoomIDByItemListNoLimit(uint[] IDList) { }

	// RVA: 0x4A630D0 Offset: 0x4A630D0 VA: 0x4A630D0
	private bool IsBuyRoomCard(uint itemID) { }

	// RVA: 0x4A63220 Offset: 0x4A63220 VA: 0x4A63220
	private UIModelMall.CompareData ConstructCompareData(uint storeID, uint itemID, bool needCheckBundle = false, bool needCheckBox = false, bool checkCanEquipCloth = false) { }

	// RVA: 0x4A638C0 Offset: 0x4A638C0 VA: 0x4A638C0
	public void SortExchangeStoreDataList(List<ExchangeStoreItemDesc> dataList) { }

	// RVA: 0x4A639D0 Offset: 0x4A639D0 VA: 0x4A639D0
	private int SortExchangeStoreItem(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x4A63B84 Offset: 0x4A63B84 VA: 0x4A63B84
	private int SortStoreItem(UIModelMall.CompareData x, UIModelMall.CompareData y, uint sortIDx, uint sortIDy, bool canPurchasex, bool canPurchasey, uint xItemID, uint yItemID, bool checkBundleOwned, bool checkBoxOwned, bool checkEquipCloth) { }

	// RVA: 0x4A61B4C Offset: 0x4A61B4C VA: 0x4A61B4C
	public static List<CommonRewardItemInfo> FixPetRewardLevel(List<CommonRewardItemInfo> list) { }

	// RVA: 0x4A63E44 Offset: 0x4A63E44 VA: 0x4A63E44
	private void FixTreasureBoxRewardLevel(uint treasureboxID, List<CommonRewardItemInfo> list) { }

	// RVA: 0x4A64154 Offset: 0x4A64154 VA: 0x4A64154
	public bool CheckItemAndBundleOrBoxOwned(uint itemID) { }

	// RVA: 0x4A643A8 Offset: 0x4A643A8 VA: 0x4A643A8
	public bool CheckOptionalBundleOwned(CSSharedItemData itemData) { }

	// RVA: 0x4A63504 Offset: 0x4A63504 VA: 0x4A63504
	public bool BoxContainsItemAllOwnerByItemData(CSSharedItemData itemData, bool ignoreNoUnique = false) { }

	// RVA: 0x4A64684 Offset: 0x4A64684 VA: 0x4A64684
	public bool BoxContainsItemAllOwned(uint itemID, bool ignoreNoUnique = false) { }

	[IDTag(1)]
	// RVA: 0x4A64748 Offset: 0x4A64748 VA: 0x4A64748
	public bool CheckBundleOwned(uint itemID) { }

	[IDTag(0)]
	// RVA: 0x4A63454 Offset: 0x4A63454 VA: 0x4A63454
	public bool CheckBundleOwned(CSSharedItemData itemData) { }

	// RVA: 0x4A64A14 Offset: 0x4A64A14 VA: 0x4A64A14
	public uint GetRealGemPrice(StoreDesc storeDesc) { }

	// RVA: 0x4A647F8 Offset: 0x4A647F8 VA: 0x4A647F8
	public bool BundleContainsItemAllOwned(CSSharedItemData itemData) { }

	// RVA: 0x4A5ED14 Offset: 0x4A5ED14 VA: 0x4A5ED14
	public bool CheckIsInvisbleSkill(uint itemid) { }

	// RVA: 0x4A5EB24 Offset: 0x4A5EB24 VA: 0x4A5EB24
	public bool CheckIsInvisbleSkillAndNotExpried(uint itemid, ulong curTime) { }

	// RVA: 0x4A64A9C Offset: 0x4A64A9C VA: 0x4A64A9C
	public bool CheckIsHasAvatarSkillIncludeChip(uint avatarId) { }

	// RVA: 0x4A6442C Offset: 0x4A6442C VA: 0x4A6442C
	public bool OptionalBundleContainsItemAllOwned(uint id) { }

	// RVA: 0x4A64BC4 Offset: 0x4A64BC4 VA: 0x4A64BC4
	public int GetDiscountItemPrice(uint price, float discountValue) { }

	// RVA: 0x4A64D34 Offset: 0x4A64D34 VA: 0x4A64D34
	public FullScreenAnimParams CreateFullScreenAnimParams(FullscreenCgDesc animData) { }

	// RVA: 0x4A64EC8 Offset: 0x4A64EC8 VA: 0x4A64EC8
	public bool IsShowDiscountTag(StoreDesc desc) { }

	[IDTag(0)]
	// RVA: 0x4A5D20C Offset: 0x4A5D20C VA: 0x4A5D20C
	public bool IsDiscountItem(StoreDesc desc) { }

	// RVA: 0x4A64FD4 Offset: 0x4A64FD4 VA: 0x4A64FD4
	public void ProcessStarterStoreDesc(CSGetStarterStoreDescRes res) { }

	// RVA: 0x4A65544 Offset: 0x4A65544 VA: 0x4A65544
	public List<StarterStoreItemDesc> GetStarterStoreItemDescListBySubType(ENewBieOfferSubType subType) { }

	// RVA: 0x4A65608 Offset: 0x4A65608 VA: 0x4A65608
	public void PurchaseStarterStoreItem(uint storeID, EInventory.CurrencyType currencyType = 1, uint count = 1, uint voucherID = 0, Action closeAction) { }

	// RVA: 0x4A65908 Offset: 0x4A65908 VA: 0x4A65908
	public void BuyPrimeStoreItem(PrimeStoreItemDesc primeItemDesc, uint count, uint voucherid) { }

	// RVA: 0x4A65C18 Offset: 0x4A65C18 VA: 0x4A65C18
	public void RefreshStarterStoreRes() { }

	// RVA: 0x4A65C90 Offset: 0x4A65C90 VA: 0x4A65C90
	public void GetStarterStoreDesc(bool force = false, uint option = 0, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4A65FDC Offset: 0x4A65FDC VA: 0x4A65FDC
	public void RequestCheckOwnedBeforeSendGift(ulong[] friendsList, uint commodity_id, bool isPrime) { }

	// RVA: 0x4A66258 Offset: 0x4A66258 VA: 0x4A66258 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4A6644C Offset: 0x4A6644C VA: 0x4A6644C
	public Dictionary<uint, List<uint>> get_FirstTabDataDic() { }

	// RVA: 0x4A664AC Offset: 0x4A664AC VA: 0x4A664AC
	public Dictionary<uint, List<StoreDesc>> get_SecondTabDataDic() { }

	// RVA: 0x4A6650C Offset: 0x4A6650C VA: 0x4A6650C
	public Dictionary<uint, MallV2TabData> get_FirstTabCfgDic() { }

	// RVA: 0x4A66564 Offset: 0x4A66564 VA: 0x4A66564
	public Dictionary<uint, MallV2SecondTabData> get_SecondTabCfgDic() { }

	// RVA: 0x4A665BC Offset: 0x4A665BC VA: 0x4A665BC
	public List<uint> get_SortFirstTabList() { }

	// RVA: 0x4A6661C Offset: 0x4A6661C VA: 0x4A6661C
	public Dictionary<uint, List<StoreDesc>> get_MixCoinWeaponStores() { }

	// RVA: 0x4A6667C Offset: 0x4A6667C VA: 0x4A6667C
	public Dictionary<uint, List<StoreDesc>> get_MixGemWeaponStores() { }

	// RVA: 0x4A666DC Offset: 0x4A666DC VA: 0x4A666DC
	public List<uint> GetSecondTabListByTabId(uint tabId) { }

	// RVA: 0x4A667A0 Offset: 0x4A667A0 VA: 0x4A667A0
	public List<uint> GetSecondExchangeTabList() { }

	// RVA: 0x4A662D0 Offset: 0x4A662D0 VA: 0x4A662D0
	private void InitTabCfg() { }

	// RVA: 0x4A587CC Offset: 0x4A587CC VA: 0x4A587CC
	private void ClearStoreCacheDataV2() { }

	// RVA: 0x4A66D00 Offset: 0x4A66D00 VA: 0x4A66D00
	private void UpdateItemsDictV2(StoreDesc item, CSSharedItemData itData, ref List<uint> unKnowTypeItemIDList) { }

	// RVA: 0x4A677A0 Offset: 0x4A677A0 VA: 0x4A677A0
	private void AddItemToDictV2(uint mallSubType, StoreDesc item, ref List<uint> unKnowTypeItemIDList) { }

	// RVA: 0x4A67BF0 Offset: 0x4A67BF0 VA: 0x4A67BF0
	public bool IsAutoSelectTab(uint secondTabId) { }

	// RVA: 0x4A67CB4 Offset: 0x4A67CB4 VA: 0x4A67CB4
	public uint GetFirstTabIdBySecondTab(uint secondTabId) { }

	// RVA: 0x4A67D84 Offset: 0x4A67D84 VA: 0x4A67D84
	public uint GetMallTypeByFirstTab(uint firstTabId) { }

	[IDTag(1)]
	// RVA: 0x4A67E54 Offset: 0x4A67E54 VA: 0x4A67E54
	public bool IsDiscountItem(ref uint itemId) { }

	// RVA: 0x4A68000 Offset: 0x4A68000 VA: 0x4A68000
	public uint GetExchangeTabIdByItemId(ref uint itemId) { }

	// RVA: 0x4A6825C Offset: 0x4A6825C VA: 0x4A6825C
	public uint GetSecondTabIdByItemId(ref uint itemId) { }

	[IDTag(0)]
	// RVA: 0x4A683A4 Offset: 0x4A683A4 VA: 0x4A683A4
	public StoreDesc FindStoreItemDescByStoreOrItemId(ref uint id) { }

	[IDTag(1)]
	// RVA: 0x4A68574 Offset: 0x4A68574 VA: 0x4A68574
	public StoreDesc FindStoreItemDescByStoreOrItemId(uint secondTabId, ref uint id) { }

	[IDTag(0)]
	// RVA: 0x4A68090 Offset: 0x4A68090 VA: 0x4A68090
	public ExchangeStoreItemDesc FindExchagneItemDescByStoreOrItemId(ref uint id) { }

	[IDTag(1)]
	// RVA: 0x4A6877C Offset: 0x4A6877C VA: 0x4A6877C
	public ExchangeStoreItemDesc FindExchagneItemDescByStoreOrItemId(uint currencyId, ref uint id) { }

	// RVA: 0x4A66E70 Offset: 0x4A66E70 VA: 0x4A66E70
	public UINavigationUtil.UINavigationMallV2SubTabType GetSecondTabByItem(CSSharedItemData itemData) { }

	// RVA: 0x4A55398 Offset: 0x4A55398 VA: 0x4A55398
	private void OnGetStoreResV2(CSGetStoreRes storeRes, bool refreshByItemInfoWrong = false) { }

	// RVA: 0x4A6935C Offset: 0x4A6935C VA: 0x4A6935C
	public bool CheckIsItemCanPurchase(uint itemId, uint limited_purchase_times, uint purchase_times) { }

	// RVA: 0x4A69458 Offset: 0x4A69458 VA: 0x4A69458
	public bool CheckIsWeaponItemCanPurchase(uint itemId) { }

	// RVA: 0x4A69570 Offset: 0x4A69570 VA: 0x4A69570
	public bool TryGetMixWeapinList(uint storeId, out List<StoreDesc> storeDescs) { }

	// RVA: 0x4A68980 Offset: 0x4A68980 VA: 0x4A68980
	private void MergeWeaponStoreItem() { }

	// RVA: 0x4A698D4 Offset: 0x4A698D4 VA: 0x4A698D4
	private int SortByAwardTime(StoreDesc x, StoreDesc y) { }

	// RVA: 0x4A57948 Offset: 0x4A57948 VA: 0x4A57948
	public void ReloadStoreFirstTabList() { }

	// RVA: 0x4A69B44 Offset: 0x4A69B44 VA: 0x4A69B44
	public string GetFirstTabName(uint type) { }

	// RVA: 0x4A69C78 Offset: 0x4A69C78 VA: 0x4A69C78
	public uint GetFirstTabIsDiscount(uint type) { }

	// RVA: 0x4A69D78 Offset: 0x4A69D78 VA: 0x4A69D78
	public int GetTabPriority(uint tabID) { }

	// RVA: 0x4A69E70 Offset: 0x4A69E70 VA: 0x4A69E70
	public int GetSecondTabPriority(uint tabID) { }

	// RVA: 0x4A69F68 Offset: 0x4A69F68 VA: 0x4A69F68
	public uint GetChildWeaponItemId(uint itemId) { }

	// RVA: 0x4A69AB0 Offset: 0x4A69AB0 VA: 0x4A69AB0
	public bool CheckCanNewBieOfferOpen() { }

	// RVA: 0x4A699BC Offset: 0x4A699BC VA: 0x4A699BC
	public bool CheckStarterStoreItemIsEmpty() { }

	// RVA: 0x4A6A528 Offset: 0x4A6A528 VA: 0x4A6A528
	public bool ContainWeaponType(uint itemId, uint weaponType) { }

	// RVA: 0x4A6AB4C Offset: 0x4A6AB4C VA: 0x4A6AB4C
	public bool ContainWeaponId(uint itemId, uint weaponId) { }

	// RVA: 0x4A6AA30 Offset: 0x4A6AA30 VA: 0x4A6AA30
	public bool IsWeaponTypeItem(uint itemId, uint weaponType) { }

	// RVA: 0x4A6B054 Offset: 0x4A6B054 VA: 0x4A6B054
	public bool IsWeaponIdItem(uint itemId, uint weaponId) { }

	// RVA: 0x4A6B170 Offset: 0x4A6B170 VA: 0x4A6B170
	public void SelectBundleWeaponItem(uint itemId, uint weaponType, uint weaponId) { }

	// RVA: 0x4A6B478 Offset: 0x4A6B478 VA: 0x4A6B478
	private bool DispatchWeaponSelect(uint itemId, uint weaponType, uint weaponId, int index) { }

	// RVA: 0x4A6B5B0 Offset: 0x4A6B5B0 VA: 0x4A6B5B0
	public BaseItemInfo GetChildWeaponItem(uint itemId, uint weaponType = 99, uint weaponId = 0) { }

	// RVA: 0x4A6BC64 Offset: 0x4A6BC64 VA: 0x4A6BC64
	public bool HasWeaponProperty(uint itemId) { }

	// RVA: 0x4A6C198 Offset: 0x4A6C198 VA: 0x4A6C198
	public WeaponSkinPropertyScore FindWeaponSkinScoreById(uint itemId, uint weaponType = 99, uint weaponId = 0) { }

	// RVA: 0x4A6BB3C Offset: 0x4A6BB3C VA: 0x4A6BB3C
	private bool IsChildWeaponItem(uint itemId, uint weaponType, uint weaponId) { }

	// RVA: 0x4A6C684 Offset: 0x4A6C684 VA: 0x4A6C684
	public void SetWeaponFilter(uint itemId, HashSet<uint> filterTypes, HashSet<uint> weaponIds) { }

	// RVA: 0x4A6CB58 Offset: 0x4A6CB58 VA: 0x4A6CB58
	public bool AddWeaponFilter(uint itemId, HashSet<uint> filterTypes, HashSet<uint> weaponIds) { }

	// RVA: 0x4A6CCC0 Offset: 0x4A6CCC0 VA: 0x4A6CCC0
	public bool ContainGenderId(uint itemId, uint genderType) { }

	// RVA: 0x4A6D1C8 Offset: 0x4A6D1C8 VA: 0x4A6D1C8
	protected bool IsGenderTypeItem(uint id, uint genderType) { }

	// RVA: 0x4A6D2F4 Offset: 0x4A6D2F4 VA: 0x4A6D2F4
	public void SetGnederFilter(uint itemId, HashSet<uint> filterTypes) { }

	// RVA: 0x4A6D7B0 Offset: 0x4A6D7B0 VA: 0x4A6D7B0
	public bool AddGnederFilter(uint itemId, HashSet<uint> filterTypes) { }

	// RVA: 0x4A6D934 Offset: 0x4A6D934 VA: 0x4A6D934
	public bool ContainWeaponToken(uint itemId, uint tokenType) { }

	// RVA: 0x4A6DB78 Offset: 0x4A6DB78 VA: 0x4A6DB78
	protected bool IsWeaponTokenItem(uint itemId, uint tokenType) { }

	// RVA: 0x4A6DC90 Offset: 0x4A6DC90 VA: 0x4A6DC90
	public void SetWeaponTokenFilter(uint itemId, HashSet<uint> filterTypes) { }

	// RVA: 0x4A6DE7C Offset: 0x4A6DE7C VA: 0x4A6DE7C
	public bool AddWeaponTokenFilter(uint itemId, HashSet<uint> filterTypes) { }

	// RVA: 0x4A6DFD0 Offset: 0x4A6DFD0 VA: 0x4A6DFD0
	public void ConvertNavigationOldToNew(UINavigationUtil.UINavigationMallType mallType, uint mallTabType, uint subType, out UINavigationUtil.UINavigationMallV2Type mallV2Type, out uint firstTab, out uint secondTab) { }

	// RVA: 0x4A6E60C Offset: 0x4A6E60C VA: 0x4A6E60C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4A6F168 Offset: 0x4A6F168 VA: 0x4A6F168
	private void <GetStoreMultipleStuff>b__105_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6F3AC Offset: 0x4A6F3AC VA: 0x4A6F3AC
	private void <UnlockVeteranStoreDiscount>b__107_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6F524 Offset: 0x4A6F524 VA: 0x4A6F524
	private void <GetDiscountStoreDesc>b__111_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6F668 Offset: 0x4A6F668 VA: 0x4A6F668
	private void <GetPrimeStoreDesc>b__112_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6F7EC Offset: 0x4A6F7EC VA: 0x4A6F7EC
	private void <GetStarterStoreDesc>b__224_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6F930 Offset: 0x4A6F930 VA: 0x4A6F930
	private void <RequestCheckOwnedBeforeSendGift>b__225_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4A6FAE8 Offset: 0x4A6FAE8 VA: 0x4A6FAE8
	private int <ReloadStoreFirstTabList>b__275_0(uint x, uint y) { }

	[CompilerGenerated]
	// RVA: 0x4A6FB34 Offset: 0x4A6FB34 VA: 0x4A6FB34
	private int <ReloadStoreFirstTabList>b__275_1(uint x, uint y) { }

	// RVA: 0x4A6FB80 Offset: 0x4A6FB80 VA: 0x4A6FB80
	public void <>iFixBaseProxy_OnSceneChange(object[] P0) { }

	// RVA: 0x4A6FB88 Offset: 0x4A6FB88 VA: 0x4A6FB88
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4A6FB90 Offset: 0x4A6FB90 VA: 0x4A6FB90
	public void <>iFixBaseProxy_Login(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MallItemAnimState // TypeDefIndex: 26511
{

	// Fields
	public int value__; // 0x0
	public const UIModelMall.MallItemAnimState NO_PLAYED = 0;
	public const UIModelMall.MallItemAnimState PLAYERD = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ClanExchangeData // TypeDefIndex: 26512
{

	// Fields
	public ExchangeStoreItemDesc itemDesc; // 0x10
	public ClanStoreCommodityConfigDesc commodityConfigDesc; // 0x18

	// Methods

	// RVA: 0x4AD0C48 Offset: 0x4AD0C48 VA: 0x4AD0C48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CompareData // TypeDefIndex: 26513
{

	// Fields
	public uint StoreID; // 0x10
	public bool HasItemData; // 0x14
	public bool IsCloth; // 0x15
	public bool CanEquipCloth; // 0x16
	public bool IsUniquedAndOwner; // 0x17
	public bool BundleOwned; // 0x18
	public bool BoxContainsAllItemOwned; // 0x19
	public byte RareSort; // 0x1A

	// Methods

	// RVA: 0x4AD0C50 Offset: 0x4AD0C50 VA: 0x4AD0C50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26514
{

	// Fields
	public static readonly UIModelMall.<>c <>9; // 0x0
	public static Comparison<ExchangeStore> <>9__135_0; // 0x8
	public static Predicate<ExchangedAward> <>9__142_0; // 0x10
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__148_4; // 0x18
	public static Comparison<UIModelMall.ClanExchangeData> <>9__170_0; // 0x20
	public static Converter<CommonRewardItemInfo, CommonRewardItemInfo> <>9__179_1; // 0x28
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__185_1; // 0x30
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__186_1; // 0x38
	public static Predicate<uint> <>9__253_0; // 0x40
	public static Converter<uint, string> <>9__269_0; // 0x48

	// Methods

	// RVA: 0x4AD0C58 Offset: 0x4AD0C58 VA: 0x4AD0C58
	private static void .cctor() { }

	// RVA: 0x4AD0CBC Offset: 0x4AD0CBC VA: 0x4AD0CBC
	public void .ctor() { }

	// RVA: 0x4AD0CC4 Offset: 0x4AD0CC4 VA: 0x4AD0CC4
	internal int <ProcessExchangeStore>b__135_0(ExchangeStore a, ExchangeStore b) { }

	// RVA: 0x4AD0CFC Offset: 0x4AD0CFC VA: 0x4AD0CFC
	internal bool <GetAutoOpenRewards>b__142_0(ExchangedAward reward) { }

	// RVA: 0x4AD0D24 Offset: 0x4AD0D24 VA: 0x4AD0D24
	internal CommonRewardItemInfo <ShowPurchaseReward>b__148_4(BaseItemInfo item) { }

	// RVA: 0x4AD0D30 Offset: 0x4AD0D30 VA: 0x4AD0D30
	internal int <HandleClanExchangeStoreConfigList>b__170_0(UIModelMall.ClanExchangeData x, UIModelMall.ClanExchangeData y) { }

	// RVA: 0x4AD0D7C Offset: 0x4AD0D7C VA: 0x4AD0D7C
	internal CommonRewardItemInfo <OpenTreasureBoxes>b__179_1(CommonRewardItemInfo item) { }

	// RVA: 0x4AD0D84 Offset: 0x4AD0D84 VA: 0x4AD0D84
	internal CommonRewardItemInfo <PickOptionalBundle>b__185_1(BaseItemInfo item) { }

	// RVA: 0x4AD0D90 Offset: 0x4AD0D90 VA: 0x4AD0D90
	internal CommonRewardItemInfo <OpenBundle>b__186_1(BaseItemInfo item) { }

	// RVA: 0x4AD0D9C Offset: 0x4AD0D9C VA: 0x4AD0D9C
	internal bool <GetSecondExchangeTabList>b__253_0(uint t) { }

	// RVA: 0x4AD0DCC Offset: 0x4AD0DCC VA: 0x4AD0DCC
	internal string <OnGetStoreResV2>b__269_0(uint storeID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 26515
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public bool refreshByItemInfoWrong; // 0x18

	// Methods

	// RVA: 0x4AD0DF4 Offset: 0x4AD0DF4 VA: 0x4AD0DF4
	public void .ctor() { }

	// RVA: 0x4AD0DFC Offset: 0x4AD0DFC VA: 0x4AD0DFC
	internal void <GetStoreRes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 26516
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public DiscountStoreDesc desc; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x4AD0EB8 Offset: 0x4AD0EB8 VA: 0x4AD0EB8
	public void .ctor() { }

	// RVA: 0x4AD0EC0 Offset: 0x4AD0EC0 VA: 0x4AD0EC0
	internal void <PurchaseDiscountItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 26517
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public VeteranStoreDesc desc; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x4AD1424 Offset: 0x4AD1424 VA: 0x4AD1424
	public void .ctor() { }

	// RVA: 0x4AD142C Offset: 0x4AD142C VA: 0x4AD142C
	internal void <PurchaseVeteranDiscountItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 26518
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public uint id; // 0x18
	public WeakReference nextWeakRef; // 0x20

	// Methods

	// RVA: 0x4AD1994 Offset: 0x4AD1994 VA: 0x4AD1994
	public void .ctor() { }

	// RVA: 0x4AD199C Offset: 0x4AD199C VA: 0x4AD199C
	internal void <RequestTreasureBoxProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 26519
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public uint Id; // 0x18
	public WeakReference nextWeakRef; // 0x20

	// Methods

	// RVA: 0x4AD1BB8 Offset: 0x4AD1BB8 VA: 0x4AD1BB8
	public void .ctor() { }

	// RVA: 0x4AD1BC0 Offset: 0x4AD1BC0 VA: 0x4AD1BC0
	internal void <RequestInGameBonusProbability>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 26520
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public bool refreshByItemInfoWrong; // 0x18

	// Methods

	// RVA: 0x4AD1DE4 Offset: 0x4AD1DE4 VA: 0x4AD1DE4
	public void .ctor() { }

	// RVA: 0x4AD1DEC Offset: 0x4AD1DEC VA: 0x4AD1DEC
	internal void <GetExchangeStoreRes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass145_0 // TypeDefIndex: 26521
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public StoreDesc storeDesc; // 0x18
	public uint count; // 0x20
	public bool isIgnoreShowPurchaseReward; // 0x24
	public int targetPlanIndex; // 0x28
	public uint targetSlot; // 0x2C

	// Methods

	// RVA: 0x4AD1EA4 Offset: 0x4AD1EA4 VA: 0x4AD1EA4
	public void .ctor() { }

	// RVA: 0x4AD1EAC Offset: 0x4AD1EAC VA: 0x4AD1EAC
	internal void <Purchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 26522
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public ExchangeStoreItemDesc exchangeStoreItem; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x4AD27D4 Offset: 0x4AD27D4 VA: 0x4AD27D4
	public void .ctor() { }

	// RVA: 0x4AD27DC Offset: 0x4AD27DC VA: 0x4AD27DC
	internal void <Exchange>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 26523
{

	// Fields
	public UIModelClan modelClan; // 0x10
	public UIModelMall <>4__this; // 0x18

	// Methods

	// RVA: 0x4AD2E10 Offset: 0x4AD2E10 VA: 0x4AD2E10
	public void .ctor() { }

	// RVA: 0x4AD2E18 Offset: 0x4AD2E18 VA: 0x4AD2E18
	internal void <RequestPurchaseClanPrivilege>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 26524
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public uint itemId; // 0x18
	public uint count; // 0x1C

	// Methods

	// RVA: 0x4AD312C Offset: 0x4AD312C VA: 0x4AD312C
	public void .ctor() { }

	// RVA: 0x4AD3134 Offset: 0x4AD3134 VA: 0x4AD3134
	internal void <ShowPurchaseReward>b__0() { }

	// RVA: 0x4AD315C Offset: 0x4AD315C VA: 0x4AD315C
	internal void <ShowPurchaseReward>b__1() { }

	// RVA: 0x4AD3180 Offset: 0x4AD3180 VA: 0x4AD3180
	internal void <ShowPurchaseReward>b__2() { }

	// RVA: 0x4AD31F4 Offset: 0x4AD31F4 VA: 0x4AD31F4
	internal void <ShowPurchaseReward>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass176_0 // TypeDefIndex: 26525
{

	// Fields
	public BaseItemInfo award; // 0x10

	// Methods

	// RVA: 0x4AD323C Offset: 0x4AD323C VA: 0x4AD323C
	public void .ctor() { }

	// RVA: 0x4AD3244 Offset: 0x4AD3244 VA: 0x4AD3244
	internal bool <AssembleAwardList>b__0(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 26526
{

	// Fields
	public bool showBoxTag; // 0x10
	public UICommonRewardWndController.WndStyleEnum wndStyle; // 0x14
	public Action closeAction; // 0x18
	public UIModelMall <>4__this; // 0x20
	public uint item_id; // 0x28
	public bool isNeedPlayAnimation; // 0x2C

	// Methods

	// RVA: 0x4AD3274 Offset: 0x4AD3274 VA: 0x4AD3274
	public void .ctor() { }

	// RVA: 0x4AD327C Offset: 0x4AD327C VA: 0x4AD327C
	internal void <OpenGrate>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_0 // TypeDefIndex: 26527
{

	// Fields
	public UICommonRewardWndController.WndStyleEnum wndStyle; // 0x10
	public UIModelMall <>4__this; // 0x18

	// Methods

	// RVA: 0x4AD3734 Offset: 0x4AD3734 VA: 0x4AD3734
	public void .ctor() { }

	// RVA: 0x4AD373C Offset: 0x4AD373C VA: 0x4AD373C
	internal void <OpenTreasureBoxes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass184_0 // TypeDefIndex: 26528
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public uint item_id; // 0x18
	public OptionalRewardWndCfg cfg; // 0x20

	// Methods

	// RVA: 0x4AD3BCC Offset: 0x4AD3BCC VA: 0x4AD3BCC
	public void .ctor() { }

	// RVA: 0x4AD3BD4 Offset: 0x4AD3BD4 VA: 0x4AD3BD4
	internal void <ShowOptionalBundleView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass185_0 // TypeDefIndex: 26529
{

	// Fields
	public UICommonRewardWndController.WndStyleEnum wndStyle; // 0x10
	public UIModelMall <>4__this; // 0x18
	public uint item_id; // 0x20

	// Methods

	// RVA: 0x4AD3C0C Offset: 0x4AD3C0C VA: 0x4AD3C0C
	public void .ctor() { }

	// RVA: 0x4AD3C14 Offset: 0x4AD3C14 VA: 0x4AD3C14
	internal void <PickOptionalBundle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass186_0 // TypeDefIndex: 26530
{

	// Fields
	public UICommonRewardWndController.WndStyleEnum wndStyle; // 0x10
	public UIModelMall <>4__this; // 0x18

	// Methods

	// RVA: 0x4AD457C Offset: 0x4AD457C VA: 0x4AD457C
	public void .ctor() { }

	// RVA: 0x4AD4584 Offset: 0x4AD4584 VA: 0x4AD4584
	internal void <OpenBundle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass187_0 // TypeDefIndex: 26531
{

	// Fields
	public bool showBundleTag; // 0x10
	public UICommonRewardWndController.WndStyleEnum wndStyle; // 0x14
	public Action closeAction; // 0x18
	public UIModelMall <>4__this; // 0x20
	public Converter<BaseItemInfo, CommonRewardItemInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x4AD4F14 Offset: 0x4AD4F14 VA: 0x4AD4F14
	public void .ctor() { }

	// RVA: 0x4AD4F1C Offset: 0x4AD4F1C VA: 0x4AD4F1C
	internal void <OpenBundleBatch>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4AD5864 Offset: 0x4AD5864 VA: 0x4AD5864
	internal CommonRewardItemInfo <OpenBundleBatch>b__1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass221_0 // TypeDefIndex: 26532
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public StarterStoreItemDesc desc; // 0x18
	public uint count; // 0x20
	public Action closeAction; // 0x28

	// Methods

	// RVA: 0x4AD5888 Offset: 0x4AD5888 VA: 0x4AD5888
	public void .ctor() { }

	// RVA: 0x4AD5890 Offset: 0x4AD5890 VA: 0x4AD5890
	internal void <PurchaseStarterStoreItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass222_0 // TypeDefIndex: 26533
{

	// Fields
	public UIModelMall <>4__this; // 0x10
	public PrimeStoreItemDesc primeItemDesc; // 0x18
	public uint count; // 0x20

	// Methods

	// RVA: 0x4AD5DE8 Offset: 0x4AD5DE8 VA: 0x4AD5DE8
	public void .ctor() { }

	// RVA: 0x4AD5DF0 Offset: 0x4AD5DF0 VA: 0x4AD5DF0
	internal void <BuyPrimeStoreItem>b__0(HttpErrorCode errorCode, object res) { }
}
