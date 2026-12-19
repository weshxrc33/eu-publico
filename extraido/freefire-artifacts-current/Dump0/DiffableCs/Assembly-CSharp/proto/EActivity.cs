// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EActivity // TypeDefIndex: 6532
{

	// Methods

	// RVA: 0x3985A9C Offset: 0x3985A9C VA: 0x3985A9C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Event // TypeDefIndex: 6515
{

	// Fields
	public int value__; // 0x0
	public const EActivity.Event Event_NONE = 0;
	public const EActivity.Event Event_ENDMATCH = 1;
	public const EActivity.Event Event_LOGIN = 2;
	public const EActivity.Event Event_RECHARGE = 3;
	public const EActivity.Event Event_EXCHANGE = 4;
	public const EActivity.Event Event_SHARE = 5;
	public const EActivity.Event Event_BIND = 6;
	public const EActivity.Event Event_EP = 7;
	public const EActivity.Event Event_LEVEL_UP = 8;
	public const EActivity.Event Event_GEM_CONSUMPTION = 9;
	public const EActivity.Event Event_SEND_GIFT = 10;
	public const EActivity.Event Event_RETURNER = 11;
	public const EActivity.Event Event_RETURN_INVITER = 12;
	public const EActivity.Event Event_OPTIONAL_HOTFIX = 13;
	public const EActivity.Event Event_REBATE_CARD = 14;
	public const EActivity.Event Event_WATCH_AD = 15;
	public const EActivity.Event Event_CHECK_CLAN = 16;
	public const EActivity.Event Event_PRELOGIN = 17;
	public const EActivity.Event Event_GAIN_BADGE = 18;
	public const EActivity.Event Event_GOOGLE_ENGAGEMENT_REWARDS = 19;
	public const EActivity.Event Event_WATCH_AD_AFTER_MATCH = 20;
	public const EActivity.Event Event_LOTTERY = 21;
	public const EActivity.Event Event_AVATAR_LEVEL_UP = 22;
	public const EActivity.Event Event_UNLOCKED_SKILL_SLOT = 23;
	public const EActivity.Event Event_EQUIP_CLOTHES = 24;
	public const EActivity.Event Event_EQUIP_COLLECTION = 25;
	public const EActivity.Event Event_OPTIONAL_HOTFIX_VOICE = 26;
	public const EActivity.Event Event_OPTIONAL_MAP = 27;
	public const EActivity.Event Event_LIMITED_EVENT_STORE_PURCHASE = 28;
	public const EActivity.Event Event_ATTENDANCE_SIGNIN = 29;
	public const EActivity.Event Event_OPTIONAL_MAP_BERMUDA = 30;
	public const EActivity.Event Event_LIMITED_EVENT_RETURNER = 31;
	public const EActivity.Event Event_LIMITED_EVENT_RETURN_INVITER = 32;
	public const EActivity.Event Event_OPTIONAL_CUT_SCENE = 33;
	public const EActivity.Event Event_OPTIONAL_DOWNLOAD = 34;
	public const EActivity.Event Event_UGC_MAP = 35;
	public const EActivity.Event Event_UGC_SHARE = 36;
	public const EActivity.Event Event_SECRET_MISSION_CODE_EXCHANGED = 37;
	public const EActivity.Event Event_SECRET_MISSION_EXCHANGE_CODE = 38;
	public const EActivity.Event Event_PVE_TALENT_UPGRADE = 39;
	public const EActivity.Event Event_SPLASH_BANNER = 40;
	public const EActivity.Event Event_BP_GAIN_EXP = 41;
	public const EActivity.Event Event_GIVE_CUSTOM_CARD = 42;
	public const EActivity.Event Event_ACTIVE_POINTS = 43;
	public const EActivity.Event Event_REDUCE_CREDITSCORE = 44;
	public const EActivity.Event Event_CREDITSCORE_IS_FULL = 45;
	public const EActivity.Event Event_RANKING_CSRANKING_REACH_HEROIC = 46;
	public const EActivity.Event Event_CLIENT_TRIGGER = 47;
	public const EActivity.Event Event_PURCHASE_AVATAR = 48;
	public const EActivity.Event Event_EQUIP_PRESET_SKILL = 49;
	public const EActivity.Event Event_CHANGE_PROFILE = 50;
	public const EActivity.Event Event_EQUIP_PET = 51;
	public const EActivity.Event Event_HAVE_MENTOR = 52;
	public const EActivity.Event Event_ACHIEVEMENT = 53;
	public const EActivity.Event Event_PERIODIC_SUMMARY_POSITIVE = 54;
	public const EActivity.Event Event_VIEW_UGC = 55;
	public const EActivity.Event Event_COMMON_SHARE = 56;
	public const EActivity.Event Event_LIMITED_EVENT = 57;
	public const EActivity.Event Event_BIND_RECOVERY_EMAIL = 58;
	public const EActivity.Event Event_GAIN_INGAME_GEM = 59;
	public const EActivity.Event Event_MATCH_END_LIKE = 60;
	public const EActivity.Event Event_ESPORTS = 61;
	public const EActivity.Event Event_ANTIADDICTION = 62;
	public const EActivity.Event Event_PRIME_LEVEL = 63;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum PreConditionType // TypeDefIndex: 6516
{

	// Fields
	public int value__; // 0x0
	public const EActivity.PreConditionType PreConditionType_NONE = 0;
	public const EActivity.PreConditionType PreConditionType_GROUPMODE = 1;
	public const EActivity.PreConditionType PreConditionType_RANK = 2;
	public const EActivity.PreConditionType PreConditionType_MATCHMODE = 3;
	public const EActivity.PreConditionType PreConditionType_GAMEMODE = 4;
	public const EActivity.PreConditionType PreConditionType_MAPID = 5;
	public const EActivity.PreConditionType PreConditionType_AVATAR = 6;
	public const EActivity.PreConditionType PreConditionType_CLOTHESID = 7;
	public const EActivity.PreConditionType PreConditionType_REBATECARDID = 8;
	public const EActivity.PreConditionType PreConditionType_Client_Version = 9;
	public const EActivity.PreConditionType PreConditionType_LOADOUT = 10;
	public const EActivity.PreConditionType PreConditionType_LOTTERY_TYPE = 11;
	public const EActivity.PreConditionType PreConditionType_WP_TYPE_PICK_UP = 12;
	public const EActivity.PreConditionType PreConditionType_LOCATION = 13;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_WP_KILL = 14;
	public const EActivity.PreConditionType PreConditionType_LIMITED_EVENT_RAMPAGE = 15;
	public const EActivity.PreConditionType PreConditionType_MATCHSTATS_ITEM_ID = 16;
	public const EActivity.PreConditionType PreConditionType_KILLS = 17;
	public const EActivity.PreConditionType PreConditionType_SINGLE_GAME_SURVIVAL = 18;
	public const EActivity.PreConditionType PreConditionType_BRING_PET = 19;
	public const EActivity.PreConditionType PreConditionType_SINGLE_GAME_RESTORE = 20;
	public const EActivity.PreConditionType PreConditionType_SINGLE_GAME_BE_RESTORED = 21;
	public const EActivity.PreConditionType PreConditionType_GROUP_WITH_CONFIDANT = 22;
	public const EActivity.PreConditionType PreConditionType_GROUP_WITH_MENTOR = 23;
	public const EActivity.PreConditionType PreConditionType_GROUP_WITH_STUDENT = 24;
	public const EActivity.PreConditionType PreConditionType_GAMEMISSION = 25;
	public const EActivity.PreConditionType PreConditionType_SECRET_MISSION = 26;
	public const EActivity.PreConditionType PreConditionType_GROUP_WITH_FRIEND = 27;
	public const EActivity.PreConditionType PreConditionType_ACTIVITY_END_MATCH = 28;
	public const EActivity.PreConditionType PreConditionType_LOCATION_DAMAGE = 29;
	public const EActivity.PreConditionType PreConditionType_LOCATION_REVIVAL_COUNT = 30;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_WP_TYPE_KILL = 31;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_WP_TYPE_DAMAGE = 32;
	public const EActivity.PreConditionType PreConditionType_PVE_DIFFICULTY = 35;
	public const EActivity.PreConditionType PreConditionType_CUSTOM_EVENT = 36;
	public const EActivity.PreConditionType PreConditionType_WORKSHOP_CODE_PLAYED = 37;
	public const EActivity.PreConditionType PreConditionType_ACTIVE_POINTS = 38;
	public const EActivity.PreConditionType PreConditionType_UGC_CUSTOMIZE_MISSION_KEY = 39;
	public const EActivity.PreConditionType PreConditionType_WEARING_SPEC_ITEM = 40;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_RANK_YEAR = 41;
	public const EActivity.PreConditionType PreConditionType_AFTER_SPECIAL_TIME = 42;
	public const EActivity.PreConditionType PreConditionType_BEFORE_SPECIAL_TIME = 43;
	public const EActivity.PreConditionType PreConditionType_UGC_TRIGGER_TASK = 44;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_LOADOUT_USED_COUNT = 45;
	public const EActivity.PreConditionType PreConditionType_SEVENTHB_SPECIFIED_WP_PURCHASE_COUNT = 46;
	public const EActivity.PreConditionType PreConditionType_ICE_WALL_GLOO_MODULE_COUNT = 47;
	public const EActivity.PreConditionType PreConditionType_INTERACTION_ITEM_ID = 48;
	public const EActivity.PreConditionType PreConditionType_HOT_ZONE_ID = 49;
	public const EActivity.PreConditionType PreConditionType_COMMON_SHARE = 50;
	public const EActivity.PreConditionType PreConditionType_TOUCH_ICE_SCULPTURE_TYPE = 51;
	public const EActivity.PreConditionType PreConditionType_LOCATION_KILL = 52;
	public const EActivity.PreConditionType PreConditionType_EIGHTHB_PERFORM_TRAIN_EVENT_TYPE = 53;
	public const EActivity.PreConditionType PreConditionType_EIGHTHB_GET_UNLIMITED_ITEM_COUNT = 54;
	public const EActivity.PreConditionType PreConditionType_EIGHTHB_USE_UNLIMITED_ITEM_COUNT = 55;
	public const EActivity.PreConditionType PreConditionType_LIMITEDEVENT_ID = 56;
	public const EActivity.PreConditionType PreConditionType_HOT_ZONE_MOVE = 57;
	public const EActivity.PreConditionType PreConditionType_INTERACTION_BAG_ITEM_ID = 58;
	public const EActivity.PreConditionType PreConditionType_HOT_ZONE_TAKE_PHOTO_RECORD_VIDEO = 59;
	public const EActivity.PreConditionType PreConditionType_HOT_ZONE_TAKE_PHOTO = 60;
	public const EActivity.PreConditionType PreConditionType_IS_DRIVER = 61;
	public const EActivity.PreConditionType PreConditionType_BAG_ITEM_INTERACTION_TYPE = 62;
	public const EActivity.PreConditionType PreConditionType_AVATAR_SKILL = 63;
	public const EActivity.PreConditionType PreConditionType_TAKE_PHOTO_TRIGGER_ITEMS = 64;
	public const EActivity.PreConditionType PreConditionType_SF50B_CAREER_ID = 65;
	public const EActivity.PreConditionType PreConditionType_SF50B_GHOSTDOM_ID = 66;
	public const EActivity.PreConditionType PreConditionType_NCOLOR25B_KEEPSAKE_ITEM_ID = 67;
	public const EActivity.PreConditionType PreConditionType_USED_CERTAIN_VOICE_COUNT = 68;
	public const EActivity.PreConditionType PreConditionType_CS_SPECIAL_MODE = 69;
	public const EActivity.PreConditionType PreConditionType_USED_COUNT_ITEM_ID = 70;
	public const EActivity.PreConditionType PreConditionType_USED_COUNT_SKILL_ID = 71;
	public const EActivity.PreConditionType PreConditionType_EFFECT_DAMAGE_SKILL_ID = 72;
	public const EActivity.PreConditionType PreConditionType_MULTIPLE_MATCHMODE = 73;
	public const EActivity.PreConditionType PreConditionType_NCOLOR_INTERACTION_ITEM_ID = 74;
	public const EActivity.PreConditionType PreConditionType_MULTIPLE_GAMEMODE = 75;
	public const EActivity.PreConditionType PreConditionType_INGAME_VEHICLE_ID = 76;
	public const EActivity.PreConditionType PreConditionType_GET_COUNT_IIV_ITEM_ID = 77;
	public const EActivity.PreConditionType PreConditionType_GAMEPLAY_ITEM_INFLICT_DAMAGE = 78;
	public const EActivity.PreConditionType PreConditionType_GAMEPLAY_ITEM_KILL_COUNT = 79;
	public const EActivity.PreConditionType PreConditionType_CERTAIN_WP_DAMAGE = 80;
	public const EActivity.PreConditionType PreConditionType_GAMEPLAY_ITEM_ASSIST_COUNT = 81;
	public const EActivity.PreConditionType PreConditionType_ENTER_PLACE_COUNT = 82;
	public const EActivity.PreConditionType PreConditionType_OCCUPY_AIRDROP_COUNT = 83;
	public const EActivity.PreConditionType PreConditionType_GAMEPLAY_USE_SKILL_COUNT = 84;
	public const EActivity.PreConditionType PreConditionType_ATTACHMENT_WP_KILL_COUNT = 85;
	public const EActivity.PreConditionType PreConditionType_ACHIEVEMENT_SUB_TYPE = 86;
	public const EActivity.PreConditionType PreConditionType_ATTACHMENT_WP_DAMAGE_COUNT = 87;
	public const EActivity.PreConditionType PreConditionType_VAULT_OPEN_COUNT = 88;
	public const EActivity.PreConditionType PreConditionType_CUSTOM_ROOM_GAMEMODE = 89;
	public const EActivity.PreConditionType PreConditionType_CUSTOM_ROOM_PRESET = 90;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ConditionType // TypeDefIndex: 6517
{

	// Fields
	public int value__; // 0x0
	public const EActivity.ConditionType ConditionType_NONE = 0;
	public const EActivity.ConditionType ConditionType_PLAY = 1;
	public const EActivity.ConditionType ConditionType_KILL = 2;
	public const EActivity.ConditionType ConditionType_ONLINEMINITES = 3;
	public const EActivity.ConditionType ConditionType_GAMEMINITES = 4;
	public const EActivity.ConditionType ConditionType_ANYDAYLOGIN = 5;
	public const EActivity.ConditionType ConditionType_RECHARGECUMU = 6;
	public const EActivity.ConditionType ConditionType_EXCHANGE = 7;
	public const EActivity.ConditionType ConditionType_SHARECUMU = 8;
	public const EActivity.ConditionType ConditionType_BIND = 9;
	public const EActivity.ConditionType ConditionType_EP = 10;
	public const EActivity.ConditionType ConditionType_LEVEL_UP = 11;
	public const EActivity.ConditionType ConditionType_SEND_GIFT = 12;
	public const EActivity.ConditionType ConditionType_GROUP_WITH_FRIEND = 14;
	public const EActivity.ConditionType ConditionType_GEMSCONSUMECUMU = 15;
	public const EActivity.ConditionType ConditionType_RETURNER = 16;
	public const EActivity.ConditionType ConditionType_RETURN_INVITER = 17;
	public const EActivity.ConditionType ConditionType_OPTIONAL_HOTFIX = 18;
	public const EActivity.ConditionType ConditionType_REBATE_CARD = 19;
	public const EActivity.ConditionType ConditionType_CHECK_CLAN = 21;
	public const EActivity.ConditionType ConditionType_WATCH_AD = 22;
	public const EActivity.ConditionType ConditionType_PRELOGIN = 23;
	public const EActivity.ConditionType ConditionType_GAIN_BADGE = 24;
	public const EActivity.ConditionType ConditionType_SIT_ON_THRONE = 25;
	public const EActivity.ConditionType ConditionType_GOOGLE_ENGAGEMENT_REWARDS = 26;
	public const EActivity.ConditionType ConditionType_GROUP_WITH_CLAN_MEMBER = 27;
	public const EActivity.ConditionType ConditionType_WATCH_AD_AFTER_MATCH = 28;
	public const EActivity.ConditionType ConditionType_LOTTERY_CNT = 29;
	public const EActivity.ConditionType ConditionType_WIN = 30;
	public const EActivity.ConditionType ConditionType_REVIVAL = 31;
	public const EActivity.ConditionType ConditionType_RANKING_LEVEL_UP = 32;
	public const EActivity.ConditionType ConditionType_LOADOUT = 33;
	public const EActivity.ConditionType ConditionType_AVATAR_LEVEL_UP = 34;
	public const EActivity.ConditionType ConditionType_UNLOCKED_SKILL_SLOT = 35;
	public const EActivity.ConditionType ConditionType_EQUIP_CLOTHES = 36;
	public const EActivity.ConditionType ConditionType_EQUIP_COLLECTION = 37;
	public const EActivity.ConditionType ConditionType_EP_CHALLENGE = 38;
	public const EActivity.ConditionType ConditionType_OPTIONAL_HOTFIX_VOICE = 39;
	public const EActivity.ConditionType ConditionType_EMOTE_USE = 40;
	public const EActivity.ConditionType ConditionType_LOADOUT_USE = 41;
	public const EActivity.ConditionType ConditionType_TEAMMATE_SAVE = 42;
	public const EActivity.ConditionType ConditionType_VEHICLE_DESTROY = 43;
	public const EActivity.ConditionType ConditionType_DAMAGE_IN_MATCH = 44;
	public const EActivity.ConditionType ConditionType_MOVING_DISTANCE = 45;
	public const EActivity.ConditionType ConditionType_PAINT_USE = 46;
	public const EActivity.ConditionType ConditionType_DIFF_WP_USE = 47;
	public const EActivity.ConditionType ConditionType_MEET_CERTAIN_RANK = 48;
	public const EActivity.ConditionType ConditionType_OPTIONAL_MAP = 49;
	public const EActivity.ConditionType ConditionType_LIMITED_EVENT_STORE_PURCHASE = 50;
	public const EActivity.ConditionType ConditionType_ATTENDANCE_SIGNIN = 51;
	public const EActivity.ConditionType ConditionType_MATCHSTATS_ITEM_NUM = 52;
	public const EActivity.ConditionType ConditionType_HEADSHOT = 53;
	public const EActivity.ConditionType ConditionType_CERTAIN_WP_KILLS = 54;
	public const EActivity.ConditionType ConditionType_OPTIONAL_MAP_BERMUDA = 55;
	public const EActivity.ConditionType ConditionType_RESTORE = 57;
	public const EActivity.ConditionType ConditionType_BE_RESTORED = 58;
	public const EActivity.ConditionType ConditionType_NPC_INTERACTION = 59;
	public const EActivity.ConditionType ConditionType_NPC_PHOTO = 60;
	public const EActivity.ConditionType ConditionType_LIMITED_EVENT_RETURNER = 61;
	public const EActivity.ConditionType ConditionType_LIMITED_EVENT_RETURN_INVITER = 62;
	public const EActivity.ConditionType ConditionType_GROUP_WITH_MENTOR = 63;
	public const EActivity.ConditionType ConditionType_ICE_WALL_USE = 64;
	public const EActivity.ConditionType ConditionType_CS_SHOP_COST = 65;
	public const EActivity.ConditionType ConditionType_OPTIONAL_CUT_SCENE = 66;
	public const EActivity.ConditionType ConditionType_OPTIONAL_DOWNLOAD = 67;
	public const EActivity.ConditionType ConditionType_GAMEMISSION_GET = 68;
	public const EActivity.ConditionType ConditionType_GAMEMISSION_FINISH = 69;
	public const EActivity.ConditionType ConditionType_VENDING_MACHINE = 70;
	public const EActivity.ConditionType ConditionType_ACTIVE_SKILL = 71;
	public const EActivity.ConditionType ConditionType_RESURRECTION_POINT_REVIVE_TEAMMATES = 72;
	public const EActivity.ConditionType ConditionType_SECRET_MISSION_CODE_EXCHANGED = 73;
	public const EActivity.ConditionType ConditionType_SECRET_MISSION_EXCHANGE_CODE = 74;
	public const EActivity.ConditionType ConditionType_MUSHROOM_USE = 75;
	public const EActivity.ConditionType ConditionType_DAMAGE_FROM_GRENADE = 76;
	public const EActivity.ConditionType ConditionType_ICE_WALL_RESIST_DAMAGE = 77;
	public const EActivity.ConditionType ConditionType_CERTAIN_WP_TYPE_KILL = 78;
	public const EActivity.ConditionType ConditionType_CERTAIN_WP_TYPE_DAMAGE = 79;
	public const EActivity.ConditionType ConditionType_LOCATION_DAMAGE = 80;
	public const EActivity.ConditionType ConditionType_LOCATION_REVIVAL_COUNT = 81;
	public const EActivity.ConditionType ConditionType_WEB_LIVE_WATCH_TIME = 82;
	public const EActivity.ConditionType ConditionType_GIVE_CUSTOM_CARD = 83;
	public const EActivity.ConditionType ConditionType_ACTIVE_POINTS = 84;
	public const EActivity.ConditionType ConditionType_ZEPPELIN_KILL = 85;
	public const EActivity.ConditionType ConditionType_ZEPPELIN_DBOX_COUNT = 86;
	public const EActivity.ConditionType ConditionType_ZEPPELIN_STAY_TIME = 87;
	public const EActivity.ConditionType ConditionType_SHOP_COST = 88;
	public const EActivity.ConditionType ConditionType_CLIENT_TRIGGER = 89;
	public const EActivity.ConditionType ConditionType_CYBER_MUSHROOM_USE = 90;
	public const EActivity.ConditionType ConditionType_UGC_PUBLISH_MAPS_COUNT = 100;
	public const EActivity.ConditionType ConditionType_UGC_FORWARD_MAPS_COUNT = 101;
	public const EActivity.ConditionType ConditionType_UGC_SUBSCRIBE_MAPS_COUNT = 102;
	public const EActivity.ConditionType ConditionType_UGC_LIKE_MAPS_COUNT = 103;
	public const EActivity.ConditionType ConditionType_UGC_CREATE_ROOM_PLAY_COUNT = 104;
	public const EActivity.ConditionType ConditionType_UGC_MAPS_BE_PLAYED_COUNT = 105;
	public const EActivity.ConditionType ConditionType_UGC_MAPS_BE_LIKED_COUNT = 106;
	public const EActivity.ConditionType ConditionType_UGC_MAPS_BE_SUBSCRIBED_COUNT = 107;
	public const EActivity.ConditionType ConditionType_UGC_MAPS_WIN_COUNT = 108;
	public const EActivity.ConditionType ConditionType_UGC_CUSTOMIZE_MISSION_FINISH_COUNT = 109;
	public const EActivity.ConditionType ConditionType_PVE_COMPLETION_COUNT = 120;
	public const EActivity.ConditionType ConditionType_PVE_BOSS_KILL_COUNT = 121;
	public const EActivity.ConditionType ConditionType_PVE_TALENT_UPGRADE_COUNT = 122;
	public const EActivity.ConditionType ConditionType_SOCCER_SCORES = 130;
	public const EActivity.ConditionType ConditionType_SOCCER_ITEMS_USED_COUNT = 131;
	public const EActivity.ConditionType ConditionType_SOCCER_SKILL_USED_COUNT = 132;
	public const EActivity.ConditionType ConditionType_SOCCER_WIN_COUNT = 133;
	public const EActivity.ConditionType ConditionType_SOCCER_ASSISTANT_COUNT = 134;
	public const EActivity.ConditionType ConditionType_BP_GAIN_EXP = 135;
	public const EActivity.ConditionType ConditionType_VAULT_OPEN_NUM = 136;
	public const EActivity.ConditionType ConditionType_OPEN_LOCK_AIR_DROP_NUM = 137;
	public const EActivity.ConditionType ConditionType_OPEN_TECH_AIR_DROP_NUM = 138;
	public const EActivity.ConditionType ConditionType_INGAME_SHOP_BUY_NUM = 139;
	public const EActivity.ConditionType ConditionType_UPGRADE_WEAPON_BY_CHIP_NUM = 140;
	public const EActivity.ConditionType ConditionType_INGAME_PICKUP_ITEMS = 141;
	public const EActivity.ConditionType ConditionType_PURCHASE_AVATAR = 142;
	public const EActivity.ConditionType ConditionType_EQUIP_PRESET_SKILL = 143;
	public const EActivity.ConditionType ConditionType_CHANGE_PROFILE = 144;
	public const EActivity.ConditionType ConditionType_EQUIP_PET = 145;
	public const EActivity.ConditionType ConditionType_HAVE_MENTOR = 146;
	public const EActivity.ConditionType ConditionType_UNLOCK_ACHIEVEMENT = 147;
	public const EActivity.ConditionType ConditionType_ISLAND_REACH_CNT = 201;
	public const EActivity.ConditionType ConditionType_ISLAND_POINTS = 202;
	public const EActivity.ConditionType ConditionType_ISLAND_KILL = 203;
	public const EActivity.ConditionType ConditionType_FINISH_GLOBAL_TASK_CNT = 204;
	public const EActivity.ConditionType ConditionType_CREDITSCORE_WELL_BEHAVIOR_LOGIN = 205;
	public const EActivity.ConditionType ConditionType_RANKING_CSRANKING_HEROIC_TIMES = 206;
	public const EActivity.ConditionType ConditionType_KING_SLAIN_COUNT = 207;
	public const EActivity.ConditionType ConditionType_MONSTER_INVASION_SLAY_DRAGON = 208;
	public const EActivity.ConditionType ConditionType_PVE_STAGE_CLEAR = 209;
	public const EActivity.ConditionType ConditionType_PVE_LIMITED_TIME_PLAY_TIMES = 210;
	public const EActivity.ConditionType ConditionType_NPC_KILL_NUM = 211;
	public const EActivity.ConditionType ConditionType_WIN_ROUNDS = 212;
	public const EActivity.ConditionType ConditionType_DAMAGE_TO_PVE_DRAGON = 213;
	public const EActivity.ConditionType ConditionType_KILLED_PVE_DRAGON = 214;
	public const EActivity.ConditionType ConditionType_PVE_CHAPTER_PLAY_TIMES = 215;
	public const EActivity.ConditionType ConditionType_CERTAIN_LOADOUT_USED = 216;
	public const EActivity.ConditionType ConditionType_ENTER_OLDFF_COUNT = 217;
	public const EActivity.ConditionType ConditionType_INTERACT_HOLOGRAM_COUNT = 218;
	public const EActivity.ConditionType ConditionType_BATTLE_ZONE_KILLS = 219;
	public const EActivity.ConditionType ConditionType_BATTLE_ZONE_DAMAGE = 220;
	public const EActivity.ConditionType ConditionType_ENTER_WINNER_PALACE_COUNT = 221;
	public const EActivity.ConditionType ConditionType_GLIDER_USE_COUNT = 222;
	public const EActivity.ConditionType ConditionType_SEVENTHB_WP_PURCHASE_COUNT = 223;
	public const EActivity.ConditionType ConditionType_SEVENTHB_SPECIFIED_WP_PURCHASE_COUNT = 224;
	public const EActivity.ConditionType ConditionType_SMASH_ICE_WALL_COUNT = 225;
	public const EActivity.ConditionType ConditionType_ATTACK_ICE_WALL_DAMAGE = 226;
	public const EActivity.ConditionType ConditionType_ICE_WALL_GLOO_MODULE_COUNT = 227;
	public const EActivity.ConditionType ConditionType_VIEW_UGC = 228;
	public const EActivity.ConditionType ConditionType_USE_SLIDERAIL_COUNT = 229;
	public const EActivity.ConditionType ConditionType_WEAPON_EXECUTION_COUNT = 230;
	public const EActivity.ConditionType ConditionType_ITEM_INTERACTION_COUNT = 231;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_JUMP_COUNT = 232;
	public const EActivity.ConditionType ConditionType_COMMON_SHARE = 233;
	public const EActivity.ConditionType ConditionType_NCOLOR_KILL_COUNT = 234;
	public const EActivity.ConditionType ConditionType_NCOLOR_ASSIST_COUNT = 235;
	public const EActivity.ConditionType ConditionType_NCOLOR_REVIVE_COUNT = 236;
	public const EActivity.ConditionType ConditionType_LOCATION_KLILL = 237;
	public const EActivity.ConditionType ConditionType_USE_SLIDERAIL_DISTANCE = 238;
	public const EActivity.ConditionType ConditionType_TOUCH_AURORA_GOLD_COUNT = 239;
	public const EActivity.ConditionType ConditionType_TOUCH_AURORA_ITEM_COUNT = 240;
	public const EActivity.ConditionType ConditionType_TOUCH_ICE_SCULPTURE_COUNT = 241;
	public const EActivity.ConditionType ConditionType_VIEW_WISH_LIST_COUNT = 242;
	public const EActivity.ConditionType ConditionType_USE_EMOTE_COUNT = 243;
	public const EActivity.ConditionType ConditionType_LIKE_COUNT = 244;
	public const EActivity.ConditionType ConditionType_TOUCH_FOOD_COUNT = 245;
	public const EActivity.ConditionType ConditionType_TOUCH_FOOD_BUFF_COUNT = 246;
	public const EActivity.ConditionType ConditionType_TOUCH_CAMEL_ITEM_COUNT = 247;
	public const EActivity.ConditionType ConditionType_HIPPO_EVACUATION = 248;
	public const EActivity.ConditionType ConditionType_HIPPO_KILL_BOT_TIMES = 249;
	public const EActivity.ConditionType ConditionType_HIPPO_BRING_OUT_BENEFITS = 250;
	public const EActivity.ConditionType ConditionType_BUY_BUILDING_COUNT = 251;
	public const EActivity.ConditionType ConditionType_EIGHTHB_OCCUPY_OLDFF_COUNT = 252;
	public const EActivity.ConditionType ConditionType_EIGHTHB_ENTER_OLDFF_COUNT = 253;
	public const EActivity.ConditionType ConditionType_EIGHTHB_BATTLE_ZONE_KILLS = 254;
	public const EActivity.ConditionType ConditionType_EIGHTHB_BATTLE_ZONE_DAMAGE = 255;
	public const EActivity.ConditionType ConditionType_EIGHTHB_BATTLE_ZONE_WIN_COUNT = 256;
	public const EActivity.ConditionType ConditionType_EIGHTHB_PICKUP_UNLIMITED_WEAPON_COUNT = 257;
	public const EActivity.ConditionType ConditionType_EIGHTHB_PERFORM_TRAIN_EVENT_TYPE = 258;
	public const EActivity.ConditionType ConditionType_EIGHTHB_GET_UNLIMITED_ITEM_COUNT = 259;
	public const EActivity.ConditionType ConditionType_EIGHTHB_USE_UNLIMITED_ITEM_COUNT = 260;
	public const EActivity.ConditionType ConditionType_EIGHTHB_GET_UNLIMITED_ITEM_KIND = 262;
	public const EActivity.ConditionType ConditionType_BAG_ITEM_INTERACTION_KIND = 263;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_APPLY_DECORATION = 264;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_DISTRIBUTIOIN = 265;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_GENERATE_AI_TRAIN = 266;
	public const EActivity.ConditionType ConditionType_BIND_RECOVERY_EMAIL = 267;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_MOVE_COUNT = 268;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_MOVE_DISTANCE = 269;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_PROGRESS = 270;
	public const EActivity.ConditionType ConditionType_BAG_ITEM_INTERACTION_COUNT = 271;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_TAKE_PHOTO = 272;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_RECORD_VIDEO = 273;
	public const EActivity.ConditionType ConditionType_HOT_ZONE_TAKE_PHOTO_KIND = 274;
	public const EActivity.ConditionType ConditionType_USE_COINS_SPOT = 275;
	public const EActivity.ConditionType ConditionType_USE_ARMOR_FIXER = 276;
	public const EActivity.ConditionType ConditionType_BUY_HIT_LIST_COUNT = 277;
	public const EActivity.ConditionType ConditionType_TELEPORT_COUNT = 278;
	public const EActivity.ConditionType ConditionType_TAKE_PHOTO_TRIGGER_ITEM_COUNT = 279;
	public const EActivity.ConditionType ConditionType_SF50B_COSPLAY_COUNT = 280;
	public const EActivity.ConditionType ConditionType_SF50B_USE_SKILL_COUNT = 281;
	public const EActivity.ConditionType ConditionType_SF50B_KILL_COUNT = 282;
	public const EActivity.ConditionType ConditionType_SF50B_DAMAGE_VALUE = 283;
	public const EActivity.ConditionType ConditionType_SF50B_GHOSTDOM_KILL_COUNT = 284;
	public const EActivity.ConditionType ConditionType_NCOLOR_GATHER_KEEPSAKE_COUNT = 285;
	public const EActivity.ConditionType ConditionType_USED_CERTAIN_VOICE_COUNT = 286;
	public const EActivity.ConditionType ConditionType_GRENADE_KILL_COUNT = 287;
	public const EActivity.ConditionType ConditionType_ACE_COUNT = 288;
	public const EActivity.ConditionType ConditionType_MVP_COUNT = 289;
	public const EActivity.ConditionType ConditionType_HEAL_TEAMMATE_AMOUNT = 290;
	public const EActivity.ConditionType ConditionType_RECHARG_AND_GAIN_INGAME_GEM = 291;
	public const EActivity.ConditionType ConditionType_NCOLOR_ITEM_INTERACTION_COUNT = 292;
	public const EActivity.ConditionType ConditionType_NCOLOR_BLOODMOON_AIRDROP_COUNT = 293;
	public const EActivity.ConditionType ConditionType_NCOLOR_WIN_BLOODMOON_ROUND_COUNT = 294;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_DAMAGE = 295;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_USED_COUNT = 296;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_KILL_COUNT = 297;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_CREATE_DREAM_COUNT = 298;
	public const EActivity.ConditionType ConditionType_INGAME_LIKE_CNT = 299;
	public const EActivity.ConditionType ConditionType_VEHICLE_MOVE_DISTANCE = 300;
	public const EActivity.ConditionType ConditionType_ESPORTS_JOIN_COUNT = 301;
	public const EActivity.ConditionType ConditionType_MATCH_END_LIKE_CNT = 302;
	public const EActivity.ConditionType ConditionType_USED_REVIVALS_PLATFORM_COUNT = 303;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_GET_ITEM_COUNT = 304;
	public const EActivity.ConditionType ConditionType_IIVSYS_UNLIMITED_VOID_WIN_COUNT = 305;
	public const EActivity.ConditionType ConditionType_IIVSYS_ARRIVED_SHIBUYA_COUNT = 306;
	public const EActivity.ConditionType ConditionType_IIVSYS_SHIBUYA_TELEPORT_COUNT = 307;
	public const EActivity.ConditionType ConditionType_IIVSYS_SHIBUYA_EASTER_EGG_COUNT = 308;
	public const EActivity.ConditionType ConditionType_CARNI25B_BOMB_HIT_COUNT = 309;
	public const EActivity.ConditionType ConditionType_CARNI25B_ENTER_JUMPPAD_BOUNCE_COUNT = 310;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_ITEM_EFFECT = 311;
	public const EActivity.ConditionType ConditionType_CERTAIN_WP_DAMAGES = 312;
	public const EActivity.ConditionType ConditionType_GBSYS_SOCCER_FIELD_WIN_COUNT = 313;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_ENTER_PLACE_COUNT = 314;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_OCCUPY_AIRDROP_COUNT = 315;
	public const EActivity.ConditionType ConditionType_BLUETEARS_WAKEBOARDING_COUNT = 316;
	public const EActivity.ConditionType ConditionType_FINISH_AUTH_AGE = 317;
	public const EActivity.ConditionType ConditionType_VEHICLE_USE_DURATION = 318;
	public const EActivity.ConditionType ConditionType_VEHICLE_USE_MATCH_COUNT = 319;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_SKILL_EFFECT = 320;
	public const EActivity.ConditionType ConditionType_GAMEPLAY_ITEM_EFFECT_KIND = 321;
	public const EActivity.ConditionType ConditionType_FINISH_ZONE_TASK_COUNT = 322;
	public const EActivity.ConditionType ConditionType_GAINED_ABILITY_POINT = 323;
	public const EActivity.ConditionType ConditionType_UPGRADED_ABILITY_POINT_COUNT = 324;
	public const EActivity.ConditionType ConditionType_TRAINING_CENTER_MAP_COMPLETE = 325;
	public const EActivity.ConditionType ConditionType_JSSYS_ENCOURAGE_COUNT = 326;
	public const EActivity.ConditionType ConditionType_ATTACHMENT_WP_KILL_COUNT = 327;
	public const EActivity.ConditionType ConditionType_FINISH_ANY_TRAINING_MAP = 328;
	public const EActivity.ConditionType ConditionType_FULL_LEVEL_ACHIEVEMENT = 329;
	public const EActivity.ConditionType ConditionType_ATTACHMENT_WP_DAMAGE_COUNT = 330;
	public const EActivity.ConditionType ConditionType_LIMITEDEVENT_VAULT_OPEN_COUNT = 331;
	public const EActivity.ConditionType ConditionType_WLSYS_ESCAPE_COLLAPSING_AREA_COUNT = 332;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CircleType // TypeDefIndex: 6518
{

	// Fields
	public int value__; // 0x0
	public const EActivity.CircleType CircleType_NONE = 0;
	public const EActivity.CircleType CircleType_DAILY = 1;
	public const EActivity.CircleType CircleType_WEEKLY = 2;
	public const EActivity.CircleType CircleType_MONTHLY = 3;
	public const EActivity.CircleType CircleType_REPEAT = 4;
	public const EActivity.CircleType CircleType_ALIGN_WITH_ACTIVITYID = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum State // TypeDefIndex: 6519
{

	// Fields
	public int value__; // 0x0
	public const EActivity.State State_RECEIVED = 0;
	public const EActivity.State State_FINISHED = 1;
	public const EActivity.State State_AWARDED = 2;
	public const EActivity.State State_UNRECEIVED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MultiCdtValuesType // TypeDefIndex: 6520
{

	// Fields
	public int value__; // 0x0
	public const EActivity.MultiCdtValuesType MultiCdtValuesType_NONE = 0;
	public const EActivity.MultiCdtValuesType MultiCdtValuesType_SAME_STEP_CDT_VALUES = 1;
	public const EActivity.MultiCdtValuesType MultiCdtValuesType_SPECIFIC_CDT_VALUES = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ActivityType // TypeDefIndex: 6521
{

	// Fields
	public int value__; // 0x0
	public const EActivity.ActivityType ActivityType_NORMAL = 0;
	public const EActivity.ActivityType ActivityType_FIRSTRECHARGE = 1;
	public const EActivity.ActivityType ActivityType_EXCHANGE = 2;
	public const EActivity.ActivityType ActivityType_SHARE = 3;
	public const EActivity.ActivityType ActivityType_BIND = 4;
	public const EActivity.ActivityType ActivityType_FESTIVAL = 5;
	public const EActivity.ActivityType ActivityType_RETURNER = 6;
	public const EActivity.ActivityType ActivityType_RETURN_INVITER = 7;
	public const EActivity.ActivityType ActivityType_WATCH_AD = 8;
	public const EActivity.ActivityType ActivityType_OPTIONAL_HOTFIX = 9;
	public const EActivity.ActivityType ActivityType_CDN_SHOW = 10;
	public const EActivity.ActivityType ActivityType_ANNOUNCE_SHOW = 11;
	public const EActivity.ActivityType ActivityType_PRELOGIN = 12;
	public const EActivity.ActivityType ActivityType_LIMITED_TIME_RECHARGE = 13;
	public const EActivity.ActivityType ActivityType_MONTHLY_RECHARGE = 14;
	public const EActivity.ActivityType ActivityType_MONTHLY_REBATE = 15;
	public const EActivity.ActivityType ActivityType_WEEKLY_REBATE = 16;
	public const EActivity.ActivityType ActivityType_GOOGLE_ENGAGEMENT_REWARDS = 17;
	public const EActivity.ActivityType ActivityType_WATCH_AD_AFTER_MATCH = 18;
	public const EActivity.ActivityType ActivityType_SECOND_RECHARGE = 19;
	public const EActivity.ActivityType ActivityType_OVERVIEW = 20;
	public const EActivity.ActivityType ActivityType_NAVIGATION = 21;
	public const EActivity.ActivityType ActivityType_ACTIVENESS = 22;
	public const EActivity.ActivityType ActivityType_OPTIONAL_HOTFIX_VOICE = 23;
	public const EActivity.ActivityType ActivityType_OPTIONAL_MAP = 24;
	public const EActivity.ActivityType ActivityType_EASTER = 25;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT1 = 26;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT2 = 27;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT3 = 28;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT4 = 29;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT5 = 30;
	public const EActivity.ActivityType ActivityType_OPTIONAL_MAP_BERMUDA = 31;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_BOOYAH = 32;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_BOUNTY = 33;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_MEGAPUNCH = 34;
	public const EActivity.ActivityType ActivityType_CDN_SCROLLVIEW_SHOW = 35;
	public const EActivity.ActivityType ActivityType_TOPUP_EVENT_NEW = 36;
	public const EActivity.ActivityType ActivityType_OPTIONAL_CUT_SCENE = 37;
	public const EActivity.ActivityType ActivityType_OPTIONAL_DOWNLOAD = 38;
	public const EActivity.ActivityType ActivityType_FLASH_GEM_DAILY_ACTIVE = 39;
	public const EActivity.ActivityType ActivityType_FLASH_GEM_LONG_TERM_ACTIVE = 40;
	public const EActivity.ActivityType ActivityType_FLASH_GEM_SECRET_MISSION = 41;
	public const EActivity.ActivityType ActivityType_FLASH_GEM_RECHARGE = 42;
	public const EActivity.ActivityType ActivityType_WEB_EVENT = 43;
	public const EActivity.ActivityType ActivityType_ESPORTS_VISIT_LIVE_PAGE = 101;
	public const EActivity.ActivityType ActivityType_ESPORTS_COMPLETE_QUIZ = 102;
	public const EActivity.ActivityType ActivityType_ESPORTS_SHARE_CARD = 103;
	public const EActivity.ActivityType ActivityType_ESPORTS_SHARE_CARD_COLLECTION_PAGE = 104;
	public const EActivity.ActivityType ActivityType_ESPORTS_VISIT_CENTER = 105;
	public const EActivity.ActivityType ActivityType_ESPORTS_SPLASH_BANNER_WATCH_LIVE = 106;
	public const EActivity.ActivityType ActivityType_EXCHANGE_ONEFROMN = 107;
	public const EActivity.ActivityType ActivityType_ACTIVE_POINT_REWARDS = 108;
	public const EActivity.ActivityType ActivityType_ACTIVE_ONEFROMN = 109;
	public const EActivity.ActivityType ActivityType_CDN_AND_REWARDS = 110;
	public const EActivity.ActivityType ActivityType_OVERVIEW_SMALL_ICON = 111;
	public const EActivity.ActivityType ActivityType_OVERVIEW_BIG_ICON = 112;
	public const EActivity.ActivityType ActivityType_CALENDAR_SHOW = 113;
	public const EActivity.ActivityType ActivityType_INTERACTION = 114;
	public const EActivity.ActivityType ActivityType_HISTORY_INTERACTION = 115;
	public const EActivity.ActivityType ActivityType_CREDITSCORE_WELL_BEHAVIOR = 116;
	public const EActivity.ActivityType ActivityType_RANK_YEAR = 117;
	public const EActivity.ActivityType ActivityType_SEASON_REPLAY = 118;
	public const EActivity.ActivityType ActivityType_RANK_YEAR_SHARING = 119;
	public const EActivity.ActivityType ActivityType_LOGIN_ON_SPECIAL_TIME = 120;
	public const EActivity.ActivityType ActivityType_AUTO_CLAIM = 121;
	public const EActivity.ActivityType ActivityType_HIPPO_CRISIS = 122;
	public const EActivity.ActivityType ActivityType_TENTH_ACTIVITY = 124;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_BERMUDA = 1000;
	public const EActivity.ActivityType ActivityType_PICKONEFROMN = 1001;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_PEAKDAY = 1002;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_SIGNIN = 1003;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_DAILY = 1004;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_SILENT = 1005;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_FIRST_SHARE = 1006;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_WORLD_CHANNEL = 1007;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_GAIN_TOKEN_INMATCH = 1008;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_SPECIAL_MISSION = 1009;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_FIRST_PARTICIPATE = 1010;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_DAILY_SHARE = 1011;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_REP_ONE = 1012;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_REP_TWO = 1013;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_REP_THREE = 1014;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_REP_FOUR = 1015;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_REP_FIVE = 1016;
	public const EActivity.ActivityType ActivityType_LIMITED_EVENT_TEAM_PROTECT = 1017;
	public const EActivity.ActivityType ActivityType_PASSIVE = 2000;
	public const EActivity.ActivityType ActivityType_EIGHTH_SIGNET = 3001;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SubType // TypeDefIndex: 6522
{

	// Fields
	public int value__; // 0x0
	public const EActivity.SubType SubType_NONE = 0;
	public const EActivity.SubType SubType_LIMITED_EVENT_GOLIATH = 1000;
	public const EActivity.SubType SubType_MINIGAME_MONOPOLY = 1001;
	public const EActivity.SubType SubType_LIMITED_EVENT_MVP = 1002;
	public const EActivity.SubType SubType_LIMITED_EVENT_FFWS = 1003;
	public const EActivity.SubType SubType_LIMITED_EVENT_SUPERFIGHTER = 1004;
	public const EActivity.SubType SubType_LIMITED_EVENT_SUPERCAR = 1005;
	public const EActivity.SubType SubType_LIMITED_EVENT_SUTORITO = 1006;
	public const EActivity.SubType SubType_LIMITED_EVENT_FOURSYMBOLS = 1007;
	public const EActivity.SubType SubType_LIMITED_EVENT_FOURSYMBOLS_AZURE_DRAGON = 1008;
	public const EActivity.SubType SubType_LIMITED_EVENT_FOURSYMBOLS_WHITE_TIGER = 1009;
	public const EActivity.SubType SubType_LIMITED_EVENT_FOURSYMBOLS_BLACK_TORTOISE = 1010;
	public const EActivity.SubType SubType_LIMITED_EVENT_FOURSYMBOLS_VERMILLION_BIRD = 1011;
	public const EActivity.SubType SubType_LIMITED_EVENT_MUSICFEST = 1012;
	public const EActivity.SubType SubType_LIMITED_EVENT_MOCOMONTH = 1013;
	public const EActivity.SubType SubType_LIMITED_EVENT_BOOYAHDAY21 = 1014;
	public const EActivity.SubType SubType_LIMITED_EVENT_BIS = 1015;
	public const EActivity.SubType Subtype_LIMITED_EVENT_FFWS03 = 1016;
	public const EActivity.SubType Subtype_CUSTOM_EVENT = 1017;
	public const EActivity.SubType Subtype_LIMITED_RETURNER = 1018;
	public const EActivity.SubType Subtype_LIMITED_RETURN_INVITER = 1019;
	public const EActivity.SubType SubType_LIMITED_EVENT_WINTERFEST21B = 1020;
	public const EActivity.SubType Subtype_LIMITED_EVENT_JUMPSUIT = 1021;
	public const EActivity.SubType Subtype_LIMITED_EVENT_HOODEDKILLERB = 1022;
	public const EActivity.SubType Subtype_LIMITED_EVENT_HURRICANEB = 1023;
	public const EActivity.SubType Subtype_LIMITED_EVENT_BOYBANDB = 1024;
	public const EActivity.SubType Subtype_LIMITED_EVENT_RAMPAGE4B = 1025;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB_CHARACTER = 1026;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB_MAP = 1027;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB_EVENT = 1028;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB = 1029;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB_CLOTH = 1030;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIGITALUNIVERSEB_COLLECTION = 1031;
	public const EActivity.SubType Subtype_LIMITED_EVENT_POTENTIAB_TEAM = 1032;
	public const EActivity.SubType Subtype_LIMITED_EVENT_POTENTIAB_DASH = 1033;
	public const EActivity.SubType Subtype_LIMITED_EVENT_POTENTIAB_REMOTE = 1034;
	public const EActivity.SubType Subtype_LIMITED_EVENT_POTENTIAB_SKILL = 1035;
	public const EActivity.SubType Subtype_LIMITED_EVENT_POTENTIAB_EXPLORE = 1036;
	public const EActivity.SubType Subtype_LIMITED_EVENT_FFWS2022B = 1037;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NEWAGEB = 1038;
	public const EActivity.SubType Subtype_LIMITED_EVENT_KITCHENB = 1039;
	public const EActivity.SubType Subtype_LIMITED_EVENT_TRENDAGENT = 1040;
	public const EActivity.SubType Subtype_LIMITED_EVENT_VILLAINB = 1041;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SIXTHB = 1042;
	public const EActivity.SubType Subtype_LIMITED_EVENT_WINTERLAND23B = 1043;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CHAOS24B = 1044;
	public const EActivity.SubType Subtype_LIMITED_EVENT_PERSONAB = 1045;
	public const EActivity.SubType Subtype_LIMITED_EVENT_PERSONAB_ANGLE = 1046;
	public const EActivity.SubType Subtype_LIMITED_EVENT_PERSONAB_DEVIL = 1047;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SEVENTHB = 1048;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SEVENTHB_INTERACTION = 1049;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SEVENTHB_WARMUP = 1050;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SEVENTHB_SIGNBOARD = 1051;
	public const EActivity.SubType Subtype_LIMITED_EVENT_GLOOWORLD = 1052;
	public const EActivity.SubType Subtype_LIMITED_EVENT_BOOYAHDAY24B = 1053;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NCOLOR24B = 1054;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NCOLOR24B_LOADING = 1055;
	public const EActivity.SubType Subtype_LIMITED_EVENT_WINTERLAND24B = 1056;
	public const EActivity.SubType Subtype_LIMITED_EVENT_RAMADAN25B = 1057;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CITYHEROBOY25B = 1058;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CREATE25B = 1059;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CREATE25B_WARMUP = 1060;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CREATE25B_ATLAS = 1061;
	public const EActivity.SubType Subtype_LIMITED_EVENT_PONY25B = 1062;
	public const EActivity.SubType Subtype_LIMITED_EVENT_PONY25B_WARMUP = 1063;
	public const EActivity.SubType Subtype_EIGHTH_SIGNET_NORMAL = 1064;
	public const EActivity.SubType Subtype_EIGHTH_SIGNET_EGG = 1065;
	public const EActivity.SubType Subtype_LIMITED_EVENT_EIGHTHB = 1066;
	public const EActivity.SubType Subtype_LIMITED_EVENT_EIGHTHB_WARMUP = 1067;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NCOLOR25B = 1068;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NCOLOR25B_LOADING = 1069;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B = 1070;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B_REAPER = 1071;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B_SUMMONER = 1072;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B_TRACKER = 1073;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B_PHANTOM = 1074;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SF50B_SCAVENGER = 1075;
	public const EActivity.SubType Subtype_LIMITED_EVENT_DIWALI25B = 1076;
	public const EActivity.SubType Subtype_LIMITED_EVENT_WINTERLAND25B = 1077;
	public const EActivity.SubType Subtype_LIMITED_EVENT_WINTERLAND25B_DREAM_TITLE = 1078;
	public const EActivity.SubType Subtype_LIMITED_EVENT_FLAME25B = 1079;
	public const EActivity.SubType Subtype_LIMITED_EVENT_IIVSYS = 1080;
	public const EActivity.SubType Subtype_LIMITED_EVENT_IIVSYS_LOADING = 1081;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CARNI25B = 1082;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CARNI25B_CS_RELATED = 1083;
	public const EActivity.SubType Subtype_LIMITED_EVENT_CARNI25B_BR_RELATED = 1084;
	public const EActivity.SubType Subtype_LIMITED_EVENT_TREA25B = 1085;
	public const EActivity.SubType Subtype_LIMITED_EVENT_BLUETEARS26B = 1086;
	public const EActivity.SubType Subtype_LIMITED_EVENT_GBSYS = 1087;
	public const EActivity.SubType Subtype_LIMITED_EVENT_ECLIPSE26B = 1088;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NINTHSYS = 1089;
	public const EActivity.SubType Subtype_LIMITED_EVENT_BM26SYS = 1090;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NB1RESYS = 1091;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NB1RESYS_LOADING = 1092;
	public const EActivity.SubType Subtype_LIMITED_EVENT_JSSYS = 1093;
	public const EActivity.SubType Subtype_LIMITED_EVENT_SASYS = 1094;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NB2RESYS = 1095;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NB2RESYS_LOADING = 1096;
	public const EActivity.SubType Subtype_LIMITED_EVENT_NIPSYS = 1097;
	public const EActivity.SubType Subtype_LIMITED_EVENT_WL26SYS = 1098;
	public const EActivity.SubType Subtype_LIMITED_EVENT_TENTHSPECIALSYS = 1099;
	public const EActivity.SubType Subtype_LIMITED_EVENT_TENTHSPECIALSYS_UPGRADE = 1100;
	public const EActivity.SubType SubType_SECRET_MISSION_CODE_EXCHANGED = 2001;
	public const EActivity.SubType SubType_SECRET_MISSION_EXCHANGE_CODE = 2002;
	public const EActivity.SubType SubType_ACTIVITY_NO_READ_TIPS = 2100;
	public const EActivity.SubType SubType_CUSTOM_EVENT_UGC = 2101;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TabType // TypeDefIndex: 6523
{

	// Fields
	public int value__; // 0x0
	public const EActivity.TabType TabType_NONE = 0;
	public const EActivity.TabType TabType_NORMAL = 1;
	public const EActivity.TabType TabType_FESTIVAL1 = 2;
	public const EActivity.TabType TabType_FESTIVAL2 = 3;
	public const EActivity.TabType TabType_GW1 = 4;
	public const EActivity.TabType TabType_GW2 = 5;
	public const EActivity.TabType TabType_LARGE_FESTIVAL = 6;
	public const EActivity.TabType TabType_ACTIVENESS = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Operation // TypeDefIndex: 6524
{

	// Fields
	public int value__; // 0x0
	public const EActivity.Operation Operation_NONE = 0;
	public const EActivity.Operation Operation_RECEIVE = 1;
	public const EActivity.Operation Operation_CANCEL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BingoActivityRewardsState // TypeDefIndex: 6525
{

	// Fields
	public int value__; // 0x0
	public const EActivity.BingoActivityRewardsState BingoActivityRewardsState_INIT = 0;
	public const EActivity.BingoActivityRewardsState BingoActivityRewardsState_AWARDED = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BingoActivityLevel // TypeDefIndex: 6526
{

	// Fields
	public int value__; // 0x0
	public const EActivity.BingoActivityLevel BingoActivityLevel_NONE = 0;
	public const EActivity.BingoActivityLevel BingoActivityLevel_LOW = 1;
	public const EActivity.BingoActivityLevel BingoActivityState_MEDIUM = 2;
	public const EActivity.BingoActivityLevel BingoActivityState_HIGH = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EventMissionType // TypeDefIndex: 6527
{

	// Fields
	public int value__; // 0x0
	public const EActivity.EventMissionType EventMissionType_NONE = 0;
	public const EActivity.EventMissionType EventMissionType_ACT_LOTTERY = 1;
	public const EActivity.EventMissionType EventMissionType_GAME_MODE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Platform // TypeDefIndex: 6528
{

	// Fields
	public int value__; // 0x0
	public const EActivity.Platform Platform_NONE = 0;
	public const EActivity.Platform Platform_GP = 1;
	public const EActivity.Platform Platform_IOS = 2;
	public const EActivity.Platform Platform_HUAWEI = 3;
	public const EActivity.Platform Platform_XIAOMI = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EndMatch // TypeDefIndex: 6529
{

	// Fields
	public int value__; // 0x0
	public const EActivity.EndMatch EndMatch_BY_ALL = 0;
	public const EActivity.EndMatch EndMatch_BY_ROOM = 1;
	public const EActivity.EndMatch EndMatch_BY_MATCH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Switch // TypeDefIndex: 6530
{

	// Fields
	public int value__; // 0x0
	public const EActivity.Switch Switch_NONE = 0;
	public const EActivity.Switch Switch_TARGETED_ACTIVITY = 1;
	public const EActivity.Switch Switch_CUSTOM_ROOM_PRESET_STRICT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ShareType // TypeDefIndex: 6531
{

	// Fields
	public int value__; // 0x0
	public const EActivity.ShareType ShareType_NONE = 0;
	public const EActivity.ShareType ShareType_WORKSHOP_MAP = 1;
}
