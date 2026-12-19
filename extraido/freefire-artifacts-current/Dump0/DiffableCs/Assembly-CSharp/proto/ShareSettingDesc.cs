// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ShareSettingDesc : IMessage // TypeDefIndex: 10748
{

	// Fields
	[ProtoMember(1)]
	public uint share_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string share_link_fb; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string share_link_vk; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string share_link_line; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string share_title_key; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string share_content_key; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string share_caption_key; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string sys_text_key_ios; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string sys_text_key_android; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string share_picture_url; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string share_link_whatsapp; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string share_link_instgram; // 0x68
	[ProtoMember(13)]
	public bool is_show_frame_sticker; // 0x70
	[ProtoMember(14)]
	public bool is_show_qr_code; // 0x71
	[ProtoMember(15)]
	public uint qr_code_type; // 0x74
	public uint share_title; // 0x78
	public uint custom_event_id; // 0x7C

	// Methods

	// RVA: 0x3FC0768 Offset: 0x3FC0768 VA: 0x3FC0768
	public void .ctor() { }

	// RVA: 0x3FC0874 Offset: 0x3FC0874 VA: 0x3FC0874
	private void OnConstructor() { }

	// RVA: 0x3FC087C Offset: 0x3FC087C VA: 0x3FC087C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
