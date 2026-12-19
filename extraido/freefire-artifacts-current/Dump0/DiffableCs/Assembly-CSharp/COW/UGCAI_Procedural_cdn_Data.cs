// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAI_Procedural_cdn_Data : CSVBaseData, IGetId // TypeDefIndex: 11960
{

	// Fields
	public uint ID; // 0x10
	public string cdn_link; // 0x18

	// Methods

	// RVA: 0x50D8810 Offset: 0x50D8810 VA: 0x50D8810 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D886C Offset: 0x50D886C VA: 0x50D886C Slot: 14
	public uint GetId() { }

	// RVA: 0x50D88C4 Offset: 0x50D88C4 VA: 0x50D88C4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50D891C Offset: 0x50D891C VA: 0x50D891C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x50D8974 Offset: 0x50D8974 VA: 0x50D8974 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50D8A1C Offset: 0x50D8A1C VA: 0x50D8A1C
	public void .ctor() { }

	// RVA: 0x50D8AA4 Offset: 0x50D8AA4 VA: 0x50D8AA4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D8AF0 Offset: 0x50D8AF0 VA: 0x50D8AF0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x50D8AF8 Offset: 0x50D8AF8 VA: 0x50D8AF8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x50D8B00 Offset: 0x50D8B00 VA: 0x50D8B00
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
