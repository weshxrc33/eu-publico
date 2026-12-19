// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InfiniteAirdropConfig : CSVBaseData, IGetId // TypeDefIndex: 11547
{

	// Fields
	public uint DropID; // 0x10
	public ResourceID icon; // 0x14
	public string tips; // 0x18

	// Methods

	// RVA: 0x49C499C Offset: 0x49C499C VA: 0x49C499C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49C49F8 Offset: 0x49C49F8 VA: 0x49C49F8 Slot: 14
	public uint GetId() { }

	// RVA: 0x49C4A50 Offset: 0x49C4A50 VA: 0x49C4A50 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49C4AA8 Offset: 0x49C4AA8 VA: 0x49C4AA8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49C4B00 Offset: 0x49C4B00 VA: 0x49C4B00 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49C4C24 Offset: 0x49C4C24 VA: 0x49C4C24
	public void .ctor() { }

	// RVA: 0x49C4CAC Offset: 0x49C4CAC VA: 0x49C4CAC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49C4CF8 Offset: 0x49C4CF8 VA: 0x49C4CF8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49C4D00 Offset: 0x49C4D00 VA: 0x49C4D00
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49C4D08 Offset: 0x49C4D08 VA: 0x49C4D08
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
