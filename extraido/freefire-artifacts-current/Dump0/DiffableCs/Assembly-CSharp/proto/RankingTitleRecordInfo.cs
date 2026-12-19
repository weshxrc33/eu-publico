// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingTitleRecordInfo // TypeDefIndex: 7001
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint leaderboard_type; // 0x14
	[ProtoMember(3)]
	public RankingTitleInfo best_title; // 0x18
	[ProtoMember(4)]
	public uint peak_rank_pos; // 0x20
	[ProtoMember(5)]
	public long peak_rank_time; // 0x28

	// Methods

	// RVA: 0x3A8A738 Offset: 0x3A8A738 VA: 0x3A8A738
	public void .ctor() { }
}
