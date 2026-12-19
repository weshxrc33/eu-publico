// Dll : Firebase.Platform.dll
// Namespace: Firebase.Platform
internal static class PlatformInformation // TypeDefIndex: 44350
{

	// Fields
	private static string runtimeVersion; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static float <RealtimeSinceStartupSafe>k__BackingField; // 0x8

	// Properties
	internal static bool IsAndroid { get; }
	internal static bool IsIOS { get; }
	internal static string DefaultConfigLocation { get; }
	internal static float RealtimeSinceStartup { get; }
	internal static float RealtimeSinceStartupSafe { set; }
	internal static string RuntimeName { get; }
	internal static string RuntimeVersion { get; }

	// Methods

	// RVA: 0x784325C Offset: 0x784325C VA: 0x784325C
	internal static bool get_IsAndroid() { }

	// RVA: 0x78432BC Offset: 0x78432BC VA: 0x78432BC
	internal static bool get_IsIOS() { }

	// RVA: 0x7843368 Offset: 0x7843368 VA: 0x7843368
	internal static string get_DefaultConfigLocation() { }

	// RVA: 0x78434CC Offset: 0x78434CC VA: 0x78434CC
	internal static float get_RealtimeSinceStartup() { }

	[CompilerGenerated]
	// RVA: 0x78434D4 Offset: 0x78434D4 VA: 0x78434D4
	internal static void set_RealtimeSinceStartupSafe(float value) { }

	// RVA: 0x784352C Offset: 0x784352C VA: 0x784352C
	internal static string get_RuntimeName() { }

	// RVA: 0x7843570 Offset: 0x7843570 VA: 0x7843570
	internal static string get_RuntimeVersion() { }
}

// Dll : Firebase.Platform.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 44349
{

	// Fields
	public static readonly PlatformInformation.<>c <>9; // 0x0
	public static Func<string> <>9__6_0; // 0x8
	public static Func<string> <>9__18_0; // 0x10

	// Methods

	// RVA: 0x7843714 Offset: 0x7843714 VA: 0x7843714
	private static void .cctor() { }

	// RVA: 0x7843778 Offset: 0x7843778 VA: 0x7843778
	public void .ctor() { }

	// RVA: 0x7843780 Offset: 0x7843780 VA: 0x7843780
	internal string <get_DefaultConfigLocation>b__6_0() { }

	// RVA: 0x78437F0 Offset: 0x78437F0 VA: 0x78437F0
	internal string <get_RuntimeVersion>b__18_0() { }
}
