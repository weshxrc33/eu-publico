// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AnnouncementDesc : IMessage // TypeDefIndex: 8180
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint order_in_this_language; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string title; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string image_url; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string fb_page_id; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string image_url_for_lobby; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string link_url; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string desc; // 0x48
	[ProtoMember(10)]
	public long start_time; // 0x50
	[ProtoMember(11)]
	public long end_time; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string region; // 0x60
	[ProtoMember(13)]
	public uint id; // 0x68
	[ProtoMember(14)]
	public bool use_embedded_browser; // 0x6C
	[ProtoMember(15)]
	public EAnnouncement.Platform platform; // 0x70
	[ProtoMember(16)]
	[DefaultValue("")]
	public string country_code; // 0x78
	[ProtoMember(17)]
	public EAnnouncement.AboutMax using_version; // 0x80
	[ProtoMember(18)]
	public EAnnouncement.PhoneQuality active_phone_quality; // 0x84
	[ProtoMember(19)]
	public uint gos_pos; // 0x88
	[DefaultValue("")]
	[ProtoMember(20)]
	public string sub_go_pos; // 0x90
	[ProtoMember(21)]
	[DefaultValue("")]
	public string id_last_num; // 0x98
	[ProtoMember(22)]
	public uint announcement_type; // 0xA0
	[DefaultValue("")]
	[ProtoMember(23)]
	public string table_title; // 0xA8
	[ProtoMember(24)]
	public bool show_goto; // 0xB0
	[ProtoMember(25)]
	[DefaultValue("")]
	public string release_version; // 0xB8
	[ProtoMember(27)]
	public uint group_id; // 0xC0

	// Methods

	// RVA: 0x3BA8CEC Offset: 0x3BA8CEC VA: 0x3BA8CEC
	public void .ctor() { }

	// RVA: 0x3BA8E10 Offset: 0x3BA8E10 VA: 0x3BA8E10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
