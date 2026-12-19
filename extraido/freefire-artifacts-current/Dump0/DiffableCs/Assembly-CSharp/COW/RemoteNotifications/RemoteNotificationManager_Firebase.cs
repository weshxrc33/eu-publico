// Dll : Assembly-CSharp.dll
// Namespace: COW.RemoteNotifications
public class RemoteNotificationManager_Firebase : RemoteNotificationManager // TypeDefIndex: 32286
{

	// Fields
	public static readonly string FIREBASE_MESSAGING_NOTIFICATION_CHANNEL_ID; // 0x0
	private const string PLAYER_PREFS_KEY_USER_PROPERTIES_TEMPLATE = "RNM_FIREBASE_USER_PROPERTIES_{0}";
	private const string PLAYER_PREFS_KEY_USER_ID = "RNM_FIREBASE_USER_ID";
	private const string FIREBASE_USER_PROPERTY_NAME_TEMPLATE = "ff_{0}";
	private readonly Dictionary<int, RemoteNotificationManager_Firebase.UserPropertyInfo> USER_PROPERTIES; // 0x20
	private string _PendingUserId; // 0x28
	private Dictionary<int, string> _PendingUserProperties; // 0x30
	private RemoteNotificationManager_Firebase.RecvedNtfObserver _RecvedNtfObserver; // 0x38
	private const string PLAYER_PREFS_KEY_USER_PROPERTY_TOPIC_TEMPLATE = "RNM_FIREBASE_USER_PROPERTY_TOPIC_{0}";
	private const string FIREBASE_USER_PROPERTY_TOPIC_TEMPLATE = "ff1_{0}";
	private static readonly Dictionary<int, int[]> USER_PROPERTY_TOPICS; // 0x8
	private static readonly Dictionary<int, string> USER_PROPERTY_TOPIC_TEMPLATES; // 0x10

	// Properties
	public override string Token { get; }
	private static bool DisableCacheForFirebaseAnalytics { get; }
	private static bool DisableCacheForFirebaseMessaging { get; }
	private static bool UseAnalyticsUserProperties { get; }
	private static bool UseMessagingTopics { get; }

	// Methods

	// RVA: 0x55C6CA4 Offset: 0x55C6CA4 VA: 0x55C6CA4 Slot: 4
	public override string get_Token() { }

	// RVA: 0x55C4980 Offset: 0x55C4980 VA: 0x55C4980
	internal void .ctor() { }

	// RVA: 0x55C71FC Offset: 0x55C71FC VA: 0x55C71FC
	private void ShowDebugTips(string tips) { }

	// RVA: 0x55C7260 Offset: 0x55C7260 VA: 0x55C7260
	private void _OnInited() { }

	// RVA: 0x55C6D18 Offset: 0x55C6D18 VA: 0x55C6D18
	private static bool get_DisableCacheForFirebaseAnalytics() { }

	// RVA: 0x55C7B24 Offset: 0x55C7B24 VA: 0x55C7B24
	private static bool get_DisableCacheForFirebaseMessaging() { }

	// RVA: 0x55C7C28 Offset: 0x55C7C28 VA: 0x55C7C28
	private static bool get_UseAnalyticsUserProperties() { }

	// RVA: 0x55C7D40 Offset: 0x55C7D40 VA: 0x55C7D40
	private static bool get_UseMessagingTopics() { }

	// RVA: 0x55C7E58 Offset: 0x55C7E58 VA: 0x55C7E58
	private string FormatFirebaseUserPropertyName(string key) { }

	// RVA: 0x55C7F0C Offset: 0x55C7F0C VA: 0x55C7F0C
	private string FormatUserPropertyPlayerPrefsKey(string key) { }

	// RVA: 0x55C7FC0 Offset: 0x55C7FC0 VA: 0x55C7FC0
	private void LogUserInfo(string method) { }

	// RVA: 0x55C757C Offset: 0x55C757C VA: 0x55C757C
	private void _UpdateUserId(string userId) { }

	// RVA: 0x55C86E8 Offset: 0x55C86E8 VA: 0x55C86E8
	private void UpdateUserId(bool force = false) { }

	// RVA: 0x55C8964 Offset: 0x55C8964 VA: 0x55C8964
	private void ClearUserId() { }

	// RVA: 0x55C8A84 Offset: 0x55C8A84 VA: 0x55C8A84
	private void _UpdateUserProperty(RemoteNotificationManager_Firebase.UserProperty userProperty, string value) { }

	// RVA: 0x55C6E1C Offset: 0x55C6E1C VA: 0x55C6E1C
	private void UpdateUserProperty(RemoteNotificationManager_Firebase.UserProperty userProperty, bool force = false) { }

	// RVA: 0x55C90F0 Offset: 0x55C90F0 VA: 0x55C90F0
	private void ClearUserProperty(RemoteNotificationManager_Firebase.UserProperty userProperty) { }

	// RVA: 0x55C9294 Offset: 0x55C9294 VA: 0x55C9294 Slot: 6
	public override void AfterLoginSDK() { }

	// RVA: 0x55C932C Offset: 0x55C932C VA: 0x55C932C Slot: 7
	public override void BeforeLoginServer() { }

	// RVA: 0x55C9388 Offset: 0x55C9388 VA: 0x55C9388 Slot: 26
	public override void CheckAndLogRecvedNtfs(bool shouldClearNtfs, out bool willClearNtfs) { }

	// RVA: 0x55C978C Offset: 0x55C978C VA: 0x55C978C Slot: 8
	public override void AfterLoginServer() { }

	// RVA: 0x55C98E4 Offset: 0x55C98E4 VA: 0x55C98E4
	private void EnsureToken() { }

	// RVA: 0x55C9D8C Offset: 0x55C9D8C VA: 0x55C9D8C
	private void BeforeTokenOperation(FcmTokenMgr.TokenOperation tokenOp) { }

	// RVA: 0x55C9F54 Offset: 0x55C9F54 VA: 0x55C9F54
	private void AfterTokenOperation(FcmTokenMgr.TokenOperation tokenOp) { }

	// RVA: 0x55CA11C Offset: 0x55CA11C VA: 0x55CA11C
	private void OnTokenReceived(string token, bool changed) { }

	// RVA: 0x55CA818 Offset: 0x55CA818 VA: 0x55CA818 Slot: 9
	public override void BeforeLogoutServer() { }

	// RVA: 0x55CA894 Offset: 0x55CA894 VA: 0x55CA894 Slot: 10
	public override void AfterLogoutServer() { }

	// RVA: 0x55CA92C Offset: 0x55CA92C VA: 0x55CA92C Slot: 12
	public override void AfterLogoutSDK() { }

	// RVA: 0x55CA9C0 Offset: 0x55CA9C0 VA: 0x55CA9C0 Slot: 14
	public override void AfterChangeLanguage() { }

	// RVA: 0x55CAA5C Offset: 0x55CAA5C VA: 0x55CAA5C Slot: 18
	public override void AfterChangeClanID() { }

	// RVA: 0x55CAB04 Offset: 0x55CAB04 VA: 0x55CAB04 Slot: 19
	public override void AfterChangeElitePassBadgeNumber() { }

	// RVA: 0x55CABA0 Offset: 0x55CABA0 VA: 0x55CABA0 Slot: 16
	public override void AfterChangeFirstTimePaid() { }

	// RVA: 0x55CAC48 Offset: 0x55CAC48 VA: 0x55CAC48 Slot: 21
	public override void AfterChangePlayerLevel() { }

	// RVA: 0x55CACE4 Offset: 0x55CACE4 VA: 0x55CACE4 Slot: 22
	public override void BeforeChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55CAD40 Offset: 0x55CAD40 VA: 0x55CAD40 Slot: 23
	public override void AfterChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55CADDC Offset: 0x55CADDC VA: 0x55CADDC Slot: 24
	public override void OnEnterGame() { }

	// RVA: 0x55CAEE0 Offset: 0x55CAEE0 VA: 0x55CAEE0 Slot: 25
	public override void OnLeaveGame() { }

	// RVA: 0x55C85B8 Offset: 0x55C85B8 VA: 0x55C85B8
	private string FormatTopicPlayerPrefsKey(RemoteNotificationManager_Firebase.UserPropertyTopic topic) { }

	// RVA: 0x55CAFE4 Offset: 0x55CAFE4 VA: 0x55CAFE4
	private string UserPropertyTopicValue(RemoteNotificationManager_Firebase.UserPropertyTopic topic) { }

	// RVA: 0x55CA1D4 Offset: 0x55CA1D4 VA: 0x55CA1D4
	private bool PerhapsClearTopicCache() { }

	// RVA: 0x55CA42C Offset: 0x55CA42C VA: 0x55CA42C
	private bool PerhapsResubscribeUserPropertyTopics() { }

	// RVA: 0x55C9A54 Offset: 0x55C9A54 VA: 0x55C9A54
	private void UpdateUserPropertyTopic(RemoteNotificationManager_Firebase.UserPropertyTopic topic) { }

	// RVA: 0x55CB270 Offset: 0x55CB270 VA: 0x55CB270
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x55CB648 Offset: 0x55CB648 VA: 0x55CB648
	private void <_OnInited>b__5_0() { }

	[CompilerGenerated]
	// RVA: 0x55CB7C4 Offset: 0x55CB7C4 VA: 0x55CB7C4
	private void <_OnInited>b__5_1() { }

	[CompilerGenerated]
	// RVA: 0x55CB818 Offset: 0x55CB818 VA: 0x55CB818
	private string <UserPropertyTopicValue>b__59_0(int p) { }

	// RVA: 0x55CB898 Offset: 0x55CB898 VA: 0x55CB898
	public string <>iFixBaseProxy_get_Token() { }

	// RVA: 0x55CB8A0 Offset: 0x55CB8A0 VA: 0x55CB8A0
	public void <>iFixBaseProxy_AfterLoginSDK() { }

	// RVA: 0x55CB8FC Offset: 0x55CB8FC VA: 0x55CB8FC
	public void <>iFixBaseProxy_BeforeLoginServer() { }

	// RVA: 0x55CB958 Offset: 0x55CB958 VA: 0x55CB958
	public void <>iFixBaseProxy_CheckAndLogRecvedNtfs(bool P0, out bool P1) { }

	// RVA: 0x55CB9CC Offset: 0x55CB9CC VA: 0x55CB9CC
	public void <>iFixBaseProxy_AfterLoginServer() { }

	// RVA: 0x55CBA20 Offset: 0x55CBA20 VA: 0x55CBA20
	public void <>iFixBaseProxy_BeforeLogoutServer() { }

	// RVA: 0x55CBA74 Offset: 0x55CBA74 VA: 0x55CBA74
	public void <>iFixBaseProxy_AfterLogoutServer() { }

	// RVA: 0x55CBAC8 Offset: 0x55CBAC8 VA: 0x55CBAC8
	public void <>iFixBaseProxy_AfterLogoutSDK() { }

	// RVA: 0x55CBB1C Offset: 0x55CBB1C VA: 0x55CBB1C
	public void <>iFixBaseProxy_AfterChangeLanguage() { }

	// RVA: 0x55CBB70 Offset: 0x55CBB70 VA: 0x55CBB70
	public void <>iFixBaseProxy_AfterChangeClanID() { }

	// RVA: 0x55CBBC4 Offset: 0x55CBBC4 VA: 0x55CBBC4
	public void <>iFixBaseProxy_AfterChangeElitePassBadgeNumber() { }

	// RVA: 0x55CBC20 Offset: 0x55CBC20 VA: 0x55CBC20
	public void <>iFixBaseProxy_AfterChangeFirstTimePaid() { }

	// RVA: 0x55CBC74 Offset: 0x55CBC74 VA: 0x55CBC74
	public void <>iFixBaseProxy_AfterChangePlayerLevel() { }

	// RVA: 0x55CBCC8 Offset: 0x55CBCC8 VA: 0x55CBCC8
	public void <>iFixBaseProxy_BeforeChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55CBD1C Offset: 0x55CBD1C VA: 0x55CBD1C
	public void <>iFixBaseProxy_AfterChangeGamesPlayedInRankedMatch() { }

	// RVA: 0x55CBD70 Offset: 0x55CBD70 VA: 0x55CBD70
	public void <>iFixBaseProxy_OnEnterGame() { }

	// RVA: 0x55CBDC4 Offset: 0x55CBDC4 VA: 0x55CBDC4
	public void <>iFixBaseProxy_OnLeaveGame() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UserProperty // TypeDefIndex: 32281
{

	// Fields
	public int value__; // 0x0
	public const RemoteNotificationManager_Firebase.UserProperty Environment = 0;
	public const RemoteNotificationManager_Firebase.UserProperty Region = 1;
	public const RemoteNotificationManager_Firebase.UserProperty Language = 2;
	public const RemoteNotificationManager_Firebase.UserProperty LastActiveServerTime = 3;
	public const RemoteNotificationManager_Firebase.UserProperty PlayerLevel = 4;
	public const RemoteNotificationManager_Firebase.UserProperty IsPaid = 5;
	public const RemoteNotificationManager_Firebase.UserProperty ElitePassBadgeNumber = 6;
	public const RemoteNotificationManager_Firebase.UserProperty ClanID = 7;
	public const RemoteNotificationManager_Firebase.UserProperty InClan = 8;
	public const RemoteNotificationManager_Firebase.UserProperty TimeZoneOffsetHours = 9;
	public const RemoteNotificationManager_Firebase.UserProperty TimeZoneStandardName = 10;
	public const RemoteNotificationManager_Firebase.UserProperty GamesPlayed_RankedMatch = 11;
	public const RemoteNotificationManager_Firebase.UserProperty Variant = 12;
	public const RemoteNotificationManager_Firebase.UserProperty Store = 13;
	public const RemoteNotificationManager_Firebase.UserProperty ReleaseVersion = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UserPropertyInfo // TypeDefIndex: 32282
{

	// Fields
	public string Key; // 0x10
	public Func<string> Value; // 0x18

	// Methods

	// RVA: 0x55C6D10 Offset: 0x55C6D10 VA: 0x55C6D10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecvedNtfObserver : FirebaseManager.Messaging.FirebaseMessagingDelegate.IRecvedNtfsObserver // TypeDefIndex: 32283
{

	// Methods

	// RVA: 0x55CBE18 Offset: 0x55CBE18 VA: 0x55CBE18 Slot: 4
	public void OnRecvedNtfs(PlatformUtility.DeliveredNotification[] notifications) { }

	// RVA: 0x55C9784 Offset: 0x55C9784 VA: 0x55C9784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum UserPropertyTopic // TypeDefIndex: 32284
{

	// Fields
	public int value__; // 0x0
	public const RemoteNotificationManager_Firebase.UserPropertyTopic Basic_EnvReg = 0;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic Basic_VarEnvReg = 1;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic Basic_EnvRegLang = 2;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic Basic = 3;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic IsPaid = 4;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic InClan = 5;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic Store = 6;
	public const RemoteNotificationManager_Firebase.UserPropertyTopic ReleaseVersion = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32285
{

	// Fields
	public static readonly RemoteNotificationManager_Firebase.<>c <>9; // 0x0
	public static Func<string> <>9__3_0; // 0x8
	public static Func<string> <>9__3_1; // 0x10
	public static Func<string> <>9__3_2; // 0x18
	public static Func<string> <>9__3_3; // 0x20
	public static Func<string> <>9__3_4; // 0x28
	public static Func<string> <>9__3_5; // 0x30
	public static Func<string> <>9__3_6; // 0x38
	public static Func<string> <>9__3_7; // 0x40
	public static Func<string> <>9__3_8; // 0x48
	public static Func<string> <>9__3_9; // 0x50
	public static Func<string> <>9__3_10; // 0x58
	public static Func<string> <>9__3_11; // 0x60
	public static Func<string> <>9__3_12; // 0x68
	public static Func<string> <>9__3_13; // 0x70
	public static Func<string> <>9__3_14; // 0x78

	// Methods

	// RVA: 0x55CC408 Offset: 0x55CC408 VA: 0x55CC408
	private static void .cctor() { }

	// RVA: 0x55CC46C Offset: 0x55CC46C VA: 0x55CC46C
	public void .ctor() { }

	// RVA: 0x55CC474 Offset: 0x55CC474 VA: 0x55CC474
	internal string <.ctor>b__3_0() { }

	// RVA: 0x55CC568 Offset: 0x55CC568 VA: 0x55CC568
	internal string <.ctor>b__3_1() { }

	// RVA: 0x55CC5E4 Offset: 0x55CC5E4 VA: 0x55CC5E4
	internal string <.ctor>b__3_2() { }

	// RVA: 0x55CC6B8 Offset: 0x55CC6B8 VA: 0x55CC6B8
	internal string <.ctor>b__3_3() { }

	// RVA: 0x55CC728 Offset: 0x55CC728 VA: 0x55CC728
	internal string <.ctor>b__3_4() { }

	// RVA: 0x55CC7B8 Offset: 0x55CC7B8 VA: 0x55CC7B8
	internal string <.ctor>b__3_5() { }

	// RVA: 0x55CC87C Offset: 0x55CC87C VA: 0x55CC87C
	internal string <.ctor>b__3_6() { }

	// RVA: 0x55CC90C Offset: 0x55CC90C VA: 0x55CC90C
	internal string <.ctor>b__3_7() { }

	// RVA: 0x55CC998 Offset: 0x55CC998 VA: 0x55CC998
	internal string <.ctor>b__3_8() { }

	// RVA: 0x55CCA5C Offset: 0x55CCA5C VA: 0x55CCA5C
	internal string <.ctor>b__3_9() { }

	// RVA: 0x55CCB60 Offset: 0x55CCB60 VA: 0x55CCB60
	internal string <.ctor>b__3_10() { }

	// RVA: 0x55CCBA4 Offset: 0x55CCBA4 VA: 0x55CCBA4
	internal string <.ctor>b__3_11() { }

	// RVA: 0x55CCC50 Offset: 0x55CCC50 VA: 0x55CCC50
	internal string <.ctor>b__3_12() { }

	// RVA: 0x55CCD10 Offset: 0x55CCD10 VA: 0x55CCD10
	internal string <.ctor>b__3_13() { }

	// RVA: 0x55CCD54 Offset: 0x55CCD54 VA: 0x55CCD54
	internal string <.ctor>b__3_14() { }
}
