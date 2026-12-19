// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LimitedPoolInfo // TypeDefIndex: 10006
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint draw_count; // 0x14
	[ProtoMember(3)]
	public uint current_price; // 0x18
	[ProtoMember(4)]
	public List<LimitedPoolItemInfo> pool_items; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] pending_pool_item_ids; // 0x28

	// Methods

	// RVA: 0x3DB9174 Offset: 0x3DB9174 VA: 0x3DB9174
	public void .ctor() { }
}
