// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetUploadWorkshopURLReq // TypeDefIndex: 8880
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_name; // 0x10
	[ProtoMember(2)]
	public ulong performance_cost; // 0x18
	[ProtoMember(3)]
	public uint slot_id; // 0x20
	[ProtoMember(4)]
	public ulong resource_statistics; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_desc; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x38
	[ProtoMember(7)]
	public byte[] mode_settings; // 0x40
	[ProtoMember(8)]
	public uint group_mode; // 0x48
	[ProtoMember(9, IsPacked = true)]
	public uint[] tags; // 0x50
	[ProtoMember(10)]
	public uint team_count; // 0x58
	[ProtoMember(11)]
	public byte[] mini_map_settings; // 0x60
	[ProtoMember(12)]
	public byte[] mini_map_object_settings; // 0x68
	[ProtoMember(13)]
	public ulong project_settings_size; // 0x70
	[ProtoMember(14)]
	public ulong export_settings_size; // 0x78
	[ProtoMember(15)]
	public uint map_id; // 0x80
	[ProtoMember(16)]
	public List<WorkshopWordFilter> filter_contents; // 0x88
	[ProtoMember(17)]
	public uint mode_template_id; // 0x90
	[ProtoMember(18)]
	public EWorkshop.SlotType slot_type; // 0x94
	[ProtoMember(19)]
	public uint ob_version; // 0x98
	[ProtoMember(20)]
	[DefaultValue("")]
	public string original_workshop_code; // 0xA0
	[ProtoMember(21)]
	public byte[] open_attributes; // 0xA8
	[ProtoMember(22)]
	public ulong open_attributes_ext_size; // 0xB0
	[ProtoMember(23)]
	public ulong map_cover_size; // 0xB8
	[DefaultValue("")]
	[ProtoMember(24)]
	public string map_cover_ext; // 0xC0
	[ProtoMember(25)]
	[DefaultValue("")]
	public string language; // 0xC8
	[ProtoMember(26)]
	public bool notify_subscriber; // 0xD0
	[ProtoMember(27)]
	public WorkshopMatchmakingRule matchmaking_rule; // 0xD8
	[ProtoMember(28)]
	public List<WorkshopDataStorage> data_storage; // 0xE0
	[ProtoMember(29)]
	public List<WorkshopLeaderboard> leader_board; // 0xE8
	[ProtoMember(30)]
	public WorkshopReferenceIndicators reference_indicators; // 0xF0
	[ProtoMember(31)]
	public uint area_id; // 0xF8
	[ProtoMember(32)]
	public uint hide_mini_map; // 0xFC
	[ProtoMember(33)]
	[DefaultValue("")]
	public string map_screenshot_ext; // 0x100
	[ProtoMember(34, IsPacked = true)]
	public ulong[] map_screenshot_sizes; // 0x108
	[ProtoMember(35)]
	public bool enable_preview; // 0x110
	[ProtoMember(36)]
	public List<WorkshopChecklistScoreDetail> checklist_detail; // 0x118
	[ProtoMember(37)]
	public uint checklist_score; // 0x120
	[ProtoMember(38)]
	public byte[] map_extra_settings; // 0x128
	[ProtoMember(39)]
	public List<string> platform_leaderboard_names; // 0x130
	[ProtoMember(40)]
	public bool allow_recreation; // 0x138
	[ProtoMember(41)]
	public bool is_default_map_name; // 0x139
	[ProtoMember(42)]
	public bool is_default_map_description; // 0x13A
	[ProtoMember(43, IsPacked = true)]
	public uint[] genre_ids; // 0x140
	[ProtoMember(44)]
	public bool update_map_cover; // 0x148
	[ProtoMember(45)]
	public bool is_map_translation_enabled; // 0x149
	[ProtoMember(46)]
	public uint show_in_game_friend_detail; // 0x14C
	[ProtoMember(47)]
	public bool is_auto_save_enabled; // 0x150
	[ProtoMember(48)]
	public ulong project_original_creator_id; // 0x158
	[ProtoMember(49)]
	public long project_create_ts; // 0x160
	[ProtoMember(50)]
	public List<string> project_modification_records; // 0x168
	[ProtoMember(51)]
	public bool is_pre_release_version; // 0x170
	[ProtoMember(52)]
	public EWorkshop.MapReleaseOp map_release_op; // 0x174
	[ProtoMember(53)]
	public ulong client_export_settings_size; // 0x178
	[ProtoMember(54)]
	public WorkshopLoadingUploadInfo loading_info; // 0x180
	[ProtoMember(56)]
	public List<WorkshopGiftCodeSheet> gift_code_sheets; // 0x188

	// Methods

	// RVA: 0x3CA37B0 Offset: 0x3CA37B0 VA: 0x3CA37B0
	public void .ctor() { }
}
