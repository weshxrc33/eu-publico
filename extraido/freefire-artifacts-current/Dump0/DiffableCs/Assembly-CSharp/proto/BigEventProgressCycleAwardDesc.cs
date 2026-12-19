// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventProgressCycleAwardDesc // TypeDefIndex: 10593
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint event_part_id; // 0x14
	[ProtoMember(3)]
	public uint cycle_progress; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> award_items; // 0x20
	[ProtoMember(5)]
	public uint max_num; // 0x28
	[ProtoMember(6)]
	public uint cdnid; // 0x2C

	// Methods

	// RVA: 0x3FBA0EC Offset: 0x3FBA0EC VA: 0x3FBA0EC
	public void .ctor() { }
}
