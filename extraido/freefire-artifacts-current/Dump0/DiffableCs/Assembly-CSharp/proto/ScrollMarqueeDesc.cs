// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ScrollMarqueeDesc // TypeDefIndex: 8182
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint order_in_this_language; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string content; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string region; // 0x38
	[ProtoMember(7)]
	public uint gos_pos; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string gos_url; // 0x48
	[ProtoMember(9)]
	public bool use_embedded_browser; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string sub_go_pos; // 0x58
	[ProtoMember(11)]
	public EAnnouncement.Platform platform; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string country_code; // 0x68
	[ProtoMember(13)]
	public EAnnouncement.AboutMax using_version; // 0x70
	[ProtoMember(14)]
	public EAnnouncement.PhoneQuality active_phone_quality; // 0x74
	[ProtoMember(15)]
	public uint id; // 0x78
	[ProtoMember(16)]
	[DefaultValue("")]
	public string release_version; // 0x80

	// Methods

	// RVA: 0x3BA962C Offset: 0x3BA962C VA: 0x3BA962C
	public void .ctor() { }
}
