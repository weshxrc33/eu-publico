// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChangeWishListItemReq // TypeDefIndex: 9400
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] add_item_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] del_item_ids; // 0x18
	[ProtoMember(3)]
	public List<string> add_source; // 0x20
	[ProtoMember(4)]
	public List<string> del_source; // 0x28

	// Methods

	// RVA: 0x3CB41EC Offset: 0x3CB41EC VA: 0x3CB41EC
	public void .ctor() { }
}
