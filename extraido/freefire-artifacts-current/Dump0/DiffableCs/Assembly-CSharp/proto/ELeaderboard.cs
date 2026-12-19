// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ELeaderboard // TypeDefIndex: 6562
{

	// Methods

	// RVA: 0x3985ADC Offset: 0x3985ADC VA: 0x3985ADC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardMainType // TypeDefIndex: 6559
{

	// Fields
	public int value__; // 0x0
	public const ELeaderboard.LeaderboardMainType Leaderboard_REGULAR = 0;
	public const ELeaderboard.LeaderboardMainType Leaderboard_RANKING_SCORE = 1;
	public const ELeaderboard.LeaderboardMainType Leaderboard_RANKING_KILLS = 2;
	public const ELeaderboard.LeaderboardMainType Leaderboard_RANKING_WIN_COUNT = 3;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CASUAL_KILLS = 4;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CASUAL_WIN_COUNT = 5;
	public const ELeaderboard.LeaderboardMainType Leaderboard_ELITEPASS_BADGE = 6;
	public const ELeaderboard.LeaderboardMainType Leaderboard_GIFT_STORE = 7;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CHAMPIONSHIP_TRIAL_SCORE = 8;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CHAMPIONSHIP_TRIAL_KILLS = 9;
	public const ELeaderboard.LeaderboardMainType Leaderboard_LIMITED_EVENT = 10;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_RANKING_KILLS = 11;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_RANKING_WINS = 12;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_RANKING_SCORE = 13;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PERIODIC_RANKING_SCORE = 14;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_BR_WEAPON_POWER = 15;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_CS_WEAPON_POWER = 16;
	public const ELeaderboard.LeaderboardMainType Leaderboard_HUNTINGGROUND_DAMAGE = 17;
	public const ELeaderboard.LeaderboardMainType Leaderboard_HUNTINGGROUND_PASS_TIME = 18;
	public const ELeaderboard.LeaderboardMainType Leaderboard_RANKING_KD = 19;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_RANKING_KD = 20;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PVE_EVERLASTING_ROUNDS = 21;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PVE_TOTAL_SCORE = 22;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PVE_HIGHEST_STAGE_CLEAR_SCORE = 23;
	public const ELeaderboard.LeaderboardMainType Leaderboard_HIPPO_CRISIS_RANKING_SCORE = 24;
	public const ELeaderboard.LeaderboardMainType Leaderboard_HIPPO_CRISIS_PLAYER_WORTH = 25;
	public const ELeaderboard.LeaderboardMainType Leaderboard_HIPPO_CRISIS_PLAYER_PROFIT = 26;
	public const ELeaderboard.LeaderboardMainType Leaderboard_MODE_STATS_SCORE = 27;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PRIME_TOTAL = 28;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PRIME_ANNUAL = 29;
	public const ELeaderboard.LeaderboardMainType Leaderboard_PRIME_MONTHLY = 30;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_PEAK_SCORE = 31;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_CS_PEAK_SCORE = 32;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CS_PEAK_SCORE_WEEK = 33;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CLAN_HONOR = 1001;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CLAN_RACE = 1003;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CLAN_WAR = 1004;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_CLAN_ACTIVENESS = 1005;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_GUILD_WAR = 1006;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CLAN_ACTIVENESS = 1007;
	public const ELeaderboard.LeaderboardMainType Leaderboard_CLAN_ACTIVENESS_WEEK = 1008;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_RANKING_SCORE = 1009;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_CS_RANKING_SCORE = 1010;
	public const ELeaderboard.LeaderboardMainType Leaderboard_AREA_GUILD_WAR_TOURNAMENT = 1011;
	public const ELeaderboard.LeaderboardMainType Leaderboard_REGION_GUILD_WAR = 1012;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardBanType // TypeDefIndex: 6560
{

	// Fields
	public int value__; // 0x0
	public const ELeaderboard.LeaderboardBanType BanType_NONE = 0;
	public const ELeaderboard.LeaderboardBanType BanType_RANKING = 1;
	public const ELeaderboard.LeaderboardBanType BanType_WEAPON = 2;
	public const ELeaderboard.LeaderboardBanType BanType_PVE = 3;
	public const ELeaderboard.LeaderboardBanType BanType_CLAN_ACTIVENESS = 4;
	public const ELeaderboard.LeaderboardBanType BanType_GUILD_WAR = 5;
	public const ELeaderboard.LeaderboardBanType BanType_AREA_CLAN_ACTIVENESS = 6;
	public const ELeaderboard.LeaderboardBanType BanType_GUILD_WAR_TOURNAMENT = 8;
	public const ELeaderboard.LeaderboardBanType BanType_HIPPO_CRISIS_RANKING = 9;
	public const ELeaderboard.LeaderboardBanType BanType_MODE_STATS = 10;
	public const ELeaderboard.LeaderboardBanType BanType_HIPPO_CRISIS_PLAYER_PROFIT = 11;
	public const ELeaderboard.LeaderboardBanType BanType_HIPPO_CRISIS_PLAYER_WORTH = 12;
	public const ELeaderboard.LeaderboardBanType BanType_CS_PEAK_SCORE = 13;
	public const ELeaderboard.LeaderboardBanType BanType_PRIME = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaderboardUnrankedReasonType // TypeDefIndex: 6561
{

	// Fields
	public int value__; // 0x0
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_NONE = 0;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_NOT_OPEN = 1;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_LOW_LEVEL = 2;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_LOW_KILLS = 3;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_HIGH_KD = 4;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_HIGH_HEADSHOTRATE = 5;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_HIGH_BULLETHEADSHOTRATE = 6;
	public const ELeaderboard.LeaderboardUnrankedReasonType UnrankedReason_LOW_GAMESPLAYED = 7;
}
