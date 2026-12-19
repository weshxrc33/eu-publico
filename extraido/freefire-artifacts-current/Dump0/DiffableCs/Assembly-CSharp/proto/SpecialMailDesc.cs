// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpecialMailDesc : IMessage // TypeDefIndex: 11159
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[ProtoMember(4)]
	public uint tab_id; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string tab_name; // 0x30
	[ProtoMember(6)]
	public uint tab_sort_id; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string title; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sender_name; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string sender_avatar_url; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string icon_url; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string header_bg_url; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string content_bg_url; // 0x68
	[DefaultValue("")]
	[ProtoMember(13)]
	public string content_image_url; // 0x70
	[DefaultValue("")]
	[ProtoMember(14)]
	public string android_store_url; // 0x78
	[ProtoMember(15)]
	[DefaultValue("")]
	public string ios_store_url; // 0x80
	[DefaultValue("")]
	[ProtoMember(16)]
	public string tab_bg_url; // 0x88
	[DefaultValue("")]
	[ProtoMember(17)]
	public string tab_icon_url; // 0x90
	[DefaultValue("")]
	[ProtoMember(18)]
	public string header_bg_unselected_url; // 0x98

	// Methods

	// RVA: 0x41B3D68 Offset: 0x41B3D68 VA: 0x41B3D68
	public void .ctor() { }

	// RVA: 0x41B3E8C Offset: 0x41B3E8C VA: 0x41B3E8C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
