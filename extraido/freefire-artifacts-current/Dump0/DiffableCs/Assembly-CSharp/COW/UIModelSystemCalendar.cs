// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSystemCalendar : UIBaseModel // TypeDefIndex: 27266
{

	// Fields
	public const string FF_EVENT_NAME = "ff_event_name";
	public const string FF_EVENT_ID = "ff_event_id";
	private const string PLAYER_PREFS_KEY_APP_CALENDAR_ID = "SystemCalendar_AppCalendarId";
	private const string PLAYER_PREFS_KEY_EVENT_ID_PREFIX = "SystemCalendar_EventId_";
	private const string ANDROID_APP_CALENDAR_ACCOUNT_NAME = "com.garena.freefire";
	private const string APP_CALENDAR_COLOR_ARGB = "#FFBA00FF";
	private const int DEFAULT_QUERY_BEFORE_DAYS = 30;
	private const int DEFAULT_QUERY_AFTER_DAYS = 365;
	private const string LOG_PREFIX = "@UIModelSystemCalendar";
	private const string ERROR_CREATE_APP_CALENDAR_EMPTY_ID = "create app calendar returned empty calendar id";
	private static readonly DateTime EPOCH_UTC; // 0x0
	private string _AppCalendarId; // 0x20

	// Methods

	// RVA: 0x4D50B34 Offset: 0x4D50B34 VA: 0x4D50B34 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D50B94 Offset: 0x4D50B94 VA: 0x4D50B94 Slot: 4
	public override void Init() { }

	// RVA: 0x4D51238 Offset: 0x4D51238 VA: 0x4D51238
	public void OnDeepLink(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D51488 Offset: 0x4D51488 VA: 0x4D51488
	public void EnsureAppCalendar(bool requestPermissionIfNeeded, Action<string, CalendarMgr.Result> callback) { }

	// RVA: 0x4D517F4 Offset: 0x4D517F4 VA: 0x4D517F4
	public void CreateEvent(UIModelSystemCalendar.SystemCalendarEventParams parameters, bool requestPermissionIfNeeded, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	[IDTag(1)]
	// RVA: 0x4D52208 Offset: 0x4D52208 VA: 0x4D52208
	public void GetEvent(string ff_event_name, string ff_event_id, bool requestPermissionIfNeeded, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	[IDTag(0)]
	// RVA: 0x4D522B8 Offset: 0x4D522B8 VA: 0x4D522B8
	public void GetEvent(string ff_event_name, string ff_event_id, long queryStartEpochSec, long queryEndEpochSec, bool requestPermissionIfNeeded, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	// RVA: 0x4D529F0 Offset: 0x4D529F0 VA: 0x4D529F0
	public void UpdateEvent(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, bool requestPermissionIfNeeded, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	// RVA: 0x4D53488 Offset: 0x4D53488 VA: 0x4D53488
	public void DeleteEvent(string nativeEventId, bool requestPermissionIfNeeded, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x4D53310 Offset: 0x4D53310 VA: 0x4D53310
	private void ValidateOwnedNativeEvent(string nativeEventId, string expectedEventName, string expectedEventId, bool requestPermissionIfNeeded, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x4D52774 Offset: 0x4D52774 VA: 0x4D52774
	private void FindExistingAppCalendar(bool requestPermissionIfNeeded, Action<string, CalendarMgr.Result> callback) { }

	// RVA: 0x4D53998 Offset: 0x4D53998 VA: 0x4D53998
	private void RestoreOrCreateAppCalendar(bool requestPermissionIfNeeded, Action<string, CalendarMgr.Result> callback) { }

	// RVA: 0x4D53BA8 Offset: 0x4D53BA8 VA: 0x4D53BA8
	private CalendarMgr.AppCalendarInfo FindAppCalendar(CalendarMgr.AppCalendarInfo[] calendars) { }

	// RVA: 0x4D53DC4 Offset: 0x4D53DC4 VA: 0x4D53DC4
	private void FindEvent(string ff_event_name, string ff_event_id, long queryStartEpochSec, long queryEndEpochSec, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	// RVA: 0x4D541B8 Offset: 0x4D541B8 VA: 0x4D541B8
	private void FindEventByQuery(string ff_event_name, string ff_event_id, long queryStartEpochSec, long queryEndEpochSec, Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback) { }

	// RVA: 0x4D5176C Offset: 0x4D5176C VA: 0x4D5176C
	private void EnsureReadPermission(bool requestPermissionIfNeeded, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x4D547D0 Offset: 0x4D547D0 VA: 0x4D547D0
	private void EnsureWritePermission(bool requestPermissionIfNeeded, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x4D54624 Offset: 0x4D54624 VA: 0x4D54624
	private void EnsurePermission(PermissionUtility.Permission permission, bool requestPermissionIfNeeded, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x4D54860 Offset: 0x4D54860 VA: 0x4D54860
	private static bool ArePermissionsGranted(int[] permissions, Dictionary<int, bool> results) { }

	// RVA: 0x4D54988 Offset: 0x4D54988 VA: 0x4D54988
	private static CalendarMgr.Result MissingPermissionResult(PermissionUtility.Permission permission) { }

	[IDTag(0)]
	// RVA: 0x4D54A5C Offset: 0x4D54A5C VA: 0x4D54A5C
	private CalendarMgr.CalendarEventParams ToCalendarEventParams(UIModelSystemCalendar.SystemCalendarEventParams p, string calendarId) { }

	[IDTag(2)]
	// RVA: 0x4D54D28 Offset: 0x4D54D28 VA: 0x4D54D28
	private static CalendarMgr.CalendarEventParams ToCalendarEventParams(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	[IDTag(1)]
	// RVA: 0x4D55000 Offset: 0x4D55000 VA: 0x4D55000
	private static CalendarMgr.CalendarEventParams ToCalendarEventParams(CalendarMgr.AppCalendarEventInfo eventInfo) { }

	[IDTag(1)]
	// RVA: 0x4D55134 Offset: 0x4D55134 VA: 0x4D55134
	private static UIModelSystemCalendar.SystemCalendarEventInfo ToSystemCalendarEventInfo(UIModelSystemCalendar.SystemCalendarEventParams p, CalendarMgr.CalendarEventParams calendarParams, string nativeEventId) { }

	[IDTag(0)]
	// RVA: 0x4D551FC Offset: 0x4D551FC VA: 0x4D551FC
	private static UIModelSystemCalendar.SystemCalendarEventInfo ToSystemCalendarEventInfo(string ff_event_name, string ff_event_id, string nativeEventId, CalendarMgr.CalendarEventParams calendarParams) { }

	[IDTag(1)]
	// RVA: 0x4D51EB4 Offset: 0x4D51EB4 VA: 0x4D51EB4
	private static CalendarMgr.Result ValidateTrackingParams(UIModelSystemCalendar.SystemCalendarEventParams parameters) { }

	// RVA: 0x4D530FC Offset: 0x4D530FC VA: 0x4D530FC
	private static CalendarMgr.Result ValidateSystemCalendarEventInfo(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo, bool requireCalendarEvent) { }

	// RVA: 0x4D54F6C Offset: 0x4D54F6C VA: 0x4D54F6C
	private static bool HasTrackingParams(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D55314 Offset: 0x4D55314 VA: 0x4D55314
	private static void ResolveTrackingParamsForUpdate(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	[IDTag(0)]
	// RVA: 0x4D525FC Offset: 0x4D525FC VA: 0x4D525FC
	private static CalendarMgr.Result ValidateTrackingParams(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D557C8 Offset: 0x4D557C8 VA: 0x4D557C8
	private static bool IsTrackedEvent(CalendarMgr.CalendarEventParams eventParams, string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D55A24 Offset: 0x4D55A24 VA: 0x4D55A24
	private static bool IsOwnedCalendarEvent(CalendarMgr.CalendarEventParams eventParams, string appCalendarId, string expectedEventName, string expectedEventId) { }

	// RVA: 0x4D55594 Offset: 0x4D55594 VA: 0x4D55594
	public static bool TryGetTrackingParamsFromDeeplink(string deeplink, out string ff_event_name, out string ff_event_id) { }

	// RVA: 0x4D558A0 Offset: 0x4D558A0 VA: 0x4D558A0
	private static bool IsTrackedDeeplink(string deeplink, string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D54BE4 Offset: 0x4D54BE4 VA: 0x4D54BE4
	private static string BuildTrackedDeeplink(string deeplink, string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D55E68 Offset: 0x4D55E68 VA: 0x4D55E68
	private static string SetQueryParam(string url, string key, string value) { }

	// RVA: 0x4D55BDC Offset: 0x4D55BDC VA: 0x4D55BDC
	private static bool TryGetQueryParam(string url, string key, out string value) { }

	// RVA: 0x4D563B0 Offset: 0x4D563B0 VA: 0x4D563B0
	private static void SplitUrl(string url, out string basePart, out string queryPart, out string fragmentPart) { }

	// RVA: 0x4D544E4 Offset: 0x4D544E4 VA: 0x4D544E4
	private static void NormalizeQueryRange(ref long queryStartEpochSec, ref long queryEndEpochSec) { }

	// RVA: 0x4D565D8 Offset: 0x4D565D8 VA: 0x4D565D8
	private static long ToEpochSec(DateTime utcTime) { }

	// RVA: 0x4D540A0 Offset: 0x4D540A0 VA: 0x4D540A0
	private string GetCachedNativeEventId(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D56830 Offset: 0x4D56830 VA: 0x4D56830
	private void SaveCachedNativeEventId(string ff_event_name, string ff_event_id, string nativeEventId) { }

	// RVA: 0x4D56960 Offset: 0x4D56960 VA: 0x4D56960
	private void ClearCachedNativeEventId(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D56770 Offset: 0x4D56770 VA: 0x4D56770
	private static string GetEventCacheKey(string ff_event_name, string ff_event_id) { }

	// RVA: 0x4D56A84 Offset: 0x4D56A84 VA: 0x4D56A84
	private void SetAppCalendarId(string calendarId) { }

	// RVA: 0x4D56B9C Offset: 0x4D56B9C VA: 0x4D56B9C
	private void ClearAppCalendarId() { }

	// RVA: 0x4D53D48 Offset: 0x4D53D48 VA: 0x4D53D48
	private static string GetAppCalendarName() { }

	[IDTag(0)]
	// RVA: 0x4D51D6C Offset: 0x4D51D6C VA: 0x4D51D6C
	private static string SafeEventName(UIModelSystemCalendar.SystemCalendarEventParams parameters) { }

	[IDTag(0)]
	// RVA: 0x4D51E10 Offset: 0x4D51E10 VA: 0x4D51E10
	private static string SafeEventId(UIModelSystemCalendar.SystemCalendarEventParams parameters) { }

	[IDTag(1)]
	// RVA: 0x4D52FB4 Offset: 0x4D52FB4 VA: 0x4D52FB4
	private static string SafeEventName(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	[IDTag(1)]
	// RVA: 0x4D53058 Offset: 0x4D53058 VA: 0x4D53058
	private static string SafeEventId(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	// RVA: 0x4D56C90 Offset: 0x4D56C90 VA: 0x4D56C90
	private static bool ShouldLogCalendarDetails() { }

	// RVA: 0x4D50E34 Offset: 0x4D50E34 VA: 0x4D50E34
	private static string CalendarLogDetail(Func<string> detailGetter) { }

	[IDTag(1)]
	// RVA: 0x4D516B8 Offset: 0x4D516B8 VA: 0x4D516B8
	private static void LogGeneral(string operation, string brief) { }

	[IDTag(0)]
	// RVA: 0x4D50EFC Offset: 0x4D50EFC VA: 0x4D50EFC
	private static void LogGeneral(string operation, string brief, string detail) { }

	// RVA: 0x4D5131C Offset: 0x4D5131C VA: 0x4D5131C
	private static void LogOperation(string operation, string ff_event_name, string ff_event_id, string brief, string detail) { }

	[IDTag(1)]
	// RVA: 0x4D52024 Offset: 0x4D52024 VA: 0x4D52024
	private static void LogResult(string operation, string ff_event_name, string ff_event_id, CalendarMgr.Result result, string brief) { }

	[IDTag(0)]
	// RVA: 0x4D56D30 Offset: 0x4D56D30 VA: 0x4D56D30
	private static void LogResult(string operation, string ff_event_name, string ff_event_id, CalendarMgr.Result result, string brief, string detail) { }

	// RVA: 0x4D56F00 Offset: 0x4D56F00 VA: 0x4D56F00
	private static string FormatResult(CalendarMgr.Result result) { }

	// RVA: 0x4D57054 Offset: 0x4D57054 VA: 0x4D57054
	private static string FormatSystemCalendarEventParams(UIModelSystemCalendar.SystemCalendarEventParams parameters) { }

	// RVA: 0x4D570F4 Offset: 0x4D570F4 VA: 0x4D570F4
	private static string FormatCalendarEventParams(CalendarMgr.CalendarEventParams parameters) { }

	// RVA: 0x4D57194 Offset: 0x4D57194 VA: 0x4D57194
	private static string FormatSystemCalendarEventInfo(UIModelSystemCalendar.SystemCalendarEventInfo eventInfo) { }

	// RVA: 0x4D57494 Offset: 0x4D57494 VA: 0x4D57494
	private static string FormatAppCalendars(CalendarMgr.AppCalendarInfo[] calendars) { }

	// RVA: 0x4D576B8 Offset: 0x4D576B8 VA: 0x4D576B8
	private static string FormatEventGroups(CalendarMgr.AppCalendarEventWithOccurrencesInfo[] groups) { }

	// RVA: 0x4D554EC Offset: 0x4D554EC VA: 0x4D554EC
	private static CalendarMgr.Result OkResult() { }

	// RVA: 0x4D537CC Offset: 0x4D537CC VA: 0x4D537CC
	private static CalendarMgr.Result NewResult(int code, string message) { }

	// RVA: 0x4D51FAC Offset: 0x4D51FAC VA: 0x4D51FAC
	private static bool IsOk(CalendarMgr.Result result) { }

	[IDTag(1)]
	// RVA: 0x4D53894 Offset: 0x4D53894 VA: 0x4D53894
	private static void Invoke(Action<CalendarMgr.Result> callback, CalendarMgr.Result result) { }

	[IDTag(0)]
	// RVA: 0x4D57A4C Offset: 0x4D57A4C VA: 0x4D57A4C
	private static void Invoke(Action<string, CalendarMgr.Result> callback, string value, CalendarMgr.Result result) { }

	[IDTag(2)]
	// RVA: 0x4D52108 Offset: 0x4D52108 VA: 0x4D52108
	private static void Invoke(Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback, UIModelSystemCalendar.SystemCalendarEventInfo value, CalendarMgr.Result result) { }

	// RVA: 0x4D57B4C Offset: 0x4D57B4C VA: 0x4D57B4C
	public void .ctor() { }

	// RVA: 0x4D57B54 Offset: 0x4D57B54 VA: 0x4D57B54
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4D57BD4 Offset: 0x4D57BD4 VA: 0x4D57BD4
	private string <Init>b__13_0() { }

	// RVA: 0x4D57C6C Offset: 0x4D57C6C VA: 0x4D57C6C
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SystemCalendarEventParams // TypeDefIndex: 27240
{

	// Fields
	public string ff_event_name; // 0x10
	public string ff_event_id; // 0x18
	public string title; // 0x20
	public string content; // 0x28
	public string deeplink; // 0x30
	public string deeplinkToApp; // 0x38
	public long startEpochSec; // 0x40
	public long endEpochSec; // 0x48
	public int[] notifyBeforeMins; // 0x50
	public int recurrenceInterval; // 0x58
	public CalendarMgr.RecurrencePeriod recurrencePeriod; // 0x5C
	public long recurrenceUntilEpochSec; // 0x60
	public int recurrenceCount; // 0x68

	// Methods

	// RVA: 0x4D57C74 Offset: 0x4D57C74 VA: 0x4D57C74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SystemCalendarEventInfo // TypeDefIndex: 27241
{

	// Fields
	public string ff_event_name; // 0x10
	public string ff_event_id; // 0x18
	public string nativeEventId; // 0x20
	public CalendarMgr.CalendarEventParams calendarEvent; // 0x28

	// Methods

	// RVA: 0x4D5530C Offset: 0x4D5530C VA: 0x4D5530C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27242
{

	// Fields
	public static readonly UIModelSystemCalendar.<>c <>9; // 0x0
	public static Func<string> <>9__25_5; // 0x8

	// Methods

	// RVA: 0x4D57C7C Offset: 0x4D57C7C VA: 0x4D57C7C
	private static void .cctor() { }

	// RVA: 0x4D57CE0 Offset: 0x4D57CE0 VA: 0x4D57CE0
	public void .ctor() { }

	// RVA: 0x4D57CE8 Offset: 0x4D57CE8 VA: 0x4D57CE8
	internal string <RestoreOrCreateAppCalendar>b__25_5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 27243
{

	// Fields
	public Action<string, CalendarMgr.Result> callback; // 0x10
	public UIModelSystemCalendar <>4__this; // 0x18
	public bool requestPermissionIfNeeded; // 0x20

	// Methods

	// RVA: 0x4D516B0 Offset: 0x4D516B0 VA: 0x4D516B0
	public void .ctor() { }

	// RVA: 0x4D57D7C Offset: 0x4D57D7C VA: 0x4D57D7C
	internal void <EnsureAppCalendar>b__0(CalendarMgr.Result readResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 27244
{

	// Fields
	public UIModelSystemCalendar.SystemCalendarEventParams parameters; // 0x10
	public Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback; // 0x18
	public UIModelSystemCalendar <>4__this; // 0x20
	public bool requestPermissionIfNeeded; // 0x28

	// Methods

	// RVA: 0x4D51D64 Offset: 0x4D51D64 VA: 0x4D51D64
	public void .ctor() { }

	// RVA: 0x4D57F00 Offset: 0x4D57F00 VA: 0x4D57F00
	internal string <CreateEvent>b__0() { }

	// RVA: 0x4D5801C Offset: 0x4D5801C VA: 0x4D5801C
	internal void <CreateEvent>b__1(string calendarId, CalendarMgr.Result calendarResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_1 // TypeDefIndex: 27245
{

	// Fields
	public string calendarId; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass18_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D58244 Offset: 0x4D58244 VA: 0x4D58244
	public void .ctor() { }

	// RVA: 0x4D5824C Offset: 0x4D5824C VA: 0x4D5824C
	internal void <CreateEvent>b__2(CalendarMgr.Result writeResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_2 // TypeDefIndex: 27246
{

	// Fields
	public CalendarMgr.CalendarEventParams calendarParams; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass18_1 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x4D58540 Offset: 0x4D58540 VA: 0x4D58540
	public void .ctor() { }

	// RVA: 0x4D58548 Offset: 0x4D58548 VA: 0x4D58548
	internal string <CreateEvent>b__3() { }

	// RVA: 0x4D58664 Offset: 0x4D58664 VA: 0x4D58664
	internal void <CreateEvent>b__4(string nativeEventId, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_3 // TypeDefIndex: 27247
{

	// Fields
	public string nativeEventId; // 0x10

	// Methods

	// RVA: 0x4D58968 Offset: 0x4D58968 VA: 0x4D58968
	public void .ctor() { }

	// RVA: 0x4D58970 Offset: 0x4D58970 VA: 0x4D58970
	internal string <CreateEvent>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 27248
{

	// Fields
	public string ff_event_name; // 0x10
	public string ff_event_id; // 0x18
	public Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback; // 0x20
	public UIModelSystemCalendar <>4__this; // 0x28
	public long queryStartEpochSec; // 0x30
	public long queryEndEpochSec; // 0x38

	// Methods

	// RVA: 0x4D525F4 Offset: 0x4D525F4 VA: 0x4D525F4
	public void .ctor() { }

	// RVA: 0x4D58A08 Offset: 0x4D58A08 VA: 0x4D58A08
	internal void <GetEvent>b__0(string calendarId, CalendarMgr.Result calendarResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 27249
{

	// Fields
	public UIModelSystemCalendar.SystemCalendarEventInfo eventInfo; // 0x10
	public string nativeEventId; // 0x18
	public Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback; // 0x20
	public UIModelSystemCalendar <>4__this; // 0x28
	public bool requestPermissionIfNeeded; // 0x30
	public Func<string> <>9__2; // 0x38
	public Func<string> <>9__6; // 0x40
	public Action<CalendarMgr.Result> <>9__3; // 0x48

	// Methods

	// RVA: 0x4D52FAC Offset: 0x4D52FAC VA: 0x4D52FAC
	public void .ctor() { }

	// RVA: 0x4D58B58 Offset: 0x4D58B58 VA: 0x4D58B58
	internal string <UpdateEvent>b__0() { }

	// RVA: 0x4D58BE0 Offset: 0x4D58BE0 VA: 0x4D58BE0
	internal void <UpdateEvent>b__1(CalendarMgr.Result ownershipResult) { }

	// RVA: 0x4D58E5C Offset: 0x4D58E5C VA: 0x4D58E5C
	internal string <UpdateEvent>b__2() { }

	// RVA: 0x4D58EB4 Offset: 0x4D58EB4 VA: 0x4D58EB4
	internal void <UpdateEvent>b__3(CalendarMgr.Result writeResult) { }

	// RVA: 0x4D59190 Offset: 0x4D59190 VA: 0x4D59190
	internal string <UpdateEvent>b__6() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_1 // TypeDefIndex: 27250
{

	// Fields
	public CalendarMgr.CalendarEventParams calendarParams; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass21_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D59188 Offset: 0x4D59188 VA: 0x4D59188
	public void .ctor() { }

	// RVA: 0x4D591E8 Offset: 0x4D591E8 VA: 0x4D591E8
	internal string <UpdateEvent>b__4() { }

	// RVA: 0x4D59314 Offset: 0x4D59314 VA: 0x4D59314
	internal void <UpdateEvent>b__5(CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 27251
{

	// Fields
	public string nativeEventId; // 0x10
	public Action<CalendarMgr.Result> callback; // 0x18
	public UIModelSystemCalendar <>4__this; // 0x20
	public bool requestPermissionIfNeeded; // 0x28
	public Func<string> <>9__2; // 0x30
	public Func<string> <>9__5; // 0x38
	public Action<CalendarMgr.Result> <>9__4; // 0x40
	public Action<CalendarMgr.Result> <>9__3; // 0x48

	// Methods

	// RVA: 0x4D537C4 Offset: 0x4D537C4 VA: 0x4D537C4
	public void .ctor() { }

	// RVA: 0x4D59638 Offset: 0x4D59638 VA: 0x4D59638
	internal string <DeleteEvent>b__0() { }

	// RVA: 0x4D59690 Offset: 0x4D59690 VA: 0x4D59690
	internal void <DeleteEvent>b__1(CalendarMgr.Result ownershipResult) { }

	// RVA: 0x4D5991C Offset: 0x4D5991C VA: 0x4D5991C
	internal string <DeleteEvent>b__2() { }

	// RVA: 0x4D59974 Offset: 0x4D59974 VA: 0x4D59974
	internal void <DeleteEvent>b__3(CalendarMgr.Result writeResult) { }

	// RVA: 0x4D59B90 Offset: 0x4D59B90 VA: 0x4D59B90
	internal void <DeleteEvent>b__4(CalendarMgr.Result result) { }

	// RVA: 0x4D59CD4 Offset: 0x4D59CD4 VA: 0x4D59CD4
	internal string <DeleteEvent>b__5() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 27252
{

	// Fields
	public Action<CalendarMgr.Result> callback; // 0x10
	public string nativeEventId; // 0x18
	public string expectedEventName; // 0x20
	public string expectedEventId; // 0x28

	// Methods

	// RVA: 0x4D53988 Offset: 0x4D53988 VA: 0x4D53988
	public void .ctor() { }

	// RVA: 0x4D59D2C Offset: 0x4D59D2C VA: 0x4D59D2C
	internal void <ValidateOwnedNativeEvent>b__0(string calendarId, CalendarMgr.Result calendarResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_1 // TypeDefIndex: 27253
{

	// Fields
	public string calendarId; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass23_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D59F08 Offset: 0x4D59F08 VA: 0x4D59F08
	public void .ctor() { }

	// RVA: 0x4D59F10 Offset: 0x4D59F10 VA: 0x4D59F10
	internal void <ValidateOwnedNativeEvent>b__1(CalendarMgr.CalendarEventParams calendarEvent, CalendarMgr.Result eventResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_2 // TypeDefIndex: 27254
{

	// Fields
	public CalendarMgr.CalendarEventParams calendarEvent; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass23_1 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x4D5A214 Offset: 0x4D5A214 VA: 0x4D5A214
	public void .ctor() { }

	// RVA: 0x4D5A21C Offset: 0x4D5A21C VA: 0x4D5A21C
	internal string <ValidateOwnedNativeEvent>b__2() { }

	// RVA: 0x4D5A350 Offset: 0x4D5A350 VA: 0x4D5A350
	internal string <ValidateOwnedNativeEvent>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 27255
{

	// Fields
	public UIModelSystemCalendar <>4__this; // 0x10
	public Action<string, CalendarMgr.Result> callback; // 0x18
	public Func<string> <>9__4; // 0x20
	public Action<CalendarMgr.AppCalendarInfo[], CalendarMgr.Result> <>9__2; // 0x28

	// Methods

	// RVA: 0x4D53990 Offset: 0x4D53990 VA: 0x4D53990
	public void .ctor() { }

	// RVA: 0x4D5A4D4 Offset: 0x4D5A4D4 VA: 0x4D5A4D4
	internal string <FindExistingAppCalendar>b__0() { }

	// RVA: 0x4D5A568 Offset: 0x4D5A568 VA: 0x4D5A568
	internal void <FindExistingAppCalendar>b__1(CalendarMgr.Result readResult) { }

	// RVA: 0x4D5A798 Offset: 0x4D5A798 VA: 0x4D5A798
	internal void <FindExistingAppCalendar>b__2(CalendarMgr.AppCalendarInfo[] calendars, CalendarMgr.Result result) { }

	// RVA: 0x4D5AB7C Offset: 0x4D5AB7C VA: 0x4D5AB7C
	internal string <FindExistingAppCalendar>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_1 // TypeDefIndex: 27256
{

	// Fields
	public CalendarMgr.AppCalendarInfo[] calendars; // 0x10

	// Methods

	// RVA: 0x4D5AB74 Offset: 0x4D5AB74 VA: 0x4D5AB74
	public void .ctor() { }

	// RVA: 0x4D5ABD8 Offset: 0x4D5ABD8 VA: 0x4D5ABD8
	internal string <FindExistingAppCalendar>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 27257
{

	// Fields
	public UIModelSystemCalendar <>4__this; // 0x10
	public Action<string, CalendarMgr.Result> callback; // 0x18
	public bool requestPermissionIfNeeded; // 0x20
	public Func<string> <>9__3; // 0x28
	public Action<string, CalendarMgr.Result> <>9__6; // 0x30
	public Action<CalendarMgr.Result> <>9__4; // 0x38

	// Methods

	// RVA: 0x4D53BA0 Offset: 0x4D53BA0 VA: 0x4D53BA0
	public void .ctor() { }

	// RVA: 0x4D5AC60 Offset: 0x4D5AC60 VA: 0x4D5AC60
	internal string <RestoreOrCreateAppCalendar>b__0() { }

	// RVA: 0x4D5ACF4 Offset: 0x4D5ACF4 VA: 0x4D5ACF4
	internal void <RestoreOrCreateAppCalendar>b__1(CalendarMgr.AppCalendarInfo[] calendars, CalendarMgr.Result result) { }

	// RVA: 0x4D5B130 Offset: 0x4D5B130 VA: 0x4D5B130
	internal string <RestoreOrCreateAppCalendar>b__3() { }

	// RVA: 0x4D5B18C Offset: 0x4D5B18C VA: 0x4D5B18C
	internal void <RestoreOrCreateAppCalendar>b__4(CalendarMgr.Result writeResult) { }

	// RVA: 0x4D5B520 Offset: 0x4D5B520 VA: 0x4D5B520
	internal void <RestoreOrCreateAppCalendar>b__6(string calendarId, CalendarMgr.Result createResult) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_1 // TypeDefIndex: 27258
{

	// Fields
	public CalendarMgr.AppCalendarInfo[] calendars; // 0x10

	// Methods

	// RVA: 0x4D5B128 Offset: 0x4D5B128 VA: 0x4D5B128
	public void .ctor() { }

	// RVA: 0x4D5B87C Offset: 0x4D5B87C VA: 0x4D5B87C
	internal string <RestoreOrCreateAppCalendar>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_2 // TypeDefIndex: 27259
{

	// Fields
	public string calendarId; // 0x10

	// Methods

	// RVA: 0x4D5B874 Offset: 0x4D5B874 VA: 0x4D5B874
	public void .ctor() { }

	// RVA: 0x4D5B904 Offset: 0x4D5B904 VA: 0x4D5B904
	internal string <RestoreOrCreateAppCalendar>b__7() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 27260
{

	// Fields
	public string cachedNativeEventId; // 0x10
	public string ff_event_name; // 0x18
	public string ff_event_id; // 0x20
	public Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback; // 0x28
	public UIModelSystemCalendar <>4__this; // 0x30
	public long queryStartEpochSec; // 0x38
	public long queryEndEpochSec; // 0x40

	// Methods

	// RVA: 0x4D54098 Offset: 0x4D54098 VA: 0x4D54098
	public void .ctor() { }

	// RVA: 0x4D5B99C Offset: 0x4D5B99C VA: 0x4D5B99C
	internal string <FindEvent>b__0() { }

	// RVA: 0x4D5BA34 Offset: 0x4D5BA34 VA: 0x4D5BA34
	internal void <FindEvent>b__1(CalendarMgr.CalendarEventParams calendarEvent, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_1 // TypeDefIndex: 27261
{

	// Fields
	public CalendarMgr.CalendarEventParams calendarEvent; // 0x10
	public UIModelSystemCalendar.<>c__DisplayClass27_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D5BD7C Offset: 0x4D5BD7C VA: 0x4D5BD7C
	public void .ctor() { }

	// RVA: 0x4D5BD84 Offset: 0x4D5BD84 VA: 0x4D5BD84
	internal string <FindEvent>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 27262
{

	// Fields
	public UIModelSystemCalendar <>4__this; // 0x10
	public string ff_event_name; // 0x18
	public string ff_event_id; // 0x20
	public Action<UIModelSystemCalendar.SystemCalendarEventInfo, CalendarMgr.Result> callback; // 0x28

	// Methods

	// RVA: 0x4D544DC Offset: 0x4D544DC VA: 0x4D544DC
	public void .ctor() { }

	// RVA: 0x4D5BEB0 Offset: 0x4D5BEB0 VA: 0x4D5BEB0
	internal string <FindEventByQuery>b__0() { }

	// RVA: 0x4D5BF44 Offset: 0x4D5BF44 VA: 0x4D5BF44
	internal void <FindEventByQuery>b__1(CalendarMgr.AppCalendarEventWithOccurrencesInfo[] groups, CalendarMgr.Result result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_1 // TypeDefIndex: 27263
{

	// Fields
	public CalendarMgr.AppCalendarEventWithOccurrencesInfo[] groups; // 0x10

	// Methods

	// RVA: 0x4D5C3C8 Offset: 0x4D5C3C8 VA: 0x4D5C3C8
	public void .ctor() { }

	// RVA: 0x4D5C3D8 Offset: 0x4D5C3D8 VA: 0x4D5C3D8
	internal string <FindEventByQuery>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_2 // TypeDefIndex: 27264
{

	// Fields
	public CalendarMgr.AppCalendarEventInfo eventInfo; // 0x10

	// Methods

	// RVA: 0x4D5C3D0 Offset: 0x4D5C3D0 VA: 0x4D5C3D0
	public void .ctor() { }

	// RVA: 0x4D5C460 Offset: 0x4D5C460 VA: 0x4D5C460
	internal string <FindEventByQuery>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 27265
{

	// Fields
	public Action<CalendarMgr.Result> callback; // 0x10
	public bool requestPermissionIfNeeded; // 0x18
	public PermissionUtility.Permission permission; // 0x1C
	public int[] permissions; // 0x20
	public PermissionUtility.OnPermissionsResult <>9__1; // 0x28

	// Methods

	// RVA: 0x4D54858 Offset: 0x4D54858 VA: 0x4D54858
	public void .ctor() { }

	// RVA: 0x4D5C4BC Offset: 0x4D5C4BC VA: 0x4D5C4BC
	internal void <EnsurePermission>b__0(bool granted) { }

	// RVA: 0x4D5C62C Offset: 0x4D5C62C VA: 0x4D5C62C
	internal void <EnsurePermission>b__1(Dictionary<int, bool> results) { }
}
