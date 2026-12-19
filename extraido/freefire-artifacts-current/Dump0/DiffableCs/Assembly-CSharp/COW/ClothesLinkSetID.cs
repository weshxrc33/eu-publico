// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothesLinkSetID : CSVBaseData, IGetId // TypeDefIndex: 11321
{

	// Fields
	public uint[] LinkSetID; // 0x10
	public uint SetID; // 0x18
	public uint ClothesID; // 0x1C

	// Methods

	// RVA: 0x4519F94 Offset: 0x4519F94 VA: 0x4519F94 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4519FF0 Offset: 0x4519FF0 VA: 0x4519FF0 Slot: 14
	public uint GetId() { }

	// RVA: 0x451A048 Offset: 0x451A048 VA: 0x451A048 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x451A0A0 Offset: 0x451A0A0 VA: 0x451A0A0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x451A0F8 Offset: 0x451A0F8 VA: 0x451A0F8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x451A1B4 Offset: 0x451A1B4 VA: 0x451A1B4
	public void .ctor() { }

	// RVA: 0x451A23C Offset: 0x451A23C VA: 0x451A23C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451A288 Offset: 0x451A288 VA: 0x451A288
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451A290 Offset: 0x451A290 VA: 0x451A290
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x451A298 Offset: 0x451A298 VA: 0x451A298
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
