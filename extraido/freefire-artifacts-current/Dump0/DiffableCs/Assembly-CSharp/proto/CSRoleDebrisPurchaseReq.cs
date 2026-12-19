// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRoleDebrisPurchaseReq // TypeDefIndex: 7823
{

	// Fields
	[ProtoMember(1)]
	public uint debris_id; // 0x10
	[ProtoMember(2)]
	public uint purchase_count; // 0x14
	[ProtoMember(3)]
	public uint cnt; // 0x18
	[ProtoMember(4)]
	public EInventory.CurrencyType currency_type; // 0x1C
	[ProtoMember(5)]
	public uint price; // 0x20
	[ProtoMember(6)]
	public uint voucher_id; // 0x24

	// Methods

	// RVA: 0x3B9B1F0 Offset: 0x3B9B1F0 VA: 0x3B9B1F0
	public void .ctor() { }
}
