// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RecruitVarDesc : IMessage // TypeDefIndex: 10279
{

	// Fields
	[ProtoMember(1)]
	public bool is_open; // 0x10
	[ProtoMember(2)]
	public long open_start_time; // 0x18
	[ProtoMember(3)]
	public bool exclude_ip_regions_is_open; // 0x20
	[ProtoMember(4)]
	public long regions_open_start_time; // 0x28
	[ProtoMember(5)]
	public uint max_tag_num; // 0x30
	[ProtoMember(6)]
	public uint max_team_num; // 0x34
	[ProtoMember(7)]
	public uint auto_refresh_cd; // 0x38
	[ProtoMember(8)]
	public uint manual_refresh_cd; // 0x3C
	[ProtoMember(9)]
	public uint client_filter_cd; // 0x40
	[ProtoMember(10, IsPacked = true)]
	public uint[] game_modes; // 0x48
	[ProtoMember(11, IsPacked = true)]
	public uint[] match_modes; // 0x50
	[ProtoMember(12, IsPacked = true)]
	public uint[] group_modes; // 0x58
	[ProtoMember(13, IsPacked = true)]
	public uint[] mode_weight; // 0x60
	[ProtoMember(14)]
	public bool is_quick_join_open; // 0x68
	[ProtoMember(15)]
	public bool in_group_quick_join; // 0x69
	[ProtoMember(16)]
	public uint all_mode_group_num; // 0x6C
	[ProtoMember(17, IsPacked = true)]
	public uint[] newbie_recruit_switch; // 0x70
	[ProtoMember(18, IsPacked = true)]
	public uint[] rookie_recruit_switch_level; // 0x78
	[ProtoMember(19)]
	public uint afk_judgment_time; // 0x80
	[ProtoMember(20)]
	public uint recruit_penalty_time; // 0x84
	[ProtoMember(21)]
	public uint recruit_violation_num; // 0x88
	[ProtoMember(22)]
	public uint recruit_violation_time; // 0x8C
	[ProtoMember(23)]
	public uint recruit_quick_change_cd; // 0x90
	[ProtoMember(24, IsPacked = true)]
	public uint[] channel_whitelist; // 0x98
	[ProtoMember(25)]
	public uint change_team_time; // 0xA0

	// Methods

	// RVA: 0x3DC0668 Offset: 0x3DC0668 VA: 0x3DC0668
	public void .ctor() { }

	// RVA: 0x3DC0670 Offset: 0x3DC0670 VA: 0x3DC0670 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
