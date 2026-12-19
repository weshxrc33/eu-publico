// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPurchaseReq // TypeDefIndex: 7788
{

	// Fields
	[ProtoMember(1)]
	public uint store_item_id; // 0x10
	[ProtoMember(2)]
	public ulong trans_id; // 0x18
	[ProtoMember(3)]
	public uint cnt; // 0x20
	[ProtoMember(4)]
	public uint currency_type; // 0x24
	[ProtoMember(5)]
	public uint price; // 0x28
	[ProtoMember(6)]
	public uint voucher_id; // 0x2C
	[ProtoMember(7)]
	public EInventory.StorePromotionType promotion_type; // 0x30
	[ProtoMember(8)]
	public bool is_offer; // 0x34
	[ProtoMember(9)]
	public ulong room_id; // 0x38
	[ProtoMember(10)]
	public bool is_quick_purchase; // 0x40
	[ProtoMember(11)]
	public ulong group_id; // 0x48
	[ProtoMember(12)]
	public bool by_system; // 0x50
	[ProtoMember(13)]
	public bool workshop_vip_subs_enable; // 0x51
	[ProtoMember(14)]
	public EWorkshop.VIPType subscribe_vip_type; // 0x54
	[ProtoMember(15)]
	public ulong match_id; // 0x58
	[DefaultValue("")]
	[ProtoMember(16)]
	public string workshop_code; // 0x60

	// Methods

	// RVA: 0x3A9B990 Offset: 0x3A9B990 VA: 0x3A9B990
	public void .ctor() { }
}
