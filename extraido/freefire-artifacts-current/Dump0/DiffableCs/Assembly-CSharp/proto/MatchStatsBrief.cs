// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStatsBrief // TypeDefIndex: 7579
{

	// Fields
	[ProtoMember(1)]
	public int ranking_points_before; // 0x10
	[ProtoMember(2)]
	public int ranking_points_after; // 0x14
	[ProtoMember(3)]
	public int ranking_points_delta; // 0x18
	[ProtoMember(4)]
	public uint player_count_with_bot; // 0x1C
	[ProtoMember(5)]
	public uint rank_ingame; // 0x20
	[ProtoMember(6)]
	public uint kills; // 0x24
	[ProtoMember(7)]
	public uint team_count_with_bot; // 0x28
	[ProtoMember(8)]
	public uint rank_before; // 0x2C
	[ProtoMember(9)]
	public uint rank_after; // 0x30
	[ProtoMember(10)]
	public float rating_point; // 0x34
	[ProtoMember(11)]
	public uint resurrect_teammate_count; // 0x38
	[ProtoMember(12)]
	public RankingCertificationChange ranking_certification_change; // 0x40
	[ProtoMember(13)]
	public uint gold_medals_needed_to_upgrade; // 0x48
	[ProtoMember(14)]
	public uint silver_medals_needed_to_upgrade; // 0x4C

	// Methods

	// RVA: 0x3A95868 Offset: 0x3A95868 VA: 0x3A95868
	public void .ctor() { }
}
