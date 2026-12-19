// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EventSettingDesc : IMessage // TypeDefIndex: 10385
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string start_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ep_event_name; // 0x28
	[ProtoMember(5)]
	public uint ep_badge; // 0x30
	[ProtoMember(6)]
	public uint gold_limit_improved; // 0x34
	[ProtoMember(7)]
	public uint fp_challenge; // 0x38
	[ProtoMember(8)]
	public long start_timestamp; // 0x40
	[ProtoMember(9)]
	public long end_timestamp; // 0x48
	[ProtoMember(10)]
	public uint completion_per_round; // 0x50
	[ProtoMember(11)]
	public uint completion_per_day; // 0x54
	[DefaultValue("")]
	[ProtoMember(12)]
	public string lobby_icon; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string hdep_lobby_vfx; // 0x60
	[ProtoMember(15)]
	public uint interval2; // 0x68
	[ProtoMember(16)]
	public uint interact_exp; // 0x6C
	[ProtoMember(17)]
	public uint interact_receive; // 0x70
	[ProtoMember(18)]
	public uint interact_give; // 0x74
	[DefaultValue("")]
	[ProtoMember(19)]
	public string bp_icon; // 0x78
	[ProtoMember(20)]
	[DefaultValue("")]
	public string bp_cdn1; // 0x80
	[DefaultValue("")]
	[ProtoMember(21)]
	public string bp_cdn2; // 0x88
	[ProtoMember(22)]
	public uint max_shared_player_num; // 0x90
	[ProtoMember(23)]
	public uint task_refresh_num; // 0x94
	[ProtoMember(24)]
	[DefaultValue("")]
	public string fp_popover_lv; // 0x98
	[DefaultValue("")]
	[ProtoMember(25)]
	public string fp_popover_day; // 0xA0

	// Methods

	// RVA: 0x3EBEB78 Offset: 0x3EBEB78 VA: 0x3EBEB78
	public void .ctor() { }

	// RVA: 0x3EBEC6C Offset: 0x3EBEC6C VA: 0x3EBEC6C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
