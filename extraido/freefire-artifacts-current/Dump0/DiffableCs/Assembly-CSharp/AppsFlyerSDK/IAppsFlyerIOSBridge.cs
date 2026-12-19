// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public interface IAppsFlyerIOSBridge : IAppsFlyerNativeBridge // TypeDefIndex: 1534
{

	// Methods

	//  Slot: 0
	public abstract void setDisableCollectAppleAdSupport(bool disable);

	//  Slot: 1
	public abstract void setShouldCollectDeviceName(bool shouldCollectDeviceName);

	//  Slot: 2
	public abstract void setDisableCollectIAd(bool disableCollectIAd);

	//  Slot: 3
	public abstract void setUseReceiptValidationSandbox(bool useReceiptValidationSandbox);

	//  Slot: 4
	public abstract void setUseUninstallSandbox(bool useUninstallSandbox);

	//  Slot: 5
	public abstract void validateAndSendInAppPurchase(string productIdentifier, string price, string currency, string tranactionId, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject);

	//  Slot: 6
	public abstract void registerUninstall(byte[] deviceToken);

	//  Slot: 7
	public abstract void handleOpenUrl(string url, string sourceApplication, string annotation);

	//  Slot: 8
	public abstract void waitForATTUserAuthorizationWithTimeoutInterval(int timeoutInterval);

	//  Slot: 9
	public abstract void setCurrentDeviceLanguage(string language);

	//  Slot: 10
	public abstract void disableSKAdNetwork(bool isDisabled);

	//  Slot: 11
	public abstract void disableIDFVCollection(bool isDisabled);
}
