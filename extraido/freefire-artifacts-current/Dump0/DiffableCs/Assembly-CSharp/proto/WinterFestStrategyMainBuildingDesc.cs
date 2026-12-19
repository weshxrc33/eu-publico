// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyMainBuildingDesc // TypeDefIndex: 10679
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint order_pool; // 0x14
	[ProtoMember(3)]
	public uint order_cnt; // 0x18
	[ProtoMember(4)]
	public uint other_order_pool; // 0x1C
	[ProtoMember(5)]
	public List<MiniGameItem> upgrade_require_items; // 0x20
	[ProtoMember(9)]
	public uint appearance_level; // 0x28

	// Methods

	// RVA: 0x3FBD8AC Offset: 0x3FBD8AC VA: 0x3FBD8AC
	public void .ctor() { }
}
