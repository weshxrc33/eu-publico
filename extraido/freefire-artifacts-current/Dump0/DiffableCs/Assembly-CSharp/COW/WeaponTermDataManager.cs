// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponTermDataManager : SingletonModule<WeaponTermDataManager> // TypeDefIndex: 12058
{

	// Fields
	public Dictionary<uint, WeaponTermConfig> m_WeaponTermConfigs; // 0x18

	// Methods

	// RVA: 0x51A5390 Offset: 0x51A5390 VA: 0x51A5390 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x51A5740 Offset: 0x51A5740 VA: 0x51A5740
	public WeaponTermConfig GetDataById(uint id) { }

	// RVA: 0x51A5820 Offset: 0x51A5820 VA: 0x51A5820 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51A58B8 Offset: 0x51A58B8 VA: 0x51A58B8
	public void .ctor() { }
}
