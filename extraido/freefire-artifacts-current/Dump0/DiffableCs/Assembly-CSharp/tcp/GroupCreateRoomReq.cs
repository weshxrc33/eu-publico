// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupCreateRoomReq // TypeDefIndex: 1822
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint group_mode; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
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
	public EGroup.RoomType room_type; // 0x3C
	[ProtoMember(10)]
	public ulong group_id; // 0x40
	[ProtoMember(11)]
	public bool enable_group_icon; // 0x48
	[ProtoMember(12)]
	public uint level_visual_style; // 0x4C
	[ProtoMember(13)]
	public uint room_setting; // 0x50
	[ProtoMember(14)]
	public List<AccountIDCPingInfo> ping_list; // 0x58
	[ProtoMember(15, IsPacked = true)]
	public uint[] available_maps; // 0x60
	[ProtoMember(16)]
	public ulong reopen_id; // 0x68
	[ProtoMember(17)]
	public uint room_setting2; // 0x70
	[ProtoMember(18)]
	public bool enable_emulator_check; // 0x74
	[ProtoMember(19)]
	public uint creater_role; // 0x78
	[ProtoMember(20)]
	public bool is_cs_advanced; // 0x7C
	[ProtoMember(21)]
	public byte[] cs_advanced_setting; // 0x80
	[ProtoMember(22)]
	public uint werewolves_room_param; // 0x88
	[ProtoMember(23)]
	public uint werewolves_room_param2; // 0x8C
	[ProtoMember(24)]
	public uint language; // 0x90
	[ProtoMember(25)]
	public bool contestant_role_check; // 0x94
	[ProtoMember(26)]
	public bool room_data_inherit; // 0x95
	[ProtoMember(27)]
	public uint werewolves_room_param3; // 0x98
	[ProtoMember(28)]
	[DefaultValue("")]
	public string workshop_code; // 0xA0
	[ProtoMember(29)]
	public long workshop_update_time; // 0xA8
	[ProtoMember(30)]
	public uint workshop_map_source; // 0xB0
	[ProtoMember(31)]
	public byte[] spectate_settings; // 0xB8
	[ProtoMember(32)]
	public uint workshop_map_scene; // 0xC0
	[ProtoMember(33)]
	public bool is_solo; // 0xC4
	[ProtoMember(34)]
	public uint min_player_level; // 0xC8
	[ProtoMember(35)]
	public byte[] workshop_room_settings; // 0xD0
	[ProtoMember(36)]
	public bool is_room_afk_open; // 0xD8
	[ProtoMember(37)]
	public RoomPlatformDetail platform_detail; // 0xE0
	[ProtoMember(38)]
	public bool is_sole_active_skill; // 0xE8
	[ProtoMember(39)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0xF0
	[ProtoMember(40)]
	public uint room_setting3; // 0xF8
	[ProtoMember(41)]
	public uint room_class; // 0xFC
	[ProtoMember(42)]
	public bool enable_score_board; // 0x100
	[ProtoMember(43)]
	public List<MapVersionInfo> map_versions; // 0x108
	[ProtoMember(44)]
	public byte[] room_preview_setting; // 0x110
	[ProtoMember(45)]
	public bool enable_limited_event_gameplay; // 0x118
	[ProtoMember(46)]
	public bool enable_skill_bp; // 0x119
	[ProtoMember(47)]
	public bool enable_cs_zone_select; // 0x11A
	[ProtoMember(48)]
	public byte[] cs_zone_select; // 0x120
	[ProtoMember(49)]
	public bool enable_honor_challenge; // 0x128
	[ProtoMember(50)]
	[DefaultValue("")]
	public string preset_name; // 0x130
	[ProtoMember(51)]
	public List<RoomPresetTag> preset_tags; // 0x138
	[ProtoMember(52, IsPacked = true)]
	public uint[] banned_skill_ids; // 0x140
	[ProtoMember(53)]
	public bool is_room_preset_modified; // 0x148
	[ProtoMember(54)]
	public bool is_custom_room_preset; // 0x149
	[ProtoMember(55)]
	public uint room_preset_setting_id; // 0x14C

	// Methods

	// RVA: 0x22044E4 Offset: 0x22044E4 VA: 0x22044E4
	public void .ctor() { }
}
