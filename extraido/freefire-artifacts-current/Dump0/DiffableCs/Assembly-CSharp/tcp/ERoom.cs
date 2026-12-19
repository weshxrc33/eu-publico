// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ERoom // TypeDefIndex: 2107
{

	// Methods

	// RVA: 0x220C058 Offset: 0x220C058 VA: 0x220C058
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Proto // TypeDefIndex: 2090
{

	// Fields
	public int value__; // 0x0
	public const ERoom.Proto Proto_NONE = 0;
	public const ERoom.Proto Proto_ROOMLIST = 1;
	public const ERoom.Proto Proto_CREATE = 2;
	public const ERoom.Proto Proto_JOIN = 3;
	public const ERoom.Proto Proto_SPECTATE = 4;
	public const ERoom.Proto Proto_JOIN_NTF = 5;
	public const ERoom.Proto Proto_LEAVE = 6;
	public const ERoom.Proto Proto_LEAVE_NTF = 7;
	public const ERoom.Proto Proto_DISMISS_NTF = 8;
	public const ERoom.Proto Proto_KICK = 9;
	public const ERoom.Proto Proto_KICK_NTF = 10;
	public const ERoom.Proto Proto_START = 11;
	public const ERoom.Proto Proto_ROOMINFO = 12;
	public const ERoom.Proto Proto_CHANGE = 13;
	public const ERoom.Proto Proto_CHANGE_NTF = 14;
	public const ERoom.Proto Proto_DROPOMATCH = 15;
	public const ERoom.Proto Proto_MATCHMAKINGSUSS_NTF = 16;
	public const ERoom.Proto Proto_ROOMSTATE_NTF = 17;
	public const ERoom.Proto Proto_CHECKINGAMEPLAYER = 18;
	public const ERoom.Proto Proto_CLEARINGAMEPLAYER = 19;
	public const ERoom.Proto Proto_SWITCHSEAT = 20;
	public const ERoom.Proto Proto_SWITCHSEAT_NTF = 21;
	public const ERoom.Proto Proto_INVITE = 22;
	public const ERoom.Proto Proto_INVITE_NTF = 23;
	public const ERoom.Proto Proto_SETREADY = 24;
	public const ERoom.Proto Proto_SETREADY_NTF = 25;
	public const ERoom.Proto Proto_REAL_CREATE = 26;
	public const ERoom.Proto Proto_ADMIN_SET_ICON = 27;
	public const ERoom.Proto Proto_ADMIN_DISMISS_ROOM = 28;
	public const ERoom.Proto Proto_ANTIADDICTION_NFT = 29;
	public const ERoom.Proto proto_TEAMMATEHEATING_NFT = 30;
	public const ERoom.Proto Proto_ADMIN_GET_CUSTOMROOM_MATCHSTATS = 31;
	public const ERoom.Proto Proto_ROOM_CREATE_RULE = 32;
	public const ERoom.Proto Proto_CHANGEAVAILABLEMAPS = 33;
	public const ERoom.Proto Proto_CHANGEAVAILABLEMAPS_NTF = 34;
	public const ERoom.Proto Proto_EMULATORCHECK_NTF = 35;
	public const ERoom.Proto proto_OWNERSWITCHGROUP = 36;
	public const ERoom.Proto proto_OWNERSWITCHGROUP_NTF = 37;
	public const ERoom.Proto Proto_ROLECHECK_NTF = 38;
	public const ERoom.Proto Proto_COUNTDOWN = 39;
	public const ERoom.Proto Proto_COUNTDOWN_NTF = 40;
	public const ERoom.Proto Proto_CREDITSCORECHECK_NTF = 41;
	public const ERoom.Proto Proto_SYNCPATCHOPTIONALRESSTATUS = 42;
	public const ERoom.Proto Proto_SYNCPATCHOPTIONALRESSTATUS_NTF = 43;
	public const ERoom.Proto Proto_CHECKAVAILABLEMAPS_NTF = 44;
	public const ERoom.Proto Proto_WORKSHOP_LOADING_TIMEOUT = 45;
	public const ERoom.Proto Proto_ADMIN_SET_ROOM_PRIORITY = 46;
	public const ERoom.Proto Proto_ADMIN_CREATE = 47;
	public const ERoom.Proto Proto_ADMIN_START = 48;
	public const ERoom.Proto Proto_OPEN_ROOM_MATCHMAKING = 49;
	public const ERoom.Proto Proto_CLOSE_ROOM_MATCHMAKING = 50;
	public const ERoom.Proto Proto_START_SOLO_ROOM_MATCHMAKING = 51;
	public const ERoom.Proto Proto_CANCEL_SOLO_ROOM_MATCHMAKING = 52;
	public const ERoom.Proto Proto_START_GROUP_ROOM_MATCHMAKING = 53;
	public const ERoom.Proto Proto_CANCEL_GROUP_ROOM_MATCHMAKING = 54;
	public const ERoom.Proto Proto_OPEN_ROOM_MATCHMAKING_NTF = 55;
	public const ERoom.Proto Proto_CLOSE_ROOM_MATCHMAKING_NTF = 56;
	public const ERoom.Proto Proto_NO_MATCHMAKING_ROOM_NTF = 57;
	public const ERoom.Proto Proto_ADMIN_GET_ROOM_LIST_POOL = 58;
	public const ERoom.Proto Proto_ADMIN_GET_ROOM_MM_POOL = 59;
	public const ERoom.Proto Proto_ADMIN_DEL_ROOM_LIST_POOL = 60;
	public const ERoom.Proto Proto_ADMIN_DEL_ROOM_MM_POOL = 61;
	public const ERoom.Proto Proto_ROOM_MATCHMAKING_TIMEOUT_NTF = 62;
	public const ERoom.Proto Proto_LEVELCHECK_NTF = 63;
	public const ERoom.Proto Proto_REMIND = 64;
	public const ERoom.Proto Proto_REMINDEE_NTF = 65;
	public const ERoom.Proto Proto_REMINDER_NTF = 66;
	public const ERoom.Proto Proto_PUNISH_IN_GAME_PLAYER = 67;
	public const ERoom.Proto Proto_NOT_IN_CLAN = 68;
	public const ERoom.Proto Proto_GS_PREPARE_INFO = 69;
	public const ERoom.Proto Proto_ADMIN_GET_ROOM_INFO_BY_ROOM_ID = 70;
	public const ERoom.Proto Proto_GET_ROOM_PLAYER_PRESET_BY_ROOM_ID = 71;
	public const ERoom.Proto Proto_ADMIN_GET_PLAYER_INFO = 72;
	public const ERoom.Proto Proto_SPECTATE_INGAME_PLAYER = 73;
	public const ERoom.Proto Proto_AFK_PUNISH_NTF = 74;
	public const ERoom.Proto Proto_APPLYJOIN_NTF = 75;
	public const ERoom.Proto Proto_REFUSE = 76;
	public const ERoom.Proto Proto_REFUSE_NTF = 77;
	public const ERoom.Proto Proto_APPLYJOIN = 78;
	public const ERoom.Proto Proto_CANJOINDIRECTLY_NTF = 79;
	public const ERoom.Proto Proto_CREDIT_PUNISH_MATCH_BEHAVIOR_NTF = 80;
	public const ERoom.Proto Proto_RECRUIT = 81;
	public const ERoom.Proto Proto_RECRUIT_NTF = 82;
	public const ERoom.Proto Proto_RECRUIT_LIST = 83;
	public const ERoom.Proto Proto_RECRUIT_LIST_NTF = 84;
	public const ERoom.Proto Proto_STOP_RECRUIT = 85;
	public const ERoom.Proto Proto_STOP_RECRUIT_NTF = 86;
	public const ERoom.Proto Proto_RECRUIT_GET_INFO = 87;
	public const ERoom.Proto Proto_RECRUIT_GET_INFO_NTF = 88;
	public const ERoom.Proto Proto_ACTIVATEOWNER = 89;
	public const ERoom.Proto Proto_CHANGEOWNERACTIVESTATUS_NTF = 90;
	public const ERoom.Proto Proto_ADMIN_MODIFY_GSKOLWHITELIST = 91;
	public const ERoom.Proto Proto_ADMIN_CREATE_ESPORTS_ROOM_SPECTATOR = 92;
	public const ERoom.Proto Proto_BP_SKILL_OPERATE = 93;
	public const ERoom.Proto Proto_BP_SKILL_OPERATE_NTF = 94;
	public const ERoom.Proto Proto_BP_GRAB_SKILL = 95;
	public const ERoom.Proto Proto_BP_GRAB_SKILL_NTF = 96;
	public const ERoom.Proto Proto_BP_GRAB_SKILL_RESPONSE = 97;
	public const ERoom.Proto Proto_BP_GRAB_SKILL_RESPONSE_NTF = 98;
	public const ERoom.Proto Proto_BP_GRAB_SKILL_RESULT_NTF = 99;
	public const ERoom.Proto Proto_BP_EXCHANGE_SKILL = 100;
	public const ERoom.Proto Proto_BP_EXCHANGE_SKILL_NTF = 101;
	public const ERoom.Proto Proto_BP_ECHANGE_SKILL_RESPONSE = 102;
	public const ERoom.Proto Proto_BP_ECHANGE_SKILL_RESPONSE_NTF = 103;
	public const ERoom.Proto Proto_BP_ECHANGE_SKILL_RESULT_NTF = 104;
	public const ERoom.Proto Proto_BP_ADJUST_LOADOUT = 105;
	public const ERoom.Proto Proto_BP_PHASE_START_NTF = 106;
	public const ERoom.Proto Proto_BP_TURN_CHANGE_NTF = 107;
	public const ERoom.Proto Proto_BP_ADJUST_LOADOUT_NTF = 108;
	public const ERoom.Proto Proto_ADMIN_DISMISS_WORKSHOP_ROOM = 109;
	public const ERoom.Proto Proto_ADMIN_DEBUG_ROOM_MATCHMAKING = 110;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_JOIN_CHECK = 111;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_JOIN_CHECK_NTF = 112;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_JOIN = 113;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_JOIN_NTF = 114;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_INVITE = 115;
	public const ERoom.Proto Proto_WORKSHOP_FRIENDGAME_INVITE_NTF = 116;
	public const ERoom.Proto Proto_SOCIALHALL_UPDATE_TITLE_INFO = 117;
	public const ERoom.Proto Proto_ADMIN_SET_REGION_UGC_DATA_STORAGE_ROOM_NUM = 118;
	public const ERoom.Proto Proto_ADMIN_GET_REGION_UGC_DATA_STORAGE_ROOM_NUM = 119;
	public const ERoom.Proto Proto_WORKSHOP_MAP_PLAY_BANNED_NTF = 120;
	public const ERoom.Proto Proto_CHANGE_WORKSHOP_MAP_VERSIONS = 121;
	public const ERoom.Proto Proto_CHANGE_WORKSHOP_MAP_VERSIONS_NTF = 122;
	public const ERoom.Proto Proto_CHECK_WORKSHOP_MAP_VERSIONS_NTF = 123;
	public const ERoom.Proto Proto_DEBUG_MATCHMAKING_START = 124;
	public const ERoom.Proto Proto_QUICK_JOIN = 125;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ErrCode // TypeDefIndex: 2091
{

	// Fields
	public int value__; // 0x0
	public const ERoom.ErrCode ErrCode_SUSS = 0;
	public const ERoom.ErrCode ErrCode_NOROOM = 1;
	public const ERoom.ErrCode ErrCode_REACHMAXMEMBERS = 2;
	public const ERoom.ErrCode ErrCode_REACHMAXSPECTATORS = 3;
	public const ERoom.ErrCode ErrCode_ALREADYINROOM = 4;
	public const ERoom.ErrCode ErrCode_NOTINROOM = 5;
	public const ERoom.ErrCode ErrCode_ROOMINGAME = 6;
	public const ERoom.ErrCode ErrCode_ROOMNOTINGAME = 7;
	public const ERoom.ErrCode ErrCode_CANNOTCREATEROOM = 8;
	public const ERoom.ErrCode ErrCode_NOGAMESERVERAVAILABLE = 9;
	public const ERoom.ErrCode ErrCode_INVALIDCODE = 10;
	public const ERoom.ErrCode ErrCode_CANNOTKICK = 11;
	public const ERoom.ErrCode ErrCode_NOTOWNER = 12;
	public const ERoom.ErrCode ErrCode_GENMATCHIDFAIL = 13;
	public const ERoom.ErrCode ErrCode_LOGINGAMESERVERTIMEOUT = 14;
	public const ERoom.ErrCode ErrCode_CREATEROOMFAIL = 15;
	public const ERoom.ErrCode ErrCode_JOININVALIDPLAYERCNT = 16;
	public const ERoom.ErrCode ErrCode_DIRTYWORD = 17;
	public const ERoom.ErrCode ErrCode_SEATOCCUPIED = 18;
	public const ERoom.ErrCode ErrCode_CANNOTSWITCHSEAT = 19;
	public const ERoom.ErrCode ErrCode_INVALIDMEMBERNUM = 20;
	public const ERoom.ErrCode ErrCode_NOTENOUGHROOMCARD = 21;
	public const ERoom.ErrCode ErrCode_INVALIDOPTIONS = 22;
	public const ERoom.ErrCode ErrCode_CANNOTINVITESELF = 23;
	public const ERoom.ErrCode ErrCode_INVALIDROOMTYPE = 24;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINGROUP = 25;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINROOM = 26;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINGAME = 27;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYOFFLINE = 28;
	public const ERoom.ErrCode ErrCode_NOTENOUGHMEMEBERS = 29;
	public const ERoom.ErrCode ErrCode_REACHMAXINGAMEROOMNUMLIMIT = 30;
	public const ERoom.ErrCode ErrCode_NEGATIVEGEMS = 31;
	public const ERoom.ErrCode ErrCode_ANTIADDICTIONBAN = 32;
	public const ERoom.ErrCode ErrCode_ROOMCENTERNOTREADY = 33;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINTRAINING = 34;
	public const ERoom.ErrCode ErrCode_MAPINVALIDFORSOMEMEMBERS = 35;
	public const ERoom.ErrCode ErrCode_REOPENIDNOTEXISTS = 36;
	public const ERoom.ErrCode ErrCode_EMULATORCHECKFAILED = 37;
	public const ERoom.ErrCode ErrCode_GROUPOCCUPIED = 38;
	public const ERoom.ErrCode ErrCode_REACHMAXBATCHROOMNUMLIMIT = 39;
	public const ERoom.ErrCode ErrCode_NOCREATEROLE = 40;
	public const ERoom.ErrCode ErrCode_NOJOINROLE = 41;
	public const ERoom.ErrCode ErrCode_WORKSHOP_UPDATED = 42;
	public const ERoom.ErrCode ErrCode_PLAYERMAPINVALID = 43;
	public const ERoom.ErrCode ErrCode_CREDITSCORECHECKFAILED = 44;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINSOCIALAREA = 45;
	public const ERoom.ErrCode ErrCode_ROOMMATCHMAKINGNOTOPEN = 46;
	public const ERoom.ErrCode ErrCode_ALREADYINROOMMATCHMAKING = 47;
	public const ERoom.ErrCode ErrCode_ROOMMATCHMAKINGTIMEOUT = 48;
	public const ERoom.ErrCode ErrCode_ROOMMATCHMAKINGFAILED = 49;
	public const ERoom.ErrCode ErrCode_FAIL_TO_FETCH_WORKSHOP_INFO = 50;
	public const ERoom.ErrCode ErrCode_ROOMINMATCHMAKING = 51;
	public const ERoom.ErrCode ErrCode_ROOMNOTINMATCHMAKING = 52;
	public const ERoom.ErrCode ErrCode_ROOMHASCODE = 53;
	public const ERoom.ErrCode ErrCode_NOTINROOMMATCHMAKING = 54;
	public const ERoom.ErrCode ErrCode_ROOMMATCHMAKINGCLOSED = 55;
	public const ERoom.ErrCode ErrCode_INVITEEALREADYINMATCHMAKING = 56;
	public const ERoom.ErrCode ErrCode_LEVELCHECKFAILED = 57;
	public const ERoom.ErrCode ErrCode_REACHMAXCUSTOMDATASTORAGEROOMNUMLIMIT = 58;
	public const ERoom.ErrCode ErrCode_REMINDEE_NOT_IN_ROOM = 59;
	public const ERoom.ErrCode ErrCode_NOT_IN_CLAN = 60;
	public const ERoom.ErrCode ErrCode_CANNOTROOMMATCHMAKINGWITHHACKERTAG = 61;
	public const ERoom.ErrCode ErrCode_REACHMAXMEMBERNUMLIMIT = 62;
	public const ERoom.ErrCode ErrCode_PGCCANNOTOPENMATCHMAKING = 63;
	public const ERoom.ErrCode ErrCode_UGC_ANTIHACK = 64;
	public const ERoom.ErrCode ErrCode_HACKERSPECTATE = 65;
	public const ERoom.ErrCode ErrCode_EMULATORSPECTATE = 66;
	public const ERoom.ErrCode ErrCode_SPECTATEHACKER = 67;
	public const ERoom.ErrCode ErrCode_SPECTATEEMULATOR = 68;
	public const ERoom.ErrCode ErrCode_DISABLESPECTATE = 69;
	public const ERoom.ErrCode ErrCode_SPECTATEPLAYERNOTINGAME = 70;
	public const ERoom.ErrCode ErrCode_SPECTATORNUMLIMIT = 71;
	public const ERoom.ErrCode ErrCode_AFKPUNISH = 72;
	public const ERoom.ErrCode ErrCode_INVALIDPARTICIPANT = 73;
	public const ERoom.ErrCode ErrCode_LEAVEORIGINALROOMFAILED = 74;
	public const ERoom.ErrCode ErrCode_SPECTATEROOMOB = 75;
	public const ERoom.ErrCode ErrCode_SPECTATEROOMHASCODE = 76;
	public const ERoom.ErrCode ErrCode_NOTSOLEACTIVESKILL = 77;
	public const ERoom.ErrCode ErrCode_INVALIDCOUNTDOWNSECS = 78;
	public const ERoom.ErrCode ErrCode_INVALIDROOMQRCODE = 79;
	public const ERoom.ErrCode ErrCode_INVALIDMAPVERSION = 80;
	public const ERoom.ErrCode ErrCode_CREDIT_PUNISH_MATCH_BEHAVIOR = 81;
	public const ERoom.ErrCode ErrCode_ROOM_TYPE_NOT_SUPPORT_RECRUIT = 82;
	public const ERoom.ErrCode ErrCode_RECRUIT_ROOM_NOT_FOUND = 83;
	public const ERoom.ErrCode ErrCode_RECRUIT_CODE_NOT_MATCH = 84;
	public const ERoom.ErrCode ErrCode_BP_INVALID_OPERATION = 85;
	public const ERoom.ErrCode ErrCode_BP_INVALID_SKILL_ID = 86;
	public const ERoom.ErrCode ErrCode_BP_SKILL_UNAVAILABLE = 87;
	public const ERoom.ErrCode ErrCode_BP_SKILL_ALREADY_BANNED = 88;
	public const ERoom.ErrCode ErrCode_BP_ROOM_NOT_IN_BP = 89;
	public const ERoom.ErrCode ErrCode_BP_CHANNEL_FULL = 90;
	public const ERoom.ErrCode ErrCode_BP_SKILL_NUM_LIMIT = 91;
	public const ERoom.ErrCode ErrCode_BP_ACTIVE_SKILL_NUM_LIMIT = 92;
	public const ERoom.ErrCode ErrCode_BP_DONT_HAVE_PET_SKILL = 93;
	public const ERoom.ErrCode ErrCode_BP_DONT_HAVE_LOADOUT = 94;
	public const ERoom.ErrCode ErrCode_BP_SKILL_DUPLICATED = 95;
	public const ERoom.ErrCode ErrCode_BP_UNSUPPORTED_GROUP_MODE = 96;
	public const ERoom.ErrCode ErrCode_BP_DONT_HAVE_PET = 97;
	public const ERoom.ErrCode ErrCode_NOT_FRIEND = 98;
	public const ERoom.ErrCode ErrCode_WORKSHOP_FRIENDGAME_JOIN_CLOSED = 99;
	public const ERoom.ErrCode ErrCode_WORKSHOP_FRIENDGAME_IN_SPECTATE = 100;
	public const ERoom.ErrCode ErrCode_CROSSPLATFORMRECONNECTIONNOTQUALIFIED = 101;
	public const ERoom.ErrCode ErrCode_ANTIHACK = 102;
	public const ERoom.ErrCode ErrCode_WORKSHOP_MAP_PLAY_BANNED = 103;
	public const ERoom.ErrCode ErrCode_WORKSHOP_MAP_PLAY_BANNED_FOR_MEMBER = 104;
	public const ERoom.ErrCode ErrCode_WORKSHOP_UPDATED_FOR_MEMBER = 105;
	public const ERoom.ErrCode ErrCode_INVITEEINDONOTDISTURB = 106;
	public const ERoom.ErrCode ErrCode_QUICK_JOIN_NO_ROOM = 107;
	public const ERoom.ErrCode ErrCode_INVITEE_IN_STREAMER_MODE = 108;
	public const ERoom.ErrCode ErrCode_INVITEEINGAMEMASTER = 109;
	public const ERoom.ErrCode ErrCode_INVALID_INVITEE_PRESENCE = 110;
	public const ERoom.ErrCode ErrCode_WORKSHOP_ROOM_MAP_OUTDATED = 111;
	public const ERoom.ErrCode ErrCode_GUEST_CREATE_ROOM_LEVEL_CHECK_FAILED = 112;
	public const ERoom.ErrCode ErrCode_ESPORTS_NOT_MANAGER = 113;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 2092
{

	// Fields
	public int value__; // 0x0
	public const ERoom.Type Type_NONE = 0;
	public const ERoom.Type Type_CASUAL = 1;
	public const ERoom.Type Type_LEAGUE_NORMAL = 2;
	public const ERoom.Type Type_LEAGUE_BATCH = 6;
	public const ERoom.Type Type_WEREWOLVES = 7;
	public const ERoom.Type Type_WORKSHOP = 8;
	public const ERoom.Type Type_RUSHING_PETS = 9;
	public const ERoom.Type Type_CLAN = 10;
	public const ERoom.Type Type_ESPORTS = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TabType // TypeDefIndex: 2093
{

	// Fields
	public int value__; // 0x0
	public const ERoom.TabType TabType_NONE = 0;
	public const ERoom.TabType TabType_NORMAL = 1;
	public const ERoom.TabType TabType_LEAGUE = 2;
	public const ERoom.TabType TabType_WEREWOLVES = 3;
	public const ERoom.TabType TabType_WORKSHOP = 4;
	public const ERoom.TabType TabType_RUSHING_PETS = 5;
	public const ERoom.TabType TabType_CLAN = 6;
	public const ERoom.TabType TabType_ESPORTS = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerRole // TypeDefIndex: 2094
{

	// Fields
	public int value__; // 0x0
	public const ERoom.PlayerRole PlayerRole_NONE = 0;
	public const ERoom.PlayerRole PlayerRole_MEMBER = 1;
	public const ERoom.PlayerRole PlayerRole_SPECTATOR = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerState // TypeDefIndex: 2095
{

	// Fields
	public int value__; // 0x0
	public const ERoom.PlayerState PlayerState_IDLE = 0;
	public const ERoom.PlayerState PlayerState_LOADING = 1;
	public const ERoom.PlayerState PlayerState_INGAME = 2;
	public const ERoom.PlayerState PlayerState_INGAME_CAN_RECONNECT = 3;
	public const ERoom.PlayerState PlayerState_BP = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PlayerPatchOptionalResStatus // TypeDefIndex: 2096
{

	// Fields
	public int value__; // 0x0
	public const ERoom.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_NONE = 0;
	public const ERoom.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_LACK = 1;
	public const ERoom.PlayerPatchOptionalResStatus PlayerPatchOptionalResStatus_START = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 2097
{

	// Fields
	public int value__; // 0x0
	public const ERoom.State State_IDLE = 0;
	public const ERoom.State State_INGAME = 1;
	public const ERoom.State State_LOADING = 2;
	public const ERoom.State State_MATCHMAKING = 3;
	public const ERoom.State State_BP = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DismissReason // TypeDefIndex: 2098
{

	// Fields
	public int value__; // 0x0
	public const ERoom.DismissReason DismissReason_NONE = 0;
	public const ERoom.DismissReason DismissReason_NORMAL = 1;
	public const ERoom.DismissReason DismissReason_OFFLINE = 2;
	public const ERoom.DismissReason DismissReason_TIMEOUT = 3;
	public const ERoom.DismissReason DismissReason_ADMIN = 4;
	public const ERoom.DismissReason DismissReason_WORKSHOP_LOADING_TIMEOUT = 5;
	public const ERoom.DismissReason DismissReason_WORKSHOP_AUTO_CREATE_ROOM_END_MATCH = 6;
	public const ERoom.DismissReason DismissReason_ADVANCED_ROOM_KEEP_TIMEOUT = 7;
	public const ERoom.DismissReason DismissReason_OWNER_BE_PUNISHED = 8;
	public const ERoom.DismissReason DismissReason_ESPORTS = 9;
	public const ERoom.DismissReason DismissReason_DEBUG_MATCHMAKING_START = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UpdateRoomEvent // TypeDefIndex: 2099
{

	// Fields
	public int value__; // 0x0
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_NONE = 0;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_INIT = 1;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_SEND_ALL_ROOMS = 2;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_STATE = 3;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_OPTIONS = 4;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_MEMBER_NUM = 5;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_DISMISS_ROOM = 6;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_CREATE_ROOM = 7;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_EMPTY = 8;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_ENOUGH_ROOM_CARD = 9;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_OWNER_ONLINE = 10;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_OPEN_MATCHMAKING = 11;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_CLOSE_MATCHMAKING = 12;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_MATCHMAKING_SUSS = 13;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_CHANGE_ROOM = 14;
	public const ERoom.UpdateRoomEvent UpdateRoomEvent_OWNER_ACTIVE = 15;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RemindType // TypeDefIndex: 2100
{

	// Fields
	public int value__; // 0x0
	public const ERoom.RemindType RemindType_NONE = 0;
	public const ERoom.RemindType RemindType_CAPTAIN_START = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WorkshopRoomLabel // TypeDefIndex: 2101
{

	// Fields
	public int value__; // 0x0
	public const ERoom.WorkshopRoomLabel WorkshopRoomLabel_NONE = 0;
	public const ERoom.WorkshopRoomLabel WorkshopRoomLabel_CUSTOM_DATA_STORAGE = 1;
	public const ERoom.WorkshopRoomLabel WorkshopRoomLabel_AUTO_CREATED = 2;
	public const ERoom.WorkshopRoomLabel WorkshopRoomLabel_HALFWAY_SUBMIT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Class // TypeDefIndex: 2102
{

	// Fields
	public int value__; // 0x0
	public const ERoom.Class Class_NORMAL = 0;
	public const ERoom.Class Class_ADVANCED = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RecruitListType // TypeDefIndex: 2103
{

	// Fields
	public int value__; // 0x0
	public const ERoom.RecruitListType RecruitListType_AUTO_REFRESH = 0;
	public const ERoom.RecruitListType RecruitListType_MANUAL_REFRESH = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum JoinChannelType // TypeDefIndex: 2104
{

	// Fields
	public int value__; // 0x0
	public const ERoom.JoinChannelType JoinChannelType_NONE = 0;
	public const ERoom.JoinChannelType JoinChannelType_DEFAULT = 1;
	public const ERoom.JoinChannelType JoinChannelType_WORLD = 2;
	public const ERoom.JoinChannelType JoinChannelType_GUILD = 3;
	public const ERoom.JoinChannelType JoinChannelType_RECRUIT = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BPOperateType // TypeDefIndex: 2105
{

	// Fields
	public int value__; // 0x0
	public const ERoom.BPOperateType OP_NONE = 0;
	public const ERoom.BPOperateType OP_PRE_PICK = 1;
	public const ERoom.BPOperateType OP_PRE_BAN = 2;
	public const ERoom.BPOperateType OP_BAN = 3;
	public const ERoom.BPOperateType OP_PICK = 4;
	public const ERoom.BPOperateType OP_ASK_BAN = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BPPhase // TypeDefIndex: 2106
{

	// Fields
	public int value__; // 0x0
	public const ERoom.BPPhase PHASE_NONE = 0;
	public const ERoom.BPPhase PHASE_PRE_SELECT = 1;
	public const ERoom.BPPhase PHASE_BAN = 2;
	public const ERoom.BPPhase PHASE_SHOW_BAN = 3;
	public const ERoom.BPPhase PHASE_PICK = 4;
	public const ERoom.BPPhase PHASE_ADJUST = 5;
}
