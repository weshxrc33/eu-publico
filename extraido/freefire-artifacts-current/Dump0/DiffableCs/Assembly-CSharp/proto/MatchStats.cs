// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStats // TypeDefIndex: 7571
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public uint survival_time; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x24
	[ProtoMember(5)]
	public uint kills; // 0x28
	[ProtoMember(6)]
	public uint damage; // 0x2C
	[ProtoMember(7)]
	public uint moving_distance; // 0x30
	[ProtoMember(8)]
	public uint revival_count; // 0x34
	[ProtoMember(9)]
	public uint vehicle_kills; // 0x38
	[ProtoMember(10)]
	public uint headshot_count; // 0x3C
	[ProtoMember(11)]
	public uint headshot_kills; // 0x40
	[ProtoMember(12)]
	public uint knockdown_count; // 0x44
	[ProtoMember(13)]
	public uint pickup_count; // 0x48
	[ProtoMember(14)]
	public uint assists; // 0x4C
	[ProtoMember(15)]
	public bool is_survive; // 0x50
	[ProtoMember(16)]
	public uint out_index; // 0x54
	[ProtoMember(17)]
	public int ranking_points; // 0x58
	[ProtoMember(18)]
	public MatchPlayer killer; // 0x60
	[ProtoMember(19)]
	public List<MatchPlayer> killed_players; // 0x68
	[ProtoMember(20)]
	public uint down_count; // 0x70
	[ProtoMember(21, IsPacked = true)]
	public uint[] achievements; // 0x78
	[ProtoMember(22)]
	public uint kill_bots; // 0x80
	[ProtoMember(23)]
	public bool enable_achievements; // 0x84
	[ProtoMember(24)]
	public uint avatar_id; // 0x88
	[ProtoMember(25)]
	public List<TeammateStats> teammates; // 0x90
	[ProtoMember(26)]
	public int avg_ranking_points; // 0x98
	[ProtoMember(27)]
	public uint fratricide_damage; // 0x9C
	[ProtoMember(28)]
	public uint direct_kills; // 0xA0
	[ProtoMember(29)]
	public uint group_mode; // 0xA4
	[ProtoMember(30)]
	public uint match_mode; // 0xA8
	[ProtoMember(31)]
	public uint player_count; // 0xAC
	[ProtoMember(32)]
	public uint banner_id; // 0xB0
	[ProtoMember(33)]
	public uint head_pic; // 0xB4
	[ProtoMember(34)]
	[DefaultValue("")]
	public string clan_name; // 0xB8
	[ProtoMember(35)]
	public uint level; // 0xC0
	[ProtoMember(36)]
	public uint season_rank; // 0xC4
	[ProtoMember(37)]
	public uint game_mode; // 0xC8
	[ProtoMember(38)]
	public uint map_id; // 0xCC
	[ProtoMember(39)]
	public bool has_elite_pass; // 0xD0
	[ProtoMember(40)]
	public uint badge_id; // 0xD4
	[ProtoMember(41)]
	public uint badge_cnt; // 0xD8
	[ProtoMember(42, IsPacked = true)]
	public uint[] clothes_id; // 0xE0
	[ProtoMember(44)]
	public uint ep_goldlimit_bonus; // 0xE8
	[ProtoMember(45)]
	public uint liked; // 0xEC
	[ProtoMember(46)]
	public uint real_player_rank; // 0xF0
	[ProtoMember(47)]
	public uint real_player_count; // 0xF4
	[ProtoMember(48)]
	public bool show_rank; // 0xF8
	[ProtoMember(50)]
	public List<RedEnvelope> use_red_envelope; // 0x100
	[ProtoMember(51)]
	public List<ReceivedRedEnvelope> received_red_envelope; // 0x108
	[ProtoMember(52)]
	public uint pet_id; // 0x110
	[ProtoMember(53)]
	[DefaultValue("")]
	public string pet_name; // 0x118
	[ProtoMember(54)]
	public List<Item> ingame_items; // 0x120
	[ProtoMember(55)]
	public uint difficulty; // 0x128
	[ProtoMember(56)]
	public uint ai_type; // 0x12C
	[ProtoMember(57)]
	public uint pve_primary_weapon_skin; // 0x130
	[ProtoMember(58)]
	public uint pet_skin_id; // 0x134
	[ProtoMember(59)]
	public ReviveTokenUsed used_revive_tokens; // 0x138
	[ProtoMember(60)]
	public uint hack_reason; // 0x140
	[ProtoMember(61)]
	public bool sit_on_throne; // 0x144
	[ProtoMember(63)]
	public WarmGameInfo warm_game; // 0x148
	[ProtoMember(64)]
	public uint role; // 0x150
	[ProtoMember(65)]
	public uint championship_type; // 0x154
	[ProtoMember(66)]
	public LinkageInfo linkage_info; // 0x158
	[ProtoMember(67)]
	public uint revenge_success_times; // 0x160
	[ProtoMember(68)]
	public uint game_round; // 0x164
	[ProtoMember(69, IsPacked = true)]
	public uint[] teams_game_point; // 0x168
	[ProtoMember(70)]
	public List<TeammateStats> opponents; // 0x170
	[ProtoMember(71)]
	public EAuth.ClientUsingVersion using_version; // 0x178
	[ProtoMember(72)]
	public uint real_damage; // 0x17C
	[ProtoMember(73)]
	public uint settle_bomb; // 0x180
	[ProtoMember(74)]
	public uint remove_bomb; // 0x184
	[ProtoMember(76)]
	public uint deaths; // 0x188
	[ProtoMember(77)]
	public uint mvp_count; // 0x18C
	[ProtoMember(78)]
	public uint double_kills; // 0x190
	[ProtoMember(79)]
	public uint triple_kills; // 0x194
	[ProtoMember(80)]
	public uint four_kills; // 0x198
	[ProtoMember(81)]
	public uint newbie_choice; // 0x19C
	[ProtoMember(82)]
	public uint pin_id; // 0x1A0
	[ProtoMember(83)]
	public uint cs_ranking_hang_ups; // 0x1A4
	[ProtoMember(84)]
	public uint random_map_cnt; // 0x1A8
	[ProtoMember(85)]
	public int cs_star_protect_points; // 0x1AC
	[ProtoMember(86)]
	public uint hacker_tag; // 0x1B0
	[ProtoMember(87)]
	public uint banned_duration; // 0x1B4
	[ProtoMember(88)]
	public bool online_cs_rank_settle; // 0x1B8
	[ProtoMember(89)]
	public uint battle_time; // 0x1BC
	[ProtoMember(90)]
	public uint society_time; // 0x1C0
	[ProtoMember(91)]
	public bool is_cs_rank_draw; // 0x1C4
	[ProtoMember(92)]
	public uint num_kill_smaller_than_1m; // 0x1C8
	[ProtoMember(93)]
	public uint num_kill_smaller_than_2m; // 0x1CC
	[ProtoMember(94)]
	public uint num_kill_greater_than_10m; // 0x1D0
	[ProtoMember(95)]
	public uint num_kill_greater_than_50m; // 0x1D4
	[ProtoMember(96)]
	public uint num_kill_greater_than_100m; // 0x1D8
	[ProtoMember(97)]
	public uint num_kill_greater_than_500m; // 0x1DC
	[ProtoMember(98)]
	public uint num_different_weapon_kill; // 0x1E0
	[ProtoMember(99)]
	public uint num_kill_better_rank_player; // 0x1E4
	[ProtoMember(100)]
	public uint avg_kill_rest_hp; // 0x1E8
	[ProtoMember(101)]
	public uint total_shot; // 0x1EC
	[ProtoMember(102)]
	public bool has_swum; // 0x1F0
	[ProtoMember(103)]
	public uint grenade_use; // 0x1F4
	[ProtoMember(104)]
	public uint kill_swimming_count; // 0x1F8
	[ProtoMember(105)]
	public uint medkit_use; // 0x1FC
	[ProtoMember(106)]
	public uint mushroom_recovery; // 0x200
	[ProtoMember(107)]
	public uint mushroom_use; // 0x204
	[ProtoMember(108)]
	public uint ob_count; // 0x208
	[ProtoMember(109)]
	public uint offline_seconds; // 0x20C
	[ProtoMember(110)]
	public uint offline_times; // 0x210
	[ProtoMember(111)]
	public uint vehicle_time; // 0x214
	[ProtoMember(112)]
	public uint strop_use_count; // 0x218
	[ProtoMember(113)]
	public float aim_rot_speed; // 0x21C
	[ProtoMember(114)]
	public float auto_aim_count; // 0x220
	[ProtoMember(115)]
	public GainedTrainingToken gained_training_token; // 0x228
	[ProtoMember(116, IsPacked = true)]
	public uint[] kills_distance; // 0x230
	[ProtoMember(118)]
	[DefaultValue("")]
	public string group_name; // 0x238
	[ProtoMember(119)]
	public uint group_icon; // 0x240
	[ProtoMember(120, IsPacked = true)]
	public uint[] battle_tags; // 0x248
	[ProtoMember(121)]
	public uint restore_count; // 0x250
	[ProtoMember(122)]
	public uint be_restored_count; // 0x254
	[ProtoMember(123)]
	public uint in_videozone_time; // 0x258
	[ProtoMember(124)]
	public uint cup_type; // 0x25C
	[ProtoMember(125)]
	public WerewolvesInfo werewolves_info; // 0x260
	[ProtoMember(127)]
	public ulong pre_group_id; // 0x268
	[ProtoMember(128)]
	public int periodic_ranking_protect_points; // 0x270
	[ProtoMember(129)]
	public uint finish_chess_time; // 0x274
	[ProtoMember(130)]
	public uint finish_chess_num; // 0x278
	[ProtoMember(131)]
	public uint total_chess_num; // 0x27C
	[ProtoMember(132)]
	public UGCMatchStats ugc_matchstats; // 0x280
	[ProtoMember(133)]
	public uint killed_npc_num; // 0x288
	[ProtoMember(134)]
	public uint damage_include_overflow; // 0x28C
	[ProtoMember(135)]
	public uint hurts_include_overflow; // 0x290
	[ProtoMember(136)]
	public uint win_rounds; // 0x294
	[ProtoMember(137)]
	public uint healing_amount; // 0x298
	[ProtoMember(138)]
	public uint resurrect_teammate_count; // 0x29C
	[ProtoMember(139)]
	public List<CreditPunishInfo> credit_punish_info; // 0x2A0
	[ProtoMember(140)]
	public uint ingame_level; // 0x2A8
	[ProtoMember(141)]
	public MatchPlayer knockdowner; // 0x2B0
	[ProtoMember(143)]
	public uint cs_protect_compensation_points; // 0x2B8
	[ProtoMember(144)]
	public uint player_proficiency_type; // 0x2BC
	[ProtoMember(145)]
	public uint kill_ai; // 0x2C0
	[ProtoMember(146)]
	public uint match_start_buff_id; // 0x2C4
	[ProtoMember(147)]
	[DefaultValue("")]
	public string map_name; // 0x2C8
	[ProtoMember(148)]
	public uint heal_teammate_amount; // 0x2D0
	[ProtoMember(153)]
	public uint veteran_leave_days_tag; // 0x2D4
	[ProtoMember(154)]
	public uint streak_wins; // 0x2D8
	[ProtoMember(155)]
	public uint cs_ladder_protection_rank_dvalue; // 0x2DC
	[ProtoMember(156)]
	public uint periodic_ladder_protection_rank_dvalue; // 0x2E0
	[ProtoMember(157)]
	public bool online_periodic_rank_settle; // 0x2E4
	[ProtoMember(158)]
	public bool multi_map_buff_bonus; // 0x2E5
	[ProtoMember(159, IsPacked = true)]
	public uint[] match_event_achievements; // 0x2E8
	[ProtoMember(160, IsPacked = true)]
	public uint[] avatar_skill_ids; // 0x2F0
	[ProtoMember(161)]
	public uint cs_battle_protect_points; // 0x2F8
	[ProtoMember(162)]
	public uint cs_mvp_protect_points; // 0x2FC
	[ProtoMember(163)]
	public uint cs_revive_and_heal_protect_points; // 0x300
	[ProtoMember(164)]
	public uint cs_streak_win_protect_points; // 0x304
	[ProtoMember(165)]
	public uint periodic_battle_protect_points; // 0x308
	[ProtoMember(166)]
	public uint periodic_mvp_protect_points; // 0x30C
	[ProtoMember(167)]
	public uint periodic_revive_and_heal_protect_points; // 0x310
	[ProtoMember(168)]
	public bool is_ingame_join; // 0x314
	[ProtoMember(169)]
	public uint game_past_time; // 0x318
	[ProtoMember(170)]
	public uint cs_multi_map_protect_points; // 0x31C
	[ProtoMember(171)]
	public MetropolisMatchStats metropolis_match_stats; // 0x320
	[ProtoMember(172)]
	public GainedMetropolisToken gained_metropolis_token; // 0x328
	[ProtoMember(174)]
	public uint special_mode_event_id; // 0x330
	[ProtoMember(175)]
	public bool veteran_force_bot; // 0x334
	[ProtoMember(176)]
	public bool veteran_force_bot_player; // 0x335
	[ProtoMember(177)]
	public ulong real_match_id; // 0x338
	[ProtoMember(178)]
	public bool veteran_social_match; // 0x340
	[ProtoMember(179)]
	public List<MatchEventAchievementArgs> match_event_achievement_args; // 0x348
	[ProtoMember(180)]
	public bool is_social_player; // 0x350
	[ProtoMember(181)]
	public bool is_ugc_free_quit; // 0x351
	[ProtoMember(182)]
	public int cs_negative_behavior_protect_points; // 0x354
	[ProtoMember(183)]
	public uint title_id; // 0x358
	[ProtoMember(184)]
	public PveReviveTokenUsed pve_revive_token_used; // 0x360
	[ProtoMember(185)]
	public List<PveBuffTokenUsed> pve_buff_token_used; // 0x368
	[ProtoMember(186)]
	public uint season_rank_sort; // 0x370
	[ProtoMember(187)]
	public uint open_lock_air_drop_number; // 0x374
	[ProtoMember(188)]
	public uint vault_open; // 0x378
	[ProtoMember(189)]
	public uint special_mode_config_id; // 0x37C
	[ProtoMember(190)]
	public uint team_count_with_bot; // 0x380
	[ProtoMember(191)]
	public uint team_count_without_bot; // 0x384
	[ProtoMember(192)]
	public bool enable_halfway_join; // 0x388
	[ProtoMember(194)]
	public List<MatchStatsShieldDamage> shield_damage; // 0x390
	[ProtoMember(195)]
	public uint first_stop_parachuting_time; // 0x398
	[ProtoMember(196)]
	public ulong clan_id; // 0x3A0
	[ProtoMember(197)]
	public uint bot_knockdown_count; // 0x3A8
	[ProtoMember(198)]
	public uint bot_direct_kills; // 0x3AC
	[ProtoMember(199)]
	public uint bot_game_type; // 0x3B0
	[ProtoMember(200)]
	public uint king_and_clown_behavior; // 0x3B4
	[ProtoMember(201)]
	public EStats.CSRankingDrawType cs_ranking_draw_type; // 0x3B8
	[ProtoMember(202)]
	public uint ingame_rank_percentage; // 0x3BC
	[ProtoMember(203)]
	public int receive_protect_points; // 0x3C0
	[ProtoMember(204)]
	public int healing_protect_points; // 0x3C4
	[ProtoMember(205)]
	public int cooperate_protect_points; // 0x3C8
	[ProtoMember(206)]
	public uint cyber_mushroom_use; // 0x3CC
	[ProtoMember(207)]
	public uint cs_special_mode_protection_points; // 0x3D0
	[ProtoMember(208)]
	public MonsterInvasionInfo monster_invasion_info; // 0x3D8
	[ProtoMember(209, IsPacked = true)]
	public uint[] personal_medals; // 0x3E0
	[ProtoMember(210, IsPacked = true)]
	public uint[] group_medals; // 0x3E8
	[ProtoMember(211)]
	public MatchTag match_tag; // 0x3F0
	[ProtoMember(212)]
	public uint team_ace; // 0x3F8
	[ProtoMember(213)]
	public uint pve_score; // 0x3FC
	[ProtoMember(215)]
	public bool cs_loser_protect_star; // 0x400
	[ProtoMember(216)]
	public bool cs_loser_add_star; // 0x401
	[ProtoMember(217)]
	public uint cs_long_game_protect_points; // 0x404
	[ProtoMember(218)]
	public uint cs_medal_protect_points; // 0x408
	[ProtoMember(219)]
	public ShortWorkshopCodeInfo short_workshop_code_info; // 0x410
	[ProtoMember(220)]
	public uint knockdown_real_damage; // 0x418
	[ProtoMember(221)]
	public List<BooyahDay24BDimensionInfo> dimension_infos; // 0x420
	[ProtoMember(222)]
	public List<SpectatorInteractionInfo> spectator_interaction_info; // 0x428
	[ProtoMember(223)]
	public uint cs_constant_goods_id; // 0x430
	[ProtoMember(224)]
	public MultiModeInfo multi_mode_info; // 0x438
	[ProtoMember(225)]
	public int hippo_crisis_delta_price; // 0x440
	[ProtoMember(226)]
	public uint hippo_crisis_bring_in; // 0x444
	[ProtoMember(227)]
	public uint hippo_crisis_loss; // 0x448
	[ProtoMember(228)]
	public uint hippo_crisis_bring_out; // 0x44C
	[ProtoMember(229)]
	public List<ItemCollect> hippo_crisis_items; // 0x450
	[ProtoMember(230)]
	public uint hippo_crisis_pre_equipment_value; // 0x458
	[ProtoMember(231)]
	public uint hippo_crisis_cur_equipment_value; // 0x45C
	[ProtoMember(232)]
	public uint hippo_crisis_born_area_id; // 0x460
	[ProtoMember(233)]
	public uint hippo_crisis_kill_pve_bots; // 0x464
	[ProtoMember(234)]
	public uint bot_damage; // 0x468
	[ProtoMember(235)]
	public uint ai_damage; // 0x46C
	[ProtoMember(236)]
	public uint cs_eighth_gp_protect_points; // 0x470
	[ProtoMember(301)]
	public uint br_supreme_sword_king_kill_num; // 0x474
	[ProtoMember(302)]
	public uint br_supreme_sword_team_kill_king_num; // 0x478
	[ProtoMember(303)]
	public uint cs_supreme_sword_king_kill_asst_num; // 0x47C
	[ProtoMember(304)]
	public List<BriefClanInfo> guild_war_clan_info; // 0x480
	[ProtoMember(305)]
	public float cs_ranking_rating_point; // 0x488
	[ProtoMember(306)]
	public float player_percentile; // 0x48C
	[ProtoMember(307)]
	public uint buy_hitlist_count; // 0x490
	[ProtoMember(308)]
	public BadgeInfo badge_info; // 0x498
	[ProtoMember(309)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x4A0
	[ProtoMember(310)]
	public uint hit_count; // 0x4A8
	[ProtoMember(311)]
	public float cs_peak_rating; // 0x4AC
	[ProtoMember(312)]
	public uint match_result_poster_weapon_id; // 0x4B0
	[ProtoMember(313)]
	public uint match_result_poster_comments_id; // 0x4B4
	[ProtoMember(314)]
	public uint match_result_poster_weapon_skin_id; // 0x4B8
	[ProtoMember(315)]
	public uint avatar_frame; // 0x4BC
	[ProtoMember(316)]
	public bool is_d_dos; // 0x4C0
	[ProtoMember(317)]
	public float br_ranking_rating_point; // 0x4C4
	[ProtoMember(318)]
	public uint flame25b_progress; // 0x4C8
	[ProtoMember(319)]
	public uint flame25b_level; // 0x4CC
	[ProtoMember(320)]
	public bool is_ai; // 0x4D0
	[ProtoMember(321)]
	public uint cs_peak_points; // 0x4D4
	[ProtoMember(322)]
	public uint coin_gained_ingame; // 0x4D8
	[ProtoMember(323)]
	public ERanking.RankingMedalType br_ranking_medal_type; // 0x4DC
	[ProtoMember(324)]
	public ERanking.RankingMedalType cs_ranking_medal_type; // 0x4E0
	[ProtoMember(325)]
	public bool is_emulator; // 0x4E4
	[ProtoMember(326)]
	public List<MatchPlayer> attackers; // 0x4E8
	[ProtoMember(327)]
	public uint room_type; // 0x4F0
	[ProtoMember(328)]
	public ulong room_creator_id; // 0x4F8
	[ProtoMember(329)]
	public bool is_friend_half_join; // 0x500
	[ProtoMember(330)]
	public bool keep_streak_by_non_prematch_afk_teammate; // 0x501
	[ProtoMember(331)]
	public bool enable_honor_challenge; // 0x502
	[ProtoMember(332, IsPacked = true)]
	public uint[] build_card_ids; // 0x508
	[ProtoMember(333)]
	public bool is_emulator_pool; // 0x510
	[ProtoMember(334)]
	public GameMasterStatsInfo gm_info; // 0x518
	[ProtoMember(335)]
	public uint gm_poster_weapon_id; // 0x520
	[ProtoMember(336)]
	public uint gm_poster_weapon_skin_id; // 0x524
	[ProtoMember(337)]
	public List<AwardDesc> gm_rewards; // 0x528
	[ProtoMember(338)]
	public uint gm_poster_body_shape; // 0x530
	[ProtoMember(339)]
	public uint room_preset_id; // 0x534
	[ProtoMember(340)]
	public bool is_room_preset_modified; // 0x538
	[ProtoMember(341)]
	public bool is_custom_room_preset; // 0x539
	[ProtoMember(342)]
	public uint kills_for_battle_score; // 0x53C
	[ProtoMember(343)]
	public uint damage_for_battle_score; // 0x540
	[ProtoMember(344)]
	public uint knockdown_count_for_battle_score; // 0x544
	[ProtoMember(345)]
	public uint direct_kills_for_battle_score; // 0x548

	// Methods

	// RVA: 0x3A951F8 Offset: 0x3A951F8 VA: 0x3A951F8
	public void .ctor() { }
}
