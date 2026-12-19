// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientDrawShopLimitedPoolGoodsDesc : IMessage // TypeDefIndex: 11076
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint pool_item_id; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType reward_item_type; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[ProtoMember(5)]
	public uint item_num; // 0x20
	[ProtoMember(6)]
	public uint item_duration; // 0x24
	[ProtoMember(7)]
	public EDrawShop.RareType rare_item; // 0x28
	[ProtoMember(8)]
	public uint owned_change_item_type; // 0x2C
	[ProtoMember(9)]
	public uint owned_change_item_id; // 0x30
	[ProtoMember(10)]
	public uint owned_change_item_num; // 0x34

	// Methods

	// RVA: 0x40B2258 Offset: 0x40B2258 VA: 0x40B2258
	public void .ctor() { }

	// RVA: 0x40B2260 Offset: 0x40B2260 VA: 0x40B2260 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
