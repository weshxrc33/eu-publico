// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TaskData : CSVBaseData, IGetId // TypeDefIndex: 11925
{

	// Fields
	public uint Id; // 0x10
	public string IconName; // 0x18
	public string Name; // 0x20
	public string Desc; // 0x28
	public ResourceID Prefab; // 0x30
	public bool CanDoForbid; // 0x34
	public string CivilAlert; // 0x38
	public string WolfAlert; // 0x40
	public int TaskGroup; // 0x48

	// Methods

	// RVA: 0x50CF0CC Offset: 0x50CF0CC VA: 0x50CF0CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50CF128 Offset: 0x50CF128 VA: 0x50CF128 Slot: 14
	public uint GetId() { }

	// RVA: 0x50CF180 Offset: 0x50CF180 VA: 0x50CF180 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50CF494 Offset: 0x50CF494 VA: 0x50CF494
	public void .ctor() { }

	// RVA: 0x50CF51C Offset: 0x50CF51C VA: 0x50CF51C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50CF568 Offset: 0x50CF568 VA: 0x50CF568
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
