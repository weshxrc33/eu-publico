// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchIncome // TypeDefIndex: 7567
{

	// Fields
	[ProtoMember(1)]
	public uint exp; // 0x10
	[ProtoMember(2)]
	public uint coins; // 0x14
	[ProtoMember(3)]
	public uint rank_points; // 0x18
	[ProtoMember(4)]
	public uint kill_points; // 0x1C
	[ProtoMember(5)]
	public uint damage_points; // 0x20
	[ProtoMember(6)]
	public uint level_before; // 0x24
	[ProtoMember(7)]
	public uint level_after; // 0x28
	[ProtoMember(8)]
	public uint exp_before; // 0x2C
	[ProtoMember(9)]
	public uint exp_after; // 0x30
	[ProtoMember(10)]
	public uint coins_before; // 0x34
	[ProtoMember(11)]
	public uint coins_after; // 0x38
	[ProtoMember(12)]
	public uint coins_gained_today; // 0x3C
	[ProtoMember(13)]
	public uint coins_gain_limit; // 0x40
	[ProtoMember(14)]
	public int mmr_delta; // 0x44
	[ProtoMember(15)]
	public int ranking_points_delta; // 0x48
	[ProtoMember(16)]
	public int ranking_points_before; // 0x4C
	[ProtoMember(17)]
	public int ranking_points_after; // 0x50
	[ProtoMember(18)]
	public AwardData level_rewards; // 0x58
	[ProtoMember(19)]
	public uint daily_reward_exp; // 0x60
	[ProtoMember(20)]
	public uint daily_reward_coins; // 0x64
	[ProtoMember(24)]
	public uint rank_before; // 0x68
	[ProtoMember(25)]
	public uint rank_after; // 0x6C
	[ProtoMember(26)]
	public bool has_rank_upgrade_rewards; // 0x70
	[ProtoMember(27)]
	public bool is_rank; // 0x71
	[ProtoMember(28)]
	public bool is_logout_match; // 0x72
	[ProtoMember(32)]
	public uint honor_point_delta; // 0x74
	[ProtoMember(33)]
	public List<GameDrop> game_drops; // 0x78
	[ProtoMember(40)]
	public bool is_loss_prevented; // 0x80
	[ProtoMember(42)]
	public uint coin_limit_event_bonus; // 0x84
	[ProtoMember(44)]
	public RankingPointsDetail ranking_points_detail; // 0x88
	[ProtoMember(45)]
	public uint race_point_delta; // 0x90
	[ProtoMember(46)]
	public uint ranking_token_id; // 0x94
	[ProtoMember(47)]
	public uint ranking_token_delta; // 0x98
	[ProtoMember(48)]
	public uint ranking_token_num; // 0x9C
	[ProtoMember(49)]
	public CoinsDetail coins_detail; // 0xA0
	[ProtoMember(50)]
	public ExpDetail exp_detail; // 0xA8
	[ProtoMember(51)]
	public PetExpDetail pet_exp_detail; // 0xB0
	[ProtoMember(53)]
	public List<IngameItem> ingame_items; // 0xB8
	[ProtoMember(54)]
	public uint ranking_token_max; // 0xC0
	[ProtoMember(55)]
	public bool is_double_ranking_point_activity; // 0xC4
	[ProtoMember(56)]
	public bool is_double_token_activity; // 0xC5
	[ProtoMember(57)]
	public uint double_ranking_point_card_id; // 0xC8
	[ProtoMember(58)]
	public uint chip_num; // 0xCC
	[ProtoMember(59)]
	public uint no_deduct_card_id; // 0xD0
	[ProtoMember(60)]
	public bool is_championship; // 0xD4
	[ProtoMember(62, IsPacked = true)]
	public uint[] linkage_award_ids; // 0xD8
	[ProtoMember(63)]
	public bool is_cs_rank; // 0xE0
	[ProtoMember(64)]
	public bool is_cs_rank_protect; // 0xE1
	[ProtoMember(65)]
	public bool is_cs_streak_bonus; // 0xE2
	[ProtoMember(66)]
	public float random_map_rp_param; // 0xE4
	[ProtoMember(67)]
	public uint pre_cs_star_protect_points; // 0xE8
	[ProtoMember(68)]
	public uint cur_cs_star_protect_points; // 0xEC
	[ProtoMember(69)]
	public bool is_cs_star_protect; // 0xF0
	[ProtoMember(70)]
	public uint pre_br_heroic_count; // 0xF4
	[ProtoMember(71)]
	public uint after_br_heroic_count; // 0xF8
	[ProtoMember(72)]
	public uint pre_cs_heroic_count; // 0xFC
	[ProtoMember(73)]
	public uint after_cs_heroic_count; // 0x100
	[ProtoMember(74)]
	public bool is_periodic_rank; // 0x104
	[ProtoMember(75)]
	public bool is_periodic_rank_protect; // 0x105
	[ProtoMember(76)]
	public bool is_periodic_streak_bonus; // 0x106
	[ProtoMember(77)]
	public uint pre_periodic_ranking_protect_points; // 0x108
	[ProtoMember(78)]
	public uint cur_periodic_ranking_protect_points; // 0x10C
	[ProtoMember(79)]
	public bool is_periodic_ranking_protect; // 0x110
	[ProtoMember(81)]
	public bool is_anti_hack_protect; // 0x111
	[ProtoMember(82)]
	public uint cs_protect_compensation_points; // 0x114
	[ProtoMember(83)]
	public AwardData ranking_task_award; // 0x118
	[ProtoMember(84)]
	public TeamUpTokenDetail team_up_token_detail; // 0x120
	[ProtoMember(85)]
	public float br_multi_map_buff_ratio; // 0x128
	[ProtoMember(86)]
	public float cs_multi_map_buff_ratio; // 0x12C
	[ProtoMember(87)]
	public uint cs_delta_points_before_multi_map_buff; // 0x130
	[ProtoMember(88)]
	public bool map_rp_protect; // 0x134
	[ProtoMember(89)]
	public bool map_rp_protect_task; // 0x135
	[ProtoMember(90)]
	public uint protect_points_add_stars; // 0x138
	[ProtoMember(91)]
	public uint cs_task_protect_points; // 0x13C
	[ProtoMember(94)]
	public bool is_cs_special_mode_protect; // 0x140
	[ProtoMember(95)]
	public uint cs_special_mode_protect_times; // 0x144
	[ProtoMember(96)]
	public bool is_battle_points_rank_upgrade; // 0x148
	[ProtoMember(97)]
	public VeteranRankProtectInfo vrp_info; // 0x150
	[ProtoMember(98)]
	public bool vrp_effect; // 0x158
	[ProtoMember(99)]
	public uint protection_battle_points; // 0x15C
	[ProtoMember(100)]
	public uint pre_max_rank; // 0x160
	[ProtoMember(101)]
	public uint rank_sort_after; // 0x164
	[ProtoMember(102)]
	public uint clan_bonus_ranking_card_id; // 0x168
	[ProtoMember(103)]
	public bool has_first_rank_rewards; // 0x16C
	[ProtoMember(104)]
	public uint pre_battle_points; // 0x170
	[ProtoMember(105)]
	public uint cur_battle_points; // 0x174
	[ProtoMember(106)]
	public GuildWarDetail guild_war_detail; // 0x178
	[ProtoMember(107)]
	public uint clan_match_activeness_delta; // 0x180
	[ProtoMember(108)]
	public TeamUpTokenDetail team_up_clan_activeness_detail; // 0x188
	[ProtoMember(109)]
	public ExchangeChangeData exchange_data; // 0x190
	[ProtoMember(110)]
	public ExchangeChangeData ranking_task_exchange_data; // 0x198
	[ProtoMember(111)]
	public int clan_ranking_card_award_protect_points; // 0x1A0
	[ProtoMember(112)]
	public bool first_reach; // 0x1A4
	[ProtoMember(113)]
	public uint cs_ranking_draw_protect_points; // 0x1A8
	[ProtoMember(114)]
	public uint cs_special_task_id; // 0x1AC
	[ProtoMember(115)]
	public uint cs_special_task_protect_points; // 0x1B0
	[ProtoMember(116)]
	public uint br_special_task_id; // 0x1B4
	[ProtoMember(117)]
	public bool behavior_ban_drop; // 0x1B8
	[ProtoMember(118)]
	public RankingCreditPunish ranking_credit_punish; // 0x1C0
	[ProtoMember(119)]
	public bool credit_score_reduce; // 0x1C8
	[ProtoMember(120)]
	public uint win_pass_progress; // 0x1CC
	[ProtoMember(121)]
	public bool br_ranking_is_streak_pos_rp; // 0x1D0
	[ProtoMember(122)]
	public List<IngameDropItemInfo> ingame_drop_info; // 0x1D8
	[ProtoMember(123)]
	public uint cs_multi_mode_protect_points; // 0x1E0
	[ProtoMember(124)]
	public float br_multi_mode_bonus_ratio; // 0x1E4
	[ProtoMember(125)]
	public List<ExchangedAward> level_exchanged_awards; // 0x1E8
	[ProtoMember(126)]
	public uint spectate_reward_coins; // 0x1F0
	[ProtoMember(127)]
	public bool is_hippo_crisis_rank; // 0x1F4
	[ProtoMember(128)]
	public HippoRankingPointsDetail hippo_ranking_points_detail; // 0x1F8
	[ProtoMember(129)]
	public bool is_hippo_crisis_tutorial; // 0x200
	[ProtoMember(201)]
	public uint cs_supreme_sword_king_kill_asst_protect_points; // 0x204
	[ProtoMember(202)]
	public bool is_pre_toxic_check_success; // 0x208
	[ProtoMember(203)]
	public bool is_cs_peak_rank; // 0x209
	[ProtoMember(204)]
	public int cs_peak_energy_before; // 0x20C
	[ProtoMember(205)]
	public int cs_peak_energy_after; // 0x210
	[ProtoMember(206)]
	public bool first_frozen_peak_energy; // 0x214
	[ProtoMember(207)]
	public uint consumed_peak_energy; // 0x218
	[ProtoMember(208)]
	public uint ranking_point_bonus_card_id; // 0x21C
	[ProtoMember(209)]
	public int cs_peak_detected_behavior_penalty; // 0x220
	[ProtoMember(210)]
	public int cs_peak_teammate_behavior_compensation; // 0x224
	[ProtoMember(211)]
	public int d_dos_compensation_points; // 0x228
	[ProtoMember(212)]
	public uint cs_peak_mvp_bonus; // 0x22C
	[ProtoMember(213)]
	public uint cs_peak_daily_task_bonus; // 0x230
	[ProtoMember(214)]
	public bool is_daily_exp_limit_exceeded; // 0x234
	[ProtoMember(215)]
	public uint ranking_streak_gold; // 0x238
	[ProtoMember(216)]
	public uint ranking_streak_silver; // 0x23C
	[ProtoMember(217)]
	public bool is_gold_medal_quick_upgrade; // 0x240
	[ProtoMember(218)]
	public bool is_silver_medal_quick_upgrade; // 0x241
	[ProtoMember(219)]
	public uint gold_medals_needed_to_upgrade; // 0x244
	[ProtoMember(220)]
	public uint silver_medals_needed_to_upgrade; // 0x248
	[ProtoMember(221)]
	public bool teaming_isolation_triggered; // 0x24C
	[ProtoMember(222)]
	public int teaming_discount_points; // 0x250
	[ProtoMember(223)]
	public bool teaming_star_suppressed; // 0x254
	[ProtoMember(224)]
	public RankYearAutoOpenedDetail rank_year_auto_opened_detail; // 0x258
	[ProtoMember(225)]
	public RankingCertificationChange ranking_certification_change; // 0x260
	[ProtoMember(226)]
	public SeasonYearScoreProgress season_year_score_progress; // 0x268
	[ProtoMember(227)]
	public uint pre_br_master_count; // 0x270
	[ProtoMember(228)]
	public uint after_br_master_count; // 0x274
	[ProtoMember(229)]
	public uint pre_cs_master_count; // 0x278
	[ProtoMember(230)]
	public uint after_cs_master_count; // 0x27C
	[ProtoMember(231)]
	public uint br_grandmaster_count; // 0x280
	[ProtoMember(232)]
	public uint cs_grandmaster_count; // 0x284
	[ProtoMember(233)]
	public uint streak_lose; // 0x288
	[ProtoMember(234, IsPacked = true)]
	public uint[] training_recommend_contents; // 0x290

	// Methods

	// RVA: 0x3A94E84 Offset: 0x3A94E84 VA: 0x3A94E84
	public void .ctor() { }
}
