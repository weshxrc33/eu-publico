// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBRRankingMatchSeasonReplayRes // TypeDefIndex: 9377
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint rank_master_level; // 0x18
	[ProtoMember(4)]
	public List<RankingSeasonRankRecord> rank_record; // 0x20
	[ProtoMember(5)]
	public List<RankingSeasonReplayEvent> season_events; // 0x28
	[ProtoMember(7)]
	public List<RankingSeasonFriendStats> season_friends; // 0x30
	[ProtoMember(8)]
	public AccountInfoWithStatsToClient br_ranking_stats; // 0x38
	[ProtoMember(9)]
	public List<RankingSeasonWeaponStats> season_weapons; // 0x40
	[ProtoMember(10)]
	public List<RankingSeasonRecommendFriend> recommend_friends; // 0x48
	[ProtoMember(11)]
	public List<RankingSeasonLeaderboardInfo> leaderboards; // 0x50
	[ProtoMember(12)]
	public List<WeaponPowerTitleInfo> weapon_power_titles; // 0x58
	[ProtoMember(14)]
	public List<OccupationHistory> occupations; // 0x60
	[ProtoMember(15)]
	public List<CSPlayerRankingSeasonStatsRes> season_stats; // 0x68
	[ProtoMember(16)]
	public uint peak_rank_pos; // 0x70

	// Methods

	// RVA: 0x3CB3660 Offset: 0x3CB3660 VA: 0x3CB3660
	public void .ctor() { }
}
