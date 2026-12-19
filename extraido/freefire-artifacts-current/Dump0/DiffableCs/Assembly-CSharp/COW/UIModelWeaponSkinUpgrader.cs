// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponSkinUpgrader : UIBaseModel // TypeDefIndex: 27495
{

	// Fields
	public const uint KILL_COUNT_MIDDLE_NUM = 999999;
	public const uint KILL_COUNT_MAX_NUM = 99999999;
	private List<uint> m_HaveHadSkinIds; // 0x20
	private HashSet<uint> m_HaveHadSetIds; // 0x28
	private Dictionary<uint, SuitOpenInfo> m_DictSuitOpenInfos; // 0x30
	private readonly Dictionary<uint, List<EvoGunTokensOutputSettingInfo>> m_EvoGunTokensOutputSettings; // 0x38
	private bool m_IsEvoGunTokensOutputSettingLoaded; // 0x40
	[CompilerGenerated]
	private bool <HasShownEvoGunFreeTokenTip>k__BackingField; // 0x41
	private List<uint> m_HaveSeenSets; // 0x48
	private List<CSVBaseData> m_UpgradeConfig; // 0x50
	private readonly Dictionary<uint, WeaponSkinUpgradeConfig> m_UpgradeConfigBySkinID; // 0x58
	private readonly Dictionary<uint, EvoGunTabMeta> m_TabMetaByWeaponSet; // 0x60
	private long m_SystemOpenTimeStamp; // 0x68
	private Dictionary<uint, WeaponSkinUpgradeInfoData> m_WeaponSkinUpgradeInfo; // 0x70
	private Dictionary<uint, List<WeaponSkinUpgradeInfoData>> m_SortedFeatureByEWeaponPrivilegeType; // 0x78
	private Dictionary<uint, EvoGunPickItemRedPoint> m_DictNewTipWeaponSetID; // 0x80
	private List<WeaponEntranceDesc> m_ListWeaponEntranceDesc; // 0x88
	private Dictionary<uint, WeaponSkinStat> m_DictSetIdToWeaponSkinStat; // 0x90
	private Dictionary<uint, WeaponSkinStat> m_DictSkinIdToWeaponSkinStat; // 0x98
	private UIModelWeaponSkinUpgrader.SortOwnedOrOpenningSkins m_SortOwnedOrOpenningSkins; // 0xA0
	private SkinOwnAndOpenInfo m_CurSkinOwnAndOpenInfo; // 0xA8
	private Dictionary<uint, WeaponSetData> m_WeaponSet; // 0xB0
	private Dictionary<uint, SkinOwnAndOpenInfo> m_DicSkinIDToSkinOwnAdnOpenInfo; // 0xB8
	private Dictionary<uint, uint> m_DictEvoGunVer1ToVer2; // 0xC0
	private List<WeaponSkinUpgradeGratitudeData> m_ListWeaponSkinUpgradeGratitudeData; // 0xC8
	private Dictionary<uint, WeaponSkinUpgradeGratitude> m_DictWeaponSkinUpgradeGratitudeInfo; // 0xD0
	private bool m_CanClaimWeaponSkinUpgradeGratitudeReward; // 0xD8
	private Dictionary<uint, NewMatInfoData> m_DictNewMatInfo; // 0xE0
	private int m_EvoGunRedPointFlag; // 0xE8
	private readonly HashSet<uint> m_ClickedTabTipWeaponSets; // 0xF0
	public const int PropID_EvoGunRedPoint_ShareGuidLobby = 2;
	public const int PropID_EvoGunRedPoint_ShareGuidWeaponPopUp = 4;
	public const int PropID_EvoGunRedPoint_ShareGuidEvoGunMainPickItem = 8;
	public const int PropID_EvoGunRedPoint_ShareGuidEvoGunSharePopUp = 16;
	public const int PropID_EvoGunRedPoint_ShareGuidEvoGunShareBtn = 32;
	public const int PropID_GetOpenningSetConfig = 2;
	public const int PropID_UpgradeSuccessd = 4;
	public const int PropID_RefreshHaveHadSkinIds = 8;
	public const int PropID_RefreshUpgradeConfig = 16;
	public const int PropID_UpgradeFail = 32;
	public const int PropID_ExchangeWeaponSkinUpgradeToken = 64;
	public const int PropID_RenameError = 128;
	public const int PropID_RenameSuccess = 256;
	public const int PropID_GetWeaponSkinStat = 512;
	public const int PropID_ChangeWeaponSkinProperty = 1024;
	public const int PropID_GetWeaponEntrance = 2048;
	public const int PropID_GetWeaponSkinUpgradeGratitude = 4096;
	public const int PropID_ClaimWeaponSkinUpgradeGratitudeReward = 8192;
	public const int PropID_GetEvoGunTokensOutputSetting = 16384;
	public const int PropID_WeaponSkinPropertyRequestState = 32768;
	private readonly Dictionary<uint, int> m_WeaponSkinPropertyRequests; // 0xF8
	[CompilerGenerated]
	private bool <WeaponSkinStatReady>k__BackingField; // 0x100
	[CompilerGenerated]
	private bool <OpenningSetConfigReady>k__BackingField; // 0x101

	// Properties
	public bool HasShownEvoGunFreeTokenTip { get; set; }
	public SkinOwnAndOpenInfo CurSkinOwnAndOpenInfo { get; }
	public bool WeaponSkinStatReady { get; set; }
	public bool OpenningSetConfigReady { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4E1AD4C Offset: 0x4E1AD4C VA: 0x4E1AD4C
	public bool get_HasShownEvoGunFreeTokenTip() { }

	[CompilerGenerated]
	// RVA: 0x4E1AD54 Offset: 0x4E1AD54 VA: 0x4E1AD54
	public void set_HasShownEvoGunFreeTokenTip(bool value) { }

	// RVA: 0x4E1AD5C Offset: 0x4E1AD5C VA: 0x4E1AD5C
	public SkinOwnAndOpenInfo get_CurSkinOwnAndOpenInfo() { }

	// RVA: 0x4E1ADBC Offset: 0x4E1ADBC VA: 0x4E1ADBC
	public bool IsWeaponSkinPropertyChanging(uint weaponSetId) { }

	[CompilerGenerated]
	// RVA: 0x4E1AE5C Offset: 0x4E1AE5C VA: 0x4E1AE5C
	public bool get_WeaponSkinStatReady() { }

	[CompilerGenerated]
	// RVA: 0x4E1AE64 Offset: 0x4E1AE64 VA: 0x4E1AE64
	private void set_WeaponSkinStatReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4E1AE6C Offset: 0x4E1AE6C VA: 0x4E1AE6C
	public bool get_OpenningSetConfigReady() { }

	[CompilerGenerated]
	// RVA: 0x4E1AE74 Offset: 0x4E1AE74 VA: 0x4E1AE74
	private void set_OpenningSetConfigReady(bool value) { }

	// RVA: 0x4E1AE7C Offset: 0x4E1AE7C VA: 0x4E1AE7C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E1AEDC Offset: 0x4E1AEDC VA: 0x4E1AEDC Slot: 4
	public override void Init() { }

	// RVA: 0x4E1BBA0 Offset: 0x4E1BBA0 VA: 0x4E1BBA0 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4E1C87C Offset: 0x4E1C87C VA: 0x4E1C87C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E1CB78 Offset: 0x4E1CB78 VA: 0x4E1CB78
	public bool CheckObtainCanShow(SkinOwnAndOpenInfo info) { }

	// RVA: 0x4E1CD14 Offset: 0x4E1CD14 VA: 0x4E1CD14
	public bool IsGoPosTimeValid(SuitOpenInfo suitOpenInfoData) { }

	// RVA: 0x4E1CEBC Offset: 0x4E1CEBC VA: 0x4E1CEBC
	public void GetObtainGoPos(SkinOwnAndOpenInfo info, out uint goPos, out string subGoPos) { }

	// RVA: 0x4E1CFD0 Offset: 0x4E1CFD0 VA: 0x4E1CFD0
	public WeaponSkinUpgradeInfoData GetFeatureInfo(WeaponSkinFeature feature) { }

	// RVA: 0x4E1D094 Offset: 0x4E1D094 VA: 0x4E1D094
	public EWeaponPrivilegeType GetEWeaponPreivilegeTypeByWeaponType(EvoWeaponType weaponType, bool isCarsouselList = false) { }

	// RVA: 0x4E1D170 Offset: 0x4E1D170 VA: 0x4E1D170
	public void AnalyseCarouselFeatureInfo(EWeaponPrivilegeType weaponType, Action<WeaponSkinUpgradeInfoData> lambda) { }

	// RVA: 0x4E1D31C Offset: 0x4E1D31C VA: 0x4E1D31C
	public WeaponSetData GetWeaponSetData(uint WeaponSetID) { }

	// RVA: 0x4E1D3D8 Offset: 0x4E1D3D8 VA: 0x4E1D3D8
	public NewMatInfoData GetNewMatInfoData(uint NewMatType) { }

	// RVA: 0x4E1D494 Offset: 0x4E1D494 VA: 0x4E1D494
	public void SetSystemOpenTimeStamp(long systemOpenTimeStamp) { }

	// RVA: 0x4E1D4F4 Offset: 0x4E1D4F4 VA: 0x4E1D4F4
	public void RefreshDictTips() { }

	// RVA: 0x4E1DF64 Offset: 0x4E1DF64 VA: 0x4E1DF64
	public bool HasUnclickedNewSkin() { }

	// RVA: 0x4E1E1B0 Offset: 0x4E1E1B0 VA: 0x4E1E1B0
	public EvoGunPickItemRedPoint GetNewRedPointStateByWeaponSetID(uint weaponsetID) { }

	// RVA: 0x4E1E274 Offset: 0x4E1E274 VA: 0x4E1E274
	public bool IsSystemOpen() { }

	// RVA: 0x4E1D934 Offset: 0x4E1D934 VA: 0x4E1D934
	public uint GetRealHaveHadSkinId(uint skinId) { }

	// RVA: 0x4E1E32C Offset: 0x4E1E32C VA: 0x4E1E32C
	public uint GetHaveHadSkinInSuit(uint suitId, bool ChangePrivilegeToOrigin = false) { }

	// RVA: 0x4E1E544 Offset: 0x4E1E544 VA: 0x4E1E544
	public uint GetHaveHadSkinInSameSuit(uint skinId, bool ChangePrivilegeToOrigin = false) { }

	// RVA: 0x4E1E754 Offset: 0x4E1E754 VA: 0x4E1E754
	public uint GetNextUnhaveSkinInSameSuit(uint skinId, bool ChangePrivilegeToOrigin = false) { }

	// RVA: 0x4E1E8F4 Offset: 0x4E1E8F4 VA: 0x4E1E8F4
	public WeaponSkinUpgradeConfig GetUpgradeConfigBySkin(uint skinId) { }

	// RVA: 0x4E1E9EC Offset: 0x4E1E9EC VA: 0x4E1E9EC
	public WeaponSkinUpgradeConfig GetUpgradeConfigByWepaonSet(uint SetId) { }

	// RVA: 0x4E1EBCC Offset: 0x4E1EBCC VA: 0x4E1EBCC
	public EvoGunTabMeta GetEvoGunTabMeta(uint weaponSet) { }

	// RVA: 0x4E1EC90 Offset: 0x4E1EC90 VA: 0x4E1EC90
	public uint GetMaxLevelSkinIDByWeaponSet(uint weaponSet) { }

	// RVA: 0x4E1D884 Offset: 0x4E1D884 VA: 0x4E1D884
	public uint GetWeaponSetIdBySkinId(uint skinId) { }

	// RVA: 0x4E1ED08 Offset: 0x4E1ED08 VA: 0x4E1ED08
	public WeaponSetData GetWeaponSetDataBySkinID(uint skinID) { }

	// RVA: 0x4E1ED80 Offset: 0x4E1ED80 VA: 0x4E1ED80
	public uint getTotalNumNeedForHigherLevel(WeaponSkinUpgradeConfig upgradeConfig, uint itemId) { }

	// RVA: 0x4E1F27C Offset: 0x4E1F27C VA: 0x4E1F27C
	public uint GetEmoteRewardByWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x4E1F524 Offset: 0x4E1F524 VA: 0x4E1F524
	public uint GetFinalShotRewardByWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x4E1F7CC Offset: 0x4E1F7CC VA: 0x4E1F7CC
	public uint GetTitleRewardByWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x4E1FA74 Offset: 0x4E1FA74 VA: 0x4E1FA74
	public List<SkinOwnAndOpenInfo> GetOwnedOrOpenningSkins(bool toggleOwned = false) { }

	// RVA: 0x4E21A94 Offset: 0x4E21A94 VA: 0x4E21A94
	public void SortOwnedOrOpeningSkins(ref List<SkinOwnAndOpenInfo> skinOwnAndOpenInfos, bool toggleOwned) { }

	// RVA: 0x4E1C558 Offset: 0x4E1C558 VA: 0x4E1C558
	private void LoadEvoGunRedPointFlag() { }

	// RVA: 0x4E21B4C Offset: 0x4E21B4C VA: 0x4E21B4C
	public void SetEvoGunRedPointFlag(int prop) { }

	// RVA: 0x4E21CC0 Offset: 0x4E21CC0 VA: 0x4E21CC0
	public bool GetEvoGunRedPointFlagHasPorpID(int prop) { }

	// RVA: 0x4E21D28 Offset: 0x4E21D28 VA: 0x4E21D28
	private string GetClickedTabTipPrefsKey() { }

	// RVA: 0x4E1C6B8 Offset: 0x4E1C6B8 VA: 0x4E1C6B8
	private void LoadClickedTabTipWeaponSets() { }

	// RVA: 0x4E21E38 Offset: 0x4E21E38 VA: 0x4E21E38
	public void SetTabTipClicked(uint weaponSet) { }

	// RVA: 0x4E21FF8 Offset: 0x4E21FF8 VA: 0x4E21FF8
	public bool IsTabTipClicked(uint weaponSet) { }

	// RVA: 0x4E220A0 Offset: 0x4E220A0 VA: 0x4E220A0
	public List<WeaponSkinUpgradeInfoData> GetWeaponPrivilegeForItemDescExternalDisplay(uint skinItemId) { }

	// RVA: 0x4E22348 Offset: 0x4E22348 VA: 0x4E22348
	public List<WeaponSkinUpgradeInfoData> GetWeaponAllPrivilegeForItemDescTips(uint skinItemId) { }

	// RVA: 0x4E22618 Offset: 0x4E22618 VA: 0x4E22618
	public EWeaponPrivilegeType GetEWeaponPrivilegeTypeById(uint weaponid) { }

	// RVA: 0x4E200C8 Offset: 0x4E200C8 VA: 0x4E200C8
	public SkinOwnAndOpenInfo GetOwnAndOpenInfoById(uint skinItemId) { }

	// RVA: 0x4E227AC Offset: 0x4E227AC VA: 0x4E227AC
	public void GetWeaponFeatures(uint weaponSkinID, ref List<int> features, bool isShowInEvoGunSystem = true) { }

	// RVA: 0x4E24814 Offset: 0x4E24814 VA: 0x4E24814
	public bool IsUnlockSkill(uint skinId) { }

	// RVA: 0x4E248EC Offset: 0x4E248EC VA: 0x4E248EC
	public bool IsUnlockPowerSwitch(uint skinId) { }

	// RVA: 0x4E249C4 Offset: 0x4E249C4 VA: 0x4E249C4
	public bool IsUnlockSkillSwitch(uint skinId) { }

	// RVA: 0x4E24A9C Offset: 0x4E24A9C VA: 0x4E24A9C
	public uint GetSelfSelectedWeaponSkinIdById(uint weaponSkinId) { }

	// RVA: 0x4E24DA0 Offset: 0x4E24DA0 VA: 0x4E24DA0
	public uint GetSelectedWeaponSkinIdByIdAndStat(uint weaponSkinId, WeaponSkinStat stat) { }

	// RVA: 0x4E1E6B0 Offset: 0x4E1E6B0 VA: 0x4E1E6B0
	public List<uint> GetSuitSkinIdsBySkinId(uint skinItemId) { }

	// RVA: 0x4E1E4A0 Offset: 0x4E1E4A0 VA: 0x4E1E4A0
	public List<uint> GetSuitSkinIdsBySuitId(uint suitId) { }

	// RVA: 0x4E1F1B0 Offset: 0x4E1F1B0 VA: 0x4E1F1B0
	public bool IsMaxLevelSkin(uint skinId) { }

	// RVA: 0x4E226DC Offset: 0x4E226DC VA: 0x4E226DC
	public uint GetMaxLevelSkinBySuitId(uint suitId) { }

	// RVA: 0x4E1EAFC Offset: 0x4E1EAFC VA: 0x4E1EAFC
	public uint GetMinLevelSkinBySuitId(uint suitId) { }

	// RVA: 0x4E1DA84 Offset: 0x4E1DA84 VA: 0x4E1DA84
	public bool GetCanUpgradeCauseMaterialEnoughBySkinId(uint skinID) { }

	// RVA: 0x4E25014 Offset: 0x4E25014 VA: 0x4E25014
	public bool CanUpgradeTab(uint skinID) { }

	// RVA: 0x4E25284 Offset: 0x4E25284 VA: 0x4E25284
	public bool TryBuildPrivilegeTimeline(uint sourceSkinId, out EvoGunPrivilegeTimelineData data) { }

	// RVA: 0x4E25E5C Offset: 0x4E25E5C VA: 0x4E25E5C
	public bool ResolveUpgradeCost(uint sourceSkinId, out EvoGunUpgradeCostData data) { }

	// RVA: 0x4E263B4 Offset: 0x4E263B4 VA: 0x4E263B4
	public List<EvoGunTokensOutputSettingInfo> GetEvoGunTokensOutputSettings(uint weaponSet) { }

	// RVA: 0x4E26480 Offset: 0x4E26480 VA: 0x4E26480
	public bool TryGetEvoGunFreeObtainSetting(SkinOwnAndOpenInfo info, out EvoGunTokensOutputSettingInfo activeSetting) { }

	// RVA: 0x4E266F8 Offset: 0x4E266F8 VA: 0x4E266F8
	public bool CanShowEvoGunFreeTokenChannel(SkinOwnAndOpenInfo ownedInfo) { }

	// RVA: 0x4E26828 Offset: 0x4E26828 VA: 0x4E26828
	public bool HasUnexpiredEvoGunFreeTokenChannel(SkinOwnAndOpenInfo ownedInfo) { }

	// RVA: 0x4E26A1C Offset: 0x4E26A1C VA: 0x4E26A1C
	private int GetPrivilegeTimelineWeight(EvoWeaponType weaponType, int feature) { }

	// RVA: 0x4E26204 Offset: 0x4E26204 VA: 0x4E26204
	private static void FillUpgradeTokenCost(WeaponSkinUpdateItemDesc item, out uint itemId, out ulong ownedCount, out ResourceID icon) { }

	// RVA: 0x4E1DB0C Offset: 0x4E1DB0C VA: 0x4E1DB0C
	public bool CanExchangeRemainToken(uint skinID) { }

	// RVA: 0x4E26B78 Offset: 0x4E26B78 VA: 0x4E26B78
	public void RefreshHaveHadSkinIds() { }

	// RVA: 0x4E27208 Offset: 0x4E27208 VA: 0x4E27208
	public List<WeaponScoreName> GetEVOGunPropertyNameList(uint skinID) { }

	// RVA: 0x4E27698 Offset: 0x4E27698 VA: 0x4E27698
	public string GetEvoGunSkillDescByWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x4E1CC50 Offset: 0x4E1CC50 VA: 0x4E1CC50
	public SuitOpenInfo GetSuitOpenInfoDataFromWeaponSetID(uint weaponSetID) { }

	// RVA: 0x4E277A0 Offset: 0x4E277A0 VA: 0x4E277A0
	public WeaponSkinStat GetWeaponSkinStatByWeaponSetID(uint weaponSetID) { }

	// RVA: 0x4E24CDC Offset: 0x4E24CDC VA: 0x4E24CDC
	public WeaponSkinStat GetWeaponSkinStatByWeaponSkinID(uint weaponSkinID) { }

	// RVA: 0x4E2785C Offset: 0x4E2785C VA: 0x4E2785C
	public void RefreshWeaponSkinStatDict(List<WeaponSkinStat> statList) { }

	// RVA: 0x4E27B60 Offset: 0x4E27B60 VA: 0x4E27B60
	public bool GetWeaponSkinStasBySkinID(uint skinID, out WeaponSkinStat stat) { }

	// RVA: 0x4E27C20 Offset: 0x4E27C20 VA: 0x4E27C20
	public uint GetEvoGunVer2SetIdByVer1SetId(uint ver1SkinId) { }

	// RVA: 0x4E27CE4 Offset: 0x4E27CE4 VA: 0x4E27CE4
	public WeaponSkinFeatureShowStyle GetWeaponSkinFeatureShowStyleByFeature(WeaponSkinFeature feature) { }

	// RVA: 0x4E27E1C Offset: 0x4E27E1C VA: 0x4E27E1C
	public bool GetRightsStateInWeaponSkinStatByFeature(SkinOwnAndOpenInfo info, WeaponSkinStat stat, uint feature) { }

	// RVA: 0x4E27FE8 Offset: 0x4E27FE8 VA: 0x4E27FE8
	public void GetPropertySkillSkinIDInOwned(SkinOwnAndOpenInfo info, out uint weaponSkinIDInProperty, out uint weaponSkinIDInSkill) { }

	// RVA: 0x4E28148 Offset: 0x4E28148 VA: 0x4E28148
	public bool HaveHadEvoGunVer2GtLevel(int level) { }

	// RVA: 0x4E28448 Offset: 0x4E28448 VA: 0x4E28448
	public uint GetCounterByWeaponSetId(uint weaponSetId, uint condition) { }

	// RVA: 0x4E28614 Offset: 0x4E28614 VA: 0x4E28614
	public SkinOwnAndOpenInfo GetNextLevelOwnAndInfoDataBySkinID(uint skinID, bool ChangePrivilegeToOrigin = false) { }

	// RVA: 0x4E286A4 Offset: 0x4E286A4 VA: 0x4E286A4
	public WeaponEntranceDesc GetWeaponEntranceDesc(uint entrance) { }

	// RVA: 0x4E2889C Offset: 0x4E2889C VA: 0x4E2889C
	public bool CheckHaveHadWeaponByWeaponSetID(uint weaponSetID) { }

	// RVA: 0x4E2894C Offset: 0x4E2894C VA: 0x4E2894C
	public void AddWeaponSetToHaveHadSet(uint itemId) { }

	// RVA: 0x4E28A30 Offset: 0x4E28A30 VA: 0x4E28A30
	public bool CheckHaveTheWeaponOrWeaponSet(WeaponSkinData weaponSkinData) { }

	[IDTag(0)]
	// RVA: 0x4E1DCA8 Offset: 0x4E1DCA8 VA: 0x4E1DCA8
	public bool CheckCurrentWeaponHasSpecialGift(uint evoGunVer2SkinID) { }

	[IDTag(1)]
	// RVA: 0x4E28D10 Offset: 0x4E28D10 VA: 0x4E28D10
	public bool CheckCurrentWeaponHasSpecialGift(SkinOwnAndOpenInfo evoGunVer2Info) { }

	// RVA: 0x4E28F80 Offset: 0x4E28F80 VA: 0x4E28F80
	public BaseItemInfo GetGratitudeGiftFromWeaponInfo(SkinOwnAndOpenInfo evoGunVer2SkinInfo) { }

	// RVA: 0x4E29318 Offset: 0x4E29318 VA: 0x4E29318
	public bool CheckCurrentWeaponIsNeverClaimedSpecialGift(SkinOwnAndOpenInfo skininfo) { }

	// RVA: 0x4E28364 Offset: 0x4E28364 VA: 0x4E28364
	public int GetEvoGunLevel(uint weaponSkinID) { }

	// RVA: 0x4E2943C Offset: 0x4E2943C VA: 0x4E2943C
	public void ChangeEvoGunPreviewHitEffectIfNoblood(ref ResourceID resourceId) { }

	// RVA: 0x4E1B2DC Offset: 0x4E1B2DC VA: 0x4E1B2DC
	private void InitFeatureInThisLevel() { }

	// RVA: 0x4E1C048 Offset: 0x4E1C048 VA: 0x4E1C048
	private void InitWeaponSetData() { }

	// RVA: 0x4E1BA84 Offset: 0x4E1BA84 VA: 0x4E1BA84
	private void InitNewMatInfoData() { }

	// RVA: 0x4E1BEF8 Offset: 0x4E1BEF8 VA: 0x4E1BEF8
	private void LoadUpgradeConfig() { }

	// RVA: 0x4E298E4 Offset: 0x4E298E4 VA: 0x4E298E4
	private void BuildEvoGunTabMetaCache() { }

	// RVA: 0x4E1B3F8 Offset: 0x4E1B3F8 VA: 0x4E1B3F8
	private void InitFeatureByCarousel() { }

	// RVA: 0x4E2A4E8 Offset: 0x4E2A4E8 VA: 0x4E2A4E8
	private void UpdateWeaponSkinStat(uint skinId, uint nextSkinId) { }

	// RVA: 0x4E2A5F8 Offset: 0x4E2A5F8 VA: 0x4E2A5F8
	private void UpdateWeaponSkinStatInternal(WeaponSkinStat stat, uint nextSkinId) { }

	// RVA: 0x4E28BFC Offset: 0x4E28BFC VA: 0x4E28BFC
	private bool CheckWeaponSkinUpgradeGratitudeRewardCanClaim(uint weaponset2ID, uint weaponset1Level) { }

	// RVA: 0x4E2A704 Offset: 0x4E2A704 VA: 0x4E2A704
	private void AutoExchangeTokenIfMaxLevelSkin(uint skinId) { }

	// RVA: 0x4E2AAE0 Offset: 0x4E2AAE0 VA: 0x4E2AAE0
	public void GetOpenningSetIds(bool forceRequest = false) { }

	// RVA: 0x4E2AD4C Offset: 0x4E2AD4C VA: 0x4E2AD4C
	public void GetEvoGunTokensOutputSetting() { }

	// RVA: 0x4E2AF34 Offset: 0x4E2AF34 VA: 0x4E2AF34
	private void ValidateEvoGunSortConfig() { }

	// RVA: 0x4E2AF90 Offset: 0x4E2AF90 VA: 0x4E2AF90
	public void UpgradeWeaponSkin(WeaponSkinData skinData) { }

	// RVA: 0x4E27044 Offset: 0x4E27044 VA: 0x4E27044
	private void UpdateWeaponSysUpgradeTips() { }

	// RVA: 0x4E2A868 Offset: 0x4E2A868 VA: 0x4E2A868
	public void ExchangeWeaponSkinUpgradeToken(List<uint> weaponSkinIds, bool flag = false) { }

	// RVA: 0x4E2B314 Offset: 0x4E2B314 VA: 0x4E2B314
	public void RequestGetWeaponSkinStat(bool sendImmediately = false) { }

	// RVA: 0x4E2B510 Offset: 0x4E2B510 VA: 0x4E2B510
	public void RequestChangeWeaponSkinProperty(WeaponSkinStat stat, Action<bool> onCompleted) { }

	// RVA: 0x4E2BD60 Offset: 0x4E2BD60 VA: 0x4E2BD60
	public uint GetNewPrivilegeCountBySkinId(uint skinId) { }

	// RVA: 0x4E2BF84 Offset: 0x4E2BF84 VA: 0x4E2BF84
	public bool CheckIsHasNewPrivilegeByFeatureId(uint featureId) { }

	// RVA: 0x4E2C06C Offset: 0x4E2C06C VA: 0x4E2C06C
	public string CheckIsCustomCDNWeaponSkin(uint skinId) { }

	// RVA: 0x4E2B6F0 Offset: 0x4E2B6F0 VA: 0x4E2B6F0
	private void RequestChangeEvoWeaponSkinProperty(WeaponSkinStat stat, ulong groupId = 0, ulong roomId = 0, Action<bool> onCompleted) { }

	// RVA: 0x4E2BAEC Offset: 0x4E2BAEC VA: 0x4E2BAEC
	private void RequestChangeNotEvoWeaponSkinRights(WeaponSkinStat stat, ulong groupId = 0, ulong roomId = 0, Action<bool> onCompleted) { }

	// RVA: 0x4E2C14C Offset: 0x4E2C14C VA: 0x4E2C14C
	public void RequestGetWeaponEntranceDesc() { }

	// RVA: 0x4E2C388 Offset: 0x4E2C388 VA: 0x4E2C388
	public void RequsestGetWeaponSkinupgradeGratitude(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4E2C5CC Offset: 0x4E2C5CC VA: 0x4E2C5CC
	private void ProcessWeaponSkinUpgradeGratitude(List<WeaponSkinUpgradeGratitude> gratitudeInfoList) { }

	// RVA: 0x4E2C844 Offset: 0x4E2C844 VA: 0x4E2C844
	public void RequestClaimWeaponSkinUpgradeGratitudeReward(SkinOwnAndOpenInfo skinOwnAndOpenInfo) { }

	// RVA: 0x4E2CA5C Offset: 0x4E2CA5C VA: 0x4E2CA5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4E2CCD0 Offset: 0x4E2CCD0 VA: 0x4E2CCD0
	private int <GetWeaponFeatures>b__110_0(int a, int b) { }

	[CompilerGenerated]
	// RVA: 0x4E2CD50 Offset: 0x4E2CD50 VA: 0x4E2CD50
	private void <GetOpenningSetIds>b__169_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E2D0C4 Offset: 0x4E2D0C4 VA: 0x4E2D0C4
	private void <GetEvoGunTokensOutputSetting>b__170_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E2D730 Offset: 0x4E2D730 VA: 0x4E2D730
	private void <RequestGetWeaponSkinStat>b__175_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E2D9E8 Offset: 0x4E2D9E8 VA: 0x4E2D9E8
	private void <RequestGetWeaponEntranceDesc>b__182_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E2DAD4 Offset: 0x4E2DAD4 VA: 0x4E2DAD4
	private void <RequsestGetWeaponSkinupgradeGratitude>b__183_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E2DC1C Offset: 0x4E2DC1C VA: 0x4E2DC1C
	private void <RequestClaimWeaponSkinUpgradeGratitudeReward>b__185_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4E2DD94 Offset: 0x4E2DD94 VA: 0x4E2DD94
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4E2DD9C Offset: 0x4E2DD9C VA: 0x4E2DD9C
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4E2DDA4 Offset: 0x4E2DDA4 VA: 0x4E2DDA4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SortOwnedOrOpenningSkins : IComparer<SkinOwnAndOpenInfo> // TypeDefIndex: 27485
{

	// Fields
	public bool UseOwnedWeight; // 0x10
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x18

	// Methods

	// RVA: 0x4E2DDAC Offset: 0x4E2DDAC VA: 0x4E2DDAC Slot: 4
	public int Compare(SkinOwnAndOpenInfo a, SkinOwnAndOpenInfo b) { }

	// RVA: 0x4E2DF84 Offset: 0x4E2DF84 VA: 0x4E2DF84
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class WSUFeatureComparer : IComparer<int> // TypeDefIndex: 27486
{

	// Fields
	public EWeaponPrivilegeType weaponPrivilegeType; // 0x10
	private Dictionary<uint, WeaponSkinUpgradeInfoData> m_WeaponSkinUpgradeInfo; // 0x18

	// Methods

	// RVA: 0x4E2E014 Offset: 0x4E2E014 VA: 0x4E2E014
	public void .ctor(Dictionary<uint, WeaponSkinUpgradeInfoData> weaponSkinUpgradeInfo) { }

	// RVA: 0x4E2E050 Offset: 0x4E2E050 VA: 0x4E2E050 Slot: 4
	public int Compare(int x, int y) { }

	// RVA: 0x4E2E104 Offset: 0x4E2E104 VA: 0x4E2E104
	private int GetWeight(int feature) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FeatureByCarouselComparer : IComparer<WeaponSkinUpgradeInfoData> // TypeDefIndex: 27487
{

	// Fields
	public EWeaponPrivilegeType weaponType; // 0x10

	// Methods

	// RVA: 0x4E2E204 Offset: 0x4E2E204 VA: 0x4E2E204 Slot: 4
	public int Compare(WeaponSkinUpgradeInfoData x, WeaponSkinUpgradeInfoData y) { }

	// RVA: 0x4E2E33C Offset: 0x4E2E33C VA: 0x4E2E33C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27488
{

	// Fields
	public static readonly UIModelWeaponSkinUpgrader.<>c <>9; // 0x0
	public static Comparison<SkinOwnAndOpenInfo> <>9__124_0; // 0x8
	public static Comparison<WeaponSkinUpgradeConfig> <>9__162_0; // 0x10
	public static Comparison<EvoGunTokensOutputSettingInfo> <>9__170_1; // 0x18

	// Methods

	// RVA: 0x4E2E34C Offset: 0x4E2E34C VA: 0x4E2E34C
	private static void .cctor() { }

	// RVA: 0x4E2E3B0 Offset: 0x4E2E3B0 VA: 0x4E2E3B0
	public void .ctor() { }

	// RVA: 0x4E2E3B8 Offset: 0x4E2E3B8 VA: 0x4E2E3B8
	internal int <TryBuildPrivilegeTimeline>b__124_0(SkinOwnAndOpenInfo left, SkinOwnAndOpenInfo right) { }

	// RVA: 0x4E2E430 Offset: 0x4E2E430 VA: 0x4E2E430
	internal int <BuildEvoGunTabMetaCache>b__162_0(WeaponSkinUpgradeConfig a, WeaponSkinUpgradeConfig b) { }

	// RVA: 0x4E2E45C Offset: 0x4E2E45C VA: 0x4E2E45C
	internal int <GetEvoGunTokensOutputSetting>b__170_1(EvoGunTokensOutputSettingInfo a, EvoGunTokensOutputSettingInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 27489
{

	// Fields
	public uint skinItemId; // 0x10

	// Methods

	// RVA: 0x4E2E488 Offset: 0x4E2E488 VA: 0x4E2E488
	public void .ctor() { }

	// RVA: 0x4E2E490 Offset: 0x4E2E490 VA: 0x4E2E490
	internal bool <GetOwnAndOpenInfoById>b__0(CSVBaseData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 27490
{

	// Fields
	public UIModelWeaponSkinUpgrader <>4__this; // 0x10
	public SkinOwnAndOpenInfo sourceInfo; // 0x18
	public Comparison<int> <>9__1; // 0x20

	// Methods

	// RVA: 0x4E2E52C Offset: 0x4E2E52C VA: 0x4E2E52C
	public void .ctor() { }

	// RVA: 0x4E2E534 Offset: 0x4E2E534 VA: 0x4E2E534
	internal int <TryBuildPrivilegeTimeline>b__1(int left, int right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass172_0 // TypeDefIndex: 27491
{

	// Fields
	public UIModelWeaponSkinUpgrader <>4__this; // 0x10
	public CSUpgradeWeaponSkinReq req; // 0x18
	public UIModelCollection modelCollection; // 0x20
	public WeaponSkinData skinData; // 0x28

	// Methods

	// RVA: 0x4E2E5EC Offset: 0x4E2E5EC VA: 0x4E2E5EC
	public void .ctor() { }

	// RVA: 0x4E2E5F4 Offset: 0x4E2E5F4 VA: 0x4E2E5F4
	internal void <UpgradeWeaponSkin>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass174_0 // TypeDefIndex: 27492
{

	// Fields
	public UIModelWeaponSkinUpgrader <>4__this; // 0x10
	public List<uint> weaponSkinIds; // 0x18

	// Methods

	// RVA: 0x4E2EA50 Offset: 0x4E2EA50 VA: 0x4E2EA50
	public void .ctor() { }

	// RVA: 0x4E2EA58 Offset: 0x4E2EA58 VA: 0x4E2EA58
	internal void <ExchangeWeaponSkinUpgradeToken>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass180_0 // TypeDefIndex: 27493
{

	// Fields
	public UIModelWeaponSkinUpgrader <>4__this; // 0x10
	public WeaponSkinStat stat; // 0x18
	public uint requestSetId; // 0x20
	public Action<bool> onCompleted; // 0x28

	// Methods

	// RVA: 0x4E2EEB4 Offset: 0x4E2EEB4 VA: 0x4E2EEB4
	public void .ctor() { }

	// RVA: 0x4E2EEBC Offset: 0x4E2EEBC VA: 0x4E2EEBC
	internal void <RequestChangeEvoWeaponSkinProperty>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass181_0 // TypeDefIndex: 27494
{

	// Fields
	public UIModelWeaponSkinUpgrader <>4__this; // 0x10
	public WeaponSkinStat stat; // 0x18
	public Action<bool> onCompleted; // 0x20

	// Methods

	// RVA: 0x4E2F678 Offset: 0x4E2F678 VA: 0x4E2F678
	public void .ctor() { }

	// RVA: 0x4E2F680 Offset: 0x4E2F680 VA: 0x4E2F680
	internal void <RequestChangeNotEvoWeaponSkinRights>b__0(HttpErrorCode errorCode, object res) { }
}
