// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HexBuildGroupMappingData : CSVBaseData, IGetId // TypeDefIndex: 11518
{

	// Fields
	public string GroupName; // 0x10
	public uint GroupID; // 0x18

	// Methods

	// RVA: 0x49BD484 Offset: 0x49BD484 VA: 0x49BD484 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BD4E0 Offset: 0x49BD4E0 VA: 0x49BD4E0 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BD538 Offset: 0x49BD538 VA: 0x49BD538 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BD590 Offset: 0x49BD590 VA: 0x49BD590 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BD5E8 Offset: 0x49BD5E8 VA: 0x49BD5E8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BD690 Offset: 0x49BD690 VA: 0x49BD690
	public void .ctor() { }

	// RVA: 0x49BD718 Offset: 0x49BD718 VA: 0x49BD718
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BD764 Offset: 0x49BD764 VA: 0x49BD764
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BD76C Offset: 0x49BD76C VA: 0x49BD76C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BD774 Offset: 0x49BD774 VA: 0x49BD774
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
