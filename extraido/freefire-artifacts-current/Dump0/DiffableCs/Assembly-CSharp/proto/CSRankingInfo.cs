// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingInfo // TypeDefIndex: 7664
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint max_rank; // 0x18
	[ProtoMember(4)]
	public uint ranking_points; // 0x1C
	[ProtoMember(5)]
	public uint game_played; // 0x20
	[ProtoMember(6)]
	public uint peak_rank_pos; // 0x24
	[ProtoMember(7)]
	public uint max_rank_sort; // 0x28
	[ProtoMember(8)]
	public List<RankingCertificationSummary> ranking_certifications; // 0x30
	[ProtoMember(9)]
	public bool show_ranking_certification; // 0x38

	// Methods

	// RVA: 0x3A987BC Offset: 0x3A987BC VA: 0x3A987BC
	public void .ctor() { }
}
