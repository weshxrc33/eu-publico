// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomSettingTypeData : CSVBaseData, IGetId // TypeDefIndex: 11848
{

	// Fields
	public uint SettingEnum; // 0x10
	public uint Sorting; // 0x14
	public uint Type; // 0x18

	// Methods

	// RVA: 0x500A714 Offset: 0x500A714 VA: 0x500A714 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500A770 Offset: 0x500A770 VA: 0x500A770 Slot: 14
	public uint GetId() { }

	// RVA: 0x500A7C8 Offset: 0x500A7C8 VA: 0x500A7C8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x500A820 Offset: 0x500A820 VA: 0x500A820 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x500A878 Offset: 0x500A878 VA: 0x500A878 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x500A938 Offset: 0x500A938 VA: 0x500A938
	public void .ctor() { }

	// RVA: 0x500A9C0 Offset: 0x500A9C0 VA: 0x500A9C0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500AA0C Offset: 0x500AA0C VA: 0x500AA0C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x500AA14 Offset: 0x500AA14 VA: 0x500AA14
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x500AA1C Offset: 0x500AA1C VA: 0x500AA1C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
