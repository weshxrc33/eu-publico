// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupAcceptReq // TypeDefIndex: 1809
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(3)]
	public ulong inviter_account_id; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] available_maps; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string group_code; // 0x28
	[ProtoMember(6)]
	public EGroup.InviteChannelType invite_channel_type; // 0x30
	[ProtoMember(8)]
	public uint system_platform; // 0x34
	[ProtoMember(9)]
	public MatchClientInfo client_info; // 0x38
	[DefaultValue("")]
	[ProtoMember(10)]
	public string secret_code; // 0x40
	[ProtoMember(11)]
	public List<AccountIDCPingInfo> ping_list; // 0x48
	[ProtoMember(12)]
	public bool auto_accept; // 0x50
	[DefaultValue("")]
	[ProtoMember(13)]
	public string language; // 0x58
	[ProtoMember(14)]
	public ulong original_group_id; // 0x60
	[DefaultValue("")]
	[ProtoMember(15)]
	public string recruit_code; // 0x68
	[ProtoMember(16, IsPacked = true)]
	public uint[] unavailable_game_modes; // 0x70
	[ProtoMember(17)]
	public ulong original_room_id; // 0x78
	[ProtoMember(18)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x80
	[ProtoMember(19)]
	[DefaultValue("")]
	public string group_qr_code; // 0x88
	[ProtoMember(20)]
	public List<MapVersionInfo> map_versions; // 0x90
	[ProtoMember(21)]
	public List<AccountIDCPingInfo> voice_ping_list; // 0x98
	[ProtoMember(22)]
	public TransformEmoteInfo transform_emote_info; // 0xA0
	[DefaultValue("")]
	[ProtoMember(23)]
	public string gp_player_id; // 0xA8
	[DefaultValue("")]
	[ProtoMember(24)]
	public string ugc_social_url; // 0xB0
	[ProtoMember(25)]
	public bool set_unready; // 0xB8
	[ProtoMember(26)]
	public EGroup.PlayerDisplayState display_state; // 0xBC
	[ProtoMember(27)]
	public RecruitPlayerBasicInfo recruit_player_basic_info; // 0xC0
	[ProtoMember(28)]
	public List<WorkshopMapVersionInfo> workshop_map_versions; // 0xC8

	// Methods

	// RVA: 0x2203DB0 Offset: 0x2203DB0 VA: 0x2203DB0
	public void .ctor() { }
}
