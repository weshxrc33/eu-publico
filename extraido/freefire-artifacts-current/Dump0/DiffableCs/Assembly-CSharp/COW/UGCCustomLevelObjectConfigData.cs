// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCustomLevelObjectConfigData : CSVBaseData // TypeDefIndex: 11976
{

	// Fields
	public string PackageID; // 0x10
	public List<ModeTemplate> MustMode; // 0x18
	public List<ModeTemplate> ForbiddenMode; // 0x20
	public List<int> ForbiddenTemplateIDs; // 0x28
	public string ForbiddenTemplateID; // 0x30
	public string ForbiddenModeString; // 0x38
	public string IconUrl; // 0x40
	public string MustModeString; // 0x48
	public string PrefabUUID; // 0x50
	public string Name; // 0x58
	public uint OptionID; // 0x60
	public uint PrefabID; // 0x64
	public ResourceID IconRes; // 0x68
	public uint PrefabSortID; // 0x6C
	public uint MustModeSortID; // 0x70
	public bool IsNew; // 0x74

	// Methods

	// RVA: 0x50DBC74 Offset: 0x50DBC74 VA: 0x50DBC74 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x50DC058 Offset: 0x50DC058 VA: 0x50DC058
	private List<ModeTemplate> GetModeTemplateFromConfig(string modeString) { }

	// RVA: 0x50DC298 Offset: 0x50DC298 VA: 0x50DC298 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DC2F4 Offset: 0x50DC2F4 VA: 0x50DC2F4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DC570 Offset: 0x50DC570 VA: 0x50DC570
	public void .ctor() { }

	// RVA: 0x50DC6A0 Offset: 0x50DC6A0 VA: 0x50DC6A0
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x50DC6A8 Offset: 0x50DC6A8 VA: 0x50DC6A8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DC6F4 Offset: 0x50DC6F4 VA: 0x50DC6F4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
