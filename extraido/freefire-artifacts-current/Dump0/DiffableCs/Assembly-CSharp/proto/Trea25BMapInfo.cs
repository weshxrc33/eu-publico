// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BMapInfo // TypeDefIndex: 9907
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint mining_count; // 0x14
	[ProtoMember(3)]
	public uint grid_claimed_count; // 0x18
	[ProtoMember(4)]
	public List<Trea25BGridInfo> grids; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] random_trea_pieces; // 0x28

	// Methods

	// RVA: 0x3DB5950 Offset: 0x3DB5950 VA: 0x3DB5950
	public void .ctor() { }
}
