// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawShopPurchaseLimitedPoolItemReq // TypeDefIndex: 10008
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint selected_pool_item_id; // 0x14
	[ProtoMember(3)]
	public EDrawShop.LimitedPoolOperationType operation_type; // 0x18
	[ProtoMember(4)]
	public DrawShopLimitedPoolPrice price; // 0x20

	// Methods

	// RVA: 0x3DB9208 Offset: 0x3DB9208 VA: 0x3DB9208
	public void .ctor() { }
}
