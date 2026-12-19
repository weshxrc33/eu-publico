// Dll : Firebase.Crashlytics.dll
// Namespace: Firebase.Crashlytics
internal class StackTraceParser // TypeDefIndex: 44263
{

	// Fields
	private static readonly string FrameArgsRegex; // 0x0
	private static readonly string FrameRegexWithoutFileInfo; // 0x8
	private static readonly string FrameRegexWithFileInfo; // 0x10
	private static readonly string MonoFilenameUnknownString; // 0x18
	private static readonly string[] StringDelimiters; // 0x20

	// Methods

	// RVA: 0x7830844 Offset: 0x7830844 VA: 0x7830844
	public static Dictionary<string, string>[] ParseStackTraceString(string stackTrace) { }

	// RVA: 0x7830FB4 Offset: 0x7830FB4 VA: 0x7830FB4
	private static Dictionary<string, string> ParseFrameString(string regex, string frameString) { }

	// RVA: 0x7831418 Offset: 0x7831418 VA: 0x7831418
	public void .ctor() { }

	// RVA: 0x7831420 Offset: 0x7831420 VA: 0x7831420
	private static void .cctor() { }
}
