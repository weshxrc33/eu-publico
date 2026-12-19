// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPayBundleWindowPurchaseReq // TypeDefIndex: 8364
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string login_token; // 0x10
	[ProtoMember(2)]
	public uint rebate_card_id; // 0x18
	[ProtoMember(3)]
	public uint id; // 0x1C
	[ProtoMember(4)]
	public EStore.PbwConsumeType consume_type; // 0x20
	[ProtoMember(5)]
	public uint rebate_card_end_timestamp; // 0x24

	// Methods

	// RVA: 0x3C95C14 Offset: 0x3C95C14 VA: 0x3C95C14
	public void .ctor() { }
}
