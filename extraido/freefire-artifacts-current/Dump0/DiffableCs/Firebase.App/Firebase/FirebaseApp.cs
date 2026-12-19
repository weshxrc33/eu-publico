// Dll : Firebase.App.dll
// Namespace: Firebase
public sealed class FirebaseApp : IDisposable // TypeDefIndex: 44204
{

	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	internal static readonly object disposeLock; // 0x0
	private string name; // 0x28
	[DebuggerBrowsable]
	[CompilerGenerated]
	private EventHandler AppDisposed; // 0x30
	private static Dictionary<string, FirebaseApp> nameToProxy; // 0x8
	private static Dictionary<IntPtr, FirebaseApp> cPtrToProxy; // 0x10
	private static bool AppUtilCallbacksInitialized; // 0x18
	private static object AppUtilCallbacksLock; // 0x20
	private static bool PreventOnAllAppsDestroyed; // 0x28
	private static bool crashlyticsInitializationAttempted; // 0x29
	private static bool userAgentRegistered; // 0x2A
	private static int CheckDependenciesThread; // 0x2C
	private static object CheckDependenciesThreadLock; // 0x30
	private FirebaseAppPlatform appPlatform; // 0x38

	// Properties
	public static FirebaseApp DefaultInstance { get; }
	public string Name { get; }
	public static LogLevel LogLevel { get; set; }
	internal string NameInternal { get; }
	public static string DefaultName { get; }

	// Methods

	// RVA: 0x78262DC Offset: 0x78262DC VA: 0x78262DC
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x7826358 Offset: 0x7826358 VA: 0x7826358
	internal static HandleRef getCPtr(FirebaseApp obj) { }

	// RVA: 0x78263A0 Offset: 0x78263A0 VA: 0x78263A0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x7826520 Offset: 0x7826520 VA: 0x7826520 Slot: 4
	public void Dispose() { }

	// RVA: 0x7826434 Offset: 0x7826434 VA: 0x7826434
	public void Dispose(bool disposing) { }

	// RVA: 0x7826A04 Offset: 0x7826A04 VA: 0x7826A04
	private static void .cctor() { }

	// RVA: 0x7826BE8 Offset: 0x7826BE8 VA: 0x7826BE8
	internal static void TranslateDllNotFoundException(Action closureToExecute) { }

	// RVA: 0x7826D48 Offset: 0x7826D48 VA: 0x7826D48
	public static FirebaseApp get_DefaultInstance() { }

	// RVA: 0x7826F38 Offset: 0x7826F38 VA: 0x7826F38
	public static FirebaseApp GetInstance(string name) { }

	// RVA: 0x7827128 Offset: 0x7827128 VA: 0x7827128
	public static FirebaseApp Create() { }

	// RVA: 0x78281A4 Offset: 0x78281A4 VA: 0x78281A4
	public string get_Name() { }

	// RVA: 0x78282C4 Offset: 0x78282C4 VA: 0x78282C4
	public static LogLevel get_LogLevel() { }

	// RVA: 0x7828330 Offset: 0x7828330 VA: 0x7828330
	public static void set_LogLevel(LogLevel value) { }

	// RVA: 0x78283B4 Offset: 0x78283B4 VA: 0x78283B4
	private void AddReference() { }

	// RVA: 0x7826720 Offset: 0x7826720 VA: 0x7826720
	private void RemoveReference() { }

	// RVA: 0x7828250 Offset: 0x7828250 VA: 0x7828250
	private void ThrowIfNull() { }

	// RVA: 0x7828930 Offset: 0x7828930 VA: 0x7828930
	private static void InitializeAppUtilCallbacks() { }

	// RVA: 0x7828730 Offset: 0x7828730 VA: 0x7828730
	private static void OnAllAppsDestroyed() { }

	// RVA: 0x7829BC4 Offset: 0x7829BC4 VA: 0x7829BC4
	private static bool InitializeCrashlyticsIfPresent() { }

	// RVA: 0x782754C Offset: 0x782754C VA: 0x782754C
	private static FirebaseApp CreateAndTrack(FirebaseApp.CreateDelegate createDelegate, FirebaseApp existingProxy) { }

	// RVA: 0x782A588 Offset: 0x782A588 VA: 0x782A588
	private static void SetCheckDependenciesThread(int threadId) { }

	// RVA: 0x78272D8 Offset: 0x78272D8 VA: 0x78272D8
	private static void ThrowIfCheckDependenciesRunning() { }

	// RVA: 0x782A458 Offset: 0x782A458 VA: 0x782A458
	private static bool IsCheckDependenciesRunning() { }

	// RVA: 0x782A7A8 Offset: 0x782A7A8 VA: 0x782A7A8
	public static Task<DependencyStatus> CheckDependenciesAsync() { }

	// RVA: 0x782AA0C Offset: 0x782AA0C VA: 0x782AA0C
	public static Task<DependencyStatus> CheckAndFixDependenciesAsync() { }

	// RVA: 0x782AB8C Offset: 0x782AB8C VA: 0x782AB8C
	private static DependencyStatus CheckDependencies() { }

	// RVA: 0x782AC70 Offset: 0x782AC70 VA: 0x782AC70
	private static DependencyStatus CheckDependenciesInternal() { }

	// RVA: 0x782B18C Offset: 0x782B18C VA: 0x782B18C
	public static Task FixDependenciesAsync() { }

	// RVA: 0x782B288 Offset: 0x782B288 VA: 0x782B288
	private static void ResetDefaultAppCPtr() { }

	// RVA: 0x78265C0 Offset: 0x78265C0 VA: 0x78265C0
	internal string get_NameInternal() { }

	// RVA: 0x782B7AC Offset: 0x782B7AC VA: 0x782B7AC
	internal static FirebaseApp CreateInternal() { }

	// RVA: 0x782856C Offset: 0x782856C VA: 0x782856C
	internal static void ReleaseReferenceInternal(FirebaseApp app) { }

	// RVA: 0x7829FB8 Offset: 0x7829FB8 VA: 0x7829FB8
	internal static void RegisterLibrariesInternal(StringStringMap libraries) { }

	// RVA: 0x782A294 Offset: 0x782A294 VA: 0x782A294
	internal static void LogHeartbeatInternal(FirebaseApp app) { }

	// RVA: 0x782A140 Offset: 0x782A140 VA: 0x782A140
	internal static void AppSetDefaultConfigPath(string path) { }

	// RVA: 0x7826DE4 Offset: 0x7826DE4 VA: 0x7826DE4
	public static string get_DefaultName() { }
}

// Dll : Firebase.App.dll
// Namespace: 
public class EnableModuleParams // TypeDefIndex: 44199
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <CppModuleName>k__BackingField; // 0x10
	[DebuggerBrowsable]
	[CompilerGenerated]
	private string <CSharpClassName>k__BackingField; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <AlwaysEnable>k__BackingField; // 0x20

	// Properties
	public string CppModuleName { get; set; }
	public string CSharpClassName { get; set; }
	public bool AlwaysEnable { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x782B9F4 Offset: 0x782B9F4 VA: 0x782B9F4
	public string get_CppModuleName() { }

	[CompilerGenerated]
	// RVA: 0x782B9FC Offset: 0x782B9FC VA: 0x782B9FC
	public void set_CppModuleName(string value) { }

	[CompilerGenerated]
	// RVA: 0x782BA04 Offset: 0x782BA04 VA: 0x782BA04
	public string get_CSharpClassName() { }

	[CompilerGenerated]
	// RVA: 0x782BA0C Offset: 0x782BA0C VA: 0x782BA0C
	public void set_CSharpClassName(string value) { }

	[CompilerGenerated]
	// RVA: 0x782BA14 Offset: 0x782BA14 VA: 0x782BA14
	public bool get_AlwaysEnable() { }

	[CompilerGenerated]
	// RVA: 0x782BA1C Offset: 0x782BA1C VA: 0x782BA1C
	public void set_AlwaysEnable(bool value) { }

	// RVA: 0x7829740 Offset: 0x7829740 VA: 0x7829740
	public void .ctor(string csharp, string cpp, bool always = false) { }
}

// Dll : Firebase.App.dll
// Namespace: 
private sealed class CreateDelegate : MulticastDelegate // TypeDefIndex: 44200
{

	// Methods

	// RVA: 0x78274AC Offset: 0x78274AC VA: 0x78274AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x782BA84 Offset: 0x782BA84 VA: 0x782BA84 Slot: 13
	public virtual FirebaseApp Invoke();
}

// Dll : Firebase.App.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44201
{

	// Fields
	public static readonly FirebaseApp.<>c <>9; // 0x0
	public static FirebaseApp.CreateDelegate <>9__15_0; // 0x8
	public static Func<bool> <>9__48_0; // 0x10
	public static Func<DependencyStatus> <>9__56_0; // 0x18
	public static Func<Task, Task<DependencyStatus>> <>9__57_1; // 0x20
	public static Func<Task<DependencyStatus>, Task<DependencyStatus>> <>9__57_0; // 0x28
	public static Action<Task> <>9__60_1; // 0x30

	// Methods

	// RVA: 0x782BA98 Offset: 0x782BA98 VA: 0x782BA98
	private static void .cctor() { }

	// RVA: 0x782BAFC Offset: 0x782BAFC VA: 0x782BAFC
	public void .ctor() { }

	// RVA: 0x782BB04 Offset: 0x782BB04 VA: 0x782BB04
	internal FirebaseApp <Create>b__15_0() { }

	// RVA: 0x782BB6C Offset: 0x782BB6C VA: 0x782BB6C
	internal bool <CreateAndTrack>b__48_0() { }

	// RVA: 0x782BBD4 Offset: 0x782BBD4 VA: 0x782BBD4
	internal DependencyStatus <CheckDependenciesAsync>b__56_0() { }

	// RVA: 0x782BC60 Offset: 0x782BC60 VA: 0x782BC60
	internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_0(Task<DependencyStatus> checkTask) { }

	// RVA: 0x782BE0C Offset: 0x782BE0C VA: 0x782BE0C
	internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_1(Task t) { }

	// RVA: 0x782BE74 Offset: 0x782BE74 VA: 0x782BE74
	internal void <FixDependenciesAsync>b__60_1(Task t) { }
}

// Dll : Firebase.App.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 44202
{

	// Fields
	public DependencyStatus status; // 0x10

	// Methods

	// RVA: 0x782AC68 Offset: 0x782AC68 VA: 0x782AC68
	public void .ctor() { }

	// RVA: 0x782BF1C Offset: 0x782BF1C VA: 0x782BF1C
	internal void <CheckDependencies>b__0() { }
}

// Dll : Firebase.App.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 44203
{

	// Fields
	public Task task; // 0x10

	// Methods

	// RVA: 0x782B280 Offset: 0x782B280 VA: 0x782B280
	public void .ctor() { }

	// RVA: 0x782BFA4 Offset: 0x782BFA4 VA: 0x782BFA4
	internal void <FixDependenciesAsync>b__0() { }
}
