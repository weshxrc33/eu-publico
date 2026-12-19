// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupMemberInfo : IMessage // TypeDefIndex: 1827
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string region; // 0x20
	[ProtoMember(4)]
	public ulong join_time; // 0x28
	[ProtoMember(5)]
	public uint level; // 0x30
	[ProtoMember(6)]
	public uint avatar_id; // 0x34
	[ProtoMember(7)]
	public uint skin_color; // 0x38
	[ProtoMember(8, IsPacked = true)]
	public uint[] clothes; // 0x40
	[ProtoMember(9)]
	public bool ready; // 0x48
	[ProtoMember(10)]
	public uint rank; // 0x4C
	[ProtoMember(11)]
	public uint ranking_points; // 0x50
	[ProtoMember(12)]
	public uint banner_id; // 0x54
	[ProtoMember(13)]
	public uint head_pic; // 0x58
	[ProtoMember(14)]
	public uint role; // 0x5C
	[ProtoMember(15, IsPacked = true)]
	public uint[] shows; // 0x60
	[ProtoMember(16)]
	public GroupMemberPetInfo pet_info; // 0x68
	[ProtoMember(17)]
	public uint pve_weapon_id; // 0x70
	[ProtoMember(18, IsPacked = true)]
	public uint[] available_maps; // 0x78
	[ProtoMember(19)]
	public uint cs_rank; // 0x80
	[ProtoMember(20)]
	public uint cs_ranking_points; // 0x84
	[ProtoMember(21)]
	public uint pin_id; // 0x88
	[ProtoMember(22)]
	public bool is_cs_ranking_ban; // 0x8C
	[ProtoMember(23)]
	public List<IntimacyRelation> intimacy_relations; // 0x90
	[ProtoMember(24)]
	public uint using_version; // 0x98
	[ProtoMember(25)]
	public bool is_emulator; // 0x9C
	[ProtoMember(26)]
	public uint game_bag_show; // 0xA0
	[ProtoMember(27)]
	public uint peak_rank_pos; // 0xA4
	[ProtoMember(28)]
	public uint cs_peak_rank_pos; // 0xA8
	[ProtoMember(29)]
	public uint periodic_rank; // 0xAC
	[ProtoMember(30)]
	public uint periodic_ranking_points; // 0xB0
	[ProtoMember(31)]
	public List<CreditPunishInfo> credit_punish_info; // 0xB8
	[ProtoMember(32)]
	public EGroup.PlayerPatchOptionalResStatus patch_optional_res_status; // 0xC0
	[ProtoMember(33)]
	public uint platform_type; // 0xC4
	[ProtoMember(34, IsPacked = true)]
	public uint[] skills; // 0xC8
	[ProtoMember(37)]
	public List<MMRInfo> mmr_info; // 0xD0
	[ProtoMember(38)]
	public uint cs_ranking_streak_wins; // 0xD8
	[ProtoMember(39, IsPacked = true)]
	public uint[] clothes_tailor_effects; // 0xE0
	[ProtoMember(40)]
	public AccountPVEInfo pve_info; // 0xE8
	[ProtoMember(42)]
	public uint ranking_streak_wins; // 0xF0
	[ProtoMember(43)]
	public uint title; // 0xF4
	[ProtoMember(44)]
	public bool is_sixthb_distributor; // 0xF8
	[ProtoMember(45)]
	public ExternalIconInfo external_icon_info; // 0x100
	[ProtoMember(46)]
	public List<LoadoutInfo> loadouts; // 0x108
	[ProtoMember(47)]
	public bool auto_start; // 0x110
	[ProtoMember(48)]
	public List<WeaponSkinStat> weapon_skin_stat; // 0x118
	[ProtoMember(49)]
	public AccountMatchVeteranData veteran_data; // 0x120
	[ProtoMember(50)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x128
	[ProtoMember(51)]
	public ulong clan_id; // 0x130
	[ProtoMember(52)]
	[DefaultValue("")]
	public string clan_name; // 0x138
	[ProtoMember(53)]
	public uint load_out_v2; // 0x140
	[ProtoMember(54)]
	public uint monster_invasion_boss_progress; // 0x144
	[ProtoMember(55)]
	public uint monster_invasion_slay_dragon_cnt; // 0x148
	[ProtoMember(56)]
	public List<AccountOccupationData> select_occupations; // 0x150
	[ProtoMember(57)]
	public List<SocialHighLight> social_high_lights; // 0x158
	[ProtoMember(58)]
	public bool is_seventhb_distributor; // 0x160
	[ProtoMember(59)]
	public EGroup.PlayerState player_state; // 0x164
	[ProtoMember(60, IsPacked = true)]
	public uint[] unavailable_game_modes; // 0x168
	[ProtoMember(61)]
	public PresenceInfo presence_info; // 0x170
	[ProtoMember(62)]
	public WorkshopVipInfo workshop_vip_info; // 0x178
	[ProtoMember(63)]
	public List<ItemTagInfo> item_tag_info; // 0x180
	[ProtoMember(64)]
	public uint credit_score; // 0x188
	[ProtoMember(65)]
	public bool workshop_vip_switch; // 0x18C
	[ProtoMember(66)]
	public uint periodic_summary_level; // 0x190
	[ProtoMember(67)]
	public HippoInventoryGSEnterInfo hippo_equip_info; // 0x198
	[ProtoMember(68)]
	public uint hippo_rank; // 0x1A0
	[ProtoMember(69)]
	public List<RankingStatsSummary> ranking_stats_summary; // 0x1A8
	[ProtoMember(70)]
	public ModeStatsInfo mode_stats_info; // 0x1B0
	[ProtoMember(71)]
	public EighthBApplyDecorationInfo eighthb_apply_decoration_info; // 0x1B8
	[ProtoMember(72)]
	public bool is_eighthb_distributor; // 0x1C0
	[ProtoMember(73)]
	public BadgeInfo badge_info; // 0x1C8
	[ProtoMember(75)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x1D0
	[ProtoMember(76)]
	public bool is_wearing_shared_set; // 0x1D8
	[ProtoMember(77)]
	public SharedSetInfo shared_set; // 0x1E0
	[ProtoMember(78)]
	public uint prime_sharee_remain_times; // 0x1E8
	[ProtoMember(79)]
	public List<MapVersionInfo> map_versions; // 0x1F0
	[ProtoMember(80)]
	public uint clan_badge; // 0x1F8
	[ProtoMember(81)]
	public List<CreditPunishOtherInfo> credit_punish_other_info; // 0x200
	[ProtoMember(82)]
	public uint clan_frame_id; // 0x208
	[ProtoMember(83)]
	public TransformEmoteInfo transform_emote_info; // 0x210
	[ProtoMember(84)]
	public uint cs_peak_points; // 0x218
	[ProtoMember(85)]
	public bool display_cs_peak_point; // 0x21C
	[ProtoMember(86)]
	public uint avatar_frame; // 0x220
	[ProtoMember(87)]
	public Flame25BLoadingCardInfo loading_card_info; // 0x228
	[ProtoMember(88)]
	[DefaultValue("")]
	public string gp_player_id; // 0x230
	[ProtoMember(89)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0x238
	[ProtoMember(90)]
	public GuardianTextChatSetting text_chat_setting; // 0x240
	[ProtoMember(91)]
	public GuardianVoiceChatSetting voice_chat_setting; // 0x248
	[ProtoMember(92)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x250
	[ProtoMember(93)]
	public EGroup.PlayerDisplayState display_state; // 0x258
	[ProtoMember(94)]
	public long game_start_ts; // 0x260
	[ProtoMember(95, IsPacked = true)]
	public ulong[] lw_honor_win_opponent_ids; // 0x268
	[ProtoMember(96)]
	public SASysLoadingCardInfo sasys_loading_card_info; // 0x270
	[ProtoMember(97)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0x278
	[ProtoMember(98)]
	public RankingCertificationSummary br_rating_certification; // 0x280
	[ProtoMember(99)]
	public bool show_br_rating_certification; // 0x288
	[ProtoMember(100)]
	public RankingCertificationSummary cs_rating_certification; // 0x290
	[ProtoMember(101)]
	public bool show_cs_rating_certification; // 0x298
	[ProtoMember(102)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0x2A0

	// Methods

	// RVA: 0x22050C8 Offset: 0x22050C8 VA: 0x22050C8
	public void .ctor() { }

	// RVA: 0x2205550 Offset: 0x2205550 VA: 0x2205550 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
