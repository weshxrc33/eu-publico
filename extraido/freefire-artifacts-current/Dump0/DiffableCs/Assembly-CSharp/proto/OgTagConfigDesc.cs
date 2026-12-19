// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OgTagConfigDesc : IMessage // TypeDefIndex: 10929
{

	// Fields
	[ProtoMember(1)]
	public uint num_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string end_time; // 0x20
	[ProtoMember(7)]
	public long start_timestamp; // 0x28
	[ProtoMember(8)]
	public long end_timestamp; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string tag_res; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string tag_banner_res; // 0x40
	[DefaultValue("")]
	[ProtoMember(11)]
	public string full_screen_res; // 0x48
	[DefaultValue("")]
	[ProtoMember(12)]
	public string full_screen_cdn; // 0x50
	[ProtoMember(13)]
	[DefaultValue("")]
	public string congrat_cdn; // 0x58
	[DefaultValue("")]
	[ProtoMember(14)]
	public string full_screen_banner; // 0x60
	[ProtoMember(15)]
	public OgTagType tag_type; // 0x68
	[ProtoMember(16)]
	[DefaultValue("")]
	public string tag_bg_cdn; // 0x70
	[ProtoMember(18)]
	[DefaultValue("")]
	public string fallback_num_color; // 0x78
	[DefaultValue("")]
	[ProtoMember(19)]
	public string fallback_num_outline_color; // 0x80
	[DefaultValue("")]
	[ProtoMember(20)]
	public string congrat_bg_vfx; // 0x88
	[DefaultValue("")]
	[ProtoMember(21)]
	public string fallback_icon_cdn; // 0x90
	[ProtoMember(22)]
	[DefaultValue("")]
	public string fallback_number_cdn; // 0x98

	// Methods

	// RVA: 0x40ABEF0 Offset: 0x40ABEF0 VA: 0x40ABEF0
	public void .ctor() { }

	// RVA: 0x40AC024 Offset: 0x40AC024 VA: 0x40AC024 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
