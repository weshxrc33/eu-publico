// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyOrderDesc // TypeDefIndex: 10680
{

	// Fields
	[ProtoMember(1)]
	public uint pool; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public List<MiniGameItem> request_items; // 0x18
	[ProtoMember(4)]
	public AwardDesc reward_items; // 0x20
	[ProtoMember(5)]
	public uint building_material; // 0x28
	[ProtoMember(6)]
	public uint devote_points; // 0x2C
	[ProtoMember(7)]
	public bool is_other; // 0x30

	// Methods

	// RVA: 0x3FBD938 Offset: 0x3FBD938 VA: 0x3FBD938
	public void .ctor() { }
}
