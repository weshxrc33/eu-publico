// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountMatchInfo // TypeDefIndex: 2299
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string lock_region; // 0x20
	[ProtoMember(4)]
	public uint level; // 0x28
	[ProtoMember(5)]
	public uint avatar_id; // 0x2C
	[ProtoMember(6)]
	public uint skin_color; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] clothes; // 0x38
	[ProtoMember(8)]
	public List<LoadoutInfo> loadouts; // 0x40
	[ProtoMember(9)]
	public uint banner_id; // 0x48
	[ProtoMember(10)]
	public uint head_pic; // 0x4C
	[ProtoMember(11, IsPacked = true)]
	public uint[] slots; // 0x50
	[ProtoMember(12, IsPacked = true)]
	public uint[] skills; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string clan_name; // 0x60
	[ProtoMember(14)]
	public List<MMRInfo> mmr_info; // 0x68
	[ProtoMember(15)]
	public uint rank; // 0x70
	[ProtoMember(16)]
	public uint ranking_points; // 0x74
	[ProtoMember(17)]
	public uint role; // 0x78
	[ProtoMember(18)]
	public bool has_elite_pass; // 0x7C
	[ProtoMember(19)]
	public uint badge_cnt; // 0x80
	[ProtoMember(20)]
	public uint badge_id; // 0x84
	[ProtoMember(21)]
	public uint ep_goldlimit_bonus; // 0x88
	[ProtoMember(22)]
	public List<RoomCardInfo> room_cards; // 0x90
	[ProtoMember(23)]
	public bool show_rank; // 0x98
	[ProtoMember(24)]
	public List<EmoteInfo> emotes; // 0xA0
	[ProtoMember(25)]
	public List<RedEnvelopeInfo> red_envelopes; // 0xA8
	[ProtoMember(26, IsPacked = true)]
	public uint[] shows; // 0xB0
	[ProtoMember(27)]
	public PetInfo pet_info; // 0xB8
	[ProtoMember(28)]
	public uint pve_primary_weapon_skin; // 0xC0
	[ProtoMember(29)]
	public List<ReviveTokenInfo> revive_tokens; // 0xC8
	[ProtoMember(30)]
	public WalletInfo wallet; // 0xD0
	[ProtoMember(31)]
	public uint platform_type; // 0xD8
	[ProtoMember(33)]
	public ChipInfo chips; // 0xE0
	[ProtoMember(35)]
	public WarmGameInfo warm_game; // 0xE8
	[ProtoMember(36)]
	public AccountAntiAddictionInfo anti_addiction_info; // 0xF0
	[ProtoMember(37)]
	public ChampionshipInfo championship_info; // 0xF8
	[ProtoMember(38)]
	public LinkageInfo linkage_info; // 0x100
	[ProtoMember(39)]
	public uint cs_rank; // 0x108
	[ProtoMember(40)]
	public uint cs_ranking_points; // 0x10C
	[ProtoMember(41)]
	public uint pin_id; // 0x110
	[ProtoMember(42)]
	public bool is_cs_ranking_ban; // 0x114
	[ProtoMember(43)]
	public bool is_trial_avatar; // 0x115
	[ProtoMember(44)]
	public AccountHackerTagInfo hacker_tag; // 0x118
	[ProtoMember(45)]
	public long create_at; // 0x120
	[ProtoMember(46)]
	public TrainingTokenInfo training_token_info; // 0x128
	[ProtoMember(47)]
	public uint ranking_bot_points; // 0x130
	[ProtoMember(48)]
	public List<IntimacyRelation> intimacy_relation_info; // 0x138
	[DefaultValue("")]
	[ProtoMember(49)]
	public string mem_value; // 0x140
	[ProtoMember(50)]
	public WorkshopInfo workshop; // 0x148
	[ProtoMember(51)]
	public CupMatchInfo cup_match_info; // 0x150
	[ProtoMember(52)]
	public uint game_bag_show; // 0x158
	[ProtoMember(53)]
	public List<IngameItem> ingame_items; // 0x160
	[ProtoMember(55)]
	public uint peak_rank_pos; // 0x168
	[ProtoMember(56)]
	public uint cs_peak_rank_pos; // 0x16C
	[ProtoMember(57)]
	public uint clan_badge; // 0x170
	[ProtoMember(58)]
	public StatsInfo cs_ranking_stats; // 0x178
	[ProtoMember(59, IsPacked = true)]
	public uint[] cs_heroic_seasons; // 0x180
	[ProtoMember(60)]
	public List<BattleTagInfo> battle_tags; // 0x188
	[ProtoMember(61)]
	public AccountPrefersInfo prefers_info; // 0x190
	[ProtoMember(62)]
	public ulong clan_id; // 0x198
	[ProtoMember(63)]
	public uint periodic_rank; // 0x1A0
	[ProtoMember(64)]
	public uint periodic_ranking_points; // 0x1A4
	[ProtoMember(65)]
	public MaxLobbyDisplayInfo max_lobby_display_info; // 0x1A8
	[ProtoMember(66)]
	public uint cs_ranking_bot_points; // 0x1B0
	[ProtoMember(67)]
	public List<CreditPunishInfo> credit_punish_info; // 0x1B8
	[ProtoMember(68)]
	public List<AccountMatchBanInfo> match_ban_info; // 0x1C0
	[ProtoMember(70)]
	public uint cs_ranking_battle_points; // 0x1C8
	[ProtoMember(72)]
	public List<RandomSlotInfo> random_slots; // 0x1D0
	[ProtoMember(73)]
	public uint cs_ranking_streak_wins; // 0x1D8
	[ProtoMember(75)]
	public WorkshopRoomFreeInfo workshop_room_free_info; // 0x1E0
	[ProtoMember(76)]
	public uint credit_score; // 0x1E8
	[ProtoMember(77)]
	public uint cs_ranking_actual_battle_points; // 0x1EC
	[ProtoMember(78, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0x1F0
	[ProtoMember(79)]
	public AccountPVEInfo pve_info; // 0x1F8
	[ProtoMember(80, IsPacked = true)]
	public uint[] user_tags; // 0x200
	[ProtoMember(81)]
	public bool use_battle_points; // 0x208
	[ProtoMember(82)]
	public WorkshopTagMatchInfo workshop_tag_match_info; // 0x210
	[ProtoMember(83)]
	public uint periodic_ranking_bot_points; // 0x218
	[ProtoMember(84)]
	public BRStatsInfo br_ranking_stats; // 0x220
	[ProtoMember(85, IsPacked = true)]
	public uint[] br_heroic_seasons; // 0x228
	[ProtoMember(87, IsPacked = true)]
	public uint[] buddy_shared_skills; // 0x230
	[ProtoMember(88)]
	public uint ranking_streak_wins; // 0x238
	[ProtoMember(89)]
	public List<WeaponSkinStat> wp_skin_stat; // 0x240
	[ProtoMember(90)]
	public uint title; // 0x248
	[ProtoMember(91)]
	public bool is_sixthb_distributor; // 0x24C
	[ProtoMember(92)]
	public ExternalIconInfo external_icon_info; // 0x250
	[ProtoMember(93)]
	public MetropolisInfo metropolis_info; // 0x258
	[ProtoMember(94)]
	public MetropolisTokenInfo metropolis_token_info; // 0x260
	[ProtoMember(96)]
	public uint ranking_max_rank; // 0x268
	[ProtoMember(97)]
	public uint cs_ranking_max_rank; // 0x26C
	[ProtoMember(98)]
	public AccountMatchVeteranData veteran_data; // 0x270
	[ProtoMember(99)]
	public PVEReviveTokenInfo pve_revive_token_info; // 0x278
	[ProtoMember(100)]
	public List<PVEBuffTokenInfo> pve_buff_token_info; // 0x280
	[ProtoMember(101)]
	public uint rank_sort; // 0x288
	[ProtoMember(102)]
	public uint cs_rank_sort; // 0x28C
	[ProtoMember(103)]
	public uint ranking_max_rank_sort; // 0x290
	[ProtoMember(104)]
	public uint cs_ranking_max_rank_sort; // 0x294
	[ProtoMember(105)]
	public List<PVESlotInfo> pve_slots; // 0x298
	[ProtoMember(106)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x2A0
	[ProtoMember(107)]
	public uint last_round_guild_war_point; // 0x2A8
	[ProtoMember(108)]
	public uint current_round_guild_war_point; // 0x2AC
	[ProtoMember(109, IsPacked = true)]
	public uint[] collection_actions; // 0x2B0
	[ProtoMember(110)]
	public QuickMsgSettings quick_msg_settings; // 0x2B8
	[ProtoMember(111)]
	public uint battle_point_lower; // 0x2C0
	[ProtoMember(112)]
	public uint battle_point_upper; // 0x2C4
	[ProtoMember(113, IsPacked = true)]
	public uint[] collection_skill_skins; // 0x2C8
	[ProtoMember(114)]
	public int cs_streak_result_total; // 0x2D0
	[ProtoMember(115)]
	public uint clan_frame_id; // 0x2D4
	[DefaultValue("")]
	[ProtoMember(116)]
	public string clan_custom_badge; // 0x2D8
	[ProtoMember(117)]
	public bool use_clan_custom_badge; // 0x2E0
	[ProtoMember(118)]
	public List<GuildWarLeaderboardInfo> guild_war_leaderboard_info; // 0x2E8
	[ProtoMember(119)]
	public uint clan_level; // 0x2F0
	[ProtoMember(120)]
	public uint total_guild_war_point; // 0x2F4
	[ProtoMember(121)]
	public uint season_id; // 0x2F8
	[ProtoMember(122)]
	public uint cs_season_id; // 0x2FC
	[ProtoMember(123)]
	public uint periodic_season_id; // 0x300
	[ProtoMember(124)]
	public uint ranking_mmr; // 0x304
	[ProtoMember(125)]
	public uint load_out_v2; // 0x308
	[ProtoMember(126)]
	public uint cs_ranking_mmr; // 0x30C
	[ProtoMember(127)]
	public MatchTag match_tag; // 0x310
	[ProtoMember(128)]
	public RankingFixedMMRInfo ranking_fixed_mmr_info; // 0x318
	[ProtoMember(129)]
	public byte[] mocha_bot_points_kv; // 0x320
	[ProtoMember(130)]
	public uint monster_invasion_boss_progress; // 0x328
	[ProtoMember(131)]
	public uint monster_invasion_slay_dragon_cnt; // 0x32C
	[ProtoMember(132)]
	public List<AccountOccupationData> occupations; // 0x330
	[ProtoMember(133)]
	public List<SocialHighLight> social_high_lights; // 0x338
	[ProtoMember(134)]
	public bool is_dragon_fight; // 0x340
	[ProtoMember(135)]
	public int ranking_streak_result_total; // 0x344
	[ProtoMember(136, IsPacked = true)]
	public uint[] selected_final_shots; // 0x348
	[ProtoMember(137)]
	public List<WeaponSkinCustom> weapon_skin_customs; // 0x350
	[ProtoMember(138, IsPacked = true)]
	public ulong[] matchmaking_blacklist; // 0x358
	[ProtoMember(139)]
	public CSRankingFixedMMRInfo cs_ranking_fixed_mmr_info; // 0x360
	[ProtoMember(140)]
	public bool is_seventhb_distributor; // 0x368
	[ProtoMember(141)]
	public uint rank_group; // 0x36C
	[ProtoMember(142)]
	public uint cs_rank_group; // 0x370
	[ProtoMember(143)]
	public uint cs_rank_stars; // 0x374
	[ProtoMember(144)]
	public uint cs_star_protect_points; // 0x378
	[ProtoMember(145)]
	public uint cs_star_protect_extra_score; // 0x37C
	[ProtoMember(146)]
	public bool have_protect_card; // 0x380
	[ProtoMember(147)]
	public bool cs_have_protect_card; // 0x381
	[ProtoMember(148)]
	public bool have_full_pre_group_protect; // 0x382
	[ProtoMember(149)]
	public bool cs_have_full_pre_group_protect; // 0x383
	[ProtoMember(150)]
	public bool possible_upgrade_rank_group; // 0x384
	[ProtoMember(151)]
	public bool possible_upgrade_rank; // 0x385
	[ProtoMember(152)]
	public bool cs_possible_upgrade_rank_group; // 0x386
	[ProtoMember(153)]
	public bool cs_possible_upgrade_rank; // 0x387
	[ProtoMember(154)]
	public uint br_latest_max_rank; // 0x388
	[ProtoMember(155)]
	public uint cs_latest_max_rank; // 0x38C
	[ProtoMember(156)]
	public CasualMatchTag casual_match_tag; // 0x390
	[ProtoMember(157)]
	public CasualMatchStats casual_match_stats; // 0x398
	[ProtoMember(158)]
	public uint seventhb_discount_weapon_id; // 0x3A0
	[DefaultValue("")]
	[ProtoMember(159)]
	public string booyahday24b_dimension_title; // 0x3A8
	[ProtoMember(160)]
	public RankingWarmMatchInfo ranking_warm_match_info; // 0x3B0
	[ProtoMember(161)]
	public CSRankingWarmMatchInfo cs_ranking_warm_match_info; // 0x3B8
	[ProtoMember(162)]
	public GlooWorldAccountInfo gloo_world_info; // 0x3C0
	[ProtoMember(163)]
	public AIStatsTotalInfo ai_stats_total_info; // 0x3C8
	[ProtoMember(164)]
	public uint clan_weekly_activeness; // 0x3D0
	[ProtoMember(165)]
	public bool is_guild_war_open; // 0x3D4
	[ProtoMember(167)]
	public uint selected_super_emote; // 0x3D8
	[ProtoMember(168)]
	public WorkshopVipInfoAndBenefit workshop_vip_and_benefit; // 0x3E0
	[ProtoMember(169)]
	public uint selected_loading_card; // 0x3E8
	[ProtoMember(170)]
	public uint newbie_choice; // 0x3EC
	[ProtoMember(171)]
	public uint periodic_summary_level; // 0x3F0
	[ProtoMember(172)]
	public long room_afk_punish_end_time; // 0x3F8
	[ProtoMember(173)]
	public List<ItemTagInfo> item_tag_info; // 0x400
	[ProtoMember(174)]
	public HippoInventoryGSEnterInfo hippo_equip_info; // 0x408
	[ProtoMember(175)]
	public List<GuildWarLeaderboardInfo> cur_guild_war_leaderboard_info; // 0x410
	[ProtoMember(176)]
	public uint hippo_rank; // 0x418
	[ProtoMember(177)]
	public uint hippo_ranking_points; // 0x41C
	[ProtoMember(178)]
	public uint hippo_ranking_bot_points; // 0x420
	[ProtoMember(179)]
	public uint hippo_ranking_max_rank; // 0x424
	[ProtoMember(180)]
	public uint hippo_ranking_mmr; // 0x428
	[ProtoMember(181)]
	public uint hippo_rank_group; // 0x42C
	[ProtoMember(182)]
	public uint hippo_season_id; // 0x430
	[ProtoMember(183)]
	public HippoRankingFixedMMRInfo hippo_ranking_fixed_mmr_info; // 0x438
	[ProtoMember(184)]
	public HippoStatsInfo hippo_ranking_stats; // 0x440
	[ProtoMember(185)]
	public HippoRankingWarmMatchInfo hippo_ranking_warm_match_info; // 0x448
	[ProtoMember(186)]
	public uint guild_war_tc_wins; // 0x450
	[ProtoMember(187)]
	public uint guild_war_tc_losses; // 0x454
	[ProtoMember(188)]
	public uint guild_war_tc_participation_limit; // 0x458
	[ProtoMember(189)]
	public bool is_tournament_qualified; // 0x45C
	[ProtoMember(190, IsPacked = true)]
	public uint[] permanent_weapon_skin_ids; // 0x460
	[ProtoMember(191)]
	public uint cur_day_spec_reward_cnt; // 0x468
	[ProtoMember(192)]
	public long cur_day_spec_reward_cnt_time; // 0x470
	[ProtoMember(193)]
	public List<RankingStatsSummary> ranking_stats_summary; // 0x478
	[ProtoMember(194)]
	public bool guild_war_banned; // 0x480
	[ProtoMember(195)]
	public bool guild_tournament_banned; // 0x481
	[ProtoMember(196)]
	public uint current_round_tournament_point; // 0x484
	[ProtoMember(197)]
	public uint total_tournament_point; // 0x488
	[ProtoMember(198)]
	public List<GuildWarLeaderboardInfo> tournament_leaderboard_info; // 0x490
	[ProtoMember(199)]
	public EighthBApplyDecorationInfo eighthb_apply_decoration_info; // 0x498
	[ProtoMember(200)]
	public bool is_eighthb_distributor; // 0x4A0
	[ProtoMember(201)]
	public List<ModeStatsFullInfo> mode_stats_infos; // 0x4A8
	[ProtoMember(202)]
	public BadgeInfo badge_info; // 0x4B0
	[ProtoMember(204)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x4B8
	[ProtoMember(205)]
	public uint prime_sharee_remain_times; // 0x4C0
	[ProtoMember(206)]
	public bool is_wearing_shared_set; // 0x4C4
	[ProtoMember(207)]
	public SharedSetInfo shared_set; // 0x4C8
	[ProtoMember(208)]
	public List<RandomSkinInfo> random_skins; // 0x4D0
	[ProtoMember(209)]
	public List<CreditPunishOtherInfo> credit_punish_other_info; // 0x4D8
	[ProtoMember(210)]
	public uint cs_peak_points; // 0x4E0
	[ProtoMember(211)]
	public List<SF50BCareerInfo> career_infos; // 0x4E8
	[ProtoMember(212)]
	public uint fixed_career_id; // 0x4F0
	[ProtoMember(213)]
	public bool display_cs_peak_point; // 0x4F4
	[ProtoMember(214)]
	public uint avatar_frame; // 0x4F8
	[ProtoMember(215)]
	public uint cs_peak_streak_wins; // 0x4FC
	[ProtoMember(216)]
	public Flame25BLoadingCardInfo loading_card_info; // 0x500
	[ProtoMember(217)]
	public CSPeakIconicWeaponInfo cs_peak_iconic_weapon_info; // 0x508
	[ProtoMember(218)]
	public uint br_last_season_ranking_points; // 0x510
	[ProtoMember(219)]
	public uint cs_last_season_ranking_points; // 0x514
	[ProtoMember(220)]
	public CSPeakStatsInfo cs_peak_stats_info; // 0x518
	[ProtoMember(221)]
	public List<WorkshopTokenInfo> workshop_token_infos; // 0x520
	[ProtoMember(222)]
	public uint selected_finish_move; // 0x528
	[ProtoMember(223)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0x530
	[ProtoMember(224)]
	public GuardianTextChatSetting text_chat_setting; // 0x538
	[ProtoMember(225)]
	public GuardianVoiceChatSetting voice_chat_setting; // 0x540
	[ProtoMember(226)]
	public List<GameModeStats> game_mode_stats_infos; // 0x548
	[ProtoMember(227)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x550
	[ProtoMember(228)]
	public List<LoadoutInfo> all_loadouts; // 0x558
	[ProtoMember(229)]
	public List<BriefPresetSchema> preset_schemas; // 0x560
	[ProtoMember(230)]
	public List<PrepareMatchSkillInfo> all_skills; // 0x568
	[ProtoMember(231)]
	public List<PetSkillInfo> all_pet_skills; // 0x570
	[ProtoMember(232)]
	public List<PetInfo> all_pets; // 0x578
	[ProtoMember(233)]
	public AccountEmulatorTagInfo emulator_tag_info; // 0x580
	[ProtoMember(234)]
	public SocialHallInfo socialhall_info; // 0x588
	[ProtoMember(235)]
	public uint cs_ranking_games_played; // 0x590
	[ProtoMember(236)]
	public List<RoomWinStats> room_win_stats; // 0x598
	[ProtoMember(237, IsPacked = true)]
	public ulong[] lw_honor_win_opponent_ids; // 0x5A0
	[ProtoMember(238)]
	public SASysLoadingCardInfo sasys_loading_card_info; // 0x5A8
	[ProtoMember(239)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0x5B0
	[ProtoMember(240)]
	public List<JSSysInfo> jssys_infos; // 0x5B8
	[ProtoMember(241)]
	public uint selected_mvp_info_board; // 0x5C0
	[ProtoMember(242)]
	public uint selected_mvp_head_sign; // 0x5C4
	[ProtoMember(243)]
	public RankingCertificationSummary br_rating_certification; // 0x5C8
	[ProtoMember(244)]
	public uint br_newbie_match_count; // 0x5D0
	[ProtoMember(246)]
	public uint cs_last_match_mvp_type; // 0x5D4
	[ProtoMember(247)]
	public uint br_history_max_rank_sort; // 0x5D8
	[ProtoMember(248)]
	public uint cs_history_max_rank_sort; // 0x5DC
	[ProtoMember(249)]
	public RankingCertificationSummary cs_rating_certification; // 0x5E0

	// Methods

	// RVA: 0x220F000 Offset: 0x220F000 VA: 0x220F000
	public void .ctor() { }
}
