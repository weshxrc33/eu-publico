// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public class AppsFlyer : MonoBehaviour // TypeDefIndex: 1523
{

	// Fields
	public static readonly string kAppsFlyerPluginVersion; // 0x0
	public static string CallBackObjectName; // 0x8
	private static EventHandler onRequestResponse; // 0x10
	private static EventHandler onInAppResponse; // 0x18
	private static EventHandler onDeepLinkReceived; // 0x20
	public static IAppsFlyerNativeBridge instance; // 0x28

	// Methods

	// RVA: 0x21017B4 Offset: 0x21017B4 VA: 0x21017B4
	public static void initSDK(string devKey, string appID) { }

	// RVA: 0x2101820 Offset: 0x2101820 VA: 0x2101820
	public static void initSDK(string devKey, string appID, MonoBehaviour gameObject) { }

	// RVA: 0x2101BC8 Offset: 0x2101BC8 VA: 0x2101BC8
	public static void startSDK() { }

	// RVA: 0x2101D0C Offset: 0x2101D0C VA: 0x2101D0C
	public static void sendEvent(string eventName, Dictionary<string, string> eventValues) { }

	// RVA: 0x2101E70 Offset: 0x2101E70 VA: 0x2101E70
	public static void stopSDK(bool isSDKStopped) { }

	// RVA: 0x2101FA0 Offset: 0x2101FA0 VA: 0x2101FA0
	public static bool isSDKStopped() { }

	// RVA: 0x21020E0 Offset: 0x21020E0 VA: 0x21020E0
	public static string getSdkVersion() { }

	// RVA: 0x2102234 Offset: 0x2102234 VA: 0x2102234
	public static void setIsDebug(bool shouldEnable) { }

	// RVA: 0x21023FC Offset: 0x21023FC VA: 0x21023FC
	public static void setCustomerUserId(string id) { }

	// RVA: 0x210252C Offset: 0x210252C VA: 0x210252C
	public static void setAppInviteOneLinkID(string oneLinkId) { }

	// RVA: 0x210265C Offset: 0x210265C VA: 0x210265C
	public static void setDeepLinkTimeout(long deepLinkTimeout) { }

	// RVA: 0x210278C Offset: 0x210278C VA: 0x210278C
	public static void setAdditionalData(Dictionary<string, string> customData) { }

	// RVA: 0x21028BC Offset: 0x21028BC VA: 0x21028BC
	public static void setResolveDeepLinkURLs(string[] urls) { }

	// RVA: 0x21029EC Offset: 0x21029EC VA: 0x21029EC
	public static void setOneLinkCustomDomain(string[] domains) { }

	// RVA: 0x2102B64 Offset: 0x2102B64 VA: 0x2102B64
	public static void setCurrencyCode(string currencyCode) { }

	// RVA: 0x2102D24 Offset: 0x2102D24 VA: 0x2102D24
	public static void setConsentData(AppsFlyerConsent appsFlyerConsent) { }

	// RVA: 0x2102E54 Offset: 0x2102E54 VA: 0x2102E54
	public static void recordLocation(double latitude, double longitude) { }

	// RVA: 0x2102F98 Offset: 0x2102F98 VA: 0x2102F98
	public static void anonymizeUser(bool shouldAnonymizeUser) { }

	// RVA: 0x21030C8 Offset: 0x21030C8 VA: 0x21030C8
	public static void enableTCFDataCollection(bool shouldCollectTcfData) { }

	// RVA: 0x21031F8 Offset: 0x21031F8 VA: 0x21031F8
	public static string getAppsFlyerId() { }

	// RVA: 0x2103354 Offset: 0x2103354 VA: 0x2103354
	public static void setMinTimeBetweenSessions(int seconds) { }

	// RVA: 0x2103484 Offset: 0x2103484 VA: 0x2103484
	public static void setHost(string hostPrefixName, string hostName) { }

	// RVA: 0x2103654 Offset: 0x2103654 VA: 0x2103654
	public static void setUserEmails(EmailCryptType cryptType, string[] userEmails) { }

	// RVA: 0x2103798 Offset: 0x2103798 VA: 0x2103798
	public static void updateServerUninstallToken(string token) { }

	// RVA: 0x2103944 Offset: 0x2103944 VA: 0x2103944
	public static void setPhoneNumber(string phoneNumber) { }

	// RVA: 0x2103A74 Offset: 0x2103A74 VA: 0x2103A74
	public static void setImeiData(string aImei) { }

	[Obsolete("Please use setSharingFilterForPartners api")]
	// RVA: 0x2103C24 Offset: 0x2103C24 VA: 0x2103C24
	public static void setSharingFilterForAllPartners() { }

	// RVA: 0x2103D60 Offset: 0x2103D60 VA: 0x2103D60
	public static void setAndroidIdData(string aAndroidId) { }

	// RVA: 0x2103F10 Offset: 0x2103F10 VA: 0x2103F10
	public static void waitForCustomerUserId(bool wait) { }

	[Obsolete("Please use setSharingFilterForPartners api")]
	// RVA: 0x21040C0 Offset: 0x21040C0 VA: 0x21040C0
	public static void setSharingFilter(string[] partners) { }

	// RVA: 0x21041F0 Offset: 0x21041F0 VA: 0x21041F0
	public static void setCustomerIdAndStartSDK(string id) { }

	// RVA: 0x21043A0 Offset: 0x21043A0 VA: 0x21043A0
	public static void setSharingFilterForPartners(string[] partners) { }

	// RVA: 0x2104468 Offset: 0x2104468 VA: 0x2104468
	public static string getOutOfStore() { }

	// RVA: 0x2104644 Offset: 0x2104644 VA: 0x2104644
	public static void setOutOfStore(string sourceName) { }

	// RVA: 0x21047F4 Offset: 0x21047F4 VA: 0x21047F4
	public static void getConversionData(string objectName) { }

	// RVA: 0x2104924 Offset: 0x2104924 VA: 0x2104924
	public static void setCollectAndroidID(bool isCollect) { }

	// RVA: 0x2104AD4 Offset: 0x2104AD4 VA: 0x2104AD4
	public static void setIsUpdate(bool isUpdate) { }

	// RVA: 0x2104C84 Offset: 0x2104C84 VA: 0x2104C84
	public static void setCollectIMEI(bool isCollect) { }

	// RVA: 0x2104E34 Offset: 0x2104E34 VA: 0x2104E34
	public static void setDisableCollectAppleAdSupport(bool disable) { }

	// RVA: 0x2104FE0 Offset: 0x2104FE0 VA: 0x2104FE0
	public static void setShouldCollectDeviceName(bool shouldCollectDeviceName) { }

	// RVA: 0x2105190 Offset: 0x2105190 VA: 0x2105190
	public static void attributeAndOpenStore(string appID, string campaign, Dictionary<string, string> userParams, MonoBehaviour gameObject) { }

	// RVA: 0x21052F0 Offset: 0x21052F0 VA: 0x21052F0
	public static void setPreinstallAttribution(string mediaSource, string campaign, string siteId) { }

	// RVA: 0x21054BC Offset: 0x21054BC VA: 0x21054BC
	public static void setDisableCollectIAd(bool disableCollectIAd) { }

	// RVA: 0x210566C Offset: 0x210566C VA: 0x210566C
	public static bool isPreInstalledApp() { }

	// RVA: 0x210582C Offset: 0x210582C VA: 0x210582C
	public static void setUseReceiptValidationSandbox(bool useReceiptValidationSandbox) { }

	// RVA: 0x21059DC Offset: 0x21059DC VA: 0x21059DC
	public static void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters) { }

	// RVA: 0x2105B28 Offset: 0x2105B28 VA: 0x2105B28
	public static void setUseUninstallSandbox(bool useUninstallSandbox) { }

	// RVA: 0x2105CD8 Offset: 0x2105CD8 VA: 0x2105CD8
	public static string getAttributionId() { }

	// RVA: 0x2105EB4 Offset: 0x2105EB4 VA: 0x2105EB4
	public static void handlePushNotifications() { }

	// RVA: 0x2106070 Offset: 0x2106070 VA: 0x2106070
	public static void validateAndSendInAppPurchase(string productIdentifier, string price, string currency, string tranactionId, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject) { }

	// RVA: 0x210626C Offset: 0x210626C VA: 0x210626C
	public static void validateAndSendInAppPurchase(string publicKey, string signature, string purchaseData, string price, string currency, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject) { }

	// RVA: 0x2106468 Offset: 0x2106468 VA: 0x2106468
	public static void handleOpenUrl(string url, string sourceApplication, string annotation) { }

	// RVA: 0x2106634 Offset: 0x2106634 VA: 0x2106634
	public static void registerUninstall(byte[] deviceToken) { }

	// RVA: 0x21067E4 Offset: 0x21067E4 VA: 0x21067E4
	public static void waitForATTUserAuthorizationWithTimeoutInterval(int timeoutInterval) { }

	// RVA: 0x2106994 Offset: 0x2106994 VA: 0x2106994
	public static void setCurrentDeviceLanguage(string language) { }

	// RVA: 0x2106B44 Offset: 0x2106B44 VA: 0x2106B44
	public static void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	// RVA: 0x2106C88 Offset: 0x2106C88 VA: 0x2106C88
	public static void disableSKAdNetwork(bool isDisabled) { }

	// RVA: 0x2106EF0 Offset: 0x2106EF0 VA: 0x2106EF0
	public static void setCollectOaid(bool isCollect) { }

	// RVA: 0x21070A0 Offset: 0x21070A0 VA: 0x21070A0
	public static void addPushNotificationDeepLinkPath(string[] paths) { }

	// RVA: 0x21071D0 Offset: 0x21071D0 VA: 0x21071D0
	public static void setDisableAdvertisingIdentifiers(bool disable) { }

	// RVA: 0x2107380 Offset: 0x2107380 VA: 0x2107380
	public static void subscribeForDeepLink() { }

	// RVA: 0x21074B0 Offset: 0x21074B0 VA: 0x21074B0
	public static void setPartnerData(string partnerId, Dictionary<string, string> partnerInfo) { }

	// RVA: 0x21075F4 Offset: 0x21075F4 VA: 0x21075F4
	public static void setDisableNetworkData(bool disable) { }

	// RVA: 0x21077A4 Offset: 0x21077A4 VA: 0x21077A4
	public static void disableIDFVCollection(bool isDisabled) { }

	// RVA: 0x21079E0 Offset: 0x21079E0 VA: 0x21079E0
	public static void add_OnRequestResponse(EventHandler value) { }

	// RVA: 0x2107AC4 Offset: 0x2107AC4 VA: 0x2107AC4
	public static void remove_OnRequestResponse(EventHandler value) { }

	// RVA: 0x2107BA8 Offset: 0x2107BA8 VA: 0x2107BA8
	public static void add_OnInAppResponse(EventHandler value) { }

	// RVA: 0x2107C8C Offset: 0x2107C8C VA: 0x2107C8C
	public static void remove_OnInAppResponse(EventHandler value) { }

	// RVA: 0x2107D70 Offset: 0x2107D70 VA: 0x2107D70
	public static void add_OnDeepLinkReceived(EventHandler value) { }

	// RVA: 0x2107E5C Offset: 0x2107E5C VA: 0x2107E5C
	public static void remove_OnDeepLinkReceived(EventHandler value) { }

	// RVA: 0x2107F40 Offset: 0x2107F40 VA: 0x2107F40
	public void inAppResponseReceived(string response) { }

	// RVA: 0x2108378 Offset: 0x2108378 VA: 0x2108378
	public void requestResponseReceived(string response) { }

	// RVA: 0x2108454 Offset: 0x2108454 VA: 0x2108454
	public void onDeepLinking(string response) { }

	// RVA: 0x210801C Offset: 0x210801C VA: 0x210801C
	private static AppsFlyerRequestEventArgs parseRequestCallback(string response) { }

	// RVA: 0x2108B60 Offset: 0x2108B60 VA: 0x2108B60
	public static Dictionary<string, object> CallbackStringToDictionary(string str) { }

	// RVA: 0x2108BF4 Offset: 0x2108BF4 VA: 0x2108BF4
	public static void AFLog(string methodName, string str) { }

	// RVA: 0x2108D70 Offset: 0x2108D70 VA: 0x2108D70
	public void .ctor() { }

	// RVA: 0x2108D78 Offset: 0x2108D78 VA: 0x2108D78
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class unityCallBack : MulticastDelegate // TypeDefIndex: 1522
{

	// Methods

	// RVA: 0x2108EC0 Offset: 0x2108EC0 VA: 0x2108EC0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2108F74 Offset: 0x2108F74 VA: 0x2108F74 Slot: 13
	public virtual void Invoke(string message);

	// RVA: 0x2108F88 Offset: 0x2108F88 VA: 0x2108F88 Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object);

	// RVA: 0x2108FD8 Offset: 0x2108FD8 VA: 0x2108FD8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
