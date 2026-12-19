// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionAvatarFrameData : CSVBaseData, IGetId // TypeDefIndex: 11328
{

	// Fields
	public string Name; // 0x10
	public string Desc; // 0x18
	public uint SortID; // 0x20
	public ResourceID BaseResID; // 0x24
	public uint ItemID; // 0x28
	public bool IsOpen; // 0x2C

	// Methods

	// RVA: 0x451B758 Offset: 0x451B758 VA: 0x451B758 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451B7B4 Offset: 0x451B7B4 VA: 0x451B7B4 Slot: 14
	public uint GetId() { }

	// RVA: 0x451B80C Offset: 0x451B80C VA: 0x451B80C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451B864 Offset: 0x451B864 VA: 0x451B864 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451B8BC Offset: 0x451B8BC VA: 0x451B8BC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451BA50 Offset: 0x451BA50 VA: 0x451BA50
	public void .ctor() { }

	// RVA: 0x451BAD8 Offset: 0x451BAD8 VA: 0x451BAD8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451BB24 Offset: 0x451BB24 VA: 0x451BB24
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451BB2C Offset: 0x451BB2C VA: 0x451BB2C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451BB34 Offset: 0x451BB34 VA: 0x451BB34
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
