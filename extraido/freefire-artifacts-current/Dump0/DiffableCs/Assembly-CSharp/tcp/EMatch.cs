// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EMatch // TypeDefIndex: 2256
{

	// Methods

	// RVA: 0x220E614 Offset: 0x220E614 VA: 0x220E614
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MatchMode // TypeDefIndex: 2243
{

	// Fields
	public int value__; // 0x0
	public const EMatch.MatchMode MatchMode_NONE = 0;
	public const EMatch.MatchMode MatchMode_CASUAL = 1;
	public const EMatch.MatchMode MatchMode_RANKING = 2;
	public const EMatch.MatchMode MatchMode_ROOM = 3;
	public const EMatch.MatchMode MatchMode_CHAMPIONSHIP = 4;
	public const EMatch.MatchMode MatchMode_TRAINING = 5;
	public const EMatch.MatchMode MatchMode_CSRANKING = 6;
	public const EMatch.MatchMode MatchMode_CUP = 7;
	public const EMatch.MatchMode MatchMode_UGC = 8;
	public const EMatch.MatchMode MatchMode_PERIODIC = 9;
	public const EMatch.MatchMode MatchMode_UGC_PLUS = 10;
	public const EMatch.MatchMode MatchMode_PVE = 11;
	public const EMatch.MatchMode MatchMode_ROOM_MATCHMAKING = 12;
	public const EMatch.MatchMode MatchMode_GUILD_WAR = 13;
	public const EMatch.MatchMode MatchMode_HIPPOCRISIS_RANKING = 14;
	public const EMatch.MatchMode MatchMode_GUILD_WAR_TOURNAMENT = 15;
	public const EMatch.MatchMode MatchMode_CS_PEAK = 16;
	public const EMatch.MatchMode MatchMode_ESPORTS = 17;
	public const EMatch.MatchMode MatchMode_COMMON = 999;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GMEntryType // TypeDefIndex: 2244
{

	// Fields
	public int value__; // 0x0
	public const EMatch.GMEntryType GMEntryType_RANDOM_MATCH = 0;
	public const EMatch.GMEntryType GMEntryType_RANDOM_JOIN_ONGOING = 1;
	public const EMatch.GMEntryType GMEntryType_MATCHID = 2;
	public const EMatch.GMEntryType GMEntryType_ACCOUNTID = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GameMode // TypeDefIndex: 2245
{

	// Fields
	public int value__; // 0x0
	public const EMatch.GameMode GameMode_NONE = 0;
	public const EMatch.GameMode GameMode_BattleRoyale = 1;
	public const EMatch.GameMode GameMode_SpeedRoyale = 2;
	public const EMatch.GameMode GameMode_FateRoyale = 3;
	public const EMatch.GameMode GameMode_ZombieSpeedRoyale = 4;
	public const EMatch.GameMode GameMode_FateXmas = 5;
	public const EMatch.GameMode GameMode_ZombieGround = 7;
	public const EMatch.GameMode GameMode_Jankenpon = 9;
	public const EMatch.GameMode GameMode_WinnerTakesAll = 11;
	public const EMatch.GameMode GameMode_Purge = 12;
	public const EMatch.GameMode GameMode_HookBrick = 14;
	public const EMatch.GameMode GameMode_CS = 15;
	public const EMatch.GameMode GameMode_BigHead = 16;
	public const EMatch.GameMode GameMode_SprayAndPray = 17;
	public const EMatch.GameMode GameMode_ExplosiveJump = 18;
	public const EMatch.GameMode GameMode_NightHunter = 19;
	public const EMatch.GameMode GameMode_FullyCharged = 20;
	public const EMatch.GameMode GameMode_PumpkinSnatch = 21;
	public const EMatch.GameMode GameMode_ThrowingKnife = 22;
	public const EMatch.GameMode GameMode_Training = 23;
	public const EMatch.GameMode GameMode_TDM = 24;
	public const EMatch.GameMode GameMode_Snowman = 25;
	public const EMatch.GameMode GameMode_ArmsRace = 26;
	public const EMatch.GameMode GameMode_BombMatch = 27;
	public const EMatch.GameMode GameMode_Token = 28;
	public const EMatch.GameMode GameMode_Escort = 29;
	public const EMatch.GameMode GameMode_Reaper = 30;
	public const EMatch.GameMode GameMode_AttackOnHead = 31;
	public const EMatch.GameMode GameMode_Control = 32;
	public const EMatch.GameMode GameMode_BankNote = 33;
	public const EMatch.GameMode GameMode_TeamArmsRace = 34;
	public const EMatch.GameMode GameMode_ADSpace = 35;
	public const EMatch.GameMode GameMode_StrikeOut = 36;
	public const EMatch.GameMode GameMode_Werewolves = 37;
	public const EMatch.GameMode GameMode_Party = 38;
	public const EMatch.GameMode GameMode_FourSymbols = 39;
	public const EMatch.GameMode GameMode_TutorialBR = 40;
	public const EMatch.GameMode GameMode_TutorialCS = 41;
	public const EMatch.GameMode GameMode_FightClub = 43;
	public const EMatch.GameMode GameMode_RushingPets = 44;
	public const EMatch.GameMode GameMode_UGCParty = 45;
	public const EMatch.GameMode GameMode_UGC = 46;
	public const EMatch.GameMode GameMode_CombineWeapon = 48;
	public const EMatch.GameMode GameMode_LoneWolfStrikeOut = 49;
	public const EMatch.GameMode GameMode_CSHardCore = 52;
	public const EMatch.GameMode GameMode_UGCCommon = 53;
	public const EMatch.GameMode GameMode_ZombieGroundPlus = 55;
	public const EMatch.GameMode GameMode_FlagBattle = 57;
	public const EMatch.GameMode Gamemode_Infection = 58;
	public const EMatch.GameMode Gamemode_ForceTutorialBR = 59;
	public const EMatch.GameMode GameMode_RushHour = 60;
	public const EMatch.GameMode GameMode_PersonalDeathmatch = 61;
	public const EMatch.GameMode GameMode_Social = 62;
	public const EMatch.GameMode GameMode_HuntingGround = 63;
	public const EMatch.GameMode GameMode_Football = 64;
	public const EMatch.GameMode GameMode_PDMHeadShot = 65;
	public const EMatch.GameMode GameMode_PDMSniper = 66;
	public const EMatch.GameMode GameMode_PDMShotgun = 67;
	public const EMatch.GameMode GameMode_PDMAKIMBO = 68;
	public const EMatch.GameMode GameMode_PDMPistol = 69;
	public const EMatch.GameMode GameMode_PDMColdSteel = 70;
	public const EMatch.GameMode GameMode_PDMEJ = 71;
	public const EMatch.GameMode GameMode_HuntingGroundSnow = 72;
	public const EMatch.GameMode GameMode_LoneWolfMulti = 73;
	public const EMatch.GameMode GameMode_LoneWolfSpecial = 74;
	public const EMatch.GameMode GameMode_PetStar = 77;
	public const EMatch.GameMode GameMode_2ActiveSkill = 78;
	public const EMatch.GameMode GameMode_Metropolis = 79;
	public const EMatch.GameMode GameMode_PVE_Everlasting = 80;
	public const EMatch.GameMode GameMode_PVE_UGC_HuntingGroundLike = 81;
	public const EMatch.GameMode GameMode_FFP_CS = 82;
	public const EMatch.GameMode GameMode_SocialHall = 83;
	public const EMatch.GameMode GameMode_CollectionTrial = 84;
	public const EMatch.GameMode GameMode_HEXBR = 85;
	public const EMatch.GameMode GameMode_HEXCS = 86;
	public const EMatch.GameMode GameMode_HippoCrisis = 88;
	public const EMatch.GameMode GameMode_TutorialHippoCrisis = 89;
	public const EMatch.GameMode GameMode_PVP_MaxMode = 90;
	public const EMatch.GameMode GameMode_PVP = 99;
	public const EMatch.GameMode GameMode_PVE_MinMode = 100;
	public const EMatch.GameMode GameMode_PVE_HYAKKI = 101;
	public const EMatch.GameMode GameMode_PVE_SVZombie = 102;
	public const EMatch.GameMode GameMode_PVE_MaxMode = 103;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GroupMode // TypeDefIndex: 2246
{

	// Fields
	public int value__; // 0x0
	public const EMatch.GroupMode GroupMode_SOLO = 0;
	public const EMatch.GroupMode GroupMode_DUAL = 1;
	public const EMatch.GroupMode GroupMode_TRIPLE = 2;
	public const EMatch.GroupMode GroupMode_QUAD = 3;
	public const EMatch.GroupMode GroupMode_PENTA = 4;
	public const EMatch.GroupMode GroupMode_HEXA = 5;
	public const EMatch.GroupMode GroupMode_SEVEN = 6;
	public const EMatch.GroupMode GroupMode_OCTA = 7;
	public const EMatch.GroupMode GroupMode_NINE = 8;
	public const EMatch.GroupMode GroupMode_TEN = 9;
	public const EMatch.GroupMode GroupMode_ELEVEN = 10;
	public const EMatch.GroupMode GroupMode_DOZEN = 11;
	public const EMatch.GroupMode GroupMode_THIRTEEN = 12;
	public const EMatch.GroupMode GroupMode_FOURTEEN = 13;
	public const EMatch.GroupMode GroupMode_FIFTEEN = 14;
	public const EMatch.GroupMode GroupMode_SIXTEEN = 15;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UGCDifficulty // TypeDefIndex: 2247
{

	// Fields
	public int value__; // 0x0
	public const EMatch.UGCDifficulty UGCDifficulty_NONE = 0;
	public const EMatch.UGCDifficulty UGCDifficulty_TEAM_CONTEST = 1;
	public const EMatch.UGCDifficulty UGCDifficulty_BATTLE_GROUNDS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RoomMatchmakingType // TypeDefIndex: 2248
{

	// Fields
	public int value__; // 0x0
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_NONE = 0;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_SPECIFIC = 1;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_WORKSHOP_TAG = 2;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_RANDOM = 3;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_PUGC = 4;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_UGC_TOPIC = 5;
	public const EMatch.RoomMatchmakingType RoomMatchmakingType_WEIGHT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RoomMatchMakingDifficulty // TypeDefIndex: 2249
{

	// Fields
	public int value__; // 0x0
	public const EMatch.RoomMatchMakingDifficulty RoomMatchMakingDifficulty_NONE = 0;
	public const EMatch.RoomMatchMakingDifficulty RoomMatchMakingDifficulty_WORKSHOP_TAG = 1;
	public const EMatch.RoomMatchMakingDifficulty RoomMatchMakingDifficulty_PUGC = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BotGameType // TypeDefIndex: 2250
{

	// Fields
	public int value__; // 0x0
	public const EMatch.BotGameType BotGameType_NONE = 0;
	public const EMatch.BotGameType BotGameType_RESIDENT = 1;
	public const EMatch.BotGameType BotGameType_WARMGAME = 2;
	public const EMatch.BotGameType BotGameType_MMR = 3;
	public const EMatch.BotGameType BotGameType_BOTPOINT = 4;
	public const EMatch.BotGameType BotGameType_VETERAN = 5;
	public const EMatch.BotGameType BotGameType_AI_TEST = 6;
	public const EMatch.BotGameType BotGameType_TIMEOUT = 7;
	public const EMatch.BotGameType BotGameType_CASUALWARMGAME = 8;
	public const EMatch.BotGameType BotGameType_RANKING_DAILY = 9;
	public const EMatch.BotGameType BotGameType_RANKING_STREAK_LOSE = 10;
	public const EMatch.BotGameType BotGameType_RANKING_NEW_SEASON = 11;
	public const EMatch.BotGameType BotGameType_RANKING_TAGS = 12;
	public const EMatch.BotGameType BotGameType_VETERAN_TOTAL = 13;
	public const EMatch.BotGameType BotGameType_LOW_ACTIVE = 14;
	public const EMatch.BotGameType BotGameType_AIWarmGameAPI = 15;
	public const EMatch.BotGameType BotGameType_HIPPO_CRISIS_LOST_PROPERTY = 16;
	public const EMatch.BotGameType BotGameType_NEW_PLAYER_WARMGAME = 17;
	public const EMatch.BotGameType BotGameType_SEMI_WARM = 18;
	public const EMatch.BotGameType BotGameType_AI_EXTRA_TRIGGER = 19;
	public const EMatch.BotGameType BotGameType_LAND_FIGHT_WARM = 20;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AIWarmType // TypeDefIndex: 2251
{

	// Fields
	public int value__; // 0x0
	public const EMatch.AIWarmType AIWarmType_NONE = 0;
	public const EMatch.AIWarmType AIWarmType_DisableByWarmNotOpen = 1;
	public const EMatch.AIWarmType AIWarmType_DisableByAINotOpen = 2;
	public const EMatch.AIWarmType AIWarmType_DisableByABTestNotOpen = 3;
	public const EMatch.AIWarmType AIWarmType_DisableBySpecialModelNotOpen = 4;
	public const EMatch.AIWarmType AIWarmType_DisableByInvalidBotCSVID = 5;
	public const EMatch.AIWarmType AIWarmType_DisableByInvalidBotUID = 6;
	public const EMatch.AIWarmType AIWarmType_DisableByStreakWin = 7;
	public const EMatch.AIWarmType AIWarmType_DisableByDailyMaxLimit = 8;
	public const EMatch.AIWarmType AIWarmType_DisableByNoneBotMMRSeparate = 9;
	public const EMatch.AIWarmType AIWarmType_DisableByMLAPI = 10;
	public const EMatch.AIWarmType AIWarmType_DisableByNoneVal = 11;
	public const EMatch.AIWarmType AIWarmType_DisableByGMToolDisableAI = 12;
	public const EMatch.AIWarmType AIWarmType_DisableByAIExceed = 13;
	public const EMatch.AIWarmType AIWarmType_DisableByPlayerLevel = 14;
	public const EMatch.AIWarmType AIWarmType_DisableByAIMatchCoolDown = 15;
	public const EMatch.AIWarmType AIWarmType_EnableByLowActive = 21;
	public const EMatch.AIWarmType AIWarmType_EnableByVeteran = 22;
	public const EMatch.AIWarmType AIWarmType_EnableAIByMLAPI = 23;
	public const EMatch.AIWarmType AIWarmType_EnableBotByMLAPI = 24;
	public const EMatch.AIWarmType AIWarmType_EnableAIByExtraTrigger = 25;
	public const EMatch.AIWarmType AIWarmType_EnableByNewbieExperience = 26;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SemiAIDisableReason // TypeDefIndex: 2252
{

	// Fields
	public int value__; // 0x0
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_NONE = 0;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_NotEligible = 1;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_HighRankNoWarm = 2;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_FullAIFirst = 3;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_MLAPIFail = 4;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_MLAPIZero = 5;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_MLAPIOverMax = 6;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_TeamAINumLimit = 7;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_SemiWarmWaitTime = 8;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_PlayerCntLimit = 9;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_AIExceed = 10;
	public const EMatch.SemiAIDisableReason SemiAIDisableReason_Other = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NewbieStage // TypeDefIndex: 2253
{

	// Fields
	public int value__; // 0x0
	public const EMatch.NewbieStage NewbieStage_NONE = 0;
	public const EMatch.NewbieStage NewbieStage_ONE = 1;
	public const EMatch.NewbieStage NewbieStage_TWO = 2;
	public const EMatch.NewbieStage NewbieStage_THREE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MatchFlags // TypeDefIndex: 2254
{

	// Fields
	public int value__; // 0x0
	public const EMatch.MatchFlags MatchFlags_NONE = 0;
	public const EMatch.MatchFlags MatchFlags_AIWarmGame = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ScoreTagType // TypeDefIndex: 2255
{

	// Fields
	public int value__; // 0x0
	public const EMatch.ScoreTagType ScoreTagType_NONE = 0;
	public const EMatch.ScoreTagType ScoreTagType_BattleWillingness = 1;
	public const EMatch.ScoreTagType ScoreTagType_LeavePrefer = 2;
}
