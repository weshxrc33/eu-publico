// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLadderMatch : UIBaseModel // TypeDefIndex: 26324
{

	// Fields
	public const string RANK_MAP_SELECT = "rank_map_select";
	public const string FIRST_TIME_ENTER_BR_RANK_KEY = "FirstTimeEnterBRRank";
	public const uint PropID_RankInfoRefreshed = 2;
	public const uint PropID_SetShowRankSuccess = 8;
	public const uint PropID_FirstWinRefreshed = 16;
	public const uint PropID_SeasonStatsRefresh = 32;
	public const uint PropID_SetChooseRankCardSuccess = 64;
	public const uint PropID_RankActivityRefreshed = 128;
	public const uint PropID_PeakRankPosRefresh = 128;
	public const uint PropID_RankMapSelectConfirmed = 256;
	public const uint PropID_RankingTaskInfoRefreshed = 512;
	public const uint PropID_BRResetMatchRewardClaimSuccess = 1024;
	public const uint PropID_SeasonInfoRefreshed = 4096;
	public const uint PropID_BRWinPassRewardClaimSuccess = 8192;
	public const uint PropID_BRGrandmasterPositionUpdate = 16384;
	public const uint PropID_BRGrandmasterRequestReady = 32768;
	public const uint PropID_ForceRefreshUIAfterRefreshBonus = 65536;
	public const uint PropID_SetShowBRRankingCertificationSuccess = 131072;
	public const uint PropID_SetShowCSRankingCertificationSuccess = 262144;
	public const uint PropID_OtherRankInfoRefreshed = 524288;
	public const uint PropID_OtherSeasonStatsRefresh = 1048576;
	public Dictionary<int, string> ERankActivityTypeForLocKeyMap; // 0x20
	public const string SHOW_BR_SEASON_TIPS = "BR_Season_Restart_tips";
	public const string SHOW_BR_SEASON_END_TIPS = "BR_Season_End_tips";
	private string BR_TAG_HOT_CNT_PlAYERPREFS; // 0x28
	private string BR_TAG_NEW_CNT_PlAYERPREFS; // 0x30
	private LadderRankInfo m_CurrentLadderRankInfo; // 0x38
	private LadderRankInfo m_OffSeasonDisplayLadderRankInfo; // 0x40
	private uint m_RealCurrentLadderRankSeasonID; // 0x48
	private float m_NextReqRankInfoTime; // 0x4C
	private float m_NextReqRankTaskInfoTime; // 0x50
	private float m_NextReqRankStatTime; // 0x54
	private float m_NextReqGrandmasterPositionTime; // 0x58
	private uint m_BRRankLeaderBoardMinRank; // 0x5C
	public bool HasFinishBRDailyFirstWinTask; // 0x60
	private List<uint> m_AwardsExhibitIDList; // 0x68
	private List<uint> m_ExchangeExhibitIDlist; // 0x70
	private int m_ResetMatchTipsCount; // 0x78
	public bool hasNewMapProtection; // 0x7C
	public uint newMapId; // 0x80
	public uint newMapMaxCount; // 0x84
	private float m_MultiMapBuff; // 0x88
	private uint bonusAddPointMax; // 0x8C
	private bool m_HasMultiMapBuff; // 0x90
	private bool m_HasMultiMapBuffGroup; // 0x91
	private bool m_MultiMapBuffInit; // 0x92
	private int m_BRHotTagCount; // 0x94
	private int m_BRNewTagCount; // 0x98
	private readonly Dictionary<uint, bool> m_BRNewTagDic; // 0xA0
	public uint MaxBRLadderRank; // 0xA8
	public uint MinBRLadderRank; // 0xAC
	public uint BRMinRankSort; // 0xB0
	public uint BRHistoryDataMaxDisplaySeasonNum; // 0xB4
	public const int KeyID_ShowRankRewardTipOnLobbySubSystem = 2;
	public const int KeyID_ShowRankRewardTipOnRankNavigation = 4;
	public const string KEYSHOWRANKREWARDTIP = "KeyShowRankRewardTipV2_";
	public const string RANK_EXCHANGE_MALL_CLICK = "RankExchangeMallClick_";
	public ELadderRankStages BRCrossModeBannerShowStage; // 0xB8
	private List<LadderLevelData> m_BRLadderLevelDataList; // 0xC0
	private List<int> m_BRRankListForGroupRecruit; // 0xC8
	private List<int> m_BRMaxRankListForGroupRecruit; // 0xD0
	private List<LadderLevelData> m_BRExhibitLevelDataList; // 0xD8
	private uint m_BRMinLeaderBoardScore; // 0xE0
	private uint m_BRRecentMaxRank; // 0xE4
	private Dictionary<int, int> m_BRRankMappingDic; // 0xE8
	private Dictionary<int, int> m_BRUpBoundRankMappingDic; // 0xF0
	private Dictionary<int, LeaderboardItemSimple> m_BRLeaderboardPosDic; // 0xF8
	private Dictionary<uint, LadderLevelData> m_BRLadderLevelDataDic; // 0x100
	public List<RankingWinPassDesc> BRRankingWinPassDescs; // 0x108
	public List<RankingWinPassDesc> NextSeasonBRRankingWinPassDescs; // 0x110
	public List<BRRankBonusPointActivitiesDesc> BRRankBonusPointActivities; // 0x118
	public List<RankingMultiModeBonusDesc> BRRankingCrossModeBonusList; // 0x120
	public BRRatingRankUpgradeDesc BRRatingRankUpgradeDesc; // 0x128
	private Dictionary<uint, uint> m_BRMapProtectionNum; // 0x130
	private List<MapProtectionDesc> m_MapProtectionDescsList; // 0x138
	private uint m_MaxRankSortwithFirstReward; // 0x140
	public int CacheBRPeakRankPos; // 0x144
	public int CurBRPeakRankPos; // 0x148
	public float BRPeakRankPosDelayTime; // 0x14C
	public uint BRFirstHasRewardRank; // 0x150
	public bool IsBRRankAnimationOpen; // 0x154
	public uint BRMinRankSortIdShow; // 0x158
	public uint CurShowBRSpecialMissionID; // 0x15C
	public const string KEYSHOWBRSPECIALMISSIONTIP = "Key_ShowBRSpecialMissionTip";
	public bool IsNeedBRRankMapping; // 0x160
	public bool HasUnlockRewardClaimed; // 0x161
	private List<RankingTaskInfo> m_LadderDailyMissionInfoList; // 0x168
	private uint m_InitRank; // 0x170
	private uint[] m_CurrentLadderUsedMapList; // 0x178
	private uint[] m_CurrentLadderSelectedMapList; // 0x180
	public int cachedMaxRank; // 0x188
	public bool isMaxRankDirty; // 0x18C
	public int LastPeakRankPos; // 0x190
	private RankingSeasonInfo m_CurrentSeasonInfo; // 0x198
	private CSGetCurrentOrRecentRankingSeasonConfigRes m_NextSeasonConfig; // 0x1A0
	private uint m_NextRankingSeasonID; // 0x1A8
	private float m_NextSeasonConfigRequestTime; // 0x1AC
	private RankingInfo m_LastSeasonRankInfo; // 0x1B0
	private RankingSeasonInfo m_LastSeasonInfo; // 0x1B8
	private LadderSeasonStatsInfo m_LadderSeasonInfo; // 0x1C0
	private LadderMatchDaily m_LadderDailyInfo; // 0x1C8
	private RankCard m_RankCard; // 0x1D0
	private List<int> ladderActivityTypes; // 0x1D8
	private List<RankAwardsDesc> m_CurrentSeasonAwards; // 0x1E0
	private Dictionary<uint, RankTopAwardsDesc> m_RankTopAward; // 0x1E8
	private LadderLevelData m_CurrentLadderLevelData; // 0x1F0
	private LadderLevelData m_MaxLadderLevelData; // 0x1F8
	private Dictionary<uint, List<RankMasterLevel>> m_RankMasterLevelDic; // 0x200
	public bool isLastReachPeakRank; // 0x208
	public double PeakRankThreshold; // 0x210
	public double LastPeakRankThreshold; // 0x218
	public List<LadderLevelData> RankUpRewardList; // 0x220
	private CSPlayerRankingInfoExReq m_PendingInfoRequest; // 0x228
	private Empty m_PendingSeasonRequest; // 0x230
	private CSSetShowRankReq m_PendingShowRankRequest; // 0x238
	private CSSetShowRankingCertificationReq m_PendingShowBRRankingCertificationRequest; // 0x240
	private CSSetShowRankingCertificationReq m_PendingShowCSRankingCertificationRequest; // 0x248
	private CSChooseRankingCardsReq m_PendingSetChooseRankingCardRequest; // 0x250
	private bool m_ShowCallsignRank; // 0x258
	private const int OTHER_RANKING_REQUEST_CD = 60;
	private readonly Dictionary<ulong, LadderRankInfo> m_OtherRankInfos; // 0x260
	private readonly Dictionary<ulong, CDTimeData> m_OtherRankInfoCDs; // 0x268
	private readonly Dictionary<ulong, LadderSeasonStatsInfo> m_OtherSeasonStats; // 0x270
	private readonly Dictionary<ulong, CDTimeData> m_OtherSeasonStatsCDs; // 0x278
	private LatestRankInfo m_LatestRankInfo; // 0x280
	public List<LeaderBoardInfo> ExceededPlatformFriendList; // 0x2A0
	public List<LeaderBoardInfo> ExceededFriendList; // 0x2A8
	public bool NeedRankComparisonPop; // 0x2B0
	public int SelfIndex; // 0x2B4
	private List<MapOpeningInfo> m_CurrentLadderMapOpeningInfo; // 0x2B8
	private bool m_EnableSeasonCertificationHack; // 0x2C0
	private int m_HackPreviewCase; // 0x2C4
	private readonly uint[] EmptyCertificationRanks; // 0x2C8
	private RankingSeasonMedalDesc m_SeasonMedalDesc; // 0x2D0
	private readonly UIModelLadderMatch.SeasonCertificationData m_BRCertification; // 0x2D8
	private readonly UIModelLadderMatch.SeasonCertificationData m_CSCertification; // 0x2E0
	private readonly Dictionary<ulong, UIModelLadderMatch.SeasonCertificationData> m_OtherBRCertifications; // 0x2E8
	private readonly Dictionary<ulong, UIModelLadderMatch.SeasonCertificationData> m_OtherCSCertifications; // 0x2F0

	// Properties
	public uint BRRankLeaderBoardMinRank { get; }
	public int ResetMatchTipsCount { get; set; }
	public int BRHotTagCount { get; }
	public int BRNewTagCount { get; }
	public float BRMultiMapBuff { get; }
	public uint BonusAddPointMax { get; }
	public bool HasMultiMapBuffSelf { get; set; }
	public List<LadderLevelData> BRLadderLevelDataList { get; }
	public List<int> BRRankListForGroupRecruit { get; }
	public List<int> BRMaxRankListForGroupRecruit { get; }
	public List<LadderLevelData> BRExhibitLevelDataList { get; }
	public uint BRMinLeaderBoardScore { get; }
	public uint BRRecentMaxRank { get; }
	public bool IsResetMatchRewardClaimable { get; }
	public LadderRankInfo CurrentLadderRankInfo { get; }
	private LadderRankInfo RealCurrentLadderRankInfo { get; }
	public List<RankingTaskInfo> LadderDailyMissionInfoList { get; }
	public uint[] CurrentLadderUsedMapList { get; }
	public uint[] CurrentLadderSelectedMapList { get; }
	public int CurrentRank { get; }
	public int CurrentLadderScore { get; }
	public int CurrentPeakRankPos { get; }
	public int LastSeasonPeakRankPos { get; }
	public RankingSeasonInfo CurrentSeasonInfo { get; }
	public RankingInfo LastSeasonRankInfo { get; set; }
	public RankingSeasonInfo LastSeasonInfo { get; set; }
	public LadderSeasonStatsInfo LadderSeasonStatsInfo { get; }
	public LadderMatchDaily LadderDailyInfo { get; }
	public RankCard SelectedRankCardInfo { get; }
	public Dictionary<uint, RankTopAwardsDesc> RankTopAward { get; }
	public List<RankAwardsDesc> CurrentSeasonAwards { get; }
	public LadderLevelData CurrentLadderLevelData { get; }
	public LadderLevelData MaxLadderLevelData { get; }
	public List<RankMasterLevel> RankMasterLevel { get; }
	public bool HasDailyMissionUncomplete { get; }
	public bool ShowRankUpReward { get; }
	public bool ShowCallsignRank { get; set; }
	public LatestRankInfo RankInfo { get; }
	public bool HasBRDoubleBonusValid { get; }
	public List<MapOpeningInfo> CurrentLadderMapOpeningInfo { get; }
	private static ulong SelfAccountId { get; }

	// Methods

	// RVA: 0x4980DAC Offset: 0x4980DAC VA: 0x4980DAC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4980E0C Offset: 0x4980E0C VA: 0x4980E0C
	public uint get_BRRankLeaderBoardMinRank() { }

	// RVA: 0x4980E6C Offset: 0x4980E6C VA: 0x4980E6C
	public int get_ResetMatchTipsCount() { }

	// RVA: 0x4980ECC Offset: 0x4980ECC VA: 0x4980ECC
	public void set_ResetMatchTipsCount(int value) { }

	// RVA: 0x4980F3C Offset: 0x4980F3C VA: 0x4980F3C
	public int get_BRHotTagCount() { }

	// RVA: 0x4980F94 Offset: 0x4980F94 VA: 0x4980F94
	public int get_BRNewTagCount() { }

	// RVA: 0x4980FEC Offset: 0x4980FEC VA: 0x4980FEC
	public float get_BRMultiMapBuff() { }

	// RVA: 0x498104C Offset: 0x498104C VA: 0x498104C
	public uint get_BonusAddPointMax() { }

	// RVA: 0x49810AC Offset: 0x49810AC VA: 0x49810AC
	public bool get_HasMultiMapBuffSelf() { }

	// RVA: 0x498164C Offset: 0x498164C VA: 0x498164C
	public void set_HasMultiMapBuffSelf(bool value) { }

	// RVA: 0x49816B4 Offset: 0x49816B4 VA: 0x49816B4
	public bool HasMultiMapBuff() { }

	// RVA: 0x49817BC Offset: 0x49817BC VA: 0x49817BC
	public List<LadderLevelData> get_BRLadderLevelDataList() { }

	// RVA: 0x498181C Offset: 0x498181C VA: 0x498181C
	public List<int> get_BRRankListForGroupRecruit() { }

	// RVA: 0x4981874 Offset: 0x4981874 VA: 0x4981874
	public List<int> get_BRMaxRankListForGroupRecruit() { }

	// RVA: 0x49818CC Offset: 0x49818CC VA: 0x49818CC
	public List<LadderLevelData> get_BRExhibitLevelDataList() { }

	// RVA: 0x498192C Offset: 0x498192C VA: 0x498192C
	public uint get_BRMinLeaderBoardScore() { }

	// RVA: 0x498198C Offset: 0x498198C VA: 0x498198C
	public uint get_BRRecentMaxRank() { }

	// RVA: 0x49819EC Offset: 0x49819EC VA: 0x49819EC
	public void ProcessRankingMatchParam(RankingMatchParam data) { }

	// RVA: 0x4981AD4 Offset: 0x4981AD4 VA: 0x4981AD4
	public void ForceRefreshMultiMapBuff() { }

	// RVA: 0x4981B34 Offset: 0x4981B34 VA: 0x4981B34
	public void RestInitSign() { }

	// RVA: 0x4981B8C Offset: 0x4981B8C VA: 0x4981B8C
	public bool HasBRCrossModeBonusBuff() { }

	// RVA: 0x4981BF0 Offset: 0x4981BF0 VA: 0x4981BF0
	public uint GetBRCrossModeBonusPercent() { }

	// RVA: 0x4981F8C Offset: 0x4981F8C VA: 0x4981F8C
	public void CheckAndSetRankSeletedMap(bool notify = true) { }

	// RVA: 0x49829B0 Offset: 0x49829B0 VA: 0x49829B0
	public void ReSetMapForRankLimit() { }

	// RVA: 0x4981184 Offset: 0x4981184 VA: 0x4981184
	private bool CalculateIfMultiMapBuff() { }

	// RVA: 0x4982C48 Offset: 0x4982C48 VA: 0x4982C48
	public bool CalculateIfMultiMapBuffInGroup() { }

	// RVA: 0x4983308 Offset: 0x4983308 VA: 0x4983308
	public bool isForceChooseMap(uint mapId) { }

	// RVA: 0x498347C Offset: 0x498347C VA: 0x498347C
	public void RefreshBRDailyFirstWinState() { }

	// RVA: 0x498365C Offset: 0x498365C VA: 0x498365C
	public ResourceID GetNextBRFirstRankRewardRankIcon() { }

	// RVA: 0x498397C Offset: 0x498397C VA: 0x498397C
	public void MapProtectionCountSub(uint mapID) { }

	// RVA: 0x4983BB8 Offset: 0x4983BB8 VA: 0x4983BB8
	public bool get_IsResetMatchRewardClaimable() { }

	// RVA: 0x4983D64 Offset: 0x4983D64 VA: 0x4983D64
	public bool IsResetMatchRewardVisible() { }

	// RVA: 0x49837DC Offset: 0x49837DC VA: 0x49837DC
	public LadderRankInfo get_CurrentLadderRankInfo() { }

	// RVA: 0x4983EE0 Offset: 0x4983EE0 VA: 0x4983EE0
	private LadderRankInfo get_RealCurrentLadderRankInfo() { }

	// RVA: 0x4983E50 Offset: 0x4983E50 VA: 0x4983E50
	private bool IsBRRankDisplayDelayed() { }

	// RVA: 0x4984078 Offset: 0x4984078 VA: 0x4984078
	public bool RefreshPreSettledSeasonData() { }

	// RVA: 0x49845D4 Offset: 0x49845D4 VA: 0x49845D4
	private void CacheBRRankDisplayForOffSeason(RankingInfo lastSeasonRankInfo) { }

	// RVA: 0x498476C Offset: 0x498476C VA: 0x498476C
	private LadderRankInfo CopyLadderRankInfo(LadderRankInfo rankInfo) { }

	// RVA: 0x498488C Offset: 0x498488C VA: 0x498488C
	public List<RankingTaskInfo> get_LadderDailyMissionInfoList() { }

	// RVA: 0x49848E4 Offset: 0x49848E4 VA: 0x49848E4
	public uint[] get_CurrentLadderUsedMapList() { }

	// RVA: 0x4984944 Offset: 0x4984944 VA: 0x4984944
	public uint[] get_CurrentLadderSelectedMapList() { }

	// RVA: 0x4981EE8 Offset: 0x4981EE8 VA: 0x4981EE8
	public int get_CurrentRank() { }

	// RVA: 0x498499C Offset: 0x498499C VA: 0x498499C
	public void UpdateGamePlay(uint cnt) { }

	// RVA: 0x4984A28 Offset: 0x4984A28 VA: 0x4984A28
	public int get_CurrentLadderScore() { }

	// RVA: 0x4984A8C Offset: 0x4984A8C VA: 0x4984A8C
	public int get_CurrentPeakRankPos() { }

	// RVA: 0x4984B54 Offset: 0x4984B54 VA: 0x4984B54
	public int get_LastSeasonPeakRankPos() { }

	// RVA: 0x4983C9C Offset: 0x4983C9C VA: 0x4983C9C
	public RankingSeasonInfo get_CurrentSeasonInfo() { }

	// RVA: 0x4984CE0 Offset: 0x4984CE0 VA: 0x4984CE0
	public RankingInfo get_LastSeasonRankInfo() { }

	// RVA: 0x4984D38 Offset: 0x4984D38 VA: 0x4984D38
	public void set_LastSeasonRankInfo(RankingInfo value) { }

	// RVA: 0x4984DA0 Offset: 0x4984DA0 VA: 0x4984DA0
	public RankingSeasonInfo get_LastSeasonInfo() { }

	// RVA: 0x4984E00 Offset: 0x4984E00 VA: 0x4984E00
	public void set_LastSeasonInfo(RankingSeasonInfo value) { }

	// RVA: 0x4984E68 Offset: 0x4984E68 VA: 0x4984E68
	public LadderSeasonStatsInfo get_LadderSeasonStatsInfo() { }

	// RVA: 0x4984F20 Offset: 0x4984F20 VA: 0x4984F20
	public LadderMatchDaily get_LadderDailyInfo() { }

	// RVA: 0x4984FD8 Offset: 0x4984FD8 VA: 0x4984FD8
	public RankCard get_SelectedRankCardInfo() { }

	// RVA: 0x4985090 Offset: 0x4985090 VA: 0x4985090
	public List<int> GetAvalibleRankingActivityTypes() { }

	// RVA: 0x4983F98 Offset: 0x4983F98 VA: 0x4983F98
	public bool isCurrentSeasonOpen() { }

	// RVA: 0x49850F0 Offset: 0x49850F0 VA: 0x49850F0
	public bool IsInSeasonSwitchState() { }

	// RVA: 0x4984318 Offset: 0x4984318 VA: 0x4984318
	private bool IsCurrentSeasonOpenWithoutPromotion() { }

	// RVA: 0x4984BCC Offset: 0x4984BCC VA: 0x4984BCC
	private void TryRequestNextSeasonConfig() { }

	// RVA: 0x498548C Offset: 0x498548C VA: 0x498548C
	private void CacheNextRankingSeasonID(CSPlayerRankingInfoRes nextRankingInfo) { }

	// RVA: 0x49854F8 Offset: 0x49854F8 VA: 0x49854F8
	public bool IsShowBRSeasonChangeWindow() { }

	// RVA: 0x49858B8 Offset: 0x49858B8 VA: 0x49858B8
	public bool isBonusRewardMode(uint mode) { }

	// RVA: 0x4985924 Offset: 0x4985924 VA: 0x4985924
	public Dictionary<uint, RankTopAwardsDesc> get_RankTopAward() { }

	// RVA: 0x4985984 Offset: 0x4985984 VA: 0x4985984
	public List<RankAwardsDesc> get_CurrentSeasonAwards() { }

	// RVA: 0x49859E4 Offset: 0x49859E4 VA: 0x49859E4
	public LadderLevelData get_CurrentLadderLevelData() { }

	// RVA: 0x4985AC0 Offset: 0x4985AC0 VA: 0x4985AC0
	public LadderLevelData get_MaxLadderLevelData() { }

	// RVA: 0x4985BB4 Offset: 0x4985BB4 VA: 0x4985BB4
	public bool isBRMaxRankUponMinRank() { }

	// RVA: 0x4985C2C Offset: 0x4985C2C VA: 0x4985C2C
	public bool IsBrRankUponMinRank() { }

	// RVA: 0x4985CAC Offset: 0x4985CAC VA: 0x4985CAC
	public List<RankMasterLevel> get_RankMasterLevel() { }

	// RVA: 0x4985D64 Offset: 0x4985D64 VA: 0x4985D64
	public List<RankMasterLevel> GetRankMasterLevelBySeasonID(uint seasonID) { }

	// RVA: 0x4985F34 Offset: 0x4985F34 VA: 0x4985F34
	public bool get_HasDailyMissionUncomplete() { }

	// RVA: 0x49860A8 Offset: 0x49860A8 VA: 0x49860A8
	public bool get_ShowRankUpReward() { }

	// RVA: 0x4986130 Offset: 0x4986130 VA: 0x4986130
	public void InitRankUpRewardData(uint rank_before, uint rank_after, bool hasFirstRankAward = false) { }

	// RVA: 0x4986304 Offset: 0x4986304 VA: 0x4986304 Slot: 4
	public override void Init() { }

	// RVA: 0x4986368 Offset: 0x4986368 VA: 0x4986368
	public bool CheckShowBrNewSeasonTips() { }

	// RVA: 0x498652C Offset: 0x498652C VA: 0x498652C
	public bool CheckShowBrNewSeasonItemTips() { }

	// RVA: 0x49866A8 Offset: 0x49866A8 VA: 0x49866A8
	public bool CheckShowBrSeasonEndTips() { }

	// RVA: 0x498686C Offset: 0x498686C VA: 0x498686C
	public bool CheckDuringBrSeasonEnd() { }

	// RVA: 0x498699C Offset: 0x498699C VA: 0x498699C
	public bool IsPeakRank(uint peakRankPos) { }

	// RVA: 0x4986AB0 Offset: 0x4986AB0 VA: 0x4986AB0
	public uint GetCurrentBRRankSort() { }

	// RVA: 0x4986B18 Offset: 0x4986B18 VA: 0x4986B18
	public uint GetBRRankSortByRank(uint rank) { }

	// RVA: 0x4986BD0 Offset: 0x4986BD0 VA: 0x4986BD0
	public int GetCurrentPeakRankPos() { }

	// RVA: 0x4986C40 Offset: 0x4986C40 VA: 0x4986C40
	public bool IsCurrentPeakRank() { }

	// RVA: 0x4986CA4 Offset: 0x4986CA4 VA: 0x4986CA4
	public int PeakRankScore(double brScore) { }

	// RVA: 0x4986E7C Offset: 0x4986E7C VA: 0x4986E7C
	public bool IsLastSeasonPeakRank(uint peakRankPos) { }

	// RVA: 0x4986F80 Offset: 0x4986F80 VA: 0x4986F80
	public bool get_ShowCallsignRank() { }

	// RVA: 0x4986FE0 Offset: 0x4986FE0 VA: 0x4986FE0
	public void set_ShowCallsignRank(bool value) { }

	// RVA: 0x4987048 Offset: 0x4987048 VA: 0x4987048
	public bool ShowRankingCertification(JAOINJHFCPM matchMode) { }

	[IDTag(0)]
	// RVA: 0x4987174 Offset: 0x4987174 VA: 0x4987174
	public ResourceID GetRankIcon(int rank, uint peakRankPos, LadderRankIconType iconType = 1) { }

	[IDTag(1)]
	// RVA: 0x4987540 Offset: 0x4987540 VA: 0x4987540
	public ResourceID GetRankIcon(int rank, uint peakRankPos, ref float scale, LadderRankIconType iconType = 1) { }

	// RVA: 0x49876D0 Offset: 0x49876D0 VA: 0x49876D0
	public void GetRankIconAndUIFX(int rank, uint peakRankPos, ref ResourceID iconRes, ref ResourceID effectRes, LadderRankIconType iconType = 1) { }

	// RVA: 0x4987838 Offset: 0x4987838 VA: 0x4987838
	public void GetSuperBigRankIconCDNAndUIFX(int rank, uint peakRankPos, out string iconCDNUrl, out ResourceID effectRes) { }

	// RVA: 0x49879F8 Offset: 0x49879F8 VA: 0x49879F8
	public bool IsShowBRRankNoDropDivisionCard() { }

	// RVA: 0x4987B44 Offset: 0x4987B44 VA: 0x4987B44
	public void RequestBRRankingMatchGrandmasterPositions(HttpManager.EHttpChannel channel = 0, bool immediately = false) { }

	// RVA: 0x4987E14 Offset: 0x4987E14 VA: 0x4987E14
	public bool IsBRRankCardProtect() { }

	// RVA: 0x4987EE8 Offset: 0x4987EE8 VA: 0x4987EE8
	public string GetRankName(int rank, uint peakRankPos) { }

	// RVA: 0x49882B0 Offset: 0x49882B0 VA: 0x49882B0
	public LeaderboardItemSimple GetBRGrandMasterLeaderboardItemDisplayInfo() { }

	// RVA: 0x498856C Offset: 0x498856C VA: 0x498856C
	public int GetBRGrandMasterThreshold() { }

	// RVA: 0x4988704 Offset: 0x4988704 VA: 0x4988704
	public void ResquestRankMasterLevelInfo(uint seasonID, LoadingType loadingType = 0, uint httpOption = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4988034 Offset: 0x4988034 VA: 0x4988034
	public int GetCurrentRankMasterLevel() { }

	// RVA: 0x49872E4 Offset: 0x49872E4 VA: 0x49872E4
	public int GetRankMasterLevel(int position) { }

	// RVA: 0x498896C Offset: 0x498896C VA: 0x498896C
	public RankMasterLevel GetBRMasterLevelDataByMasterLevel(uint masterLevel) { }

	// RVA: 0x4988B58 Offset: 0x4988B58 VA: 0x4988B58
	public void GetBRLadderMatchNextShowRankInfo(ref uint nextRank, ref uint nextMasterLevel) { }

	// RVA: 0x4988E00 Offset: 0x4988E00 VA: 0x4988E00
	public int GetLastSeasonRankMasterLevel() { }

	// RVA: 0x498520C Offset: 0x498520C VA: 0x498520C
	public void GetSeasonInfoConfigFromServer(UIModelLadderMatch.OnFinishedDelegate onFinished, uint httpOp = 0, bool immediately = false) { }

	// RVA: 0x498915C Offset: 0x498915C VA: 0x498915C
	public void UpdateSeasonChangeAwardConfig(CSGetCurrentOrRecentRankingSeasonConfigRes season_info_res) { }

	// RVA: 0x498984C Offset: 0x498984C VA: 0x498984C
	private void ProcessBRRankMapping() { }

	// RVA: 0x49838AC Offset: 0x49838AC VA: 0x49838AC
	public int GetBRMappingRank(int rank) { }

	// RVA: 0x4989A68 Offset: 0x4989A68 VA: 0x4989A68
	public int GetBRUpBoundMappingRank(int rank) { }

	// RVA: 0x4989B38 Offset: 0x4989B38 VA: 0x4989B38
	public List<LadderLevelData> GetLevelDataByRankStage(uint rankStage) { }

	// RVA: 0x4989C58 Offset: 0x4989C58 VA: 0x4989C58
	public List<LadderLevelData> GetLevelDataByRankGroup(uint rankGroup) { }

	// RVA: 0x4989D78 Offset: 0x4989D78 VA: 0x4989D78
	public List<BaseItemInfo> GetBRUnlockRewardLevelData() { }

	// RVA: 0x498A3D0 Offset: 0x498A3D0 VA: 0x498A3D0
	public void ProcessSeasonInfoConfig(CSGetCurrentOrRecentRankingSeasonConfigRes season_info_res) { }

	// RVA: 0x498B7B0 Offset: 0x498B7B0 VA: 0x498B7B0
	public int GetBRRankBonusRadio() { }

	// RVA: 0x498AAFC Offset: 0x498AAFC VA: 0x498AAFC
	private bool ShouldCacheNextSeasonConfig(CSGetCurrentOrRecentRankingSeasonConfigRes seasonInfoRes) { }

	// RVA: 0x4984290 Offset: 0x4984290 VA: 0x4984290
	private void PromoteNextSeasonConfigIfOpen() { }

	// RVA: 0x498AA2C Offset: 0x498AA2C VA: 0x498AA2C
	private bool IsNextSeasonConfigOpen() { }

	// RVA: 0x498AC00 Offset: 0x498AC00 VA: 0x498AC00
	private void SetCurSeansonBRLevelData(uint SeasonId) { }

	// RVA: 0x498BA68 Offset: 0x498BA68 VA: 0x498BA68
	public void RequestClaimBRWinPassReward(uint[] stages) { }

	// RVA: 0x498BC78 Offset: 0x498BC78 VA: 0x498BC78
	public bool HasClaimableBRWinPassReward() { }

	// RVA: 0x498BE3C Offset: 0x498BE3C VA: 0x498BE3C
	public ERanking.WinPassStatus GetWinPassRewardStatesByStage(uint stage) { }

	// RVA: 0x498C030 Offset: 0x498C030 VA: 0x498C030
	public List<MatchResultTaskInfo> GetBRWinPassMatchResultTaskInfosList() { }

	// RVA: 0x498B3F8 Offset: 0x498B3F8 VA: 0x498B3F8
	private void SetBRFirstRankReward(List<BRFirstRankRewardsDesc> brFirstRankRewardDescs) { }

	// RVA: 0x498C6CC Offset: 0x498C6CC VA: 0x498C6CC
	public void ProcessRankFirstWin(RankingMatchParam _param) { }

	// RVA: 0x498C768 Offset: 0x498C768 VA: 0x498C768
	public void ProcessLadderActivityInfo(CSGetRankingActivityConfigRes _res) { }

	// RVA: 0x498C9EC Offset: 0x498C9EC VA: 0x498C9EC
	public void RefreshRankInfo(uint httpOp = 0, LoadingType loadingType = 0, bool forceFetch = false, HttpManager.EHttpChannel channel = 0, bool login = false) { }

	// RVA: 0x498CE6C Offset: 0x498CE6C VA: 0x498CE6C
	public void RefreshRankTaskInfo(uint httpOp = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x498D174 Offset: 0x498D174 VA: 0x498D174
	public void InitBRRankInfo(bool silence = false) { }

	// RVA: 0x498CC00 Offset: 0x498CC00 VA: 0x498CC00
	public void GetRankInfoFromServer(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, bool login = false) { }

	// RVA: 0x498D374 Offset: 0x498D374 VA: 0x498D374
	private void AfterGetBRRankInfo(CSPlayerRankingInfoRes ranking_info_res, bool initBrRankInfo = false, bool isFromBRRankingInfoRes = false, CSPlayerRankingInfoRes previousSeasonRankingInfo) { }

	// RVA: 0x498D950 Offset: 0x498D950 VA: 0x498D950
	private RankingInfo CreateLastSeasonRankInfo(CSPlayerRankingInfoRes previousSeasonRankingInfo, uint currentSeasonID) { }

	// RVA: 0x498DF94 Offset: 0x498DF94 VA: 0x498DF94
	public void ProcessMapProtectionDescs(List<MapProtectionDesc> mapProtectionDescs) { }

	// RVA: 0x498DFFC Offset: 0x498DFFC VA: 0x498DFFC
	public List<MapProtectionDesc> GetCurEffectMapProtectionDesc(uint mapId, uint matchMode) { }

	// RVA: 0x498DA3C Offset: 0x498DA3C VA: 0x498DA3C
	public void ProcessMapProtectionInfo(List<MapProtectionCnt> mapProtectionCnts) { }

	// RVA: 0x498E39C Offset: 0x498E39C VA: 0x498E39C
	public uint GetBRProtectionCnt(uint mapId) { }

	// RVA: 0x498E460 Offset: 0x498E460 VA: 0x498E460
	public string GetMapProtectionDescString(uint mapId, uint matchMode, bool isPickItemDesc = false) { }

	// RVA: 0x498E990 Offset: 0x498E990 VA: 0x498E990
	public void GetRecentMaxRankInfo(uint httpOp = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 2) { }

	// RVA: 0x498EBA0 Offset: 0x498EBA0 VA: 0x498EBA0
	public void UpdateRecentMaxRank(uint brCurRank) { }

	// RVA: 0x498CF74 Offset: 0x498CF74 VA: 0x498CF74
	public void GetDailyMissionFromServer(uint httpOp = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x498EC0C Offset: 0x498EC0C VA: 0x498EC0C
	public void ProcessBRRankDailyTaskInfo(List<RankingTaskInfo> tasks) { }

	// RVA: 0x498EF24 Offset: 0x498EF24 VA: 0x498EF24
	public void UpdateBRRankDailyTaskInfo(List<RankingTaskUpdateInfo> updateInfo, ref bool hasFinishDailyBRTaskThisMatch) { }

	// RVA: 0x498F2A4 Offset: 0x498F2A4 VA: 0x498F2A4
	public void SetShowRank(bool showRank) { }

	// RVA: 0x498F518 Offset: 0x498F518 VA: 0x498F518
	public void SetShowRankingCertificationUI(JAOINJHFCPM matchMode, bool show) { }

	// RVA: 0x498F5E0 Offset: 0x498F5E0 VA: 0x498F5E0
	public void CommitShowRankingCertification(JAOINJHFCPM matchMode) { }

	// RVA: 0x498F994 Offset: 0x498F994 VA: 0x498F994
	public void SetShowBRRankingCertification(bool show) { }

	// RVA: 0x498F6E0 Offset: 0x498F6E0 VA: 0x498F6E0
	public void SetShowCSRankingCertification(bool show) { }

	// RVA: 0x498FC10 Offset: 0x498FC10 VA: 0x498FC10
	public void OnBRSpecialMissionTipClick() { }

	// RVA: 0x498FE58 Offset: 0x498FE58 VA: 0x498FE58
	public bool HasClaimAllBRWinPassReward() { }

	// RVA: 0x49843E4 Offset: 0x49843E4 VA: 0x49843E4
	public void RefreshBRWinPassRewardTipState() { }

	// RVA: 0x498ED30 Offset: 0x498ED30 VA: 0x498ED30
	public void RefreshBRSpecialMissionTipState() { }

	// RVA: 0x4990000 Offset: 0x4990000 VA: 0x4990000
	public RankingTaskInfo GetCurBRSpecialMissionInfo() { }

	// RVA: 0x49901E0 Offset: 0x49901E0 VA: 0x49901E0
	public void AfterBRLadderMatch(MatchIncome incomeData, MatchStats statsData) { }

	// RVA: 0x499043C Offset: 0x499043C VA: 0x499043C
	public void SetBRCrossModeBannerShowStage(uint rankBefore, uint rankAfter, bool needRefreshQuickStart = false) { }

	// RVA: 0x4990784 Offset: 0x4990784 VA: 0x4990784
	public void ChooseRankCard(uint cardId) { }

	// RVA: 0x49909A4 Offset: 0x49909A4 VA: 0x49909A4
	public bool GetPlayerRankingSeasonStats(LoadingType loadingType = 0) { }

	// RVA: 0x4990C0C Offset: 0x4990C0C VA: 0x4990C0C
	public void RequestRankingInfoById(ulong accountId, LoadingType loadingType = 0) { }

	// RVA: 0x49910E8 Offset: 0x49910E8 VA: 0x49910E8
	public LadderRankInfo GetCurrentLadderRankInfoById(ulong accountId) { }

	// RVA: 0x49911F8 Offset: 0x49911F8 VA: 0x49911F8
	public int GetRankMasterLevelById(ulong accountId) { }

	// RVA: 0x49912C4 Offset: 0x49912C4 VA: 0x49912C4
	public void RequestRankingSeasonStatsById(ulong accountId, LoadingType loadingType = 0) { }

	// RVA: 0x4991658 Offset: 0x4991658 VA: 0x4991658
	public LadderSeasonStatsInfo GetLadderSeasonStatsInfoById(ulong accountId) { }

	// RVA: 0x4991010 Offset: 0x4991010 VA: 0x4991010
	private static bool IsInRequestCD(Dictionary<ulong, CDTimeData> cdDict, ulong accountId) { }

	// RVA: 0x4991770 Offset: 0x4991770 VA: 0x4991770
	private static LadderRankInfo CreateLadderRankInfo(CSPlayerRankingInfoRes res) { }

	// RVA: 0x499184C Offset: 0x499184C VA: 0x499184C
	public void GetSelfBRRankLeaderBoardPos() { }

	// RVA: 0x4991AEC Offset: 0x4991AEC VA: 0x4991AEC
	public bool HasPlayerEnterBRRankLobbyBefore() { }

	// RVA: 0x4991D08 Offset: 0x4991D08 VA: 0x4991D08
	public void SetHasPlayerEnterBRRankLobbyKey(bool value) { }

	// RVA: 0x4991EB4 Offset: 0x4991EB4 VA: 0x4991EB4
	public void ClaimRankingResetReward() { }

	// RVA: 0x499209C Offset: 0x499209C VA: 0x499209C
	public void UpdateRankCard(uint[] _cardInfo) { }

	// RVA: 0x4992194 Offset: 0x4992194 VA: 0x4992194
	public void RequestError() { }

	// RVA: 0x4992368 Offset: 0x4992368 VA: 0x4992368 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x49924EC Offset: 0x49924EC VA: 0x49924EC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x499292C Offset: 0x499292C VA: 0x499292C
	public void ResetCrossModeBannerShowStage() { }

	// RVA: 0x4992984 Offset: 0x4992984 VA: 0x4992984
	public bool IsBefAndAfterMatchBothPeakRank() { }

	// RVA: 0x4992A04 Offset: 0x4992A04 VA: 0x4992A04
	public int GetCacheRankMasterLevel() { }

	// RVA: 0x4985608 Offset: 0x4985608 VA: 0x4985608
	public void SetSeasonChangeInfo(uint season_id) { }

	// RVA: 0x4992A68 Offset: 0x4992A68 VA: 0x4992A68
	public LatestRankInfo get_RankInfo() { }

	// RVA: 0x4992AD4 Offset: 0x4992AD4 VA: 0x4992AD4
	public void SetLatestRankInfo(bool isRank, uint rankBefore, uint rankAfter, int scoreBefore, int scoreAfter) { }

	// RVA: 0x4992B88 Offset: 0x4992B88 VA: 0x4992B88
	private bool CheckIsNeedRankComparePop() { }

	// RVA: 0x4992E80 Offset: 0x4992E80 VA: 0x4992E80
	public bool get_HasBRDoubleBonusValid() { }

	// RVA: 0x4982958 Offset: 0x4982958 VA: 0x4982958
	public List<MapOpeningInfo> get_CurrentLadderMapOpeningInfo() { }

	// RVA: 0x498B6D4 Offset: 0x498B6D4 VA: 0x498B6D4
	public void SetSelectedLadderMap() { }

	// RVA: 0x4992F7C Offset: 0x4992F7C VA: 0x4992F7C
	public void UpdateCurrentLadderMapOpeningInfo() { }

	// RVA: 0x498DD40 Offset: 0x498DD40 VA: 0x498DD40
	public void GetSeasonData(uint season_id, uint rank_point, uint httpOption = 0, HttpManager.Priority priority = 0) { }

	// RVA: 0x4993538 Offset: 0x4993538 VA: 0x4993538
	public void CheckPeakChanged() { }

	// RVA: 0x4993938 Offset: 0x4993938 VA: 0x4993938
	public bool IsReachRankThreshold() { }

	// RVA: 0x49939C8 Offset: 0x49939C8 VA: 0x49939C8
	public string GetCdnUrlSeasonBg() { }

	// RVA: 0x4993A80 Offset: 0x4993A80 VA: 0x4993A80
	public void SetSeasonChangeData(uint seasonID, uint lastSeasonRank, uint lastSeasonRankPoint, uint seasonRank, uint seasonRankPoint, int currentPos, int currentThreshod, int lastPos, int lastThreshold) { }

	// RVA: 0x4993C94 Offset: 0x4993C94 VA: 0x4993C94
	public BRRankScoreDetailInfo HandleBRRankScoreDetailsAllScore(MatchIncome income, uint rank) { }

	// RVA: 0x4993E68 Offset: 0x4993E68 VA: 0x4993E68
	public bool IsEnterGroupRankEffectUnlocked(int rank) { }

	// RVA: 0x4993F14 Offset: 0x4993F14 VA: 0x4993F14
	public float CalcBRSeasonKD(uint gameCount, uint kills, uint wins) { }

	// RVA: 0x4993FAC Offset: 0x4993FAC VA: 0x4993FAC
	public ResourceID GetLadderIconByLowestScore(uint score) { }

	// RVA: 0x49941F8 Offset: 0x49941F8 VA: 0x49941F8
	public void AddBRItemTagCount() { }

	// RVA: 0x499452C Offset: 0x499452C VA: 0x499452C
	public void ClearBRNewHotTagCountPlayerPrefs() { }

	// RVA: 0x4994688 Offset: 0x4994688 VA: 0x4994688
	public bool IsShowBRHotTag() { }

	// RVA: 0x4994938 Offset: 0x4994938 VA: 0x4994938
	public bool IsShowBRNewTag() { }

	[IDTag(0)]
	// RVA: 0x49870FC Offset: 0x49870FC VA: 0x49870FC
	private UIModelLadderMatch.SeasonCertificationData GetCertData(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x4994B60 Offset: 0x4994B60 VA: 0x4994B60
	private UIModelLadderMatch.SeasonCertificationData GetCertData(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x4994D1C Offset: 0x4994D1C VA: 0x4994D1C
	private Dictionary<ulong, UIModelLadderMatch.SeasonCertificationData> GetOtherCertDict(JAOINJHFCPM matchMode) { }

	// RVA: 0x4994D94 Offset: 0x4994D94 VA: 0x4994D94
	private static ulong get_SelfAccountId() { }

	// RVA: 0x4990FB0 Offset: 0x4990FB0 VA: 0x4990FB0
	private static bool IsSelfAccount(ulong accountId) { }

	// RVA: 0x4994E38 Offset: 0x4994E38 VA: 0x4994E38
	public int GetSeasonCertificationHackCase() { }

	// RVA: 0x4994E90 Offset: 0x4994E90 VA: 0x4994E90
	public void DebugSetSeasonCertificationHack(bool enable, int previewCase) { }

	// RVA: 0x49950E0 Offset: 0x49950E0 VA: 0x49950E0
	private void ApplySeasonCertificationHack(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997108 Offset: 0x4997108 VA: 0x4997108
	private void ApplyHackDisplayFields(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997468 Offset: 0x4997468 VA: 0x4997468
	private RankingCertificationSummary CreateDisplayCertificationSummary(RankingCertificationRecord record) { }

	// RVA: 0x4996D34 Offset: 0x4996D34 VA: 0x4996D34
	private float GetHackPeakForRank(JAOINJHFCPM matchMode, uint rank, float heroicPeak, float masterPeak, float gmPeak) { }

	// RVA: 0x4996C14 Offset: 0x4996C14 VA: 0x4996C14
	private RankingCertificationRecord CreateCertificationRecord(uint rank, float[] ratings, float currentRating, float peakRating, ERankingCertification.Level level, bool isRatingReady) { }

	// RVA: 0x4996FF0 Offset: 0x4996FF0 VA: 0x4996FF0
	private RankingCertificationChange CreateCertificationChange(RankingCertificationRecord before, RankingCertificationRecord after, bool isNearNextMedal, bool isRankStageReset, bool disableRematch) { }

	// RVA: 0x4997640 Offset: 0x4997640 VA: 0x4997640
	private float[] CopyRatings(float[] ratings) { }

	// RVA: 0x4997728 Offset: 0x4997728 VA: 0x4997728
	public uint GetCurrentCertificationRank(JAOINJHFCPM matchMode) { }

	// RVA: 0x49977EC Offset: 0x49977EC VA: 0x49977EC
	private bool TryGetLiveCertificationRank(JAOINJHFCPM matchMode, ulong accountId, out uint rank, out bool isPeak) { }

	// RVA: 0x499795C Offset: 0x499795C VA: 0x499795C
	public List<uint> GetCertificationRanks(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997A88 Offset: 0x4997A88 VA: 0x4997A88
	public List<RankingCertificationRecord> GetLocalCertificationRecords(JAOINJHFCPM matchMode) { }

	// RVA: 0x4996B80 Offset: 0x4996B80 VA: 0x4996B80
	private uint[] GetCertificationRankArray(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997B54 Offset: 0x4997B54 VA: 0x4997B54
	private uint GetMinCertificationRank(JAOINJHFCPM matchMode) { }

	// RVA: 0x499659C Offset: 0x499659C VA: 0x499659C
	private uint GetCertificationRankByIndex(JAOINJHFCPM matchMode, int index) { }

	// RVA: 0x4997548 Offset: 0x4997548 VA: 0x4997548
	private uint GetRankStageByRank(JAOINJHFCPM matchMode, uint rank) { }

	// RVA: 0x4997CCC Offset: 0x4997CCC VA: 0x4997CCC
	public List<float> GetRecentMatchRatings(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997EAC Offset: 0x4997EAC VA: 0x4997EAC
	public float GetSeasonBestRating(JAOINJHFCPM matchMode) { }

	// RVA: 0x4997F34 Offset: 0x4997F34 VA: 0x4997F34
	public List<bool> GetExcludedMatchFlags(JAOINJHFCPM matchMode) { }

	// RVA: 0x499810C Offset: 0x499810C VA: 0x499810C
	private List<bool> BuildExcludedMatchFlags(float[] ratings, int protectCount) { }

	// RVA: 0x4998544 Offset: 0x4998544 VA: 0x4998544
	public static string FormatCertificationRating(float rating) { }

	// RVA: 0x499869C Offset: 0x499869C VA: 0x499869C
	private static Decimal RoundCertificationRating(float rating) { }

	[IDTag(0)]
	// RVA: 0x49987B4 Offset: 0x49987B4 VA: 0x49987B4
	public float GetRecentAverageRating(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x499883C Offset: 0x499883C VA: 0x499883C
	public float GetRecentAverageRating(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x499699C Offset: 0x499699C VA: 0x499699C
	private float ComputeExcludedAverage(float[] ratings) { }

	// RVA: 0x4998998 Offset: 0x4998998 VA: 0x4998998
	public int GetCertificationMatchCount(JAOINJHFCPM matchMode) { }

	// RVA: 0x4998A70 Offset: 0x4998A70 VA: 0x4998A70
	public int GetCertificationRequiredMatchCount() { }

	// RVA: 0x4998094 Offset: 0x4998094 VA: 0x4998094
	public int GetProtectMatchCount() { }

	// RVA: 0x4998AE8 Offset: 0x4998AE8 VA: 0x4998AE8
	public float GetSilverMedalPoint() { }

	// RVA: 0x4998B60 Offset: 0x4998B60 VA: 0x4998B60
	public float GetGoldMedalPoint() { }

	// RVA: 0x4998BD8 Offset: 0x4998BD8 VA: 0x4998BD8
	private float GetTipsPointThreshold() { }

	// RVA: 0x4998C50 Offset: 0x4998C50 VA: 0x4998C50
	public bool IsSeasonCertificationOpen(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x4998DA0 Offset: 0x4998DA0 VA: 0x4998DA0
	public bool ShouldShowSeasonCertification(JAOINJHFCPM matchMode) { }

	[IDTag(0)]
	// RVA: 0x4998E14 Offset: 0x4998E14 VA: 0x4998E14
	public bool ShouldShowSeasonCertification(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x4998F58 Offset: 0x4998F58 VA: 0x4998F58
	private bool IsCertificationSeasonOpen(JAOINJHFCPM matchMode) { }

	// RVA: 0x4999050 Offset: 0x4999050 VA: 0x4999050
	private bool IsCertificationRankReached(JAOINJHFCPM matchMode, ulong accountId) { }

	[IDTag(0)]
	// RVA: 0x499912C Offset: 0x499912C VA: 0x499912C
	public bool IsCertificationMatchCountReached(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x4999248 Offset: 0x4999248 VA: 0x4999248
	public bool IsCertificationMatchCountReached(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x4999348 Offset: 0x4999348 VA: 0x4999348
	public bool IsCertificationScoreReached(JAOINJHFCPM matchMode) { }

	// RVA: 0x49993C8 Offset: 0x49993C8 VA: 0x49993C8
	public bool TryGetLocalRankingDisplayCertification(JAOINJHFCPM matchMode, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x4999504 Offset: 0x4999504 VA: 0x4999504
	public bool TryGetLocalRankingCertification(JAOINJHFCPM matchMode, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x4999684 Offset: 0x4999684 VA: 0x4999684
	public bool TryGetDisplayCertification(JAOINJHFCPM matchMode, bool show, RankingCertificationSummary summary, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x4999764 Offset: 0x4999764 VA: 0x4999764
	private ERatingLevel GetSummaryDisplayLevel(JAOINJHFCPM matchMode, bool show, ERankingCertification.Level certificationLevel) { }

	// RVA: 0x4999854 Offset: 0x4999854 VA: 0x4999854
	public bool TryGetProfileDisplayCertification(BaseProfileInfo profile, JAOINJHFCPM matchMode, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x49999E4 Offset: 0x49999E4 VA: 0x49999E4
	public bool TryGetGroupMemberDisplayCertification(GroupMemberInfo member, JAOINJHFCPM matchMode, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x4999C58 Offset: 0x4999C58 VA: 0x4999C58
	public bool IsCertificationNewlyUnlocked(JAOINJHFCPM matchMode) { }

	// RVA: 0x4999EEC Offset: 0x4999EEC VA: 0x4999EEC
	public ERatingLevel GetCertificationLevelBeforeMatch(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A00C Offset: 0x499A00C VA: 0x499A00C
	public bool IsCertificationFirstScore(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A11C Offset: 0x499A11C VA: 0x499A11C
	public float GetRecentAverageRatingDelta(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A280 Offset: 0x499A280 VA: 0x499A280
	public bool IsSeasonBestThisMatch(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A3EC Offset: 0x499A3EC VA: 0x499A3EC
	public ERankingCertification.RatingSkipReason GetCertificationRatingSkipReason(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A4B8 Offset: 0x499A4B8 VA: 0x499A4B8
	public bool IsNearNextMedal(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A578 Offset: 0x499A578 VA: 0x499A578
	public bool IsNearSilverMedal(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A738 Offset: 0x499A738 VA: 0x499A738
	public bool IsNearGoldMedal(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A900 Offset: 0x499A900 VA: 0x499A900
	private bool IsNearNextCertificationMedal(JAOINJHFCPM matchMode) { }

	// RVA: 0x499A9F4 Offset: 0x499A9F4 VA: 0x499A9F4
	public bool IsCertificationRankStageResetThisMatch(JAOINJHFCPM matchMode) { }

	// RVA: 0x499AAB4 Offset: 0x499AAB4 VA: 0x499AAB4
	public bool TryGetCertificationRatingBeforeMatch(JAOINJHFCPM matchMode, out float rating) { }

	// RVA: 0x499ABB8 Offset: 0x499ABB8 VA: 0x499ABB8
	public bool ShouldShowSeasonCertificationLarge(JAOINJHFCPM matchMode) { }

	// RVA: 0x499ACD8 Offset: 0x499ACD8 VA: 0x499ACD8
	public bool IsSeasonCertificationLargeOutside(JAOINJHFCPM matchMode) { }

	// RVA: 0x499AD64 Offset: 0x499AD64 VA: 0x499AD64
	public bool ShouldShowSeasonCertificationItem(JAOINJHFCPM matchMode) { }

	// RVA: 0x499AEC0 Offset: 0x499AEC0 VA: 0x499AEC0
	public bool IsDisableRematchBySeasonCertification() { }

	// RVA: 0x499B06C Offset: 0x499B06C VA: 0x499B06C
	public string GetCurrentRankMedalProgressText(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x499B1F8 Offset: 0x499B1F8 VA: 0x499B1F8
	public bool TryGetRankCertification(JAOINJHFCPM matchMode, uint rank, out ERatingLevel level, out float peakRating) { }

	[IDTag(0)]
	// RVA: 0x499B2A8 Offset: 0x499B2A8 VA: 0x499B2A8
	public bool TryGetRankCertification(JAOINJHFCPM matchMode, uint rank, ulong accountId, out ERatingLevel level, out float peakRating) { }

	// RVA: 0x499B498 Offset: 0x499B498 VA: 0x499B498
	public ERatingLevel GetSeasonCertificationLevel(JAOINJHFCPM matchMode) { }

	// RVA: 0x499B55C Offset: 0x499B55C VA: 0x499B55C
	public string GetRankMainPageBG(JAOINJHFCPM matchMode, bool useMedalBG = true) { }

	// RVA: 0x499B894 Offset: 0x499B894 VA: 0x499B894
	public string GetRankResultPageBG() { }

	// RVA: 0x499B980 Offset: 0x499B980 VA: 0x499B980
	public ResourceID GetRankResultBGEffect(JAOINJHFCPM matchMode) { }

	// RVA: 0x499B6F8 Offset: 0x499B6F8 VA: 0x499B6F8
	private ERatingLevel GetRankBGMedal(JAOINJHFCPM matchMode) { }

	// RVA: 0x499B7F0 Offset: 0x499B7F0 VA: 0x499B7F0
	private static string PickRankBG(ERatingLevel medal, string normalBG, string goldBG, string silverBG) { }

	// RVA: 0x499BC20 Offset: 0x499BC20 VA: 0x499BC20
	public ERatingLevel GetRecentRatingLevel(JAOINJHFCPM matchMode) { }

	// RVA: 0x499BE7C Offset: 0x499BE7C VA: 0x499BE7C
	public ERatingLevel GetSeasonBestRatingLevel(JAOINJHFCPM matchMode) { }

	// RVA: 0x4999BF0 Offset: 0x4999BF0 VA: 0x4999BF0
	private ERankingCertification.Level ToProtoCertificationLevel(uint certificationLevel) { }

	// RVA: 0x4999614 Offset: 0x4999614 VA: 0x4999614
	private ERatingLevel ToRatingLevel(ERankingCertification.Level level) { }

	// RVA: 0x499BF68 Offset: 0x499BF68 VA: 0x499BF68
	public string GetCertificationRankDisplayName(uint rank, JAOINJHFCPM matchMode) { }

	// RVA: 0x499C0F4 Offset: 0x499C0F4 VA: 0x499C0F4
	public string GetLiveRankDisplayName(JAOINJHFCPM matchMode) { }

	// RVA: 0x498B61C Offset: 0x498B61C VA: 0x498B61C
	public void SetSeasonMedalDesc(RankingSeasonMedalDesc desc) { }

	[IDTag(1)]
	// RVA: 0x498DCB0 Offset: 0x498DCB0 VA: 0x498DCB0
	public void SetCertificationInfo(RankingCertificationInfo info, JAOINJHFCPM matchMode, bool show) { }

	[IDTag(0)]
	// RVA: 0x499C1F0 Offset: 0x499C1F0 VA: 0x499C1F0
	public void SetCertificationInfo(RankingCertificationInfo info, JAOINJHFCPM matchMode, bool show, ulong accountId) { }

	// RVA: 0x4990640 Offset: 0x4990640 VA: 0x4990640
	public void ApplyCertificationChange(RankingCertificationChange change, JAOINJHFCPM matchMode) { }

	// RVA: 0x499C370 Offset: 0x499C370 VA: 0x499C370
	private void RefreshRematchBySeasonCertification(bool wasDisableRematch) { }

	// RVA: 0x499C97C Offset: 0x499C97C VA: 0x499C97C
	public void ClearCertificationLastChange() { }

	// RVA: 0x499CA08 Offset: 0x499CA08 VA: 0x499CA08
	public void FillFakeMatchResultSeasonCertification(MatchIncome income, MatchStats stats) { }

	// RVA: 0x499C7FC Offset: 0x499C7FC VA: 0x499C7FC
	private RankingCertificationInfo EnsureInfo(JAOINJHFCPM matchMode) { }

	// RVA: 0x499C610 Offset: 0x499C610 VA: 0x499C610
	private void UpsertRecord(JAOINJHFCPM matchMode, RankingCertificationRecord record) { }

	// RVA: 0x499C484 Offset: 0x499C484 VA: 0x499C484
	private void RemoveRecord(JAOINJHFCPM matchMode, uint rank) { }

	[IDTag(0)]
	// RVA: 0x4996F64 Offset: 0x4996F64 VA: 0x4996F64
	private RankingCertificationRecord GetCurrentCertificationRecord(JAOINJHFCPM matchMode) { }

	[IDTag(1)]
	// RVA: 0x49988E0 Offset: 0x49988E0 VA: 0x49988E0
	private RankingCertificationRecord GetCurrentCertificationRecord(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x499B3E0 Offset: 0x499B3E0 VA: 0x499B3E0
	private RankingCertificationRecord GetCertificationRecord(JAOINJHFCPM matchMode, uint rank, ulong accountId) { }

	// RVA: 0x499CCCC Offset: 0x499CCCC VA: 0x499CCCC
	private RankingCertificationRecord FindRecordByRank(List<RankingCertificationRecord> records, uint rank) { }

	// RVA: 0x49966F8 Offset: 0x49966F8 VA: 0x49966F8
	private uint ResolveHackCurrentRank(JAOINJHFCPM matchMode, uint forcedRank) { }

	// RVA: 0x499CDEC Offset: 0x499CDEC VA: 0x499CDEC
	private bool ContainsCertificationRank(uint[] ranks, uint rank) { }

	// RVA: 0x49963C4 Offset: 0x49963C4 VA: 0x49963C4
	private void EnsureHackSeasonMedalDesc() { }

	// RVA: 0x499CFF4 Offset: 0x499CFF4 VA: 0x499CFF4
	private uint[] BuildHackDefaultRanks(JAOINJHFCPM matchMode) { }

	// RVA: 0x499D360 Offset: 0x499D360 VA: 0x499D360
	private uint FindLatestRankByStage(JAOINJHFCPM matchMode, uint stage) { }

	// RVA: 0x499CEA8 Offset: 0x499CEA8 VA: 0x499CEA8
	private uint MapLiveRankToCertificationSlot(JAOINJHFCPM matchMode, uint liveRank) { }

	// RVA: 0x4997E34 Offset: 0x4997E34 VA: 0x4997E34
	private float[] GetCurrentRecentRatings(JAOINJHFCPM matchMode) { }

	// RVA: 0x4999E70 Offset: 0x4999E70 VA: 0x4999E70
	private int GetProtoCertificationLevel(RankingCertificationRecord record) { }

	// RVA: 0x4996E08 Offset: 0x4996E08 VA: 0x4996E08
	private ERankingCertification.Level ToProtoLevelByMedalPoint(float rating) { }

	// RVA: 0x499BD0C Offset: 0x499BD0C VA: 0x499BD0C
	public ERatingLevel ToRatingLevelByMedalPoint(float rating) { }

	// RVA: 0x499D4E4 Offset: 0x499D4E4 VA: 0x499D4E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x499DF60 Offset: 0x499DF60 VA: 0x499DF60
	private void <RequestBRRankingMatchGrandmasterPositions>b__250_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E218 Offset: 0x499E218 VA: 0x499E218
	private bool <GetBRUnlockRewardLevelData>b__268_0(LadderLevelData data) { }

	[CompilerGenerated]
	// RVA: 0x499E2B0 Offset: 0x499E2B0 VA: 0x499E2B0
	private void <RequestClaimBRWinPassReward>b__275_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E500 Offset: 0x499E500 VA: 0x499E500
	private void <InitBRRankInfo>b__284_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E670 Offset: 0x499E670 VA: 0x499E670
	private void <GetRecentMaxRankInfo>b__293_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E718 Offset: 0x499E718 VA: 0x499E718
	private void <GetDailyMissionFromServer>b__295_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E844 Offset: 0x499E844 VA: 0x499E844
	private void <ChooseRankCard>b__310_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499E9C4 Offset: 0x499E9C4 VA: 0x499E9C4
	private void <GetPlayerRankingSeasonStats>b__311_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499ECA4 Offset: 0x499ECA4 VA: 0x499ECA4
	private void <GetSelfBRRankLeaderBoardPos>b__324_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x499ED58 Offset: 0x499ED58 VA: 0x499ED58
	private void <ClaimRankingResetReward>b__327_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x499EDE4 Offset: 0x499EDE4 VA: 0x499EDE4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x499EDEC Offset: 0x499EDEC VA: 0x499EDEC
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x499EDF4 Offset: 0x499EDF4 VA: 0x499EDF4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnFinishedDelegate : MulticastDelegate // TypeDefIndex: 26302
{

	// Methods

	// RVA: 0x49CB92C Offset: 0x49CB92C VA: 0x49CB92C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x49CB9CC Offset: 0x49CB9CC VA: 0x49CB9CC Slot: 13
	public virtual void Invoke();

	// RVA: 0x49CB9E0 Offset: 0x49CB9E0 VA: 0x49CB9E0 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x49CBA38 Offset: 0x49CBA38 VA: 0x49CBA38 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SeasonCertificationData // TypeDefIndex: 26303
{

	// Fields
	public bool Show; // 0x10
	public bool ShowUI; // 0x11
	public RankingCertificationInfo Info; // 0x18
	public RankingCertificationChange LastChange; // 0x20

	// Methods

	// RVA: 0x49CBA44 Offset: 0x49CBA44 VA: 0x49CBA44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26304
{

	// Fields
	public static readonly UIModelLadderMatch.<>c <>9; // 0x0
	public static Comparison<RankMasterLevel> <>9__210_0; // 0x8
	public static Comparison<RankMasterLevel> <>9__255_1; // 0x10
	public static Comparison<BaseItemInfo> <>9__268_1; // 0x18
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__275_1; // 0x20
	public static Converter<AwardDesc, BaseItemInfo> <>9__278_0; // 0x28
	public static Action<HttpErrorCode, object> <>9__335_0; // 0x30
	public static Predicate<LeaderBoardInfo> <>9__344_1; // 0x38
	public static Predicate<MapOpeningInfo> <>9__351_0; // 0x40

	// Methods

	// RVA: 0x49CBA4C Offset: 0x49CBA4C VA: 0x49CBA4C
	private static void .cctor() { }

	// RVA: 0x49CBAB0 Offset: 0x49CBAB0 VA: 0x49CBAB0
	public void .ctor() { }

	// RVA: 0x49CBAB8 Offset: 0x49CBAB8 VA: 0x49CBAB8
	internal int <GetRankMasterLevelBySeasonID>b__210_0(RankMasterLevel a, RankMasterLevel b) { }

	// RVA: 0x49CBAE0 Offset: 0x49CBAE0 VA: 0x49CBAE0
	internal int <ResquestRankMasterLevelInfo>b__255_1(RankMasterLevel a, RankMasterLevel b) { }

	// RVA: 0x49CBB08 Offset: 0x49CBB08 VA: 0x49CBB08
	internal int <GetBRUnlockRewardLevelData>b__268_1(BaseItemInfo a, BaseItemInfo b) { }

	// RVA: 0x49CBB48 Offset: 0x49CBB48 VA: 0x49CBB48
	internal CommonRewardItemInfo <RequestClaimBRWinPassReward>b__275_1(BaseItemInfo item) { }

	// RVA: 0x49CBB54 Offset: 0x49CBB54 VA: 0x49CBB54
	internal BaseItemInfo <GetBRWinPassMatchResultTaskInfosList>b__278_0(AwardDesc ite) { }

	// RVA: 0x49CBBDC Offset: 0x49CBBDC VA: 0x49CBBDC
	internal void <SetSeasonChangeInfo>b__335_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49CBBE0 Offset: 0x49CBBE0 VA: 0x49CBBE0
	internal bool <CheckIsNeedRankComparePop>b__344_1(LeaderBoardInfo e) { }

	// RVA: 0x49CBC00 Offset: 0x49CBC00 VA: 0x49CBC00
	internal bool <UpdateCurrentLadderMapOpeningInfo>b__351_0(MapOpeningInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 26305
{

	// Fields
	public MapModeData mapData; // 0x10

	// Methods

	// RVA: 0x49CBC20 Offset: 0x49CBC20 VA: 0x49CBC20
	public void .ctor() { }

	// RVA: 0x49CBC28 Offset: 0x49CBC28 VA: 0x49CBC28
	internal bool <CheckAndSetRankSeletedMap>b__0(MapOpeningInfo x) { }

	// RVA: 0x49CBC60 Offset: 0x49CBC60 VA: 0x49CBC60
	internal bool <CheckAndSetRankSeletedMap>b__1(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 26306
{

	// Fields
	public MapModeData mapData; // 0x10

	// Methods

	// RVA: 0x49CBC90 Offset: 0x49CBC90 VA: 0x49CBC90
	public void .ctor() { }

	// RVA: 0x49CBC98 Offset: 0x49CBC98 VA: 0x49CBC98
	internal bool <CalculateIfMultiMapBuff>b__0(MapModeData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass123_0 // TypeDefIndex: 26307
{

	// Fields
	public uint mapId; // 0x10

	// Methods

	// RVA: 0x49CBCCC Offset: 0x49CBCCC VA: 0x49CBCCC
	public void .ctor() { }

	// RVA: 0x49CBCD4 Offset: 0x49CBCD4 VA: 0x49CBCD4
	internal bool <isForceChooseMap>b__0(MapOpeningInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass255_0 // TypeDefIndex: 26308
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public uint seasonID; // 0x18

	// Methods

	// RVA: 0x49CBD04 Offset: 0x49CBD04 VA: 0x49CBD04
	public void .ctor() { }

	// RVA: 0x49CBD0C Offset: 0x49CBD0C VA: 0x49CBD0C
	internal void <ResquestRankMasterLevelInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 26309
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public UIModelLadderMatch.OnFinishedDelegate onFinished; // 0x18

	// Methods

	// RVA: 0x49CBED4 Offset: 0x49CBED4 VA: 0x49CBED4
	public void .ctor() { }

	// RVA: 0x49CBEDC Offset: 0x49CBEDC VA: 0x49CBEDC
	internal void <GetSeasonInfoConfigFromServer>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass266_0 // TypeDefIndex: 26310
{

	// Fields
	public uint rankStage; // 0x10

	// Methods

	// RVA: 0x49CC008 Offset: 0x49CC008 VA: 0x49CC008
	public void .ctor() { }

	// RVA: 0x49CC010 Offset: 0x49CC010 VA: 0x49CC010
	internal bool <GetLevelDataByRankStage>b__0(LadderLevelData l) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 26311
{

	// Fields
	public uint rankGroup; // 0x10

	// Methods

	// RVA: 0x49CC034 Offset: 0x49CC034 VA: 0x49CC034
	public void .ctor() { }

	// RVA: 0x49CC03C Offset: 0x49CC03C VA: 0x49CC03C
	internal bool <GetLevelDataByRankGroup>b__0(LadderLevelData l) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass282_0 // TypeDefIndex: 26312
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public uint httpOp; // 0x18
	public HttpManager.EHttpChannel channel; // 0x1C
	public bool login; // 0x20

	// Methods

	// RVA: 0x49CC060 Offset: 0x49CC060 VA: 0x49CC060
	public void .ctor() { }

	// RVA: 0x49CC068 Offset: 0x49CC068 VA: 0x49CC068
	internal void <RefreshRankInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass285_0 // TypeDefIndex: 26313
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public bool login; // 0x18

	// Methods

	// RVA: 0x49CC094 Offset: 0x49CC094 VA: 0x49CC094
	public void .ctor() { }

	// RVA: 0x49CC09C Offset: 0x49CC09C VA: 0x49CC09C
	internal void <GetRankInfoFromServer>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass297_0 // TypeDefIndex: 26314
{

	// Fields
	public RankingTaskUpdateInfo info; // 0x10

	// Methods

	// RVA: 0x49CC220 Offset: 0x49CC220 VA: 0x49CC220
	public void .ctor() { }

	// RVA: 0x49CC228 Offset: 0x49CC228 VA: 0x49CC228
	internal bool <UpdateBRRankDailyTaskInfo>b__0(RankingTaskInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass298_0 // TypeDefIndex: 26315
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public bool showRank; // 0x18

	// Methods

	// RVA: 0x49CC26C Offset: 0x49CC26C VA: 0x49CC26C
	public void .ctor() { }

	// RVA: 0x49CC274 Offset: 0x49CC274 VA: 0x49CC274
	internal void <SetShowRank>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 26316
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public bool show; // 0x18

	// Methods

	// RVA: 0x49CC3DC Offset: 0x49CC3DC VA: 0x49CC3DC
	public void .ctor() { }

	// RVA: 0x49CC3E4 Offset: 0x49CC3E4 VA: 0x49CC3E4
	internal void <SetShowBRRankingCertification>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass302_0 // TypeDefIndex: 26317
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public bool show; // 0x18

	// Methods

	// RVA: 0x49CC570 Offset: 0x49CC570 VA: 0x49CC570
	public void .ctor() { }

	// RVA: 0x49CC578 Offset: 0x49CC578 VA: 0x49CC578
	internal void <SetShowCSRankingCertification>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass317_0 // TypeDefIndex: 26318
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x49CC704 Offset: 0x49CC704 VA: 0x49CC704
	public void .ctor() { }

	// RVA: 0x49CC70C Offset: 0x49CC70C VA: 0x49CC70C
	internal void <RequestRankingInfoById>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass320_0 // TypeDefIndex: 26319
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x49CC898 Offset: 0x49CC898 VA: 0x49CC898
	public void .ctor() { }

	// RVA: 0x49CC8A0 Offset: 0x49CC8A0 VA: 0x49CC8A0
	internal void <RequestRankingSeasonStatsById>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass344_0 // TypeDefIndex: 26320
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public ulong account_id; // 0x18

	// Methods

	// RVA: 0x49CCA64 Offset: 0x49CCA64 VA: 0x49CCA64
	public void .ctor() { }

	// RVA: 0x49CCA6C Offset: 0x49CCA6C VA: 0x49CCA6C
	internal bool <CheckIsNeedRankComparePop>b__0(LeaderBoardInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass351_0 // TypeDefIndex: 26321
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<MapOpeningInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x49CCACC Offset: 0x49CCACC VA: 0x49CCACC
	public void .ctor() { }

	// RVA: 0x49CCAD4 Offset: 0x49CCAD4 VA: 0x49CCAD4
	internal bool <UpdateCurrentLadderMapOpeningInfo>b__1(MapOpeningInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass352_0 // TypeDefIndex: 26322
{

	// Fields
	public UIModelLadderMatch <>4__this; // 0x10
	public uint season_id; // 0x18
	public uint rank_point; // 0x1C

	// Methods

	// RVA: 0x49CCB2C Offset: 0x49CCB2C VA: 0x49CCB2C
	public void .ctor() { }

	// RVA: 0x49CCB34 Offset: 0x49CCB34 VA: 0x49CCB34
	internal void <GetSeasonData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass400_0 // TypeDefIndex: 26323
{

	// Fields
	public float[] ratings; // 0x10

	// Methods

	// RVA: 0x49CCC9C Offset: 0x49CCC9C VA: 0x49CCC9C
	public void .ctor() { }

	// RVA: 0x49CCCA4 Offset: 0x49CCCA4 VA: 0x49CCCA4
	internal int <BuildExcludedMatchFlags>b__0(int left, int right) { }
}
