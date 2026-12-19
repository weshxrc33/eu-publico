// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetExchangeStoreRes : IMessage // TypeDefIndex: 8326
{

	// Fields
	[ProtoMember(1)]
	public List<ExchangeStore> exchangeStores; // 0x10
	[ProtoMember(2)]
	public List<RankExchangeDisplayDesc> display_desc; // 0x18
	[ProtoMember(3)]
	public List<RankExchangeLimitItemDesc> exchange_store_item_desc; // 0x20
	[ProtoMember(4)]
	public List<PVEExchangeStoreDesc> pve_exchange_store_desc; // 0x28
	[ProtoMember(5)]
	public List<ClanStoreCommodityConfigDesc> clan_exchange_store_desc; // 0x30

	// Methods

	// RVA: 0x3C946C0 Offset: 0x3C946C0 VA: 0x3C946C0
	public void .ctor() { }

	// RVA: 0x3C94894 Offset: 0x3C94894 VA: 0x3C94894 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
