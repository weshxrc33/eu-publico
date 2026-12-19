// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerRankingSeasonStatsRes // TypeDefIndex: 7630
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint games_played; // 0x1C
	[ProtoMember(4)]
	public uint max_rank; // 0x20
	[ProtoMember(5)]
	public uint max_ranking_points; // 0x24
	[ProtoMember(6)]
	public uint wins; // 0x28
	[ProtoMember(7)]
	public uint top_10_percent_times; // 0x2C
	[ProtoMember(8)]
	public uint top_50_percent_times; // 0x30
	[ProtoMember(9)]
	public uint survival_time; // 0x34
	[ProtoMember(10)]
	public uint moving_distance; // 0x38
	[ProtoMember(11)]
	public uint kills; // 0x3C
	[ProtoMember(12)]
	public uint damage; // 0x40
	[ProtoMember(13)]
	public uint one_game_most_kills; // 0x44
	[ProtoMember(14)]
	public uint one_game_most_damage; // 0x48
	[ProtoMember(15)]
	public uint head_shot_kills; // 0x4C
	[ProtoMember(16)]
	public uint revivals; // 0x50
	[ProtoMember(17)]
	public uint road_kills; // 0x54
	[ProtoMember(18)]
	public uint mvp_count; // 0x58
	[ProtoMember(19)]
	public uint streak_wins; // 0x5C
	[ProtoMember(20)]
	public uint throwing_kills; // 0x60
	[ProtoMember(21)]
	public uint deaths; // 0x64
	[ProtoMember(22)]
	public double rating_points; // 0x68
	[ProtoMember(23)]
	public uint rating_enabled_games; // 0x70
	[ProtoMember(24)]
	public uint gold_medal_cnt; // 0x74
	[ProtoMember(25)]
	public uint silver_medal_cnt; // 0x78
	[ProtoMember(26)]
	public uint max_streak_gold_medal; // 0x7C
	[ProtoMember(27)]
	public uint max_streak_silver_medal; // 0x80

	// Methods

	// RVA: 0x3A95FFC Offset: 0x3A95FFC VA: 0x3A95FFC
	public void .ctor() { }
}
