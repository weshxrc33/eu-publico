// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerCSRankingInfoRes // TypeDefIndex: 7660
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x1C
	[ProtoMember(4)]
	public uint max_rank; // 0x20
	[ProtoMember(5)]
	public uint ranking_points; // 0x24
	[ProtoMember(6)]
	public bool show_rank; // 0x28
	[ProtoMember(7)]
	public uint star; // 0x2C
	[ProtoMember(8)]
	public uint hang_ups; // 0x30
	[ProtoMember(9)]
	public bool is_hang_up_ban; // 0x34
	[ProtoMember(10)]
	public uint star_protect_points; // 0x38
	[ProtoMember(11)]
	public uint games_played; // 0x3C
	[ProtoMember(12)]
	public CSRankingInfo last_season_info; // 0x40
	[ProtoMember(13)]
	public uint peak_rank_pos; // 0x48
	[ProtoMember(14)]
	public uint cs_ranking_bot_points; // 0x4C
	[ProtoMember(15)]
	public bool reset_reward; // 0x50
	[ProtoMember(16)]
	public uint season_reset_rank; // 0x54
	[ProtoMember(17)]
	public uint battle_points; // 0x58
	[ProtoMember(18)]
	public uint streak_wins; // 0x5C
	[ProtoMember(19)]
	public uint actual_battle_points; // 0x60
	[ProtoMember(20)]
	public bool use_battle_points; // 0x64
	[ProtoMember(21)]
	public uint rank_sort_id; // 0x68
	[ProtoMember(22)]
	public uint max_rank_sort; // 0x6C
	[ProtoMember(24)]
	public bool show_cs_rank; // 0x70
	[ProtoMember(25)]
	public uint heroic_count; // 0x74
	[ProtoMember(26)]
	public uint rewarded_rank_sort; // 0x78
	[ProtoMember(27)]
	public uint battle_point_lower; // 0x7C
	[ProtoMember(28)]
	public uint battle_point_upper; // 0x80
	[ProtoMember(29)]
	public int streak_result_total; // 0x84
	[ProtoMember(30)]
	public bool can_show_season_replay; // 0x88
	[ProtoMember(31)]
	public VeteranCSRankingMMDecayInfo veteran_cs_ranking_mm_decay_infos; // 0x90
	[ProtoMember(32)]
	public uint mmr; // 0x98
	[ProtoMember(33)]
	public uint rank_master_level; // 0x9C
	[ProtoMember(34)]
	public bool can_show_season_replay_btn; // 0xA0
	[ProtoMember(35)]
	public RankingWinPass win_pass; // 0xA8
	[ProtoMember(36)]
	public uint rank_group; // 0xB0
	[ProtoMember(37)]
	public uint star_protect_extra_score; // 0xB4
	[ProtoMember(38)]
	public bool have_protect_card; // 0xB8
	[ProtoMember(39)]
	public bool possible_upgrade_rank; // 0xB9
	[ProtoMember(40)]
	public bool possible_upgrade_rank_group; // 0xBA
	[ProtoMember(41)]
	public bool possible_lower_rank; // 0xBB
	[ProtoMember(42)]
	public bool have_full_pre_group_protect; // 0xBC
	[ProtoMember(43)]
	public List<MapProtectionCnt> map_protection_cnt; // 0xC0
	[ProtoMember(44)]
	public uint max_ranking_points; // 0xC8
	[ProtoMember(45)]
	public uint last_season_max_rp; // 0xCC
	[ProtoMember(46)]
	public RankingCertificationInfo ranking_certification_info; // 0xD0
	[ProtoMember(47)]
	public bool show_ranking_certification; // 0xD8
	[ProtoMember(48)]
	public ERanking.CSLastMatchMVPType last_match_mvp_type; // 0xDC
	[ProtoMember(49)]
	public int daily_delta_ranking_points; // 0xE0

	// Methods

	// RVA: 0x3A976F8 Offset: 0x3A976F8 VA: 0x3A976F8
	public void .ctor() { }
}
