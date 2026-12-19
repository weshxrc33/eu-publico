// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionDataManager : SingletonModule<CollectionDataManager>, IUIModelDataChangeObserver // TypeDefIndex: 24779
{

	// Fields
	public const int WeaponID_Fist = 1;
	public const int WeaponID_Pan = 16;
	public const int WeaponID_Machete = 17;
	public const int WeaponID_BaseballPole = 27;
	public const int WeaponID_Katana = 34;
	public const int WeaponID_Sickle = 51;
	public const int WeaponID_Throwing_Knife = 53;
	public const int WeaponID_Grenade = 601;
	public const int WeaponID_Smoke_Grenade = 603;
	public const int WeaponID_Ice_Wall = 1201;
	private Dictionary<uint, BannerData> m_dictIdToBannerData; // 0x18
	private Dictionary<uint, HeadPicData> m_dictIdToHeadPicData; // 0x20
	private Dictionary<uint, LootBoxData> m_dictIdToLootBoxData; // 0x28
	private Dictionary<uint, BackPackData> m_dictIdToBackPackData; // 0x30
	private Dictionary<uint, ParachuteData> m_dictIdToParachuteData; // 0x38
	private Dictionary<uint, FlightData> m_dictIdToFlightData; // 0x40
	private Dictionary<uint, SkyboardData> m_dictIdToSkyboardData; // 0x48
	private Dictionary<uint, WeaponSkinData> m_dictIdToWeaponSkinData; // 0x50
	private Dictionary<uint, FinalShotData> m_dictIdToFinalShotData; // 0x58
	private CSVAsyncDataMap<uint, WeaponPrivilegeSkinConfig> m_dictIdToWeaponPrivilegeSkinConfig; // 0x60
	private Dictionary<uint, List<uint>> m_dictIdToCanUpgradeWeaponSkinSeriesData; // 0x68
	private List<CollectionWeaponExt> m_CollectionWeaponExtArray; // 0x70
	private Dictionary<uint, VehicleSkinData> m_dictIdToVehicleSkinData; // 0x78
	private Dictionary<uint, EmoteData> m_dictIdToEmoteData; // 0x80
	private CSVAsyncDataMap<uint, CollectionSuperEmote> m_dictIdToSuperEmote; // 0x88
	private CSVAsyncDataMap<uint, CooperateEmoteData> m_dictIdToCooperateEmote; // 0x90
	private CSVAsyncDataMap<uint, SocialLobbyDancingTemplate> m_dictIdToSocialLobbyDancing; // 0x98
	private CSVAsyncDataMap<uint, SocialHallDanceSetting> m_dictIdToSocialHallDanceSetting; // 0xA0
	private CSVAsyncDataMap<uint, SocialHallArenaSetting> m_dictIdToSocialHallArenaSetting; // 0xA8
	private Dictionary<uint, List<uint>> m_dictSetIdToCooperateEmote; // 0xB0
	private Dictionary<uint, TransformData> m_dictIdToTransformData; // 0xB8
	private Dictionary<uint, GroupAnimData> m_dictIDToGroupAnimData; // 0xC0
	private Dictionary<uint, CollectionActionData> m_dictIdToCollectionActionData; // 0xC8
	private Dictionary<uint, List<CollectionActionData>> m_dictCollectionTypeToListActionData; // 0xD0
	private Dictionary<uint, CollectionGuideData> m_DictGuideData; // 0xD8
	private Dictionary<uint, WeaponEffectConfigData> m_dictIdToWeaponEffectData; // 0xE0
	private Dictionary<uint, MusicData> m_dictIdToMusicData; // 0xE8
	private Dictionary<uint, PinData> m_PinDataDict; // 0xF0
	private Dictionary<uint, TitleData> m_dicIdToTitleData; // 0xF8
	private Dictionary<uint, CollectionQuickChatData> m_dicIdToQuickChatData; // 0x100
	private Dictionary<int, int> m_DictTabPriority; // 0x108
	private List<EmoteData> m_ListSourceEmoteData; // 0x110
	private List<TransformData> m_ListSourceTransformData; // 0x118
	private Dictionary<uint, Dictionary<uint, List<WeaponSkinData>>> m_DictWeaponDataSortedByType; // 0x120
	private List<uint> m_WeaponTypeList; // 0x128
	private List<uint> m_WeaponIdList; // 0x130
	private Dictionary<uint, uint> m_dictWeaponIdToWeaponType; // 0x138
	private List<WeaponScoreName> m_WeaponScoreNameList; // 0x140
	private Dictionary<uint, WeaponPropertyScore> m_dictIdToWeaponScore; // 0x148
	private Dictionary<uint, WeaponSkinPropertyScore> m_dictIdToWeaponSkinScore; // 0x150
	private Dictionary<uint, VehicleSkinPropertyScoreData> m_dictIdToVehicleSkinScore; // 0x158
	private Dictionary<uint, WeaponSkinPropertyScore> m_dictIdToPVEWeaponSkinScore; // 0x160
	private Dictionary<string, uint> m_WeaponScoreConfig; // 0x168
	private Dictionary<uint, Dictionary<uint, uint>> m_DicItemIdToHackProperty; // 0x170
	private Dictionary<uint, Dictionary<uint, uint>> m_DicPveItemIdToHackProperty; // 0x178
	private Dictionary<uint, Dictionary<uint, uint>> m_DicWeaponIdToHackProperty; // 0x180
	private List<WeaponSkinPropertyScore> m_WeaponSkinPropertyScoreListTemp; // 0x188
	private List<WeaponSkinPropertyScore> m_PVEWeaponSkinPropertyScoreListTemp; // 0x190
	private List<uint> m_VehicleIdList; // 0x198
	private Dictionary<uint, List<VehicleSkinData>> m_DictSortedVehicleSkinDataByVehicleID; // 0x1A0
	private CSVAsyncDataMap<uint, CollectionLoadingCardData> m_DicLoadingCardData; // 0x1A8
	private CSVAsyncDataMap<uint, CollectionAvatarFrameData> m_DicAvatarFrameData; // 0x1B0
	private CSVAsyncDataMap<uint, CollectionHeadSignData> m_DicHeadSignData; // 0x1B8
	private CSVAsyncDataMap<uint, CollectionInfoBoardData> m_DicInfoBoardData; // 0x1C0
	private CSVAsyncDataMap<uint, FinalShotSkinUpgradeInfoData> m_DicFinalShotSkinUpgradeInfo; // 0x1C8
	private List<uint> m_AlwaysDisplayProperty; // 0x1D0
	private List<uint> m_IceWallDisplayProperty; // 0x1D8
	private UIModelLogin m_ModelLogin; // 0x1E0
	private UIModelInventory m_ModelInventory; // 0x1E8
	private UIModelClan m_ModelClan; // 0x1F0
	private UIModelLadderMatch m_ModelLadderMatch; // 0x1F8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x200
	private UIModelCollection m_ModelCollection; // 0x208
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x210
	private UIModelUser m_ModelUser; // 0x218
	private List<ResourceID> m_resourceIDList; // 0x220

	// Methods

	// RVA: 0x44DF748 Offset: 0x44DF748 VA: 0x44DF748
	public List<WeaponScoreName> WeaponScoreNameList() { }

	// RVA: 0x44DF7A0 Offset: 0x44DF7A0 VA: 0x44DF7A0
	public Dictionary<string, uint> GetWeaponScoreConfigDict() { }

	// RVA: 0x44DF7F8 Offset: 0x44DF7F8 VA: 0x44DF7F8
	public List<uint> GetAlwaysDisplayProperty() { }

	// RVA: 0x44DF858 Offset: 0x44DF858 VA: 0x44DF858
	public List<EmoteData> GetSourceEmoteData() { }

	// RVA: 0x44DF8B8 Offset: 0x44DF8B8 VA: 0x44DF8B8
	public List<uint> GetAllWeaponIds() { }

	// RVA: 0x44DF910 Offset: 0x44DF910 VA: 0x44DF910
	public List<WeaponSkinData> GetWeaponSkinDataListByWeaponId(uint wpId) { }

	// RVA: 0x44DFB54 Offset: 0x44DFB54 VA: 0x44DFB54
	public List<uint> GetAllVehicleIds() { }

	// RVA: 0x44DFBAC Offset: 0x44DFBAC VA: 0x44DFBAC
	public List<VehicleSkinData> GetVehicleSkinDataListByVehicleId(uint wpId) { }

	// RVA: 0x44DFC68 Offset: 0x44DFC68 VA: 0x44DFC68
	public void MultiThreadLoad(object o) { }

	// RVA: 0x44E25C8 Offset: 0x44E25C8 VA: 0x44E25C8
	public void MultiThreadInit() { }

	// RVA: 0x44E28C4 Offset: 0x44E28C4 VA: 0x44E28C4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44DFE98 Offset: 0x44DFE98 VA: 0x44DFE98
	public void LoadCSVData() { }

	// RVA: 0x44E2FD4 Offset: 0x44E2FD4 VA: 0x44E2FD4
	public bool GetCollectionWeaponExtByIndex(int index, out CollectionWeaponExt result) { }

	// RVA: 0x44E30D4 Offset: 0x44E30D4 VA: 0x44E30D4
	public void LoadCollectionGuideData() { }

	// RVA: 0x44E33CC Offset: 0x44E33CC VA: 0x44E33CC
	private uint GetDictGuidDataKey(uint type, uint subType, uint collectionType) { }

	// RVA: 0x44E3458 Offset: 0x44E3458 VA: 0x44E3458 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44E3A0C Offset: 0x44E3A0C VA: 0x44E3A0C
	public void LoadWithRegion() { }

	// RVA: 0x44E494C Offset: 0x44E494C VA: 0x44E494C
	private void LoadSkinConfig() { }

	// RVA: 0x44E4A1C Offset: 0x44E4A1C VA: 0x44E4A1C
	private void parseSkinPropertyScoreCfg(ResourceID cfgId, Dictionary<uint, WeaponSkinPropertyScore> cfgDic) { }

	// RVA: 0x44E4B2C Offset: 0x44E4B2C VA: 0x44E4B2C
	private void ProcessHackSkinProperty() { }

	[IDTag(0)]
	// RVA: 0x44E4BD8 Offset: 0x44E4BD8 VA: 0x44E4BD8
	private Dictionary<uint, Dictionary<uint, uint>> ProcessHackProperty(Dictionary<uint, WeaponSkinPropertyScore> weaponSkinScores) { }

	[IDTag(1)]
	// RVA: 0x44E500C Offset: 0x44E500C VA: 0x44E500C
	private Dictionary<uint, Dictionary<uint, uint>> ProcessHackProperty(Dictionary<uint, WeaponPropertyScore> weaponScores) { }

	// RVA: 0x44E54C0 Offset: 0x44E54C0 VA: 0x44E54C0
	public uint GetHackProperty(uint skinId, uint scoreId) { }

	// RVA: 0x44E5608 Offset: 0x44E5608 VA: 0x44E5608
	public uint GetPveHackProperty(uint skinId, uint scoreId) { }

	// RVA: 0x44E5750 Offset: 0x44E5750 VA: 0x44E5750
	public uint GetWeaponHackProperty(uint weaponId, uint scoreId) { }

	// RVA: 0x44E4530 Offset: 0x44E4530 VA: 0x44E4530
	private void WeaponSkinPropertyScoreFilter(List<WeaponSkinPropertyScore> sources, ref Dictionary<uint, WeaponSkinPropertyScore> targets) { }

	// RVA: 0x44E58D8 Offset: 0x44E58D8 VA: 0x44E58D8 Slot: 10
	protected override void OnUnloadMemeory() { }

	// RVA: 0x44E59BC Offset: 0x44E59BC VA: 0x44E59BC Slot: 11
	protected override void OnReloadMemory() { }

	// RVA: 0x44E5ADC Offset: 0x44E5ADC VA: 0x44E5ADC
	public Dictionary<uint, TitleData> GetAllTitleData() { }

	// RVA: 0x44E5B34 Offset: 0x44E5B34 VA: 0x44E5B34
	public BannerData FindBannerDataById(uint iid) { }

	// RVA: 0x44E5C40 Offset: 0x44E5C40 VA: 0x44E5C40
	public ResourceID FindInGameWeaponEffectByWeaponId(uint weaponSkinId) { }

	[IDTag(0)]
	// RVA: 0x44E5DF4 Offset: 0x44E5DF4 VA: 0x44E5DF4
	public HeadPicData FindHeadPicDataById(uint iid) { }

	[IDTag(1)]
	// RVA: 0x44E5EB8 Offset: 0x44E5EB8 VA: 0x44E5EB8
	public HeadPicData FindHeadPicDataById(uint iid, ulong accountId, string external_icon, EAccount.ExternalIconStatus status, EAccount.ExternalIconShowType show_type) { }

	// RVA: 0x44E608C Offset: 0x44E608C VA: 0x44E608C
	public HeadPicData GetDefaultHeadPicData() { }

	// RVA: 0x44E6258 Offset: 0x44E6258 VA: 0x44E6258
	public LootBoxData FindLootBoxDataById(uint iid) { }

	// RVA: 0x44E631C Offset: 0x44E631C VA: 0x44E631C
	public BackPackData FindBackPackDataById(uint iid) { }

	// RVA: 0x44E63E0 Offset: 0x44E63E0 VA: 0x44E63E0
	public ParachuteData FindParachuteDataById(uint iid) { }

	// RVA: 0x44E64A4 Offset: 0x44E64A4 VA: 0x44E64A4
	public FlightData FindFlightDataById(uint id) { }

	// RVA: 0x44E6568 Offset: 0x44E6568 VA: 0x44E6568
	public bool CanFlightPrivilegePreview(uint id) { }

	// RVA: 0x44E6668 Offset: 0x44E6668 VA: 0x44E6668
	public CollectionLoadingCardData FindLoadingCardDataByID(uint id) { }

	// RVA: 0x44E672C Offset: 0x44E672C VA: 0x44E672C
	public CollectionAvatarFrameData FindAvatarFrameDataByID(uint id) { }

	// RVA: 0x44E67F0 Offset: 0x44E67F0 VA: 0x44E67F0
	public CollectionHeadSignData FindHeadSignDataByID(uint id) { }

	// RVA: 0x44E68B4 Offset: 0x44E68B4 VA: 0x44E68B4
	public CollectionInfoBoardData FindInfoBoardDataByID(uint id) { }

	// RVA: 0x44E6978 Offset: 0x44E6978 VA: 0x44E6978
	public CSVAsyncDataMap<uint, CollectionAvatarFrameData> GetAllAvatarFrameData() { }

	// RVA: 0x44E69D8 Offset: 0x44E69D8 VA: 0x44E69D8
	public FinalShotSkinUpgradeInfoData GetFinalShotSkinUpgradeInfoDataByFinalShotId(uint finalShotId) { }

	// RVA: 0x44E6A9C Offset: 0x44E6A9C VA: 0x44E6A9C
	public Dictionary<uint, SkyboardData> GetAllSkyboardData() { }

	// RVA: 0x44E6AFC Offset: 0x44E6AFC VA: 0x44E6AFC
	public Dictionary<uint, BannerData> GetAllBannerData() { }

	// RVA: 0x44E6B54 Offset: 0x44E6B54 VA: 0x44E6B54
	public List<uint> GetCollectionResIdsByType(CSSharedItemDataManager.CollectionSubType subType) { }

	// RVA: 0x44E712C Offset: 0x44E712C VA: 0x44E712C
	public SkyboardData FindSkyboardDataById(uint iid) { }

	// RVA: 0x44E71F0 Offset: 0x44E71F0 VA: 0x44E71F0
	public Dictionary<uint, WeaponSkinData> GetAllWeaponSkinData() { }

	// RVA: 0x44E7248 Offset: 0x44E7248 VA: 0x44E7248
	public WeaponSkinData GetAWeaponSkinByWeaponId(uint weaponId) { }

	// RVA: 0x44E5D30 Offset: 0x44E5D30 VA: 0x44E5D30
	public WeaponSkinData FindWeaponSkinDataById(uint iid) { }

	// RVA: 0x44E743C Offset: 0x44E743C VA: 0x44E743C
	public WeaponPrivilegeSkinConfig FindWeaponPrivilegeSkinConfigById(uint weaponSkinID) { }

	// RVA: 0x44E7500 Offset: 0x44E7500 VA: 0x44E7500
	public CollectionDataManager.ECollectionWeaponType FindWeaponTypeByWeaponId(uint iid) { }

	// RVA: 0x44E75C8 Offset: 0x44E75C8 VA: 0x44E75C8
	public bool CanWeaponSkinPrivilegePreview(uint id) { }

	// RVA: 0x44E7694 Offset: 0x44E7694 VA: 0x44E7694
	public bool IsOrangePlusWeapon(uint id) { }

	// RVA: 0x44E7724 Offset: 0x44E7724 VA: 0x44E7724
	public bool IsPrivilegeFinalShot(uint id) { }

	// RVA: 0x44E78A8 Offset: 0x44E78A8 VA: 0x44E78A8
	public bool IsMaterielWeapon(uint id) { }

	// RVA: 0x44E7938 Offset: 0x44E7938 VA: 0x44E7938
	public VehicleSkinPropertyScoreData FindVehicleSkinPropertyScoreDataById(uint iid) { }

	// RVA: 0x44E79FC Offset: 0x44E79FC VA: 0x44E79FC
	public List<uint> FindWeaponSkinSuitByItemId(uint iid) { }

	// RVA: 0x44E7A7C Offset: 0x44E7A7C VA: 0x44E7A7C
	public List<uint> FindWeaponSkinSuitBySuitId(uint suitId) { }

	// RVA: 0x44E7B40 Offset: 0x44E7B40 VA: 0x44E7B40
	public List<uint> GetWeaponSkinsCanUpgrade() { }

	// RVA: 0x44E7D70 Offset: 0x44E7D70 VA: 0x44E7D70
	public WeaponPropertyScore FindWeaponScoreById(uint iid) { }

	// RVA: 0x44E7E3C Offset: 0x44E7E3C VA: 0x44E7E3C
	public List<uint> GetAllDisplayWeaponProperty(uint id) { }

	// RVA: 0x44E7F3C Offset: 0x44E7F3C VA: 0x44E7F3C
	public List<uint> GetIceWallDisplayWeaponProperty() { }

	// RVA: 0x44E7F9C Offset: 0x44E7F9C VA: 0x44E7F9C
	public WeaponSkinPropertyScore FindPVEWeaponScoreById(uint iid) { }

	// RVA: 0x44E8060 Offset: 0x44E8060 VA: 0x44E8060
	public bool HasWeaponSkinProperty(uint itemid) { }

	// RVA: 0x44E8234 Offset: 0x44E8234 VA: 0x44E8234
	public bool NeedShowWeaponPropertyInFrontEndPreview(uint itemid, uint weaponId) { }

	// RVA: 0x44E8170 Offset: 0x44E8170 VA: 0x44E8170
	public WeaponSkinPropertyScore FindWeaponSkinScoreById(uint iid) { }

	// RVA: 0x44E8358 Offset: 0x44E8358 VA: 0x44E8358
	public VehicleSkinData FindVehicleSkinDataById(uint iid) { }

	// RVA: 0x44E841C Offset: 0x44E841C VA: 0x44E841C
	public PinData FindPinDataById(uint pinId) { }

	// RVA: 0x44E84D8 Offset: 0x44E84D8 VA: 0x44E84D8
	public MusicData FindMusicDataById(uint pinId) { }

	// RVA: 0x44E8594 Offset: 0x44E8594 VA: 0x44E8594
	public TitleData FindTitleDataById(uint iid) { }

	// RVA: 0x44E77EC Offset: 0x44E77EC VA: 0x44E77EC
	public FinalShotData FindFinalShotDataById(uint iid) { }

	// RVA: 0x44E8650 Offset: 0x44E8650 VA: 0x44E8650
	public List<FinalShotData> GetAllFinalShotData() { }

	// RVA: 0x44E86F4 Offset: 0x44E86F4 VA: 0x44E86F4
	public bool CanFinalShotPrivilegePreview(uint id) { }

	// RVA: 0x44E87BC Offset: 0x44E87BC VA: 0x44E87BC
	public Dictionary<uint, EmoteData> GetEmoteDataMap() { }

	// RVA: 0x44E8814 Offset: 0x44E8814 VA: 0x44E8814
	public EmoteData FindEmoteDataById(uint iid) { }

	// RVA: 0x44E88D8 Offset: 0x44E88D8 VA: 0x44E88D8
	public CollectionSuperEmote FindSuperEmoteDataById(uint itemID) { }

	// RVA: 0x44E29A0 Offset: 0x44E29A0 VA: 0x44E29A0
	private void StampDanceGroupSideRow(uint sideID, uint leadID, EDanceGroupSide side) { }

	// RVA: 0x44E2C20 Offset: 0x44E2C20 VA: 0x44E2C20
	private void ValidateDanceGroupLeadRow(EmoteData emote) { }

	// RVA: 0x44E899C Offset: 0x44E899C VA: 0x44E899C
	private void ValidateDanceGroupSideRow(EmoteData lead, uint sideID) { }

	// RVA: 0x44E8E58 Offset: 0x44E8E58 VA: 0x44E8E58
	public CooperateEmoteData FindCooperateEmoteDataById(uint itemId) { }

	// RVA: 0x44E8F1C Offset: 0x44E8F1C VA: 0x44E8F1C
	public void LoadSocialLobbyDancingData() { }

	// RVA: 0x44E903C Offset: 0x44E903C VA: 0x44E903C
	public void UnloadSocialLobbyDancingData() { }

	// RVA: 0x44E90E8 Offset: 0x44E90E8 VA: 0x44E90E8
	public List<SocialLobbyDancingTemplate> GetAllSocialLobbyDancingData() { }

	// RVA: 0x44E93EC Offset: 0x44E93EC VA: 0x44E93EC
	public void LoadSocialHallDanceSetting() { }

	// RVA: 0x44E9578 Offset: 0x44E9578 VA: 0x44E9578
	public void UnLoadSocialHallDanceSetting() { }

	// RVA: 0x44E9624 Offset: 0x44E9624 VA: 0x44E9624
	public uint GetSocialHallDanceTitleMinTime() { }

	// RVA: 0x44E9890 Offset: 0x44E9890 VA: 0x44E9890
	public void LoadSocialHallArenaSetting() { }

	// RVA: 0x44E9A1C Offset: 0x44E9A1C VA: 0x44E9A1C
	public void UnLoadSocialHalllArenaSetting() { }

	// RVA: 0x44E9AC8 Offset: 0x44E9AC8 VA: 0x44E9AC8
	public uint GetSocialHallArenaTitleWinStreak() { }

	// RVA: 0x44E9D34 Offset: 0x44E9D34 VA: 0x44E9D34
	public List<uint> FindCooperateEmoteIdBySetID(uint setID) { }

	// RVA: 0x44EA178 Offset: 0x44EA178 VA: 0x44EA178
	public TransformData FindTransformDataById(uint iid) { }

	// RVA: 0x44EA23C Offset: 0x44EA23C VA: 0x44EA23C
	public GroupAnimData FindGroupAnimDataById(uint iid) { }

	// RVA: 0x44EA300 Offset: 0x44EA300 VA: 0x44EA300
	public WeaponEffectConfigData FindWeaponEffectConfigDataById(uint iid) { }

	// RVA: 0x44EA3C4 Offset: 0x44EA3C4 VA: 0x44EA3C4 Slot: 12
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x44EA7E0 Offset: 0x44EA7E0 VA: 0x44EA7E0 Slot: 13
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x44E44AC Offset: 0x44E44AC VA: 0x44E44AC
	private ECollectionType ToCollectionType(CSSharedItemDataManager.CollectionSubType subType) { }

	// RVA: 0x44EA95C Offset: 0x44EA95C VA: 0x44EA95C
	public int GetWeaponTypeSort(CollectionDataManager.ECollectionWeaponType type) { }

	// RVA: 0x44E483C Offset: 0x44E483C VA: 0x44E483C
	public bool IsCurrentRegion(string regions) { }

	// RVA: 0x44EA9E4 Offset: 0x44EA9E4 VA: 0x44EA9E4
	public bool IsCurrentRegionGCFree(string regions) { }

	// RVA: 0x44EABEC Offset: 0x44EABEC VA: 0x44EABEC
	public bool IsCurrentRegionOri(string regionString) { }

	// RVA: 0x44EAD50 Offset: 0x44EAD50 VA: 0x44EAD50
	private void InitCollectionTypeToListActionData() { }

	// RVA: 0x44EB174 Offset: 0x44EB174 VA: 0x44EB174
	public void FindAllActionDataByCollectionType(ref List<CollectionActionData> listData, ECollectionType type) { }

	// RVA: 0x44E6E18 Offset: 0x44E6E18 VA: 0x44E6E18
	public void FindAllActionIdByCollectionType(ref List<uint> listID, ECollectionType type) { }

	// RVA: 0x44EB4B4 Offset: 0x44EB4B4 VA: 0x44EB4B4
	public CollectionActionData FindActionDataByItemID(uint itemID) { }

	// RVA: 0x44EB594 Offset: 0x44EB594 VA: 0x44EB594
	public CollectionQuickChatData GetQuickChatDataByItemID(uint itemID) { }

	// RVA: 0x44EB674 Offset: 0x44EB674 VA: 0x44EB674
	public ResourceID GetQuickChatResIdByItemID(uint itemID) { }

	// RVA: 0x44EB960 Offset: 0x44EB960 VA: 0x44EB960
	public CollectionGuideData FindGuideDataByType(uint typeID = 0, uint subTypeID = 0, uint collectionTypeID = 0) { }

	// RVA: 0x44EBAA4 Offset: 0x44EBAA4 VA: 0x44EBAA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44ECBCC Offset: 0x44ECBCC VA: 0x44ECBCC
	private int <LoadCSVData>b__89_0(uint firstSkinId, uint secondSkinId) { }

	// RVA: 0x44ECCA4 Offset: 0x44ECCA4 VA: 0x44ECCA4
	public void <>iFixBaseProxy_OnUnloadMemeory() { }

	// RVA: 0x44ECCA8 Offset: 0x44ECCA8 VA: 0x44ECCA8
	public void <>iFixBaseProxy_OnReloadMemory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECallSignSourceType // TypeDefIndex: 24776
{

	// Fields
	public int value__; // 0x0
	public const CollectionDataManager.ECallSignSourceType All = 0;
	public const CollectionDataManager.ECallSignSourceType Avatar = 1;
	public const CollectionDataManager.ECallSignSourceType Events = 2;
	public const CollectionDataManager.ECallSignSourceType LadderMatch = 3;
	public const CollectionDataManager.ECallSignSourceType Mall = 4;
	public const CollectionDataManager.ECallSignSourceType ElitePass = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECollectionWeaponType // TypeDefIndex: 24777
{

	// Fields
	public int value__; // 0x0
	public const CollectionDataManager.ECollectionWeaponType fist = 0;
	public const CollectionDataManager.ECollectionWeaponType rifle = 1;
	public const CollectionDataManager.ECollectionWeaponType sniper = 2;
	public const CollectionDataManager.ECollectionWeaponType handGun = 3;
	public const CollectionDataManager.ECollectionWeaponType subMachineGun = 4;
	public const CollectionDataManager.ECollectionWeaponType shotGun = 5;
	public const CollectionDataManager.ECollectionWeaponType melee = 6;
	public const CollectionDataManager.ECollectionWeaponType grenade = 7;
	public const CollectionDataManager.ECollectionWeaponType others = 8;
	public const CollectionDataManager.ECollectionWeaponType designatedmarksmanrifle = 9;
	public const CollectionDataManager.ECollectionWeaponType lightmachinegun = 10;
	public const CollectionDataManager.ECollectionWeaponType max = 11;
	public const CollectionDataManager.ECollectionWeaponType all = 99;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24778
{

	// Fields
	public static readonly CollectionDataManager.<>c <>9; // 0x0
	public static Comparison<EmoteData> <>9__89_1; // 0x8
	public static Comparison<TransformData> <>9__89_2; // 0x10

	// Methods

	// RVA: 0x44ECCAC Offset: 0x44ECCAC VA: 0x44ECCAC
	private static void .cctor() { }

	// RVA: 0x44ECD10 Offset: 0x44ECD10 VA: 0x44ECD10
	public void .ctor() { }

	// RVA: 0x44ECD18 Offset: 0x44ECD18 VA: 0x44ECD18
	internal int <LoadCSVData>b__89_1(EmoteData a, EmoteData b) { }

	// RVA: 0x44ECD44 Offset: 0x44ECD44 VA: 0x44ECD44
	internal int <LoadCSVData>b__89_2(TransformData a, TransformData b) { }
}
