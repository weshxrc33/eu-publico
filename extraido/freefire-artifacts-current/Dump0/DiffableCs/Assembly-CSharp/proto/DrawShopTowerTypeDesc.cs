// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopTowerTypeDesc : IMessage // TypeDefIndex: 11084
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public bool lucky_hide; // 0x14
	[ProtoMember(3)]
	public long prime_start_time; // 0x18
	[ProtoMember(4)]
	public long start_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string chest_name; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string chest_rule; // 0x38
	[ProtoMember(8)]
	public bool drop_probability_switch; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public uint[] token_max; // 0x48
	[ProtoMember(10, IsPacked = true)]
	public uint[] token_min; // 0x50
	[ProtoMember(11)]
	public uint show_type; // 0x58
	[ProtoMember(12, IsPacked = true)]
	public uint[] chest_model_id; // 0x60
	[ProtoMember(13)]
	public uint once_price; // 0x68
	[ProtoMember(14)]
	public uint batch_price; // 0x6C
	[ProtoMember(15, IsPacked = true)]
	public uint[] exchange_item_id; // 0x70
	[ProtoMember(16)]
	public uint exchange_ratio; // 0x78
	[ProtoMember(17, IsPacked = true)]
	public uint[] exchange_item_id_2; // 0x80
	[ProtoMember(18)]
	public uint exchange_ratio_2; // 0x88
	[ProtoMember(19)]
	public bool free_switch; // 0x8C
	[ProtoMember(20)]
	public uint free_cd; // 0x90
	[ProtoMember(21)]
	public uint carousel_time; // 0x94
	[ProtoMember(22, IsPacked = true)]
	public uint[] token_diamonds; // 0x98
	[ProtoMember(23)]
	public uint coin_type; // 0xA0
	[ProtoMember(24)]
	public bool ban_free_spin; // 0xA4

	// Methods

	// RVA: 0x40B4014 Offset: 0x40B4014 VA: 0x40B4014
	public void .ctor() { }

	// RVA: 0x40B4088 Offset: 0x40B4088 VA: 0x40B4088 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
