// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelInventory : UIBaseModel // TypeDefIndex: 26256
{

	// Fields
	public const uint PropID_InventoryBagpack = 2;
	public const uint PropID_InventoryNew = 4;
	public const uint PropID_InventoryBagpackChanged = 8;
	public const uint PropID_InventoryTopupNotification = 16;
	public const uint PropID_InventoryFetchLegendClothDesc = 128;
	public const uint PropID_InventoryChooseLoadout = 256;
	public const uint PropID_InventoryChooseLoadoutFailed = 512;
	public const uint PropID_GetItemSourcesByItemIDsSucess = 1024;
	public const uint PropID_GetTokenSourcesByItemIDsSucess = 2048;
	public const uint PropID_LaunchTagServerNumberUpdate = 4096;
	public const uint propID_LaunchTagObtain = 8192;
	private bool m_isLogin; // 0x1C
	private bool purchase_flag; // 0x1D
	public const string NORMAL_LOADOUT_GUIDE_KEY = "normal_loadout_guide";
	public const string ADVANCE_LOADOUT_GUIDE_KEY = "advance_loadout_guide";
	private bool m_IsIPMusicValid; // 0x1E
	private uint m_CurrentFindID; // 0x20
	private Dictionary<int, int> InvTypeToTipsMap; // 0x28
	public Dictionary<int, int> clothTypeToTipsMap; // 0x30
	public Dictionary<uint, SkinTimelineDesc> SkinTimelineDescMap; // 0x38
	private Dictionary<ulong, uint> m_DicIdToSeasonLimitedData; // 0x40
	private Dictionary<uint, uint> m_DicIdToMatchMode; // 0x48
	public List<uint> PlayedAnimItem; // 0x50
	[CompilerGenerated]
	private CSGetBackpackRes <BackpackData>k__BackingField; // 0x58
	[CompilerGenerated]
	private Item[] <NewInventories>k__BackingField; // 0x60
	private string m_StrWeaponPropertyChangePlayerPrefersKey; // 0x68
	private List<uint> m_ListPlayerClickedChangedWeaponID; // 0x70
	private Dictionary<int, ResourceID> m_dictBGMPath; // 0x78
	private Dictionary<uint, InventoryItemInfo> m_dicCacheNewInventories; // 0x80
	public Dictionary<uint, Dictionary<uint, LegendClothUnlockDesc>> DictLegendClothLevelConfigs; // 0x88
	private uint m_SelectedLoadoutId; // 0x90
	private uint m_SelectedLoadoutV2; // 0x94
	private Dictionary<int, List<CSSharedAvatarData>> m_DictBackpackAvatar; // 0x98
	private Dictionary<int, List<InventoryClothInfo>> m_DictBackpackCloth; // 0xA0
	private Dictionary<uint, Item> m_DictFaceInfo; // 0xA8
	private Dictionary<uint, Item> m_DictClothInfo; // 0xB0
	private Dictionary<uint, Item> m_DictLoadoutInfo; // 0xB8
	private Dictionary<uint, Item> m_DictTreasureBoxInfo; // 0xC0
	private Dictionary<uint, Item> m_DictDebrisInfo; // 0xC8
	private Dictionary<uint, Item> m_DictBundleInfo; // 0xD0
	private Dictionary<uint, Item> m_DictExchangeCurrency; // 0xD8
	private bool m_OwnedBundleClothesSetItemsDirty; // 0xE0
	private List<uint> m_OwnedBundleClothesSetItems; // 0xE8
	private HashSet<uint> m_OwnedBundleClothesItemIdsSet; // 0xF0
	private HashSet<uint> m_OwnedBundleClothesSetIdsSet; // 0xF8
	private Dictionary<uint, Item> m_DictGrowthCardInfo; // 0x100
	private Dictionary<uint, Item> m_DictRoomCardInfo; // 0x108
	private readonly List<Item> m_BRRankTimesRPCardList; // 0x110
	private readonly List<Item> m_BRRankNoDeductCardList; // 0x118
	private readonly List<Item> m_CSRankNoDeductCardList; // 0x120
	private readonly List<Item> m_BRDoubleBonusCardList; // 0x128
	private readonly List<Item> m_CSDoubleBonusCardList; // 0x130
	private List<Item> m_BRRankNoDropDivisionCardList; // 0x138
	private List<Item> m_CSRankNoDropDivisionCardList; // 0x140
	private Dictionary<uint, Item> m_dicAllBackPackIter; // 0x148
	private HashSet<uint> m_BackpackItemIDCache; // 0x150
	private List<uint> m_ExpireItemIDCache; // 0x158
	private List<Item> m_SortedLoadoutList; // 0x160
	private List<Item> m_SortedGrowthCardList; // 0x168
	private List<Item> m_PlayCardList; // 0x170
	private List<Item> m_ShowInInventoryPropList; // 0x178
	private HashSet<uint> m_SelectedSlots; // 0x180
	private List<InventoryTopupNtf> _TopupNotifications; // 0x188
	private List<int> m_PendingRequest; // 0x190
	private List<Item> m_PlayItemLimitedCardList; // 0x198
	private List<Item> m_GachaCouponList; // 0x1A0
	private List<Item> m_DrawShopCouponList; // 0x1A8
	private List<uint> m_CacheLimitAvatar; // 0x1B0
	private readonly Dictionary<uint, BonusCardDesc> m_BonusCardDescDict; // 0x1B8
	private readonly Dictionary<uint, ItemNumLimitDesc> m_ItemNumLimitDescDict; // 0x1C0
	private Dictionary<uint, List<ItemCheckSummaryDesc>> m_ItemSourcesDict; // 0x1C8
	private HashSet<uint> m_HasRequestedButNoInfosItemId; // 0x1D0
	private Dictionary<uint, List<ItemConsumeSummaryDesc>> m_TokenUseChannelDict; // 0x1D8
	private Dictionary<uint, ConsumeGoposSummaryDesc> m_TokenGoposDict; // 0x1E0
	private ProtoGetBackpackCache m_ProtoGetBackpackCache; // 0x1E8
	[CompilerGenerated]
	private uint <ChipCount>k__BackingField; // 0x1F0
	public bool NeedShowLegendVaultColorTip; // 0x1F4
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x1F8
	private uint m_CoinsLimitOutGameWeekly; // 0x200
	private Dictionary<uint, TCPUpdateItemInfo> m_TcpUpdateItemInfoDict; // 0x208
	public const int BACKPACK_DATA_SLOTS_INDEX_LootBox = 0;
	public const int BACKPACK_DATA_SLOTS_INDEX_BackPack = 1;
	public const int BACKPACK_DATA_SLOTS_INDEX_Parachute = 2;
	public const int BACKPACK_DATA_SLOTS_INDEX_Skyboard = 3;
	public bool HasGetBackPackInfo; // 0x210
	private Dictionary<uint, RandomSlotInfo> m_dicRandSlotInfos; // 0x218
	private List<RandomSkinSwitchDesc> m_RandomSkinSwitch; // 0x220
	private Dictionary<uint, RandomSkinInfo> m_dicRandSkinInfos; // 0x228
	public const uint LegendCloth_UnlockDesc_ConfigLevel = 1;
	private Dictionary<uint, uint> m_ItemNumLimitUpdateItemInfoDict; // 0x230
	private Dictionary<uint, uint> m_DictLaunchTag_ItemTagID; // 0x238
	private Dictionary<uint, OgTagConfigDesc> m_DictLaunchTag_Config; // 0x240
	private Dictionary<uint, uint> m_DictLaunchTag_ServerProgress; // 0x248
	private Dictionary<uint, uint> m_DictLaunchTag_UILastDisplay; // 0x250
	private Dictionary<uint, ItemTagInfo> m_DictLaunchTag_Owned; // 0x258
	private ulong m_LaunchTag_ServerProgressReqTime; // 0x260
	private bool m_LaunchTag_PendingReqServerProgress; // 0x268

	// Properties
	public CSGetBackpackRes BackpackData { get; set; }
	public Item[] NewInventories { get; set; }
	public Dictionary<int, ResourceID> DictBGMPath { get; }
	public List<InventoryTopupNtf> TopupNotifications { get; }
	public List<Item> GachaCouponList { get; }
	public List<Item> DrawShopCouponList { get; }
	public List<uint> CacheLimitAvatar { get; }
	public HashSet<uint> HasRequestedButNoInfosItemId { get; }
	public uint ChipCount { get; set; }
	private UIModelWeaponSkinUpgrader ModelWeaponSkinUpgrader { get; }
	public uint CoinLimitOutGameWeekly { get; }

	// Methods

	// RVA: 0x4935BA0 Offset: 0x4935BA0 VA: 0x4935BA0 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x4935C00 Offset: 0x4935C00 VA: 0x4935C00
	public CSGetBackpackRes get_BackpackData() { }

	[CompilerGenerated]
	// RVA: 0x4935C08 Offset: 0x4935C08 VA: 0x4935C08
	private void set_BackpackData(CSGetBackpackRes value) { }

	[CompilerGenerated]
	// RVA: 0x4935C10 Offset: 0x4935C10 VA: 0x4935C10
	public Item[] get_NewInventories() { }

	[CompilerGenerated]
	// RVA: 0x4935C18 Offset: 0x4935C18 VA: 0x4935C18
	private void set_NewInventories(Item[] value) { }

	// RVA: 0x4935C20 Offset: 0x4935C20 VA: 0x4935C20
	public Dictionary<int, ResourceID> get_DictBGMPath() { }

	// RVA: 0x493607C Offset: 0x493607C VA: 0x493607C
	public uint GetSelectedLoadoutId() { }

	// RVA: 0x49360D4 Offset: 0x49360D4 VA: 0x49360D4
	public List<InventoryTopupNtf> get_TopupNotifications() { }

	// RVA: 0x4936134 Offset: 0x4936134 VA: 0x4936134
	public List<Item> get_GachaCouponList() { }

	// RVA: 0x493648C Offset: 0x493648C VA: 0x493648C
	public List<Item> get_DrawShopCouponList() { }

	// RVA: 0x49367E4 Offset: 0x49367E4 VA: 0x49367E4
	public List<uint> get_CacheLimitAvatar() { }

	// RVA: 0x4936844 Offset: 0x4936844 VA: 0x4936844
	public HashSet<uint> get_HasRequestedButNoInfosItemId() { }

	// RVA: 0x493689C Offset: 0x493689C VA: 0x493689C
	public SkinTimelineDesc GetIPMusicDesc() { }

	// RVA: 0x4936964 Offset: 0x4936964 VA: 0x4936964
	public string GetSkinTimeLineResConf1Name(InventorySkinTimelineType type, int confIndex = 0) { }

	[IDTag(1)]
	// RVA: 0x4936ABC Offset: 0x4936ABC VA: 0x4936ABC
	public string GetSkinTimeLineResConfNameByType(InventorySkinTimelineType type, uint subType) { }

	// RVA: 0x4936C20 Offset: 0x4936C20 VA: 0x4936C20
	public SkinTimelineDesc GetSkinTimeLineByType(InventorySkinTimelineType type) { }

	[IDTag(0)]
	// RVA: 0x4936CE4 Offset: 0x4936CE4 VA: 0x4936CE4
	public string GetSkinTimeLineResConfNameByType(SkinTimelineDesc desc, uint subType) { }

	// RVA: 0x4936DE0 Offset: 0x4936DE0 VA: 0x4936DE0
	public void UpdateIsIPMusicValid() { }

	// RVA: 0x49370C4 Offset: 0x49370C4 VA: 0x49370C4
	public bool IfIPMusicConfigValid() { }

	// RVA: 0x4936F54 Offset: 0x4936F54 VA: 0x4936F54
	public ResourceID GetIPMusicResID() { }

	// RVA: 0x493711C Offset: 0x493711C VA: 0x493711C
	public string GetIPMusicIconSpriteName() { }

	// RVA: 0x49371C8 Offset: 0x49371C8 VA: 0x49371C8
	public uint GetIPMusicItemID() { }

	[CompilerGenerated]
	// RVA: 0x4937274 Offset: 0x4937274 VA: 0x4937274
	public uint get_ChipCount() { }

	[CompilerGenerated]
	// RVA: 0x493727C Offset: 0x493727C VA: 0x493727C
	private void set_ChipCount(uint value) { }

	// RVA: 0x4937284 Offset: 0x4937284 VA: 0x4937284
	private UIModelWeaponSkinUpgrader get_ModelWeaponSkinUpgrader() { }

	// RVA: 0x4937350 Offset: 0x4937350 VA: 0x4937350
	public uint get_CoinLimitOutGameWeekly() { }

	// RVA: 0x49373A8 Offset: 0x49373A8 VA: 0x49373A8 Slot: 4
	public override void Init() { }

	// RVA: 0x493740C Offset: 0x493740C VA: 0x493740C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x49375A4 Offset: 0x49375A4 VA: 0x49375A4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4937A80 Offset: 0x4937A80 VA: 0x4937A80
	public void RequestWallet(bool isRebateCard) { }

	// RVA: 0x4937D38 Offset: 0x4937D38 VA: 0x4937D38
	public bool RequestBackpack(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x49382AC Offset: 0x49382AC VA: 0x49382AC
	private void RequestBackpackResponse(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4938A78 Offset: 0x4938A78 VA: 0x4938A78
	public void RequestLegendClothDesc(uint legendClothId = 0, bool forceReq = false, uint httpOp = 0) { }

	// RVA: 0x4938E38 Offset: 0x4938E38 VA: 0x4938E38
	private void RefreshLegendClothDesc(CSGetLegendClothesDescRes res, bool refreshAll) { }

	// RVA: 0x4939178 Offset: 0x4939178 VA: 0x4939178
	public HashSet<uint> GetLegendClothSetList() { }

	// RVA: 0x4938D7C Offset: 0x4938D7C VA: 0x4938D7C
	public Dictionary<uint, LegendClothUnlockDesc> GetLegendClothConfigSetDict(uint legendId) { }

	// RVA: 0x49393F0 Offset: 0x49393F0 VA: 0x49393F0
	public bool IsLegendClothNew(uint legendId) { }

	// RVA: 0x4939604 Offset: 0x4939604 VA: 0x4939604
	public bool IsLegendClothAllCdtStateZeroByLegendClothId(uint legendId) { }

	// RVA: 0x49397FC Offset: 0x49397FC VA: 0x49397FC
	public LegendClothUnlockDesc GetLegendClothUnlockDesc(uint legendId, uint level) { }

	// RVA: 0x49398C8 Offset: 0x49398C8 VA: 0x49398C8
	public List<LegendClothPrivilege> GetLegendClothPriviledgeList(uint legendClothId) { }

	// RVA: 0x493A18C Offset: 0x493A18C VA: 0x493A18C
	private void RefreshPropertyInNormalEmote(List<LegendClothPrivilege> privilegeList, uint itemId, uint featureType) { }

	// RVA: 0x4939F9C Offset: 0x4939F9C VA: 0x4939F9C
	private void RefreshTransformAnimPropertyInNormalEmote(List<LegendClothPrivilege> privilegeList, uint itemId) { }

	// RVA: 0x493A33C Offset: 0x493A33C VA: 0x493A33C
	public bool IsPrivilegeWeaponExpired() { }

	// RVA: 0x493A4F4 Offset: 0x493A4F4 VA: 0x493A4F4
	public bool CheckLimitIsOwned(uint id) { }

	// RVA: 0x493A6DC Offset: 0x493A6DC VA: 0x493A6DC
	public bool CheckRealIsOwend(uint id) { }

	// RVA: 0x493A760 Offset: 0x493A760 VA: 0x493A760
	public bool CheckIsOwned(uint id) { }

	// RVA: 0x493A928 Offset: 0x493A928 VA: 0x493A928
	public bool CheckIsOwnedAndNotExpired(uint id, ulong curTime) { }

	// RVA: 0x493AB54 Offset: 0x493AB54 VA: 0x493AB54
	public bool CheckPermanetAndUnique(uint id) { }

	// RVA: 0x493AC20 Offset: 0x493AC20 VA: 0x493AC20
	public bool CheckIsUniqueAndOwnerByItemData(CSSharedItemData itData) { }

	// RVA: 0x493ADBC Offset: 0x493ADBC VA: 0x493ADBC
	public bool CheckIsUniqueAndOwned(uint id) { }

	// RVA: 0x493AE6C Offset: 0x493AE6C VA: 0x493AE6C
	public Dictionary<uint, Item> GetClothDictInfo() { }

	// RVA: 0x493AEC4 Offset: 0x493AEC4 VA: 0x493AEC4
	public Dictionary<int, List<InventoryClothInfo>> GetDictBackpackCloth() { }

	// RVA: 0x493AF24 Offset: 0x493AF24 VA: 0x493AF24
	public Item GetClothinfoByItemID(uint id) { }

	// RVA: 0x493AFE8 Offset: 0x493AFE8 VA: 0x493AFE8
	public Dictionary<uint, Item> GetDebrisDictInfo() { }

	[IDTag(1)]
	// RVA: 0x493B040 Offset: 0x493B040 VA: 0x493B040
	public void UpdateBackPackInfo(InventoryChangeMessage res) { }

	// RVA: 0x493BE50 Offset: 0x493BE50 VA: 0x493BE50
	private bool FindItem(Item a) { }

	// RVA: 0x493BEC0 Offset: 0x493BEC0 VA: 0x493BEC0
	public bool IsNewGetByItemID(uint itemID) { }

	// RVA: 0x493BF60 Offset: 0x493BF60 VA: 0x493BF60
	public InventoryItemInfo FindItemInCacheNewInventory(uint itemID) { }

	// RVA: 0x493BA74 Offset: 0x493BA74 VA: 0x493BA74
	private void UpdateCachedNewInventory(Item it, Item origItem) { }

	[IDTag(0)]
	// RVA: 0x493C2B0 Offset: 0x493C2B0 VA: 0x493C2B0
	public void UpdateBackPackWalletByTcp(uint coins, int gems) { }

	[IDTag(1)]
	// RVA: 0x493C334 Offset: 0x493C334 VA: 0x493C334
	public void UpdateBackPackWalletByTcp(uint coins, int gems, int primeGems, long primeGemsExpireTime) { }

	// RVA: 0x493C45C Offset: 0x493C45C VA: 0x493C45C
	public int GetPrimeGems() { }

	// RVA: 0x493C4D4 Offset: 0x493C4D4 VA: 0x493C4D4
	public long GetPrimeGemsExpireTime() { }

	// RVA: 0x493C54C Offset: 0x493C54C VA: 0x493C54C
	public uint CalcPrimeGemsForGemCost(uint gemCost) { }

	// RVA: 0x493BD88 Offset: 0x493BD88 VA: 0x493BD88
	private void IncrementUpdateBackPackInfo(List<Item> items, bool isTcpNtf = true) { }

	[IDTag(0)]
	// RVA: 0x4938508 Offset: 0x4938508 VA: 0x4938508
	public void UpdateBackPackInfo(CSGetBackpackRes res, bool isTcpNtf = false) { }

	// RVA: 0x493DE70 Offset: 0x493DE70 VA: 0x493DE70
	public TCPUpdateItemInfo TryGetTcpUpdateItemInfo(uint id) { }

	// RVA: 0x493C60C Offset: 0x493C60C VA: 0x493C60C
	private void UpdateInventoryItems(List<Item> items, bool isTcpNtf = false) { }

	// RVA: 0x493DBEC Offset: 0x493DBEC VA: 0x493DBEC
	private void UpdateWeaonSkinStat(List<WeaponSkinStat> weaponSkinStatList) { }

	// RVA: 0x493DB14 Offset: 0x493DB14 VA: 0x493DB14
	private void UpdateWeaponSkinCustomData(List<WeaponSkinCustom> weaponSkinCustomList) { }

	// RVA: 0x493E04C Offset: 0x493E04C VA: 0x493E04C
	private void UpdateBackpackItemIDCache(Item it, EUpdateItemOperate operate, bool oldItemIsLimitCard) { }

	// RVA: 0x493E2A0 Offset: 0x493E2A0 VA: 0x493E2A0
	private void UpdateBackpackAvatar(Item it, EUpdateItemOperate operate, bool oldItemIsLimitCard) { }

	// RVA: 0x493E904 Offset: 0x493E904 VA: 0x493E904
	private void UpdateBackpackClothes(Item it, EUpdateItemOperate operate) { }

	// RVA: 0x493ED84 Offset: 0x493ED84 VA: 0x493ED84
	private void UpdateItemToListByOperate(Item item, List<Item> list, EUpdateItemOperate operate) { }

	// RVA: 0x493DF2C Offset: 0x493DF2C VA: 0x493DF2C
	private void UpdateItemToDictByOperate(Item item, Dictionary<uint, Item> dict, EUpdateItemOperate operate) { }

	// RVA: 0x493FCE8 Offset: 0x493FCE8 VA: 0x493FCE8
	public bool IsNormalEquip(int slotIndex, int id) { }

	// RVA: 0x493FDB0 Offset: 0x493FDB0 VA: 0x493FDB0
	public void ProcessCSGetRandomSkinSwitchDescRes(List<RandomSkinSwitchDesc> resRandomSkinSwitch) { }

	// RVA: 0x493FE18 Offset: 0x493FE18 VA: 0x493FE18
	public Dictionary<uint, RandomSlotInfo> GetRandomSlotInfos() { }

	// RVA: 0x493F44C Offset: 0x493F44C VA: 0x493F44C
	public void RefreshRandomSlots() { }

	// RVA: 0x493FEE8 Offset: 0x493FEE8 VA: 0x493FEE8
	public RandomSlotInfo GetRandomSlotInfoBySlotIndex(uint slotIndex) { }

	// RVA: 0x493FFA4 Offset: 0x493FFA4 VA: 0x493FFA4
	public EInventory.SlotChooseType GetMultiSelectChooseType(uint slotIndex) { }

	// RVA: 0x4940024 Offset: 0x4940024 VA: 0x4940024
	public Dictionary<uint, RandomSkinInfo> GetRandomSkinInfos() { }

	// RVA: 0x494007C Offset: 0x494007C VA: 0x494007C
	public bool IsWeaponUseRandomSlot(uint weaponId) { }

	[IDTag(0)]
	// RVA: 0x493F5F0 Offset: 0x493F5F0 VA: 0x493F5F0
	public void RefreshRandomSkins() { }

	[IDTag(1)]
	// RVA: 0x49401F0 Offset: 0x49401F0 VA: 0x49401F0
	public void RefreshRandomSkins(uint subCollection, uint uniqueID, uint[] skinIDs) { }

	// RVA: 0x4940350 Offset: 0x4940350 VA: 0x4940350
	public RandomSkinInfo GetRandomSkinInfo(uint subCollection, uint uniqueID) { }

	// RVA: 0x4940444 Offset: 0x4940444 VA: 0x4940444
	public EInventory.SlotChooseType GetMultiSelectChooseTypeInRandomSkin(uint subCollection, uint uniqueID) { }

	// RVA: 0x49404F0 Offset: 0x49404F0 VA: 0x49404F0
	public bool IsMultiSelectEquippedInRandomSkin(uint subCollection, uint uniqueID, uint skinID) { }

	// RVA: 0x49405E8 Offset: 0x49405E8 VA: 0x49405E8
	public List<uint> GetRandomSkillSkins(uint subCollection, uint uniqueID) { }

	// RVA: 0x49406BC Offset: 0x49406BC VA: 0x49406BC
	public Dictionary<uint, List<uint>> GetAllRandomSkillSkinsDic(uint subCollection) { }

	// RVA: 0x4940964 Offset: 0x4940964 VA: 0x4940964
	public bool IsOpenMultiSelectFunction(uint subCollection, uint uniqueID) { }

	// RVA: 0x4940BD0 Offset: 0x4940BD0 VA: 0x4940BD0
	public uint GetMultiSelectUniqueIDInVault(CSSharedItemData item) { }

	// RVA: 0x4940CB4 Offset: 0x4940CB4 VA: 0x4940CB4
	public bool CanUsePlayCard(Item PlayCardData) { }

	// RVA: 0x4940DA4 Offset: 0x4940DA4 VA: 0x4940DA4
	public bool IsFeatureItemNeedShrink(CSSharedItemData itemData) { }

	// RVA: 0x4940EE4 Offset: 0x4940EE4 VA: 0x4940EE4
	public void ChooseLoadOut(uint itemId, uint httpOp = 0) { }

	// RVA: 0x493F2DC Offset: 0x493F2DC VA: 0x493F2DC
	public void UpdateSelectedLoadouts(List<LoadoutInfo> selectedinfo) { }

	// RVA: 0x4941080 Offset: 0x4941080 VA: 0x4941080
	public uint GetCurrModeSelectedLoadoutV2() { }

	// RVA: 0x493F3E0 Offset: 0x493F3E0 VA: 0x493F3E0
	public void UpdateSelectedLoadoutsV2(uint loadoutV2) { }

	// RVA: 0x493BC54 Offset: 0x493BC54 VA: 0x493BC54
	public void UpdateNewInventories() { }

	// RVA: 0x493A620 Offset: 0x493A620 VA: 0x493A620
	public Item GetItemById(uint iid) { }

	// RVA: 0x49410D8 Offset: 0x49410D8 VA: 0x49410D8
	public bool CheckItemHasOwnById(uint iid) { }

	// RVA: 0x4941148 Offset: 0x4941148 VA: 0x4941148
	public List<uint> GetOwnedBundleClothesSetItems() { }

	// RVA: 0x4941578 Offset: 0x4941578 VA: 0x4941578
	public List<uint> GetOwnedBundleClothesSetIds() { }

	// RVA: 0x494163C Offset: 0x494163C VA: 0x494163C
	public bool IsOwnedBundleClothesSetItem(uint itemId) { }

	// RVA: 0x4941214 Offset: 0x4941214 VA: 0x4941214
	private void RefreshOwnedBundleClothesSetItemsIfDirty() { }

	// RVA: 0x49416EC Offset: 0x49416EC VA: 0x49416EC
	private bool CheckIsAllOwnSetClothesBySetID(uint setID) { }

	// RVA: 0x493FC8C Offset: 0x493FC8C VA: 0x493FC8C
	private void MarkOwnedBundleClothesSetItemsDirty() { }

	// RVA: 0x49374DC Offset: 0x49374DC VA: 0x49374DC
	private void ClearOwnedBundleClothesSetItemsCache() { }

	// RVA: 0x494193C Offset: 0x494193C VA: 0x494193C
	public bool CheckItemOrBundleHasOwnById(uint iid) { }

	// RVA: 0x4941B3C Offset: 0x4941B3C VA: 0x4941B3C
	public uint GetCurOwnedUponOrangeItemNumShowInImageShare() { }

	// RVA: 0x4942180 Offset: 0x4942180 VA: 0x4942180
	public bool CheckIsOwnedUponOrangeItemNumShowInImageShare(CSSharedItemData item) { }

	// RVA: 0x4942220 Offset: 0x4942220 VA: 0x4942220
	public PermanentValueItem GetExpiredItemByID(uint iid) { }

	// RVA: 0x4942354 Offset: 0x4942354 VA: 0x4942354
	public int GetItemCount(uint iid) { }

	// RVA: 0x49423C4 Offset: 0x49423C4 VA: 0x49423C4
	public uint GetLikeItemCountByType(EInventory.LikeItemType likeItemType) { }

	// RVA: 0x49424A0 Offset: 0x49424A0 VA: 0x49424A0
	public int GetTotalItemCount(IEnumerable<uint> idList) { }

	// RVA: 0x494267C Offset: 0x494267C VA: 0x494267C
	public Item GetPlayCardById(uint id) { }

	// RVA: 0x493A888 Offset: 0x493A888 VA: 0x493A888
	public bool ContainsItemIDInBackpack(uint id) { }

	// RVA: 0x4942840 Offset: 0x4942840 VA: 0x4942840
	public bool ContainsExpireItemIdInBackpack(uint id) { }

	// RVA: 0x49428E0 Offset: 0x49428E0 VA: 0x49428E0
	public List<Item> GetShowInInventoryPropList() { }

	// RVA: 0x4942940 Offset: 0x4942940 VA: 0x4942940
	public void UpdatePreviewClothItem(AvatarWardrobeData wardrobeData) { }

	// RVA: 0x49429AC Offset: 0x49429AC VA: 0x49429AC
	public void UpdateClothNewOwnedState(AvatarWardrobeData cloth) { }

	// RVA: 0x4942B30 Offset: 0x4942B30 VA: 0x4942B30
	public void RemoveItemsInNewItemCache(IEnumerable<uint> itemIDs, bool updateTipsNum = true) { }

	[IDTag(1)]
	// RVA: 0x4942EAC Offset: 0x4942EAC VA: 0x4942EAC
	public void RemoveItemInNewItemCache(uint itemID) { }

	[IDTag(0)]
	// RVA: 0x493C1B0 Offset: 0x493C1B0 VA: 0x493C1B0
	public void RemoveItemInNewItemCache(InventoryItemInfo info) { }

	[IDTag(0)]
	// RVA: 0x493C01C Offset: 0x493C01C VA: 0x493C01C
	private void UpdateTipsNum(InventoryItemInfo infoInNewCache, int num) { }

	// RVA: 0x4941A44 Offset: 0x4941A44 VA: 0x4941A44
	public bool CheckBundleOwned(uint itemID) { }

	// RVA: 0x4943178 Offset: 0x4943178 VA: 0x4943178
	public bool BundleContainsItemAllOwned(uint id) { }

	// RVA: 0x4943028 Offset: 0x4943028 VA: 0x4943028
	public bool CheckIsAvaliableItem(InventoryItemInfo info) { }

	// RVA: 0x4943600 Offset: 0x4943600 VA: 0x4943600
	public bool CheckIsAvaliableCloth(InventoryItemInfo info) { }

	// RVA: 0x493F054 Offset: 0x493F054 VA: 0x493F054
	public bool IsShowInInventoryPropItem(uint itemID) { }

	[IDTag(2)]
	// RVA: 0x4942F2C Offset: 0x4942F2C VA: 0x4942F2C
	public ETipsType GetTipsType(InventoryItemInfo info) { }

	[IDTag(0)]
	// RVA: 0x4943760 Offset: 0x4943760 VA: 0x4943760
	public ETipsType GetTipsType(UIModelAvatarBase.EWardrobeType wType) { }

	[IDTag(1)]
	// RVA: 0x4943824 Offset: 0x4943824 VA: 0x4943824
	public ETipsType GetTipsType(CSSharedItemDataManager.ItemType itemType) { }

	// RVA: 0x49438E8 Offset: 0x49438E8 VA: 0x49438E8
	public ItemChannelInfo GetItemChannelInfo(uint itemId) { }

	// RVA: 0x4943D5C Offset: 0x4943D5C VA: 0x4943D5C
	public List<ItemChannelInfo> GetItemChannelInfos(uint itemId, ref bool realHasChannelInfo) { }

	// RVA: 0x49441D8 Offset: 0x49441D8 VA: 0x49441D8
	public long GetItemChannelEndTimeStamp(uint itemId) { }

	// RVA: 0x4943BE8 Offset: 0x4943BE8 VA: 0x4943BE8
	public bool CompareItemCheckSummaryDesc(ItemCheckSummaryDesc desc1, ItemCheckSummaryDesc desc2) { }

	// RVA: 0x494442C Offset: 0x494442C VA: 0x494442C
	public static int CompareItemCheckSummaryDescSort(ItemCheckSummaryDesc desc1, ItemCheckSummaryDesc desc2) { }

	// RVA: 0x4944568 Offset: 0x4944568 VA: 0x4944568
	public bool CheckItemChannelExist(uint itemId) { }

	// RVA: 0x49447CC Offset: 0x49447CC VA: 0x49447CC
	public ItemChannelInfo GetTokenUseChannelInfo(uint itemId) { }

	// RVA: 0x4944C90 Offset: 0x4944C90 VA: 0x4944C90
	public List<ItemChannelInfo> GetTokenUseChannelInfos(uint itemId) { }

	// RVA: 0x4944AC0 Offset: 0x4944AC0 VA: 0x4944AC0
	public bool CompareTokenCheckSummaryDesc(ItemConsumeSummaryDesc desc1, ItemConsumeSummaryDesc desc2) { }

	// RVA: 0x49453D0 Offset: 0x49453D0 VA: 0x49453D0
	public int CompareItemUseSummaryDescSort(ItemConsumeSummaryDesc desc1, ItemConsumeSummaryDesc desc2) { }

	// RVA: 0x4944BD4 Offset: 0x4944BD4 VA: 0x4944BD4
	public ConsumeGoposSummaryDesc GetTokenGoposDataByChannel(uint channelId) { }

	[IDTag(1)]
	// RVA: 0x49454A0 Offset: 0x49454A0 VA: 0x49454A0
	public void UpdateTipsNum(UIModelAvatarBase.EWardrobeType wType) { }

	// RVA: 0x4945550 Offset: 0x4945550 VA: 0x4945550
	public int GetTipNum(UIModelAvatarBase.EWardrobeType wType, bool legendOnly = false) { }

	// RVA: 0x49430B4 Offset: 0x49430B4 VA: 0x49430B4
	private void SetTipsNum(ETipsType tipsType, int number = 0) { }

	// RVA: 0x4943510 Offset: 0x4943510 VA: 0x4943510
	public bool HaveOwnedPermanetUniqueItem(uint id) { }

	// RVA: 0x49458D0 Offset: 0x49458D0 VA: 0x49458D0
	public bool HasRoomCard(EInventory.ItemSubType type) { }

	// RVA: 0x4945BAC Offset: 0x4945BAC VA: 0x4945BAC
	public uint GetRoomCardCount(EInventory.ItemSubType type) { }

	// RVA: 0x4945EC0 Offset: 0x4945EC0 VA: 0x4945EC0
	public uint GetRoomCardExpiredTime(EInventory.ItemSubType type) { }

	// RVA: 0x4946098 Offset: 0x4946098 VA: 0x4946098
	public bool HasLimitedRoomCard(EInventory.ItemSubType type) { }

	// RVA: 0x4946158 Offset: 0x4946158 VA: 0x4946158
	public int SortRankCardItemByExpireTime(Item a, Item b) { }

	// RVA: 0x4946230 Offset: 0x4946230 VA: 0x4946230
	public RankCardData GetValidRankTimesRPCardData() { }

	// RVA: 0x494661C Offset: 0x494661C VA: 0x494661C
	public CSRankingCardData GetValidCSRankNoDeductCardData() { }

	// RVA: 0x4946888 Offset: 0x4946888 VA: 0x4946888
	public List<Item> GetValidBRRankNoDropDivisionCardItemList() { }

	// RVA: 0x49469C4 Offset: 0x49469C4 VA: 0x49469C4
	public uint GetItemListCnt(List<Item> items) { }

	// RVA: 0x4946B8C Offset: 0x4946B8C VA: 0x4946B8C
	public uint GetBRRankNoDropDivisionCardProtectTimes() { }

	// RVA: 0x4946C64 Offset: 0x4946C64 VA: 0x4946C64
	public uint GetCSRankNoDropDivisionCardProtectTimes() { }

	// RVA: 0x4946D3C Offset: 0x4946D3C VA: 0x4946D3C
	public List<Item> GetValidCSRankNoDropDivisionCardItemList() { }

	// RVA: 0x49466C8 Offset: 0x49466C8 VA: 0x49466C8
	public Item GetValidCSRankNoDeductItem() { }

	// RVA: 0x49463BC Offset: 0x49463BC VA: 0x49463BC
	public Item GetValidRankTimesRPCardItem() { }

	// RVA: 0x4946E78 Offset: 0x4946E78 VA: 0x4946E78
	public Item GetValidRankNoDeductCardItem() { }

	// RVA: 0x49470D0 Offset: 0x49470D0 VA: 0x49470D0
	public Item GetValidBRDoubleBonusCardItem() { }

	// RVA: 0x4947330 Offset: 0x4947330 VA: 0x4947330
	public List<Item> GetValidBRDoubleBonusCardItemList() { }

	// RVA: 0x4947598 Offset: 0x4947598 VA: 0x4947598
	public Item GetValidCSDoubleBonusCardItem() { }

	// RVA: 0x49477F8 Offset: 0x49477F8 VA: 0x49477F8
	public List<Item> GetValidCSDoubleBonusCardItemList() { }

	// RVA: 0x4947A60 Offset: 0x4947A60 VA: 0x4947A60
	public List<Item> GetValidRankNoDeductCardItemList() { }

	// RVA: 0x4947CC0 Offset: 0x4947CC0 VA: 0x4947CC0
	public uint GetBRRankNoDeductCardProtectTimes() { }

	// RVA: 0x4947D2C Offset: 0x4947D2C VA: 0x4947D2C
	public List<Item> GetValidRankTiemsRPCardItemList() { }

	// RVA: 0x4947F8C Offset: 0x4947F8C VA: 0x4947F8C
	public List<Item> GetValidCSRankNoDeductItemList() { }

	// RVA: 0x49481EC Offset: 0x49481EC VA: 0x49481EC
	public uint GetCSRankNoDeductCardProtectTimes() { }

	// RVA: 0x4948258 Offset: 0x4948258 VA: 0x4948258
	public void SetPurchaseFlag(bool state) { }

	// RVA: 0x49482B8 Offset: 0x49482B8 VA: 0x49482B8
	public bool GetPurchaseFlag() { }

	// RVA: 0x4948318 Offset: 0x4948318 VA: 0x4948318
	public void ProcessSkinTimelineDescRes(CSSkinTimelineDescRes data) { }

	// RVA: 0x49486F0 Offset: 0x49486F0 VA: 0x49486F0
	public ulong ConverIdToSeasonLimitedKey(uint id) { }

	// RVA: 0x4948A6C Offset: 0x4948A6C VA: 0x4948A6C
	public uint FindSeasonLimitedItemByID(ulong id) { }

	// RVA: 0x49489A8 Offset: 0x49489A8 VA: 0x49489A8
	public uint FindSeasonLimitedItemMatchMode(uint id) { }

	// RVA: 0x4948B30 Offset: 0x4948B30 VA: 0x4948B30
	public void ProcessSeasonLimitedItemData(List<SeasonLimitedItemDesc> descs) { }

	// RVA: 0x4948EA0 Offset: 0x4948EA0 VA: 0x4948EA0
	public List<ChoosedEmote> GetCurEquipEmote() { }

	// RVA: 0x4948F28 Offset: 0x4948F28 VA: 0x4948F28
	public uint GetEmoteIndex(uint emoteID) { }

	// RVA: 0x49490A8 Offset: 0x49490A8 VA: 0x49490A8
	public uint GetCurEmoteByIndex(uint slotIndex) { }

	// RVA: 0x4949228 Offset: 0x4949228 VA: 0x4949228
	public bool CanEquipNewEmote() { }

	// RVA: 0x4949454 Offset: 0x4949454 VA: 0x4949454
	public uint[] GetCurSlot() { }

	// RVA: 0x493FE70 Offset: 0x493FE70 VA: 0x493FE70
	public List<RandomSlotInfo> GetCurRandomSlot() { }

	// RVA: 0x4940138 Offset: 0x4940138 VA: 0x4940138
	public List<RandomSkinInfo> GetCurRandomSkin() { }

	// RVA: 0x49494D4 Offset: 0x49494D4 VA: 0x49494D4
	public bool NeedDownloadLegendClothResByLegendId(uint legendId) { }

	// RVA: 0x4949598 Offset: 0x4949598 VA: 0x4949598
	public List<ResourceID> GetLegendClothNeedDownloadResListByLegendId(uint legendId) { }

	// RVA: 0x4949F00 Offset: 0x4949F00 VA: 0x4949F00
	public void ProcessBonusCardDesc(List<BonusCardDesc> bonusCardDescList) { }

	// RVA: 0x494A11C Offset: 0x494A11C VA: 0x494A11C
	public void SetProtoGetBackpackCacheDirty(bool dirty) { }

	// RVA: 0x494A184 Offset: 0x494A184 VA: 0x494A184
	public void ProcessItemNumLimitDesc(List<ItemNumLimitDesc> itemNumLimitDescList) { }

	// RVA: 0x494A3A0 Offset: 0x494A3A0 VA: 0x494A3A0
	public ItemNumLimitDesc FindItemNumLimitDataById(uint id) { }

	// RVA: 0x494A464 Offset: 0x494A464 VA: 0x494A464
	public string GetItemNumLimitDescById(uint id) { }

	// RVA: 0x494A704 Offset: 0x494A704 VA: 0x494A704
	public void UpdateItemNumLimitInfo(InventoryChangeMessage res) { }

	// RVA: 0x494A90C Offset: 0x494A90C VA: 0x494A90C
	public bool CheckItemExceedMaxNum(uint id) { }

	// RVA: 0x494A9AC Offset: 0x494A9AC VA: 0x494A9AC
	public bool CheckIsHasItemExceedMaxNum() { }

	// RVA: 0x493F870 Offset: 0x493F870 VA: 0x493F870
	private void RequestUsePlayItemLimitedCards(List<Item> items) { }

	// RVA: 0x494AA40 Offset: 0x494AA40 VA: 0x494AA40
	public List<Item> GetPlayItemLimitedCardList() { }

	// RVA: 0x494AAA0 Offset: 0x494AAA0 VA: 0x494AAA0
	public void ProcessGoldLimitOutGame(uint coinsLimitOutGameWeekly) { }

	// RVA: 0x494AB00 Offset: 0x494AB00 VA: 0x494AB00
	public bool CheckHasLimitedCard() { }

	// RVA: 0x494ACB0 Offset: 0x494ACB0 VA: 0x494ACB0
	public void RequestListItemChannelinfo(List<uint> ItemList) { }

	// RVA: 0x494B1DC Offset: 0x494B1DC VA: 0x494B1DC
	public void RequestTokenSourceSetting(HttpManager.EHttpChannel channel = 2) { }

	// RVA: 0x493797C Offset: 0x493797C VA: 0x493797C
	private void ClearLaunchTagAllData() { }

	// RVA: 0x494B3DC Offset: 0x494B3DC VA: 0x494B3DC
	public void ProcessLaunchTagItem(List<OgTagItemDesc> list) { }

	// RVA: 0x494B5DC Offset: 0x494B5DC VA: 0x494B5DC
	public void ProcessLaunchTagDesc(List<OgTagConfigDesc> list) { }

	// RVA: 0x494B7DC Offset: 0x494B7DC VA: 0x494B7DC
	public void ProcessTCPLaunchTagInfo(InventoryChangeMessage tcpMsg) { }

	// RVA: 0x493DC6C Offset: 0x493DC6C VA: 0x493DC6C
	private void ProcessOwnedLaunchTagInfo(List<ItemTagInfo> list) { }

	// RVA: 0x494B854 Offset: 0x494B854 VA: 0x494B854
	public bool GetLaunchTagServerProgress(uint tagID, out uint serialNumber) { }

	// RVA: 0x494BA10 Offset: 0x494BA10 VA: 0x494BA10
	public bool GetLaunchTagUILastDisplay(uint tagID, out uint serialNumber) { }

	// RVA: 0x494BABC Offset: 0x494BABC VA: 0x494BABC
	public void SetLaunchTagUILastDisplay(uint tagID, uint number) { }

	// RVA: 0x494BB70 Offset: 0x494BB70 VA: 0x494BB70
	public bool GetLaunchTagID(uint itemID, out uint tagID) { }

	// RVA: 0x494BC1C Offset: 0x494BC1C VA: 0x494BC1C
	public bool GetLaunchTagSerialNumber(uint itemID, out uint serialNumber, bool checkBundleDetail = true) { }

	[IDTag(1)]
	// RVA: 0x494BECC Offset: 0x494BECC VA: 0x494BECC
	public void GetLaunchTagByLegendID(uint legendId, out uint tagID, out uint serialNumber) { }

	[IDTag(0)]
	// RVA: 0x494BF74 Offset: 0x494BF74 VA: 0x494BF74
	public void GetLaunchTagByLegendID(uint legendId, out uint tagID, out uint serialNumber, out uint itemID) { }

	// RVA: 0x494C2FC Offset: 0x494C2FC VA: 0x494C2FC
	public List<ItemTagInfo> GetOwnedLaunchTagByTagID(uint tagID) { }

	// RVA: 0x494C5F8 Offset: 0x494C5F8 VA: 0x494C5F8
	public OgTagConfigDesc GetLaunchTagDesc(uint tagID) { }

	[IDTag(0)]
	// RVA: 0x494C6D8 Offset: 0x494C6D8 VA: 0x494C6D8
	public bool IsLaunchTagResReady(string resName) { }

	[IDTag(1)]
	// RVA: 0x494C864 Offset: 0x494C864 VA: 0x494C864
	public bool IsLaunchTagResReady(uint tagID) { }

	// RVA: 0x494CB90 Offset: 0x494CB90 VA: 0x494CB90
	private bool IsLaunchTagResNameValid(string resName) { }

	// RVA: 0x494CCFC Offset: 0x494CCFC VA: 0x494CCFC
	public void GetLaunchTagDownloadList(uint tagID, List<ResourceID> list) { }

	// RVA: 0x494CDEC Offset: 0x494CDEC VA: 0x494CDEC
	private void AddLaunchTagResToList(string resName, List<ResourceID> list) { }

	[IDTag(0)]
	// RVA: 0x494D000 Offset: 0x494D000 VA: 0x494D000
	public ItemTagInfo SelectLaunchTagByPriority(List<ItemTagInfo> list) { }

	[IDTag(1)]
	// RVA: 0x494D4A0 Offset: 0x494D4A0 VA: 0x494D4A0
	public ItemTagInfo SelectLaunchTagByPriority(List<ItemTagInfo> list, uint[] filter) { }

	// RVA: 0x494D828 Offset: 0x494D828 VA: 0x494D828
	public ItemTagInfo SelectLaunchTagByPrioritySelf() { }

	// RVA: 0x494D310 Offset: 0x494D310 VA: 0x494D310
	private uint GetLaunchTagDisplayPriorityByItemID(uint itemID) { }

	// RVA: 0x494DAD8 Offset: 0x494DAD8 VA: 0x494DAD8
	public void RequestLaunchTagServerProgress() { }

	// RVA: 0x494DDA4 Offset: 0x494DDA4 VA: 0x494DDA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x494EB54 Offset: 0x494EB54 VA: 0x494EB54
	private void <RequestTokenSourceSetting>b__302_0(HttpErrorCode errorCode, object obj) { }

	[CompilerGenerated]
	// RVA: 0x494F04C Offset: 0x494F04C VA: 0x494F04C
	private void <RequestLaunchTagServerProgress>b__333_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x494F2AC Offset: 0x494F2AC VA: 0x494F2AC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x494F2B4 Offset: 0x494F2B4 VA: 0x494F2B4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x494F2BC Offset: 0x494F2BC VA: 0x494F2BC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26242
{

	// Fields
	public static readonly UIModelInventory.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__119_0; // 0x8
	public static Comparison<LegendClothPrivilege> <>9__129_0; // 0x10
	public static Comparison<Item> <>9__163_0; // 0x18
	public static Comparison<Item> <>9__163_1; // 0x20
	public static Comparison<Item> <>9__163_2; // 0x28
	public static Converter<BundleShowData, uint> <>9__208_0; // 0x30
	public static Converter<BundleShowData, uint> <>9__225_0; // 0x38
	public static Predicate<Item> <>9__259_0; // 0x40
	public static Predicate<Item> <>9__260_0; // 0x48
	public static Predicate<Item> <>9__261_0; // 0x50
	public static Predicate<Item> <>9__262_0; // 0x58
	public static Predicate<Item> <>9__263_0; // 0x60
	public static Predicate<Item> <>9__264_0; // 0x68
	public static Predicate<Item> <>9__265_0; // 0x70
	public static Predicate<Item> <>9__266_0; // 0x78
	public static Predicate<Item> <>9__268_0; // 0x80
	public static Predicate<Item> <>9__269_0; // 0x88

	// Methods

	// RVA: 0x49645F8 Offset: 0x49645F8 VA: 0x49645F8
	private static void .cctor() { }

	// RVA: 0x496465C Offset: 0x496465C VA: 0x496465C
	public void .ctor() { }

	// RVA: 0x4964664 Offset: 0x4964664 VA: 0x4964664
	internal void <RequestWallet>b__119_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4964880 Offset: 0x4964880 VA: 0x4964880
	internal int <GetLegendClothPriviledgeList>b__129_0(LegendClothPrivilege x, LegendClothPrivilege y) { }

	// RVA: 0x49648C4 Offset: 0x49648C4 VA: 0x49648C4
	internal int <UpdateInventoryItems>b__163_0(Item a, Item b) { }

	// RVA: 0x49648F0 Offset: 0x49648F0 VA: 0x49648F0
	internal int <UpdateInventoryItems>b__163_1(Item a, Item b) { }

	// RVA: 0x4964940 Offset: 0x4964940 VA: 0x4964940
	internal int <UpdateInventoryItems>b__163_2(Item a, Item b) { }

	// RVA: 0x4964990 Offset: 0x4964990 VA: 0x4964990
	internal uint <GetCurOwnedUponOrangeItemNumShowInImageShare>b__208_0(BundleShowData i) { }

	// RVA: 0x49649A8 Offset: 0x49649A8 VA: 0x49649A8
	internal uint <BundleContainsItemAllOwned>b__225_0(BundleShowData item) { }

	// RVA: 0x49649C0 Offset: 0x49649C0 VA: 0x49649C0
	internal bool <GetValidCSRankNoDeductItem>b__259_0(Item t) { }

	// RVA: 0x4964AA4 Offset: 0x4964AA4 VA: 0x4964AA4
	internal bool <GetValidRankTimesRPCardItem>b__260_0(Item t) { }

	// RVA: 0x4964B88 Offset: 0x4964B88 VA: 0x4964B88
	internal bool <GetValidRankNoDeductCardItem>b__261_0(Item t) { }

	// RVA: 0x4964C6C Offset: 0x4964C6C VA: 0x4964C6C
	internal bool <GetValidBRDoubleBonusCardItem>b__262_0(Item t) { }

	// RVA: 0x4964D50 Offset: 0x4964D50 VA: 0x4964D50
	internal bool <GetValidBRDoubleBonusCardItemList>b__263_0(Item t) { }

	// RVA: 0x4964E34 Offset: 0x4964E34 VA: 0x4964E34
	internal bool <GetValidCSDoubleBonusCardItem>b__264_0(Item t) { }

	// RVA: 0x4964F18 Offset: 0x4964F18 VA: 0x4964F18
	internal bool <GetValidCSDoubleBonusCardItemList>b__265_0(Item t) { }

	// RVA: 0x4964FFC Offset: 0x4964FFC VA: 0x4964FFC
	internal bool <GetValidRankNoDeductCardItemList>b__266_0(Item t) { }

	// RVA: 0x49650E0 Offset: 0x49650E0 VA: 0x49650E0
	internal bool <GetValidRankTiemsRPCardItemList>b__268_0(Item t) { }

	// RVA: 0x49651C4 Offset: 0x49651C4 VA: 0x49651C4
	internal bool <GetValidCSRankNoDeductItemList>b__269_0(Item t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 26243
{

	// Fields
	public ulong currentTime; // 0x10

	// Methods

	// RVA: 0x49652A8 Offset: 0x49652A8 VA: 0x49652A8
	public void .ctor() { }

	// RVA: 0x49652B0 Offset: 0x49652B0 VA: 0x49652B0
	internal bool <RequestBackpack>b__0(Item item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 26244
{

	// Fields
	public UIModelInventory <>4__this; // 0x10
	public bool refreshAll; // 0x18

	// Methods

	// RVA: 0x49652E0 Offset: 0x49652E0 VA: 0x49652E0
	public void .ctor() { }

	// RVA: 0x49652E8 Offset: 0x49652E8 VA: 0x49652E8
	internal void <RequestLegendClothDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 26245
{

	// Fields
	public ulong currentTime; // 0x10
	public UIModelEvoPass modelEvoPass; // 0x18

	// Methods

	// RVA: 0x49653E8 Offset: 0x49653E8 VA: 0x49653E8
	public void .ctor() { }

	// RVA: 0x49653F0 Offset: 0x49653F0 VA: 0x49653F0
	internal bool <IsPrivilegeWeaponExpired>b__0(Item item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 26246
{

	// Fields
	public Item it; // 0x10

	// Methods

	// RVA: 0x4965488 Offset: 0x4965488 VA: 0x4965488
	public void .ctor() { }

	// RVA: 0x4965490 Offset: 0x4965490 VA: 0x4965490
	internal bool <UpdateBackpackAvatar>b__0(uint a) { }

	// RVA: 0x49654B4 Offset: 0x49654B4 VA: 0x49654B4
	internal bool <UpdateBackpackAvatar>b__1(uint a) { }

	// RVA: 0x49654D8 Offset: 0x49654D8 VA: 0x49654D8
	internal bool <UpdateBackpackAvatar>b__2(CSSharedAvatarData i) { }

	// RVA: 0x4965508 Offset: 0x4965508 VA: 0x4965508
	internal bool <UpdateBackpackAvatar>b__3(CSSharedAvatarData i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass168_0 // TypeDefIndex: 26247
{

	// Fields
	public Item it; // 0x10

	// Methods

	// RVA: 0x4965538 Offset: 0x4965538 VA: 0x4965538
	public void .ctor() { }

	// RVA: 0x4965540 Offset: 0x4965540 VA: 0x4965540
	internal bool <UpdateBackpackClothes>b__0(InventoryClothInfo i) { }

	// RVA: 0x4965570 Offset: 0x4965570 VA: 0x4965570
	internal bool <UpdateBackpackClothes>b__1(InventoryClothInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass169_0 // TypeDefIndex: 26248
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x49655A0 Offset: 0x49655A0 VA: 0x49655A0
	public void .ctor() { }

	// RVA: 0x49655A8 Offset: 0x49655A8 VA: 0x49655A8
	internal bool <UpdateItemToListByOperate>b__0(Item i) { }

	// RVA: 0x49655D8 Offset: 0x49655D8 VA: 0x49655D8
	internal bool <UpdateItemToListByOperate>b__1(Item i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass210_0 // TypeDefIndex: 26249
{

	// Fields
	public uint iid; // 0x10

	// Methods

	// RVA: 0x4965608 Offset: 0x4965608 VA: 0x4965608
	public void .ctor() { }

	// RVA: 0x4965610 Offset: 0x4965610 VA: 0x4965610
	internal bool <GetExpiredItemByID>b__0(PermanentValueItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_0 // TypeDefIndex: 26250
{

	// Fields
	public AvatarWardrobeData cloth; // 0x10

	// Methods

	// RVA: 0x4965634 Offset: 0x4965634 VA: 0x4965634
	public void .ctor() { }

	// RVA: 0x496563C Offset: 0x496563C VA: 0x496563C
	internal bool <UpdateClothNewOwnedState>b__0(InventoryClothInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass239_0 // TypeDefIndex: 26251
{

	// Fields
	public ItemChannelInfo channel; // 0x10

	// Methods

	// RVA: 0x496566C Offset: 0x496566C VA: 0x496566C
	public void .ctor() { }

	// RVA: 0x4965674 Offset: 0x4965674 VA: 0x4965674
	internal bool <GetTokenUseChannelInfos>b__0(ItemChannelInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass252_0 // TypeDefIndex: 26252
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x49656BC Offset: 0x49656BC VA: 0x49656BC
	public void .ctor() { }

	// RVA: 0x49656C4 Offset: 0x49656C4 VA: 0x49656C4
	internal bool <GetValidRankTimesRPCardData>b__0(RankCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass254_0 // TypeDefIndex: 26253
{

	// Fields
	public ulong curTime; // 0x10

	// Methods

	// RVA: 0x49656F4 Offset: 0x49656F4 VA: 0x49656F4
	public void .ctor() { }

	// RVA: 0x49656FC Offset: 0x49656FC VA: 0x49656FC
	internal bool <GetValidBRRankNoDropDivisionCardItemList>b__0(Item t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass258_0 // TypeDefIndex: 26254
{

	// Fields
	public ulong curTime; // 0x10

	// Methods

	// RVA: 0x49657A0 Offset: 0x49657A0 VA: 0x49657A0
	public void .ctor() { }

	// RVA: 0x49657A8 Offset: 0x49657A8 VA: 0x49657A8
	internal bool <GetValidCSRankNoDropDivisionCardItemList>b__0(Item t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 26255
{

	// Fields
	public UIModelInventory <>4__this; // 0x10
	public List<uint> sendItemlist; // 0x18

	// Methods

	// RVA: 0x496584C Offset: 0x496584C VA: 0x496584C
	public void .ctor() { }

	// RVA: 0x4965854 Offset: 0x4965854 VA: 0x4965854
	internal void <RequestListItemChannelinfo>b__0(HttpErrorCode errorCode, object obj) { }
}
