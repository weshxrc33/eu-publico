// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSEliminateGoodsFromLimitPoolRes // TypeDefIndex: 8213
{

	// Fields
	[ProtoMember(1)]
	public uint after_eliminate; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] limited_pool_item_ids; // 0x18

	// Methods

	// RVA: 0x3BAB34C Offset: 0x3BAB34C VA: 0x3BAB34C
	public void .ctor() { }
}
