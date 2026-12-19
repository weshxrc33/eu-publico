// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCollection : UIBaseModel // TypeDefIndex: 25706
{

	// Fields
	private BaseProfileInfo m_MyProfileInfo; // 0x20
	public const uint PropID_CollectionRetOK = 2;
	public const uint PropID_CollectionEquip = 4;
	public const uint PropID_BannerEquipOK = 8;
	public const uint PropID_HeadPicEquipOK = 16;
	public const uint PropID_ProfileDataUpdate = 32;
	public const uint PropID_NewCollection = 64;
	public const uint PropID_LootBoxEquipOK = 128;
	public const uint PropID_BackPackEquipOK = 256;
	public const uint PropID_CollectionHideDataOK = 512;
	public const uint PropID_EmoteEquipOk = 1024;
	public const uint PropID_ShowEquipOK = 2048;
	public const uint PropID_PinEquipOK = 4096;
	public const uint PropID_ExternalIconUpdate = 8192;
	public const uint PropID_TitleEquipOK = 16384;
	public const uint PropID_EmoteEquipError = 32768;
	public const uint PropID_CustomSkinEquipSuccess = 65536;
	public const uint PropID_CustomSkinEquipFail = 131072;
	public const uint propID_FinalShotEquipOK = 262144;
	public const uint propID_ShowFastEquipOK = 524288;
	public const uint PropID_AvatarFrameEquipOK = 1048576;
	public const uint PropID_SocialLobbyLoginBagShowReady = 2097152;
	private List<BannerBaseInfo> m_SortedListBannerInfo; // 0x28
	private List<HeadPicBaseInfo> m_SortedListHeadPicInfo; // 0x30
	private List<TitleInfo> m_SortedListTitleInfo; // 0x38
	private List<AvatarFrameBaseInfo> m_SortedListAvatarFrameInfo; // 0x40
	public Dictionary<uint, Item> PrivilegeCacheReplaceWeapon; // 0x48
	private Dictionary<uint, List<WeaponSkinBaseInfo>> m_SortedListWeaponInfo; // 0x50
	private Dictionary<uint, List<WeaponSkinBaseInfo>> m_SortedListOfOwnedWeaponInfo; // 0x58
	private List<FinalShotInfo> m_SortedListOfFinalShotInfo; // 0x60
	private Dictionary<uint, List<VehicleSkinBaseInfo>> m_SortedListVehicleInfo; // 0x68
	private List<SkyboardBaseInfo> m_SortedListSkyboardInfo; // 0x70
	private const string COLLECTION_BANNER_KEY = "collection_banner";
	private const string COLLECTION_HEADPIC_KEY = "collection_headpic";
	public const string COLLECTION_NEW_OPEN = "collection_new_open";
	public const string COLLECTION_NEW_LOOTBOX = "collection_new_lootbox";
	public const string COLLECTION_NEW_BACKPACK = "collection_new_backpack";
	public const string COLLECTION_NEW_PARACHUTE = "collection_new_parachute";
	public const string COLLECTION_NEW_SKYBOARD = "collection_new_skyboard";
	public const string COLLECTION_NEW_FLIGHT = "collection_new_flight";
	public const string COLLECTION_NEW_WEAPON = "collection_new_weapon";
	public const string COLLECTION_NEW_VEHICLESKIN = "collection_new_vehicle_skin";
	public const string COLLECTION_NEW_EMOTE = "collection_new_emote";
	public const string COLLECTION_NEW_GROUPANIM = "collection_new_group_anim";
	public const string COLLECTION_NEW_TITLE = "collection_new_title";
	private Dictionary<uint, string> m_DictWeaponType2Text; // 0x78
	private bool m_IsRequestingChooseFinalShot; // 0x80
	private Dictionary<byte, Dictionary<uint, Item>> m_DictCollectionInfo; // 0x88
	private Dictionary<byte, int> CollectionTypeToTipsMap; // 0x90
	private List<byte> m_CollectionTypesList; // 0x98
	private Dictionary<byte, List<uint>> m_NewCollectionDict; // 0xA0
	private List<uint> m_NewPopMenuTypeList; // 0xA8
	private Dictionary<uint, List<uint>> m_NewPVEWeaponDict; // 0xB0
	private HashSet<uint> m_HideCollections; // 0xB8
	private HashSet<uint> m_CollectionGuidesInfo; // 0xC0
	private Dictionary<uint, List<uint>> m_DictWeaponTypeToWeaponIdList; // 0xC8
	private List<uint> m_AllOwnedWeaponIdList; // 0xD0
	private List<uint> m_AllOwnedVehicleIdList; // 0xD8
	public uint MvpAnimID; // 0xE0
	private bool gotNewEmote; // 0xE4
	private bool iceWallSkinDataInit; // 0xE5
	private Dictionary<uint, IceWallSkinData> iceWallSkinData; // 0xE8
	private readonly Dictionary<uint, CollectionInfoBoardDesc> m_MVPInfoBoardDescs; // 0xF0
	private readonly Dictionary<uint, CollectionHeadSignDesc> m_MVPHeadSignDescs; // 0xF8
	private readonly WaitingResponseHandler m_WaitingHandlerResponse; // 0x100
	private Dictionary<uint, VoicePackageDesc> m_DictVoiceCollection; // 0x108

	// Properties
	public List<AvatarFrameBaseInfo> SortedListAvatarFrameInfo { get; }
	public List<TitleInfo> SortedListTitleInfo { get; }
	public bool GoNewEmote { get; set; }

	// Methods

	// RVA: 0x4780870 Offset: 0x4780870 VA: 0x4780870 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x477AB88 Offset: 0x477AB88 VA: 0x477AB88
	public BaseProfileInfo MyProfileInfo() { }

	// RVA: 0x47808D0 Offset: 0x47808D0 VA: 0x47808D0
	public List<AvatarFrameBaseInfo> get_SortedListAvatarFrameInfo() { }

	// RVA: 0x4780968 Offset: 0x4780968 VA: 0x4780968
	public List<TitleInfo> get_SortedListTitleInfo() { }

	// RVA: 0x4780C64 Offset: 0x4780C64 VA: 0x4780C64
	public List<BannerBaseInfo> SortedListBannerInfo() { }

	// RVA: 0x4780CC4 Offset: 0x4780CC4 VA: 0x4780CC4
	public List<HeadPicBaseInfo> SortedListHeadPicInfo() { }

	// RVA: 0x4780D24 Offset: 0x4780D24 VA: 0x4780D24
	public List<WeaponSkinBaseInfo> SortedListWeaponInfo(uint wpId) { }

	// RVA: 0x4780E1C Offset: 0x4780E1C VA: 0x4780E1C
	public List<WeaponSkinBaseInfo> SortedListOfOwnedWeaponInfo(uint wpId) { }

	// RVA: 0x4780F1C Offset: 0x4780F1C VA: 0x4780F1C
	public List<WeaponSkinBaseInfo> GetOwnedWeaponInfo() { }

	// RVA: 0x478117C Offset: 0x478117C VA: 0x478117C
	public string GetWeaponTypeLabelById(uint id) { }

	// RVA: 0x4781240 Offset: 0x4781240 VA: 0x4781240
	public List<VehicleSkinBaseInfo> SortedListVehicleSkinInfo(uint vId) { }

	// RVA: 0x4781340 Offset: 0x4781340 VA: 0x4781340
	public List<SkyboardBaseInfo> SortedListSkyboardInfo() { }

	// RVA: 0x47813A0 Offset: 0x47813A0 VA: 0x47813A0
	public Dictionary<byte, List<uint>> NewCollectionDict() { }

	// RVA: 0x47813F8 Offset: 0x47813F8 VA: 0x47813F8
	public List<uint> GetAllWeaponTypes() { }

	// RVA: 0x4781518 Offset: 0x4781518 VA: 0x4781518
	public List<uint> GetWeaponIdListByWeaponType(CollectionDataManager.ECollectionWeaponType wType) { }

	// RVA: 0x4781630 Offset: 0x4781630 VA: 0x4781630
	public List<uint> GetAllOwnedWeaponIdList() { }

	// RVA: 0x4781800 Offset: 0x4781800 VA: 0x4781800
	public List<uint> GetAllOwnedVehicleIdList() { }

	// RVA: 0x4781860 Offset: 0x4781860 VA: 0x4781860
	public void AfterGetBackpack(CSGetBackpackRes backpackData, bool refreshgamebag = true, bool notifySocialLobbyLoginBagShow = false) { }

	// RVA: 0x4781C74 Offset: 0x4781C74 VA: 0x4781C74
	public void UnlockEP() { }

	// RVA: 0x4781D30 Offset: 0x4781D30 VA: 0x4781D30
	public void UpdateBPLevel() { }

	// RVA: 0x4781E28 Offset: 0x4781E28 VA: 0x4781E28
	public uint GetCollectCfgSortID(int id) { }

	// RVA: 0x4782318 Offset: 0x4782318 VA: 0x4782318
	public void SortCollectionData(List<Item> items, bool isIncrementUpdate) { }

	// RVA: 0x4783F00 Offset: 0x4783F00 VA: 0x4783F00
	private void AddAvailableFinalShotInfo() { }

	// RVA: 0x478320C Offset: 0x478320C VA: 0x478320C
	private void UpdateBannerList(Item item, List<BannerBaseInfo> list, EUpdateItemOperate operate) { }

	// RVA: 0x478347C Offset: 0x478347C VA: 0x478347C
	private void UpdateHeadPicList(Item item, List<HeadPicBaseInfo> list, EUpdateItemOperate operate) { }

	// RVA: 0x47850C4 Offset: 0x47850C4 VA: 0x47850C4
	public void UpdateAvatarFrameInfo() { }

	// RVA: 0x47836EC Offset: 0x47836EC VA: 0x47836EC
	private void UpdateTitleList(Item item, List<TitleInfo> list, EUpdateItemOperate operate) { }

	// RVA: 0x478394C Offset: 0x478394C VA: 0x478394C
	private void UpdateFinalShot(Item item, List<FinalShotInfo> list, EUpdateItemOperate operate) { }

	// RVA: 0x4785584 Offset: 0x4785584 VA: 0x4785584
	public TitleInfo FindTitleInfoByTitleId(uint titleId) { }

	// RVA: 0x4783C90 Offset: 0x4783C90 VA: 0x4783C90
	private void UpdateSkyboardList(Item item, List<SkyboardBaseInfo> list, EUpdateItemOperate operate) { }

	// RVA: 0x47856E4 Offset: 0x47856E4 VA: 0x47856E4
	public void UpdateClanName(string clanname) { }

	// RVA: 0x47857B8 Offset: 0x47857B8 VA: 0x47857B8
	public void UpdateLadderRank(int rank, bool showCallsignRank, int rankPoint, int peakRankPos) { }

	// RVA: 0x47858B0 Offset: 0x47858B0 VA: 0x47858B0
	public void UpdateCSLadderRank(int rank, int rankPoint, int peakRankPos) { }

	// RVA: 0x478599C Offset: 0x478599C VA: 0x478599C
	public void UpdateCSPeakTournamentLadderRank(uint cs_peak_point, bool display_cs_peak_point, uint cs_peak_tournament_rank_pos) { }

	// RVA: 0x4785A88 Offset: 0x4785A88 VA: 0x4785A88
	public void UpdateUserData(POAALEBDLMC userData) { }

	// RVA: 0x477A900 Offset: 0x477A900 VA: 0x477A900
	public Dictionary<byte, Dictionary<uint, Item>> GetCollectionDictInfo() { }

	// RVA: 0x4785B70 Offset: 0x4785B70 VA: 0x4785B70
	public void ClearCollectionDictInfo() { }

	// RVA: 0x4785BF8 Offset: 0x4785BF8 VA: 0x4785BF8
	public void UpdateOwnedCollectionByOperate(CSSharedItemDataManager.CollectionSubType cType, Item it, EUpdateItemOperate operate) { }

	// RVA: 0x4785E28 Offset: 0x4785E28 VA: 0x4785E28
	public void RequestChooseBanner(uint bannerId) { }

	// RVA: 0x4786258 Offset: 0x4786258 VA: 0x4786258
	public void RequestChoosePin(uint pinId) { }

	// RVA: 0x4786710 Offset: 0x4786710 VA: 0x4786710
	public void RequestChooseLoadingCard(uint cardId, uint[] randomCardIds, List<uint> autoEquipSkinIds) { }

	// RVA: 0x4786B7C Offset: 0x4786B7C VA: 0x4786B7C
	public void RequestChooseTitle(uint title) { }

	// RVA: 0x4786F60 Offset: 0x4786F60 VA: 0x4786F60
	public void RequestEquipFinalShot(List<uint> finalshotIds, uint[] randomFinalShotIds) { }

	// RVA: 0x4787328 Offset: 0x4787328 VA: 0x4787328
	private void RequestChooseFinalShot(List<WeaponFinalShotItem> finalshotItems, List<uint> reqList, uint[] randomFinalShotIds) { }

	// RVA: 0x4787684 Offset: 0x4787684 VA: 0x4787684
	public void RequestChooseAvatarFrame(uint avatarFrameId, bool isPrime) { }

	// RVA: 0x4787964 Offset: 0x4787964 VA: 0x4787964
	public void RequestChooseHeadPic(uint headpic) { }

	// RVA: 0x4787DC8 Offset: 0x4787DC8 VA: 0x4787DC8
	public void RequestChooseExternalIcon(EAccount.ExternalIconStatus externalIconStatus) { }

	// RVA: 0x4787FFC Offset: 0x4787FFC VA: 0x4787FFC
	private void UpdateDicExternalInfo(EAccount.ExternalIconStatus externalIconStatus) { }

	// RVA: 0x478813C Offset: 0x478813C VA: 0x478813C
	public void RequestChooseEmote(List<ChoosedEmote> emotes, bool isLocked = false, uint emoteID = 0) { }

	// RVA: 0x4788A88 Offset: 0x4788A88 VA: 0x4788A88
	public void RequestChooseSuperEmote(uint superEmoteId, uint[] randomSkinIDs, List<uint> autoEquipSkinIds) { }

	// RVA: 0x4789094 Offset: 0x4789094 VA: 0x4789094
	public void OnBackpackChange(List<Item> items, bool isTcpNotify) { }

	// RVA: 0x4784284 Offset: 0x4784284 VA: 0x4784284
	public void SortWeapon() { }

	// RVA: 0x478938C Offset: 0x478938C VA: 0x478938C
	private void RemoveSameSetEvoGun(List<Item> items, bool isTcpNotify) { }

	// RVA: 0x4789F1C Offset: 0x4789F1C VA: 0x4789F1C
	public void RefreshCollectionAfterGetEvoPass() { }

	// RVA: 0x4789F84 Offset: 0x4789F84 VA: 0x4789F84
	public uint GetReplacedPrivilegeWeaponId(uint skinId) { }

	// RVA: 0x478A12C Offset: 0x478A12C VA: 0x478A12C
	public bool RequestBackpackCollection(bool sendImmediately = false) { }

	// RVA: 0x478A1FC Offset: 0x478A1FC VA: 0x478A1FC
	private List<uint> CreateSlotData() { }

	// RVA: 0x478A6E4 Offset: 0x478A6E4 VA: 0x478A6E4
	private void FillPveSkinData(List<PveSlotInfo> slots) { }

	// RVA: 0x478AB90 Offset: 0x478AB90 VA: 0x478AB90
	private CSChooseSlotsReq CreateCSChooseSlotsReq() { }

	[IDTag(1)]
	// RVA: 0x478ADB4 Offset: 0x478ADB4 VA: 0x478ADB4
	public void RequestChooseSlots(List<uint> itemIdList) { }

	// RVA: 0x478B50C Offset: 0x478B50C VA: 0x478B50C
	public void SetSlotReqListValue(List<uint> reqList, uint itemID, uint prevItemId = 0) { }

	// RVA: 0x478BA6C Offset: 0x478BA6C VA: 0x478BA6C
	public void RequestEquipPveWeaponSkin(uint weaponId, uint preItemId, uint itemID, Action callback) { }

	// RVA: 0x478BF24 Offset: 0x478BF24 VA: 0x478BF24
	public void RequestCollectionAction(uint actionId, CSSharedItemDataManager.CollectionSubType collectionType, List<RandomSkinInfo> randomSkinInfos) { }

	// RVA: 0x478C674 Offset: 0x478C674 VA: 0x478C674
	public void RequestBatchCollectionAction(List<uint> actionIds, List<RandomSkinInfo> randomSkinInfos, List<uint> autoEquipSkinIds) { }

	[IDTag(0)]
	// RVA: 0x478D048 Offset: 0x478D048 VA: 0x478D048
	public void RequestChooseSlots(uint prevItemId, uint itemID, Action callback) { }

	// RVA: 0x478D3E8 Offset: 0x478D3E8 VA: 0x478D3E8
	public void RequestChooseSlotsAndShow(uint prevItemId, uint itemID, CSSharedItemDataManager.CollectionSubType type = 7, List<RandomSkinInfo> randomSkinInfos, List<uint> autoEquipSkinIds) { }

	// RVA: 0x478DF00 Offset: 0x478DF00 VA: 0x478DF00
	public void RequestSaveAndChooseCustomWeaponSkin(WeaponSkinCustom weapon, bool equip = true) { }

	// RVA: 0x478E7F4 Offset: 0x478E7F4 VA: 0x478E7F4
	public void RequestBatchSaveAndChooseCustomWeaponSkin(List<WeaponSkinCustom> weapons, bool equip = true, List<uint> autoEquipSkinIds) { }

	// RVA: 0x478F3D8 Offset: 0x478F3D8 VA: 0x478F3D8
	public void RequestChooseSkillEffect(List<RandomSkinInfo> randomSkinInfos, List<uint> autoEquipSkinIds) { }

	// RVA: 0x478FA64 Offset: 0x478FA64 VA: 0x478FA64
	private void LobbyShowResFinished(CSGetSelectedItemsRes nRes) { }

	// RVA: 0x478FC98 Offset: 0x478FC98 VA: 0x478FC98
	private void EquipedResFinished(CSGetSelectedItemsRes nRes, CSChooseSlotsAndShowReq req, uint itemID) { }

	// RVA: 0x478FF30 Offset: 0x478FF30 VA: 0x478FF30
	public void RequestEquipWeapon(uint prevSkinId, uint skinid) { }

	// RVA: 0x478FFC0 Offset: 0x478FFC0 VA: 0x478FFC0
	public bool HasBagShow() { }

	// RVA: 0x4790058 Offset: 0x4790058 VA: 0x4790058
	public void RequestChooseBagShow(uint showItemId) { }

	// RVA: 0x479045C Offset: 0x479045C VA: 0x479045C
	public void RequestChooseShow(uint showItemId, CSSharedItemDataManager.CollectionSubType type = 7, List<RandomSkinInfo> randomSkinInfos, List<uint> autoEquipSkinIds) { }

	// RVA: 0x4790CA4 Offset: 0x4790CA4 VA: 0x4790CA4 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4790F18 Offset: 0x4790F18 VA: 0x4790F18 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4791420 Offset: 0x4791420 VA: 0x4791420
	public void UpdateNewOwnedItem(Item[] newInventories) { }

	// RVA: 0x4791F04 Offset: 0x4791F04 VA: 0x4791F04
	public void UpdatePreviewItem(CSSharedItemDataManager.CollectionSubType collectionType, uint itemId) { }

	// RVA: 0x47920B8 Offset: 0x47920B8 VA: 0x47920B8
	public void UpdatePreviewTypes(CSSharedItemDataManager.CollectionSubType collectionType) { }

	[IDTag(1)]
	// RVA: 0x4791DB4 Offset: 0x4791DB4 VA: 0x4791DB4
	public void UpdateTipsNum(bool updateall = true) { }

	[IDTag(0)]
	// RVA: 0x4791C44 Offset: 0x4791C44 VA: 0x4791C44
	private void UpdateTipsNum(CSSharedItemDataManager.CollectionSubType collectionType, bool checkNew = false) { }

	// RVA: 0x4792168 Offset: 0x4792168 VA: 0x4792168
	private void SetTipsNum(ETipsType tipsType, int number = 0) { }

	// RVA: 0x4792218 Offset: 0x4792218 VA: 0x4792218
	private void SaveNewItems() { }

	// RVA: 0x4792274 Offset: 0x4792274 VA: 0x4792274
	public bool get_GoNewEmote() { }

	// RVA: 0x47922D4 Offset: 0x47922D4 VA: 0x47922D4
	public void set_GoNewEmote(bool value) { }

	[IDTag(1)]
	// RVA: 0x479233C Offset: 0x479233C VA: 0x479233C
	private static void AddRecipeAbResIds(List<ResourceID> dst, int[] recipes) { }

	[IDTag(0)]
	// RVA: 0x47923E0 Offset: 0x47923E0 VA: 0x47923E0
	private static void AddRecipeAbResIds(List<ResourceID> dst, int recipe) { }

	// RVA: 0x47924B4 Offset: 0x47924B4 VA: 0x47924B4
	public IceWallSkinData GetIceWallSkinDataByItemId(uint itemId) { }

	// RVA: 0x479287C Offset: 0x479287C VA: 0x479287C
	public ResourceID GetIcewallIngameModelResIdByItemId(uint itemId) { }

	// RVA: 0x4792C74 Offset: 0x4792C74 VA: 0x4792C74
	public Item FindOwnedItemByTypeAndId(CSSharedItemDataManager.CollectionSubType cType, uint itemId) { }

	// RVA: 0x4792D64 Offset: 0x4792D64 VA: 0x4792D64
	public void UpdateExternalIcon(string externalIcon) { }

	[IDTag(0)]
	// RVA: 0x4792E3C Offset: 0x4792E3C VA: 0x4792E3C
	public void UpdateCollectionGuidesInfo(uint[] guidesInfo) { }

	[IDTag(1)]
	// RVA: 0x4792F58 Offset: 0x4792F58 VA: 0x4792F58
	public void UpdateCollectionGuidesInfo(uint guidesID) { }

	// RVA: 0x4793034 Offset: 0x4793034 VA: 0x4793034
	public bool CheckCollectionGuideHasGotByID(uint id) { }

	// RVA: 0x47930D4 Offset: 0x47930D4 VA: 0x47930D4
	public uint GetBaselvEvoGunIdByItemid(uint itemId) { }

	// RVA: 0x47931D0 Offset: 0x47931D0 VA: 0x47931D0
	public void RequestChooseFinishMove(uint finishMoveId, uint[] randomFinishMoveIds) { }

	// RVA: 0x47936E0 Offset: 0x47936E0 VA: 0x47936E0
	public void ProcessMVPCollectionConfig(List<CollectionInfoBoardDesc> infoBoards, List<CollectionHeadSignDesc> headSigns) { }

	// RVA: 0x4793A88 Offset: 0x4793A88 VA: 0x4793A88
	public CollectionInfoBoardDesc GetMVPInfoBoardDesc(uint itemId) { }

	// RVA: 0x4793B44 Offset: 0x4793B44 VA: 0x4793B44
	public CollectionHeadSignDesc GetMVPHeadSignDesc(uint itemId) { }

	// RVA: 0x4793C00 Offset: 0x4793C00 VA: 0x4793C00
	public List<CollectionInfoBoardDesc> GetAllMVPInfoBoardDescs() { }

	// RVA: 0x4793FC0 Offset: 0x4793FC0 VA: 0x4793FC0
	public List<CollectionHeadSignDesc> GetAllMVPHeadSignDescs() { }

	// RVA: 0x4794380 Offset: 0x4794380 VA: 0x4794380
	public uint GetDefaultMVPInfoBoardId() { }

	// RVA: 0x4794444 Offset: 0x4794444 VA: 0x4794444
	public uint GetDefaultMVPHeadSignId() { }

	// RVA: 0x4794638 Offset: 0x4794638 VA: 0x4794638
	public uint GetEquippedMVPInfoBoardId() { }

	// RVA: 0x47946AC Offset: 0x47946AC VA: 0x47946AC
	public uint GetPlayerEquippedMVPInfoBoardId(BaseProfileInfo profile) { }

	// RVA: 0x4794724 Offset: 0x4794724 VA: 0x4794724
	public uint GetEquippedMVPHeadSignId(bool forInGame = false) { }

	// RVA: 0x47947FC Offset: 0x47947FC VA: 0x47947FC
	public uint GetPlayerEquippedMVPHeadSignId(BaseProfileInfo profile, bool forInGame = false) { }

	// RVA: 0x47948D8 Offset: 0x47948D8 VA: 0x47948D8
	public string GetMVPHeadSignResId(uint itemId) { }

	// RVA: 0x479496C Offset: 0x479496C VA: 0x479496C
	public string GetMVPHeadSignEffectResId(uint itemId) { }

	// RVA: 0x4794A44 Offset: 0x4794A44 VA: 0x4794A44
	public void SetMVPHeadSignHudIcon(UISprite sprite, uint headSignId) { }

	// RVA: 0x4794CD0 Offset: 0x4794CD0 VA: 0x4794CD0
	public void RestoreMissingMVPHeadSignHudIcon(UISprite sprite, uint headSignId) { }

	// RVA: 0x4794BC4 Offset: 0x4794BC4 VA: 0x4794BC4
	public ResourceID GetMVPCollectionIconRes(uint itemId) { }

	// RVA: 0x4795200 Offset: 0x4795200 VA: 0x4795200
	public ResourceID GetPlayerMVPHeadSignIconRes(BaseProfileInfo profile, bool forInGame = false) { }

	// RVA: 0x4795288 Offset: 0x4795288 VA: 0x4795288
	public bool IsMVPCollectionOwned(uint itemId) { }

	// RVA: 0x47953AC Offset: 0x47953AC VA: 0x47953AC
	public void RequestChooseMVPInfoBoard(uint infoBoardId) { }

	// RVA: 0x4795800 Offset: 0x4795800 VA: 0x4795800
	public void RequestChooseMVPHeadSign(uint headSignId) { }

	// RVA: 0x4795C54 Offset: 0x4795C54 VA: 0x4795C54
	public void ProcessVoiceCollectionConfig(List<VoicePackageDesc> voicePackageDescs) { }

	// RVA: 0x4795ECC Offset: 0x4795ECC VA: 0x4795ECC
	public VoicePackageDesc GetVoiceCollectionConfigByItemID(uint itemID) { }

	// RVA: 0x4795F88 Offset: 0x4795F88 VA: 0x4795F88
	public VoicePackageDesc GetDefaultVoiceCollectionConfig() { }

	// RVA: 0x479606C Offset: 0x479606C VA: 0x479606C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4796C1C Offset: 0x4796C1C VA: 0x4796C1C
	private void <RequestChooseAvatarFrame>b__105_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4796DA0 Offset: 0x4796DA0 VA: 0x4796DA0
	private void <RequestChooseBagShow>b__134_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4796FB8 Offset: 0x4796FB8 VA: 0x4796FB8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4796FC0 Offset: 0x4796FC0 VA: 0x4796FC0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25674
{

	// Fields
	public static readonly UIModelCollection.<>c <>9; // 0x0
	public static Comparison<CollectionInfoBoardDesc> <>9__167_0; // 0x8
	public static Comparison<CollectionHeadSignDesc> <>9__168_0; // 0x10

	// Methods

	// RVA: 0x4796FC8 Offset: 0x4796FC8 VA: 0x4796FC8
	private static void .cctor() { }

	// RVA: 0x479702C Offset: 0x479702C VA: 0x479702C
	public void .ctor() { }

	// RVA: 0x4797034 Offset: 0x4797034 VA: 0x4797034
	internal int <GetAllMVPInfoBoardDescs>b__167_0(CollectionInfoBoardDesc a, CollectionInfoBoardDesc b) { }

	// RVA: 0x4797060 Offset: 0x4797060 VA: 0x4797060
	internal int <GetAllMVPHeadSignDescs>b__168_0(CollectionHeadSignDesc a, CollectionHeadSignDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass100_0 // TypeDefIndex: 25675
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public CSChoosePinReq req; // 0x18

	// Methods

	// RVA: 0x479708C Offset: 0x479708C VA: 0x479708C
	public void .ctor() { }

	// RVA: 0x4797094 Offset: 0x4797094 VA: 0x4797094
	internal void <RequestChoosePin>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 25676
{

	// Fields
	public uint[] randomCardIds; // 0x10
	public UIModelCollection <>4__this; // 0x18
	public CSChooseCollectionLoadingCardsReq req; // 0x20
	public List<uint> autoEquipSkinIds; // 0x28

	// Methods

	// RVA: 0x47976D0 Offset: 0x47976D0 VA: 0x47976D0
	public void .ctor() { }

	// RVA: 0x47976D8 Offset: 0x47976D8 VA: 0x47976D8
	internal void <RequestChooseLoadingCard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 25677
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public uint title; // 0x18

	// Methods

	// RVA: 0x4797B58 Offset: 0x4797B58 VA: 0x4797B58
	public void .ctor() { }

	// RVA: 0x4797B60 Offset: 0x4797B60 VA: 0x4797B60
	internal void <RequestChooseTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 25678
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public uint[] randomFinalShotIds; // 0x18
	public List<uint> reqList; // 0x20

	// Methods

	// RVA: 0x4797F68 Offset: 0x4797F68 VA: 0x4797F68
	public void .ctor() { }

	// RVA: 0x4797F70 Offset: 0x4797F70 VA: 0x4797F70
	internal void <RequestChooseFinalShot>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass106_0 // TypeDefIndex: 25679
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public CSChooseHeadPicReq req; // 0x18

	// Methods

	// RVA: 0x4798314 Offset: 0x4798314 VA: 0x4798314
	public void .ctor() { }

	// RVA: 0x479831C Offset: 0x479831C VA: 0x479831C
	internal void <RequestChooseHeadPic>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 25680
{

	// Fields
	public EAccount.ExternalIconStatus externalIconStatus; // 0x10
	public UIModelCollection <>4__this; // 0x18

	// Methods

	// RVA: 0x47987A0 Offset: 0x47987A0 VA: 0x47987A0
	public void .ctor() { }

	// RVA: 0x47987A8 Offset: 0x47987A8 VA: 0x47987A8
	internal void <RequestChooseExternalIcon>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 25681
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public List<ChoosedEmote> emotes; // 0x18

	// Methods

	// RVA: 0x47988A4 Offset: 0x47988A4 VA: 0x47988A4
	public void .ctor() { }

	// RVA: 0x47988AC Offset: 0x47988AC VA: 0x47988AC
	internal void <RequestChooseEmote>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 25682
{

	// Fields
	public uint[] randomSkinIDs; // 0x10
	public List<uint> autoEquipSkinIds; // 0x18
	public uint superEmoteId; // 0x20

	// Methods

	// RVA: 0x4798EA8 Offset: 0x4798EA8 VA: 0x4798EA8
	public void .ctor() { }

	// RVA: 0x4798EB0 Offset: 0x4798EB0 VA: 0x4798EB0
	internal void <RequestChooseSuperEmote>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 25683
{

	// Fields
	public CSChooseSlotsReq req; // 0x10
	public UIModelWeaponSkinCustom modelWeaponSkinCustom; // 0x18
	public UIModelCollection <>4__this; // 0x20
	public bool hasweapon; // 0x28
	public List<uint> reqList; // 0x30

	// Methods

	// RVA: 0x47994DC Offset: 0x47994DC VA: 0x47994DC
	public void .ctor() { }

	// RVA: 0x47994E4 Offset: 0x47994E4 VA: 0x47994E4
	internal void <RequestChooseSlots>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 25684
{

	// Fields
	public WeaponSkinData wSkinData; // 0x10

	// Methods

	// RVA: 0x4799B00 Offset: 0x4799B00 VA: 0x4799B00
	public void .ctor() { }

	// RVA: 0x4799B08 Offset: 0x4799B08 VA: 0x4799B08
	internal bool <SetSlotReqListValue>b__0(uint a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_1 // TypeDefIndex: 25685
{

	// Fields
	public VehicleSkinData vSkinData; // 0x10

	// Methods

	// RVA: 0x4799B2C Offset: 0x4799B2C VA: 0x4799B2C
	public void .ctor() { }

	// RVA: 0x4799B34 Offset: 0x4799B34 VA: 0x4799B34
	internal bool <SetSlotReqListValue>b__1(uint a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 25686
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public CSChooseSlotsReq req; // 0x18
	public Action callback; // 0x20

	// Methods

	// RVA: 0x4799B58 Offset: 0x4799B58 VA: 0x4799B58
	public void .ctor() { }

	// RVA: 0x4799B60 Offset: 0x4799B60 VA: 0x4799B60
	internal void <RequestEquipPveWeaponSkin>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 25687
{

	// Fields
	public CSChooseCollectionActionsReq req; // 0x10
	public CSSharedItemDataManager.CollectionSubType collectionType; // 0x18
	public UIModelCollection <>4__this; // 0x20
	public List<uint> collectionActions; // 0x28

	// Methods

	// RVA: 0x4799EDC Offset: 0x4799EDC VA: 0x4799EDC
	public void .ctor() { }

	// RVA: 0x4799EE4 Offset: 0x4799EE4 VA: 0x4799EE4
	internal void <RequestCollectionAction>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 25688
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public List<RandomSkinInfo> randomSkinInfos; // 0x18
	public List<uint> autoEquipSkinIds; // 0x20
	public List<uint> collectionActions; // 0x28

	// Methods

	// RVA: 0x479A22C Offset: 0x479A22C VA: 0x479A22C
	public void .ctor() { }

	// RVA: 0x479A234 Offset: 0x479A234 VA: 0x479A234
	internal void <RequestBatchCollectionAction>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_0 // TypeDefIndex: 25689
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public CSChooseSlotsReq req; // 0x18
	public uint itemID; // 0x20
	public uint prevItemId; // 0x24
	public List<uint> reqList; // 0x28
	public Action callback; // 0x30

	// Methods

	// RVA: 0x479A734 Offset: 0x479A734 VA: 0x479A734
	public void .ctor() { }

	// RVA: 0x479A73C Offset: 0x479A73C VA: 0x479A73C
	internal void <RequestChooseSlots>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 25690
{

	// Fields
	public CSChooseSlotsAndShowReq req; // 0x10
	public UIModelWeaponSkinCustom modelWeaponSkinCustom; // 0x18
	public UIModelCollection <>4__this; // 0x20
	public uint itemID; // 0x28
	public CSSharedItemDataManager.CollectionSubType type; // 0x2C
	public List<uint> autoEquipSkinIds; // 0x30
	public List<uint> slotsList; // 0x38

	// Methods

	// RVA: 0x479AD20 Offset: 0x479AD20 VA: 0x479AD20
	public void .ctor() { }

	// RVA: 0x479AD28 Offset: 0x479AD28 VA: 0x479AD28
	internal void <RequestChooseSlotsAndShow>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 25691
{

	// Fields
	public WeaponSkinCustom weapon; // 0x10
	public bool equip; // 0x18
	public UIModelCollection <>4__this; // 0x20
	public CSSetWeaponSkinCustomReq req; // 0x28
	public List<uint> slotsList; // 0x30

	// Methods

	// RVA: 0x479B300 Offset: 0x479B300 VA: 0x479B300
	public void .ctor() { }

	// RVA: 0x479B308 Offset: 0x479B308 VA: 0x479B308
	internal void <RequestSaveAndChooseCustomWeaponSkin>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 25692
{

	// Fields
	public List<WeaponSkinCustom> weapons; // 0x10
	public bool equip; // 0x18
	public UIModelCollection <>4__this; // 0x20
	public CSBatchSetWeaponSkinCustomReq req; // 0x28
	public List<uint> autoEquipSkinIds; // 0x30
	public List<uint> slotsList; // 0x38

	// Methods

	// RVA: 0x479BAB0 Offset: 0x479BAB0 VA: 0x479BAB0
	public void .ctor() { }

	// RVA: 0x479BAB8 Offset: 0x479BAB8 VA: 0x479BAB8
	internal void <RequestBatchSaveAndChooseCustomWeaponSkin>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 25693
{

	// Fields
	public CSChooseCollectionSkillSkinsReq req; // 0x10
	public UIModelCollection <>4__this; // 0x18
	public List<uint> autoEquipSkinIds; // 0x20
	public List<uint> equipedSkins; // 0x28

	// Methods

	// RVA: 0x479C4A8 Offset: 0x479C4A8 VA: 0x479C4A8
	public void .ctor() { }

	// RVA: 0x479C4B0 Offset: 0x479C4B0 VA: 0x479C4B0
	internal void <RequestChooseSkillEffect>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 25694
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public List<uint> autoEquipSkinIds; // 0x18
	public List<uint> reqList; // 0x20
	public bool isTransformerChange; // 0x28

	// Methods

	// RVA: 0x479C848 Offset: 0x479C848 VA: 0x479C848
	public void .ctor() { }

	// RVA: 0x479C850 Offset: 0x479C850 VA: 0x479C850
	internal void <RequestChooseShow>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass161_0 // TypeDefIndex: 25695
{

	// Fields
	public uint[] randomFinishMoveIds; // 0x10
	public uint finishMoveId; // 0x18

	// Methods

	// RVA: 0x479CD30 Offset: 0x479CD30 VA: 0x479CD30
	public void .ctor() { }

	// RVA: 0x479CD38 Offset: 0x479CD38 VA: 0x479CD38
	internal void <RequestChooseFinishMove>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass183_0 // TypeDefIndex: 25696
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public string cmd; // 0x18
	public uint infoBoardId; // 0x20

	// Methods

	// RVA: 0x479D354 Offset: 0x479D354 VA: 0x479D354
	public void .ctor() { }

	// RVA: 0x479D35C Offset: 0x479D35C VA: 0x479D35C
	internal void <RequestChooseMVPInfoBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass184_0 // TypeDefIndex: 25697
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public string cmd; // 0x18
	public uint headSignId; // 0x20

	// Methods

	// RVA: 0x479D814 Offset: 0x479D814 VA: 0x479D814
	public void .ctor() { }

	// RVA: 0x479D81C Offset: 0x479D81C VA: 0x479D81C
	internal void <RequestChooseMVPHeadSign>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 25698
{

	// Fields
	public FinalShotData data; // 0x10

	// Methods

	// RVA: 0x479DCD4 Offset: 0x479DCD4 VA: 0x479DCD4
	public void .ctor() { }

	// RVA: 0x479DCDC Offset: 0x479DCDC VA: 0x479DCDC
	internal bool <AddAvailableFinalShotInfo>b__0(FinalShotInfo fshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass84_0 // TypeDefIndex: 25699
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x479DD0C Offset: 0x479DD0C VA: 0x479DD0C
	public void .ctor() { }

	// RVA: 0x479DD14 Offset: 0x479DD14 VA: 0x479DD14
	internal bool <UpdateBannerList>b__0(BannerBaseInfo i) { }

	// RVA: 0x479DD44 Offset: 0x479DD44 VA: 0x479DD44
	internal bool <UpdateBannerList>b__1(BannerBaseInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 25700
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x479DD74 Offset: 0x479DD74 VA: 0x479DD74
	public void .ctor() { }

	// RVA: 0x479DD7C Offset: 0x479DD7C VA: 0x479DD7C
	internal bool <UpdateHeadPicList>b__0(HeadPicBaseInfo i) { }

	// RVA: 0x479DDAC Offset: 0x479DDAC VA: 0x479DDAC
	internal bool <UpdateHeadPicList>b__1(HeadPicBaseInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 25701
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x479DDDC Offset: 0x479DDDC VA: 0x479DDDC
	public void .ctor() { }

	// RVA: 0x479DDE4 Offset: 0x479DDE4 VA: 0x479DDE4
	internal bool <UpdateTitleList>b__0(TitleInfo x) { }

	// RVA: 0x479DE14 Offset: 0x479DE14 VA: 0x479DE14
	internal bool <UpdateTitleList>b__1(TitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 25702
{

	// Fields
	public FinalShotData finalShotData; // 0x10
	public Item item; // 0x18

	// Methods

	// RVA: 0x479DE44 Offset: 0x479DE44 VA: 0x479DE44
	public void .ctor() { }

	// RVA: 0x479DE4C Offset: 0x479DE4C VA: 0x479DE4C
	internal bool <UpdateFinalShot>b__0(FinalShotInfo i) { }

	// RVA: 0x479DE7C Offset: 0x479DE7C VA: 0x479DE7C
	internal bool <UpdateFinalShot>b__1(FinalShotInfo i) { }

	// RVA: 0x479DEAC Offset: 0x479DEAC VA: 0x479DEAC
	internal bool <UpdateFinalShot>b__2(FinalShotInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 25703
{

	// Fields
	public uint titleId; // 0x10

	// Methods

	// RVA: 0x479DEDC Offset: 0x479DEDC VA: 0x479DEDC
	public void .ctor() { }

	// RVA: 0x479DEE4 Offset: 0x479DEE4 VA: 0x479DEE4
	internal bool <FindTitleInfoByTitleId>b__0(TitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 25704
{

	// Fields
	public Item item; // 0x10

	// Methods

	// RVA: 0x479DF18 Offset: 0x479DF18 VA: 0x479DF18
	public void .ctor() { }

	// RVA: 0x479DF20 Offset: 0x479DF20 VA: 0x479DF20
	internal bool <UpdateSkyboardList>b__0(SkyboardBaseInfo i) { }

	// RVA: 0x479DF50 Offset: 0x479DF50 VA: 0x479DF50
	internal bool <UpdateSkyboardList>b__1(SkyboardBaseInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 25705
{

	// Fields
	public UIModelCollection <>4__this; // 0x10
	public CSChooseBannerReq req; // 0x18

	// Methods

	// RVA: 0x479DF80 Offset: 0x479DF80 VA: 0x479DF80
	public void .ctor() { }

	// RVA: 0x479DF88 Offset: 0x479DF88 VA: 0x479DF88
	internal void <RequestChooseBanner>b__0(HttpErrorCode errorCode, object res) { }
}
