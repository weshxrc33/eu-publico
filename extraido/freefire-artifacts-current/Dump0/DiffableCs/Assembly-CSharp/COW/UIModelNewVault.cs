// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNewVault : UIBaseModel // TypeDefIndex: 26679
{

	// Fields
	public const uint PropID_GetNewVault_Success = 2;
	public const uint PropID_ShowItemChanged = 4;
	public const uint PropID_GetLovedItems_Success = 8;
	public const uint PropID_GetClothesSetLovedItems_Success = 16;
	public const int ESECONDTABENUMCOUNT = 33;
	public const int PLATFORM_HEADPIC_ID = 140118468;
	public const int DEFAULT_HEADPIC_ID = -135096613;
	public bool m_AutoEquipDefaultMusic; // 0x1C
	[CompilerGenerated]
	private uint <m_CurrentMusicDefaultId>k__BackingField; // 0x20
	private bool m_GetNewDefaultMusicVault; // 0x24
	private const string LastDefaultMusicIdKey = "LastDefaultMusicIdKey";
	private Dictionary<uint, FirstTabDesc> m_dicTabCfg; // 0x28
	private Dictionary<uint, SecondTabDesc> m_dicSecondTabCfg; // 0x30
	private Dictionary<uint, NewVaultDefaultID> m_dicNewVaultDefaultCfg; // 0x38
	private Dictionary<uint, ResourceID> m_dicSecondTabIconRes; // 0x40
	private Dictionary<int, uint> m_dicNewVaultDefaultItems; // 0x48
	private Dictionary<int, uint> m_dicDefaultClothes; // 0x50
	private HashSet<uint> m_setSeriesClothIds; // 0x58
	private HashSet<uint> m_hsForceHideFirstTab; // 0x60
	private HashSet<uint> m_hsForceHideSecondTab; // 0x68
	private Dictionary<uint, HashSet<uint>> m_LovedItemsServer; // 0x70
	private Dictionary<uint, HashSet<uint>> m_LovedItemsLocal; // 0x78
	private bool m_LovedItemsServerReady; // 0x80
	private bool m_LovedItemsLocalReady; // 0x81
	private bool m_ClothesSetLovedItemsServerReady; // 0x82
	private bool m_ClothesSetLovedItemsLocalReady; // 0x83
	private HashSet<uint> m_ClothesSetLovedItemsServer; // 0x88
	private HashSet<uint> m_ClothesSetLovedItemsLocal; // 0x90
	private List<uint> m_lovableSecondTabs; // 0x98
	private uint m_LoveLimit; // 0xA0
	private List<NewVaultItemDesc> m_NewVaultItemExtraInfo; // 0xA8
	private Dictionary<uint, NewVaultItemDesc> m_dicNewVaultItemExtraInfo; // 0xB0
	private Dictionary<uint, HashSet<uint>> m_dicShowItemInfos; // 0xB8
	private Dictionary<uint, HashSet<uint>> m_dicShowOnlyOwnedItemInfos; // 0xC0
	private Dictionary<uint, UIModelNewVault.NewVaultItemSortInfo> m_dicNewVaultItemSortInfo; // 0xC8
	private Dictionary<uint, UIModelNewVault.NewVaultClothSetSortInfo> m_dicNewVaultItemClothesSetSortInfo; // 0xD0
	private Dictionary<uint, bool> m_dicNewVaultClothesSetIsNewCacheInfo; // 0xD8
	private Dictionary<int, List<int>> m_dicShowTab; // 0xE0
	private List<int> m_sortShowFirstTab; // 0xE8
	private UIModelInventory m_Inventory; // 0xF0
	private bool m_bSortInfoIsDirty; // 0xF8
	public uint m_CurrentPlayLobbyId; // 0xFC
	private Nullable<bool> PlatformHeadPicNewGetPrefs; // 0x100
	private string[] m_Regions; // 0x108
	public bool m_SelectOpenMore; // 0x110
	public List<int> m_SelectMoreBoxs; // 0x118
	public static uint MAX_SELECT_TYPE; // 0x0
	private bool m_SelectMoreTypeInit; // 0x120
	public const uint MAX_SELECT_COUNT = 99;
	public bool m_IfContainsSelectMoreBox; // 0x121
	private NewPlayerGuideData m_EmoteGuide; // 0x128
	public List<TreasureBoxInfo> m_SelectBoxs; // 0x130
	private const string HideBackpackKey = "BagShowInLobby";
	private const string HideCSBackpackKey = "CSBagShowInLobby";
	private int m_HideCSBackpack; // 0x138
	private int m_HideBackpack; // 0x13C
	private Dictionary<uint, CSSharedItemData> m_CompareDataDict; // 0x140

	// Properties
	public uint m_CurrentMusicDefaultId { get; set; }
	public Dictionary<int, uint> dicNewVaultDefaultItems { get; }
	public bool HideBackpack { get; set; }
	public bool HideCSBackpack { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4B06C3C Offset: 0x4B06C3C VA: 0x4B06C3C
	private void set_m_CurrentMusicDefaultId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4B06C44 Offset: 0x4B06C44 VA: 0x4B06C44
	public uint get_m_CurrentMusicDefaultId() { }

	// RVA: 0x4B06C4C Offset: 0x4B06C4C VA: 0x4B06C4C
	public Dictionary<int, uint> get_dicNewVaultDefaultItems() { }

	// RVA: 0x4B06CAC Offset: 0x4B06CAC VA: 0x4B06CAC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4B06D0C Offset: 0x4B06D0C VA: 0x4B06D0C
	public bool get_HideBackpack() { }

	// RVA: 0x4B06ED8 Offset: 0x4B06ED8 VA: 0x4B06ED8
	public void set_HideBackpack(bool value) { }

	// RVA: 0x4B07040 Offset: 0x4B07040 VA: 0x4B07040
	public bool get_HideCSBackpack() { }

	// RVA: 0x4B072C4 Offset: 0x4B072C4 VA: 0x4B072C4
	public void set_HideCSBackpack(bool value) { }

	// RVA: 0x4B0742C Offset: 0x4B0742C VA: 0x4B0742C
	private void SetSortInfo(uint id, Nullable<bool> isOwned, Nullable<bool> isEquipped, Nullable<bool> isNewGet, Nullable<bool> isCanEquip, Nullable<bool> isTimeLimit, Nullable<bool> isLoved) { }

	// RVA: 0x4B07690 Offset: 0x4B07690 VA: 0x4B07690
	private void SetClothesSetSortInfo(uint id, Nullable<bool> isLoved) { }

	// RVA: 0x4B077F8 Offset: 0x4B077F8 VA: 0x4B077F8
	private int NormalSort(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B07B14 Offset: 0x4B07B14 VA: 0x4B07B14
	private int FinalShotSort(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B07D6C Offset: 0x4B07D6C VA: 0x4B07D6C
	private int NormalSortWithMultiSelect(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B07FE4 Offset: 0x4B07FE4 VA: 0x4B07FE4
	private int NormalSortWithMultiSelectByRare(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B0820C Offset: 0x4B0820C VA: 0x4B0820C
	private int OwnClothesSetSort(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B084A4 Offset: 0x4B084A4 VA: 0x4B084A4
	public uint GetMultiSelectEquipFirstItemIDInVault(uint subCollection, uint uniqueID, UIModelNewVault.eFirstTab eFirstTab, UIModelNewVault.eSecondTab eSecondTab) { }

	// RVA: 0x4B08760 Offset: 0x4B08760 VA: 0x4B08760
	private int SelectMoreBoxSort(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B08984 Offset: 0x4B08984 VA: 0x4B08984
	private int SelectMoreSort(UIModelNewVault.NewVaultItemSortInfo CurSortInfo, UIModelNewVault.NewVaultItemSortInfo NextSortInfo, bool OptionalBundleX, bool OptionalBundleY) { }

	// RVA: 0x4B08C18 Offset: 0x4B08C18 VA: 0x4B08C18
	private int SkillEffectSort(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B08E20 Offset: 0x4B08E20 VA: 0x4B08E20
	private int SkillEffectSortWithMultiSelect(uint curItemID, uint nextItemID) { }

	// RVA: 0x4B09048 Offset: 0x4B09048 VA: 0x4B09048
	public bool IsOwned(int id) { }

	// RVA: 0x4B090D8 Offset: 0x4B090D8 VA: 0x4B090D8
	public bool IsDefault(int id) { }

	// RVA: 0x4B09160 Offset: 0x4B09160 VA: 0x4B09160
	public bool IsEquiped(int id, UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x4B092AC Offset: 0x4B092AC VA: 0x4B092AC
	public bool IsNewGet(int id) { }

	// RVA: 0x4B0933C Offset: 0x4B0933C VA: 0x4B0933C
	public bool IsClothesSetNewGet(uint setID) { }

	// RVA: 0x4B093CC Offset: 0x4B093CC VA: 0x4B093CC
	public bool IsClothesSetEquiped(uint setID) { }

	// RVA: 0x4B0945C Offset: 0x4B0945C VA: 0x4B0945C
	public bool IsMultiSelect(int id) { }

	// RVA: 0x4B07A50 Offset: 0x4B07A50 VA: 0x4B07A50
	public UIModelNewVault.NewVaultItemSortInfo GetSortInfo(uint id) { }

	// RVA: 0x4B083D8 Offset: 0x4B083D8 VA: 0x4B083D8
	public UIModelNewVault.NewVaultClothSetSortInfo GetSortInfoForClothesSet(uint id) { }

	// RVA: 0x4B094E0 Offset: 0x4B094E0 VA: 0x4B094E0
	public NewVaultItemDesc GetItemExtraInfoById(uint id) { }

	// RVA: 0x4B095A4 Offset: 0x4B095A4 VA: 0x4B095A4
	public bool CheckItemShowByItemIDAndSecondId(int secondTabID, int itemID) { }

	// RVA: 0x4B09760 Offset: 0x4B09760 VA: 0x4B09760
	public bool CheckSecondTabShowBySecondTabID(int secondTabID) { }

	// RVA: 0x4B0982C Offset: 0x4B0982C VA: 0x4B0982C
	public bool CheckFirstTabShowByTabID(int firstTabId) { }

	// RVA: 0x4B099F0 Offset: 0x4B099F0 VA: 0x4B099F0
	public List<int> GetShowFirstTab() { }

	// RVA: 0x4B09C1C Offset: 0x4B09C1C VA: 0x4B09C1C
	public List<uint> GetSortedShowItemIdsBySecondTabID(UIModelNewVault.eSecondTab tab, bool box_spcial_sort = false, bool sort = true, UIModelNewVault.eFirstTab eFirstTab = 0, bool isMultiSelectToggleOpen = false) { }

	// RVA: 0x4B0A0C4 Offset: 0x4B0A0C4 VA: 0x4B0A0C4
	public bool UnOptionalBundleLeft(UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x4B0A3AC Offset: 0x4B0A3AC VA: 0x4B0A3AC Slot: 4
	public override void Init() { }

	// RVA: 0x4B0AD68 Offset: 0x4B0AD68 VA: 0x4B0AD68
	public void InitAfterLogin() { }

	// RVA: 0x4B0A478 Offset: 0x4B0A478 VA: 0x4B0A478
	private void RefreshSeriesConfig() { }

	// RVA: 0x4B0AEF8 Offset: 0x4B0AEF8 VA: 0x4B0AEF8
	private bool IsHiddenSeriesItem(uint id) { }

	// RVA: 0x4B0AFA8 Offset: 0x4B0AFA8 VA: 0x4B0AFA8
	public bool IsNewVaultDefault(int id) { }

	// RVA: 0x4B0B098 Offset: 0x4B0B098 VA: 0x4B0B098
	public int NewVaultDefaultID2RealItemID(int id) { }

	// RVA: 0x4B0B108 Offset: 0x4B0B108 VA: 0x4B0B108
	private uint GetCurEquipCloth(UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x4B0B29C Offset: 0x4B0B29C VA: 0x4B0B29C
	private uint GetCurEquipVehicle(UIModelNewVault.eNewVault_VehicleType vehicleType) { }

	// RVA: 0x4B0B3B4 Offset: 0x4B0B3B4 VA: 0x4B0B3B4
	public uint GetCurEquipItemID(int tabID) { }

	// RVA: 0x4B0C0B4 Offset: 0x4B0C0B4 VA: 0x4B0C0B4
	public void OnBackpackChanged(List<Item> items, bool isTcpNotify) { }

	// RVA: 0x4B0D474 Offset: 0x4B0D474 VA: 0x4B0D474
	private void OnDescChanged() { }

	// RVA: 0x4B0D568 Offset: 0x4B0D568 VA: 0x4B0D568
	private bool IsForceHideByNewVaultCfg(uint id) { }

	// RVA: 0x4B0D638 Offset: 0x4B0D638 VA: 0x4B0D638
	private bool IsShowableDebrisInNewVault(uint id) { }

	[IDTag(1)]
	// RVA: 0x4B0D7A4 Offset: 0x4B0D7A4 VA: 0x4B0D7A4
	public UIModelNewVault.eSecondTab GetSecondTabByItemID(uint id) { }

	// RVA: 0x4B0D894 Offset: 0x4B0D894 VA: 0x4B0D894
	public bool TryGetRankCallsignSecondTab(uint id, out UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x4B0DECC Offset: 0x4B0DECC VA: 0x4B0DECC
	public void RefreshRankCallsignItems() { }

	// RVA: 0x4B0E068 Offset: 0x4B0E068 VA: 0x4B0E068
	public int SecondTabID2FirstTabID(int secondTabID) { }

	[IDTag(0)]
	// RVA: 0x4B0D998 Offset: 0x4B0D998 VA: 0x4B0D998
	public UIModelNewVault.eSecondTab GetSecondTabByItemID(CSSharedItemData itemData) { }

	// RVA: 0x4B0E15C Offset: 0x4B0E15C VA: 0x4B0E15C
	public CSSharedItemDataManager.CollectionSubType GetCollectionSubTypeBySecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B0E308 Offset: 0x4B0E308 VA: 0x4B0E308
	private CollectionSkillDataManager.CollectionSkills GetCollectionSkillTypeBySecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B0BFC8 Offset: 0x4B0BFC8 VA: 0x4B0BFC8
	public uint GetCollectionMultiSelectUniqueID(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B0E398 Offset: 0x4B0E398 VA: 0x4B0E398
	public string GetFirstTabName(uint tabID) { }

	// RVA: 0x4B0E49C Offset: 0x4B0E49C VA: 0x4B0E49C
	public bool IsCanEquipBySecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B086A4 Offset: 0x4B086A4 VA: 0x4B086A4
	public uint GetDefaultItemIDByNewVaultSecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B0E538 Offset: 0x4B0E538 VA: 0x4B0E538
	public uint GetDefaultClothesIDByNewVaultSecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B0E5FC Offset: 0x4B0E5FC VA: 0x4B0E5FC
	public void ProcessServerTabData(List<FirstTabDesc> firstTabList, List<SecondTabDesc> secondTabList) { }

	// RVA: 0x4B0ECD0 Offset: 0x4B0ECD0 VA: 0x4B0ECD0
	private void ProcessIOSReviewHideTabs() { }

	// RVA: 0x4B0EEE4 Offset: 0x4B0EEE4 VA: 0x4B0EEE4
	private void InitDefaultItemCfg() { }

	// RVA: 0x4B0ADE0 Offset: 0x4B0ADE0 VA: 0x4B0ADE0
	private void InitTabCfg() { }

	// RVA: 0x4B098F8 Offset: 0x4B098F8 VA: 0x4B098F8
	private bool CheckForceHideFirstTabByTabID(uint tabID) { }

	// RVA: 0x4B096C0 Offset: 0x4B096C0 VA: 0x4B096C0
	public bool CheckForceHideSecondTabByTabID(uint tabID) { }

	// RVA: 0x4B0F208 Offset: 0x4B0F208 VA: 0x4B0F208
	public void ProcessNewVaultDefaultMusicCfg(SkinTimelineDesc data) { }

	// RVA: 0x4B0F65C Offset: 0x4B0F65C VA: 0x4B0F65C
	public void UpdateLobbyMusic(bool isIPMusic, bool changeDataOnly = false) { }

	// RVA: 0x4B0FC48 Offset: 0x4B0FC48 VA: 0x4B0FC48
	public void UpdateLobbyBGMAfterGetMusicSlotData() { }

	// RVA: 0x4B0FD84 Offset: 0x4B0FD84 VA: 0x4B0FD84
	private bool IsCheckSendAutoEquipDefault() { }

	// RVA: 0x4B0FE6C Offset: 0x4B0FE6C VA: 0x4B0FE6C
	private void RequesetEquipDefaultMusic() { }

	// RVA: 0x4B0FF5C Offset: 0x4B0FF5C VA: 0x4B0FF5C
	public void SetAutoEquipMusic(bool value) { }

	// RVA: 0x4B0CD8C Offset: 0x4B0CD8C VA: 0x4B0CD8C
	private void RefreshShowTabList() { }

	// RVA: 0x4B10028 Offset: 0x4B10028 VA: 0x4B10028
	private int SecondTabPriorityCompare(int cur, int next) { }

	// RVA: 0x4B10198 Offset: 0x4B10198 VA: 0x4B10198
	public Dictionary<int, List<int>> GetmShowTab() { }

	// RVA: 0x4B101F8 Offset: 0x4B101F8 VA: 0x4B101F8
	public void UpdateShowItemSpecial(Item item, EUpdateItemOperate operate) { }

	// RVA: 0x4B0C144 Offset: 0x4B0C144 VA: 0x4B0C144
	private void UpdateShowItemInventoryAndCfg(List<Item> items, bool isTcpNotify = false) { }

	// RVA: 0x4B0DF2C Offset: 0x4B0DF2C VA: 0x4B0DF2C
	private void AddRankCallsignItemsToVault() { }

	// RVA: 0x4B11414 Offset: 0x4B11414 VA: 0x4B11414
	private void AddRankCallsignItemIdsToVault(List<uint> ids, UIModelNewVault.eSecondTab tab) { }

	// RVA: 0x4B10C9C Offset: 0x4B10C9C VA: 0x4B10C9C
	private void SetAllClothesSetItemInfos() { }

	// RVA: 0x4B116F8 Offset: 0x4B116F8 VA: 0x4B116F8
	private void SetOwnedClothesSetItemInfos(List<uint> ownedClothesSetIds) { }

	// RVA: 0x4B11828 Offset: 0x4B11828 VA: 0x4B11828
	private void RefreshOwnedClothesSetSortInfos(HashSet<uint> clothesSetHashSet) { }

	// RVA: 0x4B10D54 Offset: 0x4B10D54 VA: 0x4B10D54
	private void SetNotifyClothesSetItemInfos(List<Item> items) { }

	// RVA: 0x4B106C4 Offset: 0x4B106C4 VA: 0x4B106C4
	private void SetClothesBundleItemInfos() { }

	// RVA: 0x4B1037C Offset: 0x4B1037C VA: 0x4B1037C
	private void UpdateDictByOperate(Dictionary<uint, HashSet<uint>> dict, uint id, uint tab, bool isTcpNotify, EUpdateItemOperate operate, bool needCheckForceDisplay) { }

	// RVA: 0x4B105F4 Offset: 0x4B105F4 VA: 0x4B105F4
	private bool IsOwnedShowByNewVaultCfg(uint id) { }

	// RVA: 0x4B11AC0 Offset: 0x4B11AC0 VA: 0x4B11AC0
	public void RefreshAllSortInfo() { }

	// RVA: 0x4B120B0 Offset: 0x4B120B0 VA: 0x4B120B0
	public void RefreshSortInfoBySecondTab(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x4B11D28 Offset: 0x4B11D28 VA: 0x4B11D28
	public void RefreshSortInfoForClothesSetBySecondTab(bool isOnlyRefreshEquiped = false) { }

	// RVA: 0x4B123D8 Offset: 0x4B123D8 VA: 0x4B123D8
	public int GetTabPriority(uint tabID) { }

	// RVA: 0x4B100D0 Offset: 0x4B100D0 VA: 0x4B100D0
	public int GetSecondTabPriority(uint tabID) { }

	// RVA: 0x4B124A0 Offset: 0x4B124A0 VA: 0x4B124A0
	public List<int> GetSecondTabsIDByFirstTabID(int firstTabID) { }

	// RVA: 0x4B12564 Offset: 0x4B12564 VA: 0x4B12564
	public ResourceID GetSecondTabDefaultIconID(uint SecondTabID) { }

	// RVA: 0x4B12858 Offset: 0x4B12858 VA: 0x4B12858
	public int GetSecondTabCount(uint secondTabId) { }

	// RVA: 0x4B12BEC Offset: 0x4B12BEC VA: 0x4B12BEC
	public int GetSecondTabCountModifier(uint secondTabId) { }

	// RVA: 0x4B12CBC Offset: 0x4B12CBC VA: 0x4B12CBC
	public int GetSecondTabIsNeedFilter(uint secondTabId) { }

	// RVA: 0x4B12D8C Offset: 0x4B12D8C VA: 0x4B12D8C
	public bool IsShowTipByFirstTabID(uint firstTabID) { }

	// RVA: 0x4B12F3C Offset: 0x4B12F3C VA: 0x4B12F3C
	public bool IsShowTipBySecondtTabID(uint secondTabID) { }

	// RVA: 0x4B134C4 Offset: 0x4B134C4 VA: 0x4B134C4
	public void UpdateNewGetByInventory(uint id) { }

	// RVA: 0x4B13600 Offset: 0x4B13600 VA: 0x4B13600
	public void CloseTipBySecondTab(int secondTabID) { }

	// RVA: 0x4B137F0 Offset: 0x4B137F0 VA: 0x4B137F0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4B13A18 Offset: 0x4B13A18 VA: 0x4B13A18
	public void RequestAllNewVault(LoadingType loadingType = 0, bool sendImmediately = false) { }

	// RVA: 0x4B13C74 Offset: 0x4B13C74 VA: 0x4B13C74
	public void RequestLovedItemsFromServer(LoadingType loadingType = 0, bool sendImmediately = false) { }

	// RVA: 0x4B14670 Offset: 0x4B14670 VA: 0x4B14670
	public void UploadLovedItemsToServer() { }

	// RVA: 0x4B14D84 Offset: 0x4B14D84 VA: 0x4B14D84
	public void RequestClothesSetLovedItemsFromServer(LoadingType loadingType = 0, bool sendImmediately = false) { }

	// RVA: 0x4B15298 Offset: 0x4B15298 VA: 0x4B15298
	public void UploadClothesSetLovedItemsToServer() { }

	// RVA: 0x4B156C8 Offset: 0x4B156C8 VA: 0x4B156C8
	public void RequestUpdateExternalIconShowType(EAccount.ExternalIconShowType externalIconShowType) { }

	// RVA: 0x4B158EC Offset: 0x4B158EC VA: 0x4B158EC
	public void GetTreasureBoxMaxNum(bool sendImmediately = false) { }

	// RVA: 0x4B15ADC Offset: 0x4B15ADC VA: 0x4B15ADC
	public void OnClothesChanged() { }

	// RVA: 0x4B15BF4 Offset: 0x4B15BF4 VA: 0x4B15BF4
	private List<uint> FilterLovedItems(uint secondTab) { }

	// RVA: 0x4B13F38 Offset: 0x4B13F38 VA: 0x4B13F38
	private void ResetLovedDictionary(Dictionary<uint, HashSet<uint>> dict) { }

	// RVA: 0x4B160E4 Offset: 0x4B160E4 VA: 0x4B160E4
	private void InitLovableSecondTabs() { }

	// RVA: 0x4B165B8 Offset: 0x4B165B8 VA: 0x4B165B8
	public int TabStarItemInfoComparison(TabStarItemInfo x, TabStarItemInfo y) { }

	// RVA: 0x4B141FC Offset: 0x4B141FC VA: 0x4B141FC
	private void SyncLovedItems() { }

	// RVA: 0x4B15060 Offset: 0x4B15060 VA: 0x4B15060
	private void SyncClothesSetLovedItems() { }

	// RVA: 0x4B16670 Offset: 0x4B16670 VA: 0x4B16670
	public bool IsLovedItem(uint id) { }

	// RVA: 0x4B16790 Offset: 0x4B16790 VA: 0x4B16790
	public bool IsLovedClothesSet(uint id) { }

	// RVA: 0x4B16850 Offset: 0x4B16850 VA: 0x4B16850
	public bool SetItemLovedStatues(uint id, bool newStatus, out List<uint> filteredIDs) { }

	// RVA: 0x4B16B54 Offset: 0x4B16B54 VA: 0x4B16B54
	public bool SetClothesSetLovedStatues(uint id, bool newStatus) { }

	// RVA: 0x4B16CE8 Offset: 0x4B16CE8 VA: 0x4B16CE8
	public List<uint> GetAllLovedItems(bool fromLocal = true) { }

	// RVA: 0x4B17100 Offset: 0x4B17100 VA: 0x4B17100
	public List<uint> GetAllClothesSetLovedItems(bool fromLocal = true) { }

	// RVA: 0x4B0A308 Offset: 0x4B0A308 VA: 0x4B0A308
	public bool ShowPlatformHeadPicSwitch() { }

	// RVA: 0x4B17228 Offset: 0x4B17228 VA: 0x4B17228
	public bool CanUsePlatformPortrait() { }

	// RVA: 0x4B17334 Offset: 0x4B17334 VA: 0x4B17334
	private bool CanUseUSPlatformPortrait() { }

	// RVA: 0x4B17280 Offset: 0x4B17280 VA: 0x4B17280
	public bool IsPlatformHeadPicRegionSwitchOpen() { }

	// RVA: 0x4B13174 Offset: 0x4B13174 VA: 0x4B13174
	public bool GetPlatformHeadPicNewGetPrefs() { }

	// RVA: 0x4B173E4 Offset: 0x4B173E4 VA: 0x4B173E4
	public void SetPlatformHeadPicNewGetPrefs() { }

	// RVA: 0x4B17560 Offset: 0x4B17560 VA: 0x4B17560
	public bool CheckExternalIconCheckboxBtnCanShow() { }

	// RVA: 0x4B176FC Offset: 0x4B176FC VA: 0x4B176FC
	public void SetSelectMoreBox(int itemId) { }

	// RVA: 0x4B17910 Offset: 0x4B17910 VA: 0x4B17910
	public UIModelNewVault.eSecondTab GetSecondTabNyCollectionSubType(uint collectionSubType) { }

	// RVA: 0x4B1799C Offset: 0x4B1799C VA: 0x4B1799C
	public bool ClothesSetIsEquipBySetIDAndLinkSetIDList(uint SetID, List<uint> LinkSetIDList) { }

	// RVA: 0x4B17DB4 Offset: 0x4B17DB4 VA: 0x4B17DB4
	public uint GetEquipedSetIdByLikeItemID(uint likeItemID) { }

	// RVA: 0x4B17B8C Offset: 0x4B17B8C VA: 0x4B17B8C
	public bool ClothesSetIsEquipBySetID(uint SetID) { }

	// RVA: 0x4B17FD4 Offset: 0x4B17FD4 VA: 0x4B17FD4
	private bool ClothesSetIsNewGetBySetID(uint SetID) { }

	// RVA: 0x4B182C0 Offset: 0x4B182C0 VA: 0x4B182C0
	public void RefreshClothesSetIsEquiped(uint setID) { }

	// RVA: 0x4B0BDEC Offset: 0x4B0BDEC VA: 0x4B0BDEC
	public uint GetCurrentEquipedClothesLikeItemID() { }

	// RVA: 0x4B1330C Offset: 0x4B1330C VA: 0x4B1330C
	private bool CheckIsClothesSetNewGet() { }

	// RVA: 0x4B18618 Offset: 0x4B18618 VA: 0x4B18618
	public void ClearClothesSetIsNewGetCache() { }

	// RVA: 0x4B18B3C Offset: 0x4B18B3C VA: 0x4B18B3C
	public void RemoveClothesSetIsNewGetCache(uint setID) { }

	// RVA: 0x4B18CCC Offset: 0x4B18CCC VA: 0x4B18CCC
	public bool CheckIsClothesSexValid(uint ItemID) { }

	// RVA: 0x4B18DF4 Offset: 0x4B18DF4 VA: 0x4B18DF4
	public bool CheckEquipedGuideEmote() { }

	// RVA: 0x4B18F60 Offset: 0x4B18F60 VA: 0x4B18F60
	public void .ctor() { }

	// RVA: 0x4B19578 Offset: 0x4B19578 VA: 0x4B19578
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4B195C8 Offset: 0x4B195C8 VA: 0x4B195C8
	private int <RefreshShowTabList>b__141_0(int cur, int next) { }

	[CompilerGenerated]
	// RVA: 0x4B19614 Offset: 0x4B19614 VA: 0x4B19614
	private void <RequestAllNewVault>b__170_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x4B19804 Offset: 0x4B19804 VA: 0x4B19804
	private void <RequestLovedItemsFromServer>b__171_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x4B19C04 Offset: 0x4B19C04 VA: 0x4B19C04
	private void <RequestClothesSetLovedItemsFromServer>b__173_0(HttpErrorCode err, object res) { }

	[CompilerGenerated]
	// RVA: 0x4B19D50 Offset: 0x4B19D50 VA: 0x4B19D50
	private void <GetTreasureBoxMaxNum>b__176_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4B19E20 Offset: 0x4B19E20 VA: 0x4B19E20
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4B19E28 Offset: 0x4B19E28 VA: 0x4B19E28
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eNewVault_VehicleType // TypeDefIndex: 26670
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewVault.eNewVault_VehicleType PickupVehicle = 112;
	public const UIModelNewVault.eNewVault_VehicleType JeepVehicle = 113;
	public const UIModelNewVault.eNewVault_VehicleType TukTukVehicle = 114;
	public const UIModelNewVault.eNewVault_VehicleType AmphibiousVehicle = 115;
	public const UIModelNewVault.eNewVault_VehicleType MonsterVehicle = 116;
	public const UIModelNewVault.eNewVault_VehicleType MotorVehicle = 117;
	public const UIModelNewVault.eNewVault_VehicleType SportVehicle = 118;
	public const UIModelNewVault.eNewVault_VehicleType HorseVehicle = 302;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eFirstTab // TypeDefIndex: 26671
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewVault.eFirstTab None = 0;
	public const UIModelNewVault.eFirstTab Fashion = 1;
	public const UIModelNewVault.eFirstTab Accessory = 2;
	public const UIModelNewVault.eFirstTab Vehicle = 3;
	public const UIModelNewVault.eFirstTab CallSign = 4;
	public const UIModelNewVault.eFirstTab Emote = 5;
	public const UIModelNewVault.eFirstTab Others = 7;
	public const UIModelNewVault.eFirstTab Posture = 8;
	public const UIModelNewVault.eFirstTab SkillEffect = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eSecondTab // TypeDefIndex: 26672
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewVault.eSecondTab None = 0;
	public const UIModelNewVault.eSecondTab Chest = 10203;
	public const UIModelNewVault.eSecondTab Legs = 10204;
	public const UIModelNewVault.eSecondTab Feet = 10205;
	public const UIModelNewVault.eSecondTab Face = 10208;
	public const UIModelNewVault.eSecondTab Hair = 10211;
	public const UIModelNewVault.eSecondTab Set = 10212;
	public const UIModelNewVault.eSecondTab HeadAdditive = 10214;
	public const UIModelNewVault.eSecondTab ClothesBundle = 10007;
	public const UIModelNewVault.eSecondTab OwnClothesSet = 10001;
	public const UIModelNewVault.eSecondTab LootBox = 20903;
	public const UIModelNewVault.eSecondTab BackPack = 20904;
	public const UIModelNewVault.eSecondTab Parachute = 20905;
	public const UIModelNewVault.eSecondTab Skyboard = 20906;
	public const UIModelNewVault.eSecondTab Flight = 20911;
	public const UIModelNewVault.eSecondTab PickupVehicle = 30112;
	public const UIModelNewVault.eSecondTab JeepVehicle = 30113;
	public const UIModelNewVault.eSecondTab TukTukVehicle = 30114;
	public const UIModelNewVault.eSecondTab AmphibiousVehicle = 30115;
	public const UIModelNewVault.eSecondTab MonsterVehicle = 30116;
	public const UIModelNewVault.eSecondTab MotorVehicle = 30117;
	public const UIModelNewVault.eSecondTab SportVehicle = 30118;
	public const UIModelNewVault.eSecondTab HorseVehicle = 30302;
	public const UIModelNewVault.eSecondTab Banner = 40901;
	public const UIModelNewVault.eSecondTab HeadPic = 40902;
	public const UIModelNewVault.eSecondTab Pin = 40910;
	public const UIModelNewVault.eSecondTab LoadingCard = 40925;
	public const UIModelNewVault.eSecondTab Emote = 50909;
	public const UIModelNewVault.eSecondTab GroupAnim = 50912;
	public const UIModelNewVault.eSecondTab Music = 60913;
	public const UIModelNewVault.eSecondTab Transformer = 50914;
	public const UIModelNewVault.eSecondTab SuperEmote = 50924;
	public const UIModelNewVault.eSecondTab FinalShot = 50934;
	public const UIModelNewVault.eSecondTab Mortgage = 70000;
	public const UIModelNewVault.eSecondTab TreasureBox = 70004;
	public const UIModelNewVault.eSecondTab Bundle = 70007;
	public const UIModelNewVault.eSecondTab Debris = 70008;
	public const UIModelNewVault.eSecondTab BonusCard = 70011;
	public const UIModelNewVault.eSecondTab ActionJump = 80917;
	public const UIModelNewVault.eSecondTab ActionUseMedkit = 80918;
	public const UIModelNewVault.eSecondTab ActionCrossWindow = 80919;
	public const UIModelNewVault.eSecondTab ActionFallingHigh = 80920;
	public const UIModelNewVault.eSecondTab ActionRescue = 80931;
	public const UIModelNewVault.eSecondTab SkillEffectTasuya = 80921;
	public const UIModelNewVault.eSecondTab SkillEffectHomer = 80922;
	public const UIModelNewVault.eSecondTab SkillEffectWukong = 80923;
	public const UIModelNewVault.eSecondTab SkillEffectAlok = 80924;
	public const UIModelNewVault.eSecondTab SkillEffectSonia = 80925;
	public const UIModelNewVault.eSecondTab SkillEffectOrion = 80926;
	public const UIModelNewVault.eSecondTab SkillEffectSkyler = 80927;
	public const UIModelNewVault.eSecondTab FinishMove = 80928;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eNewVaultTag // TypeDefIndex: 26673
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewVault.eNewVaultTag None = 0;
	public const UIModelNewVault.eNewVaultTag Discount = 1;
	public const UIModelNewVault.eNewVaultTag BestSell = 2;
	public const UIModelNewVault.eNewVaultTag Latest = 3;
	public const UIModelNewVault.eNewVaultTag CountLimit = 4;
	public const UIModelNewVault.eNewVaultTag TimeLimit = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum eNewVaultGoPosType // TypeDefIndex: 26674
{

	// Fields
	public int value__; // 0x0
	public const UIModelNewVault.eNewVaultGoPosType Normal = 0;
	public const UIModelNewVault.eNewVaultGoPosType NotHave = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewVaultItemSortInfo // TypeDefIndex: 26675
{

	// Fields
	public uint ID; // 0x10
	public bool IsOwned; // 0x14
	public bool IsEquiped; // 0x15
	public bool IsNewGet; // 0x16
	public bool IsLoved; // 0x17
	public bool IsCanEquip; // 0x18
	public int Quality; // 0x1C
	public bool IsTimeLimit; // 0x20
	public bool IsDefault; // 0x21
	public uint SortID; // 0x24

	// Properties
	public bool IsMultiSelect { get; }

	// Methods

	// RVA: 0x4B804B0 Offset: 0x4B804B0 VA: 0x4B804B0
	public bool get_IsMultiSelect() { }

	// RVA: 0x4B8063C Offset: 0x4B8063C VA: 0x4B8063C
	public UIModelNewVault.NewVaultItemSortInfo Clone() { }

	// RVA: 0x4B8074C Offset: 0x4B8074C VA: 0x4B8074C
	public void .ctor() { }

	// RVA: 0x4B8071C Offset: 0x4B8071C VA: 0x4B8071C
	public void .ctor(uint id) { }

	// RVA: 0x4B80754 Offset: 0x4B80754 VA: 0x4B80754
	public void RefreshInfo() { }

	// RVA: 0x4B80A60 Offset: 0x4B80A60 VA: 0x4B80A60
	public void RefreshIsLoved() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewVaultClothSetSortInfo // TypeDefIndex: 26676
{

	// Fields
	public uint SetID; // 0x10
	public List<uint> LinkSetIDList; // 0x18
	public uint LikeItemID; // 0x20
	public bool IsEquiped; // 0x24
	public bool IsNewGet; // 0x25
	public bool IsLoved; // 0x26
	public bool IsCanEquip; // 0x27
	public int Quality; // 0x28
	public uint SortID; // 0x2C

	// Methods

	// RVA: 0x4B80B20 Offset: 0x4B80B20 VA: 0x4B80B20
	public UIModelNewVault.NewVaultClothSetSortInfo Clone() { }

	// RVA: 0x4B80BE0 Offset: 0x4B80BE0 VA: 0x4B80BE0
	public void .ctor(uint setID) { }

	// RVA: 0x4B80CE4 Offset: 0x4B80CE4 VA: 0x4B80CE4
	public void RefreshInfo() { }

	// RVA: 0x4B80E6C Offset: 0x4B80E6C VA: 0x4B80E6C
	public void RefreshIsLoved() { }

	// RVA: 0x4B80F2C Offset: 0x4B80F2C VA: 0x4B80F2C
	public void RefreshEquiped() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26677
{

	// Fields
	public static readonly UIModelNewVault.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__172_0; // 0x8
	public static Action<HttpErrorCode, object> <>9__174_0; // 0x10

	// Methods

	// RVA: 0x4B80FE8 Offset: 0x4B80FE8 VA: 0x4B80FE8
	private static void .cctor() { }

	// RVA: 0x4B8104C Offset: 0x4B8104C VA: 0x4B8104C
	public void .ctor() { }

	// RVA: 0x4B81054 Offset: 0x4B81054 VA: 0x4B81054
	internal void <UploadLovedItemsToServer>b__172_0(HttpErrorCode err, object res) { }

	// RVA: 0x4B81058 Offset: 0x4B81058 VA: 0x4B81058
	internal void <UploadClothesSetLovedItemsToServer>b__174_0(HttpErrorCode err, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass175_0 // TypeDefIndex: 26678
{

	// Fields
	public EAccount.ExternalIconShowType externalIconShowType; // 0x10

	// Methods

	// RVA: 0x4B8105C Offset: 0x4B8105C VA: 0x4B8105C
	public void .ctor() { }

	// RVA: 0x4B81064 Offset: 0x4B81064 VA: 0x4B81064
	internal void <RequestUpdateExternalIconShowType>b__0(HttpErrorCode errorCode, object res) { }
}
