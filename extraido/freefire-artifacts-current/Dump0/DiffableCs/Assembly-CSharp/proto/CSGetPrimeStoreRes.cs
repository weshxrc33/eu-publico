// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPrimeStoreRes : IMessage // TypeDefIndex: 8369
{

	// Fields
	[ProtoMember(1)]
	public PrimeStoreDesc prime_store_desc; // 0x10
	[ProtoMember(2)]
	public List<PrimeStoreItemDesc> prime_store_items; // 0x18
	[ProtoMember(3)]
	public List<PrimeStoreItemDesc> prime_gift_store_items; // 0x20

	// Methods

	// RVA: 0x3C96460 Offset: 0x3C96460 VA: 0x3C96460
	public void .ctor() { }

	// RVA: 0x3C96510 Offset: 0x3C96510 VA: 0x3C96510 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
