// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeStore : IMessage // TypeDefIndex: 8374
{

	// Fields
	[ProtoMember(1)]
	public ExchangeStoreDesc exchange_store_desc; // 0x10
	[ProtoMember(2)]
	public List<ExchangeStoreItemDesc> exchange_store_items; // 0x18

	// Methods

	// RVA: 0x3C96D04 Offset: 0x3C96D04 VA: 0x3C96D04
	public void .ctor() { }

	// RVA: 0x3C96D90 Offset: 0x3C96D90 VA: 0x3C96D90 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
