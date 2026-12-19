// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AchievementSubTypeData : CSVBaseData, IGetId // TypeDefIndex: 11212
{

	// Fields
	public uint SubTypeId; // 0x10
	public string name; // 0x18
	public uint TypeId; // 0x20

	// Methods

	// RVA: 0x42E38F4 Offset: 0x42E38F4 VA: 0x42E38F4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E3950 Offset: 0x42E3950 VA: 0x42E3950 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E39A8 Offset: 0x42E39A8 VA: 0x42E39A8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E3A00 Offset: 0x42E3A00 VA: 0x42E3A00 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E3A58 Offset: 0x42E3A58 VA: 0x42E3A58 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E3B24 Offset: 0x42E3B24 VA: 0x42E3B24
	public void .ctor() { }

	// RVA: 0x42E3BAC Offset: 0x42E3BAC VA: 0x42E3BAC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E3BF8 Offset: 0x42E3BF8 VA: 0x42E3BF8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E3C00 Offset: 0x42E3C00 VA: 0x42E3C00
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E3C08 Offset: 0x42E3C08 VA: 0x42E3C08
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
