// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSNewbieTopupPurchaseReq // TypeDefIndex: 8350
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string login_token; // 0x10
	[ProtoMember(2)]
	public uint plat_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string external_id; // 0x20
	[ProtoMember(4)]
	public uint rebate_card_id; // 0x28
	[ProtoMember(5)]
	public bool from_gop; // 0x2C
	[ProtoMember(6)]
	public uint iap_type; // 0x30
	[ProtoMember(7)]
	public uint iap_consume_type; // 0x34
	[ProtoMember(8)]
	public uint store_id; // 0x38

	// Methods

	// RVA: 0x3C9551C Offset: 0x3C9551C VA: 0x3C9551C
	public void .ctor() { }
}
