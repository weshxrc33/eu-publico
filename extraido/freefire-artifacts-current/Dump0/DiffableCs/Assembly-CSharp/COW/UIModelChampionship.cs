// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelChampionship : UIBaseModel, OnlineMatch // TypeDefIndex: 25512
{

	// Fields
	private TeamInfo m_SelfTeamInfo; // 0x20
	private TeamMemberListWithAccountInfo m_SelfTeamMemberInfo; // 0x28
	private ulong m_SelfTeamMatchStatsHistoryRequestTime; // 0x30
	private CSTeamMatchStatsHistoryRes m_SelfTeamMatchStatsHistoryRes; // 0x38
	private Dictionary<ulong, PresenceInfo> m_MemberPresenceCache; // 0x40
	private Dictionary<uint, ChampionshipInfo> m_ChampionshipInfoCache; // 0x48
	private Dictionary<uint, List<ChampionshipScoreRewardDesc>> m_ChampionshipRewardInfoCache; // 0x50
	private List<AccountInfoBasic> m_TeamApplicantList; // 0x58
	private List<AccountInfoBasic> m_TeamInvitationList; // 0x60
	private List<ulong> m_TeamInvitedIdList; // 0x68
	private CSChampionshipBasicInfoRes m_ChampionshipBasicInfoRes; // 0x70
	private ulong m_SelfTeamID; // 0x78
	private const string m_PrefTeamInfoEditCD = "CSTeamInfoEditCD";
	private ulong m_TeamInfoEditCoolDownTime; // 0x80
	private Dictionary<uint, uint> m_CurrentChampionshipID; // 0x88
	private Dictionary<uint, uint> m_TicketCntDict; // 0x90
	private Dictionary<uint, uint> m_GamesPlayedDict; // 0x98
	private List<int> m_requestQueue; // 0xA0
	public const uint PropID_CreateTeam = 2;
	public const uint PropID_TeamInfoUpdate = 4;
	public const uint PropID_TeamMembersUpdate = 8;
	public const uint PropID_QuitTeam = 16;
	public const uint PropID_TeamApplicantsUpdate = 32;
	public const uint PropID_DismissTeam = 64;
	public const uint PropID_DismissTeamNotify = 128;
	public const uint PropID_RemoveNotify = 256;
	public const uint PropID_Invite = 512;
	public const uint PropID_TeamInvitationUpdate = 1024;
	public const uint PropID_ApproveTeamInvitation = 2048;
	public const uint PropID_JoinTeam = 4096;
	public const uint PropID_EditContact = 8192;
	public const uint PropID_MemberPresenceUpdate = 16384;
	public const uint PropID_ConfirmAddNotify = 32768;
	public const uint PropID_ChampionshipInfoUpdate = 65536;
	public const uint PropID_ChampionshipConfigInfoUpdate = 131072;
	public const uint PropID_ModifyTeamInfo = 262144;
	public const uint PropID_ChampionshipGameStatsUpdate = 524288;
	public const uint PropID_AccountListSeasonStats = 1048576;
	public const uint PropID_TeamMatchStatsHistoryNotify = 2097152;
	public const uint PropID_TeamIDChange = 4194304;
	public const uint PropID_GetInvitedIdListUpdate = 8388608;
	public const uint PARTICIPATIONFLAG = 100000000;
	public const string NEWSEASONANIM = "CSNewSeasonAnim,Type{0},Season{1}";
	public const string TEAMCLICKLOG = "TeamClickLog,Type{0},Season{1}";
	public const string ENTRANCECLICKLOG = "EntranceClickLog,Type{0},Season{1}";
	public const string NEWSEASONANOTICE = "CSNewSeasonNotice,Type{0},Season{1}";
	public Dictionary<uint, bool> m_ChampionshipMatchEnd; // 0xA8
	private UIModelChampionship.ChampionshipEntranceState m_HighestPriorityState; // 0xB0
	private uint m_HighestPriorityType; // 0xB4
	private bool m_EntranceStateChecked; // 0xB8
	public bool championshipInfoReady; // 0xB9
	public bool teamInfoReady; // 0xBA
	public bool mapInfoReady; // 0xBB
	[CompilerGenerated]
	private bool <TeamMemberInitialized>k__BackingField; // 0xBC
	private readonly Dictionary<int, UIModelChampionship.StateViewInfo> m_StateViewInfoDict; // 0xC0
	private bool m_IsInBlackList; // 0xC8
	private const uint NameOverwriteType_TrialMatchName = 1;
	private const uint NameOverwriteType_ModeName = 2;
	private const uint NameOverwriteType_SeasonName = 3;
	private const uint NameOverwriteType_TimeContent = 4;

	// Properties
	public bool TeamMemberInitialized { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x46ED548 Offset: 0x46ED548 VA: 0x46ED548
	public bool get_TeamMemberInitialized() { }

	[CompilerGenerated]
	// RVA: 0x46ED550 Offset: 0x46ED550 VA: 0x46ED550
	public void set_TeamMemberInitialized(bool value) { }

	// RVA: 0x46ED558 Offset: 0x46ED558 VA: 0x46ED558 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46ED5B8 Offset: 0x46ED5B8 VA: 0x46ED5B8 Slot: 4
	public override void Init() { }

	// RVA: 0x46ED624 Offset: 0x46ED624 VA: 0x46ED624 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46ED718 Offset: 0x46ED718 VA: 0x46ED718 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x46ED9B4 Offset: 0x46ED9B4 VA: 0x46ED9B4
	public bool SelfHasTeam() { }

	// RVA: 0x46EDAAC Offset: 0x46EDAAC VA: 0x46EDAAC
	public TeamInfo SelfTeamInfo() { }

	// RVA: 0x46EDA54 Offset: 0x46EDA54 VA: 0x46EDA54
	public ulong SelfTeamID() { }

	// RVA: 0x46EDB04 Offset: 0x46EDB04 VA: 0x46EDB04
	public bool SelfIsCaptain() { }

	[IDTag(1)]
	// RVA: 0x46EDC38 Offset: 0x46EDC38 VA: 0x46EDC38
	public uint PlayerNumberLimit(uint cptype) { }

	[IDTag(1)]
	// RVA: 0x46EDE4C Offset: 0x46EDE4C VA: 0x46EDE4C
	public uint PlayerNumberLowerLimit(uint cptype) { }

	[IDTag(0)]
	// RVA: 0x46EDDC4 Offset: 0x46EDDC4 VA: 0x46EDDC4
	private uint PlayerNumberLimit(uint cptype, uint cpid) { }

	[IDTag(0)]
	// RVA: 0x46EDF1C Offset: 0x46EDF1C VA: 0x46EDF1C
	private uint PlayerNumberLowerLimit(uint cptype, uint cpid) { }

	[IDTag(1)]
	// RVA: 0x46EE110 Offset: 0x46EE110 VA: 0x46EE110
	public ChampionshipTeamDesc TeamSetting(uint cptype) { }

	[IDTag(0)]
	// RVA: 0x46EDFA4 Offset: 0x46EDFA4 VA: 0x46EDFA4
	public ChampionshipTeamDesc TeamSetting(uint cptype, uint cpid) { }

	// RVA: 0x46EE2F4 Offset: 0x46EE2F4 VA: 0x46EE2F4
	public uint GetLevelLowerLimit() { }

	// RVA: 0x46EE36C Offset: 0x46EE36C VA: 0x46EE36C
	public uint GetLevelUpperLimit() { }

	// RVA: 0x46EE3E4 Offset: 0x46EE3E4 VA: 0x46EE3E4
	public uint GetLadderScoreLowerLimit() { }

	// RVA: 0x46EE454 Offset: 0x46EE454 VA: 0x46EE454
	public uint GetLadderScoreUpperLimit() { }

	// RVA: 0x46EE4CC Offset: 0x46EE4CC VA: 0x46EE4CC
	public List<TeamMemberWithAccountInfo> SelfTeamMembers(bool includeSelf = true) { }

	// RVA: 0x46EE664 Offset: 0x46EE664 VA: 0x46EE664
	public bool IsFriendInTeam(FriendAccountInfo friendInfo) { }

	// RVA: 0x46EE89C Offset: 0x46EE89C VA: 0x46EE89C
	public EPresence.AccountPresence TeamMemberPresence(ulong id) { }

	// RVA: 0x46EE964 Offset: 0x46EE964 VA: 0x46EE964
	public EPresence.SocialPresence TeamMemberSocialPresence(ulong id) { }

	// RVA: 0x46EEA2C Offset: 0x46EEA2C VA: 0x46EEA2C
	public ulong TeamMemberGroupID(ulong id) { }

	// RVA: 0x46EEB14 Offset: 0x46EEB14 VA: 0x46EEB14
	public string TeamMemberPresenceString(ulong id) { }

	// RVA: 0x46EEE3C Offset: 0x46EEE3C VA: 0x46EEE3C
	public List<AccountInfoBasic> TeamApplicants() { }

	// RVA: 0x46EEE94 Offset: 0x46EEE94 VA: 0x46EEE94
	public List<AccountInfoBasic> TeamInvitations() { }

	// RVA: 0x46EEEEC Offset: 0x46EEEEC VA: 0x46EEEEC
	public uint GetTeamRank(uint cpType, ulong teamID, out string formatRank) { }

	// RVA: 0x46EF2D0 Offset: 0x46EF2D0 VA: 0x46EF2D0
	public bool CheckJoinCreateTimeSatisfy(out string error) { }

	// RVA: 0x46EF400 Offset: 0x46EF400 VA: 0x46EF400
	public bool CheckLevelSatisfy() { }

	// RVA: 0x46EF5BC Offset: 0x46EF5BC VA: 0x46EF5BC
	public bool CheckLadderScoreSatisfy() { }

	// RVA: 0x46EF778 Offset: 0x46EF778 VA: 0x46EF778
	public ChampionshipInfo GetChampionshipInfoByType(uint type) { }

	// RVA: 0x46EF834 Offset: 0x46EF834 VA: 0x46EF834
	public ChampionshipOpenInfoDesc GetChampionshipOpenInfo(uint type, uint championshipID) { }

	// RVA: 0x46EF970 Offset: 0x46EF970 VA: 0x46EF970
	public uint[] GetChampionshipMaps(uint type) { }

	// RVA: 0x46EFAD4 Offset: 0x46EFAD4 VA: 0x46EFAD4
	public bool IsInBlackList() { }

	// RVA: 0x46EFB2C Offset: 0x46EFB2C VA: 0x46EFB2C
	public void SetIsInBlackList(bool isInBlackList) { }

	// RVA: 0x46EFB8C Offset: 0x46EFB8C VA: 0x46EFB8C
	public uint GetCurMembersNum() { }

	// RVA: 0x46EFC24 Offset: 0x46EFC24 VA: 0x46EFC24
	public uint GetTeamScale(uint cpType) { }

	// RVA: 0x46EFC88 Offset: 0x46EFC88 VA: 0x46EFC88
	public EChampionship.TeamScaleType GetTeamScaleType(uint cpType) { }

	// RVA: 0x46EE18C Offset: 0x46EE18C VA: 0x46EE18C
	public ChampionshipSettingDesc GetChampionshipSetting(uint type, uint championshipID = 0) { }

	// RVA: 0x46EFCFC Offset: 0x46EFCFC VA: 0x46EFCFC
	public ChampionshipScoreBaseDesc GetChampionshipScoreBaseInfoByType(uint type) { }

	// RVA: 0x46EDD08 Offset: 0x46EDD08 VA: 0x46EDD08
	public uint GetCurrentChampionshipIDByType(uint type) { }

	// RVA: 0x46EFE30 Offset: 0x46EFE30 VA: 0x46EFE30
	public float GetChampionshipExtraBonusByType(uint type, uint bonusType) { }

	// RVA: 0x46EFEE4 Offset: 0x46EFEE4 VA: 0x46EFEE4
	public List<AwardDesc> GetChampionshipRewardListByPos(uint championshipType, uint championshipId, int pos) { }

	// RVA: 0x46F02DC Offset: 0x46F02DC VA: 0x46F02DC
	public int GetChampionshipRewardIndexByPos(uint championshipType, uint championshipId, int pos) { }

	// RVA: 0x46F0494 Offset: 0x46F0494 VA: 0x46F0494
	public ChampionshipScoreRewardDesc GetLowestChampionshipRewardDesc(uint championshipType, uint championshipId) { }

	// RVA: 0x46F0624 Offset: 0x46F0624 VA: 0x46F0624
	public ChampionshipScoreRewardDesc GetFirstChampionshipRewardDesc(uint championshipType, uint championshipId) { }

	// RVA: 0x46F00E0 Offset: 0x46F00E0 VA: 0x46F00E0
	public List<ChampionshipScoreRewardDesc> GetChampionshipAllRewardDesc(uint championshipType, uint championshipId) { }

	// RVA: 0x46F07B4 Offset: 0x46F07B4 VA: 0x46F07B4
	private uint GenerateAwardsListKey(uint championshipType, uint championshipID) { }

	// RVA: 0x46F082C Offset: 0x46F082C VA: 0x46F082C
	public string GetRankPosRange(uint championshipType, uint championshipId, int pos) { }

	// RVA: 0x46F0CD8 Offset: 0x46F0CD8 VA: 0x46F0CD8
	public UIModelChampionship.StateViewInfo GetStateViewInfo(UIModelChampionship.ChampionshipOpenState curState) { }

	// RVA: 0x46F022C Offset: 0x46F022C VA: 0x46F022C
	public uint FixRankPos(uint championshipType, uint championshipID, int rank) { }

	// RVA: 0x46F0DD0 Offset: 0x46F0DD0 VA: 0x46F0DD0
	public void UpdateTeamInfoEditCD() { }

	// RVA: 0x46F0EFC Offset: 0x46F0EFC VA: 0x46F0EFC
	public ulong TeamInfoEditCD() { }

	// RVA: 0x46F0F54 Offset: 0x46F0F54 VA: 0x46F0F54
	public bool ChampionshipIsOpen(uint type, uint championshipID) { }

	// RVA: 0x46F10FC Offset: 0x46F10FC VA: 0x46F10FC
	public bool ChampionshipIsSeniorTeamOnly(uint type, uint championshipID) { }

	// RVA: 0x46F11A0 Offset: 0x46F11A0 VA: 0x46F11A0
	public void SoloConfirm(bool isBlock = false) { }

	// RVA: 0x46F1698 Offset: 0x46F1698 VA: 0x46F1698
	public void ProcessChampionshipInfo(CSChampionshipBasicInfoRes championshipInfoRes) { }

	// RVA: 0x46F1DE4 Offset: 0x46F1DE4 VA: 0x46F1DE4
	private void PreDownload() { }

	// RVA: 0x46F1C2C Offset: 0x46F1C2C VA: 0x46F1C2C
	private void InitCurrentChampionshipID(List<ChampionshipOpenInfoDesc> openInfoList) { }

	// RVA: 0x46F17DC Offset: 0x46F17DC VA: 0x46F17DC
	private void ProcessChampionshipRewardInfo(List<ChampionshipScoreRewardDesc> rewardsDescList) { }

	// RVA: 0x46F1320 Offset: 0x46F1320 VA: 0x46F1320
	public void RequestCreateTeam(string name, string contactInfo, string countryOrArea, uint clanAvatar, uint clanBanner, EChampionship.TeamScaleType scaleType, uint http_option = 0) { }

	// RVA: 0x46F2260 Offset: 0x46F2260 VA: 0x46F2260
	public void RequestJoinTeam(ulong friendID, ulong teamID) { }

	// RVA: 0x46F255C Offset: 0x46F255C VA: 0x46F255C
	public void RequestModifyTeamInfo(string teamName, string countryOrArea, uint clanAvatar, uint clanBanner) { }

	// RVA: 0x46F2888 Offset: 0x46F2888 VA: 0x46F2888
	public void RequestEditTeamContactInfo(string contact) { }

	// RVA: 0x46F2AB8 Offset: 0x46F2AB8 VA: 0x46F2AB8
	public void RequestTeamInfoByTeamID(ulong teamID, bool requestTeamApplication = false) { }

	// RVA: 0x46F2DC4 Offset: 0x46F2DC4 VA: 0x46F2DC4
	public void RequestSelfTeamMembers() { }

	// RVA: 0x46F2E78 Offset: 0x46F2E78 VA: 0x46F2E78
	public void RequestTeamMembers(ulong teamID, bool requestTeamMemberPresence = false, bool forcePresence = false) { }

	// RVA: 0x46F30D8 Offset: 0x46F30D8 VA: 0x46F30D8
	public void RequestTeamMatchStatsHistory(ulong teamID) { }

	// RVA: 0x46F3684 Offset: 0x46F3684 VA: 0x46F3684
	public void RequestQuitTeam(bool toNewTeam = false, bool requestApproveJoinTeamInvitation = false, ulong inviter = 0, ulong inviterTeam = 0) { }

	// RVA: 0x46F3A70 Offset: 0x46F3A70 VA: 0x46F3A70
	public void RequestDismissTeam(bool toNewTeam = false, bool requestApproveJoinTeamInvitation = false, ulong inviter = 0, ulong inviterTeam = 0) { }

	// RVA: 0x46F3E20 Offset: 0x46F3E20 VA: 0x46F3E20
	public void RequestTeamApplicantList() { }

	// RVA: 0x46F4090 Offset: 0x46F4090 VA: 0x46F4090
	public void RequestInvitationList() { }

	// RVA: 0x46F4274 Offset: 0x46F4274 VA: 0x46F4274
	public void RequestInvitedIdList() { }

	// RVA: 0x46F44D8 Offset: 0x46F44D8 VA: 0x46F44D8
	public bool IsInvitedAccount(FriendAccountInfo accountInfo) { }

	// RVA: 0x46F457C Offset: 0x46F457C VA: 0x46F457C
	public void RequestApproveApplication(AccountInfoBasic basicInfo) { }

	// RVA: 0x46F4944 Offset: 0x46F4944 VA: 0x46F4944
	public void RequestDeclineApplication(ulong[] applicantIDs) { }

	// RVA: 0x46F4C94 Offset: 0x46F4C94 VA: 0x46F4C94
	public void RequestInvite(ulong inviteeID) { }

	// RVA: 0x46F4F14 Offset: 0x46F4F14 VA: 0x46F4F14
	public void RequestApproveJoinTeamInvitation(ulong inviter, ulong inviterTeam) { }

	// RVA: 0x46F5278 Offset: 0x46F5278 VA: 0x46F5278
	public void RequestDeclineJoinTeamInvitation(ulong[] inviterIDs) { }

	// RVA: 0x46F5590 Offset: 0x46F5590 VA: 0x46F5590
	public void RequestTeamMemberPresence(bool force = false) { }

	// RVA: 0x46F57C4 Offset: 0x46F57C4 VA: 0x46F57C4
	public void RequestRemoveTeamMember(ulong removeeID) { }

	// RVA: 0x46F5B50 Offset: 0x46F5B50 VA: 0x46F5B50
	public void RequestGetTeamChampionshipInfo(uint championshipID, uint championshipType) { }

	// RVA: 0x46F5D88 Offset: 0x46F5D88 VA: 0x46F5D88
	public void RequestInitTeamChampionshipInfo(uint championshipType, uint httpOption = 0, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x46F5FD0 Offset: 0x46F5FD0 VA: 0x46F5FD0
	public void RequestChampionshipConfig(uint championshipID, uint championshipType = 1, uint httpOption = 0) { }

	// RVA: 0x46F6290 Offset: 0x46F6290 VA: 0x46F6290
	public void RequestChampionshipStatsInfo(ulong teamID, uint championshipType, uint championshipID, bool needTeamMembersInfo = false) { }

	// RVA: 0x46F6498 Offset: 0x46F6498 VA: 0x46F6498
	public void OnJoinApplicantNotify() { }

	// RVA: 0x46F64F0 Offset: 0x46F64F0 VA: 0x46F64F0
	public void OnConfrimAddNotify(ConfirmAddChampionshipTeamReq ntf) { }

	// RVA: 0x46F6914 Offset: 0x46F6914 VA: 0x46F6914
	public void OnDismissNotify(ulong teamID) { }

	// RVA: 0x46F6A28 Offset: 0x46F6A28 VA: 0x46F6A28
	public void OnRemoveNotify(ulong teamID, ulong removeeID) { }

	// RVA: 0x46F6CA0 Offset: 0x46F6CA0 VA: 0x46F6CA0
	public void OnInviteNotify() { }

	// RVA: 0x46F6CF8 Offset: 0x46F6CF8 VA: 0x46F6CF8
	public void OnApproveInviteNotify() { }

	// RVA: 0x46F6DA4 Offset: 0x46F6DA4 VA: 0x46F6DA4
	public void OnTeamMemeberPresenceNotify(PresenceListRes presenceData) { }

	// RVA: 0x46F65C0 Offset: 0x46F65C0 VA: 0x46F65C0
	private void UpdateTeamID(ulong teamID) { }

	// RVA: 0x46F6810 Offset: 0x46F6810 VA: 0x46F6810
	public void UpdateTicketsNum() { }

	// RVA: 0x46F730C Offset: 0x46F730C VA: 0x46F730C
	public void SortTeamMember(List<TeamMemberWithAccountInfo> members, bool sortPresence, TeamInfo teamInfo) { }

	// RVA: 0x46F7470 Offset: 0x46F7470 VA: 0x46F7470
	public ChampionshipNameOverwriteDesc GetChampionshipNameoverwriteDesc(uint championshipType, uint championshipID = 0, uint nameType = 0) { }

	// RVA: 0x46F767C Offset: 0x46F767C VA: 0x46F767C
	public string GetSeasonStartEndTimeString(ChampionshipOpenInfoDesc championshipOpenInfo, bool showYear = true) { }

	// RVA: 0x46F796C Offset: 0x46F796C VA: 0x46F796C
	public uint GetChampionshipID(ChampionshipOpenInfoDesc championshipOpenInfo) { }

	// RVA: 0x46F79E0 Offset: 0x46F79E0 VA: 0x46F79E0
	public int GetRankPos(uint championshipType) { }

	// RVA: 0x46EF220 Offset: 0x46EF220 VA: 0x46EF220
	public int GetPropIDByChampionshipType(uint championshipType) { }

	// RVA: 0x46F7B40 Offset: 0x46F7B40 VA: 0x46F7B40
	public uint GetTotalScore(ChampionshipInfo championshipInfo) { }

	// RVA: 0x46F7138 Offset: 0x46F7138 VA: 0x46F7138
	public uint GetMatchTotalNum(ChampionshipSettingDesc championshipSettingInfo) { }

	// RVA: 0x46F7BC4 Offset: 0x46F7BC4 VA: 0x46F7BC4
	public string GetChampionshipTrialMatchName(uint championshipType, uint championshipID = 0, string originNameKey = "") { }

	// RVA: 0x46F7EB0 Offset: 0x46F7EB0 VA: 0x46F7EB0
	public string GetChampionshipModeName(uint championshipType, uint championshipID) { }

	// RVA: 0x46F8140 Offset: 0x46F8140 VA: 0x46F8140
	public string GetChampionshipSeasonNameWithIDOverwrite(uint championshipType, uint championshipID) { }

	// RVA: 0x46F71AC Offset: 0x46F71AC VA: 0x46F71AC
	private void SetTicketsNum(uint type, uint ticketInfoCnt) { }

	// RVA: 0x46F8508 Offset: 0x46F8508 VA: 0x46F8508
	private void SetPlayedTimes(uint type, uint playedNum) { }

	// RVA: 0x46F8668 Offset: 0x46F8668 VA: 0x46F8668
	public uint GetTicketsNum(uint type) { }

	// RVA: 0x46F8724 Offset: 0x46F8724 VA: 0x46F8724
	public uint GetPlayedTimes(uint type) { }

	// RVA: 0x46F87E0 Offset: 0x46F87E0 VA: 0x46F87E0
	public void AddPlayedTimes(uint type, uint num = 1) { }

	// RVA: 0x46F88D8 Offset: 0x46F88D8 VA: 0x46F88D8
	public void DeductTicket(uint type, uint cnt = 1) { }

	// RVA: 0x46F89D0 Offset: 0x46F89D0 VA: 0x46F89D0
	public bool HasUnTeamMemberPlayerInGroup(List<GroupMemberInfo> members) { }

	// RVA: 0x46F8C50 Offset: 0x46F8C50 VA: 0x46F8C50
	public List<uint> GetOpenChampionshipTypeList() { }

	// RVA: 0x46F8D74 Offset: 0x46F8D74 VA: 0x46F8D74
	public UIModelChampionship.ChampionshipOpenState GetChampionshipOpenState(ChampionshipOpenInfoDesc championshipOpenInfo) { }

	// RVA: 0x46F9380 Offset: 0x46F9380 VA: 0x46F9380
	public ulong GetMapCloseTime(uint championshipType) { }

	// RVA: 0x46F94DC Offset: 0x46F94DC VA: 0x46F94DC
	public ulong GetNextOpenTime(ChampionshipOpenInfoDesc championshipOpenInfo, UIModelChampionship.ChampionshipOpenState championshipState) { }

	// RVA: 0x46F905C Offset: 0x46F905C VA: 0x46F905C
	private void SetTipsIfDifferentOpenDay(MapOpeningInfo mapInfo) { }

	// RVA: 0x46F7AD8 Offset: 0x46F7AD8 VA: 0x46F7AD8
	public bool IsFFCCUP(uint cptype) { }

	// RVA: 0x46F3474 Offset: 0x46F3474 VA: 0x46F3474
	public uint GetCurrentOpenChampionshipType() { }

	// RVA: 0x46F967C Offset: 0x46F967C VA: 0x46F967C
	public uint GetLastChampionshipType() { }

	// RVA: 0x46F9864 Offset: 0x46F9864 VA: 0x46F9864
	public uint GetLastThirdPartyChampionshipType() { }

	// RVA: 0x46F9AA0 Offset: 0x46F9AA0 VA: 0x46F9AA0
	public uint GetLastFFCCupChampionshipType() { }

	// RVA: 0x46F9CDC Offset: 0x46F9CDC VA: 0x46F9CDC Slot: 16
	public bool AllProtocalReady() { }

	// RVA: 0x46F9D64 Offset: 0x46F9D64 VA: 0x46F9D64 Slot: 18
	public bool CanShowEntranceCountDown() { }

	// RVA: 0x46F9F9C Offset: 0x46F9F9C VA: 0x46F9F9C Slot: 22
	public DateTime MatchStartTime() { }

	// RVA: 0x46FA0FC Offset: 0x46FA0FC VA: 0x46FA0FC Slot: 19
	public ulong GetCountDownTime() { }

	// RVA: 0x46FA1B0 Offset: 0x46FA1B0 VA: 0x46FA1B0 Slot: 23
	public int LobbyEntrancePriority() { }

	// RVA: 0x46FA210 Offset: 0x46FA210 VA: 0x46FA210
	public bool IsLeaderBoardOpen(uint cpType, uint cpID) { }

	// RVA: 0x46FA3AC Offset: 0x46FA3AC VA: 0x46FA3AC
	private bool IsLeaderBoardOpenPublic(uint cpType, uint cpID) { }

	// RVA: 0x46FA30C Offset: 0x46FA30C VA: 0x46FA30C
	public bool HasPlayedOneGame() { }

	// RVA: 0x46FA4B8 Offset: 0x46FA4B8 VA: 0x46FA4B8
	public bool IsReplayEnabled() { }

	// RVA: 0x46FA59C Offset: 0x46FA59C VA: 0x46FA59C
	public bool IsDisableWeaponSkin() { }

	// RVA: 0x46FA628 Offset: 0x46FA628 VA: 0x46FA628 Slot: 17
	public bool SetEntranceBtnState() { }

	// RVA: 0x46F9F2C Offset: 0x46F9F2C VA: 0x46F9F2C Slot: 14
	public OnlineMatchEntranceState GetEntranceBtnState() { }

	// RVA: 0x46FA790 Offset: 0x46FA790 VA: 0x46FA790 Slot: 15
	public void SetEntranceWarmUpState() { }

	// RVA: 0x46F9EC4 Offset: 0x46F9EC4 VA: 0x46F9EC4
	public uint GetHightestPriorityMatchType() { }

	// RVA: 0x46FAAE4 Offset: 0x46FAAE4 VA: 0x46FAAE4 Slot: 20
	public void SetLobbyEntranceWarmUpPlayerPrefs() { }

	// RVA: 0x46FADD8 Offset: 0x46FADD8 VA: 0x46FADD8 Slot: 21
	public void SetLobbyEntranceMatchOpenPlayerPrefs() { }

	// RVA: 0x46FAFB8 Offset: 0x46FAFB8 VA: 0x46FAFB8
	public void SetTeamInfoFlag() { }

	// RVA: 0x46F20CC Offset: 0x46F20CC VA: 0x46F20CC
	public void SetChampionshipInfoFlag() { }

	// RVA: 0x46FB0D4 Offset: 0x46FB0D4 VA: 0x46FB0D4
	public void SetMapInfoFlag() { }

	// RVA: 0x46F0C58 Offset: 0x46F0C58 VA: 0x46F0C58
	public uint GetRewardPercent(uint bound) { }

	// RVA: 0x46FB1E8 Offset: 0x46FB1E8 VA: 0x46FB1E8 Slot: 24
	public List<AdvertDesc> GetEntranceCdnDesc() { }

	// RVA: 0x46FB2D8 Offset: 0x46FB2D8 VA: 0x46FB2D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x46FBA14 Offset: 0x46FBA14 VA: 0x46FBA14
	private void <RequestCreateTeam>b__132_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FBBD4 Offset: 0x46FBBD4 VA: 0x46FBBD4
	private void <RequestModifyTeamInfo>b__134_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FBCE4 Offset: 0x46FBCE4 VA: 0x46FBCE4
	private void <RequestEditTeamContactInfo>b__135_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FBDFC Offset: 0x46FBDFC VA: 0x46FBDFC
	private void <RequestTeamApplicantList>b__142_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FC0DC Offset: 0x46FC0DC VA: 0x46FC0DC
	private void <RequestInvitationList>b__143_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FC354 Offset: 0x46FC354 VA: 0x46FC354
	private void <RequestInvitedIdList>b__144_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FC6E8 Offset: 0x46FC6E8 VA: 0x46FC6E8
	private void <RequestInitTeamChampionshipInfo>b__154_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x46FC860 Offset: 0x46FC860 VA: 0x46FC860
	private void <RequestChampionshipStatsInfo>b__156_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x46FC9BC Offset: 0x46FC9BC VA: 0x46FC9BC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x46FC9C4 Offset: 0x46FC9C4 VA: 0x46FC9C4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46FC9CC Offset: 0x46FC9CC VA: 0x46FC9CC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MemberType // TypeDefIndex: 25467
{

	// Fields
	public int value__; // 0x0
	public const UIModelChampionship.MemberType Normal = 1;
	public const UIModelChampionship.MemberType Captain = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChampionshipCDNBgType // TypeDefIndex: 25468
{

	// Fields
	public int value__; // 0x0
	public const UIModelChampionship.ChampionshipCDNBgType Main = 1;
	public const UIModelChampionship.ChampionshipCDNBgType WarmUp = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgs // TypeDefIndex: 25469
{

	// Fields
	public bool success; // 0x10

	// Methods

	// RVA: 0x473B818 Offset: 0x473B818 VA: 0x473B818
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsRemove : UIModelChampionship.NotifyArgs // TypeDefIndex: 25470
{

	// Fields
	public bool removeSelf; // 0x11

	// Methods

	// RVA: 0x473B820 Offset: 0x473B820 VA: 0x473B820
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsJoin : UIModelChampionship.NotifyArgs // TypeDefIndex: 25471
{

	// Fields
	public ulong friendID; // 0x18
	public bool teamIsFull; // 0x20

	// Methods

	// RVA: 0x473B828 Offset: 0x473B828 VA: 0x473B828
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsInvite : UIModelChampionship.NotifyArgs // TypeDefIndex: 25472
{

	// Fields
	public ulong invitee; // 0x18
	public bool sameRequest; // 0x20

	// Methods

	// RVA: 0x473B830 Offset: 0x473B830 VA: 0x473B830
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsQuit : UIModelChampionship.NotifyArgs // TypeDefIndex: 25473
{

	// Fields
	public bool toNewTeam; // 0x11

	// Methods

	// RVA: 0x473B838 Offset: 0x473B838 VA: 0x473B838
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsDismiss : UIModelChampionship.NotifyArgs // TypeDefIndex: 25474
{

	// Fields
	public bool toNewTeam; // 0x11

	// Methods

	// RVA: 0x473B840 Offset: 0x473B840 VA: 0x473B840
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsStats : UIModelChampionship.NotifyArgs // TypeDefIndex: 25475
{

	// Fields
	public CSTeamChampionshipSeasonStatsRes stats; // 0x18

	// Methods

	// RVA: 0x473B848 Offset: 0x473B848 VA: 0x473B848
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsTeamMatchStatsHistory : UIModelChampionship.NotifyArgs // TypeDefIndex: 25476
{

	// Fields
	public CSTeamMatchStatsHistoryRes matchStatsHistory; // 0x18

	// Methods

	// RVA: 0x473B850 Offset: 0x473B850 VA: 0x473B850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsTeamInfo : UIModelChampionship.NotifyArgs // TypeDefIndex: 25477
{

	// Fields
	public TeamInfo teamInfo; // 0x18

	// Methods

	// RVA: 0x473B858 Offset: 0x473B858 VA: 0x473B858
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgsTeamMemberInfo : UIModelChampionship.NotifyArgs // TypeDefIndex: 25478
{

	// Fields
	public TeamMemberListWithAccountInfo teamMemberInfo; // 0x18
	public bool requestedPresence; // 0x20

	// Methods

	// RVA: 0x473B860 Offset: 0x473B860 VA: 0x473B860
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StateViewInfo // TypeDefIndex: 25479
{

	// Fields
	public string stateText; // 0x10
	public string stateDescText; // 0x18

	// Methods

	// RVA: 0x473B868 Offset: 0x473B868 VA: 0x473B868
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChampionshipEntranceState // TypeDefIndex: 25480
{

	// Fields
	public int value__; // 0x0
	public const UIModelChampionship.ChampionshipEntranceState Closed = 0;
	public const UIModelChampionship.ChampionshipEntranceState Paused = 1;
	public const UIModelChampionship.ChampionshipEntranceState WarmUp = 2;
	public const UIModelChampionship.ChampionshipEntranceState Opened = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChampionshipOpenState // TypeDefIndex: 25481
{

	// Fields
	public int value__; // 0x0
	public const UIModelChampionship.ChampionshipOpenState UnOpen = 0;
	public const UIModelChampionship.ChampionshipOpenState EntranceOpen = 1;
	public const UIModelChampionship.ChampionshipOpenState SeasonOpen = 2;
	public const UIModelChampionship.ChampionshipOpenState TodayOpen = 3;
	public const UIModelChampionship.ChampionshipOpenState TodayUnOpen = 4;
	public const UIModelChampionship.ChampionshipOpenState Result = 5;
	public const UIModelChampionship.ChampionshipOpenState TrialClose = 6;
	public const UIModelChampionship.ChampionshipOpenState SeasonClose = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25482
{

	// Fields
	public static readonly UIModelChampionship.<>c <>9; // 0x0
	public static Predicate<ChampionshipScoreRewardDesc> <>9__116_0; // 0x8
	public static Predicate<ChampionshipScoreRewardDesc> <>9__117_0; // 0x10
	public static Converter<TeamMemberWithAccountInfo, ulong> <>9__151_0; // 0x18

	// Methods

	// RVA: 0x473B870 Offset: 0x473B870 VA: 0x473B870
	private static void .cctor() { }

	// RVA: 0x473B8D4 Offset: 0x473B8D4 VA: 0x473B8D4
	public void .ctor() { }

	// RVA: 0x473B8DC Offset: 0x473B8DC VA: 0x473B8DC
	internal bool <GetLowestChampionshipRewardDesc>b__116_0(ChampionshipScoreRewardDesc r) { }

	// RVA: 0x473B904 Offset: 0x473B904 VA: 0x473B904
	internal bool <GetFirstChampionshipRewardDesc>b__117_0(ChampionshipScoreRewardDesc r) { }

	// RVA: 0x473B924 Offset: 0x473B924 VA: 0x473B924
	internal ulong <RequestTeamMemberPresence>b__151_0(TeamMemberWithAccountInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 25483
{

	// Fields
	public uint type; // 0x10
	public uint championshipID; // 0x14

	// Methods

	// RVA: 0x473B948 Offset: 0x473B948 VA: 0x473B948
	public void .ctor() { }

	// RVA: 0x473B950 Offset: 0x473B950 VA: 0x473B950
	internal bool <GetChampionshipOpenInfo>b__0(ChampionshipOpenInfoDesc basicInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 25484
{

	// Fields
	public uint type; // 0x10
	public uint cpID; // 0x14

	// Methods

	// RVA: 0x473B98C Offset: 0x473B98C VA: 0x473B98C
	public void .ctor() { }

	// RVA: 0x473B994 Offset: 0x473B994 VA: 0x473B994
	internal bool <GetChampionshipSetting>b__0(ChampionshipSettingDesc basicInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 25485
{

	// Fields
	public uint type; // 0x10

	// Methods

	// RVA: 0x473B9D0 Offset: 0x473B9D0 VA: 0x473B9D0
	public void .ctor() { }

	// RVA: 0x473B9D8 Offset: 0x473B9D8 VA: 0x473B9D8
	internal bool <GetChampionshipScoreBaseInfoByType>b__0(ChampionshipScoreBaseDesc basicInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 25486
{

	// Fields
	public uint realPos; // 0x10

	// Methods

	// RVA: 0x473B9FC Offset: 0x473B9FC VA: 0x473B9FC
	public void .ctor() { }

	// RVA: 0x473BA04 Offset: 0x473BA04 VA: 0x473BA04
	internal bool <GetChampionshipRewardListByPos>b__0(ChampionshipScoreRewardDesc r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 25487
{

	// Fields
	public uint realPos; // 0x10

	// Methods

	// RVA: 0x473BA3C Offset: 0x473BA3C VA: 0x473BA3C
	public void .ctor() { }

	// RVA: 0x473BA44 Offset: 0x473BA44 VA: 0x473BA44
	internal bool <GetChampionshipRewardIndexByPos>b__0(ChampionshipScoreRewardDesc r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass120_0 // TypeDefIndex: 25488
{

	// Fields
	public uint realPos; // 0x10

	// Methods

	// RVA: 0x473BA7C Offset: 0x473BA7C VA: 0x473BA7C
	public void .ctor() { }

	// RVA: 0x473BA84 Offset: 0x473BA84 VA: 0x473BA84
	internal bool <GetRankPosRange>b__0(ChampionshipScoreRewardDesc desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 25489
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong friendID; // 0x18

	// Methods

	// RVA: 0x473BABC Offset: 0x473BABC VA: 0x473BABC
	public void .ctor() { }

	// RVA: 0x473BAC4 Offset: 0x473BAC4 VA: 0x473BAC4
	internal void <RequestJoinTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 25490
{

	// Fields
	public ulong teamID; // 0x10
	public UIModelChampionship <>4__this; // 0x18
	public bool requestTeamApplication; // 0x20

	// Methods

	// RVA: 0x473BDAC Offset: 0x473BDAC VA: 0x473BDAC
	public void .ctor() { }

	// RVA: 0x473BDB4 Offset: 0x473BDB4 VA: 0x473BDB4
	internal void <RequestTeamInfoByTeamID>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 25491
{

	// Fields
	public TeamIDReq req; // 0x10
	public UIModelChampionship <>4__this; // 0x18
	public bool requestTeamMemberPresence; // 0x20
	public bool forcePresence; // 0x21

	// Methods

	// RVA: 0x473C024 Offset: 0x473C024 VA: 0x473C024
	public void .ctor() { }

	// RVA: 0x473C02C Offset: 0x473C02C VA: 0x473C02C
	internal void <RequestTeamMembers>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 25492
{

	// Fields
	public ulong teamID; // 0x10
	public UIModelChampionship <>4__this; // 0x18

	// Methods

	// RVA: 0x473C2FC Offset: 0x473C2FC VA: 0x473C2FC
	public void .ctor() { }

	// RVA: 0x473C304 Offset: 0x473C304 VA: 0x473C304
	internal void <RequestTeamMatchStatsHistory>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass140_0 // TypeDefIndex: 25493
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public bool toNewTeam; // 0x18
	public bool requestApproveJoinTeamInvitation; // 0x19
	public ulong inviter; // 0x20
	public ulong inviterTeam; // 0x28

	// Methods

	// RVA: 0x473C65C Offset: 0x473C65C VA: 0x473C65C
	public void .ctor() { }

	// RVA: 0x473C664 Offset: 0x473C664 VA: 0x473C664
	internal void <RequestQuitTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass141_0 // TypeDefIndex: 25494
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public bool toNewTeam; // 0x18
	public bool requestApproveJoinTeamInvitation; // 0x19
	public ulong inviter; // 0x20
	public ulong inviterTeam; // 0x28

	// Methods

	// RVA: 0x473CBC4 Offset: 0x473CBC4 VA: 0x473CBC4
	public void .ctor() { }

	// RVA: 0x473CBCC Offset: 0x473CBCC VA: 0x473CBCC
	internal void <RequestDismissTeam>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 25495
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public CSApproveJoinApplicationReq req; // 0x18
	public AccountInfoBasic basicInfo; // 0x20

	// Methods

	// RVA: 0x473D134 Offset: 0x473D134 VA: 0x473D134
	public void .ctor() { }

	// RVA: 0x473D13C Offset: 0x473D13C VA: 0x473D13C
	internal void <RequestApproveApplication>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 25496
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong[] applicantIDs; // 0x18
	public Predicate<AccountInfoBasic> <>9__1; // 0x20

	// Methods

	// RVA: 0x473D720 Offset: 0x473D720 VA: 0x473D720
	public void .ctor() { }

	// RVA: 0x473D728 Offset: 0x473D728 VA: 0x473D728
	internal void <RequestDeclineApplication>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x473D8FC Offset: 0x473D8FC VA: 0x473D8FC
	internal bool <RequestDeclineApplication>b__1(AccountInfoBasic e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 25497
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong inviteeID; // 0x18

	// Methods

	// RVA: 0x473D960 Offset: 0x473D960 VA: 0x473D960
	public void .ctor() { }

	// RVA: 0x473D968 Offset: 0x473D968 VA: 0x473D968
	internal void <RequestInvite>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass149_0 // TypeDefIndex: 25498
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong inviterTeam; // 0x18
	public ulong inviter; // 0x20
	public Predicate<AccountInfoBasic> <>9__1; // 0x28
	public Predicate<AccountInfoBasic> <>9__2; // 0x30

	// Methods

	// RVA: 0x473DB40 Offset: 0x473DB40 VA: 0x473DB40
	public void .ctor() { }

	// RVA: 0x473DB48 Offset: 0x473DB48 VA: 0x473DB48
	internal void <RequestApproveJoinTeamInvitation>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x473DEAC Offset: 0x473DEAC VA: 0x473DEAC
	internal bool <RequestApproveJoinTeamInvitation>b__1(AccountInfoBasic e) { }

	// RVA: 0x473DED0 Offset: 0x473DED0 VA: 0x473DED0
	internal bool <RequestApproveJoinTeamInvitation>b__2(AccountInfoBasic e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass150_0 // TypeDefIndex: 25499
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong[] inviterIDs; // 0x18
	public Predicate<AccountInfoBasic> <>9__1; // 0x20

	// Methods

	// RVA: 0x473DEF4 Offset: 0x473DEF4 VA: 0x473DEF4
	public void .ctor() { }

	// RVA: 0x473DEFC Offset: 0x473DEFC VA: 0x473DEFC
	internal void <RequestDeclineJoinTeamInvitation>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x473E0D0 Offset: 0x473E0D0 VA: 0x473E0D0
	internal bool <RequestDeclineJoinTeamInvitation>b__1(AccountInfoBasic e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass152_0 // TypeDefIndex: 25500
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public ulong removeeID; // 0x18

	// Methods

	// RVA: 0x473E134 Offset: 0x473E134 VA: 0x473E134
	public void .ctor() { }

	// RVA: 0x473E13C Offset: 0x473E13C VA: 0x473E13C
	internal void <RequestRemoveTeamMember>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass153_0 // TypeDefIndex: 25501
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public uint championshipType; // 0x18

	// Methods

	// RVA: 0x473E424 Offset: 0x473E424 VA: 0x473E424
	public void .ctor() { }

	// RVA: 0x473E42C Offset: 0x473E42C VA: 0x473E42C
	internal void <RequestGetTeamChampionshipInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass155_0 // TypeDefIndex: 25502
{

	// Fields
	public UIModelChampionship <>4__this; // 0x10
	public uint championshipType; // 0x18
	public uint championshipID; // 0x1C

	// Methods

	// RVA: 0x473E790 Offset: 0x473E790 VA: 0x473E790
	public void .ctor() { }

	// RVA: 0x473E798 Offset: 0x473E798 VA: 0x473E798
	internal void <RequestChampionshipConfig>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass166_0 // TypeDefIndex: 25503
{

	// Fields
	public bool sortPresence; // 0x10
	public UIModelChampionship <>4__this; // 0x18
	public TeamInfo teamInfo; // 0x20

	// Methods

	// RVA: 0x473EA8C Offset: 0x473EA8C VA: 0x473EA8C
	public void .ctor() { }

	// RVA: 0x473EA94 Offset: 0x473EA94 VA: 0x473EA94
	internal int <SortTeamMember>b__0(TeamMemberWithAccountInfo e, TeamMemberWithAccountInfo o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass167_0 // TypeDefIndex: 25504
{

	// Fields
	public uint championshipType; // 0x10
	public uint championshipID; // 0x14
	public uint nameType; // 0x18
	public string language; // 0x20

	// Methods

	// RVA: 0x473EC18 Offset: 0x473EC18 VA: 0x473EC18
	public void .ctor() { }

	// RVA: 0x473EC20 Offset: 0x473EC20 VA: 0x473EC20
	internal bool <GetChampionshipNameoverwriteDesc>b__0(ChampionshipNameOverwriteDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass178_0 // TypeDefIndex: 25505
{

	// Fields
	public uint championshipType; // 0x10
	public uint championshipID; // 0x14
	public string language; // 0x18

	// Methods

	// RVA: 0x473ECDC Offset: 0x473ECDC VA: 0x473ECDC
	public void .ctor() { }

	// RVA: 0x473ECE4 Offset: 0x473ECE4 VA: 0x473ECE4
	internal bool <GetChampionshipTrialMatchName>b__0(ChampionshipNameOverwriteDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_0 // TypeDefIndex: 25506
{

	// Fields
	public uint championshipType; // 0x10
	public uint championshipID; // 0x14
	public string language; // 0x18

	// Methods

	// RVA: 0x473ED9C Offset: 0x473ED9C VA: 0x473ED9C
	public void .ctor() { }

	// RVA: 0x473EDA4 Offset: 0x473EDA4 VA: 0x473EDA4
	internal bool <GetChampionshipModeName>b__0(ChampionshipNameOverwriteDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass180_0 // TypeDefIndex: 25507
{

	// Fields
	public uint championshipType; // 0x10
	public uint championshipID; // 0x14
	public string language; // 0x18

	// Methods

	// RVA: 0x473EE5C Offset: 0x473EE5C VA: 0x473EE5C
	public void .ctor() { }

	// RVA: 0x473EE64 Offset: 0x473EE64 VA: 0x473EE64
	internal bool <GetChampionshipSeasonNameWithIDOverwrite>b__0(ChampionshipNameOverwriteDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass187_0 // TypeDefIndex: 25508
{

	// Fields
	public GroupMemberInfo member; // 0x10

	// Methods

	// RVA: 0x473EF1C Offset: 0x473EF1C VA: 0x473EF1C
	public void .ctor() { }

	// RVA: 0x473EF24 Offset: 0x473EF24 VA: 0x473EF24
	internal bool <HasUnTeamMemberPlayerInGroup>b__0(TeamMemberWithAccountInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass84_0 // TypeDefIndex: 25509
{

	// Fields
	public ChampionshipSettingDesc cpSetting; // 0x10

	// Methods

	// RVA: 0x473EF5C Offset: 0x473EF5C VA: 0x473EF5C
	public void .ctor() { }

	// RVA: 0x473EF64 Offset: 0x473EF64 VA: 0x473EF64
	internal bool <TeamSetting>b__0(ChampionshipTeamDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 25510
{

	// Fields
	public ulong selfAccountID; // 0x10

	// Methods

	// RVA: 0x473EF94 Offset: 0x473EF94 VA: 0x473EF94
	public void .ctor() { }

	// RVA: 0x473EF9C Offset: 0x473EF9C VA: 0x473EF9C
	internal bool <SelfTeamMembers>b__0(TeamMemberWithAccountInfo m) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 25511
{

	// Fields
	public ulong teamID; // 0x10

	// Methods

	// RVA: 0x473EFCC Offset: 0x473EFCC VA: 0x473EFCC
	public void .ctor() { }

	// RVA: 0x473EFD4 Offset: 0x473EFD4 VA: 0x473EFD4
	internal bool <GetTeamRank>b__0(LeaderBoardInfo e) { }
}
