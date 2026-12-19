// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLeaderBoard : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 26354
{

	// Fields
	public const int PropID_GetSOLOLeaderBoard = 1;
	public const int PropID_GetDUOLeaderBoard = 2;
	public const int PropID_GetSQUADLeaderBoard = 4;
	public const int PropID_FriendLeaderBoard = 8;
	public const int PropID_GlobleLeaderBoard = 16;
	public const int PropID_GetRegionData = 32;
	public const int PropID_WinsLeaderBoard = 64;
	public const int PropID_KDLeaderBoard = 128;
	public const int PropID_KillsLeaderBoard = 256;
	public const int PropID_ClanAreaInfoUpdate = 512;
	public const int PropID_ScoreLeaderBoard = 1024;
	public const int PropID_GetEmptyData = 2048;
	public const int PropID_EPBadgeLeaderBoard = 4096;
	public const int PropID_GetWeekData = 8192;
	public const int PropID_GetTotalData = 16384;
	public const int PropID_GetHonor = 32768;
	public const int PropID_GuildWeekInfoUpdate = 65536;
	public const int PropID_TeamFFC = 131072;
	public const int PropID_TeamThirdParty = 262144;
	public const int PropID_CSWinsLeaderBoard = 524288;
	public const int PropID_CSKillsLeaderBoard = 1048576;
	public const int PropID_CSKDLeaderBoard = 2097152;
	public const int PropID_ClanWarLeaderBoard = 4194304;
	public const int PropID_WeaponPowerLeaderBoard = 8388608;
	public const int PropID_PVETimeLimit = 16777216;
	public const int PropID_PVEInfinite = 33554432;
	public const int PropID_CSLadderMatch = 67108864;
	public const int PropID_LeaderBoardV2 = 134217728;
	public const int LEADERBOARD_SIZE = 100;
	public const int TEAM_LEADERBOARD_SIZE = 3000;
	private List<FriendAccountInfo> m_LadderFriendList; // 0x20
	private List<FriendAccountInfo> m_FriendList; // 0x28
	private List<LeaderBoardInfo> m_BRFriendDailyList; // 0x30
	private HashSet<ulong> m_LadderFriendIDSet; // 0x38
	private HashSet<ulong> m_FriendIDSet; // 0x40
	private HashSet<int> m_ClosedLeaderBoardSet; // 0x48
	private Dictionary<int, List<LeaderBoardInfo>> m_DicLeaderBoardList; // 0x50
	private Dictionary<uint, List<LeaderBoardInfo>> m_DicLeaderBoardList_V2; // 0x58
	private Dictionary<int, LeaderBoardInfo> m_LocalPlayerInfos; // 0x60
	private Dictionary<uint, LeaderBoardInfo> m_LocalPlayerInfos_V2; // 0x68
	private Dictionary<uint, float> m_DicLeaderBoardCD; // 0x70
	private Dictionary<uint, float> m_DicLeaderBoardCD_V2; // 0x78
	private Dictionary<uint, uint> m_DicLeaderBoardSize; // 0x80
	private Dictionary<uint, uint> m_DicLeaderBoardSize_V2; // 0x88
	private HashSet<uint> m_RunningRequestPropIDCache; // 0x90
	private HashSet<uint> m_RunningRequestPropIDCache_V2; // 0x98
	public CSGetClanWeekLeaderboardInfoRes m_GuildWeekInfo; // 0xA0
	private float m_LastUpdateFriendLadderTime; // 0xA8
	private float m_LastUpdateFriendRankingTime; // 0xAC
	private ulong m_LadderFriendCacheDay; // 0xB0
	private bool m_GameFriendLadderDataHasCome; // 0xB8
	private bool m_FBFriendLadderDataHasCome; // 0xB9
	private bool m_GameFriendStatsDataHasCome; // 0xBA
	private bool m_FBFriendStatsDataHasCome; // 0xBB
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIModelClan m_ModelClan; // 0xD0
	private UIModelClanWarV2 m_ModelClanWar; // 0xD8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0xE0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xE8
	private Action m_PendingGuildWarGuildRequest; // 0xF0
	private UIModelHuntingGround m_ModelHuntingGround; // 0xF8
	private ELeaderboardDeleteAreaType m_ClanAreaDeleteType; // 0x100
	private bool m_IsAutoGetCountry; // 0x104
	private bool m_IsAutoGetProvince; // 0x105
	private bool m_IsAutoGetCity; // 0x106
	private Dictionary<uint, LocationAreaDes> m_DicClanCountryIDToCountryDesc; // 0x108
	private Dictionary<uint, List<LocationAreaDes>> m_DicClanCountryIDToProvinceDesc; // 0x110
	private Dictionary<uint, List<LocationAreaDes>> m_DicClanProvinceIDToCityDesc; // 0x118
	private Dictionary<uint, LocationAreaDes> m_DicAreaIDToDesc; // 0x120
	private uint m_NextAreaId; // 0x128
	private BaseLeaderBoardAreaData m_NextChosenArea; // 0x130
	private long m_NextChooseClanAreaTime; // 0x138
	private BaseLeaderBoardAreaData m_CurrentChosenArea; // 0x140
	private readonly List<ClanLeaderboardAreaListDesc> m_ListLocalPlayerClanLeaderBoardAreaDesc; // 0x148
	private readonly Dictionary<uint, ClanLeaderboardAreaListDesc> m_DicLocalPlayerClanAreaDescDelete; // 0x150
	private ClanLeaderboardSettingsDesc m_LocalPlayerSettingClanLeaderBoardDesc; // 0x158
	private Dictionary<string, Dictionary<uint, ClanAreaLeaderboardDesc>> m_DicRegionToDicClanLeaderboardDesc; // 0x160
	private ClanAreaLeaderboardDesc m_FirstClanLeaderBoardDesc; // 0x168
	private CSClanAreaLeaderboardDescRes m_ClanLeaderBoardDesc; // 0x170
	private CSGetClanAreaLeaderboardInfoRes m_NoClanAreaInfo; // 0x178
	private CSGetClanAreaLeaderboardInfoRes m_ClanAreaInfo; // 0x180
	private string m_ClanRegionOfDerivedData; // 0x188

	// Properties
	public bool IsAutoGetCountry { get; }
	public bool IsAutoGetProvince { get; }
	public bool IsAutoGetCity { get; }
	public Dictionary<uint, LocationAreaDes> DicAreaIDToDesc { get; }
	public uint NextAreaId { get; }
	public bool NeedSetClanLocationByPlayer { get; }
	public BaseLeaderBoardAreaData NextChosenArea { get; }
	public long NextChooseClanAreaTime { get; }
	public BaseLeaderBoardAreaData CurrentChosenArea { get; }
	public CSClanAreaLeaderboardDescRes ClanLeaderBoardDesc { get; }
	public CSGetClanAreaLeaderboardInfoRes ClanAreaInfo { get; }

	// Methods

	// RVA: 0x499EDFC Offset: 0x499EDFC VA: 0x499EDFC Slot: 4
	public override void Init() { }

	// RVA: 0x499F2A4 Offset: 0x499F2A4 VA: 0x499F2A4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x499F304 Offset: 0x499F304 VA: 0x499F304 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x499F390 Offset: 0x499F390 VA: 0x499F390 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x499F008 Offset: 0x499F008 VA: 0x499F008
	private void InitClosedLeaderBoard() { }

	// RVA: 0x499F568 Offset: 0x499F568 VA: 0x499F568
	public LeaderBoardInfo GetLocalPlayerInfo(int propID, uint boardID = 0) { }

	// RVA: 0x499F678 Offset: 0x499F678 VA: 0x499F678
	private void SetLocalPlayerInfo(int propID, LeaderBoardInfo info, uint boardId = 0) { }

	// RVA: 0x499F788 Offset: 0x499F788 VA: 0x499F788
	public List<LeaderBoardInfo> GetLeaderBoardList(int propID, uint boardID = 0) { }

	// RVA: 0x499F9E4 Offset: 0x499F9E4 VA: 0x499F9E4
	public List<LeaderBoardInfo> GetBRFriendDailyList() { }

	// RVA: 0x499FA44 Offset: 0x499FA44 VA: 0x499FA44
	public bool IsLeaderBoardClosed(int propID) { }

	// RVA: 0x499FB28 Offset: 0x499FB28 VA: 0x499FB28
	public void Deprecated_AddLeaderBoardDataByPropIDDeduplicate(int propID, LeaderBoardInfo data) { }

	// RVA: 0x499FE68 Offset: 0x499FE68 VA: 0x499FE68
	public void AddLeaderBoardDataByPropID(int propID, LeaderBoardInfo data) { }

	// RVA: 0x49A0038 Offset: 0x49A0038 VA: 0x49A0038
	public void AddV2LeaderBoardDataByBoardID(uint boardID, LeaderBoardInfo data) { }

	// RVA: 0x49A0208 Offset: 0x49A0208 VA: 0x49A0208
	public void AddLeaderBoardData(List<LeaderBoardInfo> list, LeaderBoardInfo data) { }

	// RVA: 0x49A0314 Offset: 0x49A0314 VA: 0x49A0314 Slot: 9
	public override void Logout(object[] data) { }

	[IDTag(0)]
	// RVA: 0x49A0828 Offset: 0x49A0828 VA: 0x49A0828
	public void ClearFriendRequestWhenFail() { }

	[IDTag(1)]
	// RVA: 0x49A0E30 Offset: 0x49A0E30 VA: 0x49A0E30
	private void ClearFriendRequestWhenFail(uint propID, bool isLadder, uint boardV2ID) { }

	// RVA: 0x49A0FA8 Offset: 0x49A0FA8 VA: 0x49A0FA8
	public void Deprecated_UpdateFriendBoard(List<FriendAccountInfo> friend_list, EAccountAdscription type, bool isLadder = false) { }

	// RVA: 0x49A2798 Offset: 0x49A2798 VA: 0x49A2798
	private void Deprecated_InitFriendLeaderBoardList(int propId) { }

	// RVA: 0x49A2504 Offset: 0x49A2504 VA: 0x49A2504
	public void Deprecated_SortFriendBoardWithPropID(int propID, List<LeaderBoardInfo> board_list) { }

	// RVA: 0x49A2A90 Offset: 0x49A2A90 VA: 0x49A2A90
	private void Deprecated_RefreshAllFriendRankingStats(bool isLadder, bool silence = false) { }

	// RVA: 0x49A2B84 Offset: 0x49A2B84 VA: 0x49A2B84
	private void Deprecated_RefreshGameFriendStats(bool isLadder, bool silence = false) { }

	// RVA: 0x49A2D54 Offset: 0x49A2D54 VA: 0x49A2D54
	public void Deprecated_RefreshPlatformFriendList(bool isLadder) { }

	// RVA: 0x49A3004 Offset: 0x49A3004 VA: 0x49A3004
	private void Deprecated_RequestFriendInfo(object req, bool isPlatform, bool isLadder, bool silence = false) { }

	// RVA: 0x49A3258 Offset: 0x49A3258 VA: 0x49A3258
	public void CacheUpdateSelfEPBadge() { }

	// RVA: 0x49A3480 Offset: 0x49A3480 VA: 0x49A3480
	private void CacheUpdateEPBadgeCount(int propID, ulong accountId, uint count) { }

	// RVA: 0x49A3730 Offset: 0x49A3730 VA: 0x49A3730
	public void SortFriendBoardWithPropID(uint propID, List<LeaderBoardInfo> board_list) { }

	// RVA: 0x49A3A1C Offset: 0x49A3A1C VA: 0x49A3A1C
	public void SortFriendBoardWithBoardV2ID(uint boardV2ID, List<LeaderBoardInfo> board_list) { }

	// RVA: 0x49A3C40 Offset: 0x49A3C40 VA: 0x49A3C40
	private int SortFriendBoardItemWithHCScore(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A3D04 Offset: 0x49A3D04 VA: 0x49A3D04
	private int SortFriendBoardItemWithHCWorth(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A3DB4 Offset: 0x49A3DB4 VA: 0x49A3DB4
	private int SortFriendBoardItemWithHCProfit(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A3E64 Offset: 0x49A3E64 VA: 0x49A3E64
	private int SortFriendBoardItemWithPrimeMonthly(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A3F14 Offset: 0x49A3F14 VA: 0x49A3F14
	private int SortFriendBoardItemWithPrimeYearly(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A3FC4 Offset: 0x49A3FC4 VA: 0x49A3FC4
	private int SortFriendBoardItemWithPrimeTotal(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4074 Offset: 0x49A4074 VA: 0x49A4074
	private int SortFriendBoardItemWithScore(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4130 Offset: 0x49A4130 VA: 0x49A4130
	private int SortFriendBoardItemWithWins(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A41F4 Offset: 0x49A41F4 VA: 0x49A41F4
	private int SortFriendBoardItemWithKills(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A42B8 Offset: 0x49A42B8 VA: 0x49A42B8
	private int SortFriendBoardItemWithBRKD(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A43A4 Offset: 0x49A43A4 VA: 0x49A43A4
	private int SortFriendBoardItemWithCSKD(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A2898 Offset: 0x49A2898 VA: 0x49A2898
	private void SortPVETimeLimitLeaderBoardList(List<LeaderBoardInfo> leaderBoardList) { }

	// RVA: 0x49A4490 Offset: 0x49A4490 VA: 0x49A4490
	private int SortFriendBoardItemWithPVEInfiniteData(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4590 Offset: 0x49A4590 VA: 0x49A4590
	private int SortFriendBoardItemWithPVEPassTime(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A46D4 Offset: 0x49A46D4 VA: 0x49A46D4
	private int SortFriendBoardItemWithPVEDamage(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4818 Offset: 0x49A4818 VA: 0x49A4818
	private int SortFriendBoardItemWithPVETotalScore(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A495C Offset: 0x49A495C VA: 0x49A495C
	private int SortFriendBoardItemWithPVEHighestScore(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4AA0 Offset: 0x49A4AA0 VA: 0x49A4AA0
	private int SortBoardItemWithEPBadges(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4B5C Offset: 0x49A4B5C VA: 0x49A4B5C
	private int SortBoardItemByScore(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4C38 Offset: 0x49A4C38 VA: 0x49A4C38
	private int SortBRFriendBoardItemWithDailyDelta(LeaderBoardInfo a, LeaderBoardInfo b) { }

	// RVA: 0x49A4CE0 Offset: 0x49A4CE0 VA: 0x49A4CE0
	private void RefreshBRFriendDailyList() { }

	// RVA: 0x49A4FF4 Offset: 0x49A4FF4 VA: 0x49A4FF4
	public void UpdateMyBRFriendDailyInfo(LadderRankInfo rankInfo) { }

	// RVA: 0x49A5194 Offset: 0x49A5194 VA: 0x49A5194
	public void RequestFriendLeaderBoard(uint propID, bool silence = false, uint boardV2ID = 0) { }

	// RVA: 0x49A7394 Offset: 0x49A7394 VA: 0x49A7394
	public void RequestLeaderBoard(uint propID, int mainType = 0, int subType = 0, ulong mainKey = 0, ulong subKey = 0, string region = "", uint httpOp = 0, bool force = false, uint pageIndex = 0, uint pageSize = 100, bool getSelf = true, bool forceRequestIfBoardEmpty = true, uint boardV2ID = 0) { }

	// RVA: 0x49A7E04 Offset: 0x49A7E04 VA: 0x49A7E04
	private void RequestGlobalLeaderBoard(uint propID, CSLeaderboardReq req) { }

	// RVA: 0x49A80AC Offset: 0x49A80AC VA: 0x49A80AC
	private void HandleAccountGlobalLeaderBoard(uint propID, CSLeaderboardReq req) { }

	// RVA: 0x49A82C0 Offset: 0x49A82C0 VA: 0x49A82C0
	private void HandleClanGlobalLeaderBoard(uint propID, CSLeaderboardReq req) { }

	// RVA: 0x49A7ECC Offset: 0x49A7ECC VA: 0x49A7ECC
	private void RequestRegionLeaderBoard(uint propID, CSLeaderboardReq req, LoadingType loadingType = 0, uint boardV2ID = 0) { }

	// RVA: 0x49A84C4 Offset: 0x49A84C4 VA: 0x49A84C4
	private void HandleAccountRegionLeaderBoard(uint propID, CSLeaderboardReq req, LoadingType loadingType = 0, uint boardV2ID = 0) { }

	// RVA: 0x49A86E8 Offset: 0x49A86E8 VA: 0x49A86E8
	private void HandleClanRegionLeaderBoard(uint propID, CSLeaderboardReq req) { }

	// RVA: 0x49A88EC Offset: 0x49A88EC VA: 0x49A88EC
	private void HandleChampionshipRegionLeaderBoard(uint propID, CSLeaderboardReq req) { }

	// RVA: 0x49A7FE8 Offset: 0x49A7FE8 VA: 0x49A7FE8
	private UIModelLeaderBoard.LeaderBoardProfileType GetLeaderBoardProfileType(int mainType) { }

	// RVA: 0x49A79CC Offset: 0x49A79CC VA: 0x49A79CC
	private bool IsInRequestCD(uint propID, uint boardV2ID = 0) { }

	// RVA: 0x49A8AF0 Offset: 0x49A8AF0 VA: 0x49A8AF0
	public void RequestClanWeekLeaderBoardInfo() { }

	// RVA: 0x49A5A74 Offset: 0x49A5A74 VA: 0x49A5A74
	private void UpdateFriendLeaderboard(uint propID, uint boardV2ID = 0) { }

	// RVA: 0x49A7240 Offset: 0x49A7240 VA: 0x49A7240
	private void RefreshAllFriendRankingStats(uint propID, bool isLadder, bool silence = false, uint boardV2ID = 0, ulong requestDay = 0) { }

	// RVA: 0x49A8CDC Offset: 0x49A8CDC VA: 0x49A8CDC
	private void ClearDirtyFriendData(bool isLadder) { }

	// RVA: 0x49A924C Offset: 0x49A924C VA: 0x49A924C
	private void RefreshGameFriendStats(uint propID, bool isLadder, bool silence = false, uint boardV2ID = 0, ulong requestDay = 0) { }

	// RVA: 0x49A944C Offset: 0x49A944C VA: 0x49A944C
	public void RefreshPlatformFriendList(uint propID, bool isLadder, bool silence = false, uint boardV2ID = 0, ulong requestDay = 0) { }

	// RVA: 0x49A9738 Offset: 0x49A9738 VA: 0x49A9738
	private void RequestFriendInfo(uint propID, object req, bool isPlatform, bool isLadder, bool silence = false, uint boardV2ID = 0, ulong requestDay = 0) { }

	// RVA: 0x49A9A20 Offset: 0x49A9A20 VA: 0x49A9A20
	public void UpdateMyLadderInfo(LadderRankInfo rankInfo) { }

	// RVA: 0x49A9CD4 Offset: 0x49A9CD4 VA: 0x49A9CD4
	public string GetClanRegionData() { }

	// RVA: 0x49A9E68 Offset: 0x49A9E68 VA: 0x49A9E68
	public bool IsClanRegionReady() { }

	// RVA: 0x49A9ED0 Offset: 0x49A9ED0 VA: 0x49A9ED0
	private void AbortV2Request(uint boardV2ID) { }

	// RVA: 0x499F45C Offset: 0x499F45C VA: 0x499F45C
	private void OnClanInfoUpdated() { }

	// RVA: 0x49AA2B0 Offset: 0x49AA2B0 VA: 0x49AA2B0
	public bool RefreshClanLeaderBoardData(bool force = false) { }

	// RVA: 0x49AA4DC Offset: 0x49AA4DC VA: 0x49AA4DC
	private bool IsClanLeaderBoardAreaOutOfDate() { }

	// RVA: 0x49AA0B8 Offset: 0x49AA0B8 VA: 0x49AA0B8
	private void ClearClanLeaderBoardCD() { }

	// RVA: 0x49AAD08 Offset: 0x49AAD08 VA: 0x49AAD08
	public uint GetLeaderBoardSize(uint propID, uint boardID = 0) { }

	// RVA: 0x49A7BB8 Offset: 0x49A7BB8 VA: 0x49A7BB8
	private void RequestV2LeaderBoard(uint boardV2ID, CSLeaderboardReq req, uint propID) { }

	// RVA: 0x49AB578 Offset: 0x49AB578 VA: 0x49AB578
	private void HandleLeaderBoard_GuildActiveGlobalV2(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49AB358 Offset: 0x49AB358 VA: 0x49AB358
	private void HandleLeaderBoard_GuildActive(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49AAE00 Offset: 0x49AAE00 VA: 0x49AAE00
	private void HandleLeaderBoard_GuildWarIndividual(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49AB0C4 Offset: 0x49AB0C4 VA: 0x49AB0C4
	private void HandleLeaderBoard_GuildWarGuild(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49AB2DC Offset: 0x49AB2DC VA: 0x49AB2DC
	private void HandleLeaderBoard_GuildWarChampionship(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49ABD4C Offset: 0x49ABD4C VA: 0x49ABD4C
	public void OnGuildWarScoreUpdate(uint season) { }

	// RVA: 0x49AC888 Offset: 0x49AC888 VA: 0x49AC888
	public void UpdateGuildWarChampionshipScore(bool notifyWhenChange) { }

	// RVA: 0x49ABF58 Offset: 0x49ABF58 VA: 0x49ABF58
	private void UpdateGuildWarGuildList(uint notifyID, List<LeaderBoardInfo> list, bool notifyWhenChange) { }

	// RVA: 0x49AB794 Offset: 0x49AB794 VA: 0x49AB794
	private void RequestOthersGuildWarGuild(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49ABA70 Offset: 0x49ABA70 VA: 0x49ABA70
	private void RequestGuildWarChampionship(LeaderBoardIDV2 boardID, CSLeaderboardReq req) { }

	// RVA: 0x49ACDF4 Offset: 0x49ACDF4 VA: 0x49ACDF4
	public bool get_IsAutoGetCountry() { }

	// RVA: 0x49ACE54 Offset: 0x49ACE54 VA: 0x49ACE54
	public bool get_IsAutoGetProvince() { }

	// RVA: 0x49ACEB4 Offset: 0x49ACEB4 VA: 0x49ACEB4
	public bool get_IsAutoGetCity() { }

	// RVA: 0x49ACF14 Offset: 0x49ACF14 VA: 0x49ACF14
	public Dictionary<uint, LocationAreaDes> get_DicAreaIDToDesc() { }

	// RVA: 0x49ACF74 Offset: 0x49ACF74 VA: 0x49ACF74
	public uint get_NextAreaId() { }

	// RVA: 0x49ACFD4 Offset: 0x49ACFD4 VA: 0x49ACFD4
	public bool get_NeedSetClanLocationByPlayer() { }

	// RVA: 0x49AD03C Offset: 0x49AD03C VA: 0x49AD03C
	public BaseLeaderBoardAreaData get_NextChosenArea() { }

	// RVA: 0x49AD09C Offset: 0x49AD09C VA: 0x49AD09C
	public long get_NextChooseClanAreaTime() { }

	// RVA: 0x49AD0FC Offset: 0x49AD0FC VA: 0x49AD0FC
	public BaseLeaderBoardAreaData get_CurrentChosenArea() { }

	// RVA: 0x49AD15C Offset: 0x49AD15C VA: 0x49AD15C
	public CSClanAreaLeaderboardDescRes get_ClanLeaderBoardDesc() { }

	// RVA: 0x49AD1B4 Offset: 0x49AD1B4 VA: 0x49AD1B4
	public CSGetClanAreaLeaderboardInfoRes get_ClanAreaInfo() { }

	// RVA: 0x49ADA64 Offset: 0x49ADA64 VA: 0x49ADA64
	public Dictionary<string, Dictionary<uint, ClanAreaLeaderboardDesc>> GetDicRegionToDicClanLeaderboardDesc() { }

	// RVA: 0x49ADABC Offset: 0x49ADABC VA: 0x49ADABC
	public ClanAreaLeaderboardDesc GetLocalPlayerFirstClanLeaderBoard() { }

	// RVA: 0x49AA408 Offset: 0x49AA408 VA: 0x49AA408
	public bool IsClanLeaderBoardAreaDescReady() { }

	// RVA: 0x49ADB14 Offset: 0x49ADB14 VA: 0x49ADB14
	private void SetChooseAreaTimeByArea(CSGetClanAreaLeaderboardInfoRes areaInfo) { }

	// RVA: 0x49ADB7C Offset: 0x49ADB7C VA: 0x49ADB7C
	public bool IsAutoLocateOpen() { }

	// RVA: 0x49ADBE0 Offset: 0x49ADBE0 VA: 0x49ADBE0
	private void ProcessClanAreaDic() { }

	// RVA: 0x49AE254 Offset: 0x49AE254 VA: 0x49AE254
	public string GetClanAreaNameDescByAreaId(uint areaId) { }

	// RVA: 0x49AE648 Offset: 0x49AE648 VA: 0x49AE648
	public uint GetNoRegionAreaId() { }

	// RVA: 0x49AA9C0 Offset: 0x49AA9C0 VA: 0x49AA9C0
	public void RequesetClanLeaderBoardAreaDesc(bool force = false, HttpManager.EHttpChannel channel = 0, Action onSuccess) { }

	// RVA: 0x49A07C8 Offset: 0x49A07C8 VA: 0x49A07C8
	private void InvalidateClanRegionDerivedData() { }

	// RVA: 0x49A9F98 Offset: 0x49A9F98 VA: 0x49A9F98
	public void EnsureClanRegionDerivedData() { }

	// RVA: 0x49AE6D0 Offset: 0x49AE6D0 VA: 0x49AE6D0
	private void ProcessLocalPlayerClanLeaderBoardDataByRegion() { }

	// RVA: 0x49AED38 Offset: 0x49AED38 VA: 0x49AED38
	public ClanLeaderboardAreaListDesc GetDeleteClanLeaderboardAreaListDesc(uint areaID) { }

	// RVA: 0x49AEDF4 Offset: 0x49AEDF4 VA: 0x49AEDF4
	private void ProcessClanLeaderBoardDesc() { }

	// RVA: 0x49AF1D4 Offset: 0x49AF1D4 VA: 0x49AF1D4
	public bool IsClanActiveLeaderBoardOpen() { }

	// RVA: 0x49AD314 Offset: 0x49AD314 VA: 0x49AD314
	private void TryBuildNoClanPlayerAreaInfoRes() { }

	// RVA: 0x49AF780 Offset: 0x49AF780 VA: 0x49AF780
	public void ResetLeaderBoardClanInfo() { }

	// RVA: 0x49AF8D0 Offset: 0x49AF8D0 VA: 0x49AF8D0
	private void RemoveClanActiveLeaderBoardInfoInV2Dic() { }

	// RVA: 0x49AFB08 Offset: 0x49AFB08 VA: 0x49AFB08
	private void RemoveClanWarLeaderBoardInfoInV2Dic() { }

	// RVA: 0x49AFE54 Offset: 0x49AFE54 VA: 0x49AFE54
	public List<LocationAreaDes> GetClanCountryAreaDescList() { }

	// RVA: 0x49AFF00 Offset: 0x49AFF00 VA: 0x49AFF00
	public List<LocationAreaDes> GetClanProvinceAreaDescListByCountryID(uint countryID) { }

	// RVA: 0x49AFFE8 Offset: 0x49AFFE8 VA: 0x49AFFE8
	public List<LocationAreaDes> GetClanCityAreaListByProvinceID(uint provinceID) { }

	// RVA: 0x49B00D0 Offset: 0x49B00D0 VA: 0x49B00D0
	public bool HasClanProvinceAreaDescByCountryID(uint countryID) { }

	// RVA: 0x49B017C Offset: 0x49B017C VA: 0x49B017C
	public bool HasClanCityAreaDescByProvinceID(uint provinceID) { }

	// RVA: 0x49B0228 Offset: 0x49B0228 VA: 0x49B0228
	public void RequestChangeClanLeaderBoardArea(uint areaID) { }

	// RVA: 0x49B04B4 Offset: 0x49B04B4 VA: 0x49B04B4
	public ulong GetLocalClanLeaderBoardIdByType(ELeaderboard.LeaderboardMainType leaderBoardType, uint leaderBoardRegionType) { }

	// RVA: 0x49B09BC Offset: 0x49B09BC VA: 0x49B09BC
	private ClanLeaderBoardRegionType GetLocalClanLeaderBoardRegionTypeByID(ulong id) { }

	// RVA: 0x49B0858 Offset: 0x49B0858 VA: 0x49B0858
	private bool CheckGetLocalClanLeaderBoardIsDelete(ulong id) { }

	// RVA: 0x49B0B14 Offset: 0x49B0B14 VA: 0x49B0B14
	public uint GetClanLeaderBoardSizeByBoardID(ulong subkey, string lockRegion) { }

	// RVA: 0x49B0C88 Offset: 0x49B0C88 VA: 0x49B0C88
	private void SetLeaderBoarListByArea(CSClanLeaderboardAreaChooseRes info) { }

	// RVA: 0x49AA644 Offset: 0x49AA644 VA: 0x49AA644
	public void RequestClanAreaInfo(bool force = false, bool needSetModelClanWarFlag = false, HttpManager.EHttpChannel channel = 0, Action onSuccess) { }

	// RVA: 0x49B0D0C Offset: 0x49B0D0C VA: 0x49B0D0C
	public void OnRespondClanAreaInfo(CSGetClanAreaLeaderboardInfoRes info) { }

	// RVA: 0x49AEAFC Offset: 0x49AEAFC VA: 0x49AEAFC
	private void RefreshClanAreaDerivedInfo() { }

	// RVA: 0x49B0FB4 Offset: 0x49B0FB4 VA: 0x49B0FB4
	private void SetDeleteAreaType(CSGetClanAreaLeaderboardInfoRes infos) { }

	// RVA: 0x49B11B4 Offset: 0x49B11B4 VA: 0x49B11B4
	private bool HasDeleteAreaInLeaderboardInfo(List<ClanAreaLeaderboardInfo> clanAreaLeaderboards) { }

	// RVA: 0x49B149C Offset: 0x49B149C VA: 0x49B149C
	private ClanAreaLeaderboardDesc GetClanAreaLeaderboardDesc(ulong subKey) { }

	// RVA: 0x49AACA4 Offset: 0x49AACA4 VA: 0x49AACA4
	public bool IsClanCurAreaDelete() { }

	// RVA: 0x49B105C Offset: 0x49B105C VA: 0x49B105C
	private void SetCountryProvinceName() { }

	// RVA: 0x49B1974 Offset: 0x49B1974 VA: 0x49B1974
	private void SetNextAreaData() { }

	// RVA: 0x49B15F4 Offset: 0x49B15F4 VA: 0x49B15F4
	private void ProcessNextAreaDataByAuto() { }

	// RVA: 0x49AF2A8 Offset: 0x49AF2A8 VA: 0x49AF2A8
	public bool GetAutoLocationInfo(string city, string subdivision) { }

	// RVA: 0x49B1AC4 Offset: 0x49B1AC4 VA: 0x49B1AC4
	private void SetNextAreaDataByDesc(ClanLeaderboardAreaListDesc areaDesc) { }

	// RVA: 0x49B0744 Offset: 0x49B0744 VA: 0x49B0744
	public bool IsClanLeaderBoardAreaGet() { }

	// RVA: 0x49B16D0 Offset: 0x49B16D0 VA: 0x49B16D0
	private void ProcessCurAreaDataByInfo() { }

	// RVA: 0x49B1F30 Offset: 0x49B1F30 VA: 0x49B1F30
	public bool SetCurClanAreaDataByLeaderBoardAreaId(ulong subkey, BaseLeaderBoardAreaData areaData) { }

	// RVA: 0x49B21BC Offset: 0x49B21BC VA: 0x49B21BC
	public void RequestClanMembers(LeaderBoardIDV2 boardV2) { }

	// RVA: 0x49B240C Offset: 0x49B240C VA: 0x49B240C
	public uint RequestClanWarLeaderBoard(bool force, ELeaderBoardTitleRegionType type, uint season, uint round) { }

	// RVA: 0x49B25D4 Offset: 0x49B25D4 VA: 0x49B25D4
	public uint RequestClanWarChampionshipLeaderBoard(bool force, uint season) { }

	// RVA: 0x49B2760 Offset: 0x49B2760 VA: 0x49B2760
	public bool CheckCanGetRealRankScore(bool isBR) { }

	// RVA: 0x49B28F8 Offset: 0x49B28F8 VA: 0x49B28F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x49B2F08 Offset: 0x49B2F08 VA: 0x49B2F08
	private void <RequestClanWeekLeaderBoardInfo>b__125_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49B3020 Offset: 0x49B3020 VA: 0x49B3020
	private void <RequestChangeClanLeaderBoardArea>b__218_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x49B3394 Offset: 0x49B3394 VA: 0x49B3394
	private bool <SetNextAreaData>b__232_0(ClanLeaderboardAreaListDesc x) { }

	// RVA: 0x49B33B8 Offset: 0x49B33B8 VA: 0x49B33B8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x49B33C0 Offset: 0x49B33C0 VA: 0x49B33C0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LeaderBoardProfileType // TypeDefIndex: 26330
{

	// Fields
	public int value__; // 0x0
	public const UIModelLeaderBoard.LeaderBoardProfileType None = 0;
	public const UIModelLeaderBoard.LeaderBoardProfileType Account = 1;
	public const UIModelLeaderBoard.LeaderBoardProfileType Clan = 2;
	public const UIModelLeaderBoard.LeaderBoardProfileType Championship = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26331
{

	// Fields
	public static readonly UIModelLeaderBoard.<>c <>9; // 0x0
	public static Predicate<FriendAccountInfo> <>9__112_0; // 0x8

	// Methods

	// RVA: 0x49CD248 Offset: 0x49CD248 VA: 0x49CD248
	private static void .cctor() { }

	// RVA: 0x49CD2AC Offset: 0x49CD2AC VA: 0x49CD2AC
	public void .ctor() { }

	// RVA: 0x49CD2B4 Offset: 0x49CD2B4 VA: 0x49CD2B4
	internal bool <UpdateMyBRFriendDailyInfo>b__112_0(FriendAccountInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 26332
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public uint propID; // 0x18
	public CSLeaderboardReq req; // 0x20

	// Methods

	// RVA: 0x49CD33C Offset: 0x49CD33C VA: 0x49CD33C
	public void .ctor() { }

	// RVA: 0x49CD344 Offset: 0x49CD344 VA: 0x49CD344
	internal void <HandleAccountGlobalLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_1 // TypeDefIndex: 26333
{

	// Fields
	public AccountLeaderboardItem localPlayerInfo; // 0x10
	public UIModelLeaderBoard.<>c__DisplayClass116_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x49CD7D0 Offset: 0x49CD7D0 VA: 0x49CD7D0
	public void .ctor() { }

	// RVA: 0x49CD874 Offset: 0x49CD874 VA: 0x49CD874
	internal void <HandleAccountGlobalLeaderBoard>b__1(HttpErrorCode errorCode1, object res1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass117_0 // TypeDefIndex: 26334
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public uint propID; // 0x18
	public Action<HttpErrorCode, object> <>9__1; // 0x20

	// Methods

	// RVA: 0x49CD9FC Offset: 0x49CD9FC VA: 0x49CD9FC
	public void .ctor() { }

	// RVA: 0x49CDA04 Offset: 0x49CDA04 VA: 0x49CDA04
	internal void <HandleClanGlobalLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49CE070 Offset: 0x49CE070 VA: 0x49CE070
	internal void <HandleClanGlobalLeaderBoard>b__1(HttpErrorCode errorCode1, object res1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 26335
{

	// Fields
	public uint propID; // 0x10
	public UIModelLeaderBoard <>4__this; // 0x18
	public uint boardV2ID; // 0x20

	// Methods

	// RVA: 0x49CE274 Offset: 0x49CE274 VA: 0x49CE274
	public void .ctor() { }

	// RVA: 0x49CE27C Offset: 0x49CE27C VA: 0x49CE27C
	internal void <HandleAccountRegionLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 26336
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public uint propID; // 0x18

	// Methods

	// RVA: 0x49CE71C Offset: 0x49CE71C VA: 0x49CE71C
	public void .ctor() { }

	// RVA: 0x49CE724 Offset: 0x49CE724 VA: 0x49CE724
	internal void <HandleClanRegionLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 26337
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public uint propID; // 0x18

	// Methods

	// RVA: 0x49CE9D0 Offset: 0x49CE9D0 VA: 0x49CE9D0
	public void .ctor() { }

	// RVA: 0x49CE9D8 Offset: 0x49CE9D8 VA: 0x49CE9D8
	internal void <HandleChampionshipRegionLeaderBoard>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass131_0 // TypeDefIndex: 26338
{

	// Fields
	public bool isLadder; // 0x10
	public bool isPlatform; // 0x11
	public UIModelLeaderBoard <>4__this; // 0x18
	public ulong requestDay; // 0x20
	public uint propID; // 0x28
	public uint boardV2ID; // 0x2C
	public bool silence; // 0x30

	// Methods

	// RVA: 0x49CED20 Offset: 0x49CED20 VA: 0x49CED20
	public void .ctor() { }

	// RVA: 0x49CED28 Offset: 0x49CED28 VA: 0x49CED28
	internal void <RequestFriendInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 26339
{

	// Fields
	public ulong myAccountID; // 0x10

	// Methods

	// RVA: 0x49CF538 Offset: 0x49CF538 VA: 0x49CF538
	public void .ctor() { }

	// RVA: 0x49CF540 Offset: 0x49CF540 VA: 0x49CF540
	internal bool <UpdateMyLadderInfo>b__0(LeaderBoardInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 26340
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public LeaderBoardIDV2 boardID; // 0x18
	public Action<HttpErrorCode, object> <>9__1; // 0x20

	// Methods

	// RVA: 0x49CF564 Offset: 0x49CF564 VA: 0x49CF564
	public void .ctor() { }

	// RVA: 0x49CF56C Offset: 0x49CF56C VA: 0x49CF56C
	internal void <HandleLeaderBoard_GuildActiveGlobalV2>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49CFC60 Offset: 0x49CFC60 VA: 0x49CFC60
	internal void <HandleLeaderBoard_GuildActiveGlobalV2>b__1(HttpErrorCode errorCode1, object res1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass143_0 // TypeDefIndex: 26341
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public LeaderBoardIDV2 boardID; // 0x18
	public Action<HttpErrorCode, object> <>9__1; // 0x20

	// Methods

	// RVA: 0x49CFE48 Offset: 0x49CFE48 VA: 0x49CFE48
	public void .ctor() { }

	// RVA: 0x49CFE50 Offset: 0x49CFE50 VA: 0x49CFE50
	internal void <HandleLeaderBoard_GuildActive>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49D0544 Offset: 0x49D0544 VA: 0x49D0544
	internal void <HandleLeaderBoard_GuildActive>b__1(HttpErrorCode errorCode1, object res1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass144_0 // TypeDefIndex: 26342
{

	// Fields
	public LeaderBoardIDV2 boardID; // 0x10
	public UIModelLeaderBoard <>4__this; // 0x18
	public UIModelUser modelUser; // 0x20

	// Methods

	// RVA: 0x49D072C Offset: 0x49D072C VA: 0x49D072C
	public void .ctor() { }

	// RVA: 0x49D0734 Offset: 0x49D0734 VA: 0x49D0734
	internal void <HandleLeaderBoard_GuildWarIndividual>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass145_0 // TypeDefIndex: 26343
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public LeaderBoardIDV2 boardID; // 0x18
	public CSLeaderboardReq req; // 0x20

	// Methods

	// RVA: 0x49D1080 Offset: 0x49D1080 VA: 0x49D1080
	public void .ctor() { }

	// RVA: 0x49D1088 Offset: 0x49D1088 VA: 0x49D1088
	internal void <HandleLeaderBoard_GuildWarGuild>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 26344
{

	// Fields
	public UIModelUser modelUser; // 0x10

	// Methods

	// RVA: 0x49D10AC Offset: 0x49D10AC VA: 0x49D10AC
	public void .ctor() { }

	// RVA: 0x49D10B4 Offset: 0x49D10B4 VA: 0x49D10B4
	internal bool <UpdateGuildWarChampionshipScore>b__0(LeaderBoardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass149_0 // TypeDefIndex: 26345
{

	// Fields
	public UIModelUser modelUser; // 0x10

	// Methods

	// RVA: 0x49D10E4 Offset: 0x49D10E4 VA: 0x49D10E4
	public void .ctor() { }

	// RVA: 0x49D10EC Offset: 0x49D10EC VA: 0x49D10EC
	internal bool <UpdateGuildWarGuildList>b__0(LeaderBoardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass150_0 // TypeDefIndex: 26346
{

	// Fields
	public LeaderBoardIDV2 boardID; // 0x10
	public UIModelLeaderBoard <>4__this; // 0x18

	// Methods

	// RVA: 0x49D111C Offset: 0x49D111C VA: 0x49D111C
	public void .ctor() { }

	// RVA: 0x49D1124 Offset: 0x49D1124 VA: 0x49D1124
	internal void <RequestOthersGuildWarGuild>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass151_0 // TypeDefIndex: 26347
{

	// Fields
	public LeaderBoardIDV2 boardID; // 0x10
	public UIModelLeaderBoard <>4__this; // 0x18

	// Methods

	// RVA: 0x49D16BC Offset: 0x49D16BC VA: 0x49D16BC
	public void .ctor() { }

	// RVA: 0x49D16C4 Offset: 0x49D16C4 VA: 0x49D16C4
	internal void <RequestGuildWarChampionship>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass201_0 // TypeDefIndex: 26348
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18
	public Action onSuccess; // 0x20

	// Methods

	// RVA: 0x49D1D38 Offset: 0x49D1D38 VA: 0x49D1D38
	public void .ctor() { }

	// RVA: 0x49D1D40 Offset: 0x49D1D40 VA: 0x49D1D40
	internal void <RequesetClanLeaderBoardAreaDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass219_0 // TypeDefIndex: 26349
{

	// Fields
	public ELeaderboard.LeaderboardMainType leaderBoardType; // 0x10

	// Methods

	// RVA: 0x49D1F78 Offset: 0x49D1F78 VA: 0x49D1F78
	public void .ctor() { }

	// RVA: 0x49D1F80 Offset: 0x49D1F80 VA: 0x49D1F80
	internal bool <GetLocalClanLeaderBoardIdByType>b__0(ClanAreaLeaderboardInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass224_0 // TypeDefIndex: 26350
{

	// Fields
	public UIModelLeaderBoard <>4__this; // 0x10
	public string cmd; // 0x18
	public bool needSetModelClanWarFlag; // 0x20
	public Action onSuccess; // 0x28

	// Methods

	// RVA: 0x49D1FA4 Offset: 0x49D1FA4 VA: 0x49D1FA4
	public void .ctor() { }

	// RVA: 0x49D1FAC Offset: 0x49D1FAC VA: 0x49D1FAC
	internal void <RequestClanAreaInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass234_0 // TypeDefIndex: 26351
{

	// Fields
	public string areaCode; // 0x10
	public Predicate<string> <>9__0; // 0x18

	// Methods

	// RVA: 0x49D20C0 Offset: 0x49D20C0 VA: 0x49D20C0
	public void .ctor() { }

	// RVA: 0x49D20C8 Offset: 0x49D20C8 VA: 0x49D20C8
	internal bool <GetAutoLocationInfo>b__0(string x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 26352
{

	// Fields
	public bool isPlatform; // 0x10
	public UIModelLeaderBoard <>4__this; // 0x18
	public bool isLadder; // 0x20

	// Methods

	// RVA: 0x49D20E8 Offset: 0x49D20E8 VA: 0x49D20E8
	public void .ctor() { }

	// RVA: 0x49D20F0 Offset: 0x49D20F0 VA: 0x49D20F0
	internal void <Deprecated_RequestFriendInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 26353
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x49D25C8 Offset: 0x49D25C8 VA: 0x49D25C8
	public void .ctor() { }

	// RVA: 0x49D25D0 Offset: 0x49D25D0 VA: 0x49D25D0
	internal bool <CacheUpdateEPBadgeCount>b__0(LeaderBoardInfo e) { }
}
