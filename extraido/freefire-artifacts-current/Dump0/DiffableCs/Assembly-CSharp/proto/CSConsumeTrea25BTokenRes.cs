// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeTrea25BTokenRes // TypeDefIndex: 9918
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public uint map_id; // 0x14
	[ProtoMember(3)]
	public Trea25BGridData grid_data; // 0x18
	[ProtoMember(4)]
	public List<Trea25BGridData> finished_grid_data; // 0x20
	[ProtoMember(5)]
	public uint goldenshovel_count; // 0x28
	[ProtoMember(6)]
	public Trea25BMapInfo new_map; // 0x30
	[ProtoMember(7)]
	public Trea25BErrorCode error_code; // 0x38

	// Methods

	// RVA: 0x3DB5D08 Offset: 0x3DB5D08 VA: 0x3DB5D08
	public void .ctor() { }
}
