// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FinalShotSkinUpgradeInfoData : CSVBaseData, IGetId // TypeDefIndex: 11472
{

	// Fields
	public string TitleKey; // 0x10
	public string TitleDesc; // 0x18
	public int SortID; // 0x20
	public ResourceID PrivilegeIcon; // 0x24
	public uint IsNew; // 0x28
	public ResourceID Icon; // 0x2C
	public uint RewardId; // 0x30

	// Methods

	// RVA: 0x48891E4 Offset: 0x48891E4 VA: 0x48891E4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4889240 Offset: 0x4889240 VA: 0x4889240 Slot: 14
	public uint GetId() { }

	// RVA: 0x4889298 Offset: 0x4889298 VA: 0x4889298 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x48892F0 Offset: 0x48892F0 VA: 0x48892F0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4889348 Offset: 0x4889348 VA: 0x4889348 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x48894FC Offset: 0x48894FC VA: 0x48894FC
	public void .ctor() { }

	// RVA: 0x4889584 Offset: 0x4889584 VA: 0x4889584
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48895D0 Offset: 0x48895D0 VA: 0x48895D0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x48895D8 Offset: 0x48895D8 VA: 0x48895D8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x48895E0 Offset: 0x48895E0 VA: 0x48895E0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
