// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public interface IAppsFlyerAndroidBridge : IAppsFlyerNativeBridge // TypeDefIndex: 1532
{

	// Methods

	//  Slot: 0
	public abstract void updateServerUninstallToken(string token);

	//  Slot: 1
	public abstract void setImeiData(string imei);

	//  Slot: 2
	public abstract void setAndroidIdData(string androidId);

	//  Slot: 3
	public abstract void waitForCustomerUserId(bool wait);

	//  Slot: 4
	public abstract void setCustomerIdAndStartSDK(string id);

	//  Slot: 5
	public abstract string getOutOfStore();

	//  Slot: 6
	public abstract void setOutOfStore(string sourceName);

	//  Slot: 7
	public abstract void setCollectAndroidID(bool isCollect);

	//  Slot: 8
	public abstract void setCollectIMEI(bool isCollect);

	//  Slot: 9
	public abstract void setIsUpdate(bool isUpdate);

	//  Slot: 10
	public abstract void setPreinstallAttribution(string mediaSource, string campaign, string siteId);

	//  Slot: 11
	public abstract bool isPreInstalledApp();

	//  Slot: 12
	public abstract string getAttributionId();

	//  Slot: 13
	public abstract void handlePushNotifications();

	//  Slot: 14
	public abstract void validateAndSendInAppPurchase(string publicKey, string signature, string purchaseData, string price, string currency, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject);

	//  Slot: 15
	public abstract void setCollectOaid(bool isCollect);

	//  Slot: 16
	public abstract void setDisableAdvertisingIdentifiers(bool disable);

	//  Slot: 17
	public abstract void setDisableNetworkData(bool disable);
}
