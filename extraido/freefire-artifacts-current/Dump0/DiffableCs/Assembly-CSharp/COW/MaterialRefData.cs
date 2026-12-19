// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MaterialRefData : CSVBaseData, IGetId // TypeDefIndex: 11271
{

	// Fields
	public uint clothID; // 0x10
	public ResourceID maleMatRefID; // 0x14
	public ResourceID femaleMatRefID; // 0x18
	public ResourceID inGameMaleMatRefID; // 0x1C
	public ResourceID inGameFemaleMatRefID; // 0x20

	// Methods

	// RVA: 0x43F43BC Offset: 0x43F43BC VA: 0x43F43BC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F4418 Offset: 0x43F4418 VA: 0x43F4418 Slot: 14
	public uint GetId() { }

	// RVA: 0x43F4470 Offset: 0x43F4470 VA: 0x43F4470 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F46B8 Offset: 0x43F46B8 VA: 0x43F46B8
	public void .ctor() { }

	// RVA: 0x43F4740 Offset: 0x43F4740 VA: 0x43F4740
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F478C Offset: 0x43F478C VA: 0x43F478C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
