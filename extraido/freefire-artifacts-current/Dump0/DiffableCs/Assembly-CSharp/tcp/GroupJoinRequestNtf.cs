// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupJoinRequestNtf : IMessage // TypeDefIndex: 1805
{

	// Fields
	[ProtoMember(1)]
	public ulong joiner_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] available_maps; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string nickname; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x28
	[ProtoMember(5)]
	public uint ranking_points; // 0x2C
	[ProtoMember(6)]
	public uint emulator_score; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string country_code; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string signature_md5; // 0x40
	[ProtoMember(9)]
	public uint using_version; // 0x48
	[ProtoMember(10)]
	public EGroup.InviteeType target_type; // 0x4C
	[ProtoMember(13)]
	public uint system_platform; // 0x50
	[ProtoMember(14)]
	public MatchClientInfo client_info; // 0x58
	[ProtoMember(15)]
	public uint cs_rank; // 0x60
	[ProtoMember(16)]
	public uint cs_ranking_points; // 0x64
	[ProtoMember(17)]
	public List<AccountIDCPingInfo> ping_list; // 0x68
	[ProtoMember(18)]
	public uint peak_rank_pos; // 0x70
	[ProtoMember(19)]
	public uint cs_peak_rank_pos; // 0x74
	[ProtoMember(20)]
	public ExternalIconInfo external_icon_info; // 0x78
	[ProtoMember(21)]
	public uint head_pic; // 0x80
	[ProtoMember(22)]
	public AccountMatchVeteranData veteran_data; // 0x88
	[ProtoMember(23)]
	public List<SocialHighLight> social_high_lights; // 0x90
	[ProtoMember(24)]
	public LeaderboardTitleInfo leaderboard_titles; // 0x98
	[ProtoMember(25)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0xA0
	[ProtoMember(26)]
	public BadgeInfo badge_info; // 0xA8
	[ProtoMember(27)]
	public uint role; // 0xB0
	[ProtoMember(28)]
	public bool membership_privilege; // 0xB4
	[ProtoMember(29)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0xB8
	[ProtoMember(30)]
	public uint cs_peak_points; // 0xC0
	[ProtoMember(31)]
	public bool display_cs_peak_point; // 0xC4
	[ProtoMember(32)]
	public uint avatar_frame; // 0xC8
	[ProtoMember(33)]
	public EMatch.GameMode social_mode; // 0xCC
	[ProtoMember(34)]
	public ulong social_match_id; // 0xD0
	public string region; // 0xD8

	// Methods

	// RVA: 0x2203010 Offset: 0x2203010 VA: 0x2203010
	public void .ctor() { }

	// RVA: 0x2203160 Offset: 0x2203160 VA: 0x2203160 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
