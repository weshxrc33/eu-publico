// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UnlimitedDrowShopTowerDesc : IMessage // TypeDefIndex: 9996
{

	// Fields
	[ProtoMember(1)]
	public DrawShopTowerTypeDesc type_desc; // 0x10
	[ProtoMember(2)]
	public List<DrawShopTowerDiscountDesc> discount_descs; // 0x18
	[ProtoMember(3)]
	public List<ClientDrawShopTowerGoodsDesc> goods_descs; // 0x20
	[ProtoMember(4)]
	public List<DrawShopTowerRewardDesc> reward_desc; // 0x28
	[ProtoMember(5)]
	public DrawShopTowerChangeSkinDesc skin_desc; // 0x30

	// Methods

	// RVA: 0x3DB8770 Offset: 0x3DB8770 VA: 0x3DB8770
	public void .ctor() { }

	// RVA: 0x3DB88A4 Offset: 0x3DB88A4 VA: 0x3DB88A4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
