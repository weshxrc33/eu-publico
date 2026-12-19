// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPeriodicLadderMatch : UIBaseModel // TypeDefIndex: 26763
{

	// Fields
	public const string FIRST_TIME_ENTER_LW_RANK_KEY = "FirstTimeEnterLWRank";
	private CSGetCurOrRecentPeriodicRankingConfigRes CurOrRecentRankingSeasonConfig; // 0x20
	public CSPlayerPeriodicRankingInfoRes CurrentRankInfo; // 0x28
	private CDTimeData m_CdTimeData; // 0x30
	private int m_CdOfReqRankInfo; // 0x38
	private uint m_LeaderBoardSize; // 0x3C
	private Dictionary<ulong, CDTimeData> m_LadderRankingProfileClickDic; // 0x40
	private Dictionary<ulong, CSPlayerPeriodicRankingInfoRes> m_DictRankInfo; // 0x48
	private float m_NextReqFriendBoardTime; // 0x50
	private float m_NextReqRegionBoardTime; // 0x54
	private List<LeaderBoardInfo> m_LadderBoardFriendList; // 0x58
	private List<LeaderBoardInfo> m_LadderBoardRegionList; // 0x60
	private LeaderBoardInfo m_PlayerLeaderBoardFriend; // 0x68
	private LeaderBoardInfo m_PlayerLeaderBoardRegion; // 0x70
	private bool m_ReRequestedSeasonConfig; // 0x78
	private Dictionary<uint, PeriodicProtectionDesc> m_PeriodicProtectionConfig; // 0x80
	private List<LadderLevelData> m_PeriodicLadderLevelDataList; // 0x88
	private List<LadderLevelData> m_PeriodicExhibitLevelDataList; // 0x90
	private Dictionary<uint, LadderLevelData> m_PeriodicLadderLevelDataDic; // 0x98
	private Dictionary<int, int> m_PeriodicRankMappingDic; // 0xA0
	public uint MaxPeriodicLadderRank; // 0xA8
	public uint PeriodicFirstHasRewardRank; // 0xAC
	public bool IsNeedPeriodicRankMapping; // 0xB0
	public const string PERIODIC_RANK_MAP_SELECT = "periodic_rank_map_select";
	public bool HasUnlockRewardClaimed; // 0xB1
	private List<uint> m_CurrentAvailableSelectedMapIDList; // 0xB8
	public List<PeriodicRankData> PeriodicRankUpRewardList; // 0xC0
	public const uint PropID_RankInfoRefreshed = 4;
	public const uint PropID_SeasonInfoRefreshed = 8;
	public const uint PropID_RefreshLeaderBoardFriend = 128;
	public const uint PropID_RefreshLeaderBoardRegion = 256;
	public const uint PropID_PeriodicRankMapSelectConfirmed = 1024;
	public const uint PropID_PeriodicResetMatchRewardClaimSuccess = 2048;

	// Properties
	public List<LadderLevelData> PeriodicLadderLevelDataList { get; }
	public List<LadderLevelData> PeriodicExhibitLevelDataList { get; }
	public bool IsResetMatchRewardClaimable { get; }
	public List<uint> CurrentAvailableSelectedMapIDList { get; }
	public bool ShowPeriodicRankUpReward { get; }

	// Methods

	// RVA: 0x4BC637C Offset: 0x4BC637C VA: 0x4BC637C
	public List<LadderLevelData> get_PeriodicLadderLevelDataList() { }

	// RVA: 0x4BC63DC Offset: 0x4BC63DC VA: 0x4BC63DC
	public List<LadderLevelData> get_PeriodicExhibitLevelDataList() { }

	// RVA: 0x4BC643C Offset: 0x4BC643C VA: 0x4BC643C
	public bool get_IsResetMatchRewardClaimable() { }

	// RVA: 0x4BC65D4 Offset: 0x4BC65D4 VA: 0x4BC65D4
	public bool IsResetMatchRewardVisible() { }

	// RVA: 0x4BC6704 Offset: 0x4BC6704 VA: 0x4BC6704
	public List<uint> get_CurrentAvailableSelectedMapIDList() { }

	// RVA: 0x4BC675C Offset: 0x4BC675C VA: 0x4BC675C
	public bool get_ShowPeriodicRankUpReward() { }

	// RVA: 0x4BC67E4 Offset: 0x4BC67E4 VA: 0x4BC67E4
	public bool IsPeriodicRankMapSelected(uint mapID) { }

	// RVA: 0x4BC68EC Offset: 0x4BC68EC VA: 0x4BC68EC
	public void RefreshCurrentPeriodicLadderMapAfterDownload() { }

	// RVA: 0x4BC7120 Offset: 0x4BC7120 VA: 0x4BC7120
	public void UpdateGamePlay(uint cnt) { }

	// RVA: 0x4BC724C Offset: 0x4BC724C VA: 0x4BC724C
	public void SaveSelectedRankMaps(Dictionary<uint, bool> mapSelectDictory) { }

	// RVA: 0x4BC7660 Offset: 0x4BC7660 VA: 0x4BC7660
	public void AddTemporaryMapIDToSelectedMapIDList(uint id) { }

	// RVA: 0x4BC69AC Offset: 0x4BC69AC VA: 0x4BC69AC
	public void UpdateCurrentAvailableSelectedMapIDList() { }

	// RVA: 0x4BC776C Offset: 0x4BC776C VA: 0x4BC776C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BC77CC Offset: 0x4BC77CC VA: 0x4BC77CC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BC7A48 Offset: 0x4BC7A48 VA: 0x4BC7A48
	public bool HasPlayerEnterPeriodicRankLobbyBefore() { }

	// RVA: 0x4BC7C8C Offset: 0x4BC7C8C VA: 0x4BC7C8C
	public void SetHasPlayerEnterPeriodicRankLobbyKey(bool value) { }

	// RVA: 0x4BC7E70 Offset: 0x4BC7E70 VA: 0x4BC7E70
	public void InitCSRankUpRewardData(uint rank_before, uint rank_after) { }

	// RVA: 0x4BC802C Offset: 0x4BC802C VA: 0x4BC802C
	public bool IsProtectedPeriodicRank() { }

	// RVA: 0x4BC6564 Offset: 0x4BC6564 VA: 0x4BC6564
	public PeriodicRankingSeasonInfoDesc GetCurrentSeasonInfo() { }

	// RVA: 0x4BC8100 Offset: 0x4BC8100 VA: 0x4BC8100
	private PeriodicRankData GetCurrentRankData() { }

	// RVA: 0x4BC81F0 Offset: 0x4BC81F0 VA: 0x4BC81F0
	public uint GetCurrentRank() { }

	// RVA: 0x4BC8260 Offset: 0x4BC8260 VA: 0x4BC8260
	public string GetCurrentLevelRankName() { }

	// RVA: 0x4BC830C Offset: 0x4BC830C VA: 0x4BC830C
	public uint GetCurrentRankingPoints() { }

	// RVA: 0x4BC8384 Offset: 0x4BC8384 VA: 0x4BC8384
	public void ClaimRankingResetReward() { }

	// RVA: 0x4BC856C Offset: 0x4BC856C VA: 0x4BC856C
	public uint GetRealSeasonID() { }

	// RVA: 0x4BC862C Offset: 0x4BC862C VA: 0x4BC862C
	public ResourceID GetRankIcon(int rank, LadderRankIconType iconType = 1) { }

	// RVA: 0x4BC873C Offset: 0x4BC873C VA: 0x4BC873C
	public bool IsDuringSeasonOpenTime() { }

	// RVA: 0x4BC8830 Offset: 0x4BC8830 VA: 0x4BC8830
	public uint GetCurrentSeasonGameMode() { }

	// RVA: 0x4BC88E4 Offset: 0x4BC88E4 VA: 0x4BC88E4
	public uint GetCurrentSeasonMapID() { }

	// RVA: 0x4BC8A20 Offset: 0x4BC8A20 VA: 0x4BC8A20
	public int GetUnlockLevel(bool isMember = false, bool isMemberGuest = false) { }

	// RVA: 0x4BC8B78 Offset: 0x4BC8B78 VA: 0x4BC8B78
	public bool IsLevelEnough() { }

	// RVA: 0x4BC8C54 Offset: 0x4BC8C54 VA: 0x4BC8C54
	public bool IsReachRankThreshold() { }

	// RVA: 0x4BC8D24 Offset: 0x4BC8D24 VA: 0x4BC8D24
	public CSPlayerPeriodicRankingInfoRes GetRankingInfoById(ulong accountId) { }

	// RVA: 0x4BC8DF0 Offset: 0x4BC8DF0 VA: 0x4BC8DF0
	public float GetKDANum() { }

	// RVA: 0x4BC8E7C Offset: 0x4BC8E7C VA: 0x4BC8E7C
	public bool GetOpeningState() { }

	// RVA: 0x4BC8EE8 Offset: 0x4BC8EE8 VA: 0x4BC8EE8
	public List<AwardDesc> GetRankAwardList(uint rank) { }

	// RVA: 0x4BC9028 Offset: 0x4BC9028 VA: 0x4BC9028
	public List<LeaderBoardInfo> GetFriendBoardScoreList() { }

	// RVA: 0x4BC9088 Offset: 0x4BC9088 VA: 0x4BC9088
	public LeaderBoardInfo GetLocalPlayerBoardFriend() { }

	// RVA: 0x4BC90E8 Offset: 0x4BC90E8 VA: 0x4BC90E8
	public LeaderBoardInfo GetLocalPlayerBoardRegion() { }

	// RVA: 0x4BC9148 Offset: 0x4BC9148 VA: 0x4BC9148
	public uint GetLeaderBoardSize() { }

	// RVA: 0x4BC91A8 Offset: 0x4BC91A8 VA: 0x4BC91A8
	public string GetCdnUrlSeasonBg() { }

	// RVA: 0x4BC928C Offset: 0x4BC928C VA: 0x4BC928C
	public void AfterPeriodicLadderMatch(MatchIncome incomeData) { }

	// RVA: 0x4BC937C Offset: 0x4BC937C VA: 0x4BC937C Slot: 4
	public override void Init() { }

	// RVA: 0x4BC93E0 Offset: 0x4BC93E0 VA: 0x4BC93E0
	public void RequestInitPlayerRankingInfo(bool silence = false) { }

	// RVA: 0x4BC95E4 Offset: 0x4BC95E4 VA: 0x4BC95E4
	public void RequestGetRankingsInfo(bool immediately = false) { }

	// RVA: 0x4BC97F4 Offset: 0x4BC97F4 VA: 0x4BC97F4
	public void RequestGetCurOrRecentPeriodicRankingConfig(LoadingType loadingType = 0, uint httpOption = 4, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4BC9A7C Offset: 0x4BC9A7C VA: 0x4BC9A7C
	public void UpdateSeasonInfoConfig(CSGetCurOrRecentPeriodicRankingConfigRes season_info_res) { }

	// RVA: 0x4BC9B24 Offset: 0x4BC9B24 VA: 0x4BC9B24
	public void SetCurSeasonPeriodicLevelData(uint gameMode, uint seasonID) { }

	// RVA: 0x4BCA420 Offset: 0x4BCA420 VA: 0x4BCA420
	public void ProcessSeasonInfoAwards(CSGetCurOrRecentPeriodicRankingConfigRes season_info_res) { }

	// RVA: 0x4BCA7E8 Offset: 0x4BCA7E8 VA: 0x4BCA7E8
	public List<BaseItemInfo> GetPeriodicUnlockRewardLevelData() { }

	// RVA: 0x4BC9E04 Offset: 0x4BC9E04 VA: 0x4BC9E04
	public void SetPeriodicProtectionConfig(List<PeriodicProtectionDesc> PeriodicProtectionsDescs, uint gameMode) { }

	// RVA: 0x4BCAE50 Offset: 0x4BCAE50 VA: 0x4BCAE50
	public PeriodicProtectionDesc GetPeriodicProtectionConfigByGamemodeAndRank(uint gameMode, uint rank) { }

	// RVA: 0x4BCAD90 Offset: 0x4BCAD90 VA: 0x4BCAD90
	public uint GetPeriodicProtectionConfigKey(uint gameMode, uint rank) { }

	// RVA: 0x4BCAF64 Offset: 0x4BCAF64 VA: 0x4BCAF64
	public void RequestPlayerRankInfo() { }

	// RVA: 0x4BCB01C Offset: 0x4BCB01C VA: 0x4BCB01C
	public void RequestRankingInfoById(ulong accoutid) { }

	// RVA: 0x4BCB308 Offset: 0x4BCB308 VA: 0x4BCB308
	public List<LeaderBoardInfo> GetRegionBoardScoreList() { }

	// RVA: 0x4BCB368 Offset: 0x4BCB368 VA: 0x4BCB368
	public void RequestLeaderBoardRegion() { }

	// RVA: 0x4BCB6FC Offset: 0x4BCB6FC VA: 0x4BCB6FC
	public void RequestLeaderBoardFriend() { }

	// RVA: 0x4BCBAE0 Offset: 0x4BCBAE0 VA: 0x4BCBAE0
	public uint GetPeriodicRank(ulong acountId) { }

	// RVA: 0x4BCBBBC Offset: 0x4BCBBBC VA: 0x4BCBBBC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4BCBF20 Offset: 0x4BCBF20 VA: 0x4BCBF20
	private void <ClaimRankingResetReward>b__61_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BCBFAC Offset: 0x4BCBFAC VA: 0x4BCBFAC
	private void <RequestInitPlayerRankingInfo>b__81_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BCC0CC Offset: 0x4BCC0CC VA: 0x4BCC0CC
	private void <RequestGetRankingsInfo>b__82_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BCC264 Offset: 0x4BCC264 VA: 0x4BCC264
	private void <RequestGetCurOrRecentPeriodicRankingConfig>b__83_0(HttpErrorCode errodCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BCC484 Offset: 0x4BCC484 VA: 0x4BCC484
	private bool <GetPeriodicUnlockRewardLevelData>b__87_0(LadderLevelData data) { }

	[CompilerGenerated]
	// RVA: 0x4BCC514 Offset: 0x4BCC514 VA: 0x4BCC514
	private void <RequestLeaderBoardRegion>b__94_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BCC860 Offset: 0x4BCC860 VA: 0x4BCC860
	private void <RequestLeaderBoardFriend>b__95_1(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BCCE28 Offset: 0x4BCCE28 VA: 0x4BCCE28
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x4BCCE30 Offset: 0x4BCCE30 VA: 0x4BCCE30
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26761
{

	// Fields
	public static readonly UIModelPeriodicLadderMatch.<>c <>9; // 0x0
	public static Comparison<BaseItemInfo> <>9__87_1; // 0x8
	public static Predicate<LeaderBoardInfo> <>9__94_1; // 0x10
	public static Comparison<FriendAccountInfo> <>9__95_2; // 0x18
	public static Comparison<LeaderBoardInfo> <>9__95_0; // 0x20

	// Methods

	// RVA: 0x4BCCE38 Offset: 0x4BCCE38 VA: 0x4BCCE38
	private static void .cctor() { }

	// RVA: 0x4BCCE9C Offset: 0x4BCCE9C VA: 0x4BCCE9C
	public void .ctor() { }

	// RVA: 0x4BCCEA4 Offset: 0x4BCCEA4 VA: 0x4BCCEA4
	internal int <GetPeriodicUnlockRewardLevelData>b__87_1(BaseItemInfo a, BaseItemInfo b) { }

	// RVA: 0x4BCCEE4 Offset: 0x4BCCEE4 VA: 0x4BCCEE4
	internal bool <RequestLeaderBoardRegion>b__94_1(LeaderBoardInfo x) { }

	// RVA: 0x4BCCF6C Offset: 0x4BCCF6C VA: 0x4BCCF6C
	internal int <RequestLeaderBoardFriend>b__95_2(FriendAccountInfo x, FriendAccountInfo y) { }

	// RVA: 0x4BCCF94 Offset: 0x4BCCF94 VA: 0x4BCCF94
	internal int <RequestLeaderBoardFriend>b__95_0(LeaderBoardInfo x, LeaderBoardInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass92_0 // TypeDefIndex: 26762
{

	// Fields
	public ulong accoutid; // 0x10
	public UIModelPeriodicLadderMatch <>4__this; // 0x18

	// Methods

	// RVA: 0x4BCB300 Offset: 0x4BCB300 VA: 0x4BCB300
	public void .ctor() { }

	// RVA: 0x4BCCFBC Offset: 0x4BCCFBC VA: 0x4BCCFBC
	internal void <RequestRankingInfoById>b__0(HttpErrorCode errodCode, object res) { }
}
