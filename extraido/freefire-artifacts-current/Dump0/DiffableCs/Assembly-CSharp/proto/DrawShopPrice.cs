// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopPrice // TypeDefIndex: 9987
{

	// Fields
	[ProtoMember(1)]
	public EDrawShop.PurChaseType purchase_type; // 0x10
	[ProtoMember(2)]
	public uint gems; // 0x14
	[ProtoMember(3)]
	public List<ExchangeItemNum> items; // 0x18
	[ProtoMember(4)]
	public uint coins; // 0x20
	[ProtoMember(5)]
	public uint prime_gems; // 0x24

	// Methods

	// RVA: 0x3DB8440 Offset: 0x3DB8440 VA: 0x3DB8440
	public void .ctor() { }
}
