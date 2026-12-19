// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EventTriggerData : CSVBaseData, IGetId // TypeDefIndex: 11453
{

	// Fields
	public uint ID; // 0x10
	public uint BehaviorType1; // 0x14
	public uint value1; // 0x18
	public uint BehaviorType2; // 0x1C
	public uint value2; // 0x20
	public uint BehaviorType3; // 0x24
	public uint value3; // 0x28
	public string Desc; // 0x30

	// Methods

	// RVA: 0x4884178 Offset: 0x4884178 VA: 0x4884178 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x48841D4 Offset: 0x48841D4 VA: 0x48841D4 Slot: 14
	public uint GetId() { }

	// RVA: 0x488422C Offset: 0x488422C VA: 0x488422C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x48844AC Offset: 0x48844AC VA: 0x48844AC
	public void .ctor() { }

	// RVA: 0x4884534 Offset: 0x4884534 VA: 0x4884534
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4884580 Offset: 0x4884580 VA: 0x4884580
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
