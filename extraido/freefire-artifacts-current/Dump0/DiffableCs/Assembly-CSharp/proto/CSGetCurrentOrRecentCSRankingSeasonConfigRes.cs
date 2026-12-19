// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCurrentOrRecentCSRankingSeasonConfigRes : IMessage // TypeDefIndex: 7663
{

	// Fields
	[ProtoMember(1)]
	public CSRankingSeasonInfoDesc season_info; // 0x10
	[ProtoMember(2)]
	public List<CSRankAwardsDesc> awards; // 0x18
	[ProtoMember(4)]
	public List<CSRankTopAwardsDesc> top_awards_with_level; // 0x20
	[ProtoMember(5)]
	public List<CSRankingAwardExhibitDesc> award_exhibit; // 0x28
	[ProtoMember(6)]
	public CSRankingParamDesc ranking_params; // 0x30
	[ProtoMember(7)]
	public List<CSProtectionDesc> protections; // 0x38
	[ProtoMember(8)]
	public List<CSFirstRankRewardsDesc> first_rank_rewards; // 0x40
	[ProtoMember(9)]
	public uint min_leaderboard_score; // 0x48
	[ProtoMember(10)]
	public List<RankingWinPassDesc> win_pass; // 0x50
	[ProtoMember(11)]
	public List<RankingWinPassDesc> next_win_pass; // 0x58
	[ProtoMember(12)]
	public List<CSRankingMultiModeBonusDesc> multi_mode_bonus; // 0x60
	[ProtoMember(13)]
	public RankingSeasonMedalDesc ranking_season_medal; // 0x68

	// Methods

	// RVA: 0x3A97794 Offset: 0x3A97794 VA: 0x3A97794
	public void .ctor() { }

	// RVA: 0x3A97A24 Offset: 0x3A97A24 VA: 0x3A97A24 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
