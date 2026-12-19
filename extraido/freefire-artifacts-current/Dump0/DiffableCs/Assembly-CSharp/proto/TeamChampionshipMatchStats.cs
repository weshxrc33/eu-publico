// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamChampionshipMatchStats // TypeDefIndex: 8486
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4)]
	public ulong match_id; // 0x20
	[ProtoMember(5)]
	public uint create_time; // 0x28
	[ProtoMember(6)]
	public uint end_time; // 0x2C
	[ProtoMember(7)]
	public int score; // 0x30
	[ProtoMember(8)]
	public EChampionship.ChampionshipPhase phase; // 0x34
	[ProtoMember(9)]
	public bool is_invalid; // 0x38
	[ProtoMember(10)]
	public TeamMatchStats team_match_stats; // 0x40

	// Methods

	// RVA: 0x3C99CC4 Offset: 0x3C99CC4 VA: 0x3C99CC4
	public void .ctor() { }
}
