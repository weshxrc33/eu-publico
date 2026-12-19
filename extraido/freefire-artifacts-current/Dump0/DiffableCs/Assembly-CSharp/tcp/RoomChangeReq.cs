// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomChangeReq // TypeDefIndex: 2123
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string room_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string code; // 0x20
	[ProtoMember(4)]
	public uint map_id; // 0x28
	[ProtoMember(5)]
	public uint game_mode; // 0x2C
	[ProtoMember(6)]
	public uint max_member_num; // 0x30
	[ProtoMember(7)]
	public uint max_spectator_num; // 0x34
	[ProtoMember(8)]
	public bool enable_death_spectate; // 0x38
	[ProtoMember(9)]
	public bool enable_group_icon; // 0x39
	[ProtoMember(10)]
	public uint level_visual_style; // 0x3C
	[ProtoMember(11)]
	public uint room_setting; // 0x40
	[ProtoMember(12)]
	public uint room_setting2; // 0x44
	[ProtoMember(13)]
	public ERoom.Type room_type; // 0x48
	[ProtoMember(14)]
	public byte[] cs_advanced_setting; // 0x50
	[ProtoMember(15)]
	public uint werewolves_room_param; // 0x58
	[ProtoMember(16)]
	public uint werewolves_room_param2; // 0x5C
	[ProtoMember(17)]
	public uint werewolves_room_param3; // 0x60
	[ProtoMember(18)]
	public byte[] spectate_settings; // 0x68
	[DefaultValue("")]
	[ProtoMember(19)]
	public string workshop_code; // 0x70
	[ProtoMember(20)]
	public long workshop_update_time; // 0x78
	[ProtoMember(21)]
	public uint workshop_map_source; // 0x80
	[ProtoMember(22)]
	public uint workshop_map_scene; // 0x84
	[ProtoMember(23)]
	public byte[] workshop_room_settings; // 0x88
	[ProtoMember(24)]
	public uint min_player_level; // 0x90
	[ProtoMember(25)]
	public bool is_cs_advanced; // 0x94
	[ProtoMember(26)]
	public bool is_room_afk_open; // 0x95
	[ProtoMember(27)]
	public bool is_sole_active_skill; // 0x96
	[ProtoMember(28)]
	public uint room_setting3; // 0x98
	[ProtoMember(29)]
	public ERoom.Class room_class; // 0x9C
	[ProtoMember(30)]
	public bool enable_score_board; // 0xA0
	[ProtoMember(31)]
	public bool enable_limited_event_gameplay; // 0xA1
	[ProtoMember(32)]
	public bool enable_skill_bp; // 0xA2
	[ProtoMember(33)]
	public bool enable_cs_zone_select; // 0xA3
	[ProtoMember(34)]
	public byte[] cs_zone_select; // 0xA8
	[ProtoMember(35)]
	public bool show_win_rate; // 0xB0
	[ProtoMember(36)]
	public bool enable_honor_challenge; // 0xB1
	[ProtoMember(37)]
	[DefaultValue("")]
	public string preset_name; // 0xB8
	[ProtoMember(38)]
	public List<RoomPresetTag> preset_tags; // 0xC0
	[ProtoMember(39, IsPacked = true)]
	public uint[] banned_skill_ids; // 0xC8
	[ProtoMember(40)]
	public byte[] room_preview_setting; // 0xD0
	[ProtoMember(41)]
	public bool is_room_preset_modified; // 0xD8
	[ProtoMember(42)]
	public bool is_custom_room_preset; // 0xD9
	[ProtoMember(43)]
	public uint room_preset_setting_id; // 0xDC

	// Methods

	// RVA: 0x220CA5C Offset: 0x220CA5C VA: 0x220CA5C
	public void .ctor() { }
}
