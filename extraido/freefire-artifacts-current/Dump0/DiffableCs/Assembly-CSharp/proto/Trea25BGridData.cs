// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BGridData // TypeDefIndex: 9916
{

	// Fields
	[ProtoMember(1)]
	public int grid_index; // 0x10
	[ProtoMember(2)]
	public Trea25BGridInfo.EGridState temp_state; // 0x14
	[ProtoMember(3)]
	public Trea25BGridInfo grid_info; // 0x18
	[ProtoMember(4)]
	public List<Trea25BGridData> next_grids; // 0x20

	// Methods

	// RVA: 0x3DB5C74 Offset: 0x3DB5C74 VA: 0x3DB5C74
	public void .ctor() { }
}
