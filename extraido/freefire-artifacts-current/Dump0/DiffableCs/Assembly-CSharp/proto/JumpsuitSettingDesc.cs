// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class JumpsuitSettingDesc // TypeDefIndex: 10740
{

	// Fields
	[ProtoMember(1)]
	public uint total_amount; // 0x10
	[ProtoMember(2)]
	public float first_level_speed; // 0x14
	[ProtoMember(3)]
	public uint max_storage; // 0x18
	[ProtoMember(4)]
	public uint token_id; // 0x1C
	[ProtoMember(5)]
	public uint amount_per_token; // 0x20
	[ProtoMember(6)]
	public uint token_per_help; // 0x24
	[ProtoMember(7)]
	public AwardDesc helper_reward; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string web_event_url; // 0x30
	[ProtoMember(9)]
	public uint web_event_start_time; // 0x38
	[ProtoMember(10)]
	public uint web_event_end_time; // 0x3C
	[ProtoMember(11)]
	[DefaultValue("")]
	public string share_web_page_url; // 0x40
	[ProtoMember(12)]
	public uint after_total_amount; // 0x48
	[ProtoMember(13)]
	public uint invite_go_pos; // 0x4C
	[ProtoMember(14)]
	public uint max_help_per_day; // 0x50
	[ProtoMember(15)]
	public uint warning_storage; // 0x54
	[DefaultValue("")]
	[ProtoMember(16)]
	public string invite_sub_go_pos; // 0x58
	[DefaultValue("")]
	[ProtoMember(17)]
	public string invite_chat_msg_bg; // 0x60
	[ProtoMember(18)]
	public uint show_process_vfx_amount; // 0x68
	[ProtoMember(19)]
	public float add_token_deliver_time; // 0x6C
	[ProtoMember(20)]
	public float add_token_deliver_speed; // 0x70

	// Methods

	// RVA: 0x3FC00C4 Offset: 0x3FC00C4 VA: 0x3FC00C4
	public void .ctor() { }
}
