// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomInfo // TypeDefIndex: 2134
{

	// Fields
	[ProtoMember(1)]
	public ulong id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	public ulong owner; // 0x20
	[ProtoMember(4)]
	public uint map_id; // 0x28
	[ProtoMember(5)]
	public uint game_mode; // 0x2C
	[ProtoMember(6)]
	public uint group_mode; // 0x30
	[ProtoMember(7)]
	public uint max_member_num; // 0x34
	[ProtoMember(8)]
	public uint max_spectator_num; // 0x38
	[ProtoMember(9)]
	public uint state; // 0x3C
	[DefaultValue("")]
	[ProtoMember(10)]
	public string code; // 0x40
	[ProtoMember(11)]
	public List<RoomGroupInfo> groups; // 0x48
	[ProtoMember(12)]
	public List<RoomPlayerInfo> spectators; // 0x50
	[ProtoMember(13)]
	public bool enable_death_spectate; // 0x58
	[ProtoMember(14)]
	public ERoom.Type room_type; // 0x5C
	[ProtoMember(15)]
	public bool enable_group_icon; // 0x60
	[ProtoMember(16)]
	public uint match_times; // 0x64
	[ProtoMember(17)]
	public uint level_visual_style; // 0x68
	[ProtoMember(18)]
	public uint room_setting; // 0x6C
	[ProtoMember(19)]
	public uint room_setting2; // 0x70
	[ProtoMember(20)]
	public bool enable_emulator_check; // 0x74
	[ProtoMember(21)]
	public bool is_cs_advanced; // 0x75
	[ProtoMember(22)]
	public byte[] cs_advanced_setting; // 0x78
	[ProtoMember(23)]
	public uint werewolves_room_param; // 0x80
	[ProtoMember(24)]
	public uint werewolves_room_param2; // 0x84
	[ProtoMember(25)]
	public uint language; // 0x88
	[ProtoMember(26)]
	public bool contestant_role_check; // 0x8C
	[ProtoMember(27)]
	public WorkshopInfo workshop; // 0x90
	[ProtoMember(28)]
	public uint werewolves_room_param3; // 0x98
	[ProtoMember(29)]
	public bool enough_room_card; // 0x9C
	[ProtoMember(30)]
	public bool owner_online; // 0x9D
	[ProtoMember(31)]
	public ulong voice_id; // 0xA0
	[ProtoMember(32)]
	public byte[] spectate_settings; // 0xA8
	[ProtoMember(33)]
	public byte[] workshop_room_settings; // 0xB0
	[ProtoMember(34)]
	public uint min_player_level; // 0xB8
	[ProtoMember(35)]
	public ulong clan_id; // 0xC0
	[DefaultValue("")]
	[ProtoMember(36)]
	public string channel_secret; // 0xC8
	[ProtoMember(37)]
	public bool is_room_afk_open; // 0xD0
	[ProtoMember(38)]
	public bool is_sole_active_skill; // 0xD1
	[ProtoMember(39)]
	public uint room_setting3; // 0xD4
	[DefaultValue("")]
	[ProtoMember(40)]
	public string room_qr_code; // 0xD8
	[ProtoMember(41)]
	public ERoom.Class room_class; // 0xE0
	[ProtoMember(42)]
	public List<RoomGroupMatchStatsInfo> group_match_stats_infos; // 0xE8
	[ProtoMember(43)]
	public bool enable_score_board; // 0xF0
	[ProtoMember(44)]
	public bool has_used_advanced_room_card; // 0xF1
	[ProtoMember(45)]
	public long advanced_room_destroy_timestamp; // 0xF8
	[ProtoMember(46)]
	public long auto_start_at; // 0x100
	[ProtoMember(47)]
	public uint round_id; // 0x108
	[ProtoMember(48)]
	public ulong esports_id; // 0x110
	[DefaultValue("")]
	[ProtoMember(49)]
	public string esports_icon; // 0x118
	[ProtoMember(50)]
	public long owner_inactive_timestamp; // 0x120
	[ProtoMember(51)]
	public bool enable_limited_event_gameplay; // 0x128
	[ProtoMember(52)]
	public bool enable_skill_bp; // 0x129
	[ProtoMember(53)]
	public RoomBPPhaseInfo bp_info; // 0x130
	[ProtoMember(54)]
	public bool enable_cs_zone_select; // 0x138
	[ProtoMember(55)]
	public byte[] cs_zone_select; // 0x140
	[ProtoMember(56)]
	public List<RoomWinStats> owner_win_stats; // 0x148
	[ProtoMember(57)]
	public bool enable_honor_challenge; // 0x150
	[DefaultValue("")]
	[ProtoMember(58)]
	public string preset_name; // 0x158
	[ProtoMember(59)]
	public List<RoomPresetTag> preset_tags; // 0x160
	[ProtoMember(60, IsPacked = true)]
	public uint[] banned_skill_ids; // 0x168
	[ProtoMember(61)]
	public uint esports_stage_id; // 0x170
	[ProtoMember(62)]
	public uint esports_phase_id; // 0x174
	[ProtoMember(63)]
	public bool is_room_preset_modified; // 0x178
	[ProtoMember(64)]
	public bool is_custom_room_preset; // 0x179

	// Methods

	// RVA: 0x220CD84 Offset: 0x220CD84 VA: 0x220CD84
	public void .ctor() { }
}
