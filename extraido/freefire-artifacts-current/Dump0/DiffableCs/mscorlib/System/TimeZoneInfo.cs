// Dll : mscorlib.dll
// Namespace: System
[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
[Serializable]
public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback // TypeDefIndex: 39925
{

	// Fields
	private readonly string _id; // 0x10
	private readonly string _displayName; // 0x18
	private readonly string _standardDisplayName; // 0x20
	private readonly string _daylightDisplayName; // 0x28
	private readonly TimeSpan _baseUtcOffset; // 0x30
	private readonly bool _supportsDaylightSavingTime; // 0x38
	private readonly TimeZoneInfo.AdjustmentRule[] _adjustmentRules; // 0x40
	private static readonly TimeZoneInfo s_utcTimeZone; // 0x0
	private static TimeZoneInfo.CachedData s_cachedData; // 0x8
	private static readonly DateTime s_maxDateOnly; // 0x10
	private static readonly DateTime s_minDateOnly; // 0x18
	private static readonly TimeSpan MaxOffset; // 0x20
	private static readonly TimeSpan MinOffset; // 0x28

	// Properties
	public string DisplayName { get; }
	public string StandardName { get; }
	public string DaylightName { get; }
	public TimeSpan BaseUtcOffset { get; }
	public bool SupportsDaylightSavingTime { get; }
	public static TimeZoneInfo Local { get; }
	public static TimeZoneInfo Utc { get; }

	// Methods

	// RVA: 0x8AC25A0 Offset: 0x8AC25A0 VA: 0x8AC25A0
	private void .ctor(byte[] data, string id, bool dstDisabled) { }

	// RVA: 0x8AC36E4 Offset: 0x8AC36E4 VA: 0x8AC36E4
	public TimeZoneInfo.AdjustmentRule[] GetAdjustmentRules() { }

	// RVA: 0x8AC3D0C Offset: 0x8AC3D0C VA: 0x8AC3D0C
	private static TimeZoneInfo GetLocalTimeZone(TimeZoneInfo.CachedData cachedData) { }

	// RVA: 0x8AC3F54 Offset: 0x8AC3F54 VA: 0x8AC3F54
	private static bool TryGetLocalTzFile(out byte[] rawData, out string id) { }

	// RVA: 0x8AC41F4 Offset: 0x8AC41F4 VA: 0x8AC41F4
	private static string GetTzEnvironmentVariable() { }

	// RVA: 0x8AC428C Offset: 0x8AC428C VA: 0x8AC428C
	private static bool TryLoadTzFile(string tzFilePath, ref byte[] rawData, ref string id) { }

	// RVA: 0x8AC46B0 Offset: 0x8AC46B0 VA: 0x8AC46B0
	private static string FindTimeZoneIdUsingReadLink(string tzFilePath) { }

	// RVA: 0x8AC4AB8 Offset: 0x8AC4AB8 VA: 0x8AC4AB8
	private static string GetDirectoryEntryFullPath(ref Interop.Sys.DirectoryEntry dirent, string currentPath) { }

	// RVA: 0x8AC4C78 Offset: 0x8AC4C78 VA: 0x8AC4C78
	private static void EnumerateFilesRecursively(string path, Predicate<string> condition) { }

	// RVA: 0x8AC47E8 Offset: 0x8AC47E8 VA: 0x8AC47E8
	private static string FindTimeZoneId(byte[] rawData) { }

	// RVA: 0x8AC5438 Offset: 0x8AC5438 VA: 0x8AC5438
	private static bool CompareTimeZoneFile(string filePath, byte[] buffer, byte[] rawData) { }

	// RVA: 0x8AC3D74 Offset: 0x8AC3D74 VA: 0x8AC3D74
	private static TimeZoneInfo GetLocalTimeZoneFromTzFile() { }

	// RVA: 0x8AC588C Offset: 0x8AC588C VA: 0x8AC588C
	private static TimeZoneInfo GetTimeZoneFromTzData(byte[] rawData, string id) { }

	// RVA: 0x8AC446C Offset: 0x8AC446C VA: 0x8AC446C
	private static string GetTimeZoneDirectory() { }

	// RVA: 0x8AC6068 Offset: 0x8AC6068 VA: 0x8AC6068
	internal static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst) { }

	// RVA: 0x8AC315C Offset: 0x8AC315C VA: 0x8AC315C
	private static void TZif_GenerateAdjustmentRules(out TimeZoneInfo.AdjustmentRule[] rules, TimeSpan baseUtcOffset, DateTime[] dts, byte[] typeOfLocalTime, TimeZoneInfo.TZifType[] transitionType, bool[] StandardTime, bool[] GmtTime, string futureTransitionsPosixFormat) { }

	// RVA: 0x8AC652C Offset: 0x8AC652C VA: 0x8AC652C
	private static void TZif_GenerateAdjustmentRule(ref int index, TimeSpan timeZoneBaseUtcOffset, List<TimeZoneInfo.AdjustmentRule> rulesList, DateTime[] dts, byte[] typeOfLocalTime, TimeZoneInfo.TZifType[] transitionTypes, bool[] StandardTime, bool[] GmtTime, string futureTransitionsPosixFormat) { }

	// RVA: 0x8AC7014 Offset: 0x8AC7014 VA: 0x8AC7014
	private static TimeSpan TZif_CalculateTransitionOffsetFromBase(TimeSpan transitionOffset, TimeSpan timeZoneBaseUtcOffset) { }

	// RVA: 0x8AC6F68 Offset: 0x8AC6F68 VA: 0x8AC6F68
	private static TimeZoneInfo.TZifType TZif_GetEarlyDateTransitionType(TimeZoneInfo.TZifType[] transitionTypes) { }

	// RVA: 0x8AC75CC Offset: 0x8AC75CC VA: 0x8AC75CC
	private static TimeZoneInfo.AdjustmentRule TZif_CreateAdjustmentRuleForPosixFormat(string posixFormat, DateTime startTransitionDate, TimeSpan timeZoneBaseUtcOffset) { }

	// RVA: 0x8AC7CF0 Offset: 0x8AC7CF0 VA: 0x8AC7CF0
	private static Nullable<TimeSpan> TZif_ParseOffsetString(string offset) { }

	// RVA: 0x8AC817C Offset: 0x8AC817C VA: 0x8AC817C
	private static DateTime ParseTimeOfDay(string time) { }

	// RVA: 0x8AC7EFC Offset: 0x8AC7EFC VA: 0x8AC7EFC
	private static TimeZoneInfo.TransitionTime TZif_CreateTransitionTimeFromPosixRule(string date, string time) { }

	// RVA: 0x8AC866C Offset: 0x8AC866C VA: 0x8AC866C
	private static void TZif_ParseJulianDay(string date, out int month, out int day) { }

	// RVA: 0x8AC8400 Offset: 0x8AC8400 VA: 0x8AC8400
	private static bool TZif_ParseMDateRule(string dateRule, out int month, out int week, out DayOfWeek dayOfWeek) { }

	// RVA: 0x8AC7A68 Offset: 0x8AC7A68 VA: 0x8AC7A68
	private static bool TZif_ParsePosixFormat(string posixFormat, out string standardName, out string standardOffset, out string daylightSavingsName, out string daylightSavingsOffset, out string start, out string startTime, out string end, out string endTime) { }

	// RVA: 0x8AC8840 Offset: 0x8AC8840 VA: 0x8AC8840
	private static string TZif_ParsePosixName(string posixFormat, ref int index) { }

	// RVA: 0x8AC8ABC Offset: 0x8AC8ABC VA: 0x8AC8ABC
	private static string TZif_ParsePosixOffset(string posixFormat, ref int index) { }

	// RVA: 0x8AC8C04 Offset: 0x8AC8C04 VA: 0x8AC8C04
	private static void TZif_ParsePosixDateTime(string posixFormat, ref int index, out string date, out string time) { }

	// RVA: 0x8AC8DCC Offset: 0x8AC8DCC VA: 0x8AC8DCC
	private static string TZif_ParsePosixDate(string posixFormat, ref int index) { }

	// RVA: 0x8AC8F14 Offset: 0x8AC8F14 VA: 0x8AC8F14
	private static string TZif_ParsePosixTime(string posixFormat, ref int index) { }

	// RVA: 0x8AC8D14 Offset: 0x8AC8D14 VA: 0x8AC8D14
	private static string TZif_ParsePosixString(string posixFormat, ref int index, Func<char, bool> breakCondition) { }

	// RVA: 0x8AC30F4 Offset: 0x8AC30F4 VA: 0x8AC30F4
	private static string TZif_GetZoneAbbreviation(string zoneAbbreviations, int index) { }

	// RVA: 0x8AC905C Offset: 0x8AC905C VA: 0x8AC905C
	private static int TZif_ToInt32(byte[] value, int startIndex) { }

	// RVA: 0x8AC9090 Offset: 0x8AC9090 VA: 0x8AC9090
	private static long TZif_ToInt64(byte[] value, int startIndex) { }

	// RVA: 0x8AC90C4 Offset: 0x8AC90C4 VA: 0x8AC90C4
	private static long TZif_ToUnixTime(byte[] value, int startIndex, TimeZoneInfo.TZVersion version) { }

	// RVA: 0x8AC91AC Offset: 0x8AC91AC VA: 0x8AC91AC
	private static DateTime TZif_UnixTimeToDateTime(long unixTime) { }

	// RVA: 0x8AC2B14 Offset: 0x8AC2B14 VA: 0x8AC2B14
	private static void TZif_ParseRaw(byte[] data, out TimeZoneInfo.TZifHead t, out DateTime[] dts, out byte[] typeOfLocalTime, out TimeZoneInfo.TZifType[] transitionType, out string zoneAbbreviations, out bool[] StandardTime, out bool[] GmtTime, out string futureTransitionsPosixFormat) { }

	// RVA: 0x8AC9608 Offset: 0x8AC9608 VA: 0x8AC9608
	public string get_DisplayName() { }

	// RVA: 0x8AC9674 Offset: 0x8AC9674 VA: 0x8AC9674
	public string get_StandardName() { }

	// RVA: 0x8AC96E0 Offset: 0x8AC96E0 VA: 0x8AC96E0
	public string get_DaylightName() { }

	// RVA: 0x8AC974C Offset: 0x8AC974C VA: 0x8AC974C
	public TimeSpan get_BaseUtcOffset() { }

	// RVA: 0x8AC9754 Offset: 0x8AC9754 VA: 0x8AC9754
	public bool get_SupportsDaylightSavingTime() { }

	// RVA: 0x8AC975C Offset: 0x8AC975C VA: 0x8AC975C
	private TimeZoneInfo.AdjustmentRule GetPreviousAdjustmentRule(TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex) { }

	// RVA: 0x8AC9894 Offset: 0x8AC9894 VA: 0x8AC9894
	public TimeSpan GetUtcOffset(DateTime dateTime) { }

	// RVA: 0x8AC9D58 Offset: 0x8AC9D58 VA: 0x8AC9D58
	internal static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x8AC9E4C Offset: 0x8AC9E4C VA: 0x8AC9E4C
	internal TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x8AC990C Offset: 0x8AC990C VA: 0x8AC990C
	private TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags, TimeZoneInfo.CachedData cachedData) { }

	// RVA: 0x8AC9F88 Offset: 0x8AC9F88 VA: 0x8AC9F88
	internal static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags) { }

	// RVA: 0x8ACA2B0 Offset: 0x8ACA2B0 VA: 0x8ACA2B0
	private static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags, TimeZoneInfo.CachedData cachedData) { }

	// RVA: 0x8ACB89C Offset: 0x8ACB89C VA: 0x8ACB89C
	internal static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x8ACB9D0 Offset: 0x8ACB9D0 VA: 0x8ACB9D0 Slot: 4
	public bool Equals(TimeZoneInfo other) { }

	// RVA: 0x8ACBBC4 Offset: 0x8ACBBC4 VA: 0x8ACBBC4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8ACBC5C Offset: 0x8ACBC5C VA: 0x8ACBC5C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8ACBA24 Offset: 0x8ACBA24 VA: 0x8ACBA24
	public bool HasSameRules(TimeZoneInfo other) { }

	// RVA: 0x8AC6170 Offset: 0x8AC6170 VA: 0x8AC6170
	public static TimeZoneInfo get_Local() { }

	// RVA: 0x8ACBF64 Offset: 0x8ACBF64 VA: 0x8ACBF64 Slot: 3
	public override string ToString() { }

	// RVA: 0x8ACBFD0 Offset: 0x8ACBFD0 VA: 0x8ACBFD0
	public static TimeZoneInfo get_Utc() { }

	// RVA: 0x8ACC04C Offset: 0x8ACC04C VA: 0x8ACC04C
	private void .ctor(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	// RVA: 0x8ACC16C Offset: 0x8ACC16C VA: 0x8ACC16C
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName) { }

	// RVA: 0x8ACC204 Offset: 0x8ACC204 VA: 0x8ACC204
	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, TimeZoneInfo.AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime) { }

	// RVA: 0x8ACC314 Offset: 0x8ACC314 VA: 0x8ACC314 Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8ACC504 Offset: 0x8ACC504 VA: 0x8ACC504 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8ACC6E8 Offset: 0x8ACC6E8 VA: 0x8ACC6E8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8ACA968 Offset: 0x8ACA968 VA: 0x8ACA968
	private TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, out Nullable<int> ruleIndex) { }

	// RVA: 0x8ACCB78 Offset: 0x8ACCB78 VA: 0x8ACCB78
	private TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, bool dateTimeisUtc, out Nullable<int> ruleIndex) { }

	// RVA: 0x8ACCD68 Offset: 0x8ACCD68 VA: 0x8ACCD68
	private int CompareAdjustmentRuleToDateTime(TimeZoneInfo.AdjustmentRule rule, TimeZoneInfo.AdjustmentRule previousRule, DateTime dateTime, DateTime dateOnly, bool dateTimeisUtc) { }

	// RVA: 0x8ACCF80 Offset: 0x8ACCF80 VA: 0x8ACCF80
	private DateTime ConvertToUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta) { }

	// RVA: 0x8ACD150 Offset: 0x8ACD150 VA: 0x8ACD150
	private DateTime ConvertFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta) { }

	// RVA: 0x8ACCF88 Offset: 0x8ACCF88 VA: 0x8ACCF88
	private DateTime ConvertToFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta, bool convertToUtc) { }

	// RVA: 0x8ACB5C4 Offset: 0x8ACB5C4 VA: 0x8ACB5C4
	private static DateTime ConvertUtcToTimeZone(long ticks, TimeZoneInfo destinationTimeZone, out bool isAmbiguousLocalDst) { }

	// RVA: 0x8ACABE4 Offset: 0x8ACABE4 VA: 0x8ACABE4
	private DaylightTimeStruct GetDaylightTime(int year, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex) { }

	// RVA: 0x8ACB180 Offset: 0x8ACB180 VA: 0x8ACB180
	private static bool GetIsDaylightSavings(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime, TimeZoneInfoOptions flags) { }

	// RVA: 0x8ACDE34 Offset: 0x8ACDE34 VA: 0x8ACDE34
	private TimeSpan GetDaylightSavingsStartOffsetFromUtc(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex) { }

	// RVA: 0x8ACDF2C Offset: 0x8ACDF2C VA: 0x8ACDF2C
	private TimeSpan GetDaylightSavingsEndOffsetFromUtc(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule rule) { }

	// RVA: 0x8ACDFB0 Offset: 0x8ACDFB0 VA: 0x8ACDFB0
	private static bool GetIsDaylightSavingsFromUtc(DateTime time, int year, TimeSpan utc, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex, out bool isAmbiguousLocalDst, TimeZoneInfo zone) { }

	// RVA: 0x8ACD710 Offset: 0x8ACD710 VA: 0x8ACD710
	private static bool CheckIsDst(DateTime startTime, DateTime time, DateTime endTime, bool ignoreYearAdjustment, TimeZoneInfo.AdjustmentRule rule) { }

	// RVA: 0x8ACD9D4 Offset: 0x8ACD9D4 VA: 0x8ACD9D4
	private static bool GetIsAmbiguousTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime) { }

	// RVA: 0x8ACAD18 Offset: 0x8ACAD18 VA: 0x8ACAD18
	private static bool GetIsInvalidTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime) { }

	// RVA: 0x8ACA0F0 Offset: 0x8ACA0F0 VA: 0x8ACA0F0
	private static TimeSpan GetUtcOffset(DateTime time, TimeZoneInfo zone, TimeZoneInfoOptions flags) { }

	// RVA: 0x8ACA014 Offset: 0x8ACA014 VA: 0x8ACA014
	private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone) { }

	// RVA: 0x8ACD158 Offset: 0x8ACD158 VA: 0x8ACD158
	private static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings) { }

	// RVA: 0x8AC620C Offset: 0x8AC620C VA: 0x8AC620C
	internal static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst) { }

	// RVA: 0x8ACD1E4 Offset: 0x8ACD1E4 VA: 0x8ACD1E4
	internal static DateTime TransitionTimeToDateTime(int year, TimeZoneInfo.TransitionTime transitionTime) { }

	// RVA: 0x8AC32F0 Offset: 0x8AC32F0 VA: 0x8AC32F0
	private static void ValidateTimeZoneInfo(string id, TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule[] adjustmentRules, out bool adjustmentRulesSupportDst) { }

	// RVA: 0x8ACE880 Offset: 0x8ACE880 VA: 0x8ACE880
	internal static bool UtcOffsetOutOfRange(TimeSpan offset) { }

	// RVA: 0x8ACEA08 Offset: 0x8ACEA08 VA: 0x8ACEA08
	private static TimeSpan GetUtcOffset(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule adjustmentRule) { }

	// RVA: 0x8AC7214 Offset: 0x8AC7214 VA: 0x8AC7214
	private static bool IsValidAdjustmentRuleOffest(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule adjustmentRule) { }

	// RVA: 0x8AC7288 Offset: 0x8AC7288 VA: 0x8AC7288
	private static void NormalizeAdjustmentRuleOffset(TimeSpan baseUtcOffset, ref TimeZoneInfo.AdjustmentRule adjustmentRule) { }

	// RVA: 0x8ACEAF4 Offset: 0x8ACEAF4 VA: 0x8ACEAF4
	private static string GetTimeZoneDirectoryUnity() { }

	// RVA: 0x8ACEB40 Offset: 0x8ACEB40 VA: 0x8ACEB40
	private static List<TimeZoneInfo.AdjustmentRule> CreateAdjustmentRule(int year, out long[] data, out string[] names) { }

	// RVA: 0x8AC5A58 Offset: 0x8AC5A58 VA: 0x8AC5A58
	private static TimeZoneInfo CreateLocalUnity() { }

	// RVA: 0x8ACF41C Offset: 0x8ACF41C VA: 0x8ACF41C
	private static void .cctor() { }

	// RVA: 0x8ACF5E4 Offset: 0x8ACF5E4 VA: 0x8ACF5E4
	internal void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct TZifType // TypeDefIndex: 39917
{

	// Fields
	public readonly TimeSpan UtcOffset; // 0x0
	public readonly bool IsDst; // 0x8
	public readonly byte AbbreviationIndex; // 0x9

	// Methods

	// RVA: 0x8AC94C0 Offset: 0x8AC94C0 VA: 0x8AC94C0
	public void .ctor(byte[] data, int index) { }
}

// Dll : mscorlib.dll
// Namespace: 
private struct TZifHead // TypeDefIndex: 39918
{

	// Fields
	public readonly uint Magic; // 0x0
	public readonly TimeZoneInfo.TZVersion Version; // 0x4
	public readonly uint IsGmtCount; // 0x8
	public readonly uint IsStdCount; // 0xC
	public readonly uint LeapCount; // 0x10
	public readonly uint TimeCount; // 0x14
	public readonly uint TypeCount; // 0x18
	public readonly uint CharCount; // 0x1C

	// Methods

	// RVA: 0x8AC92D0 Offset: 0x8AC92D0 VA: 0x8AC92D0
	public void .ctor(byte[] data, int index) { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum TZVersion // TypeDefIndex: 39919
{

	// Fields
	public byte value__; // 0x0
	public const TimeZoneInfo.TZVersion V1 = 0;
	public const TimeZoneInfo.TZVersion V2 = 1;
	public const TimeZoneInfo.TZVersion V3 = 2;
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
public sealed class AdjustmentRule : IEquatable<TimeZoneInfo.AdjustmentRule>, ISerializable, IDeserializationCallback // TypeDefIndex: 39920
{

	// Fields
	private readonly DateTime _dateStart; // 0x10
	private readonly DateTime _dateEnd; // 0x18
	private readonly TimeSpan _daylightDelta; // 0x20
	private readonly TimeZoneInfo.TransitionTime _daylightTransitionStart; // 0x28
	private readonly TimeZoneInfo.TransitionTime _daylightTransitionEnd; // 0x40
	private readonly TimeSpan _baseUtcOffsetDelta; // 0x58
	private readonly bool _noDaylightTransitions; // 0x60

	// Properties
	public DateTime DateStart { get; }
	public DateTime DateEnd { get; }
	public TimeSpan DaylightDelta { get; }
	public TimeZoneInfo.TransitionTime DaylightTransitionStart { get; }
	public TimeZoneInfo.TransitionTime DaylightTransitionEnd { get; }
	internal TimeSpan BaseUtcOffsetDelta { get; }
	internal bool NoDaylightTransitions { get; }
	internal bool HasDaylightSaving { get; }

	// Methods

	// RVA: 0x8ACF674 Offset: 0x8ACF674 VA: 0x8ACF674
	public DateTime get_DateStart() { }

	// RVA: 0x8ACF67C Offset: 0x8ACF67C VA: 0x8ACF67C
	public DateTime get_DateEnd() { }

	// RVA: 0x8ACF684 Offset: 0x8ACF684 VA: 0x8ACF684
	public TimeSpan get_DaylightDelta() { }

	// RVA: 0x8ACF68C Offset: 0x8ACF68C VA: 0x8ACF68C
	public TimeZoneInfo.TransitionTime get_DaylightTransitionStart() { }

	// RVA: 0x8ACF6A0 Offset: 0x8ACF6A0 VA: 0x8ACF6A0
	public TimeZoneInfo.TransitionTime get_DaylightTransitionEnd() { }

	// RVA: 0x8ACF6B4 Offset: 0x8ACF6B4 VA: 0x8ACF6B4
	internal TimeSpan get_BaseUtcOffsetDelta() { }

	// RVA: 0x8ACF6BC Offset: 0x8ACF6BC VA: 0x8ACF6BC
	internal bool get_NoDaylightTransitions() { }

	// RVA: 0x8ACA974 Offset: 0x8ACA974 VA: 0x8ACA974
	internal bool get_HasDaylightSaving() { }

	// RVA: 0x8ACBD48 Offset: 0x8ACBD48 VA: 0x8ACBD48 Slot: 4
	public bool Equals(TimeZoneInfo.AdjustmentRule other) { }

	// RVA: 0x8ACF8E8 Offset: 0x8ACF8E8 VA: 0x8ACF8E8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8ACF970 Offset: 0x8ACF970 VA: 0x8ACF970
	private void .ctor(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions) { }

	// RVA: 0x8AC3BE8 Offset: 0x8AC3BE8 VA: 0x8AC3BE8
	public static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd) { }

	// RVA: 0x8AC7110 Offset: 0x8AC7110 VA: 0x8AC7110
	internal static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions) { }

	// RVA: 0x8ACD4B8 Offset: 0x8ACD4B8 VA: 0x8ACD4B8
	internal bool IsStartDateMarkerForBeginningOfYear() { }

	// RVA: 0x8ACD5E4 Offset: 0x8ACD5E4 VA: 0x8ACD5E4
	internal bool IsEndDateMarkerForEndOfYear() { }

	// RVA: 0x8ACFA38 Offset: 0x8ACFA38 VA: 0x8ACFA38
	private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, bool noDaylightTransitions) { }

	// RVA: 0x8AD0148 Offset: 0x8AD0148 VA: 0x8AD0148 Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8AD0264 Offset: 0x8AD0264 VA: 0x8AD0264 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD04A8 Offset: 0x8AD04A8 VA: 0x8AD04A8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD08C8 Offset: 0x8AD08C8 VA: 0x8AD08C8
	internal void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[IsReadOnly]
[Serializable]
public struct TransitionTime : IEquatable<TimeZoneInfo.TransitionTime>, ISerializable, IDeserializationCallback // TypeDefIndex: 39921
{

	// Fields
	private readonly DateTime _timeOfDay; // 0x0
	private readonly byte _month; // 0x8
	private readonly byte _week; // 0x9
	private readonly byte _day; // 0xA
	private readonly DayOfWeek _dayOfWeek; // 0xC
	private readonly bool _isFixedDateRule; // 0x10

	// Properties
	public DateTime TimeOfDay { get; }
	public int Month { get; }
	public int Week { get; }
	public int Day { get; }
	public DayOfWeek DayOfWeek { get; }
	public bool IsFixedDateRule { get; }

	// Methods

	// RVA: 0x8AD0940 Offset: 0x8AD0940 VA: 0x8AD0940
	public DateTime get_TimeOfDay() { }

	// RVA: 0x8AD0950 Offset: 0x8AD0950 VA: 0x8AD0950
	public int get_Month() { }

	// RVA: 0x8AD0960 Offset: 0x8AD0960 VA: 0x8AD0960
	public int get_Week() { }

	// RVA: 0x8AD0970 Offset: 0x8AD0970 VA: 0x8AD0970
	public int get_Day() { }

	// RVA: 0x8AD0980 Offset: 0x8AD0980 VA: 0x8AD0980
	public DayOfWeek get_DayOfWeek() { }

	// RVA: 0x8AD0990 Offset: 0x8AD0990 VA: 0x8AD0990
	public bool get_IsFixedDateRule() { }

	// RVA: 0x8AD09A0 Offset: 0x8AD09A0 VA: 0x8AD09A0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8ACF6C4 Offset: 0x8ACF6C4 VA: 0x8ACF6C4
	public static bool op_Inequality(TimeZoneInfo.TransitionTime t1, TimeZoneInfo.TransitionTime t2) { }

	// RVA: 0x8ACF7C8 Offset: 0x8ACF7C8 VA: 0x8ACF7C8 Slot: 4
	public bool Equals(TimeZoneInfo.TransitionTime other) { }

	// RVA: 0x8AD0C5C Offset: 0x8AD0C5C VA: 0x8AD0C5C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8AD0C6C Offset: 0x8AD0C6C VA: 0x8AD0C6C
	private void .ctor(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule) { }

	// RVA: 0x8AC3B80 Offset: 0x8AC3B80 VA: 0x8AC3B80
	public static TimeZoneInfo.TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day) { }

	// RVA: 0x8AC8604 Offset: 0x8AC8604 VA: 0x8AC8604
	public static TimeZoneInfo.TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek) { }

	// RVA: 0x8AD0CE8 Offset: 0x8AD0CE8 VA: 0x8AD0CE8
	private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek) { }

	// RVA: 0x8AD1050 Offset: 0x8AD1050 VA: 0x8AD1050 Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x8AD114C Offset: 0x8AD114C VA: 0x8AD114C Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8AD1308 Offset: 0x8AD1308 VA: 0x8AD1308
	private void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class CachedData // TypeDefIndex: 39922
{

	// Fields
	private TimeZoneInfo _localTimeZone; // 0x10

	// Properties
	public TimeZoneInfo Local { get; }

	// Methods

	// RVA: 0x8AD1694 Offset: 0x8AD1694 VA: 0x8AD1694
	private TimeZoneInfo CreateLocal() { }

	// RVA: 0x8AC9E10 Offset: 0x8AC9E10 VA: 0x8AC9E10
	public TimeZoneInfo get_Local() { }

	// RVA: 0x8AC9ED0 Offset: 0x8AC9ED0 VA: 0x8AC9ED0
	public DateTimeKind GetCorrespondingKind(TimeZoneInfo timeZone) { }

	// RVA: 0x8ACF5DC Offset: 0x8ACF5DC VA: 0x8ACF5DC
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 39923
{

	// Fields
	public string localtimeFilePath; // 0x10
	public string posixrulesFilePath; // 0x18
	public byte[] buffer; // 0x20
	public byte[] rawData; // 0x28
	public string id; // 0x30
	public string timeZoneDirectory; // 0x38

	// Methods

	// RVA: 0x8AC5430 Offset: 0x8AC5430 VA: 0x8AC5430
	public void .ctor() { }

	// RVA: 0x8AD1868 Offset: 0x8AD1868 VA: 0x8AD1868
	internal bool <FindTimeZoneId>b__0(string filePath) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39924
{

	// Fields
	public static readonly TimeZoneInfo.<>c <>9; // 0x0
	public static Func<char, bool> <>9__34_1; // 0x8
	public static Func<char, bool> <>9__34_0; // 0x10
	public static Func<char, bool> <>9__35_0; // 0x18
	public static Func<char, bool> <>9__37_0; // 0x20
	public static Func<char, bool> <>9__38_0; // 0x28
	public static Comparison<TimeZoneInfo.AdjustmentRule> <>9__161_0; // 0x30

	// Methods

	// RVA: 0x8AD199C Offset: 0x8AD199C VA: 0x8AD199C
	private static void .cctor() { }

	// RVA: 0x8AD1A00 Offset: 0x8AD1A00 VA: 0x8AD1A00
	public void .ctor() { }

	// RVA: 0x8AD1A08 Offset: 0x8AD1A08 VA: 0x8AD1A08
	internal bool <TZif_ParsePosixName>b__34_1(char c) { }

	// RVA: 0x8AD1A14 Offset: 0x8AD1A14 VA: 0x8AD1A14
	internal bool <TZif_ParsePosixName>b__34_0(char c) { }

	// RVA: 0x8AD1BB4 Offset: 0x8AD1BB4 VA: 0x8AD1BB4
	internal bool <TZif_ParsePosixOffset>b__35_0(char c) { }

	// RVA: 0x8AD1CE0 Offset: 0x8AD1CE0 VA: 0x8AD1CE0
	internal bool <TZif_ParsePosixDate>b__37_0(char c) { }

	// RVA: 0x8AD1CF4 Offset: 0x8AD1CF4 VA: 0x8AD1CF4
	internal bool <TZif_ParsePosixTime>b__38_0(char c) { }

	// RVA: 0x8AD1D00 Offset: 0x8AD1D00 VA: 0x8AD1D00
	internal int <CreateLocalUnity>b__161_0(TimeZoneInfo.AdjustmentRule rule1, TimeZoneInfo.AdjustmentRule rule2) { }
}
