// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelMysteryShop : UIBaseModel // TypeDefIndex: 26666
{

	// Fields
	private const string LuckyTaskCompletionAnimationKeyPrefix = "MysteryShopLuckyTaskCompletionAnimation_";
	private const string LuckyTaskPopupOpenedKeyPrefix = "MysteryShopLuckyTaskPopupOpened_";
	public const uint PropID_GetShopInfo = 1;
	public const uint PropID_Purchase = 2;
	public const uint PropID_Probability = 4;
	public const uint PropID_ProgressGrow = 8;
	public const uint PropID_GetLuckyDrawResult = 16;
	public const uint PropID_RefreshLuckyTaskInfo = 32;
	public const uint PropID_GetLuckyDrawNewResult = 64;
	public const uint PropID_UpdateLuckyTaskInfo = 128;
	public const uint PropID_RedDotStateChanged = 256;
	public const uint PropID_GetLuckyDrawFailed = 512;
	public const uint LuckyDrawResultType_Normal = 0;
	public const uint LuckyDrawResultType_Nice = 1;
	public const uint LuckyDrawResultType_Best = 2;
	public const string LuckyDrawNumberSpritePrefix = "FF_UI_MysteryShop_Select_number";
	private const uint LuckyDrawEntryFromEntrance = 1;
	private const uint LuckyDrawEntryFromRedraw = 2;
	private const string LOBBY_RED_DOT_READ_KEY = "MysteryShopLobbyRedDotRead";
	private const string LUCKY_TASK_RED_DOT_READ_KEY = "MysteryShopLuckyTaskRedDotRead";
	private const string LOC_KEY_LIMITED_TIMES = "T_33_PD_ZOMBIE_LIMITED";
	private uint m_ShopId; // 0x1C
	private CSGetMysteryShopInfoNewRes m_ShopInfo; // 0x20
	private CSGetMysteryShopProbabilityNewRes m_ProbabilityRes; // 0x28
	private static readonly List<MysteryPoolStoreItemNew> s_EmptyItemList; // 0x0
	private long m_EndTimestamp; // 0x30
	private long m_StartTimestamp; // 0x38
	private bool m_IsEntranceShowed; // 0x40
	private bool m_HasFullShopInfo; // 0x41
	private bool m_NeedRefreshShopInfoAfterLuckyDrawFailed; // 0x42
	private CSGetMysteryLuckyDrawNewRes m_LuckyDrawResult; // 0x48
	private CSGetMysteryLuckyDrawNewRes m_LuckyDrawNewResult; // 0x50
	private readonly WaitingResponseHandler m_WaitingResponse; // 0x58
	private List<MysteryShopChangeSkinData> m_ChangeSkinConfigList; // 0x60

	// Properties
	public bool IsEntranceShowed { get; set; }

	// Methods

	// RVA: 0x4AF8788 Offset: 0x4AF8788 VA: 0x4AF8788 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4AF87E8 Offset: 0x4AF87E8 VA: 0x4AF87E8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4AF88CC Offset: 0x4AF88CC VA: 0x4AF88CC
	public string GetMysteryShopCDNUrl(MysteryShopBgSubType subType) { }

	// RVA: 0x4AF8B60 Offset: 0x4AF8B60 VA: 0x4AF8B60
	public List<MysteryShopChangeSkinData> GetChangeSkinConfigList() { }

	// RVA: 0x4AF8EC8 Offset: 0x4AF8EC8 VA: 0x4AF8EC8
	public MysteryShopChangeSkinData GetChangeSkinData(uint changeSkinType) { }

	// RVA: 0x4AF9008 Offset: 0x4AF9008 VA: 0x4AF9008
	public uint GetSkinType() { }

	// RVA: 0x4AF9080 Offset: 0x4AF9080 VA: 0x4AF9080
	private ResourceID ResolveConfiguredSkinVFX(Func<MysteryShopChangeSkinData, string> vfxSelector, bool logWhenEmpty = true) { }

	// RVA: 0x4AF94BC Offset: 0x4AF94BC VA: 0x4AF94BC
	private ResourceID ResolveSkinVFX(Func<MysteryShopChangeSkinData, string> vfxSelector, ResourceID generalResId) { }

	// RVA: 0x4AF95A0 Offset: 0x4AF95A0 VA: 0x4AF95A0
	public ResourceID GetTitleVFXResId() { }

	// RVA: 0x4AF9730 Offset: 0x4AF9730 VA: 0x4AF9730
	public ResourceID GetBackgroundVFXResId() { }

	// RVA: 0x4AF98C0 Offset: 0x4AF98C0 VA: 0x4AF98C0
	public ResourceID GetLobbyEntranceVFXResId() { }

	// RVA: 0x4AF9A90 Offset: 0x4AF9A90 VA: 0x4AF9A90
	public ResourceID GetLobbyEntranceChangeVFXResId() { }

	// RVA: 0x4AF9BD0 Offset: 0x4AF9BD0 VA: 0x4AF9BD0
	public ResourceID GetGrandPrizeBackVFXResId(uint quality) { }

	// RVA: 0x4AF9EF4 Offset: 0x4AF9EF4 VA: 0x4AF9EF4
	public ResourceID GetDiscountBannerVFXResId() { }

	// RVA: 0x4AFA084 Offset: 0x4AFA084 VA: 0x4AFA084
	public ResourceID GetModelChangeVFXResId() { }

	// RVA: 0x4AFA214 Offset: 0x4AFA214 VA: 0x4AFA214
	public string GetRedrawBtnLabelColor() { }

	// RVA: 0x4AF9D3C Offset: 0x4AF9D3C VA: 0x4AF9D3C
	private ResourceID GetGeneralGrandPrizeBackVFXResId(uint quality) { }

	// RVA: 0x4AFA2E0 Offset: 0x4AFA2E0 VA: 0x4AFA2E0
	public uint GetDiscount() { }

	// RVA: 0x4AFA350 Offset: 0x4AFA350 VA: 0x4AFA350
	public uint GetDiscountShow() { }

	// RVA: 0x4AFA3C8 Offset: 0x4AFA3C8 VA: 0x4AFA3C8
	public uint GetUnlockAmount() { }

	// RVA: 0x4AFA440 Offset: 0x4AFA440 VA: 0x4AFA440
	public uint GetCostGems() { }

	// RVA: 0x4AFA4B8 Offset: 0x4AFA4B8 VA: 0x4AFA4B8
	public uint GetMaxTaskCompleteCount() { }

	// RVA: 0x4AFA528 Offset: 0x4AFA528 VA: 0x4AFA528
	public uint GetTaskGuaranteeNum() { }

	// RVA: 0x4AFA598 Offset: 0x4AFA598 VA: 0x4AFA598
	public long GetEndTimestamp() { }

	// RVA: 0x4AFA5F8 Offset: 0x4AFA5F8 VA: 0x4AFA5F8
	public bool HasShopInfoData() { }

	// RVA: 0x4AFA650 Offset: 0x4AFA650 VA: 0x4AFA650
	public bool NeedRefreshShopInfoAfterLuckyDrawFailed() { }

	// RVA: 0x4AFA6B0 Offset: 0x4AFA6B0 VA: 0x4AFA6B0
	public bool HasDrawnLuckyDiscount() { }

	// RVA: 0x4AFA748 Offset: 0x4AFA748 VA: 0x4AFA748
	public List<MysteryPoolStoreItemNew> GetNormalRewardList() { }

	// RVA: 0x4AFA810 Offset: 0x4AFA810 VA: 0x4AFA810
	public List<MysteryPoolStoreItemNew> GetGrandRewardList() { }

	// RVA: 0x4AFA8D8 Offset: 0x4AFA8D8 VA: 0x4AFA8D8
	public MysteryPoolStoreItemNew GetGrandReward(int index) { }

	// RVA: 0x4AFA9B4 Offset: 0x4AFA9B4 VA: 0x4AFA9B4
	public bool IsGrandUnlocked() { }

	// RVA: 0x4AFAB4C Offset: 0x4AFAB4C VA: 0x4AFAB4C
	public uint GetGrandUnlockRemainGems() { }

	// RVA: 0x4AFACA8 Offset: 0x4AFACA8 VA: 0x4AFACA8
	public bool IsItemOwned(uint itemId) { }

	// RVA: 0x4AFAD6C Offset: 0x4AFAD6C VA: 0x4AFAD6C
	public bool IsItemSoldOut(MysteryPoolStoreItemNew item) { }

	// RVA: 0x4AFADF0 Offset: 0x4AFADF0 VA: 0x4AFADF0
	public uint GetRemainPurchaseTimes(MysteryPoolStoreItemNew item) { }

	// RVA: 0x4AFAE74 Offset: 0x4AFAE74 VA: 0x4AFAE74
	public bool ShouldShowRemainPurchaseTimes(MysteryPoolStoreItemNew item) { }

	// RVA: 0x4AFAF6C Offset: 0x4AFAF6C VA: 0x4AFAF6C
	public string GetRemainPurchaseTimesText(MysteryPoolStoreItemNew item) { }

	// RVA: 0x4AFB0E0 Offset: 0x4AFB0E0 VA: 0x4AFB0E0
	public bool IsAllGrandRewardSoldOut() { }

	// RVA: 0x4AFB240 Offset: 0x4AFB240 VA: 0x4AFB240
	private void ApplyGlobalDiscountToItems() { }

	// RVA: 0x4AFB308 Offset: 0x4AFB308 VA: 0x4AFB308
	private void ApplyGlobalDiscountToList(List<MysteryPoolStoreItemNew> list, uint discount) { }

	// RVA: 0x4AFB410 Offset: 0x4AFB410 VA: 0x4AFB410
	private uint CalcDiscountPrice(uint gemsPrice, uint discount) { }

	// RVA: 0x4AFB52C Offset: 0x4AFB52C VA: 0x4AFB52C
	public bool IsMysteryShopValidTime() { }

	// RVA: 0x4AFB5F8 Offset: 0x4AFB5F8 VA: 0x4AFB5F8
	public CSGetMysteryShopInfoNewRes GetCurrentShopInfo() { }

	// RVA: 0x4AFB658 Offset: 0x4AFB658 VA: 0x4AFB658
	public CSGetMysteryLuckyDrawNewRes GetLuckyDrawResult() { }

	// RVA: 0x4AFB6B8 Offset: 0x4AFB6B8 VA: 0x4AFB6B8
	public CSGetMysteryLuckyDrawNewRes GetLuckyDrawNewResult() { }

	// RVA: 0x4AFB718 Offset: 0x4AFB718 VA: 0x4AFB718
	public List<MysteryShopTask> GetSortedLuckyTasks() { }

	// RVA: 0x4AFBA8C Offset: 0x4AFBA8C VA: 0x4AFBA8C
	public bool IsLuckyTaskCompletionAnimationPlayed(MysteryShopTask task) { }

	// RVA: 0x4AFBEF0 Offset: 0x4AFBEF0 VA: 0x4AFBEF0
	public void MarkLuckyTaskCompletionAnimationPlayed(MysteryShopTask task) { }

	// RVA: 0x4AFBB84 Offset: 0x4AFBB84 VA: 0x4AFBB84
	private string GetLuckyTaskCompletionAnimationKey(MysteryShopTask task) { }

	// RVA: 0x4AFB99C Offset: 0x4AFB99C VA: 0x4AFB99C
	private bool IsLuckyTaskVisibleForCurrentRole(MysteryShopTask task) { }

	// RVA: 0x4AFBFD8 Offset: 0x4AFBFD8 VA: 0x4AFBFD8
	private bool IsIncompleteRecentDiscountActivityPurchase(MysteryShopTask task) { }

	// RVA: 0x4AFC068 Offset: 0x4AFC068 VA: 0x4AFC068
	public bool IsCurrentBestLuckyDiscount() { }

	// RVA: 0x4AFC138 Offset: 0x4AFC138 VA: 0x4AFC138
	public bool ShouldShowLeaveRedrawReminder() { }

	// RVA: 0x4AFC614 Offset: 0x4AFC614 VA: 0x4AFC614
	private bool HasPurchasedItems(List<MysteryPoolStoreItemNew> items) { }

	// RVA: 0x4AFC728 Offset: 0x4AFC728 VA: 0x4AFC728
	public void MarkLuckyTaskPopupOpened() { }

	// RVA: 0x4AFC340 Offset: 0x4AFC340 VA: 0x4AFC340
	private string GetLuckyTaskPopupOpenedKey() { }

	// RVA: 0x4AFC7F8 Offset: 0x4AFC7F8 VA: 0x4AFC7F8
	public bool IsLuckyTaskCompleteLimitReached() { }

	// RVA: 0x4AFC880 Offset: 0x4AFC880 VA: 0x4AFC880
	public bool ShouldShowLuckyTaskShareOnly() { }

	// RVA: 0x4AFCA0C Offset: 0x4AFCA0C VA: 0x4AFCA0C
	public List<ulong> GetLuckyDrawPreviewItemList() { }

	// RVA: 0x4AFCBE4 Offset: 0x4AFCBE4 VA: 0x4AFCBE4
	public float GetLuckyDrawPreviewCarouselSeconds() { }

	// RVA: 0x4AFCCB8 Offset: 0x4AFCCB8 VA: 0x4AFCCB8
	public bool get_IsEntranceShowed() { }

	// RVA: 0x4AFCD18 Offset: 0x4AFCD18 VA: 0x4AFCD18
	public void set_IsEntranceShowed(bool value) { }

	// RVA: 0x4AFCD80 Offset: 0x4AFCD80 VA: 0x4AFCD80
	private MysteryPoolStoreItemNew FindPurchasableStoreItem(uint itemId, uint awardTime) { }

	// RVA: 0x4AFCE40 Offset: 0x4AFCE40 VA: 0x4AFCE40
	private MysteryPoolStoreItemNew FindPurchasableStoreItemInList(List<MysteryPoolStoreItemNew> list, uint itemId, uint awardTime) { }

	// RVA: 0x4AFCFBC Offset: 0x4AFCFBC VA: 0x4AFCFBC
	public bool CheckIsItemPurchasable(uint itemId, uint awardTime) { }

	// RVA: 0x4AFD04C Offset: 0x4AFD04C VA: 0x4AFD04C
	public int GetItemDiscountPrice(uint itemId, uint awardTime) { }

	// RVA: 0x4AFD0F0 Offset: 0x4AFD0F0 VA: 0x4AFD0F0
	public bool IsProbabilityShow() { }

	// RVA: 0x4AFD1A0 Offset: 0x4AFD1A0 VA: 0x4AFD1A0
	public string BuildProbabilityRuleContent() { }

	// RVA: 0x4AFD52C Offset: 0x4AFD52C VA: 0x4AFD52C
	private string FormatProbabilityPercent(uint weight, uint totalWeight) { }

	// RVA: 0x4AFD64C Offset: 0x4AFD64C VA: 0x4AFD64C
	public bool IsNeedShowLobbyRedDot() { }

	// RVA: 0x4AFD8A4 Offset: 0x4AFD8A4 VA: 0x4AFD8A4
	public void ReadLobbyRedDot() { }

	// RVA: 0x4AFD9C0 Offset: 0x4AFD9C0 VA: 0x4AFD9C0
	public bool IsNeedShowLuckyTaskRedDot() { }

	// RVA: 0x4AFDD88 Offset: 0x4AFDD88 VA: 0x4AFDD88
	public void ReadLuckyTaskRedDot() { }

	// RVA: 0x4AFD770 Offset: 0x4AFD770 VA: 0x4AFD770
	private string GetLobbyRedDotReadToken() { }

	// RVA: 0x4AFDD1C Offset: 0x4AFDD1C VA: 0x4AFDD1C
	private bool HasLuckyTaskDailyRedDot(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x4AFDB7C Offset: 0x4AFDB7C VA: 0x4AFDB7C
	private bool HasLuckyTaskPityOpportunity(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x4AFC964 Offset: 0x4AFC964 VA: 0x4AFC964
	private bool IsLuckyTaskRedDotStopped(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x4AFE194 Offset: 0x4AFE194 VA: 0x4AFE194
	private bool HasLuckyTaskToDo(CSGetMysteryShopInfoNewRes info) { }

	// RVA: 0x4AFDC04 Offset: 0x4AFDC04 VA: 0x4AFDC04
	private bool IsLuckyTaskDailyRedDotUnread() { }

	// RVA: 0x4AFDEB8 Offset: 0x4AFDEB8 VA: 0x4AFDEB8
	private string GetLuckyTaskRedDotReadToken() { }

	// RVA: 0x4AFE2DC Offset: 0x4AFE2DC VA: 0x4AFE2DC
	public bool HasRedrawOpportunity() { }

	// RVA: 0x4AFE3B4 Offset: 0x4AFE3B4 VA: 0x4AFE3B4
	public bool IsRedrawEntryWeakened() { }

	// RVA: 0x4AFE454 Offset: 0x4AFE454 VA: 0x4AFE454
	public UIModelMysteryShop.MysteryShopRedrawTip GetRedrawTip() { }

	// RVA: 0x4AFE508 Offset: 0x4AFE508 VA: 0x4AFE508
	public bool HasMysteryShop() { }

	// RVA: 0x4AFE5C0 Offset: 0x4AFE5C0 VA: 0x4AFE5C0
	public void SetExpressionDesc(CSGetMysteryExpressionNewRes res) { }

	// RVA: 0x4AFE6B4 Offset: 0x4AFE6B4 VA: 0x4AFE6B4
	public void RequestGetShopInfo(bool forceRefresh = false) { }

	// RVA: 0x4AFE930 Offset: 0x4AFE930 VA: 0x4AFE930
	public void RequestPurchase(MysteryPoolStoreItemNew item, uint cnt) { }

	// RVA: 0x4AFEED0 Offset: 0x4AFEED0 VA: 0x4AFEED0
	private bool IsGrandAwardStore(uint storeId) { }

	// RVA: 0x4AFEFF4 Offset: 0x4AFEFF4 VA: 0x4AFEFF4
	private MysteryPoolStoreItemNew FindStoreItem(uint storeId) { }

	// RVA: 0x4AFF094 Offset: 0x4AFF094 VA: 0x4AFF094
	private MysteryPoolStoreItemNew FindStoreItemInList(List<MysteryPoolStoreItemNew> list, uint storeId) { }

	// RVA: 0x4AFF1BC Offset: 0x4AFF1BC VA: 0x4AFF1BC
	private bool CheckIsBigAward(uint itemId) { }

	// RVA: 0x4AFF2BC Offset: 0x4AFF2BC VA: 0x4AFF2BC
	public void RequestGetProbability(bool forceRefresh = false) { }

	[IDTag(1)]
	// RVA: 0x4AFF594 Offset: 0x4AFF594 VA: 0x4AFF594
	public void RequestMysteryShopLuckyDraw(HttpManager.Priority priority = 0) { }

	// RVA: 0x4AFFB50 Offset: 0x4AFFB50 VA: 0x4AFFB50
	public void RequestMysteryShopLuckyDrawNew(HttpManager.Priority priority = 0) { }

	[IDTag(0)]
	// RVA: 0x4AFF608 Offset: 0x4AFF608 VA: 0x4AFF608
	private void RequestMysteryShopLuckyDraw(uint entryFrom, uint propID, HttpManager.Priority priority) { }

	// RVA: 0x4AFFBCC Offset: 0x4AFFBCC VA: 0x4AFFBCC
	public void RequestMysteryShopShare() { }

	// RVA: 0x4AFFE50 Offset: 0x4AFFE50 VA: 0x4AFFE50
	private bool HasCompletedShareActivityTask() { }

	// RVA: 0x4AFFF6C Offset: 0x4AFFF6C VA: 0x4AFFF6C
	public void OnGetShopInfo(CSGetMysteryShopInfoNewRes res) { }

	// RVA: 0x4B000D4 Offset: 0x4B000D4 VA: 0x4B000D4
	public void ResortDisplayItems() { }

	// RVA: 0x4B00418 Offset: 0x4B00418 VA: 0x4B00418
	private int GetDisplaySortRank(MysteryPoolStoreItemNew item) { }

	// RVA: 0x4B00504 Offset: 0x4B00504 VA: 0x4B00504
	private void OnPurchaseSuccess(MysteryPoolStoreItemNew item, uint count, CSMysteryShopPurchaseNewRes res) { }

	// RVA: 0x4B00750 Offset: 0x4B00750 VA: 0x4B00750
	private void ShowReward(uint itemId, uint count, List<ExchangedAward> awardlist, bool isBigAward, bool isGrandAward) { }

	// RVA: 0x4B00DD4 Offset: 0x4B00DD4 VA: 0x4B00DD4
	public void OnGetProbability(CSGetMysteryShopProbabilityNewRes res) { }

	// RVA: 0x4B00F44 Offset: 0x4B00F44 VA: 0x4B00F44
	private CSGetMysteryShopInfoNewRes EnsureShopInfo() { }

	// RVA: 0x4B0101C Offset: 0x4B0101C VA: 0x4B0101C
	private void OnMysteryShopLuckyDrawSuccess(CSGetMysteryLuckyDrawNewRes res, uint propID) { }

	// RVA: 0x4B01278 Offset: 0x4B01278 VA: 0x4B01278
	private void OnMysteryShopShareSuccess(CSMysteryShopShareRes res) { }

	// RVA: 0x4B01414 Offset: 0x4B01414 VA: 0x4B01414
	public void OnReceiveMysteryShopTaskUpdateNtf(MysteryShopTaskUpdateNTF ntf) { }

	// RVA: 0x4B011BC Offset: 0x4B011BC VA: 0x4B011BC
	private void NotifyShopInfoChangedIfFull() { }

	// RVA: 0x4B0167C Offset: 0x4B0167C VA: 0x4B0167C
	private MysteryShopTask ConvertTask(MysteryShopTask source) { }

	// RVA: 0x4B018E8 Offset: 0x4B018E8 VA: 0x4B018E8
	public void .ctor() { }

	// RVA: 0x4B01960 Offset: 0x4B01960 VA: 0x4B01960
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4B019F4 Offset: 0x4B019F4 VA: 0x4B019F4
	private int <GetSortedLuckyTasks>b__82_0(MysteryShopTask left, MysteryShopTask right) { }

	[CompilerGenerated]
	// RVA: 0x4B01C50 Offset: 0x4B01C50 VA: 0x4B01C50
	private int <ResortDisplayItems>b__136_0(KeyValuePair<int, MysteryPoolStoreItemNew> a, KeyValuePair<int, MysteryPoolStoreItemNew> b) { }

	// RVA: 0x4B01D40 Offset: 0x4B01D40 VA: 0x4B01D40
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMysteryShopTaskType // TypeDefIndex: 26655
{

	// Fields
	public uint value__; // 0x0
	public const UIModelMysteryShop.EMysteryShopTaskType None = 0;
	public const UIModelMysteryShop.EMysteryShopTaskType ShareActivity = 1;
	public const UIModelMysteryShop.EMysteryShopTaskType CostGemsInCurrentActivity = 2;
	public const UIModelMysteryShop.EMysteryShopTaskType CurrentPrimeLevel = 3;
	public const UIModelMysteryShop.EMysteryShopTaskType RecentDiscountActivityPurchase = 4;
	public const UIModelMysteryShop.EMysteryShopTaskType CompleteBrCsRank = 5;
	public const UIModelMysteryShop.EMysteryShopTaskType OnlineMinutes = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MysteryShopDiscountShow // TypeDefIndex: 26656
{

	// Fields
	public int value__; // 0x0
	public const UIModelMysteryShop.MysteryShopDiscountShow None = 0;
	public const UIModelMysteryShop.MysteryShopDiscountShow Better = 1;
	public const UIModelMysteryShop.MysteryShopDiscountShow Highest = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MysteryShopRedrawTip // TypeDefIndex: 26657
{

	// Fields
	public int value__; // 0x0
	public const UIModelMysteryShop.MysteryShopRedrawTip None = 0;
	public const UIModelMysteryShop.MysteryShopRedrawTip ReddotOnly = 1;
	public const UIModelMysteryShop.MysteryShopRedrawTip ReddotWithBubble = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26658
{

	// Fields
	public static readonly UIModelMysteryShop.<>c <>9; // 0x0
	public static Func<MysteryShopChangeSkinData, string> <>9__45_0; // 0x8
	public static Func<MysteryShopChangeSkinData, string> <>9__46_0; // 0x10
	public static Func<MysteryShopChangeSkinData, string> <>9__47_0; // 0x18
	public static Func<MysteryShopChangeSkinData, string> <>9__48_0; // 0x20
	public static Func<MysteryShopChangeSkinData, string> <>9__49_0; // 0x28
	public static Func<MysteryShopChangeSkinData, string> <>9__50_0; // 0x30
	public static Func<MysteryShopChangeSkinData, string> <>9__51_0; // 0x38

	// Methods

	// RVA: 0x4B01D48 Offset: 0x4B01D48 VA: 0x4B01D48
	private static void .cctor() { }

	// RVA: 0x4B01DAC Offset: 0x4B01DAC VA: 0x4B01DAC
	public void .ctor() { }

	// RVA: 0x4B01DB4 Offset: 0x4B01DB4 VA: 0x4B01DB4
	internal string <GetTitleVFXResId>b__45_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01DCC Offset: 0x4B01DCC VA: 0x4B01DCC
	internal string <GetBackgroundVFXResId>b__46_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01DE4 Offset: 0x4B01DE4 VA: 0x4B01DE4
	internal string <GetLobbyEntranceVFXResId>b__47_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01DFC Offset: 0x4B01DFC VA: 0x4B01DFC
	internal string <GetLobbyEntranceChangeVFXResId>b__48_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01E14 Offset: 0x4B01E14 VA: 0x4B01E14
	internal string <GetGrandPrizeBackVFXResId>b__49_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01E2C Offset: 0x4B01E2C VA: 0x4B01E2C
	internal string <GetDiscountBannerVFXResId>b__50_0(MysteryShopChangeSkinData skin) { }

	// RVA: 0x4B01E44 Offset: 0x4B01E44 VA: 0x4B01E44
	internal string <GetModelChangeVFXResId>b__51_0(MysteryShopChangeSkinData skin) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 26659
{

	// Fields
	public UIModelMysteryShop <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4AFE928 Offset: 0x4AFE928 VA: 0x4AFE928
	public void .ctor() { }

	// RVA: 0x4B01E5C Offset: 0x4B01E5C VA: 0x4B01E5C
	internal void <RequestGetShopInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 26660
{

	// Fields
	public UIModelMysteryShop <>4__this; // 0x10
	public string cmd; // 0x18
	public MysteryPoolStoreItemNew item; // 0x20
	public uint cnt; // 0x28

	// Methods

	// RVA: 0x4AFEEC8 Offset: 0x4AFEEC8 VA: 0x4AFEEC8
	public void .ctor() { }

	// RVA: 0x4B01F30 Offset: 0x4B01F30 VA: 0x4B01F30
	internal void <RequestPurchase>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 26661
{

	// Fields
	public UIModelMysteryShop <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4AFF58C Offset: 0x4AFF58C VA: 0x4AFF58C
	public void .ctor() { }

	// RVA: 0x4B0200C Offset: 0x4B0200C VA: 0x4B0200C
	internal void <RequestGetProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 26662
{

	// Fields
	public UIModelMysteryShop <>4__this; // 0x10
	public string cmd; // 0x18
	public CSGetMysteryLuckyDrawNewReq req; // 0x20
	public uint propID; // 0x28

	// Methods

	// RVA: 0x4AFFBC4 Offset: 0x4AFFBC4 VA: 0x4AFFBC4
	public void .ctor() { }

	// RVA: 0x4B020E0 Offset: 0x4B020E0 VA: 0x4B020E0
	internal void <RequestMysteryShopLuckyDraw>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 26663
{

	// Fields
	public UIModelMysteryShop <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4AFFE48 Offset: 0x4AFFE48 VA: 0x4AFFE48
	public void .ctor() { }

	// RVA: 0x4B027EC Offset: 0x4B027EC VA: 0x4B027EC
	internal void <RequestMysteryShopShare>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 26664
{

	// Fields
	public bool closeActionInvoked; // 0x10
	public bool isGrandAward; // 0x11
	public UIModelMysteryShop <>4__this; // 0x18

	// Methods

	// RVA: 0x4B00DCC Offset: 0x4B00DCC VA: 0x4B00DCC
	public void .ctor() { }

	// RVA: 0x4B028C0 Offset: 0x4B028C0 VA: 0x4B028C0
	internal void <ShowReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 26665
{

	// Fields
	public uint changeSkinType; // 0x10

	// Methods

	// RVA: 0x4AF9000 Offset: 0x4AF9000 VA: 0x4AF9000
	public void .ctor() { }

	// RVA: 0x4B0295C Offset: 0x4B0295C VA: 0x4B0295C
	internal bool <GetChangeSkinData>b__0(MysteryShopChangeSkinData data) { }
}
