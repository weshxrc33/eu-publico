// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeammateStats // TypeDefIndex: 7618
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint kills; // 0x20
	[ProtoMember(4)]
	public uint avatar_id; // 0x24
	[ProtoMember(5)]
	public uint banner_id; // 0x28
	[ProtoMember(6)]
	public uint head_pic; // 0x2C
	[ProtoMember(7)]
	[DefaultValue("")]
	public string clan_name; // 0x30
	[ProtoMember(8)]
	public uint season_rank; // 0x38
	[ProtoMember(9)]
	public uint level; // 0x3C
	[ProtoMember(10)]
	public bool has_elite_pass; // 0x40
	[ProtoMember(11)]
	public uint badge_id; // 0x44
	[ProtoMember(12)]
	public uint badge_cnt; // 0x48
	[ProtoMember(14)]
	public bool show_rank; // 0x4C
	[ProtoMember(15)]
	[DefaultValue("")]
	public string lock_region; // 0x50
	[ProtoMember(16)]
	public uint pve_damage; // 0x58
	[ProtoMember(17)]
	public uint pve_primary_weapon_skin; // 0x5C
	[ProtoMember(18)]
	public uint role; // 0x60
	[ProtoMember(19)]
	public uint damage; // 0x64
	[ProtoMember(20)]
	public uint deads; // 0x68
	[ProtoMember(21)]
	public uint score; // 0x6C
	[ProtoMember(22)]
	public uint assists; // 0x70
	[ProtoMember(23)]
	public uint rank; // 0x74
	[ProtoMember(24)]
	public uint settle_bomb; // 0x78
	[ProtoMember(25)]
	public uint remove_bomb; // 0x7C
	[ProtoMember(26, IsPacked = true)]
	public uint[] big_head_level_and_count; // 0x80
	[ProtoMember(27)]
	public uint token_pick_count; // 0x88
	[ProtoMember(28)]
	public uint escort_time; // 0x8C
	[ProtoMember(29)]
	public uint on_zone_time; // 0x90
	[ProtoMember(30)]
	public uint buff_trigger_count; // 0x94
	[ProtoMember(31)]
	public uint pin_id; // 0x98
	[ProtoMember(32)]
	public uint team_score; // 0x9C
	[ProtoMember(33)]
	public uint headshot_kills; // 0xA0
	[ProtoMember(34)]
	public uint hp_used_count; // 0xA4
	[ProtoMember(35)]
	public uint survival_time; // 0xA8
	[ProtoMember(36)]
	[DefaultValue("")]
	public string group_name; // 0xB0
	[ProtoMember(37)]
	public uint group_icon; // 0xB8
	[ProtoMember(38, IsPacked = true)]
	public uint[] battle_tags; // 0xC0
	[ProtoMember(39)]
	public uint liked; // 0xC8
	[ProtoMember(41)]
	public uint relation_mask; // 0xCC
	[ProtoMember(42)]
	public uint finish_chess_time; // 0xD0
	[ProtoMember(43)]
	public uint finish_chess_num; // 0xD4
	[ProtoMember(44)]
	public uint total_chess_num; // 0xD8
	[ProtoMember(45)]
	public uint peak_rank_pos; // 0xDC
	[ProtoMember(46)]
	public uint killed_npc_num; // 0xE0
	[ProtoMember(47)]
	public uint knockdown_count; // 0xE4
	[ProtoMember(48)]
	public uint healing_amount; // 0xE8
	[ProtoMember(49)]
	public uint revival_count; // 0xEC
	[ProtoMember(50)]
	public uint resurrect_teammate_count; // 0xF0
	[ProtoMember(51)]
	public uint ingame_level; // 0xF4
	[ProtoMember(52)]
	public uint infection_score; // 0xF8
	[ProtoMember(53)]
	public uint avatar_transform; // 0xFC
	[ProtoMember(54)]
	public uint kill_streak_count; // 0x100
	[ProtoMember(55)]
	public uint battle_points; // 0x104
	[ProtoMember(56)]
	public uint veteran_leave_days_tag; // 0x108
	[ProtoMember(57)]
	public uint player_proficiency_type; // 0x10C
	[ProtoMember(58)]
	public uint streak_wins; // 0x110
	[ProtoMember(59)]
	public FootballDetail football_detail; // 0x118
	[ProtoMember(60, IsPacked = true)]
	public uint[] skill_ids; // 0x120
	[ProtoMember(61)]
	public ulong real_group_id; // 0x128
	[ProtoMember(62)]
	public List<CriticalBehaviorInfo> critical_behaviors; // 0x130
	[ProtoMember(63)]
	public uint team_index; // 0x138
	[ProtoMember(64, IsPacked = true)]
	public uint[] pve_avatar_attributes; // 0x140
	[ProtoMember(65, IsPacked = true)]
	public uint[] match_event_achievements; // 0x148
	[ProtoMember(66)]
	public bool be_restored; // 0x150
	[ProtoMember(68)]
	public List<MatchEventAchievementArgs> match_event_achievement_args; // 0x158
	[ProtoMember(69)]
	public bool is_social_player; // 0x160
	[ProtoMember(70)]
	public List<CriticalBehaviorInfo> liked_critical_behaviors; // 0x168
	[ProtoMember(71)]
	public bool is_logout; // 0x170
	[ProtoMember(72)]
	public TeammateInteractionDetail interaction_detail; // 0x178
	[ProtoMember(73)]
	public uint title_id; // 0x180
	[ProtoMember(74)]
	public uint perm_shield_damage; // 0x184
	[ProtoMember(75)]
	public uint temp_shield_damage; // 0x188
	[ProtoMember(76)]
	public BotDetail bot_detail; // 0x190
	[ProtoMember(77, IsPacked = true)]
	public uint[] personal_medals; // 0x198
	[ProtoMember(78)]
	public uint ranking_points; // 0x1A0
	[ProtoMember(79)]
	public bool cs_loser_protect_star; // 0x1A4
	[ProtoMember(80)]
	public bool cs_loser_add_star; // 0x1A5
	[ProtoMember(81)]
	public bool is_pre_toxic_check_success; // 0x1A6
	[ProtoMember(82)]
	public int hippo_crisis_bring_in; // 0x1A8
	[ProtoMember(83)]
	public int hippo_crisis_loss; // 0x1AC
	[ProtoMember(84)]
	public int hippo_crisis_bring_out; // 0x1B0
	[ProtoMember(85)]
	public BadgeInfo badge_info; // 0x1B8
	[ProtoMember(86)]
	public bool membership_privilege; // 0x1C0
	[ProtoMember(87)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x1C8
	[ProtoMember(88)]
	public float cs_ranking_rating_point; // 0x1D0
	[ProtoMember(89)]
	public bool is_team_mvp; // 0x1D4
	[ProtoMember(90)]
	public uint knockdown_real_damage; // 0x1D8
	[ProtoMember(91)]
	public uint buy_hitlist_count; // 0x1DC
	[ProtoMember(92, IsPacked = true)]
	public uint[] detected_behaviors; // 0x1E0
	[ProtoMember(93)]
	public uint cs_peak_points; // 0x1E8
	[ProtoMember(94)]
	public float cs_peak_rating_point; // 0x1EC
	[ProtoMember(95)]
	[DefaultValue("")]
	public string client_version; // 0x1F0
	[ProtoMember(96)]
	public uint avatar_frame; // 0x1F8
	[ProtoMember(97)]
	public List<InGameReport> reports_from_others; // 0x200
	[ProtoMember(98)]
	public float br_ranking_rating_point; // 0x208
	[ProtoMember(99)]
	public float player_percentile; // 0x20C
	[ProtoMember(100)]
	public uint using_version; // 0x210
	[ProtoMember(101, IsPacked = true)]
	public uint[] build_card_ids; // 0x218
	[ProtoMember(102)]
	public uint gm_poster_weapon_id; // 0x220
	[ProtoMember(103)]
	public uint gm_poster_weapon_skin_id; // 0x224
	[ProtoMember(104)]
	public List<AwardDesc> gm_rewards; // 0x228
	[ProtoMember(105)]
	public uint gm_poster_body_shape; // 0x230

	// Methods

	// RVA: 0x3A95D10 Offset: 0x3A95D10 VA: 0x3A95D10
	public void .ctor() { }
}
