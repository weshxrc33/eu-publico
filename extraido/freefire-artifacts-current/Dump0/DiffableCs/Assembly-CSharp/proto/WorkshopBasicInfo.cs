// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopBasicInfo // TypeDefIndex: 7063
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_name; // 0x10
	[ProtoMember(2)]
	public ulong author_id; // 0x18
	[ProtoMember(3)]
	public ulong perf_cost; // 0x20
	[ProtoMember(4)]
	public long update_time; // 0x28
	[ProtoMember(5)]
	public ulong resource_statistics; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string author_name; // 0x38
	[ProtoMember(7)]
	public ulong like_count; // 0x40
	[ProtoMember(8)]
	public ulong subscribe_count; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string workshop_desc; // 0x50
	[ProtoMember(10)]
	public uint game_mode; // 0x58
	[ProtoMember(11)]
	public uint group_mode; // 0x5C
	[ProtoMember(12, IsPacked = true)]
	public uint[] tags; // 0x60
	[ProtoMember(13)]
	public byte[] mode_settings; // 0x68
	[ProtoMember(14)]
	public uint team_count; // 0x70
	[ProtoMember(15)]
	public byte[] mini_map_settings; // 0x78
	[ProtoMember(16)]
	public byte[] mini_map_object_settings; // 0x80
	[ProtoMember(17)]
	public uint map_id; // 0x88
	[ProtoMember(18)]
	public EWorkshop.EditorType editor_type; // 0x8C
	[ProtoMember(19)]
	public WorkshopCommentInfo comment_info; // 0x90
	[ProtoMember(20)]
	public uint mode_template_id; // 0x98
	[ProtoMember(21)]
	public bool allow_recreation; // 0x9C
	[ProtoMember(22)]
	public uint heat_value; // 0xA0
	[ProtoMember(23)]
	[DefaultValue("")]
	public string map_cover_url; // 0xA8
	[ProtoMember(24)]
	public long notify_subscriber_time; // 0xB0
	[ProtoMember(25)]
	public uint ob_version; // 0xB8
	[ProtoMember(26)]
	public long create_time; // 0xC0
	[ProtoMember(27)]
	public float like_rate; // 0xC8
	[ProtoMember(28)]
	public uint min_est_play_time; // 0xCC
	[ProtoMember(29)]
	public uint max_est_play_time; // 0xD0
	[ProtoMember(30)]
	public ulong dislike_count; // 0xD8
	[ProtoMember(31)]
	public bool has_data_storage; // 0xE0
	[ProtoMember(32)]
	[DefaultValue("")]
	public string sub_desc; // 0xE8
	[ProtoMember(33)]
	public uint map_order; // 0xF0
	[ProtoMember(34, IsPacked = true)]
	public uint[] time_limited_tags; // 0xF8
	[ProtoMember(35)]
	public WorkshopMatchmakingRule matchmaking_rule; // 0x100
	[ProtoMember(36)]
	public uint area_id; // 0x108
	[ProtoMember(37)]
	public uint hide_mini_map; // 0x10C
	[ProtoMember(38)]
	public long lock_start_time; // 0x110
	[ProtoMember(39)]
	public long lock_end_time; // 0x118
	[ProtoMember(40)]
	public uint pass_audit; // 0x120
	[ProtoMember(41, IsPacked = true)]
	public uint[] label_id; // 0x128
	[ProtoMember(42, IsPacked = true)]
	public uint[] map_label_id; // 0x130
	[ProtoMember(43)]
	public bool is_map_cover_auditing; // 0x138
	[ProtoMember(44)]
	[DefaultValue("")]
	public string workshop_code; // 0x140
	[ProtoMember(45)]
	public bool enable_preview; // 0x148
	[ProtoMember(46)]
	public WorkshopReferenceIndicators reference_indicators; // 0x150
	[ProtoMember(47)]
	public WorkshopMapContentInfo workshop_name_content; // 0x158
	[ProtoMember(48)]
	public WorkshopMapContentInfo workshop_desc_content; // 0x160
	[ProtoMember(49)]
	public List<string> platform_leaderboard_names; // 0x168
	[ProtoMember(50)]
	public List<WorkshopLabelEffectiveTimeInfo> label_ids_info; // 0x170
	[ProtoMember(51)]
	public List<WorkshopLabelEffectiveTimeInfo> map_label_ids_info; // 0x178
	[ProtoMember(52)]
	public WorkshopCoverPermission cover_permission; // 0x180
	[ProtoMember(53, IsPacked = true)]
	public uint[] genre_ids; // 0x188
	[ProtoMember(54)]
	public bool is_map_translation_enabled; // 0x190
	[ProtoMember(55)]
	public uint show_in_game_friend_detail; // 0x194
	[DefaultValue("")]
	[ProtoMember(56)]
	public string original_workshop_code; // 0x198
	[ProtoMember(57)]
	public ulong play_count; // 0x1A0
	[ProtoMember(58)]
	public bool use_heat_value; // 0x1A8
	[ProtoMember(59)]
	public uint map_cover_pass_audit; // 0x1AC
	[ProtoMember(60)]
	public bool is_global; // 0x1B0
	[DefaultValue("")]
	[ProtoMember(61)]
	public string map_region; // 0x1B8
	[DefaultValue("")]
	[ProtoMember(62)]
	public string map_center_region; // 0x1C0
	[ProtoMember(63)]
	public uint creator_level; // 0x1C8
	[ProtoMember(64)]
	public CreatorPrivilegeSwitches creator_privilege_switches; // 0x1D0
	[ProtoMember(65)]
	[DefaultValue("")]
	public string released_workshop_code; // 0x1D8
	[ProtoMember(66)]
	public List<string> loading_image_urls; // 0x1E0
	[ProtoMember(67)]
	public List<string> loading_tips; // 0x1E8
	[ProtoMember(68)]
	public List<string> binding_map_codes; // 0x1F0
	[ProtoMember(69)]
	public bool is_protected; // 0x1F8
	[ProtoMember(70)]
	public uint data_storage_table_count; // 0x1FC

	// Methods

	// RVA: 0x3A8AF34 Offset: 0x3A8AF34 VA: 0x3A8AF34
	public void .ctor() { }
}
