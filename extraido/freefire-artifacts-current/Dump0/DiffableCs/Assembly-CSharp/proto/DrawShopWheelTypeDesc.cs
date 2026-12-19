// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopWheelTypeDesc : IMessage // TypeDefIndex: 11078
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public bool lucky_inherit_switch; // 0x14
	[ProtoMember(3)]
	public uint lucky_inherit_share_id; // 0x18
	[ProtoMember(4)]
	public bool lucky_hide; // 0x1C
	[ProtoMember(5)]
	public long prime_start_time; // 0x20
	[ProtoMember(6)]
	public long start_time; // 0x28
	[ProtoMember(7)]
	public long end_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string chest_name; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string chest_rule; // 0x40
	[ProtoMember(10)]
	public uint second_level_count; // 0x48
	[ProtoMember(11)]
	public uint third_level_count; // 0x4C
	[ProtoMember(12)]
	public uint rare_item_min; // 0x50
	[ProtoMember(13)]
	public uint rare_item_max; // 0x54
	[ProtoMember(14)]
	public bool drop_probability_switch; // 0x58
	[ProtoMember(15)]
	public uint show_type; // 0x5C
	[ProtoMember(16, IsPacked = true)]
	public uint[] chest_model_id; // 0x60
	[ProtoMember(17)]
	public uint once_price; // 0x68
	[ProtoMember(18)]
	public uint batch_price; // 0x6C
	[ProtoMember(19, IsPacked = true)]
	public uint[] exchange_item_id; // 0x70
	[ProtoMember(20)]
	public uint exchange_ratio; // 0x78
	[ProtoMember(21, IsPacked = true)]
	public uint[] exchange_item_id_2; // 0x80
	[ProtoMember(22)]
	public uint exchange_ratio_2; // 0x88
	[ProtoMember(23)]
	public bool free_switch; // 0x8C
	[ProtoMember(24)]
	public uint free_cd; // 0x90
	[ProtoMember(25)]
	public uint carousel_time; // 0x94
	[ProtoMember(26)]
	public uint coin_type; // 0x98
	[ProtoMember(27)]
	public bool ban_free_spin; // 0x9C

	// Methods

	// RVA: 0x40B297C Offset: 0x40B297C VA: 0x40B297C
	public void .ctor() { }

	// RVA: 0x40B29F0 Offset: 0x40B29F0 VA: 0x40B29F0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
