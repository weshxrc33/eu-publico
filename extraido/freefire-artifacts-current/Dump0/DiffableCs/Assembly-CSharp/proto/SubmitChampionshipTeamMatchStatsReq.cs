// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SubmitChampionshipTeamMatchStatsReq // TypeDefIndex: 8490
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint team_count; // 0x1C
	[ProtoMember(4)]
	public TeamMatchStats team_stats; // 0x20
	[ProtoMember(5)]
	public uint create_time; // 0x28
	[ProtoMember(6)]
	public uint end_time; // 0x2C
	[DefaultValue("")]
	[ProtoMember(7)]
	public string noti_region; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string lock_region; // 0x38
	[ProtoMember(9)]
	public bool is_fake; // 0x40

	// Methods

	// RVA: 0x3C99D68 Offset: 0x3C99D68 VA: 0x3C99D68
	public void .ctor() { }
}
