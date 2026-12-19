// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendGiftReq // TypeDefIndex: 8323
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] receiver_account_ids; // 0x10
	[ProtoMember(2)]
	public EGiftStore_BuddyType buddy_type; // 0x18
	[ProtoMember(3)]
	public uint commodity_id; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string message_content; // 0x20
	[ProtoMember(5)]
	public EInventory.CurrencyType currency_type; // 0x28
	[ProtoMember(6)]
	public ulong clan_id; // 0x30
	[ProtoMember(7)]
	public uint commodity_cnt; // 0x38
	[ProtoMember(8)]
	public uint voucher_id; // 0x3C
	[ProtoMember(9)]
	public uint source; // 0x40
	[ProtoMember(10)]
	public uint friend_intimacy_add; // 0x44
	[ProtoMember(11)]
	public uint unit_price; // 0x48
	[ProtoMember(12)]
	public bool is_wishlist; // 0x4C
	[ProtoMember(13)]
	public bool has_wishlist; // 0x4D
	[ProtoMember(14)]
	public uint cur_intimacy; // 0x50

	// Methods

	// RVA: 0x3C945F0 Offset: 0x3C945F0 VA: 0x3C945F0
	public void .ctor() { }
}
