// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelFriends : UIBaseModel // TypeDefIndex: 25987
{

	// Fields
	public const string NEW_VERSION_AFTER_OB20 = "NEW_ACCOUNT_AFTER_OB20";
	private const string NewFriendTeamUpInviteDontShowTodayKey = "NewFriendTeamUpInviteDontShowToday";
	private InviteAbtestDesc m_InviteAbTestDesc; // 0x20
	private NearbyFriendAddLog m_NearbyLog; // 0x28
	private int m_CurRecentPlayersMatchTimes; // 0x30
	private uint UnActiveFriendThresholdDays; // 0x34
	private uint m_GameFriendCountLimit; // 0x38
	private uint m_GameFriendVipCountLimit; // 0x3C
	private uint m_PrimeFrientCountAdditional; // 0x40
	private const int DEFAULT_FRIEND_DAILY_LEADERBOARD_SIZE = 10;
	private int m_FriendDailyLeaderboardSize; // 0x44
	private readonly HashSet<string> m_BuddyCrossRegions; // 0x48
	private readonly HashSet<string> m_FriendCrossRegions; // 0x50
	private List<FriendAccountInfo> m_FriendAccountInfoList; // 0x58
	private List<FriendAccountInfo> m_GameFriendAccountInfoList; // 0x60
	private List<FriendAccountInfo> m_PlatformFriendAccountInfoList; // 0x68
	private List<FriendAccountInfo> m_FriendRequestAccountInfoList; // 0x70
	private Dictionary<ulong, FriendRequestExtraInfo> m_DicFriendRequestExtraInfo; // 0x78
	private List<ulong> m_AcceptedNewFriendList; // 0x80
	private List<FriendAccountInfo> m_blackListAccountInfo; // 0x88
	private List<FriendAccountInfo> m_OnlineFriendAccountInfoList; // 0x90
	private List<FriendAccountInfo> m_SearchAccountResultList; // 0x98
	private List<ulong> m_RequestedAndBlockedList; // 0xA0
	private List<FriendAccountInfo> m_FollowAccountInfoList; // 0xA8
	private List<ulong> m_FavorAccountIDs; // 0xB0
	private List<CSRecommendFriendsToFreshPlayerRes.Player> m_NewBeeRecFriendList; // 0xB8
	private ulong m_NewBeeRecFriendListRequestTime; // 0xC0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xC8
	private const ulong NewBeeRecFriendListExpireTime = 900;
	private ulong m_NewBeeRecBtnCooldownStartTime; // 0xD0
	private List<FriendAccountInfo> m_UnActiveFriendsList; // 0xD8
	private HashSet<ulong> m_InGameNewFriendList; // 0xE0
	private HashSet<ulong> m_GameFriendExcludePlatform; // 0xE8
	private HashSet<ulong> m_InGameIgnoreAdder; // 0xF0
	private List<ulong> m_InGameFriendAdderList; // 0xF8
	private List<ulong> m_ReadFriendRequestList; // 0x100
	private List<FriendAccountInfo> m_RecommendedFriendRecentTeammates; // 0x108
	private List<FriendAccountInfo> m_RecommendedFriendClanMember; // 0x110
	private List<FriendAccountInfo> m_RecommendedFriendCommon; // 0x118
	private List<FriendAccountInfo> m_RecommendedFriendNoTag; // 0x120
	private Dictionary<ulong, uint> m_DicRecommendCommonFriendNum; // 0x128
	private ERecommendSource m_FriendRecommendSource; // 0x130
	private List<UIModelFriends.NearbyPlayerInfo> m_NearbyPlayerInfoList; // 0x138
	private float m_LastNearbyPlayerRefreshTime; // 0x140
	private const int NEARBY_DISPLAY_COUNT = 5;
	private List<UIModelFriends.NearbyPlayerInfo> m_CurrentDisplayList; // 0x148
	private UIModelFriends.NearbyDisplayDataRequest m_DisplayDataRequest; // 0x150
	private Dictionary<ulong, float> dicFriendInviteTime; // 0x158
	private Dictionary<ulong, float> m_IntimacyOfflineGroupInviteTime; // 0x160
	private EventPushParamDesc m_EventPushParamDesc; // 0x168
	private Dictionary<ulong, float> dicFriendUgcShareTime; // 0x170
	private Dictionary<ulong, float> dicFriendHudShareTime; // 0x178
	private Dictionary<ulong, float> m_DictAccountIdToSquadTreasureShareTime; // 0x180
	private Dictionary<ulong, float> dicFriendUGCInviteTime; // 0x188
	private Dictionary<ulong, float> dicFriendUGCJoinTime; // 0x190
	public Dictionary<ulong, string> m_FriendAliasDict; // 0x198
	private bool m_HasRequestClanMemberList; // 0x1A0
	private const int recommendedFriendAmount = 10;
	private const int recommendedFriendWithTagAmount = 5;
	private bool NeedRequestedRecommendedFriendInitData; // 0x1A1
	public const uint MAXFAVORFRIENDSCNT = 20;
	public const uint PropID_FriendListUpdate = 2;
	public const uint PropID_FriendRequestListUpdate = 4;
	public const uint PropID_SearchResultListUpdate = 8;
	public const uint PropID_BlackListUpdate = 16;
	public const uint PropID_RecentPlayers = 32;
	public const uint PropID_SearchByConditionUpdate = 64;
	public const uint PropID_FriendListUpdatePresence = 128;
	public const uint PropID_AddFriendCachedUpdate = 256;
	public const uint PropID_FriendAliasUpdate = 512;
	public const uint PropID_FriendAliasSuccess = 1024;
	public const uint PropID_RecommandPlayerAll = 4096;
	public const uint PropID_RecommandPlayerSingle = 8192;
	public const uint PropID_BatchGetAccountPlayerInfo = 16384;
	public const uint PorpID_FriendsReachLimit = 32768;
	public const uint PropID_NearbyPlayerListUpdate = 65536;
	public const uint PropID_NearbyPlayerDisplayUpdate = 131072;
	public const uint PropID_NewBeeRecFriendListUpdate = 262144;
	[CompilerGenerated]
	private uint <UGCFriendVersion>k__BackingField; // 0x1A4
	[CompilerGenerated]
	private uint <UGCFriendSession>k__BackingField; // 0x1A8
	[CompilerGenerated]
	private ulong <UGCFriendIntimacyVersion>k__BackingField; // 0x1B0
	private uint m_UGCFriendMutation; // 0x1B8
	private bool m_UGCGameFriendsReady; // 0x1BC
	private bool m_UGCPlatformFriendsReady; // 0x1BD
	private readonly HashSet<ulong> m_UGCRemovedFriends; // 0x1C0
	private const uint FriendRequestFlag_ID = 2;
	private const uint FriendRequestFlag_Info = 4;
	private const uint FriendRequestFlag_Presence = 8;
	private const uint FriendRequestFlag_Stats = 16;
	public const uint FriendAddTag_Team = 2;
	public const uint FriendAddTag_Clan = 4;
	public const uint FriendAddTag_Friend = 8;
	private const string RECOMMENDFRIENDMATCHCOUNT = "RECOMMENDFRIENDMATCHCOUNT_";
	private int m_MatchCount; // 0x1C8
	private List<ulong> m_LastTeamMember; // 0x1D0
	private bool m_EnterGame; // 0x1D8
	private bool m_WhisperFriendCrossRegionEnabled; // 0x1D9
	private uint m_SearchPropID; // 0x1DC
	private int m_blackListCount; // 0x1E0
	private Dictionary<ulong, AccountInfoBasicCache> m_AccountInfoCache; // 0x1E8
	public readonly Dictionary<int, List<ulong>> m_RecentPlayerIDDict; // 0x1F0
	private readonly Dictionary<int, string> m_RecommandReasonDict; // 0x1F8
	private Dictionary<ulong, uint> m_RecommandPlayerReasonDict; // 0x200
	private List<RecentPlayerInfo> m_RecentPlayerInfoList; // 0x208
	private List<FriendAccountInfo> m_RecommandPlayerInfoList; // 0x210
	private List<FriendAccountInfo> m_TempRecentAccountInfoList; // 0x218
	private readonly List<ulong> m_TempRecentPlayerIDs; // 0x220
	private uint m_RequestedFriendFlags; // 0x228
	private string m_SearchedStringCache; // 0x230
	private ulong m_SearchedIDCache; // 0x238
	private HashSet<object> m_PendingRequest; // 0x240
	private HashSet<ulong> m_AddFriendCachedID; // 0x248
	private Dictionary<ulong, RecentPlayerInfo> m_RecentPlayerNoAccountInfoDict; // 0x250
	private Dictionary<ulong, ulong> m_AFKFriendNextInviteableTimestamp; // 0x258
	private HashSet<ulong> m_RequestAccountInfoHashSet; // 0x260
	private Dictionary<ulong, UIModelFriends.TeamMateSocialInfo> m_teamMateSocialInfo; // 0x268
	private ulong m_showInvitePlayerID; // 0x270
	public static string Friend_Request_Tips; // 0x0
	public static string Friend_Lobby_Request_Tips; // 0x8
	private List<MessageInviteChooseBoxData> m_FriendInviteDataList; // 0x278
	private bool m_FriendInviteBlock; // 0x280
	private ulong m_IgnorePlayerAddRequestId; // 0x288
	private Dictionary<ulong, FriendAccountInfo> m_AssistExpiredTeamUpAccountInfos; // 0x290
	private const string NEARBY_GUIDE_LOBBY_KEY = "NearbySearchGuide_Lobby_{0}";
	private const string NEARBY_GUIDE_ADDTAB_KEY = "NearbySearchGuide_AddTab_{0}";
	private const string NEARBY_GUIDE_BUTTON_KEY = "NearbySearchGuide_Button_{0}";

	// Properties
	public NearbyFriendAddLog NearbyLog { get; }
	public int CurRecentPlayersMatchTimes { get; set; }
	public uint PrimeFrientCountAdditional { get; }
	public uint GameFriendCountLimit { get; }
	public uint EvoPassLimitAddCount { get; }
	public List<FriendAccountInfo> FriendAccountInfoList { get; }
	public List<FriendAccountInfo> GameAccountInfoList { get; }
	public List<FriendAccountInfo> FaceBookFriendAccoutInfoList { get; }
	public List<FriendAccountInfo> FriendRequestAccountInfoList { get; }
	public List<FriendAccountInfo> BlackListAccountInfo { get; }
	public List<FriendAccountInfo> OnlineFriendAccountInfoList { get; }
	public List<FriendAccountInfo> SearchAccountResultList { get; }
	public List<ulong> RequestedAndBlockedList { get; }
	public List<FriendAccountInfo> FollowAccoutInfoList { get; }
	public List<ulong> FavorAccountIDs { get; }
	public ulong NewBeeRecBtnCooldownStartTime { get; set; }
	public List<FriendAccountInfo> UnActiveFriendsList { get; }
	public ERecommendSource FriendRecommendSource { get; }
	public List<UIModelFriends.NearbyPlayerInfo> NearbyPlayerList { get; }
	public UIModelFriends.NearbyDisplayDataRequest DisplayDataRequest { get; }
	public uint UGCFriendVersion { get; set; }
	public uint UGCFriendSession { get; set; }
	public ulong UGCFriendIntimacyVersion { get; set; }
	public int BlackListCount { get; }
	public Dictionary<int, string> RecommandReasonDict { get; }
	public Dictionary<ulong, uint> RecommandPlayerReasonDict { get; }
	public List<RecentPlayerInfo> RecentPlayerInfoList { get; }
	public List<FriendAccountInfo> RecommandPlayerInfoList { get; }
	public List<MessageInviteChooseBoxData> FriendInviteDataList { get; }
	public bool FriendInviteBlock { get; set; }
	public ulong IgnorePlayerAddRequestId { get; set; }
	public Dictionary<ulong, FriendAccountInfo> AssistExpiredTeamUpAccountInfos { get; }

	// Methods

	// RVA: 0x4806468 Offset: 0x4806468 VA: 0x4806468
	public NearbyFriendAddLog get_NearbyLog() { }

	// RVA: 0x48064C8 Offset: 0x48064C8 VA: 0x48064C8
	public int get_CurRecentPlayersMatchTimes() { }

	// RVA: 0x4806520 Offset: 0x4806520 VA: 0x4806520
	public void set_CurRecentPlayersMatchTimes(int value) { }

	// RVA: 0x4806580 Offset: 0x4806580 VA: 0x4806580
	private static void UpdateCrossRegions(HashSet<string> crossRegions, List<string> configuredRegions) { }

	// RVA: 0x4806800 Offset: 0x4806800 VA: 0x4806800
	private static bool IsCrossRegionAllowed(HashSet<string> crossRegions, string sourceRegion, string targetRegion) { }

	// RVA: 0x4806930 Offset: 0x4806930 VA: 0x4806930
	public bool IsBuddyRegionAllowed(string sourceRegion, string targetRegion) { }

	// RVA: 0x48069F0 Offset: 0x48069F0 VA: 0x48069F0
	public bool IsFriendRegionAllowed(string sourceRegion, string targetRegion) { }

	// RVA: 0x4806AA8 Offset: 0x4806AA8 VA: 0x4806AA8
	public uint get_PrimeFrientCountAdditional() { }

	// RVA: 0x4806B08 Offset: 0x4806B08 VA: 0x4806B08
	public uint get_GameFriendCountLimit() { }

	// RVA: 0x4806C18 Offset: 0x4806C18 VA: 0x4806C18
	public uint get_EvoPassLimitAddCount() { }

	// RVA: 0x4806C7C Offset: 0x4806C7C VA: 0x4806C7C
	public List<FriendAccountInfo> get_FriendAccountInfoList() { }

	// RVA: 0x4806CD4 Offset: 0x4806CD4 VA: 0x4806CD4
	public List<FriendAccountInfo> get_GameAccountInfoList() { }

	// RVA: 0x4806D2C Offset: 0x4806D2C VA: 0x4806D2C
	public List<FriendAccountInfo> get_FaceBookFriendAccoutInfoList() { }

	// RVA: 0x4806D84 Offset: 0x4806D84 VA: 0x4806D84
	public List<FriendAccountInfo> get_FriendRequestAccountInfoList() { }

	// RVA: 0x4806DDC Offset: 0x4806DDC VA: 0x4806DDC
	public List<FriendAccountInfo> get_BlackListAccountInfo() { }

	// RVA: 0x4806E3C Offset: 0x4806E3C VA: 0x4806E3C
	public List<FriendAccountInfo> get_OnlineFriendAccountInfoList() { }

	// RVA: 0x4806E94 Offset: 0x4806E94 VA: 0x4806E94
	public List<FriendAccountInfo> get_SearchAccountResultList() { }

	// RVA: 0x4806EEC Offset: 0x4806EEC VA: 0x4806EEC
	public List<ulong> get_RequestedAndBlockedList() { }

	// RVA: 0x4806F44 Offset: 0x4806F44 VA: 0x4806F44
	public List<FriendAccountInfo> get_FollowAccoutInfoList() { }

	// RVA: 0x4806FA4 Offset: 0x4806FA4 VA: 0x4806FA4
	public List<ulong> get_FavorAccountIDs() { }

	// RVA: 0x4807004 Offset: 0x4807004 VA: 0x4807004
	public bool IsFavorFriend(ulong accountID) { }

	// RVA: 0x48070A4 Offset: 0x48070A4 VA: 0x48070A4
	public ulong get_NewBeeRecBtnCooldownStartTime() { }

	// RVA: 0x4807104 Offset: 0x4807104 VA: 0x4807104
	public void set_NewBeeRecBtnCooldownStartTime(ulong value) { }

	// RVA: 0x480716C Offset: 0x480716C VA: 0x480716C
	public List<FriendAccountInfo> get_UnActiveFriendsList() { }

	// RVA: 0x480743C Offset: 0x480743C VA: 0x480743C
	public ERecommendSource get_FriendRecommendSource() { }

	// RVA: 0x480749C Offset: 0x480749C VA: 0x480749C
	public List<UIModelFriends.NearbyPlayerInfo> get_NearbyPlayerList() { }

	// RVA: 0x48074FC Offset: 0x48074FC VA: 0x48074FC
	public UIModelFriends.NearbyDisplayDataRequest get_DisplayDataRequest() { }

	// RVA: 0x480755C Offset: 0x480755C VA: 0x480755C
	public List<UIModelFriends.NearbyPlayerInfo> TakeNearbyPlayersAndRequestDisplayInfo() { }

	// RVA: 0x4807C2C Offset: 0x4807C2C VA: 0x4807C2C
	public string GetNearbyPlayerDistanceText(double distance) { }

	// RVA: 0x4807A28 Offset: 0x4807A28 VA: 0x4807A28
	private void RequestNearbyPlayersPresenceForDisplay() { }

	// RVA: 0x4807DAC Offset: 0x4807DAC VA: 0x4807DAC
	public void RefreshNearbyPlayersPresence(PresenceListRes presenceRes) { }

	// RVA: 0x4808760 Offset: 0x4808760 VA: 0x4808760
	private void CheckAndNotifyDisplayDataComplete() { }

	// RVA: 0x48089E8 Offset: 0x48089E8 VA: 0x48089E8
	private void LogEventTypeLBSNearbySearchRecommend() { }

	[CompilerGenerated]
	// RVA: 0x4808CE0 Offset: 0x4808CE0 VA: 0x4808CE0
	public uint get_UGCFriendVersion() { }

	[CompilerGenerated]
	// RVA: 0x4808CE8 Offset: 0x4808CE8 VA: 0x4808CE8
	private void set_UGCFriendVersion(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4808CF0 Offset: 0x4808CF0 VA: 0x4808CF0
	public uint get_UGCFriendSession() { }

	[CompilerGenerated]
	// RVA: 0x4808CF8 Offset: 0x4808CF8 VA: 0x4808CF8
	private void set_UGCFriendSession(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4808D00 Offset: 0x4808D00 VA: 0x4808D00
	public ulong get_UGCFriendIntimacyVersion() { }

	[CompilerGenerated]
	// RVA: 0x4808D08 Offset: 0x4808D08 VA: 0x4808D08
	private void set_UGCFriendIntimacyVersion(ulong value) { }

	// RVA: 0x4808D10 Offset: 0x4808D10 VA: 0x4808D10
	public Nullable<bool> GetUGCFriendRelation(ulong accountID) { }

	// RVA: 0x48092A0 Offset: 0x48092A0 VA: 0x48092A0
	private void ObserveUGCFriendList(bool platform, bool success, uint mutation) { }

	// RVA: 0x48094D4 Offset: 0x48094D4 VA: 0x48094D4
	private void RecordUGCFriendRemoval(ulong accountID) { }

	// RVA: 0x48095AC Offset: 0x48095AC VA: 0x48095AC
	public int get_BlackListCount() { }

	// RVA: 0x480960C Offset: 0x480960C VA: 0x480960C
	public Dictionary<int, string> get_RecommandReasonDict() { }

	// RVA: 0x4809664 Offset: 0x4809664 VA: 0x4809664
	public Dictionary<ulong, uint> get_RecommandPlayerReasonDict() { }

	// RVA: 0x48096BC Offset: 0x48096BC VA: 0x48096BC
	public List<RecentPlayerInfo> get_RecentPlayerInfoList() { }

	// RVA: 0x48098F0 Offset: 0x48098F0 VA: 0x48098F0
	public List<FriendAccountInfo> get_RecommandPlayerInfoList() { }

	// RVA: 0x4809948 Offset: 0x4809948 VA: 0x4809948
	public void SetAFKFriendInviteCD(ulong friendId) { }

	// RVA: 0x4809A6C Offset: 0x4809A6C VA: 0x4809A6C
	public void SetAccountInviteTime(ulong accountID, float time) { }

	// RVA: 0x4809B2C Offset: 0x4809B2C VA: 0x4809B2C
	public void SetAccountUgcShareTime(ulong accountID, float time) { }

	// RVA: 0x4809BEC Offset: 0x4809BEC VA: 0x4809BEC
	public void SetAccountSquadTreasureShareTime(ulong accountID, float time) { }

	// RVA: 0x4809CAC Offset: 0x4809CAC VA: 0x4809CAC
	public void ClearAccountUgcShareTime() { }

	// RVA: 0x4809D3C Offset: 0x4809D3C VA: 0x4809D3C
	public void ClearAccountSquadTreasureShareTime() { }

	// RVA: 0x4809DCC Offset: 0x4809DCC VA: 0x4809DCC
	public void SetAccountHudShareTime(ulong accountID, float time) { }

	// RVA: 0x4809E8C Offset: 0x4809E8C VA: 0x4809E8C
	public void ClearAccountHudShareTime() { }

	// RVA: 0x4809F1C Offset: 0x4809F1C VA: 0x4809F1C
	public float GetAccountHudShareTime(ulong accountID) { }

	// RVA: 0x480A038 Offset: 0x480A038 VA: 0x480A038
	public float GetAccountInviteTime(ulong accountID) { }

	// RVA: 0x480A154 Offset: 0x480A154 VA: 0x480A154
	public void StartAccountInviteCooldown(ulong accountID, EInvitePushType pushType) { }

	// RVA: 0x480A238 Offset: 0x480A238 VA: 0x480A238
	public bool IsAccountInviteInCooldown(ulong accountID, EInvitePushType pushType) { }

	// RVA: 0x480A3A8 Offset: 0x480A3A8 VA: 0x480A3A8
	public float GetAccountUgcShareTime(ulong accountID) { }

	// RVA: 0x480A4C4 Offset: 0x480A4C4 VA: 0x480A4C4
	public float GetAccountSquadTreasureShareTime(ulong accountID) { }

	// RVA: 0x480A5E0 Offset: 0x480A5E0 VA: 0x480A5E0
	public void SetAccountUGCInviteTime(ulong accountID) { }

	// RVA: 0x480A694 Offset: 0x480A694 VA: 0x480A694
	public float GetAccountUGCInviteTime(ulong accountID) { }

	// RVA: 0x480A764 Offset: 0x480A764 VA: 0x480A764
	public bool IsUGCInviteInCoolDown(ulong accountID) { }

	// RVA: 0x480A850 Offset: 0x480A850 VA: 0x480A850
	public void SetAccountUGCJoinTime(ulong accountID) { }

	// RVA: 0x480A8FC Offset: 0x480A8FC VA: 0x480A8FC
	public float GetAccountUGCJoinTime(ulong accountID) { }

	// RVA: 0x480A9CC Offset: 0x480A9CC VA: 0x480A9CC
	public bool IsUGCJoinInCoolDown(ulong accountID) { }

	// RVA: 0x480AAB8 Offset: 0x480AAB8 VA: 0x480AAB8
	public bool CanShowUGCHalfwayJoin(FriendAccountInfo info) { }

	[IDTag(0)]
	// RVA: 0x480AD64 Offset: 0x480AD64 VA: 0x480AD64
	public string GetFriendAlias(ulong accountID, bool forceUseFriendAlias = false) { }

	[IDTag(1)]
	// RVA: 0x480B1AC Offset: 0x480B1AC VA: 0x480B1AC
	public void GetFriendAlias(ulong accountID, ref string res) { }

	// RVA: 0x480B28C Offset: 0x480B28C VA: 0x480B28C
	public string GetFriendAliasWithOutSymbol(ulong accountID) { }

	// RVA: 0x480B388 Offset: 0x480B388 VA: 0x480B388
	private void RequestNewBeeRecFriendList() { }

	// RVA: 0x480B66C Offset: 0x480B66C VA: 0x480B66C
	public List<CSRecommendFriendsToFreshPlayerRes.Player> GetNewBeeRecFriendList() { }

	// RVA: 0x480BBDC Offset: 0x480BBDC VA: 0x480BBDC
	public int GetTotalFriendCount() { }

	// RVA: 0x480BA48 Offset: 0x480BA48 VA: 0x480BA48
	public int GetRecentActiveFriendCount(uint withinDays) { }

	// RVA: 0x480BC6C Offset: 0x480BC6C VA: 0x480BC6C
	public void RequestSetFriendAlias(ulong account_ID, string alias) { }

	// RVA: 0x480BF14 Offset: 0x480BF14 VA: 0x480BF14
	public void RequestDelFriendAlias(ulong account_ID) { }

	// RVA: 0x480C1AC Offset: 0x480C1AC VA: 0x480C1AC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x480C20C Offset: 0x480C20C VA: 0x480C20C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x480C394 Offset: 0x480C394 VA: 0x480C394 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x480CAFC Offset: 0x480CAFC VA: 0x480CAFC
	public static bool CheckIsFriendByRelationshipMask(uint mask) { }

	// RVA: 0x480CB5C Offset: 0x480CB5C VA: 0x480CB5C
	public void SendInviteToGameLink(PlatformType platformType) { }

	// RVA: 0x480D0B0 Offset: 0x480D0B0 VA: 0x480D0B0
	public int LastInGameAddedRecentPlayersCount() { }

	[IDTag(1)]
	// RVA: 0x480D248 Offset: 0x480D248 VA: 0x480D248
	public void AddRecentPlayersFrontEnd() { }

	// RVA: 0x480D984 Offset: 0x480D984 VA: 0x480D984
	public List<FriendAccountInfo> GetRecentAccoutInfoList() { }

	// RVA: 0x480DC98 Offset: 0x480DC98 VA: 0x480DC98
	public void RequestCacheRecentPlayersInfo(bool forceRefreshPresence) { }

	// RVA: 0x480E700 Offset: 0x480E700 VA: 0x480E700
	public void RequestRecommandPlayersInfo(List<ulong> recommandPlayerIdList, bool forceRefreshPresence, bool isAll = true, EAccount.CallSignSrc callSignSrc = 6) { }

	[IDTag(1)]
	// RVA: 0x480E3E8 Offset: 0x480E3E8 VA: 0x480E3E8
	public void RefreshRecentPlayersPresence(bool forceUpdate = false, List<ulong> accounts) { }

	// RVA: 0x480EC88 Offset: 0x480EC88 VA: 0x480EC88
	public bool IsShowResidentFriendList() { }

	// RVA: 0x480E8C4 Offset: 0x480E8C4 VA: 0x480E8C4
	public void RefreshRecommandPlayersPresence(bool forceUpdate = false, List<ulong> accounts, bool isAll = true) { }

	[IDTag(0)]
	// RVA: 0x480ED44 Offset: 0x480ED44 VA: 0x480ED44
	public void AddRecentPlayers(ERecentPlayerType type, List<ulong> ids) { }

	[IDTag(1)]
	// RVA: 0x480F024 Offset: 0x480F024 VA: 0x480F024
	public void AddRecentPlayers(ERecentPlayerType type, ulong[] ids) { }

	// RVA: 0x480EE38 Offset: 0x480EE38 VA: 0x480EE38
	public void AddRecentPlayer(ERecentPlayerType type, ulong id) { }

	[IDTag(0)]
	// RVA: 0x480D44C Offset: 0x480D44C VA: 0x480D44C
	public void AddRecentPlayersFrontEnd(ERecentPlayerType type, ulong[] ids) { }

	[IDTag(1)]
	// RVA: 0x480F0D8 Offset: 0x480F0D8 VA: 0x480F0D8
	public void BatchGetAccountInfo(ulong accountId, EAccount.CallSignSrc callSignSrc) { }

	[IDTag(0)]
	// RVA: 0x480DDF0 Offset: 0x480DDF0 VA: 0x480DDF0
	public void BatchGetAccountInfo(ulong[] accounts, EAccount.CallSignSrc callSignSrc, Action<List<AccountInfoBasic>> onFinished) { }

	// RVA: 0x480F1A8 Offset: 0x480F1A8 VA: 0x480F1A8
	public AccountInfoBasic GetAccountInfoFromCache(ulong accountId) { }

	// RVA: 0x480F294 Offset: 0x480F294 VA: 0x480F294
	public void RefreshAllFriendList(bool forceRefresh = false, bool isSilence = false, UIModelFriends.EFriendRequestOption requestOption = 2, bool forcePresence = false, bool needPlatformFriend = true, HttpManager.Priority priority = 0, bool firstLogin = false, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x481005C Offset: 0x481005C VA: 0x481005C
	public void ProcessServerData(CSGetAllFriendDescRes desc, EventPushParamDesc eventPushParamDesc) { }

	// RVA: 0x480EB40 Offset: 0x480EB40 VA: 0x480EB40
	public void RequestFriendInfosPresence(EPresenceListType type, ulong[] ids, bool forceUpdate = false) { }

	// RVA: 0x480FE10 Offset: 0x480FE10 VA: 0x480FE10
	private void RequestRefreshFriendPresences(bool force = false) { }

	// RVA: 0x48101F8 Offset: 0x48101F8 VA: 0x48101F8
	public void RefreshRecommandAllPlayersPresence(PresenceListRes presenceRes) { }

	// RVA: 0x48109A0 Offset: 0x48109A0 VA: 0x48109A0
	public void RefreshRecommandSinglePlayersPresence(PresenceListRes presenceRes) { }

	[IDTag(0)]
	// RVA: 0x4810ED4 Offset: 0x4810ED4 VA: 0x4810ED4
	public void RefreshRecentPlayersPresence(PresenceListRes presenceRes) { }

	// RVA: 0x4811748 Offset: 0x4811748 VA: 0x4811748
	public void RefreshFriendPresences(PresenceListRes presenceRes) { }

	// RVA: 0x48124C8 Offset: 0x48124C8 VA: 0x48124C8
	public void RefreshAddFriendPresence(PresenceListRes presenceRes) { }

	// RVA: 0x48130E4 Offset: 0x48130E4 VA: 0x48130E4
	public void ApplyFriendPresence(PresenceInfo presence) { }

	// RVA: 0x4813380 Offset: 0x4813380 VA: 0x4813380
	private static void ApplyPresenceInfo(FriendAccountInfo info, PresenceInfo presence) { }

	// RVA: 0x4813480 Offset: 0x4813480 VA: 0x4813480
	public void RefreshSearchedPlayersPresences(PresenceListRes presenceRes) { }

	// RVA: 0x4813BB4 Offset: 0x4813BB4 VA: 0x4813BB4
	public void RefreshSearchedPlayersPresencesWithoutCondition(PresenceListRes presenceRes) { }

	// RVA: 0x4813D0C Offset: 0x4813D0C VA: 0x4813D0C
	public void RefreshSearchedPlayersPresencesWithCondition(PresenceListRes presenceRes) { }

	// RVA: 0x480F6DC Offset: 0x480F6DC VA: 0x480F6DC
	public void RequestGameFriendIDList(bool isSilence = false, Action afterRefreshAction, HttpManager.Priority priority = 0, bool isFirstLogin = false, bool sendImmediately = false) { }

	// RVA: 0x4813E64 Offset: 0x4813E64 VA: 0x4813E64
	public void RequestPlatformFriendIDList(bool isSilence = false, Action afterRefreshAction, HttpManager.Priority priority = 0, bool isFirstLogin = false) { }

	// RVA: 0x480FA14 Offset: 0x480FA14 VA: 0x480FA14
	public void RefreshGameFriendList(Action afterRefreshAction, bool isSilence = false, uint requestFlag = 8, bool forcePresence = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0, bool firstLogin = false, bool sendImmediately = false) { }

	// RVA: 0x48148E4 Offset: 0x48148E4 VA: 0x48148E4
	public void RefreshPlatformFriendList(bool isSilence = false, uint requestFlag = 8, bool forcePresence = false, HttpManager.Priority priority = 0) { }

	// RVA: 0x4814288 Offset: 0x4814288 VA: 0x4814288
	private void RefreshTotalFriendList(uint requestFlag, bool forcePresence = false, bool FriendsHttpOk = false) { }

	// RVA: 0x4814E38 Offset: 0x4814E38 VA: 0x4814E38
	public List<FriendAccountInfo> FriendsHasChampionshipTeam() { }

	// RVA: 0x48153B0 Offset: 0x48153B0 VA: 0x48153B0
	public static int SortFriendAccountInfo(FriendAccountInfo a, FriendAccountInfo b) { }

	// RVA: 0x481541C Offset: 0x481541C VA: 0x481541C
	public void RefreshFriendRequestList(bool forceRefresh = false, bool isSilence = false, bool needRefreshAssist = false, bool refreshAssistBubble = true, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4815770 Offset: 0x4815770 VA: 0x4815770
	private void BatchRecordFriendRequestInfo(GetAccountFriendRequestListRes listRes) { }

	// RVA: 0x4815918 Offset: 0x4815918 VA: 0x4815918
	public void RecordFriendRequestInfo(ulong accountId, uint addFrom, uint commmonFriendsNum, uint booyahTimes = 0, uint savingTimes = 0, uint matchTimes = 0, ulong[] commonFriendIds) { }

	// RVA: 0x4815C98 Offset: 0x4815C98 VA: 0x4815C98
	public FriendRequestExtraInfo GetFriendRequestExtraInfoByAccountId(ulong accountId) { }

	// RVA: 0x4815D78 Offset: 0x4815D78 VA: 0x4815D78
	public string GetFriendRequestAddFromString(EFriendAddFrom addFrom, uint booyahTimes = 0, uint savingTimes = 0, uint matchTimes = 0) { }

	// RVA: 0x481632C Offset: 0x481632C VA: 0x481632C
	public void RecordAcceptedNewFriend(ulong accountid) { }

	// RVA: 0x4816430 Offset: 0x4816430 VA: 0x4816430
	public bool IsNewFriendTeamUpInviteDontShowToday() { }

	// RVA: 0x48165E4 Offset: 0x48165E4 VA: 0x48165E4
	public void SetNewFriendTeamUpInviteDontShowToday(bool dontShowToday) { }

	// RVA: 0x4812EE0 Offset: 0x4812EE0 VA: 0x4812EE0
	public void CheckAndRecommendNewFriend(FriendAccountInfo friend) { }

	// RVA: 0x48167A4 Offset: 0x48167A4 VA: 0x48167A4
	public bool CanShowNewFriendTeamUpInvite(FriendAccountInfo friend) { }

	// RVA: 0x4816AAC Offset: 0x4816AAC VA: 0x4816AAC
	public void RefreshBlackList(bool forceRefresh = false, bool isSilence = false, bool needDispatch = true) { }

	[IDTag(1)]
	// RVA: 0x4816DF4 Offset: 0x4816DF4 VA: 0x4816DF4
	public void SearchAccount(string searchName, bool forceRefresh = false, uint propId = 8) { }

	// RVA: 0x4817228 Offset: 0x4817228 VA: 0x4817228
	public void InitRequestFrienDataToAssist(bool needRefreshAssistView = false) { }

	// RVA: 0x48175A4 Offset: 0x48175A4 VA: 0x48175A4
	private void RefreshSearchAccountInfoPresence(EPresenceListType type = 5) { }

	[IDTag(0)]
	// RVA: 0x4817700 Offset: 0x4817700 VA: 0x4817700
	public void SearchAccount(ulong searchID, EAccount.CallSignSrc callSignSrc, bool forceRefresh = false, uint propId = 8) { }

	// RVA: 0x4817C5C Offset: 0x4817C5C VA: 0x4817C5C
	public void SearchByConditions(ESocial.Language language = 999, ESocial.Gender gender = 0, ESocial.TimeActive activeTime = 0, ESocial.ModePrefer modePrefer = 0, bool forceRefresh = false) { }

	// RVA: 0x4818064 Offset: 0x4818064 VA: 0x4818064
	public void RequestAccountInfo(ulong accountId, EAccount.CallSignSrc callSignSrc, bool isRequestOnce = false) { }

	// RVA: 0x48184B0 Offset: 0x48184B0 VA: 0x48184B0
	public void RequestedRecommendedFriendInitData() { }

	[IDTag(1)]
	// RVA: 0x48186F8 Offset: 0x48186F8 VA: 0x48186F8
	public GroupInviteMemberPority Rearrange(FriendAccountInfo info) { }

	// RVA: 0x4818C04 Offset: 0x4818C04 VA: 0x4818C04
	private GroupInviteMemberPority FixGroupInviteMemberPorityForSocialLobbyHotfix(GroupInviteMemberPority result) { }

	[IDTag(0)]
	// RVA: 0x4818C7C Offset: 0x4818C7C VA: 0x4818C7C
	public uint Rearrange(ClanMember info) { }

	// RVA: 0x4819158 Offset: 0x4819158 VA: 0x4819158
	public void GetRecommendedFriend(bool forceRefresh = false, Action callBack) { }

	// RVA: 0x481A3C8 Offset: 0x481A3C8 VA: 0x481A3C8
	public void RefreshNearbyPlayers(UIModelFriends.ENearbyPlayerRefreshSource source = 0) { }

	// RVA: 0x481A828 Offset: 0x481A828 VA: 0x481A828
	public void RequestNearbyPlayers(double latitude, double longitude, UIModelFriends.ENearbyPlayerRefreshSource source) { }

	// RVA: 0x481AF98 Offset: 0x481AF98 VA: 0x481AF98
	public void RemoveFriendRequest(ulong remover, ulong removee) { }

	// RVA: 0x481B1D0 Offset: 0x481B1D0 VA: 0x481B1D0
	public static bool CanJoinFriendRoom(BaseProfileInfo info) { }

	// RVA: 0x481B344 Offset: 0x481B344 VA: 0x481B344
	public static bool IsFriendRoomFull(BaseProfileInfo info) { }

	// RVA: 0x4818AE0 Offset: 0x4818AE0 VA: 0x4818AE0
	public bool IsFriendInClanOrCasualRoom(uint roomType, EPresence.AccountPresence pr) { }

	// RVA: 0x481B408 Offset: 0x481B408 VA: 0x481B408
	public bool IsPlayingGame(FriendAccountInfo info) { }

	[IDTag(1)]
	// RVA: 0x4818A64 Offset: 0x4818A64 VA: 0x4818A64
	public bool IsActuallyInGame(FriendAccountInfo friendInfo) { }

	[IDTag(0)]
	// RVA: 0x4819008 Offset: 0x4819008 VA: 0x4819008
	public bool IsActuallyInGame(BaseProfileInfo profileInfo) { }

	// RVA: 0x481B4F0 Offset: 0x481B4F0 VA: 0x481B4F0
	public bool IsOpenReserver(FriendAccountInfo friendInfo) { }

	// RVA: 0x481B65C Offset: 0x481B65C VA: 0x481B65C
	public bool CanBeObserved(FriendAccountInfo info) { }

	// RVA: 0x481B7C0 Offset: 0x481B7C0 VA: 0x481B7C0
	public bool CanShowFriendListRoomInfos(uint roomType, EPresence.AccountPresence presence) { }

	// RVA: 0x481B844 Offset: 0x481B844 VA: 0x481B844
	public void BatchRemoveFriends(ulong[] removee_list) { }

	// RVA: 0x481BAF8 Offset: 0x481BAF8 VA: 0x481BAF8
	public void AddFriendRequest(ulong adder, ulong addee, EFriendAddFrom add_from, string addeeRegion, uint friend_tag = 0, bool need_slience = false, uint booyah_times = 0, uint saving_times = 0, uint match_times = 0) { }

	// RVA: 0x481CAE8 Offset: 0x481CAE8 VA: 0x481CAE8
	public void RequestSetFavorFriendState(ulong adder, ulong addee, bool isMark) { }

	// RVA: 0x481CDDC Offset: 0x481CDDC VA: 0x481CDDC
	public bool CanDoFavorFriend() { }

	// RVA: 0x481C4C8 Offset: 0x481C4C8 VA: 0x481C4C8
	public void ConfirmFriendRequest(ulong adder, ulong addee, bool need_slience = false, bool needRefreshAssist = false, string adderRegion) { }

	// RVA: 0x481CE64 Offset: 0x481CE64 VA: 0x481CE64
	public void DeclineFriendRequest(ulong adder, ulong addee, bool need_slience = false, bool needRefreshAssist = false) { }

	// RVA: 0x481D0C8 Offset: 0x481D0C8 VA: 0x481D0C8
	public void BlockPlayerRequest(ulong blockID, bool need_slience = false) { }

	// RVA: 0x481D390 Offset: 0x481D390 VA: 0x481D390
	public void CancelBlockRequest(ulong blockID, bool need_slience = false) { }

	// RVA: 0x481D5DC Offset: 0x481D5DC VA: 0x481D5DC
	public void RefuseAllFriendRequest(bool need_slience = false) { }

	// RVA: 0x481D82C Offset: 0x481D82C VA: 0x481D82C
	public void RequestLeadinPlatformFriends(List<ulong> accountIds) { }

	// RVA: 0x481DBB8 Offset: 0x481DBB8 VA: 0x481DBB8
	public void RequestReadFriendRequestList() { }

	// RVA: 0x481DE04 Offset: 0x481DE04 VA: 0x481DE04
	private void SetAssistDataRead(GetAccountFriendRequestListRes listRes) { }

	// RVA: 0x481E0F0 Offset: 0x481E0F0 VA: 0x481E0F0
	public static string GetFriendStatus(EPresence.AccountPresence presence, JAOINJHFCPM matchMode = 0, NDBAPALGBFN gameMode = 0, uint mapID = 0, uint groupMemberCnt = 0, uint groupMode = 285212671, ulong groupId = 0, EPresence.SocialPresence socialPresence = 0, BaseProfileInfo info, EGroup.PlayerDisplayState displayState = 0) { }

	// RVA: 0x481EAA0 Offset: 0x481EAA0 VA: 0x481EAA0
	public static string GetFriendStatusWithSocialPresence(BaseProfileInfo profile) { }

	// RVA: 0x481EBB4 Offset: 0x481EBB4 VA: 0x481EBB4
	public string GetLastLoginTime(long lastLoginAt) { }

	// RVA: 0x4809004 Offset: 0x4809004 VA: 0x4809004
	public bool IsFriend(ulong accountID) { }

	// RVA: 0x4808E74 Offset: 0x4808E74 VA: 0x4808E74
	public bool IsPlatformFriend(ulong accountId) { }

	// RVA: 0x481EFEC Offset: 0x481EFEC VA: 0x481EFEC
	public bool IsGameFriend(ulong accountID) { }

	// RVA: 0x481F0D4 Offset: 0x481F0D4 VA: 0x481F0D4
	public bool IsUnknowPlayer(ulong accountId) { }

	// RVA: 0x481F144 Offset: 0x481F144 VA: 0x481F144
	public EFriendType GetFriendType(ulong accountId) { }

	// RVA: 0x481F360 Offset: 0x481F360 VA: 0x481F360
	public string GetFriendTypeString(ulong accountId) { }

	// RVA: 0x481F498 Offset: 0x481F498 VA: 0x481F498
	public string GetFriendTypeStringAddFriend(ulong accountId) { }

	// RVA: 0x481F5D4 Offset: 0x481F5D4 VA: 0x481F5D4
	public void SayHelloToNewFriend(ulong accountId) { }

	// RVA: 0x481F6FC Offset: 0x481F6FC VA: 0x481F6FC
	public Color GetFriendTypeColor(ulong accountId) { }

	// RVA: 0x481F7CC Offset: 0x481F7CC VA: 0x481F7CC
	public bool IsIDInCache(ulong accoutID) { }

	// RVA: 0x481F86C Offset: 0x481F86C VA: 0x481F86C
	public void ClearAddFriendCached() { }

	// RVA: 0x481F8F4 Offset: 0x481F8F4 VA: 0x481F8F4
	public FriendAccountInfo GetFriendInfo(ulong account_id) { }

	// RVA: 0x481FA0C Offset: 0x481FA0C VA: 0x481FA0C
	public FriendAccountInfo GetPlatformFriendInfo(ulong accountID) { }

	// RVA: 0x481FB24 Offset: 0x481FB24 VA: 0x481FB24
	private void BatchRemoveFriendsByAccountIDs(ulong[] account_ids) { }

	// RVA: 0x482021C Offset: 0x482021C VA: 0x482021C
	public void RemoveFriendByAccountID(ulong account_id) { }

	// RVA: 0x4820920 Offset: 0x4820920 VA: 0x4820920
	public void AddFriendWithPresence(AccountInfoWithPresence account_info) { }

	[IDTag(0)]
	// RVA: 0x4821224 Offset: 0x4821224 VA: 0x4821224
	private void SetListAmountLimit(List<FriendAccountInfo> friendList, int pickNum) { }

	[IDTag(2)]
	// RVA: 0x4821310 Offset: 0x4821310 VA: 0x4821310
	private void SetListAmountLimit(List<RecentPlayerInfo> friendList, int pickNum) { }

	[IDTag(1)]
	// RVA: 0x48213FC Offset: 0x48213FC VA: 0x48213FC
	private void SetListAmountLimit(List<ClanMember> friendList, int pickNum) { }

	[IDTag(1)]
	// RVA: 0x481A134 Offset: 0x481A134 VA: 0x481A134
	private List<RecentPlayerInfo> RandomPick(List<RecentPlayerInfo> friendList, int pickNum) { }

	[IDTag(0)]
	// RVA: 0x4819EA0 Offset: 0x4819EA0 VA: 0x4819EA0
	private List<ClanMember> RandomPick(List<ClanMember> friendList, int pickNum) { }

	// RVA: 0x48214E8 Offset: 0x48214E8 VA: 0x48214E8
	public void AddMatchCount() { }

	// RVA: 0x4821624 Offset: 0x4821624 VA: 0x4821624
	private bool CheckRecommendFriendCondition() { }

	// RVA: 0x48218C0 Offset: 0x48218C0 VA: 0x48218C0
	public void RefreshRecentTeamPlayers() { }

	// RVA: 0x482200C Offset: 0x482200C VA: 0x482200C
	public void RefreshTeamPlayersWhileClanMemberChange() { }

	// RVA: 0x4822388 Offset: 0x4822388 VA: 0x4822388
	public void RecommendFriendWhileInTeam() { }

	// RVA: 0x4823434 Offset: 0x4823434 VA: 0x4823434
	public bool CheckEnteredGame() { }

	// RVA: 0x48234AC Offset: 0x48234AC VA: 0x48234AC
	public void RecommendFriendAfterMatch() { }

	// RVA: 0x482419C Offset: 0x482419C VA: 0x482419C
	public void RecommendMVPGroupAfterMatch() { }

	// RVA: 0x482491C Offset: 0x482491C VA: 0x482491C
	public void RecommendCriticalGroupAfterMatch() { }

	// RVA: 0x4825280 Offset: 0x4825280 VA: 0x4825280
	public void ComputeFriendListPriority(List<FriendAccountInfo> friends) { }

	// RVA: 0x48250B4 Offset: 0x48250B4 VA: 0x48250B4
	private void TryAgreeGroupJoin(UIModelMatch modelMatch, UIModelGroup modelGroup) { }

	// RVA: 0x4824EBC Offset: 0x4824EBC VA: 0x4824EBC
	private void TryAgreeGroupInvite(UIModelMatch modelMatch, UIModelGroup modelGroup) { }

	// RVA: 0x4825678 Offset: 0x4825678 VA: 0x4825678
	public static string SearchInfoRegexEscape(string original) { }

	// RVA: 0x4825838 Offset: 0x4825838 VA: 0x4825838
	private int CalculateSearchScore(UIModelFriends.EMatchLevel matchLevel, UIModelFriends.EOnlineStatus onlineStatus, UIModelFriends.EFieldType fieldType) { }

	// RVA: 0x48258CC Offset: 0x48258CC VA: 0x48258CC
	public List<FriendAccountInfo> SearchFriendInClientData(string info, List<FriendAccountInfo> tarFriendInfos) { }

	// RVA: 0x4826368 Offset: 0x4826368 VA: 0x4826368
	public List<FriendInfo> SearchFriendByName(string info, List<FriendInfo> tarFriendInfos) { }

	// RVA: 0x48267E0 Offset: 0x48267E0 VA: 0x48267E0
	public void SetTeamMateSocialInfo(ulong accountID, byte gender, ushort friendCount) { }

	// RVA: 0x4826960 Offset: 0x4826960 VA: 0x4826960
	public void UpdataAccountInfoPin(ulong accountID, uint pinID) { }

	// RVA: 0x4826AFC Offset: 0x4826AFC VA: 0x4826AFC
	public void LeadInPlatformFriends(MatchStats stats) { }

	// RVA: 0x4826EBC Offset: 0x4826EBC VA: 0x4826EBC
	public void OnFriendIntimacyValueUpdate(IntimacyValueUpdateNtf updateValue) { }

	// RVA: 0x482703C Offset: 0x482703C VA: 0x482703C
	public bool TryGetFriendIntimacyValue(ulong accountId, out uint value) { }

	// RVA: 0x48272DC Offset: 0x48272DC VA: 0x48272DC
	public bool CanSendIntimacyOfflineGroupInvite(ulong accountId) { }

	// RVA: 0x4827440 Offset: 0x4827440 VA: 0x4827440
	public bool IsFriendInGame(ulong account_id) { }

	// RVA: 0x48274E0 Offset: 0x48274E0 VA: 0x48274E0
	public void CheckFriendInGame(ulong account_id) { }

	// RVA: 0x48275CC Offset: 0x48275CC VA: 0x48275CC
	public void ClearInGameFriendData() { }

	// RVA: 0x48276CC Offset: 0x48276CC VA: 0x48276CC
	public void CacheAdderInGame(FriendReq resData) { }

	// RVA: 0x482794C Offset: 0x482794C VA: 0x482794C
	public void IgnorePlayerAddRequest() { }

	// RVA: 0x4827A90 Offset: 0x4827A90 VA: 0x4827A90
	public void RemoveDataFromReadFriendRequestList(ulong accountID) { }

	// RVA: 0x4827B74 Offset: 0x4827B74 VA: 0x4827B74
	public void AddDataToReadFriendRequestList(ulong accountID) { }

	// RVA: 0x4827CAC Offset: 0x4827CAC VA: 0x4827CAC
	public ulong GetFirstFriendAdder() { }

	// RVA: 0x4827D94 Offset: 0x4827D94 VA: 0x4827D94
	public void CacheNewInviteID(FriendReq resData) { }

	// RVA: 0x4827EF0 Offset: 0x4827EF0 VA: 0x4827EF0
	public void OnInviteNtfInGame(GroupInviteNtf data) { }

	// RVA: 0x48280C8 Offset: 0x48280C8 VA: 0x48280C8
	public void OnJoinRequestNtfInGame(GroupJoinRequestNtf data) { }

	// RVA: 0x4828284 Offset: 0x4828284 VA: 0x4828284
	public int GetFriendDailyLeaderboardSize() { }

	// RVA: 0x48282E4 Offset: 0x48282E4 VA: 0x48282E4
	public uint GetUnActiveFriendThresholdDays() { }

	// RVA: 0x4828344 Offset: 0x4828344 VA: 0x4828344
	public bool IsShowBatchRemoveFriends() { }

	// RVA: 0x4828468 Offset: 0x4828468 VA: 0x4828468
	public List<MessageInviteChooseBoxData> get_FriendInviteDataList() { }

	// RVA: 0x48284C0 Offset: 0x48284C0 VA: 0x48284C0
	public bool get_FriendInviteBlock() { }

	// RVA: 0x4828518 Offset: 0x4828518 VA: 0x4828518
	public void set_FriendInviteBlock(bool value) { }

	// RVA: 0x4828580 Offset: 0x4828580 VA: 0x4828580
	public ulong get_IgnorePlayerAddRequestId() { }

	// RVA: 0x48285E0 Offset: 0x48285E0 VA: 0x48285E0
	public void set_IgnorePlayerAddRequestId(ulong value) { }

	// RVA: 0x4828640 Offset: 0x4828640 VA: 0x4828640
	public uint GetRecommendCommonFriendsNum(ulong accountId) { }

	// RVA: 0x4828704 Offset: 0x4828704 VA: 0x4828704
	public List<FriendAccountInfo> GetCommonFriendsList(ulong accountId) { }

	// RVA: 0x4828A08 Offset: 0x4828A08 VA: 0x4828A08
	public Dictionary<ulong, FriendAccountInfo> get_AssistExpiredTeamUpAccountInfos() { }

	// RVA: 0x4828A60 Offset: 0x4828A60 VA: 0x4828A60
	public void RefreshExpiredTeamUpPresence(PresenceListRes presenceRes) { }

	// RVA: 0x482923C Offset: 0x482923C VA: 0x482923C
	private void SetFriendAccountInfoDetail(FriendAccountInfo accountInfo) { }

	// RVA: 0x482970C Offset: 0x482970C VA: 0x482970C
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x48298D8 Offset: 0x48298D8 VA: 0x48298D8
	public FriendAccountInfo GetAssistExpiredTeamUpAccountInfo(ulong accountId) { }

	// RVA: 0x48299C0 Offset: 0x48299C0 VA: 0x48299C0
	public void OnMsgFriendIntimacyOnline(FriendOnlineNtf friendOnlineNtf) { }

	// RVA: 0x4829B38 Offset: 0x4829B38 VA: 0x4829B38
	public ulong[] GetInTrainingModeFriendIds(uint gameMode) { }

	// RVA: 0x4829D9C Offset: 0x4829D9C VA: 0x4829D9C
	public void CheckAndShowNearbySearchNewFeatureRedDot() { }

	// RVA: 0x4829EBC Offset: 0x4829EBC VA: 0x4829EBC
	public void SaveLobbyFriendButtonClicked() { }

	// RVA: 0x482A074 Offset: 0x482A074 VA: 0x482A074
	public void SaveFriendAddTabClicked() { }

	// RVA: 0x482A22C Offset: 0x482A22C VA: 0x482A22C
	public void SaveNearbySearchButtonClicked() { }

	// RVA: 0x482A3E4 Offset: 0x482A3E4 VA: 0x482A3E4
	public void .ctor() { }

	// RVA: 0x482B39C Offset: 0x482B39C VA: 0x482B39C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x482B430 Offset: 0x482B430 VA: 0x482B430
	private void <RequestCacheRecentPlayersInfo>b__234_0(List<AccountInfoBasic> accountInfos) { }

	[CompilerGenerated]
	// RVA: 0x482B9A4 Offset: 0x482B9A4 VA: 0x482B9A4
	private void <SearchByConditions>b__282_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x482C074 Offset: 0x482C074 VA: 0x482C074
	private void <RequestedRecommendedFriendInitData>b__285_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x482C274 Offset: 0x482C274 VA: 0x482C274
	private void <RefuseAllFriendRequest>b__310_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x482C378 Offset: 0x482C378 VA: 0x482C378
	private void <RequestReadFriendRequestList>b__312_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x482C790 Offset: 0x482C790 VA: 0x482C790
	private bool <IgnorePlayerAddRequest>b__369_0(ulong a) { }

	// RVA: 0x482C7A0 Offset: 0x482C7A0 VA: 0x482C7A0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x482C7A8 Offset: 0x482C7A8 VA: 0x482C7A8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum CrossRegionSocialAbility // TypeDefIndex: 25913
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.CrossRegionSocialAbility AddFriend = 0;
	public const UIModelFriends.CrossRegionSocialAbility PrivateChat = 1;
	public const UIModelFriends.CrossRegionSocialAbility GroupInvite = 2;
	public const UIModelFriends.CrossRegionSocialAbility Buddy = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum CrossRegionSocialCheckResult // TypeDefIndex: 25914
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.CrossRegionSocialCheckResult Allowed = 0;
	public const UIModelFriends.CrossRegionSocialCheckResult UnsupportedRegion = 1;
	public const UIModelFriends.CrossRegionSocialCheckResult SwitchClosed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal static class CrossRegionSocialPolicy // TypeDefIndex: 25915
{

	// Methods

	// RVA: 0x483FCE8 Offset: 0x483FCE8 VA: 0x483FCE8
	internal static UIModelFriends.CrossRegionSocialCheckResult Check(string targetRegion, UIModelFriends.CrossRegionSocialAbility ability, Nullable<EFriendAddFrom> addFrom) { }

	// RVA: 0x4840044 Offset: 0x4840044 VA: 0x4840044
	private static bool IsValidCrossRegionAddFriendSource(EFriendAddFrom addFrom) { }

	// RVA: 0x48400B4 Offset: 0x48400B4 VA: 0x48400B4
	private static bool IsOpen(UIModelFriends.CrossRegionSocialAbility ability, string targetRegion) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ENearbyPlayerRefreshSource // TypeDefIndex: 25916
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.ENearbyPlayerRefreshSource Manual = 0;
	public const UIModelFriends.ENearbyPlayerRefreshSource Auto = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NearbyPlayerInfo // TypeDefIndex: 25917
{

	// Fields
	public AccountInfoBasic BasicInfo; // 0x10
	public double Distance; // 0x18
	public ELbs.HideDistance HideDistance; // 0x20
	public EPresence.AccountPresence Presence; // 0x24
	public EPresence.SocialPresence SocialPresence; // 0x28
	public NDBAPALGBFN PresenceGameMode; // 0x2C
	public JAOINJHFCPM PresenceMatchMode; // 0x30
	public uint PresenceMapID; // 0x34
	public long UpdateTime; // 0x38
	public ulong GroupId; // 0x40
	public uint GroupMemberCnt; // 0x48
	public uint GroupMode; // 0x4C

	// Methods

	// RVA: 0x4840238 Offset: 0x4840238 VA: 0x4840238
	public static BaseProfileInfo op_Implicit(UIModelFriends.NearbyPlayerInfo playerData) { }

	// RVA: 0x4840520 Offset: 0x4840520 VA: 0x4840520
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NearbyDisplayDataRequest // TypeDefIndex: 25918
{

	// Fields
	public bool PresenceReceived; // 0x10
	public List<ulong> RequestedAccountIds; // 0x18

	// Methods

	// RVA: 0x4840528 Offset: 0x4840528 VA: 0x4840528
	public bool AllCompleted() { }

	// RVA: 0x4840580 Offset: 0x4840580 VA: 0x4840580
	public void Reset() { }

	// RVA: 0x484060C Offset: 0x484060C VA: 0x484060C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendRequestOption // TypeDefIndex: 25919
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.EFriendRequestOption None = 0;
	public const UIModelFriends.EFriendRequestOption OnlyID = 2;
	public const UIModelFriends.EFriendRequestOption FriendInfo = 6;
	public const UIModelFriends.EFriendRequestOption FriendPresence = 14;
	public const UIModelFriends.EFriendRequestOption FriendStats = 30;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMatchLevel // TypeDefIndex: 25920
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.EMatchLevel Exact = 0;
	public const UIModelFriends.EMatchLevel Fuzzy = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EOnlineStatus // TypeDefIndex: 25921
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.EOnlineStatus Online = 0;
	public const UIModelFriends.EOnlineStatus Offline = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFieldType // TypeDefIndex: 25922
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriends.EFieldType Alias = 0;
	public const UIModelFriends.EFieldType Uid = 1;
	public const UIModelFriends.EFieldType Nickname = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TeamMateSocialInfo // TypeDefIndex: 25923
{

	// Fields
	public ulong accountID; // 0x10
	public ESocial.Gender Gender; // 0x18
	public int friendCount; // 0x1C

	// Methods

	// RVA: 0x4840698 Offset: 0x4840698 VA: 0x4840698
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25924
{

	// Fields
	public static readonly UIModelFriends.<>c <>9; // 0x0
	public static Predicate<FriendAccountInfo> <>9__260_1; // 0x8
	public static Predicate<FriendAccountInfo> <>9__262_1; // 0x10
	public static Action<HttpErrorCode, object> <>9__311_0; // 0x18
	public static Predicate<TeammateStats> <>9__344_0; // 0x20
	public static Comparison<TeammateStats> <>9__344_1; // 0x28
	public static Predicate<uint> <>9__345_0; // 0x30
	public static Predicate<uint> <>9__345_2; // 0x38
	public static Comparison<KeyValuePair<FriendAccountInfo, int>> <>9__355_0; // 0x40

	// Methods

	// RVA: 0x48406A0 Offset: 0x48406A0 VA: 0x48406A0
	private static void .cctor() { }

	// RVA: 0x4840704 Offset: 0x4840704 VA: 0x4840704
	public void .ctor() { }

	// RVA: 0x484070C Offset: 0x484070C VA: 0x484070C
	internal bool <RequestGameFriendIDList>b__260_1(FriendAccountInfo i) { }

	// RVA: 0x4840794 Offset: 0x4840794 VA: 0x4840794
	internal bool <RefreshGameFriendList>b__262_1(FriendAccountInfo i) { }

	// RVA: 0x484081C Offset: 0x484081C VA: 0x484081C
	internal void <RequestLeadinPlatformFriends>b__311_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4840820 Offset: 0x4840820 VA: 0x4840820
	internal bool <RecommendFriendAfterMatch>b__344_0(TeammateStats teammate) { }

	// RVA: 0x484083C Offset: 0x484083C VA: 0x484083C
	internal int <RecommendFriendAfterMatch>b__344_1(TeammateStats a, TeammateStats b) { }

	// RVA: 0x4840888 Offset: 0x4840888 VA: 0x4840888
	internal bool <RecommendMVPGroupAfterMatch>b__345_0(uint type) { }

	// RVA: 0x4840894 Offset: 0x4840894 VA: 0x4840894
	internal bool <RecommendMVPGroupAfterMatch>b__345_2(uint type) { }

	// RVA: 0x48408A0 Offset: 0x48408A0 VA: 0x48408A0
	internal int <SearchFriendInClientData>b__355_0(KeyValuePair<FriendAccountInfo, int> a, KeyValuePair<FriendAccountInfo, int> b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 25925
{

	// Fields
	public PresenceListRes presenceRes; // 0x10

	// Methods

	// RVA: 0x4860D7C Offset: 0x4860D7C VA: 0x4860D7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_1 // TypeDefIndex: 25926
{

	// Fields
	public int i; // 0x10
	public UIModelFriends.<>c__DisplayClass103_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4860D84 Offset: 0x4860D84 VA: 0x4860D84
	public void .ctor() { }

	// RVA: 0x4860D8C Offset: 0x4860D8C VA: 0x4860D8C
	internal bool <RefreshNearbyPlayersPresence>b__0(UIModelFriends.NearbyPlayerInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_2 // TypeDefIndex: 25927
{

	// Fields
	public int i; // 0x10
	public UIModelFriends.<>c__DisplayClass103_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x4860E24 Offset: 0x4860E24 VA: 0x4860E24
	public void .ctor() { }

	// RVA: 0x4860E2C Offset: 0x4860E2C VA: 0x4860E2C
	internal bool <RefreshNearbyPlayersPresence>b__1(UIModelFriends.NearbyPlayerInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass182_0 // TypeDefIndex: 25928
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x4860EC4 Offset: 0x4860EC4 VA: 0x4860EC4
	public void .ctor() { }

	// RVA: 0x4860ECC Offset: 0x4860ECC VA: 0x4860ECC
	internal bool <get_RecentPlayerInfoList>b__0(FriendAccountInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 25929
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4860F5C Offset: 0x4860F5C VA: 0x4860F5C
	public void .ctor() { }

	// RVA: 0x4860F64 Offset: 0x4860F64 VA: 0x4860F64
	internal void <RequestNewBeeRecFriendList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass224_0 // TypeDefIndex: 25930
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public ulong account_ID; // 0x18
	public string alias; // 0x20

	// Methods

	// RVA: 0x4861454 Offset: 0x4861454 VA: 0x4861454
	public void .ctor() { }

	// RVA: 0x486145C Offset: 0x486145C VA: 0x486145C
	internal void <RequestSetFriendAlias>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass225_0 // TypeDefIndex: 25931
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public ulong account_ID; // 0x18

	// Methods

	// RVA: 0x486155C Offset: 0x486155C VA: 0x486155C
	public void .ctor() { }

	// RVA: 0x4861564 Offset: 0x4861564 VA: 0x4861564
	internal void <RequestDelFriendAlias>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass234_0 // TypeDefIndex: 25932
{

	// Fields
	public AccountInfoBasic info; // 0x10

	// Methods

	// RVA: 0x4861664 Offset: 0x4861664 VA: 0x4861664
	public void .ctor() { }

	// RVA: 0x486166C Offset: 0x486166C VA: 0x486166C
	internal bool <RequestCacheRecentPlayersInfo>b__1(RecentPlayerInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 25933
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public List<ulong> recommandPlayerIdList; // 0x18
	public bool isAll; // 0x20

	// Methods

	// RVA: 0x48616A4 Offset: 0x48616A4 VA: 0x48616A4
	public void .ctor() { }

	// RVA: 0x48616AC Offset: 0x48616AC VA: 0x48616AC
	internal void <RequestRecommandPlayersInfo>b__0(List<AccountInfoBasic> accountInfos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_1 // TypeDefIndex: 25934
{

	// Fields
	public AccountInfoBasic info; // 0x10

	// Methods

	// RVA: 0x4861A18 Offset: 0x4861A18 VA: 0x4861A18
	public void .ctor() { }

	// RVA: 0x4861A20 Offset: 0x4861A20 VA: 0x4861A20
	internal bool <RequestRecommandPlayersInfo>b__1(FriendAccountInfo i) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass242_0 // TypeDefIndex: 25935
{

	// Fields
	public FriendAccountInfo info; // 0x10

	// Methods

	// RVA: 0x4861A50 Offset: 0x4861A50 VA: 0x4861A50
	public void .ctor() { }

	// RVA: 0x4861A58 Offset: 0x4861A58 VA: 0x4861A58
	internal bool <AddRecentPlayersFrontEnd>b__0(RecentPlayerInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 25936
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public List<AccountInfoBasic> accountInfoList; // 0x18
	public Action<List<AccountInfoBasic>> onFinished; // 0x20

	// Methods

	// RVA: 0x4861A90 Offset: 0x4861A90 VA: 0x4861A90
	public void .ctor() { }

	// RVA: 0x4861A98 Offset: 0x4861A98 VA: 0x4861A98
	internal void <BatchGetAccountInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass246_0 // TypeDefIndex: 25937
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool isSilence; // 0x18
	public bool firstLogin; // 0x19
	public UIModelFriends.EFriendRequestOption requestOption; // 0x1C
	public bool forcePresence; // 0x20

	// Methods

	// RVA: 0x4861E24 Offset: 0x4861E24 VA: 0x4861E24
	public void .ctor() { }

	// RVA: 0x4861E2C Offset: 0x4861E2C VA: 0x4861E2C
	internal void <RefreshAllFriendList>b__0() { }

	// RVA: 0x4861E5C Offset: 0x4861E5C VA: 0x4861E5C
	internal void <RefreshAllFriendList>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 25938
{

	// Fields
	public PresenceListRes presenceRes; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x4861E8C Offset: 0x4861E8C VA: 0x4861E8C
	public void .ctor() { }

	// RVA: 0x4861E94 Offset: 0x4861E94 VA: 0x4861E94
	internal bool <RefreshRecommandAllPlayersPresence>b__0(FriendAccountInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 25939
{

	// Fields
	public PresenceListRes presenceRes; // 0x10

	// Methods

	// RVA: 0x4861F1C Offset: 0x4861F1C VA: 0x4861F1C
	public void .ctor() { }

	// RVA: 0x4861F24 Offset: 0x4861F24 VA: 0x4861F24
	internal bool <RefreshRecommandSinglePlayersPresence>b__0(FriendAccountInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass252_0 // TypeDefIndex: 25940
{

	// Fields
	public PresenceListRes presenceRes; // 0x10
	public int i; // 0x18
	public Predicate<RecentPlayerInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x4861FAC Offset: 0x4861FAC VA: 0x4861FAC
	public void .ctor() { }

	// RVA: 0x4861FB4 Offset: 0x4861FB4 VA: 0x4861FB4
	internal bool <RefreshRecentPlayersPresence>b__0(RecentPlayerInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass253_0 // TypeDefIndex: 25941
{

	// Fields
	public PresenceListRes presenceRes; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20
	public Predicate<FriendAccountInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x4862044 Offset: 0x4862044 VA: 0x4862044
	public void .ctor() { }

	// RVA: 0x486204C Offset: 0x486204C VA: 0x486204C
	internal bool <RefreshFriendPresences>b__0(FriendAccountInfo info) { }

	// RVA: 0x48620D4 Offset: 0x48620D4 VA: 0x48620D4
	internal bool <RefreshFriendPresences>b__1(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass254_0 // TypeDefIndex: 25942
{

	// Fields
	public PresenceListRes presenceRes; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20
	public Predicate<FriendAccountInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x486215C Offset: 0x486215C VA: 0x486215C
	public void .ctor() { }

	// RVA: 0x4862164 Offset: 0x4862164 VA: 0x4862164
	internal bool <RefreshAddFriendPresence>b__0(FriendAccountInfo info) { }

	// RVA: 0x48621EC Offset: 0x48621EC VA: 0x48621EC
	internal bool <RefreshAddFriendPresence>b__1(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass255_0 // TypeDefIndex: 25943
{

	// Fields
	public PresenceInfo presence; // 0x10

	// Methods

	// RVA: 0x4862274 Offset: 0x4862274 VA: 0x4862274
	public void .ctor() { }

	// RVA: 0x486227C Offset: 0x486227C VA: 0x486227C
	internal bool <ApplyFriendPresence>b__0(FriendAccountInfo info) { }

	// RVA: 0x48622AC Offset: 0x48622AC VA: 0x48622AC
	internal bool <ApplyFriendPresence>b__1(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass257_0 // TypeDefIndex: 25944
{

	// Fields
	public PresenceListRes presenceRes; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x48622DC Offset: 0x48622DC VA: 0x48622DC
	public void .ctor() { }

	// RVA: 0x48622E4 Offset: 0x48622E4 VA: 0x48622E4
	internal bool <RefreshSearchedPlayersPresences>b__0(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass260_0 // TypeDefIndex: 25945
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public CSGetFriendIDsReq req; // 0x18
	public uint ugcMutation; // 0x20
	public bool isFirstLogin; // 0x24
	public Action afterRefreshAction; // 0x28

	// Methods

	// RVA: 0x486236C Offset: 0x486236C VA: 0x486236C
	public void .ctor() { }

	// RVA: 0x4862374 Offset: 0x4862374 VA: 0x4862374
	internal void <RequestGameFriendIDList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 25946
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public CSGetPlatformFriendListReq req; // 0x18
	public uint ugcMutation; // 0x20
	public bool isFirstLogin; // 0x24
	public Action afterRefreshAction; // 0x28

	// Methods

	// RVA: 0x4862820 Offset: 0x4862820 VA: 0x4862820
	public void .ctor() { }

	// RVA: 0x4862828 Offset: 0x4862828 VA: 0x4862828
	internal void <RequestPlatformFriendIDList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 25947
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public CSGetFriendListReq req; // 0x18
	public uint ugcMutation; // 0x20
	public Action afterRefreshAction; // 0x28
	public uint requestFlag; // 0x30
	public bool forcePresence; // 0x34

	// Methods

	// RVA: 0x4862CC4 Offset: 0x4862CC4 VA: 0x4862CC4
	public void .ctor() { }

	// RVA: 0x4862CCC Offset: 0x4862CCC VA: 0x4862CCC
	internal void <RefreshGameFriendList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass263_0 // TypeDefIndex: 25948
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public CSGetPlatformFriendListReq req; // 0x18
	public uint ugcMutation; // 0x20
	public uint requestFlag; // 0x24
	public bool forcePresence; // 0x28

	// Methods

	// RVA: 0x4863554 Offset: 0x4863554 VA: 0x4863554
	public void .ctor() { }

	// RVA: 0x486355C Offset: 0x486355C VA: 0x486355C
	internal void <RefreshPlatformFriendList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 25949
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x4863B44 Offset: 0x4863B44 VA: 0x4863B44
	public void .ctor() { }

	// RVA: 0x4863B4C Offset: 0x4863B4C VA: 0x4863B4C
	internal bool <RefreshTotalFriendList>b__0(FriendAccountInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 25950
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool refreshAssistBubble; // 0x18
	public bool needRefreshAssist; // 0x19

	// Methods

	// RVA: 0x4863BD4 Offset: 0x4863BD4 VA: 0x4863BD4
	public void .ctor() { }

	// RVA: 0x4863BDC Offset: 0x4863BDC VA: 0x4863BDC
	internal void <RefreshFriendRequestList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass277_0 // TypeDefIndex: 25951
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool needDispatch; // 0x18

	// Methods

	// RVA: 0x486449C Offset: 0x486449C VA: 0x486449C
	public void .ctor() { }

	// RVA: 0x48644A4 Offset: 0x48644A4 VA: 0x48644A4
	internal void <RefreshBlackList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass278_0 // TypeDefIndex: 25952
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public uint propId; // 0x18

	// Methods

	// RVA: 0x48648DC Offset: 0x48648DC VA: 0x48648DC
	public void .ctor() { }

	// RVA: 0x48648E4 Offset: 0x48648E4 VA: 0x48648E4
	internal void <SearchAccount>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass281_0 // TypeDefIndex: 25953
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public uint propId; // 0x18
	public Action<AccountInfoBasic> processAccountInfo; // 0x20

	// Methods

	// RVA: 0x4864DA0 Offset: 0x4864DA0 VA: 0x4864DA0
	public void .ctor() { }

	// RVA: 0x4864DA8 Offset: 0x4864DA8 VA: 0x4864DA8
	internal void <SearchAccount>b__0(AccountInfoBasic e) { }

	// RVA: 0x48650FC Offset: 0x48650FC VA: 0x48650FC
	internal void <SearchAccount>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass284_0 // TypeDefIndex: 25954
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x48653D0 Offset: 0x48653D0 VA: 0x48653D0
	public void .ctor() { }

	// RVA: 0x48653D8 Offset: 0x48653D8 VA: 0x48653D8
	internal void <RequestAccountInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_0 // TypeDefIndex: 25955
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public Action callBack; // 0x18

	// Methods

	// RVA: 0x4865684 Offset: 0x4865684 VA: 0x4865684
	public void .ctor() { }

	// RVA: 0x486568C Offset: 0x486568C VA: 0x486568C
	internal void <GetRecommendedFriend>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_1 // TypeDefIndex: 25956
{

	// Fields
	public FriendAccountInfo friendInfo; // 0x10

	// Methods

	// RVA: 0x4866C74 Offset: 0x4866C74 VA: 0x4866C74
	public void .ctor() { }

	// RVA: 0x4866C7C Offset: 0x4866C7C VA: 0x4866C7C
	internal bool <GetRecommendedFriend>b__1(FriendAccountInfo tmp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_2 // TypeDefIndex: 25957
{

	// Fields
	public RecentPlayerInfo recentPlayer; // 0x10

	// Methods

	// RVA: 0x4866CAC Offset: 0x4866CAC VA: 0x4866CAC
	public void .ctor() { }

	// RVA: 0x4866CB4 Offset: 0x4866CB4 VA: 0x4866CB4
	internal bool <GetRecommendedFriend>b__2(FriendAccountInfo tmp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_3 // TypeDefIndex: 25958
{

	// Fields
	public FriendAccountInfo item; // 0x10

	// Methods

	// RVA: 0x4866C4C Offset: 0x4866C4C VA: 0x4866C4C
	public void .ctor() { }

	// RVA: 0x4866CEC Offset: 0x4866CEC VA: 0x4866CEC
	internal bool <GetRecommendedFriend>b__3(FriendAccountInfo tmp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_4 // TypeDefIndex: 25959
{

	// Fields
	public FriendAccountInfo recentTeammate; // 0x10

	// Methods

	// RVA: 0x4866C54 Offset: 0x4866C54 VA: 0x4866C54
	public void .ctor() { }

	// RVA: 0x4866D1C Offset: 0x4866D1C VA: 0x4866D1C
	internal bool <GetRecommendedFriend>b__4(FriendAccountInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_5 // TypeDefIndex: 25960
{

	// Fields
	public FriendAccountInfo clanMember; // 0x10

	// Methods

	// RVA: 0x4866C5C Offset: 0x4866C5C VA: 0x4866C5C
	public void .ctor() { }

	// RVA: 0x4866D4C Offset: 0x4866D4C VA: 0x4866D4C
	internal bool <GetRecommendedFriend>b__5(FriendAccountInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_6 // TypeDefIndex: 25961
{

	// Fields
	public FriendAccountInfo commonFriend; // 0x10

	// Methods

	// RVA: 0x4866C64 Offset: 0x4866C64 VA: 0x4866C64
	public void .ctor() { }

	// RVA: 0x4866D7C Offset: 0x4866D7C VA: 0x4866D7C
	internal bool <GetRecommendedFriend>b__6(FriendAccountInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass289_7 // TypeDefIndex: 25962
{

	// Fields
	public FriendAccountInfo item; // 0x10

	// Methods

	// RVA: 0x4866C6C Offset: 0x4866C6C VA: 0x4866C6C
	public void .ctor() { }

	// RVA: 0x4866DAC Offset: 0x4866DAC VA: 0x4866DAC
	internal bool <GetRecommendedFriend>b__7(FriendAccountInfo tmp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass290_0 // TypeDefIndex: 25963
{

	// Fields
	public UIModelLocation locModel; // 0x10
	public UIModelFriends <>4__this; // 0x18
	public UIModelFriends.ENearbyPlayerRefreshSource source; // 0x20

	// Methods

	// RVA: 0x4866DDC Offset: 0x4866DDC VA: 0x4866DDC
	public void .ctor() { }

	// RVA: 0x4866DE4 Offset: 0x4866DE4 VA: 0x4866DE4
	internal void <RefreshNearbyPlayers>b__0() { }

	// RVA: 0x48670D0 Offset: 0x48670D0 VA: 0x48670D0
	internal void <RefreshNearbyPlayers>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass291_0 // TypeDefIndex: 25964
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public UIModelFriends.ENearbyPlayerRefreshSource source; // 0x18

	// Methods

	// RVA: 0x4867278 Offset: 0x4867278 VA: 0x4867278
	public void .ctor() { }

	// RVA: 0x4867280 Offset: 0x4867280 VA: 0x4867280
	internal void <RequestNearbyPlayers>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass292_0 // TypeDefIndex: 25965
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public ulong removee; // 0x18

	// Methods

	// RVA: 0x4867C04 Offset: 0x4867C04 VA: 0x4867C04
	public void .ctor() { }

	// RVA: 0x4867C0C Offset: 0x4867C0C VA: 0x4867C0C
	internal void <RemoveFriendRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass302_0 // TypeDefIndex: 25966
{

	// Fields
	public CSBatchRemoveFriendReq req; // 0x10
	public UIModelFriends <>4__this; // 0x18

	// Methods

	// RVA: 0x4867C38 Offset: 0x4867C38 VA: 0x4867C38
	public void .ctor() { }

	// RVA: 0x4867C40 Offset: 0x4867C40 VA: 0x4867C40
	internal void <BatchRemoveFriends>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass303_0 // TypeDefIndex: 25967
{

	// Fields
	public ulong addee; // 0x10
	public EFriendAddFrom add_from; // 0x18
	public UIModelFriends <>4__this; // 0x20
	public uint booyah_times; // 0x28
	public uint saving_times; // 0x2C
	public uint match_times; // 0x30
	public bool need_slience; // 0x34

	// Methods

	// RVA: 0x4868054 Offset: 0x4868054 VA: 0x4868054
	public void .ctor() { }

	// RVA: 0x486805C Offset: 0x486805C VA: 0x486805C
	internal bool <AddFriendRequest>b__1(FriendAccountInfo x) { }

	// RVA: 0x4868080 Offset: 0x4868080 VA: 0x4868080
	internal void <AddFriendRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass304_0 // TypeDefIndex: 25968
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public ulong addee; // 0x18

	// Methods

	// RVA: 0x48684A4 Offset: 0x48684A4 VA: 0x48684A4
	public void .ctor() { }

	// RVA: 0x48684AC Offset: 0x48684AC VA: 0x48684AC
	internal void <RequestSetFavorFriendState>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4868800 Offset: 0x4868800 VA: 0x4868800
	internal void <RequestSetFavorFriendState>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass306_0 // TypeDefIndex: 25969
{

	// Fields
	public ulong adder; // 0x10
	public UIModelFriends <>4__this; // 0x18
	public CSFriendReq req; // 0x20
	public bool need_slience; // 0x28
	public bool needRefreshAssist; // 0x29

	// Methods

	// RVA: 0x4868AF8 Offset: 0x4868AF8 VA: 0x4868AF8
	public void .ctor() { }

	// RVA: 0x4868B00 Offset: 0x4868B00 VA: 0x4868B00
	internal bool <ConfirmFriendRequest>b__1(FriendAccountInfo x) { }

	// RVA: 0x4868B24 Offset: 0x4868B24 VA: 0x4868B24
	internal void <ConfirmFriendRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass307_0 // TypeDefIndex: 25970
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool need_slience; // 0x18
	public bool needRefreshAssist; // 0x19

	// Methods

	// RVA: 0x4869098 Offset: 0x4869098 VA: 0x4869098
	public void .ctor() { }

	// RVA: 0x48690A0 Offset: 0x48690A0 VA: 0x48690A0
	internal void <DeclineFriendRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass308_0 // TypeDefIndex: 25971
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool need_slience; // 0x18

	// Methods

	// RVA: 0x48690DC Offset: 0x48690DC VA: 0x48690DC
	public void .ctor() { }

	// RVA: 0x48690E4 Offset: 0x48690E4 VA: 0x48690E4
	internal void <BlockPlayerRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass309_0 // TypeDefIndex: 25972
{

	// Fields
	public UIModelFriends <>4__this; // 0x10
	public bool need_slience; // 0x18

	// Methods

	// RVA: 0x48691E0 Offset: 0x48691E0 VA: 0x48691E0
	public void .ctor() { }

	// RVA: 0x48691E8 Offset: 0x48691E8 VA: 0x48691E8
	internal void <CancelBlockRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass312_0 // TypeDefIndex: 25973
{

	// Fields
	public ulong read; // 0x10

	// Methods

	// RVA: 0x4869228 Offset: 0x4869228 VA: 0x4869228
	public void .ctor() { }

	// RVA: 0x4869230 Offset: 0x4869230 VA: 0x4869230
	internal bool <RequestReadFriendRequestList>b__1(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass313_0 // TypeDefIndex: 25974
{

	// Fields
	public FriendRequestStats friendData; // 0x10

	// Methods

	// RVA: 0x4869254 Offset: 0x4869254 VA: 0x4869254
	public void .ctor() { }

	// RVA: 0x486925C Offset: 0x486925C VA: 0x486925C
	internal bool <SetAssistDataRead>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass328_0 // TypeDefIndex: 25975
{

	// Fields
	public ulong account_id; // 0x10

	// Methods

	// RVA: 0x486928C Offset: 0x486928C VA: 0x486928C
	public void .ctor() { }

	// RVA: 0x4869294 Offset: 0x4869294 VA: 0x4869294
	internal bool <GetFriendInfo>b__0(FriendAccountInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass329_0 // TypeDefIndex: 25976
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x48692B8 Offset: 0x48692B8 VA: 0x48692B8
	public void .ctor() { }

	// RVA: 0x48692C0 Offset: 0x48692C0 VA: 0x48692C0
	internal bool <GetPlatformFriendInfo>b__0(FriendAccountInfo friendInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass330_0 // TypeDefIndex: 25977
{

	// Fields
	public ulong account_id; // 0x10

	// Methods

	// RVA: 0x48692E4 Offset: 0x48692E4 VA: 0x48692E4
	public void .ctor() { }

	// RVA: 0x48692EC Offset: 0x48692EC VA: 0x48692EC
	internal bool <BatchRemoveFriendsByAccountIDs>b__0(FriendAccountInfo x) { }

	// RVA: 0x4869310 Offset: 0x4869310 VA: 0x4869310
	internal bool <BatchRemoveFriendsByAccountIDs>b__4(FriendAccountInfo x) { }

	// RVA: 0x4869334 Offset: 0x4869334 VA: 0x4869334
	internal bool <BatchRemoveFriendsByAccountIDs>b__1(FriendAccountInfo info) { }

	// RVA: 0x4869358 Offset: 0x4869358 VA: 0x4869358
	internal bool <BatchRemoveFriendsByAccountIDs>b__2(FriendAccountInfo info) { }

	// RVA: 0x486937C Offset: 0x486937C VA: 0x486937C
	internal bool <BatchRemoveFriendsByAccountIDs>b__3(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass331_0 // TypeDefIndex: 25978
{

	// Fields
	public ulong account_id; // 0x10

	// Methods

	// RVA: 0x48693A0 Offset: 0x48693A0 VA: 0x48693A0
	public void .ctor() { }

	// RVA: 0x48693A8 Offset: 0x48693A8 VA: 0x48693A8
	internal bool <RemoveFriendByAccountID>b__0(FriendAccountInfo x) { }

	// RVA: 0x48693CC Offset: 0x48693CC VA: 0x48693CC
	internal bool <RemoveFriendByAccountID>b__4(FriendAccountInfo x) { }

	// RVA: 0x48693F0 Offset: 0x48693F0 VA: 0x48693F0
	internal bool <RemoveFriendByAccountID>b__1(FriendAccountInfo info) { }

	// RVA: 0x4869414 Offset: 0x4869414 VA: 0x4869414
	internal bool <RemoveFriendByAccountID>b__2(FriendAccountInfo info) { }

	// RVA: 0x4869438 Offset: 0x4869438 VA: 0x4869438
	internal bool <RemoveFriendByAccountID>b__3(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass332_0 // TypeDefIndex: 25979
{

	// Fields
	public FriendAccountInfo info; // 0x10

	// Methods

	// RVA: 0x486945C Offset: 0x486945C VA: 0x486945C
	public void .ctor() { }

	// RVA: 0x4869464 Offset: 0x4869464 VA: 0x4869464
	internal bool <AddFriendWithPresence>b__0(FriendAccountInfo x) { }

	// RVA: 0x4869494 Offset: 0x4869494 VA: 0x4869494
	internal bool <AddFriendWithPresence>b__1(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass340_0 // TypeDefIndex: 25980
{

	// Fields
	public GroupMemberInfo member; // 0x10

	// Methods

	// RVA: 0x48694C4 Offset: 0x48694C4 VA: 0x48694C4
	public void .ctor() { }

	// RVA: 0x48694CC Offset: 0x48694CC VA: 0x48694CC
	internal bool <RefreshRecentTeamPlayers>b__0(FriendAccountInfo x) { }

	// RVA: 0x48694FC Offset: 0x48694FC VA: 0x48694FC
	internal bool <RefreshRecentTeamPlayers>b__1(ClanMember x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass342_0 // TypeDefIndex: 25981
{

	// Fields
	public GroupMemberInfo member; // 0x10

	// Methods

	// RVA: 0x4869534 Offset: 0x4869534 VA: 0x4869534
	public void .ctor() { }

	// RVA: 0x486953C Offset: 0x486953C VA: 0x486953C
	internal bool <RecommendFriendWhileInTeam>b__0(FriendAccountInfo x) { }

	// RVA: 0x486956C Offset: 0x486956C VA: 0x486956C
	internal bool <RecommendFriendWhileInTeam>b__1(ClanMember x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass342_1 // TypeDefIndex: 25982
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x48695A4 Offset: 0x48695A4 VA: 0x48695A4
	public void .ctor() { }

	// RVA: 0x48695AC Offset: 0x48695AC VA: 0x48695AC
	internal bool <RecommendFriendWhileInTeam>b__2(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass344_0 // TypeDefIndex: 25983
{

	// Fields
	public ulong teamMate; // 0x10

	// Methods

	// RVA: 0x48695D0 Offset: 0x48695D0 VA: 0x48695D0
	public void .ctor() { }

	// RVA: 0x48695D8 Offset: 0x48695D8 VA: 0x48695D8
	internal bool <RecommendFriendAfterMatch>b__2(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass345_0 // TypeDefIndex: 25984
{

	// Fields
	public UIModelMatch modelMatch; // 0x10

	// Methods

	// RVA: 0x48695FC Offset: 0x48695FC VA: 0x48695FC
	public void .ctor() { }

	// RVA: 0x4869604 Offset: 0x4869604 VA: 0x4869604
	internal bool <RecommendMVPGroupAfterMatch>b__3(ulong item) { }

	// RVA: 0x4869628 Offset: 0x4869628 VA: 0x4869628
	internal bool <RecommendMVPGroupAfterMatch>b__1(TeammateStats item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass394_0 // TypeDefIndex: 25985
{

	// Fields
	public ulong friendId; // 0x10

	// Methods

	// RVA: 0x4869658 Offset: 0x4869658 VA: 0x4869658
	public void .ctor() { }

	// RVA: 0x4869660 Offset: 0x4869660 VA: 0x4869660
	internal bool <GetCommonFriendsList>b__0(FriendAccountInfo f) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass399_0 // TypeDefIndex: 25986
{

	// Fields
	public FriendAccountInfo accountInfo; // 0x10

	// Methods

	// RVA: 0x4869684 Offset: 0x4869684 VA: 0x4869684
	public void .ctor() { }

	// RVA: 0x486968C Offset: 0x486968C VA: 0x486968C
	internal bool <SetFriendAccountInfoDetail>b__0(FriendAccountInfo info) { }

	// RVA: 0x48696BC Offset: 0x48696BC VA: 0x48696BC
	internal bool <SetFriendAccountInfoDetail>b__1(FriendAccountInfo info) { }

	// RVA: 0x48696EC Offset: 0x48696EC VA: 0x48696EC
	internal bool <SetFriendAccountInfoDetail>b__2(FriendAccountInfo info) { }
}
