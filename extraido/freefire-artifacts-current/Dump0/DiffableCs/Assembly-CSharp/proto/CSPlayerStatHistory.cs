// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerStatHistory // TypeDefIndex: 7651
{

	// Fields
	[ProtoMember(1)]
	public HistorySeasonOpenInfo history_season_info; // 0x10
	[ProtoMember(2)]
	public PlayerHistorySeasonRankInfo history_rank_info; // 0x18
	[ProtoMember(3)]
	public CSPlayerRankingSeasonStatsRes history_stat; // 0x20
	[ProtoMember(4)]
	public uint solo_games_played; // 0x28
	[ProtoMember(5)]
	public uint duo_games_played; // 0x2C
	[ProtoMember(6)]
	public uint quad_games_played; // 0x30

	// Methods

	// RVA: 0x3A976B0 Offset: 0x3A976B0 VA: 0x3A976B0
	public void .ctor() { }
}
