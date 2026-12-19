// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBasicInfo // TypeDefIndex: 2133
{

	// Fields
	[ProtoMember(1)]
	public ulong id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public uint map_id; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x24
	[ProtoMember(5)]
	public uint group_mode; // 0x28
	[ProtoMember(6)]
	public uint cur_member_num; // 0x2C
	[ProtoMember(7)]
	public uint max_member_num; // 0x30
	[ProtoMember(8)]
	public uint cur_spectator_num; // 0x34
	[ProtoMember(9)]
	public uint max_spectator_num; // 0x38
	[ProtoMember(10)]
	public uint state; // 0x3C
	[ProtoMember(11)]
	public bool need_code; // 0x40
	[ProtoMember(12)]
	public uint banner; // 0x44
	[ProtoMember(13)]
	public uint color; // 0x48
	[ProtoMember(14)]
	public uint icon; // 0x4C
	[ProtoMember(15)]
	public ERoom.Type room_type; // 0x50
	[ProtoMember(16)]
	public uint level_visual_style; // 0x54
	[ProtoMember(17)]
	public bool enable_emulator_check; // 0x58
	[ProtoMember(18)]
	public uint owner_role; // 0x5C
	[ProtoMember(19)]
	public bool is_cs_advanced; // 0x60
	[ProtoMember(20)]
	public uint language; // 0x64
	[ProtoMember(21)]
	public bool contestant_role_check; // 0x68
	[ProtoMember(22)]
	public uint room_setting; // 0x6C
	[ProtoMember(23, IsPacked = true)]
	public uint[] workshop_tags; // 0x70
	[DefaultValue("")]
	[ProtoMember(24)]
	public string workshop_name; // 0x78
	[ProtoMember(25)]
	public uint mode_template_id; // 0x80
	[DefaultValue("")]
	[ProtoMember(26)]
	public string workshop_code; // 0x88
	[ProtoMember(27)]
	public uint min_player_level; // 0x90
	[ProtoMember(28)]
	[DefaultValue("")]
	public string workshop_map_cover_url; // 0x98
	[ProtoMember(29)]
	[DefaultValue("")]
	public string sub_desc; // 0xA0
	[ProtoMember(30)]
	public bool has_workshop_room_settings; // 0xA8
	[ProtoMember(31, IsPacked = true)]
	public uint[] workshop_time_limited_tags; // 0xB0
	[ProtoMember(32)]
	public long notify_subscriber_time; // 0xB8
	[ProtoMember(33)]
	public ulong clan_id; // 0xC0
	[ProtoMember(34)]
	public bool is_room_afk_open; // 0xC8
	[ProtoMember(35)]
	public ERoom.Class room_class; // 0xCC
	[ProtoMember(36)]
	public BadgeInfo badge_info; // 0xD0
	[ProtoMember(37)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0xD8
	[ProtoMember(38)]
	public uint room_setting2; // 0xE0
	[ProtoMember(39)]
	public uint room_setting3; // 0xE4
	[ProtoMember(40)]
	public byte[] room_preview_setting; // 0xE8
	[ProtoMember(41)]
	public bool enable_score_board; // 0xF0
	[ProtoMember(42)]
	public bool enable_skill_bp; // 0xF1
	[DefaultValue("")]
	[ProtoMember(43)]
	public string preset_name; // 0xF8
	[ProtoMember(44)]
	public List<RoomPresetTag> preset_tags; // 0x100

	// Methods

	// RVA: 0x220CC7C Offset: 0x220CC7C VA: 0x220CC7C
	public void .ctor() { }
}
