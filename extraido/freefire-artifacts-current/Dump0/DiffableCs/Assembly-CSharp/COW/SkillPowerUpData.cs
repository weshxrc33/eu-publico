// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkillPowerUpData : CSVBaseData, IGetId // TypeDefIndex: 11885
{

	// Fields
	private uint[] m_PowerUpSkillIds; // 0x10
	private Dictionary<uint, uint> m_PerkToItemMap; // 0x18
	public string[] power_up_skillid; // 0x20
	public string[] itemid; // 0x28
	public uint id; // 0x30
	public uint skillid; // 0x34

	// Properties
	public uint[] PowerUpSkillIds { get; }
	public Dictionary<uint, uint> PerkToItemMap { get; }

	// Methods

	// RVA: 0x5015C30 Offset: 0x5015C30 VA: 0x5015C30
	public uint[] get_PowerUpSkillIds() { }

	// RVA: 0x5015DE4 Offset: 0x5015DE4 VA: 0x5015DE4
	public Dictionary<uint, uint> get_PerkToItemMap() { }

	// RVA: 0x5015CA4 Offset: 0x5015CA4 VA: 0x5015CA4
	private void ParsePowerUpSkillIds() { }

	// RVA: 0x5015E58 Offset: 0x5015E58 VA: 0x5015E58
	private void BuildPerkToItemMap() { }

	// RVA: 0x5016040 Offset: 0x5016040 VA: 0x5016040
	public bool IsValid() { }

	// RVA: 0x501619C Offset: 0x501619C VA: 0x501619C
	public bool ContainsSkillId(uint skillId) { }

	// RVA: 0x501629C Offset: 0x501629C VA: 0x501629C
	public uint GetPowerUpSkillId(int index) { }

	// RVA: 0x50163C8 Offset: 0x50163C8 VA: 0x50163C8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5016424 Offset: 0x5016424 VA: 0x5016424 Slot: 14
	public uint GetId() { }

	// RVA: 0x501647C Offset: 0x501647C VA: 0x501647C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50164D4 Offset: 0x50164D4 VA: 0x50164D4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501652C Offset: 0x501652C VA: 0x501652C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5016608 Offset: 0x5016608 VA: 0x5016608
	public void .ctor() { }

	// RVA: 0x5016690 Offset: 0x5016690 VA: 0x5016690
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50166DC Offset: 0x50166DC VA: 0x50166DC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50166E4 Offset: 0x50166E4 VA: 0x50166E4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50166EC Offset: 0x50166EC VA: 0x50166EC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
