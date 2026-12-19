// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Debug/Debug.bindings.h")]
public class Debug // TypeDefIndex: 42242
{

	// Fields
	internal static readonly ILogger s_DefaultLogger; // 0x0
	internal static ILogger s_Logger; // 0x8

	// Properties
	public static ILogger unityLogger { get; }
	public static bool isDebugBuild { get; }

	// Methods

	// RVA: 0x8D47A6C Offset: 0x8D47A6C VA: 0x8D47A6C
	public static ILogger get_unityLogger() { }

	[ExcludeFromDocs]
	// RVA: 0x8D47AE8 Offset: 0x8D47AE8 VA: 0x8D47AE8
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { }

	[ExcludeFromDocs]
	// RVA: 0x8D47D14 Offset: 0x8D47D14 VA: 0x8D47D14
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	[ExcludeFromDocs]
	// RVA: 0x8D47E58 Offset: 0x8D47E58 VA: 0x8D47E58
	public static void DrawLine(Vector3 start, Vector3 end) { }

	[FreeFunction("DebugDrawLine", IsThreadSafe = true)]
	// RVA: 0x8D47C34 Offset: 0x8D47C34 VA: 0x8D47C34
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	[ExcludeFromDocs]
	// RVA: 0x8D48010 Offset: 0x8D48010 VA: 0x8D48010
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration) { }

	// RVA: 0x8D48124 Offset: 0x8D48124 VA: 0x8D48124
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest) { }

	[ThreadSafe]
	// RVA: 0x8D48280 Offset: 0x8D48280 VA: 0x8D48280
	public static int ExtractStackTraceNoAlloc(byte* buffer, int bufferMax, string projectFolder) { }

	// RVA: 0x8D482EC Offset: 0x8D482EC VA: 0x8D482EC
	public static void Log(object message) { }

	// RVA: 0x8D484B8 Offset: 0x8D484B8 VA: 0x8D484B8
	public static void Log(object message, Object context) { }

	// RVA: 0x8D48618 Offset: 0x8D48618 VA: 0x8D48618
	public static void LogFormat(string format, object[] args) { }

	// RVA: 0x8D48778 Offset: 0x8D48778 VA: 0x8D48778
	public static void LogError(object message) { }

	// RVA: 0x8D488C8 Offset: 0x8D488C8 VA: 0x8D488C8
	public static void LogError(object message, Object context) { }

	// RVA: 0x8D48A28 Offset: 0x8D48A28 VA: 0x8D48A28
	public static void LogErrorFormat(string format, object[] args) { }

	// RVA: 0x8D40DE8 Offset: 0x8D40DE8 VA: 0x8D40DE8
	public static void LogException(Exception exception) { }

	// RVA: 0x8D48B88 Offset: 0x8D48B88 VA: 0x8D48B88
	public static void LogException(Exception exception, Object context) { }

	// RVA: 0x8D48CE4 Offset: 0x8D48CE4 VA: 0x8D48CE4
	public static void LogWarning(object message) { }

	// RVA: 0x8D48E34 Offset: 0x8D48E34 VA: 0x8D48E34
	public static void LogWarning(object message, Object context) { }

	// RVA: 0x8D48F94 Offset: 0x8D48F94 VA: 0x8D48F94
	public static void LogWarningFormat(string format, object[] args) { }

	[Conditional("UNITY_ASSERTIONS")]
	// RVA: 0x8D490F4 Offset: 0x8D490F4 VA: 0x8D490F4
	public static void Assert(bool condition) { }

	[Conditional("UNITY_ASSERTIONS")]
	// RVA: 0x8D49264 Offset: 0x8D49264 VA: 0x8D49264
	public static void LogAssertion(object message) { }

	// RVA: 0x8D493B4 Offset: 0x8D493B4 VA: 0x8D493B4
	public static bool get_isDebugBuild() { }

	[RequiredByNativeCode]
	// RVA: 0x8D493F4 Offset: 0x8D493F4 VA: 0x8D493F4
	internal static bool CallOverridenDebugHandler(Exception exception, Object obj) { }

	[RequiredByNativeCode]
	// RVA: 0x8D497B0 Offset: 0x8D497B0 VA: 0x8D497B0
	internal static bool IsLoggingEnabled() { }

	// RVA: 0x8D49A64 Offset: 0x8D49A64 VA: 0x8D49A64
	private static void .cctor() { }

	// RVA: 0x8D47F7C Offset: 0x8D47F7C VA: 0x8D47F7C
	private static void DrawLine_Injected(ref Vector3 start, ref Vector3 end, ref Color color, float duration, bool depthTest) { }
}
