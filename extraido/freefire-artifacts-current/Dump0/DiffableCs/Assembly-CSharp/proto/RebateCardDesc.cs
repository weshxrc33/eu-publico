// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RebateCardDesc : IMessage // TypeDefIndex: 10390
{

	// Fields
	[ProtoMember(1)]
	public uint rebate_id; // 0x10
	[ProtoMember(2)]
	public uint subscription_bonus; // 0x14
	[ProtoMember(3)]
	public uint rebate_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string rebate_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string price; // 0x28
	[ProtoMember(6)]
	public uint rebate_days; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string product_identifier; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string rebate_percentage; // 0x40
	[ProtoMember(9)]
	public uint days_ahead_for_renewal_reminding; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string subscribe_price; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string subscription_product_identifier_android; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string subscription_product_identifier_ios; // 0x60

	// Methods

	// RVA: 0x3EBFBF0 Offset: 0x3EBFBF0 VA: 0x3EBFBF0
	public void .ctor() { }

	// RVA: 0x3EBFCB4 Offset: 0x3EBFCB4 VA: 0x3EBFCB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
