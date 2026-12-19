// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FourSymbolsSettingDesc // TypeDefIndex: 10656
{

	// Fields
	[ProtoMember(1)]
	public bool assemble_switch; // 0x10
	[ProtoMember(2)]
	public bool store_switch; // 0x11
	[ProtoMember(3)]
	public bool sign_in_switch; // 0x12
	[ProtoMember(4)]
	public bool mission_switch; // 0x13
	[ProtoMember(5)]
	public bool mode_switch; // 0x14
	[ProtoMember(6)]
	public uint mode_show_time_start; // 0x18
	[ProtoMember(7)]
	public uint mode_time_start; // 0x1C
	[ProtoMember(8)]
	public uint mode_time_end; // 0x20
	[ProtoMember(9)]
	public uint mode_go_pos; // 0x24
	[ProtoMember(10)]
	public uint mode_sub_go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(11)]
	public string web_url; // 0x30
	[ProtoMember(12)]
	public uint web_event_start; // 0x38
	[ProtoMember(13)]
	public uint web_event_end; // 0x3C
	[ProtoMember(14)]
	public uint token_id; // 0x40
	[ProtoMember(15)]
	public uint rev1_start; // 0x44
	[ProtoMember(16)]
	public uint rev1_end; // 0x48
	[ProtoMember(17)]
	public uint rev1_go_pos; // 0x4C
	[ProtoMember(18)]
	public uint rev1_sub_go_pos; // 0x50
	[DefaultValue("")]
	[ProtoMember(19)]
	public string rev1_cdn; // 0x58
	[ProtoMember(20)]
	[DefaultValue("")]
	public string rev1_key; // 0x60
	[ProtoMember(21)]
	public uint rev2_start; // 0x68
	[ProtoMember(22)]
	public uint rev2_end; // 0x6C
	[ProtoMember(23)]
	public uint rev2_go_pos; // 0x70
	[ProtoMember(24)]
	public uint rev2_sub_go_pos; // 0x74
	[DefaultValue("")]
	[ProtoMember(25)]
	public string rev2_cdn; // 0x78
	[DefaultValue("")]
	[ProtoMember(26)]
	public string rev2_key; // 0x80
	[ProtoMember(27)]
	public uint four_symbols_chat_duration; // 0x88
	[ProtoMember(28)]
	public List<AwardDesc> chess_final_awards; // 0x90
	[ProtoMember(29)]
	public List<AwardDesc> sign_in_accumulate_awards; // 0x98
	[ProtoMember(30)]
	public uint cumulative_times; // 0xA0
	[ProtoMember(31)]
	[DefaultValue("")]
	public string final_node_title_key; // 0xA8
	[ProtoMember(32)]
	[DefaultValue("")]
	public string final_node_text_key; // 0xB0
	[DefaultValue("")]
	[ProtoMember(33)]
	public string web_cdn; // 0xB8

	// Methods

	// RVA: 0x3FBCFE8 Offset: 0x3FBCFE8 VA: 0x3FBCFE8
	public void .ctor() { }
}
