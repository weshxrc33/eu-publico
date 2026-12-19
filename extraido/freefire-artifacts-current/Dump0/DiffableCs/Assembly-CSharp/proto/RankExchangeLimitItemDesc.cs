// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankExchangeLimitItemDesc : IMessage // TypeDefIndex: 10424
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public uint type; // 0x18
	[ProtoMember(4)]
	public uint suit_id; // 0x1C
	[ProtoMember(5)]
	public uint br_award_rank; // 0x20
	[ProtoMember(6)]
	public uint cs_award_rank; // 0x24
	[ProtoMember(7)]
	public uint br_award_rank_sort_id; // 0x28
	[ProtoMember(8)]
	public uint cs_award_rank_sort_id; // 0x2C

	// Methods

	// RVA: 0x3EC3F98 Offset: 0x3EC3F98 VA: 0x3EC3F98
	public void .ctor() { }

	// RVA: 0x3EC3FA0 Offset: 0x3EC3FA0 VA: 0x3EC3FA0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
