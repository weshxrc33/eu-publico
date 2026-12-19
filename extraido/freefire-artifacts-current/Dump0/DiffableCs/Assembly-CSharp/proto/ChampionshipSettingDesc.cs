// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipSettingDesc : IMessage // TypeDefIndex: 10477
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string trial_match_name; // 0x18
	[ProtoMember(4)]
	public uint trial_match_num; // 0x20
	[ProtoMember(5)]
	public uint trial_match_choose_num; // 0x24
	[ProtoMember(8)]
	public uint final_match_choose_num; // 0x28
	[ProtoMember(9)]
	public uint min_match_num; // 0x2C
	[ProtoMember(10)]
	public uint limited_item_type; // 0x30
	[ProtoMember(11)]
	public uint limited_item_id; // 0x34
	[ProtoMember(12)]
	public uint limited_item_num; // 0x38
	[ProtoMember(13)]
	public uint seniority_list; // 0x3C
	[DefaultValue("")]
	[ProtoMember(15)]
	public string clan_icon_id; // 0x40
	[ProtoMember(17)]
	public bool is_animation_open; // 0x48
	[ProtoMember(18)]
	[DefaultValue("")]
	public string login_animation_resource; // 0x50
	[ProtoMember(19)]
	[DefaultValue("")]
	public string lobby_resource; // 0x58
	[ProtoMember(20)]
	[DefaultValue("")]
	public string homepage_resource; // 0x60
	[ProtoMember(21)]
	[DefaultValue("")]
	public string mode_name; // 0x68
	[ProtoMember(22)]
	public bool is_result_ani_open; // 0x70
	[ProtoMember(23)]
	public bool is_notice_open; // 0x71
	[ProtoMember(24)]
	[DefaultValue("")]
	public string notice_cdn1; // 0x78
	[ProtoMember(25)]
	[DefaultValue("")]
	public string notice_cdn2; // 0x80
	[DefaultValue("")]
	[ProtoMember(26)]
	public string notice_cdn3; // 0x88
	[ProtoMember(27)]
	[DefaultValue("")]
	public string notice_cdn4; // 0x90
	[ProtoMember(28)]
	public bool senior_team_only; // 0x98
	[ProtoMember(29)]
	public uint team_scale_type; // 0x9C
	[ProtoMember(30)]
	public uint game_mode; // 0xA0
	[ProtoMember(31)]
	public bool disable_weapon_skin; // 0xA4
	[ProtoMember(32)]
	public bool is_replay_on; // 0xA5
	[DefaultValue("")]
	[ProtoMember(33)]
	public string preview_resource; // 0xA8
	[ProtoMember(34)]
	public uint go_pos1; // 0xB0
	[ProtoMember(35)]
	public uint sub_pos1; // 0xB4
	[ProtoMember(36)]
	public uint go_pos2; // 0xB8
	[ProtoMember(37)]
	public uint sub_pos2; // 0xBC
	[ProtoMember(38)]
	public uint go_pos3; // 0xC0
	[ProtoMember(39)]
	public uint sub_pos3; // 0xC4
	[ProtoMember(40)]
	public uint go_pos4; // 0xC8
	[ProtoMember(41)]
	public uint sub_pos4; // 0xCC
	[DefaultValue("")]
	[ProtoMember(42)]
	public string notice_cdn5; // 0xD0
	[ProtoMember(43)]
	public uint go_pos5; // 0xD8
	[ProtoMember(44)]
	public uint sub_pos5; // 0xDC
	[ProtoMember(45)]
	public uint leaderboard_local_size; // 0xE0
	[DefaultValue("")]
	[ProtoMember(46)]
	public string language; // 0xE8
	[DefaultValue("")]
	[ProtoMember(47)]
	public string background_resource; // 0xF0
	[ProtoMember(48)]
	[DefaultValue("")]
	public string lobby_icon_resource; // 0xF8

	// Methods

	// RVA: 0x3EC74F4 Offset: 0x3EC74F4 VA: 0x3EC74F4
	public void .ctor() { }

	// RVA: 0x3EC7638 Offset: 0x3EC7638 VA: 0x3EC7638 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
