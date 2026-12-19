// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelClanWarV2 : UIBaseModel // TypeDefIndex: 25654
{

	// Fields
	public const string INPAGE_CLANWAR_CHANGE_SHOWED = "INPAGE_CLANWAR_CHANGE_SHOWED_{0}_{1}";
	public const string LOBBY_CLANWAR_AUTOTASK_SHOWED = "LOBBY_CLANWAR_AUTOTASK_SHOWED_{0}_{1}_{2}";
	public const string PREFS_ACCOUNT_CLANWAR_TOPHISTORY = "CLANWAR_TOPHISTORY_{0}";
	public const string PREFS_ACCOUNT_CLANWAR_TOPHISTORY_STAGE = "CLANWAR_TOPHISTORY_STAGE_{0}";
	public const string CHECK_TITLE_HISTORY = "CHECK_TITLE_HISTORY_{0}_{1}";
	public const uint PropID_WarStageChange = 1;
	public const uint PropID_WarGameItemInfo = 2;
	public const uint PropID_LeaderBoardClan = 4;
	public const uint PropID_LeaderBoard_WarInfo = 8;
	public const uint PropID_GetClanWarLeaderBoardDesc = 16;
	public const uint PropID_GetSelfClanWarLeaderBoardInfo = 32;
	public const uint PropID_ClanWarTitleReady = 64;
	public const uint PropID_MatchHistoryReady = 256;
	public const uint PropID_ReceiveNewClanTitleTcp = 512;
	public const uint PropID_BarrageDataReady = 1024;
	public const uint PropID_HistoryLastRound = 2048;
	public const uint PropID_NoLastRound = 4096;
	public const uint PropID_UpdateGuildWarTitleInfo = 8192;
	public const uint ALL_CLANWAR_TITLE_READY = 48;
	public const int INVALID_SCORE = -1;
	public const int REQ_CD_SECOND = 10;
	public const int HACK_TOP_POSITION = 99;
	private uint m_TopMatchPerRound; // 0x1C
	private uint m_TopPlayerCount; // 0x20
	private ELeaderBoardTitleRegionType m_CurSearchRegionType; // 0x24
	private ELeaderBoardTitleRegionType m_ResultMatchRegtionType; // 0x28
	private bool m_NeedRequestLeaderBoardInOrder; // 0x2C
	private bool m_AlreadyRequestMatchResultLeaderInfo; // 0x2D
	public uint DebugOpeningNum; // 0x30
	public uint CurEquipTitleId; // 0x34
	private ClanWarV2Stage m_CurStage; // 0x38
	private List<GuildWarPointParamDesc> m_GuideWarPointDescList; // 0x40
	private List<GuildWarOpenInfoDesc> m_GuildWarOpenInfoList; // 0x48
	private uint m_ClanWarTitleReadyFlag; // 0x50
	private List<ulong> m_ClanWarBeAceTeamIdList; // 0x58
	private List<ClanWarInGameItemInfo> m_ClanWarInGameInfoItemList; // 0x60
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x68
	private Dictionary<uint, GuildWarPlayerTitleInfo> m_DictIdToClanTitles; // 0x70
	private Dictionary<string, Dictionary<ulong, ClanAreaLeaderboardDesc>> m_DictRegionToDicIdToClanWarLeaderBoardDesc; // 0x78
	private Dictionary<ulong, uint> m_DicIdToClanWarLeaderBoardStartScore; // 0x80
	private Dictionary<ulong, uint> m_DicIdToClanWarLeaderBoardAwardID; // 0x88
	private Dictionary<uint, GuildTitleLeaderboardInfo> m_DictRoundRankChange; // 0x90
	private bool m_HasReceivedNewGuildTitleTcp; // 0x98
	public const int INVALID_ROUND_RANK_CHANGE = 260046848;
	private List<GuildWarMemberInfo> m_ListIndividualTop3; // 0xA0
	private string m_PrefsHistoryRecord; // 0xA8
	private string[] m_PrefsHistoryRecordArray; // 0xB0
	private int m_CurHistoryScore; // 0xB8
	private string m_CurHistoryRecord; // 0xC0
	private bool m_ShouldReqMatchHistory; // 0xC8
	private List<GuildWarMemberStats> m_MatchHistoryList; // 0xD0
	private Dictionary<uint, uint> m_DictRoundMatchHistoryCnt; // 0xD8
	private UIModelClanWarV2.ProgressState m_LastProgressState; // 0xE0
	private UIModelClanWarV2.ReqRecord m_LastReq_LeaderBoard; // 0xE8
	private UIModelClanWarV2.ReqRecord m_LastReq_GetGuildWarInfo; // 0xF0
	private uint m_ClanWarCachedScore; // 0xF8
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x100
	private Dictionary<uint, int> m_DictGuildWarScore; // 0x108
	private bool m_HasRequestedNewTitleInfo; // 0x110
	private int m_BarrageIndex; // 0x114
	private List<BarrageData> m_BarrageDataList; // 0x118
	private bool m_ShouldReqBarrage; // 0x120
	private ulong m_LastSuccessBarrageTimeStamp; // 0x128
	private List<GuildWarRoundInfo> m_RoundingInfoList; // 0x130
	private CSGuildWarPointParamDesc m_CSGuildWarPointParamDesc; // 0x138

	// Properties
	public uint TopMatchPerRound { get; }
	public uint TopPlayerCount { get; }
	public ELeaderBoardTitleRegionType CurSearchRegionType { get; set; }
	public ELeaderBoardTitleRegionType ResultMatchRegtionType { get; set; }
	public bool AlreadyRequestMatchResultLeaderInfo { get; set; }
	public bool NeedRequestLeaderBoardInOrder { get; set; }
	public ClanWarV2Stage CurStage { get; }
	public bool ClanWarEnable { get; }
	public bool ClanWarLeaderboardEnable { get; }
	public List<GuildWarPointParamDesc> GuideWarPointDescList { get; }
	private uint ClanWarTitleReadyFlag { get; set; }
	public List<ClanWarInGameItemInfo> ClanWarInGameInfoItemList { get; }
	public List<ulong> ClanWarBeAceTeamIdList { get; }
	private UIModelLeaderBoard ModelLeaderBoard { get; }
	public bool HasReceivedNewTitleTcp { get; }
	public bool ShouldReqMatchHistory { get; }
	public UIModelClanWarV2.ProgressState LastProgressState { get; }
	public UIModelClanWarV2.ReqRecord LastReq_LeaderBoard { get; }
	public uint ClanWarCachedScore { get; set; }
	public bool HasRequestedNewTitleInfo { get; set; }
	public CSGuildWarPointParamDesc CSGuildWarPointParamDesc { get; }

	// Methods

	// RVA: 0x4767670 Offset: 0x4767670 VA: 0x4767670
	public uint get_TopMatchPerRound() { }

	// RVA: 0x476B3F8 Offset: 0x476B3F8 VA: 0x476B3F8
	public uint get_TopPlayerCount() { }

	// RVA: 0x476B458 Offset: 0x476B458 VA: 0x476B458
	public ELeaderBoardTitleRegionType get_CurSearchRegionType() { }

	// RVA: 0x476B4B0 Offset: 0x476B4B0 VA: 0x476B4B0
	public void set_CurSearchRegionType(ELeaderBoardTitleRegionType value) { }

	// RVA: 0x476B510 Offset: 0x476B510 VA: 0x476B510
	public ELeaderBoardTitleRegionType get_ResultMatchRegtionType() { }

	// RVA: 0x476B568 Offset: 0x476B568 VA: 0x476B568
	public void set_ResultMatchRegtionType(ELeaderBoardTitleRegionType value) { }

	// RVA: 0x476B5C8 Offset: 0x476B5C8 VA: 0x476B5C8
	public bool get_AlreadyRequestMatchResultLeaderInfo() { }

	// RVA: 0x476B620 Offset: 0x476B620 VA: 0x476B620
	public void set_AlreadyRequestMatchResultLeaderInfo(bool value) { }

	// RVA: 0x476B680 Offset: 0x476B680 VA: 0x476B680
	public bool get_NeedRequestLeaderBoardInOrder() { }

	// RVA: 0x476B6D8 Offset: 0x476B6D8 VA: 0x476B6D8
	public void set_NeedRequestLeaderBoardInOrder(bool value) { }

	// RVA: 0x4768D00 Offset: 0x4768D00 VA: 0x4768D00
	public ClanWarV2Stage get_CurStage() { }

	// RVA: 0x476BF40 Offset: 0x476BF40 VA: 0x476BF40
	public bool get_ClanWarEnable() { }

	// RVA: 0x476C0B0 Offset: 0x476C0B0 VA: 0x476C0B0
	public bool get_ClanWarLeaderboardEnable() { }

	// RVA: 0x476C384 Offset: 0x476C384 VA: 0x476C384
	public List<GuildWarPointParamDesc> get_GuideWarPointDescList() { }

	// RVA: 0x476C3E4 Offset: 0x476C3E4 VA: 0x476C3E4
	private uint get_ClanWarTitleReadyFlag() { }

	// RVA: 0x476C43C Offset: 0x476C43C VA: 0x476C43C
	private void set_ClanWarTitleReadyFlag(uint value) { }

	// RVA: 0x476C58C Offset: 0x476C58C VA: 0x476C58C
	public List<ClanWarInGameItemInfo> get_ClanWarInGameInfoItemList() { }

	// RVA: 0x476C5E4 Offset: 0x476C5E4 VA: 0x476C5E4
	public List<ulong> get_ClanWarBeAceTeamIdList() { }

	// RVA: 0x476C2B8 Offset: 0x476C2B8 VA: 0x476C2B8
	private UIModelLeaderBoard get_ModelLeaderBoard() { }

	// RVA: 0x476C644 Offset: 0x476C644 VA: 0x476C644
	public bool get_HasReceivedNewTitleTcp() { }

	// RVA: 0x476C69C Offset: 0x476C69C VA: 0x476C69C
	public bool get_ShouldReqMatchHistory() { }

	// RVA: 0x476C6FC Offset: 0x476C6FC VA: 0x476C6FC
	public UIModelClanWarV2.ProgressState get_LastProgressState() { }

	// RVA: 0x476C75C Offset: 0x476C75C VA: 0x476C75C
	public UIModelClanWarV2.ReqRecord get_LastReq_LeaderBoard() { }

	// RVA: 0x476C7BC Offset: 0x476C7BC VA: 0x476C7BC
	public uint get_ClanWarCachedScore() { }

	// RVA: 0x476C81C Offset: 0x476C81C VA: 0x476C81C
	public void set_ClanWarCachedScore(uint value) { }

	// RVA: 0x476C884 Offset: 0x476C884 VA: 0x476C884
	public bool get_HasRequestedNewTitleInfo() { }

	// RVA: 0x476C8E4 Offset: 0x476C8E4 VA: 0x476C8E4
	public void set_HasRequestedNewTitleInfo(bool value) { }

	// RVA: 0x476C944 Offset: 0x476C944 VA: 0x476C944
	public CSGuildWarPointParamDesc get_CSGuildWarPointParamDesc() { }

	// RVA: 0x476C9A4 Offset: 0x476C9A4 VA: 0x476C9A4 Slot: 4
	public override void Init() { }

	// RVA: 0x476CA18 Offset: 0x476CA18 VA: 0x476CA18 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x476CA88 Offset: 0x476CA88 VA: 0x476CA88 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x476CF74 Offset: 0x476CF74 VA: 0x476CF74
	public void OnStartMatch() { }

	// RVA: 0x4764D9C Offset: 0x4764D9C VA: 0x4764D9C
	public void ClearIdList() { }

	// RVA: 0x476D038 Offset: 0x476D038 VA: 0x476D038 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x476CBBC Offset: 0x476CBBC VA: 0x476CBBC
	public void OnClanChange(bool joinNew) { }

	// RVA: 0x476D174 Offset: 0x476D174 VA: 0x476D174
	public string GetRegionSpriteNameByType(ELeaderBoardTitleRegionType curBoardRegionType) { }

	// RVA: 0x476D2A8 Offset: 0x476D2A8 VA: 0x476D2A8
	public ulong GetClanIdByAccoutnId(ulong accountId) { }

	// RVA: 0x476D378 Offset: 0x476D378 VA: 0x476D378
	public ulong GetClanIdByPlayerId(HMGPJFPFGNN playerId) { }

	// RVA: 0x476D478 Offset: 0x476D478 VA: 0x476D478
	public ClanWarInGameItemInfo GetClanWarInGameItemInfoByClanId(ulong clanId) { }

	// RVA: 0x476D614 Offset: 0x476D614 VA: 0x476D614
	public bool CheckSelfClanWarEnablePlay() { }

	// RVA: 0x476D7D0 Offset: 0x476D7D0 VA: 0x476D7D0
	public bool CheckMemberClanWarEnablePlay() { }

	// RVA: 0x476D760 Offset: 0x476D760 VA: 0x476D760
	private bool CheckLevelSatisfy(uint level) { }

	// RVA: 0x476DA8C Offset: 0x476DA8C VA: 0x476DA8C
	public int GetClanWarUnlockLevel() { }

	// RVA: 0x476DB40 Offset: 0x476DB40 VA: 0x476DB40
	public void InitGuildWarOpenInfo(CSGuildWarBasicInfoRes res, bool notify = true) { }

	// RVA: 0x476DD44 Offset: 0x476DD44 VA: 0x476DD44
	public void AddClanWarAceTeamIdByPlayer(ulong clanID) { }

	// RVA: 0x476DE74 Offset: 0x476DE74 VA: 0x476DE74
	public bool IsClanWarDescOpen() { }

	// RVA: 0x476DF88 Offset: 0x476DF88 VA: 0x476DF88
	public void UpdateAllTeamRankInfo() { }

	// RVA: 0x476E81C Offset: 0x476E81C VA: 0x476E81C
	public void SetClanWarAllTeamList(List<ClanInfo> clanInfoList) { }

	// RVA: 0x476EFD8 Offset: 0x476EFD8 VA: 0x476EFD8
	public static int SortInGameInfo(ClanWarInGameItemInfo itemA, ClanWarInGameItemInfo itemB) { }

	// RVA: 0x476F048 Offset: 0x476F048 VA: 0x476F048
	public void SetClanWarAceTeamIdList(List<ulong> clanBeAceIds) { }

	// RVA: 0x476B738 Offset: 0x476B738 VA: 0x476B738
	public void RefreshCurrentWarStage(bool force = false, bool notify = true) { }

	// RVA: 0x476F240 Offset: 0x476F240 VA: 0x476F240
	public void RecordRoundChangePageShowed() { }

	// RVA: 0x476F4BC Offset: 0x476F4BC VA: 0x476F4BC
	public bool NeedShowRoundChangePage() { }

	// RVA: 0x476F828 Offset: 0x476F828 VA: 0x476F828
	public int GetSeasonForLeaderBoard() { }

	// RVA: 0x476F9BC Offset: 0x476F9BC VA: 0x476F9BC
	public int GetRoundFilterNumberForLeaderBoard() { }

	// RVA: 0x476FDF8 Offset: 0x476FDF8 VA: 0x476FDF8
	public ulong GetSeasonStartTimeStamp(uint season) { }

	// RVA: 0x476FF98 Offset: 0x476FF98 VA: 0x476FF98
	public ulong GetSeasonEndTimeStamp(uint season) { }

	// RVA: 0x476FC54 Offset: 0x476FC54 VA: 0x476FC54
	public uint GetMaxRoundOfSeason(uint season) { }

	// RVA: 0x4770138 Offset: 0x4770138 VA: 0x4770138
	public bool GetBarrageIsOpen() { }

	// RVA: 0x477040C Offset: 0x477040C VA: 0x477040C
	public GuildWarOpenInfoDesc GetGuildWarOpenInfoDesc(uint season, uint round) { }

	// RVA: 0x4770568 Offset: 0x4770568 VA: 0x4770568
	public EClan.GuildWarSeasonType GetGuildWarOpenInfoSeasonType(uint season) { }

	// RVA: 0x4770818 Offset: 0x4770818 VA: 0x4770818
	public GuildWarOpenInfoDesc GetGuildWarOpenInfoDescByTimeStamp(long time) { }

	// RVA: 0x47709DC Offset: 0x47709DC VA: 0x47709DC
	public void RecordLastProgressState(uint notifyID, bool onBoard, uint rank) { }

	// RVA: 0x4770AC8 Offset: 0x4770AC8 VA: 0x4770AC8
	public void RecordLastReq_LeaderBoard(ELeaderBoardTitleRegionType region, uint notifyID) { }

	// RVA: 0x4770C14 Offset: 0x4770C14 VA: 0x4770C14
	public void CheckRequestNextRegionLeaderBoard(ELeaderBoardTitleRegionType type) { }

	// RVA: 0x4771100 Offset: 0x4771100 VA: 0x4771100
	public void CheckCurLeaderBoardIsValid(uint notifyID) { }

	// RVA: 0x47717FC Offset: 0x47717FC VA: 0x47717FC
	public bool CheckNeedRequest_LeaderBoard() { }

	// RVA: 0x47719B0 Offset: 0x47719B0 VA: 0x47719B0
	private bool CheckNeedRequest_GetGuildWarInfo() { }

	// RVA: 0x4771B54 Offset: 0x4771B54 VA: 0x4771B54
	public void RequestClanWarV2ResultMatch() { }

	// RVA: 0x4769104 Offset: 0x4769104 VA: 0x4769104
	public void RequestGuildWarInfo(bool force = false) { }

	// RVA: 0x4771CE0 Offset: 0x4771CE0 VA: 0x4771CE0
	private void IndividualTop3_ProcessMemberInfo(List<GuildWarMemberInfo> infos) { }

	// RVA: 0x4771F5C Offset: 0x4771F5C VA: 0x4771F5C
	public GuildWarMemberInfo IndividualTop3_GetInfoByRank(int rank) { }

	// RVA: 0x4772030 Offset: 0x4772030 VA: 0x4772030
	public void ResetInfoReadyFlag() { }

	// RVA: 0x476D098 Offset: 0x476D098 VA: 0x476D098
	private void UpdateClanWarAreaInfo(bool joinNew) { }

	// RVA: 0x476CEB8 Offset: 0x476CEB8 VA: 0x476CEB8
	private void ClearLeaderBoardDesc() { }

	// RVA: 0x47720D0 Offset: 0x47720D0 VA: 0x47720D0
	public void ReqeustClanWarTitleAllMessage(bool requestDesc = true, bool requestInfo = true, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47721EC Offset: 0x47721EC VA: 0x47721EC
	public void UpdateClanWarTitlesIfNeeded(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4772394 Offset: 0x4772394 VA: 0x4772394
	public void RefreshClanRegionDerivedDesc() { }

	// RVA: 0x4772890 Offset: 0x4772890 VA: 0x4772890
	public void OnRespondClanAreaLeaderBoardDesc() { }

	// RVA: 0x4773000 Offset: 0x4773000 VA: 0x4773000
	public void OnRespondClanAreLeaderBoardInfo() { }

	// RVA: 0x4773080 Offset: 0x4773080 VA: 0x4773080
	public void OnReceiveNewGuildTitleTcp(ReceiveGuildWarTitleReq res) { }

	// RVA: 0x47735D4 Offset: 0x47735D4 VA: 0x47735D4
	public bool IsClanWarTitleReady() { }

	// RVA: 0x477367C Offset: 0x477367C VA: 0x477367C
	public bool IsClanWarTitleNotExpire(uint titleID) { }

	// RVA: 0x477297C Offset: 0x477297C VA: 0x477297C
	private void TryProcessTitleDict(List<GuildWarPlayerTitleInfo> titles) { }

	// RVA: 0x47738AC Offset: 0x47738AC VA: 0x47738AC
	public void RequestUpdateEquippedTitleInfo(uint titleId, bool isAutoEquip) { }

	// RVA: 0x4773C08 Offset: 0x4773C08 VA: 0x4773C08
	public bool TryRefreshTitleSelectedState() { }

	// RVA: 0x4772404 Offset: 0x4772404 VA: 0x4772404
	private void ProcessClanWarLeaderBoardDesc(Dictionary<string, Dictionary<uint, ClanAreaLeaderboardDesc>> dic) { }

	// RVA: 0x4773FCC Offset: 0x4773FCC VA: 0x4773FCC
	public GuildWarTitleInfo GetTopClanWarTitleInfo() { }

	// RVA: 0x47737DC Offset: 0x47737DC VA: 0x47737DC
	public GuildWarPlayerTitleInfo GetTopClanWarPlayerTitleInfo() { }

	// RVA: 0x47743FC Offset: 0x47743FC VA: 0x47743FC
	public GuildWarPlayerTitleInfo GetSelectedClanWarTitleInfo() { }

	// RVA: 0x477457C Offset: 0x477457C VA: 0x477457C
	public List<GuildWarTitleInfo> GetTcpSelectedGuildTitleInfoList() { }

	// RVA: 0x47740B0 Offset: 0x47740B0 VA: 0x47740B0
	public List<GuildWarPlayerTitleInfo> GetSortedClanTitleInfoList() { }

	// RVA: 0x4774970 Offset: 0x4774970 VA: 0x4774970
	private int SortClanTitleInfo(GuildWarPlayerTitleInfo x, GuildWarPlayerTitleInfo y) { }

	// RVA: 0x476E460 Offset: 0x476E460 VA: 0x476E460
	public string GetClanWarLeaderBoardNameByLeaderBoardID(ulong leaderBoardID, string gameRegion) { }

	// RVA: 0x4774AD8 Offset: 0x4774AD8 VA: 0x4774AD8
	public string GetRealTitleRegionName(uint areaID, string areaName) { }

	// RVA: 0x4774C58 Offset: 0x4774C58 VA: 0x4774C58
	public bool GetClanWarLeaderBoardStartScoreByNotifyID(uint nofityID, out uint score, ELeaderboard.LeaderboardMainType type = 1006) { }

	// RVA: 0x4774D48 Offset: 0x4774D48 VA: 0x4774D48
	public bool GetClanWarLeaderBoardStartScoreByLeaderBoardID(ulong leadboardID, out uint score) { }

	// RVA: 0x4774E08 Offset: 0x4774E08 VA: 0x4774E08
	public bool GetClanWarLeaderBoardAwardIDByNotifyID(uint nofityID, out uint score, ELeaderboard.LeaderboardMainType type = 1006) { }

	// RVA: 0x4774F00 Offset: 0x4774F00 VA: 0x4774F00
	public bool GetClanWarLeaderBoardAwardIDByLeaderBoardID(ulong leaderboardID, out uint awardID) { }

	// RVA: 0x476E1A0 Offset: 0x476E1A0 VA: 0x476E1A0
	public ulong GetSelfClanWarLeaderBoardId(ELeaderboard.LeaderboardMainType leaderBoardType, ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x476E660 Offset: 0x476E660 VA: 0x476E660
	public uint GetClanWarLeaderBoardRegionType(ulong id, string lockRegion) { }

	// RVA: 0x4774FC8 Offset: 0x4774FC8 VA: 0x4774FC8
	public bool CheckClanWarLeaderBoardIsDelete(ulong id, string lockRegion) { }

	// RVA: 0x4775228 Offset: 0x4775228 VA: 0x4775228
	public int GetClanWarLeaderBoardMainType(ulong id, string lockRegion) { }

	// RVA: 0x47753EC Offset: 0x47753EC VA: 0x47753EC
	public int GetSelfRoundRankChange(ELeaderBoardTitleRegionType regionType) { }

	// RVA: 0x47754E4 Offset: 0x47754E4 VA: 0x47754E4
	private void SetRoundMatchHistoryCnt(uint season, uint round, uint cnt) { }

	// RVA: 0x4775620 Offset: 0x4775620 VA: 0x4775620
	public void ResetMatchHistoryReqCD() { }

	// RVA: 0x4775684 Offset: 0x4775684 VA: 0x4775684
	public string GetLastRoundResultPlayerPrefsKey() { }

	// RVA: 0x47757F8 Offset: 0x47757F8 VA: 0x47757F8
	public string GetLimitedEventStartPlayerPrefsKey() { }

	// RVA: 0x476F370 Offset: 0x476F370 VA: 0x476F370
	public string GetInClanWarPagePopupPlayerPrefsKey() { }

	// RVA: 0x477596C Offset: 0x477596C VA: 0x477596C
	public void RequestMatchHistoryForRoundResultPopup(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4775E3C Offset: 0x4775E3C VA: 0x4775E3C
	public List<GuildWarMemberStats> GetMatchHistoryList(int maxNumber) { }

	// RVA: 0x4775A60 Offset: 0x4775A60 VA: 0x4775A60
	public void RequestMatchHistory(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4775F00 Offset: 0x4775F00 VA: 0x4775F00
	public int GetRoundSelfScore() { }

	// RVA: 0x47760CC Offset: 0x47760CC VA: 0x47760CC
	private void UpdateCurHistoryRecord() { }

	// RVA: 0x47763D8 Offset: 0x47763D8 VA: 0x47763D8
	private void UpdatePrefsHistoryRecord() { }

	// RVA: 0x4776588 Offset: 0x4776588 VA: 0x4776588
	public bool HasNewHistoryRecord() { }

	// RVA: 0x47767B8 Offset: 0x47767B8 VA: 0x47767B8
	public bool IsHistoryMatch(string matchTime) { }

	// RVA: 0x47768A8 Offset: 0x47768A8 VA: 0x47768A8
	public void RecordHistoryRecordPrefs() { }

	// RVA: 0x4776A44 Offset: 0x4776A44 VA: 0x4776A44
	public bool HasMatchHistory() { }

	// RVA: 0x4776AE8 Offset: 0x4776AE8 VA: 0x4776AE8
	private void UpdateClanWarScoreDict(uint season, uint maxRound, List<GuildWarRoundInfo> list) { }

	// RVA: 0x4776F10 Offset: 0x4776F10 VA: 0x4776F10
	public int GetClanWarScore(uint season, uint round) { }

	// RVA: 0x4776DD4 Offset: 0x4776DD4 VA: 0x4776DD4
	private void SetClanWarScore(uint season, uint round, int score) { }

	// RVA: 0x47770E4 Offset: 0x47770E4 VA: 0x47770E4
	public bool TryGetBarrageData(out BarrageData lobbyBarrageData) { }

	// RVA: 0x4777210 Offset: 0x4777210 VA: 0x4777210
	public bool IsHasBarrageData() { }

	// RVA: 0x47772B4 Offset: 0x47772B4 VA: 0x47772B4
	public void RequestBarrageData() { }

	// RVA: 0x4777754 Offset: 0x4777754 VA: 0x4777754
	public void ResetBarrageReqCD() { }

	// RVA: 0x47777B8 Offset: 0x47777B8 VA: 0x47777B8
	private void ProcessBarrageData(List<GuildWarAccountStats> list) { }

	// RVA: 0x4768D68 Offset: 0x4768D68 VA: 0x4768D68
	public bool HasParticipatedInSpecialRound(uint round) { }

	// RVA: 0x4777C9C Offset: 0x4777C9C VA: 0x4777C9C
	public bool CheckWarTitleValid_HasMatchHistory(long time) { }

	// RVA: 0x476A93C Offset: 0x476A93C VA: 0x476A93C
	public void RequestMatchHistory_LastRound() { }

	// RVA: 0x4777E2C Offset: 0x4777E2C VA: 0x4777E2C
	private void RequestMatchHistory_OnlyForWarTitle(uint season, uint round) { }

	// RVA: 0x4778304 Offset: 0x4778304 VA: 0x4778304
	public ClanWarInGameItemInfo GetMyTeamClanInfoInCSorLWMode(ulong accountID) { }

	// RVA: 0x4778374 Offset: 0x4778374 VA: 0x4778374
	public ClanWarInGameItemInfo GetOpTeamClanInfoInCSorLWMode(ulong accountID) { }

	// RVA: 0x47785A0 Offset: 0x47785A0 VA: 0x47785A0
	public void .ctor() { }

	// RVA: 0x4778AB8 Offset: 0x4778AB8 VA: 0x4778AB8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4778AC0 Offset: 0x4778AC0 VA: 0x4778AC0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4778AC8 Offset: 0x4778AC8 VA: 0x4778AC8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReqRecord // TypeDefIndex: 25641
{

	// Fields
	public uint StageID; // 0x10
	public ulong TimeStamp; // 0x18
	public ELeaderBoardTitleRegionType RegionType; // 0x20
	public uint NotifyID; // 0x24

	// Methods

	// RVA: 0x4770C0C Offset: 0x4770C0C VA: 0x4770C0C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProgressState // TypeDefIndex: 25642
{

	// Fields
	public uint NotifyID; // 0x10
	public bool OnBoard; // 0x14
	public uint Rank; // 0x18

	// Methods

	// RVA: 0x4770AC0 Offset: 0x4770AC0 VA: 0x4770AC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25643
{

	// Fields
	public static readonly UIModelClanWarV2.<>c <>9; // 0x0
	public static Predicate<GuildWarConditionConfigDesc> <>9__131_0; // 0x8

	// Methods

	// RVA: 0x4778AD0 Offset: 0x4778AD0 VA: 0x4778AD0
	private static void .cctor() { }

	// RVA: 0x4778B34 Offset: 0x4778B34 VA: 0x4778B34
	public void .ctor() { }

	// RVA: 0x4778B3C Offset: 0x4778B3C VA: 0x4778B3C
	internal bool <InitGuildWarOpenInfo>b__131_0(GuildWarConditionConfigDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 25644
{

	// Fields
	public ulong clanId; // 0x10

	// Methods

	// RVA: 0x476D60C Offset: 0x476D60C VA: 0x476D60C
	public void .ctor() { }

	// RVA: 0x4778B5C Offset: 0x4778B5C VA: 0x4778B5C
	internal bool <GetClanWarInGameItemInfoByClanId>b__0(ClanWarInGameItemInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 25645
{

	// Fields
	public uint season; // 0x10
	public uint round; // 0x14

	// Methods

	// RVA: 0x4770560 Offset: 0x4770560 VA: 0x4770560
	public void .ctor() { }

	// RVA: 0x4778B80 Offset: 0x4778B80 VA: 0x4778B80
	internal bool <GetGuildWarOpenInfoDesc>b__0(GuildWarOpenInfoDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass157_0 // TypeDefIndex: 25646
{

	// Fields
	public UIModelClanWarV2 <>4__this; // 0x10
	public CSGetGuildWarInfoReq req; // 0x18
	public string cmd; // 0x20

	// Methods

	// RVA: 0x4771CD8 Offset: 0x4771CD8 VA: 0x4771CD8
	public void .ctor() { }

	// RVA: 0x4778BBC Offset: 0x4778BBC VA: 0x4778BBC
	internal void <RequestGuildWarInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass171_0 // TypeDefIndex: 25647
{

	// Fields
	public GuildWarPlayerTitleInfo title; // 0x10

	// Methods

	// RVA: 0x4778EE0 Offset: 0x4778EE0 VA: 0x4778EE0
	public void .ctor() { }

	// RVA: 0x4778EE8 Offset: 0x4778EE8 VA: 0x4778EE8
	internal bool <TryProcessTitleDict>b__0(GuildWarLeaderboardTitleDesc x) { }

	// RVA: 0x4778F20 Offset: 0x4778F20 VA: 0x4778F20
	internal bool <TryProcessTitleDict>b__1(GuildWarTitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass172_0 // TypeDefIndex: 25648
{

	// Fields
	public UIModelClanWarV2 <>4__this; // 0x10
	public uint titleId; // 0x18
	public string cmd; // 0x20

	// Methods

	// RVA: 0x4778F84 Offset: 0x4778F84 VA: 0x4778F84
	public void .ctor() { }

	// RVA: 0x4778F8C Offset: 0x4778F8C VA: 0x4778F8C
	internal void <RequestUpdateEquippedTitleInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass173_0 // TypeDefIndex: 25649
{

	// Fields
	public GuildWarPlayerTitleInfo playerTitleInfo; // 0x10

	// Methods

	// RVA: 0x47791B8 Offset: 0x47791B8 VA: 0x47791B8
	public void .ctor() { }

	// RVA: 0x47791C0 Offset: 0x47791C0 VA: 0x47791C0
	internal bool <TryRefreshTitleSelectedState>b__0(GuildWarTitleInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass187_0 // TypeDefIndex: 25650
{

	// Fields
	public ELeaderboard.LeaderboardMainType leaderBoardType; // 0x10

	// Methods

	// RVA: 0x4779224 Offset: 0x4779224 VA: 0x4779224
	public void .ctor() { }

	// RVA: 0x477922C Offset: 0x477922C VA: 0x477922C
	internal bool <GetSelfClanWarLeaderBoardId>b__0(ClanAreaLeaderboardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass199_0 // TypeDefIndex: 25651
{

	// Fields
	public UIModelClanWarV2 <>4__this; // 0x10
	public CSGetGuildWarMemberStatsReq req; // 0x18
	public string cmd; // 0x20

	// Methods

	// RVA: 0x4779250 Offset: 0x4779250 VA: 0x4779250
	public void .ctor() { }

	// RVA: 0x4779258 Offset: 0x4779258 VA: 0x4779258
	internal void <RequestMatchHistory>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 25652
{

	// Fields
	public UIModelClanWarV2 <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x47793F0 Offset: 0x47793F0 VA: 0x47793F0
	public void .ctor() { }

	// RVA: 0x47793F8 Offset: 0x47793F8 VA: 0x47793F8
	internal void <RequestBarrageData>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass218_0 // TypeDefIndex: 25653
{

	// Fields
	public UIModelClanWarV2 <>4__this; // 0x10
	public CSGetGuildWarMemberStatsReq req; // 0x18
	public string pending; // 0x20

	// Methods

	// RVA: 0x4779538 Offset: 0x4779538 VA: 0x4779538
	public void .ctor() { }

	// RVA: 0x4779540 Offset: 0x4779540 VA: 0x4779540
	internal void <RequestMatchHistory_OnlyForWarTitle>b__0(HttpErrorCode errorCode, object res) { }
}
