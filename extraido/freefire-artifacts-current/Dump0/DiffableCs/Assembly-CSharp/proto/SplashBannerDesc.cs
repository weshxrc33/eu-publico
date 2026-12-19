// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SplashBannerDesc : IMessage // TypeDefIndex: 8181
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	public uint id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x28
	[ProtoMember(5)]
	public uint sort_id; // 0x30
	[ProtoMember(6)]
	public long start_time; // 0x38
	[ProtoMember(7)]
	public long end_time; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string image_url; // 0x48
	[ProtoMember(9)]
	public uint gos_pos; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string gos_url; // 0x58
	[ProtoMember(11)]
	public bool use_embedded_browser; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string sub_go_pos; // 0x68
	[DefaultValue("")]
	[ProtoMember(13)]
	public string video_url; // 0x70
	[ProtoMember(14)]
	[DefaultValue("")]
	public string bg_img_url; // 0x78
	[ProtoMember(15)]
	public uint type; // 0x80
	[ProtoMember(16)]
	public EAnnouncement.Platform platform; // 0x84
	[ProtoMember(17)]
	public uint weight; // 0x88
	[DefaultValue("")]
	[ProtoMember(18)]
	public string country_code; // 0x90
	[ProtoMember(19)]
	public EAnnouncement.AboutMax using_version; // 0x98
	[ProtoMember(20)]
	public EAnnouncement.PhoneQuality active_phone_quality; // 0x9C
	[ProtoMember(21)]
	[DefaultValue("")]
	public string id_last_num; // 0xA0
	[ProtoMember(22)]
	public uint dynamic_item_id; // 0xA8
	[ProtoMember(23)]
	public float dynamic_size; // 0xAC
	[ProtoMember(24)]
	public float dynamic_scale; // 0xB0
	[DefaultValue("")]
	[ProtoMember(25)]
	public string dynamic_img_url; // 0xB8
	[ProtoMember(26, IsPacked = true)]
	public uint[] activity_ids; // 0xC0
	[ProtoMember(27)]
	public bool show_redirect_btn; // 0xC8
	[ProtoMember(28)]
	[DefaultValue("")]
	public string release_version; // 0xD0
	[ProtoMember(29)]
	public bool is_for_koc; // 0xD8
	[ProtoMember(30)]
	public uint group_id; // 0xDC
	[ProtoMember(31)]
	public uint wish_item_id; // 0xE0
	[ProtoMember(32)]
	public uint popup_times; // 0xE4
	[ProtoMember(33)]
	public uint prime_sort_id; // 0xE8
	[ProtoMember(34)]
	public bool outline_color; // 0xEC

	// Methods

	// RVA: 0x3BA910C Offset: 0x3BA910C VA: 0x3BA910C
	public void .ctor() { }

	// RVA: 0x3BA9220 Offset: 0x3BA9220 VA: 0x3BA9220 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
