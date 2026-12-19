// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LimitedEventStore // TypeDefIndex: 8562
{

	// Fields
	[ProtoMember(1)]
	public BigEventStoreDesc store_desc; // 0x10
	[ProtoMember(2)]
	public List<BigEventStoreCommodityDesc> store_commodities; // 0x18

	// Methods

	// RVA: 0x3C9C450 Offset: 0x3C9C450 VA: 0x3C9C450
	public void .ctor() { }
}
