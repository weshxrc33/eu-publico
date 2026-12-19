// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class SettingsRedTipManager // TypeDefIndex: 27772
{

	// Fields
	private static bool m_isInitialized; // 0x0
	private static Dictionary<uint, SettingHint> m_settingHintData; // 0x8
	private static Dictionary<uint, int> m_idToBitIndexCache; // 0x10
	public static Dictionary<uint, uint> SettingPageTypeToETipsType; // 0x18
	private const uint ID_PREFIX = 10000000;
	private const uint MAIN_TYPE_PREFIX = 19900000;

	// Methods

	// RVA: 0x4F5ECD0 Offset: 0x4F5ECD0 VA: 0x4F5ECD0
	public static void Init() { }

	// RVA: 0x4F5F994 Offset: 0x4F5F994 VA: 0x4F5F994
	private static void InitializeRedTips() { }

	// RVA: 0x4F5F1C4 Offset: 0x4F5F1C4 VA: 0x4F5F1C4
	private static void ParseSettingId(uint id, out SettingPageType pageType, out SettingMainType mainType, out uint itemId) { }

	// RVA: 0x4F5FDF8 Offset: 0x4F5FDF8 VA: 0x4F5FDF8
	public static ETipsType GetSettingMainTypeETips(SettingMainType mainType) { }

	// RVA: 0x4F5F294 Offset: 0x4F5F294 VA: 0x4F5F294
	private static void InsertTipsHierarchy(SettingHint data, SettingPageType pageType, SettingMainType mainType, uint itemId) { }

	// RVA: 0x4F5FE64 Offset: 0x4F5FE64 VA: 0x4F5FE64
	public static bool ShouldShowEntranceRedTip() { }

	// RVA: 0x4F5F610 Offset: 0x4F5F610 VA: 0x4F5F610
	private static void BuildIdToBitIndexCache() { }

	// RVA: 0x4F600A4 Offset: 0x4F600A4 VA: 0x4F600A4
	private static int GetBitIndex(uint id) { }

	// RVA: 0x4F60248 Offset: 0x4F60248 VA: 0x4F60248
	private static string GenerateLeafKey(string version) { }

	// RVA: 0x4F60344 Offset: 0x4F60344 VA: 0x4F60344
	public static void RecordHasLeafRedTipShown(uint id, bool isShown) { }

	// RVA: 0x4F5FBC4 Offset: 0x4F5FBC4 VA: 0x4F5FBC4
	public static bool GetHasLeafRedTipShown(uint id) { }

	// RVA: 0x4F605C0 Offset: 0x4F605C0 VA: 0x4F605C0
	public static bool IsRedTipAbleToShow(uint id) { }

	// RVA: 0x4F60750 Offset: 0x4F60750 VA: 0x4F60750
	public static void RegisterRedTip(uint id, ERedTipLevel level, UITipsNormalController tipsCtrl) { }

	// RVA: 0x4F60AA0 Offset: 0x4F60AA0 VA: 0x4F60AA0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27771
{

	// Fields
	public static readonly SettingsRedTipManager.<>c <>9; // 0x0
	public static Func<SettingHint, uint> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x4F60C2C Offset: 0x4F60C2C VA: 0x4F60C2C
	private static void .cctor() { }

	// RVA: 0x4F60C90 Offset: 0x4F60C90 VA: 0x4F60C90
	public void .ctor() { }

	// RVA: 0x4F60C98 Offset: 0x4F60C98 VA: 0x4F60C98
	internal uint <Init>b__4_0(SettingHint value) { }
}
