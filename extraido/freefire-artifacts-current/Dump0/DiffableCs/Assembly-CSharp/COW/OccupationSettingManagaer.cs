// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OccupationSettingManagaer : SingletonModule<OccupationSettingManagaer> // TypeDefIndex: 18139
{

	// Fields
	private CSVAsyncDataMap<uint, OccupationSettingData> m_Ob47OccupationSettingData; // 0x18
	private Dictionary<uint, int> m_WeaponModifyInfo; // 0x20

	// Properties
	private Dictionary<uint, int> WeaponModifyInfoDict { get; }

	// Methods

	// RVA: 0x2652340 Offset: 0x2652340 VA: 0x2652340
	private Dictionary<uint, int> get_WeaponModifyInfoDict() { }

	// RVA: 0x26526F4 Offset: 0x26526F4 VA: 0x26526F4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x26527A0 Offset: 0x26527A0 VA: 0x26527A0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x26528A8 Offset: 0x26528A8 VA: 0x26528A8 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x26523BC Offset: 0x26523BC VA: 0x26523BC
	private void LoadWeaponModifyInfo() { }

	// RVA: 0x2652948 Offset: 0x2652948 VA: 0x2652948
	public int GetWeaponModifyType(uint weaponID, int weaponType) { }

	// RVA: 0x2652A68 Offset: 0x2652A68 VA: 0x2652A68
	public void .ctor() { }

	// RVA: 0x2652AC0 Offset: 0x2652AC0 VA: 0x2652AC0
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}
