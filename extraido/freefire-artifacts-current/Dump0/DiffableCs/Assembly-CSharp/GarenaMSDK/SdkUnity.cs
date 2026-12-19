// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SdkUnity // TypeDefIndex: 39759
{

	// Fields
	private AndroidJavaObject javaSdkUnity; // 0x10
	private static SdkUnity sInstance; // 0x0

	// Properties
	public static SdkUnity Instance { get; }
	public bool FacebookAutoLogAppEventsEnabled { get; set; }
	public bool FacebookAdvertisingIDCollectionEnabled { get; set; }

	// Methods

	// RVA: 0x778F58C Offset: 0x778F58C VA: 0x778F58C
	public static SdkUnity get_Instance() { }

	// RVA: 0x778F6C8 Offset: 0x778F6C8 VA: 0x778F6C8
	private void .ctor() { }

	// RVA: 0x778F6D0 Offset: 0x778F6D0 VA: 0x778F6D0
	public void Call(string methodName, object[] args) { }

	// RVA: 0x778F7C8 Offset: 0x778F7C8 VA: 0x778F7C8
	public void CallStatic(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	public T Call<T>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A95C0 Offset: 0x79A95C0 VA: 0x79A95C0
	|-SdkUnity.Call<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x778F8C0 Offset: 0x778F8C0 VA: 0x778F8C0
	public void SetCustomTabsReturnDelayMS_28(long delayMillis) { }

	// RVA: 0x778F9B0 Offset: 0x778F9B0 VA: 0x778F9B0
	public void SetLog(bool debug, bool error) { }

	// RVA: 0x778FAA8 Offset: 0x778FAA8 VA: 0x778FAA8
	public void EnableSensitiveLogHiding(bool enable) { }

	// RVA: 0x778FB98 Offset: 0x778FB98 VA: 0x778FB98
	public void SetOverrideRootUrl(string url) { }

	// RVA: 0x778FC88 Offset: 0x778FC88 VA: 0x778FC88
	public void SetOverrideNewRootUrl(string url) { }

	// RVA: 0x778FD78 Offset: 0x778FD78 VA: 0x778FD78
	public bool get_FacebookAutoLogAppEventsEnabled() { }

	// RVA: 0x778FE54 Offset: 0x778FE54 VA: 0x778FE54
	public void set_FacebookAutoLogAppEventsEnabled(bool value) { }

	// RVA: 0x778FF44 Offset: 0x778FF44 VA: 0x778FF44
	public bool get_FacebookAdvertisingIDCollectionEnabled() { }

	// RVA: 0x7790020 Offset: 0x7790020 VA: 0x7790020
	public void set_FacebookAdvertisingIDCollectionEnabled(bool value) { }

	// RVA: 0x7790110 Offset: 0x7790110 VA: 0x7790110
	public void ClearFacebookAppEventsUserID() { }

	// RVA: 0x77901EC Offset: 0x77901EC VA: 0x77901EC
	public void ClearFacebookAppEventsUserData() { }

	// RVA: 0x77902C8 Offset: 0x77902C8 VA: 0x77902C8
	public void OverrideFacebookGraphAPIVersion(string version) { }

	// RVA: 0x77903B8 Offset: 0x77903B8 VA: 0x77903B8
	internal void SetRegFormCallback(IRegFormCallback callback) { }

	// RVA: 0x77904A8 Offset: 0x77904A8 VA: 0x77904A8
	public void SetGOPDeviceIDEnabled(bool enabled) { }

	// RVA: 0x7790598 Offset: 0x7790598 VA: 0x7790598
	public void GetGOPDeviceID() { }

	// RVA: 0x7790674 Offset: 0x7790674 VA: 0x7790674
	internal void ProtectWebViewForRegistrationForm(bool enabled) { }

	// RVA: 0x7790750 Offset: 0x7790750 VA: 0x7790750
	public void OpenRegistrationForm(string region, string locale, bool forceDisplay) { }

	// RVA: 0x779085C Offset: 0x779085C VA: 0x779085C
	public void OpenRegistrationFormWithIpRegion(string region, string ipRegion, bool forceDisplay) { }

	// RVA: 0x7790968 Offset: 0x7790968 VA: 0x7790968
	public void CloseRegistrationForm() { }

	// RVA: 0x7790A44 Offset: 0x7790A44 VA: 0x7790A44
	public void GetUserVerificationInfo(string region) { }

	// RVA: 0x7790B34 Offset: 0x7790B34 VA: 0x7790B34
	public void GetIdentificationFormRequirement(string region) { }

	// RVA: 0x7790C24 Offset: 0x7790C24 VA: 0x7790C24
	public void BindGuardianEmail(string region, string ipRegion) { }
}
