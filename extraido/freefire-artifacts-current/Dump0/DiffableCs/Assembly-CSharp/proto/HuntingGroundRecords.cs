// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HuntingGroundRecords : IMessage // TypeDefIndex: 7218
{

	// Fields
	[ProtoMember(1)]
	public uint difficulty; // 0x10
	[ProtoMember(2)]
	public uint max_round; // 0x14
	[ProtoMember(3)]
	public long fastest_time; // 0x18
	[ProtoMember(4)]
	public uint max_damage; // 0x20
	[ProtoMember(5)]
	public uint period_id; // 0x24

	// Methods

	// RVA: 0x3A8E194 Offset: 0x3A8E194 VA: 0x3A8E194
	public void .ctor() { }

	// RVA: 0x3A8E19C Offset: 0x3A8E19C VA: 0x3A8E19C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
