// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class DateTimeUtil // TypeDefIndex: 38872
{

	// Fields
	public static readonly int SECONDS_DAILY; // 0x0
	public static readonly int SECONDS_HOUR; // 0x4
	public static readonly int SECONDS_MINUTE; // 0x8
	public static readonly int MICROSECONDS_PER_SECOND; // 0xC
	public static readonly int MILLISECONDS_PER_SECOND; // 0x10
	private const string TIME_FORMAT_MD = "{0:D2}.{1:D2}";
	private const string TIME_FORMAT_YMD = "{0:D2}.{1:D2}.{2:D2}";
	private const string TIME_FORMAT_HMS = "{0:D2}:{1:D2}:{2:D2}";
	private const string TIME_FORMAT_HM = "{0:D2}:{1:D2}";
	private const string TIME_FORMAT_MS = "{0:D2}:{1:D2}";
	private const string DAY_STRING = "TXT_IVENTORY_OUTEXPIRE_TIME_3";
	private const string MINUTES_AGO_STRING = "TXT_OB5_TIME_MINUTE";
	private const string HOURS_AGO_STRING = "TXT_OB5_TIME_HOUR";
	private const string DAYS_AGO_STRING = "TXT_OB5_TIME_WEEK";
	private const string ONE_WEEKS_AGO_STRING = "TXT_OB5_TIME_LONGTIME";
	private const string TODAY_STRING = "TXT_CHAT_TIME_TODAY";
	private const string YESTERDAY_STRING = "TXT_CHAT_TIME_YESTERDAY";
	private const string BEFORE_STRING = "TXT_CHAT_TIME_BEFORE";
	private const string TIME_DAYFORMAT = "{0}/{1} {2:D2}:{3:D2}";
	private static DateTime utcStartDataTime; // 0x18
	private static long serverTimeDelta; // 0x20
	private static ulong baseServerRealTime; // 0x28
	private static long timezone_offset_secs; // 0x30
	private static bool reportedHttpDate; // 0x38

	// Properties
	public static DateTime UTCStartDateTime { get; }

	// Methods

	// RVA: 0x717F1A4 Offset: 0x717F1A4 VA: 0x717F1A4
	public static DateTime get_UTCStartDateTime() { }

	// RVA: 0x717F30C Offset: 0x717F30C VA: 0x717F30C
	public static ulong GetCurrentLocalTimeStampSeconds() { }

	// RVA: 0x717F570 Offset: 0x717F570 VA: 0x717F570
	public static double GetCurrentLocalTimeStampMilliseconds() { }

	// RVA: 0x717F6B8 Offset: 0x717F6B8 VA: 0x717F6B8
	public static ulong GetCurrentTimeStamp() { }

	// RVA: 0x717F77C Offset: 0x717F77C VA: 0x717F77C
	public static ulong GetCurrentServerRealTime() { }

	// RVA: 0x717F84C Offset: 0x717F84C VA: 0x717F84C
	public static ulong GetNextDaysHourTimeStamp(int days, int hour, bool hasLimit) { }

	// RVA: 0x717FAE4 Offset: 0x717FAE4 VA: 0x717FAE4
	public static ulong GetToday4AMTimeStamp() { }

	// RVA: 0x717FEB8 Offset: 0x717FEB8 VA: 0x717FEB8
	public static ulong GetNext4AMTimeStamp() { }

	// RVA: 0x7180030 Offset: 0x7180030 VA: 0x7180030
	public static ulong GetCertain4AMTimeStamp(ulong timeStamp) { }

	// RVA: 0x71801D4 Offset: 0x71801D4 VA: 0x71801D4
	public static double GetCurrentTimeStampMilliseconds() { }

	// RVA: 0x717FA48 Offset: 0x717FA48 VA: 0x717FA48
	public static DateTime GetCurrentDateTime() { }

	// RVA: 0x71802A8 Offset: 0x71802A8 VA: 0x71802A8
	public static DateTime GetDateTime(ulong timestamp) { }

	// RVA: 0x7180374 Offset: 0x7180374 VA: 0x7180374
	public static DateTime GetDateTimeMs(ulong timestamp) { }

	// RVA: 0x7180440 Offset: 0x7180440 VA: 0x7180440
	public static DateTime GetDateTimeNowInStartUp() { }

	// RVA: 0x717F38C Offset: 0x717F38C VA: 0x717F38C
	public static DateTime GetDateTimeNow() { }

	// RVA: 0x71804A8 Offset: 0x71804A8 VA: 0x71804A8
	public static DateTime GetCurrentChinaStandardDateTime() { }

	// RVA: 0x7180644 Offset: 0x7180644 VA: 0x7180644
	public static DateTime GetRegionServerDateTime(long region_timezone_offset_secs) { }

	// RVA: 0x7180710 Offset: 0x7180710 VA: 0x7180710
	public static DateTime GetRegionServerDateTime() { }

	// RVA: 0x718078C Offset: 0x718078C VA: 0x718078C
	public static ulong GetRegionServerDateTimeStamp(long region_timezone_offset_secs, DateTime dateTime) { }

	// RVA: 0x718090C Offset: 0x718090C VA: 0x718090C
	public static void SetServerTimeDelta(ulong serverTime) { }

	// RVA: 0x7180B08 Offset: 0x7180B08 VA: 0x7180B08
	public static void TryReportFirstHttpDate(WWW www) { }

	// RVA: 0x718107C Offset: 0x718107C VA: 0x718107C
	public static void SetTimezoneOffset(long timezone_offset_secs) { }

	// RVA: 0x7181108 Offset: 0x7181108 VA: 0x7181108
	public static DateTime GetRegionTime(ulong timestamp) { }

	// RVA: 0x717F480 Offset: 0x717F480 VA: 0x717F480
	public static int ConvertDateTimeToTimeStamp(DateTime dateTime) { }

	// RVA: 0x71811B8 Offset: 0x71811B8 VA: 0x71811B8
	public static int ConvertDateTimeToTimeStampWithServerTimezone(DateTime dateTime) { }

	// RVA: 0x71812C4 Offset: 0x71812C4 VA: 0x71812C4
	public static long ConvertDateTimeToLongTimeStamp(DateTime dateTime) { }

	// RVA: 0x717F5E0 Offset: 0x717F5E0 VA: 0x717F5E0
	public static double ConvertDataTimeToTimsStampMilliseconds(DateTime dateTime) { }

	// RVA: 0x71813B4 Offset: 0x71813B4 VA: 0x71813B4
	public static DateTime CovertUtcDateTimeToCurrentTimeZoneDateTime(DateTime utcTime) { }

	// RVA: 0x718141C Offset: 0x718141C VA: 0x718141C
	public static string ConvertDateTimeToYMD(DateTime time) { }

	// RVA: 0x718151C Offset: 0x718151C VA: 0x718151C
	public static string ConvertDateTimeToYM(DateTime time) { }

	// RVA: 0x71815F8 Offset: 0x71815F8 VA: 0x71815F8
	public static string ConvertDateTimeToMD(DateTime time) { }

	// RVA: 0x71816D4 Offset: 0x71816D4 VA: 0x71816D4
	public static string ConvertDateTimeToHM(DateTime time) { }

	// RVA: 0x71817B0 Offset: 0x71817B0 VA: 0x71817B0
	public static string ConvertRecordTimeBySecond(ulong totalSecond) { }

	// RVA: 0x71818B8 Offset: 0x71818B8 VA: 0x71818B8
	public static void ConvertRecordTimeBySecondToDHMS(ulong totalSecond, out ulong day, out ulong hour, out ulong minute, out ulong second) { }

	// RVA: 0x7181978 Offset: 0x7181978 VA: 0x7181978
	public static DateTime CovertChinaStandardDateTimeToCurrentTimeZoneDateTime(DateTime chinaTime) { }

	// RVA: 0x7181AF4 Offset: 0x7181AF4 VA: 0x7181AF4
	public static DateTime CovertUtcDateTimeToChinaStandardDateTime(DateTime utcTime) { }

	// RVA: 0x7181A88 Offset: 0x7181A88 VA: 0x7181A88
	public static DateTime CovertChinaStandardDateTimeToUtcDateTime(DateTime chinaTime) { }

	// RVA: 0x7180520 Offset: 0x7180520 VA: 0x7180520
	public static DateTime CovertTimeSpanToChinaStandardDateTime(double timeSpan) { }

	// RVA: 0x717FC5C Offset: 0x717FC5C VA: 0x717FC5C
	public static DateTime CovertTimeSpanToDateTime(double timeSpan) { }

	// RVA: 0x7181B60 Offset: 0x7181B60 VA: 0x7181B60
	public static string FormatTimeStampItem(double timeStamp, bool isBefore = false) { }

	// RVA: 0x7181E00 Offset: 0x7181E00 VA: 0x7181E00
	public static string FormatTimeStampCD(double timeStamp, bool isBefore = false, bool needSec = true) { }

	// RVA: 0x7182590 Offset: 0x7182590 VA: 0x7182590
	public static string FormatShortTimeStampCDMSOnly(double timeStamp, bool showHour = false) { }

	// RVA: 0x7182AA4 Offset: 0x7182AA4 VA: 0x7182AA4
	public static string FormatShortTimeStampCDBySeconds(ulong seconds, bool showHour = false) { }

	// RVA: 0x7182FD4 Offset: 0x7182FD4 VA: 0x7182FD4
	public static string FormatSquadTreasureTimeStamp(double timeStamp) { }

	// RVA: 0x7182B14 Offset: 0x7182B14 VA: 0x7182B14
	public static string FormatShortTimeStampCD(double timeStamp, bool showHour = false) { }

	// RVA: 0x71831D8 Offset: 0x71831D8 VA: 0x71831D8
	public static string FormatShortTimeHMStampCD(double timeStamp, bool showHour = false) { }

	// RVA: 0x718377C Offset: 0x718377C VA: 0x718377C
	public static string FormatFuzzyTimeStampCD(double timeStamp, bool showHour = false) { }

	// RVA: 0x7183C5C Offset: 0x7183C5C VA: 0x7183C5C
	public static int GetCurrentWeekNum() { }

	// RVA: 0x7183DB8 Offset: 0x7183DB8 VA: 0x7183DB8
	public static string TimeStampCD(double timeStamp) { }

	// RVA: 0x7183E50 Offset: 0x7183E50 VA: 0x7183E50
	public static string ChatSendTime(ulong timeStamp) { }

	// RVA: 0x7184238 Offset: 0x7184238 VA: 0x7184238
	public static string ClanTrendSendTime(ulong timeStamp) { }

	// RVA: 0x7184694 Offset: 0x7184694 VA: 0x7184694
	public static bool IsBetweenStartEndTime(ulong startStamp, ulong endStamp, bool both0 = true) { }

	// RVA: 0x7184764 Offset: 0x7184764 VA: 0x7184764
	public static bool IsBetweenStartEndTime(ulong curStamp, ulong startStamp, ulong endStamp, bool both0 = true) { }

	// RVA: 0x71847A0 Offset: 0x71847A0 VA: 0x71847A0
	public static string ToString(DateTime dateTime, string formatStr) { }

	// RVA: 0x718487C Offset: 0x718487C VA: 0x718487C
	public static DateTime ConverToDateTime(string formatStr) { }

	// RVA: 0x7184944 Offset: 0x7184944 VA: 0x7184944
	public static uint GetTomorrowServerTimeOffset(int hour, bool adjust = false) { }

	// RVA: 0x7184C08 Offset: 0x7184C08 VA: 0x7184C08
	public static bool IsSameDay(ulong timeStamp1, ulong timeStamp2) { }

	// RVA: 0x7184D50 Offset: 0x7184D50 VA: 0x7184D50
	public static bool IsSameYear(long timeStamp1, long timeStamp2) { }

	// RVA: 0x7184E18 Offset: 0x7184E18 VA: 0x7184E18
	public static int GetDaysNumByDateTime(DateTime dateTime) { }

	// RVA: 0x7184EC0 Offset: 0x7184EC0 VA: 0x7184EC0
	public static void RecordKeyShowedToday(string key) { }

	// RVA: 0x7184F74 Offset: 0x7184F74 VA: 0x7184F74
	public static bool CheckKeyShowedToday(string key) { }

	// RVA: 0x7185048 Offset: 0x7185048 VA: 0x7185048
	public static bool IsTimestampExpired(ulong timestamp, ulong intervalSeconds, ulong lastTimestamp) { }

	// RVA: 0x71850FC Offset: 0x71850FC VA: 0x71850FC
	public static bool IsTimestampExpiredByDays(ulong timestamp, ulong intervalDays, ulong lastTimestamp) { }

	// RVA: 0x718522C Offset: 0x718522C VA: 0x718522C
	private static void .cctor() { }
}
