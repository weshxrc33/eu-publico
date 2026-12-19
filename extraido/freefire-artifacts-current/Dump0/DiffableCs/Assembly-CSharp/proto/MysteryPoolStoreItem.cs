// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MysteryPoolStoreItem // TypeDefIndex: 8378
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint mystery_shop_pool_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[ProtoMember(5)]
	public uint award_time; // 0x20
	[ProtoMember(6)]
	public uint gems_price; // 0x24
	[ProtoMember(7)]
	public uint limited_purchase_times; // 0x28
	[DefaultValue("")]
	[ProtoMember(8)]
	public string reward_cdn; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string share_cdn; // 0x38
	[ProtoMember(10)]
	public uint purchased_cnt; // 0x40
	[ProtoMember(11)]
	public uint discount_price; // 0x44

	// Methods

	// RVA: 0x3C975B4 Offset: 0x3C975B4 VA: 0x3C975B4
	public void .ctor() { }
}
