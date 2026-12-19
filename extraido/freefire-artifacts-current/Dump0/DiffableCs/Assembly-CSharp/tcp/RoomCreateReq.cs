// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomCreateReq // TypeDefIndex: 2110
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint group_mode; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string room_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string code; // 0x28
	[ProtoMember(6)]
	public uint max_member_num; // 0x30
	[ProtoMember(7)]
	public uint max_spectator_num; // 0x34
	[ProtoMember(8)]
	public bool enable_death_spectate; // 0x38
	[ProtoMember(9)]
	public ERoom.Type room_type; // 0x3C
	[ProtoMember(10)]
	public ulong group_id; // 0x40
	[ProtoMember(11)]
	public bool enable_group_icon; // 0x48
	[ProtoMember(12)]
	public uint level_visual_style; // 0x4C
	[ProtoMember(13)]
	public ulong room_id; // 0x50
	[ProtoMember(14)]
	public uint room_setting; // 0x58
	[ProtoMember(15)]
	public List<AccountIDCPingInfo> ping_list; // 0x60
	[ProtoMember(16, IsPacked = true)]
	public uint[] available_maps; // 0x68
	[ProtoMember(17)]
	public ulong reopen_id; // 0x70
	[ProtoMember(18)]
	public uint room_setting2; // 0x78
	[ProtoMember(19)]
	public bool enable_emulator_check; // 0x7C
	[ProtoMember(20)]
	public uint creater_role; // 0x80
	[ProtoMember(21)]
	public bool is_cs_advanced; // 0x84
	[ProtoMember(22)]
	public byte[] cs_advanced_setting; // 0x88
	[ProtoMember(23)]
	public uint werewolves_room_param; // 0x90
	[ProtoMember(24)]
	public uint werewolves_room_param2; // 0x94
	[ProtoMember(25)]
	public uint language; // 0x98
	[ProtoMember(26)]
	public bool contestant_role_check; // 0x9C
	[ProtoMember(27)]
	public bool room_data_inherit; // 0x9D
	[ProtoMember(29)]
	public uint werewolves_room_param3; // 0xA0
	[DefaultValue("")]
	[ProtoMember(31)]
	public string workshop_code; // 0xA8
	[ProtoMember(32)]
	public long workshop_update_time; // 0xB0
	[ProtoMember(33)]
	public uint workshop_map_source; // 0xB8
	[ProtoMember(34)]
	public byte[] spectate_settings; // 0xC0
	[ProtoMember(35)]
	public uint workshop_map_scene; // 0xC8
	[ProtoMember(36)]
	public bool is_solo; // 0xCC
	[ProtoMember(37)]
	public List<JoinRoomPlayerInfo> players; // 0xD0
	[ProtoMember(38)]
	public byte[] workshop_room_settings; // 0xD8
	[ProtoMember(39)]
	public uint min_player_level; // 0xE0
	[DefaultValue("")]
	[ProtoMember(40)]
	public string client_language; // 0xE8
	[ProtoMember(41)]
	public ExternalIconInfo external_icon_info; // 0xF0
	[ProtoMember(42)]
	public RoomPlatformDetail platform_detail; // 0xF8
	[ProtoMember(43)]
	public bool is_room_afk_open; // 0x100
	[ProtoMember(44)]
	public bool is_sole_active_skill; // 0x101
	[ProtoMember(45)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0x108
	[ProtoMember(46)]
	public uint room_setting3; // 0x110
	[ProtoMember(47)]
	public ERoom.Class room_class; // 0x114
	[ProtoMember(48)]
	public bool enable_score_board; // 0x118
	[ProtoMember(49)]
	public List<MapVersionInfo> map_versions; // 0x120
	[ProtoMember(50)]
	public byte[] room_preview_setting; // 0x128
	[ProtoMember(51)]
	[DefaultValue("")]
	public string gp_player_id; // 0x130
	[ProtoMember(52)]
	public bool enable_limited_event_gameplay; // 0x138
	[ProtoMember(53)]
	public bool enable_skill_bp; // 0x139
	[ProtoMember(54)]
	public bool enable_cs_zone_select; // 0x13A
	[ProtoMember(55)]
	public byte[] cs_zone_select; // 0x140
	[ProtoMember(56)]
	public bool show_win_rate; // 0x148
	[ProtoMember(57)]
	public bool enable_honor_challenge; // 0x149
	[ProtoMember(58)]
	[DefaultValue("")]
	public string preset_name; // 0x150
	[ProtoMember(59)]
	public List<RoomPresetTag> preset_tags; // 0x158
	[ProtoMember(60, IsPacked = true)]
	public uint[] banned_skill_ids; // 0x160
	[ProtoMember(61)]
	public bool is_room_preset_modified; // 0x168
	[ProtoMember(62)]
	public bool is_custom_room_preset; // 0x169
	[ProtoMember(63)]
	public uint room_preset_setting_id; // 0x16C

	// Methods

	// RVA: 0x220C1B4 Offset: 0x220C1B4 VA: 0x220C1B4
	public void .ctor() { }
}
