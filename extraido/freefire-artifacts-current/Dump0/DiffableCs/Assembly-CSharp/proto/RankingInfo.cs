// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingInfo // TypeDefIndex: 7640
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
	public uint peak_rank_pos; // 0x20
	[ProtoMember(6)]
	public uint max_rank_sort; // 0x24
	[ProtoMember(7)]
	public List<RankingCertificationSummary> ranking_certifications; // 0x28
	[ProtoMember(8)]
	public bool show_ranking_certification; // 0x30

	// Methods

	// RVA: 0x3A97448 Offset: 0x3A97448 VA: 0x3A97448
	public void .ctor() { }
}
