// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
[Preserve]
public static class Crashlytics // TypeDefIndex: 44257
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static bool <ReportUncaughtExceptionsAsFatal>k__BackingField; // 0x0

	// Properties
	public static bool ReportUncaughtExceptionsAsFatal { get; set; }
	public static bool IsCrashlyticsCollectionEnabled { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x782EA3C Offset: 0x782EA3C VA: 0x782EA3C
	public static bool get_ReportUncaughtExceptionsAsFatal() { }

	[CompilerGenerated]
	// RVA: 0x782EAB8 Offset: 0x782EAB8 VA: 0x782EAB8
	public static void set_ReportUncaughtExceptionsAsFatal(bool value) { }

	// RVA: 0x782EB44 Offset: 0x782EB44 VA: 0x782EB44
	public static bool get_IsCrashlyticsCollectionEnabled() { }

	// RVA: 0x782EC98 Offset: 0x782EC98 VA: 0x782EC98
	public static void set_IsCrashlyticsCollectionEnabled(bool value) { }

	[Preserve]
	// RVA: 0x782ED80 Offset: 0x782ED80 VA: 0x782ED80
	private static void Initialize() { }

	// RVA: 0x782EE2C Offset: 0x782EE2C VA: 0x782EE2C
	public static void Log(string message) { }

	// RVA: 0x782EF14 Offset: 0x782EF14 VA: 0x782EF14
	public static void SetCustomKey(string key, string value) { }

	// RVA: 0x782F004 Offset: 0x782F004 VA: 0x782F004
	public static void SetUserId(string identifier) { }

	// RVA: 0x782F0EC Offset: 0x782F0EC VA: 0x782F0EC
	public static void LogException(Exception exception) { }

	// RVA: 0x782F1D4 Offset: 0x782F1D4 VA: 0x782F1D4
	internal static void LogExceptionAsFatal(Exception exception) { }

	// RVA: 0x782F2BC Offset: 0x782F2BC VA: 0x782F2BC
	private static void .cctor() { }
}

// Dll : Firebase.Crashlytics.dll
// Namespace: 
[Preserve]
internal static class PlatformAccessor // TypeDefIndex: 44256
{

	// Fields
	private static ExceptionHandler _exceptionHandler; // 0x0
	private static Impl _impl; // 0x8
	private static FirebaseApp _app; // 0x10

	// Properties
	[Preserve]
	internal static ExceptionHandler ExceptionHandler { get; }
	internal static Impl Impl { get; }
	[Preserve]
	internal static FirebaseApp App { get; }

	// Methods

	// RVA: 0x782F308 Offset: 0x782F308 VA: 0x782F308
	private static void .cctor() { }

	// RVA: 0x782F790 Offset: 0x782F790 VA: 0x782F790
	internal static ExceptionHandler get_ExceptionHandler() { }

	// RVA: 0x782EC1C Offset: 0x782EC1C VA: 0x782EC1C
	internal static Impl get_Impl() { }

	// RVA: 0x782F80C Offset: 0x782F80C VA: 0x782F80C
	internal static FirebaseApp get_App() { }
}
