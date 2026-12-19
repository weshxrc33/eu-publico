// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ItemMarkPointUIStyleData : CSVBaseData, IGetId // TypeDefIndex: 11603
{

	// Fields
	public uint ItemMarkPointType; // 0x10
	public float BigMapY; // 0x14
	public float BigMapX; // 0x18
	public float MiniMapY; // 0x1C
	public float MiniMapX; // 0x20

	// Methods

	// RVA: 0x4CA5DFC Offset: 0x4CA5DFC VA: 0x4CA5DFC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CA5E58 Offset: 0x4CA5E58 VA: 0x4CA5E58 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CA5EB0 Offset: 0x4CA5EB0 VA: 0x4CA5EB0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CA5F08 Offset: 0x4CA5F08 VA: 0x4CA5F08 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CA5F60 Offset: 0x4CA5F60 VA: 0x4CA5F60 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CA6060 Offset: 0x4CA6060 VA: 0x4CA6060
	public void .ctor() { }

	// RVA: 0x4CA60E8 Offset: 0x4CA60E8 VA: 0x4CA60E8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CA6134 Offset: 0x4CA6134 VA: 0x4CA6134
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CA613C Offset: 0x4CA613C VA: 0x4CA613C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CA6144 Offset: 0x4CA6144 VA: 0x4CA6144
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
