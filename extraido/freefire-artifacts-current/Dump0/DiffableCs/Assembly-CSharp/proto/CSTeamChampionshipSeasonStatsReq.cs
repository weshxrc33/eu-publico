// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSTeamChampionshipSeasonStatsReq // TypeDefIndex: 8472
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4)]
	public bool need_members_info; // 0x20

	// Methods

	// RVA: 0x3C999C0 Offset: 0x3C999C0 VA: 0x3C999C0
	public void .ctor() { }
}
