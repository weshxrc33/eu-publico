// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public static class StackTraceUtility // TypeDefIndex: 42447
{

	// Fields
	private static string projectFolder; // 0x0

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D9F308 Offset: 0x8D9F308 VA: 0x8D9F308
	internal static void SetProjectFolder(string folder) { }

	[RequiredByNativeCode]
	// RVA: 0x8D9F40C Offset: 0x8D9F40C VA: 0x8D9F40C
	public static string ExtractStackTrace() { }

	[RequiredByNativeCode]
	// RVA: 0x8D9FE54 Offset: 0x8D9FE54 VA: 0x8D9FE54
	internal static void ExtractStringFromExceptionInternal(object exceptiono, out string message, out string stackTrace) { }

	// RVA: 0x8D9F598 Offset: 0x8D9F598 VA: 0x8D9F598
	internal static string ExtractFormattedStackTrace(StackTrace stackTrace) { }

	// RVA: 0x8DA0224 Offset: 0x8DA0224 VA: 0x8DA0224
	private static void .cctor() { }
}
