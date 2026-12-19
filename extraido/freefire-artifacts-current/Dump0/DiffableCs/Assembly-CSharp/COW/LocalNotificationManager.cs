// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class LocalNotificationManager // TypeDefIndex: 14379
{

	// Fields
	private static readonly DateTime APOCH_UTC; // 0x0
	public static readonly int MSPerDay; // 0x8
	private const string PLAYER_PREFS_KEY_STATS_RECORD = "LocalNotifyStatsRecord";
	private static bool _ShouldSendStatsEventLog; // 0xC
	public const string DEFAULT_CHANNEL_ID = "FF_DEFAULT_CHANNEL_ID";
	public const string UGC_CHANNEL_ID = "UGC";
	public const string DEFAULT_CHANNEL_NAME = "T_48_HQ_NOTICE";
	public const string DEFAULT_CHANNEL_DESC = "T_48_HQ_NOTICE_DESC";
	private static readonly Dictionary<string, LocalNotificationManager.NotifyChannel> _NotifyChannels; // 0x10
	private const bool DEFAULT_NOTIFY = true;
	private static readonly Dictionary<int, LocalNotificationManager.NotifyConfiguration> _NotifyConfigurations; // 0x18
	private static readonly Dictionary<int, LocalNotificationManager.NotifyInfo> _NotifyInfos; // 0x20
	private static readonly int[] _AuthorizationPermissions; // 0x28
	private static LocalNotificationManager.AuthroizationPhase _AuthorizationPhase; // 0x30
	private static PlatformUtility.LocalNotificationAuthorizationStatus _AuthorizationStatus; // 0x34
	private static Queue<LocalNotificationManager._Task> _PendingTasks; // 0x38
	private static LocalNotificationManager._Task _ExecutingTask; // 0x40
	private static readonly char[] DISABLE_BY_REGION_SEPARATORS; // 0x48

	// Properties
	public static long CurrentUTCTimeStampMS { get; }
	private static long SendStatsEventLogInterval { get; }
	private static LocalNotificationManager.StatsRecord LastSentStatsRecord { get; set; }

	// Methods

	// RVA: 0x15BB1FC Offset: 0x15BB1FC VA: 0x15BB1FC
	public static long get_CurrentUTCTimeStampMS() { }

	// RVA: 0x15BB408 Offset: 0x15BB408 VA: 0x15BB408
	public static void Init() { }

	// RVA: 0x15BB704 Offset: 0x15BB704 VA: 0x15BB704
	public static void AfterLoginServer() { }

	// RVA: 0x15BB79C Offset: 0x15BB79C VA: 0x15BB79C
	private static void LogDelayRecords() { }

	// RVA: 0x15BBC7C Offset: 0x15BBC7C VA: 0x15BBC7C
	private static void SetupTimeout() { }

	// RVA: 0x15BC1A8 Offset: 0x15BC1A8 VA: 0x15BC1A8
	private static long get_SendStatsEventLogInterval() { }

	// RVA: 0x15BC2C0 Offset: 0x15BC2C0 VA: 0x15BC2C0
	private static LocalNotificationManager.StatsRecord get_LastSentStatsRecord() { }

	// RVA: 0x15BC82C Offset: 0x15BC82C VA: 0x15BC82C
	private static void set_LastSentStatsRecord(LocalNotificationManager.StatsRecord value) { }

	// RVA: 0x15BCC88 Offset: 0x15BCC88 VA: 0x15BCC88
	public static void CheckSendStatsEventLog() { }

	// RVA: 0x15BD464 Offset: 0x15BD464 VA: 0x15BD464
	private static string IntToNotifyType(int notifyType) { }

	// RVA: 0x15BCE38 Offset: 0x15BCE38 VA: 0x15BCE38
	private static void _SendStatsEventLog(PlatformUtility.LocalNotificationAuthorizationStatus status) { }

	// RVA: 0x15BD5A8 Offset: 0x15BD5A8 VA: 0x15BD5A8
	private static void Log(string log) { }

	// RVA: 0x15BD650 Offset: 0x15BD650 VA: 0x15BD650
	private static void LogError(string log) { }

	// RVA: 0x15BD6F8 Offset: 0x15BD6F8 VA: 0x15BD6F8
	public static TimeSpan UTC_To_Local() { }

	// RVA: 0x15BB2D8 Offset: 0x15BB2D8 VA: 0x15BB2D8
	private static long TimeStampMS(DateTime dateTime) { }

	// RVA: 0x15BD7DC Offset: 0x15BD7DC VA: 0x15BD7DC
	public static long NextTimeStampMS_Local(long notifyTimeOfDay_Local_MS) { }

	// RVA: 0x15BD9F0 Offset: 0x15BD9F0 VA: 0x15BD9F0
	public static long NextTimeStampMS_UTC(long notifyTimeOfDay_UTC_MS) { }

	// RVA: 0x15BDCD4 Offset: 0x15BDCD4 VA: 0x15BDCD4
	private static bool IsMultiTask(LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x15BDD38 Offset: 0x15BDD38 VA: 0x15BDD38
	public static string GetPrefKey(LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x15BDE00 Offset: 0x15BDE00 VA: 0x15BDE00
	public static bool IsSupported() { }

	// RVA: 0x15BDE98 Offset: 0x15BDE98 VA: 0x15BDE98
	public static LocalNotificationManager.NotifyInfo GetNotifyInfo(LocalNotificationManager.NotifyType type) { }

	// RVA: 0x15BDFA4 Offset: 0x15BDFA4 VA: 0x15BDFA4
	public static void SetNotifyInfo(LocalNotificationManager.NotifyType type, LocalNotificationManager.NotifyInfo info) { }

	// RVA: 0x15BE074 Offset: 0x15BE074 VA: 0x15BE074
	private static LocalNotificationManager.NotifyData GetNotifyData(LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x15BE3F0 Offset: 0x15BE3F0 VA: 0x15BE3F0
	private static void SetNotifyData(LocalNotificationManager.NotifyType notifyType, LocalNotificationManager.NotifyData notifyData) { }

	// RVA: 0x15BE520 Offset: 0x15BE520 VA: 0x15BE520
	public static void ScheduleDailyWithLocalTimeOfDay(LocalNotificationManager.NotifyType notifyType, int hour, int minute, int second, int times, int firstDay = 0) { }

	// RVA: 0x15BE8A8 Offset: 0x15BE8A8 VA: 0x15BE8A8
	public static void ScheduleDailyWithLocalTimeOfDay_MS(LocalNotificationManager.NotifyType notifyType, long timeOfDayMS, int times, int firstDay = 0) { }

	// RVA: 0x15BD980 Offset: 0x15BD980 VA: 0x15BD980
	public static long PositiveRemainder(long a, long b) { }

	// RVA: 0x15BF13C Offset: 0x15BF13C VA: 0x15BF13C
	public static bool GetShouldNotify(LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x15BF1D8 Offset: 0x15BF1D8 VA: 0x15BF1D8
	public static void SetShouldNotify(LocalNotificationManager.NotifyType notifyType, bool shouldNotify) { }

	// RVA: 0x15BF290 Offset: 0x15BF290 VA: 0x15BF290
	private static void _AddToPendingTasks(LocalNotificationManager._Task task) { }

	// RVA: 0x15BF5D0 Offset: 0x15BF5D0 VA: 0x15BF5D0
	private static void _ProcessPendingTasks() { }

	// RVA: 0x15C1568 Offset: 0x15C1568 VA: 0x15C1568
	private static void _AuthorizeAndExecute() { }

	// RVA: 0x15C18D4 Offset: 0x15C18D4 VA: 0x15C18D4
	public static bool IsAuthorizationDenied() { }

	// RVA: 0x15C19AC Offset: 0x15C19AC VA: 0x15C19AC
	public static void ScheduleMultiTask(LocalNotificationManager.NotifyType notifyType, string channel, long time_utc_ms, int times, int interval_ms, string title, string content, string deeplink, Action<bool, string> callback) { }

	// RVA: 0x15C24B8 Offset: 0x15C24B8 VA: 0x15C24B8
	public static void UnscheduleMultiTask(LocalNotificationManager.NotifyType notifyType, string guid, Action<bool, string> callback) { }

	// RVA: 0x15BEB8C Offset: 0x15BEB8C VA: 0x15BEB8C
	public static void Schedule(LocalNotificationManager.NotifyType notifyType, long time_ms, int times, int interval_ms, bool isUTC = true, string overrideTitle = "", string overrideContent = "") { }

	// RVA: 0x15C1FC8 Offset: 0x15C1FC8 VA: 0x15C1FC8
	private static bool _DisabledByRegion(LocalNotificationManager.NotifyType notifyType) { }

	[IDTag(0)]
	// RVA: 0x15C031C Offset: 0x15C031C VA: 0x15C031C
	private static void _Schedule(LocalNotificationManager._Task task) { }

	[IDTag(1)]
	// RVA: 0x15C0EC4 Offset: 0x15C0EC4 VA: 0x15C0EC4
	private static void _Schedule(LocalNotificationManager.NotifyType notifyType, long time_ms, int times, int interval_ms, string overrideTitle = "", string overrideContent = "") { }

	// RVA: 0x15C2D34 Offset: 0x15C2D34 VA: 0x15C2D34
	private static void _Scheduled() { }

	// RVA: 0x15C28BC Offset: 0x15C28BC VA: 0x15C28BC
	public static void Unschedule(LocalNotificationManager.NotifyType notifyType) { }

	[IDTag(0)]
	// RVA: 0x15BFCAC Offset: 0x15BFCAC VA: 0x15BFCAC
	private static void _Unschedule(LocalNotificationManager._Task task) { }

	[IDTag(1)]
	// RVA: 0x15C00B8 Offset: 0x15C00B8 VA: 0x15C00B8
	private static void _Unschedule(LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x15C2F60 Offset: 0x15C2F60 VA: 0x15C2F60
	private static void _Unscheduled() { }

	// RVA: 0x15BB550 Offset: 0x15BB550 VA: 0x15BB550
	public static void UnscheduleAll() { }

	// RVA: 0x15BFBD0 Offset: 0x15BFBD0 VA: 0x15BFBD0
	private static void _UnscheduleAll() { }

	// RVA: 0x15C3178 Offset: 0x15C3178 VA: 0x15C3178
	public static void LocalNotifyPlayTest() { }

	// RVA: 0x15C31B8 Offset: 0x15C31B8 VA: 0x15C31B8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StatsRecord // TypeDefIndex: 14365
{

	// Fields
	public ulong LastSend; // 0x10
	public bool Enabled; // 0x18
	public Dictionary<string, bool> Channels; // 0x20

	// Methods

	// RVA: 0x15BC8F4 Offset: 0x15BC8F4 VA: 0x15BC8F4
	public static string ToJSON(LocalNotificationManager.StatsRecord value) { }

	// RVA: 0x15BC36C Offset: 0x15BC36C VA: 0x15BC36C
	public static LocalNotificationManager.StatsRecord FromJSON(string str) { }

	// RVA: 0x15BD5A0 Offset: 0x15BD5A0 VA: 0x15BD5A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NotifyType // TypeDefIndex: 14366
{

	// Fields
	public int value__; // 0x0
	public const LocalNotificationManager.NotifyType RebateCardRedeeming = 1;
	public const LocalNotificationManager.NotifyType IAPBundleCountdown = 2;
	public const LocalNotificationManager.NotifyType FreeGachaCooldown_0 = 10;
	public const LocalNotificationManager.NotifyType FreeGachaCooldown_1 = 11;
	public const LocalNotificationManager.NotifyType FreeGachaCooldown_2 = 12;
	public const LocalNotificationManager.NotifyType FreeGachaCooldown_Max = 13;
	public const LocalNotificationManager.NotifyType Retention_0 = 20;
	public const LocalNotificationManager.NotifyType Retention_1 = 21;
	public const LocalNotificationManager.NotifyType Retention_2 = 22;
	public const LocalNotificationManager.NotifyType Retention_3 = 23;
	public const LocalNotificationManager.NotifyType Retention_4 = 24;
	public const LocalNotificationManager.NotifyType Retention_Max = 25;
	public const LocalNotificationManager.NotifyType Veteran_Activate = 30;
	public const LocalNotificationManager.NotifyType Veteran_Reminder = 31;
	public const LocalNotificationManager.NotifyType NewPlayerActivity = 32;
	public const LocalNotificationManager.NotifyType BooyahDayActivity = 33;
	public const LocalNotificationManager.NotifyType WebView = 34;
	public const LocalNotificationManager.NotifyType LiveTvEsport = 35;
	public const LocalNotificationManager.NotifyType EsportsAnnouncement = 36;
	public const LocalNotificationManager.NotifyType ActivityStart_0 = 40;
	public const LocalNotificationManager.NotifyType ActivityStart_1 = 41;
	public const LocalNotificationManager.NotifyType ActivityStart_2 = 42;
	public const LocalNotificationManager.NotifyType ActivityStart_3 = 43;
	public const LocalNotificationManager.NotifyType ActivityStart_4 = 44;
	public const LocalNotificationManager.NotifyType ActivityStart_5 = 45;
	public const LocalNotificationManager.NotifyType ActivityStart_6 = 46;
	public const LocalNotificationManager.NotifyType ActivityStart_7 = 47;
	public const LocalNotificationManager.NotifyType ActivityStart_MAX = 48;
	public const LocalNotificationManager.NotifyType BackGroundDownloadEnd = 50;
	public const LocalNotificationManager.NotifyType BackGroundDownloadStart = 51;
	public const LocalNotificationManager.NotifyType BackGroundDonwloadFailed = 52;
	public const LocalNotificationManager.NotifyType ClanWarNotify = 53;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_0 = 60;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_1 = 61;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_2 = 62;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_3 = 63;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_4 = 64;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_5 = 65;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_6 = 66;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_7 = 67;
	public const LocalNotificationManager.NotifyType ActivityTemplateStart_MAX = 68;
	public const LocalNotificationManager.NotifyType NB2_Collect1 = 70;
	public const LocalNotificationManager.NotifyType NB2_Collect2 = 71;
	public const LocalNotificationManager.NotifyType NB2_Collect3 = 72;
	public const LocalNotificationManager.NotifyType NB2_Collect4 = 73;
	public const LocalNotificationManager.NotifyType NB2_Collect5 = 74;
	public const LocalNotificationManager.NotifyType NB2_Collect6 = 75;
	public const LocalNotificationManager.NotifyType NewbieRetention_Day2 = 80;
	public const LocalNotificationManager.NotifyType NewbieRetention_Day3 = 81;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect1 = 91;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect2 = 92;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect3 = 93;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect4 = 94;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect5 = 95;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect6 = 96;
	public const LocalNotificationManager.NotifyType NB2RESYS_Collect7 = 97;
	public const LocalNotificationManager.NotifyType ClanWarNotify_0 = 100;
	public const LocalNotificationManager.NotifyType ClanWarNotify_1 = 101;
	public const LocalNotificationManager.NotifyType ClanWarNotify_2 = 102;
	public const LocalNotificationManager.NotifyType ClanWarNotify_3 = 103;
	public const LocalNotificationManager.NotifyType ClanWarNotify_4 = 104;
	public const LocalNotificationManager.NotifyType ClanWarNotify_5 = 105;
	public const LocalNotificationManager.NotifyType ClanWarNotify_6 = 106;
	public const LocalNotificationManager.NotifyType ClanWarNotify_7 = 107;
	public const LocalNotificationManager.NotifyType ClanWarNotify_8 = 108;
	public const LocalNotificationManager.NotifyType ClanWarNotify_9 = 109;
	public const LocalNotificationManager.NotifyType ClanWarNotify_10 = 110;
	public const LocalNotificationManager.NotifyType ClanWarNotify_11 = 111;
	public const LocalNotificationManager.NotifyType ClanWarNotify_12 = 112;
	public const LocalNotificationManager.NotifyType ClanWarNotify_13 = 113;
	public const LocalNotificationManager.NotifyType ClanWarNotify_14 = 114;
	public const LocalNotificationManager.NotifyType ClanWarNotify_15 = 115;
	public const LocalNotificationManager.NotifyType ClanWarNotify_Max = 116;
	public const LocalNotificationManager.NotifyType SparkPet_Dormant = 117;
	public const LocalNotificationManager.NotifyType SparkPet_Extinguished = 118;
	public const LocalNotificationManager.NotifyType UGC = 119;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyInfo // TypeDefIndex: 14368
{

	// Fields
	public string ChannelId; // 0x10
	public string LocKey_ChannelName; // 0x18
	public string LocKey_ChannelDescription; // 0x20
	public Func<string> Title; // 0x28
	public Func<string> Content; // 0x30
	public PlatformUtility.LocalNotificationImportance ChannelImportance; // 0x38
	public Func<int> MaxRandomDelay_MS; // 0x40
	public LocalNotificationManager.NotifyInfo.ReturnUrl Url; // 0x48
	public Func<string> DisableRegions; // 0x50

	// Methods

	// RVA: 0x15C5388 Offset: 0x15C5388 VA: 0x15C5388
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ReturnUrl : MulticastDelegate // TypeDefIndex: 14367
{

	// Methods

	// RVA: 0x15C5390 Offset: 0x15C5390 VA: 0x15C5390
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x15C5780 Offset: 0x15C5780 VA: 0x15C5780 Slot: 13
	public virtual string Invoke(object[] parameters);

	// RVA: 0x15C5794 Offset: 0x15C5794 VA: 0x15C5794 Slot: 14
	public virtual IAsyncResult BeginInvoke(object[] parameters, AsyncCallback callback, object object);

	// RVA: 0x15C57E4 Offset: 0x15C57E4 VA: 0x15C57E4 Slot: 15
	public virtual string EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NotifyChannel // TypeDefIndex: 14369
{

	// Fields
	public string NameKey; // 0x10
	public string DescKey; // 0x18
	public PlatformUtility.LocalNotificationImportance Importance; // 0x20

	// Methods

	// RVA: 0x15C5370 Offset: 0x15C5370 VA: 0x15C5370
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyConfiguration // TypeDefIndex: 14370
{

	// Fields
	public bool DefaultNotify; // 0x10

	// Methods

	// RVA: 0x15C5378 Offset: 0x15C5378 VA: 0x15C5378
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class NotifyData // TypeDefIndex: 14371
{

	// Fields
	public bool DoNotify; // 0x10

	// Methods

	// RVA: 0x15BE3E8 Offset: 0x15BE3E8 VA: 0x15BE3E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Action // TypeDefIndex: 14372
{

	// Fields
	public int value__; // 0x0
	public const LocalNotificationManager.Action UnscheduleAll = 0;
	public const LocalNotificationManager.Action Unschedule = 1;
	public const LocalNotificationManager.Action Schedule = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class _Task // TypeDefIndex: 14373
{

	// Fields
	public LocalNotificationManager.Action Action; // 0x10
	public LocalNotificationManager.NotifyType Type; // 0x14
	public long TimeMS; // 0x18
	public int Times; // 0x20
	public int IntervalMS; // 0x24
	public string Title; // 0x28
	public string Content; // 0x30
	public string DeepLink; // 0x38
	public string Channel; // 0x40
	public string GUID; // 0x48
	public Action<bool, string> Callback; // 0x50

	// Methods

	// RVA: 0x15C57F0 Offset: 0x15C57F0 VA: 0x15C57F0
	private void .ctor() { }

	// RVA: 0x15C2B94 Offset: 0x15C2B94 VA: 0x15C2B94
	public static LocalNotificationManager._Task Schedule(LocalNotificationManager.NotifyType type, long time_ms, int times, int interval_ms, string title = "", string content = "", string deeplink = "") { }

	// RVA: 0x15C2E54 Offset: 0x15C2E54 VA: 0x15C2E54
	public static LocalNotificationManager._Task Unschedule(LocalNotificationManager.NotifyType type) { }

	// RVA: 0x15C22E8 Offset: 0x15C22E8 VA: 0x15C22E8
	public static LocalNotificationManager._Task ScheduleWithCallback(LocalNotificationManager.NotifyType type, long time_utc_ms, int times, int interval_ms, string title, string content, string deeplink, string channel, Action<bool, string> callback) { }

	// RVA: 0x15C277C Offset: 0x15C277C VA: 0x15C277C
	public static LocalNotificationManager._Task UnscheduleWithCallback(LocalNotificationManager.NotifyType type, string guid, Action<bool, string> callback) { }

	// RVA: 0x15C3080 Offset: 0x15C3080 VA: 0x15C3080
	public static LocalNotificationManager._Task UnscheduleAll() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AuthroizationPhase // TypeDefIndex: 14374
{

	// Fields
	public int value__; // 0x0
	public const LocalNotificationManager.AuthroizationPhase None = 0;
	public const LocalNotificationManager.AuthroizationPhase Getting = 1;
	public const LocalNotificationManager.AuthroizationPhase Authorizing = 2;
	public const LocalNotificationManager.AuthroizationPhase Done = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14375
{

	// Fields
	public static readonly LocalNotificationManager.<>c <>9; // 0x0
	public static Converter<KeyValuePair<string, bool>, EventLogger.EventLocalNotificationStats.Channel> <>9__18_1; // 0x8
	public static Converter<KeyValuePair<int, int>, EventLogger.EventLocalNotificationStats.TypeCount> <>9__18_2; // 0x10
	public static Converter<KeyValuePair<int, int>, EventLogger.EventLocalNotificationStats.TypeCount> <>9__18_3; // 0x18
	public static PermissionUtility.OnPermissionsResult <>9__60_1; // 0x20
	public static Action<bool> <>9__60_0; // 0x28
	public static Action<bool, string> <>9__68_0; // 0x30
	public static Action<bool, string> <>9__72_0; // 0x38

	// Methods

	// RVA: 0x15C5874 Offset: 0x15C5874 VA: 0x15C5874
	private static void .cctor() { }

	// RVA: 0x15C58D8 Offset: 0x15C58D8 VA: 0x15C58D8
	public void .ctor() { }

	// RVA: 0x15C58E0 Offset: 0x15C58E0 VA: 0x15C58E0
	internal EventLogger.EventLocalNotificationStats.Channel <_SendStatsEventLog>b__18_1(KeyValuePair<string, bool> c) { }

	// RVA: 0x15C5980 Offset: 0x15C5980 VA: 0x15C5980
	internal EventLogger.EventLocalNotificationStats.TypeCount <_SendStatsEventLog>b__18_2(KeyValuePair<int, int> r) { }

	// RVA: 0x15C5A38 Offset: 0x15C5A38 VA: 0x15C5A38
	internal EventLogger.EventLocalNotificationStats.TypeCount <_SendStatsEventLog>b__18_3(KeyValuePair<int, int> r) { }

	// RVA: 0x15C5AF0 Offset: 0x15C5AF0 VA: 0x15C5AF0
	internal void <_AuthorizeAndExecute>b__60_0(bool hasPermission) { }

	// RVA: 0x15C5C9C Offset: 0x15C5C9C VA: 0x15C5C9C
	internal void <_AuthorizeAndExecute>b__60_1(Dictionary<int, bool> results) { }

	// RVA: 0x15C5DE0 Offset: 0x15C5DE0 VA: 0x15C5DE0
	internal void <_Schedule>b__68_0(bool result, string msg) { }

	// RVA: 0x15C5E48 Offset: 0x15C5E48 VA: 0x15C5E48
	internal void <_Unschedule>b__72_0(bool result, string msg) { }

	// RVA: 0x15C5EB0 Offset: 0x15C5EB0 VA: 0x15C5EB0
	internal int <.cctor>b__77_0() { }

	// RVA: 0x15C5EB8 Offset: 0x15C5EB8 VA: 0x15C5EB8
	internal string <.cctor>b__77_1() { }

	// RVA: 0x15C5F54 Offset: 0x15C5F54 VA: 0x15C5F54
	internal string <.cctor>b__77_2() { }

	// RVA: 0x15C5FF0 Offset: 0x15C5FF0 VA: 0x15C5FF0
	internal string <.cctor>b__77_3(object[] parameters) { }

	// RVA: 0x15C6060 Offset: 0x15C6060 VA: 0x15C6060
	internal int <.cctor>b__77_4() { }

	// RVA: 0x15C60C4 Offset: 0x15C60C4 VA: 0x15C60C4
	internal string <.cctor>b__77_5() { }

	// RVA: 0x15C6140 Offset: 0x15C6140 VA: 0x15C6140
	internal string <.cctor>b__77_6() { }

	// RVA: 0x15C61DC Offset: 0x15C61DC VA: 0x15C61DC
	internal string <.cctor>b__77_7() { }

	// RVA: 0x15C6250 Offset: 0x15C6250 VA: 0x15C6250
	internal string <.cctor>b__77_8(object[] parameters) { }

	// RVA: 0x15C62C0 Offset: 0x15C62C0 VA: 0x15C62C0
	internal string <.cctor>b__77_9() { }

	// RVA: 0x15C633C Offset: 0x15C633C VA: 0x15C633C
	internal string <.cctor>b__77_10() { }

	// RVA: 0x15C63D8 Offset: 0x15C63D8 VA: 0x15C63D8
	internal string <.cctor>b__77_11() { }

	// RVA: 0x15C6474 Offset: 0x15C6474 VA: 0x15C6474
	internal int <.cctor>b__77_12() { }

	// RVA: 0x15C64D8 Offset: 0x15C64D8 VA: 0x15C64D8
	internal string <.cctor>b__77_13() { }

	// RVA: 0x15C6554 Offset: 0x15C6554 VA: 0x15C6554
	internal string <.cctor>b__77_14() { }

	// RVA: 0x15C65F0 Offset: 0x15C65F0 VA: 0x15C65F0
	internal string <.cctor>b__77_15() { }

	// RVA: 0x15C668C Offset: 0x15C668C VA: 0x15C668C
	internal int <.cctor>b__77_16() { }

	// RVA: 0x15C66F0 Offset: 0x15C66F0 VA: 0x15C66F0
	internal string <.cctor>b__77_17() { }

	// RVA: 0x15C676C Offset: 0x15C676C VA: 0x15C676C
	internal string <.cctor>b__77_18() { }

	// RVA: 0x15C6808 Offset: 0x15C6808 VA: 0x15C6808
	internal string <.cctor>b__77_19() { }

	// RVA: 0x15C68A4 Offset: 0x15C68A4 VA: 0x15C68A4
	internal string <.cctor>b__77_20(object[] parameters) { }

	// RVA: 0x15C691C Offset: 0x15C691C VA: 0x15C691C
	internal int <.cctor>b__77_21() { }

	// RVA: 0x15C6980 Offset: 0x15C6980 VA: 0x15C6980
	internal string <.cctor>b__77_22() { }

	// RVA: 0x15C69FC Offset: 0x15C69FC VA: 0x15C69FC
	internal string <.cctor>b__77_23() { }

	// RVA: 0x15C6A98 Offset: 0x15C6A98 VA: 0x15C6A98
	internal string <.cctor>b__77_24() { }

	// RVA: 0x15C6B34 Offset: 0x15C6B34 VA: 0x15C6B34
	internal string <.cctor>b__77_25(object[] parameters) { }

	// RVA: 0x15C6BF8 Offset: 0x15C6BF8 VA: 0x15C6BF8
	internal int <.cctor>b__77_26() { }

	// RVA: 0x15C6C5C Offset: 0x15C6C5C VA: 0x15C6C5C
	internal string <.cctor>b__77_27() { }

	// RVA: 0x15C6CD8 Offset: 0x15C6CD8 VA: 0x15C6CD8
	internal string <.cctor>b__77_28() { }

	// RVA: 0x15C6D1C Offset: 0x15C6D1C VA: 0x15C6D1C
	internal string <.cctor>b__77_29() { }

	// RVA: 0x15C6D60 Offset: 0x15C6D60 VA: 0x15C6D60
	internal string <.cctor>b__77_30(object[] parameters) { }

	// RVA: 0x15C6E24 Offset: 0x15C6E24 VA: 0x15C6E24
	internal int <.cctor>b__77_31() { }

	// RVA: 0x15C6E88 Offset: 0x15C6E88 VA: 0x15C6E88
	internal string <.cctor>b__77_32() { }

	// RVA: 0x15C6F04 Offset: 0x15C6F04 VA: 0x15C6F04
	internal string <.cctor>b__77_33() { }

	// RVA: 0x15C6FA0 Offset: 0x15C6FA0 VA: 0x15C6FA0
	internal string <.cctor>b__77_34() { }

	// RVA: 0x15C6FE4 Offset: 0x15C6FE4 VA: 0x15C6FE4
	internal int <.cctor>b__77_35() { }

	// RVA: 0x15C6FEC Offset: 0x15C6FEC VA: 0x15C6FEC
	internal string <.cctor>b__77_36() { }

	// RVA: 0x15C7068 Offset: 0x15C7068 VA: 0x15C7068
	internal string <.cctor>b__77_37() { }

	// RVA: 0x15C7104 Offset: 0x15C7104 VA: 0x15C7104
	internal string <.cctor>b__77_38() { }

	// RVA: 0x15C71A0 Offset: 0x15C71A0 VA: 0x15C71A0
	internal int <.cctor>b__77_39() { }

	// RVA: 0x15C71A8 Offset: 0x15C71A8 VA: 0x15C71A8
	internal string <.cctor>b__77_40() { }

	// RVA: 0x15C7224 Offset: 0x15C7224 VA: 0x15C7224
	internal string <.cctor>b__77_41() { }

	// RVA: 0x15C72C0 Offset: 0x15C72C0 VA: 0x15C72C0
	internal string <.cctor>b__77_42() { }

	// RVA: 0x15C735C Offset: 0x15C735C VA: 0x15C735C
	internal int <.cctor>b__77_43() { }

	// RVA: 0x15C7364 Offset: 0x15C7364 VA: 0x15C7364
	internal string <.cctor>b__77_44() { }

	// RVA: 0x15C73E0 Offset: 0x15C73E0 VA: 0x15C73E0
	internal string <.cctor>b__77_45() { }

	// RVA: 0x15C747C Offset: 0x15C747C VA: 0x15C747C
	internal string <.cctor>b__77_46() { }

	// RVA: 0x15C7518 Offset: 0x15C7518 VA: 0x15C7518
	internal string <.cctor>b__77_47(object[] parameters) { }

	// RVA: 0x15C7588 Offset: 0x15C7588 VA: 0x15C7588
	internal int <.cctor>b__77_48() { }

	// RVA: 0x15C7590 Offset: 0x15C7590 VA: 0x15C7590
	internal string <.cctor>b__77_49() { }

	// RVA: 0x15C75D4 Offset: 0x15C75D4 VA: 0x15C75D4
	internal string <.cctor>b__77_50() { }

	// RVA: 0x15C7670 Offset: 0x15C7670 VA: 0x15C7670
	internal string <.cctor>b__77_51() { }

	// RVA: 0x15C770C Offset: 0x15C770C VA: 0x15C770C
	internal string <.cctor>b__77_52(object[] parameters) { }

	// RVA: 0x15C777C Offset: 0x15C777C VA: 0x15C777C
	internal int <.cctor>b__77_53() { }

	// RVA: 0x15C7784 Offset: 0x15C7784 VA: 0x15C7784
	internal string <.cctor>b__77_54() { }

	// RVA: 0x15C77C8 Offset: 0x15C77C8 VA: 0x15C77C8
	internal string <.cctor>b__77_55() { }

	// RVA: 0x15C7864 Offset: 0x15C7864 VA: 0x15C7864
	internal string <.cctor>b__77_56() { }

	// RVA: 0x15C7900 Offset: 0x15C7900 VA: 0x15C7900
	internal string <.cctor>b__77_57(object[] parameters) { }

	// RVA: 0x15C7970 Offset: 0x15C7970 VA: 0x15C7970
	internal int <.cctor>b__77_58() { }

	// RVA: 0x15C7978 Offset: 0x15C7978 VA: 0x15C7978
	internal string <.cctor>b__77_59() { }

	// RVA: 0x15C79BC Offset: 0x15C79BC VA: 0x15C79BC
	internal string <.cctor>b__77_60() { }

	// RVA: 0x15C7A58 Offset: 0x15C7A58 VA: 0x15C7A58
	internal string <.cctor>b__77_61() { }

	// RVA: 0x15C7AF4 Offset: 0x15C7AF4 VA: 0x15C7AF4
	internal string <.cctor>b__77_62(object[] parameters) { }

	// RVA: 0x15C7B64 Offset: 0x15C7B64 VA: 0x15C7B64
	internal int <.cctor>b__77_63() { }

	// RVA: 0x15C7B6C Offset: 0x15C7B6C VA: 0x15C7B6C
	internal string <.cctor>b__77_64() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 14376
{

	// Fields
	public LocalNotificationManager.StatsRecord now; // 0x10

	// Methods

	// RVA: 0x15BD598 Offset: 0x15BD598 VA: 0x15BD598
	public void .ctor() { }

	// RVA: 0x15C7BB0 Offset: 0x15C7BB0 VA: 0x15C7BB0
	internal bool <_SendStatsEventLog>b__0(KeyValuePair<string, bool> lastPair) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 14377
{

	// Fields
	public LocalNotificationManager._Task task; // 0x10

	// Methods

	// RVA: 0x15C2D2C Offset: 0x15C2D2C VA: 0x15C2D2C
	public void .ctor() { }

	// RVA: 0x15C7C44 Offset: 0x15C7C44 VA: 0x15C7C44
	internal void <_Schedule>b__0(bool result, string msg) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 14378
{

	// Fields
	public LocalNotificationManager._Task task; // 0x10

	// Methods

	// RVA: 0x15C2F58 Offset: 0x15C2F58 VA: 0x15C2F58
	public void .ctor() { }

	// RVA: 0x15C7CE4 Offset: 0x15C7CE4 VA: 0x15C7CE4
	internal void <_Unschedule>b__0(bool result, string msg) { }
}
