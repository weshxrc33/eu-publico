// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSOfferPurchaseReq // TypeDefIndex: 7790
{

	// Fields
	[ProtoMember(1)]
	public uint offer_id; // 0x10
	[ProtoMember(2)]
	public uint offer_goods_id; // 0x14
	[ProtoMember(3)]
	public uint cnt; // 0x18
	[ProtoMember(4)]
	public ulong trans_id; // 0x20
	[ProtoMember(5)]
	public uint price; // 0x28

	// Methods

	// RVA: 0x3A9B9FC Offset: 0x3A9B9FC VA: 0x3A9B9FC
	public void .ctor() { }
}
