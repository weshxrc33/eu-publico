// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingCardDesc : IMessage // TypeDefIndex: 10432
{

	// Fields
	[ProtoMember(1)]
	public uint card_id; // 0x10
	[ProtoMember(2)]
	public uint ranking_point_times; // 0x14
	[ProtoMember(3)]
	public uint token_times; // 0x18
	[ProtoMember(4)]
	public bool is_no_deduct; // 0x1C
	[ProtoMember(5)]
	public uint lower_rank; // 0x20
	[ProtoMember(6)]
	public uint upper_rank; // 0x24
	[ProtoMember(7)]
	public uint card_type; // 0x28
	[ProtoMember(8)]
	public uint lower_rank_sort_id; // 0x2C
	[ProtoMember(9)]
	public uint upper_rank_sort_id; // 0x30
	[ProtoMember(10)]
	public int award_rank_point; // 0x34
	[ProtoMember(11)]
	public int min_point; // 0x38

	// Methods

	// RVA: 0x3EC4B54 Offset: 0x3EC4B54 VA: 0x3EC4B54
	public void .ctor() { }

	// RVA: 0x3EC4B5C Offset: 0x3EC4B5C VA: 0x3EC4B5C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
