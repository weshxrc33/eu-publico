// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAssetsStoreType : CSVBaseData, IGetId // TypeDefIndex: 11969
{

	// Fields
	public string TypeKey; // 0x10
	public int TypeID; // 0x18
	public uint OptionID; // 0x1C
	public int FatherTypeID; // 0x20
	public int TypeSortID; // 0x24
	public bool ForbidUserUpload; // 0x28
	public bool HideInStore; // 0x29

	// Methods

	// RVA: 0x50DA4A0 Offset: 0x50DA4A0 VA: 0x50DA4A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DA4FC Offset: 0x50DA4FC VA: 0x50DA4FC Slot: 14
	public uint GetId() { }

	// RVA: 0x50DA554 Offset: 0x50DA554 VA: 0x50DA554 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50DA5AC Offset: 0x50DA5AC VA: 0x50DA5AC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50DA604 Offset: 0x50DA604 VA: 0x50DA604 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50DA748 Offset: 0x50DA748 VA: 0x50DA748
	public void .ctor() { }

	// RVA: 0x50DA7D0 Offset: 0x50DA7D0 VA: 0x50DA7D0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DA81C Offset: 0x50DA81C VA: 0x50DA81C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50DA824 Offset: 0x50DA824 VA: 0x50DA824
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50DA82C Offset: 0x50DA82C VA: 0x50DA82C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
