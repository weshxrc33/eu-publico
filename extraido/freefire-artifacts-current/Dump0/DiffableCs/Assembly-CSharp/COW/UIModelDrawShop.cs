// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelDrawShop : UIBaseModel // TypeDefIndex: 24843
{

	// Fields
	private const string Prefs_GuestFreeDrawIntercepted = "DrawShopGuestFreeDrawIntercepted_{0}_{1}_{2}";
	private readonly HashSet<uint> m_DismissedGuestFreeDraws; // 0x20
	private ulong m_GuestFreeDrawAccountId; // 0x28
	public const int QUALITY_LOW = 0;
	public const int QUALITY_MIDDLE = 1;
	public const int QUALITY_HIGH = 2;
	public const uint PropID_DrawShopDescUpdate = 2;
	public const uint PropID_DrawShopInfoUpdate = 4;
	public const uint PropID_DrawShopDrawSuccess = 8;
	public const uint PropID_DrawShopDrawFailed = 16;
	public const uint PropID_DrawShopRedDot = 32;
	public const uint PropID_DrawShopTokenUpdate = 64;
	public const uint PropID_DrawShopTabChange = 128;
	public const uint PropID_DrawShopTokenRewardClaimed = 256;
	public const uint PropID_DrawShopExchangeSuccess = 512;
	public const uint PropID_DrawShopDiscountUpdate = 1024;
	public const uint PropID_DrawShopRewardWndClosed = 2048;
	public const uint PropID_DrawShopProbabilityUpdate = 4096;
	public const uint PropID_DrawShopWheelProbabilityUpdate = 8192;
	public const uint PropID_DrawShopTowerProbabilityUpdate = 16384;
	public const int CDNType_MainBg = 60001;
	public const int CDNType_TabIcon = 60002;
	public const int CDNType_TitleBanner = 60003;
	public const int CDNType_RewardPreview = 60004;
	public const int CDNType_LobbyEntrance = 60005;
	public const string ANIM_MAIN_ENTER = "UIDrawShop_Main_Enter";
	public const string ANIM_MAIN_EXIT = "UIDrawShop_Main_Exit";
	public const string ANIM_DRAW_SINGLE = "UIDrawShop_Draw_Single";
	public const string ANIM_DRAW_MULTI = "UIDrawShop_Draw_Multi";
	public const string ANIM_REWARD_SHOW = "UIDrawShop_Reward_Show";
	public const string ANIM_TAB_SWITCH = "UIDrawShop_Tab_Switch";
	public const string ANIM_TOKEN_PROGRESS = "UIDrawShop_Token_Progress";
	public const string LOC_TITLE = "TXT_DRAWSHOP_TITLE";
	public const string LOC_DRAW_SINGLE = "TXT_DRAWSHOP_DRAW_SINGLE";
	public const string LOC_DRAW_MULTI = "TXT_DRAWSHOP_DRAW_MULTI";
	public const string LOC_FREE = "TXT_DRAWSHOP_FREE";
	public const string LOC_TOKEN_INSUFFICIENT = "TXT_DRAWSHOP_TOKEN_INSUFFICIENT";
	public const string LOC_REWARD_CLAIMED = "TXT_DRAWSHOP_REWARD_CLAIMED";
	public const string LOC_RULES_TITLE = "TXT_DRAWSHOP_RULES_TITLE";
	public const string LOC_GUARANTEE_DESC = "TXT_DRAWSHOP_GUARANTEE_DESC";
	public const string LOC_EXCHANGE_TITLE = "TXT_DRAWSHOP_EXCHANGE_TITLE";
	public const string LOC_TOKEN_PROGRESS_TITLE = "TXT_DRAWSHOP_TOKEN_PROGRESS_TITLE";
	public const uint MAX_TAB_COUNT = 6;
	public const float DRAW_ANIM_DURATION = 2;
	public const float REWARD_SHOW_DELAY = 0.5;
	public const uint ENDING_SOON_THRESHOLD = 86400;
	public const uint FREE_CD_DEFAULT = 86400;
	public const bool ENABLE_LOCAL_CARD_POOL_VFX_FALLBACK = true;
	public const string LOCAL_BIG_PRIZE_UIFX = "UIFX_DRAWSHOPWHEEL_BIGPRIZE";
	public const string LOCAL_BIG_PRIZE_PRIMARY_UIFX = "UIFX_DRAWSHOP_CARDPOOLITEM_COMMON_BOOM";
	public const string LOCAL_BIG_PRIZE_SECONDARY_UIFX = "UIFX_DRAWSHOP_CARDPOOLITEM_COMMON_GLOW";
	public const string LOCAL_COMPLETION_UIFX = "UIFX_DRAWSHOP_CARDPOOLITEM_COMMON_DOWN";
	public const string LOCAL_SWEEP_LIGHT_UIFX = "UIFX_DRAWSHOPWHEEL_PRIZE_SAOGUANG";
	public const string LOCAL_SELECTED_UIFX = "UIFX_DRAWSHOPWHEEL_PRIZE_SELECT";
	public const string BR_SELECTED_SPRITE = "FF_UI_BR_select";
	public const string BR_OWNED_SPRITE = "FF_UI_BR_Owned";
	public static readonly string[] SELECTED_STATE_SKIN_SPRITE_LIST; // 0x0
	public static readonly string[] OWNED_STATE_SKIN_SPRITE_LIST; // 0x8
	public static readonly UIModelDrawShop.CardPoolQualitySkinData[] BR_QUALITY_SKIN_DATA_LIST; // 0x10
	private const string PREFS_SHOWN_TUTORIAL = "DrawShop_ShownTutorial_{0}_{1}";
	private const string PREFS_LAST_SELECTED_TAB = "DrawShop_LastSelectedTab_{0}";
	public const string PREFS_DRAWSHOP_PRIME_TIPS_DAILY_SHOW_KEY = "DrawShopPrimeTipsDailyShowStamp_{0}_{1}";
	public const string PREFS_DRAWSHOP_UNLIMITED_FIRST_ENTRANCE_SHOWN = "DrawShop_UnlimitedFirstEntranceShown_{0}_{1}";
	public const string DRAWSHOP_UNLIMITED_EXCHANGE_DAILY_KEY = "DrawShop_Unlimited_Exchange_Daily_{0}_{1}";
	public const string PREFS_SHOW_ANIM_KEY = "ShowCGVideo_DrawShop_{0}_{1}";
	public const string PREFS_DRAWSHOP_UNLIMITED_NO_SHOW_ANIMATION = "DrawShop_Unlimited_NoShowAnimation_{0}";
	public const string CSV_KEY_DRAWSHOP_TYPE = "DrawShopType";
	public const string CSV_KEY_DRAWSHOP_DISCOUNT = "DrawShopDiscount";
	public const string CSV_KEY_DRAWSHOP_GOODS = "DrawShopGoods";
	public const string CSV_KEY_DRAWSHOP_TOKEN_REWARD = "DrawShopTokenReward";
	public const string CSV_KEY_DRAWSHOP_EXCHANGE = "DrawShopExchange";
	public const string CSV_KEY_DRAWSHOP_CHANGE_SKIN = "DrawShopChangeSkin";
	private Dictionary<uint, UIModelDrawShop.DrawShopContentDataBase> m_DrawShopContentDataDict; // 0x30
	private HashSet<uint> m_RarePreOwnedSnapshot; // 0x38
	private bool m_HasFreeChance; // 0x40
	private bool m_HasClaimableReward; // 0x41
	private Dictionary<uint, int> m_LimitedPoolSelectedDropItemIndex; // 0x48
	private Dictionary<int, string> m_CDNUrlCache; // 0x50
	private bool m_NoShowConfirmWnd; // 0x58
	private bool m_NoShowLimitedConfirmWnd; // 0x59
	private bool m_NoShowDrawAnimation; // 0x5A
	private string m_NoShowDrawAnimationPrefsKey; // 0x60
	private const string JackpotOwnedBuyConfirmTextKey = "T_55_ZT_GACHA_BUY_CONFIRM";
	private bool m_IsDescFetched; // 0x68
	private bool m_IsInfoFetched; // 0x69
	private bool m_IsRequestingDraw; // 0x6A
	private bool m_IsRequestingAccountInfo; // 0x6B
	private double m_LastRequestTimestamp; // 0x70
	private uint m_LastTowerTokenPurchaseCount; // 0x78
	private List<ExchangedAward> m_LastTowerExchangedAwards; // 0x80
	private uint m_LastTowerClaimedAwardId; // 0x88
	private Dictionary<uint, CSDrawShopGetLimitedPoolProbabilityRes> m_LimitedPoolProbabilityCache; // 0x90
	private Dictionary<uint, CSDrawShopGetWheelProbabilityRes> m_WheelProbabilityCache; // 0x98
	private Dictionary<uint, CSDrawShopGetTowerProbabilityRes> m_TowerProbabilityCache; // 0xA0
	private Dictionary<uint, uint> m_TowerProbabilityCacheTokenSnapshot; // 0xA8

	// Properties
	public bool NoShowConfirmWnd { get; set; }
	public bool NoShowLimitedConfirmWnd { get; set; }
	public bool NoShowDrawAnimation { get; set; }
	public bool IsDataReady { get; }
	public bool IsRequestingDraw { get; }
	public uint LastTowerTokenPurchaseCount { get; }
	public List<ExchangedAward> LastTowerExchangedAwards { get; }
	public uint LastTowerClaimedAwardId { get; }

	// Methods

	// RVA: 0x44FAAF8 Offset: 0x44FAAF8 VA: 0x44FAAF8
	private static string GetGuestFreeDrawInterceptionKey(uint chestId) { }

	// RVA: 0x44FAC30 Offset: 0x44FAC30 VA: 0x44FAC30
	private static bool WasGuestFreeDrawIntercepted(uint chestId) { }

	// RVA: 0x44FAD24 Offset: 0x44FAD24 VA: 0x44FAD24
	private static void PersistGuestFreeDrawInterception(uint chestId) { }

	// RVA: 0x44FAE4C Offset: 0x44FAE4C VA: 0x44FAE4C
	private bool IsGuestFreeDrawRestricted(uint chestId) { }

	// RVA: 0x44FB0C8 Offset: 0x44FB0C8 VA: 0x44FB0C8
	public bool ShouldHideGuestFreeDraw(uint chestId) { }

	// RVA: 0x44FB1D0 Offset: 0x44FB1D0 VA: 0x44FB1D0
	private bool ShouldSkipGuestCountDiscount(uint chestId, uint price) { }

	// RVA: 0x44FB270 Offset: 0x44FB270 VA: 0x44FB270
	public bool TryShowGuestFreeDrawBind(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FC028 Offset: 0x44FC028 VA: 0x44FC028
	private void ShowGuestFreeDrawBind(uint chestId) { }

	// RVA: 0x44FB4A4 Offset: 0x44FB4A4 VA: 0x44FB4A4
	private void LogGuestFreeDrawState(uint chestId, string stage, string details) { }

	// RVA: 0x44FC2C0 Offset: 0x44FC2C0 VA: 0x44FC2C0 Slot: 4
	public override void Init() { }

	// RVA: 0x44FC508 Offset: 0x44FC508 VA: 0x44FC508 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44FC704 Offset: 0x44FC704 VA: 0x44FC704 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44FC4AC Offset: 0x44FC4AC VA: 0x44FC4AC
	private void RegisterEvents() { }

	// RVA: 0x44FC5C0 Offset: 0x44FC5C0 VA: 0x44FC5C0
	private void UnregisterEvents() { }

	// RVA: 0x44FC764 Offset: 0x44FC764 VA: 0x44FC764
	public bool HasRedDot() { }

	// RVA: 0x44FC7E4 Offset: 0x44FC7E4 VA: 0x44FC7E4
	public void ShowInsufficientMainCurrencyHint(uint drawShopId, uint requiredAmount, string message = "", string title = "", string okText = "") { }

	// RVA: 0x44FCAB0 Offset: 0x44FCAB0 VA: 0x44FCAB0
	public bool HasFreeDiscount(uint chestId) { }

	// RVA: 0x44FCD8C Offset: 0x44FCD8C VA: 0x44FCD8C
	public void ClaimTowerReward(uint shopId, uint cdtValue) { }

	// RVA: 0x44FD07C Offset: 0x44FD07C VA: 0x44FD07C
	public bool GetLobbyEntranceData(out uint chestId, out ulong remainingTime, out bool hasFree) { }

	// RVA: 0x44FD8E8 Offset: 0x44FD8E8 VA: 0x44FD8E8
	public bool ShouldShowLobbyEntrance() { }

	// RVA: 0x44FD970 Offset: 0x44FD970 VA: 0x44FD970
	public uint GetLobbyEntranceDrawShopId() { }

	// RVA: 0x44FDA04 Offset: 0x44FDA04 VA: 0x44FDA04
	public UIModelDrawShop.UnlimitedDiscountResult CalcUnlimitedDiscountResult(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FE7FC Offset: 0x44FE7FC VA: 0x44FE7FC
	public UIModelDrawShop.UnlimitedMixedPurchaseResult CalcUnlimitedMixedPurchaseResult(uint chestId, int exchangeIndex) { }

	// RVA: 0x44FCB60 Offset: 0x44FCB60 VA: 0x44FCB60
	public UIModelDrawShop.EDrawShopBuyBtnState CalcUnlimitedBuyBtnState(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FBCA8 Offset: 0x44FBCA8 VA: 0x44FBCA8
	public UIModelDrawShop.DrawShopPurchaseParams BuildUnlimitedPurchaseParams(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, uint selectedItemIndex = 0) { }

	// RVA: 0x44FED34 Offset: 0x44FED34 VA: 0x44FED34
	public bool CheckUnlimitedCurrencyEnough(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FF074 Offset: 0x44FF074 VA: 0x44FF074
	public bool CheckUnlimitedCouponEnough(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FDE88 Offset: 0x44FDE88 VA: 0x44FDE88
	private DrawShopWheelDiscountDesc GetUnlimitedActiveDiscountDesc(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FE404 Offset: 0x44FE404 VA: 0x44FE404
	private DrawShopWheelDiscountDesc GetUnlimitedTowerActiveDiscountDesc(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FE5D4 Offset: 0x44FE5D4 VA: 0x44FE5D4
	private uint GetUnlimitedDiscountUsedCount(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopDiscountType discountType) { }

	// RVA: 0x44FE6E8 Offset: 0x44FE6E8 VA: 0x44FE6E8
	private uint GetUnlimitedTowerDiscountUsedCount(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopDiscountType discountType) { }

	// RVA: 0x44FF268 Offset: 0x44FF268 VA: 0x44FF268
	private uint GetDailyDiscountUsedCount(uint count, long lastTime) { }

	// RVA: 0x44FE56C Offset: 0x44FE56C VA: 0x44FE56C
	private UIModelDrawShop.EDrawShopDiscountType ConvertProtoDiscountType(EDrawShop.DiscountType protoType) { }

	// RVA: 0x44FEBFC Offset: 0x44FEBFC VA: 0x44FEBFC
	private bool IsStateFree(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x44FEC64 Offset: 0x44FEC64 VA: 0x44FEC64
	private bool IsStateCouponOnly(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x44FECCC Offset: 0x44FECCC VA: 0x44FECCC
	private bool IsStateMixed(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x44FF338 Offset: 0x44FF338 VA: 0x44FF338
	public bool CheckRareItemsAvailable(uint chestId) { }

	// RVA: 0x44FF404 Offset: 0x44FF404 VA: 0x44FF404
	private bool CheckWheelRareItemsAvailable(UIModelDrawShop.DrawShopWheelContentData wheelData) { }

	// RVA: 0x44FFC2C Offset: 0x44FFC2C VA: 0x44FFC2C
	private bool IsWheelRareItemUnavailable(PBAccountDrawShopWheelInfo infoData, ClientDrawShopWheelGoodsDesc goods, UIModelGacha modelGacha) { }

	// RVA: 0x44FF7F4 Offset: 0x44FF7F4 VA: 0x44FF7F4
	private bool CheckTowerRareItemsAvailable(UIModelDrawShop.DrawShopTowerContentData towerData) { }

	// RVA: 0x44FFD48 Offset: 0x44FFD48 VA: 0x44FFD48
	private bool IsTowerRareItemUnavailable(PBAccountDrawShopTowerInfo infoData, ClientDrawShopTowerGoodsDesc goods, UIModelGacha modelGacha) { }

	// RVA: 0x44FFDC8 Offset: 0x44FFDC8 VA: 0x44FFDC8
	public uint GetTowerTokenItemId(uint chestId) { }

	// RVA: 0x44FFF88 Offset: 0x44FFF88 VA: 0x44FFF88
	public uint GetTowerTokenGoodsId(uint chestId) { }

	// RVA: 0x4500148 Offset: 0x4500148 VA: 0x4500148
	public uint GetTokenInCardPool(uint chestId) { }

	// RVA: 0x4500240 Offset: 0x4500240 VA: 0x4500240
	public bool get_NoShowConfirmWnd() { }

	// RVA: 0x4500298 Offset: 0x4500298 VA: 0x4500298
	public void set_NoShowConfirmWnd(bool value) { }

	// RVA: 0x45002F8 Offset: 0x45002F8 VA: 0x45002F8
	public bool get_NoShowLimitedConfirmWnd() { }

	// RVA: 0x4500350 Offset: 0x4500350 VA: 0x4500350
	public void set_NoShowLimitedConfirmWnd(bool value) { }

	// RVA: 0x45003B0 Offset: 0x45003B0 VA: 0x45003B0
	public bool get_NoShowDrawAnimation() { }

	// RVA: 0x4500490 Offset: 0x4500490 VA: 0x4500490
	public void set_NoShowDrawAnimation(bool value) { }

	// RVA: 0x44FC358 Offset: 0x44FC358 VA: 0x44FC358
	private void InitData() { }

	// RVA: 0x44FC61C Offset: 0x44FC61C VA: 0x44FC61C
	private void ClearAllData() { }

	// RVA: 0x44FB00C Offset: 0x44FB00C VA: 0x44FB00C
	public UIModelDrawShop.DrawShopContentDataBase GetContentData(uint drawShopId) { }

	// RVA: 0x44FDD6C Offset: 0x44FDD6C VA: 0x44FDD6C
	public UIModelDrawShop.DrawShopWheelContentData GetWheelContentData(uint drawShopId) { }

	// RVA: 0x44FE2E8 Offset: 0x44FE2E8 VA: 0x44FE2E8
	public UIModelDrawShop.DrawShopTowerContentData GetTowerContentData(uint drawShopId) { }

	// RVA: 0x4500628 Offset: 0x4500628 VA: 0x4500628
	public UIModelDrawShop.DrawShopLimitedPoolContentData GetLimitedPoolContentData(uint drawShopId) { }

	// RVA: 0x4500744 Offset: 0x4500744 VA: 0x4500744
	public void SetLimitedPoolSelectedDropItemIndex(uint drawShopId, int dropItemIndex) { }

	// RVA: 0x45007F0 Offset: 0x45007F0 VA: 0x45007F0
	public int GetLimitedPoolSelectedDropItemIndex(uint drawShopId) { }

	// RVA: 0x45008B4 Offset: 0x45008B4 VA: 0x45008B4
	public void ClearLimitedPoolSelectedDropItemIndex(uint drawShopId) { }

	// RVA: 0x4500954 Offset: 0x4500954 VA: 0x4500954
	public List<UIModelDrawShop.DrawShopContentDataBase> GetAllActiveContentData() { }

	// RVA: 0x44FD298 Offset: 0x44FD298 VA: 0x44FD298
	public List<UIModelDrawShop.DrawShopContentDataBase> GetAllContentDataForDisplay(bool useCache = false, bool requireInfo = true) { }

	// RVA: 0x44FC250 Offset: 0x44FC250 VA: 0x44FC250
	public UIModelDrawShop.DrawShopUniversalData GetUniversalData(uint chestId) { }

	// RVA: 0x44FC9E4 Offset: 0x44FC9E4 VA: 0x44FC9E4
	public UIModelDrawShop.EDrawShopCoinType GetCoinType(uint chestId) { }

	// RVA: 0x4500D28 Offset: 0x4500D28 VA: 0x4500D28
	public EInventory.AwardType GetCurrencyAwardType(uint chestId) { }

	// RVA: 0x4500D9C Offset: 0x4500D9C VA: 0x4500D9C
	public uint GetUserCurrencyCount(uint chestId) { }

	// RVA: 0x4500EA8 Offset: 0x4500EA8 VA: 0x4500EA8
	public uint GetUserPayableCurrencyCount(uint chestId) { }

	// RVA: 0x4500F9C Offset: 0x4500F9C VA: 0x4500F9C
	public bool IsUserCurrencyEnough(uint chestId, uint cost) { }

	// RVA: 0x4501020 Offset: 0x4501020 VA: 0x4501020
	public int GetChestCount() { }

	// RVA: 0x45010AC Offset: 0x45010AC VA: 0x45010AC
	public UIModelDrawShop.DrawShopContentDataBase GetContentDataByIndex(int index) { }

	// RVA: 0x4501188 Offset: 0x4501188 VA: 0x4501188
	public UIModelDrawShop.DrawShopContentDataBase GetDefaultContentData() { }

	// RVA: 0x44FB9AC Offset: 0x44FB9AC VA: 0x44FB9AC
	public UIModelDrawShop.EDrawShopType GetChestType(uint chestId) { }

	// RVA: 0x4501480 Offset: 0x4501480 VA: 0x4501480
	public bool IsJackpotOwnedConfirmSkipToday() { }

	// RVA: 0x4501538 Offset: 0x4501538 VA: 0x4501538
	public void SetJackpotOwnedConfirmSkipToday() { }

	// RVA: 0x45015F0 Offset: 0x45015F0 VA: 0x45015F0
	public bool IsAllJackpotOwned(uint drawShopId) { }

	// RVA: 0x4501DA8 Offset: 0x4501DA8 VA: 0x4501DA8
	public string GetJackpotOwnedConfirmTextKey(uint drawShopId) { }

	// RVA: 0x4501828 Offset: 0x4501828 VA: 0x4501828
	private bool IsAllWheelJackpotOwned(UIModelDrawShop.DrawShopWheelContentData wheelData, UIModelGacha modelGacha) { }

	// RVA: 0x45019A4 Offset: 0x45019A4 VA: 0x45019A4
	private bool IsAllTowerJackpotOwned(UIModelDrawShop.DrawShopTowerContentData towerData, UIModelGacha modelGacha) { }

	// RVA: 0x4501B38 Offset: 0x4501B38 VA: 0x4501B38
	private bool IsAllLimitedPoolJackpotOwned(UIModelDrawShop.DrawShopLimitedPoolContentData limitedData, UIModelGacha modelGacha) { }

	// RVA: 0x4501E7C Offset: 0x4501E7C VA: 0x4501E7C
	public bool IsNoShowDrawAnimationSupported(uint chestId) { }

	// RVA: 0x4501F40 Offset: 0x4501F40 VA: 0x4501F40
	public bool ShouldNoShowDrawAnimation(uint chestId) { }

	// RVA: 0x4500410 Offset: 0x4500410 VA: 0x4500410
	private void EnsureNoShowDrawAnimationLoaded() { }

	// RVA: 0x4500550 Offset: 0x4500550 VA: 0x4500550
	private void LoadNoShowDrawAnimation() { }

	// RVA: 0x4501FF4 Offset: 0x4501FF4 VA: 0x4501FF4
	private string GetNoShowDrawAnimationPrefsKey() { }

	// RVA: 0x45020DC Offset: 0x45020DC VA: 0x45020DC
	public bool HasActiveDiscount(uint chestId) { }

	// RVA: 0x4502178 Offset: 0x4502178 VA: 0x4502178
	public uint GetDiscountPrice(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x4502454 Offset: 0x4502454 VA: 0x4502454
	public bool IsDiscountAvailable(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x45022F4 Offset: 0x45022F4 VA: 0x45022F4
	public uint GetDiscountUsedCount(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x45026C4 Offset: 0x45026C4 VA: 0x45026C4
	public bool IsGoodsRemovable(uint chestId, uint goodsId) { }

	// RVA: 0x4502780 Offset: 0x4502780 VA: 0x4502780
	public bool IsItemNeedShowMax1(uint chestId, uint goodsId) { }

	// RVA: 0x450283C Offset: 0x450283C VA: 0x450283C
	public DrawShopLimitedPoolSettingDesc GetLimitedPoolSettingDesc(uint drawShopId) { }

	// RVA: 0x45028AC Offset: 0x45028AC VA: 0x45028AC
	public DrawShopLimitedPoolChangeSkinDesc GetLimitedPoolChangeSkinDesc(uint drawShopId) { }

	// RVA: 0x450291C Offset: 0x450291C VA: 0x450291C
	public DrawShopWheelChangeSkinDesc GetUnlimitedWheelChangeSkinDesc(uint drawShopId) { }

	// RVA: 0x450298C Offset: 0x450298C VA: 0x450298C
	public DrawShopTowerChangeSkinDesc GetTowerChangeSkinDesc(uint drawShopId) { }

	// RVA: 0x45029FC Offset: 0x45029FC VA: 0x45029FC
	public List<DrawShopWheelExchangeDesc> GetUnlimitedWheelExchangeDescList(uint drawShopId) { }

	// RVA: 0x4502ADC Offset: 0x4502ADC VA: 0x4502ADC
	public List<uint> GetExchangeTokenIds(uint drawShopId) { }

	// RVA: 0x4502EBC Offset: 0x4502EBC VA: 0x4502EBC
	public DrawShopTowerChangeSkinDesc GetUnlimitedTowerChangeSkinDesc(uint drawShopId) { }

	// RVA: 0x4502F2C Offset: 0x4502F2C VA: 0x4502F2C
	public string GetTitleCDNUrl(string titleCdn, string language) { }

	// RVA: 0x4503160 Offset: 0x4503160 VA: 0x4503160
	public string GetCDNUrl(string cdnUrl) { }

	// RVA: 0x45025E4 Offset: 0x45025E4 VA: 0x45025E4
	public PBAccountDrawShopWheelInfo GetWheelInfoData(uint chestId) { }

	// RVA: 0x4502654 Offset: 0x4502654 VA: 0x4502654
	public PBAccountDrawShopTowerInfo GetTowerInfoData(uint chestId) { }

	// RVA: 0x4503210 Offset: 0x4503210 VA: 0x4503210
	public uint GetDrawCount(uint chestId) { }

	// RVA: 0x4503318 Offset: 0x4503318 VA: 0x4503318
	public ulong GetLastFreeTime(uint chestId) { }

	// RVA: 0x4503428 Offset: 0x4503428 VA: 0x4503428
	public UIModelDrawShop.DrawShopInfoData GetChestInfo(uint chestId) { }

	// RVA: 0x44FD748 Offset: 0x44FD748 VA: 0x44FD748
	public bool HasFreeChance(uint chestId) { }

	// RVA: 0x450370C Offset: 0x450370C VA: 0x450370C
	public bool HasAnyRedPoint(uint chestId) { }

	// RVA: 0x45037A0 Offset: 0x45037A0 VA: 0x45037A0
	public int GetRedDrawShopLobbyLeftEntrancePointCount() { }

	// RVA: 0x4503954 Offset: 0x4503954 VA: 0x4503954
	public int GetRedDrawShopLobbyRevenueEntrancePointCount() { }

	// RVA: 0x4503A68 Offset: 0x4503A68 VA: 0x4503A68
	public uint GetActualPrice(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x4503BE0 Offset: 0x4503BE0 VA: 0x4503BE0
	public uint GetOriginalPrice(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x44FEA1C Offset: 0x44FEA1C VA: 0x44FEA1C
	public uint GetTokenCount(uint chestId, int exchangeIndex = 1) { }

	// RVA: 0x4503CCC Offset: 0x4503CCC VA: 0x4503CCC
	public List<KeyValuePair<uint, uint>> GetTokenItemList(uint chestId, int exchangeIndex = 1) { }

	// RVA: 0x4503FF8 Offset: 0x4503FF8 VA: 0x4503FF8
	public ulong GetRemainingTime(uint chestId) { }

	// RVA: 0x45040C0 Offset: 0x45040C0 VA: 0x45040C0
	public bool IsItemOwned(uint itemId) { }

	// RVA: 0x4504184 Offset: 0x4504184 VA: 0x4504184
	private bool IsGoodsOwnedForRemoveState(uint itemId) { }

	// RVA: 0x45041FC Offset: 0x45041FC VA: 0x45041FC
	public bool IsItemNeedShowRemoved(uint chestId, uint goodsId) { }

	// RVA: 0x45042C8 Offset: 0x45042C8 VA: 0x45042C8
	public bool IsItemNeedShowFinished(uint chestId, uint itemId) { }

	// RVA: 0x4504394 Offset: 0x4504394 VA: 0x4504394
	public bool IsItemNeedShowObtained(uint chestId, uint itemId) { }

	// RVA: 0x450440C Offset: 0x450440C VA: 0x450440C
	public bool TryGetCardPoolGoodsDisplayState(uint chestId, uint goodsId, uint itemId, out bool needShowMax1, out bool needShowOwned) { }

	// RVA: 0x4504C3C Offset: 0x4504C3C VA: 0x4504C3C
	public bool TryGetDrawShopGoodsTagDisplayState(uint chestId, uint goodsId, out bool needShowFinished, out bool needShowObtained, out bool needShowMax1) { }

	// RVA: 0x45045CC Offset: 0x45045CC VA: 0x45045CC
	private bool TryGetDrawShopGoodsStateData(UIModelDrawShop.DrawShopContentDataBase contentData, uint goodsId, out EInventory.AwardType rewardItemType, out uint itemId, out uint itemDuration, out bool isRemoveConfig) { }

	// RVA: 0x4504AD4 Offset: 0x4504AD4 VA: 0x4504AD4
	private bool IsGoodsInCurrentDrawShopPool(UIModelDrawShop.DrawShopContentDataBase contentData, uint goodsId) { }

	// RVA: 0x4504960 Offset: 0x4504960 VA: 0x4504960
	private bool IsGoodsRemovedByDrawShopInfo(UIModelDrawShop.DrawShopContentDataBase contentData, uint goodsId) { }

	// RVA: 0x4504E54 Offset: 0x4504E54 VA: 0x4504E54
	private bool ContainsId(IEnumerable<uint> ids, uint targetId) { }

	// RVA: 0x45051AC Offset: 0x45051AC VA: 0x45051AC
	public bool IsItemRareInDrawShop(uint drawShopId, uint itemId) { }

	// RVA: 0x4505260 Offset: 0x4505260 VA: 0x4505260
	public bool IsItemRemovedInDrawShop(uint drawShopId, uint itemId) { }

	// RVA: 0x450563C Offset: 0x450563C VA: 0x450563C
	public string GetTabCDNUrl(uint chestId, UIModelDrawShop.EDrawShopType type) { }

	// RVA: 0x4505824 Offset: 0x4505824 VA: 0x4505824
	public string GetTabBackgroundCDNUrl(uint chestId, UIModelDrawShop.EDrawShopType type) { }

	// RVA: 0x45059B0 Offset: 0x45059B0 VA: 0x45059B0
	public bool get_IsDataReady() { }

	// RVA: 0x4505A2C Offset: 0x4505A2C VA: 0x4505A2C
	public bool get_IsRequestingDraw() { }

	// RVA: 0x4505A8C Offset: 0x4505A8C VA: 0x4505A8C
	public uint get_LastTowerTokenPurchaseCount() { }

	// RVA: 0x4505AE4 Offset: 0x4505AE4 VA: 0x4505AE4
	public List<ExchangedAward> get_LastTowerExchangedAwards() { }

	// RVA: 0x4505B3C Offset: 0x4505B3C VA: 0x4505B3C
	public uint get_LastTowerClaimedAwardId() { }

	// RVA: 0x4505B94 Offset: 0x4505B94 VA: 0x4505B94
	private void ProcessCommonDescRes(List<DrawShopCommonDesc> commonDescs) { }

	// RVA: 0x4505DC4 Offset: 0x4505DC4 VA: 0x4505DC4
	private void ProcessLimitedPoolDescRes(CSGetDrawShopDescRes res) { }

	// RVA: 0x450683C Offset: 0x450683C VA: 0x450683C
	private void ProcessUnlimitedWheelDescRes(CSGetDrawShopDescRes res) { }

	// RVA: 0x4506C60 Offset: 0x4506C60 VA: 0x4506C60
	private void ProcessUnlimitedTowerDescRes(CSGetDrawShopDescRes res) { }

	// RVA: 0x4507084 Offset: 0x4507084 VA: 0x4507084
	public void ProcessDrawShopDescRes(CSGetDrawShopDescRes res) { }

	// RVA: 0x450718C Offset: 0x450718C VA: 0x450718C
	public void RequestDraw(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, uint selectedItemIndex = 0, Action<bool> callback) { }

	// RVA: 0x45072BC Offset: 0x45072BC VA: 0x45072BC
	public void RequestDrawWithParams(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams, Action<bool> callback) { }

	// RVA: 0x4507ACC Offset: 0x4507ACC VA: 0x4507ACC
	private void ProcessWheelDrawRequest(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams, Action<bool> callback) { }

	// RVA: 0x4507D64 Offset: 0x4507D64 VA: 0x4507D64
	private void ProcessTowerDrawRequest(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams, Action<bool> callback) { }

	// RVA: 0x4507FFC Offset: 0x4507FFC VA: 0x4507FFC
	private void ShowDrawRewardPopup(List<ExchangedAward> exchangedAwards, List<ItemTagInfo> tagItems, uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams) { }

	// RVA: 0x4509020 Offset: 0x4509020 VA: 0x4509020
	private void ShowDrawRewardPopupSimple(List<ExchangedAward> exchangedAwards, List<ItemTagInfo> tagItems, uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams) { }

	// RVA: 0x4508210 Offset: 0x4508210 VA: 0x4508210
	private void ShowDrawRewardPopupWithBundleOpen(List<ExchangedAward> exchangedAwards, List<ItemTagInfo> tagItems, uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams) { }

	// RVA: 0x4509E34 Offset: 0x4509E34 VA: 0x4509E34
	public void FillDrawShopRewardInfo(uint drawShopId, CommonRewardItemInfo sourceReward, Dictionary<uint, ItemTagInfo> sourceTags) { }

	// RVA: 0x4509948 Offset: 0x4509948 VA: 0x4509948
	public Dictionary<uint, ItemTagInfo> BuildSourceItemTagMap(List<CommonRewardItemInfo> afterOpenBundleList, List<ItemTagInfo> tagItems) { }

	// RVA: 0x4509FA0 Offset: 0x4509FA0 VA: 0x4509FA0
	private void OnRewardPopupClosed(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.DrawShopPurchaseParams purchaseParams) { }

	// RVA: 0x450A198 Offset: 0x450A198 VA: 0x450A198
	public void RequestPurchaseLimitedPoolItem(uint drawShopId, uint selectedPoolItemId, uint operationType) { }

	// RVA: 0x44FBA1C Offset: 0x44FBA1C VA: 0x44FBA1C
	public DrawShopLimitedPoolPrice CalculateLimitedPoolPrice(uint drawShopId, int turn = 0) { }

	// RVA: 0x450A9B0 Offset: 0x450A9B0 VA: 0x450A9B0
	private void ProcessLimitedPoolPurchaseResponse(uint drawShopId, CSDrawShopPurchaseLimitedPoolItemRes response) { }

	// RVA: 0x450AA54 Offset: 0x450AA54 VA: 0x450AA54
	public void RequestLimitedPoolProbability(uint drawShopId, int probabilityType) { }

	// RVA: 0x450ADF8 Offset: 0x450ADF8 VA: 0x450ADF8
	public void RequestWheelProbability(uint drawShopId, int probabilityType) { }

	// RVA: 0x450B19C Offset: 0x450B19C VA: 0x450B19C
	public void RequestTowerProbability(uint drawShopId, bool showAllProbability = false, int probabilityType = 2) { }

	// RVA: 0x450B5C4 Offset: 0x450B5C4 VA: 0x450B5C4
	public void RequestPurchaseTowerToken(uint shopId, uint purchaseCnt, uint costCurrency, Action<bool> callback) { }

	// RVA: 0x450B910 Offset: 0x450B910 VA: 0x450B910
	private void ProcessPurchaseTowerTokenResult(uint shopId, uint purchaseCnt, CSDrawShopPurchaseTowerTokenRes res) { }

	// RVA: 0x450B9C8 Offset: 0x450B9C8 VA: 0x450B9C8
	private void ShowTowerTokenPurchaseRewardPopup(uint shopId, uint purchaseCnt) { }

	// RVA: 0x44FCE10 Offset: 0x44FCE10 VA: 0x44FCE10
	public void RequestClaimTowerReward(uint shopId, uint cdtValue) { }

	// RVA: 0x450BCDC Offset: 0x450BCDC VA: 0x450BCDC
	private void ProcessClaimTowerRewardResult(uint shopId, uint cdtValue, CSClaimDrawShopTowerRewardRes res) { }

	// RVA: 0x450BDB0 Offset: 0x450BDB0 VA: 0x450BDB0
	private void ShowTowerRewardPopup(uint shopId, uint cdtValue, List<ItemTagInfo> tagItems) { }

	// RVA: 0x450C594 Offset: 0x450C594 VA: 0x450C594
	private void OnTowerRewardPopupClosed(uint shopId, uint cdtValue) { }

	// RVA: 0x450C7A0 Offset: 0x450C7A0 VA: 0x450C7A0
	public void RequestExchange(uint shopId, uint exchangeId, uint exchangeCnt, UIModelDrawShop.DrawShopPurchaseParams purchaseParams, Action<bool> callback) { }

	// RVA: 0x450CA9C Offset: 0x450CA9C VA: 0x450CA9C
	private void ProcessExchangeResult(uint shopId, CSDrawShopWheelExchangeRes exchangeRes) { }

	// RVA: 0x450CB40 Offset: 0x450CB40 VA: 0x450CB40
	private void ShowExchangeRewardPopup(uint shopId, uint exchangeId, uint exchangeCnt, List<ItemTagInfo> tagItems) { }

	// RVA: 0x450CE5C Offset: 0x450CE5C VA: 0x450CE5C
	public void RequestAccountDrawShopInfo(HttpManager.EHttpChannel channel = 0, bool showLoading = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0, bool sendImmediately = false, bool needRefreshNowGachaView = false, Action<bool> callback) { }

	// RVA: 0x450D144 Offset: 0x450D144 VA: 0x450D144
	private void ProcessAccountDrawShopInfoRes(CSGetAccountDrawShopInfoRes res) { }

	// RVA: 0x450C3DC Offset: 0x450C3DC VA: 0x450C3DC
	private void FillLaunchTagFromTagItems(CommonRewardItemInfo rewardInfo, List<ItemTagInfo> tagItems) { }

	// RVA: 0x4507864 Offset: 0x4507864 VA: 0x4507864
	private void SnapshotRarePreOwned(uint chestId) { }

	// RVA: 0x450D61C Offset: 0x450D61C VA: 0x450D61C
	public bool IsRarePreOwned(uint itemId) { }

	// RVA: 0x450959C Offset: 0x450959C VA: 0x450959C
	private bool CheckAnyWeaponBecamePermanent(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x450D6BC Offset: 0x450D6BC VA: 0x450D6BC
	public void RequestRedDotInfo(Action<bool> callback) { }

	// RVA: 0x450C1D0 Offset: 0x450C1D0 VA: 0x450C1D0
	private void RefreshRedDotState() { }

	// RVA: 0x450D740 Offset: 0x450D740 VA: 0x450D740
	private static UIModelDrawShop.EDrawShopCoinType NormalizeCoinType(uint coinType) { }

	// RVA: 0x450D7A0 Offset: 0x450D7A0 VA: 0x450D7A0
	public void .ctor() { }

	// RVA: 0x450DAA8 Offset: 0x450DAA8 VA: 0x450DAA8
	private static void .cctor() { }

	// RVA: 0x450DF24 Offset: 0x450DF24 VA: 0x450DF24
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x450DF2C Offset: 0x450DF2C VA: 0x450DF2C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct CardPoolQualitySkinData // TypeDefIndex: 24800
{

	// Fields
	public uint Quality; // 0x0
	public string BRSpriteName; // 0x8

	// Methods

	// RVA: 0x4524610 Offset: 0x4524610 VA: 0x4524610
	public void .ctor(uint quality, string brSpriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopType // TypeDefIndex: 24801
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopType None = 0;
	public const UIModelDrawShop.EDrawShopType TokenWheel = 1;
	public const UIModelDrawShop.EDrawShopType TokenTower = 2;
	public const UIModelDrawShop.EDrawShopType LimitedPool = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopCachedContentType // TypeDefIndex: 24802
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopCachedContentType None = 0;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenWheel = 1;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenTower = 2;
	public const UIModelDrawShop.EDrawShopCachedContentType LimitedPool = 3;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenTower_ELS_TT53 = 4;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenWheel_CDNChangeSkin = 5;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenTower_NB1RE = 6;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenWheel_WB = 7;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenTower_NB2RE = 8;
	public const UIModelDrawShop.EDrawShopCachedContentType TokenTower_Silverblade = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopWheelCustomType // TypeDefIndex: 24803
{

	// Fields
	public uint value__; // 0x0
	public const UIModelDrawShop.EDrawShopWheelCustomType Common = 0;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRNinth = 1;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRBloodmoon26 = 2;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRWB = 3;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRHalloween26 = 4;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRNightParty = 6;
	public const UIModelDrawShop.EDrawShopWheelCustomType BRNB1RE = 8;
	public const UIModelDrawShop.EDrawShopWheelCustomType Invalid = 520094212;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopDiscountType // TypeDefIndex: 24804
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopDiscountType None = 0;
	public const UIModelDrawShop.EDrawShopDiscountType Discount = 1;
	public const UIModelDrawShop.EDrawShopDiscountType LimitedDiscount = 2;
	public const UIModelDrawShop.EDrawShopDiscountType DailyDiscount = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopItemType // TypeDefIndex: 24805
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopItemType Item = 1;
	public const UIModelDrawShop.EDrawShopItemType Coins = 2;
	public const UIModelDrawShop.EDrawShopItemType Gems = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopCoinType // TypeDefIndex: 24806
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopCoinType DefaultGems = 0;
	public const UIModelDrawShop.EDrawShopCoinType Coins = 1;
	public const UIModelDrawShop.EDrawShopCoinType Gems = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopShowType // TypeDefIndex: 24807
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopShowType Normal = 0;
	public const UIModelDrawShop.EDrawShopShowType FullScreen = 1;
	public const UIModelDrawShop.EDrawShopShowType CDNImage = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopEntranceType // TypeDefIndex: 24808
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopEntranceType None = 0;
	public const UIModelDrawShop.EDrawShopEntranceType LobbyEntrance = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopTokenTowerType // TypeDefIndex: 24809
{

	// Fields
	public uint value__; // 0x0
	public const UIModelDrawShop.EDrawShopTokenTowerType Normal = 0;
	public const UIModelDrawShop.EDrawShopTokenTowerType ELS_TT53 = 1;
	public const UIModelDrawShop.EDrawShopTokenTowerType NB1RE = 2;
	public const UIModelDrawShop.EDrawShopTokenTowerType NB2RE = 3;
	public const UIModelDrawShop.EDrawShopTokenTowerType WinterLand = 4;
	public const UIModelDrawShop.EDrawShopTokenTowerType Invalid = 520094212;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERareType // TypeDefIndex: 24810
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.ERareType Normal = 0;
	public const UIModelDrawShop.ERareType Rare = 1;
	public const UIModelDrawShop.ERareType SuperRare = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopDrawType // TypeDefIndex: 24811
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopDrawType None = 0;
	public const UIModelDrawShop.EDrawShopDrawType Single = 1;
	public const UIModelDrawShop.EDrawShopDrawType Multi = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDrawShopBuyBtnState // TypeDefIndex: 24812
{

	// Fields
	public int value__; // 0x0
	public const UIModelDrawShop.EDrawShopBuyBtnState Normal = 0;
	public const UIModelDrawShop.EDrawShopBuyBtnState Free = 1;
	public const UIModelDrawShop.EDrawShopBuyBtnState LimitDiscountFree = 2;
	public const UIModelDrawShop.EDrawShopBuyBtnState DailyDiscountFree = 3;
	public const UIModelDrawShop.EDrawShopBuyBtnState CouponOnlyA = 4;
	public const UIModelDrawShop.EDrawShopBuyBtnState CouponOnlyB = 5;
	public const UIModelDrawShop.EDrawShopBuyBtnState LimitDiscount = 6;
	public const UIModelDrawShop.EDrawShopBuyBtnState DailyDiscount = 7;
	public const UIModelDrawShop.EDrawShopBuyBtnState MixedCouponA = 8;
	public const UIModelDrawShop.EDrawShopBuyBtnState MixedCouponB = 9;
	public const UIModelDrawShop.EDrawShopBuyBtnState RegularDiscount = 10;
	public const UIModelDrawShop.EDrawShopBuyBtnState Insufficient = 11;
	public const UIModelDrawShop.EDrawShopBuyBtnState Disabled = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct UnlimitedDiscountResult // TypeDefIndex: 24813
{

	// Fields
	public UIModelDrawShop.EDrawShopDiscountType DiscountType; // 0x0
	public DrawShopWheelDiscountDesc ActiveDiscountDesc; // 0x8
	public uint UsedCount; // 0x10
	public uint DiscountPrice; // 0x14
	public uint OriginalPrice; // 0x18
	public uint DiscountPercent; // 0x1C
	public uint LimitNum; // 0x20
	public bool IsValid; // 0x24
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct UnlimitedMixedPurchaseResult // TypeDefIndex: 24814
{

	// Fields
	public uint CouponDrawCount; // 0x0
	public uint CouponCost; // 0x4
	public uint CurrencyCost; // 0x8
	public uint CouponItemId; // 0xC
	public int ExchangeIndex; // 0x10
	public bool IsValid; // 0x14
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopPurchaseParams // TypeDefIndex: 24815
{

	// Fields
	public uint SinglePurchaseItemIndex; // 0x10
	public EDrawShop.PurChaseType PurchaseType; // 0x14
	public uint GemsCost; // 0x18
	public uint CoinsCost; // 0x1C
	public uint PrimeGemsCost; // 0x20
	public UIModelDrawShop.EDrawShopCoinType CoinType; // 0x24
	public List<ExchangeItemNum> ExchangeItems; // 0x28

	// Methods

	// RVA: 0x45246A8 Offset: 0x45246A8 VA: 0x45246A8
	public void .ctor() { }

	// RVA: 0x452474C Offset: 0x452474C VA: 0x452474C
	public void SetCurrencyCost(UIModelDrawShop.EDrawShopCoinType coinType, uint cost) { }

	// RVA: 0x45247DC Offset: 0x45247DC VA: 0x45247DC
	public void AddExchangeItem(uint itemId, uint num) { }

	// RVA: 0x4524934 Offset: 0x4524934 VA: 0x4524934
	public DrawShopPrice ToProtocolPrice() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopUniversalData // TypeDefIndex: 24816
{

	// Fields
	public ulong PrimeStartTime; // 0x10
	public ulong StartTime; // 0x18
	public ulong EndTime; // 0x20
	public uint[] ChestModelIds; // 0x28
	public float CarouselTime; // 0x30
	public uint[] ShowTypeList; // 0x38
	public string CdnModelDrawing; // 0x40
	public UIModelDrawShop.EDrawShopCoinType CoinType; // 0x48
	public uint OncePrice; // 0x4C
	public uint TenPrice; // 0x50
	public uint[] ExchangeItemIds; // 0x58
	public uint ExchangeRatio; // 0x60
	public uint[] ExchangeItemIds2; // 0x68
	public uint ExchangeRatio2; // 0x70
	public uint FreeType; // 0x74
	public uint FreeCd; // 0x78
	public bool BanFreeSpin; // 0x7C

	// Properties
	public uint ChestModelId { get; }
	public uint ExchangeItemId { get; }
	public uint ExchangeItemId2 { get; }

	// Methods

	// RVA: 0x4524A20 Offset: 0x4524A20 VA: 0x4524A20
	public uint get_ChestModelId() { }

	// RVA: 0x4524AA0 Offset: 0x4524AA0 VA: 0x4524AA0
	public uint get_ExchangeItemId() { }

	// RVA: 0x4524B20 Offset: 0x4524B20 VA: 0x4524B20
	public uint get_ExchangeItemId2() { }

	// RVA: 0x4524BA0 Offset: 0x4524BA0 VA: 0x4524BA0
	public bool IsActive() { }

	// RVA: 0x4524C70 Offset: 0x4524C70 VA: 0x4524C70
	public bool IsPrimeActive() { }

	// RVA: 0x4524D48 Offset: 0x4524D48 VA: 0x4524D48
	public bool IsInPrimeExclusivePeriod() { }

	// RVA: 0x4524E20 Offset: 0x4524E20 VA: 0x4524E20
	public ulong GetRemainingTime() { }

	// RVA: 0x4524EC8 Offset: 0x4524EC8 VA: 0x4524EC8
	public bool HasFreeSupport() { }

	// RVA: 0x4524F40 Offset: 0x4524F40 VA: 0x4524F40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RepeatChangeItemInfo // TypeDefIndex: 24817
{

	// Fields
	public uint ItemId; // 0x10
	public uint ItemNum; // 0x14
	public uint ItemId2; // 0x18
	public uint ItemNum2; // 0x1C
	public static readonly UIModelDrawShop.RepeatChangeItemInfo Empty; // 0x0

	// Properties
	public bool HasRepeatChangeItem { get; }
	public bool HasRepeatChangeItem2 { get; }

	// Methods

	// RVA: 0x4524F48 Offset: 0x4524F48 VA: 0x4524F48
	public void .ctor() { }

	// RVA: 0x4524F70 Offset: 0x4524F70 VA: 0x4524F70
	public void .ctor(uint id, uint num, uint id2, uint num2) { }

	// RVA: 0x4524FBC Offset: 0x4524FBC VA: 0x4524FBC
	public bool get_HasRepeatChangeItem() { }

	// RVA: 0x4525034 Offset: 0x4525034 VA: 0x4525034
	public bool get_HasRepeatChangeItem2() { }

	// RVA: 0x45250AC Offset: 0x45250AC VA: 0x45250AC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopChangeSkinDesc // TypeDefIndex: 24818
{

	// Fields
	public uint ChestId; // 0x10
	public string TitleUIFX; // 0x18
	public string LeftButtonUIFX; // 0x20
	public string RightButtonUIFX; // 0x28
	public Vector3 LeftDiscountPos; // 0x30
	public Vector3 RightDiscountPos; // 0x3C
	public uint DiscountUIFXType; // 0x48
	public string BackgroundUIFX; // 0x50
	public string LobbyEntranceUIFX; // 0x58
	public string CardBackUIFX; // 0x60
	public string TableUIFX; // 0x68
	public string BigRewardUIFX; // 0x70
	public string BigRewardDropUIFX; // 0x78
	public string PermRewardUIFX; // 0x80

	// Methods

	// RVA: 0x4525114 Offset: 0x4525114 VA: 0x4525114
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopInfoData // TypeDefIndex: 24819
{

	// Fields
	public uint ChestId; // 0x10
	public uint DrawCount; // 0x14
	public uint TokenProgress; // 0x18
	public List<uint> ClaimedTokenRewardIds; // 0x20
	public List<uint> ClaimedExchangeIds; // 0x28
	public List<uint> RemovedGoodsIds; // 0x30
	public ulong LastFreeTime; // 0x38
	public uint LimitDiscountUsedCountOne; // 0x40
	public uint LimitDiscountUsedCountMulti; // 0x44
	public uint DailyDiscountUsedCountOne; // 0x48
	public long DailyDiscountOneTime; // 0x50
	public uint DailyDiscountUsedCountMulti; // 0x58
	public long DailyDiscountMultiTime; // 0x60
	public uint DiscountUsedCountOne; // 0x68
	public uint DiscountUsedCountTen; // 0x6C
	public uint GuaranteeCount; // 0x70

	// Methods

	// RVA: 0x452511C Offset: 0x452511C VA: 0x452511C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LimitedDrawShopInfoData // TypeDefIndex: 24820
{

	// Fields
	public uint ChestId; // 0x10
	public uint DrawCount; // 0x14
	public List<uint> RewardPoolItemIds; // 0x18
	public List<uint> PendingBuyPoolItemIds; // 0x20
	public List<uint> RemovedPoolItemIds; // 0x28

	// Methods

	// RVA: 0x45251F0 Offset: 0x45251F0 VA: 0x45251F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopTokenProgressShowData // TypeDefIndex: 24821
{

	// Fields
	public uint CdtValue; // 0x10
	public uint AwardId; // 0x14
	public uint AwardNum; // 0x18
	public uint AwardDuration; // 0x1C
	public bool IsRareReward; // 0x20
	public bool IsClaimed; // 0x21
	public bool IsClaimable; // 0x22

	// Methods

	// RVA: 0x45252C4 Offset: 0x45252C4 VA: 0x45252C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class DrawShopContentDataBase // TypeDefIndex: 24822
{

	// Fields
	[CompilerGenerated]
	private uint <DrawShopId>k__BackingField; // 0x10
	[CompilerGenerated]
	private UIModelDrawShop.EDrawShopType <ShopType>k__BackingField; // 0x14
	[CompilerGenerated]
	private DrawShopCommonDesc <CommonDesc>k__BackingField; // 0x18
	[CompilerGenerated]
	private UIModelDrawShop.DrawShopUniversalData <UniversalData>k__BackingField; // 0x20

	// Properties
	public uint DrawShopId { get; set; }
	public UIModelDrawShop.EDrawShopType ShopType { get; set; }
	public DrawShopCommonDesc CommonDesc { get; set; }
	public UIModelDrawShop.DrawShopUniversalData UniversalData { get; set; }
	public bool IsLoaded { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45252CC Offset: 0x45252CC VA: 0x45252CC
	public uint get_DrawShopId() { }

	[CompilerGenerated]
	// RVA: 0x45252D4 Offset: 0x45252D4 VA: 0x45252D4
	protected void set_DrawShopId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45252DC Offset: 0x45252DC VA: 0x45252DC
	public UIModelDrawShop.EDrawShopType get_ShopType() { }

	[CompilerGenerated]
	// RVA: 0x45252E4 Offset: 0x45252E4 VA: 0x45252E4
	protected void set_ShopType(UIModelDrawShop.EDrawShopType value) { }

	[CompilerGenerated]
	// RVA: 0x45252EC Offset: 0x45252EC VA: 0x45252EC
	public DrawShopCommonDesc get_CommonDesc() { }

	[CompilerGenerated]
	// RVA: 0x45252F4 Offset: 0x45252F4 VA: 0x45252F4
	protected void set_CommonDesc(DrawShopCommonDesc value) { }

	[CompilerGenerated]
	// RVA: 0x45252FC Offset: 0x45252FC VA: 0x45252FC
	public UIModelDrawShop.DrawShopUniversalData get_UniversalData() { }

	[CompilerGenerated]
	// RVA: 0x4525304 Offset: 0x4525304 VA: 0x4525304
	protected void set_UniversalData(UIModelDrawShop.DrawShopUniversalData value) { }

	//  Slot: 4
	public abstract void ClearData();

	// RVA: 0x452530C Offset: 0x452530C VA: 0x452530C
	public bool get_IsLoaded() { }

	// RVA: 0x4525374 Offset: 0x4525374 VA: 0x4525374 Slot: 5
	public virtual bool HasInfoData() { }

	//  Slot: 6
	public abstract bool IsNeedShowRedDot();

	// RVA: 0x45253C8 Offset: 0x45253C8 VA: 0x45253C8 Slot: 7
	public virtual bool HasFreeChance() { }

	// RVA: 0x4525424 Offset: 0x4525424 VA: 0x4525424
	public void SetCommonDesc(DrawShopCommonDesc commonDesc) { }

	// RVA: 0x452548C Offset: 0x452548C VA: 0x452548C Slot: 8
	public virtual bool HasActiveDiscount() { }

	// RVA: 0x45254E0 Offset: 0x45254E0 VA: 0x45254E0 Slot: 9
	public virtual uint GetDiscountPrice(UIModelDrawShop.EDrawShopDrawType drawType, int usedCount) { }

	// RVA: 0x4525550 Offset: 0x4525550 VA: 0x4525550 Slot: 10
	public virtual bool IsDiscountAvailable(UIModelDrawShop.EDrawShopDrawType drawType, uint usedCount) { }

	// RVA: 0x45255C0 Offset: 0x45255C0 VA: 0x45255C0 Slot: 11
	public virtual uint GetDiscountLimitNum(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x452561C Offset: 0x452561C VA: 0x452561C Slot: 12
	public virtual UIModelDrawShop.EDrawShopDiscountType GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x4525678 Offset: 0x4525678 VA: 0x4525678 Slot: 13
	public virtual uint GetActiveDiscountUsedCount(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x45256D4 Offset: 0x45256D4 VA: 0x45256D4 Slot: 14
	public virtual bool IsGoodsRemovable(uint goodsId) { }

	// RVA: 0x4525730 Offset: 0x4525730 VA: 0x4525730 Slot: 15
	public virtual bool IsItemNeedShowFinished(uint itemId) { }

	// RVA: 0x4525794 Offset: 0x4525794 VA: 0x4525794 Slot: 16
	public virtual bool IsGoodsNeedShowMax1(uint goodsId) { }

	// RVA: 0x45257F8 Offset: 0x45257F8 VA: 0x45257F8 Slot: 17
	public virtual uint GetGoodsDuration(uint goodsId) { }

	// RVA: 0x452585C Offset: 0x452585C VA: 0x452585C Slot: 18
	public virtual bool IsItemRare(uint itemId) { }

	// RVA: 0x45258B8 Offset: 0x45258B8 VA: 0x45258B8 Slot: 19
	public virtual List<uint> GetRareItemIds() { }

	// RVA: 0x4525910 Offset: 0x4525910 VA: 0x4525910
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopWheelContentData : UIModelDrawShop.DrawShopContentDataBase // TypeDefIndex: 24823
{

	// Fields
	[CompilerGenerated]
	private DrawShopWheelTypeDesc <TypeDesc>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<ClientDrawShopWheelGoodsDesc> <GoodsList>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<DrawShopWheelDiscountDesc> <DiscountList>k__BackingField; // 0x38
	[CompilerGenerated]
	private DrawShopWheelChangeSkinDesc <ChangeSkinDesc>k__BackingField; // 0x40
	[CompilerGenerated]
	private List<DrawShopWheelExchangeDesc> <ExchangeList>k__BackingField; // 0x48
	[CompilerGenerated]
	private PBAccountDrawShopWheelInfo <InfoData>k__BackingField; // 0x50

	// Properties
	public DrawShopWheelTypeDesc TypeDesc { get; set; }
	public List<ClientDrawShopWheelGoodsDesc> GoodsList { get; set; }
	public List<DrawShopWheelDiscountDesc> DiscountList { get; set; }
	public DrawShopWheelChangeSkinDesc ChangeSkinDesc { get; set; }
	public List<DrawShopWheelExchangeDesc> ExchangeList { get; set; }
	public PBAccountDrawShopWheelInfo InfoData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4525918 Offset: 0x4525918 VA: 0x4525918
	public DrawShopWheelTypeDesc get_TypeDesc() { }

	[CompilerGenerated]
	// RVA: 0x4525920 Offset: 0x4525920 VA: 0x4525920
	private void set_TypeDesc(DrawShopWheelTypeDesc value) { }

	[CompilerGenerated]
	// RVA: 0x4525928 Offset: 0x4525928 VA: 0x4525928
	public List<ClientDrawShopWheelGoodsDesc> get_GoodsList() { }

	[CompilerGenerated]
	// RVA: 0x4525930 Offset: 0x4525930 VA: 0x4525930
	private void set_GoodsList(List<ClientDrawShopWheelGoodsDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x4525938 Offset: 0x4525938 VA: 0x4525938
	public List<DrawShopWheelDiscountDesc> get_DiscountList() { }

	[CompilerGenerated]
	// RVA: 0x4525940 Offset: 0x4525940 VA: 0x4525940
	private void set_DiscountList(List<DrawShopWheelDiscountDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x4525948 Offset: 0x4525948 VA: 0x4525948
	public DrawShopWheelChangeSkinDesc get_ChangeSkinDesc() { }

	[CompilerGenerated]
	// RVA: 0x4525950 Offset: 0x4525950 VA: 0x4525950
	private void set_ChangeSkinDesc(DrawShopWheelChangeSkinDesc value) { }

	[CompilerGenerated]
	// RVA: 0x4525958 Offset: 0x4525958 VA: 0x4525958
	public List<DrawShopWheelExchangeDesc> get_ExchangeList() { }

	[CompilerGenerated]
	// RVA: 0x4525960 Offset: 0x4525960 VA: 0x4525960
	private void set_ExchangeList(List<DrawShopWheelExchangeDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x4525968 Offset: 0x4525968 VA: 0x4525968
	public PBAccountDrawShopWheelInfo get_InfoData() { }

	[CompilerGenerated]
	// RVA: 0x4525970 Offset: 0x4525970 VA: 0x4525970
	private void set_InfoData(PBAccountDrawShopWheelInfo value) { }

	// RVA: 0x4525978 Offset: 0x4525978 VA: 0x4525978
	public void .ctor() { }

	// RVA: 0x4525AB4 Offset: 0x4525AB4 VA: 0x4525AB4
	public void LoadFromProtocol(uint drawShopId, DrawShopWheelTypeDesc wheelTypeDesc, List<ClientDrawShopWheelGoodsDesc> goodsDescs, List<DrawShopWheelDiscountDesc> discountDescs, DrawShopWheelChangeSkinDesc changeSkinDesc, List<DrawShopWheelExchangeDesc> exchangeDescs) { }

	// RVA: 0x4525CE4 Offset: 0x4525CE4 VA: 0x4525CE4
	private void PopulateUniversalData(DrawShopWheelTypeDesc wheelTypeDesc, DrawShopWheelChangeSkinDesc skinDesc) { }

	// RVA: 0x4525F3C Offset: 0x4525F3C VA: 0x4525F3C Slot: 5
	public override bool HasInfoData() { }

	// RVA: 0x4525FA4 Offset: 0x4525FA4 VA: 0x4525FA4
	public void SetInfoData(PBAccountDrawShopWheelInfo wheelInfo) { }

	// RVA: 0x452600C Offset: 0x452600C VA: 0x452600C
	public void UpdateExchangeInfo(DrawShopWheelExchangeInfo exchangeInfo) { }

	// RVA: 0x45260D8 Offset: 0x45260D8 VA: 0x45260D8 Slot: 6
	public override bool IsNeedShowRedDot() { }

	// RVA: 0x4526798 Offset: 0x4526798 VA: 0x4526798 Slot: 7
	public override bool HasFreeChance() { }

	// RVA: 0x4526234 Offset: 0x4526234 VA: 0x4526234
	public bool HasFreeDiscount() { }

	// RVA: 0x45262EC Offset: 0x45262EC VA: 0x45262EC
	public bool isCanExchangeItem() { }

	// RVA: 0x45268BC Offset: 0x45268BC VA: 0x45268BC
	private bool IsExchangeItemFullyPurchased(DrawShopWheelExchangeDesc exchange) { }

	// RVA: 0x4526A8C Offset: 0x4526A8C VA: 0x4526A8C Slot: 4
	public override void ClearData() { }

	// RVA: 0x4526BEC Offset: 0x4526BEC VA: 0x4526BEC Slot: 8
	public override bool HasActiveDiscount() { }

	// RVA: 0x4526DDC Offset: 0x4526DDC VA: 0x4526DDC Slot: 9
	public override uint GetDiscountPrice(UIModelDrawShop.EDrawShopDrawType drawType, int usedCount) { }

	// RVA: 0x45273D4 Offset: 0x45273D4 VA: 0x45273D4 Slot: 10
	public override bool IsDiscountAvailable(UIModelDrawShop.EDrawShopDrawType drawType, uint usedCount) { }

	// RVA: 0x4527460 Offset: 0x4527460 VA: 0x4527460 Slot: 11
	public override uint GetDiscountLimitNum(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x452751C Offset: 0x452751C VA: 0x452751C Slot: 12
	public override UIModelDrawShop.EDrawShopDiscountType GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x45275A0 Offset: 0x45275A0 VA: 0x45275A0 Slot: 13
	public override uint GetActiveDiscountUsedCount(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x4526F38 Offset: 0x4526F38 VA: 0x4526F38
	private DrawShopWheelDiscountDesc GetActiveDiscountDesc(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x45272D0 Offset: 0x45272D0 VA: 0x45272D0
	private uint GetDiscountUsedCountByType(UIModelDrawShop.EDrawShopDrawType drawType, EDrawShop.DiscountType discountType) { }

	// RVA: 0x452762C Offset: 0x452762C VA: 0x452762C
	private uint GetDailyDiscountUsedCount(uint count, long lastTime) { }

	// RVA: 0x4527704 Offset: 0x4527704 VA: 0x4527704 Slot: 14
	public override bool IsGoodsRemovable(uint goodsId) { }

	// RVA: 0x4527C04 Offset: 0x4527C04 VA: 0x4527C04 Slot: 16
	public override bool IsGoodsNeedShowMax1(uint goodsId) { }

	// RVA: 0x4527DC0 Offset: 0x4527DC0 VA: 0x4527DC0 Slot: 17
	public override uint GetGoodsDuration(uint goodsId) { }

	// RVA: 0x4527F7C Offset: 0x4527F7C VA: 0x4527F7C Slot: 18
	public override bool IsItemRare(uint itemId) { }

	// RVA: 0x452811C Offset: 0x452811C VA: 0x452811C Slot: 19
	public override List<uint> GetRareItemIds() { }

	// RVA: 0x45283AC Offset: 0x45283AC VA: 0x45283AC
	public bool <>iFixBaseProxy_HasInfoData() { }

	// RVA: 0x4528400 Offset: 0x4528400 VA: 0x4528400
	public bool <>iFixBaseProxy_HasFreeChance() { }

	// RVA: 0x452845C Offset: 0x452845C VA: 0x452845C
	public bool <>iFixBaseProxy_HasActiveDiscount() { }

	// RVA: 0x45284B0 Offset: 0x45284B0 VA: 0x45284B0
	public uint <>iFixBaseProxy_GetDiscountPrice(UIModelDrawShop.EDrawShopDrawType P0, int P1) { }

	// RVA: 0x4528520 Offset: 0x4528520 VA: 0x4528520
	public bool <>iFixBaseProxy_IsDiscountAvailable(UIModelDrawShop.EDrawShopDrawType P0, uint P1) { }

	// RVA: 0x4528590 Offset: 0x4528590 VA: 0x4528590
	public uint <>iFixBaseProxy_GetDiscountLimitNum(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x45285EC Offset: 0x45285EC VA: 0x45285EC
	public UIModelDrawShop.EDrawShopDiscountType <>iFixBaseProxy_GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x4528648 Offset: 0x4528648 VA: 0x4528648
	public uint <>iFixBaseProxy_GetActiveDiscountUsedCount(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x45286A4 Offset: 0x45286A4 VA: 0x45286A4
	public bool <>iFixBaseProxy_IsGoodsRemovable(uint P0) { }

	// RVA: 0x4528700 Offset: 0x4528700 VA: 0x4528700
	public bool <>iFixBaseProxy_IsGoodsNeedShowMax1(uint P0) { }

	// RVA: 0x4528764 Offset: 0x4528764 VA: 0x4528764
	public uint <>iFixBaseProxy_GetGoodsDuration(uint P0) { }

	// RVA: 0x45287C8 Offset: 0x45287C8 VA: 0x45287C8
	public bool <>iFixBaseProxy_IsItemRare(uint P0) { }

	// RVA: 0x4528824 Offset: 0x4528824 VA: 0x4528824
	public List<uint> <>iFixBaseProxy_GetRareItemIds() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopTowerContentData : UIModelDrawShop.DrawShopContentDataBase // TypeDefIndex: 24824
{

	// Fields
	[CompilerGenerated]
	private DrawShopTowerTypeDesc <TypeDesc>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<ClientDrawShopTowerGoodsDesc> <GoodsList>k__BackingField; // 0x30
	[CompilerGenerated]
	private List<DrawShopTowerDiscountDesc> <DiscountList>k__BackingField; // 0x38
	[CompilerGenerated]
	private List<DrawShopTowerRewardDesc> <RewardDescList>k__BackingField; // 0x40
	[CompilerGenerated]
	private DrawShopTowerChangeSkinDesc <ChangeSkinDesc>k__BackingField; // 0x48
	[CompilerGenerated]
	private PBAccountDrawShopTowerInfo <InfoData>k__BackingField; // 0x50

	// Properties
	public DrawShopTowerTypeDesc TypeDesc { get; set; }
	public List<ClientDrawShopTowerGoodsDesc> GoodsList { get; set; }
	public List<DrawShopTowerDiscountDesc> DiscountList { get; set; }
	public List<DrawShopTowerRewardDesc> RewardDescList { get; set; }
	public DrawShopTowerChangeSkinDesc ChangeSkinDesc { get; set; }
	public PBAccountDrawShopTowerInfo InfoData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x452887C Offset: 0x452887C VA: 0x452887C
	public DrawShopTowerTypeDesc get_TypeDesc() { }

	[CompilerGenerated]
	// RVA: 0x4528884 Offset: 0x4528884 VA: 0x4528884
	private void set_TypeDesc(DrawShopTowerTypeDesc value) { }

	[CompilerGenerated]
	// RVA: 0x452888C Offset: 0x452888C VA: 0x452888C
	public List<ClientDrawShopTowerGoodsDesc> get_GoodsList() { }

	[CompilerGenerated]
	// RVA: 0x4528894 Offset: 0x4528894 VA: 0x4528894
	private void set_GoodsList(List<ClientDrawShopTowerGoodsDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x452889C Offset: 0x452889C VA: 0x452889C
	public List<DrawShopTowerDiscountDesc> get_DiscountList() { }

	[CompilerGenerated]
	// RVA: 0x45288A4 Offset: 0x45288A4 VA: 0x45288A4
	private void set_DiscountList(List<DrawShopTowerDiscountDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x45288AC Offset: 0x45288AC VA: 0x45288AC
	public List<DrawShopTowerRewardDesc> get_RewardDescList() { }

	[CompilerGenerated]
	// RVA: 0x45288B4 Offset: 0x45288B4 VA: 0x45288B4
	private void set_RewardDescList(List<DrawShopTowerRewardDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x45288BC Offset: 0x45288BC VA: 0x45288BC
	public DrawShopTowerChangeSkinDesc get_ChangeSkinDesc() { }

	[CompilerGenerated]
	// RVA: 0x45288C4 Offset: 0x45288C4 VA: 0x45288C4
	private void set_ChangeSkinDesc(DrawShopTowerChangeSkinDesc value) { }

	[CompilerGenerated]
	// RVA: 0x45288CC Offset: 0x45288CC VA: 0x45288CC
	public PBAccountDrawShopTowerInfo get_InfoData() { }

	[CompilerGenerated]
	// RVA: 0x45288D4 Offset: 0x45288D4 VA: 0x45288D4
	private void set_InfoData(PBAccountDrawShopTowerInfo value) { }

	// RVA: 0x45288DC Offset: 0x45288DC VA: 0x45288DC
	public void .ctor() { }

	// RVA: 0x4528A18 Offset: 0x4528A18 VA: 0x4528A18
	public void LoadFromProtocol(uint drawShopId, DrawShopTowerTypeDesc typeDesc, List<ClientDrawShopTowerGoodsDesc> goodsDescs, List<DrawShopTowerDiscountDesc> discountDescs, List<DrawShopTowerRewardDesc> rewardDescs, DrawShopTowerChangeSkinDesc changeSkinDesc) { }

	// RVA: 0x4528C44 Offset: 0x4528C44 VA: 0x4528C44
	private void PopulateUniversalData(DrawShopTowerTypeDesc towerTypeDesc, DrawShopTowerChangeSkinDesc skinDesc) { }

	// RVA: 0x4528E9C Offset: 0x4528E9C VA: 0x4528E9C
	public void SetInfoData(PBAccountDrawShopTowerInfo towerInfo) { }

	// RVA: 0x4528F04 Offset: 0x4528F04 VA: 0x4528F04 Slot: 5
	public override bool HasInfoData() { }

	// RVA: 0x4528F6C Offset: 0x4528F6C VA: 0x4528F6C Slot: 4
	public override void ClearData() { }

	// RVA: 0x45290C8 Offset: 0x45290C8 VA: 0x45290C8 Slot: 6
	public override bool IsNeedShowRedDot() { }

	// RVA: 0x4529224 Offset: 0x4529224 VA: 0x4529224
	public bool HasFreeDiscount() { }

	// RVA: 0x45292DC Offset: 0x45292DC VA: 0x45292DC
	public bool HasClaimableTowerReward() { }

	// RVA: 0x452951C Offset: 0x452951C VA: 0x452951C Slot: 7
	public override bool HasFreeChance() { }

	// RVA: 0x4529640 Offset: 0x4529640 VA: 0x4529640 Slot: 18
	public override bool IsItemRare(uint itemId) { }

	// RVA: 0x45297E0 Offset: 0x45297E0 VA: 0x45297E0 Slot: 19
	public override List<uint> GetRareItemIds() { }

	// RVA: 0x4529A70 Offset: 0x4529A70 VA: 0x4529A70 Slot: 8
	public override bool HasActiveDiscount() { }

	// RVA: 0x4529CA0 Offset: 0x4529CA0 VA: 0x4529CA0 Slot: 9
	public override uint GetDiscountPrice(UIModelDrawShop.EDrawShopDrawType drawType, int usedCount) { }

	// RVA: 0x452A2D8 Offset: 0x452A2D8 VA: 0x452A2D8 Slot: 10
	public override bool IsDiscountAvailable(UIModelDrawShop.EDrawShopDrawType drawType, uint usedCount) { }

	// RVA: 0x452A36C Offset: 0x452A36C VA: 0x452A36C Slot: 11
	public override uint GetDiscountLimitNum(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x452A430 Offset: 0x452A430 VA: 0x452A430 Slot: 12
	public override UIModelDrawShop.EDrawShopDiscountType GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x452A4BC Offset: 0x452A4BC VA: 0x452A4BC Slot: 13
	public override uint GetActiveDiscountUsedCount(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x4529E14 Offset: 0x4529E14 VA: 0x4529E14
	public DrawShopTowerDiscountDesc GetActiveDiscountDesc(UIModelDrawShop.EDrawShopDrawType drawType, bool restrictedGuest = false, bool hideFree = false) { }

	// RVA: 0x452A1DC Offset: 0x452A1DC VA: 0x452A1DC
	private uint GetDiscountUsedCountByType(UIModelDrawShop.EDrawShopDrawType drawType, EDrawShop.DiscountType discountType) { }

	// RVA: 0x452A550 Offset: 0x452A550 VA: 0x452A550
	private uint GetDailyDiscountUsedCount(uint count, long lastTime) { }

	// RVA: 0x452A620 Offset: 0x452A620 VA: 0x452A620 Slot: 14
	public override bool IsGoodsRemovable(uint goodsId) { }

	// RVA: 0x452A880 Offset: 0x452A880 VA: 0x452A880 Slot: 16
	public override bool IsGoodsNeedShowMax1(uint goodsId) { }

	// RVA: 0x452AA3C Offset: 0x452AA3C VA: 0x452AA3C Slot: 17
	public override uint GetGoodsDuration(uint goodsId) { }

	// RVA: 0x452ABF8 Offset: 0x452ABF8 VA: 0x452ABF8
	public bool <>iFixBaseProxy_HasInfoData() { }

	// RVA: 0x452AC4C Offset: 0x452AC4C VA: 0x452AC4C
	public bool <>iFixBaseProxy_HasFreeChance() { }

	// RVA: 0x452ACA8 Offset: 0x452ACA8 VA: 0x452ACA8
	public bool <>iFixBaseProxy_IsItemRare(uint P0) { }

	// RVA: 0x452AD04 Offset: 0x452AD04 VA: 0x452AD04
	public List<uint> <>iFixBaseProxy_GetRareItemIds() { }

	// RVA: 0x452AD5C Offset: 0x452AD5C VA: 0x452AD5C
	public bool <>iFixBaseProxy_HasActiveDiscount() { }

	// RVA: 0x452ADB0 Offset: 0x452ADB0 VA: 0x452ADB0
	public uint <>iFixBaseProxy_GetDiscountPrice(UIModelDrawShop.EDrawShopDrawType P0, int P1) { }

	// RVA: 0x452AE20 Offset: 0x452AE20 VA: 0x452AE20
	public bool <>iFixBaseProxy_IsDiscountAvailable(UIModelDrawShop.EDrawShopDrawType P0, uint P1) { }

	// RVA: 0x452AE90 Offset: 0x452AE90 VA: 0x452AE90
	public uint <>iFixBaseProxy_GetDiscountLimitNum(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x452AEEC Offset: 0x452AEEC VA: 0x452AEEC
	public UIModelDrawShop.EDrawShopDiscountType <>iFixBaseProxy_GetActiveDiscountType(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x452AF48 Offset: 0x452AF48 VA: 0x452AF48
	public uint <>iFixBaseProxy_GetActiveDiscountUsedCount(UIModelDrawShop.EDrawShopDrawType P0) { }

	// RVA: 0x452AFA4 Offset: 0x452AFA4 VA: 0x452AFA4
	public bool <>iFixBaseProxy_IsGoodsRemovable(uint P0) { }

	// RVA: 0x452B000 Offset: 0x452B000 VA: 0x452B000
	public bool <>iFixBaseProxy_IsGoodsNeedShowMax1(uint P0) { }

	// RVA: 0x452B064 Offset: 0x452B064 VA: 0x452B064
	public uint <>iFixBaseProxy_GetGoodsDuration(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawShopLimitedPoolContentData : UIModelDrawShop.DrawShopContentDataBase // TypeDefIndex: 24825
{

	// Fields
	[CompilerGenerated]
	private DrawShopLimitedPoolSettingDesc <SettingDesc>k__BackingField; // 0x28
	[CompilerGenerated]
	private Dictionary<uint, ClientDrawShopLimitedPoolGoodsDesc> <GoodsDict>k__BackingField; // 0x30
	[CompilerGenerated]
	private DrawShopLimitedPoolChangeSkinDesc <ChangeSkinDesc>k__BackingField; // 0x38
	[CompilerGenerated]
	private UIModelDrawShop.LimitedDrawShopInfoData <InfoData>k__BackingField; // 0x40

	// Properties
	public DrawShopLimitedPoolSettingDesc SettingDesc { get; set; }
	public Dictionary<uint, ClientDrawShopLimitedPoolGoodsDesc> GoodsDict { get; set; }
	public DrawShopLimitedPoolChangeSkinDesc ChangeSkinDesc { get; set; }
	public UIModelDrawShop.LimitedDrawShopInfoData InfoData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x452B0C8 Offset: 0x452B0C8 VA: 0x452B0C8
	public DrawShopLimitedPoolSettingDesc get_SettingDesc() { }

	[CompilerGenerated]
	// RVA: 0x452B0D0 Offset: 0x452B0D0 VA: 0x452B0D0
	private void set_SettingDesc(DrawShopLimitedPoolSettingDesc value) { }

	[CompilerGenerated]
	// RVA: 0x452B0D8 Offset: 0x452B0D8 VA: 0x452B0D8
	public Dictionary<uint, ClientDrawShopLimitedPoolGoodsDesc> get_GoodsDict() { }

	[CompilerGenerated]
	// RVA: 0x452B0E0 Offset: 0x452B0E0 VA: 0x452B0E0
	private void set_GoodsDict(Dictionary<uint, ClientDrawShopLimitedPoolGoodsDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x452B0E8 Offset: 0x452B0E8 VA: 0x452B0E8
	public DrawShopLimitedPoolChangeSkinDesc get_ChangeSkinDesc() { }

	[CompilerGenerated]
	// RVA: 0x452B0F0 Offset: 0x452B0F0 VA: 0x452B0F0
	private void set_ChangeSkinDesc(DrawShopLimitedPoolChangeSkinDesc value) { }

	[CompilerGenerated]
	// RVA: 0x452B0F8 Offset: 0x452B0F8 VA: 0x452B0F8
	public UIModelDrawShop.LimitedDrawShopInfoData get_InfoData() { }

	[CompilerGenerated]
	// RVA: 0x452B100 Offset: 0x452B100 VA: 0x452B100
	private void set_InfoData(UIModelDrawShop.LimitedDrawShopInfoData value) { }

	// RVA: 0x452B108 Offset: 0x452B108 VA: 0x452B108
	public void .ctor() { }

	// RVA: 0x452B19C Offset: 0x452B19C VA: 0x452B19C
	public void LoadFromProtocol(uint drawShopId, DrawShopLimitedPoolSettingDesc settingDesc, List<ClientDrawShopLimitedPoolGoodsDesc> goodsDescs, DrawShopLimitedPoolChangeSkinDesc changeSkinDesc) { }

	// RVA: 0x452B3C8 Offset: 0x452B3C8 VA: 0x452B3C8
	private void PopulateUniversalData(DrawShopLimitedPoolSettingDesc settingDesc, DrawShopLimitedPoolChangeSkinDesc skinDesc) { }

	// RVA: 0x452B5DC Offset: 0x452B5DC VA: 0x452B5DC Slot: 5
	public override bool HasInfoData() { }

	// RVA: 0x452B644 Offset: 0x452B644 VA: 0x452B644
	public void SetInfoData(LimitedPoolInfo limitedPoolInfo) { }

	// RVA: 0x452BA3C Offset: 0x452BA3C VA: 0x452BA3C Slot: 4
	public override void ClearData() { }

	// RVA: 0x452BB14 Offset: 0x452BB14 VA: 0x452BB14 Slot: 7
	public override bool HasFreeChance() { }

	// RVA: 0x452BC50 Offset: 0x452BC50 VA: 0x452BC50 Slot: 6
	public override bool IsNeedShowRedDot() { }

	// RVA: 0x452BE08 Offset: 0x452BE08 VA: 0x452BE08 Slot: 18
	public override bool IsItemRare(uint itemId) { }

	// RVA: 0x452BFB8 Offset: 0x452BFB8 VA: 0x452BFB8 Slot: 19
	public override List<uint> GetRareItemIds() { }

	// RVA: 0x452C254 Offset: 0x452C254 VA: 0x452C254
	public bool <>iFixBaseProxy_HasInfoData() { }

	// RVA: 0x452C2A8 Offset: 0x452C2A8 VA: 0x452C2A8
	public bool <>iFixBaseProxy_HasFreeChance() { }

	// RVA: 0x452C304 Offset: 0x452C304 VA: 0x452C304
	public bool <>iFixBaseProxy_IsItemRare(uint P0) { }

	// RVA: 0x452C360 Offset: 0x452C360 VA: 0x452C360
	public List<uint> <>iFixBaseProxy_GetRareItemIds() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24826
{

	// Fields
	public static readonly UIModelDrawShop.<>c <>9; // 0x0
	public static Comparison<UIModelDrawShop.DrawShopContentDataBase> <>9__145_0; // 0x8

	// Methods

	// RVA: 0x452C3B8 Offset: 0x452C3B8 VA: 0x452C3B8
	private static void .cctor() { }

	// RVA: 0x452C41C Offset: 0x452C41C VA: 0x452C41C
	public void .ctor() { }

	// RVA: 0x452C424 Offset: 0x452C424 VA: 0x452C424
	internal int <GetAllActiveContentData>b__145_0(UIModelDrawShop.DrawShopContentDataBase a, UIModelDrawShop.DrawShopContentDataBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 24827
{

	// Fields
	public ulong accountId; // 0x10
	public UIModelDrawShop <>4__this; // 0x18
	public uint chestId; // 0x20

	// Methods

	// RVA: 0x452C478 Offset: 0x452C478 VA: 0x452C478
	public void .ctor() { }

	// RVA: 0x452C480 Offset: 0x452C480 VA: 0x452C480
	internal void <ShowGuestFreeDrawBind>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 24828
{

	// Fields
	public bool hasPrimePrivilege; // 0x10

	// Methods

	// RVA: 0x452C5D0 Offset: 0x452C5D0 VA: 0x452C5D0
	public void .ctor() { }

	// RVA: 0x452C5D8 Offset: 0x452C5D8 VA: 0x452C5D8
	internal int <GetAllContentDataForDisplay>b__0(UIModelDrawShop.DrawShopContentDataBase a, UIModelDrawShop.DrawShopContentDataBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass243_0 // TypeDefIndex: 24829
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint chestId; // 0x18
	public UIModelDrawShop.EDrawShopDrawType drawType; // 0x1C
	public UIModelDrawShop.DrawShopPurchaseParams purchaseParams; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x452C71C Offset: 0x452C71C VA: 0x452C71C
	public void .ctor() { }

	// RVA: 0x452C724 Offset: 0x452C724 VA: 0x452C724
	internal void <ProcessWheelDrawRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 24830
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint chestId; // 0x18
	public UIModelDrawShop.EDrawShopDrawType drawType; // 0x1C
	public UIModelDrawShop.DrawShopPurchaseParams purchaseParams; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x452CAB4 Offset: 0x452CAB4 VA: 0x452CAB4
	public void .ctor() { }

	// RVA: 0x452CABC Offset: 0x452CABC VA: 0x452CABC
	internal void <ProcessTowerDrawRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 24831
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint chestId; // 0x18
	public UIModelDrawShop.EDrawShopDrawType drawType; // 0x1C
	public UIModelDrawShop.DrawShopPurchaseParams purchaseParams; // 0x20

	// Methods

	// RVA: 0x452CE60 Offset: 0x452CE60 VA: 0x452CE60
	public void .ctor() { }

	// RVA: 0x452CE68 Offset: 0x452CE68 VA: 0x452CE68
	internal void <ShowDrawRewardPopupSimple>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass247_0 // TypeDefIndex: 24832
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint chestId; // 0x18
	public UIModelDrawShop.EDrawShopDrawType drawType; // 0x1C
	public UIModelDrawShop.DrawShopPurchaseParams purchaseParams; // 0x20

	// Methods

	// RVA: 0x452CE90 Offset: 0x452CE90 VA: 0x452CE90
	public void .ctor() { }

	// RVA: 0x452CE98 Offset: 0x452CE98 VA: 0x452CE98
	internal void <ShowDrawRewardPopupWithBundleOpen>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 24833
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint drawShopId; // 0x18

	// Methods

	// RVA: 0x452CEC0 Offset: 0x452CEC0 VA: 0x452CEC0
	public void .ctor() { }

	// RVA: 0x452CEC8 Offset: 0x452CEC8 VA: 0x452CEC8
	internal void <RequestPurchaseLimitedPoolItem>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass254_0 // TypeDefIndex: 24834
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint drawShopId; // 0x18

	// Methods

	// RVA: 0x452D3C8 Offset: 0x452D3C8 VA: 0x452D3C8
	public void .ctor() { }

	// RVA: 0x452D3D0 Offset: 0x452D3D0 VA: 0x452D3D0
	internal void <RequestLimitedPoolProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass255_0 // TypeDefIndex: 24835
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint drawShopId; // 0x18

	// Methods

	// RVA: 0x452D598 Offset: 0x452D598 VA: 0x452D598
	public void .ctor() { }

	// RVA: 0x452D5A0 Offset: 0x452D5A0 VA: 0x452D5A0
	internal void <RequestWheelProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 24836
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint drawShopId; // 0x18

	// Methods

	// RVA: 0x452D768 Offset: 0x452D768 VA: 0x452D768
	public void .ctor() { }

	// RVA: 0x452D770 Offset: 0x452D770 VA: 0x452D770
	internal void <RequestTowerProbability>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 24837
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint shopId; // 0x18
	public uint purchaseCnt; // 0x1C
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x452D9B0 Offset: 0x452D9B0 VA: 0x452D9B0
	public void .ctor() { }

	// RVA: 0x452D9B8 Offset: 0x452D9B8 VA: 0x452D9B8
	internal void <RequestPurchaseTowerToken>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass259_0 // TypeDefIndex: 24838
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint shopId; // 0x18
	public UIModelDrawShop.DrawShopPurchaseParams purchaseParams; // 0x20

	// Methods

	// RVA: 0x452DB30 Offset: 0x452DB30 VA: 0x452DB30
	public void .ctor() { }

	// RVA: 0x452DB38 Offset: 0x452DB38 VA: 0x452DB38
	internal void <ShowTowerTokenPurchaseRewardPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 24839
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint shopId; // 0x18
	public uint cdtValue; // 0x1C

	// Methods

	// RVA: 0x452DB64 Offset: 0x452DB64 VA: 0x452DB64
	public void .ctor() { }

	// RVA: 0x452DB6C Offset: 0x452DB6C VA: 0x452DB6C
	internal void <RequestClaimTowerReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 24840
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint shopId; // 0x18
	public uint cdtValue; // 0x1C

	// Methods

	// RVA: 0x452DD08 Offset: 0x452DD08 VA: 0x452DD08
	public void .ctor() { }

	// RVA: 0x452DD10 Offset: 0x452DD10 VA: 0x452DD10
	internal void <ShowTowerRewardPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 24841
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public uint shopId; // 0x18
	public uint exchangeId; // 0x1C
	public uint exchangeCnt; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x452DD34 Offset: 0x452DD34 VA: 0x452DD34
	public void .ctor() { }

	// RVA: 0x452DD3C Offset: 0x452DD3C VA: 0x452DD3C
	internal void <RequestExchange>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 24842
{

	// Fields
	public UIModelDrawShop <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x452DFBC Offset: 0x452DFBC VA: 0x452DFBC
	public void .ctor() { }

	// RVA: 0x452DFC4 Offset: 0x452DFC4 VA: 0x452DFC4
	internal void <RequestAccountDrawShopInfo>b__0(HttpErrorCode errorCode, object res) { }
}
