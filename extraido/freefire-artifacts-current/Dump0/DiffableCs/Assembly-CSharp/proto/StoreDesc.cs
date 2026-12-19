// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StoreDesc : IMessage // TypeDefIndex: 10234
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public uint item_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string added_time; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string expire_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string name; // 0x30
	[ProtoMember(8)]
	public uint coins_price; // 0x38
	[ProtoMember(9)]
	public uint gems_price; // 0x3C
	[ProtoMember(10)]
	public EInventory.StoreTag tag_type; // 0x40
	[ProtoMember(11)]
	public uint tag_value; // 0x44
	[ProtoMember(12)]
	public uint limited_purchase_times; // 0x48
	[ProtoMember(13)]
	public uint purchase_times; // 0x4C
	[DefaultValue("")]
	[ProtoMember(15)]
	public string type_override; // 0x50
	[ProtoMember(16)]
	public bool is_original_type_remain; // 0x58
	[ProtoMember(17)]
	public bool is_recommended; // 0x59
	[ProtoMember(18)]
	[DefaultValue("")]
	public string image_url; // 0x60
	[ProtoMember(19)]
	[DefaultValue("")]
	public string language; // 0x68
	[ProtoMember(20)]
	public bool is_vfx; // 0x70
	[ProtoMember(21)]
	[DefaultValue("")]
	public string real_image_url; // 0x78
	[ProtoMember(23)]
	public uint discount_price; // 0x80
	[ProtoMember(24)]
	public long discount_start_time; // 0x88
	[ProtoMember(25)]
	public long discount_end_time; // 0x90
	[ProtoMember(26)]
	public uint award_time; // 0x98
	[ProtoMember(28)]
	public long expire_timestamp; // 0xA0
	[ProtoMember(29)]
	public uint go_pos_type; // 0xA8
	[ProtoMember(30)]
	public uint go_pos; // 0xAC
	[ProtoMember(32)]
	public uint award_num; // 0xB0
	[ProtoMember(33)]
	public uint display_rare; // 0xB4
	[ProtoMember(34)]
	public bool is_shadow; // 0xB8
	[ProtoMember(35)]
	public uint pre_item; // 0xBC

	// Methods

	// RVA: 0x3DBC664 Offset: 0x3DBC664 VA: 0x3DBC664
	public void .ctor() { }

	// RVA: 0x3DBC728 Offset: 0x3DBC728 VA: 0x3DBC728 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
