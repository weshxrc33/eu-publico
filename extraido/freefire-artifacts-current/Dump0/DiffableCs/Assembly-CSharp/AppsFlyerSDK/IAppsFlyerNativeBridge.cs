// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public interface IAppsFlyerNativeBridge // TypeDefIndex: 1535
{

	// Properties
	public abstract bool isInit { get; set; }

	// Methods

	//  Slot: 0
	public abstract bool get_isInit();

	//  Slot: 1
	public abstract void set_isInit(bool value);

	//  Slot: 2
	public abstract void startSDK(bool onRequestResponse, string CallBackObjectName);

	//  Slot: 3
	public abstract void sendEvent(string eventName, Dictionary<string, string> eventValues, bool onInAppResponse, string CallBackObjectName);

	//  Slot: 4
	public abstract void stopSDK(bool isSDKStopped);

	//  Slot: 5
	public abstract bool isSDKStopped();

	//  Slot: 6
	public abstract string getSdkVersion();

	//  Slot: 7
	public abstract void setCustomerUserId(string id);

	//  Slot: 8
	public abstract void setAppInviteOneLinkID(string oneLinkId);

	//  Slot: 9
	public abstract void setAdditionalData(Dictionary<string, string> customData);

	//  Slot: 10
	public abstract void setDeepLinkTimeout(long deepLinkTimeout);

	//  Slot: 11
	public abstract void setResolveDeepLinkURLs(string[] urls);

	//  Slot: 12
	public abstract void setOneLinkCustomDomain(string[] domains);

	//  Slot: 13
	public abstract void setCurrencyCode(string currencyCode);

	//  Slot: 14
	public abstract void recordLocation(double latitude, double longitude);

	//  Slot: 15
	public abstract void anonymizeUser(bool shouldAnonymizeUser);

	//  Slot: 16
	public abstract string getAppsFlyerId();

	//  Slot: 17
	public abstract void enableTCFDataCollection(bool shouldCollectTcfData);

	//  Slot: 18
	public abstract void setConsentData(AppsFlyerConsent appsFlyerConsent);

	//  Slot: 19
	public abstract void setMinTimeBetweenSessions(int seconds);

	//  Slot: 20
	public abstract void setHost(string hostPrefixName, string hostName);

	//  Slot: 21
	public abstract void setPhoneNumber(string phoneNumber);

	//  Slot: 22
	public abstract void setSharingFilterForAllPartners();

	//  Slot: 23
	public abstract void setSharingFilter(string[] partners);

	//  Slot: 24
	public abstract void getConversionData(string objectName);

	//  Slot: 25
	public abstract void attributeAndOpenStore(string appID, string campaign, Dictionary<string, string> userParams, MonoBehaviour gameObject);

	//  Slot: 26
	public abstract void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters);

	//  Slot: 27
	public abstract void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject);

	//  Slot: 28
	public abstract void addPushNotificationDeepLinkPath(string[] paths);

	//  Slot: 29
	public abstract void setUserEmails(EmailCryptType cryptType, string[] userEmails);

	//  Slot: 30
	public abstract void subscribeForDeepLink(string objectName);

	//  Slot: 31
	public abstract void setIsDebug(bool shouldEnable);

	//  Slot: 32
	public abstract void setPartnerData(string partnerId, Dictionary<string, string> partnerInfo);
}
