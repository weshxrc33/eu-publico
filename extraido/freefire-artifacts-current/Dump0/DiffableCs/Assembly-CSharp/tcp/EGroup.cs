// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EGroup // TypeDefIndex: 1798
{

	// Methods

	// RVA: 0x2202730 Offset: 0x2202730 VA: 0x2202730
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 1781
{

	// Fields
	public int value__; // 0x0
	public const EGroup.Proto Proto_NONE = 0;
	public const EGroup.Proto Proto_CREATE = 1;
	public const EGroup.Proto Proto_INVITE = 2;
	public const EGroup.Proto Proto_INVITE_NTF = 3;
	public const EGroup.Proto Proto_ACCEPT = 4;
	public const EGroup.Proto Proto_REFUSE = 5;
	public const EGroup.Proto Proto_JOIN_NTF = 6;
	public const EGroup.Proto Proto_LEAVE = 7;
	public const EGroup.Proto Proto_LEAVE_NTF = 8;
	public const EGroup.Proto Proto_START = 9;
	public const EGroup.Proto Proto_START_NTF = 10;
	public const EGroup.Proto Proto_STOP = 11;
	public const EGroup.Proto Proto_STOP_NTF = 12;
	public const EGroup.Proto Proto_DISMISS_NTF = 13;
	public const EGroup.Proto Proto_GROUPINFO = 14;
	public const EGroup.Proto Proto_READY = 15;
	public const EGroup.Proto Proto_READY_NTF = 16;
	public const EGroup.Proto Proto_CHANGE = 17;
	public const EGroup.Proto Proto_CHANGE_NTF = 18;
	public const EGroup.Proto Proto_JOINROOM = 19;
	public const EGroup.Proto Proto_SPECTATEROOM = 20;
	public const EGroup.Proto Proto_SHOWEMOTE = 21;
	public const EGroup.Proto Proto_SHOWEMOTE_NTF = 22;
	public const EGroup.Proto Proto_SHOWPETACTION = 23;
	public const EGroup.Proto Proto_SHOWPETACTION_NTF = 24;
	public const EGroup.Proto Proto_CHECKPLAYER = 25;
	public const EGroup.Proto Proto_ANTIADDICTION_NFT = 26;
	public const EGroup.Proto proto_TEAMMATEHEATING_NFT = 27;
	public const EGroup.Proto Proto_CHANGEMAP_NTF = 28;
	public const EGroup.Proto Proto_CHANGEAVAILABLEMAPS = 29;
	public const EGroup.Proto Proto_CHANGEAVAILABLEMAPS_NTF = 30;
	public const EGroup.Proto Proto_GETGROUPCODE = 31;
	public const EGroup.Proto Proto_GETGROUPCODE_NTF = 32;
	public const EGroup.Proto Proto_JOIN = 33;
	public const EGroup.Proto Proto_JOINREQUEST_NTF = 34;
	public const EGroup.Proto Proto_KICKOUT = 35;
	public const EGroup.Proto Proto_CHANGEPUBPVT = 36;
	public const EGroup.Proto Proto_CHANGEPUBPVT_NTF = 37;
	public const EGroup.Proto Proto_ACCEPTJOIN = 38;
	public const EGroup.Proto Proto_CSRANKINGBAN_NTF = 39;
	public const EGroup.Proto Proto_GROUPBAN_NTF = 40;
	public const EGroup.Proto Proto_RANKINGBAN_NTF = 41;
	public const EGroup.Proto Proto_SYNCPATCHOPTIONALRESSTATUS = 42;
	public const EGroup.Proto Proto_SYNCPATCHOPTIONALRESSTATUS_NTF = 43;
	public const EGroup.Proto Proto_ACCEPTJOIN_NTF = 44;
	public const EGroup.Proto Proto_START_ROOM_MATCHMAKING = 45;
	public const EGroup.Proto Proto_STOP_ROOM_MATCHMAKING = 46;
	public const EGroup.Proto Proto_START_ROOM_MATCHMAKING_NTF = 47;
	public const EGroup.Proto Proto_STOP_ROOM_MATCHMAKING_NTF = 48;
	public const EGroup.Proto Proto_CREATE_ROOM = 49;
	public const EGroup.Proto Proto_REFUSE_NTF = 50;
	public const EGroup.Proto Proto_REMIND = 51;
	public const EGroup.Proto Proto_REMINDEE_NTF = 52;
	public const EGroup.Proto Proto_REMINDER_NTF = 53;
	public const EGroup.Proto Proto_CHECKINGROUPPLAYER = 54;
	public const EGroup.Proto Proto_MIGRATE_GROUP = 55;
	public const EGroup.Proto Proto_MIGRATE_GROUP_NTF = 56;
	public const EGroup.Proto Proto_TRANSFER_LEADER = 57;
	public const EGroup.Proto Proto_TRANSFER_LEADER_NTF = 58;
	public const EGroup.Proto Proto_TEAMINGRANKLIMIT_NTF = 59;
	public const EGroup.Proto Proto_CREDITPUNISH_NTF = 60;
	public const EGroup.Proto Proto_RESERVATIONSHOW_ACCEPT = 61;
	public const EGroup.Proto Proto_RESERVATIONSHOW_REMOVE = 62;
	public const EGroup.Proto Proto_RESERVATIONSHOW_NTF = 63;
	public const EGroup.Proto Proto_SHOWDOUBLEEMOTE = 64;
	public const EGroup.Proto Proto_SHOWDOUBLEEMOTE_NTF = 65;
	public const EGroup.Proto Proto_RECRUIT = 66;
	public const EGroup.Proto Proto_GET_RECRUIT_LIST = 67;
	public const EGroup.Proto Proto_RECRUIT_LIST_NTF = 68;
	public const EGroup.Proto Proto_RECRUIT_QUICK_JOIN = 69;
	public const EGroup.Proto Proto_RECRUIT_STOP = 70;
	public const EGroup.Proto Proto_RECRUIT_NTF = 71;
	public const EGroup.Proto Proto_RECRUIT_GET_INFO = 72;
	public const EGroup.Proto Proto_RECRUIT_STOP_NTF = 73;
	public const EGroup.Proto Proto_SHOWBOOYAHDAY24B_DIMENSION = 74;
	public const EGroup.Proto Proto_SHOWBOOYAHDAY24B_DIMENSION_NTF = 75;
	public const EGroup.Proto Proto_HIPPO_EQUIP_INFO = 76;
	public const EGroup.Proto Proto_APPLY_SET_SHARE = 77;
	public const EGroup.Proto Proto_APPLY_SET_SHARE_NTF = 78;
	public const EGroup.Proto Proto_APPROVE_SET_SHARE_APPLY = 79;
	public const EGroup.Proto Proto_APPROVE_SET_SHARE_APPLY_NTF = 80;
	public const EGroup.Proto Proto_OFFER_SET_SHARE = 81;
	public const EGroup.Proto Proto_OFFER_SET_SHARE_NTF = 82;
	public const EGroup.Proto Proto_ACCEPT_SET_SHARE_OFFER = 83;
	public const EGroup.Proto Proto_ACCEPT_SET_SHARE_OFFER_NTF = 84;
	public const EGroup.Proto Proto_TAKE_OFF_SET_SHARE = 85;
	public const EGroup.Proto Proto_TAKE_OFF_SET_SHARE_NTF = 86;
	public const EGroup.Proto Proto_CREDIT_PUNISH_OTHER_NTF = 87;
	public const EGroup.Proto Proto_SHOW_TRANSFORM_EMOTE = 88;
	public const EGroup.Proto Proto_SHOW_TRANSFORM_EMOTE_NTF = 89;
	public const EGroup.Proto Proto_SHOW_SF50B_CAREER_EMOTE = 90;
	public const EGroup.Proto Proto_SHOW_SF50B_CAREER_EMOTE_NTF = 91;
	public const EGroup.Proto Proto_LW_PLAYER_LOGOUT_GAMESERVER_NTF = 92;
	public const EGroup.Proto Proto_MIGRATE_MEMBERS = 93;
	public const EGroup.Proto Proto_MERGE_NTF = 94;
	public const EGroup.Proto Proto_MERGE_SUCCESS_NTF = 95;
	public const EGroup.Proto Proto_CHANGE_DISPLAY_STATE = 96;
	public const EGroup.Proto Proto_CHANGE_DISPLAY_STATE_NTF = 97;
	public const EGroup.Proto Proto_SPECTATE = 98;
	public const EGroup.Proto Proto_CHANGE_UGC_SOCIAL_URL = 99;
	public const EGroup.Proto Proto_GET_NEWBIE_RECRUIT_TEAM = 100;
	public const EGroup.Proto Proto_NEWBIE_RECRUIT_TEAM_NTF = 101;
	public const EGroup.Proto Proto_JOIN_HACKER_GROUP = 102;
	public const EGroup.Proto Proto_RECRUIT_HANGUP_REPORT = 103;
	public const EGroup.Proto Proto_ACCOUNT_RECRUIT_BANNED = 104;
	public const EGroup.Proto Proto_RECRUIT_REMOVED_NTF = 105;
	public const EGroup.Proto Proto_CHANGE_WORKSHOP_MAP_VERSIONS = 106;
	public const EGroup.Proto Proto_CHANGE_WORKSHOP_MAP_VERSIONS_NTF = 107;
	public const EGroup.Proto Proto_QUICK_JOIN_ROOM = 108;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 1782
{

	// Fields
	public int value__; // 0x0
	public const EGroup.ErrCode ErrCode_SUSS = 0;
	public const EGroup.ErrCode ErrCode_GROUPEXISTED = 1;
	public const EGroup.ErrCode ErrCode_NOGROUP = 2;
	public const EGroup.ErrCode ErrCode_ALREADYINVITED = 3;
	public const EGroup.ErrCode ErrCode_NOTINVITED = 4;
	public const EGroup.ErrCode ErrCode_REACHMAXINVITEE = 5;
	public const EGroup.ErrCode ErrCode_ALREADYINGROUP = 6;
	public const EGroup.ErrCode ErrCode_NOTINGROUP = 7;
	public const EGroup.ErrCode ErrCode_REACHMAXMEMBER = 8;
	public const EGroup.ErrCode ErrCode_GROUPINGAME = 9;
	public const EGroup.ErrCode ErrCode_GROUPNOTINGAME = 10;
	public const EGroup.ErrCode ErrCode_CANNOTINVITESELF = 11;
	public const EGroup.ErrCode ErrCode_CANNOTINVITEOTHERREGION = 12;
	public const EGroup.ErrCode ErrCode_GROUPNOTREADY = 13;
	public const EGroup.ErrCode ErrCode_INVALIDGROUPMODE = 14;
	public const EGroup.ErrCode ErrCode_AUTOGROUPTIMEOUT = 15;
	public const EGroup.ErrCode ErrCode_NOSUCHPOOL = 16;
	public const EGroup.ErrCode ErrCode_CREATEGROUPFAIL = 17;
	public const EGroup.ErrCode ErrCode_INVALIDRANDOMMAPCONFIG = 18;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYINGROUP = 19;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYINROOM = 20;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYINGAME = 21;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYOFFLINE = 22;
	public const EGroup.ErrCode ErrCode_INVALIDEMOTE = 23;
	public const EGroup.ErrCode ErrCode_RANKINGMATCHLEVELLIMIT = 24;
	public const EGroup.ErrCode ErrCode_NEGATIVEGEMS = 25;
	public const EGroup.ErrCode ErrCode_ANTIADDICTIONBAN = 26;
	public const EGroup.ErrCode ErrCode_NOTCHAMPIONTEAMMEMBER = 27;
	public const EGroup.ErrCode ErrCode_INVITERNOTINGROUP = 28;
	public const EGroup.ErrCode ErrCode_INVALIDCHAMPIONTEAM = 29;
	public const EGroup.ErrCode ErrCode_NOTQUALIFIEDFORCHAMP = 30;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYINTRAINING = 31;
	public const EGroup.ErrCode ErrCode_NOTQUALIFIEDFORTRAIN = 32;
	public const EGroup.ErrCode ErrCode_MAPINVALIDFORSOMEMEMBERS = 33;
	public const EGroup.ErrCode ErrCode_NOTQUALIFIEDFORGENGROUPCODE = 34;
	public const EGroup.ErrCode ErrCode_NOTQUALIFIEDFORUSEGROUPCODE = 35;
	public const EGroup.ErrCode ErrCode_NOAVAILABLEGROUPCODE = 36;
	public const EGroup.ErrCode ErrCode_NOTGROUPCAPTAIN = 37;
	public const EGroup.ErrCode ErrCode_DIFFERENTGROUPS = 38;
	public const EGroup.ErrCode ErrCode_ALREADYINMATCHMAKING = 39;
	public const EGroup.ErrCode ErrCode_CANNOTJOINSELF = 40;
	public const EGroup.ErrCode ErrCode_CANNOTJOINOTHERREGION = 41;
	public const EGroup.ErrCode ErrCode_JOINNONEXISTENTGROUP = 42;
	public const EGroup.ErrCode ErrCode_PRIVATEGROUP = 43;
	public const EGroup.ErrCode ErrCode_CANNOTKICKSELF = 44;
	public const EGroup.ErrCode ErrCode_CREATEPLAYERFAIL = 45;
	public const EGroup.ErrCode ErrCode_SELFNOTREADY = 46;
	public const EGroup.ErrCode ErrCode_JOINERALREADYINGROUP = 47;
	public const EGroup.ErrCode ErrCode_CSRANKINGBANNED = 48;
	public const EGroup.ErrCode ErrCode_RANKINGMATCHREGISTERTIMELIMIT = 49;
	public const EGroup.ErrCode ErrCode_GROUPSECRETCODENOTMATCH = 50;
	public const EGroup.ErrCode ErrCode_GROUPNOTIDLEFORBIDCHANGEMODE = 51;
	public const EGroup.ErrCode ErrCode_NOTQUALIFIEDFORCUP = 52;
	public const EGroup.ErrCode ErrCode_INVALIDCUPTEAM = 53;
	public const EGroup.ErrCode ErrCode_NOTCUPTEAMMEMBER = 54;
	public const EGroup.ErrCode ErrCode_INVALIDWORKSHOPCODE = 56;
	public const EGroup.ErrCode ErrCode_INVALIDCREDITSCORE = 57;
	public const EGroup.ErrCode ErrCode_SOMEONEDIDNOTDOWNLOADMAP = 58;
	public const EGroup.ErrCode ErrCode_PLAYERMAPINVALID = 59;
	public const EGroup.ErrCode ErrCode_KICKEDPLAYER = 60;
	public const EGroup.ErrCode ErrCode_INVALIDINVITE = 61;
	public const EGroup.ErrCode ErrCode_TEAMINGRANKRULELIMIT = 62;
	public const EGroup.ErrCode ErrCode_INVITEEALREADYINSOCIALAREA = 63;
	public const EGroup.ErrCode ErrCode_GROUPISNOTIDLE = 64;
	public const EGroup.ErrCode ErrCode_NOTGROUPLEADER = 65;
	public const EGroup.ErrCode ErrCode_NOTINROOMMATCHMAKING = 66;
	public const EGroup.ErrCode ErrCode_ALREADYINROOM = 67;
	public const EGroup.ErrCode ErrCode_INVITEEINMATCHMAKING = 68;
	public const EGroup.ErrCode ErrCode_REMINDEENOTINGROUP = 69;
	public const EGroup.ErrCode ErrCode_SelectBuildSystemInGame = 70;
	public const EGroup.ErrCode ErrCode_HACKERCANNOTJOINGROUP = 71;
	public const EGroup.ErrCode ErrCode_CANNOTJOINHACKERGROUP = 72;
	public const EGroup.ErrCode ErrCode_HACKERCANNOTINVITE = 73;
	public const EGroup.ErrCode ErrCode_TARGETNOTINGROUP = 74;
	public const EGroup.ErrCode ErrCode_MIGRAGEGROUPFAIL = 75;
	public const EGroup.ErrCode ErrCode_GROUPISFROZEN = 76;
	public const EGroup.ErrCode ErrCode_LEAVEORIGINALGROUPFAILED = 77;
	public const EGroup.ErrCode ErrCode_GROUPHASCANDIDATE = 78;
	public const EGroup.ErrCode ErrCode_OTHERPLAYERNOGROUP = 79;
	public const EGroup.ErrCode ErrCode_GUILDWARINVALID = 80;
	public const EGroup.ErrCode ErrCode_INVALIDREQUESTER = 81;
	public const EGroup.ErrCode ErrCode_DOUBLEEMOTEINVITERNOTINGROUP = 82;
	public const EGroup.ErrCode ErrCode_DOUBLEEMOTEINVITEENOTINGROUP = 83;
	public const EGroup.ErrCode ErrCode_RECRUITMEMBERNOTALLOWPOST = 84;
	public const EGroup.ErrCode ErrCode_RECRUITREACHMAXTAGNUM = 85;
	public const EGroup.ErrCode ErrCode_RECRUITTAGIDNOTFOUND = 86;
	public const EGroup.ErrCode ErrCode_RECRUITINVALIDRANKLIMIT = 87;
	public const EGroup.ErrCode ErrCode_RECRUITNOTOPEN = 88;
	public const EGroup.ErrCode ErrCode_RECRUITQUICKJOINFAILED = 89;
	public const EGroup.ErrCode ErrCode_RECRUITMEMBERNOTALLOWSTOP = 90;
	public const EGroup.ErrCode ErrCode_RECRUITGROUPMODESOLO = 91;
	public const EGroup.ErrCode ErrCode_RECRUITINVALIDGROUPSTATE = 92;
	public const EGroup.ErrCode ErrCode_ACCEPTINVITEINVALIDRECRUITCODE = 93;
	public const EGroup.ErrCode ErrCode_RECRUITTEAMNOTFOUND = 94;
	public const EGroup.ErrCode ErrCode_RECRUITQUICKJOINCUP = 95;
	public const EGroup.ErrCode ErrCode_INVITEEINDONOTDISTURB = 96;
	public const EGroup.ErrCode ErrCode_INVITEEINMATCHMAKINGBLACKLIST = 97;
	public const EGroup.ErrCode ErrCode_INVITERINMATCHMAKINGBLACKLIST = 98;
	public const EGroup.ErrCode ErrCode_UNAVAILABLEGAMEMODE = 99;
	public const EGroup.ErrCode ErrCode_HIPPOCRISISINGAMESERVER = 100;
	public const EGroup.ErrCode ErrCode_TOURNAMENTINVALID = 101;
	public const EGroup.ErrCode ErrCode_INVALIDGROUPQRCODE = 102;
	public const EGroup.ErrCode ErrCode_CANNOTSHARETOSELF = 103;
	public const EGroup.ErrCode ErrCode_SHARERPRIVILEGEINVALID = 104;
	public const EGroup.ErrCode ErrCode_SHAREENOREMAINTIMES = 105;
	public const EGroup.ErrCode ErrCode_REQUESTSHARETOOFREQUENTLY = 106;
	public const EGroup.ErrCode ErrCode_SHARERISWEARINGSHAREDSET = 107;
	public const EGroup.ErrCode ErrCode_INVALIDSHAREREQUEST = 108;
	public const EGroup.ErrCode ErrCode_INVALIDMAPVERSION = 109;
	public const EGroup.ErrCode ErrCode_CREDITPUNISHMATCHBEHAVIOR = 110;
	public const EGroup.ErrCode ErrCode_HIPPOCRISISBAGCAPACITY = 111;
	public const EGroup.ErrCode ErrCode_SELFCREDITPUNISHMATCHBEHAVIOR = 112;
	public const EGroup.ErrCode ErrCode_ACCEPTINVITEBYRECRUITRANKINVALID = 113;
	public const EGroup.ErrCode ErrCode_CSPEAKNOTQUALIFIED = 114;
	public const EGroup.ErrCode ErrCode_CSPEAKINVALID = 115;
	public const EGroup.ErrCode ErrCode_GAMEMODEPLAYCOUNTEXCEEDED = 116;
	public const EGroup.ErrCode ErrCode_RECRUITHANGUPBAN = 117;
	public const EGroup.ErrCode ErrCode_INVITEEINSTREAMERMODE = 118;
	public const EGroup.ErrCode ErrCode_INVITEE_INGAMEMASTER = 119;
	public const EGroup.ErrCode ErrCode_INVALID_INVITEE_PRESENCE = 120;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LeaveReason // TypeDefIndex: 1783
{

	// Fields
	public int value__; // 0x0
	public const EGroup.LeaveReason LeaveReason_NORMAL = 0;
	public const EGroup.LeaveReason LeaveReason_OFFLINE = 1;
	public const EGroup.LeaveReason LeaveReason_DROPMATCH = 2;
	public const EGroup.LeaveReason LeaveReason_ALLJOINROOM = 3;
	public const EGroup.LeaveReason LeaveReason_SOLOJOINROOM = 4;
	public const EGroup.LeaveReason LeaveReason_KICKOUT = 5;
	public const EGroup.LeaveReason LeaveReason_MERGEGROUP = 6;
	public const EGroup.LeaveReason LeaveReason_TIMEOUT = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerState // TypeDefIndex: 1784
{

	// Fields
	public int value__; // 0x0
	public const EGroup.PlayerState PlayerState_IDLE = 0;
	public const EGroup.PlayerState PlayerState_MATCHMAKING = 1;
	public const EGroup.PlayerState PlayerState_INGAME = 2;
	public const EGroup.PlayerState PlayerState_AUTOGROUP = 3;
	public const EGroup.PlayerState PlayerState_INROOM = 4;
	public const EGroup.PlayerState PlayerState_ROOMMATCHMAKING = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerDisplayState // TypeDefIndex: 1785
{

	// Fields
	public int value__; // 0x0
	public const EGroup.PlayerDisplayState PlayerDisplayState_NONE = 0;
	public const EGroup.PlayerDisplayState PlayerDisplayState_INGAME = 1;
	public const EGroup.PlayerDisplayState PlayerDisplayState_SPECTATE = 2;
	public const EGroup.PlayerDisplayState PlayerDisplayState_INRESULT = 3;
	public const EGroup.PlayerDisplayState PlayerDisplayState_GAMEMASTER = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 1786
{

	// Fields
	public int value__; // 0x0
	public const EGroup.State State_IDLE = 0;
	public const EGroup.State State_MATCHMAKING = 1;
	public const EGroup.State State_INGAME = 2;
	public const EGroup.State State_AUTOGROUP = 3;
	public const EGroup.State State_INROOM = 4;
	public const EGroup.State State_ROOMMATCHMAKING = 5;
	public const EGroup.State State_IDLE_INGAME_MIXED = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerPatchOptionalResStatus // TypeDefIndex: 1787
{

	// Fields
	public int value__; // 0x0
	public const EGroup.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_NONE = 0;
	public const EGroup.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_LACK = 1;
	public const EGroup.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_START = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CreateFromType // TypeDefIndex: 1788
{

	// Fields
	public int value__; // 0x0
	public const EGroup.CreateFromType CreateFromType_NONE = 0;
	public const EGroup.CreateFromType CreateFromType_OWNSELF = 1;
	public const EGroup.CreateFromType CreateFromType_GROUP = 2;
	public const EGroup.CreateFromType CreateFromType_RESERVATION = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum JoinFromType // TypeDefIndex: 1789
{

	// Fields
	public int value__; // 0x0
	public const EGroup.JoinFromType JoinFromType_NONE = 0;
	public const EGroup.JoinFromType JoinFromType_GROUP = 1;
	public const EGroup.JoinFromType JoinFromType_RESERVATION = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InviteChannelType // TypeDefIndex: 1790
{

	// Fields
	public int value__; // 0x0
	public const EGroup.InviteChannelType InviteChannelType_PLAYER = 0;
	public const EGroup.InviteChannelType InviteChannelType_WORLD = 1;
	public const EGroup.InviteChannelType InviteChannelType_GUILD = 2;
	public const EGroup.InviteChannelType InviteChannelType_JOIN = 3;
	public const EGroup.InviteChannelType InviteChannelType_RECRUITQUICKJOIN = 4;
	public const EGroup.InviteChannelType InviteChannelType_RECRUIT = 5;
	public const EGroup.InviteChannelType InviteChannelType_TEAMCODE = 6;
	public const EGroup.InviteChannelType InviteChannelType_DEEPLINK = 7;
	public const EGroup.InviteChannelType InviteChannelType_SOCIAL_RECOMMEND = 8;
	public const EGroup.InviteChannelType InviteChaneelType_QRCODE = 9;
	public const EGroup.InviteChannelType InviteChannelType_INGAMERESULT = 10;
	public const EGroup.InviteChannelType InviteChannelType_LOBBYTOINGAME = 11;
	public const EGroup.InviteChannelType InviteChannelType_NEARBY = 12;
	public const EGroup.InviteChannelType InviteChannelType_SOCIAL_HALL = 13;
	public const EGroup.InviteChannelType InviteChannelType_NEWBIE_CHANNEL = 14;
	public const EGroup.InviteChannelType InviteChannelType_NEWBIE_RECRUIT = 15;
	public const EGroup.InviteChannelType InviteChannelType_RECRUIT_HANGUP = 16;
	public const EGroup.InviteChannelType InviteChannelType_AFTER_ADD_FRIEND = 17;
	public const EGroup.InviteChannelType InviteChannelType_INGAME_SPECTATOR = 18;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InviteeType // TypeDefIndex: 1791
{

	// Fields
	public int value__; // 0x0
	public const EGroup.InviteeType InviteeType_NONE = 0;
	public const EGroup.InviteeType InviteeType_FRIEND = 1;
	public const EGroup.InviteeType InviteeType_GUILD = 2;
	public const EGroup.InviteeType InviteeType_MATCHGROUP = 3;
	public const EGroup.InviteeType InviteeType_MATCHKILLER = 4;
	public const EGroup.InviteeType InviteeType_MATCHCHICKEN = 5;
	public const EGroup.InviteeType InviteeType_CHAMPIONSHIP = 6;
	public const EGroup.InviteeType InviteeType_REVENGER = 7;
	public const EGroup.InviteeType InviteeType_CUP = 8;
	public const EGroup.InviteeType InviteeType_RESERVATION = 9;
	public const EGroup.InviteeType InviteeType_MATCHMVP = 10;
	public const EGroup.InviteeType InviteeType_RECOMMENDATION = 11;
	public const EGroup.InviteeType InviteeType_RECENTINTERACTIONS = 12;
	public const EGroup.InviteeType InviteeType_RECENTTEAMMATE = 13;
	public const EGroup.InviteeType InviteeType_LASTGAMETEAMMATE = 14;
	public const EGroup.InviteeType InviteeType_INVITEONLINEVETERAN = 15;
	public const EGroup.InviteeType InviteeType_OFFLINE = 16;
	public const EGroup.InviteeType InviteeType_SOCIAL_RECOMMEND = 17;
	public const EGroup.InviteeType InviteeType_SOCIAL_RECOMMEND_MOCHA_LABELS = 18;
	public const EGroup.InviteeType InviteeType_INGAMERESULT = 19;
	public const EGroup.InviteeType InviteeType_NEARBY = 20;
	public const EGroup.InviteeType InviteeType_LOBBYTOINGAME = 21;
	public const EGroup.InviteeType InviteeType_SOCIAL_HALL = 22;
	public const EGroup.InviteeType InviteeType_AFTER_ADD_FRIEND = 23;
	public const EGroup.InviteeType InviteeType_INGAME_SPECTATOR = 24;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PubPvtStatus // TypeDefIndex: 1792
{

	// Fields
	public int value__; // 0x0
	public const EGroup.PubPvtStatus PubPvtStatus_NONE = 0;
	public const EGroup.PubPvtStatus PubPvtStatus_PUBLIC = 1;
	public const EGroup.PubPvtStatus PubPvtStatus_PRIVATE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RoomType // TypeDefIndex: 1793
{

	// Fields
	public int value__; // 0x0
	public const EGroup.RoomType Type_NONE = 0;
	public const EGroup.RoomType Type_CASUAL = 1;
	public const EGroup.RoomType Type_LEAGUE_NORMAL = 2;
	public const EGroup.RoomType Type_LEAGUE_OFFICIAL = 3;
	public const EGroup.RoomType Type_CHAMPIONSHIP = 4;
	public const EGroup.RoomType Type_LEAGUE_ULTIMATE = 5;
	public const EGroup.RoomType Type_LEAGUE_BATCH = 6;
	public const EGroup.RoomType Type_WEREWOLVES = 7;
	public const EGroup.RoomType Type_WORKSHOP = 8;
	public const EGroup.RoomType Type_RUSHING_PETS = 9;
	public const EGroup.RoomType Type_CLAN = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RemindType // TypeDefIndex: 1794
{

	// Fields
	public int value__; // 0x0
	public const EGroup.RemindType RemindType_NONE = 0;
	public const EGroup.RemindType RemindType_CAPTAIN_START = 1;
	public const EGroup.RemindType RemindType_MEMBER_READY = 2;
	public const EGroup.RemindType RemindType_RETURN_TO_LOBBY = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DoubleEmoteBehavior // TypeDefIndex: 1795
{

	// Fields
	public int value__; // 0x0
	public const EGroup.DoubleEmoteBehavior Behavior_NONE = 0;
	public const EGroup.DoubleEmoteBehavior Behavior_INVITE = 1;
	public const EGroup.DoubleEmoteBehavior Behavior_CANCEL = 2;
	public const EGroup.DoubleEmoteBehavior Behavior_REFUSE = 3;
	public const EGroup.DoubleEmoteBehavior Behavior_ACCEPT = 4;
	public const EGroup.DoubleEmoteBehavior Behavior_CONFIRM = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StopReason // TypeDefIndex: 1796
{

	// Fields
	public int value__; // 0x0
	public const EGroup.StopReason StopReason_NORMAL = 0;
	public const EGroup.StopReason StopReason_CANCEL = 1;
	public const EGroup.StopReason StopReason_OFFLINE = 2;
	public const EGroup.StopReason StopReason_INVITEE_JOIN = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RecruitListType // TypeDefIndex: 1797
{

	// Fields
	public int value__; // 0x0
	public const EGroup.RecruitListType RecruitListType_AUTO_REFRESH = 0;
	public const EGroup.RecruitListType RecruitListType_MANUAL_REFRESH = 1;
}
