// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventGameplayTipsSettingDesc : IMessage // TypeDefIndex: 11141
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	public uint tab_template_type; // 0x14
	[ProtoMember(3)]
	public uint tab_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string tab_key; // 0x20
	[ProtoMember(5)]
	public uint sub_tab_id; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_tab_key; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sub_tab_slogan; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sub_tab_context; // 0x40
	[ProtoMember(9)]
	public uint tab_cdn_id; // 0x48
	[ProtoMember(10)]
	public uint list_preview_cdn; // 0x4C
	[ProtoMember(11)]
	[DefaultValue("")]
	public string sub_tab_video_link; // 0x50
	[ProtoMember(12)]
	public uint go_pos; // 0x58
	[ProtoMember(13)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string backup_sub_go_pos; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string tag1_key; // 0x70
	[ProtoMember(17)]
	[DefaultValue("")]
	public string tag2_key; // 0x78
	[ProtoMember(19)]
	[DefaultValue("")]
	public string tag3_key; // 0x80
	[ProtoMember(21)]
	[DefaultValue("")]
	public string list_preview_key; // 0x88
	[ProtoMember(22)]
	[DefaultValue("")]
	public string tag4_key; // 0x90
	[DefaultValue("")]
	[ProtoMember(24)]
	public string tab_list_icon; // 0x98
	[ProtoMember(25)]
	[DefaultValue("")]
	public string tag1_bg_color; // 0xA0
	[DefaultValue("")]
	[ProtoMember(26)]
	public string tag2_bg_color; // 0xA8
	[DefaultValue("")]
	[ProtoMember(27)]
	public string tag3_bg_color; // 0xB0
	[DefaultValue("")]
	[ProtoMember(28)]
	public string tag4_bg_color; // 0xB8

	// Methods

	// RVA: 0x41B2F64 Offset: 0x41B2F64 VA: 0x41B2F64
	public void .ctor() { }

	// RVA: 0x41B30C8 Offset: 0x41B30C8 VA: 0x41B30C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
