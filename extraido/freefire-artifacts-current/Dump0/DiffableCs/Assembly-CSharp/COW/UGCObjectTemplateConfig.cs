// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCObjectTemplateConfig : CSVBaseData // TypeDefIndex: 11988
{

	// Fields
	public List<ModeTemplate> MustMode; // 0x10
	public List<ModeTemplate> ForbiddenMode; // 0x18
	public List<int> ForbiddenTemplateIDs; // 0x20
	public string MustModeString; // 0x28
	public string ForbiddenModeString; // 0x30
	public string ForbiddenTemplateID; // 0x38
	public uint PrefabID; // 0x40
	public ResourceID ObjectTemplateRes; // 0x44
	public uint PrefabSortID; // 0x48
	public uint OptionID; // 0x4C
	public uint MustModeSortID; // 0x50
	public bool IsNew; // 0x54

	// Methods

	// RVA: 0x50DEADC Offset: 0x50DEADC VA: 0x50DEADC Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x50DED20 Offset: 0x50DED20 VA: 0x50DED20
	private List<ModeTemplate> GetModeTemplateFromConfig(string modeString) { }

	// RVA: 0x50DEF60 Offset: 0x50DEF60 VA: 0x50DEF60 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DEFBC Offset: 0x50DEFBC VA: 0x50DEFBC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DF1B4 Offset: 0x50DF1B4 VA: 0x50DF1B4
	public void .ctor() { }

	// RVA: 0x50DF2E4 Offset: 0x50DF2E4 VA: 0x50DF2E4
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x50DF2EC Offset: 0x50DF2EC VA: 0x50DF2EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DF338 Offset: 0x50DF338 VA: 0x50DF338
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
