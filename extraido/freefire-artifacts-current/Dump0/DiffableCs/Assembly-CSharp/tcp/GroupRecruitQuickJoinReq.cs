// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitQuickJoinReq // TypeDefIndex: 1867
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	public bool map_pool_bonus; // 0x20
	[ProtoMember(4)]
	public EMatch.GameMode game_mode; // 0x24
	[ProtoMember(5)]
	public EMatch.MatchMode match_mode; // 0x28
	[ProtoMember(6)]
	public EMatch.GroupMode group_mode; // 0x2C
	[ProtoMember(7)]
	public uint br_rank; // 0x30
	[ProtoMember(8)]
	public uint cs_rank; // 0x34
	[ProtoMember(9, IsPacked = true)]
	public uint[] tags; // 0x38
	[ProtoMember(10, IsPacked = true)]
	public uint[] available_maps; // 0x40
	[ProtoMember(11)]
	public uint system_platform; // 0x48
	[ProtoMember(12)]
	public MatchClientInfo client_info; // 0x50
	[ProtoMember(13)]
	public List<AccountIDCPingInfo> ping_list; // 0x58
	[ProtoMember(14)]
	public uint special_mode_event_id; // 0x60
	[ProtoMember(15)]
	public uint min_rank; // 0x64
	[ProtoMember(16)]
	public bool is_all_mode; // 0x68
	[ProtoMember(17, IsPacked = true)]
	public uint[] limit_occupations_br; // 0x70
	[ProtoMember(18, IsPacked = true)]
	public uint[] limit_occupations_cs; // 0x78
	[ProtoMember(19)]
	public uint hippo_rank; // 0x80
	[ProtoMember(20)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x88
	[ProtoMember(21)]
	public List<MapVersionInfo> map_versions; // 0x90
	[ProtoMember(22)]
	public List<AccountIDCPingInfo> voice_ping_list; // 0x98
	[ProtoMember(23)]
	public TransformEmoteInfo transform_emote_info; // 0xA0
	[DefaultValue("")]
	[ProtoMember(24)]
	public string gp_player_id; // 0xA8
	[ProtoMember(25)]
	public uint cs_peak_points; // 0xB0
	[DefaultValue("")]
	[ProtoMember(26)]
	public string ugc_social_url; // 0xB8
	[ProtoMember(27)]
	public uint max_rank; // 0xC0
	[ProtoMember(28)]
	public RecruitPlayerBasicInfo recruit_player_basic_info; // 0xC8
	[ProtoMember(29)]
	public EGroup.InviteChannelType channel; // 0xD0

	// Methods

	// RVA: 0x22090F4 Offset: 0x22090F4 VA: 0x22090F4
	public void .ctor() { }
}
