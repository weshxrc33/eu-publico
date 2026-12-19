// Dll : Assembly-CSharp.dll
// Namespace: 
public class WeaponExpRankDataManager : SingletonModule<WeaponExpRankDataManager> // TypeDefIndex: 530
{

	// Fields
	private CSVAsyncDataMap<uint, WeaponExpRankConfig> m_DictIdToWeaponExpRankConfig; // 0x18

	// Methods

	// RVA: 0x3FABAF0 Offset: 0x3FABAF0 VA: 0x3FABAF0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x3FABB44 Offset: 0x3FABB44 VA: 0x3FABB44 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x3FABB48 Offset: 0x3FABB48 VA: 0x3FABB48
	public void LoadCSVData() { }

	// RVA: 0x3FABC28 Offset: 0x3FABC28 VA: 0x3FABC28
	public bool GetWeaponRankColor(uint rank, out string color) { }

	// RVA: 0x3FABE38 Offset: 0x3FABE38 VA: 0x3FABE38
	public void .ctor() { }
}
