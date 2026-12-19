// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountInfoWithPresence : IMessage // TypeDefIndex: 6622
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
	public string external_name; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string region; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string portrait; // 0x40
	[ProtoMember(8)]
	public uint level; // 0x48
	[ProtoMember(9)]
	public uint exp; // 0x4C
	[ProtoMember(11)]
	public long update_time; // 0x50
	[ProtoMember(15)]
	public AccountInfoWithStats solo_stats; // 0x58
	[ProtoMember(16)]
	public AccountInfoWithStats duo_stats; // 0x60
	[ProtoMember(17)]
	public AccountInfoWithStats quad_stats; // 0x68
	[ProtoMember(18)]
	public uint external_type; // 0x70
	[ProtoMember(19)]
	public AccountInfoWithStats solo_ranking_stats; // 0x78
	[ProtoMember(20)]
	public AccountInfoWithStats duo_ranking_stats; // 0x80
	[ProtoMember(21)]
	public AccountInfoWithStats quad_ranking_stats; // 0x88
	[ProtoMember(22)]
	public uint rank; // 0x90
	[ProtoMember(23)]
	public uint ranking_points; // 0x94
	[ProtoMember(24)]
	public AccountInfoWithStats solo_casual_stats; // 0x98
	[ProtoMember(25)]
	public AccountInfoWithStats duo_casual_stats; // 0xA0
	[ProtoMember(26)]
	public AccountInfoWithStats quad_casual_stats; // 0xA8
	[ProtoMember(27)]
	public uint banner_id; // 0xB0
	[ProtoMember(28)]
	public uint head_pic; // 0xB4
	[ProtoMember(29)]
	[DefaultValue("")]
	public string clan_name; // 0xB8
	[ProtoMember(30)]
	public bool has_elite_pass; // 0xC0
	[ProtoMember(31)]
	public uint badge_cnt; // 0xC4
	[ProtoMember(32)]
	public uint badge_id; // 0xC8
	[ProtoMember(33)]
	public bool is_deleted; // 0xCC
	[ProtoMember(34)]
	public bool show_rank; // 0xCD
	[ProtoMember(35)]
	public long last_login_at; // 0xD0
	[ProtoMember(36)]
	public ulong external_uid; // 0xD8
	[ProtoMember(37)]
	public uint role; // 0xE0
	[ProtoMember(38)]
	[DefaultValue("")]
	public string championship_team_name; // 0xE8
	[ProtoMember(39)]
	public uint championship_team_member_num; // 0xF0
	[ProtoMember(40)]
	public uint friend_intimacy; // 0xF4
	[ProtoMember(41)]
	public ulong championship_team_id; // 0xF8
	[ProtoMember(42)]
	public uint cs_rank; // 0x100
	[ProtoMember(43)]
	public uint cs_ranking_points; // 0x104
	[ProtoMember(44)]
	public uint pin_id; // 0x108
	[ProtoMember(45)]
	public AccountInfoWithStats cs_ranking_stats; // 0x110
	[ProtoMember(46)]
	public bool is_cs_ranking_ban; // 0x118
	[ProtoMember(47)]
	public uint peak_rank_pos; // 0x11C
	[ProtoMember(48)]
	public uint cs_peak_rank_pos; // 0x120
	[ProtoMember(49)]
	public uint periodic_ranking_points; // 0x124
	[ProtoMember(50)]
	public uint periodic_rank; // 0x128
	[ProtoMember(51)]
	public long create_at; // 0x130
	[ProtoMember(52)]
	public EAttendance.VeteranLeaveDays veteran_leave_days_tag; // 0x138
	[ProtoMember(53)]
	public List<HuntingGroundRecords> hunting_ground_records; // 0x140
	[ProtoMember(54)]
	public EAttendance.PreVeteranActionType pre_veteran_type; // 0x148
	[ProtoMember(56)]
	public ExternalIconInfo external_icon_info; // 0x150
	[ProtoMember(57)]
	[DefaultValue("")]
	public string release_version; // 0x158
	[ProtoMember(58)]
	public ulong veteran_expire_time; // 0x160
	[ProtoMember(59)]
	public uint friend_intimacy_value; // 0x168
	[ProtoMember(60)]
	public List<HuntingGroundLikePVEInfo> hgl_pve_info; // 0x170
	[ProtoMember(61)]
	public bool show_br_rank; // 0x178
	[ProtoMember(62)]
	public bool show_cs_rank; // 0x179
	[ProtoMember(63)]
	public ulong clan_id; // 0x180
	[ProtoMember(64)]
	public bool disable_friend_spectate; // 0x188
	[ProtoMember(66)]
	public bool membership_state; // 0x189
	[ProtoMember(67)]
	public SocialHighLightsWithSocialBasicInfo social_high_lights_with_basic_info; // 0x190
	[ProtoMember(68)]
	public uint hippo_rank; // 0x198
	[ProtoMember(69)]
	public uint hippo_ranking_points; // 0x19C
	[ProtoMember(70)]
	public bool show_hippo_rank; // 0x1A0
	[ProtoMember(71)]
	public uint hippo_total_profit; // 0x1A4
	[ProtoMember(72)]
	public uint hippo_total_worth; // 0x1A8
	[ProtoMember(73)]
	public AccountInfoWithStats hippo_ranking_stats; // 0x1B0
	[ProtoMember(74)]
	public List<ModeStatsInfo> mode_stats_infos; // 0x1B8
	[ProtoMember(75)]
	public BadgeInfo badge_info; // 0x1C0
	[ProtoMember(76)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x1C8
	[ProtoMember(77)]
	public uint cs_peak_points; // 0x1D0
	[ProtoMember(78)]
	public bool display_cs_peak_point; // 0x1D4
	[ProtoMember(79)]
	public uint cs_peak_tournament_rank_pos; // 0x1D8
	[ProtoMember(80)]
	public uint avatar_frame; // 0x1DC
	[ProtoMember(81)]
	public WorkshopAccountSummaryInfo workshop_summary_info; // 0x1E0
	[ProtoMember(82)]
	public RankingCertificationSummary br_rating_certification; // 0x1E8
	[ProtoMember(83)]
	public bool show_br_rating_certification; // 0x1F0
	[ProtoMember(84)]
	public RankingCertificationSummary cs_rating_certification; // 0x1F8
	[ProtoMember(85)]
	public bool show_cs_rating_certification; // 0x200
	[ProtoMember(86)]
	public int daily_delta_ranking_points; // 0x204
	[ProtoMember(87)]
	public int cs_daily_delta_ranking_points; // 0x208
	[ProtoMember(88)]
	[DefaultValue("")]
	public string signature; // 0x210
	[ProtoMember(89)]
	public bool hide_personal_info; // 0x218

	// Methods

	// RVA: 0x3988A60 Offset: 0x3988A60 VA: 0x3988A60
	public void .ctor() { }

	// RVA: 0x3988C40 Offset: 0x3988C40 VA: 0x3988C40 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
