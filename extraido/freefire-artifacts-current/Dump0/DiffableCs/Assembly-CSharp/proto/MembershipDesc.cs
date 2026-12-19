// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MembershipDesc // TypeDefIndex: 10729
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint rebate_id; // 0x14
	[ProtoMember(3)]
	public EVipCard.MembershipRebateType rebate_type; // 0x18
	[ProtoMember(4)]
	public long start_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28
	[ProtoMember(6)]
	public uint rebate_days; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string product_identifier; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string subscription_product_identifier_android; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string subscription_product_identifier_ios; // 0x48
	[ProtoMember(11)]
	public uint subscribe_bonus; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string cdn; // 0x58
	[ProtoMember(13)]
	public bool sales_tag; // 0x60
	[ProtoMember(14)]
	public uint rebate_id2; // 0x64
	[ProtoMember(15)]
	public uint diamond_price; // 0x68

	// Methods

	// RVA: 0x3FBEE58 Offset: 0x3FBEE58 VA: 0x3FBEE58
	public void .ctor() { }
}
