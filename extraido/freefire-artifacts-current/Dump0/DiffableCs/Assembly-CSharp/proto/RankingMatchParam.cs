// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingMatchParam : IMessage // TypeDefIndex: 10351
{

	// Fields
	[ProtoMember(1)]
	public int solo_chicken_points; // 0x10
	[ProtoMember(2)]
	public int dual_chicken_points; // 0x14
	[ProtoMember(3)]
	public int squad_chicken_points; // 0x18
	[ProtoMember(7)]
	public int knockdown_points; // 0x1C
	[ProtoMember(8)]
	public int revive_points; // 0x20
	[ProtoMember(9)]
	public uint solo_battle_score_limit; // 0x24
	[ProtoMember(10)]
	public uint solo_kill_add; // 0x28
	[ProtoMember(11)]
	public uint solo_kill_multi; // 0x2C
	[ProtoMember(12)]
	public uint group_battle_score_limit; // 0x30
	[ProtoMember(13)]
	public uint group_kill_add; // 0x34
	[ProtoMember(14)]
	public uint group_kill_multi; // 0x38
	[ProtoMember(15)]
	public uint damage_per_score; // 0x3C
	[ProtoMember(16)]
	public int down_points; // 0x40
	[ProtoMember(17)]
	public int fratricide_points; // 0x44
	[ProtoMember(18)]
	public uint first_win_rank; // 0x48
	[ProtoMember(19)]
	public uint first_win_kill; // 0x4C
	[ProtoMember(20)]
	public uint ranking_token_id; // 0x50
	[ProtoMember(21)]
	public uint most_token_given; // 0x54
	[ProtoMember(22)]
	public float ranking_extra_coins; // 0x58
	[ProtoMember(23)]
	public float ranking_extra_exp; // 0x5C
	[ProtoMember(24)]
	public int birth_island_quit_deduct; // 0x60
	[ProtoMember(28)]
	public uint rp_range_add_bp_lower; // 0x64
	[ProtoMember(29)]
	public uint rp_range_add_bp_upper; // 0x68
	[ProtoMember(30)]
	public int relife_teammate_points; // 0x6C
	[ProtoMember(31)]
	public int be_relife_points; // 0x70
	[ProtoMember(32)]
	public uint min_rank_show; // 0x74
	[ProtoMember(34)]
	public int revive_points_max; // 0x78
	[ProtoMember(35)]
	public int relife_points_max; // 0x7C
	[ProtoMember(36)]
	public int heal_per_score; // 0x80
	[ProtoMember(37)]
	public int heal_score_max; // 0x84
	[ProtoMember(38)]
	public float br_multi_map_buff_ratio; // 0x88
	[ProtoMember(39)]
	public uint br_multi_map_buff_rank_point_max; // 0x8C
	[DefaultValue("")]
	[ProtoMember(40)]
	public string region; // 0x90
	[ProtoMember(41)]
	public int death_points; // 0x98
	[ProtoMember(42)]
	public uint min_rank_sort_id_show; // 0x9C
	[ProtoMember(43)]
	public uint grandmaster_show_rank_timeout_limit; // 0xA0
	[ProtoMember(44)]
	public uint br_max_keep_season_count; // 0xA4
	[ProtoMember(45)]
	public uint bot_knockdown_points; // 0xA8
	[ProtoMember(46)]
	public uint bot_solo_kill_add; // 0xAC
	[ProtoMember(47)]
	public uint bot_group_kill_add; // 0xB0
	[ProtoMember(48)]
	public uint solo_king_points; // 0xB4
	[ProtoMember(49)]
	public uint dual_king_points; // 0xB8
	[ProtoMember(50)]
	public uint squad_king_points; // 0xBC
	[ProtoMember(51)]
	public uint recent_performance_match_count; // 0xC0
	[ProtoMember(52)]
	public uint recent_performance_min_match_count; // 0xC4
	[ProtoMember(53)]
	public uint ob44_dragon_boss_points; // 0xC8
	[ProtoMember(54)]
	public uint max_bot_point; // 0xCC
	[ProtoMember(55)]
	public uint default_player_count; // 0xD0
	[ProtoMember(56)]
	public double br_ranking_score_power; // 0xD8
	[ProtoMember(57)]
	public uint min_player_count; // 0xE0
	[ProtoMember(58)]
	public uint max_player_count; // 0xE4
	[ProtoMember(59)]
	public uint supreme_sword_king_kill_point; // 0xE8
	[ProtoMember(60)]
	public uint supreme_sword_king_kill_point_limit; // 0xEC
	[ProtoMember(61)]
	public uint supreme_sword_kill_king_point; // 0xF0
	[ProtoMember(62)]
	public uint smurf_upgrade_min_rank; // 0xF4
	[ProtoMember(63)]
	public uint smurf_upgrade_max_rp; // 0xF8

	// Methods

	// RVA: 0x3EBC208 Offset: 0x3EBC208 VA: 0x3EBC208
	public void .ctor() { }

	// RVA: 0x3EBC26C Offset: 0x3EBC26C VA: 0x3EBC26C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
