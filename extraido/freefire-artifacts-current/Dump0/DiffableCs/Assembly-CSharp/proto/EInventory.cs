// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EInventory // TypeDefIndex: 6487
{

	// Methods

	// RVA: 0x3985784 Offset: 0x3985784 VA: 0x3985784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemType // TypeDefIndex: 6456
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ItemType ItemType_NONE = 0;
	public const EInventory.ItemType ItemType_AVATAR = 1;
	public const EInventory.ItemType ItemType_CLOTHES = 2;
	public const EInventory.ItemType ItemType_LIMITEDCARD = 3;
	public const EInventory.ItemType ItemType_TREASUREBOX = 4;
	public const EInventory.ItemType ItemType_LOADOUTBOX = 5;
	public const EInventory.ItemType ItemType_ROOMCARD = 6;
	public const EInventory.ItemType ItemType_BUNDLE = 7;
	public const EInventory.ItemType ItemType_DEBRIS = 8;
	public const EInventory.ItemType ItemType_COLLECTION = 9;
	public const EInventory.ItemType ItemType_VIRTUAL = 10;
	public const EInventory.ItemType ItemType_BONUSCARD = 11;
	public const EInventory.ItemType ItemType_STICKER = 12;
	public const EInventory.ItemType ItemType_PET = 13;
	public const EInventory.ItemType ItemType_BATTLEFLAG = 14;
	public const EInventory.ItemType ItemType_EP_DEBRIS = 15;
	public const EInventory.ItemType ItemType_OPTIONAL_BUNDLE = 17;
	public const EInventory.ItemType ItemType_HYPERBOOK = 18;
	public const EInventory.ItemType ItemType_TAILOR_EFFECT = 19;
	public const EInventory.ItemType ItemType_BP_EXP = 20;
	public const EInventory.ItemType ItemType_BR_RANKING_POINTS = 21;
	public const EInventory.ItemType ItemType_CS_PROTECT_POINTS = 22;
	public const EInventory.ItemType ItemType_COLLAB = 23;
	public const EInventory.ItemType ItemType_SPARKPET = 24;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemSubType // TypeDefIndex: 6457
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ItemSubType ItemSubType_NONE = 0;
	public const EInventory.ItemSubType ItemSubType_LOTTERYTOKEN = 2;
	public const EInventory.ItemSubType ItemSubType_ELITEPASS = 3;
	public const EInventory.ItemSubType ItemSubType_VOUCHER = 4;
	public const EInventory.ItemSubType ItemSubType_RENAMECARD = 5;
	public const EInventory.ItemSubType ItemSubType_REDENVELOPE = 6;
	public const EInventory.ItemSubType ItemSubType_PETFOOD = 7;
	public const EInventory.ItemSubType ItemSubType_FORGECURRENCY = 8;
	public const EInventory.ItemSubType ItemSubType_PETACTION = 9;
	public const EInventory.ItemSubType ItemSubType_PETSKIN = 10;
	public const EInventory.ItemSubType ItemSubType_REVIVETOKEN = 11;
	public const EInventory.ItemSubType ItemSubType_AVATARLEVELCARD = 12;
	public const EInventory.ItemSubType ItemSubType_CHIP = 13;
	public const EInventory.ItemSubType ItemSubType_GUILD_TOKEN = 14;
	public const EInventory.ItemSubType ItemSubType_PETSKILL = 15;
	public const EInventory.ItemSubType ItemSubType_CRATE = 16;
	public const EInventory.ItemSubType ItemSubType_GENERAL_DEBRIS = 17;
	public const EInventory.ItemSubType ItemSubType_LIMITED_EVENT_POINTS = 18;
	public const EInventory.ItemSubType ItemSubType_TIME_LIMITED_LOTTERYTOKEN = 19;
	public const EInventory.ItemSubType ItemSubType_LIMITED_EVENT_BOUNTY_TOKEN = 20;
	public const EInventory.ItemSubType ItemSubType_TRAINING_TOKEN = 21;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_NORMAL = 22;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_ADVANCED = 23;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_WEREWOLVES = 24;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_WORKSHOP = 25;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_RUSHING_PETS = 26;
	public const EInventory.ItemSubType ItemSubType_VIPCARD_RESIGN_CARD = 27;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_WORKSHOP_FREE = 28;
	public const EInventory.ItemSubType ItemSubType_FLASH_GEM = 29;
	public const EInventory.ItemSubType ItemSubType_KEEP_SCORE_CARD = 30;
	public const EInventory.ItemSubType ItemSubType_DOUBLE_BONUS_CARD = 31;
	public const EInventory.ItemSubType ItemSubType_LIMITED_CARD_ALLAVATAR = 32;
	public const EInventory.ItemSubType ItemSubType_SKILL_MAX_LEVEL_CARD = 33;
	public const EInventory.ItemSubType ItemSubType_CS_KEEP_SCORE_CARD = 34;
	public const EInventory.ItemSubType ItemSubType_LINK_AVATAR_LIMITED_CARD_EXTRA = 35;
	public const EInventory.ItemSubType ItemSubType_TAILOR_TRIGGER_EFFECT = 36;
	public const EInventory.ItemSubType ItemSubType_TAILOR_SPOTLIGHT_EFFECT = 37;
	public const EInventory.ItemSubType ItemSubType_TAILOR_HALO_EFFECT = 38;
	public const EInventory.ItemSubType ItemSubType_TAILOR_PERMANENT_EFFECT = 39;
	public const EInventory.ItemSubType ItemSubType_CUSTOM_EVENT_SHARE_TOKEN = 40;
	public const EInventory.ItemSubType ItemSubType_ELITEPASS_PP2 = 41;
	public const EInventory.ItemSubType ItemSubType_LIMITED_CARD_ALLPET = 42;
	public const EInventory.ItemSubType ItemSubType_LIMITED_CARD_ALLLOADOUT = 43;
	public const EInventory.ItemSubType ItemSubType_METROPOLIS_TOKEN = 44;
	public const EInventory.ItemSubType ItemSubType_WORKSHOP_TOKEN = 45;
	public const EInventory.ItemSubType ItemSubType_PVE_REVIVE_TOKEN = 46;
	public const EInventory.ItemSubType ItemSubType_PVE_ONE_TIME_BUFF = 47;
	public const EInventory.ItemSubType ItemSubType_KEEP_RANK_CARD = 48;
	public const EInventory.ItemSubType ItemSubType_CS_KEEP_RANK_CARD = 49;
	public const EInventory.ItemSubType ItemSubType_EVOGUN_TOKEN = 50;
	public const EInventory.ItemSubType ItemSubType_HYPERBOOK_TOKEN = 51;
	public const EInventory.ItemSubType ItemSubType_TAILOR_TOKEN = 52;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_CLAN = 53;
	public const EInventory.ItemSubType ItemSubType_CLAN_BONUS_RANK_CARD = 54;
	public const EInventory.ItemSubType ItemSubType_GROUP_NO_DEDUCT_CARD = 55;
	public const EInventory.ItemSubType ItemSubType_MONSTER_INVASION_BOSS_TOKEN = 56;
	public const EInventory.ItemSubType ItemSubType_MONSTER_INVASION_DRAGON_TOKEN = 57;
	public const EInventory.ItemSubType ItemSubType_WORKSHOP_VIP_WEEKLY_CARD = 58;
	public const EInventory.ItemSubType ItemSubType_WORKSHOP_VIP_MONTHLY_CARD = 59;
	public const EInventory.ItemSubType ItemSubType_ICE_WALL_GLOO_MODULE = 60;
	public const EInventory.ItemSubType ItemSubType_LOTTERY_DOUBLEWHEEL_KEY = 61;
	public const EInventory.ItemSubType ItemSubType_ROOMCARD_ADVANCED_PRIVILEGE = 62;
	public const EInventory.ItemSubType ItemSubType_MEMBERSHIP = 63;
	public const EInventory.ItemSubType ItemSubType_DOUBLE_BONUS_CARD_NEW_BR = 64;
	public const EInventory.ItemSubType ItemSubType_DOUBLE_BONUS_CARD_NEW_CS = 65;
	public const EInventory.ItemSubType ItemSubType_DRAWSHOP_TIME_LIMIT_COUPON = 66;
	public const EInventory.ItemSubType ItemSubType_SPARKPET_ACCESSORY = 67;
	public const EInventory.ItemSubType ItemSubType_SOCIAL_HALL_PRIVILEGE_ITEM = 68;
	public const EInventory.ItemSubType ItemSubType_SPARKPET_COLOR = 69;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CollectionType // TypeDefIndex: 6458
{

	// Fields
	public int value__; // 0x0
	public const EInventory.CollectionType CollectionType_NONE = 0;
	public const EInventory.CollectionType CollectionType_BANNER = 1;
	public const EInventory.CollectionType CollectionType_HEADPIC = 2;
	public const EInventory.CollectionType CollectionType_LOOTBOX = 3;
	public const EInventory.CollectionType CollectionType_GAMEBAG = 4;
	public const EInventory.CollectionType CollectionType_PARACHUTE = 5;
	public const EInventory.CollectionType CollectionType_SKATE = 6;
	public const EInventory.CollectionType CollectionType_WEAPON_SKIN = 7;
	public const EInventory.CollectionType CollectionType_VIHICLE_SKIN = 8;
	public const EInventory.CollectionType CollectionType_EMOTE = 9;
	public const EInventory.CollectionType CollectionType_PIN = 10;
	public const EInventory.CollectionType CollectionType_Flight = 11;
	public const EInventory.CollectionType CollectionType_GROUPANIM = 12;
	public const EInventory.CollectionType CollectionType_MUSIC = 13;
	public const EInventory.CollectionType CollectionType_TRANSFORM_EMOTE = 14;
	public const EInventory.CollectionType CollectionType_TITLE = 16;
	public const EInventory.CollectionType CollectionType_ACTION_JUMP = 17;
	public const EInventory.CollectionType CollectionType_ACTION_FIRST_AID_KIT = 18;
	public const EInventory.CollectionType CollectionType_ACTION_CROSS_WINDOW = 19;
	public const EInventory.CollectionType CollectionType_ACTION_FALL = 20;
	public const EInventory.CollectionType CollectionType_QUICK_CHAT = 21;
	public const EInventory.CollectionType CollectionType_SKILL_SKIN = 22;
	public const EInventory.CollectionType CollectionType_FINAL_SHOT = 23;
	public const EInventory.CollectionType CollectionType_SUPER_EMOTE = 24;
	public const EInventory.CollectionType CollectionType_LOADING_CARD = 25;
	public const EInventory.CollectionType CollectionType_PHOTO_FRAME = 26;
	public const EInventory.CollectionType CollectionType_AVATAR_FRAME = 27;
	public const EInventory.CollectionType CollectionType_GROUP_PHOTO = 28;
	public const EInventory.CollectionType CollectionType_STICKER = 29;
	public const EInventory.CollectionType CollectionType_FINISH_MOVE = 30;
	public const EInventory.CollectionType CollectionType_ACTION_RESCUE = 31;
	public const EInventory.CollectionType CollectionType_MVP_HEAD_SIGN = 32;
	public const EInventory.CollectionType CollectionType_MVP_INFO_BOARD = 33;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClothesType // TypeDefIndex: 6459
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ClothesType ClothesType_NONE = 0;
	public const EInventory.ClothesType ClothesType_HEAD = 1;
	public const EInventory.ClothesType ClothesType_GLOVE = 2;
	public const EInventory.ClothesType ClothesType_COAT = 3;
	public const EInventory.ClothesType ClothesType_PANTS = 4;
	public const EInventory.ClothesType ClothesType_SHOE = 5;
	public const EInventory.ClothesType ClothesType_WAIST = 6;
	public const EInventory.ClothesType ClothesType_EYE = 7;
	public const EInventory.ClothesType ClothesType_FACE = 8;
	public const EInventory.ClothesType ClothesType_PARACHUTE = 9;
	public const EInventory.ClothesType ClothesType_PARACHUTE_BAG = 10;
	public const EInventory.ClothesType ClothesType_HAIR = 11;
	public const EInventory.ClothesType ClothesType_SET = 12;
	public const EInventory.ClothesType ClothesType_HEAD_ADDITIVE = 14;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum GenderType // TypeDefIndex: 6460
{

	// Fields
	public int value__; // 0x0
	public const EInventory.GenderType GenderType_NONE = 0;
	public const EInventory.GenderType GenderType_WOMAN = 1;
	public const EInventory.GenderType GenderType_MAN = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AwardType // TypeDefIndex: 6461
{

	// Fields
	public int value__; // 0x0
	public const EInventory.AwardType AwardType_NONE = 0;
	public const EInventory.AwardType AwardType_ITEM = 1;
	public const EInventory.AwardType AwardType_COINS = 2;
	public const EInventory.AwardType AwardType_GEMS = 3;
	public const EInventory.AwardType AwardType_SKILL = 4;
	public const EInventory.AwardType AwardType_EXP = 5;
	public const EInventory.AwardType AwardType_ACTIVENESS = 6;
	public const EInventory.AwardType AwardType_ACCELERATORS = 7;
	public const EInventory.AwardType AwardType_LIMITED_EVENT_BADGE = 8;
	public const EInventory.AwardType AwardType_LIKE_ITEM = 10;
	public const EInventory.AwardType AwardType_CUSTOM_CARD = 11;
	public const EInventory.AwardType AWardType_ACTIVE_POINTS = 12;
	public const EInventory.AwardType AwardType_BR_RANKING_POINTS = 13;
	public const EInventory.AwardType AwardType_CS_PROTECT_POINTS = 14;
	public const EInventory.AwardType AwardType_HIPPO_MONEY = 15;
	public const EInventory.AwardType AwardType_HIPPO_ITEM = 16;
	public const EInventory.AwardType AwardType_SPARK_GACHA_DRAW_COUNT = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LikeItemType // TypeDefIndex: 6462
{

	// Fields
	public int value__; // 0x0
	public const EInventory.LikeItemType LikeItemType_NONE = 0;
	public const EInventory.LikeItemType LikeItemType_UGC_ROOM_TIMES = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CurrencyType // TypeDefIndex: 6463
{

	// Fields
	public int value__; // 0x0
	public const EInventory.CurrencyType CurrencyType_NONE = 0;
	public const EInventory.CurrencyType CurrencyType_COINS = 1;
	public const EInventory.CurrencyType CurrencyType_GEMS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LimitedCardType // TypeDefIndex: 6464
{

	// Fields
	public int value__; // 0x0
	public const EInventory.LimitedCardType LimitedCardType_NONE = 0;
	public const EInventory.LimitedCardType LimitedCardType_ITEM_TIME = 1;
	public const EInventory.LimitedCardType LimitedCardType_ITEM_NUM = 2;
	public const EInventory.LimitedCardType LimitedCardType_DISCOUNT = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BonusCardType // TypeDefIndex: 6465
{

	// Fields
	public int value__; // 0x0
	public const EInventory.BonusCardType BonusCardType_NONE = 0;
	public const EInventory.BonusCardType BonusCardType_GOLD = 1;
	public const EInventory.BonusCardType BonusCardType_EXP = 2;
	public const EInventory.BonusCardType BonusCardType_EPDEBRIS = 3;
	public const EInventory.BonusCardType BonusCardType_MENTORING_INTIMACY = 4;
	public const EInventory.BonusCardType BonusCardType_PROFILE_LINK = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VoucherType // TypeDefIndex: 6466
{

	// Fields
	public int value__; // 0x0
	public const EInventory.VoucherType VoucherType_NONE = 0;
	public const EInventory.VoucherType VoucherType_COINS = 1;
	public const EInventory.VoucherType VoucherType_GEMS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TransReason // TypeDefIndex: 6467
{

	// Fields
	public int value__; // 0x0
	public const EInventory.TransReason TransReason_NONE = 0;
	public const EInventory.TransReason TransReason_USECARD = 1;
	public const EInventory.TransReason TransReason_PURCHASE = 2;
	public const EInventory.TransReason TransReason_TREASUREBOX = 3;
	public const EInventory.TransReason TransReason_LOADOUT = 4;
	public const EInventory.TransReason TransReason_MATCH = 5;
	public const EInventory.TransReason TransReason_CBT_GIFTS = 6;
	public const EInventory.TransReason TransReason_ATTENDANCE = 7;
	public const EInventory.TransReason TransReason_NEWPLAYERSIGNIN = 8;
	public const EInventory.TransReason TransReason_ACTIVITY = 9;
	public const EInventory.TransReason TransReason_LEVEL_REWARD = 10;
	public const EInventory.TransReason TransReason_MAIL_ATTACHMENT = 11;
	public const EInventory.TransReason TransReason_TOPUP = 12;
	public const EInventory.TransReason TransReason_CLAN = 13;
	public const EInventory.TransReason TransReason_ADMIN = 14;
	public const EInventory.TransReason TransReason_BUNDLE = 15;
	public const EInventory.TransReason TransReason_EXTERNAL_CALL = 16;
	public const EInventory.TransReason TransReason_UNLOCK_PROFIILE = 17;
	public const EInventory.TransReason TransReason_UNLOCK_PROFIILE_REWARD = 18;
	public const EInventory.TransReason TransReason_RENAME = 19;
	public const EInventory.TransReason TransReason_REISSUE = 20;
	public const EInventory.TransReason TransReason_RANK_REWARD = 21;
	public const EInventory.TransReason TransReason_SEASON_REWARD = 22;
	public const EInventory.TransReason TransReason_EPPURCHASE = 23;
	public const EInventory.TransReason TransReason_EPUNLOCK = 24;
	public const EInventory.TransReason TransReason_EPPURCHASE_BADGE = 25;
	public const EInventory.TransReason TransReason_EPCHALLENGE = 26;
	public const EInventory.TransReason TransReason_LOTTERY = 27;
	public const EInventory.TransReason TransReason_LOTTERY_EXTRA_REWARD = 28;
	public const EInventory.TransReason TransReason_UNLOCK_SKILL_SLOT = 29;
	public const EInventory.TransReason TransReason_SEND_GIFT = 30;
	public const EInventory.TransReason TransReason_EPPURCHASE_BUNDLE = 31;
	public const EInventory.TransReason TransReason_EXCHANGESTORE_PURCHASE = 32;
	public const EInventory.TransReason TransReason_CARD = 33;
	public const EInventory.TransReason TransReason_IAPPURCHASE = 34;
	public const EInventory.TransReason TransReason_VETERAN_RETURN = 35;
	public const EInventory.TransReason TransReason_ROOMCARD = 36;
	public const EInventory.TransReason TransReason_CLAN_SIGN_IN = 37;
	public const EInventory.TransReason TransReason_EPPREORDER = 38;
	public const EInventory.TransReason TransReason_CLAN_RACE_UNLOCK = 39;
	public const EInventory.TransReason TransReason_CLAN_RACE_ALL_MEMBER = 40;
	public const EInventory.TransReason TransReason_GIFT_RANK_REWARD = 41;
	public const EInventory.TransReason TransReason_LOTTERY_SPECIAL_EXCHANGE = 42;
	public const EInventory.TransReason TransReason_CHAT_ITEMS = 43;
	public const EInventory.TransReason TransReason_PET_RENAME = 44;
	public const EInventory.TransReason TransReason_FEED_PET = 45;
	public const EInventory.TransReason TransReason_PVE_CARD = 46;
	public const EInventory.TransReason TransReason_DISCOUNTSTORE_PURCHASE = 47;
	public const EInventory.TransReason TransReason_PET_LEVEL_UP = 48;
	public const EInventory.TransReason TransReason_PAY_BUNDLE_WINDOW_PURCHASE = 49;
	public const EInventory.TransReason TransReason_FESTIVAL_ATTENDANCE = 50;
	public const EInventory.TransReason TransReason_AVATAR_LEVEL_CARD = 51;
	public const EInventory.TransReason TransReason_FINISH_BINGO_ACTIVITY = 52;
	public const EInventory.TransReason TransReason_BINGO_ACTIVITY_REWARDS = 53;
	public const EInventory.TransReason TransReason_CLAN_LUCKY_BAG = 54;
	public const EInventory.TransReason TransReason_EPSUBSCRIPTION = 55;
	public const EInventory.TransReason TransReason_REBATESUBSCRIPTION = 56;
	public const EInventory.TransReason TransReason_MANUAL_WEAPON = 57;
	public const EInventory.TransReason TransReason_MANUAL_MAP = 58;
	public const EInventory.TransReason TransReason_MYSTERY_BONUS = 59;
	public const EInventory.TransReason TransReason_INSTALLMENT_PURCHASE = 60;
	public const EInventory.TransReason TransReason_LOTTERY_DROPUP_BUFF = 61;
	public const EInventory.TransReason TransReason_BOX_REWARD = 62;
	public const EInventory.TransReason TransReason_FRESH_ACTIVITY = 63;
	public const EInventory.TransReason TransReason_INSTALLMENT_MODIFY_ITEMS = 64;
	public const EInventory.TransReason TransReason_LINKAGE_ACTIVITY = 65;
	public const EInventory.TransReason TransReason_SWAP_ACCOUNTS = 66;
	public const EInventory.TransReason TransReason_SUBSCRIPTION_BONUS = 67;
	public const EInventory.TransReason TransReason_SUBSCRIPTION = 68;
	public const EInventory.TransReason TransReason_EPTREASUREBOX = 69;
	public const EInventory.TransReason TransReason_VETERAN_TASK = 70;
	public const EInventory.TransReason TransReason_OFFER_PURCHASE = 71;
	public const EInventory.TransReason TransReason_PROFILE_AWAKEN_TASK_REWARDS = 72;
	public const EInventory.TransReason TransReason_NEW_PALAYER_LEVEL_UP_TASK = 73;
	public const EInventory.TransReason TransReason_TRANSFORM_GENERAL_DEBRIS = 74;
	public const EInventory.TransReason TransReason_CS_RANK_REWARD = 75;
	public const EInventory.TransReason TransReason_EP_DEBRIS = 76;
	public const EInventory.TransReason TransReason_CC_LIVE_REWARDS = 77;
	public const EInventory.TransReason TransReason_CC_GUESS_REWARDS = 78;
	public const EInventory.TransReason TransReason_CC_SUPPORT_REWARDS = 79;
	public const EInventory.TransReason TransReason_CC_SUPPORT_PRIX = 80;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_STORE_PURCHASE = 81;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CLAIM_NODE_REWARD = 82;
	public const EInventory.TransReason TransReason_MYSTERY_STORE_PURCHASE = 83;
	public const EInventory.TransReason TransReason_MYSTERY_STORE_UNLOCK_POOL = 84;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_ACCELERATE_CASHPRINTER = 86;
	public const EInventory.TransReason TransReason_PAYLEVELREWARD = 87;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MONEY_HEIST_HELP = 88;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MONEY_HEIST_REWARDS = 89;
	public const EInventory.TransReason TransReason_PETREISSUE = 90;
	public const EInventory.TransReason TransReason_ROLE_DEBRIS_PURCHASE = 91;
	public const EInventory.TransReason TransReason_UPGRADE_WEAPON_SKIN = 92;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAH_DAY_SIGN = 93;
	public const EInventory.TransReason TransReason_MINI_GAME = 94;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAH_DAY_PROCESS = 95;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BERMUDA_PROGRESS = 96;
	public const EInventory.TransReason TransReason_EP_WEEKLY_PROCESS_REWARDS = 97;
	public const EInventory.TransReason TransReason_COMPLETION_GACHA_BACKPACK = 98;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MVP_PROCESS = 99;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_GOLIATH_REWARD = 100;
	public const EInventory.TransReason TransReason_INTIMACY_RANK_AWARD = 101;
	public const EInventory.TransReason TransReason_INTIMACY_CREATE_SPECIAL_RELATION = 102;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SUPERFIGHTER_CONSUME = 103;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SUPERFIGHTER_REWARD = 104;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SUPERCAR = 105;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS = 106;
	public const EInventory.TransReason TransReason_OPTIONAL_BUNDLE = 107;
	public const EInventory.TransReason TransReason_AVATAR_AWAKEN_COMIC = 108;
	public const EInventory.TransReason TransReason_GET_AWAKEN_AVATAR = 109;
	public const EInventory.TransReason TransReason_REFRESH_AWAKEN_TASK = 110;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SUTORITO_CONSUME = 111;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SUTORITO_REWARD = 112;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FOURSYMBOLS_ROAD = 113;
	public const EInventory.TransReason TransReason_CUP_CLAIM_REWARDS = 114;
	public const EInventory.TransReason TransReason_LUCKY_WHEEL_REFRESH = 115;
	public const EInventory.TransReason TransReason_LUCKY_WHEEL_PURCHASE = 116;
	public const EInventory.TransReason TransReason_CUP_USE_TICKET = 117;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FOURSYMBOLS_SIGNIN = 118;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FOURSYMBOLS_CLAIM_ACCUMULATIVE_AWARD = 119;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_USE_TOKEN = 120;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_SEND_TOKEN = 121;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_RECEIVE_TOKEN = 122;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_PUZZLE_PROGRESS_REWARD = 123;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_PUZZLE_RANGE_REWARD = 124;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MUSICFEST_CARD_REWARD = 125;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_MOCO_MONTH_GAME = 126;
	public const EInventory.TransReason TransReason_WORKSHOP_UNLOCK_SLOT = 127;
	public const EInventory.TransReason TransReason_CLAN_WAR_TEAM_REWARD = 128;
	public const EInventory.TransReason TransReason_CLAN_WAR_PERSONAL_REWARD = 129;
	public const EInventory.TransReason TransReason_VIPCARD_INIT_REWARD = 130;
	public const EInventory.TransReason TransReason_VIPCARD_DAILY_REWARD = 131;
	public const EInventory.TransReason TransReason_VIPCARD_STORE_PURCHASE = 132;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAHDAY21_PROCESS = 133;
	public const EInventory.TransReason TransReason_CUSTOM_EVENT_PROCESS = 134;
	public const EInventory.TransReason TransReason_CLAN_BADGE = 135;
	public const EInventory.TransReason TransReason_VIPCARD_RETURN_GEMS = 136;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS03 = 137;
	public const EInventory.TransReason TransReason_VIPCARD_RESIGN_DAILY_REWARD = 138;
	public const EInventory.TransReason TransReason_POOL_LEADERBOARD_CLAIM_AWARDS = 139;
	public const EInventory.TransReason TransReason_LIMITED_CHEST = 140;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_JUMPSUIT = 141;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERFEST21B = 142;
	public const EInventory.TransReason TransReason_CHUMMY_CLAIM_INTIMACY_AWARDS = 143;
	public const EInventory.TransReason TransReason_PERIODIC_RANK_REWARD = 144;
	public const EInventory.TransReason TransReason_UNLOCK_FITTING_SLOT = 145;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_HURRICANEB = 146;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_HOODEDKILLERB = 147;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EP = 148;
	public const EInventory.TransReason TransReason_QUICK_PURCHASE = 149;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOYBANDB = 150;
	public const EInventory.TransReason TransReason_CUSTOM_EVENT_STORE = 151;
	public const EInventory.TransReason TransReason_CREDIT_SCORE_REWARD = 152;
	public const EInventory.TransReason TransReason_UPDATE_EXCHANGE_LINK = 153;
	public const EInventory.TransReason TransReason_CLAIM_LINK_PROFILE = 154;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_RAMPAGE4B = 155;
	public const EInventory.TransReason TransReason_HYPER_BOOK_UNLOCK = 156;
	public const EInventory.TransReason TransReason_HYPER_BOOK_SPIN = 157;
	public const EInventory.TransReason TransReason_NEWBIE_GUIDE = 158;
	public const EInventory.TransReason TransReason_RANK_RESET_REWARD = 159;
	public const EInventory.TransReason TransReason_CS_RANK_RESET_REWARD = 160;
	public const EInventory.TransReason TransReason_PERIODIC_RANK_RESET_REWARD = 161;
	public const EInventory.TransReason TransReason_RANKINGTASK = 162;
	public const EInventory.TransReason TransReason_WEAPON_SKIN_UPGRADE_TOKEN_EXCHANGE = 163;
	public const EInventory.TransReason TransReason_ROOM_WORKSHOP_LOADING_TIMEOUT = 164;
	public const EInventory.TransReason TransReason_EP_DAILY_PROCESS_REWARDS = 165;
	public const EInventory.TransReason TransReason_FLASHSTORE_PURCHASE = 166;
	public const EInventory.TransReason TransReason_AUTO_EXCHANGE = 167;
	public const EInventory.TransReason TransReason_WORKSHOP_LEVEL_REWARD = 168;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DIGITALUNIVERSEB_STARCRAFT = 169;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DIGITALUNIVERSEB = 170;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DIGITALUNIVERSEB_SINGERSB = 171;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_POTENTIAB_STAR_AWARD = 172;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_POTENTIAB_FRIEND_LEADERBOARD_AWARD = 173;
	public const EInventory.TransReason TransReason_CUSTOM_EVENT_MATCH_NPC = 174;
	public const EInventory.TransReason TransReason_VIRTUAL_BRAND_COLLECTION_REWARD = 175;
	public const EInventory.TransReason TransReason_VIRTUAL_BRAND_LIKE_REWARD = 176;
	public const EInventory.TransReason TransReason_VETERAN_STAGE = 177;
	public const EInventory.TransReason TransReason_USE_LINK_AVATR_LIMITED_CARD = 178;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS2022B_GUESSING = 179;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NEWAGEB_PROGRESS_AWARD = 180;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NEWAGEB_EXCHANGE = 181;
	public const EInventory.TransReason TransReason_TAILOR_UNLOCK_REWARD = 182;
	public const EInventory.TransReason TransReason_TAILOR_UNLOCK_BUY = 183;
	public const EInventory.TransReason TransReason_PVE_HUNTING_GROUND = 184;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS2022B_TOKEN = 185;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS2022B_BOX_AWARD = 186;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FFWS2022B_CARD_AWARD = 187;
	public const EInventory.TransReason TransReason_WEAPON_EXP_CLAIM_AWARD = 188;
	public const EInventory.TransReason TransReason_BP_PURCHASE_RETURN_AWARDS = 189;
	public const EInventory.TransReason TransReason_BP_IAP_PURCHASE = 190;
	public const EInventory.TransReason TransReason_PREVETERAN_TASK = 191;
	public const EInventory.TransReason TransReason_ACHIEVEMENT_ENTRY_REWARD = 192;
	public const EInventory.TransReason TransReason_ACHIEVEMENT_LEVEL_REWARD = 193;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_KITCHENB_PROGRESS_AWARD = 194;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_KITCHENB_TOKEN = 195;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_TRENDAGENTB_VOTE_AWARD = 196;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_DRAW_CONSUME_TOKEN = 197;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_ADD_WISH_VALUE = 198;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_CONSUME_WISH_VALUE = 199;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_DRAW_AWARD = 200;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_PROGRESS_AWARD = 201;
	public const EInventory.TransReason TransReason_CUSTOM_CARD_FLOOR_AWARD = 202;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_VILLAINB_PROGRESS_AWARD = 203;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_VILLAINB_CONSUME_TOKEN = 204;
	public const EInventory.TransReason TransReason_CSRANKING_TASK = 205;
	public const EInventory.TransReason TransReason_AVATAR_PROFICIENCY_LEVEL_AWARD = 206;
	public const EInventory.TransReason TransReason_VETERAN_SPECIAL_STAGE_PURCHASE = 207;
	public const EInventory.TransReason TransReason_VETERAN_SPECIAL_STAGE_AWARD = 208;
	public const EInventory.TransReason TransReason_BP_CARD_PP2 = 209;
	public const EInventory.TransReason TransReason_USE_PLAY_ITEM_LIMITED_CARD = 210;
	public const EInventory.TransReason TransReason_BATCH_OPEN_BUNDLE = 211;
	public const EInventory.TransReason TransReason_BATCH_PET_LEVEL_UP = 212;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SIXTHB_PROGRESS_AWARD = 213;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SIXTHB_CONSUME_TOKEN = 214;
	public const EInventory.TransReason TransReason_WEAPON_SKIN_GRATITUDE = 215;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SIXTHB_DISTRIBUTION = 216;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SIXTHB_FIRST_DISTRIBUTION_AWARD = 217;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DAILY_CHECKIN = 218;
	public const EInventory.TransReason TransReason_UGC_MATCH = 219;
	public const EInventory.TransReason TransReason_TAILOR_TOKEN_EXCHANGE = 220;
	public const EInventory.TransReason TransReason_PVE_REWARD_CLAIM = 221;
	public const EInventory.TransReason TransReason_PVE_TALENT_DAILY_REWARDS = 222;
	public const EInventory.TransReason TransReason_CUSTOM_TC_CONSUME_TOKEN = 223;
	public const EInventory.TransReason TransReason_CUSTOM_TC_PIECE_REWARD = 224;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND23B_PROGRESS_AWARD = 225;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND23B_CONSUME_TOKEN = 226;
	public const EInventory.TransReason TransReason_CLAN_CLAN_ACTIVENESS = 227;
	public const EInventory.TransReason TransReason_BR_FIRST_RANK_REWARD = 228;
	public const EInventory.TransReason TransReason_CS_FIRST_RANK_REWARD = 229;
	public const EInventory.TransReason TransReason_CLAN_PERSONAL_ACTIVENESS = 230;
	public const EInventory.TransReason TransReason_GUILD_WAR_AWARD = 231;
	public const EInventory.TransReason TransReason_HYPER_BOOK_GENERAL_TOKEN = 232;
	public const EInventory.TransReason TransReason_VETERAN_STORE_PURCHASE = 233;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CHAOS24B_PROGRESS_AWARD = 234;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CHAOS24B_CONSUME_TOKEN = 235;
	public const EInventory.TransReason TransReason_CUSTOM_MILESTONE_CONSUME_TOKEN = 236;
	public const EInventory.TransReason TransReason_CUSTOM_MILESTONE_STAGE_REWARD = 237;
	public const EInventory.TransReason TransReason_PLAYER_CALLBACK_TASK = 238;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_PERSONAB_PROGRESS_AWARD = 239;
	public const EInventory.TransReason TransReason_MEMBERSHIP_FIRST_SUBSCRIBE_BONUS = 240;
	public const EInventory.TransReason TransReason_MEMBERSHIP_REWARD = 241;
	public const EInventory.TransReason TransReason_GUILD_WAR_ROUND_AWARD = 242;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SEVENTHB_PROGRESS_AWARD = 243;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SEVENTHB_CONSUME_TOKEN = 244;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SEVENTHB_DISTRIBUTION = 245;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SEVENTHB_FIRST_DISTRIBUTION_AWARD = 246;
	public const EInventory.TransReason TransReason_CSRANKING_WIN_PASS = 247;
	public const EInventory.TransReason TransReason_RANKING_WIN_PASS = 248;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_GLOOWORLD_PROGRESS_AWARD = 249;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAHDAY24B_PROGRESS_AWARD = 250;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAHDAY24B_CONSUME_TOKEN = 251;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAHDAY24B_BR_STAR_AWARD = 252;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BOOYAHDAY24B_CS_STAR_AWARD = 253;
	public const EInventory.TransReason TransReason_STARTSTORE_PURCHASE = 254;
	public const EInventory.TransReason TransReason_PROFILE_GIVE_AWAKEN_AVATAR_BY_SYSTEM = 255;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR24B_PROGRESS_AWARD = 256;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR24B_CONSUME_TOKEN = 257;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR24B_COLLECTION_AWARD = 258;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND24B_PROGRESS_AWARD = 259;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND24B_FRIEND_TOKEN = 260;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND24B_EVENT_AWARD = 261;
	public const EInventory.TransReason TransReason_NEWBIE_PRESET = 262;
	public const EInventory.TransReason TransReason_SPECTATE_REWARD = 263;
	public const EInventory.TransReason TransReason_SPECTATE_REWARD_RECV = 264;
	public const EInventory.TransReason TransReason_CONSUME_WORKSHOP_VIP_CARD = 265;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_RAMADAN25B_PROGRESS_AWARD = 266;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CITYHEROBOY25B_PROGRESS_AWARD = 267;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CREATE25B_PROGRESS_AWARD = 268;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CREATE25B_CONSUME_TOKEN = 269;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CREATE25B_BUILD_AWARD = 270;
	public const EInventory.TransReason TransReason_HIPPOINVENTORY_PURCHASES = 271;
	public const EInventory.TransReason TransReason_HIPPOINVENTORY_WAREHOUSE_UPGRADE = 272;
	public const EInventory.TransReason TransReason_PURCHASE_CLAN_PRIVILEGE = 273;
	public const EInventory.TransReason TransReason_CLAIM_CLAN_PRIVILEGE_AWARD = 274;
	public const EInventory.TransReason TransReason_LEAVE_CLAN_REMOVE_PRIVILEGE = 275;
	public const EInventory.TransReason TransReason_GUILD_WAR_TOURNAMENT_QUALIFICATION_AWARD = 276;
	public const EInventory.TransReason TransReason_GUILD_WAR_TOURNAMENT_ELIMINATION_AWARD = 277;
	public const EInventory.TransReason TransReason_HIPPO_RANK_REWARD = 278;
	public const EInventory.TransReason TransReason_HIPPO_RANK_RESET_REWARD = 279;
	public const EInventory.TransReason TransReason_FRIEND_CALLBACK_PROCESS_AWARD = 280;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_PONY25B_PROGRESS_AWARD = 281;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_PROGRESS_AWARD = 282;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_CONSUME_TOKEN = 283;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_PROGRESS_DRAW_AWARD = 284;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_DISTRIBUTION = 285;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_FIRST_DISTRIBUTION_AWARD = 286;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_EIGHTHB_LINKAGE_TOKEN = 287;
	public const EInventory.TransReason TransReason_PRIMESTORE_PURCHASE = 288;
	public const EInventory.TransReason TransReason_PRIME_UPGRADE_AWARD = 289;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR25B_PROGRESS_AWARD = 290;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR25B_CONSUME_TOKEN = 291;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NCOLOR25B_COLLECTION_AWARD = 292;
	public const EInventory.TransReason TransReason_NEWBIE_EXPLORE = 293;
	public const EInventory.TransReason TransReason_PRIME_FESTIVAL_AWARD = 294;
	public const EInventory.TransReason TransReason_PRIME_SEND_GIFT = 295;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SF50B_PROGRESS_AWARD = 296;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SF50B_CARCEER_TOKEN = 297;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DIWALI25B_PROGRESS_AWARD = 298;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_DIWALI25B_CONSUME_TOKEN = 299;
	public const EInventory.TransReason TransReason_TEAM_TOP_UP_CLAIM_REWARD = 300;
	public const EInventory.TransReason TransReason_TEAM_TOP_UP_UNCLAIMED_REWARD = 301;
	public const EInventory.TransReason TransReason_CS_PEAK_POINT_AWARD = 302;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND25B_PROGRESS_AWARD = 303;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WINTERLAND25B_MINI_GAME_PROGRESS_AWARD = 304;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_FLAME25B_PROGRESS_AWARD = 305;
	public const EInventory.TransReason TransReason_ESPORTS_SELF_SPONSOR_AWARD_DEDUCT = 306;
	public const EInventory.TransReason TransReason_ESPORTS_SELF_SPONSOR_AWARD_RETURN = 307;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_IIVSYS_PROGRESS_AWARD = 308;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_IIVSYS_CONSUME_TOKEN = 309;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_IIVSYS_COLLECTION_AWARD = 310;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_IIVSYS_LOADING_CARD_AWARD = 311;
	public const EInventory.TransReason TransReason_RELAY_MART_PURCHASE = 312;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_CARNI25B_PROGRESS_AWARD = 313;
	public const EInventory.TransReason TransReason_RELAY_MART_REBATE = 314;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_TREA25B_PROGRESS_AWARD = 315;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_TREA25B_GRID_AWARD = 316;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_TREA25B_HELP_AWARD = 317;
	public const EInventory.TransReason TransReason_BATCH_OPEN_TREASURE_BOX = 318;
	public const EInventory.TransReason TransReason_ADMIN_ACTIVITY_GEMS = 319;
	public const EInventory.TransReason TransReason_RESTORE_DATA = 320;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BLUETEARS26B_PROGRESS_AWARD = 321;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BLUETEARS26B_COLLECTION_AWARD = 322;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BLUETEARS26B_DAILY_AWARD = 323;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_GBSYS_PROGRESS_AWARD = 324;
	public const EInventory.TransReason TransReason_DRAW_SHOP_WHEEL_PURCHASE = 325;
	public const EInventory.TransReason TransReason_DRAW_SHOP_WHEEL_EXCHANGE = 326;
	public const EInventory.TransReason TransReason_DRAW_SHOP_TOWER_PURCHASE = 327;
	public const EInventory.TransReason TransReason_DRAW_SHOP_TOWER_EXCHANGE = 328;
	public const EInventory.TransReason TransReason_DRAW_SHOP_LIMITED_POOL_PURCHASE = 329;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_ECLIPSE26B_PROGRESS_AWARD = 330;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_ECLIPSE26B_CONSUME_TOKEN = 331;
	public const EInventory.TransReason TransReason_EXCHANGE_WORKSHOP_TOKEN = 332;
	public const EInventory.TransReason TransReason_EXCHANGE_WORKSHOP_TOKEN_REFUND = 333;
	public const EInventory.TransReason TransReason_SPARK_LEVEL_AWARD = 334;
	public const EInventory.TransReason TransReason_DRAW_SHOP_TOWER_PURCHASE_TOKEN = 335;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NINTHSYS_PROGRESS_AWARD = 336;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NINTHSYS_DRAW_AWARD = 337;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_BM26SYS_PROGRESS_AWARD = 338;
	public const EInventory.TransReason TransReason_WORKSHOP_CREATOR_AWARD = 339;
	public const EInventory.TransReason TransReason_SOCIALHALL_ARENA_BET = 340;
	public const EInventory.TransReason TransReason_SOCIALHALL_ARENA_BET_WIN = 341;
	public const EInventory.TransReason TransReason_DRAW_SHARED_GACHA = 342;
	public const EInventory.TransReason TransReason_SHARED_GACHA_COLLECT_REWARDS = 343;
	public const EInventory.TransReason TransReason_ROOKIE_ANSWER = 344;
	public const EInventory.TransReason TransReason_SOCIALHALL_PRIVILEGE_ITEM_UPDATE = 345;
	public const EInventory.TransReason TransReason_REVERSE_WORKSHOP_TOKEN = 346;
	public const EInventory.TransReason TransReason_COMPANION_SITE_TRADE_DELETE = 347;
	public const EInventory.TransReason TransReason_SPARK_GACHA_POOL_AWARD = 348;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB1RESYS_PROGRESS_AWARD = 349;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB1RESYS_COLLECTION_AWARD = 350;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB1RESYS_TITLE_AWARD = 351;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB1RESYS_BUY_ADDITIONAL_AWARD = 352;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_JSSYS_PROGRESS_AWARD = 353;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_JSSYS_COLLECTION_AWARD = 354;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_SASYS_PROGRESS_AWARD = 355;
	public const EInventory.TransReason TransReason_PRIME_GEMS_UNLOCK = 356;
	public const EInventory.TransReason TransReason_PRIME_GEMS_EXPIRE = 357;
	public const EInventory.TransReason TransReason_ESPORTS_PRIVATE_CREATE_DEDUCT = 358;
	public const EInventory.TransReason TransReason_ESPORTS_PRIVATE_CREATE_RETURN = 359;
	public const EInventory.TransReason TransReason_ESPORTS_DEPOSIT_DEDUCT = 360;
	public const EInventory.TransReason TransReason_ESPORTS_DEPOSIT_RETURN = 361;
	public const EInventory.TransReason TransReason_ESPORTS_PRIVATE_CREATE_AND_SELF_SPONSOR_AWARD_DEDUCT = 362;
	public const EInventory.TransReason TransReason_EPPURCHASE_EXP_BUNDLE = 363;
	public const EInventory.TransReason TransReason_RANK_YEAR_CHEST = 364;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB2RESYS_PROGRESS_AWARD = 365;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB2RESYS_CONSUME_TOKEN = 366;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB2RESYS_COLLECTION_AWARD = 367;
	public const EInventory.TransReason TransReason_GAME_MASTER_DISTRIBUTE_REWARD = 368;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NIP26SYS_PROGRESS_AWARD = 369;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WL26SYS_PROGRESS_AWARD = 370;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_WL26SYS_BOARD_AWARD = 371;
	public const EInventory.TransReason TransReason_TENTH_SPECIAL_SYS_PREGRANT = 372;
	public const EInventory.TransReason TransReason_TENTH_SPECIAL_SYS_AWARD = 373;
	public const EInventory.TransReason TransReason_TENTH_SPECIAL_SYS_CLEANUP = 374;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_TOKEN_COMPENSATION = 375;
	public const EInventory.TransReason TransReason_LIMITED_EVENT_NB2RESYS_BUY_ADDITIONAL_AWARD = 376;
	public const EInventory.TransReason TransReason_NEWBIE_TOPUP_PURCHASE = 377;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DeleteReason // TypeDefIndex: 6468
{

	// Fields
	public int value__; // 0x0
	public const EInventory.DeleteReason DeleteReason_NONE = 0;
	public const EInventory.DeleteReason DeleteReason_ZERO_CNT = 1;
	public const EInventory.DeleteReason DeleteReason_OUT_EXPIRE = 2;
	public const EInventory.DeleteReason DeleteReason_NO_ITEM_ID = 3;
	public const EInventory.DeleteReason DeleteReason_NO_USED = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ClanTransSubReason // TypeDefIndex: 6469
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ClanTransSubReason ClanTransSubReason_NONE = 0;
	public const EInventory.ClanTransSubReason ClanTransSubReason_CREATE = 1;
	public const EInventory.ClanTransSubReason ClanTransSubReason_EXPAND = 2;
	public const EInventory.ClanTransSubReason ClanTransSubReason_CLAN_RENAME = 3;
	public const EInventory.ClanTransSubReason ClanTransSubReason_PROMOTION = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BatchOpenBoxSubReason // TypeDefIndex: 6470
{

	// Fields
	public int value__; // 0x0
	public const EInventory.BatchOpenBoxSubReason BatchOpenBoxSubReason_NONE = 0;
	public const EInventory.BatchOpenBoxSubReason BatchOpenBoxSubReason_OPENALL = 1;
	public const EInventory.BatchOpenBoxSubReason BatchOpenBoxSubReason_OPENSELECTED = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemStatus // TypeDefIndex: 6471
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ItemStatus ItemStatus_NONE = 0;
	public const EInventory.ItemStatus ItemStatus_PERMANENT = 1;
	public const EInventory.ItemStatus ItemStatus_INEXPIRE = 2;
	public const EInventory.ItemStatus ItemStatus_OUTEXPIRE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StoreTag // TypeDefIndex: 6472
{

	// Fields
	public int value__; // 0x0
	public const EInventory.StoreTag StoreTag_NONE = 0;
	public const EInventory.StoreTag StoreTag_DISCOUNT = 1;
	public const EInventory.StoreTag StoreTag_HOT = 2;
	public const EInventory.StoreTag StoreTag_NEW = 3;
	public const EInventory.StoreTag StoreTag_LIMITEDTIME = 4;
	public const EInventory.StoreTag StoreTag_PURCHASELIMITED = 5;
	public const EInventory.StoreTag StoreTag_EARLY_ACCESS = 6;
	public const EInventory.StoreTag StoreTag_DISPLAY_LEFTTIME = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TopupTxnType // TypeDefIndex: 6473
{

	// Fields
	public int value__; // 0x0
	public const EInventory.TopupTxnType TopupTxnType_NONE = 0;
	public const EInventory.TopupTxnType TopupTxnType_INGAME = 1;
	public const EInventory.TopupTxnType TopupTxnType_MSHOP = 2;
	public const EInventory.TopupTxnType TopupTxnType_ADMIN = 3;
	public const EInventory.TopupTxnType TopupTxnType_PROMO = 4;
	public const EInventory.TopupTxnType TopupTxnType_REBATE = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RareType // TypeDefIndex: 6474
{

	// Fields
	public int value__; // 0x0
	public const EInventory.RareType RareType_NONE = 0;
	public const EInventory.RareType RareType_White = 1;
	public const EInventory.RareType RareType_Green = 2;
	public const EInventory.RareType RareType_Blue = 3;
	public const EInventory.RareType RareType_Purple = 4;
	public const EInventory.RareType RareType_Orange = 5;
	public const EInventory.RareType RareType_Card = 6;
	public const EInventory.RareType RareType_Red = 7;
	public const EInventory.RareType RareType_Purple_Plus = 8;
	public const EInventory.RareType RareType_Oranage_Plus = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EPCardErrorType // TypeDefIndex: 6475
{

	// Fields
	public int value__; // 0x0
	public const EInventory.EPCardErrorType EPCardErrorType_NONE = 0;
	public const EInventory.EPCardErrorType EPCardErrorType_DISABLE = 1;
	public const EInventory.EPCardErrorType EPCardErrorType_NO_RETURN = 2;
	public const EInventory.EPCardErrorType EPCardErrorType_ACTIVE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StorePromotionType // TypeDefIndex: 6476
{

	// Fields
	public int value__; // 0x0
	public const EInventory.StorePromotionType StorePromotionType_NORMAL = 0;
	public const EInventory.StorePromotionType StorePromotionType_DISCOUNT = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemSourceType // TypeDefIndex: 6477
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ItemSourceType ItemSourceType_DEFAULT = 0;
	public const EInventory.ItemSourceType ItemSourceType_BUNDLE = 1;
	public const EInventory.ItemSourceType ItemSourceType_GIFTMAIL = 2;
	public const EInventory.ItemSourceType ItemSourceType_WEBPAGE = 3;
	public const EInventory.ItemSourceType ItemSourceType_STORE = 4;
	public const EInventory.ItemSourceType ItemSourceType_ACTIVITY = 5;
	public const EInventory.ItemSourceType ItemSourceType_LOTTERY = 6;
	public const EInventory.ItemSourceType ItemSourceType_BACKPACK = 7;
	public const EInventory.ItemSourceType ItemSourceType_TREASUREBOX = 8;
	public const EInventory.ItemSourceType ItemSourceType_FRESH_ACTIVITY = 9;
	public const EInventory.ItemSourceType ItemSourceType_LINKAGE_ACTIVITY = 10;
	public const EInventory.ItemSourceType ItemSourceType_PROFILE = 11;
	public const EInventory.ItemSourceType ItemSourceType_COMPETITION = 12;
	public const EInventory.ItemSourceType ItemSourceType_MYSTERYSHOP = 13;
	public const EInventory.ItemSourceType ItemSourceType_LIMITED_EVENT = 14;
	public const EInventory.ItemSourceType ItemSourceType_INTIMACY = 15;
	public const EInventory.ItemSourceType ItemSourceType_OPTIONAL_BUNDLE = 17;
	public const EInventory.ItemSourceType ItemSourceType_LUCKYWHEEL = 18;
	public const EInventory.ItemSourceType ItemSourceType_VIPCARD = 19;
	public const EInventory.ItemSourceType ItemSourceType_POOL_LEADERBOARD = 20;
	public const EInventory.ItemSourceType ItemSourceType_LIMITED_CHEST = 21;
	public const EInventory.ItemSourceType ItemSourceType_CREDIT_SCORE = 22;
	public const EInventory.ItemSourceType ItemSourceType_VIRTUAL_BRAND = 23;
	public const EInventory.ItemSourceType ItemSourceType_TAILOR = 24;
	public const EInventory.ItemSourceType ItemSourceType_ACHIEVEMENT = 25;
	public const EInventory.ItemSourceType ItemSourceType_VETERAN_STORE = 26;
	public const EInventory.ItemSourceType ItemSourceType_MEMBERSHIP = 27;
	public const EInventory.ItemSourceType ItemSourceType_HIPPOINVENTORY = 28;
	public const EInventory.ItemSourceType ItemSourceType_PRIME = 29;
	public const EInventory.ItemSourceType ItemSourceType_TEAM_TOP_UP = 30;
	public const EInventory.ItemSourceType ItemSourceType_DRAW_SHOP = 31;
	public const EInventory.ItemSourceType ItemSourceType_SHARED_GACHA = 32;
	public const EInventory.ItemSourceType ItemSourceType_SOCIAL_HALL = 33;
	public const EInventory.ItemSourceType ItemSourceType_RANK_YEAR = 34;
	public const EInventory.ItemSourceType ItemSourceType_GAME_MASTER = 35;
	public const EInventory.ItemSourceType ItemSourceType_TENTH_SPECIAL_SYS = 36;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MaterialItemType // TypeDefIndex: 6478
{

	// Fields
	public int value__; // 0x0
	public const EInventory.MaterialItemType MaterialItemType_NONE = 0;
	public const EInventory.MaterialItemType MaterialItemType_ITEMS = 1;
	public const EInventory.MaterialItemType MaterialItemType_COINS = 2;
	public const EInventory.MaterialItemType MaterialItemType_GEMS = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TopupEvent // TypeDefIndex: 6479
{

	// Fields
	public int value__; // 0x0
	public const EInventory.TopupEvent TopupEvent_NONE = 0;
	public const EInventory.TopupEvent TopupEvent_MYSTERY_BONUS = 1;
	public const EInventory.TopupEvent TopupEvent_DIAMOND_SPEND = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ItemWishPoolOperationType // TypeDefIndex: 6480
{

	// Fields
	public int value__; // 0x0
	public const EInventory.ItemWishPoolOperationType ItemWishPoolOperationType_SET = 0;
	public const EInventory.ItemWishPoolOperationType ItemWishPoolOperationType_ADD = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum MysterySwitchActivateReason // TypeDefIndex: 6481
{

	// Fields
	public int value__; // 0x0
	public const EInventory.MysterySwitchActivateReason MysterySwitchActivateReason_NONE = 0;
	public const EInventory.MysterySwitchActivateReason MysterySwitchActivateReason_COSTGEMS = 1;
	public const EInventory.MysterySwitchActivateReason MysterySwitchActivateReason_PURCHASEITEM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LegendClothCdtType // TypeDefIndex: 6482
{

	// Fields
	public int value__; // 0x0
	public const EInventory.LegendClothCdtType LegendClothCdtType_NONE = 0;
	public const EInventory.LegendClothCdtType LegendClothCdtType_Rank = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum FittingSlotCdtType // TypeDefIndex: 6483
{

	// Fields
	public int value__; // 0x0
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_NONE = 0;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_DEFAULT = 1;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_LEVEL = 2;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_COINS = 3;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_GEMS = 4;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_MEMBERSHIP = 5;
	public const EInventory.FittingSlotCdtType FittingSlotCdtType_PRIME = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AvatarType // TypeDefIndex: 6484
{

	// Fields
	public int value__; // 0x0
	public const EInventory.AvatarType AvatarType_NONE = 0;
	public const EInventory.AvatarType AvatarType_DEFAULT = 1;
	public const EInventory.AvatarType AvatarType_NORMAL = 2;
	public const EInventory.AvatarType AvatarType_UNSKILLED = 3;
	public const EInventory.AvatarType AvatarType_INVISIBLE = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SlotChooseType // TypeDefIndex: 6485
{

	// Fields
	public int value__; // 0x0
	public const EInventory.SlotChooseType SlotChooseType_NONE = 0;
	public const EInventory.SlotChooseType SlotChooseType_SINGLE = 1;
	public const EInventory.SlotChooseType SlotChooseType_RANDOM = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SwitchVarType // TypeDefIndex: 6486
{

	// Fields
	public int value__; // 0x0
	public const EInventory.SwitchVarType SwitchVarType_NONE = 0;
	public const EInventory.SwitchVarType SwitchVarType_NEWLOADOUTOPEN = 1;
	public const EInventory.SwitchVarType SwitchVarType_LOADOUTSHOW = 2;
	public const EInventory.SwitchVarType SwitchVarType_NEWLOADOUTOPENTIME = 3;
	public const EInventory.SwitchVarType SwitchVarType_NEWLOADOUTENDTIME = 4;
	public const EInventory.SwitchVarType SwitchVarType_MATCHROOMOPEN = 5;
	public const EInventory.SwitchVarType SwitchVarType_LOADOUTSHOWENDTIME = 6;
}
