// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public interface IAppsFlyerConversionData // TypeDefIndex: 1533
{

	// Methods

	//  Slot: 0
	public abstract void onConversionDataSuccess(string conversionData);

	//  Slot: 1
	public abstract void onConversionDataFail(string error);

	//  Slot: 2
	public abstract void onAppOpenAttribution(string attributionData);

	//  Slot: 3
	public abstract void onAppOpenAttributionFailure(string error);
}
