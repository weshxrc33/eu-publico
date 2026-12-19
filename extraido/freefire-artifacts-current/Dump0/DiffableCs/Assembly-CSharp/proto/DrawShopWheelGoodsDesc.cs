// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopWheelGoodsDesc // TypeDefIndex: 11079
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint goods_id; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType reward_item_type; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[ProtoMember(5)]
	public uint item_num; // 0x20
	[ProtoMember(6)]
	public uint item_duration; // 0x24
	[ProtoMember(7)]
	public bool rare_item; // 0x28
	[ProtoMember(8)]
	public bool is_remove; // 0x29
	[ProtoMember(9)]
	public uint drop_limit; // 0x2C
	[ProtoMember(10)]
	public uint base_probability; // 0x30
	[ProtoMember(11)]
	public uint second_level_probability; // 0x34
	[ProtoMember(12)]
	public uint third_level_probability; // 0x38
	[ProtoMember(13)]
	public uint repeat_change_item_id; // 0x3C
	[ProtoMember(14)]
	public uint repeat_change_item_num; // 0x40
	[ProtoMember(15)]
	public uint repeat_change_item_id_2; // 0x44
	[ProtoMember(16)]
	public uint repeat_change_item_num_2; // 0x48

	// Methods

	// RVA: 0x40B2D40 Offset: 0x40B2D40 VA: 0x40B2D40
	public void .ctor() { }
}
