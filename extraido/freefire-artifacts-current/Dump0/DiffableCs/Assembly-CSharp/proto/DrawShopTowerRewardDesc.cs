// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopTowerRewardDesc : IMessage // TypeDefIndex: 11088
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint cdt_value; // 0x14
	[ProtoMember(3)]
	public uint rare_reward; // 0x18
	[ProtoMember(4)]
	public EInventory.AwardType award_type; // 0x1C
	[ProtoMember(5)]
	public uint award_id; // 0x20
	[ProtoMember(6)]
	public uint award_num; // 0x24
	[ProtoMember(7)]
	public uint award_time; // 0x28
	[ProtoMember(8)]
	public EInventory.AwardType repeat_change_item_type; // 0x2C
	[ProtoMember(9)]
	public uint repeat_change_item_id; // 0x30
	[ProtoMember(10)]
	public uint repeat_change_item_num; // 0x34

	// Methods

	// RVA: 0x40B472C Offset: 0x40B472C VA: 0x40B472C
	public void .ctor() { }

	// RVA: 0x40B4734 Offset: 0x40B4734 VA: 0x40B4734 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
