// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedItemDataManager : SingletonModule<CSSharedItemDataManager> // TypeDefIndex: 24088
{

	// Fields
	private const int CapacityItemData = 24000;
	private IntervalTreeDic<CSSharedItemData> m_dictIdToCSItemDataTree; // 0x18
	private Dictionary<uint, CSSharedItemData> m_dictIdToCSItemData; // 0x20
	private Dictionary<uint, CSSharedLikeItemData> m_dictIdToCSLikeItemData; // 0x28
	private Dictionary<uint, string> m_dictIdToCSItemDataEndtime; // 0x30
	private Dictionary<uint, byte> m_dictIdToCSItemDataSubType; // 0x38
	private Dictionary<uint, ItemBigIconData> m_dictIdToItemBigIconData; // 0x40
	private Dictionary<uint, DiscolorationCollectionData> m_dictIdToDiscolorationCollectionData; // 0x48
	private Dictionary<uint, CSSharedLoadoutData> m_dictIdtoCSLoadoutData; // 0x50
	private Dictionary<uint, LoadoutTagData> m_dictIdtoLoadoutTagData; // 0x58
	private Dictionary<uint, BattleFlagConfigData> m_dictIdToBattleFlagConfigData; // 0x60
	private Dictionary<uint, BattleFlagConfigData> m_dictLinkIdToBattleFlagConfigData; // 0x68
	private List<CSSharedItemData> m_DefaultPVEWeapons; // 0x70
	private List<ResourceID> m_resourceIDList; // 0x78
	private Dictionary<ResourceID, ResourceID> m_IconInABDefaultIconDict; // 0x80
	private Dictionary<ResourceID, ResourceID> m_dictIconResNoBloodAlt; // 0x88
	private Dictionary<uint, string> m_iconResList_HasNoBloodAlt; // 0x90
	private List<string> m_NoBloodIconResList; // 0x98
	public static readonly CSSharedItemDataManager.CollectionSubType[] ActionCollectionSubTypes; // 0x0

	// Methods

	// RVA: 0x427134C Offset: 0x427134C VA: 0x427134C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x427171C Offset: 0x427171C VA: 0x427171C
	public void MultiThreadLoad(object o) { }

	// RVA: 0x4271D48 Offset: 0x4271D48 VA: 0x4271D48
	public void MultiThreadInit() { }

	// RVA: 0x4271DA0 Offset: 0x4271DA0 VA: 0x4271DA0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4271928 Offset: 0x4271928 VA: 0x4271928
	private void LoadCSVData() { }

	// RVA: 0x4271DFC Offset: 0x4271DFC VA: 0x4271DFC
	private void LoadCSVItermData() { }

	// RVA: 0x42728A4 Offset: 0x42728A4 VA: 0x42728A4
	public void SetCSItemDataEndtime(uint id, string endTime) { }

	// RVA: 0x4272950 Offset: 0x4272950 VA: 0x4272950
	public string GetCSItemDataEndtime(uint id) { }

	// RVA: 0x4272A0C Offset: 0x4272A0C VA: 0x4272A0C
	public void SetCSItemDataSubType(uint id, byte subtype) { }

	// RVA: 0x4272AB8 Offset: 0x4272AB8 VA: 0x4272AB8
	public byte GetCSItemDataSubType(uint id) { }

	// RVA: 0x4272B74 Offset: 0x4272B74 VA: 0x4272B74
	public bool IsLoadoutPlayCard(uint InId) { }

	// RVA: 0x4272D54 Offset: 0x4272D54 VA: 0x4272D54
	public uint GetCSLoadoutPlayCardIdById(uint InId) { }

	// RVA: 0x4272E1C Offset: 0x4272E1C VA: 0x4272E1C
	public Dictionary<uint, CSSharedLoadoutData> GetLoadoutConfigDict() { }

	// RVA: 0x4272E7C Offset: 0x4272E7C VA: 0x4272E7C
	public List<Item> GetLoadoutList() { }

	// RVA: 0x4273238 Offset: 0x4273238 VA: 0x4273238
	public CSSharedLoadoutData GetCSLoadoutData(uint InId) { }

	// RVA: 0x42732FC Offset: 0x42732FC VA: 0x42732FC
	public bool IsCSLoadoutSold(uint InId) { }

	// RVA: 0x42733EC Offset: 0x42733EC VA: 0x42733EC
	public IEnumerable<CSSharedItemData> GetItemDict() { }

	// RVA: 0x426952C Offset: 0x426952C VA: 0x426952C
	public CSSharedItemData FindCSSharedItemDataById(uint InId) { }

	// RVA: 0x42734A0 Offset: 0x42734A0 VA: 0x42734A0
	public Dictionary<uint, ItemBigIconData> GetAllItemBigIcon() { }

	// RVA: 0x42734F8 Offset: 0x42734F8 VA: 0x42734F8
	public Dictionary<uint, DiscolorationCollectionData> GetAllDiscolorData() { }

	// RVA: 0x4273550 Offset: 0x4273550 VA: 0x4273550
	public DiscolorationCollectionData GetDiscolorDataByID(uint itemID) { }

	// RVA: 0x427360C Offset: 0x427360C VA: 0x427360C
	public ResourceID GetItemBigIconById(uint ItemId) { }

	// RVA: 0x4273724 Offset: 0x4273724 VA: 0x4273724
	public CSSharedLikeItemData FindCSSharedLikeItemDataById(uint InId) { }

	// RVA: 0x42737E8 Offset: 0x42737E8 VA: 0x42737E8
	public CSSharedItemData FindCSSharedItemDataByTypeAndId(EInventory.AwardType awardType, uint InId) { }

	// RVA: 0x42738E8 Offset: 0x42738E8 VA: 0x42738E8
	public CSSharedItemData FindCSSharedItemDataByBaseItemInfo(BaseItemInfo baseItemInfo) { }

	// RVA: 0x42739C4 Offset: 0x42739C4 VA: 0x42739C4
	public CSSharedItemData FindFirstTicket(IEnumerable<uint> idList) { }

	// RVA: 0x4273DCC Offset: 0x4273DCC VA: 0x4273DCC
	public bool IsCSSharedItemSpriteNameContainsResId(uint InId) { }

	// RVA: 0x4273E70 Offset: 0x4273E70 VA: 0x4273E70
	public string FindCSSharedItemTypeSpriteNameById(uint InId) { }

	// RVA: 0x42744F8 Offset: 0x42744F8 VA: 0x42744F8
	public BattleFlagConfigData FindBattleFlagConfigDataByID(uint id) { }

	// RVA: 0x42745BC Offset: 0x42745BC VA: 0x42745BC
	public BattleFlagConfigData FindBattleFlagConfigDataByLinkID(uint id) { }

	// RVA: 0x4274680 Offset: 0x4274680 VA: 0x4274680
	public static Color GetRareColor(uint rare) { }

	// RVA: 0x4274724 Offset: 0x4274724 VA: 0x4274724
	public static CSSharedItemDataManager.CollectionSubType GetCollectionSubTypeByID(uint iid) { }

	// RVA: 0x42747D8 Offset: 0x42747D8 VA: 0x42747D8
	public static CSSharedItemDataManager.ItemType GetItemTypeByID(uint id) { }

	// RVA: 0x4274870 Offset: 0x4274870 VA: 0x4274870
	public bool IsTheBundleItemsTimeSame(uint itemId, ref uint award_time) { }

	// RVA: 0x4274A98 Offset: 0x4274A98 VA: 0x4274A98
	public LoadoutTagData GetLoadoutTagData(uint InId) { }

	// RVA: 0x4274B5C Offset: 0x4274B5C VA: 0x4274B5C
	public List<LoadoutTagData> GetAllLoadoutTagData() { }

	// RVA: 0x4274C08 Offset: 0x4274C08 VA: 0x4274C08
	public ResourceID GetIndiaNoBloodIconRes(ResourceID resID) { }

	// RVA: 0x4275270 Offset: 0x4275270 VA: 0x4275270
	public ResourceID GetIconInAbDefaultIcon(ResourceID res) { }

	// RVA: 0x42753D0 Offset: 0x42753D0 VA: 0x42753D0
	public void .ctor() { }

	// RVA: 0x4276100 Offset: 0x4276100 VA: 0x4276100
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ItemType // TypeDefIndex: 24082
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.ItemType ITEMTYPENONE = 0;
	public const CSSharedItemDataManager.ItemType Avatar = 1;
	public const CSSharedItemDataManager.ItemType Clothes = 2;
	public const CSSharedItemDataManager.ItemType LimitedCard = 3;
	public const CSSharedItemDataManager.ItemType TreasureBox = 4;
	public const CSSharedItemDataManager.ItemType Props = 5;
	public const CSSharedItemDataManager.ItemType RoomCard = 6;
	public const CSSharedItemDataManager.ItemType Bundle = 7;
	public const CSSharedItemDataManager.ItemType Debris = 8;
	public const CSSharedItemDataManager.ItemType Collection = 9;
	public const CSSharedItemDataManager.ItemType VirtualGoods = 10;
	public const CSSharedItemDataManager.ItemType BonusCard = 11;
	public const CSSharedItemDataManager.ItemType WeaponSkin = 12;
	public const CSSharedItemDataManager.ItemType Pet = 13;
	public const CSSharedItemDataManager.ItemType BattleFlag = 14;
	public const CSSharedItemDataManager.ItemType ElitePassDebris = 15;
	public const CSSharedItemDataManager.ItemType RelationItem = 16;
	public const CSSharedItemDataManager.ItemType OptionalBundle = 17;
	public const CSSharedItemDataManager.ItemType HyperBook = 18;
	public const CSSharedItemDataManager.ItemType ClothEffect = 19;
	public const CSSharedItemDataManager.ItemType BooyahPassExp = 20;
	public const CSSharedItemDataManager.ItemType HippoCrisisItem = 21;
	public const CSSharedItemDataManager.ItemType HippoCrisisMoney = 22;
	public const CSSharedItemDataManager.ItemType SparkPet = 24;
	public const CSSharedItemDataManager.ItemType ItemHide = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CollectionSubType // TypeDefIndex: 24083
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.CollectionSubType NOTCOLLECTION = 0;
	public const CSSharedItemDataManager.CollectionSubType Banner = 1;
	public const CSSharedItemDataManager.CollectionSubType HeadPic = 2;
	public const CSSharedItemDataManager.CollectionSubType LootBox = 3;
	public const CSSharedItemDataManager.CollectionSubType BackPack = 4;
	public const CSSharedItemDataManager.CollectionSubType Parachute = 5;
	public const CSSharedItemDataManager.CollectionSubType Skyboard = 6;
	public const CSSharedItemDataManager.CollectionSubType Weapon = 7;
	public const CSSharedItemDataManager.CollectionSubType VehicleSkin = 8;
	public const CSSharedItemDataManager.CollectionSubType Emote = 9;
	public const CSSharedItemDataManager.CollectionSubType Pin = 10;
	public const CSSharedItemDataManager.CollectionSubType Flight = 11;
	public const CSSharedItemDataManager.CollectionSubType GroupAnim = 12;
	public const CSSharedItemDataManager.CollectionSubType Music = 13;
	public const CSSharedItemDataManager.CollectionSubType Transformer = 14;
	public const CSSharedItemDataManager.CollectionSubType HyperBook = 15;
	public const CSSharedItemDataManager.CollectionSubType Title = 16;
	public const CSSharedItemDataManager.CollectionSubType ActionJump = 17;
	public const CSSharedItemDataManager.CollectionSubType ActionUseMedkit = 18;
	public const CSSharedItemDataManager.CollectionSubType ActionCrossWindow = 19;
	public const CSSharedItemDataManager.CollectionSubType ActionFallingHigh = 20;
	public const CSSharedItemDataManager.CollectionSubType QuickMessage = 21;
	public const CSSharedItemDataManager.CollectionSubType SkillEffect = 22;
	public const CSSharedItemDataManager.CollectionSubType FinalShot = 23;
	public const CSSharedItemDataManager.CollectionSubType SuperEmote = 24;
	public const CSSharedItemDataManager.CollectionSubType LoadingCard = 25;
	public const CSSharedItemDataManager.CollectionSubType PhotoFrame = 26;
	public const CSSharedItemDataManager.CollectionSubType AvatarFrame = 27;
	public const CSSharedItemDataManager.CollectionSubType PhotoGroupTemplate = 28;
	public const CSSharedItemDataManager.CollectionSubType PhotoSticker = 29;
	public const CSSharedItemDataManager.CollectionSubType FinishMove = 30;
	public const CSSharedItemDataManager.CollectionSubType ActionRescue = 31;
	public const CSSharedItemDataManager.CollectionSubType MVPHeadSign = 32;
	public const CSSharedItemDataManager.CollectionSubType MVPInfoBoard = 33;
	public const CSSharedItemDataManager.CollectionSubType Max = 34;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CharacterSubType // TypeDefIndex: 24084
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.CharacterSubType NONE = 0;
	public const CSSharedItemDataManager.CharacterSubType Avatar = 1;
	public const CSSharedItemDataManager.CharacterSubType AvatarBundle = 2;
	public const CSSharedItemDataManager.CharacterSubType AvatarDebirs = 3;
	public const CSSharedItemDataManager.CharacterSubType AvatarUpgradeCard = 4;
	public const CSSharedItemDataManager.CharacterSubType AvatarBox = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum StoreQuality // TypeDefIndex: 24085
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.StoreQuality StoreQuality_NONE = 0;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_WHITE = 1;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_GREEN = 2;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_BLUE = 3;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_PURPLE = 4;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_ORANGE = 5;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_Red = 7;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_PURPLE_PLUS = 8;
	public const CSSharedItemDataManager.StoreQuality StoreQuality_ORANGE_PLUS = 9;
	public const CSSharedItemDataManager.StoreQuality Capacity = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PetSubType // TypeDefIndex: 24086
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.PetSubType PetSubType_NONE = 0;
	public const CSSharedItemDataManager.PetSubType PetSubType_PET_AND_FOOD = 1;
	public const CSSharedItemDataManager.PetSubType PetSubType_PET_ANIM = 2;
	public const CSSharedItemDataManager.PetSubType PetSubType_PET_SKIN = 3;
	public const CSSharedItemDataManager.PetSubType PetSubType_PET_CHEST = 4;
	public const CSSharedItemDataManager.PetSubType PetSubType_PET_BOX = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ItemSubType // TypeDefIndex: 24087
{

	// Fields
	public int value__; // 0x0
	public const CSSharedItemDataManager.ItemSubType ItemSubType_NONE = 0;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_GACHACOUPON = 2;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_ELITEPASS = 3;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_VOUCHER = 4;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_RENAMECARD = 5;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_REDENVELOPE = 6;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PETFOOD = 7;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_FORGECURRENCY = 8;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PETANIM = 9;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PETSKIN = 10;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_REVIVETOKEN = 11;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CHARACTER_PROFILE_UPGRADE_CARD = 12;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CHIP = 13;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PetSkill = 15;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CrateBox = 16;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_UNIVERSALDEBRIS = 17;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_GACHACOUPON_LIMIT = 19;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_EVENTITEMFORHISTORY = 20;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_FLASH_GEM = 29;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_RANK_NO_DEDUCT_CARD = 30;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_RANK_TIMES_RP_CARD = 31;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_LINK_AVATAR_LIMITED_CARD = 32;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SKILL_MAX_LEVEL_CARD = 33;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CS_KEEP_SCORE_CARD = 34;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CLOTHEFFECTSUBTYPE_EVENTTRIGGEREFFECT = 36;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CLOTHEFFECTSUBTYPE_SPOTLIGHT = 37;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CLOTHEFFECTSUBTYPE_FOOTHALO = 38;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_CLOTHEFFECTSUBTYPE_PERMANENTEFFECT = 39;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_GACHA_EXCHANGE_TOKEN = 40;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_LIMITED_CARD_BOOYAHPASS = 41;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_LIMITED_CARD_ALLPET = 42;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_LIMITED_CARD_ALLLOADOUT = 43;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PVE_REVIVE_TOKEN = 46;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_PVE_ONE_TIME_BUFF = 47;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_EvoGun_Token = 50;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_HyperBook_Token = 51;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_Tailor_Token = 52;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_WORKSHOP_VIP_WEEKLY_CARD = 58;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_WORKSHOP_VIP_MONTHLY_CARD = 59;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_DRAWSHOP_GACHACOUPON_LIMIT = 66;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_RED_PACKET_GUN = 68;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_FUN_HAMMER = 69;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_SCALE_UP = 70;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_SCALE_DOWN = 71;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_DEFORM = 72;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_PARTY_FIREWORK = 73;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_FIREWORK = 74;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_DANCE_GRENADE = 75;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_FROZEN_GRENADE = 76;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_SKATEBOARD = 77;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_SLOT10 = 78;
	public const CSSharedItemDataManager.ItemSubType ItemSubType_SOCIAL_LOBBY_9TH_SLOT11 = 79;
}
