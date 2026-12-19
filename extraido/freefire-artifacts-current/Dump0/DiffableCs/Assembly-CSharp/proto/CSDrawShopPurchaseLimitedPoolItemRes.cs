// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawShopPurchaseLimitedPoolItemRes // TypeDefIndex: 10010
{

	// Fields
	[ProtoMember(1)]
	public LimitedPoolInfo limited_pool_info; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> exchanged_awards; // 0x18
	[ProtoMember(3)]
	public List<ItemTagInfo> tag_items; // 0x20
	[ProtoMember(4)]
	public uint selected_pool_item_id; // 0x28

	// Methods

	// RVA: 0x3DB9218 Offset: 0x3DB9218 VA: 0x3DB9218
	public void .ctor() { }
}
