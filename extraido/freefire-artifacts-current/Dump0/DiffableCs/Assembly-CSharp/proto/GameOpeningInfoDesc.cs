// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameOpeningInfoDesc // TypeDefIndex: 10281
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[DefaultValue("")]
	[ProtoMember(6)]
	public string start_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(8)]
	public string end_time; // 0x28
	[ProtoMember(9)]
	[DefaultValue("")]
	public string tips; // 0x30
	[ProtoMember(13)]
	public uint game_mode; // 0x38
	[ProtoMember(14)]
	public uint match_mode; // 0x3C
	[ProtoMember(15)]
	public bool is_new; // 0x40
	[DefaultValue("")]
	[ProtoMember(17)]
	public string config_start_time; // 0x48
	[DefaultValue("")]
	[ProtoMember(18)]
	public string config_end_time; // 0x50
	[ProtoMember(19)]
	[DefaultValue("")]
	public string player_count_limit; // 0x58
	[ProtoMember(20)]
	public uint level_visual_style; // 0x60
	[ProtoMember(21)]
	[DefaultValue("")]
	public string difficulty; // 0x68
	[ProtoMember(23)]
	[DefaultValue("")]
	public string weekday; // 0x70
	[ProtoMember(24)]
	public uint sort_id; // 0x78
	[DefaultValue("")]
	[ProtoMember(25)]
	public string visual_map; // 0x80
	[ProtoMember(26)]
	public uint tag; // 0x88
	[DefaultValue("")]
	[ProtoMember(28)]
	public string version; // 0x90
	[ProtoMember(29)]
	public bool is_random; // 0x98
	[ProtoMember(30)]
	[DefaultValue("")]
	public string match_mode_image; // 0xA0
	[ProtoMember(31)]
	public bool is_force_random; // 0xA8
	[ProtoMember(32)]
	[DefaultValue("")]
	public string tips_parameter; // 0xB0
	[ProtoMember(33)]
	public bool is_live_open; // 0xB8
	[ProtoMember(34)]
	public uint live_effects_id; // 0xBC
	[ProtoMember(35)]
	public bool max_only; // 0xC0
	[ProtoMember(36)]
	public uint bubble_id; // 0xC4
	[ProtoMember(37)]
	public uint cdn_id; // 0xC8
	[ProtoMember(38)]
	public bool is_open_team_battle; // 0xCC
	[ProtoMember(39)]
	public bool is_ugc_open; // 0xCD
	[ProtoMember(40)]
	[DefaultValue("")]
	public string ugc_map_code; // 0xD0
	[DefaultValue("")]
	[ProtoMember(41)]
	public string ugc_url; // 0xD8
	[ProtoMember(42)]
	public uint room_id; // 0xE0
	[ProtoMember(43)]
	public uint drop_id; // 0xE4

	// Methods

	// RVA: 0x3DC0AD4 Offset: 0x3DC0AD4 VA: 0x3DC0AD4
	public void .ctor() { }
}
