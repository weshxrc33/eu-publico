// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanInfo // TypeDefIndex: 7977
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string clan_name; // 0x18
	[ProtoMember(3)]
	public ulong create_at; // 0x20
	[ProtoMember(4)]
	public ulong captain_id; // 0x28
	[ProtoMember(5)]
	public uint clan_level; // 0x30
	[ProtoMember(6)]
	public uint capacity; // 0x34
	[ProtoMember(7)]
	public uint member_num; // 0x38
	[ProtoMember(8)]
	public uint entry_level; // 0x3C
	[ProtoMember(9)]
	public uint entry_type; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string clan_logo; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string announcement; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string slogan; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string region; // 0x60
	[DefaultValue("")]
	[ProtoMember(14)]
	public string misc; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string vice_captains; // 0x70
	[ProtoMember(16)]
	public uint honor_point; // 0x78
	[ProtoMember(17)]
	public uint race_point; // 0x7C
	[ProtoMember(18)]
	public ulong last_gain_rp_at; // 0x80
	[ProtoMember(19)]
	public ulong claim_rp_award_at; // 0x88
	[ProtoMember(20)]
	public uint area_id; // 0x90
	[ProtoMember(21)]
	public uint play_style; // 0x94
	[ProtoMember(22)]
	public uint entry_rank; // 0x98
	[ProtoMember(23)]
	public ulong deputy_captain; // 0xA0
	[ProtoMember(32)]
	public uint clan_arms; // 0xA8
	[ProtoMember(33)]
	public uint clan_badge_id; // 0xAC
	[ProtoMember(34)]
	public List<UnlockedClanBadgeInfo> unlocked_clan_badge_infos; // 0xB0
	[ProtoMember(35)]
	public uint entry_cs_rank; // 0xB8
	[ProtoMember(36)]
	public uint total_activeness; // 0xBC
	[ProtoMember(37)]
	public uint weekly_activeness; // 0xC0
	[ProtoMember(38)]
	public uint pre_clan_level; // 0xC4
	[ProtoMember(39)]
	public uint week_id; // 0xC8
	[ProtoMember(40)]
	public long last_buy_promo_time; // 0xD0
	[ProtoMember(41)]
	public uint frame_id; // 0xD8
	[DefaultValue("")]
	[ProtoMember(42)]
	public string custom_badge; // 0xE0
	[ProtoMember(43)]
	public bool use_custom_badge; // 0xE8
	[ProtoMember(44)]
	public long last_modify_announce_at; // 0xF0
	[ProtoMember(45)]
	public uint serial_inactive_num; // 0xF8
	[ProtoMember(46)]
	public bool is_certification; // 0xFC
	[ProtoMember(47)]
	public GuildWarTitleInfo best_title; // 0x100
	[ProtoMember(48)]
	public uint history_badge_id; // 0x108
	[ProtoMember(49)]
	public GuildWeeklyInfo guild_weekly_info; // 0x110
	[ProtoMember(50)]
	public long privilege_expire_at; // 0x118
	[ProtoMember(51)]
	public bool privilege_claimed; // 0x120
	[ProtoMember(52)]
	public GuildWarTitleInfo equipped_title; // 0x128
	[ProtoMember(53)]
	public bool guild_war_banned; // 0x130
	[ProtoMember(54)]
	public bool guild_tournament_banned; // 0x131
	[ProtoMember(55)]
	public GuildWarHackerPunishmentInfo guild_war_hacker_punishment; // 0x138

	// Methods

	// RVA: 0x3BA2A04 Offset: 0x3BA2A04 VA: 0x3BA2A04
	public void .ctor() { }
}
