// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPCycleGoods : IMessage // TypeDefIndex: 10394
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint cycle_level; // 0x14
	[ProtoMember(3)]
	public AwardDesc award; // 0x18

	// Methods

	// RVA: 0x3EC072C Offset: 0x3EC072C VA: 0x3EC072C
	public void .ctor() { }

	// RVA: 0x3EC0734 Offset: 0x3EC0734 VA: 0x3EC0734 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
