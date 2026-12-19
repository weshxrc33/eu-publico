// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupCDNSettingDesc : IMessage // TypeDefIndex: 10652
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public bool is_animation_open; // 0x18
	[ProtoMember(5)]
	[DefaultValue("")]
	public string preview_resource; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string lobby_resource; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string homepage_resource; // 0x30
	[ProtoMember(8)]
	public bool is_notice_open; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string notice_cdn1; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string notice_cdn2; // 0x48
	[DefaultValue("")]
	[ProtoMember(11)]
	public string notice_cdn3; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string notice_cdn4; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string notice_cdn5; // 0x60
	[ProtoMember(14)]
	public uint go_pos1; // 0x68
	[ProtoMember(15)]
	public uint sub_pos1; // 0x6C
	[ProtoMember(16)]
	public uint go_pos2; // 0x70
	[ProtoMember(17)]
	public uint sub_pos2; // 0x74
	[ProtoMember(18)]
	public uint go_pos3; // 0x78
	[ProtoMember(19)]
	public uint sub_pos3; // 0x7C
	[ProtoMember(20)]
	public uint go_pos4; // 0x80
	[ProtoMember(21)]
	public uint sub_pos4; // 0x84
	[ProtoMember(23)]
	public uint go_pos5; // 0x88
	[ProtoMember(24)]
	public uint sub_pos5; // 0x8C
	[DefaultValue("")]
	[ProtoMember(25)]
	public string reward_resource; // 0x90
	[ProtoMember(26)]
	public bool full_screen_preheat_display; // 0x98
	[ProtoMember(27)]
	[DefaultValue("")]
	public string full_screen_preheat_resource; // 0xA0
	[ProtoMember(28)]
	[DefaultValue("")]
	public string login_animation_resource; // 0xA8
	[ProtoMember(29)]
	[DefaultValue("")]
	public string language; // 0xB0
	[DefaultValue("")]
	[ProtoMember(30)]
	public string lobby_icon_resource; // 0xB8

	// Methods

	// RVA: 0x3FBC520 Offset: 0x3FBC520 VA: 0x3FBC520
	public void .ctor() { }

	// RVA: 0x3FBC644 Offset: 0x3FBC644 VA: 0x3FBC644 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
