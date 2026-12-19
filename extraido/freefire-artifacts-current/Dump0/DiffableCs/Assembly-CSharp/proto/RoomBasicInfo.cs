// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomBasicInfo // TypeDefIndex: 6874
{

	// Fields
	[ProtoMember(1)]
	public ulong id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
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
	public uint room_type; // 0x50
	[ProtoMember(16)]
	public uint level_visual_style; // 0x54
	[ProtoMember(17)]
	[DefaultValue("")]
	public string code; // 0x58
	[ProtoMember(18)]
	public bool enable_emulator_check; // 0x60
	[ProtoMember(19)]
	public uint room_setting; // 0x64
	[ProtoMember(20)]
	public bool enough_room_card; // 0x68
	[ProtoMember(21)]
	public bool owner_online; // 0x69
	[ProtoMember(22)]
	public uint owner_role; // 0x6C
	[ProtoMember(23)]
	public bool is_cs_advanced; // 0x70
	[ProtoMember(24)]
	public uint language; // 0x74
	[ProtoMember(25)]
	public bool contestant_role_check; // 0x78
	[ProtoMember(26)]
	public uint priority; // 0x7C
	[ProtoMember(27)]
	public uint create_time; // 0x80
	[ProtoMember(28, IsPacked = true)]
	public uint[] workshop_tags; // 0x88
	[ProtoMember(29)]
	[DefaultValue("")]
	public string workshop_name; // 0x90
	[ProtoMember(30)]
	public uint mode_template_id; // 0x98
	[ProtoMember(31)]
	[DefaultValue("")]
	public string workshop_code; // 0xA0
	[ProtoMember(32)]
	public uint heat_value; // 0xA8
	[ProtoMember(33)]
	public uint min_player_level; // 0xAC
	[DefaultValue("")]
	[ProtoMember(34)]
	public string workshop_map_cover_url; // 0xB0
	[ProtoMember(35)]
	[DefaultValue("")]
	public string sub_desc; // 0xB8
	[ProtoMember(36)]
	public bool has_workshop_room_settings; // 0xC0
	[ProtoMember(37)]
	public uint workshop_map_order; // 0xC4
	[ProtoMember(38)]
	public uint workshop_tag_order; // 0xC8
	[ProtoMember(39, IsPacked = true)]
	public uint[] workshop_time_limited_tags; // 0xD0
	[ProtoMember(40)]
	public long notify_subscriber_time; // 0xD8
	[ProtoMember(41)]
	public uint hacker_type; // 0xE0
	[ProtoMember(42)]
	public ulong clan_id; // 0xE8
	[DefaultValue("")]
	[ProtoMember(43)]
	public string lock_region; // 0xF0
	[ProtoMember(44)]
	public bool is_room_afk_open; // 0xF8
	[ProtoMember(45)]
	public uint room_class; // 0xFC
	[ProtoMember(46)]
	public BadgeInfo badge_info; // 0x100
	[ProtoMember(47)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x108
	[ProtoMember(48)]
	public uint room_setting2; // 0x110
	[ProtoMember(49)]
	public uint room_setting3; // 0x114
	[ProtoMember(50)]
	public byte[] room_preview_setting; // 0x118
	[ProtoMember(51)]
	public bool enable_score_board; // 0x120
	[ProtoMember(52)]
	public bool is_owner_inactive; // 0x121
	[ProtoMember(53)]
	public bool enable_skill_bp; // 0x122
	[DefaultValue("")]
	[ProtoMember(54)]
	public string preset_name; // 0x128
	[ProtoMember(55)]
	public List<RoomPresetTag> preset_tags; // 0x130

	// Methods

	// RVA: 0x3A88218 Offset: 0x3A88218 VA: 0x3A88218
	public void .ctor() { }
}
