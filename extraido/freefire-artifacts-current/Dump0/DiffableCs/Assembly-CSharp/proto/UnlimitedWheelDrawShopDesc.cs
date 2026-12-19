// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UnlimitedWheelDrawShopDesc : IMessage // TypeDefIndex: 9982
{

	// Fields
	[ProtoMember(1)]
	public DrawShopWheelTypeDesc wheel_type_desc; // 0x10
	[ProtoMember(2)]
	public List<ClientDrawShopWheelGoodsDesc> goods_descs; // 0x18
	[ProtoMember(3)]
	public List<DrawShopWheelDiscountDesc> discount_descs; // 0x20
	[ProtoMember(4)]
	public DrawShopWheelChangeSkinDesc change_skin_desc; // 0x28
	[ProtoMember(5)]
	public List<DrawShopWheelExchangeDesc> exchange_descs; // 0x30

	// Methods

	// RVA: 0x3DB7B1C Offset: 0x3DB7B1C VA: 0x3DB7B1C
	public void .ctor() { }

	// RVA: 0x3DB7C50 Offset: 0x3DB7C50 VA: 0x3DB7C50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
