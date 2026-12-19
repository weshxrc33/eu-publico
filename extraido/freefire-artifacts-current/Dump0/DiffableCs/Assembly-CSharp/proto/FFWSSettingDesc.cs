// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSSettingDesc // TypeDefIndex: 10621
{

	// Fields
	[ProtoMember(1)]
	public bool is_guessing_available; // 0x10
	[ProtoMember(2)]
	public uint guessing_activity_start_time; // 0x14
	[ProtoMember(3)]
	public uint guessing_deadline; // 0x18
	[ProtoMember(4)]
	public bool is_live_available; // 0x1C
	[ProtoMember(5)]
	public uint live_start_time; // 0x20
	[ProtoMember(6)]
	public uint live_end_time; // 0x24
	[ProtoMember(7)]
	[DefaultValue("")]
	public string live_url; // 0x28
	[ProtoMember(8)]
	public bool is_web_event_available; // 0x30
	[ProtoMember(9)]
	public uint web_event_start_time; // 0x34
	[ProtoMember(10)]
	public uint web_event_end_time; // 0x38
	[ProtoMember(11)]
	[DefaultValue("")]
	public string web_event_url; // 0x40
	[ProtoMember(12)]
	public uint world_progress_start_time; // 0x48
	[ProtoMember(13)]
	public bool is_checkin_available; // 0x4C
	[ProtoMember(14)]
	public uint extra_reward_box; // 0x50
	[ProtoMember(15)]
	public bool is_activity_task_available; // 0x54
	[ProtoMember(16)]
	public uint final_team_url_show_start_time; // 0x58
	[ProtoMember(17)]
	public uint final_team_url_show_end_time; // 0x5C
	[ProtoMember(18)]
	[DefaultValue("")]
	public string final_team_url; // 0x60
	[ProtoMember(19)]
	public uint champion_url_show_switch_time; // 0x68
	[ProtoMember(20)]
	[DefaultValue("")]
	public string champion_url; // 0x70
	[ProtoMember(21)]
	public uint guessing_activity_end_time; // 0x78
	[ProtoMember(22)]
	public uint token_id; // 0x7C
	[ProtoMember(23)]
	public uint process_max_value; // 0x80
	[ProtoMember(24)]
	public bool is_exchange_available; // 0x84
	[ProtoMember(25)]
	public bool is_peakday_available; // 0x85

	// Methods

	// RVA: 0x3FBB4E4 Offset: 0x3FBB4E4 VA: 0x3FBB4E4
	public void .ctor() { }
}
