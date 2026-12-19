// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSquadTreasure : UIBaseModel // TypeDefIndex: 27234
{

	// Fields
	private static readonly Dictionary<int, string> MonthLocKeyDict; // 0x0
	private Dictionary<uint, SquadTreasureSettingDesc> m_DictIdToSquadTreasureSetting; // 0x20
	private Dictionary<uint, List<SquadTreasureAwardDesc>> m_DictIdToSquadTreasureAward; // 0x28
	private Dictionary<uint, List<RecommendTopUpTeam>> m_DictRecommendTypeToInfo; // 0x30
	private Dictionary<ulong, TopUpTeamInvitation> m_DictAccountIdToInvitation; // 0x38
	private List<TopUpTeamInvitation> m_CachedValidInvitationList; // 0x40
	private bool m_IsValidInvitationDirty; // 0x48
	private Dictionary<ulong, RecommendTopUpTeam> m_DictGroupIdToTeam; // 0x50
	private Dictionary<ulong, TopUpMember> m_DictAccountIdToMember; // 0x58
	private HashSet<ulong> m_ReadInvitationAccountIds; // 0x60
	private HashSet<ulong> m_InTeamAccountIds; // 0x68
	private HashSet<ulong> m_AddFriendRequestedAccountIds; // 0x70
	private CSGetAccountTeamTopUpInfoRes m_AccountTeamTopUpInfoRes; // 0x78
	public const uint PropID_CreateTopUpTeam = 1;
	public const uint PropID_GetAccountTeamTopUpInfo = 2;
	public const uint PropID_InviteFriends = 4;
	public const uint PropID_JoinTopUpTeam = 8;
	public const uint PropID_LeaveTopUpTeam = 16;
	public const uint PropID_ClaimTopUpTeamAward = 32;
	public const uint PropID_RecommendTopUpTeams = 64;
	public const uint PropID_ChangeTopUpTeamSetting = 128;
	public const uint PropID_GetTopUpTeamInfo = 256;
	public const uint PropID_UpdateTopUpTeamProgress = 512;
	public const uint PropID_RejectTopUpTeamInvitation = 1024;
	public const uint PropID_UpdateTopUpTeamInvitation = 2048;
	public const uint PropID_UpdateMyTopupAmount = 4096;
	public const uint PropID_UpdateInTeamAccountIds = 8192;
	public const uint PropID_AutoFindTopUpTeam = 16384;
	public const uint PropID_GetAccountCompletedTopUpTeams = 32768;
	public const uint PropID_GetTopUpTeamQRCodeToken = 65536;
	private const ulong REQUEST_GET_TOPUP_TEAM_INFO_INTERVAL = 300;
	private const ulong REQUEST_RECOMMEND_TOPUP_TEAMS_INTERVAL = 300;
	private const ulong REQUEST_IN_TEAM_ACCOUNT_IDS_INTERVAL = 900;
	public const ulong TOPUP_TEAM_INVITATION_VALID_TIME = 86400;
	private const ulong REQUEST_JOIN_TOPUP_TEAM_INTERVAL = 3;
	private const ulong REQUEST_JOIN_TOPUP_TEAM_CD = 1;
	public const string TEAM_CODE_PREFIX = "T_50_LC_SQUARDTREASURE_13";
	public const int TEAM_CODE_LENGTH = 12;
	public const string FIRST_TOPUP_TEAM_KEY = "FIRST_TOPUP_TEAM_KEY_{0}";
	public const string BE_KICKED_OFF_KEY = "BE_KICKED_OFF_KEY_{0}_{1}";
	private const uint INITIAL_PROGRESS_COUNT = 0;
	public const string SECERT_TEAM = "SECRETTEAM";
	public const string FRIENDONLY_TEAM_PREFIX = "FTEAM";
	public const string PUBLIC_TEAM_PREFIX = "PTEAM";
	public const string TAKE_PHOTO_HIGHTLIGHT_KEY = "TAKE_PHOTO_HIGHTLIGHT_KEY_{0}_{1}";
	private const string LAST_LEADER_KEY = "SquadTreasure_LastLeader_{0}_{1}";
	private const string NEED_LEADER_POPUP_KEY = "SquadTreasure_NeedLeaderPopup_{0}";
	private bool m_IsRequestingGetAccountTeamTopUpInfo; // 0x80
	private bool m_IsRequestingRecommendTopUpTeams; // 0x81
	private bool m_IsRequestingAutoFindTopUpTeam; // 0x82
	private bool m_IsRequestingGetAccountCompletedTopUpTeams; // 0x83
	private ulong m_LastRequestInfoTimeStamp; // 0x88
	private ulong m_LastRequestRecommendTopUpTeamsTimeStamp; // 0x90
	private ulong m_LastRequestJoinTopUpTeamTimeStamp; // 0x98
	private ulong m_LastRequestInTeamAccountIdsTimeStamp; // 0xA0
	private Dictionary<uint, List<TopUpTeam>> m_CompletedTopUpTeamsDict; // 0xA8
	private uint m_CompletedTeamsCount; // 0xB0
	private TopUpTeam m_MySquadTreasureTeam; // 0xB8
	private Dictionary<ulong, string> m_QRCodeTokenByTeamId; // 0xC0
	private bool m_IsFirstRequestRecommendTopUpTeams; // 0xC8
	private bool m_IsJoinTeamSuccess; // 0xC9
	private bool m_HasNewRecommendData; // 0xCA
	private bool m_HasCreatedTeam; // 0xCB
	private uint m_CurRewardProgress; // 0xCC
	private List<uint> m_ClaimedAwardIds; // 0xD0
	private ulong m_LastTeamListRefreshTimeStamp; // 0xD8
	private ulong m_LastQuickJoinTimeStamp; // 0xE0
	private uint m_MyTopupAmount; // 0xE8
	private Nullable<uint> m_CurActiveSquadTreasureId; // 0xEC
	private bool m_IsPrivateTeamReminderCanShow; // 0xF4
	private const float CLAIM_TO_LEAVE_MIN_INTERVAL = 1.5;
	private bool m_IsProcessingLeaveWithAutoClaim; // 0xF5
	private uint m_LeaveWithAutoClaimDelayCallId; // 0xF8

	// Properties
	public bool IsJoinTeamSuccess { get; set; }
	public bool HasNewRecommendData { get; }
	public TopUpTeam MySquadTreasureTeam { get; }
	public bool HasCreatedTeam { get; set; }
	public uint CurRewardProgress { get; }
	public List<uint> ClaimedAwardIds { get; }
	public ulong LastTeamListRefreshTimeStamp { get; set; }
	public ulong LastQuickJoinTimeStamp { get; set; }
	public bool IsMyTopupCompleted { get; }
	public uint CurActiveSquadTreasureId { get; }
	public List<TopUpTeamInvitation> TopUpTeamInvitationList { get; }
	public List<TopUpTeamInvitation> ValidTopUpTeamInvitationList { get; }
	public TopUpMember MyTopUpMemberInfo { get; }
	public bool IsPrivateTeamReminderCanShow { get; set; }

	// Methods

	// RVA: 0x4D38F90 Offset: 0x4D38F90 VA: 0x4D38F90
	public bool get_IsJoinTeamSuccess() { }

	// RVA: 0x4D38FE8 Offset: 0x4D38FE8 VA: 0x4D38FE8
	public void set_IsJoinTeamSuccess(bool value) { }

	// RVA: 0x4D39048 Offset: 0x4D39048 VA: 0x4D39048
	public bool get_HasNewRecommendData() { }

	// RVA: 0x4D390A8 Offset: 0x4D390A8 VA: 0x4D390A8
	public TopUpTeam get_MySquadTreasureTeam() { }

	// RVA: 0x4D39100 Offset: 0x4D39100 VA: 0x4D39100
	public bool get_HasCreatedTeam() { }

	// RVA: 0x4D39160 Offset: 0x4D39160 VA: 0x4D39160
	public void set_HasCreatedTeam(bool value) { }

	// RVA: 0x4D391C8 Offset: 0x4D391C8 VA: 0x4D391C8
	public uint get_CurRewardProgress() { }

	// RVA: 0x4D39220 Offset: 0x4D39220 VA: 0x4D39220
	public List<uint> get_ClaimedAwardIds() { }

	// RVA: 0x4D39278 Offset: 0x4D39278 VA: 0x4D39278
	public ulong get_LastTeamListRefreshTimeStamp() { }

	// RVA: 0x4D392D8 Offset: 0x4D392D8 VA: 0x4D392D8
	public void set_LastTeamListRefreshTimeStamp(ulong value) { }

	// RVA: 0x4D39340 Offset: 0x4D39340 VA: 0x4D39340
	public ulong get_LastQuickJoinTimeStamp() { }

	// RVA: 0x4D393A0 Offset: 0x4D393A0 VA: 0x4D393A0
	public void set_LastQuickJoinTimeStamp(ulong value) { }

	// RVA: 0x4D39408 Offset: 0x4D39408 VA: 0x4D39408
	public bool get_IsMyTopupCompleted() { }

	// RVA: 0x4D39484 Offset: 0x4D39484 VA: 0x4D39484
	public uint get_CurActiveSquadTreasureId() { }

	// RVA: 0x4D398D8 Offset: 0x4D398D8 VA: 0x4D398D8
	public List<TopUpTeamInvitation> get_TopUpTeamInvitationList() { }

	// RVA: 0x4D39990 Offset: 0x4D39990 VA: 0x4D39990
	public List<TopUpTeamInvitation> get_ValidTopUpTeamInvitationList() { }

	// RVA: 0x4D39DD8 Offset: 0x4D39DD8 VA: 0x4D39DD8
	private void MarkValidInvitationDirty() { }

	// RVA: 0x4D399FC Offset: 0x4D399FC VA: 0x4D399FC
	private void RebuildValidInvitationCache() { }

	// RVA: 0x4D39E74 Offset: 0x4D39E74 VA: 0x4D39E74
	public TopUpMember get_MyTopUpMemberInfo() { }

	// RVA: 0x4D3A0C4 Offset: 0x4D3A0C4 VA: 0x4D3A0C4
	public bool get_IsPrivateTeamReminderCanShow() { }

	// RVA: 0x4D3A124 Offset: 0x4D3A124 VA: 0x4D3A124
	public void set_IsPrivateTeamReminderCanShow(bool value) { }

	// RVA: 0x4D3A18C Offset: 0x4D3A18C VA: 0x4D3A18C
	public bool IsInvitationRead(ulong accountId) { }

	// RVA: 0x4D3A240 Offset: 0x4D3A240 VA: 0x4D3A240
	public void MarkInvitationAsRead(ulong accountId) { }

	// RVA: 0x4D3A31C Offset: 0x4D3A31C VA: 0x4D3A31C
	public bool HasUnreadValidInvitation() { }

	// RVA: 0x4D3A5BC Offset: 0x4D3A5BC VA: 0x4D3A5BC
	public bool ShouldShowLobbyV2PaymentRedDot() { }

	// RVA: 0x4D3A8F8 Offset: 0x4D3A8F8 VA: 0x4D3A8F8
	private void RefreshLobbyV2PaymentRedDot() { }

	// RVA: 0x4D3A998 Offset: 0x4D3A998 VA: 0x4D3A998 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D3A9F8 Offset: 0x4D3A9F8 VA: 0x4D3A9F8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D3ACF8 Offset: 0x4D3ACF8 VA: 0x4D3ACF8
	public bool IsSquadTreasureOpen() { }

	// RVA: 0x4D397DC Offset: 0x4D397DC VA: 0x4D397DC
	public SquadTreasureSettingDesc GetSquadTreasureSettingBySquadTreasureId(uint squadTreasureId) { }

	// RVA: 0x4D3AD5C Offset: 0x4D3AD5C VA: 0x4D3AD5C
	public List<SquadTreasureAwardDesc> GetSquadTreasureAwardListBySquadTreasureId(uint squadTreasureId) { }

	// RVA: 0x4D3AE18 Offset: 0x4D3AE18 VA: 0x4D3AE18
	public List<RecommendTopUpTeam> GetSquadTreasureRecommendInfoListByRecommendType(uint recommendType) { }

	// RVA: 0x4D3AEDC Offset: 0x4D3AEDC VA: 0x4D3AEDC
	public RecommendTopUpTeam GetSquadTreasureRecommendInfoByGroupId(ulong groupId) { }

	// RVA: 0x4D3AFA0 Offset: 0x4D3AFA0 VA: 0x4D3AFA0
	public TopUpTeamInvitation GetTopUpTeamInvitationInfoByAccountId(ulong accountId) { }

	// RVA: 0x4D3B05C Offset: 0x4D3B05C VA: 0x4D3B05C
	public TopUpMember GetTopUpMemberByAccountId(ulong accountId) { }

	// RVA: 0x4D3B118 Offset: 0x4D3B118 VA: 0x4D3B118
	public bool IsTopUpCompleted(ulong accountId) { }

	// RVA: 0x4D3A708 Offset: 0x4D3A708 VA: 0x4D3A708
	public bool HasSquadTreasureTeam() { }

	// RVA: 0x4D3B1BC Offset: 0x4D3B1BC VA: 0x4D3B1BC
	public bool HasRecommendTeam() { }

	// RVA: 0x4D3B3C8 Offset: 0x4D3B3C8 VA: 0x4D3B3C8
	public bool HasInvitationTeam() { }

	// RVA: 0x4D3B49C Offset: 0x4D3B49C VA: 0x4D3B49C
	public uint GetProgressCntByTopUpTeam(TopUpTeam topUpTeam) { }

	// RVA: 0x4D3B664 Offset: 0x4D3B664 VA: 0x4D3B664
	public List<uint> GetCanClaimRewardIdList() { }

	// RVA: 0x4D3A7B4 Offset: 0x4D3A7B4 VA: 0x4D3A7B4
	public bool CheckIsAllRewardClaimed() { }

	// RVA: 0x4D3B934 Offset: 0x4D3B934 VA: 0x4D3B934
	public bool IsLeaderInCurrentTeam(ulong accountId) { }

	// RVA: 0x4D3B9F8 Offset: 0x4D3B9F8 VA: 0x4D3B9F8
	public bool CheckNeedBeKickedOff() { }

	// RVA: 0x4D3BBC0 Offset: 0x4D3BBC0 VA: 0x4D3BBC0
	public void OnFriendRemoved(ulong friendAccountId) { }

	// RVA: 0x4D3C150 Offset: 0x4D3C150 VA: 0x4D3C150
	public void RemoveAllInvitationByTeamId(ulong teamId) { }

	// RVA: 0x4D3C5F0 Offset: 0x4D3C5F0 VA: 0x4D3C5F0
	public string GetCurrentSquadTreasureTitleCDN() { }

	// RVA: 0x4D3C77C Offset: 0x4D3C77C VA: 0x4D3C77C
	public string GetCurrentSquadTreasureTeamCDN() { }

	// RVA: 0x4D3C908 Offset: 0x4D3C908 VA: 0x4D3C908
	public string GetCurrentSquadTreasureBGCDN() { }

	// RVA: 0x4D3CA94 Offset: 0x4D3CA94 VA: 0x4D3CA94
	public string GetCurrentSquadTreasureShareCDN() { }

	// RVA: 0x4D3CC00 Offset: 0x4D3CC00 VA: 0x4D3CC00
	public string GetCurrentSquadTreasureBigAwardCDN() { }

	// RVA: 0x4D3CD6C Offset: 0x4D3CD6C VA: 0x4D3CD6C
	public bool IsAllTeamMembersFinishedTopUp() { }

	// RVA: 0x4D3CF94 Offset: 0x4D3CF94 VA: 0x4D3CF94
	public bool AreAllAccountsInMyTeam(List<ulong> accountIds) { }

	// RVA: 0x4D3D388 Offset: 0x4D3D388 VA: 0x4D3D388
	public uint GetSquadTreasurePhotoTemplateId() { }

	// RVA: 0x4D3D3F8 Offset: 0x4D3D3F8 VA: 0x4D3D3F8
	public bool ShouldShowSquadTreasureSticker(uint templateId, List<ulong> participantAccountIds) { }

	// RVA: 0x4D3D52C Offset: 0x4D3D52C VA: 0x4D3D52C
	public string GetLocalizedMonthString(int month) { }

	// RVA: 0x4D3D664 Offset: 0x4D3D664 VA: 0x4D3D664
	public string GetSquadTreasureStickerTime() { }

	// RVA: 0x4D3D8E8 Offset: 0x4D3D8E8 VA: 0x4D3D8E8
	public ulong GetSquadTreasureEndTime() { }

	// RVA: 0x4D3D960 Offset: 0x4D3D960 VA: 0x4D3D960
	public bool IsTeamListBoxRefreshCountDown() { }

	// RVA: 0x4D3DA4C Offset: 0x4D3DA4C VA: 0x4D3DA4C
	public void ResetNewRecommendDataFlag() { }

	// RVA: 0x4D3DAAC Offset: 0x4D3DAAC VA: 0x4D3DAAC
	public string GetTopUpTeamName(TopUpTeam team) { }

	// RVA: 0x4D3DD90 Offset: 0x4D3DD90 VA: 0x4D3DD90
	public bool CheckTopupTeamIsFull(TopUpTeam team) { }

	// RVA: 0x4D3DE78 Offset: 0x4D3DE78 VA: 0x4D3DE78
	public bool CheckMyTopupTeamIsFull() { }

	// RVA: 0x4D3DF1C Offset: 0x4D3DF1C VA: 0x4D3DF1C
	public bool CheckMyTopupTeamIsPrivate() { }

	// RVA: 0x4D3E000 Offset: 0x4D3E000 VA: 0x4D3E000
	public bool IsFriendInTopUpTeam(ulong accountId) { }

	// RVA: 0x4D3E0A8 Offset: 0x4D3E0A8 VA: 0x4D3E0A8
	public string ConvertSecondsToSquadTreasureTimeString(int seconds) { }

	// RVA: 0x4D3E394 Offset: 0x4D3E394 VA: 0x4D3E394
	public bool CheckNeedSpecialVFX() { }

	// RVA: 0x4D3E414 Offset: 0x4D3E414 VA: 0x4D3E414
	private void SetBeKickedOffInfo(ulong endTimestamp) { }

	// RVA: 0x4D3E580 Offset: 0x4D3E580 VA: 0x4D3E580
	public void ClearBeKickedOffInfo() { }

	// RVA: 0x4D3E5DC Offset: 0x4D3E5DC VA: 0x4D3E5DC
	public void RecordBeKickedOffInfo() { }

	// RVA: 0x4D3E724 Offset: 0x4D3E724 VA: 0x4D3E724
	public bool CheckIsInvitationByFriendId(ulong friendAccountId) { }

	// RVA: 0x4D3E908 Offset: 0x4D3E908 VA: 0x4D3E908
	public bool HasSentAddFriendRequest(ulong accountId) { }

	// RVA: 0x4D3E9B0 Offset: 0x4D3E9B0 VA: 0x4D3E9B0
	public void MarkAddFriendRequestSent(ulong accountId) { }

	// RVA: 0x4D3EA94 Offset: 0x4D3EA94 VA: 0x4D3EA94
	public bool RemoveMemberFromTeam(ulong accountId, bool notifyChange = true) { }

	// RVA: 0x4D3EEA0 Offset: 0x4D3EEA0 VA: 0x4D3EEA0
	public ulong GetLastCreatedTeamTimestamp() { }

	// RVA: 0x4D3EF18 Offset: 0x4D3EF18 VA: 0x4D3EF18
	public bool CanFreeCreateTeam() { }

	// RVA: 0x4D3EFAC Offset: 0x4D3EFAC VA: 0x4D3EFAC
	public uint GetTeamCreateCD() { }

	// RVA: 0x4D3F034 Offset: 0x4D3F034 VA: 0x4D3F034
	public bool HasTeamCreateCDFinished() { }

	// RVA: 0x4D3F1D0 Offset: 0x4D3F1D0 VA: 0x4D3F1D0
	public bool IsDataInitialized() { }

	// RVA: 0x4D3ED54 Offset: 0x4D3ED54 VA: 0x4D3ED54
	private bool RemoveMemberFromTeamInternal(ulong accountId) { }

	// RVA: 0x4D3F230 Offset: 0x4D3F230 VA: 0x4D3F230
	private void ProcessTeamRewardProgress() { }

	// RVA: 0x4D3F538 Offset: 0x4D3F538 VA: 0x4D3F538
	private void ProcessAlreadyTopUpTeammate() { }

	// RVA: 0x4D3BCD4 Offset: 0x4D3BCD4 VA: 0x4D3BCD4
	private void ProcessAssistData() { }

	// RVA: 0x4D3F864 Offset: 0x4D3F864 VA: 0x4D3F864
	private void RefreshClaimRedDot() { }

	// RVA: 0x4D3FA3C Offset: 0x4D3FA3C VA: 0x4D3FA3C
	private void UpdateAccountTeamTopUpInfo(uint createdTeamCount, ulong lastCreatedTeamTimestamp) { }

	// RVA: 0x4D3FAC4 Offset: 0x4D3FAC4 VA: 0x4D3FAC4
	public void RequestCreateTopUpTeam(uint teamState = 0, uint seconds = 0) { }

	// RVA: 0x4D3FD94 Offset: 0x4D3FD94 VA: 0x4D3FD94
	public void RequestRecreateTopUpTeam() { }

	// RVA: 0x4D3FDFC Offset: 0x4D3FDFC VA: 0x4D3FDFC
	public void RequestGetAccountTeamTopUpInfo(bool isForce = false) { }

	// RVA: 0x4D400A8 Offset: 0x4D400A8 VA: 0x4D400A8
	private void ProcessCSGetAccountTeamTopUpInfoRes(CSGetAccountTeamTopUpInfoRes accountTeamTopUpInfoRes) { }

	// RVA: 0x4D40390 Offset: 0x4D40390 VA: 0x4D40390
	public void RequestGetTopUpTeamInfo(ulong teamId) { }

	// RVA: 0x4D40584 Offset: 0x4D40584 VA: 0x4D40584
	public void RequestRecommendTopUpTeams(bool isForce = false, bool isNotify = true) { }

	// RVA: 0x4D40950 Offset: 0x4D40950 VA: 0x4D40950
	public string GetTopUpTeamQRCodeToken(ulong teamId) { }

	// RVA: 0x4D40A4C Offset: 0x4D40A4C VA: 0x4D40A4C
	public void RequestTopUpTeamQRCodeToken(ulong teamId) { }

	// RVA: 0x4D40D94 Offset: 0x4D40D94 VA: 0x4D40D94
	public void RequestJoinTopUpTeam(ulong teamId, ulong friendAccountId = 0, ESquadTreasureJoinTopUpTeamType type = 0, string qrCodeToken) { }

	// RVA: 0x4D413E0 Offset: 0x4D413E0 VA: 0x4D413E0
	private void HandleJoinTeamSuccess(TopUpTeam team, ulong friendAccountId) { }

	// RVA: 0x4D419FC Offset: 0x4D419FC VA: 0x4D419FC
	private void UpdateMyTeamData(TopUpTeam team) { }

	// RVA: 0x4D41EC8 Offset: 0x4D41EC8 VA: 0x4D41EC8
	private void HandleJoinTeamError(ulong teamId, string errorMsg) { }

	// RVA: 0x4D420A8 Offset: 0x4D420A8 VA: 0x4D420A8
	private void RemoveFullTeamFromAllLists(ulong teamId) { }

	// RVA: 0x4D422A8 Offset: 0x4D422A8 VA: 0x4D422A8
	private void RemoveTeamFromRecommendList(ulong teamId, ESquadTreasureRecommendType recommendType) { }

	// RVA: 0x4D4240C Offset: 0x4D4240C VA: 0x4D4240C
	private void RemoveTeamFromDictAndInvitations(ulong teamId) { }

	// RVA: 0x4D429B0 Offset: 0x4D429B0 VA: 0x4D429B0
	public void RequestLeaveTopUpTeam(Action onSuccess, Action onFail) { }

	// RVA: 0x4D42BFC Offset: 0x4D42BFC VA: 0x4D42BFC
	public void RequestClaimTopUpTeamAward(List<uint> awardTierIds, Action onSuccess, Action onFail) { }

	// RVA: 0x4D430B8 Offset: 0x4D430B8 VA: 0x4D430B8
	public List<uint> GetAutoClaimAwardIdsBeforeLeave() { }

	// RVA: 0x4D43240 Offset: 0x4D43240 VA: 0x4D43240
	public void RequestLeaveWithAutoClaim() { }

	// RVA: 0x4D434E8 Offset: 0x4D434E8 VA: 0x4D434E8
	public void ProcessSquadTreasureDesc(CSSquadTreasureDescsRes res) { }

	// RVA: 0x4D43B6C Offset: 0x4D43B6C VA: 0x4D43B6C
	public void RequestChangeTopUpTeamSetting(ulong teamId, uint teamState, uint seconds) { }

	// RVA: 0x4D43E60 Offset: 0x4D43E60 VA: 0x4D43E60
	public void RequestSendTopUpTeamInvitations(ulong friendAccountId) { }

	// RVA: 0x4D44098 Offset: 0x4D44098 VA: 0x4D44098
	public void RequestRejectTopUpTeamInvitation(ulong teamId, ulong friendAccountId, ESquadTreasureRejectTopUpTeamInvitationType type) { }

	// RVA: 0x4D442E4 Offset: 0x4D442E4 VA: 0x4D442E4
	public void RequestBatchGetTopUPTeamIDsByAccountIDs(ulong[] accountIDs) { }

	// RVA: 0x4D4454C Offset: 0x4D4454C VA: 0x4D4454C
	public bool CanRequestInTeamAccountIds() { }

	// RVA: 0x4D446E4 Offset: 0x4D446E4 VA: 0x4D446E4
	public void RequestAutoFindTopUpTeam() { }

	// RVA: 0x4D449C8 Offset: 0x4D449C8 VA: 0x4D449C8
	public void RequestGetAccountCompletedTopUpTeams(uint pageIndex, uint pageSize = 0) { }

	// RVA: 0x4D44C40 Offset: 0x4D44C40 VA: 0x4D44C40
	public List<TopUpTeam> GetAllCachedCompletedTopUpTeams() { }

	// RVA: 0x4D44E94 Offset: 0x4D44E94 VA: 0x4D44E94
	public uint GetAllCachedCompletedTopUpTeamsCount() { }

	// RVA: 0x4D45028 Offset: 0x4D45028 VA: 0x4D45028
	public void InitCompletedTeamsHistory() { }

	// RVA: 0x4D450A8 Offset: 0x4D450A8 VA: 0x4D450A8
	public bool HasMoreCompletedTeamsPages() { }

	// RVA: 0x4D45118 Offset: 0x4D45118 VA: 0x4D45118
	public string GetPaddedTeamCode(ulong teamId, bool withPrefix = true) { }

	// RVA: 0x4D45250 Offset: 0x4D45250 VA: 0x4D45250
	public static string EncodeTeamShareCode(TopUpTeam teamInfo, string qrCodeToken) { }

	// RVA: 0x4D453BC Offset: 0x4D453BC VA: 0x4D453BC
	public static bool TryParseTeamShareCode(string shareCode, out ulong teamId, out string qrCodeToken) { }

	// RVA: 0x4D4562C Offset: 0x4D4562C VA: 0x4D4562C
	private void AddTeamToCompletedHistory(TopUpTeam team) { }

	// RVA: 0x4D4584C Offset: 0x4D4584C VA: 0x4D4584C
	private void RemoveDuplicateTeamFromCompletedCache(ulong teamId) { }

	// RVA: 0x4D45AFC Offset: 0x4D45AFC VA: 0x4D45AFC
	public void UpdateTopUpTeamInvitation(TopUpTeamInvitationNtf ntf) { }

	// RVA: 0x4D45E88 Offset: 0x4D45E88 VA: 0x4D45E88
	private TopUpTeamInvitation ProcessTopUpTeamInvitationNtf(TopUpTeamInvitationNtf ntf) { }

	// RVA: 0x4D46330 Offset: 0x4D46330 VA: 0x4D46330
	public void UpdateTopUpTeamProgress(TopUpTeamProgressNtf ntf) { }

	// RVA: 0x4D46D50 Offset: 0x4D46D50 VA: 0x4D46D50
	private void CheckClearBeKickedOffInfo() { }

	// RVA: 0x4D41BEC Offset: 0x4D41BEC VA: 0x4D41BEC
	private void CheckAndUpdateLeaderTransfer() { }

	// RVA: 0x4D46F44 Offset: 0x4D46F44 VA: 0x4D46F44
	public void RecordLastLeader() { }

	// RVA: 0x4D470F4 Offset: 0x4D470F4 VA: 0x4D470F4
	public bool NeedShowLeaderTransferPopup() { }

	// RVA: 0x4D46E6C Offset: 0x4D46E6C VA: 0x4D46E6C
	public void ClearLeaderTransferPopupFlag() { }

	// RVA: 0x4D46680 Offset: 0x4D46680 VA: 0x4D46680
	private TopUpTeam ProcessTopUpTeamProgressNtf(TopUpTeamProgressNtf ntf) { }

	// RVA: 0x4D46B8C Offset: 0x4D46B8C VA: 0x4D46B8C
	private void ProcessProgressData() { }

	// RVA: 0x4D472EC Offset: 0x4D472EC VA: 0x4D472EC
	public void UpdateTopUpTeamLeave(TopUpTeamLeaveNtf ntf) { }

	// RVA: 0x4D47488 Offset: 0x4D47488 VA: 0x4D47488
	public void UpdateMyTopupAmount(uint topupAmount) { }

	// RVA: 0x4D4765C Offset: 0x4D4765C VA: 0x4D4765C
	public void UpdateTopUpTeamUpdate(TopUpTeamUpdateTeamNtf ntf) { }

	// RVA: 0x4D477E0 Offset: 0x4D477E0 VA: 0x4D477E0
	private TopUpTeam ConvertTopUpTeam(TopUpTeam topUpTeam) { }

	// RVA: 0x4D47D1C Offset: 0x4D47D1C VA: 0x4D47D1C
	public void .ctor() { }

	// RVA: 0x4D48110 Offset: 0x4D48110 VA: 0x4D48110
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4D483B8 Offset: 0x4D483B8 VA: 0x4D483B8
	private bool <GetCurrentSquadTreasureTitleCDN>b__130_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4D483E8 Offset: 0x4D483E8 VA: 0x4D483E8
	private bool <GetCurrentSquadTreasureTeamCDN>b__131_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4D48418 Offset: 0x4D48418 VA: 0x4D48418
	private bool <GetCurrentSquadTreasureBGCDN>b__132_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4D48448 Offset: 0x4D48448 VA: 0x4D48448
	private bool <GetCurrentSquadTreasureShareCDN>b__133_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4D48478 Offset: 0x4D48478 VA: 0x4D48478
	private bool <GetCurrentSquadTreasureBigAwardCDN>b__134_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x4D484A8 Offset: 0x4D484A8 VA: 0x4D484A8
	private void <RequestCreateTopUpTeam>b__169_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D48890 Offset: 0x4D48890 VA: 0x4D48890
	private void <RequestGetAccountTeamTopUpInfo>b__171_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D48DF8 Offset: 0x4D48DF8 VA: 0x4D48DF8
	private void <RequestGetTopUpTeamInfo>b__173_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D48F54 Offset: 0x4D48F54 VA: 0x4D48F54
	private void <RequestBatchGetTopUPTeamIDsByAccountIDs>b__195_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4D49258 Offset: 0x4D49258 VA: 0x4D49258
	private void <RequestAutoFindTopUpTeam>b__197_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4D494F8 Offset: 0x4D494F8 VA: 0x4D494F8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27222
{

	// Fields
	public static readonly UIModelSquadTreasure.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__171_1; // 0x8
	public static Comparison<RecommendTopUpTeam> <>9__174_1; // 0x10
	public static Converter<uint, string> <>9__185_0; // 0x18
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__185_2; // 0x20
	public static Comparison<SquadTreasureAwardDesc> <>9__191_0; // 0x28
	public static Comparison<TopUpMember> <>9__216_0; // 0x30
	public static Comparison<TopUpMember> <>9__221_0; // 0x38

	// Methods

	// RVA: 0x4D49500 Offset: 0x4D49500 VA: 0x4D49500
	private static void .cctor() { }

	// RVA: 0x4D49564 Offset: 0x4D49564 VA: 0x4D49564
	public void .ctor() { }

	// RVA: 0x4D4956C Offset: 0x4D4956C VA: 0x4D4956C
	internal int <RequestGetAccountTeamTopUpInfo>b__171_1(TopUpMember a, TopUpMember b) { }

	// RVA: 0x4D49598 Offset: 0x4D49598 VA: 0x4D49598
	internal int <RequestRecommendTopUpTeams>b__174_1(RecommendTopUpTeam a, RecommendTopUpTeam b) { }

	// RVA: 0x4D49630 Offset: 0x4D49630 VA: 0x4D49630
	internal string <RequestClaimTopUpTeamAward>b__185_0(uint x) { }

	// RVA: 0x4D49658 Offset: 0x4D49658 VA: 0x4D49658
	internal CommonRewardItemInfo <RequestClaimTopUpTeamAward>b__185_2(BaseItemInfo item) { }

	// RVA: 0x4D49664 Offset: 0x4D49664 VA: 0x4D49664
	internal int <ProcessSquadTreasureDesc>b__191_0(SquadTreasureAwardDesc a, SquadTreasureAwardDesc b) { }

	// RVA: 0x4D49690 Offset: 0x4D49690 VA: 0x4D49690
	internal int <ProcessTopUpTeamProgressNtf>b__216_0(TopUpMember a, TopUpMember b) { }

	// RVA: 0x4D496BC Offset: 0x4D496BC VA: 0x4D496BC
	internal int <ConvertTopUpTeam>b__221_0(TopUpMember a, TopUpMember b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass174_0 // TypeDefIndex: 27223
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong curTimeStamp; // 0x18
	public bool isNotify; // 0x20

	// Methods

	// RVA: 0x4D496E8 Offset: 0x4D496E8 VA: 0x4D496E8
	public void .ctor() { }

	// RVA: 0x4D496F0 Offset: 0x4D496F0 VA: 0x4D496F0
	internal void <RequestRecommendTopUpTeams>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass176_0 // TypeDefIndex: 27224
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong teamId; // 0x18

	// Methods

	// RVA: 0x4D49CC4 Offset: 0x4D49CC4 VA: 0x4D49CC4
	public void .ctor() { }

	// RVA: 0x4D49CCC Offset: 0x4D49CCC VA: 0x4D49CCC
	internal void <RequestTopUpTeamQRCodeToken>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass177_0 // TypeDefIndex: 27225
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong friendAccountId; // 0x18
	public ulong teamId; // 0x20

	// Methods

	// RVA: 0x4D49E7C Offset: 0x4D49E7C VA: 0x4D49E7C
	public void .ctor() { }

	// RVA: 0x4D49E84 Offset: 0x4D49E84 VA: 0x4D49E84
	internal void <RequestJoinTopUpTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 27226
{

	// Fields
	public TopUpTeam team; // 0x10

	// Methods

	// RVA: 0x4D49FD4 Offset: 0x4D49FD4 VA: 0x4D49FD4
	public void .ctor() { }

	// RVA: 0x4D49FDC Offset: 0x4D49FDC VA: 0x4D49FDC
	internal bool <HandleJoinTeamSuccess>b__0(TopUpMember x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass184_0 // TypeDefIndex: 27227
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public Action onSuccess; // 0x18
	public Action onFail; // 0x20

	// Methods

	// RVA: 0x4D4A014 Offset: 0x4D4A014 VA: 0x4D4A014
	public void .ctor() { }

	// RVA: 0x4D4A01C Offset: 0x4D4A01C VA: 0x4D4A01C
	internal void <RequestLeaveTopUpTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass185_0 // TypeDefIndex: 27228
{

	// Fields
	public List<uint> awardTierIds; // 0x10
	public UIModelSquadTreasure <>4__this; // 0x18
	public Action onSuccess; // 0x20
	public Action onFail; // 0x28

	// Methods

	// RVA: 0x4D4A220 Offset: 0x4D4A220 VA: 0x4D4A220
	public void .ctor() { }

	// RVA: 0x4D4A228 Offset: 0x4D4A228 VA: 0x4D4A228
	internal void <RequestClaimTopUpTeamAward>b__1(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass190_0 // TypeDefIndex: 27229
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public float claimSentTime; // 0x18
	public Action onLeaveSuccessWrapped; // 0x20
	public Action onLeaveFailWrapped; // 0x28
	public Action <>9__5; // 0x30

	// Methods

	// RVA: 0x4D4A65C Offset: 0x4D4A65C VA: 0x4D4A65C
	public void .ctor() { }

	// RVA: 0x4D4A664 Offset: 0x4D4A664 VA: 0x4D4A664
	internal void <RequestLeaveWithAutoClaim>b__0() { }

	// RVA: 0x4D4A680 Offset: 0x4D4A680 VA: 0x4D4A680
	internal void <RequestLeaveWithAutoClaim>b__1() { }

	// RVA: 0x4D4A7C0 Offset: 0x4D4A7C0 VA: 0x4D4A7C0
	internal void <RequestLeaveWithAutoClaim>b__2() { }

	// RVA: 0x4D4A7DC Offset: 0x4D4A7DC VA: 0x4D4A7DC
	internal void <RequestLeaveWithAutoClaim>b__3() { }

	// RVA: 0x4D4A980 Offset: 0x4D4A980 VA: 0x4D4A980
	internal void <RequestLeaveWithAutoClaim>b__5() { }

	// RVA: 0x4D4A9A8 Offset: 0x4D4A9A8 VA: 0x4D4A9A8
	internal void <RequestLeaveWithAutoClaim>b__4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 27230
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong teamId; // 0x18
	public uint teamState; // 0x20
	public ESquadTreasureTeamState originalTeamState; // 0x24
	public uint seconds; // 0x28

	// Methods

	// RVA: 0x4D4AAE8 Offset: 0x4D4AAE8 VA: 0x4D4AAE8
	public void .ctor() { }

	// RVA: 0x4D4AAF0 Offset: 0x4D4AAF0 VA: 0x4D4AAF0
	internal void <RequestChangeTopUpTeamSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass193_0 // TypeDefIndex: 27231
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong friendAccountId; // 0x18

	// Methods

	// RVA: 0x4D4AD2C Offset: 0x4D4AD2C VA: 0x4D4AD2C
	public void .ctor() { }

	// RVA: 0x4D4AD34 Offset: 0x4D4AD34 VA: 0x4D4AD34
	internal void <RequestSendTopUpTeamInvitations>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass194_0 // TypeDefIndex: 27232
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public ulong teamId; // 0x18

	// Methods

	// RVA: 0x4D4AF14 Offset: 0x4D4AF14 VA: 0x4D4AF14
	public void .ctor() { }

	// RVA: 0x4D4AF1C Offset: 0x4D4AF1C VA: 0x4D4AF1C
	internal void <RequestRejectTopUpTeamInvitation>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass198_0 // TypeDefIndex: 27233
{

	// Fields
	public UIModelSquadTreasure <>4__this; // 0x10
	public uint pageIndex; // 0x18

	// Methods

	// RVA: 0x4D4AFD8 Offset: 0x4D4AFD8 VA: 0x4D4AFD8
	public void .ctor() { }

	// RVA: 0x4D4AFE0 Offset: 0x4D4AFE0 VA: 0x4D4AFE0
	internal void <RequestGetAccountCompletedTopUpTeams>b__0(HttpErrorCode errorCode, object res) { }
}
