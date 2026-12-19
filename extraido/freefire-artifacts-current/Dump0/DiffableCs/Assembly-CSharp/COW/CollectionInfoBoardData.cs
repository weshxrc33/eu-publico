// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionInfoBoardData : CSVBaseData, IGetId // TypeDefIndex: 11368
{

	// Fields
	public string ResID; // 0x10
	public string Name; // 0x18
	public string Desc; // 0x20
	public uint SortID; // 0x28
	public uint ItemID; // 0x2C
	public bool IsHide; // 0x30

	// Methods

	// RVA: 0x4639A50 Offset: 0x4639A50 VA: 0x4639A50 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4639AAC Offset: 0x4639AAC VA: 0x4639AAC Slot: 14
	public uint GetId() { }

	// RVA: 0x4639B04 Offset: 0x4639B04 VA: 0x4639B04 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4639B5C Offset: 0x4639B5C VA: 0x4639B5C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4639BB4 Offset: 0x4639BB4 VA: 0x4639BB4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4639CF4 Offset: 0x4639CF4 VA: 0x4639CF4
	public void .ctor() { }

	// RVA: 0x4639D7C Offset: 0x4639D7C VA: 0x4639D7C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4639DC8 Offset: 0x4639DC8 VA: 0x4639DC8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4639DD0 Offset: 0x4639DD0 VA: 0x4639DD0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4639DD8 Offset: 0x4639DD8 VA: 0x4639DD8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
