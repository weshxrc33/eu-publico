// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AppsFlyerMgr // TypeDefIndex: 11179
{

	// Fields
	private static uint eventActivityAwardedCount; // 0x0
	private static uint eventStoreClicks; // 0x4
	private static MonoBehaviour _SDKHandler; // 0x8
	private static bool _SDKInited; // 0x10
	private static AppsFlyerConsent _PendingConsent; // 0x18
	private const string PLAYER_PREFS_KEY_ENABLED_FOR_USER = "AppsFlyer_EnabledForUser";
	private const string PLAYER_PREFS_KEY_TRACKING_ENABLED_FOR_USER = "AppsFlyer_TrackingEnabledForUser";
	public static TimeSpan LocalRegistrationTime; // 0x20
	private static EventHandler _OnRequestResponseCallback; // 0x28
	private static bool _isStarted; // 0x30
	public static string LoginEventTimeKeyEachDay; // 0x38
	public static string LoginEventTimeKeyLimitDays; // 0x40
	public static string EnterLobbyKey; // 0x48
	public const string PRODUCT_TYPE_REBATE_CARD = "RebateCard";
	public const string PRODUCT_TYPE_IAP = "IAP";
	private const string NewInstallPrefKey = "AppsFlyerNewInstallPrefKey";

	// Properties
	public static bool EnabledForUser { get; set; }
	public static bool TrackingEnabledForUser { get; set; }
	public static bool SendTrackableEvents { get; }

	// Methods

	// RVA: 0x41B63D0 Offset: 0x41B63D0 VA: 0x41B63D0
	public static bool get_EnabledForUser() { }

	// RVA: 0x41B6484 Offset: 0x41B6484 VA: 0x41B6484
	private static void set_EnabledForUser(bool value) { }

	// RVA: 0x41B6538 Offset: 0x41B6538 VA: 0x41B6538
	public static bool get_TrackingEnabledForUser() { }

	// RVA: 0x41B65EC Offset: 0x41B65EC VA: 0x41B65EC
	private static void set_TrackingEnabledForUser(bool value) { }

	// RVA: 0x41B66A0 Offset: 0x41B66A0 VA: 0x41B66A0
	public static bool get_SendTrackableEvents() { }

	// RVA: 0x41B6730 Offset: 0x41B6730 VA: 0x41B6730
	public static void OnAppsFlyerScriptAwake(MonoBehaviour handler) { }

	// RVA: 0x41B6964 Offset: 0x41B6964 VA: 0x41B6964
	private static void EnsureSDKInited() { }

	// RVA: 0x41B6F84 Offset: 0x41B6F84 VA: 0x41B6F84
	private static void ApplyPendingConsent() { }

	// RVA: 0x41B70D4 Offset: 0x41B70D4 VA: 0x41B70D4
	public static void SetTrackingEnabledForUser(bool enabled) { }

	// RVA: 0x41B717C Offset: 0x41B717C VA: 0x41B717C
	public static void RefreshTrackingEnabledForUser() { }

	// RVA: 0x41B720C Offset: 0x41B720C VA: 0x41B720C
	private static void AddTrackableEventParameter(Dictionary<string, string> afEvent, string key, string value) { }

	// RVA: 0x41B72FC Offset: 0x41B72FC VA: 0x41B72FC
	private static void _EnsureOnRequestResponse(Action callback) { }

	// RVA: 0x41B75CC Offset: 0x41B75CC VA: 0x41B75CC
	public static void OnConsent_DMA_EU_Inapplicable(Action callback) { }

	// RVA: 0x41B77D8 Offset: 0x41B77D8 VA: 0x41B77D8
	public static void OnConsent_DMA_EU_Applicable(bool acceptDataUsage, bool acceptAdsPersonalization, Action callback) { }

	// RVA: 0x41B7680 Offset: 0x41B7680 VA: 0x41B7680
	private static void SetConsentAndStartSDK(AppsFlyerConsent consent, Action callback) { }

	// RVA: 0x41B78B4 Offset: 0x41B78B4 VA: 0x41B78B4
	public static void SetEnabledForUser(bool enabled) { }

	// RVA: 0x41B6BF8 Offset: 0x41B6BF8 VA: 0x41B6BF8
	private static void startSDKWithCallback(Action callback) { }

	// RVA: 0x41B7A84 Offset: 0x41B7A84 VA: 0x41B7A84
	public static void OnLogout() { }

	// RVA: 0x41B7BA4 Offset: 0x41B7BA4 VA: 0x41B7BA4
	public static void OnApplicationPause(bool paused) { }

	// RVA: 0x41B7D50 Offset: 0x41B7D50 VA: 0x41B7D50
	public static void OnApplicationQuit() { }

	// RVA: 0x41B7B14 Offset: 0x41B7B14 VA: 0x41B7B14
	public static void SendCacheEvent() { }

	// RVA: 0x41B8104 Offset: 0x41B8104 VA: 0x41B8104
	public static void tractEventAppOpen() { }

	// RVA: 0x41B8240 Offset: 0x41B8240 VA: 0x41B8240
	public static void trackEventAppStart(string local_version, string region) { }

	[Obsolete("Abandoned on AppsFlyer due to quota limit, use trackEventlogin instead.")]
	// RVA: 0x41B84D8 Offset: 0x41B84D8 VA: 0x41B84D8
	public static void trackEventLoginMethod() { }

	// RVA: 0x41B8764 Offset: 0x41B8764 VA: 0x41B8764
	public static void trackEventLogin(POAALEBDLMC loginRes) { }

	// RVA: 0x41B8C5C Offset: 0x41B8C5C VA: 0x41B8C5C
	public static void trackEventVersionCheck(string local_version, bool is_auto_update) { }

	// RVA: 0x41B9034 Offset: 0x41B9034 VA: 0x41B9034
	public static void trackEventHotUpdateComplete(string local_version, ResErrorCode error_code) { }

	// RVA: 0x41B9418 Offset: 0x41B9418 VA: 0x41B9418
	public static void trackEventFirstEnterLobby(ulong accountID) { }

	// RVA: 0x41B95E0 Offset: 0x41B95E0 VA: 0x41B95E0
	public static void trackEventInviteFriend(ulong accountID) { }

	// RVA: 0x41B97A8 Offset: 0x41B97A8 VA: 0x41B97A8
	public static void trackEventPurchase(ulong accountID, string productType, string productID, string currency, double revenue) { }

	// RVA: 0x41B9BEC Offset: 0x41B9BEC VA: 0x41B9BEC
	public static void trackEventGooglePlayGiftCard(ulong accountID, string productID, int amount) { }

	// RVA: 0x41B9E68 Offset: 0x41B9E68 VA: 0x41B9E68
	public static void trackEventActivityAwarded() { }

	// RVA: 0x41B9F64 Offset: 0x41B9F64 VA: 0x41B9F64
	public static void trackEventStoreClicks() { }

	// RVA: 0x41BA060 Offset: 0x41BA060 VA: 0x41BA060
	public static void trackEventAccountRegister(PlatformRegisterRes res, string region) { }

	// RVA: 0x41B7E98 Offset: 0x41B7E98 VA: 0x41B7E98
	public static void SendEventStoreClicks() { }

	// RVA: 0x41B6DCC Offset: 0x41B6DCC VA: 0x41B6DCC
	private static void ApplyTrackingEnabledForUser() { }

	// RVA: 0x41BA2C8 Offset: 0x41BA2C8 VA: 0x41BA2C8
	public static void RequestDelPersonalData() { }

	// RVA: 0x41BA464 Offset: 0x41BA464 VA: 0x41BA464
	private static void GetAdvertisingIdentifierCallBack(string advertisingId, bool trackingEnabled, string errorMsg) { }

	// RVA: 0x41BAABC Offset: 0x41BAABC VA: 0x41BAABC
	public static void TrackEventStartGame() { }

	// RVA: 0x41BAC94 Offset: 0x41BAC94 VA: 0x41BAC94
	public static void TrackEventGmsdkBegin(string accountPlatform) { }

	// RVA: 0x41BAEAC Offset: 0x41BAEAC VA: 0x41BAEAC
	public static void TrackEventGmsdkFinish(string accountPlatform) { }

	// RVA: 0x41BB0C4 Offset: 0x41BB0C4 VA: 0x41BB0C4
	public static void TrackEventRegister() { }

	// RVA: 0x41B8A30 Offset: 0x41B8A30 VA: 0x41B8A30
	public static bool HasNewInstallKey(AppsFlyerMgr.EnumNewInstallType type) { }

	// RVA: 0x41B8B40 Offset: 0x41B8B40 VA: 0x41B8B40
	public static void SetNewInstallKey(AppsFlyerMgr.EnumNewInstallType type) { }

	// RVA: 0x41BB340 Offset: 0x41BB340 VA: 0x41BB340
	public void .ctor() { }

	// RVA: 0x41BB348 Offset: 0x41BB348 VA: 0x41BB348
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GDPR_Identity // TypeDefIndex: 11175
{

	// Fields
	public string identity_type; // 0x10
	public string identity_value; // 0x18
	public string identity_format; // 0x20

	// Methods

	// RVA: 0x41BAAB4 Offset: 0x41BAAB4 VA: 0x41BAAB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GDPR_Req // TypeDefIndex: 11176
{

	// Fields
	public string subject_request_id; // 0x10
	public string subject_request_type; // 0x18
	public AppsFlyerMgr.GDPR_Identity[] subject_identities; // 0x20
	public string submitted_time; // 0x28
	public string property_id; // 0x30

	// Methods

	// RVA: 0x41BAAAC Offset: 0x41BAAAC VA: 0x41BAAAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumNewInstallType // TypeDefIndex: 11177
{

	// Fields
	public int value__; // 0x0
	public const AppsFlyerMgr.EnumNewInstallType StartGame = 8;
	public const AppsFlyerMgr.EnumNewInstallType Eventtypehfbegin = 16;
	public const AppsFlyerMgr.EnumNewInstallType Eventtypehfcomplete = 32;
	public const AppsFlyerMgr.EnumNewInstallType Login = 64;
	public const AppsFlyerMgr.EnumNewInstallType GmsdkBegin = 128;
	public const AppsFlyerMgr.EnumNewInstallType GmsdkFinish = 256;
	public const AppsFlyerMgr.EnumNewInstallType Register = 512;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 11178
{

	// Fields
	public Action callback; // 0x10

	// Methods

	// RVA: 0x41B75C4 Offset: 0x41B75C4 VA: 0x41B75C4
	public void .ctor() { }

	// RVA: 0x41BB444 Offset: 0x41BB444 VA: 0x41BB444
	internal void <_EnsureOnRequestResponse>b__0(object sender, EventArgs args) { }
}
