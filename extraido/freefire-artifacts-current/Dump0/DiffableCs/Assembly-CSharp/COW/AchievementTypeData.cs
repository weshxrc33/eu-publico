// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AchievementTypeData : CSVBaseData, IGetId // TypeDefIndex: 11213
{

	// Fields
	public uint AchievementType; // 0x10
	public ResourceID TypeIcon; // 0x14
	public string TypeIconCDN; // 0x18

	// Methods

	// RVA: 0x42E3C10 Offset: 0x42E3C10 VA: 0x42E3C10 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E3C6C Offset: 0x42E3C6C VA: 0x42E3C6C Slot: 14
	public uint GetId() { }

	// RVA: 0x42E3CC4 Offset: 0x42E3CC4 VA: 0x42E3CC4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E3D1C Offset: 0x42E3D1C VA: 0x42E3D1C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E3D74 Offset: 0x42E3D74 VA: 0x42E3D74 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E3E98 Offset: 0x42E3E98 VA: 0x42E3E98
	public void .ctor() { }

	// RVA: 0x42E3F20 Offset: 0x42E3F20 VA: 0x42E3F20
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E3F6C Offset: 0x42E3F6C VA: 0x42E3F6C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E3F74 Offset: 0x42E3F74 VA: 0x42E3F74
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E3F7C Offset: 0x42E3F7C VA: 0x42E3F7C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
