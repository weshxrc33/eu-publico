// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelGroup : UIBaseModel // TypeDefIndex: 26124
{

	// Fields
	[CompilerGenerated]
	private bool <PendingHonorChallengeSelected>k__BackingField; // 0x1C
	private UIModelGroup.AcceptInviteCache m_acceptInviteCache; // 0x20
	private UIModelGroup.AcceptJoinCache m_acceptJoinCache; // 0x28
	public List<UIModelGroup.GroupUpgradeToJoinCacheData> groupUpgradeToJoinCacheList; // 0x30
	public GroupInfo GroupInfo; // 0x38
	public GroupMemberInfo MyInfo; // 0x40
	public GroupMemberInfo LeaderInfo; // 0x48
	public GroupInviteNtf InviterGroupInfo; // 0x50
	public GroupInviteNtf InGameGroupInviteNtf; // 0x58
	private List<ulong> m_GroupMemberIds; // 0x60
	public MHDHIJFMCHE GroupMode; // 0x68
	public bool IntraTeamDuel; // 0x6C
	public bool IsAutoMatch; // 0x6D
	public bool AllReady; // 0x6E
	public int ReadyCnt; // 0x70
	public int QuickMatchReadtCnt; // 0x74
	public int InGameGroupReadyCnt; // 0x78
	public ulong LastGetRemindTimeStamp; // 0x80
	private int m_SpecialReason; // 0x88
	public static int GROUP_DUO_MEMBER_COUNT; // 0x0
	public static int GROUP_QUARD_MEMBER_COUNT; // 0x4
	public const uint PropID_GroupInfo_Update = 2;
	public const uint PropID_GroupInfo_Clear = 4;
	public const uint PropID_AvailableMap_Change = 8;
	public const uint PropID_NotAvailableMode_Change = 16;
	public const uint PropID_GroupMemberInfoSetShare_Change = 16;
	public const uint PropID_RematchTeamInfo_Change = 32;
	public const uint PropID_NewbieTeamUpRecommendList_Change = 64;
	public const uint PropID_GroupMode_Change = 128;
	public const uint PropID_GroupReady_Change = 256;
	public const uint PropID_GroupSetShareInvalid_Change = 512;
	public const uint PropID_WorkshopMapVersions_Change = 1024;
	public const string PREF_KEY_MANUAL_SOLO = "BR_Team_Mode_Manual_Solo_";
	private UIModelGroup.IntentToDo m_IntentAfterCreate; // 0x8C
	public MapModeData PendingPeakMapMode; // 0x90
	public bool NeedSwitchToPeakAfterQuit; // 0x98
	private bool m_WasInMixedInGameState; // 0x99
	private bool m_CacheInvite; // 0x9A
	private float m_NextTransferLeaderTime; // 0x9C
	private ulong InviteId; // 0xA0
	private string InviteRegion; // 0xA8
	private uint m_GroupMinLadder; // 0xB0
	private uint m_GroupMaxLadder; // 0xB4
	private bool m_CanClickMatchBtn; // 0xB8
	private bool m_AutoGrowModeByStatus; // 0xB9
	private List<TeamingRankRuleDesc> m_TeamingRankRuleDescList; // 0xC0
	private const uint Bronze_Grade = 1;
	private const int TeamingRankRuleModeBase = 1000;
	public List<string> m_MemberLackMap; // 0xC8
	private uint m_InviteLadderLimitMin; // 0xD0
	private uint m_InviteLadderLimitMax; // 0xD4
	private bool m_SendRecruitToFriend; // 0xD8
	private bool m_ShowTeamCodeUpdateTips; // 0xD9
	private bool m_GroupCodeHasChange; // 0xDA
	private Dictionary<string, SceneEditSlotInfo> m_GroupUGCInfoDict; // 0xE0
	private Dictionary<uint, List<TeamingRankRuleDesc>> m_TeamingRankRuleDescDict; // 0xE8
	private List<TeamingScoreRuleDesc> m_TeamingScoreRuleDescList; // 0xF0
	private Dictionary<uint, List<TeamingScoreRuleDesc>> m_TeamingScoreRuleDescDict; // 0xF8
	private bool m_SoftIsolationConfirmDismissed; // 0x100
	public Dictionary<ulong, int> MemberId2GroupIndex; // 0x108
	private RematchTeamInfo m_RematchTeamInfo; // 0x110
	private readonly List<UIPostMatchTeamUpCountDownController.PlayerData> m_SortedRematchPlayers; // 0x118
	private readonly List<UIPostMatchTeamUpCountDownController.PlayerData> m_PostMatchTeamUpTeammates; // 0x120
	private bool m_IsRematchAccepted; // 0x128
	private bool m_IsRematchRefused; // 0x129
	private bool m_IsRematchTeammateAccepted; // 0x12A
	private bool m_IsRematchPassiveAcceptCompleted; // 0x12B
	private bool m_RematchQuitSend; // 0x12C
	private bool m_RematchHasSentLog; // 0x12D
	private ulong m_RematchEndTimestamp; // 0x130
	private ulong m_RematchStartTimestamp; // 0x138
	private ulong m_RematchTeamId; // 0x140
	private uint m_RematchReason; // 0x148
	private ulong m_RematchMvpUserId; // 0x150
	private uint m_RematchTotalKills; // 0x158
	private uint m_RematchTotalRevives; // 0x15C
	private float m_RematchAvgRating; // 0x160
	private UIModelGroup.ERematchLogResult m_RematchLogResult; // 0x164
	private ulong m_RematchFightOnGroupId; // 0x168
	private ERematch.QuitReason m_LastLocalQuitReason; // 0x170
	private ulong m_PendingRematchMatchId; // 0x178
	public bool NeedProcessAcceptInvite; // 0x180
	public bool NeedProcessAcceptJoin; // 0x181
	public bool NeedProcessGroupUpgradeToJoin; // 0x182
	public List<GameObject> GroupAnimBgGameObject; // 0x188
	[CompilerGenerated]
	private bool <IsAutoAcceptingRequest>k__BackingField; // 0x190
	[CompilerGenerated]
	private UIModelGroup.GroupAcceptSource <LastGroupAcceptSource>k__BackingField; // 0x194
	public bool IsNewbieTeamUpRecommendUser; // 0x198
	public TeamUpRecommendAccountInfo NewbieTeamUpRecommendInfo; // 0x1A0
	private ulong m_LastShowNewbieTeamUpRecommendTs; // 0x1A8
	private bool m_NeedChangeGroupUIState; // 0x1B0
	public MHDHIJFMCHE UITestGroupMode; // 0x1B4
	private bool m_CanShowTestGtoupUI; // 0x1B8
	private bool m_NeedRequestPlayAfterCreateGroup; // 0x1B9
	private bool m_IsAffectedByDefaultTeamMode; // 0x1BA
	public bool HDEnterTeam; // 0x1BB
	private bool m_IsInGroup; // 0x1BC
	public bool RepairIdleReturnInGroup; // 0x1BD
	private string m_GroupCaptainNickName; // 0x1C0
	[CompilerGenerated]
	private bool <IsGroupLeader>k__BackingField; // 0x1C8
	[CompilerGenerated]
	private bool <IsNeedSendMessage>k__BackingField; // 0x1C9
	[CompilerGenerated]
	private bool <IsMixGroupInGame>k__BackingField; // 0x1CA
	private bool m_IsGroupPublic; // 0x1CB
	[CompilerGenerated]
	private UIModelGroup.ETeamRankLimitState <TeamRankLimitState>k__BackingField; // 0x1CC
	[CompilerGenerated]
	private UIModelGroup.ETrioRankBanState <TrioRankBanState>k__BackingField; // 0x1D0
	[CompilerGenerated]
	private bool <IsTrioRankBanned>k__BackingField; // 0x1D4
	[CompilerGenerated]
	private bool <IsBannedTrioRank>k__BackingField; // 0x1D5
	[CompilerGenerated]
	private bool <IsTeamRankInPreLimit>k__BackingField; // 0x1D6
	[CompilerGenerated]
	private bool <IsTeamRankLimited>k__BackingField; // 0x1D7
	[CompilerGenerated]
	private uint <TeamRankMinLimit>k__BackingField; // 0x1D8
	[CompilerGenerated]
	private uint <TeamRankMaxLimit>k__BackingField; // 0x1DC
	[CompilerGenerated]
	private uint <TeamRankUnlimitedCount>k__BackingField; // 0x1E0
	private List<GroupMemberInfo> m_TeamRankLimitedMembers; // 0x1E8
	[CompilerGenerated]
	private bool <IsSoftIsolated>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private bool <IsSoftIsolatedForSelf>k__BackingField; // 0x1F1
	private UIModelGroup.ELeaveGroupType m_LeaveGroupType; // 0x1F4
	private UIModelGroup.NewbieRecruitQuickJoinAfterLeaveIntentInfo m_NewbieRecruitQuickJoinAfterLeaveIntent; // 0x1F8
	private bool m_IsNewbieRecruitQuickJoinFlow; // 0x200
	private List<GroupAcceptJoinReq> m_JoinFriendDataList; // 0x208
	private List<InviteFriendData> m_InviteFriendDataList; // 0x210
	private List<InviteFriendData> m_InviteFriendAfterCreateGroupDataList; // 0x218
	private bool m_HasTeamInvite; // 0x220
	private ulong m_ClanRecommenderAccountId; // 0x228
	private string m_LastRecommendClanTime; // 0x230
	private Dictionary<ulong, ulong> m_IgnoreGroupMemberInviteDict; // 0x238
	private List<TeamUpRecommendAccountInfo> m_TeamUpRecommendList_BR_Quad; // 0x240
	private List<TeamUpRecommendAccountInfo> m_TeamUpRecommendList_BR_Dual; // 0x248
	private List<TeamUpRecommendAccountInfo> m_TeamUpRecommendList_CS; // 0x250
	private List<ulong> m_TeamUpRecommendedList_BR_Quad; // 0x258
	private List<ulong> m_TeamUpRecommendedList_BR_Dual; // 0x260
	private List<ulong> m_TeamUpRecommendedList_CS; // 0x268
	private Dictionary<ulong, uint> m_DicTeamUpRecommendCommonFriends; // 0x270
	private List<RankingStatsSummary> m_TeamUpRecommendStats; // 0x278
	private List<TeamUpRecommendConfigDesc> m_TeamUpRecommendConfigDesc; // 0x280
	private RecommendShowData m_HighTeamUpRecommendStats; // 0x288
	public TeamUpRecommendAccountInfo InviteGroupBoxLastShowRecommendPlayer; // 0x290
	public bool IsIrgoreTeamUpRecommend; // 0x298
	public ulong LastShowTeamUpRecommendLobbyNotificationTs; // 0x2A0
	public ulong LastFloatingWindowTs; // 0x2A8
	private ulong LastRequestTeamUpRecommendTs; // 0x2B0
	private ERecommendSource m_RecommendSource; // 0x2B8
	private Dictionary<ulong, ulong> m_IgnorePlayerDict; // 0x2C0
	public EGroup.InviteeType LastInviteeType; // 0x2C8
	public ulong LastParticipantId; // 0x2D0
	private List<UIModelGroup.IntentInviteInfo> m_IntentInviteInfoList; // 0x2D8
	private List<UIModelGroup.IntentRequestJoinInfo> m_IntentRequestJoinInfoList; // 0x2E0
	public bool EnableEmulatorWarning; // 0x2E8
	private bool m_HasPopedEmulatorWarningTip; // 0x2E9
	public Action AutoRoomMatchMaking; // 0x2F0
	private const string REMATCH_FRIEND_REC_PUSHED_PREFIX = "RematchFriendRecPushed_";
	private ulong m_RematchTrackedGroupId; // 0x2F8
	private readonly Dictionary<ulong, UIModelGroup.RematchCoPlayData> m_RematchCoPlayDict; // 0x300
	private readonly List<RecommendFriendInfo> m_PendingRematchFriendRecInfos; // 0x308

	// Properties
	public bool PendingHonorChallengeSelected { get; set; }
	public bool RematchHasSentLog { get; set; }
	public bool IsAutoAcceptingRequest { get; set; }
	public UIModelGroup.GroupAcceptSource LastGroupAcceptSource { get; set; }
	public bool IsInGroup { get; set; }
	public string GroupCapatainNickName { get; set; }
	public bool IsGroupLeader { get; set; }
	public bool IsNeedSendMessage { get; set; }
	public bool IsMixGroupInGame { get; set; }
	public bool IsGroupPublic { get; set; }
	public bool IsLimitedTimeRankMatch { get; }
	public bool IsRankingMatch { get; }
	public bool IsClanWarMatch { get; }
	public bool IsClanWarChampionshipMatch { get; }
	public bool GroupCodeHasChange { get; set; }
	public bool ShowTeamCodeUpdateTips { get; set; }
	public bool canClickMatchBtn { get; }
	public uint groupMinLadder { get; }
	public uint groupMaxLadder { get; }
	public UIModelGroup.ETeamRankLimitState TeamRankLimitState { get; set; }
	public UIModelGroup.ETrioRankBanState TrioRankBanState { get; set; }
	public bool IsTrioRankBanned { get; set; }
	public bool IsBannedTrioRank { get; set; }
	public bool IsTeamRankInPreLimit { get; set; }
	public bool IsTeamRankLimited { get; set; }
	public uint TeamRankMinLimit { get; set; }
	public uint TeamRankMaxLimit { get; set; }
	public uint TeamRankUnlimitedCount { get; set; }
	public List<GroupMemberInfo> TeamRankLimitedMembers { get; }
	public bool IsSoftIsolated { get; set; }
	public bool IsSoftIsolatedForSelf { get; set; }
	public UIModelGroup.ELeaveGroupType leaveGroupType { get; set; }
	public bool IsNewbieRecruitQuickJoinFlow { get; }
	public bool IsCSRankingMatch { get; }
	public bool IsCSPeakMatch { get; }
	public bool ISHCRankingMatch { get; }
	public uint GameMode { get; }
	public uint MatchMode { get; }
	public bool HasTeamInvite { get; set; }
	public ulong ClanRecommenderAccountId { get; }
	public List<TeamUpRecommendAccountInfo> TeamUpRecommendList { get; set; }
	public List<ulong> TeamUpRecommendedList { get; set; }
	public RecommendShowData HighTeamUpRecommendStats { get; }
	public ERecommendSource RecommendSource { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x489137C Offset: 0x489137C VA: 0x489137C
	public bool get_PendingHonorChallengeSelected() { }

	[CompilerGenerated]
	// RVA: 0x4891384 Offset: 0x4891384 VA: 0x4891384
	private void set_PendingHonorChallengeSelected(bool value) { }

	// RVA: 0x489138C Offset: 0x489138C VA: 0x489138C
	private EGroup.InviteChannelType GetChangedInviteChannelType(EGroup.InviteeType inviteeType) { }

	// RVA: 0x4891410 Offset: 0x4891410 VA: 0x4891410 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4891470 Offset: 0x4891470 VA: 0x4891470
	private void SetGroupModeState(MHDHIJFMCHE groupMode, bool intraTeamDuel) { }

	// RVA: 0x48915D8 Offset: 0x48915D8 VA: 0x48915D8
	public void SyncHonorChallengeSelectedFromGroupInfo() { }

	// RVA: 0x489165C Offset: 0x489165C VA: 0x489165C
	public bool get_RematchHasSentLog() { }

	// RVA: 0x48916B4 Offset: 0x48916B4 VA: 0x48916B4
	public void set_RematchHasSentLog(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4891714 Offset: 0x4891714 VA: 0x4891714
	public bool get_IsAutoAcceptingRequest() { }

	[CompilerGenerated]
	// RVA: 0x489171C Offset: 0x489171C VA: 0x489171C
	public void set_IsAutoAcceptingRequest(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4891724 Offset: 0x4891724 VA: 0x4891724
	public UIModelGroup.GroupAcceptSource get_LastGroupAcceptSource() { }

	[CompilerGenerated]
	// RVA: 0x489172C Offset: 0x489172C VA: 0x489172C
	private void set_LastGroupAcceptSource(UIModelGroup.GroupAcceptSource value) { }

	// RVA: 0x4891734 Offset: 0x4891734 VA: 0x4891734
	public void ClearLastGroupAcceptSource() { }

	// RVA: 0x489178C Offset: 0x489178C VA: 0x489178C
	public bool CanTriggerNewbieTeamUpRecommend() { }

	// RVA: 0x4891AD8 Offset: 0x4891AD8 VA: 0x4891AD8
	public void RecordNewbieTeamUpRecommendShowTime() { }

	// RVA: 0x4891910 Offset: 0x4891910 VA: 0x4891910
	public bool IsNewBieRecruitOpen() { }

	// RVA: 0x4891B90 Offset: 0x4891B90 VA: 0x4891B90
	public void CacheInviteData(ulong id, string region) { }

	// RVA: 0x4891C20 Offset: 0x4891C20 VA: 0x4891C20
	public void ClearCacheInviteData() { }

	// RVA: 0x4891CB0 Offset: 0x4891CB0 VA: 0x4891CB0
	public void SendCacheData() { }

	// RVA: 0x4892448 Offset: 0x4892448 VA: 0x4892448
	public void SendSocialBufAutoMessage() { }

	// RVA: 0x48925F8 Offset: 0x48925F8 VA: 0x48925F8
	public void SendSwitchModeToClanWarMessage() { }

	// RVA: 0x4892734 Offset: 0x4892734 VA: 0x4892734
	public void SendSwitchModeToTournamentMessage() { }

	// RVA: 0x4892870 Offset: 0x4892870 VA: 0x4892870
	public void OnInGameItemCountChange(Item item, Item originItem) { }

	// RVA: 0x4892B50 Offset: 0x4892B50 VA: 0x4892B50
	public void TryRecordManualSoloPreference() { }

	// RVA: 0x4892E84 Offset: 0x4892E84 VA: 0x4892E84
	public void ClearManualSoloPreferenceIfExists() { }

	// RVA: 0x4892FDC Offset: 0x4892FDC VA: 0x4892FDC
	public bool IsAffectedByDefaultTeamMode() { }

	// RVA: 0x4893034 Offset: 0x4893034 VA: 0x4893034
	public void ClearDefaultTeamModeAffectedFlag() { }

	// RVA: 0x489308C Offset: 0x489308C VA: 0x489308C
	public void SetShowTestGroupUIState(bool state) { }

	// RVA: 0x4892D98 Offset: 0x4892D98 VA: 0x4892D98
	private string GetManualSoloPreferenceKey() { }

	// RVA: 0x48930EC Offset: 0x48930EC VA: 0x48930EC
	private bool HasManualSoloPreference(string logPrefix = "") { }

	// RVA: 0x4893444 Offset: 0x4893444 VA: 0x4893444
	public void RequestPlayAfterCreateGroup() { }

	// RVA: 0x4893548 Offset: 0x4893548 VA: 0x4893548
	public void SetNeedRequestPlayAfterCreateGroupState(bool state) { }

	// RVA: 0x48935A8 Offset: 0x48935A8 VA: 0x48935A8
	private bool CheckAndSetGroupMode(ESwitch.SwitchFunc switchFunc, MHDHIJFMCHE groupMode, uint[] playerLimits, ulong endNum) { }

	// RVA: 0x48938CC Offset: 0x48938CC VA: 0x48938CC
	public void SetTestGroupMode() { }

	// RVA: 0x4894038 Offset: 0x4894038 VA: 0x4894038
	public bool CheckChangeGroupUIState(bool force = false) { }

	// RVA: 0x489426C Offset: 0x489426C VA: 0x489426C
	public bool CheckShowSoloUI() { }

	// RVA: 0x48942EC Offset: 0x48942EC VA: 0x48942EC
	public bool CheckShowInGroupAndSolo() { }

	// RVA: 0x48929A8 Offset: 0x48929A8 VA: 0x48929A8
	private void OnPveInGameItemCountChange() { }

	// RVA: 0x4894550 Offset: 0x4894550 VA: 0x4894550
	public bool get_IsInGroup() { }

	// RVA: 0x48945A8 Offset: 0x48945A8 VA: 0x48945A8
	public void set_IsInGroup(bool value) { }

	// RVA: 0x4894608 Offset: 0x4894608 VA: 0x4894608
	public string get_GroupCapatainNickName() { }

	// RVA: 0x4894668 Offset: 0x4894668 VA: 0x4894668
	private void set_GroupCapatainNickName(string value) { }

	[CompilerGenerated]
	// RVA: 0x48946D8 Offset: 0x48946D8 VA: 0x48946D8
	public bool get_IsGroupLeader() { }

	[CompilerGenerated]
	// RVA: 0x48946E0 Offset: 0x48946E0 VA: 0x48946E0
	private void set_IsGroupLeader(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48946E8 Offset: 0x48946E8 VA: 0x48946E8
	public bool get_IsNeedSendMessage() { }

	[CompilerGenerated]
	// RVA: 0x48946F0 Offset: 0x48946F0 VA: 0x48946F0
	public void set_IsNeedSendMessage(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48946F8 Offset: 0x48946F8 VA: 0x48946F8
	public bool get_IsMixGroupInGame() { }

	[CompilerGenerated]
	// RVA: 0x4894700 Offset: 0x4894700 VA: 0x4894700
	public void set_IsMixGroupInGame(bool value) { }

	// RVA: 0x4894708 Offset: 0x4894708 VA: 0x4894708
	public bool get_IsGroupPublic() { }

	// RVA: 0x4894760 Offset: 0x4894760 VA: 0x4894760
	public void set_IsGroupPublic(bool value) { }

	// RVA: 0x48947C0 Offset: 0x48947C0 VA: 0x48947C0
	public bool get_IsLimitedTimeRankMatch() { }

	// RVA: 0x48948BC Offset: 0x48948BC VA: 0x48948BC
	public bool get_IsRankingMatch() { }

	// RVA: 0x4894994 Offset: 0x4894994 VA: 0x4894994
	public bool get_IsClanWarMatch() { }

	// RVA: 0x4894A64 Offset: 0x4894A64 VA: 0x4894A64
	public bool get_IsClanWarChampionshipMatch() { }

	// RVA: 0x4894B3C Offset: 0x4894B3C VA: 0x4894B3C
	public bool get_GroupCodeHasChange() { }

	// RVA: 0x4894B9C Offset: 0x4894B9C VA: 0x4894B9C
	public void set_GroupCodeHasChange(bool value) { }

	// RVA: 0x4894C04 Offset: 0x4894C04 VA: 0x4894C04
	public bool get_ShowTeamCodeUpdateTips() { }

	// RVA: 0x4894C64 Offset: 0x4894C64 VA: 0x4894C64
	public void set_ShowTeamCodeUpdateTips(bool value) { }

	// RVA: 0x4894CCC Offset: 0x4894CCC VA: 0x4894CCC
	public bool get_canClickMatchBtn() { }

	// RVA: 0x4894D24 Offset: 0x4894D24 VA: 0x4894D24
	public uint get_groupMinLadder() { }

	// RVA: 0x4894D84 Offset: 0x4894D84 VA: 0x4894D84
	public uint get_groupMaxLadder() { }

	[CompilerGenerated]
	// RVA: 0x4894DE4 Offset: 0x4894DE4 VA: 0x4894DE4
	public UIModelGroup.ETeamRankLimitState get_TeamRankLimitState() { }

	[CompilerGenerated]
	// RVA: 0x4894DEC Offset: 0x4894DEC VA: 0x4894DEC
	private void set_TeamRankLimitState(UIModelGroup.ETeamRankLimitState value) { }

	[CompilerGenerated]
	// RVA: 0x4894DF4 Offset: 0x4894DF4 VA: 0x4894DF4
	public UIModelGroup.ETrioRankBanState get_TrioRankBanState() { }

	[CompilerGenerated]
	// RVA: 0x4894DFC Offset: 0x4894DFC VA: 0x4894DFC
	private void set_TrioRankBanState(UIModelGroup.ETrioRankBanState value) { }

	[CompilerGenerated]
	// RVA: 0x4894E04 Offset: 0x4894E04 VA: 0x4894E04
	public bool get_IsTrioRankBanned() { }

	[CompilerGenerated]
	// RVA: 0x4894E0C Offset: 0x4894E0C VA: 0x4894E0C
	private void set_IsTrioRankBanned(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4894E14 Offset: 0x4894E14 VA: 0x4894E14
	public bool get_IsBannedTrioRank() { }

	[CompilerGenerated]
	// RVA: 0x4894E1C Offset: 0x4894E1C VA: 0x4894E1C
	private void set_IsBannedTrioRank(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4894E24 Offset: 0x4894E24 VA: 0x4894E24
	public bool get_IsTeamRankInPreLimit() { }

	[CompilerGenerated]
	// RVA: 0x4894E2C Offset: 0x4894E2C VA: 0x4894E2C
	private void set_IsTeamRankInPreLimit(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4894E34 Offset: 0x4894E34 VA: 0x4894E34
	public bool get_IsTeamRankLimited() { }

	[CompilerGenerated]
	// RVA: 0x4894E3C Offset: 0x4894E3C VA: 0x4894E3C
	private void set_IsTeamRankLimited(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4894E44 Offset: 0x4894E44 VA: 0x4894E44
	public uint get_TeamRankMinLimit() { }

	[CompilerGenerated]
	// RVA: 0x4894E4C Offset: 0x4894E4C VA: 0x4894E4C
	private void set_TeamRankMinLimit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4894E54 Offset: 0x4894E54 VA: 0x4894E54
	public uint get_TeamRankMaxLimit() { }

	[CompilerGenerated]
	// RVA: 0x4894E5C Offset: 0x4894E5C VA: 0x4894E5C
	private void set_TeamRankMaxLimit(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4894E64 Offset: 0x4894E64 VA: 0x4894E64
	public uint get_TeamRankUnlimitedCount() { }

	[CompilerGenerated]
	// RVA: 0x4894E6C Offset: 0x4894E6C VA: 0x4894E6C
	private void set_TeamRankUnlimitedCount(uint value) { }

	// RVA: 0x4894E74 Offset: 0x4894E74 VA: 0x4894E74
	public List<GroupMemberInfo> get_TeamRankLimitedMembers() { }

	[CompilerGenerated]
	// RVA: 0x4894ED4 Offset: 0x4894ED4 VA: 0x4894ED4
	public bool get_IsSoftIsolated() { }

	[CompilerGenerated]
	// RVA: 0x4894EDC Offset: 0x4894EDC VA: 0x4894EDC
	private void set_IsSoftIsolated(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4894EE4 Offset: 0x4894EE4 VA: 0x4894EE4
	public bool get_IsSoftIsolatedForSelf() { }

	[CompilerGenerated]
	// RVA: 0x4894EEC Offset: 0x4894EEC VA: 0x4894EEC
	private void set_IsSoftIsolatedForSelf(bool value) { }

	// RVA: 0x4894EF4 Offset: 0x4894EF4 VA: 0x4894EF4
	public void set_leaveGroupType(UIModelGroup.ELeaveGroupType value) { }

	// RVA: 0x4894F54 Offset: 0x4894F54 VA: 0x4894F54
	public UIModelGroup.ELeaveGroupType get_leaveGroupType() { }

	// RVA: 0x4894FAC Offset: 0x4894FAC VA: 0x4894FAC
	public bool get_IsNewbieRecruitQuickJoinFlow() { }

	// RVA: 0x4895004 Offset: 0x4895004 VA: 0x4895004
	public bool get_IsCSRankingMatch() { }

	// RVA: 0x48950DC Offset: 0x48950DC VA: 0x48950DC
	public bool get_IsCSPeakMatch() { }

	// RVA: 0x48951B4 Offset: 0x48951B4 VA: 0x48951B4
	public bool get_ISHCRankingMatch() { }

	// RVA: 0x489528C Offset: 0x489528C VA: 0x489528C
	public uint get_GameMode() { }

	// RVA: 0x4895354 Offset: 0x4895354 VA: 0x4895354
	public uint get_MatchMode() { }

	// RVA: 0x48953CC Offset: 0x48953CC VA: 0x48953CC
	public bool get_HasTeamInvite() { }

	// RVA: 0x489542C Offset: 0x489542C VA: 0x489542C
	public void set_HasTeamInvite(bool value) { }

	// RVA: 0x4895494 Offset: 0x4895494 VA: 0x4895494
	public ulong get_ClanRecommenderAccountId() { }

	// RVA: 0x48954F4 Offset: 0x48954F4 VA: 0x48954F4
	public void AddIgnoreGroupMemberInvite(ulong accountId) { }

	// RVA: 0x4895654 Offset: 0x4895654 VA: 0x4895654
	public void RemoveIgnoreGroupMemberInvite(ulong accountId) { }

	// RVA: 0x4895730 Offset: 0x4895730 VA: 0x4895730
	public bool CheckIsInIgnoreGroupMemberInviteList(ulong accountId) { }

	// RVA: 0x489587C Offset: 0x489587C VA: 0x489587C
	public List<TeamUpRecommendAccountInfo> get_TeamUpRecommendList() { }

	// RVA: 0x4895940 Offset: 0x4895940 VA: 0x4895940
	public void set_TeamUpRecommendList(List<TeamUpRecommendAccountInfo> value) { }

	// RVA: 0x4895A28 Offset: 0x4895A28 VA: 0x4895A28
	private List<TeamUpRecommendAccountInfo> GetTeamUpRecommendListByGroupInfo(uint gameMode, uint groupMode) { }

	// RVA: 0x4895B20 Offset: 0x4895B20 VA: 0x4895B20
	public List<ulong> get_TeamUpRecommendedList() { }

	// RVA: 0x4895BE4 Offset: 0x4895BE4 VA: 0x4895BE4
	public void set_TeamUpRecommendedList(List<ulong> value) { }

	// RVA: 0x4895CCC Offset: 0x4895CCC VA: 0x4895CCC
	private List<ulong> GetTeamUpRecommendedListByGroupInfo(uint gameMode, uint groupMode) { }

	// RVA: 0x4895DC4 Offset: 0x4895DC4 VA: 0x4895DC4
	public RecommendShowData get_HighTeamUpRecommendStats() { }

	// RVA: 0x48960C4 Offset: 0x48960C4 VA: 0x48960C4
	public ERecommendSource get_RecommendSource() { }

	// RVA: 0x4896124 Offset: 0x4896124 VA: 0x4896124
	public void AddIgnorePlayer(ulong accountId) { }

	// RVA: 0x4896284 Offset: 0x4896284 VA: 0x4896284
	public void RemoveIgnorePlayer(ulong accountId) { }

	// RVA: 0x4896360 Offset: 0x4896360 VA: 0x4896360
	public bool HasRelationshipPlayerInGroup(ulong friendID) { }

	[IDTag(0)]
	// RVA: 0x4896518 Offset: 0x4896518 VA: 0x4896518
	public GroupMemberInfo GetCurrentGroupLWHonorDefeatedMember(IEnumerable<ulong> opponentIDs, ulong selfAccountID = 0) { }

	[IDTag(1)]
	// RVA: 0x48969D0 Offset: 0x48969D0 VA: 0x48969D0
	public GroupMemberInfo GetCurrentGroupLWHonorDefeatedMember(IEnumerable<LWHonorWinInfo> honorWins) { }

	// RVA: 0x4896E54 Offset: 0x4896E54 VA: 0x4896E54
	public bool HasSocialBufPlayerInGroup() { }

	// RVA: 0x4897164 Offset: 0x4897164 VA: 0x4897164
	public bool IsPlayerHasSocialBuf(GroupMemberInfo member) { }

	// RVA: 0x489720C Offset: 0x489720C VA: 0x489720C
	public FastGroupInvite.EGameBuffIconType GetGameBuffIconType() { }

	// RVA: 0x489707C Offset: 0x489707C VA: 0x489707C
	public bool IsCurGameModeTeamUpGameBufValid() { }

	// RVA: 0x48973FC Offset: 0x48973FC VA: 0x48973FC
	public List<string> GetHasSocialBufPlayerNames() { }

	// RVA: 0x48977AC Offset: 0x48977AC VA: 0x48977AC
	public void clearNextTransferLeaderTime() { }

	// RVA: 0x4897818 Offset: 0x4897818 VA: 0x4897818
	public bool CheckIsInIgnoreList(ulong accountId) { }

	// RVA: 0x4897964 Offset: 0x4897964 VA: 0x4897964
	public bool ReachMaxGroupCount() { }

	// RVA: 0x4897A10 Offset: 0x4897A10 VA: 0x4897A10
	public bool IsShowMatchResultInviteBtn() { }

	// RVA: 0x4897B7C Offset: 0x4897B7C VA: 0x4897B7C
	public bool CheckIsMatchMaking(bool showTips = true) { }

	// RVA: 0x4897CCC Offset: 0x4897CCC VA: 0x4897CCC
	public void CancelMatchMaking() { }

	// RVA: 0x4897E5C Offset: 0x4897E5C VA: 0x4897E5C
	public void RequestCreateGroup(List<uint> map_ids, bool isRanking = false, uint game_mode = 1, MHDHIJFMCHE group_mode = 1, uint difficulty = 0, uint match_mode = 1, EGroup.CreateFromType fromType = 1, bool isRandomMap = false, uint requireRank = 0, string groupTag = "", uint requireMaxRank = 0, bool intraTeamDuel = false, ulong rematch_team_id = 0, long rematch_end_timestamp = 0, Action onSendSuccess, Func<bool> canSend) { }

	// RVA: 0x48981EC Offset: 0x48981EC VA: 0x48981EC
	private void RequestCreateGroupInternal(List<uint> map_ids, bool isRanking = false, uint game_mode = 1, MHDHIJFMCHE group_mode = 1, uint difficulty = 0, uint match_mode = 1, EGroup.CreateFromType fromType = 1, bool isRandomMap = false, uint requireRank = 0, string groupTag = "", uint requireMaxRank = 0, bool intraTeamDuel = false, ulong rematch_team_id = 0, long rematch_end_timestamp = 0, Action onSendSuccess) { }

	// RVA: 0x4899058 Offset: 0x4899058 VA: 0x4899058
	public void RequestJoinGroup(ulong account_id, ulong groupId, EGroup.InviteeType inviteType, bool needShowTweenTips = true, Action onSendSuccess, Func<bool> canSend) { }

	// RVA: 0x48992F8 Offset: 0x48992F8 VA: 0x48992F8
	private void RequestJoinGroupInternal(ulong account_id, ulong groupId, EGroup.InviteeType inviteType, bool needShowTweenTips = true, Action onSendSuccess) { }

	// RVA: 0x489A080 Offset: 0x489A080 VA: 0x489A080
	private void SocialhighlightProto2Tcp(List<SocialHighLight> dataList, List<SocialHighLight> socialHighlights) { }

	// RVA: 0x489A36C Offset: 0x489A36C VA: 0x489A36C
	private LeaderboardTitleInfo LeaderboardTitleProto2Tcp(LeaderboardTitleInfo titleInfo) { }

	// RVA: 0x4891FC0 Offset: 0x4891FC0 VA: 0x4891FC0
	public void RequestInvite(ulong account_id, string region, EGroup.InviteChannelType channel, EGroup.InviteeType inviteeType = 0, bool isOfflineInvite = false, EInvitePushType pushType = 0, Action onSendSuccess) { }

	// RVA: 0x489AE90 Offset: 0x489AE90 VA: 0x489AE90
	public void RequestAccept(ulong group_id, string region, ulong inviterid = 0, string group_code = "", EGroup.InviteChannelType channel = 0, string secretCode = "", bool autoAccept = false, string recruitCode, bool autoAcceptByStatus = false, string qr_secretcode = "", EUISource uiSource = 0, bool setUnready = false, EGroup.PlayerDisplayState displayState = 0, UIModelGroup.GroupAcceptSource acceptSource = 0) { }

	// RVA: 0x489BFC8 Offset: 0x489BFC8 VA: 0x489BFC8
	public void RequestAcceptWithCachedParams() { }

	// RVA: 0x489C088 Offset: 0x489C088 VA: 0x489C088
	public void RequestAcceptGroupJoinRequestWithCachedParams() { }

	// RVA: 0x489B2C4 Offset: 0x489B2C4 VA: 0x489B2C4
	private void RequestAcceptInternal(ulong group_id, string region, ulong inviterid = 0, string group_code = "", EGroup.InviteChannelType channel = 0, string secretCode = "", bool autoAccept = false, string recruitCode, bool autoAcceptByStatus = false, string qr_secretcode = "", bool setUnready = false, EGroup.PlayerDisplayState displayState = 0, UIModelGroup.GroupAcceptSource acceptSource = 0) { }

	// RVA: 0x489C2A8 Offset: 0x489C2A8 VA: 0x489C2A8
	public void RequestRefuse(ulong group_id, string region, GroupInviteNtf inviteNtfData, uint resaon = 0) { }

	[IDTag(1)]
	// RVA: 0x489C4CC Offset: 0x489C4CC VA: 0x489C4CC
	public void RequestAcceptGroupJoinRequest(GroupAcceptJoinReq req) { }

	[IDTag(0)]
	// RVA: 0x489C104 Offset: 0x489C104 VA: 0x489C104
	public void RequestAcceptGroupJoinRequest(ulong group_id, GroupJoinRequestNtf ntf, bool autoAcceptByStatus = false, EUISource uiSource = 0) { }

	// RVA: 0x489C5A0 Offset: 0x489C5A0 VA: 0x489C5A0
	public void RequestRefuseGroupJoinRequest(ulong group_id, GroupJoinRequestNtf inviteNtfData) { }

	// RVA: 0x489C794 Offset: 0x489C794 VA: 0x489C794
	public bool RequestLeave(UIModelGroup.ELeaveGroupType leaveGroup = 0, bool fromHippoCrisisLobby = false) { }

	// RVA: 0x489C910 Offset: 0x489C910 VA: 0x489C910
	public void RequestTransferLeader(ulong targetID) { }

	// RVA: 0x489CCE8 Offset: 0x489CCE8 VA: 0x489CCE8
	public void RequestKickout(ulong kickout_id) { }

	// RVA: 0x489CEA4 Offset: 0x489CEA4 VA: 0x489CEA4
	public void RequestChangePubPvt(bool isPublic) { }

	// RVA: 0x489CFA8 Offset: 0x489CFA8 VA: 0x489CFA8
	public void RequestSyncOptionalMapResStatus(EGroup.PlayerPatchOptionalResStatus status) { }

	// RVA: 0x489D238 Offset: 0x489D238 VA: 0x489D238
	public void RefreshWorkshopVersionUI() { }

	// RVA: 0x489D2F0 Offset: 0x489D2F0 VA: 0x489D2F0
	public void UpdateWorkshopVersionSlot(SceneEditSlotInfo slot) { }

	// RVA: 0x489D4AC Offset: 0x489D4AC VA: 0x489D4AC
	public void RefreshOptionalMapResStatus(SyncPatchOptionalResStatusNtf resData) { }

	// RVA: 0x489D694 Offset: 0x489D694 VA: 0x489D694
	public void NoticeMember() { }

	// RVA: 0x489D8D8 Offset: 0x489D8D8 VA: 0x489D8D8
	public void RequestGroupRemind(ulong remindeeId) { }

	// RVA: 0x489DCE4 Offset: 0x489DCE4 VA: 0x489DCE4
	public List<ulong> GetFriendsInGroup() { }

	// RVA: 0x489E020 Offset: 0x489E020 VA: 0x489E020
	public void RequestStart(EMatchReasonTextKey matchmakingReason = 0) { }

	// RVA: 0x489E7FC Offset: 0x489E7FC VA: 0x489E7FC
	private void RequestStartInternal(EMatchReasonTextKey matchmakingReason) { }

	// RVA: 0x489FB5C Offset: 0x489FB5C VA: 0x489FB5C
	public void RequestStop() { }

	// RVA: 0x489E34C Offset: 0x489E34C VA: 0x489E34C
	private void ShowSoftIsolationConfirmDialog(string confirmButtonText, Action onConfirm) { }

	// RVA: 0x489FCD8 Offset: 0x489FCD8 VA: 0x489FCD8
	public void RequestGroupInfo() { }

	// RVA: 0x489FDD0 Offset: 0x489FDD0 VA: 0x489FDD0
	public void RequestUpdateMaps(List<uint> maps, List<uint> unAvaliableModes) { }

	// RVA: 0x489FFBC Offset: 0x489FFBC VA: 0x489FFBC
	public void UpdatePlayerAvailableMaps(GroupChangeAvailableMapsNtf info) { }

	// RVA: 0x48A035C Offset: 0x48A035C VA: 0x48A035C
	private void GetDifferentElements(uint[] preArray, uint[] curArray, out List<uint> added, out List<uint> removed) { }

	// RVA: 0x48A0788 Offset: 0x48A0788 VA: 0x48A0788
	public static bool IsForceAutoMatchGameMode(uint gamemode) { }

	// RVA: 0x48A0814 Offset: 0x48A0814 VA: 0x48A0814
	public static bool IsForceNotAutoMatchGameMode(uint gamemode) { }

	// RVA: 0x48A08B8 Offset: 0x48A08B8 VA: 0x48A08B8
	public bool CheckSameClanInGroup() { }

	// RVA: 0x48A09E8 Offset: 0x48A09E8 VA: 0x48A09E8
	public void CheckShowClanRecommendInGroup() { }

	// RVA: 0x48A11FC Offset: 0x48A11FC VA: 0x48A11FC
	public bool IsCantSoloMatchMakingGame(uint gamemode) { }

	// RVA: 0x48A1268 Offset: 0x48A1268 VA: 0x48A1268
	public bool CheckCrashMap(uint[] mapMode, uint matchMode) { }

	// RVA: 0x48A15BC Offset: 0x48A15BC VA: 0x48A15BC
	private bool CheckMapsEqual(uint[] oldMaps, uint[] newMaps) { }

	// RVA: 0x48A16A8 Offset: 0x48A16A8 VA: 0x48A16A8
	public void UpdateGroupInfo(GroupInfo resData, bool isNew = false, bool forcerefreshavatar = true, bool fromRematchMerge = false) { }

	// RVA: 0x48A40BC Offset: 0x48A40BC VA: 0x48A40BC
	public bool UpdateGroupReady(GroupInfo resData, ulong accountId) { }

	// RVA: 0x48A4848 Offset: 0x48A4848 VA: 0x48A4848
	public void UpdateGroupMemberInfoSharedSet(GroupMemberInfo resData) { }

	// RVA: 0x48A3A1C Offset: 0x48A3A1C VA: 0x48A3A1C
	public void TryRestoreLocalSocialLobbySetShareProfile() { }

	// RVA: 0x48A4C58 Offset: 0x48A4C58 VA: 0x48A4C58
	private bool TryGetLocalSetShareProfile(out uint avatarId, out uint skinColor, out List<uint> clothes, out List<AccountCollectionCustomItemInfo> customData) { }

	// RVA: 0x48A51F0 Offset: 0x48A51F0 VA: 0x48A51F0
	private uint GetLocalSetShareSkinColor() { }

	// RVA: 0x48A4E74 Offset: 0x48A4E74 VA: 0x48A4E74
	private List<AccountCollectionCustomItemInfo> GetLocalSetShareCustomData() { }

	// RVA: 0x48A52CC Offset: 0x48A52CC VA: 0x48A52CC
	public void SetAfterCreateIntent(UIModelGroup.IntentToDo todo) { }

	// RVA: 0x48A546C Offset: 0x48A546C VA: 0x48A546C
	public void DoAfterCreateGroup() { }

	// RVA: 0x48A5EC4 Offset: 0x48A5EC4 VA: 0x48A5EC4
	public void SetIntentInviteInfo(ulong account_id, string region, EGroup.InviteChannelType channel, EGroup.InviteeType inviteeType = 0) { }

	// RVA: 0x48A5814 Offset: 0x48A5814 VA: 0x48A5814
	public void DoIntentInvite() { }

	// RVA: 0x48A53C4 Offset: 0x48A53C4 VA: 0x48A53C4
	public void ClearIntentInviteInfo() { }

	// RVA: 0x48A606C Offset: 0x48A606C VA: 0x48A606C
	public void ClearIntentRequestInfo() { }

	// RVA: 0x48A6114 Offset: 0x48A6114 VA: 0x48A6114
	public void DoIntentRequest() { }

	[IDTag(1)]
	// RVA: 0x48A6408 Offset: 0x48A6408 VA: 0x48A6408
	public void SetIntentRequestInfo(TeammateStats teammateStats, EGroup.InviteeType inviteeType = 0) { }

	[IDTag(0)]
	// RVA: 0x48A656C Offset: 0x48A656C VA: 0x48A656C
	public void SetIntentRequestInfo(GroupInviteNtf groupInviteInfo) { }

	// RVA: 0x48A66CC Offset: 0x48A66CC VA: 0x48A66CC
	public bool HasPendingNewbieRecruitQuickJoinAfterLeaveForGroup(ulong sourceGroupId) { }

	// RVA: 0x48A6764 Offset: 0x48A6764 VA: 0x48A6764
	public void RequestNewbieRecruitQuickJoinAfterLeave(GroupRecruitTeamInfo teamInfo) { }

	// RVA: 0x48A6C9C Offset: 0x48A6C9C VA: 0x48A6C9C
	public bool TryDoNewbieRecruitQuickJoinAfterLeave(ulong sourceGroupId = 0) { }

	// RVA: 0x48A6860 Offset: 0x48A6860 VA: 0x48A6860
	private void SetNewbieRecruitQuickJoinAfterLeaveIntent(GroupRecruitTeamInfo teamInfo) { }

	// RVA: 0x48A6DD4 Offset: 0x48A6DD4 VA: 0x48A6DD4
	private void ClearNewbieRecruitQuickJoinAfterLeaveIntent() { }

	// RVA: 0x48A6E34 Offset: 0x48A6E34 VA: 0x48A6E34
	private void RequestNewbieRecruitQuickJoin(UIModelGroup.NewbieRecruitQuickJoinAfterLeaveIntentInfo intent) { }

	// RVA: 0x48A6F44 Offset: 0x48A6F44 VA: 0x48A6F44
	public void ClearNewbieRecruitQuickJoinFlow() { }

	// RVA: 0x48A3F9C Offset: 0x48A3F9C VA: 0x48A3F9C
	private void RefreshTeamIsolationState() { }

	// RVA: 0x48A7B68 Offset: 0x48A7B68 VA: 0x48A7B68
	private void SetDefaultTeamRankingLimitState() { }

	// RVA: 0x48A7C2C Offset: 0x48A7C2C VA: 0x48A7C2C
	private void SetDefaultSoftIsolationState() { }

	// RVA: 0x48A6F9C Offset: 0x48A6F9C VA: 0x48A6F9C
	private void RefreshTeamRankingLimitState() { }

	// RVA: 0x48A8290 Offset: 0x48A8290 VA: 0x48A8290
	public bool WouldTriggerHardIsolationIfInvited(uint candidateRangeMinRank, uint candidateRangeMaxRank) { }

	// RVA: 0x48A893C Offset: 0x48A893C VA: 0x48A893C
	public bool WouldTriggerHardIsolationWithNewFriend(FriendAccountInfo friendInfo) { }

	// RVA: 0x48A8AE4 Offset: 0x48A8AE4 VA: 0x48A8AE4
	private bool TryGetNewFriendTeamUpRuleMode(FriendAccountInfo friendInfo, out uint matchMode, out uint gameMode, out uint groupMode) { }

	// RVA: 0x48A8C5C Offset: 0x48A8C5C VA: 0x48A8C5C
	private uint GetCurrentPlayerRankByMatchMode(uint matchMode) { }

	// RVA: 0x48A8E38 Offset: 0x48A8E38 VA: 0x48A8E38
	private uint GetFriendRankByMatchMode(FriendAccountInfo friendInfo, uint matchMode) { }

	// RVA: 0x48A9180 Offset: 0x48A9180 VA: 0x48A9180
	private bool WouldTriggerHardIsolationBetweenTwoPlayers(uint matchMode, uint gameMode, uint groupMode, uint selfRank, uint friendRank, bool selfVeteranExempt, bool friendVeteranExempt) { }

	// RVA: 0x48A80DC Offset: 0x48A80DC VA: 0x48A80DC
	private bool IsTeamingRankRuleDescInCurrentSeason(TeamingRankRuleDesc rule) { }

	// RVA: 0x48A9374 Offset: 0x48A9374 VA: 0x48A9374
	public bool GetHardIsolationRuleRange(out uint lowRank, out uint minRank) { }

	// RVA: 0x48A988C Offset: 0x48A988C VA: 0x48A988C
	public bool GetSoftIsolationRuleRange(out uint lowRank, out uint minRank) { }

	// RVA: 0x48A962C Offset: 0x48A962C VA: 0x48A962C
	private uint GetCurrentTeamHighestRank() { }

	// RVA: 0x48A9758 Offset: 0x48A9758 VA: 0x48A9758
	private bool IsRankInRuleRange(uint rank, uint lowRank, uint highRank) { }

	// RVA: 0x48A97E4 Offset: 0x48A97E4 VA: 0x48A97E4
	private bool IsRuleRangeHigherPriority(uint lowRank, uint highRank, uint currentLowRank, uint currentHighRank) { }

	// RVA: 0x48A9D0C Offset: 0x48A9D0C VA: 0x48A9D0C
	public string GetTeamRankDisplayName(uint rank) { }

	// RVA: 0x48A9EF8 Offset: 0x48A9EF8 VA: 0x48A9EF8
	public void ProcessCSGetTeamingScoreRuleDescRes(CSGetTeamingScoreRuleDescRes res) { }

	// RVA: 0x48A9B58 Offset: 0x48A9B58 VA: 0x48A9B58
	private bool IsTeamingScoreRuleDescInCurrentSeason(TeamingScoreRuleDesc rule) { }

	// RVA: 0x48A7458 Offset: 0x48A7458 VA: 0x48A7458
	private void RefreshTeamSoftIsolationState() { }

	// RVA: 0x48A876C Offset: 0x48A876C VA: 0x48A876C
	private uint GetMemberRankByMatchMode(GroupMemberInfo member, uint matchMode) { }

	// RVA: 0x48AA380 Offset: 0x48AA380 VA: 0x48AA380
	private bool IsCurrentPlayerSoftIsolationAffected(TeamingScoreRuleDesc rule) { }

	// RVA: 0x48AA51C Offset: 0x48AA51C VA: 0x48AA51C
	private bool IsVeteranExemptionEnabled() { }

	// RVA: 0x48AA5B0 Offset: 0x48AA5B0 VA: 0x48AA5B0
	private uint GetVeteranExemptMinLevel() { }

	[IDTag(0)]
	// RVA: 0x48A8840 Offset: 0x48A8840 VA: 0x48A8840
	private bool IsVeteranExemptFromTeamIsolation(GroupMemberInfo member) { }

	[IDTag(1)]
	// RVA: 0x48A90A8 Offset: 0x48A90A8 VA: 0x48A90A8
	private bool IsVeteranExemptFromTeamIsolation(FriendAccountInfo friendInfo) { }

	// RVA: 0x48A7DD8 Offset: 0x48A7DD8 VA: 0x48A7DD8
	private bool HasVeteranExemptMemberInTeam() { }

	// RVA: 0x48A8F04 Offset: 0x48A8F04 VA: 0x48A8F04
	private bool IsCurrentPlayerVeteranExemptFromTeamIsolation() { }

	// RVA: 0x48AA674 Offset: 0x48AA674 VA: 0x48AA674
	private bool HasVeteranReturnTagForTeamIsolation(EAttendance.VeteranLeaveDays leaveDaysTag) { }

	// RVA: 0x48AA6D8 Offset: 0x48AA6D8 VA: 0x48AA6D8
	public bool IsTeamRankLimitedMember(ulong accountid) { }

	// RVA: 0x48A3BA4 Offset: 0x48A3BA4 VA: 0x48A3BA4
	private void FakeUGCMapInfoAndRequest() { }

	// RVA: 0x48AA870 Offset: 0x48AA870 VA: 0x48AA870
	public void UpdateInviterGroupInfo(GroupInviteNtf resData) { }

	// RVA: 0x48AA8D8 Offset: 0x48AA8D8 VA: 0x48AA8D8
	public string GetGroupModeNameByCnt(uint groupMemberCnt) { }

	// RVA: 0x48AAA58 Offset: 0x48AAA58 VA: 0x48AAA58
	public List<ulong> GetMemberIds() { }

	// RVA: 0x48A3240 Offset: 0x48A3240 VA: 0x48A3240
	public void ClearData(bool isByDisconnected = false) { }

	// RVA: 0x48AAEE4 Offset: 0x48AAEE4 VA: 0x48AAEE4
	public void ClearDelayAcceptInviteAndJoinData() { }

	// RVA: 0x48AAFE8 Offset: 0x48AAFE8 VA: 0x48AAFE8
	public bool IsTeamFull() { }

	// RVA: 0x48944B8 Offset: 0x48944B8 VA: 0x48944B8
	public int GetGroupMembersCount() { }

	// RVA: 0x48AB098 Offset: 0x48AB098 VA: 0x48AB098
	public bool CanSkipLeaveTeamOrRoomConfirm(ulong otherAccountId) { }

	// RVA: 0x48AB1D8 Offset: 0x48AB1D8 VA: 0x48AB1D8
	public bool IsAloneInTeamOrMatchSeat() { }

	// RVA: 0x48AB36C Offset: 0x48AB36C VA: 0x48AB36C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x48AB5C4 Offset: 0x48AB5C4 VA: 0x48AB5C4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x48ABCCC Offset: 0x48ABCCC VA: 0x48ABCCC
	public void ProcessTeamingRankRuleRankMapping() { }

	// RVA: 0x48A7C84 Offset: 0x48A7C84 VA: 0x48A7C84
	private uint ProcessModesKey(uint matchMode, uint gameMode, uint groupMode) { }

	// RVA: 0x48ABD20 Offset: 0x48ABD20 VA: 0x48ABD20
	public void InviteFriendAfterCreateGroup() { }

	// RVA: 0x48AC188 Offset: 0x48AC188 VA: 0x48AC188
	public void InviteFriendAfterGroupUpgrade(uint preGroupMode) { }

	// RVA: 0x48AC38C Offset: 0x48AC38C VA: 0x48AC38C
	public void AddInviteFriendCreateGroupData(InviteFriendData data) { }

	// RVA: 0x48AC4A4 Offset: 0x48AC4A4 VA: 0x48AC4A4
	public void AddInviteFriendDataList(InviteFriendData data) { }

	// RVA: 0x48AC5BC Offset: 0x48AC5BC VA: 0x48AC5BC
	public void FriendJoinGroupAfterGroupUpgrade(uint preGroupMode) { }

	// RVA: 0x48AC71C Offset: 0x48AC71C VA: 0x48AC71C
	public void AddJoinFriendDataList(ulong group_id, GroupJoinRequestNtf ntf) { }

	// RVA: 0x4891DA0 Offset: 0x4891DA0 VA: 0x4891DA0
	public void InitExpansionGroupModeData(ulong receiverID, bool isInvite, uint preGroupMode) { }

	// RVA: 0x489A980 Offset: 0x489A980 VA: 0x489A980
	public void HandleByGroupMemberInviteType(UIModelGroup.GroupMemberInviteType type, bool autoAcceptByStatus = false) { }

	// RVA: 0x489A818 Offset: 0x489A818 VA: 0x489A818
	public UIModelGroup.GroupMemberInviteType GetMyGroupInviteType() { }

	// RVA: 0x48AC990 Offset: 0x48AC990 VA: 0x48AC990
	public UIModelGroup.GroupMemberInviteType GetMyFriendGroupInviteType(uint groupMemberCnt, uint groupMode, uint gameMode, uint matchMode) { }

	// RVA: 0x48AC8F4 Offset: 0x48AC8F4 VA: 0x48AC8F4
	public UIModelGroup.GroupMemberInviteType GetInviteType(uint groupMemberCnt, uint groupMode, MHDHIJFMCHE maxGroupMode) { }

	// RVA: 0x48ACB54 Offset: 0x48ACB54 VA: 0x48ACB54
	public void ProcessCSGetTeamingRankRuleDescRes(CSGetTeamingRankRuleDescRes res) { }

	// RVA: 0x48ACF44 Offset: 0x48ACF44 VA: 0x48ACF44
	public ResourceID GetResIdByRank(uint limitRank) { }

	// RVA: 0x48AD19C Offset: 0x48AD19C VA: 0x48AD19C
	public ResourceID GetResIdByMember(GroupMemberInfo member) { }

	// RVA: 0x48AD48C Offset: 0x48AD48C VA: 0x48AD48C
	public void SetGroupMode(MHDHIJFMCHE mode, bool intraTeamDuel = false, bool request = true) { }

	// RVA: 0x48AE99C Offset: 0x48AE99C VA: 0x48AE99C
	public void PrepareHonorChallengeGroupMode() { }

	// RVA: 0x48AEA04 Offset: 0x48AEA04 VA: 0x48AEA04
	public void RequestCreateHonorChallengeGroup(MapModeData mapData) { }

	// RVA: 0x48AEE04 Offset: 0x48AEE04 VA: 0x48AEE04
	public void RequestHonorChallengeChange(MapModeData mapData) { }

	// RVA: 0x48AF018 Offset: 0x48AF018 VA: 0x48AF018
	public void SetAutoMatch(bool v) { }

	[IDTag(1)]
	// RVA: 0x48AE7DC Offset: 0x48AE7DC VA: 0x48AE7DC
	public void RequestGroupChange(MapModeData mapData, uint difficutly = 0, uint rankLimit = 0, string groupTags = "", uint rankMaxLimit = 0, int groupMode = -1, bool setNotRdy = true) { }

	[IDTag(0)]
	// RVA: 0x48AD7B0 Offset: 0x48AD7B0 VA: 0x48AD7B0
	public void RequestGroupChange(List<MapModeData> mapsData, uint difficutly = 0, uint rankLimit = 0, string groupTags = "", uint rankMaxLimit = 0, int groupMode = -1, bool setNotRdy = true) { }

	// RVA: 0x48AF308 Offset: 0x48AF308 VA: 0x48AF308
	public void RequestReady(bool readyState, bool quickStartState = false, bool showTips = true, bool byClickBtn = false, EMatchReasonTextKey matchmakingReason = 0, EGroupReadyReason readyReason = 0) { }

	// RVA: 0x48AF59C Offset: 0x48AF59C VA: 0x48AF59C
	private void RequestReadyInternal(bool readyState, bool quickStartState, bool showTips, bool byClickBtn, EMatchReasonTextKey matchmakingReason, EGroupReadyReason readyReason) { }

	// RVA: 0x48AF6E8 Offset: 0x48AF6E8 VA: 0x48AF6E8
	public void RequestReadyForUgcMap(bool state) { }

	// RVA: 0x48AF7FC Offset: 0x48AF7FC VA: 0x48AF7FC
	public void RequestGroupCode() { }

	// RVA: 0x48AF8F8 Offset: 0x48AF8F8 VA: 0x48AF8F8
	public void SetEndReason(int reason) { }

	// RVA: 0x48AF958 Offset: 0x48AF958 VA: 0x48AF958
	public void SetGroupReady() { }

	// RVA: 0x48AFA58 Offset: 0x48AFA58 VA: 0x48AFA58
	private bool IsGroupMapInvalidForLocal() { }

	// RVA: 0x48AFC94 Offset: 0x48AFC94 VA: 0x48AFC94
	public uint GetPlayersLimitsByMode(MHDHIJFMCHE mode) { }

	// RVA: 0x48AC888 Offset: 0x48AC888 VA: 0x48AC888
	public MHDHIJFMCHE GetGroupModeByMaxPlayerCount(uint playerCount) { }

	// RVA: 0x48AFD14 Offset: 0x48AFD14 VA: 0x48AFD14
	public void CheckAvailableMaps(uint[] maps, uint gameMode) { }

	// RVA: 0x48AFF3C Offset: 0x48AFF3C VA: 0x48AFF3C
	public bool CheckMemberLackOfMaps(uint mapId, bool showTips = true, bool isNewTips = false) { }

	// RVA: 0x48B0564 Offset: 0x48B0564 VA: 0x48B0564
	public void UpdateGroupCode(string groupCode) { }

	// RVA: 0x48B05DC Offset: 0x48B05DC VA: 0x48B05DC
	public void OnGroupLeave(ulong id) { }

	// RVA: 0x48B084C Offset: 0x48B084C VA: 0x48B084C
	public void OnGroupJoin(List<ulong> newJoinMemberAccountIds) { }

	// RVA: 0x48AB3E8 Offset: 0x48AB3E8 VA: 0x48AB3E8
	private bool CheckEmulatorWarningEnable() { }

	// RVA: 0x48B09C4 Offset: 0x48B09C4 VA: 0x48B09C4
	private void CheckAndShowEmulatorWarningTip(List<ulong> newJoinMemberAccountIds) { }

	// RVA: 0x48B0F38 Offset: 0x48B0F38 VA: 0x48B0F38
	private void CheckNewMemberCreditScorePunishTip(List<ulong> newJoinMemberAccountIds) { }

	// RVA: 0x48A59FC Offset: 0x48A59FC VA: 0x48A59FC
	private void CheckNewMemberGameBufSendMessage(List<ulong> newJoinMemberAccountIds) { }

	// RVA: 0x48B12B4 Offset: 0x48B12B4 VA: 0x48B12B4
	private void CheckNewMemberHGDifficultyTip(List<ulong> newJoinMemberAccountIds) { }

	// RVA: 0x48B063C Offset: 0x48B063C VA: 0x48B063C
	private void CheckLeaveMemberHGDifficultyTip() { }

	// RVA: 0x48B1764 Offset: 0x48B1764 VA: 0x48B1764
	private bool CheckFriendIsClosedFriend(ulong friendid) { }

	// RVA: 0x489AD28 Offset: 0x489AD28 VA: 0x489AD28
	public string GenerateInviteNotifyDeepLink(EDeepLinkType type) { }

	// RVA: 0x48B1840 Offset: 0x48B1840 VA: 0x48B1840
	private string MakeInviteUrl(string urlTemplate, EDeepLinkType type) { }

	// RVA: 0x48B1CBC Offset: 0x48B1CBC VA: 0x48B1CBC
	public List<KJGPLFDMDOF> GetRelationshipInGroup() { }

	// RVA: 0x48AACF0 Offset: 0x48AACF0 VA: 0x48AACF0
	public void GroupHDLeaveCaptainLobby() { }

	// RVA: 0x48B2330 Offset: 0x48B2330 VA: 0x48B2330
	public bool CheckShowCaptainLobby(GroupMemberInfo capatinInfo) { }

	// RVA: 0x48B24CC Offset: 0x48B24CC VA: 0x48B24CC
	public void GroupHDEnterCaptainLobby() { }

	// RVA: 0x489ED94 Offset: 0x489ED94 VA: 0x489ED94
	public void RequestStartRoomMatchMakingGame() { }

	// RVA: 0x48B2764 Offset: 0x48B2764 VA: 0x48B2764
	public void RequestStopRoomMatchMakingGame() { }

	// RVA: 0x48B2898 Offset: 0x48B2898 VA: 0x48B2898
	private bool RequestLeaveGroupInCtrl(UIModelGroup.ELeaveGroupType leaveGroupType) { }

	// RVA: 0x48B2908 Offset: 0x48B2908 VA: 0x48B2908
	public void OnLocalPlayerLeaveTeamRefreshUI(UIModelGroup.ELeaveGroupType leaveGroupType) { }

	// RVA: 0x48B2A38 Offset: 0x48B2A38 VA: 0x48B2A38
	public void OnLocalPlayerLeaveTeam(EGroup.LeaveReason resDataReason) { }

	// RVA: 0x48B2ADC Offset: 0x48B2ADC VA: 0x48B2ADC
	private void DoAfterLeaveGroup() { }

	// RVA: 0x48B2B34 Offset: 0x48B2B34 VA: 0x48B2B34
	public void SendJoinRecommendPlayer(TeammateStats stats) { }

	// RVA: 0x48B2C60 Offset: 0x48B2C60 VA: 0x48B2C60
	public void SendInviteRecommendPlayer(TeammateStats stats) { }

	// RVA: 0x48B2E5C Offset: 0x48B2E5C VA: 0x48B2E5C
	public void AgreeGroupJoinImmediately(GroupJoinRequestNtf inviteNtfData) { }

	// RVA: 0x48B2F58 Offset: 0x48B2F58 VA: 0x48B2F58
	public void AgreeGroupInviteImmediately(GroupInviteNtf inviteNtfData, bool isAutoAcceptByStatus = false, bool isSetUnReady = false) { }

	// RVA: 0x48B31BC Offset: 0x48B31BC VA: 0x48B31BC
	public bool GroupMemberLackMapV2(GroupMemberInfo member) { }

	// RVA: 0x48B392C Offset: 0x48B392C VA: 0x48B392C
	public void SetInviteRankLimit(uint m_LadderLimitID, uint m_LadderLimitMaxID) { }

	// RVA: 0x48B3E58 Offset: 0x48B3E58 VA: 0x48B3E58
	public void ClearInviteRankLimit(uint matchId) { }

	// RVA: 0x48B40B4 Offset: 0x48B40B4 VA: 0x48B40B4
	public bool IfSendRecruitToFriend() { }

	// RVA: 0x48B39CC Offset: 0x48B39CC VA: 0x48B39CC
	public void SendRecruitToFriend() { }

	// RVA: 0x48B410C Offset: 0x48B410C VA: 0x48B410C
	public GroupMemberInfo GetGroupMemberInfo(ulong id) { }

	// RVA: 0x48B42C4 Offset: 0x48B42C4 VA: 0x48B42C4
	public bool IsGroupMember(ulong id) { }

	// RVA: 0x48B4334 Offset: 0x48B4334 VA: 0x48B4334
	public string GetGroupMemberName(ulong account) { }

	// RVA: 0x48B446C Offset: 0x48B446C VA: 0x48B446C
	public bool HasReadyQuickMatch() { }

	// RVA: 0x48A3FFC Offset: 0x48A3FFC VA: 0x48A3FFC
	public bool IsInGameGroupMemberReady(GroupMemberInfo mem, ulong groupID) { }

	// RVA: 0x48B450C Offset: 0x48B450C VA: 0x48B450C
	public int CalcInGameGroupReadyCnt() { }

	// RVA: 0x48B4734 Offset: 0x48B4734 VA: 0x48B4734
	public void OnLeaderTransfer() { }

	// RVA: 0x48B4CF4 Offset: 0x48B4CF4 VA: 0x48B4CF4
	public TeamUpRecommendAccountInfo GetNowTeamUpRecommendPlayer() { }

	// RVA: 0x48B5180 Offset: 0x48B5180 VA: 0x48B5180
	public void SetTeamUpRecommended(TeamUpRecommendAccountInfo info) { }

	// RVA: 0x48B5310 Offset: 0x48B5310 VA: 0x48B5310
	public void CheckAndShowTeamUpRecommend() { }

	// RVA: 0x48B5A60 Offset: 0x48B5A60 VA: 0x48B5A60
	public uint GetTeamUpRecommendCommonFriendNum(ulong accountId) { }

	// RVA: 0x48B53FC Offset: 0x48B53FC VA: 0x48B53FC
	public bool CanShowTeamUpRecommend() { }

	// RVA: 0x48B5790 Offset: 0x48B5790 VA: 0x48B5790
	public void RequestTeamUpRecommendList() { }

	// RVA: 0x48B5B24 Offset: 0x48B5B24 VA: 0x48B5B24
	public RankingStatsSummary GetTeamUpRecommendStats(TeamUpRecommendAccountInfo info) { }

	// RVA: 0x4895E38 Offset: 0x4895E38 VA: 0x4895E38
	public void LoadRecommendShowData() { }

	// RVA: 0x48B5C84 Offset: 0x48B5C84 VA: 0x48B5C84
	public void ProcessTeamUpRecommendConfigDesc(List<TeamUpRecommendConfigDesc> desc) { }

	// RVA: 0x48B5CEC Offset: 0x48B5CEC VA: 0x48B5CEC
	public TeamUpRecommendConfigDesc GetTeamUpRecommendConfig(uint gameMode, uint groupMode) { }

	// RVA: 0x48AB958 Offset: 0x48AB958 VA: 0x48AB958
	private void ClearTeamUpRecommendDatas() { }

	// RVA: 0x48B5E44 Offset: 0x48B5E44 VA: 0x48B5E44
	public bool CheckIntraTeamDuelPlayerCountFull() { }

	// RVA: 0x48B5F38 Offset: 0x48B5F38 VA: 0x48B5F38
	public bool CheckGroupMemberIsBeSilenceAndGetEndTime(List<CreditPunishOtherInfo> punishInfos, ref long punishUntil) { }

	// RVA: 0x48B618C Offset: 0x48B618C VA: 0x48B618C
	public bool CheckGroupMemberIsBeBanMatchModeAndGetEndTime(List<CreditPunishOtherInfo> punishInfos, uint gameMode, ref long punishUntil, uint curMatchMode) { }

	// RVA: 0x48B63B8 Offset: 0x48B63B8 VA: 0x48B63B8
	public bool CheckAndShowGroupMemberBeBanMatchState(bool showPop, bool checkSelf = true) { }

	// RVA: 0x48B6A40 Offset: 0x48B6A40 VA: 0x48B6A40
	public uint GetSelfGroupAnim() { }

	// RVA: 0x48B6B60 Offset: 0x48B6B60 VA: 0x48B6B60
	public uint GetMemberGroupAnim(ulong accountId) { }

	// RVA: 0x48B6D18 Offset: 0x48B6D18 VA: 0x48B6D18
	public bool IsTeammate(ulong userID) { }

	// RVA: 0x48B6EBC Offset: 0x48B6EBC VA: 0x48B6EBC
	public List<UIPostMatchTeamUpCountDownController.PlayerData> GetPostMatchTeamUpTeammates() { }

	// RVA: 0x48B6F14 Offset: 0x48B6F14 VA: 0x48B6F14
	public ulong GetRematchEndTimestamp() { }

	// RVA: 0x48B6F6C Offset: 0x48B6F6C VA: 0x48B6F6C
	public ulong GetRematchStartTimestamp() { }

	// RVA: 0x48B6FC4 Offset: 0x48B6FC4 VA: 0x48B6FC4
	public uint GetRematchReason() { }

	// RVA: 0x48B701C Offset: 0x48B701C VA: 0x48B701C
	public ulong GetRematchMvpUserId() { }

	// RVA: 0x48B7074 Offset: 0x48B7074 VA: 0x48B7074
	public uint GetRematchTotalKills() { }

	// RVA: 0x48B70CC Offset: 0x48B70CC VA: 0x48B70CC
	public uint GetRematchTotalRevives() { }

	// RVA: 0x48B7124 Offset: 0x48B7124 VA: 0x48B7124
	public float GetRematchAvgRating() { }

	// RVA: 0x48B717C Offset: 0x48B717C VA: 0x48B717C
	public void SetRematchStartTimestamp(ulong timestamp) { }

	// RVA: 0x48B71DC Offset: 0x48B71DC VA: 0x48B71DC
	public bool IsRematchAccepted() { }

	// RVA: 0x48B7234 Offset: 0x48B7234 VA: 0x48B7234
	public bool NeedRematchPopupButtonUI() { }

	// RVA: 0x48B7320 Offset: 0x48B7320 VA: 0x48B7320
	public bool IsTeamAccepted() { }

	// RVA: 0x48B7398 Offset: 0x48B7398 VA: 0x48B7398
	public RematchTeamInfo GetRematchTeamInfo() { }

	// RVA: 0x48B73F0 Offset: 0x48B73F0 VA: 0x48B73F0
	public void SetRematchAccepted(bool accepted) { }

	// RVA: 0x48B7458 Offset: 0x48B7458 VA: 0x48B7458
	public bool IsRematchRefused() { }

	// RVA: 0x48B74B0 Offset: 0x48B74B0 VA: 0x48B74B0
	public void SetRematchRefused(bool refused) { }

	// RVA: 0x48B7518 Offset: 0x48B7518 VA: 0x48B7518
	public bool IsRematchTeammateAccepted() { }

	// RVA: 0x48B7570 Offset: 0x48B7570 VA: 0x48B7570
	public bool IsRematchPassiveAcceptCompleted() { }

	// RVA: 0x48B75C8 Offset: 0x48B75C8 VA: 0x48B75C8
	public void SetRematchPassiveAcceptCompleted(bool completed) { }

	// RVA: 0x48ABBC8 Offset: 0x48ABBC8 VA: 0x48ABBC8
	public void ResetRematchState() { }

	// RVA: 0x48B7628 Offset: 0x48B7628 VA: 0x48B7628
	public void SetRematchLogResult(UIModelGroup.ERematchLogResult result) { }

	// RVA: 0x48B7688 Offset: 0x48B7688 VA: 0x48B7688
	public void SetRematchFightOnGroupId(ulong groupId) { }

	// RVA: 0x48B76E8 Offset: 0x48B76E8 VA: 0x48B76E8
	public ulong GetRematchFightOnGroupId() { }

	// RVA: 0x48B7740 Offset: 0x48B7740 VA: 0x48B7740
	public UIModelGroup.ERematchLogResult GetRematchLogResult() { }

	// RVA: 0x48B7798 Offset: 0x48B7798 VA: 0x48B7798
	public ERematch.QuitReason GetLastLocalQuitReason() { }

	// RVA: 0x48B77F0 Offset: 0x48B77F0 VA: 0x48B77F0
	public bool IsRematchInProgress() { }

	// RVA: 0x48B79C4 Offset: 0x48B79C4 VA: 0x48B79C4
	public void CloseRematchUIAndSwitchToQuickMatchMode(UIModelGroup.ERematchEndSource source, bool hasQuitPlayer = false, bool hasOtherPlayerQuit = false, bool needAutoReady = true) { }

	// RVA: 0x48B81D8 Offset: 0x48B81D8 VA: 0x48B81D8
	public void RequestReadyForRematchAcceptedPlayer(EMatchReasonTextKey matchmakingReason = 0) { }

	// RVA: 0x48B86F8 Offset: 0x48B86F8 VA: 0x48B86F8
	public void CheckRematchResultOnCountdownEnd() { }

	// RVA: 0x48B8A44 Offset: 0x48B8A44 VA: 0x48B8A44
	public void SimulateRematchTeamInfo(int scenario = 0) { }

	// RVA: 0x48BAC50 Offset: 0x48BAC50 VA: 0x48BAC50
	public void SimulatePlayerRematchResponse(ulong playerId = 0, bool accept = true, int baseScenario = 0) { }

	// RVA: 0x48BC024 Offset: 0x48BC024 VA: 0x48BC024
	public void ForceSetRematchTeamInfo(RematchTeamInfo teamInfo) { }

	// RVA: 0x48B9B0C Offset: 0x48B9B0C VA: 0x48B9B0C
	public void OnRematchTeamInfo(RematchTeamInfo teamInfo, bool isSetTeamNtf) { }

	// RVA: 0x48BC46C Offset: 0x48BC46C VA: 0x48BC46C
	public void RefreshSortedRematchPlayers(Dictionary<ulong, List<RematchPlayer>> groups, ulong currentPlayerGroupId) { }

	// RVA: 0x48BCB20 Offset: 0x48BCB20 VA: 0x48BCB20
	public List<UIPostMatchTeamUpCountDownController.PlayerData> GetSortedRematchPlayers() { }

	// RVA: 0x48BCB78 Offset: 0x48BCB78 VA: 0x48BCB78
	public void RequestAcceptRematch(ulong matchId) { }

	// RVA: 0x48BC110 Offset: 0x48BC110 VA: 0x48BC110
	public void RequestQuitRematch(ulong matchId, ulong teamId = 0, ERematch.QuitReason reason = 0) { }

	// RVA: 0x48BD0D4 Offset: 0x48BD0D4 VA: 0x48BD0D4
	public void OnStopPostMatchMaking() { }

	// RVA: 0x48BD1E4 Offset: 0x48BD1E4 VA: 0x48BD1E4
	public bool IsMemberRematchStateReady(ulong uid) { }

	// RVA: 0x48BD32C Offset: 0x48BD32C VA: 0x48BD32C
	public void CheckAndQuitRematchIfNeeded() { }

	// RVA: 0x48BD53C Offset: 0x48BD53C VA: 0x48BD53C
	public void ReturnToLobbyChangeDisplayState() { }

	// RVA: 0x48BD6D0 Offset: 0x48BD6D0 VA: 0x48BD6D0
	public bool GotoFriendSpectatorReq(ulong spectateAccountID) { }

	// RVA: 0x48BDC34 Offset: 0x48BDC34 VA: 0x48BDC34
	public void UpdateTeammateDisplayState(ChangePlayerDisplayStateNtf displayData) { }

	// RVA: 0x48AFC04 Offset: 0x48AFC04 VA: 0x48AFC04
	public bool IsGroupInMixedInGameState() { }

	// RVA: 0x48BDFE8 Offset: 0x48BDFE8 VA: 0x48BDFE8
	public void ResetMixedInGameState() { }

	// RVA: 0x48BE040 Offset: 0x48BE040 VA: 0x48BE040
	public bool IsNeedShowNoInLobbyTip(ulong accountID) { }

	// RVA: 0x48BE144 Offset: 0x48BE144 VA: 0x48BE144
	public bool IsMixedGroupMemberInGameOrResult(ulong accountID) { }

	// RVA: 0x48BE234 Offset: 0x48BE234 VA: 0x48BE234
	public bool IsGroupMemberHasDisplayState(ulong accountID) { }

	// RVA: 0x489DC58 Offset: 0x489DC58 VA: 0x489DC58
	public bool IsGroupMemberInGame(ulong accountID) { }

	// RVA: 0x489DBC8 Offset: 0x489DBC8 VA: 0x489DBC8
	public bool IsGroupMemberInResultOrSpectator(ulong accountID) { }

	// RVA: 0x48BE2C4 Offset: 0x48BE2C4 VA: 0x48BE2C4
	public bool IsPlayerInCurrentGroup(ulong accountID) { }

	// RVA: 0x48BE47C Offset: 0x48BE47C VA: 0x48BE47C
	public void RequestNewbieTeamUpRecommendList() { }

	// RVA: 0x48BEF28 Offset: 0x48BEF28 VA: 0x48BEF28
	public void ProcessNewbieRecruitTeamNtf(GroupNewbieRecruitTeamNtf ntf) { }

	// RVA: 0x48BE908 Offset: 0x48BE908 VA: 0x48BE908
	private UIModelGroup.NewbieRecruitCalcResult CalcNewbieRecruitParams(uint gameMode, uint matchMode) { }

	// RVA: 0x48B728C Offset: 0x48B728C VA: 0x48B728C
	public bool IsRematchInvitePopupEnabled() { }

	// RVA: 0x48BF028 Offset: 0x48BF028 VA: 0x48BF028
	public void OnRematchGroupFormedForRecommend(ulong groupId) { }

	// RVA: 0x48BF58C Offset: 0x48BF58C VA: 0x48BF58C
	public void ReconcileRematchRecommendTracking() { }

	// RVA: 0x48BFD98 Offset: 0x48BFD98 VA: 0x48BFD98
	public void OnMatchResultReadyForRematchRecommend() { }

	// RVA: 0x48BFCCC Offset: 0x48BFCCC VA: 0x48BFCCC
	private void ClearRematchRecommendTracking() { }

	// RVA: 0x48C0B20 Offset: 0x48C0B20 VA: 0x48C0B20
	private void TryEnqueueRematchFriendRecommend(ulong teammateId, UIModelGroup.RematchCoPlayData data) { }

	// RVA: 0x48C1410 Offset: 0x48C1410 VA: 0x48C1410
	public void FlushPendingRematchFriendRecommend() { }

	// RVA: 0x48C1EB4 Offset: 0x48C1EB4 VA: 0x48C1EB4
	public void .ctor() { }

	// RVA: 0x48C26C4 Offset: 0x48C26C4 VA: 0x48C26C4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x48C2718 Offset: 0x48C2718 VA: 0x48C2718
	private bool <GroupHDEnterCaptainLobby>b__483_0(GroupMemberInfo x) { }

	// RVA: 0x48C2748 Offset: 0x48C2748 VA: 0x48C2748
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x48C2750 Offset: 0x48C2750 VA: 0x48C2750
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupMemberInviteType // TypeDefIndex: 26083
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.GroupMemberInviteType Normal = 0;
	public const UIModelGroup.GroupMemberInviteType NeedUpgradeToInvite = 1;
	public const UIModelGroup.GroupMemberInviteType GroupModeIsMax = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IntentToDo // TypeDefIndex: 26084
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.IntentToDo None = 0;
	public const UIModelGroup.IntentToDo Invite = 1;
	public const UIModelGroup.IntentToDo Recruit = 2;
	public const UIModelGroup.IntentToDo SendReserveMessage = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GroupAcceptSource // TypeDefIndex: 26085
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.GroupAcceptSource None = 0;
	public const UIModelGroup.GroupAcceptSource NewbieRecruitRecommendation = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeaveGroupType // TypeDefIndex: 26086
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.ELeaveGroupType None = 0;
	public const UIModelGroup.ELeaveGroupType OnlyCloseUI = 1;
	public const UIModelGroup.ELeaveGroupType CloseUIAndClearData = 2;
	public const UIModelGroup.ELeaveGroupType SceneEditLEAVE1 = 3;
	public const UIModelGroup.ELeaveGroupType SceneEditLEAVE2 = 4;
	public const UIModelGroup.ELeaveGroupType SceneEditLEAVE3 = 5;
	public const UIModelGroup.ELeaveGroupType HudMatchResult = 6;
	public const UIModelGroup.ELeaveGroupType FriendSpectate = 7;
	public const UIModelGroup.ELeaveGroupType ForHalfwayJoin = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETeamRankLimitState // TypeDefIndex: 26087
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.ETeamRankLimitState NoPreLimit_BeyondRange = 0;
	public const UIModelGroup.ETeamRankLimitState PreLimit_FullTeam = 1;
	public const UIModelGroup.ETeamRankLimitState PreLimit_InRange = 2;
	public const UIModelGroup.ETeamRankLimitState Limited = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETrioRankBanState // TypeDefIndex: 26088
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.ETrioRankBanState NoBan_Allow = 0;
	public const UIModelGroup.ETrioRankBanState NotYetBan = 1;
	public const UIModelGroup.ETrioRankBanState NoBan_Trio_But_NotAutoMatch = 2;
	public const UIModelGroup.ETrioRankBanState NoBan_FullTeam = 3;
	public const UIModelGroup.ETrioRankBanState Banned = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERematchEndSource // TypeDefIndex: 26089
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.ERematchEndSource OnRematchTeamInfo = 0;
	public const UIModelGroup.ERematchEndSource CheckRematchResultOnCountdownEnd = 1;
	public const UIModelGroup.ERematchEndSource UpdateGroupInfo_GroupJoin = 2;
	public const UIModelGroup.ERematchEndSource CannotQuickStart = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERematchLogResult // TypeDefIndex: 26090
{

	// Fields
	public int value__; // 0x0
	public const UIModelGroup.ERematchLogResult None = 0;
	public const UIModelGroup.ERematchLogResult Success = 1;
	public const UIModelGroup.ERematchLogResult QuickStart = 2;
	public const UIModelGroup.ERematchLogResult Failed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AcceptInviteCache // TypeDefIndex: 26091
{

	// Fields
	[CompilerGenerated]
	private ulong <GroupId>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <Region>k__BackingField; // 0x18
	[CompilerGenerated]
	private ulong <InviterId>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <GroupCode>k__BackingField; // 0x28
	[CompilerGenerated]
	private EGroup.InviteChannelType <Channel>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <SecretCode>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <AutoAccept>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <RecruitCode>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <AutoAcceptByStatus>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <QrSecretCode>k__BackingField; // 0x58
	[CompilerGenerated]
	private EUISource <UISource>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <SetUnready>k__BackingField; // 0x64
	[CompilerGenerated]
	private EGroup.PlayerDisplayState <DisplayState>k__BackingField; // 0x68
	[CompilerGenerated]
	private UIModelGroup.GroupAcceptSource <AcceptSource>k__BackingField; // 0x6C

	// Properties
	public ulong GroupId { get; set; }
	public string Region { get; set; }
	public ulong InviterId { get; set; }
	public string GroupCode { get; set; }
	public EGroup.InviteChannelType Channel { get; set; }
	public string SecretCode { get; set; }
	public bool AutoAccept { get; set; }
	public string RecruitCode { get; set; }
	public bool AutoAcceptByStatus { get; set; }
	public string QrSecretCode { get; set; }
	public EUISource UISource { get; set; }
	public bool SetUnready { get; set; }
	public EGroup.PlayerDisplayState DisplayState { get; set; }
	public UIModelGroup.GroupAcceptSource AcceptSource { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x48F3444 Offset: 0x48F3444 VA: 0x48F3444
	public ulong get_GroupId() { }

	[CompilerGenerated]
	// RVA: 0x48F344C Offset: 0x48F344C VA: 0x48F344C
	public void set_GroupId(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x48F3454 Offset: 0x48F3454 VA: 0x48F3454
	public string get_Region() { }

	[CompilerGenerated]
	// RVA: 0x48F345C Offset: 0x48F345C VA: 0x48F345C
	public void set_Region(string value) { }

	[CompilerGenerated]
	// RVA: 0x48F3464 Offset: 0x48F3464 VA: 0x48F3464
	public ulong get_InviterId() { }

	[CompilerGenerated]
	// RVA: 0x48F346C Offset: 0x48F346C VA: 0x48F346C
	public void set_InviterId(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x48F3474 Offset: 0x48F3474 VA: 0x48F3474
	public string get_GroupCode() { }

	[CompilerGenerated]
	// RVA: 0x48F347C Offset: 0x48F347C VA: 0x48F347C
	public void set_GroupCode(string value) { }

	[CompilerGenerated]
	// RVA: 0x48F3484 Offset: 0x48F3484 VA: 0x48F3484
	public EGroup.InviteChannelType get_Channel() { }

	[CompilerGenerated]
	// RVA: 0x48F348C Offset: 0x48F348C VA: 0x48F348C
	public void set_Channel(EGroup.InviteChannelType value) { }

	[CompilerGenerated]
	// RVA: 0x48F3494 Offset: 0x48F3494 VA: 0x48F3494
	public string get_SecretCode() { }

	[CompilerGenerated]
	// RVA: 0x48F349C Offset: 0x48F349C VA: 0x48F349C
	public void set_SecretCode(string value) { }

	[CompilerGenerated]
	// RVA: 0x48F34A4 Offset: 0x48F34A4 VA: 0x48F34A4
	public bool get_AutoAccept() { }

	[CompilerGenerated]
	// RVA: 0x48F34AC Offset: 0x48F34AC VA: 0x48F34AC
	public void set_AutoAccept(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48F34B4 Offset: 0x48F34B4 VA: 0x48F34B4
	public string get_RecruitCode() { }

	[CompilerGenerated]
	// RVA: 0x48F34BC Offset: 0x48F34BC VA: 0x48F34BC
	public void set_RecruitCode(string value) { }

	[CompilerGenerated]
	// RVA: 0x48F34C4 Offset: 0x48F34C4 VA: 0x48F34C4
	public bool get_AutoAcceptByStatus() { }

	[CompilerGenerated]
	// RVA: 0x48F34CC Offset: 0x48F34CC VA: 0x48F34CC
	public void set_AutoAcceptByStatus(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48F34D4 Offset: 0x48F34D4 VA: 0x48F34D4
	public string get_QrSecretCode() { }

	[CompilerGenerated]
	// RVA: 0x48F34DC Offset: 0x48F34DC VA: 0x48F34DC
	public void set_QrSecretCode(string value) { }

	[CompilerGenerated]
	// RVA: 0x48F34E4 Offset: 0x48F34E4 VA: 0x48F34E4
	public EUISource get_UISource() { }

	[CompilerGenerated]
	// RVA: 0x48F34EC Offset: 0x48F34EC VA: 0x48F34EC
	public void set_UISource(EUISource value) { }

	[CompilerGenerated]
	// RVA: 0x48F34F4 Offset: 0x48F34F4 VA: 0x48F34F4
	public bool get_SetUnready() { }

	[CompilerGenerated]
	// RVA: 0x48F34FC Offset: 0x48F34FC VA: 0x48F34FC
	public void set_SetUnready(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48F3504 Offset: 0x48F3504 VA: 0x48F3504
	public EGroup.PlayerDisplayState get_DisplayState() { }

	[CompilerGenerated]
	// RVA: 0x48F350C Offset: 0x48F350C VA: 0x48F350C
	public void set_DisplayState(EGroup.PlayerDisplayState value) { }

	[CompilerGenerated]
	// RVA: 0x48F3514 Offset: 0x48F3514 VA: 0x48F3514
	public UIModelGroup.GroupAcceptSource get_AcceptSource() { }

	[CompilerGenerated]
	// RVA: 0x48F351C Offset: 0x48F351C VA: 0x48F351C
	public void set_AcceptSource(UIModelGroup.GroupAcceptSource value) { }

	// RVA: 0x48F3524 Offset: 0x48F3524 VA: 0x48F3524
	public void Clear() { }

	// RVA: 0x48F3610 Offset: 0x48F3610 VA: 0x48F3610
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AcceptJoinCache // TypeDefIndex: 26092
{

	// Fields
	[CompilerGenerated]
	private ulong <GroupId>k__BackingField; // 0x10
	[CompilerGenerated]
	private GroupJoinRequestNtf <GroupJoinRequestNtf>k__BackingField; // 0x18
	[CompilerGenerated]
	private bool <AutoAcceptByStatus>k__BackingField; // 0x20
	[CompilerGenerated]
	private EUISource <UISource>k__BackingField; // 0x24

	// Properties
	public ulong GroupId { get; set; }
	public GroupJoinRequestNtf GroupJoinRequestNtf { get; set; }
	public bool AutoAcceptByStatus { get; set; }
	public EUISource UISource { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x48F3618 Offset: 0x48F3618 VA: 0x48F3618
	public ulong get_GroupId() { }

	[CompilerGenerated]
	// RVA: 0x48F3620 Offset: 0x48F3620 VA: 0x48F3620
	public void set_GroupId(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x48F3628 Offset: 0x48F3628 VA: 0x48F3628
	public GroupJoinRequestNtf get_GroupJoinRequestNtf() { }

	[CompilerGenerated]
	// RVA: 0x48F3630 Offset: 0x48F3630 VA: 0x48F3630
	public void set_GroupJoinRequestNtf(GroupJoinRequestNtf value) { }

	[CompilerGenerated]
	// RVA: 0x48F3638 Offset: 0x48F3638 VA: 0x48F3638
	public bool get_AutoAcceptByStatus() { }

	[CompilerGenerated]
	// RVA: 0x48F3640 Offset: 0x48F3640 VA: 0x48F3640
	public void set_AutoAcceptByStatus(bool value) { }

	[CompilerGenerated]
	// RVA: 0x48F3648 Offset: 0x48F3648 VA: 0x48F3648
	public EUISource get_UISource() { }

	[CompilerGenerated]
	// RVA: 0x48F3650 Offset: 0x48F3650 VA: 0x48F3650
	public void set_UISource(EUISource value) { }

	// RVA: 0x48F3658 Offset: 0x48F3658 VA: 0x48F3658
	public void Clear() { }

	// RVA: 0x48F36C8 Offset: 0x48F36C8 VA: 0x48F36C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GroupUpgradeToJoinCacheData // TypeDefIndex: 26093
{

	// Fields
	public UIModelGroup.GroupMemberInviteType groupInviteType; // 0x10
	public GroupJoinRequestNtf inviteNtfData; // 0x18
	public ulong groupInfoId; // 0x20

	// Methods

	// RVA: 0x48F36D0 Offset: 0x48F36D0 VA: 0x48F36D0
	public void Clear() { }

	// RVA: 0x48F3744 Offset: 0x48F3744 VA: 0x48F3744
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NewbieRecruitQuickJoinAfterLeaveIntentInfo // TypeDefIndex: 26094
{

	// Fields
	public ulong SourceGroupId; // 0x10
	public bool OpenMapBonus; // 0x18
	public EMatch.GameMode GameMode; // 0x1C
	public EMatch.MatchMode MatchMode; // 0x20
	public EMatch.GroupMode GroupMode; // 0x24
	public uint BrRank; // 0x28
	public uint CsRank; // 0x2C
	public uint CsPeakRank; // 0x30
	public uint[] TeamTags; // 0x38
	public uint SpecialModeEventId; // 0x40

	// Methods

	// RVA: 0x48F374C Offset: 0x48F374C VA: 0x48F374C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IntentInviteInfo // TypeDefIndex: 26095
{

	// Fields
	public ulong m_AccountID; // 0x10
	public string m_Region; // 0x18
	public EGroup.InviteChannelType m_Channel; // 0x20
	public EGroup.InviteeType m_InviteeType; // 0x24

	// Methods

	// RVA: 0x48F3754 Offset: 0x48F3754 VA: 0x48F3754
	public void .ctor(ulong account_id, string region, EGroup.InviteChannelType channel, EGroup.InviteeType inviteeType = 0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IntentRequestJoinInfo // TypeDefIndex: 26096
{

	// Fields
	public GroupInviteNtf GroupInviteInfo; // 0x10
	public TeammateStats GroupJoinInfo; // 0x18
	public EGroup.InviteeType InviteeType; // 0x20

	// Methods

	// RVA: 0x48F37B0 Offset: 0x48F37B0 VA: 0x48F37B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct NewbieRecruitCalcResult // TypeDefIndex: 26097
{

	// Fields
	public uint MaxRank; // 0x0
	public bool MapPoolBonus; // 0x4
	public uint SpecialModeEventId; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RematchCoPlayData // TypeDefIndex: 26098
{

	// Fields
	public int MatchTogether; // 0x10
	public int BooyahTogether; // 0x14

	// Methods

	// RVA: 0x48F37F4 Offset: 0x48F37F4 VA: 0x48F37F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26099
{

	// Fields
	public static readonly UIModelGroup.<>c <>9; // 0x0
	public static Func<uint, string> <>9__332_0; // 0x8
	public static Func<string, string, string> <>9__332_1; // 0x10
	public static Func<uint, string> <>9__332_2; // 0x18
	public static Func<string, string, string> <>9__332_3; // 0x20
	public static Func<MapModeData, bool> <>9__450_0; // 0x28
	public static Func<MapModeData, uint> <>9__450_1; // 0x30
	public static Converter<MapModeData, uint> <>9__454_0; // 0x38
	public static Predicate<MapOpeningInfo> <>9__495_0; // 0x40
	public static Predicate<RematchPlayer> <>9__564_0; // 0x48

	// Methods

	// RVA: 0x48F37FC Offset: 0x48F37FC VA: 0x48F37FC
	private static void .cctor() { }

	// RVA: 0x48F3860 Offset: 0x48F3860 VA: 0x48F3860
	public void .ctor() { }

	// RVA: 0x48F3868 Offset: 0x48F3868 VA: 0x48F3868
	internal string <RequestAcceptInternal>b__332_0(uint i) { }

	// RVA: 0x48F38DC Offset: 0x48F38DC VA: 0x48F38DC
	internal string <RequestAcceptInternal>b__332_1(string s1, string s2) { }

	// RVA: 0x48F393C Offset: 0x48F393C VA: 0x48F393C
	internal string <RequestAcceptInternal>b__332_2(uint i) { }

	// RVA: 0x48F39B0 Offset: 0x48F39B0 VA: 0x48F39B0
	internal string <RequestAcceptInternal>b__332_3(string s1, string s2) { }

	// RVA: 0x48F3A10 Offset: 0x48F3A10 VA: 0x48F3A10
	internal bool <RequestCreateHonorChallengeGroup>b__450_0(MapModeData selectedMap) { }

	// RVA: 0x48F3A1C Offset: 0x48F3A1C VA: 0x48F3A1C
	internal uint <RequestCreateHonorChallengeGroup>b__450_1(MapModeData selectedMap) { }

	// RVA: 0x48F3A34 Offset: 0x48F3A34 VA: 0x48F3A34
	internal uint <RequestGroupChange>b__454_0(MapModeData x) { }

	// RVA: 0x48F3A4C Offset: 0x48F3A4C VA: 0x48F3A4C
	internal bool <GroupMemberLackMapV2>b__495_0(MapOpeningInfo x) { }

	// RVA: 0x48F3A6C Offset: 0x48F3A6C VA: 0x48F3A6C
	internal bool <CheckAndQuitRematchIfNeeded>b__564_0(RematchPlayer p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass320_0 // TypeDefIndex: 26100
{

	// Fields
	public Func<bool> canSend; // 0x10
	public UIModelGroup <>4__this; // 0x18
	public List<uint> map_ids; // 0x20
	public bool isRanking; // 0x28
	public uint game_mode; // 0x2C
	public MHDHIJFMCHE group_mode; // 0x30
	public uint difficulty; // 0x34
	public uint match_mode; // 0x38
	public EGroup.CreateFromType fromType; // 0x3C
	public bool isRandomMap; // 0x40
	public uint requireRank; // 0x44
	public string groupTag; // 0x48
	public uint requireMaxRank; // 0x50
	public bool intraTeamDuel; // 0x54
	public ulong rematch_team_id; // 0x58
	public long rematch_end_timestamp; // 0x60
	public Action onSendSuccess; // 0x68

	// Methods

	// RVA: 0x48F3AF4 Offset: 0x48F3AF4 VA: 0x48F3AF4
	public void .ctor() { }

	// RVA: 0x48F3AFC Offset: 0x48F3AFC VA: 0x48F3AFC
	internal void <RequestCreateGroup>b__0(ResErrorCode error, ResDownloadType download_type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass322_0 // TypeDefIndex: 26101
{

	// Fields
	public Func<bool> canSend; // 0x10
	public UIModelGroup <>4__this; // 0x18
	public ulong account_id; // 0x20
	public ulong groupId; // 0x28
	public EGroup.InviteeType inviteType; // 0x30
	public bool needShowTweenTips; // 0x34
	public Action onSendSuccess; // 0x38

	// Methods

	// RVA: 0x48F3C48 Offset: 0x48F3C48 VA: 0x48F3C48
	public void .ctor() { }

	// RVA: 0x48F3C50 Offset: 0x48F3C50 VA: 0x48F3C50
	internal void <RequestJoinGroup>b__0(ResErrorCode error, ResDownloadType download_type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass329_0 // TypeDefIndex: 26102
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public ulong group_id; // 0x18
	public string region; // 0x20
	public ulong inviterid; // 0x28
	public string group_code; // 0x30
	public EGroup.InviteChannelType channel; // 0x38
	public string secretCode; // 0x40
	public bool autoAccept; // 0x48
	public string recruitCode; // 0x50
	public bool autoAcceptByStatus; // 0x58
	public string qr_secretcode; // 0x60
	public bool setUnready; // 0x68
	public EGroup.PlayerDisplayState displayState; // 0x6C
	public UIModelGroup.GroupAcceptSource acceptSource; // 0x70

	// Methods

	// RVA: 0x48F3D64 Offset: 0x48F3D64 VA: 0x48F3D64
	public void .ctor() { }

	// RVA: 0x48F3D6C Offset: 0x48F3D6C VA: 0x48F3D6C
	internal void <RequestAccept>b__0(ResErrorCode error, ResDownloadType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass339_0 // TypeDefIndex: 26103
{

	// Fields
	public ulong kickout_id; // 0x10

	// Methods

	// RVA: 0x48F3DD8 Offset: 0x48F3DD8 VA: 0x48F3DD8
	public void .ctor() { }

	// RVA: 0x48F3DE0 Offset: 0x48F3DE0 VA: 0x48F3DE0
	internal bool <RequestKickout>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass348_0 // TypeDefIndex: 26104
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public EMatchReasonTextKey matchmakingReason; // 0x18

	// Methods

	// RVA: 0x48F3E04 Offset: 0x48F3E04 VA: 0x48F3E04
	public void .ctor() { }

	// RVA: 0x48F3E0C Offset: 0x48F3E0C VA: 0x48F3E0C
	internal void <RequestStart>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass349_0 // TypeDefIndex: 26105
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public EMatchReasonTextKey matchmakingReason; // 0x18

	// Methods

	// RVA: 0x48F3E30 Offset: 0x48F3E30 VA: 0x48F3E30
	public void .ctor() { }

	// RVA: 0x48F3E38 Offset: 0x48F3E38 VA: 0x48F3E38
	internal void <RequestStartInternal>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass351_0 // TypeDefIndex: 26106
{

	// Fields
	public UISecondConfirmContoller confirmCtrl; // 0x10
	public UIModelGroup <>4__this; // 0x18
	public Action onConfirm; // 0x20

	// Methods

	// RVA: 0x48F44E8 Offset: 0x48F44E8 VA: 0x48F44E8
	public void .ctor() { }

	// RVA: 0x48F44F0 Offset: 0x48F44F0 VA: 0x48F44F0
	internal void <ShowSoftIsolationConfirmDialog>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass363_0 // TypeDefIndex: 26107
{

	// Fields
	public GroupInfo resData; // 0x10
	public UIModelGroup <>4__this; // 0x18
	public ulong myId; // 0x20

	// Methods

	// RVA: 0x48F4554 Offset: 0x48F4554 VA: 0x48F4554
	public void .ctor() { }

	// RVA: 0x48F455C Offset: 0x48F455C VA: 0x48F455C
	internal bool <UpdateGroupInfo>b__1(GroupMemberInfo mem) { }

	// RVA: 0x48F458C Offset: 0x48F458C VA: 0x48F458C
	internal bool <UpdateGroupInfo>b__2(GroupMemberInfo mem) { }

	// RVA: 0x48F45C4 Offset: 0x48F45C4 VA: 0x48F45C4
	internal bool <UpdateGroupInfo>b__3(GroupMemberInfo member) { }

	// RVA: 0x48F45E8 Offset: 0x48F45E8 VA: 0x48F45E8
	internal bool <UpdateGroupInfo>b__4(GroupMemberInfo member) { }

	// RVA: 0x48F460C Offset: 0x48F460C VA: 0x48F460C
	internal bool <UpdateGroupInfo>b__0(GroupMemberInfo m) { }

	// RVA: 0x48F4630 Offset: 0x48F4630 VA: 0x48F4630
	internal bool <UpdateGroupInfo>b__5(GroupMemberInfo mem) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass364_0 // TypeDefIndex: 26108
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x48F4654 Offset: 0x48F4654 VA: 0x48F4654
	public void .ctor() { }

	// RVA: 0x48F465C Offset: 0x48F465C VA: 0x48F465C
	internal bool <UpdateGroupReady>b__0(GroupMemberInfo member) { }

	// RVA: 0x48F4680 Offset: 0x48F4680 VA: 0x48F4680
	internal bool <UpdateGroupReady>b__1(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass420_0 // TypeDefIndex: 26109
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public UIModelMapOpeningInfo modelOpeningInfo; // 0x18

	// Methods

	// RVA: 0x48F46A4 Offset: 0x48F46A4 VA: 0x48F46A4
	public void .ctor() { }

	// RVA: 0x48F46AC Offset: 0x48F46AC VA: 0x48F46AC
	internal void <FakeUGCMapInfoAndRequest>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass455_0 // TypeDefIndex: 26110
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public bool quickStartState; // 0x18
	public bool showTips; // 0x19
	public bool byClickBtn; // 0x1A
	public EMatchReasonTextKey matchmakingReason; // 0x1C
	public EGroupReadyReason readyReason; // 0x20

	// Methods

	// RVA: 0x48F48DC Offset: 0x48F48DC VA: 0x48F48DC
	public void .ctor() { }

	// RVA: 0x48F48E4 Offset: 0x48F48E4 VA: 0x48F48E4
	internal void <RequestReady>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass465_0 // TypeDefIndex: 26111
{

	// Fields
	public uint mapId; // 0x10
	public Predicate<uint> <>9__0; // 0x18

	// Methods

	// RVA: 0x48F4918 Offset: 0x48F4918 VA: 0x48F4918
	public void .ctor() { }

	// RVA: 0x48F4920 Offset: 0x48F4920 VA: 0x48F4920
	internal bool <CheckMemberLackOfMaps>b__0(uint a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass472_0 // TypeDefIndex: 26112
{

	// Fields
	public ulong memberAccountId; // 0x10

	// Methods

	// RVA: 0x48F4930 Offset: 0x48F4930 VA: 0x48F4930
	public void .ctor() { }

	// RVA: 0x48F4938 Offset: 0x48F4938 VA: 0x48F4938
	internal bool <CheckAndShowEmulatorWarningTip>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass473_0 // TypeDefIndex: 26113
{

	// Fields
	public ulong memberAccountId; // 0x10

	// Methods

	// RVA: 0x48F4960 Offset: 0x48F4960 VA: 0x48F4960
	public void .ctor() { }

	// RVA: 0x48F4968 Offset: 0x48F4968 VA: 0x48F4968
	internal bool <CheckNewMemberCreditScorePunishTip>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass474_0 // TypeDefIndex: 26114
{

	// Fields
	public ulong memberAccountId; // 0x10

	// Methods

	// RVA: 0x48F4988 Offset: 0x48F4988 VA: 0x48F4988
	public void .ctor() { }

	// RVA: 0x48F4990 Offset: 0x48F4990 VA: 0x48F4990
	internal bool <CheckNewMemberGameBufSendMessage>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass475_0 // TypeDefIndex: 26115
{

	// Fields
	public ulong memberAccountId; // 0x10

	// Methods

	// RVA: 0x48F49B0 Offset: 0x48F49B0 VA: 0x48F49B0
	public void .ctor() { }

	// RVA: 0x48F49B8 Offset: 0x48F49B8 VA: 0x48F49B8
	internal bool <CheckNewMemberHGDifficultyTip>b__0(GroupMemberInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass512_0 // TypeDefIndex: 26116
{

	// Fields
	public UIModelGroup <>4__this; // 0x10
	public uint requestGameMode; // 0x18
	public uint requestGroupMode; // 0x1C

	// Methods

	// RVA: 0x48F49D8 Offset: 0x48F49D8 VA: 0x48F49D8
	public void .ctor() { }

	// RVA: 0x48F49E0 Offset: 0x48F49E0 VA: 0x48F49E0
	internal void <RequestTeamUpRecommendList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass513_0 // TypeDefIndex: 26117
{

	// Fields
	public TeamUpRecommendAccountInfo info; // 0x10

	// Methods

	// RVA: 0x48F4E98 Offset: 0x48F4E98 VA: 0x48F4E98
	public void .ctor() { }

	// RVA: 0x48F4EA0 Offset: 0x48F4EA0 VA: 0x48F4EA0
	internal bool <GetTeamUpRecommendStats>b__0(RankingStatsSummary a) { }

	// RVA: 0x48F4EF4 Offset: 0x48F4EF4 VA: 0x48F4EF4
	internal bool <GetTeamUpRecommendStats>b__1(RankingStatsSummary a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass516_0 // TypeDefIndex: 26118
{

	// Fields
	public uint gameMode; // 0x10
	public uint groupMode; // 0x14

	// Methods

	// RVA: 0x48F4F58 Offset: 0x48F4F58 VA: 0x48F4F58
	public void .ctor() { }

	// RVA: 0x48F4F60 Offset: 0x48F4F60 VA: 0x48F4F60
	internal bool <GetTeamUpRecommendConfig>b__0(TeamUpRecommendConfigDesc a) { }

	// RVA: 0x48F4F84 Offset: 0x48F4F84 VA: 0x48F4F84
	internal bool <GetTeamUpRecommendConfig>b__1(TeamUpRecommendConfigDesc a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass523_0 // TypeDefIndex: 26119
{

	// Fields
	public ulong accountId; // 0x10

	// Methods

	// RVA: 0x48F4FC0 Offset: 0x48F4FC0 VA: 0x48F4FC0
	public void .ctor() { }

	// RVA: 0x48F4FC8 Offset: 0x48F4FC8 VA: 0x48F4FC8
	internal bool <GetMemberGroupAnim>b__0(GroupMemberInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass555_0 // TypeDefIndex: 26120
{

	// Fields
	public ulong currentPlayerId; // 0x10

	// Methods

	// RVA: 0x48F4FEC Offset: 0x48F4FEC VA: 0x48F4FEC
	public void .ctor() { }

	// RVA: 0x48F4FF4 Offset: 0x48F4FF4 VA: 0x48F4FF4
	internal bool <SimulatePlayerRematchResponse>b__0(RematchPlayer p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass563_0 // TypeDefIndex: 26121
{

	// Fields
	public ulong uid; // 0x10

	// Methods

	// RVA: 0x48F502C Offset: 0x48F502C VA: 0x48F502C
	public void .ctor() { }

	// RVA: 0x48F5034 Offset: 0x48F5034 VA: 0x48F5034
	internal bool <IsMemberRematchStateReady>b__0(RematchPlayer p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass587_0 // TypeDefIndex: 26122
{

	// Fields
	public KeyValuePair<ulong, UIModelGroup.RematchCoPlayData> kv; // 0x10

	// Methods

	// RVA: 0x48F5058 Offset: 0x48F5058 VA: 0x48F5058
	public void .ctor() { }

	// RVA: 0x48F5060 Offset: 0x48F5060 VA: 0x48F5060
	internal bool <ReconcileRematchRecommendTracking>b__0(GroupMemberInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass590_0 // TypeDefIndex: 26123
{

	// Fields
	public ulong teammateId; // 0x10

	// Methods

	// RVA: 0x48F50D0 Offset: 0x48F50D0 VA: 0x48F50D0
	public void .ctor() { }

	// RVA: 0x48F50D8 Offset: 0x48F50D8 VA: 0x48F50D8
	internal bool <TryEnqueueRematchFriendRecommend>b__0(GroupMemberInfo m) { }
}
