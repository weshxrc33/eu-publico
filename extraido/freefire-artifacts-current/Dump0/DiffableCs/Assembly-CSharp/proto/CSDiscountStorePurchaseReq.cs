// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDiscountStorePurchaseReq // TypeDefIndex: 8370
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint cnt; // 0x18
	[ProtoMember(4)]
	public EInventory.CurrencyType currency_type; // 0x1C
	[ProtoMember(5)]
	public uint price; // 0x20
	[ProtoMember(6)]
	public uint voucher_id; // 0x24

	// Methods

	// RVA: 0x3C9691C Offset: 0x3C9691C VA: 0x3C9691C
	public void .ctor() { }
}
