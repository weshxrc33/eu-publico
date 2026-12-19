// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetStoreAllDescRes // TypeDefIndex: 8066
{

	// Fields
	[ProtoMember(1)]
	public CSGetGiftStoreRes gift_store; // 0x10
	[ProtoMember(2)]
	public CSGetStoreTabRes store_tab; // 0x18
	[ProtoMember(4)]
	public CSGetIPTagConfigRes ip_tag_config; // 0x20
	[ProtoMember(5)]
	public CSGetExchangeCurrencyAllDescRes exchange_currency; // 0x28
	[ProtoMember(6)]
	public CSGetPayLevelConfigRes pay_level_config_res; // 0x30
	[ProtoMember(8)]
	public CSGetExchangeCurrencyLocalRes exchange_currency_local; // 0x38
	[ProtoMember(9)]
	public NewbieBundleDesc newbie_bundle_config; // 0x40
	[ProtoMember(10)]
	public CSGetIAPStoreDescRes iap_store_desc; // 0x48
	[ProtoMember(11)]
	public List<RebateCardDesc> rebate_card_descs; // 0x50
	[ProtoMember(12)]
	public GiftStoreCDNDesc gift_store_cdn_desc; // 0x58

	// Methods

	// RVA: 0x3BA5E50 Offset: 0x3BA5E50 VA: 0x3BA5E50
	public void .ctor() { }
}
