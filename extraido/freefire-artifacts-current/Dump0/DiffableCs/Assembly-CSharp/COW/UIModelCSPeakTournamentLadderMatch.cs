// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCSPeakTournamentLadderMatch : UIBaseModel // TypeDefIndex: 25783
{

	// Fields
	public static string CSPEAK_PLAYER_NAME; // 0x0
	public static string CSPEAK_ENEMY_PLAYER_NAME; // 0x8
	public static string CSPEAK_MODE_NAME; // 0x10
	public static string CSPEAK_POINT_NAME; // 0x18
	public static string CSPEAK_BASICPOINT_CHANGE_NAME; // 0x20
	public static string CSPEAK_BASICPOINT_CHANGE_TIP; // 0x28
	public static string CSPEAK_ENERGY_CONVERT; // 0x30
	public static string CSPEAK_POINT_CHANGE; // 0x38
	public static string CSPEAK_ENERGY_TIPS; // 0x40
	public static string CSPEAK_ENERGY_FREEZE; // 0x48
	public static string CSPEAK_MVPBONUS; // 0x50
	public static string CSPEAK_DAILYTASKBONUS; // 0x58
	public static string CSPEAK_SEASONEND; // 0x60
	public static string CSPEAK_STAYTUNED; // 0x68
	public static string CSPEAK_NEXTSEASON; // 0x70
	public static string CSPEAK_COUNTDOWN; // 0x78
	private List<LeaderBoardInfo> m_CSPeakLadderBoardFriendList; // 0x20
	private List<LeaderBoardInfo> m_CSPeakLeaderBoardRegionList; // 0x28
	private Dictionary<uint, List<LeaderBoardInfo>> m_CSPeakLeaderBoardRegionRecordDict; // 0x30
	private List<LeaderBoardInfo> m_CSPeakLeaderBoardWeekList; // 0x38
	private uint m_LeaderBoardSize; // 0x40
	private LeaderBoardInfo m_PlayerLeaderBoardFriend; // 0x48
	private LeaderBoardInfo m_PlayerLeaderBoardRegion; // 0x50
	private LeaderBoardInfo m_PlayerLeaderBoardWeek; // 0x58
	private float m_NextReqFriendBoardTime; // 0x60
	private float m_NextReqLeadderBoardTime; // 0x64
	private bool m_HasRequestCSPeakLeaderBoardWeek; // 0x68
	private int m_CurrentWeekRank; // 0x6C
	public const int PEAK_SCORE_MAX_LIMIT_NUM = 2500;
	public const string PEAK_SCORE_MAX_LIMIT_CONTENT = "2500+";
	private List<int> m_PeakScoreListForGroupRecruit; // 0x70
	private List<int> m_PeakMaxScoreListForGroupRecruit; // 0x78
	public uint CacheCSPeakTournamentRankPos; // 0x80
	public uint CurCSPeakTournamentRankPos; // 0x84
	private CSGetCurrentOrRecentCSPeakSeasonConfigRes m_CurrentOrRecentCsPeakSeasonConfig; // 0x88
	private bool m_HasRequestPeakLeaderBoardTime; // 0x90
	private string m_WeekPeakLeaderBoardStartTime; // 0x98
	private string m_WeekPeakLeaderBoardEndTime; // 0xA0
	private long m_NextWeekPeakLeaderBoardStartTime; // 0xA8
	private ulong m_WeekPeakSubKey; // 0xB0
	private bool m_HasGetWeekPeakSubKey; // 0xB8
	private ELeaderBoardType m_BestLeaderBoardType; // 0xBC
	private Dictionary<uint, string> m_CSPeakTournamentCDNDict; // 0xC0
	public static uint CSPeakTournamentBundleId; // 0x80
	private bool m_SelfInTop10; // 0xC8
	private List<ulong> m_Top3AccountIds; // 0xD0
	private List<int> m_PendingRequest; // 0xD8
	public const string SELF_IN_TOP10_KEY = "SelfInTop10";
	private bool m_IsShowCSPeakShopSound; // 0xE0
	public const uint PropID_CSPeakSeasonInfoRefreshed = 2;
	public const uint PropID_PlayerCSPeakInfoRefreshed = 4;
	public const uint PropID_PlayerCSPeakSeasonStatsRefreshed = 8;
	public const uint PropID_PlayerCSPeakSeasonStatsHistoryRefreshed = 16;
	public const uint PropID_CSPeakDisplayPointRefreshed = 32;
	public const uint PropID_CSPeakLeaderBoardFriend = 64;
	public const uint PropID_CSPeakLeaderBoardScore = 128;
	public const uint PropID_CSPeakLeaderBoardWeek = 256;
	public const uint PropID_CSPeakLeaderBoardWeekTime = 512;
	public const uint PropID_CSPeakLeaderBoardRegionRecord = 1024;
	public const uint PropID_CSPeakLeaderBoardSelfInfoRecord = 2048;
	public const uint PropID_CSPeakLeaderBoardSeasonInfoRecord = 4096;
	private CSGetCurrentOrRecentCSPeakSeasonConfigRes m_CurrentOrRecentCSPeakSeasonConfig; // 0xE8
	private Dictionary<uint, CSGetCSPeakSeasonInfoRes> m_CSPeakSeasonInfoDict; // 0xF0
	private Dictionary<uint, CSPlayerCSPeakInfoRes> m_PlayerCSPeakInfoDict; // 0xF8
	private CSPeakInfo m_LastSeasonInfo; // 0x100
	public bool IsFirstInit; // 0x108
	public bool IsFirstSeasonInit; // 0x109
	private CSPeakInfo m_AutoTaskNeedShowCSPeakInfo; // 0x110
	private Dictionary<ulong, CSGetPlayerCSPeakSeasonStatsRes> m_DicAccountIdToSeasonStats; // 0x118
	private Dictionary<uint, PlayerCSPeakStatsHistory> m_PlayerCSPeakSeasonStatsHistory; // 0x120
	private List<CSPeakTournamentAwardDesc> m_SeasonAwardList; // 0x128
	public bool IsDisplayCSPeakPoints; // 0x130
	public bool IsDisplayCSPeakPointsUI; // 0x131
	private const int m_CSPeakPlayerRankingSeasonStatsDelta = 360;
	private const int m_CSPeakPlayerInfoDelta = 60;
	private Dictionary<ulong, CDTimeData> m_CSPeakSeasonStatsClickDic; // 0x138
	private CDTimeData m_CSPeakPlayerInfoClick; // 0x140
	private CSPeakTournamentPointCalParamDesc m_CSPeakTournamentPointCalParamDesc; // 0x148
	private bool m_HasGetPlayerCSPeakSeasonStatsHistory; // 0x150
	private bool m_NeedShowCSPeakInvitation; // 0x151
	private const string CSPEAK_TUTORIAL_VIEWED_KEY = "CSPeakTutorialViewed_";
	private const string CSPEAK_WEBVIEW_TUTORIAL_BEFORE_FIRST_SEASON_KEY = "CSPeakTutorialBeforeFirstSeason_";
	public CSPeakTournamentAwardDesc CSPeakRankUpRewardDesc; // 0x158

	// Properties
	public int EnergyWinExtra { get; }
	public int EnergyFreeze { get; }
	public int EnergyHide { get; }
	public bool EnergyOpen { get; }
	public List<int> PeakScoreListForGroupRecruit { get; }
	public List<int> PeakMaxScoreListForGroupRecruit { get; }
	public int CurrentWeekRank { get; set; }
	public string WeekPeakLeaderBoardStartTime { get; }
	public string WeekPeakLeaderBoardEndTime { get; }
	public long NextWeekPeakLeaderBoardStartTime { get; }
	public bool HasGetWeekPeakSubKey { get; }
	public bool SelfInTop10 { get; }
	public List<ulong> Top3AccountIds { get; }
	public CSGetCurrentOrRecentCSPeakSeasonConfigRes CurrentOrRecentCSPeakSeasonConfig { get; }
	public CSPeakInfo LastSeasonInfo { get; set; }
	public CSPeakInfo AutoTaskNeedShowCSPeakInfo { get; set; }
	public Dictionary<uint, PlayerCSPeakStatsHistory> PlayerCSPeakSeasonStatsHistory { get; }
	public bool NeedShowCSPeakInvitation { get; set; }
	public bool ShowCSPeakRankUpReward { get; }

	// Methods

	// RVA: 0x47D09C8 Offset: 0x47D09C8 VA: 0x47D09C8
	public int get_EnergyWinExtra() { }

	// RVA: 0x47D0B4C Offset: 0x47D0B4C VA: 0x47D0B4C
	public int get_EnergyFreeze() { }

	// RVA: 0x47D0C78 Offset: 0x47D0C78 VA: 0x47D0C78
	public int get_EnergyHide() { }

	// RVA: 0x47D0DAC Offset: 0x47D0DAC VA: 0x47D0DAC
	public bool get_EnergyOpen() { }

	// RVA: 0x47D0EDC Offset: 0x47D0EDC VA: 0x47D0EDC
	public List<int> get_PeakScoreListForGroupRecruit() { }

	// RVA: 0x47D0F34 Offset: 0x47D0F34 VA: 0x47D0F34
	public List<int> get_PeakMaxScoreListForGroupRecruit() { }

	// RVA: 0x47D0F8C Offset: 0x47D0F8C VA: 0x47D0F8C
	public int get_CurrentWeekRank() { }

	// RVA: 0x47D0FEC Offset: 0x47D0FEC VA: 0x47D0FEC
	public void set_CurrentWeekRank(int value) { }

	// RVA: 0x47D1054 Offset: 0x47D1054 VA: 0x47D1054
	public string get_WeekPeakLeaderBoardStartTime() { }

	// RVA: 0x47D10FC Offset: 0x47D10FC VA: 0x47D10FC
	public string get_WeekPeakLeaderBoardEndTime() { }

	// RVA: 0x47D11A4 Offset: 0x47D11A4 VA: 0x47D11A4
	public long get_NextWeekPeakLeaderBoardStartTime() { }

	// RVA: 0x47D1204 Offset: 0x47D1204 VA: 0x47D1204
	public bool get_HasGetWeekPeakSubKey() { }

	// RVA: 0x47D1264 Offset: 0x47D1264 VA: 0x47D1264
	public bool get_SelfInTop10() { }

	// RVA: 0x47D12C4 Offset: 0x47D12C4 VA: 0x47D12C4
	public List<ulong> get_Top3AccountIds() { }

	// RVA: 0x47D1324 Offset: 0x47D1324 VA: 0x47D1324 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47D1384 Offset: 0x47D1384 VA: 0x47D1384 Slot: 4
	public override void Init() { }

	// RVA: 0x47D13E8 Offset: 0x47D13E8 VA: 0x47D13E8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47D0AF4 Offset: 0x47D0AF4 VA: 0x47D0AF4
	public CSGetCurrentOrRecentCSPeakSeasonConfigRes get_CurrentOrRecentCSPeakSeasonConfig() { }

	// RVA: 0x47D17C8 Offset: 0x47D17C8 VA: 0x47D17C8
	public CSPeakInfo get_LastSeasonInfo() { }

	// RVA: 0x47D1820 Offset: 0x47D1820 VA: 0x47D1820
	public void set_LastSeasonInfo(CSPeakInfo value) { }

	// RVA: 0x47D1888 Offset: 0x47D1888 VA: 0x47D1888
	public CSPeakInfo get_AutoTaskNeedShowCSPeakInfo() { }

	// RVA: 0x47D18E8 Offset: 0x47D18E8 VA: 0x47D18E8
	public void set_AutoTaskNeedShowCSPeakInfo(CSPeakInfo value) { }

	// RVA: 0x47D1950 Offset: 0x47D1950 VA: 0x47D1950
	public Dictionary<uint, PlayerCSPeakStatsHistory> get_PlayerCSPeakSeasonStatsHistory() { }

	// RVA: 0x47D19B0 Offset: 0x47D19B0 VA: 0x47D19B0
	public void ProcessCurrentOrRecentCSPeakSeasonConfig(CSGetCurrentOrRecentCSPeakSeasonConfigRes res) { }

	// RVA: 0x47D1C4C Offset: 0x47D1C4C VA: 0x47D1C4C
	private void InitPeakScoreListForGroupRecruit() { }

	// RVA: 0x47D2028 Offset: 0x47D2028 VA: 0x47D2028
	public int GetPeakScoreRangeIndex(uint playerScore) { }

	// RVA: 0x47D21CC Offset: 0x47D21CC VA: 0x47D21CC
	public void RequestCSPeakSeasonInfo(uint seasonId, bool inRecord = false) { }

	// RVA: 0x47D25BC Offset: 0x47D25BC VA: 0x47D25BC
	public void RequestCurrentOrRecentCSPeakSeasonConfig() { }

	// RVA: 0x47CF610 Offset: 0x47CF610 VA: 0x47CF610
	public void RequestPlayerCSPeakInfo(uint seasonId = 0, bool needLastSeasonInfo = false, bool inRecord = false) { }

	// RVA: 0x47D27B0 Offset: 0x47D27B0 VA: 0x47D27B0
	public void CheckAndInitPlayerCSPeakInfo(bool force = false) { }

	// RVA: 0x47D2EAC Offset: 0x47D2EAC VA: 0x47D2EAC
	public void RequestPlayerCSPeakSeasonStats(uint seasonId = 0) { }

	// RVA: 0x47D31C8 Offset: 0x47D31C8 VA: 0x47D31C8
	public void RequestPlayerCSPeakSeasonStatsByAccountId(uint seasonId = 0, ulong accountId = 0) { }

	// RVA: 0x47D34C0 Offset: 0x47D34C0 VA: 0x47D34C0
	public void RequestPlayerCSPeakSeasonStatsHistory(uint currentSeasonId) { }

	// RVA: 0x47D3728 Offset: 0x47D3728 VA: 0x47D3728
	public void RequestSetCSPeakDisplayPoint(uint seasonId, bool displayPoint) { }

	// RVA: 0x47D3980 Offset: 0x47D3980 VA: 0x47D3980
	public void ReSetLeaderBoardRequestCD() { }

	// RVA: 0x47D39D8 Offset: 0x47D39D8 VA: 0x47D39D8
	public void RequestCSPeakLeaderBoardFriend() { }

	// RVA: 0x47D3F60 Offset: 0x47D3F60 VA: 0x47D3F60
	public void RequestCSPeakLeaderBoardRegionRecord(uint seasonId) { }

	// RVA: 0x47D42D8 Offset: 0x47D42D8 VA: 0x47D42D8
	public void RequestCSPeakLeaderBoardRegion(bool force = false, bool notify = true) { }

	// RVA: 0x47D4738 Offset: 0x47D4738 VA: 0x47D4738
	public void RequestCSPeakLeaderBoardWeek(bool force = false) { }

	// RVA: 0x47D4B1C Offset: 0x47D4B1C VA: 0x47D4B1C
	private void RefreshWeekLeaderBoardRelatedData() { }

	// RVA: 0x47D4DC0 Offset: 0x47D4DC0 VA: 0x47D4DC0
	public void RequestPeakLeaderBoardTime(bool force = false) { }

	// RVA: 0x47D5110 Offset: 0x47D5110 VA: 0x47D5110
	public void CheckAndRequestNextSeasonInfo() { }

	// RVA: 0x47D2528 Offset: 0x47D2528 VA: 0x47D2528
	public bool CheckCSPeakTournamentOpen() { }

	// RVA: 0x47D5310 Offset: 0x47D5310 VA: 0x47D5310
	public bool IsPeakTournamentSquadAvailable() { }

	// RVA: 0x47D53EC Offset: 0x47D53EC VA: 0x47D53EC
	public bool IsNextSeasonPeakTournamentSquadAvailable() { }

	// RVA: 0x47D5548 Offset: 0x47D5548 VA: 0x47D5548
	public bool CheckCSPeakTournamentGroupInviteIconShowOpen() { }

	// RVA: 0x47D55FC Offset: 0x47D55FC VA: 0x47D55FC
	public bool CheckLeaderBoardOpen() { }

	// RVA: 0x47D56A8 Offset: 0x47D56A8 VA: 0x47D56A8
	public bool CheckTopTenLeaderBoardOpen() { }

	// RVA: 0x47D5744 Offset: 0x47D5744 VA: 0x47D5744
	public CSPeakTournamentSeasonInfoDesc GetCurrentOrRecentSeasonInfo() { }

	// RVA: 0x47D57B4 Offset: 0x47D57B4 VA: 0x47D57B4
	public CSPeakTournamentSeasonInfoDesc GetCurrentOrNextSeasonInfo() { }

	// RVA: 0x47D46C0 Offset: 0x47D46C0 VA: 0x47D46C0
	public uint GetCurrentOrRecentSeasonId() { }

	// RVA: 0x47D5868 Offset: 0x47D5868 VA: 0x47D5868
	public string GetCurrentOrRecentSeasonNameId() { }

	// RVA: 0x47D5918 Offset: 0x47D5918 VA: 0x47D5918
	public bool CheckIsBeforeFirstSeason() { }

	// RVA: 0x47D5990 Offset: 0x47D5990 VA: 0x47D5990
	public string GetCSPeakTournamentCDN(CSPeakTournamentCDNKey cdnKey) { }

	// RVA: 0x47D5A54 Offset: 0x47D5A54 VA: 0x47D5A54
	public CSPlayerCSPeakInfoRes GetPlayerCSPeakInfoBySeasonId(uint seasonId) { }

	// RVA: 0x47D3EA8 Offset: 0x47D3EA8 VA: 0x47D3EA8
	public CSPlayerCSPeakInfoRes GetCurrentPlayerCSPeakInfo() { }

	// RVA: 0x47D5B54 Offset: 0x47D5B54 VA: 0x47D5B54
	public uint GetCurrentPlayerCSPeakPoints() { }

	// RVA: 0x47D5BB8 Offset: 0x47D5BB8 VA: 0x47D5BB8
	public uint GetCurrentPlayerCSPeakMaxPoints() { }

	// RVA: 0x47D5234 Offset: 0x47D5234 VA: 0x47D5234
	public CSPeakTournamentSeasonInfoDesc GetCSPeakSeasonInfo(uint seasonId) { }

	// RVA: 0x47D54B8 Offset: 0x47D54B8 VA: 0x47D54B8
	public CSPeakTournamentSeasonInfoDesc GetNextSeasonInfo() { }

	// RVA: 0x47D5C24 Offset: 0x47D5C24 VA: 0x47D5C24
	public LeaderBoardInfo GetCSPeakPlayerInfoResBySeasonId(uint seasonId) { }

	// RVA: 0x47D5D50 Offset: 0x47D5D50 VA: 0x47D5D50
	public List<LeaderBoardInfo> GetCSPeakLeaderBoardRegionRecordBySeasonId(uint seasonId) { }

	// RVA: 0x47D5E14 Offset: 0x47D5E14 VA: 0x47D5E14
	public List<CSPeakTournamentAwardDesc> GetSeasonAwardList() { }

	// RVA: 0x47D6330 Offset: 0x47D6330 VA: 0x47D6330
	private List<CSPeakTournamentAwardDesc> GetCurrentSeasonAwardList() { }

	// RVA: 0x47D5EC0 Offset: 0x47D5EC0 VA: 0x47D5EC0
	private List<CSPeakTournamentAwardDesc> GetFirstSeasonAwardList() { }

	// RVA: 0x47D6798 Offset: 0x47D6798 VA: 0x47D6798
	public PlayerCSPeakStatsHistory GetPlayerCSPeakStatsHistoryBySeasonId(uint seasonId) { }

	// RVA: 0x47D2DEC Offset: 0x47D2DEC VA: 0x47D2DEC
	public bool IsInSeasonOpenTime() { }

	// RVA: 0x47D685C Offset: 0x47D685C VA: 0x47D685C
	public UIModelCSPeakTournamentLadderMatch.ClosedSeasonStats GetClosedSeasonType() { }

	// RVA: 0x47D68EC Offset: 0x47D68EC VA: 0x47D68EC
	public bool IsBeforeSeasonFinalSettlementTime() { }

	// RVA: 0x47D69B8 Offset: 0x47D69B8 VA: 0x47D69B8
	public bool IsInSeasonFinalSettlementTime() { }

	// RVA: 0x47D6A88 Offset: 0x47D6A88 VA: 0x47D6A88
	public bool IsInDailyOpenTime() { }

	// RVA: 0x47D2A40 Offset: 0x47D2A40 VA: 0x47D2A40
	public bool HasReachedPreRankRequirement(bool ignoreNextSeaonInfo = false) { }

	// RVA: 0x47D2C10 Offset: 0x47D2C10 VA: 0x47D2C10
	public bool HasReachedRankRequirement(bool ignoreDirectAccess = false, bool ignoreNextSeaonInfo = false) { }

	// RVA: 0x47D6EC4 Offset: 0x47D6EC4 VA: 0x47D6EC4
	public bool HasReachedRankRequirementBeforeFirstSeason() { }

	// RVA: 0x47D6D58 Offset: 0x47D6D58 VA: 0x47D6D58
	public bool HasDirectAccessToCSPeakTournament() { }

	// RVA: 0x47D7070 Offset: 0x47D7070 VA: 0x47D7070
	public bool CanShowCSPeakOccupation(uint csPeakPoints) { }

	[IDTag(1)]
	// RVA: 0x47D717C Offset: 0x47D717C VA: 0x47D717C
	public bool CanShowCSPeakRanking(AccountInfoBasic data) { }

	[IDTag(2)]
	// RVA: 0x47D726C Offset: 0x47D726C VA: 0x47D726C
	public bool CanShowCSPeakRanking(BaseProfileInfo data) { }

	[IDTag(3)]
	// RVA: 0x47D735C Offset: 0x47D735C VA: 0x47D735C
	public bool CanShowCSPeakRanking(GroupRecruitTeamMemberInfo data) { }

	// RVA: 0x47D744C Offset: 0x47D744C VA: 0x47D744C
	public bool CanShowCSPeakRankGroupInviteIcon(BaseProfileInfo data) { }

	[IDTag(0)]
	// RVA: 0x47D753C Offset: 0x47D753C VA: 0x47D753C
	public bool CanPlayCSPeakRankGroup(BaseProfileInfo data) { }

	[IDTag(1)]
	// RVA: 0x47D7638 Offset: 0x47D7638 VA: 0x47D7638
	public bool CanPlayCSPeakRankGroup(uint point) { }

	// RVA: 0x47D710C Offset: 0x47D710C VA: 0x47D710C
	public bool CheckCSPeakTournamentMinPoint(uint cs_peak_points) { }

	[IDTag(0)]
	// RVA: 0x47D7704 Offset: 0x47D7704 VA: 0x47D7704
	public bool CanShowCSPeakRanking(uint points) { }

	// RVA: 0x47D1F48 Offset: 0x47D1F48 VA: 0x47D1F48
	public uint GetCSPeakTournamentMinPoint() { }

	// RVA: 0x47D1FB8 Offset: 0x47D1FB8 VA: 0x47D1FB8
	public uint GetCSPeakTournamentMaxPoint() { }

	// RVA: 0x47D7794 Offset: 0x47D7794 VA: 0x47D7794
	public long GetTodayCSPeakOpenTimestamp() { }

	// RVA: 0x47D79E8 Offset: 0x47D79E8 VA: 0x47D79E8
	public long GetTodayCSPeakEndTimestamp() { }

	// RVA: 0x47D7C5C Offset: 0x47D7C5C VA: 0x47D7C5C
	public bool get_NeedShowCSPeakInvitation() { }

	// RVA: 0x47D7CBC Offset: 0x47D7CBC VA: 0x47D7CBC
	public void set_NeedShowCSPeakInvitation(bool value) { }

	// RVA: 0x47D7D24 Offset: 0x47D7D24 VA: 0x47D7D24
	public bool CheckNeedPopCSPeakMatchResultWindow(int beforeRank, int currentRank) { }

	// RVA: 0x47D7ED8 Offset: 0x47D7ED8 VA: 0x47D7ED8
	public bool IsShowCSPeakSeasonChangeWindow() { }

	// RVA: 0x47D7F58 Offset: 0x47D7F58 VA: 0x47D7F58
	public void AfterCSPeakLadderMatch(MatchIncome incomeData) { }

	// RVA: 0x47D8124 Offset: 0x47D8124 VA: 0x47D8124
	public void UpdateCurrentOrRecentCSPeakConfigWhenNewSeasonEnter() { }

	// RVA: 0x47D82C4 Offset: 0x47D82C4 VA: 0x47D82C4
	public uint GetCurrentSeasonLeftDays() { }

	// RVA: 0x47D8400 Offset: 0x47D8400 VA: 0x47D8400
	public uint GetDaysToNextSeasonStart() { }

	// RVA: 0x47D8500 Offset: 0x47D8500 VA: 0x47D8500
	public uint GetPointsNeededForCSPeakUnlock(uint currentRankScore = 0) { }

	// RVA: 0x47D86D8 Offset: 0x47D86D8 VA: 0x47D86D8
	public bool NeedShowTutorial() { }

	// RVA: 0x47D88B8 Offset: 0x47D88B8 VA: 0x47D88B8
	public void SetTutorialViewed() { }

	// RVA: 0x47D8A6C Offset: 0x47D8A6C VA: 0x47D8A6C
	public bool NeedShowWebviewTutorialBeforeFirstSeason() { }

	// RVA: 0x47D8BA0 Offset: 0x47D8BA0 VA: 0x47D8BA0
	public void SetWebviewTutorialBeforeFirstSeasonViewed() { }

	// RVA: 0x47D8CD4 Offset: 0x47D8CD4 VA: 0x47D8CD4
	public bool CurrentOrRecentSeasonHasCSPeakPoints() { }

	// RVA: 0x47D8D8C Offset: 0x47D8D8C VA: 0x47D8D8C
	public bool get_ShowCSPeakRankUpReward() { }

	// RVA: 0x47D8DF4 Offset: 0x47D8DF4 VA: 0x47D8DF4
	public void InitCSPeakRankUpRewardData(int ranking_points, int ranking_points_after) { }

	// RVA: 0x47D6B74 Offset: 0x47D6B74 VA: 0x47D6B74
	public MapOpeningInfo GetCurrentCSPeakOpeningInfo() { }

	// RVA: 0x47D8FC8 Offset: 0x47D8FC8 VA: 0x47D8FC8
	public List<MapOpeningInfo> GetCurrentCSPeakOpeningInfos() { }

	// RVA: 0x47D9594 Offset: 0x47D9594 VA: 0x47D9594
	public CSGetPlayerCSPeakSeasonStatsRes GetSeasonStatsByAccountId(ulong accountId) { }

	// RVA: 0x47D9660 Offset: 0x47D9660 VA: 0x47D9660
	public void SetBestLeaderBoardType(ELeaderBoardType type) { }

	// RVA: 0x47D96CC Offset: 0x47D96CC VA: 0x47D96CC
	public ELeaderBoardType GetBestLeaderBoardType() { }

	// RVA: 0x47D9724 Offset: 0x47D9724 VA: 0x47D9724
	public ELeaderBoardType GetLeaderBoardTypeByTitleRegion(ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x47D9794 Offset: 0x47D9794 VA: 0x47D9794
	public void RefreshBestLeaderBoard() { }

	// RVA: 0x47D9A7C Offset: 0x47D9A7C VA: 0x47D9A7C
	public LeaderBoardInfo GetLocalPlayerBoardFriend() { }

	// RVA: 0x47D9ADC Offset: 0x47D9ADC VA: 0x47D9ADC
	public List<LeaderBoardInfo> GetFriendLeaderboardBoardScoreList() { }

	// RVA: 0x47D9B3C Offset: 0x47D9B3C VA: 0x47D9B3C
	public LeaderBoardInfo GetLocalPlayerBoardRegion() { }

	// RVA: 0x47D9B9C Offset: 0x47D9B9C VA: 0x47D9B9C
	public List<LeaderBoardInfo> GetRegionLeaderboardBoardScoreList() { }

	// RVA: 0x47D9BFC Offset: 0x47D9BFC VA: 0x47D9BFC
	public uint GetRegionLeaderboardSize() { }

	// RVA: 0x47D9C5C Offset: 0x47D9C5C VA: 0x47D9C5C
	public List<LeaderBoardInfo> GetCSPeakTopWeekLeaderBoard() { }

	// RVA: 0x47D9CBC Offset: 0x47D9CBC VA: 0x47D9CBC
	public List<uint> GetCurrentAvailableSelectedMapIDList() { }

	// RVA: 0x47DA098 Offset: 0x47DA098 VA: 0x47DA098
	private void SetDisplayCSPeakPoints(bool displayPoint) { }

	// RVA: 0x47DA104 Offset: 0x47DA104 VA: 0x47DA104
	public static bool IsMatchModeCSPeak() { }

	// RVA: 0x47DA19C Offset: 0x47DA19C VA: 0x47DA19C
	public static string GetCSPeakPlayerName(int teamIndex, bool isEnemy = false, string realName) { }

	// RVA: 0x47DA3E8 Offset: 0x47DA3E8 VA: 0x47DA3E8
	public static string GetModeName() { }

	// RVA: 0x47DA4A8 Offset: 0x47DA4A8 VA: 0x47DA4A8
	public void GetSelfCSPeakLeaderBoardPos() { }

	// RVA: 0x47DA7E0 Offset: 0x47DA7E0 VA: 0x47DA7E0
	public string GetOpenTimeText() { }

	// RVA: 0x47DAA00 Offset: 0x47DAA00 VA: 0x47DAA00
	public void GenerateUnlockText(UILabel label) { }

	// RVA: 0x47DAD64 Offset: 0x47DAD64 VA: 0x47DAD64
	public bool IsFirstShowCSPeakShopSound() { }

	// RVA: 0x47DADC4 Offset: 0x47DADC4 VA: 0x47DADC4
	public void SetCSPeakShopSoundIsShow(bool isShow) { }

	// RVA: 0x47DAE24 Offset: 0x47DAE24 VA: 0x47DAE24
	public bool CheckItemOwned(uint itemID) { }

	// RVA: 0x47DB35C Offset: 0x47DB35C VA: 0x47DB35C
	public int GetLeftDaysToSeasonEnd() { }

	// RVA: 0x47DB44C Offset: 0x47DB44C VA: 0x47DB44C
	public int GetPassedDaysToSeasonOpen() { }

	// RVA: 0x47DB53C Offset: 0x47DB53C VA: 0x47DB53C
	public void .ctor() { }

	// RVA: 0x47DB9F0 Offset: 0x47DB9F0 VA: 0x47DB9F0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x47DBCE4 Offset: 0x47DBCE4 VA: 0x47DBCE4
	private void <RequestCurrentOrRecentCSPeakSeasonConfig>b__123_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47DBDCC Offset: 0x47DBDCC VA: 0x47DBDCC
	private void <CheckAndInitPlayerCSPeakInfo>b__125_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47DBF68 Offset: 0x47DBF68 VA: 0x47DBF68
	private void <RequestPlayerCSPeakSeasonStatsHistory>b__129_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47DC1FC Offset: 0x47DC1FC VA: 0x47DC1FC
	private void <RequestCSPeakLeaderBoardFriend>b__132_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47DC7C0 Offset: 0x47DC7C0 VA: 0x47DC7C0
	private void <RequestCSPeakLeaderBoardWeek>b__135_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47DCB48 Offset: 0x47DCB48 VA: 0x47DCB48
	private void <GetSelfCSPeakLeaderBoardPos>b__225_0(HttpErrorCode errodCode, object res) { }

	// RVA: 0x47DCBFC Offset: 0x47DCBFC VA: 0x47DCBFC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x47DCC04 Offset: 0x47DCC04 VA: 0x47DCC04
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ClosedSeasonStats // TypeDefIndex: 25773
{

	// Fields
	public int value__; // 0x0
	public const UIModelCSPeakTournamentLadderMatch.ClosedSeasonStats NotInClosedSeason = -1;
	public const UIModelCSPeakTournamentLadderMatch.ClosedSeasonStats Normal = 0;
	public const UIModelCSPeakTournamentLadderMatch.ClosedSeasonStats ShortSeason = 1;
	public const UIModelCSPeakTournamentLadderMatch.ClosedSeasonStats NoNextSeason = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25774
{

	// Fields
	public static readonly UIModelCSPeakTournamentLadderMatch.<>c <>9; // 0x0
	public static Comparison<FriendAccountInfo> <>9__132_1; // 0x8
	public static Comparison<LeaderBoardInfo> <>9__132_2; // 0x10
	public static Predicate<LeaderBoardInfo> <>9__134_1; // 0x18
	public static Predicate<LeaderBoardInfo> <>9__135_1; // 0x20
	public static Comparison<CSPeakTournamentAwardDesc> <>9__160_0; // 0x28
	public static Comparison<CSPeakTournamentAwardDesc> <>9__161_0; // 0x30
	public static Predicate<MapOpeningInfo> <>9__208_0; // 0x38
	public static Predicate<MapOpeningInfo> <>9__208_1; // 0x40

	// Methods

	// RVA: 0x47DCC0C Offset: 0x47DCC0C VA: 0x47DCC0C
	private static void .cctor() { }

	// RVA: 0x47DCC70 Offset: 0x47DCC70 VA: 0x47DCC70
	public void .ctor() { }

	// RVA: 0x47DCC78 Offset: 0x47DCC78 VA: 0x47DCC78
	internal int <RequestCSPeakLeaderBoardFriend>b__132_1(FriendAccountInfo x, FriendAccountInfo y) { }

	// RVA: 0x47DCCA0 Offset: 0x47DCCA0 VA: 0x47DCCA0
	internal int <RequestCSPeakLeaderBoardFriend>b__132_2(LeaderBoardInfo x, LeaderBoardInfo y) { }

	// RVA: 0x47DCCE8 Offset: 0x47DCCE8 VA: 0x47DCCE8
	internal bool <RequestCSPeakLeaderBoardRegion>b__134_1(LeaderBoardInfo x) { }

	// RVA: 0x47DCD70 Offset: 0x47DCD70 VA: 0x47DCD70
	internal bool <RequestCSPeakLeaderBoardWeek>b__135_1(LeaderBoardInfo x) { }

	// RVA: 0x47DCDF8 Offset: 0x47DCDF8 VA: 0x47DCDF8
	internal int <GetCurrentSeasonAwardList>b__160_0(CSPeakTournamentAwardDesc a, CSPeakTournamentAwardDesc b) { }

	// RVA: 0x47DCE24 Offset: 0x47DCE24 VA: 0x47DCE24
	internal int <GetFirstSeasonAwardList>b__161_0(CSPeakTournamentAwardDesc a, CSPeakTournamentAwardDesc b) { }

	// RVA: 0x47DCE50 Offset: 0x47DCE50 VA: 0x47DCE50
	internal bool <GetCurrentCSPeakOpeningInfos>b__208_0(MapOpeningInfo x) { }

	// RVA: 0x47DCE70 Offset: 0x47DCE70 VA: 0x47DCE70
	internal bool <GetCurrentCSPeakOpeningInfos>b__208_1(MapOpeningInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 25775
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public uint seasonId; // 0x18
	public bool inRecord; // 0x1C

	// Methods

	// RVA: 0x47D2520 Offset: 0x47D2520 VA: 0x47D2520
	public void .ctor() { }

	// RVA: 0x47DCE9C Offset: 0x47DCE9C VA: 0x47DCE9C
	internal void <RequestCSPeakSeasonInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 25776
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public bool needLastSeasonInfo; // 0x18
	public bool inRecord; // 0x19

	// Methods

	// RVA: 0x47D27A8 Offset: 0x47D27A8 VA: 0x47D27A8
	public void .ctor() { }

	// RVA: 0x47DD144 Offset: 0x47DD144 VA: 0x47DD144
	internal void <RequestPlayerCSPeakInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 25777
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x47D31C0 Offset: 0x47D31C0 VA: 0x47D31C0
	public void .ctor() { }

	// RVA: 0x47DD3CC Offset: 0x47DD3CC VA: 0x47DD3CC
	internal void <RequestPlayerCSPeakSeasonStats>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 25778
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x47D34B8 Offset: 0x47D34B8 VA: 0x47D34B8
	public void .ctor() { }

	// RVA: 0x47DD588 Offset: 0x47DD588 VA: 0x47DD588
	internal void <RequestPlayerCSPeakSeasonStatsByAccountId>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 25779
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public bool displayPoint; // 0x18

	// Methods

	// RVA: 0x47D3978 Offset: 0x47D3978 VA: 0x47D3978
	public void .ctor() { }

	// RVA: 0x47DD744 Offset: 0x47DD744 VA: 0x47DD744
	internal void <RequestSetCSPeakDisplayPoint>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 25780
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public uint seasonId; // 0x18

	// Methods

	// RVA: 0x47D42D0 Offset: 0x47D42D0 VA: 0x47D42D0
	public void .ctor() { }

	// RVA: 0x47DD86C Offset: 0x47DD86C VA: 0x47DD86C
	internal void <RequestCSPeakLeaderBoardRegionRecord>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 25781
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public bool notify; // 0x18

	// Methods

	// RVA: 0x47D46B8 Offset: 0x47D46B8 VA: 0x47D46B8
	public void .ctor() { }

	// RVA: 0x47DDB50 Offset: 0x47DDB50 VA: 0x47DDB50
	internal void <RequestCSPeakLeaderBoardRegion>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass137_0 // TypeDefIndex: 25782
{

	// Fields
	public UIModelCSPeakTournamentLadderMatch <>4__this; // 0x10
	public bool force; // 0x18

	// Methods

	// RVA: 0x47D5108 Offset: 0x47D5108 VA: 0x47D5108
	public void .ctor() { }

	// RVA: 0x47DDED8 Offset: 0x47DDED8 VA: 0x47DDED8
	internal void <RequestPeakLeaderBoardTime>b__0(HttpErrorCode errorCode, object res) { }
}
