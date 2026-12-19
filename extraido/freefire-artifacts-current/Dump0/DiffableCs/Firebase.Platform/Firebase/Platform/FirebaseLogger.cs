// Dll : Firebase.Platform.dll
// Namespace: Firebase.Platform
internal class FirebaseLogger // TypeDefIndex: 44351
{

	// Fields
	private static MainThreadProperty<bool> incompatibleStackUnwindingEnabled; // 0x0

	// Properties
	internal static bool CanRedirectNativeLogs { get; }

	// Methods

	// RVA: 0x7843860 Offset: 0x7843860 VA: 0x7843860
	private static bool IsStackTraceLogTypeIncompatibleWithNativeLogs(StackTraceLogType logType) { }

	// RVA: 0x784386C Offset: 0x784386C VA: 0x784386C
	private static bool CurrentStackTraceLogTypeIsIncompatibleWithNativeLogs() { }

	// RVA: 0x7843B74 Offset: 0x7843B74 VA: 0x7843B74
	internal static bool get_CanRedirectNativeLogs() { }

	// RVA: 0x783F6B4 Offset: 0x783F6B4 VA: 0x783F6B4
	internal static void LogMessage(PlatformLogLevel logLevel, string message) { }

	// RVA: 0x7843D2C Offset: 0x7843D2C VA: 0x7843D2C
	private static void .cctor() { }
}
