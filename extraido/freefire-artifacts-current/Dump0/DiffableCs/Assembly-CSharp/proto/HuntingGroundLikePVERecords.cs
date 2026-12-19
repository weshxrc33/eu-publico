// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HuntingGroundLikePVERecords : IMessage // TypeDefIndex: 7222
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
	[ProtoMember(6)]
	public uint highest_score; // 0x28
	[ProtoMember(7)]
	public uint total_score; // 0x2C
	[ProtoMember(8)]
	public uint last_period_id; // 0x30
	[ProtoMember(9)]
	public uint period_max_round; // 0x34
	[ProtoMember(10)]
	public long period_fastest_time; // 0x38

	// Methods

	// RVA: 0x3A8E7C8 Offset: 0x3A8E7C8 VA: 0x3A8E7C8
	public void .ctor() { }

	// RVA: 0x3A8E7D0 Offset: 0x3A8E7D0 VA: 0x3A8E7D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
