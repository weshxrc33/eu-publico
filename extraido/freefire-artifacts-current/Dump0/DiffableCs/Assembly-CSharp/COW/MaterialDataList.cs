// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MaterialDataList : CSVBaseData, IGetId // TypeDefIndex: 11270
{

	// Fields
	public uint backpackID; // 0x10
	public uint[] refIDs; // 0x18

	// Methods

	// RVA: 0x43F3EA0 Offset: 0x43F3EA0 VA: 0x43F3EA0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F3EFC Offset: 0x43F3EFC VA: 0x43F3EFC Slot: 14
	public uint GetId() { }

	// RVA: 0x43F3F54 Offset: 0x43F3F54 VA: 0x43F3F54 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F42BC Offset: 0x43F42BC VA: 0x43F42BC
	public void .ctor() { }

	// RVA: 0x43F4368 Offset: 0x43F4368 VA: 0x43F4368
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F43B4 Offset: 0x43F43B4 VA: 0x43F43B4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
