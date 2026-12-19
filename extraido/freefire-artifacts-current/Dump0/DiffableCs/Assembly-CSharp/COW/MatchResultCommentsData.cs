// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MatchResultCommentsData : CSVBaseData, IGetId // TypeDefIndex: 11682
{

	// Fields
	public string KEY; // 0x10
	public string BGCDN; // 0x18
	public uint SortId; // 0x20
	public uint Type; // 0x24
	public uint Param1; // 0x28
	public uint Id; // 0x2C
	public ResourceID Icon; // 0x30

	// Methods

	// RVA: 0x4DD88F8 Offset: 0x4DD88F8 VA: 0x4DD88F8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DD8954 Offset: 0x4DD8954 VA: 0x4DD8954 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DD89AC Offset: 0x4DD89AC VA: 0x4DD89AC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DD8A04 Offset: 0x4DD8A04 VA: 0x4DD8A04 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DD8A5C Offset: 0x4DD8A5C VA: 0x4DD8A5C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DD8C10 Offset: 0x4DD8C10 VA: 0x4DD8C10
	public void .ctor() { }

	// RVA: 0x4DD8C98 Offset: 0x4DD8C98 VA: 0x4DD8C98
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DD8CE4 Offset: 0x4DD8CE4 VA: 0x4DD8CE4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DD8CEC Offset: 0x4DD8CEC VA: 0x4DD8CEC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DD8CF4 Offset: 0x4DD8CF4 VA: 0x4DD8CF4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
