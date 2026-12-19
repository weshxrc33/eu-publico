// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelIchis : UIBaseModel // TypeDefIndex: 26210
{

	// Fields
	public const uint PropID_PoolDataUpdate = 2;
	public const uint PropID_PoolAccountUpdate = 4;
	public const uint PropID_DrawResult = 8;
	public const uint PropID_CollectProgress = 16;
	public const uint PropID_SwitchPool = 32;
	public const uint PropID_BarrageNew = 64;
	public const uint PropID_StickerNew = 128;
	public const uint PropID_DiscountRefresh = 256;
	public const uint PropID_FreeDrawAvailable = 512;
	public const uint PropID_SwitchQualification = 1024;
	public const uint PropID_PoolEmpty = 2048;
	public const uint PropID_GachaListLoaded = 4096;
	public const uint PropID_OnlineCountUpdate = 8192;
	public const uint PropID_HistoryRecordUpdate = 16384;
	public const uint PropID_DrawFailed = 32768;
	public const uint PropID_SwitchPoolFailed = 65536;
	public const uint PropID_PersonalHistoryRecordUpdate = 131072;
	private Dictionary<uint, ClientChestType> m_TypeConfigMap; // 0x20
	private Dictionary<uint, SharedGachaSettingDesc> m_SettingConfigMap; // 0x28
	private Dictionary<uint, SharedGachaPriceDesc> m_PriceConfigMap; // 0x30
	private Dictionary<uint, SharedGachaGoodsDesc> m_GoodsConfigMap; // 0x38
	private Dictionary<uint, List<SharedGachaGoodsDesc>> m_GoodsListByJackPot; // 0x40
	private Dictionary<uint, List<SharedGachaGoodsDesc>> m_GoodsListByChest; // 0x48
	private Dictionary<uint, List<SharedGachaCollectRewardDesc>> m_CollectRewardMap; // 0x50
	private Dictionary<uint, List<SharedGachaDiscountDesc>> m_DiscountMap; // 0x58
	private Dictionary<uint, uint> m_ChestJackPotMap; // 0x60
	private Dictionary<uint, SharedGachaAccountPoolInfo> m_AccountPoolInfoMap; // 0x68
	private Dictionary<uint, HashSet<ulong>> m_PoolAccountSetMap; // 0x70
	private static readonly HashSet<ulong> s_EmptyAccountSet; // 0x0
	private Dictionary<uint, Dictionary<uint, uint>> m_PoolItemDrawnMapByChest; // 0x78
	private Dictionary<uint, uint> m_PoolVersionMap; // 0x80
	private Dictionary<uint, int> m_MultiDrawLevelMap; // 0x88
	private Dictionary<uint, List<GachaRulesPopUpIchisRecordData>> m_HistoryRecordCacheMap; // 0x90
	private Dictionary<uint, uint> m_HistoryCachePoolVersionMap; // 0x98
	private Dictionary<uint, List<GachaRulesPopUpIchisPersonalRecordData>> m_PersonalHistoryRecordCacheMap; // 0xA0
	private List<ExchangedAward> m_LastDrawAwards; // 0xA8
	private ELottery.LotteryType m_LastDrawType; // 0xB0
	private ESharedGacha.DrawStatus m_LastDrawStatus; // 0xB4
	private bool m_LastDrawNeedForceSwitch; // 0xB8
	private uint m_LastDrawRequestedCount; // 0xBC
	private uint m_LastDrawRequestedDiamondCost; // 0xC0
	private uint m_LastDrawRequestedPrimeGems; // 0xC4
	private uint m_LastDrawRequestedCouponCost; // 0xC8
	private uint m_LastDrawRequestedCouponItemId; // 0xCC
	private uint[] m_LastDrawRequestedCouponItemIds; // 0xD0
	private uint m_LastDrawActualMoney; // 0xD8
	private uint m_LastDrawActualUniqueCount; // 0xDC
	private List<ExchangeItemNum> m_LastDrawActualExchangeItems; // 0xE0
	private uint[] m_LastDrawUniqueIds; // 0xE8
	private HashSet<uint> m_LastDrawPreOwnedItemIds; // 0xF0
	private HashSet<uint> m_LastDrawCongratsItemIds; // 0xF8
	private const int BARRAGE_QUEUE_CAPACITY = 50;
	private Dictionary<uint, List<IchisBarrageData>> m_BarrageQueueMap; // 0x100
	private Dictionary<ulong, HashSet<uint>> m_BarrageHistoryVersionMap; // 0x108
	private Queue<Action> m_PendingUpdates; // 0x110
	private bool m_IsIchisUIOnTop; // 0x118
	private bool m_IsIchisInStack; // 0x119
	private bool m_GachaListLoaded; // 0x11A
	private uint m_SelectedUniqueId; // 0x11C
	private bool m_IsRequestingList; // 0x120
	private bool m_IsRequestingInfo; // 0x121
	private bool m_IsRequestingSwitchPool; // 0x122
	private bool m_IsRequestingOnlineCount; // 0x123
	private bool m_IsRequestingDraw; // 0x124
	private uint m_FreeDrawDelayCallID; // 0x128
	private static readonly float[] EXCHANGE_SWITCH_BACKOFF_SEC; // 0x8
	private const int EXCHANGE_SWITCH_HOLD_VIEW_FAIL_MAX = 2;
	private bool m_IsRequestingExchangeSwitch; // 0x12C
	private uint m_ExchangeSwitchRequestKey; // 0x130
	private Dictionary<uint, UIModelIchis.ExchangeSwitchFailRecord> m_ExchangeSwitchFailMap; // 0x138
	private uint m_ExchangeSwitchRetryDelayCallID; // 0x140
	private uint m_ExchangeSwitchRetryKey; // 0x144
	private HashSet<uint> m_CachedPoolInfoKeys; // 0x148
	private HashSet<uint> m_FakePrimeBlockedPoolKeys; // 0x150
	private Dictionary<uint, SharedGachaAccountPoolInfo> m_PrimeBlockedRealAssignmentBackup; // 0x158
	private const int ONLINE_COUNT_INTERVAL_SEC = 300;
	private uint m_OnlineCount; // 0x160
	private long m_LastOnlineCountTime; // 0x168
	private readonly HashSet<uint> m_DismissedGuestFreeDraws; // 0x170
	private ulong m_GuestFreeDrawAccountId; // 0x178
	private bool m_IsRequestingHistory; // 0x180
	public const string LOW_NUM_COLOR = "ff2222";
	private const float LOW_NUM_SCALE = 1.5;
	private const int MAX_ITEMS_PER_ROW = 4;
	private const int MAX_MIXED_TIER_TOTAL = 3;
	private const string ICHIS_MULTI_BUY_LEVEL_KEY = "ICHIS_{0}_{1}_MULTI_BUY_LEVEL_{2}";
	public static readonly ESharedGacha.RareType[] TierOrder; // 0x10
	public static readonly ESharedGacha.RareType[] HistoryTierOrder; // 0x18
	private static readonly Dictionary<ESharedGacha.RareType, string> s_TierLocKeyMap; // 0x20
	private static readonly Dictionary<ESharedGacha.RareType, string> s_TierStringMap; // 0x28
	private uint m_PendingHistoryChestKey; // 0x184
	public const int PersonalHistoryMaxCount = 150;
	private HashSet<uint> m_RequestingPersonalHistoryChestKeys; // 0x188

	// Properties
	public bool IsRequestingInfo { get; }
	public bool IsRequestingSwitchPool { get; }
	public bool IsRequestingDraw { get; }

	// Methods

	// RVA: 0x491AE18 Offset: 0x491AE18 VA: 0x491AE18
	public bool get_IsRequestingInfo() { }

	// RVA: 0x491AE78 Offset: 0x491AE78 VA: 0x491AE78
	public bool get_IsRequestingSwitchPool() { }

	// RVA: 0x491AED8 Offset: 0x491AED8 VA: 0x491AED8
	public bool get_IsRequestingDraw() { }

	// RVA: 0x491AF38 Offset: 0x491AF38 VA: 0x491AF38 Slot: 4
	public override void Init() { }

	// RVA: 0x491AF94 Offset: 0x491AF94 VA: 0x491AF94 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x491B384 Offset: 0x491B384 VA: 0x491B384 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x491B3E4 Offset: 0x491B3E4 VA: 0x491B3E4
	private bool IsGuestFreeDrawRestricted(uint chestId, uint chestSubId) { }

	// RVA: 0x491B6DC Offset: 0x491B6DC VA: 0x491B6DC
	public bool ShouldHideGuestFreeDraw(uint chestId, uint chestSubId) { }

	// RVA: 0x491B898 Offset: 0x491B898 VA: 0x491B898
	public bool TryShowGuestFreeDrawBind(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType drawType, UIGachaBuyBtnController.BuyBtnState state, ELottery.ExchangeItemGroupType exchangeGroup) { }

	// RVA: 0x491C07C Offset: 0x491C07C VA: 0x491C07C
	private void LogGuestFreeDrawState(uint chestId, uint chestSubId, string stage, string details) { }

	// RVA: 0x491C49C Offset: 0x491C49C VA: 0x491C49C
	private void ShowGuestFreeDrawBind(uint chestId, uint chestSubId) { }

	// RVA: 0x491B00C Offset: 0x491B00C VA: 0x491B00C
	public void ClearAllData() { }

	// RVA: 0x491C88C Offset: 0x491C88C VA: 0x491C88C
	public void SetIchisUIOnTop(bool onTop) { }

	// RVA: 0x491C9E4 Offset: 0x491C9E4 VA: 0x491C9E4
	public void SetIchisInStack(bool inStack) { }

	// RVA: 0x491CAA0 Offset: 0x491CAA0 VA: 0x491CAA0
	public void SetSelectedUniqueId(uint uniqueId) { }

	// RVA: 0x491CB08 Offset: 0x491CB08 VA: 0x491CB08
	public uint GetSelectedUniqueId() { }

	// RVA: 0x491CB68 Offset: 0x491CB68 VA: 0x491CB68
	public UIModelIchis.TcpProcessMode ShouldProcessTcp() { }

	// RVA: 0x491CC44 Offset: 0x491CC44 VA: 0x491CC44
	public bool TryFindChestBySharedGachaId(ulong sharedGachaId, out uint chestId, out uint chestSubId) { }

	// RVA: 0x491CE74 Offset: 0x491CE74 VA: 0x491CE74
	public void OnAccountJoinNtf(SharedGachaAccountChangeNtf ntf) { }

	// RVA: 0x491D264 Offset: 0x491D264 VA: 0x491D264
	public void OnAccountLeaveNtf(SharedGachaAccountChangeNtf ntf) { }

	// RVA: 0x491D654 Offset: 0x491D654 VA: 0x491D654
	public void OnDrawnItemNtf(SharedGachaDrawnItemNtf ntf) { }

	// RVA: 0x491D018 Offset: 0x491D018 VA: 0x491D018
	private void ApplyAccountJoin(uint chestId, uint chestSubId, SharedGachaAccountChangeNtf ntf) { }

	// RVA: 0x491D408 Offset: 0x491D408 VA: 0x491D408
	private void ApplyAccountLeave(uint chestId, uint chestSubId, SharedGachaAccountChangeNtf ntf) { }

	// RVA: 0x491FC20 Offset: 0x491FC20 VA: 0x491FC20
	private HashSet<ulong> GetOrCreateChestAccountSet(uint chestId, uint chestSubId) { }

	// RVA: 0x491FDD8 Offset: 0x491FDD8 VA: 0x491FDD8
	private void UpdateCachedPoolAccountCount(uint chestId, uint chestSubId, uint count) { }

	// RVA: 0x491FF34 Offset: 0x491FF34 VA: 0x491FF34
	private static void AddChangedUniqueId(ref HashSet<uint> changedUniqueIds, uint uniqueId) { }

	// RVA: 0x492003C Offset: 0x492003C VA: 0x492003C
	private static HashSet<uint> BuildChangedUniqueIdSet(uint[] uniqueIds) { }

	// RVA: 0x492015C Offset: 0x492015C VA: 0x492015C
	private void NotifyPoolDataUpdate(HashSet<uint> changedUniqueIds, uint chestKey, UIModelIchis.PoolDataUpdateSource source) { }

	// RVA: 0x491DF30 Offset: 0x491DF30 VA: 0x491DF30
	private void ApplyDrawnItem(uint chestId, uint chestSubId, SharedGachaDrawnItemNtf ntf) { }

	// RVA: 0x491DCD8 Offset: 0x491DCD8 VA: 0x491DCD8
	private uint GetPoolVersion(uint chestId, uint chestSubId) { }

	// RVA: 0x4920B44 Offset: 0x4920B44 VA: 0x4920B44
	private void SetPoolVersion(uint chestId, uint chestSubId, uint poolVersion) { }

	// RVA: 0x492098C Offset: 0x492098C VA: 0x492098C
	private Dictionary<uint, uint> GetOrCreateDrawnMap(uint chestId, uint chestSubId) { }

	// RVA: 0x4920FF0 Offset: 0x4920FF0 VA: 0x4920FF0
	private Dictionary<uint, uint> GetDrawnMapReadonly(uint chestId, uint chestSubId) { }

	// RVA: 0x491C910 Offset: 0x491C910 VA: 0x491C910
	private void FlushPendingUpdates() { }

	// RVA: 0x4921124 Offset: 0x4921124 VA: 0x4921124
	public void RequestGetSharedGachaList(uint httpOption = 0, LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false, HttpManager.EHttpChannel channel = 0) { }

	[IDTag(1)]
	// RVA: 0x4921354 Offset: 0x4921354 VA: 0x4921354
	public bool RequestGetSharedGachaInfo(uint chestId, uint chestSubId, uint poolVersion) { }

	[IDTag(0)]
	// RVA: 0x492053C Offset: 0x492053C VA: 0x492053C
	private bool RequestGetSharedGachaInfo(uint chestId, uint chestSubId, uint poolVersion, UIModelIchis.PoolDataUpdateSource source) { }

	// RVA: 0x49213E8 Offset: 0x49213E8 VA: 0x49213E8
	public void RequestSwitchSharedGachaPool(uint chestId, uint chestSubId, CSSwitchSharedGachaPoolReq.SwitchType switchType, bool fromManualSwitchPopup) { }

	// RVA: 0x4921768 Offset: 0x4921768 VA: 0x4921768
	public bool IsExchangingActiveSwitch(uint chestId, uint chestSubId) { }

	// RVA: 0x4921924 Offset: 0x4921924 VA: 0x4921924
	public void TryExchangeActiveSwitch(uint chestId, uint chestSubId) { }

	// RVA: 0x4922328 Offset: 0x4922328 VA: 0x4922328
	private void OnExchangeActiveSwitchFailed(uint chestId, uint chestSubId, CSSwitchSharedGachaPoolReq.SwitchType switchType, ulong sharedGachaId, HttpErrorCode errorCode) { }

	// RVA: 0x4922668 Offset: 0x4922668 VA: 0x4922668
	private void ScheduleExchangeSwitchRetry(uint key, float delay) { }

	// RVA: 0x491C7CC Offset: 0x491C7CC VA: 0x491C7CC
	private void CancelExchangeSwitchRetry() { }

	// RVA: 0x49227F0 Offset: 0x49227F0 VA: 0x49227F0
	private void ResetExchangeSwitchState(uint key) { }

	// RVA: 0x49228BC Offset: 0x49228BC VA: 0x49228BC
	public bool RequestGetSharedGachaHistory(ulong sharedGachaId, uint chestId, uint chestSubId, bool onlyOwner, Action<CSGetSharedCachaHistoryRes> callback) { }

	// RVA: 0x4922BA8 Offset: 0x4922BA8 VA: 0x4922BA8
	public void RequestGetSharedGachaOnlineCount(uint chestId, uint chestSubId) { }

	// RVA: 0x4922ED0 Offset: 0x4922ED0 VA: 0x4922ED0
	public void RequestDrawSingle(uint chestId, uint chestSubId, ELottery.ExchangeItemGroupType exchangeGroup, ESharedGacha.PurchaseType purchaseType, Action<bool> callback) { }

	// RVA: 0x4923810 Offset: 0x4923810 VA: 0x4923810
	public void RequestDrawMulti(uint chestId, uint chestSubId, ELottery.ExchangeItemGroupType exchangeGroup, ESharedGacha.PurchaseType purchaseType, Action<bool> callback) { }

	// RVA: 0x491BFA0 Offset: 0x491BFA0 VA: 0x491BFA0
	public uint GetRequiredDrawMoney(uint chestId, uint chestSubId, ELottery.ExchangeItemGroupType exchangeGroup, UIModelGacha.GachaDrawType drawType, int multiLevel, ESharedGacha.PurchaseType purchaseType) { }

	// RVA: 0x4922FD0 Offset: 0x4922FD0 VA: 0x4922FD0
	private void ResolveDrawCoinAndMoney(uint chestId, uint chestSubId, ELottery.ExchangeItemGroupType exchangeGroup, UIModelGacha.GachaDrawType drawType, int multiLevel, ESharedGacha.PurchaseType purchaseType, out ELottery.CoinType coinType, out uint money) { }

	// RVA: 0x4923930 Offset: 0x4923930 VA: 0x4923930
	private static uint ExchangeGroupToExchangeType(ELottery.ExchangeItemGroupType exchangeGroup) { }

	// RVA: 0x4923288 Offset: 0x4923288 VA: 0x4923288
	public void RequestDrawSharedGacha(uint chestId, uint chestSubId, int multiIndex, uint money, ELottery.CoinType coinType, ELottery.ExchangeItemGroupType exchangeGroup, ELottery.LotteryType drawType, ESharedGacha.PurchaseType purchaseType, Action<bool> callback) { }

	// RVA: 0x49242F0 Offset: 0x49242F0 VA: 0x49242F0
	private void CacheDrawRequestSnapshot(uint chestId, uint chestSubId, int multiIndex, ELottery.LotteryType drawType, ELottery.ExchangeItemGroupType exchangeGroup, ESharedGacha.PurchaseType purchaseType, uint gemSentToServer) { }

	// RVA: 0x4924794 Offset: 0x4924794 VA: 0x4924794
	public uint GetLastDrawRequestedCount() { }

	// RVA: 0x49247F4 Offset: 0x49247F4 VA: 0x49247F4
	public uint GetLastDrawRequestedDiamondCost() { }

	// RVA: 0x4924854 Offset: 0x4924854 VA: 0x4924854
	public uint GetLastDrawRequestedPrimeGems() { }

	// RVA: 0x49248B4 Offset: 0x49248B4 VA: 0x49248B4
	public uint GetLastDrawRequestedCouponCost() { }

	// RVA: 0x4924914 Offset: 0x4924914 VA: 0x4924914
	public uint GetLastDrawRequestedCouponItemId() { }

	// RVA: 0x4924974 Offset: 0x4924974 VA: 0x4924974
	public uint[] GetLastDrawRequestedCouponItemIds() { }

	// RVA: 0x49249D4 Offset: 0x49249D4 VA: 0x49249D4
	public uint GetLastDrawActualUniqueCount() { }

	// RVA: 0x4924A34 Offset: 0x4924A34 VA: 0x4924A34
	public uint GetLastDrawActualMoney() { }

	// RVA: 0x4924A94 Offset: 0x4924A94 VA: 0x4924A94
	public List<ExchangeItemNum> GetLastDrawActualExchangeItems() { }

	// RVA: 0x49245F8 Offset: 0x49245F8 VA: 0x49245F8
	private void CacheDrawPreOwnedSnapshot(uint chestId, uint chestSubId) { }

	// RVA: 0x4924D3C Offset: 0x4924D3C VA: 0x4924D3C
	private void CacheLastDrawCongratsItems(uint chestId, uint chestSubId, uint[] uniqueIds) { }

	// RVA: 0x4924FF4 Offset: 0x4924FF4 VA: 0x4924FF4
	public bool IsLastDrawCongratsItem(uint itemId) { }

	// RVA: 0x492509C Offset: 0x492509C VA: 0x492509C
	public uint GetAwardSourceItemId(ExchangedAward award) { }

	// RVA: 0x492512C Offset: 0x492512C VA: 0x492512C
	public ESharedGacha.RareType GetRewardTier(uint chestId, uint chestSubId, uint sourceItemId) { }

	// RVA: 0x4925314 Offset: 0x4925314 VA: 0x4925314
	public List<ExchangedAward> SortLastDrawAwardsForRewardWnd(uint chestId, uint chestSubId, List<ExchangedAward> awards) { }

	// RVA: 0x4925780 Offset: 0x4925780 VA: 0x4925780
	private int GetRewardTierWeight(uint chestId, uint chestSubId, uint sourceItemId) { }

	// RVA: 0x4925938 Offset: 0x4925938 VA: 0x4925938
	private int GetRewardRareWeight(uint sourceItemId) { }

	// RVA: 0x4925AB8 Offset: 0x4925AB8 VA: 0x4925AB8
	private int CompareIchisRewardSortData(UIModelIchis.IchisRewardSortData a, UIModelIchis.IchisRewardSortData b) { }

	// RVA: 0x4925B90 Offset: 0x4925B90 VA: 0x4925B90
	private void ApplyDrawResultPoolInfo(uint chestId, uint chestSubId, CSDrawSharedGachaRes drawRes) { }

	// RVA: 0x49265F8 Offset: 0x49265F8 VA: 0x49265F8
	public List<ExchangedAward> GetLastDrawAwards() { }

	// RVA: 0x4926658 Offset: 0x4926658 VA: 0x4926658
	public ELottery.LotteryType GetLastDrawType() { }

	// RVA: 0x49266B8 Offset: 0x49266B8 VA: 0x49266B8
	public ESharedGacha.DrawStatus GetLastDrawStatus() { }

	// RVA: 0x4926718 Offset: 0x4926718 VA: 0x4926718
	public bool IsLastDrawJackpot(uint chestId, uint chestSubId) { }

	// RVA: 0x4926A74 Offset: 0x4926A74 VA: 0x4926A74
	private static bool IsTierInJackpotSet(List<ESharedGacha.RareType> jackpotTiers, ESharedGacha.RareType tier) { }

	// RVA: 0x4926B54 Offset: 0x4926B54 VA: 0x4926B54
	public bool ShouldHighlightLowNum(uint chestId, uint chestSubId, ESharedGacha.RareType tier, uint remaining, uint total) { }

	// RVA: 0x4926CEC Offset: 0x4926CEC VA: 0x4926CEC
	public static string BuildRemainingCountText(int labelFontSize, string remainingText, uint total, bool highlightLowNum) { }

	// RVA: 0x4927038 Offset: 0x4927038 VA: 0x4927038
	public bool IsAwardInJackpotSet(uint chestId, uint chestSubId, uint awardItemId) { }

	// RVA: 0x49251E0 Offset: 0x49251E0 VA: 0x49251E0
	public SharedGachaGoodsDesc GetGoodsByItemId(uint chestId, uint chestSubId, uint itemId) { }

	// RVA: 0x49271F4 Offset: 0x49271F4 VA: 0x49271F4
	public bool ShouldRefreshOnlineCount() { }

	// RVA: 0x4922E2C Offset: 0x4922E2C VA: 0x4922E2C
	public ulong GetSharedGachaIdFor(uint chestId, uint chestSubId) { }

	// RVA: 0x4927408 Offset: 0x4927408 VA: 0x4927408
	public uint GetOnlineCount() { }

	// RVA: 0x4927468 Offset: 0x4927468 VA: 0x4927468
	private void ApplySharedGachaInfoResponse(uint chestId, uint chestSubId, SharedGachaAccountInfo accountInfo, SharedGachaPoolInfo poolInfo, List<SharedGachaHistoryInfo> newHistorys, ulong[] accountIds, UIModelIchis.PoolDataUpdateSource source) { }

	// RVA: 0x49203B4 Offset: 0x49203B4 VA: 0x49203B4
	private bool EnqueueOtherPlayerBarrages(uint chestId, uint chestSubId, SharedGachaDrawnItemNtf ntf) { }

	// RVA: 0x4920C74 Offset: 0x4920C74 VA: 0x4920C74
	private bool EnqueueBarrageData(uint chestId, uint chestSubId, ulong sharedGachaId, SharedGachaHistoryInfo history) { }

	// RVA: 0x49283A0 Offset: 0x49283A0 VA: 0x49283A0
	private bool EnqueueBarrageByPriority(List<IchisBarrageData> queue, IchisBarrageData data) { }

	// RVA: 0x4928080 Offset: 0x4928080 VA: 0x4928080
	private bool TryMarkBarrageHistoryQueued(ulong sharedGachaId, uint poolVersion) { }

	// RVA: 0x49281E8 Offset: 0x49281E8 VA: 0x49281E8
	private List<IchisBarrageData> GetOrCreateBarrageQueue(uint chestId, uint chestSubId) { }

	// RVA: 0x49286D8 Offset: 0x49286D8 VA: 0x49286D8
	public IchisBarrageData DequeueBarrage(uint chestId, uint chestSubId) { }

	// RVA: 0x492889C Offset: 0x492889C VA: 0x492889C
	public List<IchisBarrageData> BuildLastSelfDrawBarrageData(uint chestId, uint chestSubId) { }

	// RVA: 0x4928BB8 Offset: 0x4928BB8 VA: 0x4928BB8
	public bool EnqueueSelfDrawBarrageData(List<IchisBarrageData> barrageList) { }

	// RVA: 0x491F674 Offset: 0x491F674 VA: 0x491F674
	private void PublishOtherPlayerStickers(uint chestId, uint chestSubId, SharedGachaDrawnItemNtf ntf, uint previousVersion) { }

	// RVA: 0x4928FEC Offset: 0x4928FEC VA: 0x4928FEC
	public bool IsStickerTier(uint chestId, uint chestSubId, ESharedGacha.RareType tier) { }

	// RVA: 0x492910C Offset: 0x492910C VA: 0x492910C
	public List<IchisStickerData> BuildLastSelfDrawStickerData(uint chestId, uint chestSubId) { }

	// RVA: 0x491B5A8 Offset: 0x491B5A8 VA: 0x491B5A8
	public ClientChestType GetTypeConfig(uint chestId, uint chestSubId) { }

	// RVA: 0x4926940 Offset: 0x4926940 VA: 0x4926940
	public SharedGachaSettingDesc GetSettingConfig(uint chestId, uint chestSubId) { }

	// RVA: 0x4924134 Offset: 0x4924134 VA: 0x4924134
	public SharedGachaPriceDesc GetPriceConfig(uint chestId, uint chestSubId) { }

	// RVA: 0x49294E4 Offset: 0x49294E4 VA: 0x49294E4
	public List<SharedGachaGoodsDesc> GetGoodsListByJackPot(uint jackPot) { }

	[IDTag(1)]
	// RVA: 0x49295A8 Offset: 0x49295A8 VA: 0x49295A8
	public SharedGachaGoodsDesc GetGoodsByUniqueId(uint uniqueId) { }

	[IDTag(0)]
	// RVA: 0x4924EC8 Offset: 0x4924EC8 VA: 0x4924EC8
	public SharedGachaGoodsDesc GetGoodsByUniqueId(uint chestId, uint chestSubId, uint uniqueId) { }

	// RVA: 0x492966C Offset: 0x492966C VA: 0x492966C
	public List<SharedGachaDiscountDesc> GetDiscounts(uint chestId, uint chestSubId) { }

	// RVA: 0x49297A0 Offset: 0x49297A0 VA: 0x49297A0
	public uint GetChestJackPot(uint chestId, uint chestSubId) { }

	// RVA: 0x4921FF4 Offset: 0x4921FF4 VA: 0x4921FF4
	public SharedGachaAccountInfo GetAccountInfo(uint chestId, uint chestSubId) { }

	// RVA: 0x49298DC Offset: 0x49298DC VA: 0x49298DC
	public HashSet<ulong> GetPoolAccountSet(uint chestId, uint chestSubId) { }

	// RVA: 0x4929A48 Offset: 0x4929A48 VA: 0x4929A48
	public uint GetPoolAccountCount(uint chestId, uint chestSubId) { }

	// RVA: 0x4929AF4 Offset: 0x4929AF4 VA: 0x4929AF4
	public bool IsGachaListLoaded() { }

	// RVA: 0x49272D4 Offset: 0x49272D4 VA: 0x49272D4
	public SharedGachaAccountPoolInfo GetAccountPoolInfo(uint chestId, uint chestSubId) { }

	// RVA: 0x4929B54 Offset: 0x4929B54 VA: 0x4929B54
	public bool HasPoolAssigned(uint chestId, uint chestSubId) { }

	// RVA: 0x491DE14 Offset: 0x491DE14 VA: 0x491DE14
	public bool HasPoolInfoCached(uint chestId, uint chestSubId) { }

	// RVA: 0x4929C08 Offset: 0x4929C08 VA: 0x4929C08
	public void InvalidateAllPoolInfoCache() { }

	// RVA: 0x4929C98 Offset: 0x4929C98 VA: 0x4929C98
	public uint GetDrawnCount(uint chestId, uint chestSubId, uint uniqueId) { }

	// RVA: 0x4924C28 Offset: 0x4924C28 VA: 0x4924C28
	public bool IsItemOwned(uint chestId, uint chestSubId, uint uniqueId) { }

	// RVA: 0x4929D7C Offset: 0x4929D7C VA: 0x4929D7C
	public bool IsItemFullyDrawn(uint chestId, uint chestSubId, uint uniqueId) { }

	// RVA: 0x4929E3C Offset: 0x4929E3C VA: 0x4929E3C
	public int GetTierRemaining(uint chestId, uint chestSubId, ESharedGacha.RareType tier) { }

	// RVA: 0x4929FAC Offset: 0x4929FAC VA: 0x4929FAC
	public int GetTierTotal(uint chestId, uint chestSubId, ESharedGacha.RareType tier) { }

	// RVA: 0x492A110 Offset: 0x492A110 VA: 0x492A110
	public int GetJackpotRemaining(uint chestId, uint chestSubId) { }

	// RVA: 0x492A248 Offset: 0x492A248 VA: 0x492A248
	public int GetJackpotTotal(uint chestId, uint chestSubId) { }

	// RVA: 0x492A380 Offset: 0x492A380 VA: 0x492A380
	public int GetPoolRemaining(uint chestId, uint chestSubId) { }

	// RVA: 0x492A4C8 Offset: 0x492A4C8 VA: 0x492A4C8
	public int GetPoolTotal(uint chestId, uint chestSubId) { }

	// RVA: 0x492A5E8 Offset: 0x492A5E8 VA: 0x492A5E8
	public bool IsJackpotProbabilityRunningLow(uint chestId, uint chestSubId) { }

	// RVA: 0x492A748 Offset: 0x492A748 VA: 0x492A748
	public bool IsJackpotProbabilityGood(uint chestId, uint chestSubId) { }

	// RVA: 0x492A8A8 Offset: 0x492A8A8 VA: 0x492A8A8
	private static string MakeManualSwitchedPrefsKey(uint chestId, uint chestSubId) { }

	// RVA: 0x492AA08 Offset: 0x492AA08 VA: 0x492AA08
	public bool HasManualSwitchedPool(uint chestId, uint chestSubId) { }

	// RVA: 0x492AAD8 Offset: 0x492AAD8 VA: 0x492AAD8
	public void MarkManualSwitchedPool(uint chestId, uint chestSubId) { }

	// RVA: 0x492AB9C Offset: 0x492AB9C VA: 0x492AB9C
	public bool HasSwitchQualification(uint chestId, uint chestSubId) { }

	// RVA: 0x492AD28 Offset: 0x492AD28 VA: 0x492AD28
	public CSSwitchSharedGachaPoolReq.SwitchType DetermineManualSwitchType(uint chestId, uint chestSubId) { }

	// RVA: 0x492207C Offset: 0x492207C VA: 0x492207C
	private CSSwitchSharedGachaPoolReq.SwitchType DetectActiveSwitchType(uint chestId, uint chestSubId) { }

	// RVA: 0x492AE0C Offset: 0x492AE0C VA: 0x492AE0C
	private bool IsAnyGuaranteedTierSoldOut(uint chestId, uint chestSubId) { }

	// RVA: 0x492B03C Offset: 0x492B03C VA: 0x492B03C
	public bool HasTcpEmptyPoolSwitchEntry(uint chestId, uint chestSubId) { }

	// RVA: 0x492B134 Offset: 0x492B134 VA: 0x492B134
	public CSSwitchSharedGachaPoolReq.SwitchType DetermineTcpEmptyPoolSwitchType(uint chestId, uint chestSubId) { }

	// RVA: 0x492B24C Offset: 0x492B24C VA: 0x492B24C
	public static UIModelIchis.PoolDataUpdateSource GetPoolDataUpdateSource(object[] param) { }

	// RVA: 0x492B338 Offset: 0x492B338 VA: 0x492B338
	public bool IsFreeDrawAvailable(uint chestId, uint chestSubId) { }

	// RVA: 0x492B4BC Offset: 0x492B4BC VA: 0x492B4BC
	public bool ShouldShowFreeDrawTag(uint chestId, uint chestSubId) { }

	// RVA: 0x491BEA8 Offset: 0x491BEA8 VA: 0x491BEA8
	public ESharedGacha.PurchaseType ResolvePurchaseType(uint chestId, uint chestSubId, UIGachaBuyBtnController.BuyBtnState state, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x492B658 Offset: 0x492B658 VA: 0x492B658
	public ulong GetSwitchCooldownEndTime(uint chestId, uint chestSubId) { }

	// RVA: 0x4924AF4 Offset: 0x4924AF4 VA: 0x4924AF4
	public List<SharedGachaGoodsDesc> GetGoodsListByChest(uint chestId, uint chestSubId) { }

	// RVA: 0x4925A4C Offset: 0x4925A4C VA: 0x4925A4C
	public static int TierToWeight(ESharedGacha.RareType tier) { }

	// RVA: 0x4927E34 Offset: 0x4927E34 VA: 0x4927E34
	public BarrageTier GetBarrageLevel(uint chestId, uint chestSubId, ESharedGacha.RareType tier) { }

	// RVA: 0x4928678 Offset: 0x4928678 VA: 0x4928678
	public static bool IsHighPriorityBarrageTier(ESharedGacha.RareType tier) { }

	[IDTag(1)]
	// RVA: 0x492B7B4 Offset: 0x492B7B4 VA: 0x492B7B4
	public List<IchisSortableGoodsData> BuildSortedGoodsList(uint chestId, uint chestSubId, uint jackPot) { }

	[IDTag(0)]
	// RVA: 0x492B84C Offset: 0x492B84C VA: 0x492B84C
	private List<IchisSortableGoodsData> BuildSortedGoodsList(uint chestId, uint chestSubId, uint jackPot, bool forceFullPool, int transitionFakePoolIndex) { }

	// RVA: 0x492BCD8 Offset: 0x492BCD8 VA: 0x492BCD8
	private void ApplyTransitionFakePoolVariant(List<IchisSortableGoodsData> sortedGoods, int transitionFakePoolIndex) { }

	// RVA: 0x492BDF8 Offset: 0x492BDF8 VA: 0x492BDF8
	private void ApplyTransitionFakeRemainingVariant(List<IchisSortableGoodsData> sortedGoods, int transitionFakePoolIndex) { }

	// RVA: 0x492BF48 Offset: 0x492BF48 VA: 0x492BF48
	private void RotateTransitionFakeTier(List<IchisSortableGoodsData> sortedGoods, ESharedGacha.RareType tier, int transitionFakePoolIndex) { }

	// RVA: 0x492C308 Offset: 0x492C308 VA: 0x492C308
	public List<IchisTableRowData> BuildTableRowLayout(uint chestId, uint chestSubId, uint jackPot) { }

	// RVA: 0x492C408 Offset: 0x492C408 VA: 0x492C408
	private List<IchisTableRowData> BuildTableRowLayoutFromSortedGoods(uint chestId, uint chestSubId, List<IchisSortableGoodsData> sortedGoods, bool isTransitionFakePool) { }

	// RVA: 0x492C564 Offset: 0x492C564 VA: 0x492C564
	private Dictionary<int, List<IchisSortableGoodsData>> GroupByTierWeight(List<IchisSortableGoodsData> sortedGoods) { }

	// RVA: 0x492C820 Offset: 0x492C820 VA: 0x492C820
	private void BuildSTierRows(Dictionary<int, List<IchisSortableGoodsData>> tierGroups, List<IchisTableRowData> rowList, uint chestId, uint chestSubId) { }

	// RVA: 0x492CD48 Offset: 0x492CD48 VA: 0x492CD48
	private void BuildNonSTierRows(Dictionary<int, List<IchisSortableGoodsData>> tierGroups, List<IchisTableRowData> rowList) { }

	// RVA: 0x492D4D8 Offset: 0x492D4D8 VA: 0x492D4D8
	private void FlushPendingRow(List<IchisSortableGoodsData> items, ESharedGacha.RareType primaryTier, List<IchisTableRowData> rowList) { }

	[IDTag(3)]
	// RVA: 0x492D690 Offset: 0x492D690 VA: 0x492D690
	public IchisTransitionPoolDisplayData BuildPrimeFullTransitionPoolDisplayData(uint chestId, uint chestSubId, uint jackPot) { }

	[IDTag(1)]
	// RVA: 0x492D8A8 Offset: 0x492D8A8 VA: 0x492D8A8
	public IchisTransitionPoolDisplayData BuildPrimeFullTransitionPoolDisplayData(uint chestId, uint chestSubId, uint jackPot, int transitionFakePoolIndex) { }

	[IDTag(2)]
	// RVA: 0x492D958 Offset: 0x492D958 VA: 0x492D958
	public IchisTransitionPoolDisplayData BuildPrimeFullTransitionPoolDisplayData(uint chestId, uint chestSubId, uint jackPot, bool allowPrizePoolScroll, bool allowPreviewClick) { }

	[IDTag(0)]
	// RVA: 0x492D72C Offset: 0x492D72C VA: 0x492D72C
	public IchisTransitionPoolDisplayData BuildPrimeFullTransitionPoolDisplayData(uint chestId, uint chestSubId, uint jackPot, int transitionFakePoolIndex, bool allowPrizePoolScroll, bool allowPreviewClick) { }

	// RVA: 0x492DBFC Offset: 0x492DBFC VA: 0x492DBFC
	private void ApplyFakePoolInteractionFlags(List<IchisTableRowData> rows, bool allowPreviewClick) { }

	// RVA: 0x492DE3C Offset: 0x492DE3C VA: 0x492DE3C
	private void ApplyPreviewClickDisabled(List<IchisSortableGoodsData> items, bool disablePreviewClick) { }

	// RVA: 0x492DA10 Offset: 0x492DA10 VA: 0x492DA10
	private void ApplyTransitionFakeRowVariant(List<IchisTableRowData> rows, int transitionFakePoolIndex) { }

	// RVA: 0x492D3A4 Offset: 0x492D3A4 VA: 0x492D3A4
	private void ApplyRowContext(List<IchisTableRowData> rowList, uint chestId, uint chestSubId, bool isTransitionFakePool) { }

	// RVA: 0x492DF40 Offset: 0x492DF40 VA: 0x492DF40
	private void ApplyTransitionFakeFlag(List<IchisSortableGoodsData> items, bool isTransitionFakePool) { }

	// RVA: 0x492DD0C Offset: 0x492DD0C VA: 0x492DD0C
	private void CalculateTransitionPoolTotals(List<IchisSortableGoodsData> sortedGoods, out int totalRemaining, out int totalCapacity) { }

	// RVA: 0x492E088 Offset: 0x492E088 VA: 0x492E088
	public void RegisterTypeConfig(uint chestId, uint chestSubId, ClientChestType config) { }

	// RVA: 0x492E1B8 Offset: 0x492E1B8 VA: 0x492E1B8
	public void RegisterSettingConfig(uint chestId, uint chestSubId, SharedGachaSettingDesc config) { }

	// RVA: 0x492E2E8 Offset: 0x492E2E8 VA: 0x492E2E8
	public void RegisterPriceConfig(uint chestId, uint chestSubId, SharedGachaPriceDesc config) { }

	// RVA: 0x492E418 Offset: 0x492E418 VA: 0x492E418
	public void RegisterGoodsConfig(uint chestId, uint chestSubId, SharedGachaGoodsDesc config) { }

	// RVA: 0x492E780 Offset: 0x492E780 VA: 0x492E780
	public void RegisterCollectReward(uint chestId, uint chestSubId, SharedGachaCollectRewardDesc config) { }

	// RVA: 0x492E9D4 Offset: 0x492E9D4 VA: 0x492E9D4
	public void RegisterDiscountConfig(uint chestId, uint chestSubId, SharedGachaDiscountDesc config) { }

	// RVA: 0x492EC28 Offset: 0x492EC28 VA: 0x492EC28
	public void RegisterChestJackPot(uint chestId, uint chestSubId, uint jackPot) { }

	// RVA: 0x492ED58 Offset: 0x492ED58 VA: 0x492ED58
	public void ClearConfigData() { }

	// RVA: 0x492EEEC Offset: 0x492EEEC VA: 0x492EEEC
	public void ProcessGachaDesc(GachaDesc gachaDesc) { }

	// RVA: 0x492F28C Offset: 0x492F28C VA: 0x492F28C
	public bool HasRedDot(uint chestId, uint chestSubId) { }

	[IDTag(1)]
	// RVA: 0x492F4C8 Offset: 0x492F4C8 VA: 0x492F4C8
	public bool HasFreeDrawRedDot(uint chestId, uint chestSubId) { }

	[IDTag(0)]
	// RVA: 0x492F314 Offset: 0x492F314 VA: 0x492F314
	public bool HasFreeDrawRedDot(uint chestId, uint chestSubId, bool optimisticWhenUnloaded) { }

	// RVA: 0x49262F8 Offset: 0x49262F8 VA: 0x49262F8
	private void RefreshFreeDrawDelayCall() { }

	// RVA: 0x491C714 Offset: 0x491C714 VA: 0x491C714
	private void NotifyGachaFreeLotteryChanged() { }

	// RVA: 0x492F550 Offset: 0x492F550 VA: 0x492F550
	private bool AreAllGuaranteedRewardsOwned(uint chestId, uint chestSubId) { }

	// RVA: 0x492F738 Offset: 0x492F738 VA: 0x492F738
	public bool IsInPrimeEarlyPeriod(uint chestId, uint chestSubId) { }

	// RVA: 0x492F868 Offset: 0x492F868 VA: 0x492F868
	public bool ShouldAssignPool(uint chestId, uint chestSubId) { }

	// RVA: 0x4921668 Offset: 0x4921668 VA: 0x4921668
	public bool IsPrimeAccessActive(uint chestId, uint chestSubId) { }

	// RVA: 0x492F964 Offset: 0x492F964 VA: 0x492F964
	public bool IsPrimeBlockedForPlayer(uint chestId, uint chestSubId) { }

	// RVA: 0x492FA04 Offset: 0x492FA04 VA: 0x492FA04
	public void EnsurePrimeBlockedFakePool(uint chestId, uint chestSubId) { }

	// RVA: 0x4921E6C Offset: 0x4921E6C VA: 0x4921E6C
	public bool IsPrimeBlockedFakePool(uint chestId, uint chestSubId) { }

	// RVA: 0x493016C Offset: 0x493016C VA: 0x493016C
	public bool ClearPrimeBlockedFakePoolIfNeeded(uint chestId, uint chestSubId) { }

	// RVA: 0x492FF9C Offset: 0x492FF9C VA: 0x492FF9C
	private static bool HasRealAccountInfo(SharedGachaAccountPoolInfo info) { }

	// RVA: 0x4930800 Offset: 0x4930800 VA: 0x4930800
	private static bool HasRealPoolInfo(SharedGachaAccountPoolInfo info) { }

	// RVA: 0x4930018 Offset: 0x4930018 VA: 0x4930018
	private static bool HasCompleteRealPoolInfo(SharedGachaAccountPoolInfo info) { }

	// RVA: 0x4926104 Offset: 0x4926104 VA: 0x4926104
	private void ClearFakePrimeBlockedMarkIfReal(uint key, SharedGachaAccountInfo accountInfo, SharedGachaPoolInfo poolInfo) { }

	// RVA: 0x49304A0 Offset: 0x49304A0 VA: 0x49304A0
	private void ClearFakePrimeBlockedRuntimeCache(uint key) { }

	// RVA: 0x49305F4 Offset: 0x49305F4 VA: 0x49305F4
	private void ClearFakeHalfPoolInfo(uint key, SharedGachaAccountPoolInfo info) { }

	// RVA: 0x493087C Offset: 0x493087C VA: 0x493087C
	public bool AreAllGuaranteedItemsGone(uint chestId, uint chestSubId) { }

	// RVA: 0x4930A60 Offset: 0x4930A60 VA: 0x4930A60
	private static bool IsTierInGuaranteeSet(List<ESharedGacha.RareType> tiers, ESharedGacha.RareType tier) { }

	// RVA: 0x4930B40 Offset: 0x4930B40 VA: 0x4930B40
	public bool IsGuaranteedConfigured(uint chestId, uint chestSubId) { }

	// RVA: 0x4930C14 Offset: 0x4930C14 VA: 0x4930C14
	public uint GetGuaranteedPityCount(uint chestId, uint chestSubId) { }

	// RVA: 0x4930CA4 Offset: 0x4930CA4 VA: 0x4930CA4
	public uint GetPityProgress(uint chestId, uint chestSubId) { }

	// RVA: 0x4930D84 Offset: 0x4930D84 VA: 0x4930D84
	public bool IsGuaranteedActive(uint chestId, uint chestSubId) { }

	// RVA: 0x4920DF4 Offset: 0x4920DF4 VA: 0x4920DF4
	public bool IsPoolAllDrawn(uint chestId, uint chestSubId) { }

	// RVA: 0x4920F3C Offset: 0x4920F3C VA: 0x4920F3C
	public UIModelIchis.ForceSwitchReason GetForceSwitchReason(uint chestId, uint chestSubId) { }

	// RVA: 0x4930E98 Offset: 0x4930E98 VA: 0x4930E98
	public bool ShouldHideContinueDraw(uint chestId, uint chestSubId) { }

	// RVA: 0x491BD68 Offset: 0x491BD68 VA: 0x491BD68
	public int GetMultiDrawLevel(uint chestId, uint chestSubId) { }

	// RVA: 0x4930F38 Offset: 0x4930F38 VA: 0x4930F38
	private void SetMultiDrawLevel(uint chestId, uint chestSubId, int level) { }

	// RVA: 0x4931074 Offset: 0x4931074 VA: 0x4931074
	public bool IsSupportMultiDraw(uint chestId, uint chestSubId) { }

	// RVA: 0x4931140 Offset: 0x4931140 VA: 0x4931140
	public int GetMultiDrawMaxLevel(uint chestId, uint chestSubId) { }

	// RVA: 0x4931214 Offset: 0x4931214 VA: 0x4931214
	public void InitMultiDrawLevel(uint chestId, uint chestSubId) { }

	// RVA: 0x493141C Offset: 0x493141C VA: 0x493141C
	public void SelectMultiDrawLevel(uint chestId, uint chestSubId, int level) { }

	// RVA: 0x4931648 Offset: 0x4931648 VA: 0x4931648
	public ChestMultiPrice GetMultiPriceAt(uint chestId, uint chestSubId, int level) { }

	// RVA: 0x493174C Offset: 0x493174C VA: 0x493174C
	public bool IsInIchisDiscountPeriod(uint chestId, uint chestSubId) { }

	// RVA: 0x4931A54 Offset: 0x4931A54 VA: 0x4931A54
	public bool TryGetDiscountPrice(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType drawType, int level, out uint price) { }

	// RVA: 0x4923C20 Offset: 0x4923C20 VA: 0x4923C20
	public UIModelIchis.IchisDiscountResult ResolveActiveDiscount(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType drawType, int level) { }

	// RVA: 0x49319AC Offset: 0x49319AC VA: 0x49319AC
	private static bool IsInDiscountWindow(SharedGachaDiscountDesc desc, ulong now) { }

	// RVA: 0x4931C44 Offset: 0x4931C44 VA: 0x4931C44
	private static uint GetDiscountUsedCount(SharedGachaAccountInfo info, UIModelGacha.GachaDrawType drawType, int level) { }

	// RVA: 0x4931B24 Offset: 0x4931B24 VA: 0x4931B24
	private uint GetOriginalPriceFor(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType drawType, int level) { }

	// RVA: 0x4931EF0 Offset: 0x4931EF0 VA: 0x4931EF0
	private static uint[] GetDiscountPriceArray(SharedGachaDiscountDesc desc, UIModelGacha.GachaDrawType drawType, int level) { }

	// RVA: 0x4931D28 Offset: 0x4931D28 VA: 0x4931D28
	private static bool TryFillDiscountResult(SharedGachaDiscountDesc desc, UIModelGacha.GachaDrawType drawType, int level, uint used, uint origin, ref UIModelIchis.IchisDiscountResult result, bool restrictedGuest = false, bool hideFree = false) { }

	// RVA: 0x4931FFC Offset: 0x4931FFC VA: 0x4931FFC
	public bool HasUnconsumedTieredDiscount(uint chestId, uint chestSubId, UIModelGacha.GachaDrawType drawType, int level) { }

	[IDTag(1)]
	// RVA: 0x4923998 Offset: 0x4923998 VA: 0x4923998
	public bool GetMixedCouponPriceAt(uint chestId, uint chestSubId, int level, uint gachaId, uint exchangeType, out uint couponConsumeCnt, out uint price) { }

	[IDTag(0)]
	// RVA: 0x4932434 Offset: 0x4932434 VA: 0x4932434
	public bool GetMixedCouponPriceAt(uint chestId, uint chestSubId, int level, uint gachaId, uint exchangeType, out uint couponConsumeCnt, out uint originalPrice, out uint discountPrice) { }

	// RVA: 0x49326B0 Offset: 0x49326B0 VA: 0x49326B0
	public uint GetMultiDrawCount(uint chestId, uint chestSubId) { }

	// RVA: 0x4924268 Offset: 0x4924268 VA: 0x4924268
	public uint GetOncePrice(uint chestId, uint chestSubId) { }

	// RVA: 0x49327C0 Offset: 0x49327C0 VA: 0x49327C0
	public static string GetTierString(ESharedGacha.RareType rareType) { }

	// RVA: 0x49328D0 Offset: 0x49328D0 VA: 0x49328D0
	public static string GetTierLocKey(ESharedGacha.RareType rareType) { }

	// RVA: 0x49329E0 Offset: 0x49329E0 VA: 0x49329E0
	public string GetGuaranteedTierDisplay(uint chestId, uint chestSubId) { }

	// RVA: 0x4932BF4 Offset: 0x4932BF4 VA: 0x4932BF4
	public static string GetTierDisplayName(ESharedGacha.RareType rareType) { }

	// RVA: 0x4932D0C Offset: 0x4932D0C VA: 0x4932D0C
	public static string GetPoolIdDisplayText(ulong sharedGachaId) { }

	// RVA: 0x4932DD4 Offset: 0x4932DD4 VA: 0x4932DD4
	public List<GachaRulesPopUpIchisRecordData> GetHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x4932F1C Offset: 0x4932F1C VA: 0x4932F1C
	public bool RequestHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x49333A4 Offset: 0x49333A4 VA: 0x49333A4
	private void OnHistoryResponseForCache(CSGetSharedCachaHistoryRes response) { }

	// RVA: 0x49338B4 Offset: 0x49338B4 VA: 0x49338B4
	private void OnHistoryPlayerNamesLoaded(List<AccountInfoBasic> accountInfos) { }

	// RVA: 0x4933B7C Offset: 0x4933B7C VA: 0x4933B7C
	public List<GachaRulesPopUpIchisPersonalRecordData> GetPersonalHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x4933CC4 Offset: 0x4933CC4 VA: 0x4933CC4
	public bool RequestPersonalHistoryRecords(uint chestId, uint chestSubId) { }

	// RVA: 0x4933FBC Offset: 0x4933FBC VA: 0x4933FBC
	private void OnPersonalHistoryRequestFailed(uint key, HttpErrorCode errorCode) { }

	// RVA: 0x493426C Offset: 0x493426C VA: 0x493426C
	private void OnPersonalHistoryResponse(uint chestId, uint chestSubId, CSGetSharedCachaHistoryRes response) { }

	// RVA: 0x4934708 Offset: 0x4934708 VA: 0x4934708
	private void ClearAllPoolData() { }

	// RVA: 0x49348FC Offset: 0x49348FC VA: 0x49348FC
	private void ClearCurrentPoolData() { }

	// RVA: 0x491B834 Offset: 0x491B834 VA: 0x491B834
	public static uint MakeChestKey(uint chestId, uint chestSubId) { }

	// RVA: 0x493495C Offset: 0x493495C VA: 0x493495C
	public static string GetQualityFrameSpriteName(uint quality) { }

	// RVA: 0x4934AF4 Offset: 0x4934AF4 VA: 0x4934AF4
	public static bool IsQualityPlus(uint quality) { }

	// RVA: 0x4934B5C Offset: 0x4934B5C VA: 0x4934B5C
	public static string GetQualityPlusSpriteName(uint quality) { }

	// RVA: 0x4934C44 Offset: 0x4934C44 VA: 0x4934C44
	public void .ctor() { }

	// RVA: 0x4935384 Offset: 0x4935384 VA: 0x4935384
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x493574C Offset: 0x493574C VA: 0x493574C
	private void <RequestGetSharedGachaList>b__120_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49359F0 Offset: 0x49359F0 VA: 0x49359F0
	private void <RequestGetSharedGachaOnlineCount>b__132_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4935B08 Offset: 0x4935B08 VA: 0x4935B08
	private void <RefreshFreeDrawDelayCall>b__266_0() { }

	// RVA: 0x4935B90 Offset: 0x4935B90 VA: 0x4935B90
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4935B98 Offset: 0x4935B98 VA: 0x4935B98
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PoolDataUpdateSource // TypeDefIndex: 26191
{

	// Fields
	public int value__; // 0x0
	public const UIModelIchis.PoolDataUpdateSource Unknown = 0;
	public const UIModelIchis.PoolDataUpdateSource TcpDrawnItem = 1;
	public const UIModelIchis.PoolDataUpdateSource DrawResult = 2;
	public const UIModelIchis.PoolDataUpdateSource FullSync = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TcpProcessMode // TypeDefIndex: 26192
{

	// Fields
	public int value__; // 0x0
	public const UIModelIchis.TcpProcessMode Ignore = 0;
	public const UIModelIchis.TcpProcessMode ProcessImmediately = 1;
	public const UIModelIchis.TcpProcessMode CacheForLater = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ExchangeSwitchFailRecord // TypeDefIndex: 26193
{

	// Fields
	public CSSwitchSharedGachaPoolReq.SwitchType SwitchType; // 0x10
	public ulong SharedGachaId; // 0x18
	public int FailCount; // 0x20
	public float NextAllowedTime; // 0x24
	public bool HadTransportFailure; // 0x28

	// Methods

	// RVA: 0x495BFDC Offset: 0x495BFDC VA: 0x495BFDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IchisRewardSortData // TypeDefIndex: 26194
{

	// Fields
	public ExchangedAward award; // 0x10
	public uint sourceItemId; // 0x18
	public int tierWeight; // 0x1C
	public int rareWeight; // 0x20
	public int originalIndex; // 0x24

	// Methods

	// RVA: 0x495BFE4 Offset: 0x495BFE4 VA: 0x495BFE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ForceSwitchReason // TypeDefIndex: 26195
{

	// Fields
	public int value__; // 0x0
	public const UIModelIchis.ForceSwitchReason None = 0;
	public const UIModelIchis.ForceSwitchReason PoolEmpty = 1;
	public const UIModelIchis.ForceSwitchReason GuaranteedEmpty = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIchisDiscountType // TypeDefIndex: 26196
{

	// Fields
	public int value__; // 0x0
	public const UIModelIchis.EIchisDiscountType None = 0;
	public const UIModelIchis.EIchisDiscountType Normal = 1;
	public const UIModelIchis.EIchisDiscountType Limit = 2;
	public const UIModelIchis.EIchisDiscountType Daily = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct IchisDiscountResult // TypeDefIndex: 26197
{

	// Fields
	public bool IsValid; // 0x0
	public UIModelIchis.EIchisDiscountType Type; // 0x4
	public SharedGachaDiscountDesc Desc; // 0x8
	public uint OriginalPrice; // 0x10
	public uint DiscountPrice; // 0x14
	public uint DiscountPercent; // 0x18
	public uint UsedCount; // 0x1C
	public uint TotalCount; // 0x20
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26198
{

	// Fields
	public static readonly UIModelIchis.<>c <>9; // 0x0
	public static Predicate<IchisBarrageData> <>9__177_0; // 0x8
	public static Comparison<IchisSortableGoodsData> <>9__232_0; // 0x10
	public static Comparison<GachaRulesPopUpIchisPersonalRecordData> <>9__334_0; // 0x18

	// Methods

	// RVA: 0x495C028 Offset: 0x495C028 VA: 0x495C028
	private static void .cctor() { }

	// RVA: 0x495C08C Offset: 0x495C08C VA: 0x495C08C
	public void .ctor() { }

	// RVA: 0x495C094 Offset: 0x495C094 VA: 0x495C094
	internal bool <EnqueueBarrageByPriority>b__177_0(IchisBarrageData item) { }

	// RVA: 0x495C104 Offset: 0x495C104 VA: 0x495C104
	internal int <BuildSortedGoodsList>b__232_0(IchisSortableGoodsData a, IchisSortableGoodsData b) { }

	// RVA: 0x495C15C Offset: 0x495C15C VA: 0x495C15C
	internal int <OnPersonalHistoryResponse>b__334_0(GachaRulesPopUpIchisPersonalRecordData a, GachaRulesPopUpIchisPersonalRecordData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 26199
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint cChestId; // 0x18
	public uint cChestSubId; // 0x1C
	public SharedGachaAccountChangeNtf cached; // 0x20

	// Methods

	// RVA: 0x495C184 Offset: 0x495C184 VA: 0x495C184
	public void .ctor() { }

	// RVA: 0x495C18C Offset: 0x495C18C VA: 0x495C18C
	internal void <OnAccountJoinNtf>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 26200
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint cChestId; // 0x18
	public uint cChestSubId; // 0x1C
	public SharedGachaAccountChangeNtf cached; // 0x20

	// Methods

	// RVA: 0x495C1B4 Offset: 0x495C1B4 VA: 0x495C1B4
	public void .ctor() { }

	// RVA: 0x495C1BC Offset: 0x495C1BC VA: 0x495C1BC
	internal void <OnAccountLeaveNtf>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 26201
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint cChestId; // 0x18
	public uint cChestSubId; // 0x1C
	public SharedGachaDrawnItemNtf cached; // 0x20

	// Methods

	// RVA: 0x495C1E4 Offset: 0x495C1E4 VA: 0x495C1E4
	public void .ctor() { }

	// RVA: 0x495C1EC Offset: 0x495C1EC VA: 0x495C1EC
	internal void <OnDrawnItemNtf>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 26202
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint chestId; // 0x18
	public uint chestSubId; // 0x1C
	public UIModelIchis.PoolDataUpdateSource source; // 0x20

	// Methods

	// RVA: 0x495C214 Offset: 0x495C214 VA: 0x495C214
	public void .ctor() { }

	// RVA: 0x495C21C Offset: 0x495C21C VA: 0x495C21C
	internal void <RequestGetSharedGachaInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 26203
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint chestId; // 0x18
	public uint chestSubId; // 0x1C
	public bool fromManualSwitchPopup; // 0x20

	// Methods

	// RVA: 0x495C2F0 Offset: 0x495C2F0 VA: 0x495C2F0
	public void .ctor() { }

	// RVA: 0x495C2F8 Offset: 0x495C2F8 VA: 0x495C2F8
	internal void <RequestSwitchSharedGachaPool>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_0 // TypeDefIndex: 26204
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint chestId; // 0x18
	public uint chestSubId; // 0x1C
	public ulong sharedGachaId; // 0x20
	public uint key; // 0x28
	public CSSwitchSharedGachaPoolReq.SwitchType switchType; // 0x2C
	public uint poolVersion; // 0x30

	// Methods

	// RVA: 0x495C5D4 Offset: 0x495C5D4 VA: 0x495C5D4
	public void .ctor() { }

	// RVA: 0x495C5DC Offset: 0x495C5DC VA: 0x495C5DC
	internal void <TryExchangeActiveSwitch>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 26205
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint key; // 0x18

	// Methods

	// RVA: 0x495CA88 Offset: 0x495CA88 VA: 0x495CA88
	public void .ctor() { }

	// RVA: 0x495CA90 Offset: 0x495CA90 VA: 0x495CA90
	internal void <ScheduleExchangeSwitchRetry>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 26206
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public Action<CSGetSharedCachaHistoryRes> callback; // 0x18

	// Methods

	// RVA: 0x495CBDC Offset: 0x495CBDC VA: 0x495CBDC
	public void .ctor() { }

	// RVA: 0x495CBE4 Offset: 0x495CBE4 VA: 0x495CBE4
	internal void <RequestGetSharedGachaHistory>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 26207
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint reqChestId; // 0x18
	public uint reqChestSubId; // 0x1C
	public ELottery.LotteryType reqDrawType; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x495CCAC Offset: 0x495CCAC VA: 0x495CCAC
	public void .ctor() { }

	// RVA: 0x495CCB4 Offset: 0x495CCB4 VA: 0x495CCB4
	internal void <RequestDrawSharedGacha>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass332_0 // TypeDefIndex: 26208
{

	// Fields
	public UIModelIchis <>4__this; // 0x10
	public uint key; // 0x18
	public uint chestId; // 0x1C
	public uint chestSubId; // 0x20

	// Methods

	// RVA: 0x495D638 Offset: 0x495D638 VA: 0x495D638
	public void .ctor() { }

	// RVA: 0x495D640 Offset: 0x495D640 VA: 0x495D640
	internal void <RequestPersonalHistoryRecords>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass96_0 // TypeDefIndex: 26209
{

	// Fields
	public ulong accountId; // 0x10
	public UIModelIchis <>4__this; // 0x18
	public uint chestId; // 0x20
	public uint chestSubId; // 0x24

	// Methods

	// RVA: 0x495D73C Offset: 0x495D73C VA: 0x495D73C
	public void .ctor() { }

	// RVA: 0x495D744 Offset: 0x495D744 VA: 0x495D744
	internal void <ShowGuestFreeDrawBind>b__0() { }
}
