// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardStoreInfo // TypeDefIndex: 8984
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint pos; // 0x14
	[ProtoMember(3)]
	public EVipCard.GoodsType type; // 0x18
	[ProtoMember(4)]
	public EVipCard.GoodsPriceType price_type; // 0x1C
	[ProtoMember(5)]
	public uint price; // 0x20
	[ProtoMember(6)]
	public uint discount_price; // 0x24
	[ProtoMember(7)]
	public uint discount; // 0x28
	[ProtoMember(8)]
	public uint purchase_limit; // 0x2C
	[ProtoMember(9)]
	public List<AwardDesc> awards; // 0x30
	[ProtoMember(10)]
	public uint purchase_time; // 0x38

	// Methods

	// RVA: 0x3CA6D28 Offset: 0x3CA6D28 VA: 0x3CA6D28
	public void .ctor() { }
}
