// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCurrentOrRecentRankingSeasonConfigRes : IMessage // TypeDefIndex: 7637
{

	// Fields
	[ProtoMember(1)]
	public RankingSeasonInfo season_info; // 0x10
	[ProtoMember(2)]
	public List<RankAwardsDesc> awards; // 0x18
	[ProtoMember(4)]
	public List<RankTopAwardsDesc> top_awards_with_level; // 0x20
	[ProtoMember(5)]
	public List<RankingAwardExhibitDesc> award_exhibit; // 0x28
	[ProtoMember(6)]
	public InvalidRankingLeaderboardParam leaderboard_param; // 0x30
	[ProtoMember(7)]
	public List<BRFirstRankRewardsDesc> first_rank_rewards; // 0x38
	[ProtoMember(8)]
	public uint min_leaderboard_score; // 0x40
	[ProtoMember(9)]
	public List<RankingWinPassDesc> win_pass; // 0x48
	[ProtoMember(10)]
	public List<RankingWinPassDesc> next_win_pass; // 0x50
	[ProtoMember(11)]
	public List<RankingMultiModeBonusDesc> multi_mode_bonus; // 0x58
	[ProtoMember(12)]
	public List<BRRankBonusPointActivitiesDesc> bonus_point_activities; // 0x60
	[ProtoMember(13)]
	public BRRatingRankUpgradeDesc rating_rank_upgrade; // 0x68
	[ProtoMember(14)]
	public RankingSeasonMedalDesc ranking_season_medal; // 0x70

	// Methods

	// RVA: 0x3A960A0 Offset: 0x3A960A0 VA: 0x3A960A0
	public void .ctor() { }

	// RVA: 0x3A96330 Offset: 0x3A96330 VA: 0x3A96330 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
