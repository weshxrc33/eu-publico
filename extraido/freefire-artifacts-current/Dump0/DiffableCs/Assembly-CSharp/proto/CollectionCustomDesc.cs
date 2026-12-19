// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionCustomDesc : IMessage // TypeDefIndex: 11090
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint bundle_id; // 0x14
	[ProtoMember(3)]
	public uint item_type; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] custom_types; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string custom_title_key; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string popup_cdn; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string button_cdn1; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string info_vfx; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public uint[] sort_ids; // 0x48
	[ProtoMember(10)]
	public uint color_id; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string prime_board_res_id; // 0x58
	[ProtoMember(12, IsPacked = true)]
	public uint[] default_sort_id; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string text_top_color; // 0x68
	[ProtoMember(14)]
	[DefaultValue("")]
	public string text_bottom_color; // 0x70
	[DefaultValue("")]
	[ProtoMember(15)]
	public string text_outline_color; // 0x78
	[DefaultValue("")]
	[ProtoMember(16)]
	public string message_select_color; // 0x80
	[DefaultValue("")]
	[ProtoMember(17)]
	public string message_default_color; // 0x88

	// Methods

	// RVA: 0x41B0740 Offset: 0x41B0740 VA: 0x41B0740
	public void .ctor() { }

	// RVA: 0x41B0834 Offset: 0x41B0834 VA: 0x41B0834 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
