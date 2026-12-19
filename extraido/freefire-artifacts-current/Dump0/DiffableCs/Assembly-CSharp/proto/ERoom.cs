// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ERoom // TypeDefIndex: 6873
{

	// Methods

	// RVA: 0x3A88210 Offset: 0x3A88210 VA: 0x3A88210
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Cmd // TypeDefIndex: 6855
{

	// Fields
	public int value__; // 0x0
	public const ERoom.Cmd Cmd_NONE = 0;
	public const ERoom.Cmd Cmd_SEND_ALL_ROOMS = 1;
	public const ERoom.Cmd Cmd_OK = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ChangeMatchInfoEvent // TypeDefIndex: 6856
{

	// Fields
	public int value__; // 0x0
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_NONE = 0;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTS = 1;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECLOTHES = 2;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_EQUIPSKILLS = 3;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_ROOMCARD = 4;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPROFILE = 5;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPETSKILL = 6;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPET = 7;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPGRADEPET = 8;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_RENAMEPET = 9;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_SELECTPETSKIN = 10;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEEMOTE = 11;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSESLOTS = 12;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSESHOWS = 13;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEBANNER = 14;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEPIN = 15;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEHEADPIC = 16;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEGAMEBAGSHOW = 17;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSERANDOMSLOTS = 18;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELEADERBOARDTITLE = 19;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEEVOGUNSKINPROPERTY = 20;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEWORKSHOPTOKENINFO = 21;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONACTIONS = 22;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEQUICKMSG = 23;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONSKILLSKINS = 24;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSELOADOUTV2 = 25;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATEOCCUPATION = 26;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONFINALSHOTS = 27;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSEWEAPONSKINCUSTOMS = 28;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_ENDMATCH = 29;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_GLOOWORLD = 30;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_WORKSHOPVIP = 31;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONSUPEREMOTE = 32;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEAFKPUNISHENDTIME = 33;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEHIPPOEQUIP = 34;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHANGEBADGE = 35;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_RANDOMSKINS = 36;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSETITLE = 37;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONFINISHMOVE = 38;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATECOLLECTIONCUSTOMS = 39;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATEPRESETS = 40;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATESOCIALHALLTITLE = 41;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_UPDATESOCIALHALLPRIVILEGEITEM = 42;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_SASYSLOADINGCARDINFO = 43;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONMVPINFOBOARD = 44;
	public const ERoom.ChangeMatchInfoEvent ChangeMatchInfoEvent_CHOOSECOLLECTIONMVPHEADSIGN = 45;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum DropPresetState // TypeDefIndex: 6857
{

	// Fields
	public int value__; // 0x0
	public const ERoom.DropPresetState DropPresetState_DEFAULT_OFF_FUNC_OPEN = 0;
	public const ERoom.DropPresetState DropPresetState_DEFAULT_ON_FUNC_OPEN = 1;
	public const ERoom.DropPresetState DropPresetState_DEFAULT_OFF_FUNC_CLOSE = 2;
	public const ERoom.DropPresetState DropPresetState_DEFAULT_ON_FUNC_CLOSE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum WeatherType // TypeDefIndex: 6858
{

	// Fields
	public int value__; // 0x0
	public const ERoom.WeatherType WeatherType_NONE = 0;
	public const ERoom.WeatherType WeatherType_DAY = 1;
	public const ERoom.WeatherType WeatherType_NIGHT = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CustomRoomSetting // TypeDefIndex: 6859
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CustomRoomSetting CustomRoomSetting_HIDEKILLINFO = 0;
	public const ERoom.CustomRoomSetting CustomRoomSetting_UNLIMITEDAMMO = 1;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOFALLINGDAMAGE = 2;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOLOADOUT = 3;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOAIRDROP = 4;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOSKILL = 5;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOVEHICLE = 6;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERHP_START = 8;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERHP_END = 10;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYEREP_START = 11;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYEREP_END = 13;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERSPEED_START = 14;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERSPEED_END = 16;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERJUMPHEIGHT_START = 21;
	public const ERoom.CustomRoomSetting CustomRoomSetting_PLAYERJUMPHEIGHT_END = 23;
	public const ERoom.CustomRoomSetting CustomRoomSetting_ACCTOTALSTATS = 24;
	public const ERoom.CustomRoomSetting CustomRoomSetting_ROUNDNUM_START = 25;
	public const ERoom.CustomRoomSetting CustomRoomSetting_ROUNDNUM_END = 26;
	public const ERoom.CustomRoomSetting CustomRoomSetting_INITCOIN_START = 27;
	public const ERoom.CustomRoomSetting CustomRoomSetting_INITCOIN_END = 28;
	public const ERoom.CustomRoomSetting CustomRoomSetting_NOPOWERGUN = 29;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CustomRoomSetting2 // TypeDefIndex: 6860
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CustomRoomSetting2 CustomRoomSetting2_NOUAV = 0;
	public const ERoom.CustomRoomSetting2 CustomRoomSetting2_NOBOMB = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CustomRoomSetting3 // TypeDefIndex: 6861
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_BRWeaponBox = 0;
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_PrivilegeVoice = 1;
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_ItemGenerator = 2;
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_DROPLIST_START = 3;
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_DROPLIST_END = 7;
	public const ERoom.CustomRoomSetting3 CustomRoomSetting3_GameAffix = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Type // TypeDefIndex: 6862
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
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CardType // TypeDefIndex: 6863
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CardType CardType_FREE = 0;
	public const ERoom.CardType CardType_NORMAL = 1;
	public const ERoom.CardType CardType_ADVANCED = 2;
	public const ERoom.CardType CardType_WEREWOLVES = 3;
	public const ERoom.CardType CardType_WORKSHOP = 4;
	public const ERoom.CardType CardType_RUSHING_PETS = 5;
	public const ERoom.CardType CardType_CLAN = 6;
	public const ERoom.CardType CardType_ADVANCED_PRIVILEGE = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CardConsumeType // TypeDefIndex: 6864
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CardConsumeType CardConsuemType_NONE = 0;
	public const ERoom.CardConsumeType CardConsumeType_TIMELIMITED = 1;
	public const ERoom.CardConsumeType CardConsumeType_COUNT = 2;
	public const ERoom.CardConsumeType CardConsumeType_WORKSHOP_GENERAL_TIMES = 3;
	public const ERoom.CardConsumeType CardConsumeType_WORKSHOP_FREE = 4;
	public const ERoom.CardConsumeType CardConsumeType_WORKSHOP_AUTO_CREATE = 5;
	public const ERoom.CardConsumeType CardConsumeType_CLAN = 6;
	public const ERoom.CardConsumeType CardConsumeType_WORKSHOP_VIP = 7;
	public const ERoom.CardConsumeType CardConsumeType_ADVANCED_PRIVILEGE = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum RoomMmClosedReason // TypeDefIndex: 6865
{

	// Fields
	public int value__; // 0x0
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_NONE = 0;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_CLOSED_BY_ROOM_OWNER = 1;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_MM_TIMEOUT = 2;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_MM_FAILED = 3;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_NO_GAMESERVER_AVAILABLE = 4;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_CANCELED_BY_ROOM_MEMBER = 5;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_CANCELED_BY_MATCHMAKING_PLAYER = 6;
	public const ERoom.RoomMmClosedReason RoomMmClosedReason_WORKSHOP_UPDATED = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum InteractionItem // TypeDefIndex: 6866
{

	// Fields
	public int value__; // 0x0
	public const ERoom.InteractionItem InteractionItem_NONE = 0;
	public const ERoom.InteractionItem InteractionItem_RAMEN_SHOP = 1;
	public const ERoom.InteractionItem InteractionItem_WEAPON_BOX = 2;
	public const ERoom.InteractionItem InteractionItem_VENDING_MACHINE = 3;
	public const ERoom.InteractionItem InteractionItem_MUSHROOM = 4;
	public const ERoom.InteractionItem InteractionItem_PICKUP_INFINITE_AIR_DROP = 5;
	public const ERoom.InteractionItem InteractionItem_ONEMORE_INFINITE_AIR_DROP = 6;
	public const ERoom.InteractionItem InteractionItem_INFINITE_CAKE = 7;
	public const ERoom.InteractionItem InteractionItem_WOODENMAN_BOX = 8;
	public const ERoom.InteractionItem InteractionItem_GLASS_BRIDGE_BUFF = 9;
	public const ERoom.InteractionItem InteractionItem_BISCUIT_STAND = 10;
	public const ERoom.InteractionItem InteractionItem_GRAFFITI = 11;
	public const ERoom.InteractionItem InteractionItem_GHOST = 12;
	public const ERoom.InteractionItem InteractionItem_OIL_LAMP_PEAK = 13;
	public const ERoom.InteractionItem InteractionItem_OIL_LAMP_DARK = 14;
	public const ERoom.InteractionItem InteractionItem_BUNNY_WARRIOR = 15;
	public const ERoom.InteractionItem InteractionItem_OIL_LAMP_NORMAL = 16;
	public const ERoom.InteractionItem InteractionItem_MOBILE_ISLAND = 17;
	public const ERoom.InteractionItem InteractionItem_MOBILE_ISLAND_WISH = 18;
	public const ERoom.InteractionItem InteractionItem_MOBILE_ISLAND_DEER = 19;
	public const ERoom.InteractionItem InteractionItem_DA_MUSHROOM = 20;
	public const ERoom.InteractionItem InteractionItem_TREASURE_LOCATION = 21;
	public const ERoom.InteractionItem InteractionItem_TREASURE_TROVE = 22;
	public const ERoom.InteractionItem InteractionItem_SURPRISE_CHEST = 23;
	public const ERoom.InteractionItem InteractionItem_TRUCK = 24;
	public const ERoom.InteractionItem InteractionItem_DISCOBALL = 25;
	public const ERoom.InteractionItem InteractionItem_FISHING = 26;
	public const ERoom.InteractionItem InteractionItem_FESTIVAL_SHARD = 27;
	public const ERoom.InteractionItem InteractionItem_KNIGHT_SWORD = 28;
	public const ERoom.InteractionItem InteractionItem_PLATFORM_COINS = 29;
	public const ERoom.InteractionItem InteractionItem_DEATH_BOX = 30;
	public const ERoom.InteractionItem InteractionItem_SKY_BUBBLE = 31;
	public const ERoom.InteractionItem InteractionItem_BM_CIRCLE = 32;
	public const ERoom.InteractionItem InteractionItem_BM_ALPHA_WOLF = 33;
	public const ERoom.InteractionItem InteractionItem_JSSYS_EERIE = 34;
	public const ERoom.InteractionItem InteractionItem_NB1RESYS_SWING = 35;
	public const ERoom.InteractionItem InteractionItem_CYCLONE_DEVICE = 36;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum BagItemInteractionType // TypeDefIndex: 6867
{

	// Fields
	public int value__; // 0x0
	public const ERoom.BagItemInteractionType BagItemInteractionType_NONE = 0;
	public const ERoom.BagItemInteractionType BagItemInteractionType_USE = 1;
	public const ERoom.BagItemInteractionType BagItemInteractionType_GET = 2;
	public const ERoom.BagItemInteractionType BagItemInteractionType_EQUIP = 3;
	public const ERoom.BagItemInteractionType BagItemInteractionType_BUY = 4;
	public const ERoom.BagItemInteractionType BagItemInteractionType_MOVE = 5;
	public const ERoom.BagItemInteractionType BagItemInteractionType_DASH = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EnterPlaceType // TypeDefIndex: 6868
{

	// Fields
	public int value__; // 0x0
	public const ERoom.EnterPlaceType EnterPlaceType_NONE = 0;
	public const ERoom.EnterPlaceType EnterPlaceType_UNDERWATER_POI = 1;
	public const ERoom.EnterPlaceType EnterPlaceType_WATER_CIRCLE = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AirDropType // TypeDefIndex: 6869
{

	// Fields
	public int value__; // 0x0
	public const ERoom.AirDropType AirDropType_NONE = 0;
	public const ERoom.AirDropType AirDropType_NORMAL = 1;
	public const ERoom.AirDropType AirDropType_BUBBLE = 2;
	public const ERoom.AirDropType AirDropType_ICE_SCULPTURE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum VaultType // TypeDefIndex: 6870
{

	// Fields
	public int value__; // 0x0
	public const ERoom.VaultType VaultType_NONE = 0;
	public const ERoom.VaultType VaultType_NORMAL = 1;
	public const ERoom.VaultType VaultType_ICE_FESTIVAL = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SwitchFunc // TypeDefIndex: 6871
{

	// Fields
	public int value__; // 0x0
	public const ERoom.SwitchFunc SwitchFunc_NONE = 0;
	public const ERoom.SwitchFunc SwitchFunc_ENABLE_DETAILED_PRESENCE = 1;
	public const ERoom.SwitchFunc SwitchFunc_LEAGUE_ROOM_HIDDEN_MAP = 2;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_MAX_COUNT = 3;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_NAME_MAX_LENGTH = 4;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_MAX_COUNT = 5;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_MAX_LENGTH = 6;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_FRIEND_USAGE_MAX_COUNT = 7;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_SORT_GENERAL = 8;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_SORT_SUPPLY = 9;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_SORT_COMBAT = 10;
	public const ERoom.SwitchFunc SwitchFunc_PRESET_TAG_SORT_ENVIRONMENT = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum CrossMapMatchmakingErrCode // TypeDefIndex: 6872
{

	// Fields
	public int value__; // 0x0
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_NONE = 0;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_REACH_MAX_MEMBERS_LIMIT = 1;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_MATCHMAKING_TIMEOUT = 2;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_INVALID_ACCOUNT_ID = 3;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_AUTO_CREATE_ROOM_FAILED = 4;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_HALF_JOIN_MATCH_FAILED = 5;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_START_MATCH_FAILED = 6;
	public const ERoom.CrossMapMatchmakingErrCode CrossMapMatchmakingErrCode_WORKSHOP_MAP_PLAY_BANNED = 7;
}
