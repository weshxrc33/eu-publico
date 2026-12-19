// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomerReportDesc : IMessage // TypeDefIndex: 10403
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string customer_service_url; // 0x20
	[ProtoMember(4)]
	public bool external_customer_service; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string terms_of_service_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string privacy_policies_url; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string customer_del_account_ios_url; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string customer_del_account_review_url; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string report_url; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string desc; // 0x58
	[DefaultValue("")]
	[ProtoMember(11)]
	public string customer_del_account_android_url; // 0x60

	// Methods

	// RVA: 0x3EC1E54 Offset: 0x3EC1E54 VA: 0x3EC1E54
	public void .ctor() { }

	// RVA: 0x3EC1F48 Offset: 0x3EC1F48 VA: 0x3EC1F48 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
