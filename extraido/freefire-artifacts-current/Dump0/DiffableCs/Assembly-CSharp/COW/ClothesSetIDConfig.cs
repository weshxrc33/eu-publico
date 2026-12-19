// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesSetIDConfig : CSVBaseData, IGetId // TypeDefIndex: 11324
{

	// Fields
	public uint[] LinkSetID; // 0x10
	public uint SetID; // 0x18
	public uint LinkItemID; // 0x1C

	// Methods

	// RVA: 0x451A610 Offset: 0x451A610 VA: 0x451A610 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451A66C Offset: 0x451A66C VA: 0x451A66C Slot: 14
	public uint GetId() { }

	// RVA: 0x451A6C4 Offset: 0x451A6C4 VA: 0x451A6C4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451A71C Offset: 0x451A71C VA: 0x451A71C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451A774 Offset: 0x451A774 VA: 0x451A774 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451A830 Offset: 0x451A830 VA: 0x451A830
	public void .ctor() { }

	// RVA: 0x451A8B8 Offset: 0x451A8B8 VA: 0x451A8B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451A904 Offset: 0x451A904 VA: 0x451A904
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451A90C Offset: 0x451A90C VA: 0x451A90C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451A914 Offset: 0x451A914 VA: 0x451A914
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
