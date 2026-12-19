// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAreaLeaderBoard : UIBaseModel // TypeDefIndex: 25342
{

	// Fields
	public const uint PropID_AreaLeaderBoardReady = 1;
	public const uint PropID_GetAreaLeaderBoardDesc = 2;
	public const uint PropID_GetAreaInfo = 4;
	public const uint PropID_ReceiveAreaTitle = 8;
	public const uint PropID_GetArea = 16;
	public const uint PropID_GetAreaLeaderBoardInfo = 32;
	public const uint PropID_GetPeakAreaLeaderBoardInfo = 64;
	public const uint PropID_GetCSPeakAreaInfo = 128;
	public const uint PropID_PeakAreaLeaderBoardReady = 256;
	private uint m_ReadyFlag; // 0x1C
	private uint m_PeakReadyFlag; // 0x20
	private const uint ALL_STEP_READY = 6;
	private const uint PEAK_ALL_STEP_READY = 130;
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x28
	private AreaLeaderboardDescRes m_AreaLeaderboardDesc; // 0x30
	private AreaLeaderboardDescRes m_CSPeakAreaLeaderboardDesc; // 0x38
	private AreaLeaderboardInfoWithTitle m_AreaLeaderboardInfo; // 0x40
	private CSPeakAreaLeaderboardInfoWithTitle m_CSPeakAreaLeaderboardInfo; // 0x48
	private readonly List<LeaderboardAreaListDesc> m_ListLocalPlayerAreaDesc; // 0x50
	private readonly Dictionary<uint, LeaderboardAreaListDesc> m_DicLocalPlayerAreaDescDelete; // 0x58
	private AreaLeaderboardSettingDesc m_LocalPlayerSettingDesc; // 0x60
	private Dictionary<string, Dictionary<uint, AreaLeaderboardDesc>> m_DicRegionToDicAreaLeaderboardDesc; // 0x68
	private Dictionary<string, Dictionary<uint, AreaLeaderboardDesc>> m_DicRegionToDicCSPeakAreaLeaderboardDesc; // 0x70
	private readonly Dictionary<ulong, AreaLeaderboardCacheInfo> m_DicLeaderBoardTypeToInfo; // 0x78
	private readonly Dictionary<ulong, AreaLeaderboardCacheInfo> m_DicCSPeakLeaderBoardTypeToInfo; // 0x80
	private readonly Dictionary<Vector2Int, RankingPlayerTitleInfo> m_DicIdToRankTitles; // 0x88
	private readonly Dictionary<Vector2Int, CSPeakPlayerTitleInfo> m_DicIdToCSPeakTitles; // 0x90
	private readonly List<Vector2Int> m_RankNewTitleIDList; // 0x98
	private readonly List<Vector2Int> m_CSPeakNewTitleIDList; // 0xA0
	private readonly Dictionary<uint, LeaderboardAreaListDesc> m_DicAreaCountryIDToCountryDesc; // 0xA8
	private readonly Dictionary<uint, List<LeaderboardAreaListDesc>> m_DicAreaCountryIDToProvinceDesc; // 0xB0
	private readonly Dictionary<uint, List<LeaderboardAreaListDesc>> m_DicAreaProvinceIDToCityDesc; // 0xB8
	private readonly BaseLeaderBoardAreaData m_NextAreaData; // 0xC0
	private BaseLeaderBoardAreaData m_CurAreaData; // 0xC8
	private bool m_SetArea; // 0xD0
	private bool m_ChangeAreaAfterSeasonEnd; // 0xD1
	private Dictionary<Vector3, uint> m_DicTitleDataToIconTypeList; // 0xD8
	private List<Vector3> m_ListTitleData; // 0xE0
	private List<Vector3> m_ListCSPeakTitleData; // 0xE8
	private List<Vector3> m_ListCSPeakRegionTitleData; // 0xF0
	private uint m_NextAreaId; // 0xF8
	private long m_ChooseAreaTime; // 0x100
	private bool m_IsAutoGetCountry; // 0x108
	private bool m_IsAutoGetProvince; // 0x109
	private bool m_IsAutoGetCity; // 0x10A
	private bool m_NeedAutoSelect; // 0x10B
	private bool m_NeedAutoSelectPeak; // 0x10C
	private bool m_IsfirstTitleReceive; // 0x10D
	private bool m_IsCSPeakfirstTitleReceive; // 0x10E
	private bool m_IsSeasonFinalTitleReceive; // 0x10F
	private ELeaderboardDeleteAreaType m_AreaDeleteType; // 0x110
	private bool m_HasRefreshedAreaLeaderBoardInfo; // 0x114
	private bool m_HasRefreshedCSPeakLeaderBoardInfo; // 0x115
	private static string COUNTRY_TITLE_REWARDTIME; // 0x0
	private static string PROVINCE_TITLE_REWARDTIME; // 0x8
	private static string CITY_TITLE_REWARDTIME; // 0x10
	private static string PEAK_REGION_TITLE_REWARDTIME; // 0x18
	private static string PEAK_COUNTRY_TITLE_REWARDTIME; // 0x20
	private static string PEAK_PROVINCE_TITLE_REWARDTIME; // 0x28
	private static string PEAK_CITY_TITLE_REWARDTIME; // 0x30
	public static string PLAYERPREFS_LEADERBOARD1; // 0x38
	public static string PLAYERPREFS_LEADERBOARD2; // 0x40
	public static string PLAYERPREFS_LOCATION; // 0x48
	public static string PLAYERPREFS_TITLE1; // 0x50
	public static string PLAYERPREFS_TITLE2; // 0x58
	public static string PLAYERPREFS_TITLE3; // 0x60

	// Properties
	public bool SetArea { get; set; }
	public bool ChangeAreaAfterSeasonEnd { get; }
	public bool IsSeasonFinalTitleReceive { get; }
	private uint ReadyFlag { get; set; }
	private uint PeakReadyFlag { get; set; }
	public BaseLeaderBoardAreaData CurAreaData { get; }
	public BaseLeaderBoardAreaData NextAreaData { get; }
	public bool NeedSetLocationByPlayer { get; }
	public bool NeedAutoSelect { get; set; }
	public bool NeedAutoSelectPeak { get; set; }
	public bool IsAutoGetCountry { get; }
	public bool IsAutoGetProvince { get; }
	public bool IsAutoGetCity { get; }
	public long ChooseAreaTime { get; }
	public bool IsfirstTitleReceive { get; }
	public bool IsCSPeakfirstTitleReceive { get; }
	public bool IsRankingAreaLeaderBoardOpen { get; }
	public bool IsPeakAreaLeaderBoardOpen { get; }
	public bool IsDeleteAreaTitleUseBeforeArea { get; }

	// Methods

	// RVA: 0x46600FC Offset: 0x46600FC VA: 0x46600FC
	public bool get_SetArea() { }

	// RVA: 0x4660154 Offset: 0x4660154 VA: 0x4660154
	public void set_SetArea(bool value) { }

	// RVA: 0x46601BC Offset: 0x46601BC VA: 0x46601BC
	public bool get_ChangeAreaAfterSeasonEnd() { }

	// RVA: 0x466021C Offset: 0x466021C VA: 0x466021C
	public bool get_IsSeasonFinalTitleReceive() { }

	// RVA: 0x466027C Offset: 0x466027C VA: 0x466027C
	private uint get_ReadyFlag() { }

	// RVA: 0x46602D4 Offset: 0x46602D4 VA: 0x46602D4
	private void set_ReadyFlag(uint value) { }

	// RVA: 0x46604CC Offset: 0x46604CC VA: 0x46604CC
	private uint get_PeakReadyFlag() { }

	// RVA: 0x4660524 Offset: 0x4660524 VA: 0x4660524
	private void set_PeakReadyFlag(uint value) { }

	// RVA: 0x466071C Offset: 0x466071C VA: 0x466071C
	public BaseLeaderBoardAreaData get_CurAreaData() { }

	// RVA: 0x466077C Offset: 0x466077C VA: 0x466077C
	public BaseLeaderBoardAreaData get_NextAreaData() { }

	// RVA: 0x46607DC Offset: 0x46607DC VA: 0x46607DC
	public bool get_NeedSetLocationByPlayer() { }

	// RVA: 0x466083C Offset: 0x466083C VA: 0x466083C
	public bool get_NeedAutoSelect() { }

	// RVA: 0x4660894 Offset: 0x4660894 VA: 0x4660894
	public void set_NeedAutoSelect(bool value) { }

	// RVA: 0x46608F4 Offset: 0x46608F4 VA: 0x46608F4
	public bool get_NeedAutoSelectPeak() { }

	// RVA: 0x466094C Offset: 0x466094C VA: 0x466094C
	public void set_NeedAutoSelectPeak(bool value) { }

	// RVA: 0x46609AC Offset: 0x46609AC VA: 0x46609AC
	public bool get_IsAutoGetCountry() { }

	// RVA: 0x4660A0C Offset: 0x4660A0C VA: 0x4660A0C
	public bool get_IsAutoGetProvince() { }

	// RVA: 0x4660A6C Offset: 0x4660A6C VA: 0x4660A6C
	public bool get_IsAutoGetCity() { }

	// RVA: 0x4660ACC Offset: 0x4660ACC VA: 0x4660ACC
	public long get_ChooseAreaTime() { }

	// RVA: 0x4660B24 Offset: 0x4660B24 VA: 0x4660B24
	public bool get_IsfirstTitleReceive() { }

	// RVA: 0x4660B7C Offset: 0x4660B7C VA: 0x4660B7C
	public bool get_IsCSPeakfirstTitleReceive() { }

	// RVA: 0x4660BD4 Offset: 0x4660BD4 VA: 0x4660BD4
	public bool get_IsRankingAreaLeaderBoardOpen() { }

	// RVA: 0x4660C68 Offset: 0x4660C68 VA: 0x4660C68
	public bool get_IsPeakAreaLeaderBoardOpen() { }

	// RVA: 0x4660CFC Offset: 0x4660CFC VA: 0x4660CFC Slot: 4
	public override void Init() { }

	// RVA: 0x4660D70 Offset: 0x4660D70 VA: 0x4660D70 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4661054 Offset: 0x4661054 VA: 0x4661054 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46610B4 Offset: 0x46610B4 VA: 0x46610B4
	private void ProcessLocalPlayerDataByRegion(RegionLeaderboardAreaDesc regionAreaDesc) { }

	// RVA: 0x4661578 Offset: 0x4661578 VA: 0x4661578
	private void ProcessNewTitleIDsList(List<RankingPlayerTitleInfo> rankPlayerTitleInfoList) { }

	[IDTag(1)]
	// RVA: 0x4661814 Offset: 0x4661814 VA: 0x4661814
	private void ProcessNewCSPeakTitleIDsList(CSGetCSPeakLeaderboardInfoRes info) { }

	[IDTag(0)]
	// RVA: 0x4661994 Offset: 0x4661994 VA: 0x4661994
	private void ProcessNewCSPeakTitleIDsList(List<CSPeakPlayerTitleInfo> titleInfoList) { }

	// RVA: 0x4661CB0 Offset: 0x4661CB0 VA: 0x4661CB0
	private void ProcessLeaderboardDesc(List<RegionAreaLeaderboardDesc> regionDescs) { }

	// RVA: 0x4661FFC Offset: 0x4661FFC VA: 0x4661FFC
	private void ProcessCSPeakAreaLeaderboardDesc(List<RegionAreaLeaderboardDesc> regionDescs) { }

	// RVA: 0x4662348 Offset: 0x4662348 VA: 0x4662348
	private void ProcessAreaDic() { }

	// RVA: 0x4662858 Offset: 0x4662858 VA: 0x4662858
	private void ProcessIconTypeToTitleDataDic() { }

	// RVA: 0x4662C8C Offset: 0x4662C8C VA: 0x4662C8C
	private void ProcessTitlesDic(List<RankingPlayerTitleInfo> rankPlayerTitleInfoList) { }

	[IDTag(1)]
	// RVA: 0x4663210 Offset: 0x4663210 VA: 0x4663210
	private void ProcessCSPeakTitlesDic(CSGetCSPeakLeaderboardInfoRes info) { }

	[IDTag(0)]
	// RVA: 0x4663348 Offset: 0x4663348 VA: 0x4663348
	private void ProcessCSPeakTitlesDic(List<CSPeakPlayerTitleInfo> titleInfoList) { }

	// RVA: 0x4663934 Offset: 0x4663934 VA: 0x4663934
	public ELeaderBoardTitleRegionType GetRegionTypeByTitleCfgId(uint title_cfg_id) { }

	// RVA: 0x4663B38 Offset: 0x4663B38 VA: 0x4663B38
	private void ProcessTitlesRewardList() { }

	// RVA: 0x46641F4 Offset: 0x46641F4 VA: 0x46641F4
	private void ProcessPeakTitlesRewardList() { }

	// RVA: 0x466494C Offset: 0x466494C VA: 0x466494C
	private bool IsInRequestCD(ulong leaderBoardID) { }

	// RVA: 0x4664AE4 Offset: 0x4664AE4 VA: 0x4664AE4
	private bool IsInCSPeakRequestCD(ulong leaderBoardID) { }

	// RVA: 0x4664C7C Offset: 0x4664C7C VA: 0x4664C7C
	private void SetAreaLeaderBoardInfoData(ulong leaderBoardID, AccountLeaderboardRes leaderboardRes, int mainType) { }

	// RVA: 0x46652A8 Offset: 0x46652A8 VA: 0x46652A8
	private void SetCSPeakAreaLeaderBoardInfoData(ulong leaderBoardID, AccountLeaderboardRes leaderboardRes, int mainType) { }

	// RVA: 0x4665A00 Offset: 0x4665A00 VA: 0x4665A00
	private bool HasDeleteAreaInLeaderboardInfo(AreaLeaderboardInfoWithTitle areaLeaderboardInfo) { }

	// RVA: 0x4666018 Offset: 0x4666018 VA: 0x4666018
	private void SetChooseAreaTimeByArea(CSChooseAccountLeaderboardAreaRes areaInfo) { }

	// RVA: 0x4666088 Offset: 0x4666088 VA: 0x4666088
	public void SetCountryProvinceName() { }

	// RVA: 0x4666BF0 Offset: 0x4666BF0 VA: 0x4666BF0
	private void SetNextAreaData() { }

	// RVA: 0x4666D48 Offset: 0x4666D48 VA: 0x4666D48
	private void SetNextAreaDataByDesc(LeaderboardAreaListDesc areaDesc) { }

	// RVA: 0x4666230 Offset: 0x4666230 VA: 0x4666230
	private void ProcessNextAreaDataByAuto() { }

	// RVA: 0x4666370 Offset: 0x4666370 VA: 0x4666370
	private void ProcessCurAreaDataByInfo() { }

	// RVA: 0x4667A80 Offset: 0x4667A80 VA: 0x4667A80
	private void RefreshTitlesDicByNew(List<RankingPlayerTitleInfo> newTitleList) { }

	// RVA: 0x4667E88 Offset: 0x4667E88 VA: 0x4667E88
	private void RefreshCSPeakTitlesDicByNew(List<CSPeakPlayerTitleInfo> newTitleList) { }

	// RVA: 0x46680A0 Offset: 0x46680A0 VA: 0x46680A0
	public bool IsReady() { }

	// RVA: 0x4668148 Offset: 0x4668148 VA: 0x4668148
	public bool IsPeakReady() { }

	// RVA: 0x46681F0 Offset: 0x46681F0 VA: 0x46681F0
	public bool IsAreaLeaderBoardDescReady() { }

	// RVA: 0x4668298 Offset: 0x4668298 VA: 0x4668298
	public bool IsPeakAreaLeaderBoardDescReady() { }

	// RVA: 0x4667614 Offset: 0x4667614 VA: 0x4667614
	public bool IsLeaderBoardInfoGet() { }

	// RVA: 0x4667954 Offset: 0x4667954 VA: 0x4667954
	public bool IsPeakAreaLeaderBoardInfoGet() { }

	// RVA: 0x4668340 Offset: 0x4668340 VA: 0x4668340
	public bool IsPeakAreaLeaderBoardInfoGetWithoutArea() { }

	// RVA: 0x466302C Offset: 0x466302C VA: 0x466302C
	public string GetLeaderBoardNameByLeaderBoardID(ulong leaderBoardID, string gameRegion) { }

	// RVA: 0x4663750 Offset: 0x4663750 VA: 0x4663750
	public string GetPeakAreaLeaderBoardNameByLeaderBoardID(ulong leaderBoardID, string gameRegion) { }

	// RVA: 0x46684F4 Offset: 0x46684F4 VA: 0x46684F4
	public uint GetAreaLeaderBoardStartingScore(ulong subkey) { }

	// RVA: 0x466864C Offset: 0x466864C VA: 0x466864C
	public uint GetCSPeakAreaLeaderBoardStartingScore(ulong subkey) { }

	// RVA: 0x46687A4 Offset: 0x46687A4 VA: 0x46687A4
	public ulong GetAreaLeaderBoardId(ELeaderboard.LeaderboardMainType leaderBoardType, ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x4668BF8 Offset: 0x4668BF8 VA: 0x4668BF8
	public ulong GetPeakAreaLeaderBoardId(ELeaderboard.LeaderboardMainType leaderBoardType, ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x4668F14 Offset: 0x4668F14 VA: 0x4668F14
	public uint GetAreaLeaderBoardSizeByBoardID(ulong subkey) { }

	// RVA: 0x4669080 Offset: 0x4669080 VA: 0x4669080
	public uint GetCSPeakAreaLeaderBoardSizeByBoardID(ulong subkey) { }

	// RVA: 0x4668AC8 Offset: 0x4668AC8 VA: 0x4668AC8
	public ELeaderBoardTitleRegionType GetAreaLeaderBoardRegionTypeByID(ulong id, string region) { }

	// RVA: 0x46658D8 Offset: 0x46658D8 VA: 0x46658D8
	public ELeaderBoardTitleRegionType GetPeakAreaLeaderBoardRegionTypeByID(ulong id, string region) { }

	// RVA: 0x46691E4 Offset: 0x46691E4 VA: 0x46691E4
	public List<LeaderBoardInfo> GetAreaLeaderBoardInfoList(ulong leaderBoardID) { }

	// RVA: 0x46692D8 Offset: 0x46692D8 VA: 0x46692D8
	public List<LeaderBoardInfo> GetCSPeakAreaLeaderBoardInfoList(ulong leaderBoardID) { }

	// RVA: 0x46693CC Offset: 0x46693CC VA: 0x46693CC
	public LeaderBoardInfo GetAreaLeaderBoardSelfInfo(ulong leaderBoardID) { }

	// RVA: 0x46694C0 Offset: 0x46694C0 VA: 0x46694C0
	public LeaderBoardInfo GetCSPeakAreaLeaderBoardSelfInfo(ulong leaderBoardID) { }

	// RVA: 0x46695B4 Offset: 0x46695B4 VA: 0x46695B4
	public uint GetAreaLeaderBoardSize(ulong leaderBoardID) { }

	// RVA: 0x4669694 Offset: 0x4669694 VA: 0x4669694
	public uint GetCSPeakAreaLeaderBoardSize(ulong leaderBoardID) { }

	// RVA: 0x4667CCC Offset: 0x4667CCC VA: 0x4667CCC
	public ELeaderboard.LeaderboardMainType GetLeaderboardMainTypeByTitleCfgID(uint titleCfgID) { }

	// RVA: 0x4669774 Offset: 0x4669774 VA: 0x4669774
	public bool GetIsBrByTitleCfgID(uint titleCfgID) { }

	// RVA: 0x46697D8 Offset: 0x46697D8 VA: 0x46697D8
	private bool GetIsBrByTitleIDInConfig(uint titleCfgId) { }

	// RVA: 0x4669900 Offset: 0x4669900 VA: 0x4669900
	public bool CheckCanRefreshLeaderBoard() { }

	// RVA: 0x4669D30 Offset: 0x4669D30 VA: 0x4669D30
	public bool CheckCanRefreshCSPeakLeaderBoard() { }

	// RVA: 0x4665EDC Offset: 0x4665EDC VA: 0x4665EDC
	public LeaderboardAreaListDesc GetDeleteLeaderboardAreaListDesc(uint areaID) { }

	// RVA: 0x46683E0 Offset: 0x46683E0 VA: 0x46683E0
	public string GetRealTitleRegionName(uint areaID, string areaName) { }

	// RVA: 0x466A1F4 Offset: 0x466A1F4 VA: 0x466A1F4
	public void ResetALLLeaderBoardRequestCD() { }

	// RVA: 0x466A3C8 Offset: 0x466A3C8 VA: 0x466A3C8
	public void ResetCSPeakLeaderBoardRequestCD() { }

	// RVA: 0x466A554 Offset: 0x466A554 VA: 0x466A554
	public void ResetLeaderBoardRequestCD(bool isBR) { }

	// RVA: 0x466A70C Offset: 0x466A70C VA: 0x466A70C
	public void SetDeleteAreaType(CSGetAreaLeaderboardInfoRes infos) { }

	// RVA: 0x46661CC Offset: 0x46661CC VA: 0x46661CC
	public bool IsCurAreaDelete() { }

	// RVA: 0x466A160 Offset: 0x466A160 VA: 0x466A160
	public bool get_IsDeleteAreaTitleUseBeforeArea() { }

	// RVA: 0x466A7B4 Offset: 0x466A7B4 VA: 0x466A7B4
	private void SetLeaderBoarListByArea(CSChooseAccountLeaderboardAreaRes info) { }

	// RVA: 0x466630C Offset: 0x466630C VA: 0x466630C
	public bool IsAutoLocateOpen() { }

	// RVA: 0x46671A4 Offset: 0x46671A4 VA: 0x46671A4
	public void GetAutoLocationInfo(string city, string subdivision) { }

	// RVA: 0x46676C0 Offset: 0x46676C0 VA: 0x46676C0
	public bool SetCurAreaDataByLeaderBoardAreaId(ulong subkey, BaseLeaderBoardAreaData areaData) { }

	// RVA: 0x466B014 Offset: 0x466B014 VA: 0x466B014
	public void SetChooseAreaInfo(CSGetAreaLeaderboardInfoRes info) { }

	// RVA: 0x466B08C Offset: 0x466B08C VA: 0x466B08C
	public void ResetSetChooseAreaInfo() { }

	// RVA: 0x4665D0C Offset: 0x4665D0C VA: 0x4665D0C
	public AreaLeaderboardDesc GetAreaLeaderboardDesc(ulong subkey) { }

	// RVA: 0x466B0F0 Offset: 0x466B0F0 VA: 0x466B0F0
	public bool IsCurRegionTypeHide(ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x466B208 Offset: 0x466B208 VA: 0x466B208
	public List<LeaderboardAreaListDesc> GetCountryAreaDescList() { }

	// RVA: 0x466B2B4 Offset: 0x466B2B4 VA: 0x466B2B4
	public List<LeaderboardAreaListDesc> GetProvinceAreaDescListByCountryID(uint countryID) { }

	// RVA: 0x466B39C Offset: 0x466B39C VA: 0x466B39C
	public List<LeaderboardAreaListDesc> GetCityAreaListByProvinceID(uint provinceID) { }

	// RVA: 0x466B484 Offset: 0x466B484 VA: 0x466B484
	public bool HasProvinceAreaDescByCountryID(uint countryID) { }

	// RVA: 0x466B530 Offset: 0x466B530 VA: 0x466B530
	public bool HasCityAreaDescByProvinceID(uint provinceID) { }

	// RVA: 0x466B5DC Offset: 0x466B5DC VA: 0x466B5DC
	public RankingPlayerTitleInfo GetTopNewBRTitle() { }

	// RVA: 0x466B934 Offset: 0x466B934 VA: 0x466B934
	public RankingPlayerTitleInfo GetSelectedTopBRTitle() { }

	// RVA: 0x466BB10 Offset: 0x466BB10 VA: 0x466BB10
	public RankingPlayerTitleInfo GetTopNewCSTitle() { }

	// RVA: 0x466BD0C Offset: 0x466BD0C VA: 0x466BD0C
	public CSPeakPlayerTitleInfo GetTopNewCSPeakTitle() { }

	// RVA: 0x466C0BC Offset: 0x466C0BC VA: 0x466C0BC
	public RankingPlayerTitleInfo GetSelectedTopCSTitle() { }

	// RVA: 0x466C258 Offset: 0x466C258 VA: 0x466C258
	public CSPeakPlayerTitleInfo GetSelectedTopCSPeakTitle() { }

	// RVA: 0x466C434 Offset: 0x466C434 VA: 0x466C434
	public RankingPlayerTitleInfo GetBRSelectedRankTitleInfo() { }

	// RVA: 0x466C5F4 Offset: 0x466C5F4 VA: 0x466C5F4
	public RankingPlayerTitleInfo GetCSSelectedRankTitleInfo() { }

	// RVA: 0x466B7D8 Offset: 0x466B7D8 VA: 0x466B7D8
	public int SortRankPlayerTitleList(RankingPlayerTitleInfo x, RankingPlayerTitleInfo y) { }

	// RVA: 0x466BF08 Offset: 0x466BF08 VA: 0x466BF08
	public int SortCSPeakPlayerTitleList(CSPeakPlayerTitleInfo x, CSPeakPlayerTitleInfo y) { }

	// RVA: 0x466C7B4 Offset: 0x466C7B4 VA: 0x466C7B4
	public CSPeakPlayerTitleInfo GetCSSelectedPeakTitleInfo() { }

	// RVA: 0x466C974 Offset: 0x466C974 VA: 0x466C974
	public void SetRedDotInProfile() { }

	// RVA: 0x466CC48 Offset: 0x466CC48 VA: 0x466CC48
	public void SetPeakRedDotInProfile() { }

	// RVA: 0x466CF1C Offset: 0x466CF1C VA: 0x466CF1C
	public List<RankingTitleInfo> GetTcpSelectedRankTitleinfoList() { }

	// RVA: 0x466D300 Offset: 0x466D300 VA: 0x466D300
	public List<CSPeakTitleInfo> GetTcpSelectedCSPeakTitleInfoList() { }

	// RVA: 0x466D6E4 Offset: 0x466D6E4 VA: 0x466D6E4
	public List<RankingTitleInfo> GetSelectedRankTitleInfoList() { }

	// RVA: 0x466D9FC Offset: 0x466D9FC VA: 0x466D9FC
	public List<CSPeakTitleInfo> GetSelectedCSPeakTitleInfoList() { }

	// RVA: 0x466DD14 Offset: 0x466DD14 VA: 0x466DD14
	public List<RankingPlayerTitleInfo> GetSelectedRankPlayerTitleInfoList() { }

	// RVA: 0x466E014 Offset: 0x466E014 VA: 0x466E014
	public List<CSPeakPlayerTitleInfo> GetSelectedCSPeakPlayerTitleInfoList() { }

	// RVA: 0x466E314 Offset: 0x466E314 VA: 0x466E314
	public List<RankingPlayerTitleInfo> GetBRSortedRankingTitleInfoList() { }

	// RVA: 0x466E680 Offset: 0x466E680 VA: 0x466E680
	public List<RankingPlayerTitleInfo> GetCSSortedRankingTitleInfoList() { }

	// RVA: 0x466E9E8 Offset: 0x466E9E8 VA: 0x466E9E8
	public List<CSPeakPlayerTitleInfo> GetCSSortedPeakRankingTitleInfoList() { }

	// RVA: 0x466ED40 Offset: 0x466ED40 VA: 0x466ED40
	public int SortRankingPlayerTitleList(RankingPlayerTitleInfo x, RankingPlayerTitleInfo y) { }

	// RVA: 0x466EE9C Offset: 0x466EE9C VA: 0x466EE9C
	public int SortPeakPlayerTitleList(CSPeakPlayerTitleInfo x, CSPeakPlayerTitleInfo y) { }

	// RVA: 0x4663F40 Offset: 0x4663F40 VA: 0x4663F40
	public List<RankingPlayerTitleInfo> GetNewTitlesInfoList() { }

	// RVA: 0x4664698 Offset: 0x4664698 VA: 0x4664698
	public List<CSPeakPlayerTitleInfo> GetCSPeakNewTitlesInfoList() { }

	// RVA: 0x466F020 Offset: 0x466F020 VA: 0x466F020
	public ELeaderBoardTitleIconType GetTitleIconType(int isBR, int areaType, uint rank) { }

	// RVA: 0x466F2A4 Offset: 0x466F2A4 VA: 0x466F2A4
	public bool CheckHasNewTitles() { }

	// RVA: 0x466F49C Offset: 0x466F49C VA: 0x466F49C
	public bool CheckHasNewPeakTitles() { }

	// RVA: 0x466F694 Offset: 0x466F694 VA: 0x466F694
	public List<CSReceiveLeaderboardTitleReq.ReceiveLeaderboardTypeTitle> GetRankingNewTitleList() { }

	// RVA: 0x466FC3C Offset: 0x466FC3C VA: 0x466FC3C
	public List<CSReceiveLeaderboardTitleReq.ReceiveLeaderboardTypeTitle> GetCSPeakNewTitleList() { }

	// RVA: 0x4670094 Offset: 0x4670094 VA: 0x4670094
	public List<RankingPlayerTitleInfo> GetRankingNewTitleShowList() { }

	// RVA: 0x467072C Offset: 0x467072C VA: 0x467072C
	public List<CSPeakPlayerTitleInfo> GetCSPeakNewTitleShowList() { }

	// RVA: 0x4670C3C Offset: 0x4670C3C VA: 0x4670C3C
	public bool TryRefreshTitleSelectedState() { }

	// RVA: 0x4670F80 Offset: 0x4670F80 VA: 0x4670F80
	public bool TryRefreshPeakTitleSelectedState() { }

	// RVA: 0x46712C4 Offset: 0x46712C4 VA: 0x46712C4
	public void SetAutoSelectTitle(bool isAlone) { }

	// RVA: 0x467141C Offset: 0x467141C VA: 0x467141C
	public void SetAutoSelectPeakTitle(bool isAlone) { }

	// RVA: 0x4671574 Offset: 0x4671574 VA: 0x4671574
	public bool CheckCanShowTitleCtrl(uint iconType, ulong expireTime) { }

	// RVA: 0x4671638 Offset: 0x4671638 VA: 0x4671638
	public void RequestAreaAllMesage(bool requestDesc = true, bool requestInfo = true, HttpManager.EHttpChannel channel = 0, bool requestCSPeakInfo = true) { }

	// RVA: 0x46717A0 Offset: 0x46717A0 VA: 0x46717A0
	public void RequestAreaLeaderBoardDesc(bool force = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4671A64 Offset: 0x4671A64 VA: 0x4671A64
	public void RequestAreaLeaderBoardInfo(bool force = false, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x467201C Offset: 0x467201C VA: 0x467201C
	public void OnRespondAreaLeaderBoardInfo(AreaLeaderboardInfoWithTitle info, bool isAlone = true) { }

	// RVA: 0x4671D40 Offset: 0x4671D40 VA: 0x4671D40
	public void RequestCSPeakAreaLeaderBoardInfo(bool force = false, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x46721C4 Offset: 0x46721C4 VA: 0x46721C4
	public void OnRespondCSPeakLeaderBoardInfo(CSGetCSPeakLeaderboardInfoRes info, bool isAlone = true) { }

	// RVA: 0x4672374 Offset: 0x4672374 VA: 0x4672374
	public void RequestReceiveAreaTitle(List<CSReceiveLeaderboardTitleReq.ReceiveLeaderboardTypeTitle> receiveTitles) { }

	// RVA: 0x467265C Offset: 0x467265C VA: 0x467265C
	public void RequestChooseArea(uint areaID) { }

	// RVA: 0x4672964 Offset: 0x4672964 VA: 0x4672964
	public void RequestAreaLeaderBoard(int mainType = 0, ulong mainKey = 0, ulong leaderBoardID = 0, string region = "", bool force = false, uint pageIndex = 0, uint pageSize = 100, bool getSelf = true, LoadingType loadingType = 0, uint notifyPropID = 32) { }

	// RVA: 0x4672DA8 Offset: 0x4672DA8 VA: 0x4672DA8
	public void .ctor() { }

	// RVA: 0x4673710 Offset: 0x4673710 VA: 0x4673710
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4673A70 Offset: 0x4673A70 VA: 0x4673A70
	private bool <SetNextAreaData>b__131_0(LeaderboardAreaListDesc x) { }

	// RVA: 0x4673A94 Offset: 0x4673A94 VA: 0x4673A94
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4673A9C Offset: 0x4673A9C VA: 0x4673A9C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass118_0 // TypeDefIndex: 25327
{

	// Fields
	public RankingPlayerTitleInfo titleInfo; // 0x10

	// Methods

	// RVA: 0x4673AA4 Offset: 0x4673AA4 VA: 0x4673AA4
	public void .ctor() { }

	// RVA: 0x4673AAC Offset: 0x4673AAC VA: 0x4673AAC
	internal bool <ProcessTitlesDic>b__0(AreaLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 25328
{

	// Fields
	public CSPeakPlayerTitleInfo titleInfo; // 0x10

	// Methods

	// RVA: 0x4673AE4 Offset: 0x4673AE4 VA: 0x4673AE4
	public void .ctor() { }

	// RVA: 0x4673AEC Offset: 0x4673AEC VA: 0x4673AEC
	internal bool <ProcessCSPeakTitlesDic>b__0(AreaLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 25329
{

	// Fields
	public uint title_cfg_id; // 0x10

	// Methods

	// RVA: 0x4673B24 Offset: 0x4673B24 VA: 0x4673B24
	public void .ctor() { }

	// RVA: 0x4673B2C Offset: 0x4673B2C VA: 0x4673B2C
	internal bool <GetRegionTypeByTitleCfgId>b__0(AreaLeaderboardTitleDesc x) { }

	// RVA: 0x4673B50 Offset: 0x4673B50 VA: 0x4673B50
	internal bool <GetRegionTypeByTitleCfgId>b__1(AreaLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 25330
{

	// Fields
	public ELeaderboard.LeaderboardMainType leaderBoardType; // 0x10

	// Methods

	// RVA: 0x4673B74 Offset: 0x4673B74 VA: 0x4673B74
	public void .ctor() { }

	// RVA: 0x4673B7C Offset: 0x4673B7C VA: 0x4673B7C
	internal bool <GetAreaLeaderBoardId>b__0(AreaLeaderboardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass149_0 // TypeDefIndex: 25331
{

	// Fields
	public ELeaderboard.LeaderboardMainType leaderBoardType; // 0x10

	// Methods

	// RVA: 0x4673BA0 Offset: 0x4673BA0 VA: 0x4673BA0
	public void .ctor() { }

	// RVA: 0x4673BA8 Offset: 0x4673BA8 VA: 0x4673BA8
	internal bool <GetPeakAreaLeaderBoardId>b__0(AreaLeaderboardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass160_0 // TypeDefIndex: 25332
{

	// Fields
	public uint titleCfgID; // 0x10

	// Methods

	// RVA: 0x4673BCC Offset: 0x4673BCC VA: 0x4673BCC
	public void .ctor() { }

	// RVA: 0x4673BD4 Offset: 0x4673BD4 VA: 0x4673BD4
	internal bool <GetLeaderboardMainTypeByTitleCfgID>b__0(AreaLeaderboardTitleDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass176_0 // TypeDefIndex: 25333
{

	// Fields
	public string areaCode; // 0x10
	public Predicate<string> <>9__0; // 0x18

	// Methods

	// RVA: 0x4673BF8 Offset: 0x4673BF8 VA: 0x4673BF8
	public void .ctor() { }

	// RVA: 0x4673C00 Offset: 0x4673C00 VA: 0x4673C00
	internal bool <GetAutoLocationInfo>b__0(string x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 25334
{

	// Fields
	public RankingPlayerTitleInfo playerTitleInfo; // 0x10

	// Methods

	// RVA: 0x4673C20 Offset: 0x4673C20 VA: 0x4673C20
	public void .ctor() { }

	// RVA: 0x4673C28 Offset: 0x4673C28 VA: 0x4673C28
	internal bool <TryRefreshTitleSelectedState>b__0(RankingTitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass221_0 // TypeDefIndex: 25335
{

	// Fields
	public CSPeakPlayerTitleInfo playerTitleInfo; // 0x10

	// Methods

	// RVA: 0x4673C60 Offset: 0x4673C60 VA: 0x4673C60
	public void .ctor() { }

	// RVA: 0x4673C68 Offset: 0x4673C68 VA: 0x4673C68
	internal bool <TryRefreshPeakTitleSelectedState>b__0(CSPeakTitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass226_0 // TypeDefIndex: 25336
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4673CA0 Offset: 0x4673CA0 VA: 0x4673CA0
	public void .ctor() { }

	// RVA: 0x4673CA8 Offset: 0x4673CA8 VA: 0x4673CA8
	internal void <RequestAreaLeaderBoardDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass227_0 // TypeDefIndex: 25337
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4673ED0 Offset: 0x4673ED0 VA: 0x4673ED0
	public void .ctor() { }

	// RVA: 0x4673ED8 Offset: 0x4673ED8 VA: 0x4673ED8
	internal void <RequestAreaLeaderBoardInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass229_0 // TypeDefIndex: 25338
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4673FA4 Offset: 0x4673FA4 VA: 0x4673FA4
	public void .ctor() { }

	// RVA: 0x4673FAC Offset: 0x4673FAC VA: 0x4673FAC
	internal void <RequestCSPeakAreaLeaderBoardInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass231_0 // TypeDefIndex: 25339
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4674078 Offset: 0x4674078 VA: 0x4674078
	public void .ctor() { }

	// RVA: 0x4674080 Offset: 0x4674080 VA: 0x4674080
	internal void <RequestReceiveAreaTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass232_0 // TypeDefIndex: 25340
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x46741F4 Offset: 0x46741F4 VA: 0x46741F4
	public void .ctor() { }

	// RVA: 0x46741FC Offset: 0x46741FC VA: 0x46741FC
	internal void <RequestChooseArea>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 25341
{

	// Fields
	public UIModelAreaLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18
	public int mainType; // 0x20
	public ulong leaderBoardID; // 0x28
	public uint notifyPropID; // 0x30

	// Methods

	// RVA: 0x4674560 Offset: 0x4674560 VA: 0x4674560
	public void .ctor() { }

	// RVA: 0x4674568 Offset: 0x4674568 VA: 0x4674568
	internal void <RequestAreaLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}
