// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetStoreMultipleStuffRes : IMessage // TypeDefIndex: 7863
{

	// Fields
	[ProtoMember(1)]
	public CSGetStoreRes store_res; // 0x10
	[ProtoMember(2)]
	public CSGetGiftStoreRes gift_store_res; // 0x18
	[ProtoMember(3)]
	public CSGetGiftStoreDetailsRes gift_store_details_res; // 0x20
	[ProtoMember(4)]
	public CSGetExchangeStoreRes exchange_store_res; // 0x28
	[ProtoMember(5)]
	public CSGetDiscountStoreDescRes discount_store_desc_res; // 0x30
	[ProtoMember(6)]
	public CSGetVeteranStoreDescRes veteran_store_desc_res; // 0x38
	[ProtoMember(7)]
	public CSGetStarterStoreDescRes starter_store_desc_res; // 0x40
	[ProtoMember(8)]
	public CSGetPrimeStoreRes prime_store_res; // 0x48

	// Methods

	// RVA: 0x3B9C6E4 Offset: 0x3B9C6E4 VA: 0x3B9C6E4
	public void .ctor() { }

	// RVA: 0x3B9C6EC Offset: 0x3B9C6EC VA: 0x3B9C6EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
