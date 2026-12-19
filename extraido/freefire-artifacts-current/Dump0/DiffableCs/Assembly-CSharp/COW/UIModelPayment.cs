// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPayment : UIBaseModel // TypeDefIndex: 26757
{

	// Fields
	private WaitingResponseHandler m_WaitingHandler; // 0x20
	[CompilerGenerated]
	private UIModelPayment.PaymentBundleState <BundleState>k__BackingField; // 0x28
	private List<PlayLevelInfo> m_PayLevelInfos; // 0x30
	private List<PayLevelRewardDesc> m_PayLevelRewardDescs; // 0x38
	[CompilerGenerated]
	private PayLevelPoolDesc <PayLevelPoolDesc>k__BackingField; // 0x40
	private PayBundleWindowDesc m_GrowthFundBundleDesc; // 0x48
	public List<PlatformPromotionProductsData> PlatformPromotionProductDatas; // 0x50
	public ulong LastScanIAPInventoryTimeOnApplicationPause; // 0x58
	private Dictionary<uint, ResourceID> m_GrowthFundPics; // 0x60
	private CSGetPayBundleWindowDescRes m_CSGetPayBundleWindowDescResInLogin; // 0x68
	public const uint PropID_PaymentBundlesUpdated = 2;
	public const uint PropID_DiamondProductPurchased = 4;
	public const uint PropID_PaymentBundleExchanged = 8;
	public const uint PropID_DiamondEvent = 64;
	public const uint PropID_SubscriptionBundlesUpdated = 128;
	public const uint PropID_SubscriptionBundleStatusUpdated = 256;
	public const uint PropID_SubscriptionBundleClaimed = 512;
	public const uint PropID_Subscribed = 1024;
	public const uint PropID_DiamondProductsUpdated = 2048;
	public const uint PropID_SubscriptionProductsUpdated = 4096;
	public const uint PropID_DiamondEventProductsUpdated = 8192;
	public const uint PropID_DiamondEventProductPurchased = 16384;
	public const uint PropID_GetGrowthFundDescs = 32768;
	public const uint PropID_PaymentBundlePurchased = 65536;
	public const uint PropID_GetPayLevelInfo = 131072;
	public const uint PropID_ClaimPayLevelReward = 262144;
	public const uint PropID_GrowthFundBundlesUpdated = 1048576;
	public const uint PropID_PaymentBundlesGOPUpdated = 2097152;
	public const uint PropID_NewbieTopupInfoUpdated = 4194304;
	public const uint PropID_PaymentShopCountryCodeResolved = 8388608;
	public const string PAYMENTBUNDLENEWBIE = "PaymentBundleNewbie_";
	public const string PAYMENTBUNDLEDISCOUNT = "PaymentBundleDiscount_";
	public const string GROWTHFUND_V2_WEEKLY_REMAIN = "GROWTHFUND_V2_WEEKLY_REMAIN_{0}";
	[CompilerGenerated]
	private bool <HasOpenedLessIsMore>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <HasResolvedLessIsMoreEntrance>k__BackingField; // 0x71
	[CompilerGenerated]
	private bool <HasClosedUI>k__BackingField; // 0x72
	public const uint MaxGrowthFundItemLv = 528943105;
	private static readonly char[] SWITCH_CONTENT_SEPARATOR; // 0x0
	private const uint RELOAD_BUNDLES_INTERVAL_S = 1800;
	private ulong m_LastReloadBundles; // 0x78
	private Dictionary<uint, PayBundleWindowDesc> m_PaymentBundles; // 0x80
	private List<PayBundleWindowDesc> m_PaymentBundleList; // 0x88
	private HashSet<string> m_CachedPendingProductIds; // 0x90
	private bool m_HasCachedPendingResults; // 0x98
	private Dictionary<uint, List<PayBundleWindowDesc>> m_DictActivityTypeToPayBundleWindowDescList; // 0xA0
	private Dictionary<uint, LevelUpPassDesc> m_DictUniqueIDToLevelUpPassDesc; // 0xA8
	private List<LevelUpPassDesc> m_LevelUpPassDescList; // 0xB0
	private ulong m_BundlesNextResetTime; // 0xB8
	private uint m_PaymentBundleId_Paying; // 0xC0
	private static readonly Dictionary<int, UIModelPayment.VersionInfo> _Versions; // 0x8
	private List<PayItemData> _DiamondProducts; // 0xC8
	private const uint StarterTopupMinTier = 1;
	private const uint StarterTopupMaxTier = 6;
	private const int StarterTopupTierCount = 6;
	private const ulong NewbieTopupQueryIntervalSec = 5;
	private readonly Dictionary<uint, StarterTopup> m_StarterTopupDatas; // 0xD0
	private readonly Dictionary<uint, NewbieTopupOfferInfo> m_NewbieTopupOffers; // 0xD8
	private readonly Dictionary<uint, PayItemData> m_StarterTopupPayItems; // 0xE0
	private readonly HashSet<uint> m_StarterTopupMismatchLogged; // 0xE8
	private bool m_RequestingNewbieTopupInfo; // 0xF0
	private ulong m_LastRequestNewbieTopupInfo; // 0xF8
	private UIModelPayment.StarterTopupState m_StarterTopupState; // 0x100
	private uint m_StarterTopupTier_Paying; // 0x104
	private readonly HashSet<uint> m_StarterTopupTiers_Notifying; // 0x108
	public MysteryBonusInfo m_MysteryBonusData; // 0x110
	private const string HAS_SEEN_GROWTH_FUND = "HasSeenPaymentGrowthFund";
	private const string HAS_SEEN_GROWTH_FUND_V2 = "HasSeenPaymentGrowthFundV2";

	// Properties
	public UIModelPayment.PaymentBundleState BundleState { get; set; }
	public List<PlayLevelInfo> PayLevelInfos { get; }
	public List<PayLevelRewardDesc> PayLevelRewardDescs { get; }
	public PayLevelPoolDesc PayLevelPoolDesc { get; set; }
	public PayBundleWindowDesc GrowthFundBundleDesc { get; }
	private bool HasOpenedLessIsMore { get; set; }
	public bool HasResolvedLessIsMoreEntrance { get; set; }
	private bool HasClosedUI { get; set; }
	public static bool LessIsMoreUseGMSDK { get; }
	public static bool LessIsMoreGMSDKTest { get; }
	public bool PaymentEnabled { get; }
	public string PaymentDisabledMessage { get; }
	public bool PaymentIAPEnabled { get; }
	public bool GrowthFundEnabled { get; }
	public bool PaymentBundlesEnabled { get; }
	public bool DiamondEventEnabled { get; }
	public bool ShopEnabled { get; }
	public bool ShopFirst { get; }
	public bool IsEmbeddedPaymentShop { get; }
	public List<LevelUpPassDesc> LevelUpPassDescList { get; }
	public ulong PaymentBundlesNextResetTime { get; set; }
	public List<PayItemData> DiamondProducts { get; }
	public bool IsPaymentBonusOpen { get; }
	public bool StarterTopupTableReady { get; }
	public bool IsStarterTopupPurchasing { get; }
	public bool HasSeenGrowthFund { get; }
	public bool HasSeenGrowthFundV2 { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4B96D74 Offset: 0x4B96D74 VA: 0x4B96D74
	public UIModelPayment.PaymentBundleState get_BundleState() { }

	[CompilerGenerated]
	// RVA: 0x4B96D7C Offset: 0x4B96D7C VA: 0x4B96D7C
	private void set_BundleState(UIModelPayment.PaymentBundleState value) { }

	// RVA: 0x4B96D84 Offset: 0x4B96D84 VA: 0x4B96D84
	public List<PlayLevelInfo> get_PayLevelInfos() { }

	// RVA: 0x4B96DE4 Offset: 0x4B96DE4 VA: 0x4B96DE4
	public List<PayLevelRewardDesc> get_PayLevelRewardDescs() { }

	[CompilerGenerated]
	// RVA: 0x4B96E3C Offset: 0x4B96E3C VA: 0x4B96E3C
	private void set_PayLevelPoolDesc(PayLevelPoolDesc value) { }

	[CompilerGenerated]
	// RVA: 0x4B96E44 Offset: 0x4B96E44 VA: 0x4B96E44
	public PayLevelPoolDesc get_PayLevelPoolDesc() { }

	// RVA: 0x4B96E4C Offset: 0x4B96E4C VA: 0x4B96E4C
	public PayBundleWindowDesc get_GrowthFundBundleDesc() { }

	[CompilerGenerated]
	// RVA: 0x4B96F2C Offset: 0x4B96F2C VA: 0x4B96F2C
	private bool get_HasOpenedLessIsMore() { }

	[CompilerGenerated]
	// RVA: 0x4B96F34 Offset: 0x4B96F34 VA: 0x4B96F34
	public void set_HasOpenedLessIsMore(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4B96F3C Offset: 0x4B96F3C VA: 0x4B96F3C
	public bool get_HasResolvedLessIsMoreEntrance() { }

	[CompilerGenerated]
	// RVA: 0x4B96F44 Offset: 0x4B96F44 VA: 0x4B96F44
	private void set_HasResolvedLessIsMoreEntrance(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4B96F4C Offset: 0x4B96F4C VA: 0x4B96F4C
	private bool get_HasClosedUI() { }

	[CompilerGenerated]
	// RVA: 0x4B96F54 Offset: 0x4B96F54 VA: 0x4B96F54
	public void set_HasClosedUI(bool value) { }

	// RVA: 0x4B96F5C Offset: 0x4B96F5C VA: 0x4B96F5C
	public static bool get_LessIsMoreUseGMSDK() { }

	// RVA: 0x4B97054 Offset: 0x4B97054 VA: 0x4B97054
	public static bool get_LessIsMoreGMSDKTest() { }

	// RVA: 0x4B97450 Offset: 0x4B97450 VA: 0x4B97450
	private static bool LessIsMoreRightOnTime(ulong start, ulong end) { }

	// RVA: 0x4B9766C Offset: 0x4B9766C VA: 0x4B9766C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B976CC Offset: 0x4B976CC VA: 0x4B976CC Slot: 4
	public override void Init() { }

	// RVA: 0x4B9774C Offset: 0x4B9774C VA: 0x4B9774C
	public void InitAfterLogin() { }

	// RVA: 0x4B97CC4 Offset: 0x4B97CC4 VA: 0x4B97CC4
	public void InitDiamondProducts() { }

	// RVA: 0x4B9945C Offset: 0x4B9945C VA: 0x4B9945C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4B994CC Offset: 0x4B994CC VA: 0x4B994CC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B998B4 Offset: 0x4B998B4 VA: 0x4B998B4
	private void GotoState(UIModelPayment.PaymentBundleState next) { }

	// RVA: 0x4B99CC0 Offset: 0x4B99CC0 VA: 0x4B99CC0
	public bool get_PaymentEnabled() { }

	// RVA: 0x4B99D18 Offset: 0x4B99D18 VA: 0x4B99D18
	public string get_PaymentDisabledMessage() { }

	// RVA: 0x4B99DA0 Offset: 0x4B99DA0 VA: 0x4B99DA0
	public bool get_PaymentIAPEnabled() { }

	// RVA: 0x4B99DF8 Offset: 0x4B99DF8 VA: 0x4B99DF8
	public bool get_GrowthFundEnabled() { }

	// RVA: 0x4B99E50 Offset: 0x4B99E50 VA: 0x4B99E50
	public bool get_PaymentBundlesEnabled() { }

	// RVA: 0x4B99F70 Offset: 0x4B99F70 VA: 0x4B99F70
	public bool get_DiamondEventEnabled() { }

	// RVA: 0x4B99FC8 Offset: 0x4B99FC8 VA: 0x4B99FC8
	public bool get_ShopEnabled() { }

	// RVA: 0x4B9A3D4 Offset: 0x4B9A3D4 VA: 0x4B9A3D4
	private bool IsSwitchOpen(ESwitch.SwitchFunc switchType) { }

	// RVA: 0x4B9A4A0 Offset: 0x4B9A4A0 VA: 0x4B9A4A0
	public bool get_ShopFirst() { }

	// RVA: 0x4B9A57C Offset: 0x4B9A57C VA: 0x4B9A57C
	public bool get_IsEmbeddedPaymentShop() { }

	// RVA: 0x4B9A604 Offset: 0x4B9A604 VA: 0x4B9A604
	public void UpdatePaymentBundles(bool force = false, bool silence = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x4B9B608 Offset: 0x4B9B608 VA: 0x4B9B608
	public void GetPaymentBundles(bool force = false, bool silence = false, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4B9B868 Offset: 0x4B9B868 VA: 0x4B9B868
	public void CachePendingPurchaseResults(HashSet<string> pendingProductIds) { }

	// RVA: 0x4B9BA30 Offset: 0x4B9BA30 VA: 0x4B9BA30
	public HashSet<string> GetCachedPendingProductIds() { }

	// RVA: 0x4B9BA90 Offset: 0x4B9BA90 VA: 0x4B9BA90
	public bool HasCachedPendingResults() { }

	// RVA: 0x4B99BAC Offset: 0x4B99BAC VA: 0x4B99BAC
	public void ClearCachedPendingResults() { }

	// RVA: 0x4B9BAF0 Offset: 0x4B9BAF0 VA: 0x4B9BAF0
	public bool ProcessCachedPendingPurchaseResults() { }

	// RVA: 0x4B9C154 Offset: 0x4B9C154 VA: 0x4B9C154
	public List<LevelUpPassDesc> get_LevelUpPassDescList() { }

	// RVA: 0x4B9C1AC Offset: 0x4B9C1AC VA: 0x4B9C1AC
	public ulong get_PaymentBundlesNextResetTime() { }

	// RVA: 0x4B9C28C Offset: 0x4B9C28C VA: 0x4B9C28C
	private void set_PaymentBundlesNextResetTime(ulong value) { }

	// RVA: 0x4B9A8E8 Offset: 0x4B9A8E8 VA: 0x4B9A8E8
	private void OnUpdatedPaymentBundles(HttpErrorCode error, object resObj) { }

	// RVA: 0x4B9CA60 Offset: 0x4B9CA60 VA: 0x4B9CA60
	private void OnGetPaymentBundles(HttpErrorCode error, object resObj) { }

	// RVA: 0x4B9C988 Offset: 0x4B9C988 VA: 0x4B9C988
	public void OnDisplayPaymentBundles() { }

	// RVA: 0x4B9D298 Offset: 0x4B9D298 VA: 0x4B9D298
	public void PurchasePaymentBundle(uint id) { }

	// RVA: 0x4B9D4F8 Offset: 0x4B9D4F8 VA: 0x4B9D4F8
	public UIModelPayment.BundlePurchaseError CheckPaymentBundlePurchasable(uint id) { }

	// RVA: 0x4B9C36C Offset: 0x4B9C36C VA: 0x4B9C36C
	private void PayForPendingPaymentBundle() { }

	// RVA: 0x4B9D864 Offset: 0x4B9D864 VA: 0x4B9D864
	public void OnPaymentBundlePaid(bool success, string productIdentifier, long rebateId) { }

	// RVA: 0x4B9DA28 Offset: 0x4B9DA28 VA: 0x4B9DA28
	private void ExchangePendingPaymentBundle(long rebateId) { }

	// RVA: 0x4B9DFB0 Offset: 0x4B9DFB0 VA: 0x4B9DFB0
	private void OnPaymentBundleExchanged(HttpErrorCode error, object resObj) { }

	// RVA: 0x4B9F0F0 Offset: 0x4B9F0F0 VA: 0x4B9F0F0
	public void OnPaymentBundleReceived(CSPayBundleWindowPurchaseRes resObj) { }

	// RVA: 0x4B9F5D4 Offset: 0x4B9F5D4 VA: 0x4B9F5D4
	public void CacheVersion(UIModelPayment.VersionType versionType) { }

	// RVA: 0x4B9F728 Offset: 0x4B9F728 VA: 0x4B9F728
	public bool SameVersion(UIModelPayment.VersionType versionType) { }

	// RVA: 0x4B9F830 Offset: 0x4B9F830 VA: 0x4B9F830
	private string GetLocalVersion(UIModelPayment.VersionType versionType) { }

	// RVA: 0x4B9F9EC Offset: 0x4B9F9EC VA: 0x4B9F9EC
	public Dictionary<uint, UIModelPayment.PaymentButtonDisplayInfo> GetPaymentButton() { }

	// RVA: 0x4B9FD68 Offset: 0x4B9FD68 VA: 0x4B9FD68
	public List<PayItemData> get_DiamondProducts() { }

	// RVA: 0x4B9FDC0 Offset: 0x4B9FDC0 VA: 0x4B9FDC0
	public bool get_IsPaymentBonusOpen() { }

	// RVA: 0x4B97D2C Offset: 0x4B97D2C VA: 0x4B97D2C
	private void LoadDiamondProductsFromCSV() { }

	// RVA: 0x4B99244 Offset: 0x4B99244 VA: 0x4B99244
	public void LoadDiamondProductsInDemand() { }

	// RVA: 0x4B97B38 Offset: 0x4B97B38 VA: 0x4B97B38
	private void LoadLSMProductFromCsv() { }

	// RVA: 0x4B9FFEC Offset: 0x4B9FFEC VA: 0x4B9FFEC
	public bool CheckCanFirstPayBonusOpen() { }

	// RVA: 0x4BA0100 Offset: 0x4BA0100 VA: 0x4BA0100
	public void ReloadDiamondProducts() { }

	// RVA: 0x4BA01E0 Offset: 0x4BA01E0 VA: 0x4BA01E0
	public void PurchaseDiamondProduct(string productIdentifier) { }

	// RVA: 0x4BA0298 Offset: 0x4BA0298 VA: 0x4BA0298
	private void OnDiamondProductPurchased(string productIdentifier, int quantity) { }

	// RVA: 0x4BA0488 Offset: 0x4BA0488 VA: 0x4BA0488
	public bool get_StarterTopupTableReady() { }

	// RVA: 0x4BA051C Offset: 0x4BA051C VA: 0x4BA051C
	public List<UIModelPayment.PayItemSlot> BuildPayItemSlots() { }

	// RVA: 0x4BA0A3C Offset: 0x4BA0A3C VA: 0x4BA0A3C
	private bool IsStarterTopupRebateMismatched(uint tier, NewbieTopupOfferInfo offer) { }

	// RVA: 0x4BA0C5C Offset: 0x4BA0C5C VA: 0x4BA0C5C
	public bool HasAnyNewbieTopupBonus() { }

	// RVA: 0x4BA0E9C Offset: 0x4BA0E9C VA: 0x4BA0E9C
	public bool HasPendingNewbieTopup() { }

	// RVA: 0x4BA1030 Offset: 0x4BA1030 VA: 0x4BA1030
	public bool IsStarterTopupPending(uint tier) { }

	// RVA: 0x4BA0968 Offset: 0x4BA0968 VA: 0x4BA0968
	private NewbieTopupOfferInfo NewbieTopupOffer(uint tier) { }

	// RVA: 0x4BA10B0 Offset: 0x4BA10B0 VA: 0x4BA10B0
	private PayItemData StarterTopupPayItem(StarterTopup itemData, PayItemData normal) { }

	// RVA: 0x4B98210 Offset: 0x4B98210 VA: 0x4B98210
	public void LoadStarterTopupFromCSV() { }

	// RVA: 0x4BA1374 Offset: 0x4BA1374 VA: 0x4BA1374
	public void ReloadStarterTopupProducts() { }

	// RVA: 0x4BA088C Offset: 0x4BA088C VA: 0x4BA088C
	public bool CanRequestNewbieTopupInfo() { }

	// RVA: 0x4BA14A4 Offset: 0x4BA14A4 VA: 0x4BA14A4
	public void RequestNewbieTopupInfo(bool force = false) { }

	// RVA: 0x4BA1710 Offset: 0x4BA1710 VA: 0x4BA1710
	private void OnGetNewbieTopupInfo(HttpErrorCode httpErrorCode, object obj) { }

	// RVA: 0x4BA1990 Offset: 0x4BA1990 VA: 0x4BA1990
	private void ApplyNewbieTopupInfo(HttpErrorCode httpErrorCode, CSGetNewbieTopupInfoRes res) { }

	// RVA: 0x4BA1E44 Offset: 0x4BA1E44 VA: 0x4BA1E44
	private void RemoveNonPendingNewbieTopupOffers() { }

	// RVA: 0x4BA23F4 Offset: 0x4BA23F4 VA: 0x4BA23F4
	private void ApplyNewbieTopupOffer(NewbieTopupOfferInfo offer, bool notify = true) { }

	// RVA: 0x4BA2218 Offset: 0x4BA2218 VA: 0x4BA2218
	private bool IsValidNewbieTopupOffer(NewbieTopupOfferInfo offer) { }

	// RVA: 0x4BA18E8 Offset: 0x4BA18E8 VA: 0x4BA18E8
	public bool get_IsStarterTopupPurchasing() { }

	// RVA: 0x4BA25B8 Offset: 0x4BA25B8 VA: 0x4BA25B8
	private void GotoStarterTopupState(UIModelPayment.StarterTopupState next) { }

	// RVA: 0x4BA276C Offset: 0x4BA276C VA: 0x4BA276C
	private void EndStarterTopupPurchase() { }

	// RVA: 0x4BA27D8 Offset: 0x4BA27D8 VA: 0x4BA27D8
	public UIModelPayment.StarterTopupPurchaseError CheckStarterTopupPurchasable(uint tier) { }

	// RVA: 0x4BA2B5C Offset: 0x4BA2B5C VA: 0x4BA2B5C
	public void PurchaseStarterTopup(uint tier) { }

	// RVA: 0x4BA3178 Offset: 0x4BA3178 VA: 0x4BA3178
	private void RequestNewbieTopupPurchase(uint tier, uint rebateId) { }

	// RVA: 0x4BA3448 Offset: 0x4BA3448 VA: 0x4BA3448
	private void OnNewbieTopupPurchase(uint tier, HttpErrorCode httpErrorCode, object obj) { }

	// RVA: 0x4BA3768 Offset: 0x4BA3768 VA: 0x4BA3768
	private void OnStarterTopupPurchased(bool success, string productIdentifier, long rebateId, ErrorCode errorCode = -1) { }

	// RVA: 0x4BA3ECC Offset: 0x4BA3ECC VA: 0x4BA3ECC
	public void OnStarterTopupPurchaseDone(CSNewbieTopupPurchaseDoneNtf ntf) { }

	// RVA: 0x4B997E8 Offset: 0x4B997E8 VA: 0x4B997E8
	private void ClearStarterTopupAccountState() { }

	// RVA: 0x4BA410C Offset: 0x4BA410C VA: 0x4BA410C
	public UIModelPayment.LessIsMoreEvent GetLessIsMoreEvent() { }

	// RVA: 0x4BA4174 Offset: 0x4BA4174 VA: 0x4BA4174
	public int GetLessIsMoreTier() { }

	// RVA: 0x4BA42D8 Offset: 0x4BA42D8 VA: 0x4BA42D8
	public void UpdateEventData() { }

	// RVA: 0x4BA4E60 Offset: 0x4BA4E60 VA: 0x4BA4E60
	public void ReloadDiamondEventProducts() { }

	// RVA: 0x4BA4F78 Offset: 0x4BA4F78 VA: 0x4BA4F78
	public bool IsValidDiamondEvent() { }

	// RVA: 0x4BA504C Offset: 0x4BA504C VA: 0x4BA504C
	public bool IsDiamondEventVisible() { }

	// RVA: 0x4BA5360 Offset: 0x4BA5360 VA: 0x4BA5360
	public void SetDiamondEventTipsNum() { }

	// RVA: 0x4BA5418 Offset: 0x4BA5418 VA: 0x4BA5418
	public void PurchaseDiamondEventProduct(string productIdentifier) { }

	// RVA: 0x4BA5568 Offset: 0x4BA5568 VA: 0x4BA5568
	public bool get_HasSeenGrowthFund() { }

	// RVA: 0x4BA5624 Offset: 0x4BA5624 VA: 0x4BA5624
	public void SeenGrowthFund() { }

	// RVA: 0x4BA56E4 Offset: 0x4BA56E4 VA: 0x4BA56E4
	private void UpdateGrowthFundTips() { }

	// RVA: 0x4BA5920 Offset: 0x4BA5920 VA: 0x4BA5920
	public bool Subscribing(PayItemData csv, PayItemData sdk) { }

	// RVA: 0x4BA59D0 Offset: 0x4BA59D0 VA: 0x4BA59D0
	public bool InGracePeriod(PayItemData csv, PayItemData sdk) { }

	// RVA: 0x4BA5A8C Offset: 0x4BA5A8C VA: 0x4BA5A8C
	public bool IsOnHold(PayItemData csv, PayItemData sdk) { }

	// RVA: 0x4BA5B34 Offset: 0x4BA5B34 VA: 0x4BA5B34
	public void GetGrowthFundDescs() { }

	// RVA: 0x4BA5BE0 Offset: 0x4BA5BE0 VA: 0x4BA5BE0
	public void OnGetPayLevelConfig(CSGetPayLevelConfigRes res, LoadingType loadingType = 0) { }

	// RVA: 0x4BA5CF0 Offset: 0x4BA5CF0 VA: 0x4BA5CF0
	public PlayLevelInfo GetPayLevelItemInfo(uint id, uint level) { }

	// RVA: 0x4BA5EFC Offset: 0x4BA5EFC VA: 0x4BA5EFC
	public void GetPayLevelInfo(List<uint> ids, bool silence = false, LoadingType loadingType = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x4BA614C Offset: 0x4BA614C VA: 0x4BA614C
	public void ClaimPayLevelReward(uint id, uint level) { }

	// RVA: 0x4BA6408 Offset: 0x4BA6408 VA: 0x4BA6408
	public ResourceID GetPayLevelRewardIcon(uint level) { }

	// RVA: 0x4BA66D0 Offset: 0x4BA66D0 VA: 0x4BA66D0
	public uint GetTotalPayLevelRewardDiamondCount() { }

	// RVA: 0x4BA68F8 Offset: 0x4BA68F8 VA: 0x4BA68F8
	public uint GetPayLevelMaxLevel() { }

	// RVA: 0x4BA6A80 Offset: 0x4BA6A80 VA: 0x4BA6A80
	public uint GetCurPayLevelInfoFinishedLevel() { }

	// RVA: 0x4BA6DB0 Offset: 0x4BA6DB0 VA: 0x4BA6DB0
	public EStore.PayLevelRewardHintType GetCurPayLevelDescHint() { }

	// RVA: 0x4BA6F40 Offset: 0x4BA6F40 VA: 0x4BA6F40
	public bool HasBoughtGrowthFund() { }

	// RVA: 0x4BA6FB4 Offset: 0x4BA6FB4 VA: 0x4BA6FB4
	private uint GetBundlePurchaseTimes(uint bundleId) { }

	// RVA: 0x4BA57A4 Offset: 0x4BA57A4 VA: 0x4BA57A4
	public bool ExistFinishedPayLevelReward() { }

	// RVA: 0x4BA708C Offset: 0x4BA708C VA: 0x4BA708C
	public bool ExistUnawardedPayLevelReward() { }

	// RVA: 0x4BA7314 Offset: 0x4BA7314 VA: 0x4BA7314
	public EStore.PayLevelInfoState CalcPayLevelInfoState(uint level) { }

	// RVA: 0x4BA7528 Offset: 0x4BA7528 VA: 0x4BA7528
	public void UpdateDiamondProducts(string[] productIdentifiers) { }

	// RVA: 0x4B9EDB8 Offset: 0x4B9EDB8 VA: 0x4B9EDB8
	public bool IsGrowthFundOpen() { }

	// RVA: 0x4B9E68C Offset: 0x4B9E68C VA: 0x4B9E68C
	public bool IsGrowthFundV2Open() { }

	// RVA: 0x4BA7C44 Offset: 0x4BA7C44 VA: 0x4BA7C44
	public bool CheckHasUnlockedButNotPurchasedGrowthFundV2Item() { }

	// RVA: 0x4BA75FC Offset: 0x4BA75FC VA: 0x4BA75FC
	public bool HasBoughtGrowthFundV2() { }

	// RVA: 0x4BA7794 Offset: 0x4BA7794 VA: 0x4BA7794
	public bool HasExistedUnBuyGrowthFundV2() { }

	// RVA: 0x4BA7F38 Offset: 0x4BA7F38 VA: 0x4BA7F38
	public bool HasBoughtGrowthFundV2Item(uint uniqueId) { }

	// RVA: 0x4BA8140 Offset: 0x4BA8140 VA: 0x4BA8140
	public uint GetGrowthFundV2ItemPurchaseTimeByUniqueId(uint uniqueId) { }

	// RVA: 0x4BA7910 Offset: 0x4BA7910 VA: 0x4BA7910
	public bool HasUnclaimedGrowthFundV2Rewards() { }

	// RVA: 0x4BA7E7C Offset: 0x4BA7E7C VA: 0x4BA7E7C
	public LevelUpPassDesc GetLevelUpPassDescByUniqueID(uint uniqueID) { }

	// RVA: 0x4BA8300 Offset: 0x4BA8300 VA: 0x4BA8300
	public PayBundleWindowDesc GetPayBundleWindowDescByUniqueID(uint uniqueID) { }

	// RVA: 0x4BA84B4 Offset: 0x4BA84B4 VA: 0x4BA84B4
	public bool CheckCurrentLevelHasGrowthFundV2() { }

	// RVA: 0x4BA86C4 Offset: 0x4BA86C4 VA: 0x4BA86C4
	public PayBundleWindowDesc GetPayBundleWindowDescByLevel(uint level) { }

	// RVA: 0x4BA88AC Offset: 0x4BA88AC VA: 0x4BA88AC
	public uint GetGrowthFundV2MaxLevel() { }

	// RVA: 0x4BA8968 Offset: 0x4BA8968 VA: 0x4BA8968
	public int GetGrowthFundV2PurchaseTimes() { }

	// RVA: 0x4B9EC0C Offset: 0x4B9EC0C VA: 0x4B9EC0C
	public List<PayBundleWindowDesc> GetGrowthFundV2PayBundleWindowDescList() { }

	// RVA: 0x4BA89C4 Offset: 0x4BA89C4 VA: 0x4BA89C4
	public uint GetNextGrowthFundLevel(uint level) { }

	// RVA: 0x4BA8AF8 Offset: 0x4BA8AF8 VA: 0x4BA8AF8
	public uint GetFirstGrowthFundLevel() { }

	// RVA: 0x4BA8BC0 Offset: 0x4BA8BC0 VA: 0x4BA8BC0
	public EStore.PayLevelInfoState CalcPayLevelInfoStateV2(uint level) { }

	// RVA: 0x4BA8DD4 Offset: 0x4BA8DD4 VA: 0x4BA8DD4
	public bool get_HasSeenGrowthFundV2() { }

	// RVA: 0x4BA8E98 Offset: 0x4BA8E98 VA: 0x4BA8E98
	public void SeenGrowthFundV2() { }

	// RVA: 0x4BA8F58 Offset: 0x4BA8F58 VA: 0x4BA8F58
	private void UpdateGrowthFundV2Tips() { }

	// RVA: 0x4BA8FF8 Offset: 0x4BA8FF8 VA: 0x4BA8FF8
	public bool IsMemberShipOpen() { }

	// RVA: 0x4BA912C Offset: 0x4BA912C VA: 0x4BA912C
	public EInsufficientDiamondsGotoType GetInsufficientDiamondsGotoType() { }

	// RVA: 0x4BA92E8 Offset: 0x4BA92E8 VA: 0x4BA92E8
	public void OnPayLevelItemInfoNotification(PlayLevelInfoWrapper res) { }

	// RVA: 0x4BA9954 Offset: 0x4BA9954 VA: 0x4BA9954
	public void OnReceivedGrowthFundBundle(ExchangeChangeData awards, List<PlayLevelInfo> infos) { }

	// RVA: 0x4BA9CD8 Offset: 0x4BA9CD8 VA: 0x4BA9CD8
	public void .ctor() { }

	// RVA: 0x4BAA1B4 Offset: 0x4BAA1B4 VA: 0x4BAA1B4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4BAA5DC Offset: 0x4BAA5DC VA: 0x4BAA5DC
	private void <PayForPendingPaymentBundle>b__121_0(bool purchasing, string product, long rebateId) { }

	[CompilerGenerated]
	// RVA: 0x4BAA5EC Offset: 0x4BAA5EC VA: 0x4BAA5EC
	private void <GetPayLevelInfo>b__217_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BAA734 Offset: 0x4BAA734 VA: 0x4BAA734
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4BAA73C Offset: 0x4BAA73C VA: 0x4BAA73C
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4BAA744 Offset: 0x4BAA744 VA: 0x4BAA744
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PaymentBundleState // TypeDefIndex: 26733
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.PaymentBundleState NotLoaded = 0;
	public const UIModelPayment.PaymentBundleState Loading = 1;
	public const UIModelPayment.PaymentBundleState Loaded = 2;
	public const UIModelPayment.PaymentBundleState Paying = 3;
	public const UIModelPayment.PaymentBundleState Exchanging = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TopupEventType // TypeDefIndex: 26734
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.TopupEventType DiamondEvent = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BundlePurchaseError // TypeDefIndex: 26735
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.BundlePurchaseError None = 0;
	public const UIModelPayment.BundlePurchaseError NotLoaded = 1;
	public const UIModelPayment.BundlePurchaseError Missing = 2;
	public const UIModelPayment.BundlePurchaseError SoldOut = 3;
	public const UIModelPayment.BundlePurchaseError Pending = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PaymentBundlesDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26737
{

	// Fields
	private static UIModelPayment.PaymentBundlesDelegate _I; // 0x0
	private bool growthFundFetched; // 0x38
	private bool m_GrowthFundV2Fetched; // 0x39

	// Properties
	public static UIModelPayment.PaymentBundlesDelegate I { get; }
	public override string Name { get; }
	public override bool NeedPendingPurchasesScanned { get; }

	// Methods

	// RVA: 0x4B978E0 Offset: 0x4B978E0 VA: 0x4B978E0
	public static UIModelPayment.PaymentBundlesDelegate get_I() { }

	// RVA: 0x4BAA754 Offset: 0x4BAA754 VA: 0x4BAA754 Slot: 4
	public override string get_Name() { }

	// RVA: 0x4BAA7DC Offset: 0x4BAA7DC VA: 0x4BAA7DC Slot: 12
	public override bool get_NeedPendingPurchasesScanned() { }

	// RVA: 0x4BAA83C Offset: 0x4BAA83C VA: 0x4BAA83C Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4BAA950 Offset: 0x4BAA950 VA: 0x4BAA950 Slot: 19
	public override void OnProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x4BAB024 Offset: 0x4BAB024 VA: 0x4BAB024 Slot: 13
	public override void OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] results) { }

	// RVA: 0x4BAB094 Offset: 0x4BAB094 VA: 0x4BAB094 Slot: 15
	public override bool OnPendingPurchasesScanned(PayUtility.PaymentDelegate.PendingPurchaseResult[] results) { }

	// RVA: 0x4BAA74C Offset: 0x4BAA74C VA: 0x4BAA74C
	public void .ctor() { }

	// RVA: 0x4BAB168 Offset: 0x4BAB168 VA: 0x4BAB168
	public bool <>iFixBaseProxy_get_NeedPendingPurchasesScanned() { }

	// RVA: 0x4BAB170 Offset: 0x4BAB170 VA: 0x4BAB170
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4BAB178 Offset: 0x4BAB178 VA: 0x4BAB178
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4BAB180 Offset: 0x4BAB180 VA: 0x4BAB180
	public void <>iFixBaseProxy_OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] P0) { }

	// RVA: 0x4BAB188 Offset: 0x4BAB188 VA: 0x4BAB188
	public bool <>iFixBaseProxy_OnPendingPurchasesScanned(PayUtility.PaymentDelegate.PendingPurchaseResult[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26736
{

	// Fields
	public static readonly UIModelPayment.PaymentBundlesDelegate.<>c <>9; // 0x0
	public static Func<PayBundleWindowDesc, string> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x4BAB190 Offset: 0x4BAB190 VA: 0x4BAB190
	private static void .cctor() { }

	// RVA: 0x4BAB1F4 Offset: 0x4BAB1F4 VA: 0x4BAB1F4
	public void .ctor() { }

	// RVA: 0x4BAB1FC Offset: 0x4BAB1FC VA: 0x4BAB1FC
	internal string <OnProductsUpdated>b__10_0(PayBundleWindowDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum VersionType // TypeDefIndex: 26738
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.VersionType IAPProducts = 0;
	public const UIModelPayment.VersionType PaymentBundles = 1;
	public const UIModelPayment.VersionType RebateCard = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VersionInfo // TypeDefIndex: 26739
{

	// Fields
	public string PlayerPrefsKey; // 0x10
	public Func<string> LocalOverride; // 0x18
	public Func<string> Remote; // 0x20

	// Methods

	// RVA: 0x4BAA5D4 Offset: 0x4BAA5D4 VA: 0x4BAA5D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PaymentButtonStyle // TypeDefIndex: 26740
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.PaymentButtonStyle FirstTime = 1;
	public const UIModelPayment.PaymentButtonStyle SecondTime = 2;
	public const UIModelPayment.PaymentButtonStyle LessIsMore = 3;
	public const UIModelPayment.PaymentButtonStyle GrowthFundV2 = 4;
	public const UIModelPayment.PaymentButtonStyle Normal = 5;
	public const UIModelPayment.PaymentButtonStyle SquadTreasure = 6;
	public const UIModelPayment.PaymentButtonStyle Finished = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PaymentButtonDisplayInfo // TypeDefIndex: 26741
{

	// Fields
	public string CdnUrl; // 0x10
	public uint StartTime; // 0x18
	public uint EndTime; // 0x1C
	public uint subtype; // 0x20
	public uint gopos; // 0x24
	public string subgopos; // 0x28

	// Methods

	// RVA: 0x4B9FD60 Offset: 0x4B9FD60 VA: 0x4B9FD60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DiamondProductsDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26742
{

	// Fields
	private static UIModelPayment.DiamondProductsDelegate _I; // 0x0
	[CompilerGenerated]
	private string[] <ProductsInDemand>k__BackingField; // 0x38

	// Properties
	public static UIModelPayment.DiamondProductsDelegate I { get; }
	public override string Name { get; }
	public override string[] ProductsInDemand { get; set; }

	// Methods

	// RVA: 0x4B97818 Offset: 0x4B97818 VA: 0x4B97818
	public static UIModelPayment.DiamondProductsDelegate get_I() { }

	// RVA: 0x4BAB220 Offset: 0x4BAB220 VA: 0x4BAB220 Slot: 4
	public override string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x4BAB2A8 Offset: 0x4BAB2A8 VA: 0x4BAB2A8 Slot: 5
	public override string[] get_ProductsInDemand() { }

	[CompilerGenerated]
	// RVA: 0x4BAB2B0 Offset: 0x4BAB2B0 VA: 0x4BAB2B0 Slot: 6
	public override void set_ProductsInDemand(string[] value) { }

	// RVA: 0x4BAB2B8 Offset: 0x4BAB2B8 VA: 0x4BAB2B8 Slot: 19
	public override void OnProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x4BAB3CC Offset: 0x4BAB3CC VA: 0x4BAB3CC Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4BAB5D4 Offset: 0x4BAB5D4 VA: 0x4BAB5D4 Slot: 24
	public override string[] OnGetProductsInDemand(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result) { }

	// RVA: 0x4BAB218 Offset: 0x4BAB218 VA: 0x4BAB218
	public void .ctor() { }

	// RVA: 0x4BAB684 Offset: 0x4BAB684 VA: 0x4BAB684
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4BAB68C Offset: 0x4BAB68C VA: 0x4BAB68C
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4BAB694 Offset: 0x4BAB694 VA: 0x4BAB694
	public string[] <>iFixBaseProxy_OnGetProductsInDemand(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PayItemSlot // TypeDefIndex: 26743
{

	// Fields
	public PayItemData Item; // 0x10
	public bool Pending; // 0x18
	public uint StarterTier; // 0x1C

	// Methods

	// RVA: 0x4BA0A34 Offset: 0x4BA0A34 VA: 0x4BA0A34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum StarterTopupState // TypeDefIndex: 26744
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.StarterTopupState Idle = 0;
	public const UIModelPayment.StarterTopupState Paying = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum StarterTopupPurchaseError // TypeDefIndex: 26745
{

	// Fields
	public int value__; // 0x0
	public const UIModelPayment.StarterTopupPurchaseError None = 0;
	public const UIModelPayment.StarterTopupPurchaseError Busy = 1;
	public const UIModelPayment.StarterTopupPurchaseError NotAvailable = 2;
	public const UIModelPayment.StarterTopupPurchaseError NotReady = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StarterTopupDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26746
{

	// Fields
	private static UIModelPayment.StarterTopupDelegate _I; // 0x0
	[CompilerGenerated]
	private string[] <ProductsInDemand>k__BackingField; // 0x38

	// Properties
	public static UIModelPayment.StarterTopupDelegate I { get; }
	public override string Name { get; }
	public override string[] ProductsInDemand { get; set; }

	// Methods

	// RVA: 0x4B97A70 Offset: 0x4B97A70 VA: 0x4B97A70
	public static UIModelPayment.StarterTopupDelegate get_I() { }

	// RVA: 0x4BAB6A4 Offset: 0x4BAB6A4 VA: 0x4BAB6A4 Slot: 4
	public override string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x4BAB72C Offset: 0x4BAB72C VA: 0x4BAB72C Slot: 5
	public override string[] get_ProductsInDemand() { }

	[CompilerGenerated]
	// RVA: 0x4BAB734 Offset: 0x4BAB734 VA: 0x4BAB734 Slot: 6
	public override void set_ProductsInDemand(string[] value) { }

	// RVA: 0x4BAB73C Offset: 0x4BAB73C VA: 0x4BAB73C Slot: 19
	public override void OnProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x4BAB850 Offset: 0x4BAB850 VA: 0x4BAB850 Slot: 21
	public override void OnRebateOptionsUpdated(string reason, bool result, long[] rebateIds) { }

	// RVA: 0x4BAB9A0 Offset: 0x4BAB9A0 VA: 0x4BAB9A0 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4BABB20 Offset: 0x4BABB20 VA: 0x4BABB20 Slot: 25
	public override void OnPurchasing(string reason, bool willPurchase, string productIdentifier, long rebateId, bool isEvent, long eventId) { }

	// RVA: 0x4BAB69C Offset: 0x4BAB69C VA: 0x4BAB69C
	public void .ctor() { }

	// RVA: 0x4BABC70 Offset: 0x4BABC70 VA: 0x4BABC70
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4BABC78 Offset: 0x4BABC78 VA: 0x4BABC78
	public void <>iFixBaseProxy_OnRebateOptionsUpdated(string P0, bool P1, long[] P2) { }

	// RVA: 0x4BABC80 Offset: 0x4BABC80 VA: 0x4BABC80
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4BABC88 Offset: 0x4BABC88 VA: 0x4BABC88
	public void <>iFixBaseProxy_OnPurchasing(string P0, bool P1, string P2, long P3, bool P4, long P5) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LessIsMoreEvent // TypeDefIndex: 26748
{

	// Fields
	public UIModelPayment.LessIsMoreEvent.Tier[] Tiers; // 0x10
	public bool Eligible; // 0x18
	public bool Pending; // 0x19
	public ulong StartTime; // 0x20
	public ulong EndTime; // 0x28
	public long SDKEventId; // 0x30

	// Methods

	// RVA: 0x4BABC90 Offset: 0x4BABC90 VA: 0x4BABC90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Tier // TypeDefIndex: 26747
{

	// Fields
	public uint TierId; // 0x10
	public uint MinDiamonds; // 0x14
	public float Price; // 0x18
	public long ItemId; // 0x20
	public long RebateId; // 0x28
	public uint GainDiamonds; // 0x30

	// Methods

	// RVA: 0x4BABC98 Offset: 0x4BABC98 VA: 0x4BABC98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LessIsMoreDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 26751
{

	// Fields
	private static UIModelPayment.LessIsMoreDelegate _I; // 0x0
	[CompilerGenerated]
	private UIModelPayment.LessIsMoreEvent <Event>k__BackingField; // 0x38
	private int _ReloadFailures; // 0x40
	private ulong _LastLoadEventConfigsTimestamp; // 0x48
	private bool _LastLoadEventConfigsResult; // 0x50
	private ulong _LastLoadEventProductsTimestamp; // 0x58
	private bool _LastLoadEventProductsResult; // 0x60

	// Properties
	public static UIModelPayment.LessIsMoreDelegate I { get; }
	public override string Name { get; }
	public override string EventTypeInDemand { get; }
	public UIModelPayment.LessIsMoreEvent Event { get; set; }
	private int MaxReloadFailures { get; }
	private ulong MinReloadInterval { get; }
	private ulong PendingReloadInterval { get; }

	// Methods

	// RVA: 0x4B979A8 Offset: 0x4B979A8 VA: 0x4B979A8
	public static UIModelPayment.LessIsMoreDelegate get_I() { }

	// RVA: 0x4BABCA8 Offset: 0x4BABCA8 VA: 0x4BABCA8 Slot: 4
	public override string get_Name() { }

	// RVA: 0x4BABD30 Offset: 0x4BABD30 VA: 0x4BABD30 Slot: 9
	public override string get_EventTypeInDemand() { }

	// RVA: 0x4BABE18 Offset: 0x4BABE18 VA: 0x4BABE18 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	[CompilerGenerated]
	// RVA: 0x4BABF9C Offset: 0x4BABF9C VA: 0x4BABF9C
	public UIModelPayment.LessIsMoreEvent get_Event() { }

	[CompilerGenerated]
	// RVA: 0x4BABFA4 Offset: 0x4BABFA4 VA: 0x4BABFA4
	private void set_Event(UIModelPayment.LessIsMoreEvent value) { }

	// RVA: 0x4B99768 Offset: 0x4B99768 VA: 0x4B99768
	public void ClearEvent() { }

	// RVA: 0x4BABFAC Offset: 0x4BABFAC VA: 0x4BABFAC
	public void SetEventFromGame(DiamondSpendEventInfo info) { }

	// RVA: 0x4BAC7D8 Offset: 0x4BAC7D8 VA: 0x4BAC7D8
	private void SetEventFromSDK() { }

	// RVA: 0x4BAD898 Offset: 0x4BAD898 VA: 0x4BAD898
	private void NotifyEntranceResolved() { }

	[IDTag(0)]
	// RVA: 0x4BAD158 Offset: 0x4BAD158 VA: 0x4BAD158
	private bool ShouldDisplayEvent(SDKIAP.Event e) { }

	[IDTag(1)]
	// RVA: 0x4BAD554 Offset: 0x4BAD554 VA: 0x4BAD554
	private bool ShouldDisplayEvent(SDKIAP.EventDatum d) { }

	// RVA: 0x4BADA74 Offset: 0x4BADA74 VA: 0x4BADA74
	private int get_MaxReloadFailures() { }

	// RVA: 0x4BADBC4 Offset: 0x4BADBC4 VA: 0x4BADBC4
	private ulong get_MinReloadInterval() { }

	// RVA: 0x4BADCE4 Offset: 0x4BADCE4 VA: 0x4BADCE4
	private ulong get_PendingReloadInterval() { }

	// RVA: 0x4BA4390 Offset: 0x4BA4390 VA: 0x4BA4390
	public void ReloadEvent() { }

	// RVA: 0x4BADE04 Offset: 0x4BADE04 VA: 0x4BADE04 Slot: 16
	public override void OnEventConfigsUpdated(string reason, bool result) { }

	// RVA: 0x4BAE344 Offset: 0x4BAE344 VA: 0x4BAE344 Slot: 17
	public override void OnEventConfigsAbsent(string reason, bool result) { }

	// RVA: 0x4BAE3D4 Offset: 0x4BAE3D4 VA: 0x4BAE3D4 Slot: 18
	public override void OnEventConfigsLoadSkipped() { }

	// RVA: 0x4BAE440 Offset: 0x4BAE440 VA: 0x4BAE440 Slot: 20
	public override void OnEventProductsAndDataUpdate(string reason, bool result) { }

	// RVA: 0x4BAE6B0 Offset: 0x4BAE6B0 VA: 0x4BAE6B0 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x4BAE8AC Offset: 0x4BAE8AC VA: 0x4BAE8AC Slot: 23
	public override bool OnEventProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, int quantity) { }

	// RVA: 0x4BABCA0 Offset: 0x4BABCA0 VA: 0x4BABCA0
	public void .ctor() { }

	// RVA: 0x4BAEAD4 Offset: 0x4BAEAD4 VA: 0x4BAEAD4
	public string <>iFixBaseProxy_get_EventTypeInDemand() { }

	// RVA: 0x4BAEADC Offset: 0x4BAEADC VA: 0x4BAEADC
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x4BAEAE4 Offset: 0x4BAEAE4 VA: 0x4BAEAE4
	public void <>iFixBaseProxy_OnEventConfigsUpdated(string P0, bool P1) { }

	// RVA: 0x4BAEAEC Offset: 0x4BAEAEC VA: 0x4BAEAEC
	public void <>iFixBaseProxy_OnEventConfigsAbsent(string P0, bool P1) { }

	// RVA: 0x4BAEAF4 Offset: 0x4BAEAF4 VA: 0x4BAEAF4
	public void <>iFixBaseProxy_OnEventConfigsLoadSkipped() { }

	// RVA: 0x4BAEAFC Offset: 0x4BAEAFC VA: 0x4BAEAFC
	public void <>iFixBaseProxy_OnEventProductsAndDataUpdate(string P0, bool P1) { }

	// RVA: 0x4BAEB04 Offset: 0x4BAEB04 VA: 0x4BAEB04
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x4BAEB0C Offset: 0x4BAEB0C VA: 0x4BAEB0C
	public bool <>iFixBaseProxy_OnEventProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, int P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LessIsMoreExtraInfo // TypeDefIndex: 26749
{

	// Fields
	public int price_tier; // 0x10
	public int tier_diamond_min; // 0x14
	public int diamond_num; // 0x18

	// Methods

	// RVA: 0x4BAEB14 Offset: 0x4BAEB14 VA: 0x4BAEB14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26750
{

	// Fields
	public static readonly UIModelPayment.LessIsMoreDelegate.<>c <>9; // 0x0
	public static Predicate<DiamondSpendEventDesc> <>9__13_0; // 0x8
	public static Comparison<UIModelPayment.LessIsMoreEvent.Tier> <>9__13_1; // 0x10
	public static Comparison<UIModelPayment.LessIsMoreEvent.Tier> <>9__15_0; // 0x18

	// Methods

	// RVA: 0x4BAEB1C Offset: 0x4BAEB1C VA: 0x4BAEB1C
	private static void .cctor() { }

	// RVA: 0x4BAEB80 Offset: 0x4BAEB80 VA: 0x4BAEB80
	public void .ctor() { }

	// RVA: 0x4BAEB88 Offset: 0x4BAEB88 VA: 0x4BAEB88
	internal bool <SetEventFromGame>b__13_0(DiamondSpendEventDesc desc) { }

	// RVA: 0x4BAEBFC Offset: 0x4BAEBFC VA: 0x4BAEBFC
	internal int <SetEventFromGame>b__13_1(UIModelPayment.LessIsMoreEvent.Tier a, UIModelPayment.LessIsMoreEvent.Tier b) { }

	// RVA: 0x4BAEC28 Offset: 0x4BAEC28 VA: 0x4BAEC28
	internal int <SetEventFromSDK>b__15_0(UIModelPayment.LessIsMoreEvent.Tier a, UIModelPayment.LessIsMoreEvent.Tier b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26752
{

	// Fields
	public static readonly UIModelPayment.<>c <>9; // 0x0
	public static Comparison<LevelUpPassDesc> <>9__114_0; // 0x8
	public static Predicate<PayBundleWindowDesc> <>9__114_1; // 0x10
	public static Converter<PayBundleWindowDesc, string> <>9__114_2; // 0x18
	public static Predicate<PayBundleWindowDesc> <>9__114_3; // 0x20
	public static Converter<PayBundleWindowDesc, string> <>9__114_4; // 0x28
	public static Comparison<LevelUpPassDesc> <>9__115_0; // 0x30
	public static Converter<AwardDesc, BaseItemInfo> <>9__126_0; // 0x38
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__126_1; // 0x40
	public static Converter<PayItemData, string> <>9__142_0; // 0x48
	public static Converter<PayItemData, string> <>9__169_0; // 0x50
	public static Converter<PayItemData, long> <>9__169_1; // 0x58
	public static Comparison<PayBundleWindowDesc> <>9__244_0; // 0x60

	// Methods

	// RVA: 0x4BAEC54 Offset: 0x4BAEC54 VA: 0x4BAEC54
	private static void .cctor() { }

	// RVA: 0x4BAECB8 Offset: 0x4BAECB8 VA: 0x4BAECB8
	public void .ctor() { }

	// RVA: 0x4BAECC0 Offset: 0x4BAECC0 VA: 0x4BAECC0
	internal int <OnUpdatedPaymentBundles>b__114_0(LevelUpPassDesc a, LevelUpPassDesc b) { }

	// RVA: 0x4BAECEC Offset: 0x4BAECEC VA: 0x4BAECEC
	internal bool <OnUpdatedPaymentBundles>b__114_1(PayBundleWindowDesc bundle) { }

	// RVA: 0x4BAED0C Offset: 0x4BAED0C VA: 0x4BAED0C
	internal string <OnUpdatedPaymentBundles>b__114_2(PayBundleWindowDesc bundle) { }

	// RVA: 0x4BAED88 Offset: 0x4BAED88 VA: 0x4BAED88
	internal bool <OnUpdatedPaymentBundles>b__114_3(PayBundleWindowDesc bundle) { }

	// RVA: 0x4BAEDA8 Offset: 0x4BAEDA8 VA: 0x4BAEDA8
	internal string <OnUpdatedPaymentBundles>b__114_4(PayBundleWindowDesc bundle) { }

	// RVA: 0x4BAEE24 Offset: 0x4BAEE24 VA: 0x4BAEE24
	internal int <OnGetPaymentBundles>b__115_0(LevelUpPassDesc a, LevelUpPassDesc b) { }

	// RVA: 0x4BAEE50 Offset: 0x4BAEE50 VA: 0x4BAEE50
	internal BaseItemInfo <OnPaymentBundleReceived>b__126_0(AwardDesc reward) { }

	// RVA: 0x4BAEED8 Offset: 0x4BAEED8 VA: 0x4BAEED8
	internal CommonRewardItemInfo <OnPaymentBundleReceived>b__126_1(BaseItemInfo item) { }

	// RVA: 0x4BAEEE4 Offset: 0x4BAEEE4 VA: 0x4BAEEE4
	internal string <LoadDiamondProductsInDemand>b__142_0(PayItemData product) { }

	// RVA: 0x4BAEEFC Offset: 0x4BAEEFC VA: 0x4BAEEFC
	internal string <LoadStarterTopupFromCSV>b__169_0(PayItemData product) { }

	// RVA: 0x4BAEF14 Offset: 0x4BAEF14 VA: 0x4BAEF14
	internal long <LoadStarterTopupFromCSV>b__169_1(PayItemData product) { }

	// RVA: 0x4BAEF2C Offset: 0x4BAEF2C VA: 0x4BAEF2C
	internal int <GetGrowthFundV2PayBundleWindowDescList>b__244_0(PayBundleWindowDesc a, PayBundleWindowDesc b) { }

	// RVA: 0x4BAEF58 Offset: 0x4BAEF58 VA: 0x4BAEF58
	internal string <.cctor>b__258_0() { }

	// RVA: 0x4BAEFC8 Offset: 0x4BAEFC8 VA: 0x4BAEFC8
	internal string <.cctor>b__258_1() { }

	// RVA: 0x4BAF044 Offset: 0x4BAF044 VA: 0x4BAF044
	internal string <.cctor>b__258_2() { }

	// RVA: 0x4BAF0B4 Offset: 0x4BAF0B4 VA: 0x4BAF0B4
	internal string <.cctor>b__258_3() { }

	// RVA: 0x4BAF130 Offset: 0x4BAF130 VA: 0x4BAF130
	internal string <.cctor>b__258_4() { }

	// RVA: 0x4BAF1A0 Offset: 0x4BAF1A0 VA: 0x4BAF1A0
	internal string <.cctor>b__258_5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass189_0 // TypeDefIndex: 26753
{

	// Fields
	public UIModelPayment <>4__this; // 0x10
	public uint tier; // 0x18

	// Methods

	// RVA: 0x4BA3440 Offset: 0x4BA3440 VA: 0x4BA3440
	public void .ctor() { }

	// RVA: 0x4BAF21C Offset: 0x4BAF21C VA: 0x4BAF21C
	internal void <RequestNewbieTopupPurchase>b__0(HttpErrorCode httpErrorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_0 // TypeDefIndex: 26754
{

	// Fields
	public UIModelPayment <>4__this; // 0x10
	public uint id; // 0x18
	public uint level; // 0x1C

	// Methods

	// RVA: 0x4BA6400 Offset: 0x4BA6400 VA: 0x4BA6400
	public void .ctor() { }

	// RVA: 0x4BAF244 Offset: 0x4BAF244 VA: 0x4BAF244
	internal void <ClaimPayLevelReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass227_0 // TypeDefIndex: 26755
{

	// Fields
	public PayLevelRewardDesc item; // 0x10

	// Methods

	// RVA: 0x4BA730C Offset: 0x4BA730C VA: 0x4BA730C
	public void .ctor() { }

	// RVA: 0x4BAF4EC Offset: 0x4BAF4EC VA: 0x4BAF4EC
	internal bool <ExistUnawardedPayLevelReward>b__0(PlayLevelInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass256_0 // TypeDefIndex: 26756
{

	// Fields
	public string param; // 0x10

	// Methods

	// RVA: 0x4BA9CD0 Offset: 0x4BA9CD0 VA: 0x4BA9CD0
	public void .ctor() { }

	// RVA: 0x4BAF538 Offset: 0x4BAF538 VA: 0x4BAF538
	internal void <OnReceivedGrowthFundBundle>b__0() { }
}
