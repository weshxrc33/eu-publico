// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GSPrepareInfo // TypeDefIndex: 2320
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string export_settings_url; // 0x10
	[ProtoMember(2)]
	public EMatch.MatchMode match_mode; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x1C
	[ProtoMember(4)]
	public EMatch.GroupMode group_mode; // 0x20
	[ProtoMember(5)]
	public uint difficulty; // 0x24
	[ProtoMember(6)]
	public uint map_id; // 0x28
	[ProtoMember(7)]
	public ulong room_id; // 0x30
	[ProtoMember(8)]
	public ulong room_creator_id; // 0x38
	[ProtoMember(9)]
	public uint room_type; // 0x40
	[ProtoMember(10)]
	public uint room_setting; // 0x44
	[ProtoMember(11)]
	public uint room_setting2; // 0x48
	[ProtoMember(12)]
	public uint room_max_mmr; // 0x4C
	[ProtoMember(13)]
	public uint room_min_mmr; // 0x50
	[ProtoMember(14)]
	public uint max_level; // 0x54
	[ProtoMember(15)]
	public uint level_of_min_mmr_player; // 0x58
	[ProtoMember(16)]
	public bool enable_death_spectate; // 0x5C
	[ProtoMember(17)]
	public bool enable_group_icon; // 0x5D
	[ProtoMember(18)]
	public uint wait_join_time; // 0x60
	[ProtoMember(19)]
	public uint bot_cnt_lv1; // 0x64
	[ProtoMember(20)]
	public uint bot_cnt_lv2; // 0x68
	[ProtoMember(21)]
	public uint bot_cnt_lv3; // 0x6C
	[ProtoMember(22)]
	public uint bot_cnt_lv4; // 0x70
	[ProtoMember(23)]
	public uint bot_cnt_lv5; // 0x74
	[ProtoMember(24)]
	public uint bot_cnt_lv6; // 0x78
	[ProtoMember(25)]
	public List<AIInfo> ai_infos; // 0x80
	[ProtoMember(26)]
	public byte[] cs_advanced_setting; // 0x88
	[ProtoMember(27)]
	public uint werewolves_room_param; // 0x90
	[ProtoMember(28)]
	public uint werewolves_room_param2; // 0x94
	[ProtoMember(29)]
	public uint werewolves_room_param3; // 0x98
	[ProtoMember(30)]
	public CustomRoomSinglePlayerMatchStats custom_room_match_stats; // 0xA0
	[ProtoMember(31)]
	public uint casual_player_safe_zone_switch; // 0xA8
	[ProtoMember(32)]
	public ReviveTokenCost revive_token_cost; // 0xB0
	[ProtoMember(33)]
	public uint bot_cnt; // 0xB8
	[ProtoMember(34)]
	public uint ai_cnt; // 0xBC
	[ProtoMember(35)]
	public ulong match_id; // 0xC0
	[ProtoMember(36)]
	public byte[] workshop_settings; // 0xC8
	[ProtoMember(37)]
	public byte[] object_attribute_settings; // 0xD0
	[ProtoMember(38)]
	public List<GSPlayerPrepareInfo> gs_player_prepare_infos; // 0xD8
	[DefaultValue("")]
	[ProtoMember(39)]
	public string workshop_code; // 0xE0
	[DefaultValue("")]
	[ProtoMember(40)]
	public string workshop_name; // 0xE8
	[ProtoMember(41)]
	public byte[] mode_settings; // 0xF0
	[ProtoMember(42)]
	public byte[] workshop_room_settings; // 0xF8
	[ProtoMember(43)]
	public bool is_debug_gs; // 0x100
	[ProtoMember(44)]
	public bool is_half_join; // 0x101
	[ProtoMember(45)]
	public ShortWorkshopCodeInfo short_workshop_code_info; // 0x108
	[ProtoMember(46)]
	public uint workshop_resource_perm_mark; // 0x110
	[ProtoMember(47)]
	public bool is_spectator_join; // 0x114
	[ProtoMember(48)]
	public ulong shard_key; // 0x118
	[ProtoMember(49)]
	public uint room_setting3; // 0x120
	[ProtoMember(50)]
	public uint genre_id; // 0x124
	[ProtoMember(51)]
	public bool enable_cs_zone_select; // 0x128
	[ProtoMember(52)]
	public byte[] cs_zone_select; // 0x130
	[DefaultValue("")]
	[ProtoMember(53)]
	public string released_workshop_code; // 0x138
	[ProtoMember(54)]
	public bool is_room_preset_modified; // 0x140
	[ProtoMember(55)]
	public bool is_custom_room_preset; // 0x141
	[ProtoMember(56)]
	public uint room_preset_setting_id; // 0x144

	// Methods

	// RVA: 0x22100E8 Offset: 0x22100E8 VA: 0x22100E8
	public void .ctor() { }
}
