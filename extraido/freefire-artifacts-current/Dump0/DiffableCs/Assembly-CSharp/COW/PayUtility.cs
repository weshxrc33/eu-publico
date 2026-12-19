// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class PayUtility // TypeDefIndex: 24567
{

	// Fields
	internal static readonly DateTime APOCH_UTC; // 0x0
	private static bool _Inited; // 0x8
	private static Nullable<bool> _HasCountryCodeFromStore; // 0x9
	private static string _CountryCodeFromStore; // 0x10
	private static bool _CountryCodeFromStoreRequested; // 0x18
	private static int _CountryCodeFromStoreRequestVersion; // 0x1C
	private static bool _CountryCodeFromStoreNotified; // 0x20
	[CompilerGenerated]
	private static string <PaymentLimitResetTimeString>k__BackingField; // 0x28
	private static Dictionary<string, PayUtility.PaymentDelegate> _PaymentDelegates; // 0x30
	[CompilerGenerated]
	private static bool <ScanningIAPInventory>k__BackingField; // 0x38
	[CompilerGenerated]
	private static bool <ObtainingPendingTransactions>k__BackingField; // 0x39
	public static readonly AES.AESOption PaymentShopAesOption; // 0x40
	private static Dictionary<string, PayItemData> _FetchedProductsByIdentifier; // 0x48
	private static Dictionary<string, PayItemData> _FetchedEventProductsByIdentifier; // 0x50
	private static Dictionary<string, Dictionary<long, SDKIAP.Event>> _FetchedEventConfigs; // 0x58
	private static Dictionary<string, Dictionary<long, SDKIAP.EventDatum>> _FetchedEventData; // 0x60
	private static Dictionary<long, RebateItemData> _RebateItems; // 0x68
	[CompilerGenerated]
	private static PaymentAction <_LastPaymentAction>k__BackingField; // 0x70
	[CompilerGenerated]
	private static PaymentAction <_LastPaymentAttempt>k__BackingField; // 0x78
	[CompilerGenerated]
	private static string <LastPaymentProductIdentifier>k__BackingField; // 0x80
	[CompilerGenerated]
	private static bool <IsLoggedIn>k__BackingField; // 0x88
	private static SDKType LastSDKType; // 0x8C
	private static string LastSDKID; // 0x90
	private static bool SDKAccountChanged; // 0x98
	private static Dictionary<int, string> _PaymentErrorCodeToMsgLocKey; // 0xA0
	private const int SecondsInDay = 86400;
	private const int RebateRedeemResetSecondsInDay_UTC = 68400;

	// Properties
	public static Nullable<bool> HasCountryCodeFromStore { get; }
	public static string CountryCodeFromStore { get; }
	public static bool TestPaymentChannelEnabled { get; }
	private static string IAP_ITEM_IDENTIFIER_TEMPLATE_APP_STORE { get; }
	private static string IAPItemIdentifierTemplate { get; }
	public static string PaymentLimitResetTimeString { get; set; }
	public static bool ShouldRecommitBeforePayment { get; }
	public static bool ScanningIAPInventory { get; set; }
	public static bool ObtainingPendingTransactions { get; set; }
	private static PayUtility.E_PaymentShopFallbackStrategy PaymentShopFallbackStrategy { get; }
	private static bool PreferExternalUnityPaymentShop { get; }
	public static Dictionary<long, RebateItemData> RebateItems { get; }
	private static PaymentAction _LastPaymentAction { get; set; }
	private static PaymentAction _LastPaymentAttempt { get; set; }
	public static string LastPaymentProductIdentifier { get; set; }
	public static bool IsLoggedIn { get; set; }
	public static bool Pending { get; }
	private static bool ShowIAPFailureSignature { get; }

	// Methods

	// RVA: 0x4437C48 Offset: 0x4437C48 VA: 0x4437C48
	internal static DateTime SecondsAfterApoch(long seconds) { }

	[IDTag(1)]
	// RVA: 0x4437D54 Offset: 0x4437D54 VA: 0x4437D54
	public static string USD(float price) { }

	[IDTag(0)]
	// RVA: 0x4437E24 Offset: 0x4437E24 VA: 0x4437E24
	public static string USD(string price) { }

	// RVA: 0x4437EAC Offset: 0x4437EAC VA: 0x4437EAC
	public static Nullable<bool> get_HasCountryCodeFromStore() { }

	// RVA: 0x4437F58 Offset: 0x4437F58 VA: 0x4437F58
	public static string get_CountryCodeFromStore() { }

	// RVA: 0x4438004 Offset: 0x4438004 VA: 0x4438004
	public static bool get_TestPaymentChannelEnabled() { }

	// RVA: 0x4438044 Offset: 0x4438044 VA: 0x4438044
	private static void Uninit() { }

	// RVA: 0x44380E8 Offset: 0x44380E8 VA: 0x44380E8
	private static string get_IAP_ITEM_IDENTIFIER_TEMPLATE_APP_STORE() { }

	// RVA: 0x44381C8 Offset: 0x44381C8 VA: 0x44381C8
	private static string get_IAPItemIdentifierTemplate() { }

	[CompilerGenerated]
	// RVA: 0x4438258 Offset: 0x4438258 VA: 0x4438258
	public static string get_PaymentLimitResetTimeString() { }

	[CompilerGenerated]
	// RVA: 0x44382D4 Offset: 0x44382D4 VA: 0x44382D4
	public static void set_PaymentLimitResetTimeString(string value) { }

	// RVA: 0x4438340 Offset: 0x4438340 VA: 0x4438340
	public static bool get_ShouldRecommitBeforePayment() { }

	// RVA: 0x443852C Offset: 0x443852C VA: 0x443852C
	private static void Init(int serverID = 0) { }

	// RVA: 0x4438B84 Offset: 0x4438B84 VA: 0x4438B84
	public static void PreloadCountryCodeFromStore() { }

	// RVA: 0x44389C8 Offset: 0x44389C8 VA: 0x44389C8
	private static void NotifyPreloadedCountryCodeFromStore() { }

	// RVA: 0x44388EC Offset: 0x44388EC VA: 0x44388EC
	private static void InitCountryCodeFromStore() { }

	// RVA: 0x4438BCC Offset: 0x4438BCC VA: 0x4438BCC
	private static void InitCountryCodeFromStore_iOS(int requestVersion) { }

	// RVA: 0x4438E0C Offset: 0x4438E0C VA: 0x4438E0C
	private static void SetCountryCodeFromStoreResult(string countryCode, int requestVersion) { }

	// RVA: 0x4438F50 Offset: 0x4438F50 VA: 0x4438F50
	private static void NotifyCountryCodeFromStoreResolved() { }

	// RVA: 0x4439168 Offset: 0x4439168 VA: 0x4439168
	public static void Register(PayUtility.PaymentDelegate del) { }

	// RVA: 0x4439244 Offset: 0x4439244 VA: 0x4439244
	public static void Unregister(PayUtility.PaymentDelegate del) { }

	// RVA: 0x44393A0 Offset: 0x44393A0 VA: 0x44393A0
	private static PayUtility.PaymentDelegate.ProductPurchasedResult Convert(SDKIAPTaskResult result) { }

	// RVA: 0x44394B4 Offset: 0x44394B4 VA: 0x44394B4
	private static void NotifyDelegates_ProductPurchased(SDKIAPTaskInfo info, SDKIAPTaskResult result, bool isEvent, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x443AE48 Offset: 0x443AE48 VA: 0x443AE48
	private static void ClearTransactions(bool notify = false) { }

	[CompilerGenerated]
	// RVA: 0x443B1A4 Offset: 0x443B1A4 VA: 0x443B1A4
	public static bool get_ScanningIAPInventory() { }

	[CompilerGenerated]
	// RVA: 0x443B220 Offset: 0x443B220 VA: 0x443B220
	private static void set_ScanningIAPInventory(bool value) { }

	[CompilerGenerated]
	// RVA: 0x443B2AC Offset: 0x443B2AC VA: 0x443B2AC
	public static bool get_ObtainingPendingTransactions() { }

	[CompilerGenerated]
	// RVA: 0x443B328 Offset: 0x443B328 VA: 0x443B328
	private static void set_ObtainingPendingTransactions(bool value) { }

	// RVA: 0x443B3B4 Offset: 0x443B3B4 VA: 0x443B3B4
	private static void ObtainPendingTransactions(bool notify = false) { }

	// RVA: 0x443B518 Offset: 0x443B518 VA: 0x443B518
	private static void ScanIAPInventory(bool notify = false, bool collectPendingPurchases = false) { }

	// RVA: 0x443B698 Offset: 0x443B698 VA: 0x443B698
	private static void SetPaymentShopUrl() { }

	// RVA: 0x443B914 Offset: 0x443B914 VA: 0x443B914
	private static void ShowPlatformPromotionProductMessageBox() { }

	// RVA: 0x443BA8C Offset: 0x443BA8C VA: 0x443BA8C
	private static PayUtility.E_PaymentShopFallbackStrategy get_PaymentShopFallbackStrategy() { }

	// RVA: 0x443BC4C Offset: 0x443BC4C VA: 0x443BC4C
	public static void DisplayPaymentShop() { }

	// RVA: 0x443C378 Offset: 0x443C378 VA: 0x443C378
	private static bool get_PreferExternalUnityPaymentShop() { }

	// RVA: 0x443BCE4 Offset: 0x443BCE4 VA: 0x443BCE4
	public static void DisplayUnityPaymentShop() { }

	// RVA: 0x443C478 Offset: 0x443C478 VA: 0x443C478
	public static void OnApplicationPause(bool paused) { }

	// RVA: 0x443C4CC Offset: 0x443C4CC VA: 0x443C4CC
	public static uint ExtractProductId(string productIdentifier) { }

	// RVA: 0x443C684 Offset: 0x443C684 VA: 0x443C684
	public static string FormatProductIdentifier(int productId) { }

	[IDTag(1)]
	// RVA: 0x443C758 Offset: 0x443C758 VA: 0x443C758
	public static PayItemData GetFetchedProduct(int productId) { }

	[IDTag(0)]
	// RVA: 0x443A0C8 Offset: 0x443A0C8 VA: 0x443A0C8
	public static PayItemData GetFetchedProduct(string productIdentifier) { }

	[IDTag(1)]
	// RVA: 0x443C800 Offset: 0x443C800 VA: 0x443C800
	public static PayItemData GetFetchedEventProduct(int productId) { }

	[IDTag(0)]
	// RVA: 0x443C8B0 Offset: 0x443C8B0 VA: 0x443C8B0
	public static PayItemData GetFetchedEventProduct(string productIdentifier) { }

	// RVA: 0x443C9A8 Offset: 0x443C9A8 VA: 0x443C9A8
	public static Dictionary<long, RebateItemData> get_RebateItems() { }

	[CompilerGenerated]
	// RVA: 0x443CA4C Offset: 0x443CA4C VA: 0x443CA4C
	private static PaymentAction get__LastPaymentAction() { }

	[CompilerGenerated]
	// RVA: 0x443CAC8 Offset: 0x443CAC8 VA: 0x443CAC8
	private static void set__LastPaymentAction(PaymentAction value) { }

	[CompilerGenerated]
	// RVA: 0x443CB34 Offset: 0x443CB34 VA: 0x443CB34
	private static PaymentAction get__LastPaymentAttempt() { }

	[CompilerGenerated]
	// RVA: 0x443CBB0 Offset: 0x443CBB0 VA: 0x443CBB0
	private static void set__LastPaymentAttempt(PaymentAction value) { }

	[CompilerGenerated]
	// RVA: 0x443CC1C Offset: 0x443CC1C VA: 0x443CC1C
	public static string get_LastPaymentProductIdentifier() { }

	[CompilerGenerated]
	// RVA: 0x443CC98 Offset: 0x443CC98 VA: 0x443CC98
	private static void set_LastPaymentProductIdentifier(string value) { }

	[CompilerGenerated]
	// RVA: 0x443CD04 Offset: 0x443CD04 VA: 0x443CD04
	public static bool get_IsLoggedIn() { }

	[CompilerGenerated]
	// RVA: 0x443CD80 Offset: 0x443CD80 VA: 0x443CD80
	private static void set_IsLoggedIn(bool value) { }

	// RVA: 0x443CE0C Offset: 0x443CE0C VA: 0x443CE0C
	public static void AfterLogoutSDK() { }

	// RVA: 0x443CEF8 Offset: 0x443CEF8 VA: 0x443CEF8
	public static void AfterLoginSDK() { }

	// RVA: 0x443D194 Offset: 0x443D194 VA: 0x443D194
	public static void AfterLoginServer(int serverID = 0) { }

	// RVA: 0x443D234 Offset: 0x443D234 VA: 0x443D234
	public static void Preload() { }

	// RVA: 0x443E7CC Offset: 0x443E7CC VA: 0x443E7CC
	private static void NotifyEventConfigsLoadSkipped() { }

	// RVA: 0x443E9C0 Offset: 0x443E9C0 VA: 0x443E9C0
	public static void AfterLogoutServer() { }

	// RVA: 0x443E504 Offset: 0x443E504 VA: 0x443E504
	private static void UpdateTips() { }

	// RVA: 0x443B10C Offset: 0x443B10C VA: 0x443B10C
	public static bool IsSupportIAP() { }

	// RVA: 0x443ECC4 Offset: 0x443ECC4 VA: 0x443ECC4
	public static bool IsSupportEventIAP() { }

	// RVA: 0x443ED5C Offset: 0x443ED5C VA: 0x443ED5C
	private static string GetMessageForNotSupportingIAP() { }

	// RVA: 0x443EDF8 Offset: 0x443EDF8 VA: 0x443EDF8
	public static void ShowNotSupportingIAPMessageBox(uint gopos, bool standard = false, string param = "") { }

	// RVA: 0x443F32C Offset: 0x443F32C VA: 0x443F32C
	public static bool SupportSubscription() { }

	// RVA: 0x443F3FC Offset: 0x443F3FC VA: 0x443F3FC
	public static bool get_Pending() { }

	// RVA: 0x443A1C0 Offset: 0x443A1C0 VA: 0x443A1C0
	private static bool UpdateIAPItems(SDKIAPTaskInfo info, string[] itemIdentifiers, long[] rebateIds) { }

	// RVA: 0x443F494 Offset: 0x443F494 VA: 0x443F494
	private static void OnAllIAPItemsUpdated(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.IAPItem[] items) { }

	// RVA: 0x4440398 Offset: 0x4440398 VA: 0x4440398
	private static void OnSomeIAPItemsUpdated(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.IAPItem[] items) { }

	// RVA: 0x443F54C Offset: 0x443F54C VA: 0x443F54C
	private static void ApplyUpdatedIAPItems(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.IAPItem[] items, bool replace) { }

	// RVA: 0x4440450 Offset: 0x4440450 VA: 0x4440450
	private static PayItemData ParsePayItemData(SDKIAP.IAPItem iapItem) { }

	// RVA: 0x443EBE8 Offset: 0x443EBE8 VA: 0x443EBE8
	private static void UpdateIAPProductTips() { }

	// RVA: 0x443E59C Offset: 0x443E59C VA: 0x443E59C
	private static bool LoadEventConfigs(SDKIAPTaskInfo info, bool activeOnly) { }

	// RVA: 0x444063C Offset: 0x444063C VA: 0x444063C
	private static void OnEventConfigsLoaded(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.LoadEventConfigsResult ret) { }

	// RVA: 0x443AC98 Offset: 0x443AC98 VA: 0x443AC98
	private static bool LoadEventIAPItems(SDKIAPTaskInfo info) { }

	// RVA: 0x444157C Offset: 0x444157C VA: 0x444157C
	private static void OnEventIAPItemsLoaded(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.LoadEventIAPResult ret) { }

	// RVA: 0x443AA44 Offset: 0x443AA44 VA: 0x443AA44
	private static bool UpdateRebateItems(SDKIAPTaskInfo info, long[] rebateIds) { }

	// RVA: 0x4442144 Offset: 0x4442144 VA: 0x4442144
	private static void OnAllRebateOptionsUpdated(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.RebateOption[] rebateOptions) { }

	// RVA: 0x4442AB8 Offset: 0x4442AB8 VA: 0x4442AB8
	private static void OnSomeRebateOptionsUpdated(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.RebateOption[] rebateOptions) { }

	// RVA: 0x44421FC Offset: 0x44421FC VA: 0x44421FC
	private static void ApplyUpdatedRebateItems(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.RebateOption[] rebateOptions, bool replace) { }

	// RVA: 0x4442B70 Offset: 0x4442B70 VA: 0x4442B70
	private static RebateItemData ParseRebateItemData(SDKIAP.RebateOption rebateOption) { }

	// RVA: 0x4442C80 Offset: 0x4442C80 VA: 0x4442C80
	private static bool ClearLastIAPAction() { }

	// RVA: 0x4442D98 Offset: 0x4442D98 VA: 0x4442D98
	private static void RetryLastIAPAction() { }

	// RVA: 0x444482C Offset: 0x444482C VA: 0x444482C
	public static bool CanTryFixingGracePeriod() { }

	// RVA: 0x4444874 Offset: 0x4444874 VA: 0x4444874
	public static void TryFixingGracePeriod() { }

	// RVA: 0x44448BC Offset: 0x44448BC VA: 0x44448BC
	public static bool CanTryFixingOnHold() { }

	// RVA: 0x4444904 Offset: 0x4444904 VA: 0x4444904
	public static void TryFixingOnHold() { }

	// RVA: 0x444494C Offset: 0x444494C VA: 0x444494C
	private static string IAPFailureSignature(string item_identifier, int rebate_id, ErrorCode errorCode) { }

	// RVA: 0x4444FBC Offset: 0x4444FBC VA: 0x4444FBC
	private static void ShowPaymentFailureMessageBox(SDKIAPTaskResult result, string item_identifier, int rebate_id, Action onCancel) { }

	// RVA: 0x4446B38 Offset: 0x4446B38 VA: 0x4446B38
	private static void RecommitBeforePayment(bool collectPendingPurchases = false) { }

	// RVA: 0x4446EB4 Offset: 0x4446EB4 VA: 0x4446EB4
	private static void _OnAfterRecommitBeforePaymentSuccess(bool continuePayment) { }

	// RVA: 0x4447720 Offset: 0x4447720 VA: 0x4447720
	private static void _RecommitBeforePaymentFailure() { }

	// RVA: 0x444780C Offset: 0x444780C VA: 0x444780C
	private static bool _RecommitBeforePaymentSuccess(string[] recommittedProducts) { }

	// RVA: 0x4447C74 Offset: 0x4447C74 VA: 0x4447C74
	private static bool _CheckPurchaseProductInPendingState() { }

	// RVA: 0x444834C Offset: 0x444834C VA: 0x444834C
	private static bool _OnAfterProcessPendingPurchaseResults() { }

	// RVA: 0x4448CCC Offset: 0x4448CCC VA: 0x4448CCC
	private static bool NotifyDelegates_ShowCustomPaymentFailure(Action CancelPaymentAction) { }

	// RVA: 0x4446FCC Offset: 0x4446FCC VA: 0x4446FCC
	private static void TryPendingPaymentAction() { }

	// RVA: 0x44492E8 Offset: 0x44492E8 VA: 0x44492E8
	private static bool CheckNeedUpdateOfflineProducts(SDKIAP.ScanIAPInventoryResult[] results) { }

	// RVA: 0x44496F4 Offset: 0x44496F4 VA: 0x44496F4
	private static bool NotifyDelegates_UpdateProductsAfterRecommit(string[] updateOfflineProducts) { }

	// RVA: 0x4447150 Offset: 0x4447150 VA: 0x4447150
	private static void NotifyDelegates_OnWillHandlePaymentAttempt(bool willPurchase) { }

	// RVA: 0x4449894 Offset: 0x4449894 VA: 0x4449894
	private static void NotifyDelegates_OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] results) { }

	// RVA: 0x44478AC Offset: 0x44478AC VA: 0x44478AC
	private static bool NotifyDelegates_PaymentAfterRecommitted(string[] recommittedProducts) { }

	// RVA: 0x44485B8 Offset: 0x44485B8 VA: 0x44485B8
	private static bool NotifyDelegates_CheckContinuePaymentAfterPendingPurchase() { }

	// RVA: 0x4443E4C Offset: 0x4443E4C VA: 0x4443E4C
	private static void PurchaseProduct(SDKIAPTaskInfo info, string productIdentifier, int quantity, bool isEvent, long eventId, bool isOfferPersonalized) { }

	// RVA: 0x4449C44 Offset: 0x4449C44 VA: 0x4449C44
	private static void _PurchaseProduct(SDKIAPTaskInfo info, string productIdentifier, int quantity, bool isEvent, long eventId, bool isOfferPersonalized) { }

	// RVA: 0x444A150 Offset: 0x444A150 VA: 0x444A150
	private static void OnPurchaseProductSuccess(SDKIAPTaskInfo info, SDKIAPTaskResult result, string productIdentifier, int quantity) { }

	// RVA: 0x444B20C Offset: 0x444B20C VA: 0x444B20C
	private static void OnPurchaseProductFailure(SDKIAPTaskInfo info, SDKIAPTaskResult result, string productIdentifier) { }

	// RVA: 0x444B2C4 Offset: 0x444B2C4 VA: 0x444B2C4
	private static void OnPurchaseEventProductSuccess(SDKIAPTaskInfo info, SDKIAPTaskResult result, string productIdentifier, int quantity) { }

	// RVA: 0x444B994 Offset: 0x444B994 VA: 0x444B994
	private static void OnPurchaseEventProductFailure(SDKIAPTaskInfo info, SDKIAPTaskResult result, string productIdentifier) { }

	// RVA: 0x444A448 Offset: 0x444A448 VA: 0x444A448
	private static void OnPurchasedProduct(SDKIAPTaskInfo info, SDKIAPTaskResult result, bool isEvent, bool success) { }

	// RVA: 0x4446920 Offset: 0x4446920 VA: 0x4446920
	public static bool ShouldPromptRetry(ErrorCode errorCode) { }

	// RVA: 0x4444EA4 Offset: 0x4444EA4 VA: 0x4444EA4
	private static bool get_ShowIAPFailureSignature() { }

	// RVA: 0x4445D94 Offset: 0x4445D94 VA: 0x4445D94
	private static string GetPaymentFailureMessage(SDKIAPTaskResult result) { }

	// RVA: 0x444BA4C Offset: 0x444BA4C VA: 0x444BA4C
	private static string GetTRTopUpLimitMessage(SDKIAPTaskResult result) { }

	// RVA: 0x444BCDC Offset: 0x444BCDC VA: 0x444BCDC
	private static string FormatLocalCurrencyAmount(SDKIAPTaskResult result, string amount) { }

	// RVA: 0x444BDF0 Offset: 0x444BDF0 VA: 0x444BDF0
	private static bool IsNonPositiveAmount(string amount) { }

	// RVA: 0x44469D0 Offset: 0x44469D0 VA: 0x44469D0
	private static string GetPaymentFailureTitle(SDKIAPTaskResult result) { }

	// RVA: 0x44466E4 Offset: 0x44466E4 VA: 0x44466E4
	public static string ErrorCodeToString_IAP(int errorCode, string errorMessage = "") { }

	// RVA: 0x444BEE0 Offset: 0x444BEE0 VA: 0x444BEE0
	public static string SubscriptionPeriodLocalizationKey(SubscriptionPeriod sp) { }

	// RVA: 0x444BFC8 Offset: 0x444BFC8 VA: 0x444BFC8
	public static void ShowSubscriptionHint(PayUtility.SubscriptionHintOption option) { }

	// RVA: 0x444C824 Offset: 0x444C824 VA: 0x444C824
	public static void PromptOnInsufficientDiamonds(UINavigationUtil.UINavigationFrom from, int gems, string msg = "", string title = "", string okText = "") { }

	// RVA: 0x443EF88 Offset: 0x443EF88 VA: 0x443EF88
	public static void ShowPaymentMessageBox(string message, string title = "", string okText = "", Action onOK, Action onCancel, string note = "", UIPopupMessageBoxController.EButtonStyle buttonStyle = 0, Action onClose) { }

	// RVA: 0x444CC2C Offset: 0x444CC2C VA: 0x444CC2C
	public static void ShowPaymentMessageBoxNotUseSpecialDepth(string message, string title = "", string okText = "", Action onOK, Action onCancel, string note = "", UIPopupMessageBox2Controller.EButtonStyle buttonStyle = 0) { }

	// RVA: 0x444CFBC Offset: 0x444CFBC VA: 0x444CFBC
	private static void OnPurchaseRebateItemSuccess(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAPManager.RebateOptionPurchaseResult purchaseResult) { }

	// RVA: 0x444D880 Offset: 0x444D880 VA: 0x444D880
	private static void OnPurchaseRebateItemFailure(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAPManager.RebateOptionPurchaseResult purchaseResult) { }

	// RVA: 0x44432E4 Offset: 0x44432E4 VA: 0x44432E4
	private static void PurchaseRebateOption(SDKIAPTaskInfo info, string productIdentifier, long rebateId, bool isOfferPersonalized) { }

	// RVA: 0x444DD5C Offset: 0x444DD5C VA: 0x444DD5C
	private static void _PurchaseRebateOption(SDKIAPTaskInfo info, string productIdentifier, long rebateId, bool isOfferPersonalized) { }

	// RVA: 0x444E188 Offset: 0x444E188 VA: 0x444E188
	public static void RedeemRebateOption(int rebateId) { }

	// RVA: 0x444E70C Offset: 0x444E70C VA: 0x444E70C
	private static void OnRebateOptionRedeemed(SDKIAPTaskInfo info, SDKIAPTaskResult result, SDKIAP.RebateRedeemResult[] results) { }

	// RVA: 0x444EDC8 Offset: 0x444EDC8 VA: 0x444EDC8
	public static int GetRebateNextResetTime() { }

	// RVA: 0x444EF6C Offset: 0x444EF6C VA: 0x444EF6C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class CountryCode_ISO3166_1_Alpha_3 // TypeDefIndex: 24544
{

	// Fields
	public const string USA = "USA";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class CountryCode_ISO3166_1_Alpha_2 // TypeDefIndex: 24545
{

	// Fields
	public const string US = "US";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class PaymentDelegate // TypeDefIndex: 24552
{

	// Fields
	[CompilerGenerated]
	private string[] <ProductsInDemand>k__BackingField; // 0x10
	[CompilerGenerated]
	private long[] <RebateOptionsInDemand>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <EventProductsInDemand>k__BackingField; // 0x20
	protected Action<bool, string, bool, long> _OnPurchasingProduct; // 0x28
	protected Action<bool, string, long> _OnPurchasingRebateOption; // 0x30

	// Properties
	public abstract string Name { get; }
	public virtual string[] ProductsInDemand { get; set; }
	public virtual long[] RebateOptionsInDemand { get; set; }
	public virtual string EventTypeInDemand { get; }
	public virtual bool EventProductsInDemand { get; set; }
	public virtual bool NeedPendingPurchasesScanned { get; }

	// Methods

	//  Slot: 4
	public abstract string get_Name();

	[CompilerGenerated]
	// RVA: 0x444F770 Offset: 0x444F770 VA: 0x444F770 Slot: 5
	public virtual string[] get_ProductsInDemand() { }

	[CompilerGenerated]
	// RVA: 0x444F778 Offset: 0x444F778 VA: 0x444F778 Slot: 6
	public virtual void set_ProductsInDemand(string[] value) { }

	[CompilerGenerated]
	// RVA: 0x444F780 Offset: 0x444F780 VA: 0x444F780 Slot: 7
	public virtual long[] get_RebateOptionsInDemand() { }

	[CompilerGenerated]
	// RVA: 0x444F788 Offset: 0x444F788 VA: 0x444F788 Slot: 8
	public virtual void set_RebateOptionsInDemand(long[] value) { }

	// RVA: 0x444F790 Offset: 0x444F790 VA: 0x444F790 Slot: 9
	public virtual string get_EventTypeInDemand() { }

	[CompilerGenerated]
	// RVA: 0x444F818 Offset: 0x444F818 VA: 0x444F818 Slot: 10
	public virtual bool get_EventProductsInDemand() { }

	[CompilerGenerated]
	// RVA: 0x444F820 Offset: 0x444F820 VA: 0x444F820 Slot: 11
	protected virtual void set_EventProductsInDemand(bool value) { }

	// RVA: 0x444F828 Offset: 0x444F828 VA: 0x444F828 Slot: 12
	public virtual bool get_NeedPendingPurchasesScanned() { }

	// RVA: 0x444F884 Offset: 0x444F884 VA: 0x444F884 Slot: 13
	public virtual void OnScannedAndCleared(PayUtility.PaymentDelegate.ScanAndClearResult[] results) { }

	// RVA: 0x444F8E8 Offset: 0x444F8E8 VA: 0x444F8E8 Slot: 14
	public virtual void OnObtainedPendingTransactions(PayUtility.PaymentDelegate.ObtainPendingTransactionsResult result) { }

	// RVA: 0x444F94C Offset: 0x444F94C VA: 0x444F94C Slot: 15
	public virtual bool OnPendingPurchasesScanned(PayUtility.PaymentDelegate.PendingPurchaseResult[] results) { }

	// RVA: 0x444F9B0 Offset: 0x444F9B0 VA: 0x444F9B0 Slot: 16
	public virtual void OnEventConfigsUpdated(string reason, bool result) { }

	// RVA: 0x444FA28 Offset: 0x444FA28 VA: 0x444FA28 Slot: 17
	public virtual void OnEventConfigsAbsent(string reason, bool result) { }

	// RVA: 0x444FAA0 Offset: 0x444FAA0 VA: 0x444FAA0 Slot: 18
	public virtual void OnEventConfigsLoadSkipped() { }

	// RVA: 0x444FAFC Offset: 0x444FAFC VA: 0x444FAFC Slot: 19
	public virtual void OnProductsUpdated(string reason, bool result, string[] productIdentifiers) { }

	// RVA: 0x444FE44 Offset: 0x444FE44 VA: 0x444FE44 Slot: 20
	public virtual void OnEventProductsAndDataUpdate(string reason, bool result) { }

	// RVA: 0x444FEB4 Offset: 0x444FEB4 VA: 0x444FEB4
	protected Dictionary<long, SDKIAP.Event> GetEventConfigs() { }

	// RVA: 0x444FFAC Offset: 0x444FFAC VA: 0x444FFAC
	protected Dictionary<long, SDKIAP.EventDatum> GetEventData() { }

	// RVA: 0x44500A4 Offset: 0x44500A4 VA: 0x44500A4 Slot: 21
	public virtual void OnRebateOptionsUpdated(string reason, bool result, long[] rebateIds) { }

	// RVA: 0x445011C Offset: 0x445011C VA: 0x445011C Slot: 22
	public virtual PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x44501B4 Offset: 0x44501B4 VA: 0x44501B4 Slot: 23
	public virtual bool OnEventProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, int quantity) { }

	// RVA: 0x4450240 Offset: 0x4450240 VA: 0x4450240 Slot: 24
	public virtual string[] OnGetProductsInDemand(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result) { }

	// RVA: 0x44502B4 Offset: 0x44502B4 VA: 0x44502B4 Slot: 25
	public virtual void OnPurchasing(string reason, bool willPurchase, string productIdentifier, long rebateId, bool isEvent, long eventId) { }

	// RVA: 0x44503DC Offset: 0x44503DC VA: 0x44503DC Slot: 26
	public virtual bool PaymentAfterRecommitted(int pendingProduct, int[] recommittedProducts) { }

	// RVA: 0x4450450 Offset: 0x4450450 VA: 0x4450450 Slot: 27
	public virtual bool CheckContinuePaymentAfterPendingPurchase(int pendingProduct) { }

	// RVA: 0x44504B8 Offset: 0x44504B8 VA: 0x44504B8 Slot: 28
	public virtual bool ShowCustomPaymentFailure(int pendingProductId, bool needRevokePendingPurchase, Action CancelPaymentAction) { }

	// RVA: 0x4450538 Offset: 0x4450538 VA: 0x4450538 Slot: 29
	public virtual bool CanContinuePaymentWhenPending(int productId) { }

	// RVA: 0x44505A0 Offset: 0x44505A0 VA: 0x44505A0 Slot: 30
	public virtual bool OnRebateOptionRedeemed(string reason, bool result, PayUtility.RebateOptionRedeemResult redeemResult) { }

	// RVA: 0x444FBF4 Offset: 0x444FBF4 VA: 0x444FBF4
	public bool LackProducts(bool logVerbose = false) { }

	// RVA: 0x4450620 Offset: 0x4450620 VA: 0x4450620
	public bool LackRebateOptions() { }

	// RVA: 0x445077C Offset: 0x445077C VA: 0x445077C Slot: 31
	public virtual bool UpdateProducts(string reason, string[] itemIdentifiers, long[] rebateIds) { }

	// RVA: 0x4450990 Offset: 0x4450990 VA: 0x4450990 Slot: 32
	public virtual bool UpdateRebateOptions(string reason) { }

	// RVA: 0x4450B30 Offset: 0x4450B30 VA: 0x4450B30
	private bool IsOfferPersonalized(string paymentType = "") { }

	// RVA: 0x4450CE4 Offset: 0x4450CE4 VA: 0x4450CE4
	public void PurchaseProduct(string reason, string productIdentifier, bool isEvent = false, long eventId = 0, Action<bool, string, bool, long> onPurchasing) { }

	// RVA: 0x4450E78 Offset: 0x4450E78 VA: 0x4450E78
	public void PurchaseRebateOption(string reason, string productIdentifier, long rebateId, Action<bool, string, long> onPurchasing) { }

	// RVA: 0x4450FF4 Offset: 0x4450FF4 VA: 0x4450FF4
	protected bool _DemandUpdateEventConfigs(string reason) { }

	// RVA: 0x4450804 Offset: 0x4450804 VA: 0x4450804
	protected bool _DemandUpdateProducts(string reason, string[] itemIdentifiers, long[] rebateIds) { }

	// RVA: 0x445113C Offset: 0x445113C VA: 0x445113C
	protected bool _DemandUpdateEventProducts(string reason) { }

	// RVA: 0x44509FC Offset: 0x44509FC VA: 0x44509FC
	protected bool _DemandUpdateRebateOptions(string reason) { }

	// RVA: 0x4451268 Offset: 0x4451268 VA: 0x4451268
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProductPurchasedReaction // TypeDefIndex: 24546
{

	// Fields
	public bool UpdateRebateOption; // 0x10
	public bool UpdateProduct; // 0x11
	public bool UpdateProductsInDemand; // 0x12

	// Methods

	// RVA: 0x4451270 Offset: 0x4451270 VA: 0x4451270
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProductPurchasedResult // TypeDefIndex: 24547
{

	// Fields
	public bool IsOK; // 0x10
	public ErrorCode Code; // 0x14
	public string Msg; // 0x18

	// Methods

	// RVA: 0x4451278 Offset: 0x4451278 VA: 0x4451278
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ScanAndClearResult // TypeDefIndex: 24548
{

	// Fields
	public string Product; // 0x10
	public bool IsOK; // 0x18

	// Methods

	// RVA: 0x4451280 Offset: 0x4451280 VA: 0x4451280
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ObtainPendingTransactionsResult // TypeDefIndex: 24549
{

	// Fields
	public bool IsOK; // 0x10
	public string ErrorMessage; // 0x18
	public PayUtility.PaymentDelegate.PendingTransactionInfo[] Transactions; // 0x20

	// Methods

	// RVA: 0x4451288 Offset: 0x4451288 VA: 0x4451288
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PendingTransactionInfo // TypeDefIndex: 24550
{

	// Fields
	public string TransactionId; // 0x10
	public string[] ProductIds; // 0x18
	public int ServerId; // 0x20
	public int RoleId; // 0x24

	// Methods

	// RVA: 0x4451290 Offset: 0x4451290 VA: 0x4451290
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PendingPurchaseResult // TypeDefIndex: 24551
{

	// Fields
	public string Product; // 0x10
	public bool Success; // 0x18
	public int ConsumeResult; // 0x1C
	public string Error; // 0x20
	public bool IsPromotion; // 0x28
	public int VirtualCurrencyAmount; // 0x2C

	// Methods

	// RVA: 0x4451298 Offset: 0x4451298 VA: 0x4451298
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum E_PaymentShopFallbackStrategy // TypeDefIndex: 24553
{

	// Fields
	public int value__; // 0x0
	public const PayUtility.E_PaymentShopFallbackStrategy None = 0;
	public const PayUtility.E_PaymentShopFallbackStrategy WebView = 1;
	public const PayUtility.E_PaymentShopFallbackStrategy Browser = 2;
	public const PayUtility.E_PaymentShopFallbackStrategy Double = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SubscriptionSwitch // TypeDefIndex: 24554
{

	// Fields
	public const int Off = 0;
	public const int On = 1;
	public const int Subscribed = 2;

	// Methods

	// RVA: 0x44512A0 Offset: 0x44512A0 VA: 0x44512A0
	public static int GetSubscriptionSwitch(string gameVarDefRegions) { }

	// RVA: 0x445147C Offset: 0x445147C VA: 0x445147C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SubscriptionGracePeriodReminderInfo // TypeDefIndex: 24555
{

	// Fields
	public Action<PayUtility.SubscriptionGracePeriodReminderInfo> OnConfirm; // 0x10
	public Action<PayUtility.SubscriptionGracePeriodReminderInfo> OnCancel; // 0x18

	// Methods

	// RVA: 0x4451484 Offset: 0x4451484 VA: 0x4451484
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct SubscriptionHintOption // TypeDefIndex: 24556
{

	// Fields
	public Subscription Subscription; // 0x0
	public Vector3 Position; // 0x8
	public string LocKey_Title; // 0x18
	public string LocKey_LastPaymentTime; // 0x20
	public string LocKey_NextPaymentTime; // 0x28
	public string LocKey_Cancel; // 0x30
	public string Effect_Time; // 0x38
	public string Reset_Time; // 0x40
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RebateOptionRedeemResult // TypeDefIndex: 24557
{

	// Fields
	public long RebateID; // 0x10
	public int RemainingDays; // 0x18
	public int RedeemAmount; // 0x1C

	// Methods

	// RVA: 0x44514C8 Offset: 0x44514C8 VA: 0x44514C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24558
{

	// Fields
	public static readonly PayUtility.<>c <>9; // 0x0
	public static Action <>9__62_0; // 0x8
	public static Converter<long, string> <>9__99_0; // 0x10
	public static Converter<string, int> <>9__111_0; // 0x18
	public static Converter<int, string> <>9__111_1; // 0x20
	public static Converter<long, string> <>9__111_2; // 0x28
	public static Converter<SDKIAP.IAPItem, string> <>9__114_0; // 0x30
	public static Converter<SDKIAP.IAPItem, string> <>9__114_1; // 0x38
	public static Converter<SDKIAP.IAPItem, string> <>9__120_0; // 0x40
	public static Converter<int, string> <>9__120_2; // 0x48
	public static Converter<SDKIAP.EventDatum, string> <>9__120_1; // 0x50
	public static Converter<SDKIAP.RebateOption, string> <>9__124_0; // 0x58
	public static Converter<SDKIAP.RebateOption, long> <>9__124_1; // 0x60
	public static Action <>9__134_3; // 0x68
	public static Action <>9__134_2; // 0x70
	public static Action <>9__134_1; // 0x78
	public static Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> <>9__135_0; // 0x80
	public static Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> <>9__135_1; // 0x88
	public static Action <>9__139_0; // 0x90
	public static Action <>9__140_0; // 0x98
	public static Action <>9__142_0; // 0xA0
	public static Converter<string, int> <>9__147_0; // 0xA8
	public static Action <>9__149_0; // 0xB0
	public static Action <>9__174_0; // 0xB8

	// Methods

	// RVA: 0x44514D0 Offset: 0x44514D0 VA: 0x44514D0
	private static void .cctor() { }

	// RVA: 0x4451534 Offset: 0x4451534 VA: 0x4451534
	public void .ctor() { }

	// RVA: 0x445153C Offset: 0x445153C VA: 0x445153C
	internal void <DisplayUnityPaymentShop>b__62_0() { }

	// RVA: 0x44515B4 Offset: 0x44515B4 VA: 0x44515B4
	internal string <Preload>b__99_0(long id) { }

	// RVA: 0x44515DC Offset: 0x44515DC VA: 0x44515DC
	internal int <UpdateIAPItems>b__111_0(string idStr) { }

	// RVA: 0x4451664 Offset: 0x4451664 VA: 0x4451664
	internal string <UpdateIAPItems>b__111_1(int itemId) { }

	// RVA: 0x445168C Offset: 0x445168C VA: 0x445168C
	internal string <UpdateIAPItems>b__111_2(long rebateId) { }

	// RVA: 0x44516B4 Offset: 0x44516B4 VA: 0x44516B4
	internal string <ApplyUpdatedIAPItems>b__114_0(SDKIAP.IAPItem item) { }

	// RVA: 0x4451A14 Offset: 0x4451A14 VA: 0x4451A14
	internal string <ApplyUpdatedIAPItems>b__114_1(SDKIAP.IAPItem item) { }

	// RVA: 0x4451A2C Offset: 0x4451A2C VA: 0x4451A2C
	internal string <OnEventIAPItemsLoaded>b__120_0(SDKIAP.IAPItem item) { }

	// RVA: 0x4451D8C Offset: 0x4451D8C VA: 0x4451D8C
	internal string <OnEventIAPItemsLoaded>b__120_1(SDKIAP.EventDatum datum) { }

	// RVA: 0x4452194 Offset: 0x4452194 VA: 0x4452194
	internal string <OnEventIAPItemsLoaded>b__120_2(int id) { }

	// RVA: 0x44521BC Offset: 0x44521BC VA: 0x44521BC
	internal string <ApplyUpdatedRebateItems>b__124_0(SDKIAP.RebateOption rebateOption) { }

	// RVA: 0x4452524 Offset: 0x4452524 VA: 0x4452524
	internal long <ApplyUpdatedRebateItems>b__124_1(SDKIAP.RebateOption rebateOption) { }

	// RVA: 0x445253C Offset: 0x445253C VA: 0x445253C
	internal void <ShowPaymentFailureMessageBox>b__134_2() { }

	// RVA: 0x4452800 Offset: 0x4452800 VA: 0x4452800
	internal void <ShowPaymentFailureMessageBox>b__134_3() { }

	// RVA: 0x4452878 Offset: 0x4452878 VA: 0x4452878
	internal void <ShowPaymentFailureMessageBox>b__134_1() { }

	// RVA: 0x44528E8 Offset: 0x44528E8 VA: 0x44528E8
	internal void <RecommitBeforePayment>b__135_0(SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo i) { }

	// RVA: 0x4452BE4 Offset: 0x4452BE4 VA: 0x4452BE4
	internal void <RecommitBeforePayment>b__135_1(SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo i) { }

	// RVA: 0x4452D80 Offset: 0x4452D80 VA: 0x4452D80
	internal void <_CheckPurchaseProductInPendingState>b__139_0() { }

	// RVA: 0x4452DF8 Offset: 0x4452DF8 VA: 0x4452DF8
	internal void <_OnAfterProcessPendingPurchaseResults>b__140_0() { }

	// RVA: 0x4452E70 Offset: 0x4452E70 VA: 0x4452E70
	internal void <TryPendingPaymentAction>b__142_0() { }

	// RVA: 0x4453394 Offset: 0x4453394 VA: 0x4453394
	internal int <NotifyDelegates_PaymentAfterRecommitted>b__147_0(string str) { }

	// RVA: 0x445341C Offset: 0x445341C VA: 0x445341C
	internal void <PurchaseProduct>b__149_0() { }

	// RVA: 0x4453494 Offset: 0x4453494 VA: 0x4453494
	internal void <PurchaseRebateOption>b__174_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 24559
{

	// Fields
	public Action onCancel; // 0x10

	// Methods

	// RVA: 0x445350C Offset: 0x445350C VA: 0x445350C
	public void .ctor() { }

	// RVA: 0x4453514 Offset: 0x4453514 VA: 0x4453514
	internal void <ShowPaymentFailureMessageBox>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 24560
{

	// Fields
	public KeyValuePair<string, PayUtility.PaymentDelegate> pair; // 0x10

	// Methods

	// RVA: 0x44535B8 Offset: 0x44535B8 VA: 0x44535B8
	public void .ctor() { }

	// RVA: 0x44535C0 Offset: 0x44535C0 VA: 0x44535C0
	internal bool <NotifyDelegates_OnScannedAndCleared>b__0(PayUtility.PaymentDelegate.ScanAndClearResult r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 24561
{

	// Fields
	public SDKIAPTaskInfo info; // 0x10
	public SDKIAPTaskResult result; // 0x18
	public bool isEvent; // 0x20
	public string item_identifier; // 0x28
	public int quantity; // 0x30

	// Methods

	// RVA: 0x445364C Offset: 0x445364C VA: 0x445364C
	public void .ctor() { }

	// RVA: 0x4453654 Offset: 0x4453654 VA: 0x4453654
	internal void <OnPurchasedProduct>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass173_0 // TypeDefIndex: 24562
{

	// Fields
	public SDKIAPTaskInfo info; // 0x10
	public SDKIAPTaskResult result; // 0x18
	public string display_item_identifier; // 0x20
	public long display_rebate_id; // 0x28
	public SDKIAPManager.RebateOptionPurchaseResult purchaseResult; // 0x30

	// Methods

	// RVA: 0x44536E4 Offset: 0x44536E4 VA: 0x44536E4
	public void .ctor() { }

	// RVA: 0x44536EC Offset: 0x44536EC VA: 0x44536EC
	internal void <OnPurchaseRebateItemFailure>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 24563
{

	// Fields
	public int requestVersion; // 0x10

	// Methods

	// RVA: 0x4453784 Offset: 0x4453784 VA: 0x4453784
	public void .ctor() { }

	// RVA: 0x445378C Offset: 0x445378C VA: 0x445378C
	internal void <NotifyPreloadedCountryCodeFromStore>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 24564
{

	// Fields
	public int requestVersion; // 0x10

	// Methods

	// RVA: 0x4453854 Offset: 0x4453854 VA: 0x4453854
	public void .ctor() { }

	// RVA: 0x445385C Offset: 0x445385C VA: 0x445385C
	internal void <InitCountryCodeFromStore_iOS>b__0(SDKIAP_iOS.Storefront storefront) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 24565
{

	// Fields
	public int requestVersion; // 0x10
	public string countryCode; // 0x18

	// Methods

	// RVA: 0x445390C Offset: 0x445390C VA: 0x445390C
	public void .ctor() { }

	// RVA: 0x4453914 Offset: 0x4453914 VA: 0x4453914
	internal void <SetCountryCodeFromStoreResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 24566
{

	// Fields
	public bool shouldLogVerbose; // 0x10
	public bool notify; // 0x11

	// Methods

	// RVA: 0x4453BE8 Offset: 0x4453BE8 VA: 0x4453BE8
	public void .ctor() { }

	// RVA: 0x4453BF0 Offset: 0x4453BF0 VA: 0x4453BF0
	internal void <ClearTransactions>b__0(SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo i) { }

	// RVA: 0x4453DBC Offset: 0x4453DBC VA: 0x4453DBC
	internal void <ClearTransactions>b__1(SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo i) { }
}
