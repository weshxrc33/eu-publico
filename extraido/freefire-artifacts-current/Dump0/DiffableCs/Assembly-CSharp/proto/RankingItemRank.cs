// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingItemRank : IMessage // TypeDefIndex: 10431
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint buy_rank; // 0x14
	[ProtoMember(3)]
	public uint use_rank; // 0x18
	[ProtoMember(4)]
	public RankingItemRankAffectedSeason which_season; // 0x1C
	[ProtoMember(5)]
	public uint buy_rank_sort_id; // 0x20
	[ProtoMember(6)]
	public uint use_rank_sort_id; // 0x24

	// Methods

	// RVA: 0x3EC4A54 Offset: 0x3EC4A54 VA: 0x3EC4A54
	public void .ctor() { }

	// RVA: 0x3EC4A5C Offset: 0x3EC4A5C VA: 0x3EC4A5C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
