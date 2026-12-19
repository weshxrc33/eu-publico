// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopTowerGoodsDesc // TypeDefIndex: 11086
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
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
	public uint fourth_level_probability; // 0x3C
	[ProtoMember(14)]
	public uint repeat_change_item_id; // 0x40
	[ProtoMember(15)]
	public uint repeat_change_item_num; // 0x44
	[ProtoMember(16)]
	public uint repeat_change_item_id_2; // 0x48
	[ProtoMember(17)]
	public uint repeat_change_item_num_2; // 0x4C
	[ProtoMember(18)]
	public bool token_flag; // 0x50

	// Methods

	// RVA: 0x40B4598 Offset: 0x40B4598 VA: 0x40B4598
	public void .ctor() { }
}
