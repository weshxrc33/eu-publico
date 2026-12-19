// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SFRoleplayConfigManager : SingletonModule<SFRoleplayConfigManager> // TypeDefIndex: 11881
{

	// Fields
	private CSVAsyncDataMap<uint, SFRoleplayPlayerAbilityConfig> m_dictIdToSFRoleplayPlayerAbilityConfig; // 0x18

	// Methods

	// RVA: 0x5014B54 Offset: 0x5014B54 VA: 0x5014B54 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x5014BE8 Offset: 0x5014BE8 VA: 0x5014BE8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x5014CE8 Offset: 0x5014CE8 VA: 0x5014CE8
	public SFRoleplayPlayerAbilityConfig GetSFRoleplayPlayerAbilityConfigByID(uint id) { }

	// RVA: 0x5014DAC Offset: 0x5014DAC VA: 0x5014DAC
	public SFRoleplayPlayerAbilityConfig GetSFRoleplayPlayerAbilityConfigByType(uint type) { }

	// RVA: 0x50150D4 Offset: 0x50150D4 VA: 0x50150D4
	public static void GetDeadKillerSpriteName(uint level, out string iconName) { }

	// RVA: 0x5015234 Offset: 0x5015234 VA: 0x5015234
	public void .ctor() { }
}
