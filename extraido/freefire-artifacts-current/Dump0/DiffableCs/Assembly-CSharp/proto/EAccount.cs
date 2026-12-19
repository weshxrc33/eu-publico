// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAccount // TypeDefIndex: 6509
{

	// Methods

	// RVA: 0x398578C Offset: 0x398578C VA: 0x398578C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlatformType // TypeDefIndex: 6488
{

	// Fields
	public int value__; // 0x0
	public const EAccount.PlatformType PlatformType_VISITOR = 0;
	public const EAccount.PlatformType PlatformType_GAS = 1;
	public const EAccount.PlatformType PlatformType_BEETALK = 2;
	public const EAccount.PlatformType PlatformType_GAFACEBOOK = 3;
	public const EAccount.PlatformType PlatformType_GAGUEST = 4;
	public const EAccount.PlatformType PlatformType_VK = 5;
	public const EAccount.PlatformType PlatformType_FACEBOOK = 6;
	public const EAccount.PlatformType PlatformType_HUAWEI = 7;
	public const EAccount.PlatformType PlatformType_GOOGLE = 8;
	public const EAccount.PlatformType PlatformType_XXX = 9;
	public const EAccount.PlatformType PlatformType_APPLE = 10;
	public const EAccount.PlatformType PlatformType_TWITTER = 11;
	public const EAccount.PlatformType PlatformType_EMAIL = 13;
	public const EAccount.PlatformType PlatformType_DELETE = 100;
	public const EAccount.PlatformType PlatformType_CHANGE_ACCOUNT = 101;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BlacklistOpType // TypeDefIndex: 6489
{

	// Fields
	public int value__; // 0x0
	public const EAccount.BlacklistOpType BlacklistOpType_NONE = 0;
	public const EAccount.BlacklistOpType BlacklistOpType_BAN_ACCOUNT = 1;
	public const EAccount.BlacklistOpType BlacklistOpType_UNBAN_ACCOUNT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Role // TypeDefIndex: 6490
{

	// Fields
	public int value__; // 0x0
	public const EAccount.Role Role_NONE = 0;
	public const EAccount.Role Role_GM = 1;
	public const EAccount.Role Role_CONTESTANT = 2;
	public const EAccount.Role Role_STREAMER = 4;
	public const EAccount.Role Role_REPLAY = 8;
	public const EAccount.Role Role_ROOMMASTER = 16;
	public const EAccount.Role Role_ROOMPARTNER = 32;
	public const EAccount.Role Role_PERSONAGE = 64;
	public const EAccount.Role Role_COMPANY = 128;
	public const EAccount.Role Role_PREPARATION = 256;
	public const EAccount.Role Role_UGC = 512;
	public const EAccount.Role Role_PHONEROOMMASTER = 1024;
	public const EAccount.Role Role_GM_CORE = 2048;
	public const EAccount.Role Role_GM_COMMUNITY = 4096;
	public const EAccount.Role Role_KOL_TIER_1 = 8192;
	public const EAccount.Role Role_KOL_TIER_2 = 16384;
	public const EAccount.Role Role_KOL_TIER_3 = 32768;
	public const EAccount.Role Role_ESPORTS_TIER_1 = 65536;
	public const EAccount.Role Role_ESPORTS_TIER_2 = 131072;
	public const EAccount.Role Role_ESPORTS_TIER_3 = 262144;
	public const EAccount.Role Role_ESPORTS_MASTER = 524288;
	public const EAccount.Role Role_UGC_CREATOR_1 = 1048576;
	public const EAccount.Role Role_ESPORTS_ADMIN_A = 2097152;
	public const EAccount.Role Role_ESPORTS_ADMIN_B = 4194304;
	public const EAccount.Role Role_KOL_ANNUAL_TIER_1 = 8388608;
	public const EAccount.Role Role_KOL_ANNUAL_TIER_2 = 16777216;
	public const EAccount.Role Role_KOL_ANNUAL_TIER_3 = 33554432;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanReason // TypeDefIndex: 6491
{

	// Fields
	public int value__; // 0x0
	public const EAccount.BanReason BanReason_UNKNOWN = 0;
	public const EAccount.BanReason BanReason_IN_GAME_AUTO = 1;
	public const EAccount.BanReason BanReason_REFUND = 2;
	public const EAccount.BanReason BanReason_OTHERS = 3;
	public const EAccount.BanReason BanReason_SKINMOD = 4;
	public const EAccount.BanReason BanReason_IN_GAME_AUTO_NEW = 1014;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NewsType // TypeDefIndex: 6492
{

	// Fields
	public int value__; // 0x0
	public const EAccount.NewsType NewsType_NONE = 0;
	public const EAccount.NewsType NewsType_RANK = 1;
	public const EAccount.NewsType NewsType_LOTTERY = 2;
	public const EAccount.NewsType NewsType_PURCHASE = 3;
	public const EAccount.NewsType NewsType_TREASUREBOX = 4;
	public const EAccount.NewsType NewsType_ELITEPASS = 5;
	public const EAccount.NewsType NewsType_EXCHANGESTORE = 6;
	public const EAccount.NewsType NewsType_BUNDLE = 7;
	public const EAccount.NewsType NewsType_LOTTERYSPECIALEXCHANGE = 8;
	public const EAccount.NewsType NewsType_OTHERS = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WarmGameType // TypeDefIndex: 6493
{

	// Fields
	public int value__; // 0x0
	public const EAccount.WarmGameType WarmGameType_NONE = 0;
	public const EAccount.WarmGameType WarmGameType_FIRSTRECHARGE = 1;
	public const EAccount.WarmGameType WarmGameType_BOTPOINT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DownloadType // TypeDefIndex: 6494
{

	// Fields
	public int value__; // 0x0
	public const EAccount.DownloadType DownloadType_NONE = 0;
	public const EAccount.DownloadType DownloadType_INSTANTGAME = 1;
	public const EAccount.DownloadType DownloadType_IOS = 2;
	public const EAccount.DownloadType DownloadType_HUAWEI = 3;
	public const EAccount.DownloadType DownloadType_XIAOMI = 4;
	public const EAccount.DownloadType DownloadType_SAMSUNG = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LoginType // TypeDefIndex: 6495
{

	// Fields
	public int value__; // 0x0
	public const EAccount.LoginType LoginType_NORMAL = 0;
	public const EAccount.LoginType LoginType_DEBUG_ACCOUNT_ID = 1;
	public const EAccount.LoginType LoginType_DEBUG_NICKNAME = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CBSwitchStatus // TypeDefIndex: 6496
{

	// Fields
	public int value__; // 0x0
	public const EAccount.CBSwitchStatus CBSwitchStatus_NONE = 0;
	public const EAccount.CBSwitchStatus CBSwitchStatus_CHECK_KEY = 1;
	public const EAccount.CBSwitchStatus CBSwitchStatus_DONT_CHECK_KEY = 2;
	public const EAccount.CBSwitchStatus CBSwitchStatus_DISABLE_MAX_LOGIN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TrialSwitchStatus // TypeDefIndex: 6497
{

	// Fields
	public int value__; // 0x0
	public const EAccount.TrialSwitchStatus TrialSwitchStatus_NONE = 0;
	public const EAccount.TrialSwitchStatus TrialSwitchStatus_CHECK_KEY = 1;
	public const EAccount.TrialSwitchStatus TrialSwitchStatus_DONT_CHECK_KEY = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NewbieChoice // TypeDefIndex: 6498
{

	// Fields
	public int value__; // 0x0
	public const EAccount.NewbieChoice NewbieChoice_NONE = 0;
	public const EAccount.NewbieChoice NewbieChoice_NEW_PLAYER = 1;
	public const EAccount.NewbieChoice NewbieChoice_FPS_PLAYER = 2;
	public const EAccount.NewbieChoice NewbieChoice_VETERAN = 3;
	public const EAccount.NewbieChoice NewbieChoice_NEEDMOREINFO = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Prefers // TypeDefIndex: 6499
{

	// Fields
	public int value__; // 0x0
	public const EAccount.Prefers Prefers_NONE = 0;
	public const EAccount.Prefers Prefers_DISPLAY_PREGAME_INFO = 1;
	public const EAccount.Prefers Prefers_SHOW_KD = 2;
	public const EAccount.Prefers Prefers_HIDE_MY_LOBBY = 4;
	public const EAccount.Prefers Prefers_HIDE_PERSONAL_INFO = 8;
	public const EAccount.Prefers Prefers_DISABLE_FRIEND_SPECTATE = 16;
	public const EAccount.Prefers Prefers_HIDE_OCCUPATION_INFO = 32;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChoicesType // TypeDefIndex: 6500
{

	// Fields
	public int value__; // 0x0
	public const EAccount.ChoicesType ChoicesType_NONE = 0;
	public const EAccount.ChoicesType ChoicesType_PREGAMESHOW_SHOW_CS_STATS = 1;
	public const EAccount.ChoicesType ChoicesType_PREGAMESHOW_SHOW_BR_STATS = 2;
	public const EAccount.ChoicesType ChoicesType_PREGAMESHOW_SHOW_CS_PEAK_STATS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Choices // TypeDefIndex: 6501
{

	// Fields
	public int value__; // 0x0
	public const EAccount.Choices Choices_NONE = 0;
	public const EAccount.Choices Choices_CS_SHOW_STATS_WINS = 1;
	public const EAccount.Choices Choices_CS_SHOW_STATS_MVP_COUNT = 2;
	public const EAccount.Choices Choices_CS_SHOW_STATS_KILLS = 3;
	public const EAccount.Choices Choices_CS_SHOW_STATS_AVG_DAMAGE = 4;
	public const EAccount.Choices Choices_CS_SHOW_STATS_KDA = 5;
	public const EAccount.Choices Choices_CS_SHOW_STATS_TRI_KILLS = 6;
	public const EAccount.Choices Choices_CS_SHOW_STATS_FOUR_KILLS = 7;
	public const EAccount.Choices Choices_CS_SHOW_STATS_HEAD_SHOT = 8;
	public const EAccount.Choices Choices_CS_SHOW_STATS_RATING_POINTS = 9;
	public const EAccount.Choices Choices_CS_SHOW_STATS_MAX = 100;
	public const EAccount.Choices Choices_BR_SHOW_STATS_KD = 101;
	public const EAccount.Choices Choices_BR_SHOW_STATS_KILLS = 102;
	public const EAccount.Choices Choices_BR_SHOW_STATS_ONE_GAME_MOST_KILLS = 103;
	public const EAccount.Choices Choices_BR_SHOW_STATS_ONE_GAME_MOST_DAMAGE = 104;
	public const EAccount.Choices Choices_BR_SHOW_STATS_WINS = 105;
	public const EAccount.Choices Choices_BR_SHOW_STATS_TOP_10_PERCENT_RATE = 106;
	public const EAccount.Choices Choices_BR_SHOW_STATS_AVG_DAMAGE = 107;
	public const EAccount.Choices Choices_BR_SHOW_STATS_TOP_10_PERCENT_TIMES = 108;
	public const EAccount.Choices Choices_BR_SHOW_STATS_HEAD_SHOT_KILL_RATE = 109;
	public const EAccount.Choices Choices_BR_SHOW_STATS_RATING_POINTS = 110;
	public const EAccount.Choices Choices_BR_SHOW_STATS_MAX_STREAK_GOLD_MEDAL = 111;
	public const EAccount.Choices Choices_BR_SHOW_STATS_MAX_STREAK_SILVER_MEDAL = 112;
	public const EAccount.Choices Choices_BR_SHOW_STATS_MAX = 200;
	public const EAccount.Choices Choices_CS_PEAK_SHOW_STATS_ICONIC_WEAPON = 201;
	public const EAccount.Choices Choices_CS_PEAK_SHOW_STATS_ICONIC_WEAPON_AVG_KILLS = 202;
	public const EAccount.Choices Choices_CS_PEAK_SHOW_STATS_ICONIC_WEAPON_HEADSHOT_KILL_RATE = 203;
	public const EAccount.Choices Choices_CS_PEAK_SHOW_STATS_ICONIC_WEAPON_AVG_DAMAGE = 204;
	public const EAccount.Choices Choices_CS_PEAK_SHOW_STATS_MAX = 300;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MatchMakingSwitchType // TypeDefIndex: 6502
{

	// Fields
	public int value__; // 0x0
	public const EAccount.MatchMakingSwitchType MatchMakingSwitchType_NONE = 0;
	public const EAccount.MatchMakingSwitchType MatchMakingSwitchType_CS_LOADING = 1;
	public const EAccount.MatchMakingSwitchType MatchMakingSwitchType_MAX_LOBBY = 2;
	public const EAccount.MatchMakingSwitchType MatchMakingSwitchType_BR_LOADING = 3;
	public const EAccount.MatchMakingSwitchType MatchMakingSwitchType_METROPOLIS = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BanType // TypeDefIndex: 6503
{

	// Fields
	public int value__; // 0x0
	public const EAccount.BanType BanType_NONE = 0;
	public const EAccount.BanType BanType_RANKING = 1;
	public const EAccount.BanType BanType_GROUP = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerProficiencyType // TypeDefIndex: 6504
{

	// Fields
	public int value__; // 0x0
	public const EAccount.PlayerProficiencyType PlayerProficiencyType_NONE = 0;
	public const EAccount.PlayerProficiencyType PlayerProficiencyType_NEWPLAYER = 1;
	public const EAccount.PlayerProficiencyType PlayerProficiencyType_VETERAN = 2;
	public const EAccount.PlayerProficiencyType PlayerProficiencyType_PREVETERAN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CallSignSrc // TypeDefIndex: 6505
{

	// Fields
	public int value__; // 0x0
	public const EAccount.CallSignSrc CallSignSrc_NONE = 0;
	public const EAccount.CallSignSrc CallSignSrc_WITHOUT = 1;
	public const EAccount.CallSignSrc CallSignSrc_SEARCH_CHAMPIONSHIP = 2;
	public const EAccount.CallSignSrc CallSignSrc_SEARCH_CUP = 3;
	public const EAccount.CallSignSrc CallSignSrc_SEARCH_FRIEND = 4;
	public const EAccount.CallSignSrc CallSignSrc_SEARCH_CHUMMY = 5;
	public const EAccount.CallSignSrc CallSignSrc_GAME_OVER = 6;
	public const EAccount.CallSignSrc CallSignSrc_PERSONAL_SHOW_VIEW = 7;
	public const EAccount.CallSignSrc CallSignSrc_PERSONAL_SHOW_EP = 8;
	public const EAccount.CallSignSrc CallSignSrc_PERSONAL_SHOW_OWNER = 9;
	public const EAccount.CallSignSrc CallSignSrc_BREIF_INFO = 10;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_RECALL = 11;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_PLATFORM = 12;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_REQUEST = 13;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_LIST = 14;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_NTF = 15;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_RECOMMEND = 16;
	public const EAccount.CallSignSrc CallSignSrc_FRIEND_CDT = 17;
	public const EAccount.CallSignSrc CallSignSrc_CLAN_REQUEST = 18;
	public const EAccount.CallSignSrc CallSignSrc_CLAN_MEMBERS = 19;
	public const EAccount.CallSignSrc CallSignSrc_CUP_REQUEST = 20;
	public const EAccount.CallSignSrc CallSignSrc_CUP_MEMBERS = 21;
	public const EAccount.CallSignSrc CallSignSrc_CHAMPIONSHIP_REQUEST = 22;
	public const EAccount.CallSignSrc CallSignSrc_CHAMPIONSHIP_MEMBERS = 23;
	public const EAccount.CallSignSrc CallSignSrc_CHAMPIONSHIP_SEASON = 24;
	public const EAccount.CallSignSrc CallSignSrc_CHUMMY_REQUEST = 25;
	public const EAccount.CallSignSrc CallSignSrc_CHUMMY_LIST = 26;
	public const EAccount.CallSignSrc CallSignSrc_CHUMMY_RECOMMEND_STUDENT = 27;
	public const EAccount.CallSignSrc CallSignSrc_CHUMMY_RECOMMEND_MENTOR = 28;
	public const EAccount.CallSignSrc CallSignSrc_LEADERBOARD_PROFILE = 29;
	public const EAccount.CallSignSrc CallSignSrc_POOLLEADERBOARD_PROFILE = 30;
	public const EAccount.CallSignSrc CallSignSrc_RECENT_VISITORS = 31;
	public const EAccount.CallSignSrc CallSignSrc_LOBBY_POPUP_WINDOW = 32;
	public const EAccount.CallSignSrc CallSignSrc_MATCHMAKING_BLACKLIST = 33;
	public const EAccount.CallSignSrc CallSignSrc_MATCHMAKING_SOCIAL = 34;
	public const EAccount.CallSignSrc CallSignSrc_MATCH_SPECTATION = 35;
	public const EAccount.CallSignSrc CallSignSrc_SOCIAL_TEAM_UP_RECOMMEND = 36;
	public const EAccount.CallSignSrc CallSignSrc_CLAN_INVITE_STRANGERS = 37;
	public const EAccount.CallSignSrc CallSignSrc_SEND_GIFT_NOTIFY = 38;
	public const EAccount.CallSignSrc CallSignSrc_PLAYER_NEARBY = 39;
	public const EAccount.CallSignSrc CallSignSrc_FRESH_PLAYER_RECOMMEND = 40;
	public const EAccount.CallSignSrc CallSignSrc_WORKSHOP_FOLLOWS = 41;
	public const EAccount.CallSignSrc CallSignSrc_STREAMER_ALLOWLIST_SEARCH = 42;
	public const EAccount.CallSignSrc CallSignSrc_STREAMER_ALLOWLIST_LIST = 43;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PunishType // TypeDefIndex: 6506
{

	// Fields
	public int value__; // 0x0
	public const EAccount.PunishType PunishType_NONE = 0;
	public const EAccount.PunishType PunishType_GROUP = 1;
	public const EAccount.PunishType PunishType_RANKING = 2;
	public const EAccount.PunishType PunishType_RESET_RANK = 3;
	public const EAccount.PunishType PunishType_LEADERBOARD = 4;
	public const EAccount.PunishType PunishType_RESET_BR_RANK = 301;
	public const EAccount.PunishType PunishType_RESET_CS_RANK = 302;
	public const EAccount.PunishType PunishType_RESET_PERIODIC_RANK = 303;
	public const EAccount.PunishType PunishType_RESET_HIPPO_CRISIS_RANK = 304;
	public const EAccount.PunishType PunishType_RESET_CS_PEAK = 305;
	public const EAccount.PunishType PunishType_MUTE_MIC = 5;
	public const EAccount.PunishType PunishType_MATCH_BEHAVIOR = 101;
	public const EAccount.PunishType PunishType_CHAT_MSG_REPORT = 102;
	public const EAccount.PunishType PunishType_VOICE_DETECTING = 103;
	public const EAccount.PunishType PunishType_BAN_FRIEND_ADDING = 104;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExternalIconStatus // TypeDefIndex: 6507
{

	// Fields
	public int value__; // 0x0
	public const EAccount.ExternalIconStatus ExternalIconStatus_NONE = 0;
	public const EAccount.ExternalIconStatus ExternalIconStatus_NOT_IN_USE = 1;
	public const EAccount.ExternalIconStatus ExternalIconStatus_IN_USE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ExternalIconShowType // TypeDefIndex: 6508
{

	// Fields
	public int value__; // 0x0
	public const EAccount.ExternalIconShowType ExternalIconShowType_NONE = 0;
	public const EAccount.ExternalIconShowType ExternalIconShowType_FRIEND = 1;
	public const EAccount.ExternalIconShowType ExternalIconShowType_ALL = 2;
}
