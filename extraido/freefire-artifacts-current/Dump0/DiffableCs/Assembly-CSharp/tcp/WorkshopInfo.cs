// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopInfo // TypeDefIndex: 2288
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(2)]
	public string workshop_name; // 0x10
	[ProtoMember(3)]
	public ulong perf_cost; // 0x18
	[ProtoMember(4)]
	public byte[] workshop_settings; // 0x20
	[ProtoMember(7)]
	public ulong resource_statistics; // 0x28
	[ProtoMember(8)]
	public long last_update_time; // 0x30
	[ProtoMember(9)]
	[DefaultValue("")]
	public string workshop_code; // 0x38
	[DefaultValue("")]
	[ProtoMember(10)]
	public string author_name; // 0x40
	[ProtoMember(11)]
	public ulong like_count; // 0x48
	[ProtoMember(12)]
	public ulong subscribe_count; // 0x50
	[DefaultValue("")]
	[ProtoMember(13)]
	public string workshop_desc; // 0x58
	[ProtoMember(14)]
	public ulong author_id; // 0x60
	[ProtoMember(15)]
	public byte[] mode_settings; // 0x68
	[ProtoMember(16)]
	public EMatch.GroupMode group_mode; // 0x70
	[ProtoMember(17, IsPacked = true)]
	public uint[] tags; // 0x78
	[ProtoMember(18)]
	public byte[] object_attribute_settings; // 0x80
	[ProtoMember(19)]
	public EMatch.GameMode game_mode; // 0x88
	[ProtoMember(20)]
	public uint team_count; // 0x8C
	[ProtoMember(21)]
	public byte[] mini_map_settings; // 0x90
	[ProtoMember(22)]
	public byte[] mini_map_object_settings; // 0x98
	[DefaultValue("")]
	[ProtoMember(23)]
	public string export_settings_url; // 0xA0
	[ProtoMember(24)]
	public uint map_id; // 0xA8
	[ProtoMember(25)]
	public uint mode_template_id; // 0xAC
	[ProtoMember(26)]
	public bool allow_quick_join; // 0xB0
	[ProtoMember(27)]
	public uint heat_value; // 0xB4
	[ProtoMember(28)]
	public byte[] open_attributes; // 0xB8
	[DefaultValue("")]
	[ProtoMember(30)]
	public string map_cover_url; // 0xC0
	[ProtoMember(31)]
	public uint min_player_cnt; // 0xC8
	[ProtoMember(32)]
	public uint min_est_play_time; // 0xCC
	[ProtoMember(33)]
	public uint max_est_play_time; // 0xD0
	[ProtoMember(34)]
	public float like_rate; // 0xD4
	[DefaultValue("")]
	[ProtoMember(35)]
	public string sub_desc; // 0xD8
	[ProtoMember(36)]
	public bool has_data_storage; // 0xE0
	[ProtoMember(37)]
	public uint map_order; // 0xE4
	[ProtoMember(38, IsPacked = true)]
	public uint[] time_limited_tags; // 0xE8
	[ProtoMember(39)]
	public long notify_subscriber_time; // 0xF0
	[ProtoMember(40)]
	public ShortWorkshopCodeInfo short_workshop_code_info; // 0xF8
	[ProtoMember(41)]
	public uint resource_perm_mark; // 0x100
	[ProtoMember(42)]
	public uint area_id; // 0x104
	[ProtoMember(43)]
	public uint hide_mini_map; // 0x108
	[ProtoMember(44, IsPacked = true)]
	public uint[] label_id; // 0x110
	[ProtoMember(45, IsPacked = true)]
	public uint[] map_label_id; // 0x118
	[ProtoMember(46)]
	public uint genre_id; // 0x120
	[ProtoMember(47)]
	public uint show_in_game_friend_detail; // 0x124
	[DefaultValue("")]
	[ProtoMember(48)]
	public string original_workshop_code; // 0x128
	[ProtoMember(49)]
	public ulong play_count; // 0x130
	[ProtoMember(50)]
	public bool use_heat_value; // 0x138
	[ProtoMember(51)]
	public uint creator_level; // 0x13C
	[ProtoMember(52)]
	public CreatorPrivilegeSwitches creator_privilege_switches; // 0x140
	[ProtoMember(53)]
	[DefaultValue("")]
	public string released_workshop_code; // 0x148
	[ProtoMember(54)]
	[DefaultValue("")]
	public string client_export_settings_url; // 0x150
	[ProtoMember(55)]
	public List<string> loading_image_urls; // 0x158
	[ProtoMember(56)]
	public List<string> loading_tips; // 0x160
	[ProtoMember(57)]
	public List<WorkshopExportSetting> binding_export_settings; // 0x168
	[ProtoMember(58)]
	public uint data_storage_table_count; // 0x170

	// Methods

	// RVA: 0x220E9CC Offset: 0x220E9CC VA: 0x220E9CC
	public void .ctor() { }
}
