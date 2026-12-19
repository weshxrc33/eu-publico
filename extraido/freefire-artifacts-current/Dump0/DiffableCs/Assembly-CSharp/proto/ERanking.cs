// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ERanking // TypeDefIndex: 6838
{

	// Methods

	// RVA: 0x3A8814C Offset: 0x3A8814C VA: 0x3A8814C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ActivityType // TypeDefIndex: 6826
{

	// Fields
	public int value__; // 0x0
	public const ERanking.ActivityType ActivityType_NONE = 0;
	public const ERanking.ActivityType ActivityType_NO_DEDUCT = 1;
	public const ERanking.ActivityType ActivityType_DOUBLE_RANKING_POINT = 2;
	public const ERanking.ActivityType ActivityType_DOUBLE_TOKEN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankingType // TypeDefIndex: 6827
{

	// Fields
	public int value__; // 0x0
	public const ERanking.RankingType RankingType_NONE = 0;
	public const ERanking.RankingType RankingType_NORMAL = 1;
	public const ERanking.RankingType RankingType_CS = 2;
	public const ERanking.RankingType RankingType_PERIODIC = 3;
	public const ERanking.RankingType RankingType_HIPPOCRISIS = 4;
	public const ERanking.RankingType RankingType_CSPEAK = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankingCardType // TypeDefIndex: 6828
{

	// Fields
	public int value__; // 0x0
	public const ERanking.RankingCardType CardType_DOUBLE_RANKING_POINT = 0;
	public const ERanking.RankingCardType CardType_NO_DEDUCT_PONIT = 1;
	public const ERanking.RankingCardType CardType_NO_DEDUCT_RANK = 2;
	public const ERanking.RankingCardType CardType_CLAN_BONUS = 3;
	public const ERanking.RankingCardType CardType_GROUP_NO_DEDUCT_PONIT = 4;
	public const ERanking.RankingCardType CardType_DOUBLE_BONUS = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankingMedalType // TypeDefIndex: 6829
{

	// Fields
	public int value__; // 0x0
	public const ERanking.RankingMedalType RankingMedalType_NONE = 0;
	public const ERanking.RankingMedalType RankingMedalType_GOLD = 1;
	public const ERanking.RankingMedalType RankingMedalType_SILVER = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CSLastMatchMVPType // TypeDefIndex: 6830
{

	// Fields
	public int value__; // 0x0
	public const ERanking.CSLastMatchMVPType CSLastMatchMVPType_NONE = 0;
	public const ERanking.CSLastMatchMVPType CSLastMatchMVPType_MVP = 1;
	public const ERanking.CSLastMatchMVPType CSLastMatchMVPType_SVP = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum QuickUpgradeType // TypeDefIndex: 6831
{

	// Fields
	public int value__; // 0x0
	public const ERanking.QuickUpgradeType QuickUpgradeType_NONE = 0;
	public const ERanking.QuickUpgradeType QuickUpgradeType_SMURF = 1;
	public const ERanking.QuickUpgradeType QuickUpgradeType_GOLD_MEDAL = 2;
	public const ERanking.QuickUpgradeType QuickUpgradeType_SILVER_MEDAL = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SeasonReplayEventType // TypeDefIndex: 6832
{

	// Fields
	public int value__; // 0x0
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_NONE = 0;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_DAMAGE = 1;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_KILLS = 2;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_BOOYAH = 3;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_SHORT_LIVED = 4;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_CS_STREAK_WIN = 5;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_CS_STREAK_LOSE = 6;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_FIRST_TIME_GM = 7;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_RESURRECT_TEAMMATE = 8;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_GAMES_PLAYED = 9;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_BR_STREAK_WIN = 10;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_MVP_COUNT = 11;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_VEHICLE_KILLS = 12;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_LATEST_GAME_TIME = 13;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_REVIVAL_COUNT = 14;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_THROWING_KILLS = 15;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_RATING = 16;
	public const ERanking.SeasonReplayEventType SeasonReplayEventType_MAX_STREAK_GOLD_MEDAL = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SeasonReplayWeaponTag // TypeDefIndex: 6833
{

	// Fields
	public int value__; // 0x0
	public const ERanking.SeasonReplayWeaponTag SeasonReplayWeaponTag_NONE = 0;
	public const ERanking.SeasonReplayWeaponTag SeasonReplayWeaponTag_MOST_USED = 1;
	public const ERanking.SeasonReplayWeaponTag SeasonReplayWeaponTag_MOST_DAMAGE = 2;
	public const ERanking.SeasonReplayWeaponTag SeasonReplayWeaponTag_MOST_KILLS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankChangeReason // TypeDefIndex: 6834
{

	// Fields
	public int value__; // 0x0
	public const ERanking.RankChangeReason RankChangeReason_NONE = 0;
	public const ERanking.RankChangeReason RankChangeReason_PROCESS_MATCH_STATS = 1;
	public const ERanking.RankChangeReason RankChangeReason_GMTOOL_DELTA = 2;
	public const ERanking.RankChangeReason RankChangeReason_GMTOOL_RESET = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WinPassType // TypeDefIndex: 6835
{

	// Fields
	public int value__; // 0x0
	public const ERanking.WinPassType WinPassType_COUNT_GAME = 0;
	public const ERanking.WinPassType WinPassType_COUNT_WIN_GAME = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WinPassStatus // TypeDefIndex: 6836
{

	// Fields
	public int value__; // 0x0
	public const ERanking.WinPassStatus WinPassStatus_NONE = 0;
	public const ERanking.WinPassStatus WinPassStatus_FINISHED = 1;
	public const ERanking.WinPassStatus WinPassStatus_CLAIMED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MultiPointScoreType // TypeDefIndex: 6837
{

	// Fields
	public int value__; // 0x0
	public const ERanking.MultiPointScoreType MultiPointScoreType_NONE = 0;
	public const ERanking.MultiPointScoreType MultiPointScoreType_BOOYAH = 1;
	public const ERanking.MultiPointScoreType MultiPointScoreType_RANK = 2;
	public const ERanking.MultiPointScoreType MultiPointScoreType_BATTLE = 3;
	public const ERanking.MultiPointScoreType MultiPointScoreType_REVIVE = 4;
	public const ERanking.MultiPointScoreType MultiPointScoreType_RELIF = 5;
	public const ERanking.MultiPointScoreType MultiPointScoreType_HEAL_TEAMMATE = 6;
	public const ERanking.MultiPointScoreType MultiPointScoreType_RP_GAP_BONUS = 7;
	public const ERanking.MultiPointScoreType MultiPointScoreType_DAILY_TASK = 8;
	public const ERanking.MultiPointScoreType MultiPointScoreType_SPECIAL_TASK = 9;
	public const ERanking.MultiPointScoreType MultiPointScoreType_VETERAN = 10;
}
