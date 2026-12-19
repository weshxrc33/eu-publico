// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class PlayerPrefsUtil // TypeDefIndex: 38959
{

	// Fields
	public static string UserKey; // 0x0
	public const int SHOWED = 1;
	public const int UNSHOWED = 0;
	private static StringBuilder m_KeyStringBuilder; // 0x8

	// Methods

	// RVA: 0x71993F0 Offset: 0x71993F0 VA: 0x71993F0
	public static void DeleteKey(string key, bool global = false) { }

	// RVA: 0x71996A0 Offset: 0x71996A0 VA: 0x71996A0
	public static bool DeleteAll() { }

	// RVA: 0x71997D0 Offset: 0x71997D0 VA: 0x71997D0
	public static float GetFloat(string key, float defaultValue = 0, bool global = false) { }

	// RVA: 0x718797C Offset: 0x718797C VA: 0x718797C
	public static int GetInt(string key, int defaultValue = 0, bool global = false) { }

	// RVA: 0x7199850 Offset: 0x7199850 VA: 0x7199850
	public static string GetString(string key, string defaultValue, bool global = false) { }

	// RVA: 0x718790C Offset: 0x718790C VA: 0x718790C
	public static bool HasKey(string key, bool global = false) { }

	// RVA: 0x71998D0 Offset: 0x71998D0 VA: 0x71998D0
	public static void Save() { }

	// RVA: 0x7199A34 Offset: 0x7199A34 VA: 0x7199A34
	public static void SetFloat(string key, float value, bool global = false) { }

	// RVA: 0x7187AC0 Offset: 0x7187AC0 VA: 0x7187AC0
	public static void SetInt(string key, int value, bool global = false) { }

	// RVA: 0x7199BCC Offset: 0x7199BCC VA: 0x7199BCC
	public static void SetGlobalAddedIntKey(string key, int startnum) { }

	// RVA: 0x7199D70 Offset: 0x7199D70 VA: 0x7199D70
	public static void SetString(string key, string value, bool global = false) { }

	// RVA: 0x7199570 Offset: 0x7199570 VA: 0x7199570
	private static string GenKeyWithUserPrefix(string key, bool global) { }

	// RVA: 0x7199F08 Offset: 0x7199F08 VA: 0x7199F08
	private static void .cctor() { }
}
