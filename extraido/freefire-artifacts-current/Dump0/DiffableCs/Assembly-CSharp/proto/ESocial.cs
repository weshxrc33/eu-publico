// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ESocial // TypeDefIndex: 6992
{

	// Methods

	// RVA: 0x3A8978C Offset: 0x3A8978C VA: 0x3A8978C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerBattleTagID // TypeDefIndex: 6982
{

	// Fields
	public int value__; // 0x0
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_NONE = 0;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_DOMINATION = 1101;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_UNCROWN = 1102;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_BESTPARTNER = 1103;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_SNIPER = 1104;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_MELEE = 1105;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_PEACEMAKER = 1106;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_AMBUSH = 1107;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_SHORTSTOP = 1108;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_RAMPAGE = 1109;
	public const ESocial.PlayerBattleTagID PlayerBattleTagID_LEADER = 1110;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerBattleTagCdtType // TypeDefIndex: 6983
{

	// Fields
	public int value__; // 0x0
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_NONE = 0;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_RANK_LARGER = 100101;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_RANK_SMALLER = 100102;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_LAST_ELIMINATED = 100201;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_KILL_LARGER = 100501;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_KILL_SMALLER = 100502;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DAMAGE_LARGER = 100601;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DAMAGE_SMALLER = 100602;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_ASSIST_LARGER = 100701;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_ASSIST_SMALLER = 100702;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_REVIVE_LARGER = 100801;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_REVIVE_SMALLER = 100802;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DISTANCE_LARGER_PER_MINIUE = 100901;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DISTANCE_SMALLER_PER_MINIUE = 100902;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DISTANCE_LARGER = 101001;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_DISTANCE_SMALLER = 101002;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_TripleKill_LARGER = 101101;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_BR_QuadraKill_LARGER = 101102;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_WIN = 200101;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_KILL_MAX = 200201;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DAMAGE_MAX = 200301;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DEATH_PER_ROUND_LARGER = 200401;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DEATH_PER_ROUND_SMALLER = 200402;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_KILL_PER_ROUND_LARGER = 200501;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_KILL_PER_ROUND_SMALLER = 200502;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DAMAGE_PER_ROUND_LARGER = 200601;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DAMAGE_PER_ROUND_SMALLER = 200602;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_ASSIST_PER_ROUND_LARGER = 200701;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_ASSIST_PER_ROUND_SMALLER = 200702;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_REVIVE_PER_ROUND_LARGER = 200801;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_REVIVE_PER_ROUND_SMALLER = 200802;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DISTANCE_LARGER = 201001;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_DISTANCE_SMALLER = 201002;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_WinAverageKill_LARGER = 201301;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_WinAverageKill_SMALLER = 201302;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_FirstBlood_LARGER = 201401;
	public const ESocial.PlayerBattleTagCdtType PlayerBattleTagCdtType_CS_MVP_LARGER = 201501;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SocialTag // TypeDefIndex: 6984
{

	// Fields
	public int value__; // 0x0
	public const ESocial.SocialTag SocialTag_NONE = 0;
	public const ESocial.SocialTag SocialTag_FASHION = 2101;
	public const ESocial.SocialTag SocialTag_SOCIAL = 2102;
	public const ESocial.SocialTag SocialTag_VETERAN = 2103;
	public const ESocial.SocialTag SocialTag_NEWBIE = 2104;
	public const ESocial.SocialTag SocialTag_PLAYFORWIN = 2105;
	public const ESocial.SocialTag SocialTag_PLAYFORFUN = 2106;
	public const ESocial.SocialTag SocialTag_VOICEON = 2107;
	public const ESocial.SocialTag SocialTag_VOICEOFF = 2108;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Gender // TypeDefIndex: 6985
{

	// Fields
	public int value__; // 0x0
	public const ESocial.Gender Gender_NONE = 0;
	public const ESocial.Gender Gender_MALE = 1;
	public const ESocial.Gender Gender_FEMALE = 2;
	public const ESocial.Gender Gender_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Language // TypeDefIndex: 6986
{

	// Fields
	public int value__; // 0x0
	public const ESocial.Language Language_NONE = 0;
	public const ESocial.Language Language_EN = 1;
	public const ESocial.Language Language_CN_SIMPLIFIED = 2;
	public const ESocial.Language Language_CN_TRADITIONAL = 3;
	public const ESocial.Language Language_Thai = 4;
	public const ESocial.Language Language_VIETNAMESE = 5;
	public const ESocial.Language Language_INDONESIAN = 6;
	public const ESocial.Language Language_PORTUGUESE = 7;
	public const ESocial.Language Language_SPANISH = 8;
	public const ESocial.Language Language_RUSSIAN = 9;
	public const ESocial.Language Language_KOREAN = 10;
	public const ESocial.Language Language_FRENCH = 11;
	public const ESocial.Language Language_GERMAN = 12;
	public const ESocial.Language Language_TURKISH = 13;
	public const ESocial.Language Language_HINDI = 14;
	public const ESocial.Language Language_JAPANESE = 15;
	public const ESocial.Language Language_ROMANIAN = 16;
	public const ESocial.Language Language_ARABIC = 17;
	public const ESocial.Language Language_BURMESE = 18;
	public const ESocial.Language Language_URDU = 19;
	public const ESocial.Language Language_BENGALI = 20;
	public const ESocial.Language Language_MALAY = 21;
	public const ESocial.Language Language_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RankShow // TypeDefIndex: 6987
{

	// Fields
	public int value__; // 0x0
	public const ESocial.RankShow RankShow_NONE = 0;
	public const ESocial.RankShow RankShow_BR = 1;
	public const ESocial.RankShow RankShow_CS = 2;
	public const ESocial.RankShow RankShow_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TimeOnline // TypeDefIndex: 6988
{

	// Fields
	public int value__; // 0x0
	public const ESocial.TimeOnline TimeOnline_NONE = 0;
	public const ESocial.TimeOnline TimeOnline_WORKDAY = 1;
	public const ESocial.TimeOnline TimeOnline_WEEKEND = 2;
	public const ESocial.TimeOnline TimeOnline_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TimeActive // TypeDefIndex: 6989
{

	// Fields
	public int value__; // 0x0
	public const ESocial.TimeActive TimeActive_NONE = 0;
	public const ESocial.TimeActive TimeActive_MORNING = 1;
	public const ESocial.TimeActive TimeActive_AFTERNOON = 2;
	public const ESocial.TimeActive TimeActive_NIGHT = 3;
	public const ESocial.TimeActive TimeActive_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ModePrefer // TypeDefIndex: 6990
{

	// Fields
	public int value__; // 0x0
	public const ESocial.ModePrefer ModePrefer_NONE = 0;
	public const ESocial.ModePrefer ModePrefer_BR = 1;
	public const ESocial.ModePrefer ModePrefer_CS = 2;
	public const ESocial.ModePrefer ModePrefer_ENTERTAINMENT = 3;
	public const ESocial.ModePrefer ModePrefer_UNLIMITED = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HighLight // TypeDefIndex: 6991
{

	// Fields
	public int value__; // 0x0
	public const ESocial.HighLight HighLight_NONE = 0;
	public const ESocial.HighLight HighLight_BR_WIN = 1;
	public const ESocial.HighLight HighLight_CS_MVP = 2;
	public const ESocial.HighLight HighLight_BR_STREAK_WIN = 3;
	public const ESocial.HighLight HighLight_CS_STREAK_WIN = 4;
	public const ESocial.HighLight HighLight_CS_RANK_GROUP_UPGRADE = 5;
	public const ESocial.HighLight HighLight_TEAM_ACE = 6;
	public const ESocial.HighLight HighLight_WEAPON_POWER_TITLE = 7;
	public const ESocial.HighLight HighLight_BR_RANK_GROUP_UPGRADE = 9;
	public const ESocial.HighLight HighLight_BR_STREAK_WIN_EXECELLENT = 10;
	public const ESocial.HighLight HighLight_CS_STREAK_WIN_EXECELLENT = 11;
	public const ESocial.HighLight HighLight_VETERAN = 12;
	public const ESocial.HighLight HighLight_RANKING_TITLE = 13;
	public const ESocial.HighLight HighLight_CS_PEAK_TITLE = 14;
}
