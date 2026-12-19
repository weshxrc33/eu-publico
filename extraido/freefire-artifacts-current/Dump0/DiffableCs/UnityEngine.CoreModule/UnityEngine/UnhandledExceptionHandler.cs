// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("PlatformDependent/iPhonePlayer/IOSScriptBindings.h")]
internal sealed class UnhandledExceptionHandler // TypeDefIndex: 42454
{

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DA1430 Offset: 0x8DA1430 VA: 0x8DA1430
	private static void RegisterUECatcher() { }

	// RVA: 0x8DA14C8 Offset: 0x8DA14C8 VA: 0x8DA14C8
	private static void HandleUnhandledException(object sender, UnhandledExceptionEventArgs args) { }

	// RVA: 0x8DA16B8 Offset: 0x8DA16B8 VA: 0x8DA16B8
	private static void PrintException(string title, Exception e) { }

	[FreeFunction(IsThreadSafe = true)]
	// RVA: 0x8DA1764 Offset: 0x8DA1764 VA: 0x8DA1764
	private static void iOSNativeUnhandledExceptionHandler(string managedExceptionType, string managedExceptionMessage, string managedExceptionStack) { }
}
