// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public class AppsFlyeriOS : IAppsFlyerIOSBridge, IAppsFlyerNativeBridge // TypeDefIndex: 1531
{

	// Fields
	[CompilerGenerated]
	private bool <isInit>k__BackingField; // 0x10

	// Properties
	public bool isInit { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2109A18 Offset: 0x2109A18 VA: 0x2109A18 Slot: 16
	public bool get_isInit() { }

	[CompilerGenerated]
	// RVA: 0x2109A20 Offset: 0x2109A20 VA: 0x2109A20 Slot: 17
	public void set_isInit(bool value) { }

	// RVA: 0x21023F4 Offset: 0x21023F4 VA: 0x21023F4
	public void .ctor() { }

	// RVA: 0x2101AB8 Offset: 0x2101AB8 VA: 0x2101AB8
	public void .ctor(string devKey, string appID, MonoBehaviour gameObject) { }

	// RVA: 0x2109AAC Offset: 0x2109AAC VA: 0x2109AAC Slot: 18
	public void startSDK(bool shouldCallback, string CallBackObjectName) { }

	// RVA: 0x2109B1C Offset: 0x2109B1C VA: 0x2109B1C
	public void sendEvent(string eventName, Dictionary<string, string> eventValues) { }

	// RVA: 0x2109BE0 Offset: 0x2109BE0 VA: 0x2109BE0 Slot: 19
	public void sendEvent(string eventName, Dictionary<string, string> eventValues, bool shouldCallback, string callBackObjectName) { }

	// RVA: 0x2109A80 Offset: 0x2109A80 VA: 0x2109A80 Slot: 40
	public void getConversionData(string objectName) { }

	// RVA: 0x2109D04 Offset: 0x2109D04 VA: 0x2109D04 Slot: 23
	public void setCustomerUserId(string customerUserID) { }

	// RVA: 0x2109D58 Offset: 0x2109D58 VA: 0x2109D58 Slot: 25
	public void setAdditionalData(Dictionary<string, string> customData) { }

	// RVA: 0x2109A28 Offset: 0x2109A28 VA: 0x2109A28
	public void setAppsFlyerDevKey(string appsFlyerDevKey) { }

	// RVA: 0x2109A54 Offset: 0x2109A54 VA: 0x2109A54
	public void setAppleAppID(string appleAppID) { }

	// RVA: 0x2109E00 Offset: 0x2109E00 VA: 0x2109E00 Slot: 29
	public void setCurrencyCode(string currencyCode) { }

	// RVA: 0x2109E54 Offset: 0x2109E54 VA: 0x2109E54 Slot: 4
	public void setDisableCollectAppleAdSupport(bool disableCollectAppleAdSupport) { }

	// RVA: 0x2109E60 Offset: 0x2109E60 VA: 0x2109E60 Slot: 47
	public void setIsDebug(bool isDebug) { }

	[Obsolete("This is deprecated")]
	// RVA: 0x2109E6C Offset: 0x2109E6C VA: 0x2109E6C Slot: 5
	public void setShouldCollectDeviceName(bool shouldCollectDeviceName) { }

	// RVA: 0x2109E78 Offset: 0x2109E78 VA: 0x2109E78 Slot: 24
	public void setAppInviteOneLinkID(string appInviteOneLinkID) { }

	// RVA: 0x2109ECC Offset: 0x2109ECC VA: 0x2109ECC Slot: 26
	public void setDeepLinkTimeout(long deepLinkTimeout) { }

	// RVA: 0x2109ED8 Offset: 0x2109ED8 VA: 0x2109ED8 Slot: 33
	public void enableTCFDataCollection(bool shouldCollectTcfData) { }

	// RVA: 0x2109EE4 Offset: 0x2109EE4 VA: 0x2109EE4 Slot: 34
	public void setConsentData(AppsFlyerConsent appsFlyerConsent) { }

	// RVA: 0x2109F0C Offset: 0x2109F0C VA: 0x2109F0C Slot: 31
	public void anonymizeUser(bool shouldAnonymizeUser) { }

	// RVA: 0x2109F18 Offset: 0x2109F18 VA: 0x2109F18 Slot: 6
	public void setDisableCollectIAd(bool disableCollectIAd) { }

	// RVA: 0x2109F24 Offset: 0x2109F24 VA: 0x2109F24 Slot: 7
	public void setUseReceiptValidationSandbox(bool useReceiptValidationSandbox) { }

	// RVA: 0x2109F30 Offset: 0x2109F30 VA: 0x2109F30 Slot: 8
	public void setUseUninstallSandbox(bool useUninstallSandbox) { }

	// RVA: 0x2109F3C Offset: 0x2109F3C VA: 0x2109F3C Slot: 27
	public void setResolveDeepLinkURLs(string[] resolveDeepLinkURLs) { }

	// RVA: 0x210A004 Offset: 0x210A004 VA: 0x210A004 Slot: 28
	public void setOneLinkCustomDomain(string[] oneLinkCustomDomains) { }

	// RVA: 0x210A0CC Offset: 0x210A0CC VA: 0x210A0CC Slot: 45
	public void setUserEmails(EmailCryptType cryptType, string[] userEmails) { }

	// RVA: 0x210A1AC Offset: 0x210A1AC VA: 0x210A1AC Slot: 37
	public void setPhoneNumber(string phoneNumber) { }

	// RVA: 0x210A200 Offset: 0x210A200 VA: 0x210A200 Slot: 9
	public void validateAndSendInAppPurchase(string productIdentifier, string price, string currency, string tranactionId, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject) { }

	// RVA: 0x210A3C4 Offset: 0x210A3C4 VA: 0x210A3C4 Slot: 30
	public void recordLocation(double longitude, double latitude) { }

	// RVA: 0x210A3CC Offset: 0x210A3CC VA: 0x210A3CC Slot: 32
	public string getAppsFlyerId() { }

	// RVA: 0x210A434 Offset: 0x210A434 VA: 0x210A434 Slot: 10
	public void registerUninstall(byte[] deviceToken) { }

	// RVA: 0x210A454 Offset: 0x210A454 VA: 0x210A454
	public void handlePushNotification(Dictionary<string, string> pushPayload) { }

	// RVA: 0x210A4AC Offset: 0x210A4AC VA: 0x210A4AC Slot: 22
	public string getSdkVersion() { }

	// RVA: 0x210A514 Offset: 0x210A514 VA: 0x210A514 Slot: 36
	public void setHost(string hostPrefix, string host) { }

	// RVA: 0x210A5A8 Offset: 0x210A5A8 VA: 0x210A5A8 Slot: 35
	public void setMinTimeBetweenSessions(int minTimeBetweenSessions) { }

	// RVA: 0x210A5B4 Offset: 0x210A5B4 VA: 0x210A5B4 Slot: 20
	public void stopSDK(bool isSDKStopped) { }

	// RVA: 0x210A5C0 Offset: 0x210A5C0 VA: 0x210A5C0 Slot: 21
	public bool isSDKStopped() { }

	// RVA: 0x210A5F8 Offset: 0x210A5F8 VA: 0x210A5F8 Slot: 11
	public void handleOpenUrl(string url, string sourceApplication, string annotation) { }

	// RVA: 0x210A6D4 Offset: 0x210A6D4 VA: 0x210A6D4 Slot: 38
	public void setSharingFilterForAllPartners() { }

	// RVA: 0x210A6DC Offset: 0x210A6DC VA: 0x210A6DC Slot: 39
	public void setSharingFilter(string[] partners) { }

	// RVA: 0x210444C Offset: 0x210444C VA: 0x210444C
	public static void setSharingFilterForPartners(string[] partners) { }

	// RVA: 0x210A854 Offset: 0x210A854 VA: 0x210A854 Slot: 42
	public void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters) { }

	// RVA: 0x210A93C Offset: 0x210A93C VA: 0x210A93C Slot: 41
	public void attributeAndOpenStore(string appID, string campaign, Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	// RVA: 0x210AAFC Offset: 0x210AAFC VA: 0x210AAFC Slot: 43
	public void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	// RVA: 0x210AC3C Offset: 0x210AC3C VA: 0x210AC3C
	public void recordInvite(string channel, Dictionary<string, string> parameters) { }

	// RVA: 0x210ACDC Offset: 0x210ACDC VA: 0x210ACDC Slot: 12
	public void waitForATTUserAuthorizationWithTimeoutInterval(int timeoutInterval) { }

	// RVA: 0x210ACE8 Offset: 0x210ACE8 VA: 0x210ACE8 Slot: 14
	public void disableSKAdNetwork(bool isDisabled) { }

	// RVA: 0x210ACF4 Offset: 0x210ACF4 VA: 0x210ACF4 Slot: 44
	public void addPushNotificationDeepLinkPath(string[] paths) { }

	// RVA: 0x210ADBC Offset: 0x210ADBC VA: 0x210ADBC Slot: 46
	public void subscribeForDeepLink(string objectName) { }

	// RVA: 0x210AE10 Offset: 0x210AE10 VA: 0x210AE10 Slot: 13
	public void setCurrentDeviceLanguage(string language) { }

	// RVA: 0x210AE64 Offset: 0x210AE64 VA: 0x210AE64 Slot: 48
	public void setPartnerData(string partnerId, Dictionary<string, string> partnerInfo) { }

	// RVA: 0x210AF04 Offset: 0x210AF04 VA: 0x210AF04 Slot: 15
	public void disableIDFVCollection(bool isDisabled) { }

	[MonoPInvokeCallback]
	// RVA: 0x210987C Offset: 0x210987C VA: 0x210987C
	public static void getCallback(string gameObjectName, string callbackName, string message) { }

	// RVA: 0x2109AE4 Offset: 0x2109AE4 VA: 0x2109AE4
	private static extern void _startSDK(bool shouldCallback, string objectName) { }

	// RVA: 0x2109CDC Offset: 0x2109CDC VA: 0x2109CDC
	private static extern void _getConversionData(string objectName) { }

	// RVA: 0x2109D30 Offset: 0x2109D30 VA: 0x2109D30
	private static extern void _setCustomerUserID(string customerUserID) { }

	// RVA: 0x2109D88 Offset: 0x2109D88 VA: 0x2109D88
	private static extern void _setAdditionalData(string customData) { }

	// RVA: 0x2109DB0 Offset: 0x2109DB0 VA: 0x2109DB0
	private static extern void _setAppsFlyerDevKey(string appsFlyerDevKey) { }

	// RVA: 0x2109DD8 Offset: 0x2109DD8 VA: 0x2109DD8
	private static extern void _setAppleAppID(string appleAppID) { }

	// RVA: 0x2109E2C Offset: 0x2109E2C VA: 0x2109E2C
	private static extern void _setCurrencyCode(string currencyCode) { }

	// RVA: 0x2109E5C Offset: 0x2109E5C VA: 0x2109E5C
	private static extern void _setDisableCollectAppleAdSupport(bool disableCollectAppleAdSupport) { }

	// RVA: 0x2109E68 Offset: 0x2109E68 VA: 0x2109E68
	private static extern void _setIsDebug(bool isDebug) { }

	// RVA: 0x2109E74 Offset: 0x2109E74 VA: 0x2109E74
	private static extern void _setShouldCollectDeviceName(bool shouldCollectDeviceName) { }

	// RVA: 0x2109EA4 Offset: 0x2109EA4 VA: 0x2109EA4
	private static extern void _setAppInviteOneLinkID(string appInviteOneLinkID) { }

	// RVA: 0x2109ED4 Offset: 0x2109ED4 VA: 0x2109ED4
	private static extern void _setDeepLinkTimeout(long deepLinkTimeout) { }

	// RVA: 0x2109F14 Offset: 0x2109F14 VA: 0x2109F14
	private static extern void _anonymizeUser(bool shouldAnonymizeUser) { }

	// RVA: 0x2109EE0 Offset: 0x2109EE0 VA: 0x2109EE0
	private static extern void _enableTCFDataCollection(bool shouldCollectTcfData) { }

	// RVA: 0x2109F08 Offset: 0x2109F08 VA: 0x2109F08
	private static extern void _setConsentData(bool isUserSubjectToGDPR, bool hasConsentForDataUsage, bool hasConsentForAdsPersonalization) { }

	// RVA: 0x2109F20 Offset: 0x2109F20 VA: 0x2109F20
	private static extern void _setDisableCollectIAd(bool disableCollectIAd) { }

	// RVA: 0x2109F2C Offset: 0x2109F2C VA: 0x2109F2C
	private static extern void _setUseReceiptValidationSandbox(bool useReceiptValidationSandbox) { }

	// RVA: 0x2109F38 Offset: 0x2109F38 VA: 0x2109F38
	private static extern void _setUseUninstallSandbox(bool useUninstallSandbox) { }

	// RVA: 0x2109F54 Offset: 0x2109F54 VA: 0x2109F54
	private static extern void _setResolveDeepLinkURLs(int length, string[] resolveDeepLinkURLs) { }

	// RVA: 0x210A01C Offset: 0x210A01C VA: 0x210A01C
	private static extern void _setOneLinkCustomDomains(int length, string[] oneLinkCustomDomains) { }

	// RVA: 0x210A0EC Offset: 0x210A0EC VA: 0x210A0EC
	private static extern void _setUserEmails(EmailCryptType cryptType, int length, string[] userEmails) { }

	// RVA: 0x210A1D8 Offset: 0x210A1D8 VA: 0x210A1D8
	private static extern void _setPhoneNumber(string phoneNumber) { }

	// RVA: 0x2109C68 Offset: 0x2109C68 VA: 0x2109C68
	private static extern void _afSendEvent(string eventName, string eventValues, bool shouldCallback, string objectName) { }

	// RVA: 0x210A2FC Offset: 0x210A2FC VA: 0x210A2FC
	private static extern void _validateAndSendInAppPurchase(string productIdentifier, string price, string currency, string tranactionId, string additionalParameters, string objectName) { }

	// RVA: 0x210A3C8 Offset: 0x210A3C8 VA: 0x210A3C8
	private static extern void _recordLocation(double longitude, double latitude) { }

	// RVA: 0x210A400 Offset: 0x210A400 VA: 0x210A400
	private static extern string _getAppsFlyerId() { }

	// RVA: 0x210A444 Offset: 0x210A444 VA: 0x210A444
	private static extern void _registerUninstall(byte[] deviceToken) { }

	// RVA: 0x210A484 Offset: 0x210A484 VA: 0x210A484
	private static extern void _handlePushNotification(string pushPayload) { }

	// RVA: 0x210A4E0 Offset: 0x210A4E0 VA: 0x210A4E0
	private static extern string _getSDKVersion() { }

	// RVA: 0x210A560 Offset: 0x210A560 VA: 0x210A560
	private static extern void _setHost(string host, string hostPrefix) { }

	// RVA: 0x210A5B0 Offset: 0x210A5B0 VA: 0x210A5B0
	private static extern void _setMinTimeBetweenSessions(int minTimeBetweenSessions) { }

	// RVA: 0x210A5BC Offset: 0x210A5BC VA: 0x210A5BC
	private static extern void _stopSDK(bool isStopSDK) { }

	// RVA: 0x210A5DC Offset: 0x210A5DC VA: 0x210A5DC
	private static extern bool _isSDKStopped() { }

	// RVA: 0x210A668 Offset: 0x210A668 VA: 0x210A668
	private static extern void _handleOpenUrl(string url, string sourceApplication, string annotation) { }

	// RVA: 0x210A6D8 Offset: 0x210A6D8 VA: 0x210A6D8
	private static extern void _setSharingFilterForAllPartners() { }

	// RVA: 0x210A6F4 Offset: 0x210A6F4 VA: 0x210A6F4
	private static extern void _setSharingFilter(int length, string[] partners) { }

	// RVA: 0x210A7A4 Offset: 0x210A7A4 VA: 0x210A7A4
	private static extern void _setSharingFilterForPartners(int length, string[] partners) { }

	// RVA: 0x210A8D0 Offset: 0x210A8D0 VA: 0x210A8D0
	private static extern void _recordCrossPromoteImpression(string appID, string campaign, string parameters) { }

	// RVA: 0x210AA74 Offset: 0x210AA74 VA: 0x210AA74
	private static extern void _attributeAndOpenStore(string appID, string campaign, string parameters, string gameObject) { }

	// RVA: 0x210ABF4 Offset: 0x210ABF4 VA: 0x210ABF4
	private static extern void _generateUserInviteLink(string parameters, string gameObject) { }

	// RVA: 0x210AC94 Offset: 0x210AC94 VA: 0x210AC94
	private static extern void _recordInvite(string channel, string parameters) { }

	// RVA: 0x210ACE4 Offset: 0x210ACE4 VA: 0x210ACE4
	private static extern void _waitForATTUserAuthorizationWithTimeoutInterval(int timeoutInterval) { }

	// RVA: 0x210ACF0 Offset: 0x210ACF0 VA: 0x210ACF0
	private static extern void _disableSKAdNetwork(bool isDisabled) { }

	// RVA: 0x210AD0C Offset: 0x210AD0C VA: 0x210AD0C
	private static extern void _addPushNotificationDeepLinkPath(int length, string[] paths) { }

	// RVA: 0x210ADE8 Offset: 0x210ADE8 VA: 0x210ADE8
	private static extern void _subscribeForDeepLink(string objectName) { }

	// RVA: 0x210AE3C Offset: 0x210AE3C VA: 0x210AE3C
	private static extern void _setCurrentDeviceLanguage(string language) { }

	// RVA: 0x210AEBC Offset: 0x210AEBC VA: 0x210AEBC
	private static extern void _setPartnerData(string partnerId, string partnerInfo) { }

	// RVA: 0x210AF0C Offset: 0x210AF0C VA: 0x210AF0C
	private static extern void _disableIDFVCollection(bool isDisabled) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class unityCallBack : MulticastDelegate // TypeDefIndex: 1530
{

	// Methods

	// RVA: 0x210AFC4 Offset: 0x210AFC4 VA: 0x210AFC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x210B078 Offset: 0x210B078 VA: 0x210B078 Slot: 13
	public virtual void Invoke(string message);

	// RVA: 0x210B08C Offset: 0x210B08C VA: 0x210B08C Slot: 14
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object);

	// RVA: 0x210B0DC Offset: 0x210B0DC VA: 0x210B0DC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
