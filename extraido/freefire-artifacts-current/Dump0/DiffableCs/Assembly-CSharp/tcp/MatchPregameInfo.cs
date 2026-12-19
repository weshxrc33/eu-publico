// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchPregameInfo // TypeDefIndex: 2339
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint head_pic; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string nickname; // 0x20
	[ProtoMember(4)]
	public uint avatar_id; // 0x28
	[ProtoMember(5)]
	public bool has_elite_pass; // 0x2C
	[ProtoMember(6)]
	public uint badge_cnt; // 0x30
	[ProtoMember(7)]
	public uint badge_id; // 0x34
	[ProtoMember(8)]
	public List<BattleTagInfo> battle_tags; // 0x38
	[ProtoMember(9)]
	public uint cs_rank; // 0x40
	[ProtoMember(10)]
	public uint cs_ranking_points; // 0x44
	[ProtoMember(11, IsPacked = true)]
	public uint[] cs_heroic_seasons; // 0x48
	[ProtoMember(12)]
	public StatsInfo cs_ranking_stats; // 0x50
	[ProtoMember(14)]
	public AccountPrefersInfo prefers; // 0x58
	[ProtoMember(15, IsPacked = true)]
	public uint[] skills; // 0x60
	[ProtoMember(16, IsPacked = true)]
	public uint[] br_heroic_seasons; // 0x68
	[ProtoMember(17)]
	public BRStatsInfo br_ranking_stats; // 0x70
	[ProtoMember(19)]
	public uint br_rank; // 0x78
	[ProtoMember(20)]
	public uint br_ranking_points; // 0x7C
	[ProtoMember(21)]
	public uint title_id; // 0x80
	[ProtoMember(22)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x88
	[ProtoMember(23)]
	[DefaultValue("")]
	public string clan_name; // 0x90
	[ProtoMember(24)]
	public List<AccountOccupationData> occupations; // 0x98
	[ProtoMember(25)]
	public bool is_ai; // 0xA0
	[ProtoMember(26)]
	public uint peak_rank_pos; // 0xA4
	[ProtoMember(27)]
	public uint cs_peak_rank_pos; // 0xA8
	[ProtoMember(28)]
	public uint loading_card; // 0xAC
	[ProtoMember(29)]
	public uint loading_card_tag_series_id; // 0xB0
	[ProtoMember(30)]
	public ulong group_id; // 0xB8
	[ProtoMember(31)]
	public HippoInventoryGSEnterInfo hippo_equip_info; // 0xC0
	[ProtoMember(32, IsPacked = true)]
	public uint[] permanent_weapon_skin_ids; // 0xC8
	[ProtoMember(33)]
	public BadgeInfo badge_info; // 0xD0
	[ProtoMember(35)]
	public uint role; // 0xD8
	[ProtoMember(36)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0xE0
	[ProtoMember(37)]
	public uint avatar_frame; // 0xE8
	[ProtoMember(38)]
	public CSPeakIconicWeaponInfo cs_peak_iconic_weapon_info; // 0xF0
	[ProtoMember(39)]
	public CSPeakStatsInfo cs_peak_stats_info; // 0xF8
	[ProtoMember(40)]
	public List<AccountCollectionCustomItemInfo> collection_custom_list; // 0x100
	[ProtoMember(172)]
	public uint periodic_summary_level; // 0x108
	public string Region; // 0x110

	// Methods

	// RVA: 0x2210D68 Offset: 0x2210D68 VA: 0x2210D68
	public void .ctor() { }
}
