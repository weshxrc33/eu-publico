// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPurchaseWorkshopProductRes // TypeDefIndex: 8961
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string product_id; // 0x10
	[ProtoMember(2)]
	public uint account_purchase_times; // 0x18
	[ProtoMember(3)]
	public int tokens_delta; // 0x1C
	[ProtoMember(4)]
	public int tokens_balance; // 0x20
	[ProtoMember(5)]
	public WorkshopItem add_item; // 0x28
	[ProtoMember(6)]
	public ulong trans_id; // 0x30
	[ProtoMember(7)]
	public ulong ref_order_id; // 0x38

	// Methods

	// RVA: 0x3CA60A0 Offset: 0x3CA60A0 VA: 0x3CA60A0
	public void .ctor() { }
}
