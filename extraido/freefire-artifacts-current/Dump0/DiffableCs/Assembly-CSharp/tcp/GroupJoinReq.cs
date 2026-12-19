// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupJoinReq // TypeDefIndex: 1803
{

	// Fields
	[ProtoMember(1)]
	public ulong participant_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string self_region; // 0x18
	[ProtoMember(3)]
	public EGroup.JoinFromType from_type; // 0x20
	[ProtoMember(4)]
	public EGroup.InviteeType target_type; // 0x24
	[ProtoMember(5, IsPacked = true)]
	public uint[] available_maps; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string nickname; // 0x30
	[ProtoMember(7)]
	public uint rank; // 0x38
	[ProtoMember(8)]
	public uint ranking_points; // 0x3C
	[ProtoMember(9)]
	public uint emulator_score; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string country_code; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string signature_md5; // 0x50
	[ProtoMember(12)]
	public uint using_version; // 0x58
	[ProtoMember(13)]
	public ulong partic_group_id; // 0x60
	[ProtoMember(16)]
	public uint system_platform; // 0x68
	[ProtoMember(17)]
	public MatchClientInfo client_info; // 0x70
	[ProtoMember(18)]
	public uint cs_rank; // 0x78
	[ProtoMember(19)]
	public uint cs_ranking_points; // 0x7C
	[ProtoMember(20)]
	public List<AccountIDCPingInfo> ping_list; // 0x80
	[ProtoMember(21)]
	public uint peak_rank_pos; // 0x88
	[ProtoMember(22)]
	public uint cs_peak_rank_pos; // 0x8C
	[ProtoMember(23)]
	public ExternalIconInfo external_icon_info; // 0x90
	[ProtoMember(24)]
	public uint head_pic; // 0x98
	[ProtoMember(25)]
	public ulong original_group_id; // 0xA0
	[ProtoMember(26)]
	public AccountMatchVeteranData veteran_data; // 0xA8
	[ProtoMember(27)]
	public List<SocialHighLight> social_high_lights; // 0xB0
	[ProtoMember(28)]
	public LeaderboardTitleInfo leaderboard_titles; // 0xB8
	[ProtoMember(29)]
	public ulong original_room_id; // 0xC0
	[ProtoMember(30)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0xC8
	[ProtoMember(31)]
	public BadgeInfo badge_info; // 0xD0
	[ProtoMember(32)]
	public uint role; // 0xD8
	[ProtoMember(33)]
	public bool membership_privilege; // 0xDC
	[ProtoMember(34)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0xE0
	[ProtoMember(35)]
	public uint cs_peak_points; // 0xE8
	[ProtoMember(36)]
	public bool display_cs_peak_point; // 0xEC
	[ProtoMember(37)]
	public uint avatar_frame; // 0xF0
	[ProtoMember(38)]
	public EMatch.GameMode social_mode; // 0xF4
	[ProtoMember(39)]
	public ulong social_match_id; // 0xF8

	// Methods

	// RVA: 0x2202EA8 Offset: 0x2202EA8 VA: 0x2202EA8
	public void .ctor() { }
}
