// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupCreateReq // TypeDefIndex: 1799
{

	// Fields
	[ProtoMember(2, IsPacked = true)]
	public uint[] map_ids; // 0x10
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint group_mode; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string language; // 0x20
	[ProtoMember(6)]
	public uint difficulty; // 0x28
	[ProtoMember(8)]
	public List<AccountIDCPingInfo> ping_list; // 0x30
	[ProtoMember(9)]
	public uint match_mode; // 0x38
	[ProtoMember(10, IsPacked = true)]
	public uint[] available_maps; // 0x40
	[ProtoMember(11)]
	public EGroup.CreateFromType from_type; // 0x48
	[ProtoMember(13)]
	public uint system_platform; // 0x4C
	[ProtoMember(14)]
	public MatchClientInfo client_info; // 0x50
	[ProtoMember(15)]
	public uint required_rank; // 0x58
	[ProtoMember(16)]
	[DefaultValue("")]
	public string group_tag; // 0x60
	[DefaultValue("")]
	[ProtoMember(17)]
	public string workshop_code; // 0x68
	[DefaultValue("")]
	[ProtoMember(18)]
	public string workshop_name; // 0x70
	[ProtoMember(19)]
	public uint max_required_rank; // 0x78
	[ProtoMember(20)]
	public uint special_mode_event_id; // 0x7C
	[ProtoMember(21, IsPacked = true)]
	public uint[] unavailable_game_modes; // 0x80
	[ProtoMember(22)]
	public bool is_intra_team_battle; // 0x88
	[ProtoMember(23)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x90
	[ProtoMember(24)]
	public List<MapVersionInfo> map_versions; // 0x98
	[ProtoMember(25)]
	public List<AccountIDCPingInfo> voice_ping_list; // 0xA0
	[ProtoMember(26)]
	public TransformEmoteInfo transform_emote_info; // 0xA8
	[DefaultValue("")]
	[ProtoMember(27)]
	public string gp_player_id; // 0xB0
	[ProtoMember(28)]
	public ulong rematch_team_id; // 0xB8
	[ProtoMember(29)]
	public long rematch_end_timestamp; // 0xC0
	[DefaultValue("")]
	[ProtoMember(30)]
	public string ugc_social_url; // 0xC8
	[ProtoMember(31)]
	public bool enable_honor_challenge; // 0xD0
	[ProtoMember(32)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0xD8

	// Methods

	// RVA: 0x2202738 Offset: 0x2202738 VA: 0x2202738
	public void .ctor() { }
}
