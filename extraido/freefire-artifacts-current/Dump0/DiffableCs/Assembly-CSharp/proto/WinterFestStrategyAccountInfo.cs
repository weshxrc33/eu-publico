// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WinterFestStrategyAccountInfo // TypeDefIndex: 8696
{

	// Fields
	[ProtoMember(1)]
	public List<WinterFestStrategyBuildingInfo> buildings; // 0x10
	[ProtoMember(2)]
	public uint devote_points; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] pending_orders; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] finished_orders; // 0x28
	[ProtoMember(5)]
	public uint orders_expire_time; // 0x30
	[ProtoMember(6)]
	public List<WinterFestStrategyHelpLog> history; // 0x38
	[ProtoMember(7)]
	public uint order_help_num; // 0x40

	// Methods

	// RVA: 0x3CA009C Offset: 0x3CA009C VA: 0x3CA009C
	public void .ctor() { }
}
