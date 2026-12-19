// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimTrea25BGridAwardRes // TypeDefIndex: 9919
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public List<Trea25BGridData> grid_datas; // 0x18
	[ProtoMember(3)]
	public List<Trea25BGridData> finished_grid_datas; // 0x20
	[ProtoMember(4)]
	public uint goldenshovel_count; // 0x28
	[ProtoMember(5)]
	public uint cur_progress; // 0x2C
	[ProtoMember(6)]
	public Trea25BMapInfo new_map; // 0x30

	// Methods

	// RVA: 0x3DB5D94 Offset: 0x3DB5D94 VA: 0x3DB5D94
	public void .ctor() { }
}
