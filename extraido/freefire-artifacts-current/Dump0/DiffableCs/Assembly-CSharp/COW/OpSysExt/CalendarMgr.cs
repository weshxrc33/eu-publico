// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public class CalendarMgr : OpSysExt // TypeDefIndex: 32336
{

	// Fields
	private static CalendarMgr _I; // 0x0
	private OpSysExt.LongSeqPool<CalendarMgr.StringCallbackCall> _StringCallbacks; // 0x20
	private OpSysExt.LongSeqPool<CalendarMgr.EventCallbackCall> _EventCallbacks; // 0x28
	private OpSysExt.LongSeqPool<CalendarMgr.AppCalendarListCallbackCall> _AppCalendarListCallbacks; // 0x30
	private OpSysExt.LongSeqPool<CalendarMgr.AppCalendarEventOccurrenceListCallbackCall> _AppCalendarEventOccurrenceListCallbacks; // 0x38
	private OpSysExt.LongSeqPool<CalendarMgr.VoidCallbackCall> _VoidCallbacks; // 0x40
	private static string _DefaultCalendarColorArgb; // 0x8
	private static string _AndroidAppCalendarAccountName; // 0x10

	// Properties
	public static CalendarMgr I { get; }
	public static string DefaultCalendarColorArgb { get; }
	public static string AndroidAppCalendarAccountName { get; }

	// Methods

	// RVA: 0x55CCDF0 Offset: 0x55CCDF0 VA: 0x55CCDF0
	protected void .ctor() { }

	// RVA: 0x55CCFC4 Offset: 0x55CCFC4 VA: 0x55CCFC4
	public static CalendarMgr get_I() { }

	// RVA: 0x55CD0F0 Offset: 0x55CD0F0 VA: 0x55CD0F0 Slot: 4
	public virtual void Init(CalendarMgr.Options options) { }

	[IDTag(1)]
	// RVA: 0x55CD1E8 Offset: 0x55CD1E8 VA: 0x55CD1E8
	private static string ToJson(CalendarMgr.CalendarEventParams p) { }

	[IDTag(0)]
	// RVA: 0x55CD288 Offset: 0x55CD288 VA: 0x55CD288
	private static string ToJson(CalendarMgr.CalendarAccountParams p) { }

	[IDTag(3)]
	// RVA: 0x55CD328 Offset: 0x55CD328 VA: 0x55CD328
	private static string ToJson(CalendarMgr.CalendarAccountUpdateParams p) { }

	[IDTag(2)]
	// RVA: 0x55CD3C8 Offset: 0x55CD3C8 VA: 0x55CD3C8
	private static string ToJson(CalendarMgr.AppCalendarEventQueryParams p) { }

	// RVA: 0x55CD468 Offset: 0x55CD468 VA: 0x55CD468
	private static CalendarMgr.Result MakeResult(int code, string message) { }

	// RVA: 0x55CD540 Offset: 0x55CD540 VA: 0x55CD540
	private static bool TryValidateCalendarEventParams(CalendarMgr.CalendarEventParams p, out CalendarMgr.Result result) { }

	// RVA: 0x55CD68C Offset: 0x55CD68C VA: 0x55CD68C
	private void QueueStringResult(int errorCode, string errorMessage, long id, string result) { }

	// RVA: 0x55CDA78 Offset: 0x55CDA78 VA: 0x55CDA78
	private void QueueEventResult(int errorCode, string errorMessage, long id, string eventJson) { }

	// RVA: 0x55CDD5C Offset: 0x55CDD5C VA: 0x55CDD5C
	private void QueueVoidResult(int errorCode, string errorMessage, long id) { }

	// RVA: 0x55CDEC0 Offset: 0x55CDEC0 VA: 0x55CDEC0
	private void QueueAppCalendarListResult(int errorCode, string errorMessage, long id, string resultJson) { }

	// RVA: 0x55CE03C Offset: 0x55CE03C VA: 0x55CE03C
	private void QueueAppCalendarEventOccurrenceListResult(int errorCode, string errorMessage, long id, string resultJson) { }

	// RVA: 0x55CE1B8 Offset: 0x55CE1B8 VA: 0x55CE1B8
	private void RunStringRequest(long id, Action request) { }

	// RVA: 0x55CE314 Offset: 0x55CE314 VA: 0x55CE314
	private void RunEventRequest(long id, Action request) { }

	// RVA: 0x55CE470 Offset: 0x55CE470 VA: 0x55CE470
	private void RunVoidRequest(long id, Action request) { }

	// RVA: 0x55CE5B4 Offset: 0x55CE5B4 VA: 0x55CE5B4
	private void RunAppCalendarListRequest(long id, Action request) { }

	// RVA: 0x55CE710 Offset: 0x55CE710 VA: 0x55CE710
	private void RunAppCalendarEventOccurrenceListRequest(long id, Action request) { }

	// RVA: 0x55CE86C Offset: 0x55CE86C VA: 0x55CE86C
	public void AddCalendarEvent(CalendarMgr.CalendarEventParams parameters, Action<string, CalendarMgr.Result> callback) { }

	// RVA: 0x55CEBB4 Offset: 0x55CEBB4 VA: 0x55CEBB4
	public void GetCalendarEvent(string eventId, Action<CalendarMgr.CalendarEventParams, CalendarMgr.Result> callback) { }

	// RVA: 0x55CEDB4 Offset: 0x55CEDB4 VA: 0x55CEDB4
	public void UpdateCalendarEvent(string eventId, CalendarMgr.CalendarEventParams parameters, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x55CF114 Offset: 0x55CF114 VA: 0x55CF114
	public void DeleteCalendarEvent(string eventId, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x55CF314 Offset: 0x55CF314 VA: 0x55CF314
	public void CreateAppCalendar(CalendarMgr.CalendarAccountParams parameters, Action<string, CalendarMgr.Result> callback) { }

	// RVA: 0x55CF514 Offset: 0x55CF514 VA: 0x55CF514
	public void UpdateAppCalendar(CalendarMgr.CalendarAccountUpdateParams parameters, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x55CF714 Offset: 0x55CF714 VA: 0x55CF714
	public void DeleteAppCalendar(string calendarId, Action<CalendarMgr.Result> callback) { }

	// RVA: 0x55CF914 Offset: 0x55CF914 VA: 0x55CF914
	public void GetAllAppCalendars(Action<CalendarMgr.AppCalendarInfo[], CalendarMgr.Result> callback) { }

	// RVA: 0x55CFAFC Offset: 0x55CFAFC VA: 0x55CFAFC
	public void GetAllEventsAndOccurrencesInAppCalendar(CalendarMgr.AppCalendarEventQueryParams parameters, Action<CalendarMgr.AppCalendarEventWithOccurrencesInfo[], CalendarMgr.Result> callback) { }

	// RVA: 0x55CFD58 Offset: 0x55CFD58 VA: 0x55CFD58
	public static string get_DefaultCalendarColorArgb() { }

	// RVA: 0x55CFE04 Offset: 0x55CFE04 VA: 0x55CFE04
	public static string get_AndroidAppCalendarAccountName() { }

	// RVA: 0x55CFEB0 Offset: 0x55CFEB0 VA: 0x55CFEB0 Slot: 5
	public virtual void SetDefaultCalendarColorArgb(string colorArgb) { }

	// RVA: 0x55CFF7C Offset: 0x55CFF7C VA: 0x55CFF7C Slot: 6
	public virtual void SetAndroidAppCalendarAccountName(string accountName) { }

	// RVA: 0x55D0108 Offset: 0x55D0108 VA: 0x55D0108 Slot: 7
	public virtual void SetIOSEnhancedEventIdOptions(bool preferEnhancedEventId, bool lookupEnhancedEventId) { }

	// RVA: 0x55D003C Offset: 0x55D003C VA: 0x55D003C
	private static string NormalizeAndroidAppCalendarAccountName(string accountName) { }

	// RVA: 0x55D0180 Offset: 0x55D0180 VA: 0x55D0180 Slot: 8
	protected virtual void _AddCalendarEvent(long id, string json) { }

	// RVA: 0x55D0250 Offset: 0x55D0250 VA: 0x55D0250 Slot: 9
	protected virtual void _GetCalendarEvent(long id, string eventId) { }

	// RVA: 0x55D0320 Offset: 0x55D0320 VA: 0x55D0320 Slot: 10
	protected virtual void _UpdateCalendarEvent(long id, string eventId, string json) { }

	// RVA: 0x55D03E4 Offset: 0x55D03E4 VA: 0x55D03E4 Slot: 11
	protected virtual void _DeleteCalendarEvent(long id, string eventId) { }

	// RVA: 0x55D0494 Offset: 0x55D0494 VA: 0x55D0494 Slot: 12
	protected virtual void _CreateAppCalendar(long id, string json) { }

	// RVA: 0x55D0564 Offset: 0x55D0564 VA: 0x55D0564 Slot: 13
	protected virtual void _UpdateAppCalendar(long id, string json) { }

	// RVA: 0x55D0614 Offset: 0x55D0614 VA: 0x55D0614 Slot: 14
	protected virtual void _DeleteAppCalendar(long id, string calendarId) { }

	// RVA: 0x55D06C4 Offset: 0x55D06C4 VA: 0x55D06C4 Slot: 15
	protected virtual void _GetAllAppCalendars(long id) { }

	// RVA: 0x55D0784 Offset: 0x55D0784 VA: 0x55D0784 Slot: 16
	protected virtual void _GetAllEventsAndOccurrencesInAppCalendar(long id, string json) { }

	// RVA: 0x55CD808 Offset: 0x55CD808 VA: 0x55CD808
	private CalendarMgr.StringResultDispatch PrepareStringResult(int errorCode, string errorMessage, long id, string result) { }

	// RVA: 0x55CDC14 Offset: 0x55CDC14 VA: 0x55CDC14
	private static CalendarMgr.EventJsonResultDispatch PrepareEventJsonResult(int errorCode, string errorMessage, long id, string eventJson) { }

	// RVA: 0x55D0D74 Offset: 0x55D0D74 VA: 0x55D0D74
	private void DispatchPreparedStringResult(CalendarMgr.StringResultDispatch dispatch) { }

	// RVA: 0x55D1128 Offset: 0x55D1128 VA: 0x55D1128
	private void DispatchRawStringResult(int errorCode, string errorMessage, long id, string result) { }

	// RVA: 0x55D1278 Offset: 0x55D1278 VA: 0x55D1278
	private void DispatchPreparedEventJsonResult(CalendarMgr.EventJsonResultDispatch dispatch) { }

	// RVA: 0x55D12FC Offset: 0x55D12FC VA: 0x55D12FC
	private void DispatchCalendarEventResult(int errorCode, string errorMessage, long id, CalendarMgr.CalendarEventParams eventParams) { }

	// RVA: 0x55D0E30 Offset: 0x55D0E30 VA: 0x55D0E30
	private void DispatchAppCalendarListResult(int errorCode, string errorMessage, long id, CalendarMgr.AppCalendarInfo[] calendars) { }

	// RVA: 0x55D0FAC Offset: 0x55D0FAC VA: 0x55D0FAC
	private void DispatchAppCalendarEventOccurrencesResult(int errorCode, string errorMessage, long id, CalendarMgr.AppCalendarEventOccurrenceInfo[] occurrences) { }

	// RVA: 0x55D0BF4 Offset: 0x55D0BF4 VA: 0x55D0BF4
	private static CalendarMgr.CalendarEventParams ParseCalendarEventJson(string eventJson, ref int resultCode, ref string resultMessage) { }

	// RVA: 0x55D084C Offset: 0x55D084C VA: 0x55D084C
	private static CalendarMgr.AppCalendarInfo[] ParseAppCalendarListJson(string resultJson, ref int resultCode, ref string resultMessage) { }

	// RVA: 0x55D0A20 Offset: 0x55D0A20 VA: 0x55D0A20
	private static CalendarMgr.AppCalendarEventOccurrenceInfo[] ParseAppCalendarEventOccurrenceListJson(string resultJson, ref int resultCode, ref string resultMessage) { }

	// RVA: 0x55D144C Offset: 0x55D144C VA: 0x55D144C
	private void BuildEventsAndOccurrences(CalendarMgr.AppCalendarEventOccurrenceInfo[] occurrences, CalendarMgr.Result occurrenceResult, Action<CalendarMgr.AppCalendarEventWithOccurrencesInfo[], CalendarMgr.Result> callback) { }

	// RVA: 0x55D15DC Offset: 0x55D15DC VA: 0x55D15DC
	private static List<CalendarMgr.AppCalendarEventOccurrenceGroup> GroupOccurrencesByEventId(CalendarMgr.AppCalendarEventOccurrenceInfo[] occurrences) { }

	// RVA: 0x55D19A4 Offset: 0x55D19A4 VA: 0x55D19A4
	private void FetchEventsForOccurrenceGroups(List<CalendarMgr.AppCalendarEventOccurrenceGroup> groups, Action<CalendarMgr.AppCalendarEventWithOccurrencesInfo[], CalendarMgr.Result> callback) { }

	// RVA: 0x55D216C Offset: 0x55D216C VA: 0x55D216C
	private void LogParentEventLookupFailure(string eventId, CalendarMgr.Result result) { }

	// RVA: 0x55D23EC Offset: 0x55D23EC VA: 0x55D23EC
	private static bool AreAllEventIdsFinished(Dictionary<string, bool> finishedEventIds) { }

	// RVA: 0x55D25A4 Offset: 0x55D25A4 VA: 0x55D25A4
	private static CalendarMgr.Result BuildParentLookupFinalResult(Dictionary<string, CalendarMgr.AppCalendarEventInfo> eventInfos) { }

	// RVA: 0x55D1EDC Offset: 0x55D1EDC VA: 0x55D1EDC
	private static Dictionary<string, CalendarMgr.AppCalendarEventInfo> BuildPendingEventInfoById(List<CalendarMgr.AppCalendarEventOccurrenceGroup> groups) { }

	// RVA: 0x55D27F4 Offset: 0x55D27F4 VA: 0x55D27F4
	private static CalendarMgr.AppCalendarEventWithOccurrencesInfo[] BuildCompletedEventOccurrenceOutput(List<CalendarMgr.AppCalendarEventOccurrenceGroup> groups, Dictionary<string, CalendarMgr.AppCalendarEventInfo> eventInfos) { }

	// RVA: 0x55D2B28 Offset: 0x55D2B28 VA: 0x55D2B28
	private static CalendarMgr.AppCalendarEventInfo ToAppCalendarEventInfo(CalendarMgr.CalendarEventParams p, string fallbackEventId) { }

	// RVA: 0x55D2CF0 Offset: 0x55D2CF0 VA: 0x55D2CF0
	protected void DispatchVoidResult(int errorCode, string errorMessage, long id) { }

	// RVA: 0x55D1E10 Offset: 0x55D1E10 VA: 0x55D1E10
	private static string NormalizeNativeStringArg(string value) { }

	// RVA: 0x55D2E34 Offset: 0x55D2E34 VA: 0x55D2E34
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Result // TypeDefIndex: 32287
{

	// Fields
	public int Code; // 0x10
	public string Message; // 0x18

	// Properties
	public bool Ok { get; }

	// Methods

	// RVA: 0x55D2EA8 Offset: 0x55D2EA8 VA: 0x55D2EA8
	public bool get_Ok() { }

	// RVA: 0x55D2F10 Offset: 0x55D2F10 VA: 0x55D2F10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class ErrorCodes // TypeDefIndex: 32288
{

	// Fields
	public const int OK = 0;
	public const int MISSING_READ_PERMISSION = 1;
	public const int MISSING_WRITE_PERMISSION = 2;
	public const int EVENT_NOT_FOUND = 3;
	public const int APP_CALENDAR_NOT_FOUND = 4;
	public const int EMPTY_EVENT_ID = 5;
	public const int EMPTY_CALENDAR_ID = 6;
	public const int CALENDAR_ID_REQUIRED = 7;
	public const int DISPLAY_NAME_REQUIRED = 8;
	public const int INVALID_TIME_RANGE = 9;
	public const int NO_WRITABLE_CALENDAR = 10;
	public const int NO_CALENDAR_SOURCE = 11;
	public const int INVALID_PARAMETER = 12;
	public const int INVALID_JSON = 20;
	public const int SYSTEM_API_FAILED = 21;
	public const int INTERNAL_ERROR = 1000;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class ErrorMessages // TypeDefIndex: 32289
{

	// Fields
	public const string NOT_IMPLEMENTED = "not implemented";
	public const string INVALID_JSON = "invalid json";
	public const string INVALID_TIME_RANGE = "invalid time range";
	public const string INVALID_PARAMETER = "invalid parameter";
	public const string SYSTEM_API_FAILED = "system api failed";
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Options // TypeDefIndex: 32290
{

	// Fields
	public string AndroidAppCalendarAccountIdentifier; // 0x10
	public bool IOSPreferEnhancedEventId; // 0x18
	public bool IOSLookupEnhancedEventId; // 0x19

	// Methods

	// RVA: 0x55D2F18 Offset: 0x55D2F18 VA: 0x55D2F18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public enum RecurrencePeriod // TypeDefIndex: 32291
{

	// Fields
	public int value__; // 0x0
	public const CalendarMgr.RecurrencePeriod None = 0;
	public const CalendarMgr.RecurrencePeriod Days = 1;
	public const CalendarMgr.RecurrencePeriod Weeks = 2;
	public const CalendarMgr.RecurrencePeriod Months = 3;
	public const CalendarMgr.RecurrencePeriod Years = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CalendarEventParams // TypeDefIndex: 32292
{

	// Fields
	public string title; // 0x10
	public string content; // 0x18
	public string deeplink; // 0x20
	public string deeplinkToApp; // 0x28
	public long startEpochSec; // 0x30
	public long endEpochSec; // 0x38
	public int[] notifyBeforeMins; // 0x40
	public int recurrenceInterval; // 0x48
	public CalendarMgr.RecurrencePeriod recurrencePeriod; // 0x4C
	public long recurrenceUntilEpochSec; // 0x50
	public int recurrenceCount; // 0x58
	public string calendarId; // 0x60
	public string eventId; // 0x68

	// Methods

	// RVA: 0x55D2F28 Offset: 0x55D2F28 VA: 0x55D2F28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CalendarAccountParams // TypeDefIndex: 32293
{

	// Fields
	public string displayName; // 0x10
	public string colorArgb; // 0x18

	// Methods

	// RVA: 0x55D2F30 Offset: 0x55D2F30 VA: 0x55D2F30
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class CalendarAccountUpdateParams // TypeDefIndex: 32294
{

	// Fields
	public string calendarId; // 0x10
	public string displayName; // 0x18
	public string colorArgb; // 0x20

	// Methods

	// RVA: 0x55D2F38 Offset: 0x55D2F38 VA: 0x55D2F38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppCalendarInfo // TypeDefIndex: 32295
{

	// Fields
	public string calendarId; // 0x10
	public string displayName; // 0x18
	public string colorArgb; // 0x20

	// Methods

	// RVA: 0x55D2F40 Offset: 0x55D2F40 VA: 0x55D2F40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppCalendarEventInfo // TypeDefIndex: 32296
{

	// Fields
	public string eventId; // 0x10
	public string calendarId; // 0x18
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

	// RVA: 0x55D2F48 Offset: 0x55D2F48 VA: 0x55D2F48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppCalendarEventOccurrenceInfo // TypeDefIndex: 32297
{

	// Fields
	public string eventId; // 0x10
	public string instanceId; // 0x18
	public string calendarId; // 0x20
	public long instanceStartEpochSec; // 0x28
	public long instanceEndEpochSec; // 0x30

	// Methods

	// RVA: 0x55D2F50 Offset: 0x55D2F50 VA: 0x55D2F50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppCalendarEventWithOccurrencesInfo // TypeDefIndex: 32298
{

	// Fields
	public CalendarMgr.AppCalendarEventInfo eventInfo; // 0x10
	public CalendarMgr.AppCalendarEventOccurrenceInfo[] occurrences; // 0x18

	// Methods

	// RVA: 0x55D2F58 Offset: 0x55D2F58 VA: 0x55D2F58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppCalendarEventQueryParams // TypeDefIndex: 32299
{

	// Fields
	public string calendarId; // 0x10
	public long startEpochSec; // 0x18
	public long endEpochSec; // 0x20

	// Methods

	// RVA: 0x55D2F60 Offset: 0x55D2F60 VA: 0x55D2F60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AppCalendarInfoList // TypeDefIndex: 32300
{

	// Fields
	public CalendarMgr.AppCalendarInfo[] items; // 0x10

	// Methods

	// RVA: 0x55D2F68 Offset: 0x55D2F68 VA: 0x55D2F68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AppCalendarEventOccurrenceInfoList // TypeDefIndex: 32301
{

	// Fields
	public CalendarMgr.AppCalendarEventOccurrenceInfo[] items; // 0x10

	// Methods

	// RVA: 0x55D2F70 Offset: 0x55D2F70 VA: 0x55D2F70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StringCallbackCall // TypeDefIndex: 32302
{

	// Fields
	public Action<string, CalendarMgr.Result> Callback; // 0x10

	// Methods

	// RVA: 0x55D2F78 Offset: 0x55D2F78 VA: 0x55D2F78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventCallbackCall // TypeDefIndex: 32303
{

	// Fields
	public Action<CalendarMgr.CalendarEventParams, CalendarMgr.Result> Callback; // 0x10

	// Methods

	// RVA: 0x55D2F80 Offset: 0x55D2F80 VA: 0x55D2F80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AppCalendarListCallbackCall // TypeDefIndex: 32304
{

	// Fields
	public Action<CalendarMgr.AppCalendarInfo[], CalendarMgr.Result> Callback; // 0x10

	// Methods

	// RVA: 0x55D2F88 Offset: 0x55D2F88 VA: 0x55D2F88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AppCalendarEventOccurrenceListCallbackCall // TypeDefIndex: 32305
{

	// Fields
	public Action<CalendarMgr.AppCalendarEventOccurrenceInfo[], CalendarMgr.Result> Callback; // 0x10

	// Methods

	// RVA: 0x55D2F90 Offset: 0x55D2F90 VA: 0x55D2F90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VoidCallbackCall // TypeDefIndex: 32306
{

	// Fields
	public Action<CalendarMgr.Result> Callback; // 0x10

	// Methods

	// RVA: 0x55D2F98 Offset: 0x55D2F98 VA: 0x55D2F98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum StringResultKind // TypeDefIndex: 32307
{

	// Fields
	public int value__; // 0x0
	public const CalendarMgr.StringResultKind RawString = 0;
	public const CalendarMgr.StringResultKind AppCalendarList = 1;
	public const CalendarMgr.StringResultKind AppCalendarEventOccurrenceList = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StringResultDispatch // TypeDefIndex: 32308
{

	// Fields
	public CalendarMgr.StringResultKind Kind; // 0x10
	public int ErrorCode; // 0x14
	public string ErrorMessage; // 0x18
	public long Id; // 0x20
	public string Result; // 0x28
	public CalendarMgr.AppCalendarInfo[] AppCalendars; // 0x30
	public CalendarMgr.AppCalendarEventOccurrenceInfo[] Occurrences; // 0x38

	// Methods

	// RVA: 0x55D2FA0 Offset: 0x55D2FA0 VA: 0x55D2FA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventJsonResultDispatch // TypeDefIndex: 32309
{

	// Fields
	public int ErrorCode; // 0x10
	public string ErrorMessage; // 0x18
	public long Id; // 0x20
	public CalendarMgr.CalendarEventParams EventParams; // 0x28

	// Methods

	// RVA: 0x55D2FA8 Offset: 0x55D2FA8 VA: 0x55D2FA8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AppCalendarEventOccurrenceGroup // TypeDefIndex: 32310
{

	// Fields
	public string EventId; // 0x10
	public List<CalendarMgr.AppCalendarEventOccurrenceInfo> Occurrences; // 0x18

	// Methods

	// RVA: 0x55D2FB0 Offset: 0x55D2FB0 VA: 0x55D2FB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : CalendarMgr // TypeDefIndex: 32317
{

	// Fields
	private const string FUNC_PREFIX = "OpSysExt_Calendar_";
	private static CalendarMgr.Impl_iOS.CalendarStringCallback _OnString; // 0x0
	private static CalendarMgr.Impl_iOS.CalendarEventJsonCallback _OnEventJson; // 0x8
	private static CalendarMgr.Impl_iOS.CalendarVoidCallback _OnVoid; // 0x10

	// Methods

	// RVA: 0x55D3960 Offset: 0x55D3960 VA: 0x55D3960
	private static extern void _SetCallback_StringResult(IntPtr p) { }

	// RVA: 0x55D3964 Offset: 0x55D3964 VA: 0x55D3964
	private static extern void _SetCallback_EventJsonResult(IntPtr p) { }

	// RVA: 0x55D3968 Offset: 0x55D3968 VA: 0x55D3968
	private static extern void _SetCallback_VoidResult(IntPtr p) { }

	// RVA: 0x55D396C Offset: 0x55D396C VA: 0x55D396C
	private static extern void _Add(long id, string json) { }

	// RVA: 0x55D39A4 Offset: 0x55D39A4 VA: 0x55D39A4
	private static extern void _Get(long id, string eventId) { }

	// RVA: 0x55D39DC Offset: 0x55D39DC VA: 0x55D39DC
	private static extern void _Update(long id, string eventId, string json) { }

	// RVA: 0x55D3A38 Offset: 0x55D3A38 VA: 0x55D3A38
	private static extern void _DeleteEvent(long id, string eventId) { }

	// RVA: 0x55D3A70 Offset: 0x55D3A70 VA: 0x55D3A70
	private static extern void _CreateCal(long id, string json) { }

	// RVA: 0x55D3AA8 Offset: 0x55D3AA8 VA: 0x55D3AA8
	private static extern void _UpdateCal(long id, string json) { }

	// RVA: 0x55D3AE0 Offset: 0x55D3AE0 VA: 0x55D3AE0
	private static extern void _DeleteCal(long id, string calendarId) { }

	// RVA: 0x55D3B18 Offset: 0x55D3B18 VA: 0x55D3B18
	private static extern void _GetAllCalendars(long id) { }

	// RVA: 0x55D3B1C Offset: 0x55D3B1C VA: 0x55D3B1C
	private static extern void _GetAllEventsAndOccurrences(long id, string json) { }

	// RVA: 0x55D3B54 Offset: 0x55D3B54 VA: 0x55D3B54
	private static extern void _SetDefaultCalendarColorArgb(string colorArgb) { }

	// RVA: 0x55D3B7C Offset: 0x55D3B7C VA: 0x55D3B7C
	private static extern void _SetEnhancedEventIdOptions(int preferEnhancedEventId, int lookupEnhancedEventId) { }

	// RVA: 0x55D3B80 Offset: 0x55D3B80 VA: 0x55D3B80
	private static void EnsureCallbacks() { }

	[MonoPInvokeCallback]
	// RVA: 0x55D30D4 Offset: 0x55D30D4 VA: 0x55D30D4
	private static void _CbString(int errorCode, string errorMessage, long id, string result) { }

	[MonoPInvokeCallback]
	// RVA: 0x55D33E4 Offset: 0x55D33E4 VA: 0x55D33E4
	private static void _CbEventJson(int errorCode, string errorMessage, long id, string eventJson) { }

	[MonoPInvokeCallback]
	// RVA: 0x55D36EC Offset: 0x55D36EC VA: 0x55D36EC
	private static void _CbVoid(int errorCode, string errorMessage, long id) { }

	// RVA: 0x55D40EC Offset: 0x55D40EC VA: 0x55D40EC Slot: 8
	protected override void _AddCalendarEvent(long id, string json) { }

	// RVA: 0x55D4184 Offset: 0x55D4184 VA: 0x55D4184 Slot: 9
	protected override void _GetCalendarEvent(long id, string eventId) { }

	// RVA: 0x55D421C Offset: 0x55D421C VA: 0x55D421C Slot: 10
	protected override void _UpdateCalendarEvent(long id, string eventId, string json) { }

	// RVA: 0x55D42D4 Offset: 0x55D42D4 VA: 0x55D42D4 Slot: 11
	protected override void _DeleteCalendarEvent(long id, string eventId) { }

	// RVA: 0x55D436C Offset: 0x55D436C VA: 0x55D436C Slot: 12
	protected override void _CreateAppCalendar(long id, string json) { }

	// RVA: 0x55D4404 Offset: 0x55D4404 VA: 0x55D4404 Slot: 13
	protected override void _UpdateAppCalendar(long id, string json) { }

	// RVA: 0x55D449C Offset: 0x55D449C VA: 0x55D449C Slot: 14
	protected override void _DeleteAppCalendar(long id, string calendarId) { }

	// RVA: 0x55D4534 Offset: 0x55D4534 VA: 0x55D4534 Slot: 15
	protected override void _GetAllAppCalendars(long id) { }

	// RVA: 0x55D45A0 Offset: 0x55D45A0 VA: 0x55D45A0 Slot: 16
	protected override void _GetAllEventsAndOccurrencesInAppCalendar(long id, string json) { }

	// RVA: 0x55D4638 Offset: 0x55D4638 VA: 0x55D4638 Slot: 5
	public override void SetDefaultCalendarColorArgb(string colorArgb) { }

	// RVA: 0x55D4704 Offset: 0x55D4704 VA: 0x55D4704 Slot: 6
	public override void SetAndroidAppCalendarAccountName(string accountName) { }

	// RVA: 0x55D4774 Offset: 0x55D4774 VA: 0x55D4774 Slot: 7
	public override void SetIOSEnhancedEventIdOptions(bool preferEnhancedEventId, bool lookupEnhancedEventId) { }

	// RVA: 0x55D480C Offset: 0x55D480C VA: 0x55D480C
	public void .ctor() { }

	// RVA: 0x55D4894 Offset: 0x55D4894 VA: 0x55D4894
	public void <>iFixBaseProxy__AddCalendarEvent(long P0, string P1) { }

	// RVA: 0x55D489C Offset: 0x55D489C VA: 0x55D489C
	public void <>iFixBaseProxy__GetCalendarEvent(long P0, string P1) { }

	// RVA: 0x55D48A4 Offset: 0x55D48A4 VA: 0x55D48A4
	public void <>iFixBaseProxy__UpdateCalendarEvent(long P0, string P1, string P2) { }

	// RVA: 0x55D48AC Offset: 0x55D48AC VA: 0x55D48AC
	public void <>iFixBaseProxy__DeleteCalendarEvent(long P0, string P1) { }

	// RVA: 0x55D48B4 Offset: 0x55D48B4 VA: 0x55D48B4
	public void <>iFixBaseProxy__CreateAppCalendar(long P0, string P1) { }

	// RVA: 0x55D48BC Offset: 0x55D48BC VA: 0x55D48BC
	public void <>iFixBaseProxy__UpdateAppCalendar(long P0, string P1) { }

	// RVA: 0x55D48C4 Offset: 0x55D48C4 VA: 0x55D48C4
	public void <>iFixBaseProxy__DeleteAppCalendar(long P0, string P1) { }

	// RVA: 0x55D48CC Offset: 0x55D48CC VA: 0x55D48CC
	public void <>iFixBaseProxy__GetAllAppCalendars(long P0) { }

	// RVA: 0x55D48D4 Offset: 0x55D48D4 VA: 0x55D48D4
	public void <>iFixBaseProxy__GetAllEventsAndOccurrencesInAppCalendar(long P0, string P1) { }

	// RVA: 0x55D48DC Offset: 0x55D48DC VA: 0x55D48DC
	public void <>iFixBaseProxy_SetDefaultCalendarColorArgb(string P0) { }

	// RVA: 0x55D48E4 Offset: 0x55D48E4 VA: 0x55D48E4
	public void <>iFixBaseProxy_SetAndroidAppCalendarAccountName(string P0) { }

	// RVA: 0x55D48EC Offset: 0x55D48EC VA: 0x55D48EC
	public void <>iFixBaseProxy_SetIOSEnhancedEventIdOptions(bool P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class CalendarStringCallback : MulticastDelegate // TypeDefIndex: 32311
{

	// Methods

	// RVA: 0x55D3EE8 Offset: 0x55D3EE8 VA: 0x55D3EE8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55D49F4 Offset: 0x55D49F4 VA: 0x55D49F4 Slot: 13
	public virtual void Invoke(int errorCode, string errorMessage, long id, string result);

	// RVA: 0x55D4A08 Offset: 0x55D4A08 VA: 0x55D4A08 Slot: 14
	public virtual IAsyncResult BeginInvoke(int errorCode, string errorMessage, long id, string result, AsyncCallback callback, object object);

	// RVA: 0x55D4AFC Offset: 0x55D4AFC VA: 0x55D4AFC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class CalendarEventJsonCallback : MulticastDelegate // TypeDefIndex: 32312
{

	// Methods

	// RVA: 0x55D3F8C Offset: 0x55D3F8C VA: 0x55D3F8C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55D4C08 Offset: 0x55D4C08 VA: 0x55D4C08 Slot: 13
	public virtual void Invoke(int errorCode, string errorMessage, long id, string eventJson);

	// RVA: 0x55D4C1C Offset: 0x55D4C1C VA: 0x55D4C1C Slot: 14
	public virtual IAsyncResult BeginInvoke(int errorCode, string errorMessage, long id, string eventJson, AsyncCallback callback, object object);

	// RVA: 0x55D4D10 Offset: 0x55D4D10 VA: 0x55D4D10 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class CalendarVoidCallback : MulticastDelegate // TypeDefIndex: 32313
{

	// Methods

	// RVA: 0x55D4030 Offset: 0x55D4030 VA: 0x55D4030
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55D4DEC Offset: 0x55D4DEC VA: 0x55D4DEC Slot: 13
	public virtual void Invoke(int errorCode, string errorMessage, long id);

	// RVA: 0x55D4E00 Offset: 0x55D4E00 VA: 0x55D4E00 Slot: 14
	public virtual IAsyncResult BeginInvoke(int errorCode, string errorMessage, long id, AsyncCallback callback, object object);

	// RVA: 0x55D4EF0 Offset: 0x55D4EF0 VA: 0x55D4EF0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 32314
{

	// Fields
	public CalendarMgr.Impl_iOS mgr; // 0x10
	public CalendarMgr.StringResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D40D4 Offset: 0x55D40D4 VA: 0x55D40D4
	public void .ctor() { }

	// RVA: 0x55D4EFC Offset: 0x55D4EFC VA: 0x55D4EFC
	internal void <_CbString>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 32315
{

	// Fields
	public CalendarMgr.Impl_iOS mgr; // 0x10
	public CalendarMgr.EventJsonResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D40DC Offset: 0x55D40DC VA: 0x55D40DC
	public void .ctor() { }

	// RVA: 0x55D4F20 Offset: 0x55D4F20 VA: 0x55D4F20
	internal void <_CbEventJson>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 32316
{

	// Fields
	public CalendarMgr.Impl_iOS mgr; // 0x10
	public int errorCode; // 0x18
	public string messageCopy; // 0x20
	public long id; // 0x28

	// Methods

	// RVA: 0x55D40E4 Offset: 0x55D40E4 VA: 0x55D40E4
	public void .ctor() { }

	// RVA: 0x55D4F44 Offset: 0x55D4F44 VA: 0x55D4F44
	internal void <_CbVoid>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 32318
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public CalendarMgr.StringResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D4F6C Offset: 0x55D4F6C VA: 0x55D4F6C
	public void .ctor() { }

	// RVA: 0x55D4F74 Offset: 0x55D4F74 VA: 0x55D4F74
	internal void <QueueStringResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 32319
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public CalendarMgr.EventJsonResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D4F98 Offset: 0x55D4F98 VA: 0x55D4F98
	public void .ctor() { }

	// RVA: 0x55D4FA0 Offset: 0x55D4FA0 VA: 0x55D4FA0
	internal void <QueueEventResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 32320
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public int errorCode; // 0x18
	public string messageCopy; // 0x20
	public long id; // 0x28

	// Methods

	// RVA: 0x55D4FC4 Offset: 0x55D4FC4 VA: 0x55D4FC4
	public void .ctor() { }

	// RVA: 0x55D4FCC Offset: 0x55D4FCC VA: 0x55D4FCC
	internal void <QueueVoidResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 32321
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public CalendarMgr.StringResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D4FF4 Offset: 0x55D4FF4 VA: 0x55D4FF4
	public void .ctor() { }

	// RVA: 0x55D4FFC Offset: 0x55D4FFC VA: 0x55D4FFC
	internal void <QueueAppCalendarListResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 32322
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public CalendarMgr.StringResultDispatch dispatch; // 0x18

	// Methods

	// RVA: 0x55D5020 Offset: 0x55D5020 VA: 0x55D5020
	public void .ctor() { }

	// RVA: 0x55D5028 Offset: 0x55D5028 VA: 0x55D5028
	internal void <QueueAppCalendarEventOccurrenceListResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 32323
{

	// Fields
	public Action<string, CalendarMgr.Result> callback; // 0x10
	public CalendarMgr <>4__this; // 0x18
	public long id; // 0x20
	public CalendarMgr.CalendarEventParams parameters; // 0x28

	// Methods

	// RVA: 0x55D504C Offset: 0x55D504C VA: 0x55D504C
	public void .ctor() { }

	// RVA: 0x55D5054 Offset: 0x55D5054 VA: 0x55D5054
	internal void <AddCalendarEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_1 // TypeDefIndex: 32324
{

	// Fields
	public CalendarMgr.Result resultCopy; // 0x10
	public CalendarMgr.<>c__DisplayClass49_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x55D5110 Offset: 0x55D5110 VA: 0x55D5110
	public void .ctor() { }

	// RVA: 0x55D5118 Offset: 0x55D5118 VA: 0x55D5118
	internal void <AddCalendarEvent>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 32325
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18
	public string eventId; // 0x20

	// Methods

	// RVA: 0x55D518C Offset: 0x55D518C VA: 0x55D518C
	public void .ctor() { }

	// RVA: 0x55D5194 Offset: 0x55D5194 VA: 0x55D5194
	internal void <GetCalendarEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 32326
{

	// Fields
	public Action<CalendarMgr.Result> callback; // 0x10
	public CalendarMgr <>4__this; // 0x18
	public long id; // 0x20
	public string eventId; // 0x28
	public CalendarMgr.CalendarEventParams parameters; // 0x30

	// Methods

	// RVA: 0x55D5250 Offset: 0x55D5250 VA: 0x55D5250
	public void .ctor() { }

	// RVA: 0x55D5258 Offset: 0x55D5258 VA: 0x55D5258
	internal void <UpdateCalendarEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_1 // TypeDefIndex: 32327
{

	// Fields
	public CalendarMgr.Result resultCopy; // 0x10
	public CalendarMgr.<>c__DisplayClass51_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x55D530C Offset: 0x55D530C VA: 0x55D530C
	public void .ctor() { }

	// RVA: 0x55D5314 Offset: 0x55D5314 VA: 0x55D5314
	internal void <UpdateCalendarEvent>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 32328
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18
	public string eventId; // 0x20

	// Methods

	// RVA: 0x55D5348 Offset: 0x55D5348 VA: 0x55D5348
	public void .ctor() { }

	// RVA: 0x55D5350 Offset: 0x55D5350 VA: 0x55D5350
	internal void <DeleteCalendarEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 32329
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18
	public CalendarMgr.CalendarAccountParams parameters; // 0x20

	// Methods

	// RVA: 0x55D540C Offset: 0x55D540C VA: 0x55D540C
	public void .ctor() { }

	// RVA: 0x55D5414 Offset: 0x55D5414 VA: 0x55D5414
	internal void <CreateAppCalendar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 32330
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18
	public CalendarMgr.CalendarAccountUpdateParams parameters; // 0x20

	// Methods

	// RVA: 0x55D54D0 Offset: 0x55D54D0 VA: 0x55D54D0
	public void .ctor() { }

	// RVA: 0x55D54D8 Offset: 0x55D54D8 VA: 0x55D54D8
	internal void <UpdateAppCalendar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 32331
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18
	public string calendarId; // 0x20

	// Methods

	// RVA: 0x55D5598 Offset: 0x55D5598 VA: 0x55D5598
	public void .ctor() { }

	// RVA: 0x55D55A0 Offset: 0x55D55A0 VA: 0x55D55A0
	internal void <DeleteAppCalendar>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 32332
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public long id; // 0x18

	// Methods

	// RVA: 0x55D5660 Offset: 0x55D5660 VA: 0x55D5660
	public void .ctor() { }

	// RVA: 0x55D5668 Offset: 0x55D5668 VA: 0x55D5668
	internal void <GetAllAppCalendars>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 32333
{

	// Fields
	public CalendarMgr <>4__this; // 0x10
	public Action<CalendarMgr.AppCalendarEventWithOccurrencesInfo[], CalendarMgr.Result> callback; // 0x18
	public long id; // 0x20
	public CalendarMgr.AppCalendarEventQueryParams parameters; // 0x28

	// Methods

	// RVA: 0x55D56AC Offset: 0x55D56AC VA: 0x55D56AC
	public void .ctor() { }

	// RVA: 0x55D56B4 Offset: 0x55D56B4 VA: 0x55D56B4
	internal void <GetAllEventsAndOccurrencesInAppCalendar>b__0(CalendarMgr.AppCalendarEventOccurrenceInfo[] occurrences, CalendarMgr.Result result) { }

	// RVA: 0x55D56D8 Offset: 0x55D56D8 VA: 0x55D56D8
	internal void <GetAllEventsAndOccurrencesInAppCalendar>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_0 // TypeDefIndex: 32334
{

	// Fields
	public object syncRoot; // 0x10
	public bool callbackSent; // 0x18
	public Dictionary<string, bool> finishedPerEventId; // 0x20
	public Dictionary<string, CalendarMgr.AppCalendarEventInfo> eventInfosPerEventIds; // 0x28
	public List<CalendarMgr.AppCalendarEventOccurrenceGroup> groups; // 0x30
	public CalendarMgr <>4__this; // 0x38
	public Action<CalendarMgr.AppCalendarEventWithOccurrencesInfo[], CalendarMgr.Result> callback; // 0x40

	// Methods

	// RVA: 0x55D5798 Offset: 0x55D5798 VA: 0x55D5798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass91_1 // TypeDefIndex: 32335
{

	// Fields
	public string eventId; // 0x10
	public CalendarMgr.<>c__DisplayClass91_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x55D57A0 Offset: 0x55D57A0 VA: 0x55D57A0
	public void .ctor() { }

	// RVA: 0x55D57A8 Offset: 0x55D57A8 VA: 0x55D57A8
	internal void <FetchEventsForOccurrenceGroups>b__0(CalendarMgr.CalendarEventParams eventParams, CalendarMgr.Result result) { }
}
