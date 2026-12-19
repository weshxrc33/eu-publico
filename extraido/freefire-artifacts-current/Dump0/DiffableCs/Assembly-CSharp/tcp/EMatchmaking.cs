// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EMatchmaking // TypeDefIndex: 1974
{

	// Methods

	// RVA: 0x220A5C0 Offset: 0x220A5C0 VA: 0x220A5C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1969
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.Proto Proto_NONE = 0;
	public const EMatchmaking.Proto Proto_START = 1;
	public const EMatchmaking.Proto Proto_CANCEL = 2;
	public const EMatchmaking.Proto Proto_GROUPSTART = 3;
	public const EMatchmaking.Proto Proto_GROUPCANCEL = 4;
	public const EMatchmaking.Proto Proto_MATCHMAKINGSUSS_NTF = 5;
	public const EMatchmaking.Proto Proto_DROPMATCH = 6;
	public const EMatchmaking.Proto Proto_GAMEOPENINGINFO = 7;
	public const EMatchmaking.Proto Proto_CHECKINGAMEPLAYER = 8;
	public const EMatchmaking.Proto Proto_CLEARINGAMEPLAYER = 9;
	public const EMatchmaking.Proto Proto_ANTIADDICTION_NFT = 10;
	public const EMatchmaking.Proto Proto_START_NTF = 11;
	public const EMatchmaking.Proto Proto_STOP_NTF = 14;
	public const EMatchmaking.Proto Proto_RANKING_BANNED = 15;
	public const EMatchmaking.Proto Proto_TEAMMATE_RANKING_BANNED = 16;
	public const EMatchmaking.Proto Proto_CDT_HACKER_NTF = 17;
	public const EMatchmaking.Proto Proto_GETMATCHMAKINGINFO = 18;
	public const EMatchmaking.Proto Proto_PUNISHINGAMEPLAYER = 19;
	public const EMatchmaking.Proto Proto_BROADCASTGAMESERVERSTATUS = 20;
	public const EMatchmaking.Proto Proto_ADMINGETROOMINFOBYROOMID = 21;
	public const EMatchmaking.Proto Proto_ADMINGETGROUPSTATUSBYGROUPID = 22;
	public const EMatchmaking.Proto Proto_SPECTATE = 23;
	public const EMatchmaking.Proto Proto_ADMINGETGAMESERVERSTATUS = 24;
	public const EMatchmaking.Proto Proto_ADMINDEBUGMATCHMAKING = 25;
	public const EMatchmaking.Proto Proto_ADMINMOCKMATCHMAKINGV2 = 26;
	public const EMatchmaking.Proto Proto_INVITESOCIAL = 27;
	public const EMatchmaking.Proto Proto_INVITESOCIAL_NTF = 28;
	public const EMatchmaking.Proto Proto_ACCEPTSOCIAL = 29;
	public const EMatchmaking.Proto Proto_JOINSOCIAL = 30;
	public const EMatchmaking.Proto Proto_SOCIALPLAYER_REACHMAXCNT_NTF = 31;
	public const EMatchmaking.Proto Proto_SOCIALMATCHMAKINGSTART = 32;
	public const EMatchmaking.Proto Proto_SOCIAL_REFUSESOCIALINVITE = 33;
	public const EMatchmaking.Proto Proto_SOCIAL_REFUSESOCIALINVITENTF = 34;
	public const EMatchmaking.Proto Proto_ADMINTOGGLEDISABLEAIGAME = 35;
	public const EMatchmaking.Proto Proto_GETMAPVERSIONDESC = 36;
	public const EMatchmaking.Proto Proto_ADMIN_MODIFY_GSKOLWHITELIST = 37;
	public const EMatchmaking.Proto Proto_UPDATEPREGROUPINFO = 38;
	public const EMatchmaking.Proto Proto_UPDATE_UGC_SOCIALURL_NTF = 39;
	public const EMatchmaking.Proto Proto_ACCEPTSOCIALHALLLONEWOLF_NTF = 40;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_CLOTHES = 41;
	public const EMatchmaking.Proto Proto_SOCIALHALL_SELECT_PROFILE = 42;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_GAME_BAG_SHOW = 43;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_EMOTE = 44;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_HEAD_PIC = 45;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_BANNER = 46;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_SLOTS = 47;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_RANDOM_SLOT = 48;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_SHOW = 49;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_COLLECTION_ACTIONS = 50;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_PIN = 51;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_RANDOM_SKINS = 52;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_SUPER_EMOTE = 53;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CLAIMED_DANCE_TITLE = 54;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CHOOSE_TITLE = 55;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_ARENA_INFO = 56;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_DANCE_INFO = 57;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_COLLECTION_CUSTOM_LIST = 58;
	public const EMatchmaking.Proto Proto_SOCIALHALL_MODIFY_NICKNAME = 59;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_SHARED_SET = 60;
	public const EMatchmaking.Proto Proto_SOCIALHALL_PRIVILEGE_ITEM_UPDATE = 61;
	public const EMatchmaking.Proto Proto_SOCIALHALL_CLAIMED_ARENA_TITLE = 62;
	public const EMatchmaking.Proto Proto_SOCIALHALL_UPDATE_EP_STATUS = 63;
	public const EMatchmaking.Proto Proto_ADMIN_SET_PLAYER_GS_BEHAVIOR_LOG = 64;
	public const EMatchmaking.Proto Proto_GM_START_MATCHMAKING = 65;
	public const EMatchmaking.Proto Proto_GM_CANCEL_RANDOM_MATCHMAKING = 66;
	public const EMatchmaking.Proto Proto_GM_MATCHMAKING_START_NTF = 67;
	public const EMatchmaking.Proto Proto_GM_MATCHMAKING_STOP_NTF = 68;
	public const EMatchmaking.Proto Proto_GM_MATCHMAKINGSUSS_NTF = 69;
	public const EMatchmaking.Proto Proto_GROUP_TRY_CANCEL = 70;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1970
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.ErrCode ErrCode_SUSS = 0;
	public const EMatchmaking.ErrCode ErrCode_ALREADYINMATCHMAKING = 1;
	public const EMatchmaking.ErrCode ErrCode_CREATEPLAYERFAIL = 2;
	public const EMatchmaking.ErrCode ErrCode_JOINSINGLEPOOLFAIL = 3;
	public const EMatchmaking.ErrCode ErrCode_JOINMULTIPOOLFAIL = 4;
	public const EMatchmaking.ErrCode ErrCode_NOGAMESERVERAVAILABLE = 5;
	public const EMatchmaking.ErrCode ErrCode_INITMATCHFAIL = 6;
	public const EMatchmaking.ErrCode ErrCode_LOGINGAMESERVERTIMEOUT = 7;
	public const EMatchmaking.ErrCode ErrCode_MMTIMEOUT = 8;
	public const EMatchmaking.ErrCode ErrCode_NOSUCHPOOL = 9;
	public const EMatchmaking.ErrCode ErrCode_MAPNOTOPEN = 10;
	public const EMatchmaking.ErrCode ErrCode_INVALIDRANDOMMAPCONFIG = 11;
	public const EMatchmaking.ErrCode ErrCode_RANKINGMATCHLEVELLIMIT = 12;
	public const EMatchmaking.ErrCode ErrCode_NOTQUALIFIEDFORFREEWTA = 13;
	public const EMatchmaking.ErrCode ErrCode_INVALIDWTACURRENCYTYPE = 14;
	public const EMatchmaking.ErrCode ErrCode_NOTENOUGHMONEYFORWTA = 15;
	public const EMatchmaking.ErrCode ErrCode_NEGATIVEGEMS = 16;
	public const EMatchmaking.ErrCode ErrCode_ANTIADDICTIONBAN = 17;
	public const EMatchmaking.ErrCode ErrCode_NOTQUALIFIEDFORCHAMP = 18;
	public const EMatchmaking.ErrCode ErrCode_MAPINVALIDFORSOMEMEMBERS = 20;
	public const EMatchmaking.ErrCode ErrCode_EMULATORNOTQUALIFIED = 21;
	public const EMatchmaking.ErrCode ErrCode_EMULATORRECONNNOTQUALIFIED = 22;
	public const EMatchmaking.ErrCode ErrCode_CSRANKINGBANNED = 23;
	public const EMatchmaking.ErrCode ErrCode_RANKINGMATCHREGISTERTIMELIMIT = 24;
	public const EMatchmaking.ErrCode ErrCode_INVALIDMATCHMODE = 25;
	public const EMatchmaking.ErrCode ErrCode_NOTQUALIFIEDFORCUP = 26;
	public const EMatchmaking.ErrCode ErrCode_EXISTNOTMAXCLIENT = 28;
	public const EMatchmaking.ErrCode ErrCode_INVALIDGAMEMODE = 29;
	public const EMatchmaking.ErrCode ErrCode_PLAYERISNOTCAPTAIN = 30;
	public const EMatchmaking.ErrCode ErrCode_MEMBERISALREADYINMATCHMAKING = 32;
	public const EMatchmaking.ErrCode ErrCode_CREATEMEMBERFAIL = 33;
	public const EMatchmaking.ErrCode ErrCode_EMULATORMMTIMEOUT = 35;
	public const EMatchmaking.ErrCode ErrCode_INVALIDWORKSHOPCODE = 36;
	public const EMatchmaking.ErrCode ErrCode_HACKERRECONNECTNOTQUALIFIED = 37;
	public const EMatchmaking.ErrCode ErrCode_NOTQUALIFIEDMODELIMITLEVEL = 38;
	public const EMatchmaking.ErrCode ErrCode_WORKSHOPCODEUPDATED = 39;
	public const EMatchmaking.ErrCode ErrCode_INVALIDCREDITSCORE = 40;
	public const EMatchmaking.ErrCode ErrCode_SOMEONEDIDNOTDOWNLOADMAP = 41;
	public const EMatchmaking.ErrCode ErrCode_WAITINGGSREADYTIMEOUT = 42;
	public const EMatchmaking.ErrCode ErrCode_FETCHINGWORKSHOPINFOFAILS = 43;
	public const EMatchmaking.ErrCode ErrCode_DIFFICULTYNOTUNLOCKED = 44;
	public const EMatchmaking.ErrCode ErrCode_INMATCHMAKINGNONE = 45;
	public const EMatchmaking.ErrCode ErrCode_SPECIALMODERANKLIMIT = 46;
	public const EMatchmaking.ErrCode ErrCode_GUILDWARLIMIT = 47;
	public const EMatchmaking.ErrCode ErrCode_CERTAINRANKMAPLIMIT = 48;
	public const EMatchmaking.ErrCode ErrCode_HACKERSPECTATE = 49;
	public const EMatchmaking.ErrCode ErrCode_DISABLESPECTATE = 50;
	public const EMatchmaking.ErrCode ErrCode_SPECTATEPLAYERNOTINGAME = 51;
	public const EMatchmaking.ErrCode ErrCode_SPECTATORNUMLIMIT = 52;
	public const EMatchmaking.ErrCode ErrCode_UNABLECROSSREGION = 53;
	public const EMatchmaking.ErrCode ErrCode_CROSSPLATFORMRECONNECTIONNOTQUALIFIED = 54;
	public const EMatchmaking.ErrCode ErrCode_EMULATORSPECTATE = 55;
	public const EMatchmaking.ErrCode ErrCode_SPECTATEPLAYERINHACKERPOOL = 56;
	public const EMatchmaking.ErrCode ErrCode_SPECTATEPLAYERINEMULATORPOOL = 57;
	public const EMatchmaking.ErrCode ErrCode_GENERATEMMID = 58;
	public const EMatchmaking.ErrCode ErrCode_INVITERNOTINSOCIALAREA = 59;
	public const EMatchmaking.ErrCode ErrCode_INVALIDSOCIALAREA = 60;
	public const EMatchmaking.ErrCode ErrCode_JOINSOCIALAREAFAILED = 61;
	public const EMatchmaking.ErrCode ErrCode_PLAYERNOTINSOCIAL = 62;
	public const EMatchmaking.ErrCode ErrCode_SOCIALPLAYERSNOTINSAMEGROUP = 63;
	public const EMatchmaking.ErrCode ErrCode_SOCIALFORBIDJOINTIME = 64;
	public const EMatchmaking.ErrCode ErrCode_SOCIALCAPACITYLIMITED = 65;
	public const EMatchmaking.ErrCode ErrCode_ALREADYINSAMESOCIALAREA = 66;
	public const EMatchmaking.ErrCode ErrCode_TOURNAMENTLIMIT = 67;
	public const EMatchmaking.ErrCode ErrCode_HIPPOCRISISVALUELIMIT = 68;
	public const EMatchmaking.ErrCode ErrCode_REFRESHHIPPOCRISISINFOFAILED = 69;
	public const EMatchmaking.ErrCode ErrCode_HIPPOCRISISINGAMESERVER = 70;
	public const EMatchmaking.ErrCode ErrCode_GUILDWARBANNED = 71;
	public const EMatchmaking.ErrCode ErrCode_TOURNAMENTBANNED = 72;
	public const EMatchmaking.ErrCode ErrCode_INVALIDMAPVERSION = 73;
	public const EMatchmaking.ErrCode ErrCode_CREDITPUNISHMATCHBEHAVIOR = 74;
	public const EMatchmaking.ErrCode ErrCode_HIPPOCRISISBAGCAPACITY = 75;
	public const EMatchmaking.ErrCode ErrCode_CSPEAKHACKERBANNED = 76;
	public const EMatchmaking.ErrCode ErrCode_CSPEAKNOTQUALIFIED = 77;
	public const EMatchmaking.ErrCode ErrCode_CSPEAKINVALID = 78;
	public const EMatchmaking.ErrCode ErrCode_GAMEMODEPLAYCOUNTEXCEEDED = 79;
	public const EMatchmaking.ErrCode ErrCode_UGC_SOCIAL_URL_NOT_MATCH = 80;
	public const EMatchmaking.ErrCode ErrCode_INVALIDUGCSOCIALURL = 81;
	public const EMatchmaking.ErrCode ErrCode_JOINSOCIALNOTFRIEND = 82;
	public const EMatchmaking.ErrCode ErrCode_GM_UNSUPPORTED_ENTRY_TYPE = 83;
	public const EMatchmaking.ErrCode ErrCode_GM_NOT_GM = 84;
	public const EMatchmaking.ErrCode ErrCode_GM_ALREADY_IN_MATCHMAKING = 85;
	public const EMatchmaking.ErrCode ErrCode_GM_CREATE_PLAYER_FAIL = 86;
	public const EMatchmaking.ErrCode ErrCode_ANTIHACK = 87;
	public const EMatchmaking.ErrCode ErrCode_GM_TARGET_NOT_IN_GAME = 88;
	public const EMatchmaking.ErrCode ErrCode_GM_INVALID_TARGET = 89;
	public const EMatchmaking.ErrCode ErrCode_GM_ROOM_ALREADY_HAS_GM = 90;
	public const EMatchmaking.ErrCode ErrCode_GM_UNSUPPORTED_MODE = 91;
	public const EMatchmaking.ErrCode ErrCode_GM_TARGET_IN_BOT_GAME = 92;
	public const EMatchmaking.ErrCode ErrCode_GM_TARGET_RANK_TOO_LOW = 93;
	public const EMatchmaking.ErrCode ErrCode_GM_MATCH_NOT_FOUND = 94;
	public const EMatchmaking.ErrCode ErrCode_GM_MATCH_NOT_JOINABLE = 95;
	public const EMatchmaking.ErrCode ErrCode_GM_ALREADY_IN_MATCH = 97;
	public const EMatchmaking.ErrCode ErrCode_GM_MATCH_IN_BOT_GAME = 98;
	public const EMatchmaking.ErrCode ErrCode_GM_MATCH_RANK_TOO_LOW = 99;
	public const EMatchmaking.ErrCode ErrCode_GM_NO_ONGOING_MATCH = 100;
	public const EMatchmaking.ErrCode ErrCode_GM_IN_HACKER_POOL = 101;
	public const EMatchmaking.ErrCode ErrCode_INVITEEINSTREAMERMODE = 102;
	public const EMatchmaking.ErrCode ErrCode_INVITEE_IN_GAMEMASTER = 103;
	public const EMatchmaking.ErrCode ErrCode_INVALIED_INVITEE_PRESENCE = 104;
	public const EMatchmaking.ErrCode ErrCode_GM_MATCHMAKING_TIMEOUT = 105;
	public const EMatchmaking.ErrCode ErrCode_GM_SWITCH_NOT_OPEN = 106;
	public const EMatchmaking.ErrCode ErrCode_GM_NO_MAP = 107;
	public const EMatchmaking.ErrCode ErrCode_GM_INVALID_MAP_VERSION = 108;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerState // TypeDefIndex: 1971
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.PlayerState PlayerState_MATCHMAKING = 0;
	public const EMatchmaking.PlayerState PlayerState_LOADING = 1;
	public const EMatchmaking.PlayerState PlayerState_INGAME = 2;
	public const EMatchmaking.PlayerState PlayerState_INGAME_CAN_RECONNECT = 3;
	public const EMatchmaking.PlayerState PlayerState_WAITING_GS_READY = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LevelVisualStyle // TypeDefIndex: 1972
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.LevelVisualStyle LevelVisualStyle_NORMAL = 0;
	public const EMatchmaking.LevelVisualStyle LevelVisualStyle_NIGHT = 1;
	public const EMatchmaking.LevelVisualStyle LevelVisualStyle_SNOW = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum JoinSocialReason // TypeDefIndex: 1973
{

	// Fields
	public int value__; // 0x0
	public const EMatchmaking.JoinSocialReason JoinSocialReason_TEAMMATE = 0;
	public const EMatchmaking.JoinSocialReason JoinSocialReason_FRIEND = 1;
}
