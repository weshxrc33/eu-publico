// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyBuildingDesc // TypeDefIndex: 10681
{

	// Fields
	[ProtoMember(1)]
	public uint building_id; // 0x10
	[ProtoMember(2)]
	public uint building_level; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string building_name; // 0x18
	[ProtoMember(4)]
	public uint product_id; // 0x20
	[ProtoMember(5)]
	public uint building_eff; // 0x24
	[ProtoMember(6)]
	public uint building_capacity; // 0x28
	[ProtoMember(7)]
	public uint main_building_unlock; // 0x2C
	[ProtoMember(8)]
	public List<MiniGameItem> upgrade_require_items; // 0x30
	[ProtoMember(9)]
	public uint appearance_level; // 0x38

	// Methods

	// RVA: 0x3FBD9C4 Offset: 0x3FBD9C4 VA: 0x3FBD9C4
	public void .ctor() { }
}
