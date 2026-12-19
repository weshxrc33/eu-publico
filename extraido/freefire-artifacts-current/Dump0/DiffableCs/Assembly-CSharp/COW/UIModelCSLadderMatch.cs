// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelCSLadderMatch : UIBaseModel // TypeDefIndex: 25769
{

	// Fields
	public const string FIRST_TIME_ENTER_CS_RANK_KEY = "FirstTimeEnterCSRank";
	private Dictionary<ulong, CSLadderSeasonStatsInfo> m_DictCSLadderSeasonInfo; // 0x20
	private Dictionary<ulong, CSLadderSeasonStatsInfo> m_DictCSLifeSeasonInfo; // 0x28
	private Dictionary<ulong, CSLadderSeasonStatsInfo> m_DictCSCommonSeasonInfo; // 0x30
	private Dictionary<ulong, CDTimeData> m_CSLadderInfoClickDic; // 0x38
	private Dictionary<ulong, CDTimeData> m_CSLadderCommonInfoClickDic; // 0x40
	private Dictionary<ulong, CDTimeData> m_CSLadderLifeInfoClickDic; // 0x48
	private Dictionary<ulong, CDTimeData> m_CSLadderRankingProfileClickDic; // 0x50
	private Dictionary<ulong, CSLadderRankInfo> m_CsLadderRankInfo; // 0x58
	private Dictionary<uint, CSRankTopAwardsDesc> m_CSRankTopAwardDic; // 0x60
	private Dictionary<uint, List<RankMasterLevel>> m_CSRankMasterLevelDic; // 0x68
	public List<RankingWinPassDesc> CSRankingWinPassDescs; // 0x70
	public List<RankingWinPassDesc> NextSeasonCSRankingWinPassDescs; // 0x78
	public List<CSRankingMultiModeBonusDesc> CSRankingCrossModeBonusList; // 0x80
	private CDTimeData rankinfoclick; // 0x88
	private int m_CSPlayerRankingSeasonStatsDelta; // 0x90
	private int m_CSPlayerRankInfoDelat; // 0x94
	private CSLadderSeasonStatsInfo m_CSLadderSeasonInfo; // 0x98
	private List<uint> m_AwardsExhibitIDList; // 0xA0
	private List<uint> m_ExchangeExhibitIDlist; // 0xA8
	private uint m_InitRank; // 0xB0
	private uint m_LeaderBoardSize; // 0xB4
	public uint MaxCSLadderRank; // 0xB8
	public uint MinCSLadderRank; // 0xBC
	public bool IsNeedCSRankMapping; // 0xC0
	private List<LadderLevelData> m_CSLadderLevelDataList; // 0xC8
	private List<int> m_CSRankListForGroupRecruit; // 0xD0
	private List<int> m_CSMaxRankListForGroupRecruit; // 0xD8
	private List<LadderLevelData> m_CSExhibitLevelDataList; // 0xE0
	private Dictionary<int, int> m_CSRankMappingDic; // 0xE8
	private Dictionary<int, int> m_CSUpBoundRankMappingDic; // 0xF0
	private Dictionary<int, LeaderboardItemSimple> m_CSLeaderboardPosDic; // 0xF8
	public uint CSFirstHasRewardRank; // 0x100
	public uint CSMinHeriocRank; // 0x104
	public uint CSMinMasterRank; // 0x108
	public bool IsCSRankAnimationOpen; // 0x10C
	public uint CSMinRankSort; // 0x110
	private bool m_IsPendingCSRankingConfigRequest; // 0x114
	public uint CurShowCSSpecialMissionID; // 0x118
	public const string KEYSHOWCSSPECIALMISSIONTIP = "Key_ShowCSSpecialMissionTip";
	public ELadderRankStages CSCrossModeBannerShowStage; // 0x11C
	public uint CacheCSPeakRankPos; // 0x120
	public uint CurCSPeakRankPos; // 0x124
	private const string CSFIGHTCOUNT = "CSFIGHTCOUNT_";
	private const string CSNEWTAGCOUNT = "CSNEWTAGCOUNT_";
	private int m_CSFightCount; // 0x128
	private int m_CSNewTagCount; // 0x12C
	private uint m_MultiMapBuff; // 0x130
	private bool m_HasMultiMapBuff; // 0x134
	private bool m_HasMultiMapBuffGroup; // 0x135
	private bool m_MultiMapBuffInit; // 0x136
	private List<MapOpeningInfo> m_CurCsrankOpeningInfo; // 0x138
	private Dictionary<uint, CSProtectionDesc> m_CSProtectionConfig; // 0x140
	private Dictionary<uint, uint> m_CSMapProtectionNum; // 0x148
	public const string SHOW_CS_SEASON_TIPS = "Cs_Season_Restart_tips";
	public const string SHOW_CS_SEASON_END_TIPS = "Cs_Season_End_tips";
	public bool HasUnlockRewardClaimed; // 0x150
	private Dictionary<uint, LadderLevelData> m_CSLadderLevelDataDic; // 0x158
	private uint m_MaxRankSortwithFirstReward; // 0x160
	private CSLadderRankInfo m_CurrentCSRankInfo; // 0x168
	private CSLadderRankInfo m_OffSeasonDisplayCSRankInfo; // 0x170
	public CSRankingInfo LastSeasonRankInfo; // 0x178
	public List<LadderLevelData> CSRankUpRewardList; // 0x180
	public int LastPeakRankPos; // 0x188
	private CSGetCurrentOrRecentCSRankingSeasonConfigRes m_CurrentOrRecentCsRankingSeasonConfig; // 0x190
	private CSGetCurrentOrRecentCSRankingSeasonConfigRes m_NextCsRankingSeasonConfig; // 0x198
	private uint m_NextCSRankingSeasonID; // 0x1A0
	private float m_NextCSSeasonConfigRequestTime; // 0x1A4
	private List<LeaderBoardInfo> m_LeaderBoardRegionList; // 0x1A8
	private List<LeaderBoardInfo> m_LadderBoardFriendList; // 0x1B0
	private List<LeaderBoardInfo> m_CSFriendDailyList; // 0x1B8
	private LeaderBoardInfo m_PlayerLeaderBoardRegion; // 0x1C0
	private LeaderBoardInfo m_PlayerLeaderBoardFriend; // 0x1C8
	private float m_NextReqLeadderBoardTime; // 0x1D0
	private float m_NextReqFriendBoardTime; // 0x1D4
	private float m_NextReqCSRankTaskInfoTime; // 0x1D8
	private ulong m_CSLadderFriendCacheDay; // 0x1E0
	private double m_CSPeakRankThreshold; // 0x1E8
	private double LastPeakRankThreshold; // 0x1F0
	public bool isLastReachPeakRank; // 0x1F8
	public const uint PropID_CSSeasonStatsRefresh = 2;
	public const uint PropID_CSRankInfoRefreshed = 4;
	public const uint PropID_CSRankSeasonInfoRefreshed = 8;
	public const uint PropID_CSLifeSeasonStatsRefresh = 16;
	public const uint PropID_CSCommonSeasonStatsRefresh = 32;
	public const uint PropID_CSRankingStatsRefresh = 64;
	public const uint PropID_CSLeaderBoardFriend = 128;
	public const uint PropID_CSLeaderBoardScore = 256;
	public const uint PropID_CSPeakRankPosRefresh = 512;
	public const uint PropID_CSResetMatchRewardClaimSuccess = 1024;
	public const uint PropID_CSRankingTaskInfoRefreshed = 2048;
	public const uint PropID_CSWinPassRewardClaimSuccess = 4096;
	public const uint PropID_CSGrandmasterPositionUpdate = 8192;
	public const uint PropID_CSGrandmasterRequestReady = 16384;
	public const uint PropID_ForceRefreshUIAfterRefreshBonus = 32768;
	public const uint PropID_CSRankMasterLevelReady = 65536;
	private List<CSRankingTaskInfo> m_CSRankingDailyTaskInfoList; // 0x200
	private bool m_CSHasNewMapProtection; // 0x208
	private uint m_CSNewMapId; // 0x20C
	private uint m_CSNewMapMaxCount; // 0x210
	public bool HasFinishCSDailyFirstWinTask; // 0x214
	private float m_NextReqGrandmasterPositionTime; // 0x218

	// Properties
	public List<LadderLevelData> CSLadderLevelDataList { get; }
	public List<int> CSRankListForGroupRecruit { get; }
	public List<int> CSMaxRankListForGroupRecruit { get; }
	public List<LadderLevelData> CSExhibitLevelDataList { get; }
	public uint CSHistoryDataMaxDisplaySeasonNum { get; }
	public float CSPeakRankPosDelayTime { get; }
	public int CSFightCount { get; }
	public int CSNewTagCount { get; }
	public uint CSMultiMapBuff { get; }
	public bool HasMultiMapBuffSelf { get; set; }
	public List<MapOpeningInfo> CurCsrankOpeningInfo { get; }
	public bool IsResetMatchRewardClaimable { get; }
	public CSLadderRankInfo CurrentCsRankInfo { get; }
	private CSLadderRankInfo RealCurrentCsRankInfo { get; }
	public List<RankMasterLevel> CSRankMasterLevel { get; }
	public Dictionary<uint, CSRankTopAwardsDesc> RankTopAwardDic { get; }
	public int CurrentPeakRankPos { get; }
	public bool ShowCSRankUpReward { get; }
	public List<CSRankingTaskInfo> CSRankingDailyTaskInfoList { get; }
	public bool CSHasNewMapProtection { get; }
	public uint CSNewMapId { get; }
	public uint CSNewMapMaxCount { get; }
	public bool HasCSDoubleBonusVaild { get; }

	// Methods

	// RVA: 0x47B9EB4 Offset: 0x47B9EB4 VA: 0x47B9EB4
	public List<LadderLevelData> get_CSLadderLevelDataList() { }

	// RVA: 0x47B9F14 Offset: 0x47B9F14 VA: 0x47B9F14
	public List<int> get_CSRankListForGroupRecruit() { }

	// RVA: 0x47B9F6C Offset: 0x47B9F6C VA: 0x47B9F6C
	public List<int> get_CSMaxRankListForGroupRecruit() { }

	// RVA: 0x47B9FC4 Offset: 0x47B9FC4 VA: 0x47B9FC4
	public List<LadderLevelData> get_CSExhibitLevelDataList() { }

	// RVA: 0x47BA024 Offset: 0x47BA024 VA: 0x47BA024
	public uint get_CSHistoryDataMaxDisplaySeasonNum() { }

	// RVA: 0x47BA0A4 Offset: 0x47BA0A4 VA: 0x47BA0A4
	public float get_CSPeakRankPosDelayTime() { }

	// RVA: 0x47BA114 Offset: 0x47BA114 VA: 0x47BA114
	public int get_CSFightCount() { }

	// RVA: 0x47BA16C Offset: 0x47BA16C VA: 0x47BA16C
	public int get_CSNewTagCount() { }

	// RVA: 0x47BA1C4 Offset: 0x47BA1C4 VA: 0x47BA1C4
	public uint get_CSMultiMapBuff() { }

	// RVA: 0x47BA224 Offset: 0x47BA224 VA: 0x47BA224
	public bool get_HasMultiMapBuffSelf() { }

	// RVA: 0x47BA734 Offset: 0x47BA734 VA: 0x47BA734
	public void set_HasMultiMapBuffSelf(bool value) { }

	// RVA: 0x47BA79C Offset: 0x47BA79C VA: 0x47BA79C
	public bool HasMultiMapBuff() { }

	// RVA: 0x47BA8D4 Offset: 0x47BA8D4 VA: 0x47BA8D4
	public List<MapOpeningInfo> get_CurCsrankOpeningInfo() { }

	// RVA: 0x47BAF50 Offset: 0x47BAF50 VA: 0x47BAF50
	public void SetMultiMapBuff(List<CSProtectionDesc> data) { }

	// RVA: 0x47BB070 Offset: 0x47BB070 VA: 0x47BB070
	public void ForceRefreshMultiMapBuff() { }

	// RVA: 0x47BB0D0 Offset: 0x47BB0D0 VA: 0x47BB0D0
	public void RestInitSign() { }

	// RVA: 0x47BB128 Offset: 0x47BB128 VA: 0x47BB128
	public void CheckAndSetCsRankSeletedMap(bool notify = true) { }

	// RVA: 0x47BBA6C Offset: 0x47BBA6C VA: 0x47BBA6C
	public void ReSetMapForRankLimit() { }

	// RVA: 0x47BA2C4 Offset: 0x47BA2C4 VA: 0x47BA2C4
	public bool CalculateIfMultiMapBuff() { }

	// RVA: 0x47BBD04 Offset: 0x47BBD04 VA: 0x47BBD04
	public bool CalculateIfMultiMapBuffInGroup() { }

	// RVA: 0x47BC398 Offset: 0x47BC398 VA: 0x47BC398
	public bool isForceChooseMap(uint mapId) { }

	// RVA: 0x47BC4E0 Offset: 0x47BC4E0 VA: 0x47BC4E0
	public bool get_IsResetMatchRewardClaimable() { }

	// RVA: 0x47BC6A8 Offset: 0x47BC6A8 VA: 0x47BC6A8
	public void ResetCrossModeBannerShowStage() { }

	// RVA: 0x47BC700 Offset: 0x47BC700 VA: 0x47BC700
	public bool IsResetMatchRewardVisible() { }

	// RVA: 0x47BC850 Offset: 0x47BC850 VA: 0x47BC850
	public bool IsShowCSSeasonChangeWindow() { }

	// RVA: 0x47BC958 Offset: 0x47BC958 VA: 0x47BC958
	public CSLadderRankInfo get_CurrentCsRankInfo() { }

	// RVA: 0x47BCA98 Offset: 0x47BCA98 VA: 0x47BCA98
	private CSLadderRankInfo get_RealCurrentCsRankInfo() { }

	// RVA: 0x47BC9CC Offset: 0x47BC9CC VA: 0x47BC9CC
	private bool IsCSRankDisplayDelayed() { }

	// RVA: 0x47BCB78 Offset: 0x47BCB78 VA: 0x47BCB78
	public bool RefreshPreSettledSeasonData() { }

	// RVA: 0x47BD118 Offset: 0x47BD118 VA: 0x47BD118
	private void CacheCSRankDisplayForOffSeason(CSRankingInfo lastSeasonRankInfo) { }

	// RVA: 0x47BD2DC Offset: 0x47BD2DC VA: 0x47BD2DC
	private CSLadderRankInfo CopyCSRankInfo(CSLadderRankInfo rankInfo) { }

	// RVA: 0x47BD434 Offset: 0x47BD434 VA: 0x47BD434
	private CSLadderRankInfo CreateCSLadderRankInfo(CSPlayerCSRankingInfoRes rankres) { }

	// RVA: 0x47BD594 Offset: 0x47BD594 VA: 0x47BD594
	public List<RankMasterLevel> get_CSRankMasterLevel() { }

	// RVA: 0x47BD690 Offset: 0x47BD690 VA: 0x47BD690
	public Dictionary<uint, CSRankTopAwardsDesc> get_RankTopAwardDic() { }

	// RVA: 0x47BD6F0 Offset: 0x47BD6F0 VA: 0x47BD6F0
	public void SetRankTopAwardDic(List<CSRankTopAwardsDesc> desc) { }

	// RVA: 0x47BD900 Offset: 0x47BD900 VA: 0x47BD900
	public ResourceID GetNextCSFirstRankRewardRankIcon() { }

	// RVA: 0x47BDBE8 Offset: 0x47BDBE8 VA: 0x47BDBE8
	public void SetHasPlayerEnterCSRankLobbyKey(bool value) { }

	// RVA: 0x47BDEAC Offset: 0x47BDEAC VA: 0x47BDEAC
	public bool HasPlayerEnterCSRankLobbyBefore() { }

	// RVA: 0x47BC8F0 Offset: 0x47BC8F0 VA: 0x47BC8F0
	public bool IsCurrentSeasonOpen() { }

	// RVA: 0x47BE218 Offset: 0x47BE218 VA: 0x47BE218
	public bool IsInSeasonSwitchState() { }

	// RVA: 0x47BCDC8 Offset: 0x47BCDC8 VA: 0x47BCDC8
	private bool IsCurrentCSSeasonOpenWithoutPromotion() { }

	// RVA: 0x47BC628 Offset: 0x47BC628 VA: 0x47BC628
	public CSRankingSeasonInfoDesc GetCurrentSeasonInfo() { }

	// RVA: 0x47BE37C Offset: 0x47BE37C VA: 0x47BE37C
	public bool CheckShowCSNewSeasonItemTips() { }

	// RVA: 0x47BE518 Offset: 0x47BE518 VA: 0x47BE518
	public bool CheckShowCSSeasonEndTips() { }

	// RVA: 0x47BE734 Offset: 0x47BE734 VA: 0x47BE734
	public bool CheckDuringCSSeasonEnd() { }

	// RVA: 0x47BE894 Offset: 0x47BE894 VA: 0x47BE894
	public bool HasCSCrossModeBonusBuff() { }

	// RVA: 0x47BE8F8 Offset: 0x47BE8F8 VA: 0x47BE8F8
	public uint GetCSCrossModeBonusPoint() { }

	// RVA: 0x47BECE4 Offset: 0x47BECE4 VA: 0x47BECE4
	public int GetCSRankByRankPoint(int rankpoint) { }

	// RVA: 0x47BEDFC Offset: 0x47BEDFC VA: 0x47BEDFC
	public bool IsReachRankThreshold() { }

	// RVA: 0x47BEF84 Offset: 0x47BEF84 VA: 0x47BEF84
	public string GetCdnUrlSeasonBg() { }

	// RVA: 0x47BF078 Offset: 0x47BF078 VA: 0x47BF078
	public void UpdateSeasonInfoConfig(CSGetCurrentOrRecentCSRankingSeasonConfigRes season_info_res) { }

	// RVA: 0x47BF8A0 Offset: 0x47BF8A0 VA: 0x47BF8A0
	private void ProcessSeasonInfoAwards(CSGetCurrentOrRecentCSRankingSeasonConfigRes season_info_res) { }

	// RVA: 0x47C02A8 Offset: 0x47C02A8 VA: 0x47C02A8
	public int get_CurrentPeakRankPos() { }

	// RVA: 0x47C03B4 Offset: 0x47C03B4 VA: 0x47C03B4
	public bool get_ShowCSRankUpReward() { }

	// RVA: 0x47C043C Offset: 0x47C043C VA: 0x47C043C
	public void InitCSRankUpRewardData(uint rank_before, uint rank_after, bool hasFirstRankAward = false) { }

	// RVA: 0x47C0610 Offset: 0x47C0610 VA: 0x47C0610
	public List<CSRankingTaskInfo> get_CSRankingDailyTaskInfoList() { }

	// RVA: 0x47C0668 Offset: 0x47C0668 VA: 0x47C0668
	public bool get_CSHasNewMapProtection() { }

	// RVA: 0x47C06C8 Offset: 0x47C06C8 VA: 0x47C06C8
	public uint get_CSNewMapId() { }

	// RVA: 0x47C0728 Offset: 0x47C0728 VA: 0x47C0728
	public uint get_CSNewMapMaxCount() { }

	// RVA: 0x47C0788 Offset: 0x47C0788 VA: 0x47C0788 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47C07E8 Offset: 0x47C07E8 VA: 0x47C07E8 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x47C0988 Offset: 0x47C0988 VA: 0x47C0988 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47C0D44 Offset: 0x47C0D44 VA: 0x47C0D44
	public bool IsLastSeasonPeakRank(uint peakRankPos) { }

	// RVA: 0x47C0E7C Offset: 0x47C0E7C VA: 0x47C0E7C
	public bool IsPeakRank(uint peakRankPos) { }

	// RVA: 0x47C0F90 Offset: 0x47C0F90 VA: 0x47C0F90
	public bool IsBefAndAfterMatchBothPeakRank() { }

	// RVA: 0x47BDB08 Offset: 0x47BDB08 VA: 0x47BDB08
	public int GetCSMappingRank(int rank) { }

	// RVA: 0x47C10C8 Offset: 0x47C10C8 VA: 0x47C10C8
	public int GetCSUpBoundMappingRank(int rank) { }

	// RVA: 0x47C1198 Offset: 0x47C1198 VA: 0x47C1198
	public bool isCSMaxRankUponMinRank() { }

	// RVA: 0x47C1254 Offset: 0x47C1254 VA: 0x47C1254
	public bool IsCSRankUponMinRank() { }

	// RVA: 0x47C1318 Offset: 0x47C1318 VA: 0x47C1318
	public void CSMapProtectionCountSub(uint mapID) { }

	// RVA: 0x47C1554 Offset: 0x47C1554 VA: 0x47C1554
	public void RefreshDailyFirstWinState() { }

	// RVA: 0x47C171C Offset: 0x47C171C VA: 0x47C171C
	public void OnCSSpecialMissionTipClick() { }

	// RVA: 0x47C1964 Offset: 0x47C1964 VA: 0x47C1964
	public bool HasClaimAllCSWinPassReward() { }

	// RVA: 0x47BCEA4 Offset: 0x47BCEA4 VA: 0x47BCEA4
	public void RefreshCSWinPassRewardTipState() { }

	// RVA: 0x47C1DC4 Offset: 0x47C1DC4 VA: 0x47C1DC4
	public void RefreshCSSpecialMissionTipState() { }

	// RVA: 0x47C2198 Offset: 0x47C2198 VA: 0x47C2198
	public void RequestCSRankDailyTaskInfo(uint httpOption = 0, bool needRealTime = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47C23C4 Offset: 0x47C23C4 VA: 0x47C23C4
	public void ProcessCSRankDailyTaskInfo(List<CSRankingTaskInfo> tasks) { }

	// RVA: 0x47C24E8 Offset: 0x47C24E8 VA: 0x47C24E8
	public void UpdateCSRankDailyTaskInfo(List<RankingTaskUpdateInfo> updateInfo, ref bool hasFinishDailyCSTaskThisMatch) { }

	// RVA: 0x47C2868 Offset: 0x47C2868 VA: 0x47C2868
	public bool IsCurrentPeakRank() { }

	// RVA: 0x47C2974 Offset: 0x47C2974 VA: 0x47C2974
	public int PeakRankScore(double CSscore) { }

	// RVA: 0x47C2C14 Offset: 0x47C2C14 VA: 0x47C2C14
	public int GetCSMinLeaderBoardUponHeroicScore() { }

	// RVA: 0x47C2CE4 Offset: 0x47C2CE4 VA: 0x47C2CE4
	public void GetCurOrRecentCSRankingConfig() { }

	// RVA: 0x47BE100 Offset: 0x47BE100 VA: 0x47BE100
	private void TryRequestNextCSSeasonConfig() { }

	// RVA: 0x47C2F74 Offset: 0x47C2F74 VA: 0x47C2F74
	private void CacheNextCSRankingSeasonID(CSPlayerCSRankingInfoRes nextRankingInfo) { }

	// RVA: 0x47C2FE8 Offset: 0x47C2FE8 VA: 0x47C2FE8
	private bool ShouldCacheNextCSSeasonConfig(CSGetCurrentOrRecentCSRankingSeasonConfigRes seasonConfig) { }

	// RVA: 0x47BCD40 Offset: 0x47BCD40 VA: 0x47BCD40
	private void PromoteNextCSSeasonConfigIfOpen() { }

	// RVA: 0x47C30F4 Offset: 0x47C30F4 VA: 0x47C30F4
	private bool IsNextCSSeasonConfigOpen() { }

	// RVA: 0x47C31C4 Offset: 0x47C31C4 VA: 0x47C31C4
	private void ApplyCurrentCSSeasonConfig(CSGetCurrentOrRecentCSRankingSeasonConfigRes seasonConfig) { }

	// RVA: 0x47C3AB0 Offset: 0x47C3AB0 VA: 0x47C3AB0
	private void ProcessCSRankMapping() { }

	// RVA: 0x47C3548 Offset: 0x47C3548 VA: 0x47C3548
	public void ResquestCSRankMasterLevelInfo(uint seasonID, LoadingType loadingType = 0, uint httpOption = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47C3CD0 Offset: 0x47C3CD0 VA: 0x47C3CD0
	public int GetCurrentRankMasterLevel() { }

	// RVA: 0x47C3F8C Offset: 0x47C3F8C VA: 0x47C3F8C
	public int GetCacheRankMasterLevel() { }

	// RVA: 0x47C3FF0 Offset: 0x47C3FF0 VA: 0x47C3FF0
	public int GetLastRankMasterLevel() { }

	// RVA: 0x47C3D3C Offset: 0x47C3D3C VA: 0x47C3D3C
	public int GetMasterLevelByPeakRankPos(int peakRankPos) { }

	// RVA: 0x47C4054 Offset: 0x47C4054 VA: 0x47C4054
	public int GetCSGrandMasterThreshold() { }

	// RVA: 0x47C41AC Offset: 0x47C41AC VA: 0x47C41AC
	public RankMasterLevel GetCSMasterLevelDataByMasterLevel(uint masterLevel) { }

	// RVA: 0x47C4398 Offset: 0x47C4398 VA: 0x47C4398
	public List<LadderLevelData> GetCSRankDataByRankGroup(uint rankGroup) { }

	// RVA: 0x47C44B8 Offset: 0x47C44B8 VA: 0x47C44B8
	public List<LadderLevelData> GetCSRankDataByRankStage(uint rankStage) { }

	// RVA: 0x47C45D8 Offset: 0x47C45D8 VA: 0x47C45D8
	public void GetCSLadderMatchNextShowRankInfo(ref uint nextRank, ref uint nextMasterLevel) { }

	// RVA: 0x47C4990 Offset: 0x47C4990 VA: 0x47C4990
	public int GetRankMasterLevel(int position) { }

	// RVA: 0x47C4C20 Offset: 0x47C4C20 VA: 0x47C4C20
	public bool get_HasCSDoubleBonusVaild() { }

	// RVA: 0x47C379C Offset: 0x47C379C VA: 0x47C379C
	public void RequestCSRankingMatchGrandmasterPositions(HttpManager.EHttpChannel channel = 0, bool immediately = false) { }

	// RVA: 0x47C4D1C Offset: 0x47C4D1C VA: 0x47C4D1C
	public void RequestCsRankingInfoById(ulong accoutid) { }

	// RVA: 0x47C4FF8 Offset: 0x47C4FF8 VA: 0x47C4FF8
	public CSLadderRankInfo GetCsRankingInfoById(ulong accoutid) { }

	// RVA: 0x47C50B4 Offset: 0x47C50B4 VA: 0x47C50B4
	public CSLadderRankInfo GetCurrentCsRankInfoById(ulong accountId) { }

	// RVA: 0x47C51F0 Offset: 0x47C51F0 VA: 0x47C51F0
	public bool CsNotToDropPoints() { }

	// RVA: 0x47C5424 Offset: 0x47C5424 VA: 0x47C5424
	public uint GetNotToDropPointsProtectTimes() { }

	// RVA: 0x47C55A0 Offset: 0x47C55A0 VA: 0x47C55A0
	public bool IsShowProtectShieldVFX() { }

	// RVA: 0x47C5658 Offset: 0x47C5658 VA: 0x47C5658
	public bool IsCSRankCardProtect() { }

	// RVA: 0x47C5B60 Offset: 0x47C5B60 VA: 0x47C5B60
	public void SetCurOrRecentCSRankingConfig(CSGetCurrentOrRecentCSRankingSeasonConfigRes res) { }

	// RVA: 0x47BFC38 Offset: 0x47BFC38 VA: 0x47BFC38
	private void SetCSProtectionConfig(List<CSProtectionDesc> cSProtectionsDescs) { }

	// RVA: 0x47BF1B8 Offset: 0x47BF1B8 VA: 0x47BF1B8
	private void SetCurSeasonCSLevelData(uint SeasonId) { }

	// RVA: 0x47C5D2C Offset: 0x47C5D2C VA: 0x47C5D2C
	public void RequestClaimCSWinPassReward(uint[] stages) { }

	// RVA: 0x47C5F38 Offset: 0x47C5F38 VA: 0x47C5F38
	public bool HasClaimableCSWinPassReward() { }

	// RVA: 0x47C1B0C Offset: 0x47C1B0C VA: 0x47C1B0C
	public ERanking.WinPassStatus GetCSWinPassRewardStatesByStage(uint stage) { }

	// RVA: 0x47C6140 Offset: 0x47C6140 VA: 0x47C6140
	public List<MatchResultTaskInfo> GetCSWinPassMatchResultTaskInfosList() { }

	// RVA: 0x47C0044 Offset: 0x47C0044 VA: 0x47C0044
	private void SetCSFirstRankReward(List<CSFirstRankRewardsDesc> csFirstRankRewardDescs) { }

	// RVA: 0x47C5368 Offset: 0x47C5368 VA: 0x47C5368
	public CSProtectionDesc GetCSProtectionConfigByRank(uint rank) { }

	// RVA: 0x47C690C Offset: 0x47C690C VA: 0x47C690C
	public void RequestRankMasterLevelInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47C6A10 Offset: 0x47C6A10 VA: 0x47C6A10
	public void RequestRankMatchGrandmasterPositions(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47C6A94 Offset: 0x47C6A94 VA: 0x47C6A94
	public void InitPlayerCSRankingInfo(bool silence = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47C6D5C Offset: 0x47C6D5C VA: 0x47C6D5C
	public List<BaseItemInfo> GetCSUnlockRewardLevelData() { }

	// RVA: 0x47C73B4 Offset: 0x47C73B4 VA: 0x47C73B4
	private void AfterGetLastSeasonRankInfo(CSRankingInfo lastSeasonRankInfo) { }

	// RVA: 0x47C74BC Offset: 0x47C74BC VA: 0x47C74BC
	private void ApplyCSSeasonReplayFlags(CSPlayerCSRankingInfoRes appliedRankingInfo) { }

	// RVA: 0x47C75A4 Offset: 0x47C75A4 VA: 0x47C75A4
	private CSRankingInfo CreateLastSeasonRankInfo(CSPlayerCSRankingInfoRes previousSeasonRankingInfo, uint currentSeasonID) { }

	// RVA: 0x47C7698 Offset: 0x47C7698 VA: 0x47C7698
	public void ResetCSNeedLastSeasonInfo() { }

	// RVA: 0x47C7920 Offset: 0x47C7920 VA: 0x47C7920
	public void ReRequestCsRankingsInfo() { }

	// RVA: 0x47C7A40 Offset: 0x47C7A40 VA: 0x47C7A40
	public void GetPlayerCSRankingInfo(bool inmiditely = false) { }

	// RVA: 0x47BEB9C Offset: 0x47BEB9C VA: 0x47BEB9C
	public uint GetCurrentCSRank() { }

	// RVA: 0x47C572C Offset: 0x47C572C VA: 0x47C572C
	public bool IsProtectedCSRank() { }

	// RVA: 0x47C7C58 Offset: 0x47C7C58 VA: 0x47C7C58
	public uint GetCurrentCSRankSort() { }

	// RVA: 0x47C1010 Offset: 0x47C1010 VA: 0x47C1010
	public uint GetCSRankSortByRank(uint rank) { }

	// RVA: 0x47C5990 Offset: 0x47C5990 VA: 0x47C5990
	public bool IsShowCSRankNoDropDivisionCard() { }

	// RVA: 0x47C7D04 Offset: 0x47C7D04 VA: 0x47C7D04
	public void UpdateGamePlay(uint cnt) { }

	// RVA: 0x47C7E50 Offset: 0x47C7E50 VA: 0x47C7E50
	public void ClaimRankingResetReward() { }

	// RVA: 0x47C8038 Offset: 0x47C8038 VA: 0x47C8038
	private CSRankData GetCurrentCSRankData() { }

	// RVA: 0x47C1FB8 Offset: 0x47C1FB8 VA: 0x47C1FB8
	public CSRankingTaskInfo GetCurCSSpecialMissionInfo() { }

	// RVA: 0x47C80E4 Offset: 0x47C80E4 VA: 0x47C80E4
	public void AfterCSLadderMatch(MatchIncome incomeData, MatchStats statsData) { }

	// RVA: 0x47C838C Offset: 0x47C838C VA: 0x47C838C
	public void SetCSCrossModeBannerShowStage(uint rankBefore, uint rankAfter, bool needRefreshQuickStart = false) { }

	// RVA: 0x47C8590 Offset: 0x47C8590 VA: 0x47C8590
	public string GetCurrentLevelRankName() { }

	[IDTag(0)]
	// RVA: 0x47C86CC Offset: 0x47C86CC VA: 0x47C86CC
	public ResourceID GetCSRankIcon(int rank, int peakRankPos, LadderRankIconType iconType = 1) { }

	[IDTag(1)]
	// RVA: 0x47C883C Offset: 0x47C883C VA: 0x47C883C
	public ResourceID GetCSRankIcon(int rank, int peakRankPos, ref float RankScale, LadderRankIconType iconType = 1) { }

	// RVA: 0x47C89CC Offset: 0x47C89CC VA: 0x47C89CC
	public void GetCSRankIconAndUIFX(int rank, uint peakRankPos, ref ResourceID iconRes, ref ResourceID effectRes, LadderRankIconType iconType = 1) { }

	// RVA: 0x47C8B34 Offset: 0x47C8B34 VA: 0x47C8B34
	public void GetCSSuperBigRankIconCDNAndUIFX(int rank, uint peakRankPos, out string iconCDNUrl, out ResourceID effectRes) { }

	// RVA: 0x47C8CF4 Offset: 0x47C8CF4 VA: 0x47C8CF4
	public CSLadderSeasonStatsInfo GetPlayerLadderSeasonStats() { }

	// RVA: 0x47C8E9C Offset: 0x47C8E9C VA: 0x47C8E9C
	public void RequestPlayerCSRankingSeasonStats() { }

	// RVA: 0x47C92BC Offset: 0x47C92BC VA: 0x47C92BC
	public void RequestPlayerCSRankInfo() { }

	// RVA: 0x47C8DB0 Offset: 0x47C8DB0 VA: 0x47C8DB0
	public CSLadderSeasonStatsInfo GetCSLadderSeasonInfoData(ulong accoutid, uint matchmode) { }

	// RVA: 0x47C8F54 Offset: 0x47C8F54 VA: 0x47C8F54
	public void RequestCSRankingStatsById(ulong accoutid) { }

	// RVA: 0x47C9374 Offset: 0x47C9374 VA: 0x47C9374
	public void GetCSPlayerStats(ulong accoutid, uint matchmode, bool inmiditely = false, Action<uint, ulong> action) { }

	// RVA: 0x47C98C0 Offset: 0x47C98C0 VA: 0x47C98C0
	public bool IsLeaderBoardClosed() { }

	// RVA: 0x47C9954 Offset: 0x47C9954 VA: 0x47C9954
	public List<LeaderBoardInfo> GetFriendBoardScoreList() { }

	// RVA: 0x47C99B4 Offset: 0x47C99B4 VA: 0x47C99B4
	public List<LeaderBoardInfo> GetCSFriendDailyList() { }

	// RVA: 0x47C9A14 Offset: 0x47C9A14 VA: 0x47C9A14
	public LeaderBoardInfo GetLocalPlayerBoardRegion() { }

	// RVA: 0x47C9A74 Offset: 0x47C9A74 VA: 0x47C9A74
	public List<LeaderBoardInfo> GetRegionBoardScoreList() { }

	// RVA: 0x47C9AD4 Offset: 0x47C9AD4 VA: 0x47C9AD4
	public LeaderBoardInfo GetLocalPlayerBoardFriend() { }

	// RVA: 0x47C9B34 Offset: 0x47C9B34 VA: 0x47C9B34
	public uint GetLeaderBoardSize() { }

	// RVA: 0x47BA984 Offset: 0x47BA984 VA: 0x47BA984
	public List<MapOpeningInfo> GetCurrentCsLadderOpeningInfo() { }

	// RVA: 0x47C9B94 Offset: 0x47C9B94 VA: 0x47C9B94
	private int SortCSFriendBoardItemWithDailyDelta(LeaderBoardInfo first, LeaderBoardInfo second) { }

	// RVA: 0x47C9C44 Offset: 0x47C9C44 VA: 0x47C9C44
	private void SortCSFriendDailyList() { }

	// RVA: 0x47C9D88 Offset: 0x47C9D88 VA: 0x47C9D88
	private void UpdateMyCSFriendInfo(CSLadderRankInfo rankInfo) { }

	// RVA: 0x47CA358 Offset: 0x47CA358 VA: 0x47CA358
	public void RequestCSLeaderBoardFriend() { }

	// RVA: 0x47CA868 Offset: 0x47CA868 VA: 0x47CA868
	public void GetSelfCSRankLeaderBoardPos() { }

	// RVA: 0x47CAB40 Offset: 0x47CAB40 VA: 0x47CAB40
	public void RequestCSLeaderBoardRegion() { }

	// RVA: 0x47CAEE8 Offset: 0x47CAEE8 VA: 0x47CAEE8
	public float GetKDANum() { }

	// RVA: 0x47BDDDC Offset: 0x47BDDDC VA: 0x47BDDDC
	public uint GetRealSeasonID() { }

	// RVA: 0x47CAF7C Offset: 0x47CAF7C VA: 0x47CAF7C
	public LeaderboardItemSimple GetCSGrandMasterLeaderboardItemDisplayInfo() { }

	// RVA: 0x47CB238 Offset: 0x47CB238 VA: 0x47CB238
	public int GetCSRank(ulong accountID) { }

	// RVA: 0x47CB388 Offset: 0x47CB388 VA: 0x47CB388
	public void SetSeasonChangeData(uint seasonID, uint lastSeasonRank, uint lastSeasonRankPoint, uint seasonRank, uint seasonRankPoint, int currentPos, int currentThreshod, int lastPos, int lastThreshold) { }

	// RVA: 0x47CB4D0 Offset: 0x47CB4D0 VA: 0x47CB4D0
	public void CheckPeakChanged() { }

	// RVA: 0x47CB9D4 Offset: 0x47CB9D4 VA: 0x47CB9D4
	public void AddCSFightCount() { }

	// RVA: 0x47CBD60 Offset: 0x47CBD60 VA: 0x47CBD60
	public void ClearCSNewTagCountPlayerPrefs() { }

	// RVA: 0x47CBEDC Offset: 0x47CBEDC VA: 0x47CBEDC
	public bool IsCSEnterGroupRankEffectUnlocked(uint rank) { }

	// RVA: 0x47CBF88 Offset: 0x47CBF88 VA: 0x47CBF88
	public bool IsShowCSNewTag() { }

	// RVA: 0x47CC1E0 Offset: 0x47CC1E0 VA: 0x47CC1E0
	public ResourceID GetLadderIconByLowestScore(uint score) { }

	// RVA: 0x47CC42C Offset: 0x47CC42C VA: 0x47CC42C
	public int GetRankStartCountByLowestScore(uint score) { }

	// RVA: 0x47CC5EC Offset: 0x47CC5EC VA: 0x47CC5EC
	public uint GetRankByRankPoint(uint rankpoint) { }

	// RVA: 0x47C5894 Offset: 0x47C5894 VA: 0x47C5894
	public uint GetSpecialModeProtectTimes() { }

	// RVA: 0x47CC73C Offset: 0x47CC73C VA: 0x47CC73C
	public bool IsAllPlayerRankRatingZero(List<TeammateStats> players, List<TeammateStats> opponents) { }

	// RVA: 0x47CCA00 Offset: 0x47CCA00 VA: 0x47CCA00
	public void ProcessMapProtectionInfo(List<MapProtectionCnt> mapProtectionCnts) { }

	// RVA: 0x47CCCC8 Offset: 0x47CCCC8 VA: 0x47CCCC8
	public uint GetCSProtectionCnt(uint mapId) { }

	// RVA: 0x47CCD8C Offset: 0x47CCD8C VA: 0x47CCD8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47CD54C Offset: 0x47CD54C VA: 0x47CD54C
	private void <RequestCSRankDailyTaskInfo>b__198_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CD5F4 Offset: 0x47CD5F4 VA: 0x47CD5F4
	private void <GetCurOrRecentCSRankingConfig>b__204_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CD6F4 Offset: 0x47CD6F4 VA: 0x47CD6F4
	private void <RequestCSRankingMatchGrandmasterPositions>b__226_0(HttpErrorCode errodCode, object res) { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x47CD9AC Offset: 0x47CD9AC VA: 0x47CD9AC
	private void <>n__0(uint propID, object[] param) { }

	[CompilerGenerated]
	// RVA: 0x47CD9B4 Offset: 0x47CD9B4 VA: 0x47CD9B4
	private void <RequestClaimCSWinPassReward>b__237_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CDC48 Offset: 0x47CDC48 VA: 0x47CDC48
	private void <InitPlayerCSRankingInfo>b__245_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CE0D4 Offset: 0x47CE0D4 VA: 0x47CE0D4
	private bool <GetCSUnlockRewardLevelData>b__246_0(LadderLevelData data) { }

	[CompilerGenerated]
	// RVA: 0x47CE1AC Offset: 0x47CE1AC VA: 0x47CE1AC
	private void <GetPlayerCSRankingInfo>b__252_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CE59C Offset: 0x47CE59C VA: 0x47CE59C
	private void <ClaimRankingResetReward>b__259_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CE628 Offset: 0x47CE628 VA: 0x47CE628
	private void <GetSelfCSRankLeaderBoardPos>b__287_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47CE6DC Offset: 0x47CE6DC VA: 0x47CE6DC
	private void <RequestCSLeaderBoardRegion>b__288_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47CEA0C Offset: 0x47CEA0C VA: 0x47CEA0C
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x47CEA14 Offset: 0x47CEA14 VA: 0x47CEA14
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25755
{

	// Fields
	public static readonly UIModelCSLadderMatch.<>c <>9; // 0x0
	public static Comparison<RankMasterLevel> <>9__212_1; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__237_1; // 0x10
	public static Converter<AwardDesc, BaseItemInfo> <>9__240_0; // 0x18
	public static Comparison<BaseItemInfo> <>9__246_1; // 0x20
	public static Action<HttpErrorCode, object> <>9__250_0; // 0x28
	public static Predicate<MapOpeningInfo> <>9__282_0; // 0x30
	public static Predicate<MapOpeningInfo> <>9__282_1; // 0x38
	public static Comparison<LeaderBoardInfo> <>9__285_1; // 0x40
	public static Comparison<FriendAccountInfo> <>9__286_2; // 0x48
	public static Comparison<LeaderBoardInfo> <>9__286_0; // 0x50
	public static Predicate<LeaderBoardInfo> <>9__288_1; // 0x58

	// Methods

	// RVA: 0x47CEA1C Offset: 0x47CEA1C VA: 0x47CEA1C
	private static void .cctor() { }

	// RVA: 0x47CEA80 Offset: 0x47CEA80 VA: 0x47CEA80
	public void .ctor() { }

	// RVA: 0x47CEA88 Offset: 0x47CEA88 VA: 0x47CEA88
	internal int <ResquestCSRankMasterLevelInfo>b__212_1(RankMasterLevel a, RankMasterLevel b) { }

	// RVA: 0x47CEAB0 Offset: 0x47CEAB0 VA: 0x47CEAB0
	internal CommonRewardItemInfo <RequestClaimCSWinPassReward>b__237_1(BaseItemInfo item) { }

	// RVA: 0x47CEABC Offset: 0x47CEABC VA: 0x47CEABC
	internal BaseItemInfo <GetCSWinPassMatchResultTaskInfosList>b__240_0(AwardDesc ite) { }

	// RVA: 0x47CEB44 Offset: 0x47CEB44 VA: 0x47CEB44
	internal int <GetCSUnlockRewardLevelData>b__246_1(BaseItemInfo a, BaseItemInfo b) { }

	// RVA: 0x47CEB84 Offset: 0x47CEB84 VA: 0x47CEB84
	internal void <ResetCSNeedLastSeasonInfo>b__250_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47CEB88 Offset: 0x47CEB88 VA: 0x47CEB88
	internal bool <GetCurrentCsLadderOpeningInfo>b__282_0(MapOpeningInfo x) { }

	// RVA: 0x47CEBA8 Offset: 0x47CEBA8 VA: 0x47CEBA8
	internal bool <GetCurrentCsLadderOpeningInfo>b__282_1(MapOpeningInfo x) { }

	// RVA: 0x47CEBD4 Offset: 0x47CEBD4 VA: 0x47CEBD4
	internal int <UpdateMyCSFriendInfo>b__285_1(LeaderBoardInfo x, LeaderBoardInfo y) { }

	// RVA: 0x47CEC3C Offset: 0x47CEC3C VA: 0x47CEC3C
	internal int <RequestCSLeaderBoardFriend>b__286_2(FriendAccountInfo x, FriendAccountInfo y) { }

	// RVA: 0x47CEC8C Offset: 0x47CEC8C VA: 0x47CEC8C
	internal int <RequestCSLeaderBoardFriend>b__286_0(LeaderBoardInfo x, LeaderBoardInfo y) { }

	// RVA: 0x47CECD4 Offset: 0x47CECD4 VA: 0x47CECD4
	internal bool <RequestCSLeaderBoardRegion>b__288_1(LeaderBoardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass200_0 // TypeDefIndex: 25756
{

	// Fields
	public RankingTaskUpdateInfo info; // 0x10

	// Methods

	// RVA: 0x47CED5C Offset: 0x47CED5C VA: 0x47CED5C
	public void .ctor() { }

	// RVA: 0x47CED64 Offset: 0x47CED64 VA: 0x47CED64
	internal bool <UpdateCSRankDailyTaskInfo>b__0(CSRankingTaskInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 25757
{

	// Fields
	public UIModelCSLadderMatch <>4__this; // 0x10
	public uint seasonID; // 0x18

	// Methods

	// RVA: 0x47CEDA8 Offset: 0x47CEDA8 VA: 0x47CEDA8
	public void .ctor() { }

	// RVA: 0x47CEDB0 Offset: 0x47CEDB0 VA: 0x47CEDB0
	internal void <ResquestCSRankMasterLevelInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_0 // TypeDefIndex: 25758
{

	// Fields
	public uint rankGroup; // 0x10

	// Methods

	// RVA: 0x47CEFC0 Offset: 0x47CEFC0 VA: 0x47CEFC0
	public void .ctor() { }

	// RVA: 0x47CEFC8 Offset: 0x47CEFC8 VA: 0x47CEFC8
	internal bool <GetCSRankDataByRankGroup>b__0(LadderLevelData l) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 25759
{

	// Fields
	public uint rankStage; // 0x10

	// Methods

	// RVA: 0x47CEFEC Offset: 0x47CEFEC VA: 0x47CEFEC
	public void .ctor() { }

	// RVA: 0x47CEFF4 Offset: 0x47CEFF4 VA: 0x47CEFF4
	internal bool <GetCSRankDataByRankStage>b__0(LadderLevelData l) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass227_0 // TypeDefIndex: 25760
{

	// Fields
	public ulong accoutid; // 0x10
	public UIModelCSLadderMatch <>4__this; // 0x18

	// Methods

	// RVA: 0x47CF018 Offset: 0x47CF018 VA: 0x47CF018
	public void .ctor() { }

	// RVA: 0x47CF020 Offset: 0x47CF020 VA: 0x47CF020
	internal void <RequestCsRankingInfoById>b__0(HttpErrorCode errodCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass273_0 // TypeDefIndex: 25761
{

	// Fields
	public UIModelCSLadderMatch <>4__this; // 0x10
	public ulong accoutid; // 0x18

	// Methods

	// RVA: 0x47CF9BC Offset: 0x47CF9BC VA: 0x47CF9BC
	public void .ctor() { }

	// RVA: 0x47CF9C4 Offset: 0x47CF9C4 VA: 0x47CF9C4
	internal void <RequestCSRankingStatsById>b__0(HttpErrorCode errodCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass274_0 // TypeDefIndex: 25762
{

	// Fields
	public UIModelCSLadderMatch <>4__this; // 0x10
	public uint matchmode; // 0x18
	public ulong accoutid; // 0x20
	public Action<uint, ulong> action; // 0x28

	// Methods

	// RVA: 0x47CFCC0 Offset: 0x47CFCC0 VA: 0x47CFCC0
	public void .ctor() { }

	// RVA: 0x47CFCC8 Offset: 0x47CFCC8 VA: 0x47CFCC8
	internal void <GetCSPlayerStats>b__0(HttpErrorCode errodCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass285_0 // TypeDefIndex: 25763
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x47D00C4 Offset: 0x47D00C4 VA: 0x47D00C4
	public void .ctor() { }

	// RVA: 0x47D00CC Offset: 0x47D00CC VA: 0x47D00CC
	internal bool <UpdateMyCSFriendInfo>b__0(LeaderBoardInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass286_0 // TypeDefIndex: 25764
{

	// Fields
	public UIModelCSLadderMatch <>4__this; // 0x10
	public ulong requestDay; // 0x18

	// Methods

	// RVA: 0x47D00F0 Offset: 0x47D00F0 VA: 0x47D00F0
	public void .ctor() { }

	// RVA: 0x47D00F8 Offset: 0x47D00F8 VA: 0x47D00F8
	internal void <RequestCSLeaderBoardFriend>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass292_0 // TypeDefIndex: 25765
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x47D08B0 Offset: 0x47D08B0 VA: 0x47D08B0
	public void .ctor() { }

	// RVA: 0x47D08B8 Offset: 0x47D08B8 VA: 0x47D08B8
	internal bool <GetCSRank>b__0(LeaderBoardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 25766
{

	// Fields
	public MapModeData mapData; // 0x10

	// Methods

	// RVA: 0x47D08DC Offset: 0x47D08DC VA: 0x47D08DC
	public void .ctor() { }

	// RVA: 0x47D08E4 Offset: 0x47D08E4 VA: 0x47D08E4
	internal bool <CheckAndSetCsRankSeletedMap>b__0(MapOpeningInfo x) { }

	// RVA: 0x47D091C Offset: 0x47D091C VA: 0x47D091C
	internal bool <CheckAndSetCsRankSeletedMap>b__1(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 25767
{

	// Fields
	public MapModeData mapData; // 0x10

	// Methods

	// RVA: 0x47D094C Offset: 0x47D094C VA: 0x47D094C
	public void .ctor() { }

	// RVA: 0x47D0954 Offset: 0x47D0954 VA: 0x47D0954
	internal bool <CalculateIfMultiMapBuff>b__0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass87_0 // TypeDefIndex: 25768
{

	// Fields
	public uint mapId; // 0x10

	// Methods

	// RVA: 0x47D0988 Offset: 0x47D0988 VA: 0x47D0988
	public void .ctor() { }

	// RVA: 0x47D0990 Offset: 0x47D0990 VA: 0x47D0990
	internal bool <isForceChooseMap>b__0(MapOpeningInfo x) { }
}
