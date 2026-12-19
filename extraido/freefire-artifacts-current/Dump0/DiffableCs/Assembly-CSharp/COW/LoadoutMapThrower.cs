// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutMapThrower : CSVBaseData, IGetId // TypeDefIndex: 11641
{

	// Fields
	public ResourceID ResId; // 0x10
	public uint ItemID; // 0x14
	public uint SortId; // 0x18
	public bool CanUse; // 0x1C

	// Methods

	// RVA: 0x4CB3358 Offset: 0x4CB3358 VA: 0x4CB3358 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB33B4 Offset: 0x4CB33B4 VA: 0x4CB33B4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB340C Offset: 0x4CB340C VA: 0x4CB340C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB3464 Offset: 0x4CB3464 VA: 0x4CB3464 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB34BC Offset: 0x4CB34BC VA: 0x4CB34BC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB0E48 Offset: 0x4CB0E48 VA: 0x4CB0E48
	public void .ctor() { }

	// RVA: 0x4CB35F4 Offset: 0x4CB35F4 VA: 0x4CB35F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB3640 Offset: 0x4CB3640 VA: 0x4CB3640
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB3648 Offset: 0x4CB3648 VA: 0x4CB3648
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB3650 Offset: 0x4CB3650 VA: 0x4CB3650
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
