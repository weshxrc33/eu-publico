// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountPotentiaBInfoRes // TypeDefIndex: 9189
{

	// Fields
	[ProtoMember(1)]
	public uint pool_leaderboard_id; // 0x10
	[ProtoMember(2)]
	public List<PotentiaBDimension> five_dimensional_value; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_star_process_ids; // 0x20
	[ProtoMember(4)]
	public bool friend_leaderboard_claimed; // 0x28

	// Methods

	// RVA: 0x3CAEE00 Offset: 0x3CAEE00 VA: 0x3CAEE00
	public void .ctor() { }
}
