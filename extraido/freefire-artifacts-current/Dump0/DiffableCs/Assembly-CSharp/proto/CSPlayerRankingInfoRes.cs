// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerRankingInfoRes // TypeDefIndex: 7628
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
	public RankingInfo last_season_info; // 0x30
	[ProtoMember(8)]
	public uint match_token_num; // 0x38
	[ProtoMember(9)]
	public uint ranking_bot_points; // 0x3C
	[ProtoMember(10)]
	public uint peak_rank_pos; // 0x40
	[ProtoMember(11)]
	public bool reset_reward; // 0x44
	[ProtoMember(12)]
	public uint season_reset_rank; // 0x48
	[ProtoMember(13)]
	public uint games_played; // 0x4C
	[ProtoMember(14)]
	public uint streak_wins; // 0x50
	[ProtoMember(15)]
	public uint rank_sort_id; // 0x54
	[ProtoMember(16)]
	public uint max_rank_sort; // 0x58
	[ProtoMember(18)]
	public bool show_br_rank; // 0x5C
	[ProtoMember(19)]
	public uint heroic_count; // 0x60
	[ProtoMember(20)]
	public uint rewarded_rank_sort; // 0x64
	[ProtoMember(21)]
	public bool can_show_season_replay; // 0x68
	[ProtoMember(22)]
	public uint mmr; // 0x6C
	[ProtoMember(23)]
	public VeteranRankingMMDecayInfo veteran_ranking_mm_decay_infos; // 0x70
	[ProtoMember(24)]
	public uint rank_master_level; // 0x78
	[ProtoMember(25)]
	public bool can_show_season_replay_btn; // 0x7C
	[ProtoMember(26)]
	public int streak_result_total; // 0x80
	[ProtoMember(27)]
	public RankingWinPass win_pass; // 0x88
	[ProtoMember(28)]
	public uint rank_group; // 0x90
	[ProtoMember(29)]
	public bool have_protect_card; // 0x94
	[ProtoMember(30)]
	public bool possible_upgrade_rank_group; // 0x95
	[ProtoMember(31)]
	public bool possible_upgrade_rank; // 0x96
	[ProtoMember(32)]
	public bool possible_lower_rank; // 0x97
	[ProtoMember(33)]
	public bool have_full_pre_group_protect; // 0x98
	[ProtoMember(34)]
	public List<MapProtectionCnt> map_protection_cnt; // 0xA0
	[ProtoMember(35)]
	public RankingCertificationInfo ranking_certification_info; // 0xA8
	[ProtoMember(36)]
	public bool show_ranking_certification; // 0xB0
	[ProtoMember(37)]
	public uint streak_gold; // 0xB4
	[ProtoMember(38)]
	public uint streak_silver; // 0xB8
	[ProtoMember(39)]
	public uint medal_skip_cooldown; // 0xBC
	[ProtoMember(40)]
	public int daily_delta_ranking_points; // 0xC0

	// Methods

	// RVA: 0x3A95F68 Offset: 0x3A95F68 VA: 0x3A95F68
	public void .ctor() { }
}
