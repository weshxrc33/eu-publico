// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetIAPStoreDescRes : IMessage // TypeDefIndex: 8355
{

	// Fields
	[ProtoMember(1)]
	public List<IAPStoreDesc> iap_store_desc; // 0x10
	[ProtoMember(2)]
	public ClientStoreDesc store_desc; // 0x18

	// Methods

	// RVA: 0x3C95634 Offset: 0x3C95634 VA: 0x3C95634
	public void .ctor() { }

	// RVA: 0x3C956C0 Offset: 0x3C956C0 VA: 0x3C956C0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
