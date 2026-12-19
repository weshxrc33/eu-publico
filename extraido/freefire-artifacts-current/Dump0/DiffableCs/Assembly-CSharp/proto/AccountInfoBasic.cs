// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountInfoBasic : IMessage // TypeDefIndex: 6616
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint account_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string nickname; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string external_id; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string region; // 0x30
	[ProtoMember(6)]
	public uint level; // 0x38
	[ProtoMember(7)]
	public uint exp; // 0x3C
	[ProtoMember(8)]
	public uint external_type; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string external_name; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string external_icon; // 0x50
	[ProtoMember(11)]
	public uint banner_id; // 0x58
	[ProtoMember(12)]
	public uint head_pic; // 0x5C
	[ProtoMember(13)]
	[DefaultValue("")]
	public string clan_name; // 0x60
	[ProtoMember(14)]
	public uint rank; // 0x68
	[ProtoMember(15)]
	public uint ranking_points; // 0x6C
	[ProtoMember(16)]
	public uint role; // 0x70
	[ProtoMember(17)]
	public bool has_elite_pass; // 0x74
	[ProtoMember(18)]
	public uint badge_cnt; // 0x78
	[ProtoMember(19)]
	public uint badge_id; // 0x7C
	[ProtoMember(20)]
	public uint season_id; // 0x80
	[ProtoMember(21)]
	public uint liked; // 0x84
	[ProtoMember(22)]
	public bool is_deleted; // 0x88
	[ProtoMember(23)]
	public bool show_rank; // 0x89
	[ProtoMember(24)]
	public long last_login_at; // 0x90
	[ProtoMember(25)]
	public ulong external_uid; // 0x98
	[ProtoMember(26)]
	public long return_at; // 0xA0
	[DefaultValue("")]
	[ProtoMember(27)]
	public string championship_team_name; // 0xA8
	[ProtoMember(28)]
	public uint championship_team_member_num; // 0xB0
	[ProtoMember(29)]
	public ulong championship_team_id; // 0xB8
	[ProtoMember(30)]
	public uint cs_rank; // 0xC0
	[ProtoMember(31)]
	public uint cs_ranking_points; // 0xC4
	[ProtoMember(32, IsPacked = true)]
	public uint[] weapon_skin_shows; // 0xC8
	[ProtoMember(33)]
	public uint pin_id; // 0xD0
	[ProtoMember(34)]
	public bool is_cs_ranking_ban; // 0xD4
	[ProtoMember(35)]
	public uint max_rank; // 0xD8
	[ProtoMember(36)]
	public uint cs_max_rank; // 0xDC
	[ProtoMember(37)]
	public uint max_ranking_points; // 0xE0
	[ProtoMember(38)]
	public uint game_bag_show; // 0xE4
	[ProtoMember(39)]
	public uint peak_rank_pos; // 0xE8
	[ProtoMember(40)]
	public uint cs_peak_rank_pos; // 0xEC
	[ProtoMember(41)]
	public AccountPrefers account_prefers; // 0xF0
	[ProtoMember(42)]
	public uint periodic_ranking_points; // 0xF8
	[ProtoMember(43)]
	public uint periodic_rank; // 0xFC
	[ProtoMember(44)]
	public long create_at; // 0x100
	[ProtoMember(45)]
	public EAttendance.VeteranLeaveDays veteran_leave_days_tag; // 0x108
	[ProtoMember(46, IsPacked = true)]
	public uint[] selected_item_slots; // 0x110
	[ProtoMember(47)]
	public EAttendance.PreVeteranActionType pre_veteran_type; // 0x118
	[ProtoMember(48)]
	public uint title; // 0x11C
	[ProtoMember(49)]
	public ExternalIconInfo external_icon_info; // 0x120
	[ProtoMember(50)]
	[DefaultValue("")]
	public string release_version; // 0x128
	[ProtoMember(51)]
	public ulong veteran_expire_time; // 0x130
	[ProtoMember(52)]
	public bool show_br_rank; // 0x138
	[ProtoMember(53)]
	public bool show_cs_rank; // 0x139
	[ProtoMember(54)]
	public ulong clan_id; // 0x140
	[ProtoMember(55)]
	public uint clan_badge_id; // 0x148
	[ProtoMember(56)]
	[DefaultValue("")]
	public string custom_clan_badge; // 0x150
	[ProtoMember(57)]
	public bool use_custom_clan_badge; // 0x158
	[ProtoMember(58)]
	public uint clan_frame_id; // 0x15C
	[ProtoMember(60)]
	public bool membership_state; // 0x160
	[ProtoMember(61)]
	public List<OccupationSeasonInfo> select_occupations; // 0x168
	[ProtoMember(63)]
	public SocialHighLightsWithSocialBasicInfo social_high_lights_with_basic_info; // 0x170
	[ProtoMember(64)]
	public List<AbTestChoice> ab_test_choices; // 0x178
	[ProtoMember(65)]
	public List<ItemTagInfo> item_tag_info; // 0x180
	[ProtoMember(66)]
	public uint rank_sort; // 0x188
	[ProtoMember(67)]
	public uint cs_rank_sort; // 0x18C
	[ProtoMember(68)]
	public uint hippo_rank; // 0x190
	[ProtoMember(69)]
	public uint hippo_ranking_points; // 0x194
	[ProtoMember(70)]
	public uint hippo_max_rank; // 0x198
	[ProtoMember(71)]
	public bool show_hippo_rank; // 0x19C
	[ProtoMember(72)]
	public uint hippo_total_profit; // 0x1A0
	[ProtoMember(73)]
	public uint hippo_total_worth; // 0x1A4
	[ProtoMember(74)]
	public List<ModeStatsInfo> mode_stats_infos; // 0x1A8
	[ProtoMember(75)]
	public BadgeInfo badge_info; // 0x1B0
	[ProtoMember(76)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x1B8
	[ProtoMember(77)]
	public uint cs_peak_points; // 0x1C0
	[ProtoMember(78)]
	public bool display_cs_peak_point; // 0x1C4
	[ProtoMember(79)]
	public uint cs_peak_tournament_rank_pos; // 0x1C8
	[ProtoMember(80)]
	public uint avatar_frame; // 0x1CC
	[ProtoMember(81)]
	public BlacklistRes blacklist; // 0x1D0
	[ProtoMember(82)]
	public WorkshopAccountSummaryInfo workshop_summary_info; // 0x1D8
	[ProtoMember(83)]
	public AccountBasicSparkInfo spark_info; // 0x1E0
	[ProtoMember(84)]
	public SocialBasicInfo social_basic_info; // 0x1E8
	[ProtoMember(85)]
	public uint photo_wall_ban_end_time; // 0x1F0
	[ProtoMember(86)]
	public bool show_emulator_flag; // 0x1F4
	[ProtoMember(87)]
	public bool is_homepage_punished; // 0x1F5
	[ProtoMember(88)]
	public List<LWHonorWinInfo> lw_honor_wins; // 0x1F8
	[ProtoMember(89)]
	public RankingCertificationSummary br_rating_certification; // 0x200
	[ProtoMember(90)]
	public bool show_br_rating_certification; // 0x208
	[ProtoMember(91)]
	public RankingCertificationSummary cs_rating_certification; // 0x210
	[ProtoMember(92)]
	public bool show_cs_rating_certification; // 0x218
	[ProtoMember(93)]
	public int daily_delta_ranking_points; // 0x21C
	[ProtoMember(94)]
	public int cs_daily_delta_ranking_points; // 0x220
	[ProtoMember(95)]
	public List<AccountRoleInfo> role_infos; // 0x228

	// Methods

	// RVA: 0x3986928 Offset: 0x3986928 VA: 0x3986928
	public void .ctor() { }

	// RVA: 0x3986BEC Offset: 0x3986BEC VA: 0x3986BEC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
