// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/BaseClasses/IsPlaying.h")]
[NativeHeader("Runtime/Misc/BuildSettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Network/NetworkUtility.h")]
[NativeHeader("Runtime/Utilities/URLUtility.h")]
[NativeHeader("Runtime/Utilities/Argv.h")]
[NativeHeader("Runtime/PreloadManager/PreloadManager.h")]
[NativeHeader("Runtime/PreloadManager/LoadSceneOperation.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Misc/Player.h")]
[NativeHeader("Runtime/Export/Application/Application.bindings.h")]
[NativeHeader("Runtime/Application/AdsIdHandler.h")]
[NativeHeader("Runtime/Application/ApplicationInfo.h")]
[NativeHeader("Runtime/Logging/LogSystem.h")]
[NativeHeader("Runtime/Input/TargetFrameRate.h")]
[NativeHeader("Runtime/File/ApplicationSpecificPersistentDataPath.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
public class Application // TypeDefIndex: 42214
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Application.LowMemoryCallback lowMemory; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Application.MemoryUsageChangedCallback memoryUsageChanged; // 0x8
	private static Application.LogCallback s_LogCallbackHandler; // 0x10
	private static Application.LogCallback s_LogCallbackHandlerThreaded; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<bool> focusChanged; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<string> deepLinkActivated; // 0x28
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Func<bool> wantsToQuit; // 0x30
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action quitting; // 0x38
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action unloading; // 0x40
	private static CancellationTokenSource s_currentCancellationTokenSource; // 0x48
	private static Application.LogCallback s_RegisterLogCallbackDeprecated; // 0x50

	// Properties
	public static bool isPlaying { get; }
	public static bool isFocused { get; }
	public static bool runInBackground { get; set; }
	public static string dataPath { get; }
	public static string streamingAssetsPath { get; }
	public static string persistentDataPath { get; }
	public static string temporaryCachePath { get; }
	public static string unityVersion { get; }
	public static string version { get; }
	public static int targetFrameRate { get; set; }
	public static RuntimePlatform platform { get; }
	public static bool isMobilePlatform { get; }
	public static SystemLanguage systemLanguage { get; }
	public static NetworkReachability internetReachability { get; }
	public static bool isEditor { get; }

	// Methods

	[FreeFunction("GetInputManager().QuitApplication")]
	// RVA: 0x8D3FB6C Offset: 0x8D3FB6C VA: 0x8D3FB6C
	public static void Quit(int exitCode) { }

	// RVA: 0x8D3FBBC Offset: 0x8D3FBBC VA: 0x8D3FBBC
	public static void Quit() { }

	[FreeFunction("IsWorldPlaying")]
	// RVA: 0x8D3FC58 Offset: 0x8D3FC58 VA: 0x8D3FC58
	public static bool get_isPlaying() { }

	[FreeFunction("IsPlayerFocused")]
	// RVA: 0x8D3FC98 Offset: 0x8D3FC98 VA: 0x8D3FC98
	public static bool get_isFocused() { }

	[FreeFunction("GetPlayerSettingsRunInBackground")]
	// RVA: 0x8D3FCD8 Offset: 0x8D3FCD8 VA: 0x8D3FCD8
	public static bool get_runInBackground() { }

	[FreeFunction("SetPlayerSettingsRunInBackground")]
	// RVA: 0x8D3FD18 Offset: 0x8D3FD18 VA: 0x8D3FD18
	public static void set_runInBackground(bool value) { }

	[FreeFunction("GetAppDataPath", IsThreadSafe = true)]
	// RVA: 0x8D3FD68 Offset: 0x8D3FD68 VA: 0x8D3FD68
	public static string get_dataPath() { }

	[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = true)]
	// RVA: 0x8D3FDA8 Offset: 0x8D3FDA8 VA: 0x8D3FDA8
	public static string get_streamingAssetsPath() { }

	[FreeFunction("GetPersistentDataPathApplicationSpecific")]
	// RVA: 0x8D3FDE8 Offset: 0x8D3FDE8 VA: 0x8D3FDE8
	public static string get_persistentDataPath() { }

	[FreeFunction("GetTemporaryCachePathApplicationSpecific")]
	// RVA: 0x8D3FE28 Offset: 0x8D3FE28 VA: 0x8D3FE28
	public static string get_temporaryCachePath() { }

	[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = true)]
	// RVA: 0x8D3FE68 Offset: 0x8D3FE68 VA: 0x8D3FE68
	public static string get_unityVersion() { }

	[FreeFunction("GetApplicationInfo().GetVersion")]
	// RVA: 0x8D3FEA8 Offset: 0x8D3FEA8 VA: 0x8D3FEA8
	public static string get_version() { }

	[FreeFunction("GetAdsIdHandler().RequestAdsIdAsync")]
	// RVA: 0x8D3FEE8 Offset: 0x8D3FEE8 VA: 0x8D3FEE8
	public static bool RequestAdvertisingIdentifierAsync(Application.AdvertisingIdentifierCallback delegateMethod) { }

	[FreeFunction("OpenURL")]
	// RVA: 0x8D3FF38 Offset: 0x8D3FF38 VA: 0x8D3FF38
	public static void OpenURL(string url) { }

	[FreeFunction("GetTargetFrameRate")]
	// RVA: 0x8D3FF88 Offset: 0x8D3FF88 VA: 0x8D3FF88
	public static int get_targetFrameRate() { }

	[FreeFunction("SetTargetFrameRate")]
	// RVA: 0x8D3FFC8 Offset: 0x8D3FFC8 VA: 0x8D3FFC8
	public static void set_targetFrameRate(int value) { }

	[FreeFunction("Application_Bindings::SetLogCallbackDefined")]
	// RVA: 0x8D40018 Offset: 0x8D40018 VA: 0x8D40018
	private static void SetLogCallbackDefined(bool defined) { }

	[FreeFunction("GetStackTraceLogType")]
	// RVA: 0x8D40068 Offset: 0x8D40068 VA: 0x8D40068
	public static StackTraceLogType GetStackTraceLogType(LogType logType) { }

	[FreeFunction("SetStackTraceLogType")]
	// RVA: 0x8D400B8 Offset: 0x8D400B8 VA: 0x8D400B8
	public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType) { }

	[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = true)]
	// RVA: 0x8D4011C Offset: 0x8D4011C VA: 0x8D4011C
	public static RuntimePlatform get_platform() { }

	// RVA: 0x8D4015C Offset: 0x8D4015C VA: 0x8D4015C
	public static bool get_isMobilePlatform() { }

	[FreeFunction("(SystemLanguage)systeminfo::GetSystemLanguage")]
	// RVA: 0x8D40240 Offset: 0x8D40240 VA: 0x8D40240
	public static SystemLanguage get_systemLanguage() { }

	[FreeFunction("GetInternetReachability")]
	// RVA: 0x8D40280 Offset: 0x8D40280 VA: 0x8D40280
	public static NetworkReachability get_internetReachability() { }

	[CompilerGenerated]
	// RVA: 0x8D402C0 Offset: 0x8D402C0 VA: 0x8D402C0
	public static void add_lowMemory(Application.LowMemoryCallback value) { }

	[CompilerGenerated]
	// RVA: 0x8D403AC Offset: 0x8D403AC VA: 0x8D403AC
	public static void remove_lowMemory(Application.LowMemoryCallback value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D40498 Offset: 0x8D40498 VA: 0x8D40498
	internal static void CallLowMemory(ApplicationMemoryUsage usage) { }

	[RequiredByNativeCode]
	// RVA: 0x8D405FC Offset: 0x8D405FC VA: 0x8D405FC
	internal static bool HasLogCallback() { }

	// RVA: 0x8D406BC Offset: 0x8D406BC VA: 0x8D406BC
	public static void add_logMessageReceived(Application.LogCallback value) { }

	// RVA: 0x8D407DC Offset: 0x8D407DC VA: 0x8D407DC
	public static void remove_logMessageReceived(Application.LogCallback value) { }

	// RVA: 0x8D408C0 Offset: 0x8D408C0 VA: 0x8D408C0
	public static void add_logMessageReceivedThreaded(Application.LogCallback value) { }

	// RVA: 0x8D409E0 Offset: 0x8D409E0 VA: 0x8D409E0
	public static void remove_logMessageReceivedThreaded(Application.LogCallback value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D40AC4 Offset: 0x8D40AC4 VA: 0x8D40AC4
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }

	[RequiredByNativeCode]
	// RVA: 0x8D40BBC Offset: 0x8D40BBC VA: 0x8D40BBC
	private static bool Internal_ApplicationWantsToQuit() { }

	[RequiredByNativeCode]
	// RVA: 0x8D40F38 Offset: 0x8D40F38 VA: 0x8D40F38
	private static void Internal_ApplicationInit() { }

	[RequiredByNativeCode]
	// RVA: 0x8D40FC8 Offset: 0x8D40FC8 VA: 0x8D40FC8
	private static void Internal_ApplicationQuit() { }

	[RequiredByNativeCode]
	// RVA: 0x8D41094 Offset: 0x8D41094 VA: 0x8D41094
	private static void Internal_ApplicationUnload() { }

	[RequiredByNativeCode]
	// RVA: 0x8D41144 Offset: 0x8D41144 VA: 0x8D41144
	internal static void InvokeOnBeforeRender() { }

	[RequiredByNativeCode]
	// RVA: 0x8D4137C Offset: 0x8D4137C VA: 0x8D4137C
	internal static void InvokeFocusChanged(bool focus) { }

	[RequiredByNativeCode]
	// RVA: 0x8D41440 Offset: 0x8D41440 VA: 0x8D41440
	internal static void InvokeDeepLinkActivated(string url) { }

	[Obsolete("Application.RegisterLogCallback is deprecated. Use Application.logMessageReceived instead.")]
	// RVA: 0x8D41504 Offset: 0x8D41504 VA: 0x8D41504
	public static void RegisterLogCallback(Application.LogCallback handler) { }

	// RVA: 0x8D4158C Offset: 0x8D4158C VA: 0x8D4158C
	private static void RegisterLogCallback(Application.LogCallback handler, bool threaded) { }

	// RVA: 0x8D41704 Offset: 0x8D41704 VA: 0x8D41704
	public static bool get_isEditor() { }

	// RVA: 0x8D4170C Offset: 0x8D4170C VA: 0x8D4170C
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class AdvertisingIdentifierCallback : MulticastDelegate // TypeDefIndex: 42210
{

	// Methods

	// RVA: 0x8D41898 Offset: 0x8D41898 VA: 0x8D41898
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D41954 Offset: 0x8D41954 VA: 0x8D41954 Slot: 13
	public virtual void Invoke(string advertisingId, bool trackingEnabled, string errorMsg);
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class LowMemoryCallback : MulticastDelegate // TypeDefIndex: 42211
{

	// Methods

	// RVA: 0x8D419C0 Offset: 0x8D419C0 VA: 0x8D419C0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D41A60 Offset: 0x8D41A60 VA: 0x8D41A60 Slot: 13
	public virtual void Invoke();
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class MemoryUsageChangedCallback : MulticastDelegate // TypeDefIndex: 42212
{

	// Methods

	// RVA: 0x8D41B04 Offset: 0x8D41B04 VA: 0x8D41B04
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D41BB8 Offset: 0x8D41BB8 VA: 0x8D41BB8 Slot: 13
	public virtual void Invoke(in ApplicationMemoryUsageChange usage);
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class LogCallback : MulticastDelegate // TypeDefIndex: 42213
{

	// Methods

	// RVA: 0x8D41CD8 Offset: 0x8D41CD8 VA: 0x8D41CD8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D41D94 Offset: 0x8D41D94 VA: 0x8D41D94 Slot: 13
	public virtual void Invoke(string condition, string stackTrace, LogType type);
}
