// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class EvoGunPrivilegeDisplayResolver // TypeDefIndex: 25144
{

	// Fields
	private static readonly Color32 White; // 0x0
	private static readonly Color32 Purple; // 0x4
	private static readonly Color32 Gold; // 0x8
	private static readonly Dictionary<uint, EvoGunPrivilegeDisplayResolver.StagedStyle> Styles; // 0x10

	// Methods

	// RVA: 0x45C31CC Offset: 0x45C31CC VA: 0x45C31CC
	private static uint MakeStyleKey(WeaponSkinFeature feature, uint occurrenceIndex) { }

	// RVA: 0x45C322C Offset: 0x45C322C VA: 0x45C322C
	private static EvoGunPrivilegeDisplayResolver.StagedStyle CreateStyle(string iconName, string titleKey, Color32 color) { }

	// RVA: 0x45C3364 Offset: 0x45C3364 VA: 0x45C3364
	public static PrivilegeDisplayStyle Resolve(WeaponSkinUpgradeInfoData metadata, WeaponSkinFeature feature, uint occurrenceIndex) { }

	// RVA: 0x45C36E0 Offset: 0x45C36E0 VA: 0x45C36E0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StagedStyle // TypeDefIndex: 25143
{

	// Fields
	public string IconName; // 0x10
	public string TitleKey; // 0x18
	public Color32 Color; // 0x20

	// Methods

	// RVA: 0x45C3308 Offset: 0x45C3308 VA: 0x45C3308
	public void .ctor(string iconName, string titleKey, Color32 color) { }
}
