// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponPower : UIBaseModel // TypeDefIndex: 27459
{

	// Fields
	public const uint PropID_WeaponPowerReady = 1;
	public const uint PropID_GetWeaponPowerDesc = 2;
	public const uint PropID_GetWeaponPowerInfo = 4;
	public const uint PropID_ReceiveWeaponPowerTitle = 8;
	public const uint PropID_GetWeaponPowerValueInfo = 16;
	public const uint PropID_GetWeaponPowerLeaderBoardInfo = 32;
	public const uint PropID_GetInheritSeasonWeaponPower = 64;
	public const uint PropID_GetNextTargetLeaderBoardInfo = 128;
	public const uint PropID_WeaponPowerTitleInfoUpdate = 256;
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x20
	private CSWeaponPowerLeaderboardDescRes m_WeaponPowerDesc; // 0x28
	private CSWeaponPowerLeaderboardInfoRes m_WeaponPowerInfo; // 0x30
	private readonly List<WeaponPowerUpdateInfo> m_BRWPUpdateInfoList; // 0x38
	private readonly List<WeaponPowerUpdateInfo> m_CSWPUpdateInfoList; // 0x40
	private readonly Dictionary<uint, WeaponPowerInfo> m_DicBRWeaponPowerValue; // 0x48
	private readonly Dictionary<uint, WeaponPowerInfo> m_DicCSWeaponPowerValue; // 0x50
	private readonly Dictionary<uint, WeaponPowerPlayerTitleInfo> m_DicIdToWeaponPowerTitles; // 0x58
	private readonly Dictionary<Vector4, List<uint>> m_DictWeaponTypeToWeaponID; // 0x60
	private readonly Dictionary<uint, List<uint>> m_DictMatchModeToWeaponTypeID; // 0x68
	private readonly List<uint> m_WeaponPowerNewTitleIDList; // 0x70
	private readonly Dictionary<uint, WeaponPowerPlayerTitleInfo> m_DicWeaponIDToWeaponPowerTitles; // 0x78
	private readonly Dictionary<Vector2Int, AreaLeaderboardCacheInfo> m_DicWPLeaderBoardTypeToInfo; // 0x80
	private Dictionary<string, Dictionary<uint, WeaponPowerLeaderboardDesc>> m_DicRegionToDicWPLeaderboardDesc; // 0x88
	private WeaponPowerLeaderboardSettingsDesc m_LocalPlayerSettingDesc; // 0x90
	private uint m_ReadyFlag; // 0x98
	private bool m_IsWeaponPowerValueListGet; // 0x9C
	private bool m_NeedAutoSelect; // 0x9D
	private static string COUNTRY_TITLE_REWARDTIME; // 0x0
	private static string PROVINCE_TITLE_REWARDTIME; // 0x8
	private static string CITY_TITLE_REWARDTIME; // 0x10
	public const uint BRCS_RANK_LEADERBOARD_SELF_MAX_RANK = 299;
	private StringBuilder m_WeaponPowerRuleStringBuilder; // 0xA0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xA8
	private const uint ALL_STEP_READY = 22;
	private static string INGAME_SHOW_LEADERBOARD_TITLE_FIRST_CLICK; // 0x18
	private KNAKFEPAKCN m_LeaderboardTitleShowReq; // 0xB0
	private Nullable<bool> m_IngameShowLeaderboardTitleFirstClickChatBtn; // 0xB8
	private string IngameShowLeaderboardTitleFirstClickKey; // 0xC0
	private float m_IngameLastShowLeaderboardTitleTime; // 0xC8
	private bool m_HasRefreshedWeaponPowerLeaderBoardInfo; // 0xCC
	private Dictionary<Vector3, uint> m_DicTitleDataToIconTypeList; // 0xD0
	private List<Vector3> m_ListTitleData; // 0xD8

	// Properties
	public bool IngameShowLeaderboardTitleFirstClickChatBtn { get; set; }
	public float IngameLastShowLeaderboardTitleTime { get; }
	private uint ReadyFlag { get; set; }
	public bool IsBrSwitchOpen { get; }
	public bool IsCsSwitchOpen { get; }
	public bool NeedAutoSelect { get; set; }
	public uint WeaponNumLimit { get; }

	// Methods

	// RVA: 0x4DFD83C Offset: 0x4DFD83C VA: 0x4DFD83C
	public bool get_IngameShowLeaderboardTitleFirstClickChatBtn() { }

	// RVA: 0x4DFDA60 Offset: 0x4DFDA60 VA: 0x4DFDA60
	public void set_IngameShowLeaderboardTitleFirstClickChatBtn(bool value) { }

	// RVA: 0x4DFDC84 Offset: 0x4DFDC84 VA: 0x4DFDC84
	public float get_IngameLastShowLeaderboardTitleTime() { }

	// RVA: 0x4DFDCE4 Offset: 0x4DFDCE4 VA: 0x4DFDCE4
	private uint get_ReadyFlag() { }

	// RVA: 0x4DFDD3C Offset: 0x4DFDD3C VA: 0x4DFDD3C
	private void set_ReadyFlag(uint value) { }

	// RVA: 0x4DFDF34 Offset: 0x4DFDF34 VA: 0x4DFDF34
	public bool get_IsBrSwitchOpen() { }

	// RVA: 0x4DFDFC8 Offset: 0x4DFDFC8 VA: 0x4DFDFC8
	public bool get_IsCsSwitchOpen() { }

	// RVA: 0x4DFE05C Offset: 0x4DFE05C VA: 0x4DFE05C
	public bool get_NeedAutoSelect() { }

	// RVA: 0x4DFE0BC Offset: 0x4DFE0BC VA: 0x4DFE0BC
	public void set_NeedAutoSelect(bool value) { }

	// RVA: 0x4DFE124 Offset: 0x4DFE124 VA: 0x4DFE124
	public uint get_WeaponNumLimit() { }

	// RVA: 0x4DFE1A4 Offset: 0x4DFE1A4 VA: 0x4DFE1A4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DFE204 Offset: 0x4DFE204 VA: 0x4DFE204 Slot: 4
	public override void Init() { }

	// RVA: 0x4DFE2D8 Offset: 0x4DFE2D8 VA: 0x4DFE2D8 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4DFE33C Offset: 0x4DFE33C VA: 0x4DFE33C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4DFE5F4 Offset: 0x4DFE5F4 VA: 0x4DFE5F4
	private void ProcessLeaderboardDesc(List<CSWeaponPowerLeaderboardDescRes.RegionDesc> regionDescs) { }

	// RVA: 0x4DFE940 Offset: 0x4DFE940 VA: 0x4DFE940
	private void ProcessNewTitleIDsList(List<WeaponPowerPlayerTitleInfo> weaponPowerPlayerTitleInfoList) { }

	// RVA: 0x4DFEBE8 Offset: 0x4DFEBE8 VA: 0x4DFEBE8
	private void ProcessTitlesDic(List<WeaponPowerPlayerTitleInfo> weaponPowerPlayerTitleInfoList) { }

	// RVA: 0x4DFF1C4 Offset: 0x4DFF1C4 VA: 0x4DFF1C4
	private void ProcessTitlesRewardList() { }

	// RVA: 0x4DFF884 Offset: 0x4DFF884 VA: 0x4DFF884
	private void ProcessWeaponPowerValueData(List<WeaponPowerInfo> brList, List<WeaponPowerInfo> csList) { }

	// RVA: 0x4DFFBE0 Offset: 0x4DFFBE0 VA: 0x4DFFBE0
	private void ProcessIconTypeToTitleDataDic() { }

	// RVA: 0x4DFFDDC Offset: 0x4DFFDDC VA: 0x4DFFDDC
	private void ProcessWeaponTypeToWeaponIDDic(List<WeaponPowerSwitchDesc> weaponPowerSwitchList) { }

	// RVA: 0x4E002F4 Offset: 0x4E002F4 VA: 0x4E002F4
	private void ProcessMatchModeToWeaponTypeDic(uint matchMode, JLKLCBKGBAO weaponData) { }

	// RVA: 0x4E00088 Offset: 0x4E00088 VA: 0x4E00088
	private void ProcessWeaponTypeToWeaponIDDicByModeType(Vector4 typeKey, uint weaponID) { }

	// RVA: 0x4E00748 Offset: 0x4E00748 VA: 0x4E00748
	public bool IsWeaponInWeaponTypeToWeaponIDDic(Vector4 typeKey, uint weaponID) { }

	// RVA: 0x4E008A4 Offset: 0x4E008A4 VA: 0x4E008A4
	private void RefreshWeaponPowerValueList(List<WeaponPowerInfo> wpValueList, bool isBR) { }

	// RVA: 0x4E00B90 Offset: 0x4E00B90 VA: 0x4E00B90
	private void RefreshTitlesDicByNew(List<WeaponPowerPlayerTitleInfo> newTitleList) { }

	// RVA: 0x4E00DA0 Offset: 0x4E00DA0 VA: 0x4E00DA0
	public bool TryRefreshTitleSelectedState() { }

	// RVA: 0x4E01124 Offset: 0x4E01124 VA: 0x4E01124
	public ELeaderBoardTitleRegionType GetWeaponPowerLeaderBoardRegionTypeByID(ulong id, string region) { }

	// RVA: 0x4E0124C Offset: 0x4E0124C VA: 0x4E0124C
	public int SortWeaponPowerPlayerTitleList(WeaponPowerPlayerTitleInfo x, WeaponPowerPlayerTitleInfo y) { }

	// RVA: 0x4E005A8 Offset: 0x4E005A8 VA: 0x4E005A8
	private void SortWeaponTypeList() { }

	// RVA: 0x4E013D4 Offset: 0x4E013D4 VA: 0x4E013D4
	private bool IsInRequestCD(Vector2Int leaderBoardType) { }

	// RVA: 0x4E01574 Offset: 0x4E01574 VA: 0x4E01574
	public WeaponPowerPlayerTitleInfo GetTopNewBRTitle() { }

	// RVA: 0x4E01770 Offset: 0x4E01770 VA: 0x4E01770
	public WeaponPowerPlayerTitleInfo GetSelectedTopBRTitle() { }

	// RVA: 0x4E0190C Offset: 0x4E0190C VA: 0x4E0190C
	public WeaponPowerPlayerTitleInfo GetTopNewCSTitle() { }

	// RVA: 0x4E01B08 Offset: 0x4E01B08 VA: 0x4E01B08
	public WeaponPowerPlayerTitleInfo GetSelectedTopCSTitle() { }

	// RVA: 0x4E01CA4 Offset: 0x4E01CA4 VA: 0x4E01CA4
	private WeaponPowerInfo GetMaxWeaponPowerInfoByWPValuesDic(Dictionary<uint, WeaponPowerInfo> WPValuesDic) { }

	// RVA: 0x4E01EA4 Offset: 0x4E01EA4 VA: 0x4E01EA4
	private bool GetIsBrByTitleIDInConfig(uint titleCfgId) { }

	// RVA: 0x4E01F74 Offset: 0x4E01F74 VA: 0x4E01F74
	public void SetRedDotInProfile() { }

	// RVA: 0x4E02248 Offset: 0x4E02248 VA: 0x4E02248
	private void SetWeaponProficiency() { }

	// RVA: 0x4E02540 Offset: 0x4E02540 VA: 0x4E02540
	private void SetWPLeaderBoardInfoData(Vector2Int leaderBoardType, AccountLeaderboardRes leaderboardRes) { }

	// RVA: 0x4E028C4 Offset: 0x4E028C4 VA: 0x4E028C4
	private void ResetWPLeaderBoardRequestCD(bool isBR, uint weaponID) { }

	// RVA: 0x4E02F08 Offset: 0x4E02F08 VA: 0x4E02F08
	public bool IsReady() { }

	// RVA: 0x4E02FA8 Offset: 0x4E02FA8 VA: 0x4E02FA8
	public bool IsWeaponPowerDescReady() { }

	// RVA: 0x4E03050 Offset: 0x4E03050 VA: 0x4E03050
	public bool IsWeaponLeaderBoardGet() { }

	// RVA: 0x4E03104 Offset: 0x4E03104 VA: 0x4E03104
	public CSWeaponPowerLeaderboardInfoRes GetWeaponPowerInfo() { }

	// RVA: 0x4E0315C Offset: 0x4E0315C VA: 0x4E0315C
	public bool NeedShowSeasonRefreshBtn(uint weaponID, bool isBR) { }

	// RVA: 0x4E03328 Offset: 0x4E03328 VA: 0x4E03328
	public bool CheckCanRefreshLeaderBoard() { }

	// RVA: 0x4E03744 Offset: 0x4E03744 VA: 0x4E03744
	public bool CheckHasNewTitles() { }

	// RVA: 0x4E0393C Offset: 0x4E0393C VA: 0x4E0393C
	public bool CheckCanShowTitleCtrl(uint iconType, ulong expireTime) { }

	// RVA: 0x4E02C58 Offset: 0x4E02C58 VA: 0x4E02C58
	public ulong GetWeaponPowerLeaderBoardId(ELeaderboard.LeaderboardMainType leaderBoardType, ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x4E03AC8 Offset: 0x4E03AC8 VA: 0x4E03AC8
	public uint GetWeaponPowerLeaderBoardSizeByBoardID(ulong subkey) { }

	// RVA: 0x4DFEFD8 Offset: 0x4DFEFD8 VA: 0x4DFEFD8
	public string GetLeaderBoardNameByLeaderBoardID(ulong leaderBoardID, string gameRegion) { }

	// RVA: 0x4E03A64 Offset: 0x4E03A64 VA: 0x4E03A64
	public bool GetIsBrByTitleCfgID(uint titleCfgID) { }

	// RVA: 0x4E03C34 Offset: 0x4E03C34 VA: 0x4E03C34
	public List<WeaponPowerPlayerTitleInfo> GetBRSortedWeaponTitleInfoList() { }

	// RVA: 0x4E03FA0 Offset: 0x4E03FA0 VA: 0x4E03FA0
	public WeaponPowerPlayerTitleInfo GetBRSelectedWeaponTitleInfo() { }

	// RVA: 0x4E04160 Offset: 0x4E04160 VA: 0x4E04160
	public WeaponPowerPlayerTitleInfo GetCSSelectedWeaponTitleInfo() { }

	// RVA: 0x4E04320 Offset: 0x4E04320 VA: 0x4E04320
	public List<WeaponPowerPlayerTitleInfo> GetCSSortedWeaponTitleInfoList() { }

	// RVA: 0x4DFF5D0 Offset: 0x4DFF5D0 VA: 0x4DFF5D0
	public List<WeaponPowerPlayerTitleInfo> GetNewTitlesInfoList() { }

	// RVA: 0x4E046B0 Offset: 0x4E046B0 VA: 0x4E046B0
	public WeaponPowerPlayerTitleInfo GetWeaponPowerInfoInDicWeaponIDToWeaponPowerTitles(uint weaponID) { }

	// RVA: 0x4E0476C Offset: 0x4E0476C VA: 0x4E0476C
	public void SendEventLogByTitleID(uint titleID, bool is_equip = true) { }

	// RVA: 0x4E048D4 Offset: 0x4E048D4 VA: 0x4E048D4
	public ELeaderBoardTitleIconType GetWPIconType(int isBR, int areaType, uint rank) { }

	// RVA: 0x4E04B18 Offset: 0x4E04B18 VA: 0x4E04B18
	public List<uint> GetFilterWeaponIdsList(JAOINJHFCPM matchMode, uint weaponTypeID) { }

	// RVA: 0x4E04EAC Offset: 0x4E04EAC VA: 0x4E04EAC
	public List<uint> GetWeaponPowerNewTitleList() { }

	// RVA: 0x4E05194 Offset: 0x4E05194 VA: 0x4E05194
	public List<WeaponPowerPlayerTitleInfo> GetWeaponPowerNewTitleShowList() { }

	// RVA: 0x4E05800 Offset: 0x4E05800 VA: 0x4E05800
	public uint GetWeaponPowerStartingScore(ulong subkey) { }

	// RVA: 0x4E05958 Offset: 0x4E05958 VA: 0x4E05958
	public List<WeaponPowerTitleInfo> GetSelectedWeaponTitleInfoList() { }

	// RVA: 0x4E05CB0 Offset: 0x4E05CB0 VA: 0x4E05CB0
	public List<WeaponPowerPlayerTitleInfo> GetSelectedWeaponPowerPlayerTitleInfoList() { }

	// RVA: 0x4E05FBC Offset: 0x4E05FBC VA: 0x4E05FBC
	public List<WeaponPowerTitleInfo> GetTcpSelectedWeaponTitleinfoList() { }

	// RVA: 0x4E06360 Offset: 0x4E06360 VA: 0x4E06360
	public uint GetWeaponPowerValueById(uint weaponID, bool isBR) { }

	// RVA: 0x4E06478 Offset: 0x4E06478 VA: 0x4E06478
	public List<LeaderBoardInfo> GetWpLeaderBoardInfoList(Vector2Int WPLeaderBoardType) { }

	// RVA: 0x4E0656C Offset: 0x4E0656C VA: 0x4E0656C
	public uint GetWpLeaderBoardSize(Vector2Int WPLeaderBoardType) { }

	// RVA: 0x4E0664C Offset: 0x4E0664C VA: 0x4E0664C
	public WeaponPowerInfo GetTopWeaponPowerInfo(out bool isBR, out WeaponPowerInfo maxBrInfo, out WeaponPowerInfo maxCsInfo) { }

	// RVA: 0x4E06764 Offset: 0x4E06764 VA: 0x4E06764
	public uint GetWeaponTypeById(uint weaponID) { }

	// RVA: 0x4E0686C Offset: 0x4E0686C VA: 0x4E0686C
	public List<uint> GetWeaponTypeListByMatchMode(uint matchMode) { }

	// RVA: 0x4E06930 Offset: 0x4E06930 VA: 0x4E06930
	public uint GetEquipWeaponSkinIDByInfo(LeaderBoardInfo info, uint weaponID) { }

	// RVA: 0x4E06A58 Offset: 0x4E06A58 VA: 0x4E06A58
	public uint[] GetWeaponPowerValueListTopNumArray(uint weaponID, bool isBR) { }

	// RVA: 0x4E07280 Offset: 0x4E07280 VA: 0x4E07280
	public LeaderBoardInfo GetCSRankSelfData(List<LeaderBoardInfo> list) { }

	// RVA: 0x4E07568 Offset: 0x4E07568 VA: 0x4E07568
	public LeaderBoardInfo GetCSPeakRankSelfData(List<LeaderBoardInfo> list) { }

	// RVA: 0x4E0781C Offset: 0x4E0781C VA: 0x4E0781C
	public LeaderBoardInfo GetBRRankSelfData(List<LeaderBoardInfo> list) { }

	// RVA: 0x4E07ADC Offset: 0x4E07ADC VA: 0x4E07ADC
	public void ResetALLWPLeaderBoardRequestCD() { }

	// RVA: 0x4E07CE8 Offset: 0x4E07CE8 VA: 0x4E07CE8
	public bool IsShowWeaponPowerLeaderBoardPrivacySetting() { }

	// RVA: 0x4E07E14 Offset: 0x4E07E14 VA: 0x4E07E14
	public WeaponPowerTitleInfo GetCurrentPlayerBestTitleByWeaponID(uint weaponID, bool isBR) { }

	// RVA: 0x4E08058 Offset: 0x4E08058 VA: 0x4E08058
	public LeaderBoardInfo GetWpLeaderBoardLastPlayerInfo(Vector2Int WPLeaderBoardType) { }

	// RVA: 0x4E081BC Offset: 0x4E081BC VA: 0x4E081BC
	public ulong GetNextTargetLeaderBoardID(bool isBr, ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x4E0830C Offset: 0x4E0830C VA: 0x4E0830C
	public int GetMainTypeByLeaderBoardID(int leaderBoardID) { }

	// RVA: 0x4E08464 Offset: 0x4E08464 VA: 0x4E08464
	public ELeaderBoardTitleRegionType GetRegionByTitleConfigID(uint titleConfigID) { }

	// RVA: 0x4E08598 Offset: 0x4E08598 VA: 0x4E08598
	public string GetRuleString() { }

	// RVA: 0x4E087F4 Offset: 0x4E087F4 VA: 0x4E087F4
	public void SetWeaponPowerAfterMatch(WeaponPowerUpdateNtf wpUpdateNtf) { }

	// RVA: 0x4E09018 Offset: 0x4E09018 VA: 0x4E09018
	public List<WeaponPowerUpdateInfo> GetWeaponPowerUpdateInfoList(bool isBR) { }

	// RVA: 0x4E09094 Offset: 0x4E09094 VA: 0x4E09094
	public void OnStartMatch() { }

	// RVA: 0x4E09168 Offset: 0x4E09168 VA: 0x4E09168
	public void SetAutoSelectTitle(bool isAlone) { }

	// RVA: 0x4E09244 Offset: 0x4E09244 VA: 0x4E09244
	public void RequestWeaponPowerAllMesage(bool requestDesc = true, bool requestInfo = true, bool requestValue = true, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4E0936C Offset: 0x4E0936C VA: 0x4E0936C
	public void RequestWeaponPowerDesc(bool force = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4E09630 Offset: 0x4E09630 VA: 0x4E09630
	public void RequestWeaponPowerInfo(bool force = false, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x4E09C08 Offset: 0x4E09C08 VA: 0x4E09C08
	public void OnRespondWeaponPowerInfo(CSWeaponPowerLeaderboardInfoRes info, bool isAlone = true) { }

	// RVA: 0x4E09E1C Offset: 0x4E09E1C VA: 0x4E09E1C
	public void RequestReceiveWeaponPowerTitle(List<uint> titleIdsList) { }

	// RVA: 0x4E09940 Offset: 0x4E09940 VA: 0x4E09940
	public void RequestAccountWeaponPowerValueInfo(bool force = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4E0A124 Offset: 0x4E0A124 VA: 0x4E0A124
	public void RequestWeaponPowerLeaderBoard(int mainType = 0, int weaponID = 0, ulong mainKey = 0, ulong leaderBoardID = 0, string region = "", bool force = false, uint pageIndex = 0, uint pageSize = 100, bool getSelf = true, LoadingType loadingType = 0, uint notifyPropID = 32) { }

	// RVA: 0x4E0A54C Offset: 0x4E0A54C VA: 0x4E0A54C
	public void RequestInheritSeasonWeaponPower(uint[] titleIds, uint matchMode) { }

	// RVA: 0x4E0A844 Offset: 0x4E0A844 VA: 0x4E0A844
	public void RequestSetHidePlayerInfo(bool isHide) { }

	// RVA: 0x4E0AAB8 Offset: 0x4E0AAB8 VA: 0x4E0AAB8
	public bool IngameCheckCanShowLeaderboardTitle() { }

	// RVA: 0x4E0ACC8 Offset: 0x4E0ACC8 VA: 0x4E0ACC8
	public void IngameRequestShowLeaderboardTitle(IngameLeaderboardTitleShowType showType, bool isLeaderBoardTitle = true) { }

	// RVA: 0x4E0B07C Offset: 0x4E0B07C VA: 0x4E0B07C
	public void UpdateWeaponPowerValue(WeaponPowerUpdateNtf wpUpdateNtf) { }

	// RVA: 0x4E0B4FC Offset: 0x4E0B4FC VA: 0x4E0B4FC
	public void .ctor() { }

	// RVA: 0x4E0BC98 Offset: 0x4E0BC98 VA: 0x4E0BC98
	private static void .cctor() { }

	// RVA: 0x4E0BD84 Offset: 0x4E0BD84 VA: 0x4E0BD84
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4E0BD8C Offset: 0x4E0BD8C VA: 0x4E0BD8C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4E0BD94 Offset: 0x4E0BD94 VA: 0x4E0BD94
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27447
{

	// Fields
	public static readonly UIModelWeaponPower.<>c <>9; // 0x0
	public static Converter<AccountLeaderboardItem, LeaderBoardInfo> <>9__88_0; // 0x8
	public static Comparison<WeaponPowerInfo> <>9__124_0; // 0x10
	public static Comparison<WeaponPowerUpdateInfo> <>9__136_0; // 0x18
	public static Comparison<WeaponPowerUpdateInfo> <>9__136_1; // 0x20

	// Methods

	// RVA: 0x4E0BD9C Offset: 0x4E0BD9C VA: 0x4E0BD9C
	private static void .cctor() { }

	// RVA: 0x4E0BE00 Offset: 0x4E0BE00 VA: 0x4E0BE00
	public void .ctor() { }

	// RVA: 0x4E0BE08 Offset: 0x4E0BE08 VA: 0x4E0BE08
	internal LeaderBoardInfo <SetWPLeaderBoardInfoData>b__88_0(AccountLeaderboardItem item) { }

	// RVA: 0x4E0BE14 Offset: 0x4E0BE14 VA: 0x4E0BE14
	internal int <GetWeaponPowerValueListTopNumArray>b__124_0(WeaponPowerInfo x, WeaponPowerInfo y) { }

	// RVA: 0x4E0BE3C Offset: 0x4E0BE3C VA: 0x4E0BE3C
	internal int <SetWeaponPowerAfterMatch>b__136_0(WeaponPowerUpdateInfo x, WeaponPowerUpdateInfo y) { }

	// RVA: 0x4E0BE64 Offset: 0x4E0BE64 VA: 0x4E0BE64
	internal int <SetWeaponPowerAfterMatch>b__136_1(WeaponPowerUpdateInfo x, WeaponPowerUpdateInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 27448
{

	// Fields
	public uint titleConfigID; // 0x10

	// Methods

	// RVA: 0x4E0BE8C Offset: 0x4E0BE8C VA: 0x4E0BE8C
	public void .ctor() { }

	// RVA: 0x4E0BE94 Offset: 0x4E0BE94 VA: 0x4E0BE94
	internal bool <GetRegionByTitleConfigID>b__0(WeaponPowerLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass141_0 // TypeDefIndex: 27449
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4E0BEB8 Offset: 0x4E0BEB8 VA: 0x4E0BEB8
	public void .ctor() { }

	// RVA: 0x4E0BEC0 Offset: 0x4E0BEC0 VA: 0x4E0BEC0
	internal void <RequestWeaponPowerDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 27450
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4E0C08C Offset: 0x4E0C08C VA: 0x4E0C08C
	public void .ctor() { }

	// RVA: 0x4E0C094 Offset: 0x4E0C094 VA: 0x4E0C094
	internal void <RequestWeaponPowerInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass144_0 // TypeDefIndex: 27451
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4E0C168 Offset: 0x4E0C168 VA: 0x4E0C168
	public void .ctor() { }

	// RVA: 0x4E0C170 Offset: 0x4E0C170 VA: 0x4E0C170
	internal void <RequestReceiveWeaponPowerTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass145_0 // TypeDefIndex: 27452
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4E0C2D0 Offset: 0x4E0C2D0 VA: 0x4E0C2D0
	public void .ctor() { }

	// RVA: 0x4E0C2D8 Offset: 0x4E0C2D8 VA: 0x4E0C2D8
	internal void <RequestAccountWeaponPowerValueInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 27453
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18
	public Vector2Int WPLeaderBoardType; // 0x20
	public uint notifyPropID; // 0x28
	public int mainType; // 0x2C

	// Methods

	// RVA: 0x4E0C464 Offset: 0x4E0C464 VA: 0x4E0C464
	public void .ctor() { }

	// RVA: 0x4E0C46C Offset: 0x4E0C46C VA: 0x4E0C46C
	internal void <RequestWeaponPowerLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 27454
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18
	public uint matchMode; // 0x20

	// Methods

	// RVA: 0x4E0C67C Offset: 0x4E0C67C VA: 0x4E0C67C
	public void .ctor() { }

	// RVA: 0x4E0C684 Offset: 0x4E0C684 VA: 0x4E0C684
	internal void <RequestInheritSeasonWeaponPower>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 27455
{

	// Fields
	public UIModelWeaponPower <>4__this; // 0x10
	public string cmd; // 0x18
	public bool isHide; // 0x20

	// Methods

	// RVA: 0x4E0C7F0 Offset: 0x4E0C7F0 VA: 0x4E0C7F0
	public void .ctor() { }

	// RVA: 0x4E0C7F8 Offset: 0x4E0C7F8 VA: 0x4E0C7F8
	internal void <RequestSetHidePlayerInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 27456
{

	// Fields
	public WeaponPowerPlayerTitleInfo titleInfo; // 0x10

	// Methods

	// RVA: 0x4E0C8F4 Offset: 0x4E0C8F4 VA: 0x4E0C8F4
	public void .ctor() { }

	// RVA: 0x4E0C8FC Offset: 0x4E0C8FC VA: 0x4E0C8FC
	internal bool <ProcessTitlesDic>b__0(WeaponPowerLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 27457
{

	// Fields
	public WeaponPowerPlayerTitleInfo playerTitleInfo; // 0x10

	// Methods

	// RVA: 0x4E0C934 Offset: 0x4E0C934 VA: 0x4E0C934
	public void .ctor() { }

	// RVA: 0x4E0C93C Offset: 0x4E0C93C VA: 0x4E0C93C
	internal bool <TryRefreshTitleSelectedState>b__0(WeaponPowerTitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 27458
{

	// Fields
	public ELeaderboard.LeaderboardMainType leaderBoardType; // 0x10

	// Methods

	// RVA: 0x4E0C990 Offset: 0x4E0C990 VA: 0x4E0C990
	public void .ctor() { }

	// RVA: 0x4E0C998 Offset: 0x4E0C998 VA: 0x4E0C998
	internal bool <GetWeaponPowerLeaderBoardId>b__0(WeaponPowerLeaderboardInfo x) { }
}
