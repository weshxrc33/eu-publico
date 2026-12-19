// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class FirebaseManager // TypeDefIndex: 13515
{

	// Fields
	private static bool _PendingShutdown; // 0x0
	[CompilerGenerated]
	private static bool <IsInited>k__BackingField; // 0x1
	[CompilerGenerated]
	private static bool <IsIniting>k__BackingField; // 0x2
	[CompilerGenerated]
	private static bool <IsOK>k__BackingField; // 0x3
	private static HashSet<Action> _InitCallbacks; // 0x8

	// Properties
	public static bool UseFirebase { get; }
	public static bool ShouldUseFirebase { get; set; }
	public static bool CanUseFirebase { get; }
	public static bool IsInited { get; set; }
	public static bool IsIniting { get; set; }
	public static bool IsOK { get; set; }

	// Methods

	// RVA: 0x5A8544C Offset: 0x5A8544C VA: 0x5A8544C
	public static bool get_UseFirebase() { }

	// RVA: 0x5A85710 Offset: 0x5A85710 VA: 0x5A85710
	public static bool get_ShouldUseFirebase() { }

	// RVA: 0x5A85808 Offset: 0x5A85808 VA: 0x5A85808
	public static void set_ShouldUseFirebase(bool value) { }

	// RVA: 0x5A857C4 Offset: 0x5A857C4 VA: 0x5A857C4
	public static bool get_CanUseFirebase() { }

	[CompilerGenerated]
	// RVA: 0x5A860B4 Offset: 0x5A860B4 VA: 0x5A860B4
	public static bool get_IsInited() { }

	[CompilerGenerated]
	// RVA: 0x5A86130 Offset: 0x5A86130 VA: 0x5A86130
	private static void set_IsInited(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A861BC Offset: 0x5A861BC VA: 0x5A861BC
	public static bool get_IsIniting() { }

	[CompilerGenerated]
	// RVA: 0x5A86238 Offset: 0x5A86238 VA: 0x5A86238
	private static void set_IsIniting(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A862C4 Offset: 0x5A862C4 VA: 0x5A862C4
	public static bool get_IsOK() { }

	[CompilerGenerated]
	// RVA: 0x5A86340 Offset: 0x5A86340 VA: 0x5A86340
	private static void set_IsOK(bool value) { }

	// RVA: 0x5A85B94 Offset: 0x5A85B94 VA: 0x5A85B94
	private static void Shutdown() { }

	// RVA: 0x5A86A74 Offset: 0x5A86A74 VA: 0x5A86A74
	public static void Init(Action callback) { }

	// RVA: 0x5A87128 Offset: 0x5A87128 VA: 0x5A87128
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Crashlytics // TypeDefIndex: 13494
{

	// Fields
	[CompilerGenerated]
	private static bool <CrashlyticsInited>k__BackingField; // 0x0
	private static string _PendingUserId; // 0x8
	private static Dictionary<string, string> _PendingKeyValues; // 0x10
	private static Queue<object> _PendingStuffs; // 0x18

	// Properties
	public static bool UseCrashlytics { get; set; }
	public static bool CrashlyticsInited { get; set; }

	// Methods

	// RVA: 0x5A871C8 Offset: 0x5A871C8 VA: 0x5A871C8
	public static bool get_UseCrashlytics() { }

	// RVA: 0x5A87328 Offset: 0x5A87328 VA: 0x5A87328
	public static void set_UseCrashlytics(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A87E5C Offset: 0x5A87E5C VA: 0x5A87E5C
	public static bool get_CrashlyticsInited() { }

	[CompilerGenerated]
	// RVA: 0x5A87ED8 Offset: 0x5A87ED8 VA: 0x5A87ED8
	private static void set_CrashlyticsInited(bool value) { }

	// RVA: 0x5A8765C Offset: 0x5A8765C VA: 0x5A8765C
	internal static void Init() { }

	// RVA: 0x5A863CC Offset: 0x5A863CC VA: 0x5A863CC
	internal static void Shutdown() { }

	// RVA: 0x5A87F64 Offset: 0x5A87F64 VA: 0x5A87F64
	public static void SetUserId(string userId) { }

	// RVA: 0x5A8818C Offset: 0x5A8818C VA: 0x5A8818C
	public static void SetKeyValue(string key, string value) { }

	// RVA: 0x5A884D4 Offset: 0x5A884D4 VA: 0x5A884D4
	public static void Log(string msg) { }

	// RVA: 0x5A887D8 Offset: 0x5A887D8 VA: 0x5A887D8
	public static void Report(Exception exception) { }

	// RVA: 0x5A88ADC Offset: 0x5A88ADC VA: 0x5A88ADC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Analytics // TypeDefIndex: 13497
{

	// Fields
	[CompilerGenerated]
	private static bool <AnalyticsInited>k__BackingField; // 0x0
	private static Dictionary<ConsentType, ConsentStatus> _PendingConsent; // 0x8
	private const string PLAYER_PREFS_KEY_ENABLED_FOR_USER = "FirebaseAnalytics_EnabledForUser";
	private const string PLAYER_PREFS_KEY_SEND_TRACKABLE_EVENTS = "FirebaseAnalytics_SendTrackableEvents";
	private const string PLAYER_PREFS_KEY_ALLOW_AD_PERSONALIZATION_SIGNALS = "FirebaseAnalytics_AllowAdPersonalizationSignals";

	// Properties
	public static bool UseAnalytics { get; }
	public static bool AnalyticsInited { get; set; }
	public static bool EnabledForUser { get; set; }
	public static bool SendTrackableEvents { get; set; }
	public static bool AllowAdPersonalizationSignals { get; set; }

	// Methods

	// RVA: 0x5A88BC8 Offset: 0x5A88BC8 VA: 0x5A88BC8
	public static bool get_UseAnalytics() { }

	[CompilerGenerated]
	// RVA: 0x5A88D28 Offset: 0x5A88D28 VA: 0x5A88D28
	public static bool get_AnalyticsInited() { }

	[CompilerGenerated]
	// RVA: 0x5A88DA4 Offset: 0x5A88DA4 VA: 0x5A88DA4
	private static void set_AnalyticsInited(bool value) { }

	// RVA: 0x5A88E30 Offset: 0x5A88E30 VA: 0x5A88E30
	public static bool get_EnabledForUser() { }

	// RVA: 0x5A88EE4 Offset: 0x5A88EE4 VA: 0x5A88EE4
	private static void set_EnabledForUser(bool value) { }

	// RVA: 0x5A88F98 Offset: 0x5A88F98 VA: 0x5A88F98
	public static bool get_SendTrackableEvents() { }

	// RVA: 0x5A8904C Offset: 0x5A8904C VA: 0x5A8904C
	private static void set_SendTrackableEvents(bool value) { }

	// RVA: 0x5A89100 Offset: 0x5A89100 VA: 0x5A89100
	public static bool get_AllowAdPersonalizationSignals() { }

	// RVA: 0x5A891B4 Offset: 0x5A891B4 VA: 0x5A891B4
	private static void set_AllowAdPersonalizationSignals(bool value) { }

	// RVA: 0x5A89268 Offset: 0x5A89268 VA: 0x5A89268
	public static void Init() { }

	// RVA: 0x5A899E4 Offset: 0x5A899E4 VA: 0x5A899E4
	public static void SetSendTrackableEvents(bool enabled) { }

	// RVA: 0x5A89C78 Offset: 0x5A89C78 VA: 0x5A89C78
	public static void SetEnabledForUser(bool enabled) { }

	// RVA: 0x5A89F2C Offset: 0x5A89F2C VA: 0x5A89F2C
	public static void SetAllowAdPersonalizationSignals(bool allow) { }

	// RVA: 0x5A896A4 Offset: 0x5A896A4 VA: 0x5A896A4
	private static void ApplyAllowAdPersonalizationSignals() { }

	// RVA: 0x5A8A058 Offset: 0x5A8A058 VA: 0x5A8A058
	public static void SetConsentForDefaultUser() { }

	// RVA: 0x5A8A194 Offset: 0x5A8A194 VA: 0x5A8A194
	public static void SetConsent(Dictionary<int, bool> consents) { }

	// RVA: 0x5A898AC Offset: 0x5A898AC VA: 0x5A898AC
	private static void ApplyPendingConsent() { }

	// RVA: 0x5A865E4 Offset: 0x5A865E4 VA: 0x5A865E4
	internal static void Shutdown() { }

	// RVA: 0x5A8A45C Offset: 0x5A8A45C VA: 0x5A8A45C
	public static void SetUserId(string userId) { }

	// RVA: 0x5A8A6E4 Offset: 0x5A8A6E4 VA: 0x5A8A6E4
	public static void SetUserProperty(string key, string value) { }

	[IDTag(0)]
	// RVA: 0x5A8A914 Offset: 0x5A8A914 VA: 0x5A8A914
	public static void LogEvent(string eventName, Dictionary<string, string> parameters) { }

	[IDTag(1)]
	// RVA: 0x5A8ACD4 Offset: 0x5A8ACD4 VA: 0x5A8ACD4
	public static void LogEvent(string eventName, Dictionary<string, object> parameters) { }

	// RVA: 0x5A8B258 Offset: 0x5A8B258 VA: 0x5A8B258
	private static bool TryCreateAnalyticsParameter(string eventName, string key, object value, out Parameter parameter) { }

	// RVA: 0x5A8B638 Offset: 0x5A8B638 VA: 0x5A8B638
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Consent // TypeDefIndex: 13495
{

	// Fields
	public const int AdStorage = 0;
	public const int AnalyticsStorage = 1;
	public const int AdUserData = 2;
	public const int AdPersonalization = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13496
{

	// Fields
	public static readonly FirebaseManager.Analytics.<>c <>9; // 0x0
	public static Converter<KeyValuePair<string, string>, Parameter> <>9__31_0; // 0x8

	// Methods

	// RVA: 0x5A8B6CC Offset: 0x5A8B6CC VA: 0x5A8B6CC
	private static void .cctor() { }

	// RVA: 0x5A8B730 Offset: 0x5A8B730 VA: 0x5A8B730
	public void .ctor() { }

	// RVA: 0x5A8B738 Offset: 0x5A8B738 VA: 0x5A8B738
	internal Parameter <LogEvent>b__31_0(KeyValuePair<string, string> pair) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Messaging // TypeDefIndex: 13513
{

	// Fields
	[CompilerGenerated]
	private static bool <MessagingInited>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <Token>k__BackingField; // 0x8
	private static List<Action<string>> _TokenCallbacks; // 0x10
	private static FirebaseManager.Messaging.UpdateTokenStatus _UpdateTokenStatus; // 0x18

	// Properties
	public static bool UseMessaging { get; }
	public static bool MessagingInited { get; set; }
	public static string Token { get; set; }
	public static bool UpdatingToken { get; }

	// Methods

	// RVA: 0x5A8B7C0 Offset: 0x5A8B7C0 VA: 0x5A8B7C0
	public static bool get_UseMessaging() { }

	[CompilerGenerated]
	// RVA: 0x5A8B920 Offset: 0x5A8B920 VA: 0x5A8B920
	public static bool get_MessagingInited() { }

	[CompilerGenerated]
	// RVA: 0x5A8B99C Offset: 0x5A8B99C VA: 0x5A8B99C
	private static void set_MessagingInited(bool value) { }

	[CompilerGenerated]
	// RVA: 0x5A8BA28 Offset: 0x5A8BA28 VA: 0x5A8BA28
	public static string get_Token() { }

	[CompilerGenerated]
	// RVA: 0x5A8BAA4 Offset: 0x5A8BAA4 VA: 0x5A8BAA4
	private static void set_Token(string value) { }

	// RVA: 0x5A7F298 Offset: 0x5A7F298 VA: 0x5A7F298
	public static void RegisterTokenCallback(Action<string> callback) { }

	// RVA: 0x5A8BB10 Offset: 0x5A8BB10 VA: 0x5A8BB10
	public static void UnregisterTokenCallback(Action<string> callback) { }

	// RVA: 0x5A8BC1C Offset: 0x5A8BC1C VA: 0x5A8BC1C
	private static void _TriggerTokenCallbacks(string token) { }

	// RVA: 0x5A8BF3C Offset: 0x5A8BF3C VA: 0x5A8BF3C
	public static void Init() { }

	// RVA: 0x5A867FC Offset: 0x5A867FC VA: 0x5A867FC
	internal static void Shutdown() { }

	// RVA: 0x5A837B0 Offset: 0x5A837B0 VA: 0x5A837B0
	public static bool get_UpdatingToken() { }

	// RVA: 0x5A7F408 Offset: 0x5A7F408 VA: 0x5A7F408
	public static void ForceUpdateToken() { }

	// RVA: 0x5A8C29C Offset: 0x5A8C29C VA: 0x5A8C29C
	public static void DeleteToken() { }

	// RVA: 0x5A7F804 Offset: 0x5A7F804 VA: 0x5A7F804
	public static void GetToken() { }

	// RVA: 0x5A8C5C8 Offset: 0x5A8C5C8 VA: 0x5A8C5C8
	public static void OnTokenReceived(object sender, TokenReceivedEventArgs token) { }

	// RVA: 0x5A8C7D0 Offset: 0x5A8C7D0 VA: 0x5A8C7D0
	public static void OnMessageReceived(object sender, MessageReceivedEventArgs e) { }

	// RVA: -1 Offset: -1
	public static void SubscribeTopic<T>(T t, string topic, Action<T, string, bool, string> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79FFEB4 Offset: 0x79FFEB4 VA: 0x79FFEB4
	|-FirebaseManager.Messaging.SubscribeTopic<object>
	|
	|-RVA: 0x7A001B0 Offset: 0x7A001B0 VA: 0x7A001B0
	|-FirebaseManager.Messaging.SubscribeTopic<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static void UnsubscribeTopic<T>(T t, string topic, Action<T, string, bool, string> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A00654 Offset: 0x7A00654 VA: 0x7A00654
	|-FirebaseManager.Messaging.UnsubscribeTopic<object>
	|
	|-RVA: 0x7A00950 Offset: 0x7A00950 VA: 0x7A00950
	|-FirebaseManager.Messaging.UnsubscribeTopic<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5A8D97C Offset: 0x5A8D97C VA: 0x5A8D97C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UpdateTokenStatus // TypeDefIndex: 13498
{

	// Fields
	public int value__; // 0x0
	public const FirebaseManager.Messaging.UpdateTokenStatus None = 0;
	public const FirebaseManager.Messaging.UpdateTokenStatus Deleting = 1;
	public const FirebaseManager.Messaging.UpdateTokenStatus Getting = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FirebaseMessagingDelegate : OpenedWithParamsDelegate // TypeDefIndex: 13506
{

	// Fields
	public const string DEEP_LINK_URL_KEY = "freefire.deeplink.url";
	public const string WEB_VIEW_URL_KEY = "freefire.webview.url";
	public const string WEB_VIEW_STYLE_KEY = "freefire.webview.style";
	public const string BROWSER_URL_KEY = "freefire.browser.url";
	public const string ENV_NAME_KEY = "freefire.env_name";
	public const string TASK_ID_KEY = "freefire.task_id";
	public const string PUSH_TYPE_KEY = "freefire.push_type";
	private static List<FirebaseManager.Messaging.FirebaseMessagingDelegate.IRecvedNtfsObserver> _RecvedNtfsObservers; // 0x0
	private static bool _ShouldObserveRecvedNtfs; // 0x8
	private static Queue<Dictionary<string, string>> _ImplicitMessages; // 0x10
	private static Queue<Dictionary<string, string>> _ExplicitMessages; // 0x18
	private static Dictionary<string, bool> _MsgId_Processed; // 0x20

	// Methods

	// RVA: 0x5A8DA20 Offset: 0x5A8DA20 VA: 0x5A8DA20
	public static string GetMsgId(Dictionary<string, string> data) { }

	// RVA: 0x5A8DC68 Offset: 0x5A8DC68 VA: 0x5A8DC68
	public static bool TryGetTaskInfo(Dictionary<string, string> data, out string env_name, out string task_id) { }

	// RVA: 0x5A8DE54 Offset: 0x5A8DE54 VA: 0x5A8DE54
	public static bool TryGetPushType(Dictionary<string, string> data, out string pushType) { }

	// RVA: 0x5A8DF80 Offset: 0x5A8DF80 VA: 0x5A8DF80
	public static bool TryGetPushTypeValue(Dictionary<string, string> data, out uint pushType) { }

	// RVA: 0x5A8E09C Offset: 0x5A8E09C VA: 0x5A8E09C
	public static void RegisterNtfRecvedObserver(FirebaseManager.Messaging.FirebaseMessagingDelegate.IRecvedNtfsObserver observer) { }

	// RVA: 0x5A8E208 Offset: 0x5A8E208 VA: 0x5A8E208
	public static void ShouldObserveRecvedNtfs(bool observe) { }

	// RVA: 0x5A8E2C8 Offset: 0x5A8E2C8 VA: 0x5A8E2C8
	public static void UpdateRecvedNtfs(bool shouldClearNtfsAfterwards) { }

	// RVA: 0x5A8CA0C Offset: 0x5A8CA0C VA: 0x5A8CA0C
	public static void OnMessageReceived(bool isExplicit, string msgId, IDictionary<string, string> parameters) { }

	// RVA: 0x5A8E440 Offset: 0x5A8E440 VA: 0x5A8E440 Slot: 4
	public override PlatformUtility.OpenedWith OverrideOpenedWith(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x5A8E710 Offset: 0x5A8E710 VA: 0x5A8E710 Slot: 6
	public override bool CanProcess(Dictionary<string, string> parameters) { }

	// RVA: 0x5A8EA44 Offset: 0x5A8EA44 VA: 0x5A8EA44 Slot: 7
	public override OpenedWithParamsDelegate.OpenedWithParams Process(Dictionary<string, string> parameters) { }

	// RVA: 0x5A8EDB0 Offset: 0x5A8EDB0 VA: 0x5A8EDB0 Slot: 5
	public override void Processed(OpenedWithParamsDelegate.OpenedWithParams openedWithParams) { }

	// RVA: 0x5A8F3A0 Offset: 0x5A8F3A0 VA: 0x5A8F3A0
	public void .ctor() { }

	// RVA: 0x5A8F3A8 Offset: 0x5A8F3A8 VA: 0x5A8F3A8
	private static void .cctor() { }

	// RVA: 0x5A8F4C4 Offset: 0x5A8F4C4 VA: 0x5A8F4C4
	public PlatformUtility.OpenedWith <>iFixBaseProxy_OverrideOpenedWith(PlatformUtility.OpenedWith P0) { }

	// RVA: 0x5A8F4CC Offset: 0x5A8F4CC VA: 0x5A8F4CC
	public bool <>iFixBaseProxy_CanProcess(Dictionary<string, string> P0) { }

	// RVA: 0x5A8F4D4 Offset: 0x5A8F4D4 VA: 0x5A8F4D4
	public OpenedWithParamsDelegate.OpenedWithParams <>iFixBaseProxy_Process(Dictionary<string, string> P0) { }

	// RVA: 0x5A8F4DC Offset: 0x5A8F4DC VA: 0x5A8F4DC
	public void <>iFixBaseProxy_Processed(OpenedWithParamsDelegate.OpenedWithParams P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecvedNtfDelImpl // TypeDefIndex: 13503
{

	// Fields
	private static FirebaseManager.Messaging.FirebaseMessagingDelegate.RecvedNtfDelImpl _I; // 0x0

	// Properties
	public static FirebaseManager.Messaging.FirebaseMessagingDelegate.RecvedNtfDelImpl I { get; }
	public virtual string MSG_ID_KEY { get; }

	// Methods

	// RVA: 0x5A8F4E4 Offset: 0x5A8F4E4 VA: 0x5A8F4E4
	protected void .ctor() { }

	// RVA: 0x5A8DB90 Offset: 0x5A8DB90 VA: 0x5A8DB90
	public static FirebaseManager.Messaging.FirebaseMessagingDelegate.RecvedNtfDelImpl get_I() { }

	// RVA: 0x5A8F4F4 Offset: 0x5A8F4F4 VA: 0x5A8F4F4 Slot: 4
	public virtual string get_MSG_ID_KEY() { }

	// RVA: 0x5A8F57C Offset: 0x5A8F57C VA: 0x5A8F57C Slot: 5
	public virtual void ShouldObserveRecvedNtfs(bool cache) { }

	// RVA: 0x5A8F5D8 Offset: 0x5A8F5D8 VA: 0x5A8F5D8 Slot: 6
	public virtual PlatformUtility.DeliveredNotification[] WillNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A8F638 Offset: 0x5A8F638 VA: 0x5A8F638 Slot: 7
	public virtual void AfterNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A8F694 Offset: 0x5A8F694 VA: 0x5A8F694 Slot: 8
	public virtual void OnMsgRecved(Dictionary<string, string> msg) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecvedNtfDelImpl_iOS : FirebaseManager.Messaging.FirebaseMessagingDelegate.RecvedNtfDelImpl // TypeDefIndex: 13502
{

	// Fields
	private const string PLAYER_PREFS_KEY_ACKED_MSG_ID = "FCM_MsgIDs_Acked";
	private const string ACKED_MSG_ID_SEPARATOR = ";;";
	private const string PLAYER_PREFS_KEY_PENDING_RECVED_NTFS_ON_MSG_RECVED = "FCM_RecvNtfs_OnMsgRecved";

	// Properties
	public override string MSG_ID_KEY { get; }
	private static string[] AckedRecvNtfMsgIDs { get; set; }

	// Methods

	// RVA: 0x5A8F4EC Offset: 0x5A8F4EC VA: 0x5A8F4EC
	public void .ctor() { }

	// RVA: 0x5A8F6F0 Offset: 0x5A8F6F0 VA: 0x5A8F6F0 Slot: 4
	public override string get_MSG_ID_KEY() { }

	// RVA: 0x5A8F770 Offset: 0x5A8F770 VA: 0x5A8F770
	private static string[] get_AckedRecvNtfMsgIDs() { }

	// RVA: 0x5A8F8A8 Offset: 0x5A8F8A8 VA: 0x5A8F8A8
	private static void set_AckedRecvNtfMsgIDs(string[] value) { }

	// RVA: 0x5A8F9C8 Offset: 0x5A8F9C8 VA: 0x5A8F9C8
	private static bool _HasPendingRecvedNtfs_OnMsgRecved() { }

	// RVA: 0x5A8FA80 Offset: 0x5A8FA80 VA: 0x5A8FA80
	private static Queue<PlatformUtility.DeliveredNotification> _LoadPendingRecvedNtfs_OnMsgRecved() { }

	// RVA: 0x5A902C0 Offset: 0x5A902C0 VA: 0x5A902C0
	private static void _SavePendingRecveNtfs_OnMsgRecved(Queue<PlatformUtility.DeliveredNotification> notifications) { }

	// RVA: 0x5A90850 Offset: 0x5A90850 VA: 0x5A90850
	private static void _UpdateAckedRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A90D8C Offset: 0x5A90D8C VA: 0x5A90D8C
	private static PlatformUtility.DeliveredNotification[] _RemoveAckedRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A90ED0 Offset: 0x5A90ED0 VA: 0x5A90ED0
	private static PlatformUtility.DeliveredNotification[] _Append_RecvedNtfs_OnMsgRecved(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A911D8 Offset: 0x5A911D8 VA: 0x5A911D8 Slot: 5
	public override void ShouldObserveRecvedNtfs(bool cache) { }

	// RVA: 0x5A91254 Offset: 0x5A91254 VA: 0x5A91254 Slot: 6
	public override PlatformUtility.DeliveredNotification[] WillNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A91344 Offset: 0x5A91344 VA: 0x5A91344 Slot: 7
	public override void AfterNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x5A9180C Offset: 0x5A9180C VA: 0x5A9180C Slot: 8
	public override void OnMsgRecved(Dictionary<string, string> msg) { }

	// RVA: 0x5A91A04 Offset: 0x5A91A04 VA: 0x5A91A04
	public string <>iFixBaseProxy_get_MSG_ID_KEY() { }

	// RVA: 0x5A91A8C Offset: 0x5A91A8C VA: 0x5A91A8C
	public void <>iFixBaseProxy_ShouldObserveRecvedNtfs(bool P0) { }

	// RVA: 0x5A91AE8 Offset: 0x5A91AE8 VA: 0x5A91AE8
	public PlatformUtility.DeliveredNotification[] <>iFixBaseProxy_WillNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] P0) { }

	// RVA: 0x5A91B48 Offset: 0x5A91B48 VA: 0x5A91B48
	public void <>iFixBaseProxy_AfterNotifyRecvedNtfs(PlatformUtility.DeliveredNotification[] P0) { }

	// RVA: 0x5A91BA4 Offset: 0x5A91BA4 VA: 0x5A91BA4
	public void <>iFixBaseProxy_OnMsgRecved(Dictionary<string, string> P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13499
{

	// Fields
	public static readonly FirebaseManager.Messaging.FirebaseMessagingDelegate.RecvedNtfDelImpl.RecvedNtfDelImpl_iOS.<>c <>9; // 0x0
	public static Converter<PlatformUtility.DeliveredNotification, string> <>9__12_0; // 0x8
	public static Converter<PlatformUtility.DeliveredNotification, string> <>9__17_0; // 0x10

	// Methods

	// RVA: 0x5A91C00 Offset: 0x5A91C00 VA: 0x5A91C00
	private static void .cctor() { }

	// RVA: 0x5A91C64 Offset: 0x5A91C64 VA: 0x5A91C64
	public void .ctor() { }

	// RVA: 0x5A91C6C Offset: 0x5A91C6C VA: 0x5A91C6C
	internal string <_UpdateAckedRecvedNtfs>b__12_0(PlatformUtility.DeliveredNotification r) { }

	// RVA: 0x5A91CE0 Offset: 0x5A91CE0 VA: 0x5A91CE0
	internal string <AfterNotifyRecvedNtfs>b__17_0(PlatformUtility.DeliveredNotification ntf) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 13500
{

	// Fields
	public string[] ackedMsgIDs; // 0x10

	// Methods

	// RVA: 0x5A90EC8 Offset: 0x5A90EC8 VA: 0x5A90EC8
	public void .ctor() { }

	// RVA: 0x5A91D54 Offset: 0x5A91D54 VA: 0x5A91D54
	internal bool <_RemoveAckedRecvedNtfs>b__0(PlatformUtility.DeliveredNotification r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 13501
{

	// Fields
	public Dictionary<string, bool> original; // 0x10

	// Methods

	// RVA: 0x5A911D0 Offset: 0x5A911D0 VA: 0x5A911D0
	public void .ctor() { }

	// RVA: 0x5A91DF4 Offset: 0x5A91DF4 VA: 0x5A91DF4
	internal bool <_Append_RecvedNtfs_OnMsgRecved>b__0(PlatformUtility.DeliveredNotification ntf) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IRecvedNtfsObserver // TypeDefIndex: 13504
{

	// Methods

	//  Slot: 0
	public abstract void OnRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 13505
{

	// Fields
	public bool shouldClearNtfsAfterwards; // 0x10

	// Methods

	// RVA: 0x5A8E438 Offset: 0x5A8E438 VA: 0x5A8E438
	public void .ctor() { }

	// RVA: 0x5A91FEC Offset: 0x5A91FEC VA: 0x5A91FEC
	internal void <UpdateRecvedNtfs>b__0(PlatformUtility.DeliveredNotification[] notifications) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FirebaseMessagingAnonMsgDelegate : OpenedWithParamsDelegate // TypeDefIndex: 13507
{

	// Fields
	public const string NTF_TYPE_KEY = "NotifyType";
	public const string NTF_URL_KEY = "OpenedByUrl";
	private static Queue<Dictionary<string, string>> _PendingMessages; // 0x0

	// Methods

	// RVA: 0x5A8D2B4 Offset: 0x5A8D2B4 VA: 0x5A8D2B4
	public static void OnMessageReceived(bool isExplicit, IDictionary<string, string> parameters) { }

	// RVA: 0x5A92490 Offset: 0x5A92490 VA: 0x5A92490 Slot: 4
	public override PlatformUtility.OpenedWith OverrideOpenedWith(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x5A9284C Offset: 0x5A9284C VA: 0x5A9284C Slot: 6
	public override bool CanProcess(Dictionary<string, string> parameters) { }

	// RVA: 0x5A92970 Offset: 0x5A92970 VA: 0x5A92970 Slot: 7
	public override OpenedWithParamsDelegate.OpenedWithParams Process(Dictionary<string, string> parameters) { }

	// RVA: 0x5A92C4C Offset: 0x5A92C4C VA: 0x5A92C4C Slot: 5
	public override void Processed(OpenedWithParamsDelegate.OpenedWithParams openedWithParams) { }

	// RVA: 0x5A92E8C Offset: 0x5A92E8C VA: 0x5A92E8C
	public void .ctor() { }

	// RVA: 0x5A92E94 Offset: 0x5A92E94 VA: 0x5A92E94
	private static void .cctor() { }

	// RVA: 0x5A92F28 Offset: 0x5A92F28 VA: 0x5A92F28
	public PlatformUtility.OpenedWith <>iFixBaseProxy_OverrideOpenedWith(PlatformUtility.OpenedWith P0) { }

	// RVA: 0x5A92F30 Offset: 0x5A92F30 VA: 0x5A92F30
	public bool <>iFixBaseProxy_CanProcess(Dictionary<string, string> P0) { }

	// RVA: 0x5A92F38 Offset: 0x5A92F38 VA: 0x5A92F38
	public OpenedWithParamsDelegate.OpenedWithParams <>iFixBaseProxy_Process(Dictionary<string, string> P0) { }

	// RVA: 0x5A92F40 Offset: 0x5A92F40 VA: 0x5A92F40
	public void <>iFixBaseProxy_Processed(OpenedWithParamsDelegate.OpenedWithParams P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13508
{

	// Fields
	public static readonly FirebaseManager.Messaging.<>c <>9; // 0x0
	public static Action <>9__13_0; // 0x8
	public static Action<Task<string>> <>9__20_3; // 0x10
	public static Action<Task> <>9__20_2; // 0x18
	public static Action<Task<string>> <>9__20_1; // 0x20
	public static Action<Task> <>9__20_0; // 0x28
	public static Action<Task> <>9__21_0; // 0x30
	public static Action<Task<string>> <>9__22_0; // 0x38

	// Methods

	// RVA: 0x5A92F48 Offset: 0x5A92F48 VA: 0x5A92F48
	private static void .cctor() { }

	// RVA: 0x5A92FAC Offset: 0x5A92FAC VA: 0x5A92FAC
	public void .ctor() { }

	// RVA: 0x5A92FB4 Offset: 0x5A92FB4 VA: 0x5A92FB4
	internal void <_TriggerTokenCallbacks>b__13_0() { }

	// RVA: 0x5A93110 Offset: 0x5A93110 VA: 0x5A93110
	internal void <ForceUpdateToken>b__20_0(Task deleteTask) { }

	// RVA: 0x5A934C8 Offset: 0x5A934C8 VA: 0x5A934C8
	internal void <ForceUpdateToken>b__20_1(Task<string> getTask) { }

	// RVA: 0x5A939CC Offset: 0x5A939CC VA: 0x5A939CC
	internal void <ForceUpdateToken>b__20_2(Task _deleteTask) { }

	// RVA: 0x5A93D84 Offset: 0x5A93D84 VA: 0x5A93D84
	internal void <ForceUpdateToken>b__20_3(Task<string> _getTask) { }

	// RVA: 0x5A94148 Offset: 0x5A94148 VA: 0x5A94148
	internal void <DeleteToken>b__21_0(Task deleteTask) { }

	// RVA: 0x5A943B4 Offset: 0x5A943B4 VA: 0x5A943B4
	internal void <GetToken>b__22_0(Task<string> getTask) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0<T> // TypeDefIndex: 13509
{

	// Fields
	public string topic; // 0x0
	public Action<T, string, bool, string> callback; // 0x0
	public T t; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32F74 Offset: 0x7B32F74 VA: 0x7B32F74
	|-FirebaseManager.Messaging.<>c__DisplayClass25_0<object>..ctor
	|
	|-RVA: 0x7B333A4 Offset: 0x7B333A4 VA: 0x7B333A4
	|-FirebaseManager.Messaging.<>c__DisplayClass25_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SubscribeTopic>b__0(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32F7C Offset: 0x7B32F7C VA: 0x7B32F7C
	|-FirebaseManager.Messaging.<>c__DisplayClass25_0<object>.<SubscribeTopic>b__0
	|
	|-RVA: 0x7B333AC Offset: 0x7B333AC VA: 0x7B333AC
	|-FirebaseManager.Messaging.<>c__DisplayClass25_0<__Il2CppFullySharedGenericType>.<SubscribeTopic>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_1<T> // TypeDefIndex: 13510
{

	// Fields
	public bool isOK; // 0x0
	public string errorMessage; // 0x0
	public FirebaseManager.Messaging.<>c__DisplayClass25_0<T> CS$<>8__locals1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3382C Offset: 0x7B3382C VA: 0x7B3382C
	|-FirebaseManager.Messaging.<>c__DisplayClass25_1<object>..ctor
	|
	|-RVA: 0x7B338B4 Offset: 0x7B338B4 VA: 0x7B338B4
	|-FirebaseManager.Messaging.<>c__DisplayClass25_1<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SubscribeTopic>b__1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B33834 Offset: 0x7B33834 VA: 0x7B33834
	|-FirebaseManager.Messaging.<>c__DisplayClass25_1<object>.<SubscribeTopic>b__1
	|
	|-RVA: 0x7B338BC Offset: 0x7B338BC VA: 0x7B338BC
	|-FirebaseManager.Messaging.<>c__DisplayClass25_1<__Il2CppFullySharedGenericType>.<SubscribeTopic>b__1
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0<T> // TypeDefIndex: 13511
{

	// Fields
	public string topic; // 0x0
	public Action<T, string, bool, string> callback; // 0x0
	public T t; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B33ACC Offset: 0x7B33ACC VA: 0x7B33ACC
	|-FirebaseManager.Messaging.<>c__DisplayClass26_0<object>..ctor
	|
	|-RVA: 0x7B33EFC Offset: 0x7B33EFC VA: 0x7B33EFC
	|-FirebaseManager.Messaging.<>c__DisplayClass26_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <UnsubscribeTopic>b__0(Task task) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B33AD4 Offset: 0x7B33AD4 VA: 0x7B33AD4
	|-FirebaseManager.Messaging.<>c__DisplayClass26_0<object>.<UnsubscribeTopic>b__0
	|
	|-RVA: 0x7B33F04 Offset: 0x7B33F04 VA: 0x7B33F04
	|-FirebaseManager.Messaging.<>c__DisplayClass26_0<__Il2CppFullySharedGenericType>.<UnsubscribeTopic>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_1<T> // TypeDefIndex: 13512
{

	// Fields
	public bool isOK; // 0x0
	public string errorMessage; // 0x0
	public FirebaseManager.Messaging.<>c__DisplayClass26_0<T> CS$<>8__locals1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B34384 Offset: 0x7B34384 VA: 0x7B34384
	|-FirebaseManager.Messaging.<>c__DisplayClass26_1<object>..ctor
	|
	|-RVA: 0x7B3440C Offset: 0x7B3440C VA: 0x7B3440C
	|-FirebaseManager.Messaging.<>c__DisplayClass26_1<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <UnsubscribeTopic>b__1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3438C Offset: 0x7B3438C VA: 0x7B3438C
	|-FirebaseManager.Messaging.<>c__DisplayClass26_1<object>.<UnsubscribeTopic>b__1
	|
	|-RVA: 0x7B34414 Offset: 0x7B34414 VA: 0x7B34414
	|-FirebaseManager.Messaging.<>c__DisplayClass26_1<__Il2CppFullySharedGenericType>.<UnsubscribeTopic>b__1
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13514
{

	// Fields
	public static readonly FirebaseManager.<>c <>9; // 0x0
	public static Action <>9__22_2; // 0x8
	public static Action <>9__22_1; // 0x10
	public static Action<Task<DependencyStatus>> <>9__22_0; // 0x18

	// Methods

	// RVA: 0x5A94744 Offset: 0x5A94744 VA: 0x5A94744
	private static void .cctor() { }

	// RVA: 0x5A947A8 Offset: 0x5A947A8 VA: 0x5A947A8
	public void .ctor() { }

	// RVA: 0x5A947B0 Offset: 0x5A947B0 VA: 0x5A947B0
	internal void <Init>b__22_0(Task<DependencyStatus> task) { }

	// RVA: 0x5A94D28 Offset: 0x5A94D28 VA: 0x5A94D28
	internal void <Init>b__22_2() { }

	// RVA: 0x5A950AC Offset: 0x5A950AC VA: 0x5A950AC
	internal void <Init>b__22_1() { }
}
