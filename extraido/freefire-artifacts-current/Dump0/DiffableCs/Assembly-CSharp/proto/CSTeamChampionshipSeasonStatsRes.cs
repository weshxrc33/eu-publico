// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSTeamChampionshipSeasonStatsRes // TypeDefIndex: 8471
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4, IsPacked = true)]
	public ulong[] members; // 0x20
	[ProtoMember(5)]
	public uint games_played; // 0x28
	[ProtoMember(6)]
	public int max_score; // 0x2C
	[ProtoMember(7)]
	public uint wins; // 0x30
	[ProtoMember(8)]
	public uint top_10_percent_times; // 0x34
	[ProtoMember(9)]
	public uint top_50_percent_times; // 0x38
	[ProtoMember(10)]
	public uint survival_time; // 0x3C
	[ProtoMember(11)]
	public uint moving_distance; // 0x40
	[ProtoMember(12)]
	public uint kills; // 0x44
	[ProtoMember(13)]
	public uint damage; // 0x48
	[ProtoMember(14)]
	public uint one_game_most_kills; // 0x4C
	[ProtoMember(15)]
	public uint one_game_most_damage; // 0x50
	[ProtoMember(16)]
	public uint headshot_kills; // 0x54
	[ProtoMember(17)]
	public AccountInfoBasicBundleRes members_info; // 0x58

	// Methods

	// RVA: 0x3C999B8 Offset: 0x3C999B8 VA: 0x3C999B8
	public void .ctor() { }
}
