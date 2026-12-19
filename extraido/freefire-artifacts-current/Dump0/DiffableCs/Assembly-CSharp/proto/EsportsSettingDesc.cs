// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EsportsSettingDesc // TypeDefIndex: 11030
{

	// Fields
	[ProtoMember(1)]
	public long match_start_prepare_room_time; // 0x10
	[ProtoMember(2)]
	public long create_room_time; // 0x18
	[ProtoMember(3)]
	public long round_time; // 0x20
	[ProtoMember(4)]
	public uint max_round_num; // 0x28
	[ProtoMember(5)]
	public uint max_match_show_num; // 0x2C
	[ProtoMember(6)]
	public uint max_team_show_num; // 0x30
	[ProtoMember(7)]
	public uint min_start_team_num; // 0x34
	[ProtoMember(8)]
	public uint ban_player_num; // 0x38
	[ProtoMember(9)]
	public uint anti_hack_time; // 0x3C
	[ProtoMember(10)]
	public uint max_join_requests_num; // 0x40
	[ProtoMember(11)]
	public uint max_send_join_requests_num; // 0x44
	[ProtoMember(12)]
	public uint max_slogan_length; // 0x48
	[ProtoMember(13)]
	public uint no_show_punish_seconds; // 0x4C
	[ProtoMember(14)]
	public uint esports_history_show_num; // 0x50
	[ProtoMember(15)]
	public uint review_approval_deadline_seconds; // 0x54
	[ProtoMember(16)]
	public uint min_teams_per_room_solo; // 0x58
	[ProtoMember(17)]
	public uint max_teams_per_room_solo; // 0x5C
	[ProtoMember(18)]
	public uint min_teams_per_room_quad; // 0x60
	[ProtoMember(19)]
	public uint max_teams_per_room_quad; // 0x64
	[DefaultValue("")]
	[ProtoMember(20)]
	public string push_event_deep_link; // 0x68
	[ProtoMember(21)]
	public uint valid_kill_max; // 0x70
	[ProtoMember(22)]
	public uint daily_invite_num; // 0x74
	[ProtoMember(23)]
	public long checkin_duration; // 0x78
	[ProtoMember(24)]
	public uint private_esports_cost; // 0x80
	[ProtoMember(25)]
	public uint private_esports_create_level_limit; // 0x84
	[ProtoMember(26)]
	public uint private_esports_daily_create_limit; // 0x88
	[ProtoMember(27)]
	public uint mgr_web_esports_list_max_num; // 0x8C
	[ProtoMember(28)]
	public uint manual_award_timeout_seconds; // 0x90
	[ProtoMember(29)]
	public long settle_time; // 0x98
	[ProtoMember(30)]
	public long manual_esports_timeout_seconds; // 0xA0
	[ProtoMember(31)]
	public uint batch_remove_team_count_limit; // 0xA8
	[ProtoMember(32)]
	public uint solo_max_sign_up_team_num; // 0xAC
	[ProtoMember(33)]
	public uint quad_max_sign_up_team_num; // 0xB0
	[ProtoMember(34)]
	public uint max_share_manager_num; // 0xB4
	[ProtoMember(35)]
	public long auto_start_stage_interval; // 0xB8
	[ProtoMember(36)]
	public long auto_start_phase_interval; // 0xC0
	[ProtoMember(37)]
	public uint quad_max_participate_team_num; // 0xC8
	[ProtoMember(38)]
	public uint solo_advance_min_start_team_num; // 0xCC
	[ProtoMember(39)]
	public uint quad_advance_min_start_team_num; // 0xD0
	[ProtoMember(40)]
	public long create_limit_time; // 0xD8

	// Methods

	// RVA: 0x40B0438 Offset: 0x40B0438 VA: 0x40B0438
	public void .ctor() { }
}
