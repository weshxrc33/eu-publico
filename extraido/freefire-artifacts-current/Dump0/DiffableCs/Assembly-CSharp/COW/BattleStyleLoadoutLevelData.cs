// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleStyleLoadoutLevelData : CSVBaseData, IGetId // TypeDefIndex: 11289
{

	// Fields
	public uint ID; // 0x10
	public uint Level; // 0x14
	public string DescKey; // 0x18
	public string gainKey; // 0x20
	public string AbilityIcon; // 0x28
	public string ShowAbilityIcon; // 0x30
	public uint Ability; // 0x38
	public uint LevelExpRequest; // 0x3C
	public uint IconInAB; // 0x40
	[CompilerGenerated]
	private ResourceID <ShowAbilityIconRes>k__BackingField; // 0x44

	// Properties
	public ResourceID ShowAbilityIconRes { get; set; }

	// Methods

	// RVA: 0x4511710 Offset: 0x4511710 VA: 0x4511710 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451176C Offset: 0x451176C VA: 0x451176C Slot: 14
	public uint GetId() { }

	// RVA: 0x45117C4 Offset: 0x45117C4 VA: 0x45117C4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4511A80 Offset: 0x4511A80 VA: 0x4511A80 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	[CompilerGenerated]
	// RVA: 0x4511C30 Offset: 0x4511C30 VA: 0x4511C30
	public ResourceID get_ShowAbilityIconRes() { }

	[CompilerGenerated]
	// RVA: 0x4511C38 Offset: 0x4511C38 VA: 0x4511C38
	private void set_ShowAbilityIconRes(ResourceID value) { }

	// RVA: 0x4511C40 Offset: 0x4511C40 VA: 0x4511C40 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x4511DC8 Offset: 0x4511DC8 VA: 0x4511DC8
	public void .ctor() { }

	// RVA: 0x4511E50 Offset: 0x4511E50 VA: 0x4511E50
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4511E9C Offset: 0x4511E9C VA: 0x4511E9C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4511EA4 Offset: 0x4511EA4 VA: 0x4511EA4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x4511EAC Offset: 0x4511EAC VA: 0x4511EAC
	public bool <>iFixBaseProxy_AfterParseData() { }
}
