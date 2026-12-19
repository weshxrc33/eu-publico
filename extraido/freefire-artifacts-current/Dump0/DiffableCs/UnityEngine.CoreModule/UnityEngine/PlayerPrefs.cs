// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Utilities/PlayerPrefs.h")]
public class PlayerPrefs // TypeDefIndex: 42387
{

	// Methods

	[NativeMethod("SetInt")]
	// RVA: 0x8D96120 Offset: 0x8D96120 VA: 0x8D96120
	private static bool TrySetInt(string key, int value) { }

	[NativeMethod("SetFloat")]
	// RVA: 0x8D96184 Offset: 0x8D96184 VA: 0x8D96184
	private static bool TrySetFloat(string key, float value) { }

	[NativeMethod("SetString")]
	// RVA: 0x8D961E8 Offset: 0x8D961E8 VA: 0x8D961E8
	private static bool TrySetSetString(string key, string value) { }

	// RVA: 0x8D9624C Offset: 0x8D9624C VA: 0x8D9624C
	public static void SetInt(string key, int value) { }

	// RVA: 0x8D962EC Offset: 0x8D962EC VA: 0x8D962EC
	public static int GetInt(string key, int defaultValue) { }

	// RVA: 0x8D96350 Offset: 0x8D96350 VA: 0x8D96350
	public static int GetInt(string key) { }

	// RVA: 0x8D963A8 Offset: 0x8D963A8 VA: 0x8D963A8
	public static void SetFloat(string key, float value) { }

	// RVA: 0x8D96448 Offset: 0x8D96448 VA: 0x8D96448
	public static float GetFloat(string key, float defaultValue) { }

	// RVA: 0x8D964AC Offset: 0x8D964AC VA: 0x8D964AC
	public static void SetString(string key, string value) { }

	// RVA: 0x8D9654C Offset: 0x8D9654C VA: 0x8D9654C
	public static string GetString(string key, string defaultValue) { }

	// RVA: 0x8D965B0 Offset: 0x8D965B0 VA: 0x8D965B0
	public static string GetString(string key) { }

	// RVA: 0x8D96650 Offset: 0x8D96650 VA: 0x8D96650
	public static bool HasKey(string key) { }

	// RVA: 0x8D966A0 Offset: 0x8D966A0 VA: 0x8D966A0
	public static void DeleteKey(string key) { }

	[NativeMethod("DeleteAllWithCallback")]
	// RVA: 0x8D966F0 Offset: 0x8D966F0 VA: 0x8D966F0
	public static void DeleteAll() { }

	[NativeMethod("Sync")]
	// RVA: 0x8D96730 Offset: 0x8D96730 VA: 0x8D96730
	public static void Save() { }
}
