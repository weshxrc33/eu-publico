// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoStoreDesc // TypeDefIndex: 10951
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public uint item_id; // 0x18
	[ProtoMember(4)]
	public uint award_num; // 0x1C
	[ProtoMember(5)]
	public long added_time; // 0x20
	[ProtoMember(6)]
	public long expire_time; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string name; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string desc; // 0x38
	[ProtoMember(9)]
	public List<HippoCostDesc> cost_price; // 0x40
	[ProtoMember(10)]
	public uint tag_type; // 0x48
	[ProtoMember(11)]
	public uint tag_value; // 0x4C
	[ProtoMember(12)]
	public uint limited_purchase_times; // 0x50
	[ProtoMember(13)]
	public bool is_new; // 0x54
	[DefaultValue("")]
	[ProtoMember(14)]
	public string type_override; // 0x58
	[ProtoMember(15)]
	public bool is_original_type_remain; // 0x60
	[ProtoMember(16)]
	public bool is_recommended; // 0x61
	[DefaultValue("")]
	[ProtoMember(17)]
	public string image_url; // 0x68
	[ProtoMember(18)]
	[DefaultValue("")]
	public string language; // 0x70
	[ProtoMember(19)]
	public bool is_vfx; // 0x78
	[ProtoMember(20)]
	[DefaultValue("")]
	public string real_image_url; // 0x80
	[ProtoMember(21)]
	public List<HippoCostDesc> discount_price; // 0x88
	[ProtoMember(22)]
	public long discount_start_time; // 0x90
	[ProtoMember(23)]
	public long discount_end_time; // 0x98
	[ProtoMember(24)]
	public uint go_pos_type; // 0xA0
	[ProtoMember(25)]
	public uint go_pos; // 0xA4
	[ProtoMember(26)]
	[DefaultValue("")]
	public string sub_go_pos; // 0xA8
	[ProtoMember(27)]
	public uint display_rare; // 0xB0
	[ProtoMember(28)]
	public bool can_free_buy; // 0xB4
	[ProtoMember(29)]
	public bool split_half; // 0xB5
	[ProtoMember(30)]
	public uint split_amount; // 0xB8

	// Methods

	// RVA: 0x40AD0A8 Offset: 0x40AD0A8 VA: 0x40AD0A8
	public void .ctor() { }
}
