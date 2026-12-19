// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerHistorySeasonRankInfo // TypeDefIndex: 7228
{

	// Fields
	[ProtoMember(1)]
	public uint season; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint max_rank; // 0x18
	[ProtoMember(4)]
	public uint peak_rank_pos; // 0x1C
	[ProtoMember(5)]
	public uint ranking_points; // 0x20
	[ProtoMember(6)]
	public uint star; // 0x24
	[ProtoMember(7)]
	public uint max_rank_sort; // 0x28
	[ProtoMember(8)]
	public uint rank_master_level; // 0x2C
	[ProtoMember(9)]
	public uint most_top_pos; // 0x30
	[ProtoMember(10)]
	public uint max_rank_master_level; // 0x34
	[ProtoMember(11)]
	public List<RankingCertificationSummary> ranking_certifications; // 0x38
	[ProtoMember(12)]
	public bool show_ranking_certification; // 0x40
	[ProtoMember(13)]
	public uint max_ranking_points; // 0x44

	// Methods

	// RVA: 0x3A8EA98 Offset: 0x3A8EA98 VA: 0x3A8EA98
	public void .ctor() { }
}
