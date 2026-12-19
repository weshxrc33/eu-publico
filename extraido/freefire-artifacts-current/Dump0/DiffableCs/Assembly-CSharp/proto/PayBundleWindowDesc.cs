// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PayBundleWindowDesc // TypeDefIndex: 10434
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint index_id; // 0x14
	[ProtoMember(3)]
	public uint price_item_id; // 0x18
	[ProtoMember(4)]
	public float price; // 0x1C
	[ProtoMember(5)]
	public uint discount_price_rebate_id; // 0x20
	[ProtoMember(6)]
	public uint discount_price_item_id; // 0x24
	[ProtoMember(7)]
	public float discount_price; // 0x28
	[ProtoMember(8)]
	public uint rebate_percentage; // 0x2C
	[ProtoMember(9)]
	public uint limited_purchase; // 0x30
	[ProtoMember(10)]
	public uint purchase_times; // 0x34
	[ProtoMember(11)]
	public List<AwardDesc> awards; // 0x38
	[ProtoMember(12)]
	public EStore.RebateCardBillStatus status; // 0x40
	[ProtoMember(13)]
	public uint diamond_price; // 0x44
	[ProtoMember(14)]
	public uint diamond_discount_price; // 0x48
	[ProtoMember(15)]
	public uint start_timestamp; // 0x4C
	[ProtoMember(16)]
	public uint end_timestamp; // 0x50
	[ProtoMember(18)]
	public uint tag; // 0x54
	[DefaultValue("")]
	[ProtoMember(19)]
	public string bundle_name; // 0x58
	[DefaultValue("")]
	[ProtoMember(21)]
	public string cdn; // 0x60
	[ProtoMember(22)]
	public uint rebate_card_end_timestamp; // 0x68
	[ProtoMember(23)]
	public EStore.PbwActivityType activity_type; // 0x6C

	// Methods

	// RVA: 0x3EC4EB4 Offset: 0x3EC4EB4 VA: 0x3EC4EB4
	public void .ctor() { }
}
