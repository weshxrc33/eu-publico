// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SocialNPCConfig : CSVBaseData, IGetId // TypeDefIndex: 11898
{

	// Fields
	public string Region; // 0x10
	public string Endtime; // 0x18
	public string Starttime; // 0x20
	public string[] DialogueKey; // 0x28
	public uint ID; // 0x30
	public uint AvatarID; // 0x34

	// Methods

	// RVA: 0x5018D8C Offset: 0x5018D8C VA: 0x5018D8C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5018DE8 Offset: 0x5018DE8 VA: 0x5018DE8 Slot: 14
	public uint GetId() { }

	// RVA: 0x5018E40 Offset: 0x5018E40 VA: 0x5018E40 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5018E98 Offset: 0x5018E98 VA: 0x5018E98 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5018EF0 Offset: 0x5018EF0 VA: 0x5018EF0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5019030 Offset: 0x5019030 VA: 0x5019030
	public void .ctor() { }

	// RVA: 0x50190B8 Offset: 0x50190B8 VA: 0x50190B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5019104 Offset: 0x5019104 VA: 0x5019104
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501910C Offset: 0x501910C VA: 0x501910C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5019114 Offset: 0x5019114 VA: 0x5019114
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
