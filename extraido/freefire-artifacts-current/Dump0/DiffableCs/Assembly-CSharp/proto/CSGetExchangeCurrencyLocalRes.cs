// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetExchangeCurrencyLocalRes : IMessage // TypeDefIndex: 7854
{

	// Fields
	[ProtoMember(1)]
	public List<ExchangeCurrencyLocalDesc> exchange_currency_local_desc; // 0x10
	[ProtoMember(2)]
	public List<ExchangeCurrencyLocalUseDesc> exchange_currency_local_use_desc; // 0x18

	// Methods

	// RVA: 0x3B9BD28 Offset: 0x3B9BD28 VA: 0x3B9BD28
	public void .ctor() { }

	// RVA: 0x3B9BE08 Offset: 0x3B9BE08 VA: 0x3B9BE08 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
