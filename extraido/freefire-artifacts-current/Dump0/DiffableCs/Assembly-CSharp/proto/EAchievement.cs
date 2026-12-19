// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EAchievement // TypeDefIndex: 7236
{

	// Methods

	// RVA: 0x3A8EB2C Offset: 0x3A8EB2C VA: 0x3A8EB2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Event // TypeDefIndex: 7230
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.Event Event_NONE = 0;
	public const EAchievement.Event Event_ENDMATCH = 1;
	public const EAchievement.Event Event_FRIEND = 2;
	public const EAchievement.Event Event_ACCOUNT = 3;
	public const EAchievement.Event Event_CLAN = 5;
	public const EAchievement.Event Event_EP = 6;
	public const EAchievement.Event Event_PURCHASE = 7;
	public const EAchievement.Event Event_RANKING = 8;
	public const EAchievement.Event Event_PROFILE = 9;
	public const EAchievement.Event Event_PET = 10;
	public const EAchievement.Event Event_STORE = 11;
	public const EAchievement.Event Event_CHAMPIONSHIP = 12;
	public const EAchievement.Event Event_CUP = 13;
	public const EAchievement.Event Event_LOTTERY = 14;
	public const EAchievement.Event Event_ACHIEVEMENT = 15;
	public const EAchievement.Event Event_WEAPON_POWER = 16;
	public const EAchievement.Event Event_SOCIAL = 17;
	public const EAchievement.Event Event_WORKSHOP = 18;
	public const EAchievement.Event Event_PVE = 19;
	public const EAchievement.Event Event_Activity = 20;
	public const EAchievement.Event Event_FRESH = 21;
	public const EAchievement.Event Event_PRIME = 22;
	public const EAchievement.Event Event_UGC_RESOURCE_STORE = 23;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 7231
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.Type Type_NONE = 0;
	public const EAchievement.Type Type_TOTAL = 1;
	public const EAchievement.Type Type_BATTALE = 2;
	public const EAchievement.Type Type_COLLECTION = 3;
	public const EAchievement.Type Type_CAREER = 4;
	public const EAchievement.Type Type_YEAR = 5;
	public const EAchievement.Type Type_EVENT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PreCdtType // TypeDefIndex: 7232
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.PreCdtType PreCdtType_NONE = 0;
	public const EAchievement.PreCdtType PreCdtType_SOCIAL_BATTLE_TAG_ID = 1;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_INGAME_ACHIEVEMENT_ID = 2;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_INGAME_AHIEVEMENT_VALUE = 33;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_RESTORE_X_TEAMMATE = 3;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_BE_RESTORED_X = 4;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_INGAME_RANK = 5;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_JUMP_OFF_LAND_X_SEC_KILL = 6;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_CONDITION_KILL_Y = 7;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_CERTAIN_WEAPON_TYPE = 8;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_ALL_PARTNERS_RESTORED = 9;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_REMAIN_X_SEC_EXPLOSION = 10;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_WEAPON_KILL = 11;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_WEAPON_HEADSHOT_KILL = 12;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_DIFFER_WEAPON_ID_COUNT = 13;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_INGAME_MISSION_TYPE = 14;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_VEHICLE_KILL_X = 15;
	public const EAchievement.PreCdtType PreCdtType_CHAMPIONSHIP_TEAM_POS = 16;
	public const EAchievement.PreCdtType PreCdtType_CUP_WIN_COUNT = 17;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_WEAPON_SKIN_LABEL = 18;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_WEAPON_SKIN_ID_2_WEAPON_ID = 19;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_CLOTHES_TYPE = 20;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_COLLECTION_TYPE = 21;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_ITEM_TYPE = 22;
	public const EAchievement.PreCdtType PreCdtType_PURCHASE_ITEM_SUB_TYPE = 23;
	public const EAchievement.PreCdtType PreCdtType_AVATAR_AWAKEN = 26;
	public const EAchievement.PreCdtType PreCdtType_AVATAR_OWNER = 28;
	public const EAchievement.PreCdtType PreCdtType_FRIEND_SPEICAL_FRIEND_TYPE = 29;
	public const EAchievement.PreCdtType PreCdtType_RANKING_TYPE = 30;
	public const EAchievement.PreCdtType PreCdtType_RANKING_REACH_RANK = 34;
	public const EAchievement.PreCdtType PreCdtType_ACHIEVEMENT_WEAPON_EXP = 35;
	public const EAchievement.PreCdtType PreCdtType_WEAPON_POWER_MAIN_TYPE = 36;
	public const EAchievement.PreCdtType PreCdtType_NEXT_VALUE = 37;
	public const EAchievement.PreCdtType PreCdtType_RANKING_SEASON_YEAR = 38;
	public const EAchievement.PreCdtType PreCdtType_ACTIVITY_TYPE = 39;
	public const EAchievement.PreCdtType PreCdtType_ACTIVITY_SUB_ID = 40;
	public const EAchievement.PreCdtType PreCdtType_ACTIVITY_STAGE_ID = 41;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_INGAME_VEHICLE_ID = 42;
	public const EAchievement.PreCdtType PreCdtType_LOTTERY_LOTTERY_SRC = 43;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_GAMEPLAY_ITEM_TYPE = 44;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_GAMEPLAY_ITEM_ID = 45;
	public const EAchievement.PreCdtType PreCdtType_ENDMATCH_GAMEPLAY_ITEM_EFFECT_VALUE = 46;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CdtType // TypeDefIndex: 7233
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.CdtType CdtType_NONE = 0;
	public const EAchievement.CdtType CdtType_SOCIAL_BATTLE_TAG = 1;
	public const EAchievement.CdtType CdtType_ENDMATCH_MVP = 2;
	public const EAchievement.CdtType CdtType_ENDMATCH_ASSISTANT = 3;
	public const EAchievement.CdtType CdtType_ENDMATCH_REVIVE_TEAMMATE = 4;
	public const EAchievement.CdtType CdtType_ENDMATCH_RESTORE_TEAMMATE = 5;
	public const EAchievement.CdtType CdtType_ENDMATCH_KILL_COUNT = 6;
	public const EAchievement.CdtType CdtType_ENDMATCH_HEADSHOT = 7;
	public const EAchievement.CdtType CdtType_ENDMATCH_GAME_COUNT = 8;
	public const EAchievement.CdtType CdtType_ENDMATCH_MOVING_DISTANCE = 9;
	public const EAchievement.CdtType CdtType_ENDMATCH_BE_RESTORED = 10;
	public const EAchievement.CdtType CdtType_ENDMATCH_INGAME_ACHIEVEMENT = 11;
	public const EAchievement.CdtType CdtType_ENDMATCH_CDT_INGAME_ACHIEVEMENT = 60;
	public const EAchievement.CdtType CdtType_ENDMATCH_RESTORE_X_TEAMMATE = 12;
	public const EAchievement.CdtType CdtType_ENDMATCH_BE_RESTORED_X = 13;
	public const EAchievement.CdtType CdtType_ENDMATCH_CONTINUOUS_MVP = 14;
	public const EAchievement.CdtType CdtType_ENDMATCH_CONDITION_KILL = 15;
	public const EAchievement.CdtType CdtType_ENDMATCH_KILLED_BY_AIR_DROP = 16;
	public const EAchievement.CdtType CdtType_ENDMATCH_KILLED_BY_BOMB = 17;
	public const EAchievement.CdtType CdtType_ENDMATCH_BOOYAH = 18;
	public const EAchievement.CdtType CdtType_ENDMATCH_REMOVE_BOMB = 19;
	public const EAchievement.CdtType CdtType_ENDMATCH_GROUP_WITH_FRIEND = 20;
	public const EAchievement.CdtType CdtType_ENDMATCH_HISTORY_MAX_DAMAGE = 21;
	public const EAchievement.CdtType CdtType_ENDMATCH_DAMAGE = 22;
	public const EAchievement.CdtType CdtType_ENDMATCH_USE_ICE_WALL = 23;
	public const EAchievement.CdtType CdtType_ENDMATCH_SEARCH_AIR_DROP = 24;
	public const EAchievement.CdtType CdtType_ENDMATCH_USE_VENDING_MACHINE = 25;
	public const EAchievement.CdtType CdtType_ENDMATCH_WEAPON_KILL = 26;
	public const EAchievement.CdtType CdtType_ENDMATCH_INGAME_MISSION = 27;
	public const EAchievement.CdtType CdtType_ENDMATCH_VEHICLE_KILL_X = 28;
	public const EAchievement.CdtType CdtType_ENDMATCH_WEAPON_HEADSHOT_KILL = 29;
	public const EAchievement.CdtType CdtType_ENDMATCH_LIKED = 30;
	public const EAchievement.CdtType CdtType_ENDMATCH_GIVE_LIKE = 31;
	public const EAchievement.CdtType CdtType_ENDMATCH_SEND_EMOTE = 32;
	public const EAchievement.CdtType CdtType_ENDMATCH_SEND_QUICK_VOICE = 33;
	public const EAchievement.CdtType CdtType_ENDMATCH_GAME_TIME = 34;
	public const EAchievement.CdtType CdtType_ENDMATCH_KILL_NPC = 73;
	public const EAchievement.CdtType CdtType_ENDMATCH_HEADSHOT_KILL = 76;
	public const EAchievement.CdtType CdtType_ENDMATCH_USE_SKILL = 87;
	public const EAchievement.CdtType CdtType_ENDMATCH_OPEN_AIR_DROP = 88;
	public const EAchievement.CdtType CdtType_ENDMATCH_SHOP_BUY_NUM = 89;
	public const EAchievement.CdtType CdtType_ENDMATCH_USE_COIN_SPOT = 90;
	public const EAchievement.CdtType CdtType_ENDMATCH_DIFFER_GAME_MODE = 92;
	public const EAchievement.CdtType CdtType_ENDMATCH_USE_BUILD_CARD = 93;
	public const EAchievement.CdtType CdtType_CHAMPIONSHIP = 35;
	public const EAchievement.CdtType CdtType_CUP = 36;
	public const EAchievement.CdtType CdtType_PURCHASE_WEAPON_SKIN = 37;
	public const EAchievement.CdtType CdtType_PURCHASE_UPGRADED_WEAPON_SKIN = 38;
	public const EAchievement.CdtType CdtType_PURCHASE_UPGRADE_WEAPON_SKIN_FULL_LEVEL = 39;
	public const EAchievement.CdtType CdtType_PURCHASE_CLOTHES = 40;
	public const EAchievement.CdtType CdtType_PURCHASE_COLLECTIONS = 41;
	public const EAchievement.CdtType CdtType_PURCHASE_ADD_ITEM = 42;
	public const EAchievement.CdtType CdtType_PURCHASE_CONSUME_COINS = 43;
	public const EAchievement.CdtType CdtType_PURCHASE_VIRTUAL_BRAND = 44;
	public const EAchievement.CdtType CdtType_PURCHASE_VIRTUAL_BRAND_VALUE = 65;
	public const EAchievement.CdtType CdtType_PURCHASE_LEGEND_CLOTH = 66;
	public const EAchievement.CdtType CdtType_AVATAR = 45;
	public const EAchievement.CdtType CdtType_EP = 46;
	public const EAchievement.CdtType CdtType_FRIEND_BE_SPECIAL_FRIEND = 47;
	public const EAchievement.CdtType CdtType_FRIEND_BE_FRIEND = 48;
	public const EAchievement.CdtType CdtType_ACCOUNT_REMAIN_TIME = 49;
	public const EAchievement.CdtType CdtType_ACCOUNT_LEVEL = 50;
	public const EAchievement.CdtType CdtType_ACCOUNT_LOGIN = 51;
	public const EAchievement.CdtType CdtType_RANKING_HISTORY_MAX_RANK = 52;
	public const EAchievement.CdtType CdtType_RANKING_HEROIC = 53;
	public const EAchievement.CdtType CdtType_RANKING_REACH_RANK = 61;
	public const EAchievement.CdtType CdtType_RANKING_STREAK_WINS = 64;
	public const EAchievement.CdtType CdtType_CHUMMY_BE_MENTOR = 54;
	public const EAchievement.CdtType CdtType_CLAN_JOIN_CLAN = 55;
	public const EAchievement.CdtType CdtType_PET = 56;
	public const EAchievement.CdtType CdtType_STORE_SEND_GIFT = 57;
	public const EAchievement.CdtType CdtType_STORE_RECEIVE_GIFT = 58;
	public const EAchievement.CdtType CdtType_LOTTERY = 59;
	public const EAchievement.CdtType CdtType_ACHIEVEMENT_WEAPON_EXP = 62;
	public const EAchievement.CdtType CdtType_WEAPON_POWER_COUNTRY = 63;
	public const EAchievement.CdtType CdtType_CLAN_ACTIVENESS = 68;
	public const EAchievement.CdtType CdtType_CLAN_GUILD_WAR_SCORE = 69;
	public const EAchievement.CdtType CdtType_CLAN_GUILD_WAR_STREAK_WINS = 70;
	public const EAchievement.CdtType CdtType_ENDMATCH_SHOP_COST = 71;
	public const EAchievement.CdtType CdtType_WORKSHOP_LEVEL = 72;
	public const EAchievement.CdtType CdtType_WORKSHOP_EDIT_DURATION = 78;
	public const EAchievement.CdtType CdtType_WORKSHOP_PLAY_DURATION = 79;
	public const EAchievement.CdtType CdtType_PVE_STAGE_CLEAR = 74;
	public const EAchievement.CdtType CdtType_PVE_LEADERBOARD = 75;
	public const EAchievement.CdtType CdtType_ACTIVITY_ID = 77;
	public const EAchievement.CdtType CdtType_FRESH_EXPLORE_TASK_NUM = 80;
	public const EAchievement.CdtType CdtType_HIGHEST_PRIME_LEVEL = 82;
	public const EAchievement.CdtType CdtType_RESOURCE_STORE_LIKED = 83;
	public const EAchievement.CdtType CdtType_PLAY = 84;
	public const EAchievement.CdtType CdtType_HIPPO_BENEFIT = 85;
	public const EAchievement.CdtType CdtType_CONTINUOUS_LOGIN = 86;
	public const EAchievement.CdtType CdtType_LAST_ONE_PRIZE = 91;
	public const EAchievement.CdtType CdtType_NEXT_VALUE = 94;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Activity_Type // TypeDefIndex: 7234
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.Activity_Type Activity_TYPE_NONE = 0;
	public const EAchievement.Activity_Type Activity_TYPE_ACTIVITY = 1;
	public const EAchievement.Activity_Type Activity_TYPE_LIMITED_EVENT = 2;
	public const EAchievement.Activity_Type Activity_TYPE_LIMITED_EVENT_EXCHANGE = 3;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_EXCHANGE = 4;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_NPC_PROCESS = 5;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_PERSONAL_PROCESS = 6;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_CARD_PROCESS = 7;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_TC_REWARD = 8;
	public const EAchievement.Activity_Type Activity_TYPE_CUSTOM_MILESTONE_PROGRESS = 9;
	public const EAchievement.Activity_Type Activity_TYPE_ADMIN = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Lottery // TypeDefIndex: 7235
{

	// Fields
	public int value__; // 0x0
	public const EAchievement.Lottery Lottery_NONE = 0;
	public const EAchievement.Lottery Lottery_SHARE = 1;
	public const EAchievement.Lottery Lottery_LOTTERY = 2;
	public const EAchievement.Lottery Lottery_LIMITED_CHEST = 3;
}
