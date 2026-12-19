// Dll : Assembly-CSharp.dll
// Namespace: 
public class Debugger // TypeDefIndex: 370
{

	// Fields
	public const string CACHED_LOG_ENABLE = "CACHED_LOG_ENABLE";
	public static bool EnableLog; // 0x0
	public static bool EnableProfilerLog; // 0x1
	public static bool LogToFile; // 0x2
	public static bool BackendLogToFile; // 0x3
	private static ulong VerboseLogFlags; // 0x8
	public static readonly char[] VERBOSE_LOG_SEPARATOR; // 0x10
	public static string[] SomeLogCallStack; // 0x18
	public static LogLevelType LogLevel; // 0x20
	[ThreadStatic]
	private static bool s_inLogInternal; // 0x0
	public static int MainThreadId; // 0x24

	// Properties
	public static bool IsInLogInternal { get; }
	public static bool IsMainThread { get; }
	private static uint curTick { get; }

	// Methods

	// RVA: 0x2AB2CC0 Offset: 0x2AB2CC0 VA: 0x2AB2CC0
	public static void LogWithFilter(FilterType filter, object message, LogColor color = 0) { }

	// RVA: 0x2AB2E44 Offset: 0x2AB2E44 VA: 0x2AB2E44
	public static void LogErrorWithFilter(FilterType filter, object message, LogColor color = 0) { }

	// RVA: 0x2AB2FFC Offset: 0x2AB2FFC VA: 0x2AB2FFC
	public static void LogFormatWithFilter(FilterType filter, string message, object[] args) { }

	// RVA: 0x2AB31D8 Offset: 0x2AB31D8 VA: 0x2AB31D8
	public static void Init() { }

	// RVA: 0x2AB3264 Offset: 0x2AB3264 VA: 0x2AB3264
	public static void ParseVerboseLogs(string verbose) { }

	// RVA: 0x2AB38A0 Offset: 0x2AB38A0 VA: 0x2AB38A0
	public static bool ShouldLog(VerboseLog log) { }

	// RVA: 0x2AB3918 Offset: 0x2AB3918 VA: 0x2AB3918
	public static void DisableLogFor64bit(bool disable) { }

	// RVA: 0x2AB3C3C Offset: 0x2AB3C3C VA: 0x2AB3C3C
	public static void Flush() { }

	// RVA: 0x2AB3D50 Offset: 0x2AB3D50 VA: 0x2AB3D50
	public static void OnApplicationQuit() { }

	// RVA: 0x2AB3E7C Offset: 0x2AB3E7C VA: 0x2AB3E7C
	public static void Log(object message) { }

	// RVA: 0x2AB411C Offset: 0x2AB411C VA: 0x2AB411C
	private static bool ShouldAttachCallStack(object message) { }

	// RVA: 0x2AB429C Offset: 0x2AB429C VA: 0x2AB429C
	public static void LogCallStack(object message) { }

	// RVA: 0x2AB3088 Offset: 0x2AB3088 VA: 0x2AB3088
	public static void LogFormat(string format, object[] args) { }

	// RVA: 0x2AB4354 Offset: 0x2AB4354 VA: 0x2AB4354
	public static void LogWarningFormat(string format, object[] args) { }

	// RVA: 0x2AB4570 Offset: 0x2AB4570 VA: 0x2AB4570
	public static void LogErrorFormat(string format, object[] args) { }

	// RVA: 0x2AB46C0 Offset: 0x2AB46C0 VA: 0x2AB46C0
	public static void Log(object message, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB2D28 Offset: 0x2AB2D28 VA: 0x2AB2D28
	public static void Log(object message, LogColor type, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB478C Offset: 0x2AB478C VA: 0x2AB478C
	public static void ReportException(string sourceStr, Exception e, bool needThrow = false, bool showWindow = false) { }

	// RVA: 0x2AB4AB4 Offset: 0x2AB4AB4 VA: 0x2AB4AB4
	public static void ReportError(string sourceStr, string errorMsg, bool needThrow = false, bool needStackTrace = true) { }

	// RVA: 0x2AB4DAC Offset: 0x2AB4DAC VA: 0x2AB4DAC
	public static void LogErrorIf(bool condition, object message) { }

	// RVA: 0x2AB2F44 Offset: 0x2AB2F44 VA: 0x2AB2F44
	public static void LogError(object message) { }

	// RVA: 0x2AB4EA8 Offset: 0x2AB4EA8 VA: 0x2AB4EA8
	public static void LogErrorCallStack(object message) { }

	// RVA: 0x2AB4F60 Offset: 0x2AB4F60 VA: 0x2AB4F60
	public static void LogError(object message, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB502C Offset: 0x2AB502C VA: 0x2AB502C
	public static void LogErrorForcely(object message, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB44A4 Offset: 0x2AB44A4 VA: 0x2AB44A4
	public static void LogWarning(object message, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB509C Offset: 0x2AB509C VA: 0x2AB509C
	public static bool get_IsInLogInternal() { }

	// RVA: 0x2AB3F34 Offset: 0x2AB3F34 VA: 0x2AB3F34
	private static void LogInternal(LogLevelType level, object message, Object ownerInHierachy, bool callstack = false) { }

	// RVA: 0x2AB5524 Offset: 0x2AB5524 VA: 0x2AB5524
	public static void Assert(bool InCondition) { }

	// RVA: 0x2AB55AC Offset: 0x2AB55AC VA: 0x2AB55AC
	public static void Assert(bool InCondition, string InFormat) { }

	// RVA: 0x2AB56A8 Offset: 0x2AB56A8 VA: 0x2AB56A8
	public static bool get_IsMainThread() { }

	// RVA: 0x2AB5728 Offset: 0x2AB5728 VA: 0x2AB5728
	private static uint get_curTick() { }

	// RVA: 0x2AB5118 Offset: 0x2AB5118 VA: 0x2AB5118
	private static string FormatMessage(object message, bool callstack = false) { }

	// RVA: 0x2AB53AC Offset: 0x2AB53AC VA: 0x2AB53AC
	private static void WriteToFile(string message) { }

	// RVA: 0x2AB589C Offset: 0x2AB589C VA: 0x2AB589C
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	// RVA: 0x2AB59C4 Offset: 0x2AB59C4 VA: 0x2AB59C4
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { }

	// RVA: 0x2AB5AF4 Offset: 0x2AB5AF4 VA: 0x2AB5AF4
	public static void DrawLine(Vector3 start, Vector3 end) { }

	// RVA: 0x2AB5BFC Offset: 0x2AB5BFC VA: 0x2AB5BFC
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	// RVA: 0x2AB5D40 Offset: 0x2AB5D40 VA: 0x2AB5D40
	public static bool GetPrefsCachedLogEnable() { }

	// RVA: 0x2AB5DC0 Offset: 0x2AB5DC0 VA: 0x2AB5DC0
	public static void SetPrefsCachedLogEnable(bool enable) { }

	// RVA: 0x2AB5E40 Offset: 0x2AB5E40 VA: 0x2AB5E40
	public void .ctor() { }

	// RVA: 0x2AB5E48 Offset: 0x2AB5E48 VA: 0x2AB5E48
	private static void .cctor() { }
}
