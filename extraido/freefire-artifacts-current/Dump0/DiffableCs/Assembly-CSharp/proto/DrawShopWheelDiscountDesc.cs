// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopWheelDiscountDesc : IMessage // TypeDefIndex: 11081
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public EDrawShop.DiscountType discount_type; // 0x14
	[ProtoMember(3)]
	public long discount_start_time; // 0x18
	[ProtoMember(4)]
	public long discount_end_time; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] discount_price_one; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] discount_price_batch; // 0x30

	// Methods

	// RVA: 0x40B2EC0 Offset: 0x40B2EC0 VA: 0x40B2EC0
	public void .ctor() { }

	// RVA: 0x40B2EC8 Offset: 0x40B2EC8 VA: 0x40B2EC8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
