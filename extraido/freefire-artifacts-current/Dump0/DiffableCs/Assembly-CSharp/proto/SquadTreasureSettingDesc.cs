// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SquadTreasureSettingDesc : IMessage // TypeDefIndex: 11007
{

	// Fields
	[ProtoMember(1)]
	public uint squad_treasure_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[ProtoMember(4)]
	public uint squad_number; // 0x28
	[ProtoMember(5)]
	public uint unlock_number; // 0x2C
	[ProtoMember(6)]
	public uint unlock_time; // 0x30
	[ProtoMember(7)]
	public uint squad_default_state; // 0x34
	[ProtoMember(8)]
	public long start_timestamp; // 0x38
	[ProtoMember(9)]
	public long end_timestamp; // 0x40
	[ProtoMember(10)]
	public uint invitations_limit; // 0x48
	[ProtoMember(11)]
	public uint friend_team_recommend; // 0x4C
	[ProtoMember(12)]
	public uint clan_team_recommend; // 0x50
	[ProtoMember(13)]
	public uint public_team_recommend; // 0x54
	[DefaultValue("")]
	[ProtoMember(14)]
	public string lobby_ui_fx; // 0x58
	[ProtoMember(16, IsPacked = true)]
	public uint[] unlock_deadlines; // 0x60
	[ProtoMember(17)]
	public uint remind_time; // 0x68
	[ProtoMember(18)]
	public uint bubble_time; // 0x6C
	[DefaultValue("")]
	[ProtoMember(19)]
	public string background_ui_fx; // 0x70
	[DefaultValue("")]
	[ProtoMember(20)]
	public string grand_prize_ui_fx; // 0x78
	[ProtoMember(21)]
	public uint customize_type; // 0x80
	[ProtoMember(22)]
	public uint group_photo_id; // 0x84
	[ProtoMember(23)]
	public uint free_team_create_count; // 0x88
	[ProtoMember(24)]
	public uint team_create_cd; // 0x8C
	[ProtoMember(25)]
	public uint completed_teams_per_page; // 0x90
	[ProtoMember(26)]
	public uint friend_team_retry_max; // 0x94
	[ProtoMember(27)]
	public uint public_team_retry_max; // 0x98
	[ProtoMember(28)]
	public bool is_old_branch; // 0x9C

	// Methods

	// RVA: 0x40AF3D0 Offset: 0x40AF3D0 VA: 0x40AF3D0
	public void .ctor() { }

	// RVA: 0x40AF474 Offset: 0x40AF474 VA: 0x40AF474 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
