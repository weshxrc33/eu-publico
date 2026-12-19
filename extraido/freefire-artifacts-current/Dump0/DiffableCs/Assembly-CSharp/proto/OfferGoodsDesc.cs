// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OfferGoodsDesc // TypeDefIndex: 10247
{

	// Fields
	[ProtoMember(1)]
	public uint offer_id; // 0x10
	[ProtoMember(2)]
	public uint offer_goods_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string award_name; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x20
	[ProtoMember(5)]
	public uint award_num; // 0x24
	[ProtoMember(6)]
	public uint award_time; // 0x28
	[ProtoMember(7)]
	public uint item_price; // 0x2C
	[ProtoMember(8)]
	public uint discount_price; // 0x30
	[ProtoMember(9)]
	public uint is_force; // 0x34
	[ProtoMember(10)]
	public uint is_replenish; // 0x38

	// Methods

	// RVA: 0x3DBD3D8 Offset: 0x3DBD3D8 VA: 0x3DBD3D8
	public void .ctor() { }
}
