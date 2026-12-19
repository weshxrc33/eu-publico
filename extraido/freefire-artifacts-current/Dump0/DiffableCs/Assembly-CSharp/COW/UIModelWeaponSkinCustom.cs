// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponSkinCustom : UIBaseModel // TypeDefIndex: 27470
{

	// Fields
	private Dictionary<uint, List<uint>> m_WeaponIdToCustomKeys; // 0x20
	private Dictionary<uint, WeaponSkinCustom> m_WeaponSkinCustomDic; // 0x28
	private const uint m_CustomWeaponCount = 1;
	public const string WEAPON_SKIN_CUSTOM_GUIDE = "WEAPON_SKIN_CUSTOM_GUIDE";
	public const string SAVE_TIMELIMIT_CUSTOM_SKIN = "SAVE_TIME_LIMIT_CUSTOM_SKIN";
	public bool RequestData; // 0x30

	// Methods

	// RVA: 0x4E158E4 Offset: 0x4E158E4 VA: 0x4E158E4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E15944 Offset: 0x4E15944 VA: 0x4E15944
	public uint GetCustomKey(uint weaponId, uint uniqueId) { }

	// RVA: 0x4E159BC Offset: 0x4E159BC VA: 0x4E159BC
	public uint GetEquipCustomWeaponUniqueId(uint weaponId) { }

	// RVA: 0x4E15BC4 Offset: 0x4E15BC4 VA: 0x4E15BC4
	public bool IsWeaponHaveCustomSkin(uint weaponId) { }

	// RVA: 0x4E15FA0 Offset: 0x4E15FA0 VA: 0x4E15FA0
	public bool hasCustomSkinExpired() { }

	// RVA: 0x4E16304 Offset: 0x4E16304 VA: 0x4E16304
	public bool IsCustomSkinTimeLimit(uint weaponId, uint uniqueId) { }

	// RVA: 0x4E165B0 Offset: 0x4E165B0 VA: 0x4E165B0
	public Item GetCustomLimitItem(uint weaponId, uint uniqueId) { }

	// RVA: 0x4E16748 Offset: 0x4E16748 VA: 0x4E16748
	public void RefreshWeaponSkinCustomData(List<WeaponSkinCustom> weaponList) { }

	// RVA: 0x4E169A4 Offset: 0x4E169A4 VA: 0x4E169A4
	public uint GetCustomWeaponCountLimit() { }

	// RVA: 0x4E16490 Offset: 0x4E16490 VA: 0x4E16490
	public WeaponSkinCustom GetWeaponSkinCustomByWeaponIdAndUniqueId(uint weaponId, uint uniqueId) { }

	// RVA: 0x4E169FC Offset: 0x4E169FC VA: 0x4E169FC
	public List<WeaponSkinCustom> GetWeaponSkinCustomsByWeaponId(uint weaponId) { }

	// RVA: 0x4E16D28 Offset: 0x4E16D28 VA: 0x4E16D28
	public void SaveEmptyWeaponSkinCustom(WeaponSkinCustom weapon) { }

	// RVA: 0x4E16FC0 Offset: 0x4E16FC0 VA: 0x4E16FC0
	public Dictionary<uint, List<uint>> GetWeaponIdToCustomKeysDic() { }

	// RVA: 0x4E17018 Offset: 0x4E17018 VA: 0x4E17018 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E170E0 Offset: 0x4E170E0 VA: 0x4E170E0
	public void .ctor() { }

	// RVA: 0x4E171C0 Offset: 0x4E171C0 VA: 0x4E171C0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
