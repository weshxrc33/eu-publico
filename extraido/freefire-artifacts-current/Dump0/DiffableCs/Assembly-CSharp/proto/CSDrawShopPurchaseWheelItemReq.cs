// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawShopPurchaseWheelItemReq // TypeDefIndex: 9986
{

	// Fields
	[ProtoMember(1)]
	public uint shop_id; // 0x10
	[ProtoMember(2)]
	public bool batch_purchase; // 0x14
	[ProtoMember(3)]
	public uint single_purchase_item_index; // 0x18
	[ProtoMember(4)]
	public DrawShopPrice price; // 0x20

	// Methods

	// RVA: 0x3DB8438 Offset: 0x3DB8438 VA: 0x3DB8438
	public void .ctor() { }
}
