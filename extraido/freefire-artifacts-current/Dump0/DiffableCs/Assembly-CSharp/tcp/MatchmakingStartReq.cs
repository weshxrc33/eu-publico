// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingStartReq // TypeDefIndex: 1975
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] map_ids; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(4)]
	public uint difficulty; // 0x1C
	[ProtoMember(7)]
	public List<AccountIDCPingInfo> ping_list; // 0x20
	[ProtoMember(8)]
	public uint match_mode; // 0x28
	[ProtoMember(9, IsPacked = true)]
	public uint[] available_maps; // 0x30
	[ProtoMember(11)]
	public uint system_platform; // 0x38
	[ProtoMember(12)]
	public MatchClientInfo client_info; // 0x40
	[ProtoMember(13)]
	public List<string> workshop_codes; // 0x48
	[ProtoMember(14)]
	public EMatch.GroupMode workshop_group_mode; // 0x50
	[ProtoMember(15)]
	public bool is_workshop_team_contest; // 0x54
	[ProtoMember(16, IsPacked = true)]
	public uint[] workshop_team_counts; // 0x58
	[ProtoMember(17)]
	public uint special_mode_event_id; // 0x60
	[ProtoMember(18, IsPacked = true)]
	public ulong[] in_social_friends; // 0x68
	[ProtoMember(19)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x70
	[ProtoMember(20)]
	public List<MapVersionInfo> map_versions; // 0x78
	[ProtoMember(21)]
	[DefaultValue("")]
	public string gp_player_id; // 0x80
	[DefaultValue("")]
	[ProtoMember(22)]
	public string ugc_social_url; // 0x88
	[ProtoMember(23)]
	public ulong group_id; // 0x90

	// Methods

	// RVA: 0x220A5C8 Offset: 0x220A5C8 VA: 0x220A5C8
	public void .ctor() { }
}
