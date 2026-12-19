// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopLimitedPoolSettingDesc : IMessage // TypeDefIndex: 11074
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public long prime_start_time; // 0x18
	[ProtoMember(3)]
	public long start_time; // 0x20
	[ProtoMember(4)]
	public long end_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string limited_pool_name; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string limited_pool_rule; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public uint[] show_type; // 0x40
	[ProtoMember(8)]
	public uint display_model_id; // 0x48
	[ProtoMember(9)]
	public uint currency_type; // 0x4C
	[ProtoMember(10, IsPacked = true)]
	public uint[] every_turn_goods_price; // 0x50
	[ProtoMember(11)]
	public long discount_start_time; // 0x58
	[ProtoMember(12)]
	public long discount_end_time; // 0x60
	[ProtoMember(13, IsPacked = true)]
	public uint[] every_turn_discount; // 0x68
	[ProtoMember(14)]
	public bool if_probability_show; // 0x70
	[ProtoMember(15)]
	public bool allow_free_price; // 0x71
	[ProtoMember(16)]
	public bool ban_free_spin; // 0x72

	// Methods

	// RVA: 0x40B1F68 Offset: 0x40B1F68 VA: 0x40B1F68
	public void .ctor() { }

	// RVA: 0x40B1FDC Offset: 0x40B1FDC VA: 0x40B1FDC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
