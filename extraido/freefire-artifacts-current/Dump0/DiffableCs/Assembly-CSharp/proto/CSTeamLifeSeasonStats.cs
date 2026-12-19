// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSTeamLifeSeasonStats // TypeDefIndex: 8475
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public List<TeamSeasonStats> stats; // 0x20

	// Methods

	// RVA: 0x3C999D8 Offset: 0x3C999D8 VA: 0x3C999D8
	public void .ctor() { }
}
